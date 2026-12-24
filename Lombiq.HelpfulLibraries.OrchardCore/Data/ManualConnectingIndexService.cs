using Dapper;
using Microsoft.Extensions.Logging;
using OrchardCore.Data;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;
using YesSql;
using YesSql.Indexes;
using YesSql.Provider.Sqlite;

namespace Lombiq.HelpfulLibraries.OrchardCore.Data;

public class ManualConnectingIndexService<T> : IManualConnectingIndexService<T>
    where T : MapIndex
{
    private readonly Type _type;
    private readonly Dictionary<string, PropertyInfo> _properties;
    private readonly IDbConnectionAccessor _dbAccessor;
    private readonly ILogger _logger;
    private readonly string _keys;

    private string? _documentIdKey;
    private string? _columns;
    private string? _tablePrefix;

    public ManualConnectingIndexService(
        IDbConnectionAccessor dbAccessor,
        ILogger<ManualConnectingIndexService<T>> logger)
    {
        _type = typeof(T);
        _properties = _type
            .GetProperties()
            .Where(property => property.Name != nameof(MapIndex.Id))
            .ToDictionary(property => property.Name);

        _dbAccessor = dbAccessor;
        _logger = logger;
        _keys = string.Join(", ", _properties.Keys.Select(key => "@" + key));
    }

    [SuppressMessage(
        "Minor Code Smell",
        "S6667:Logging in a catch clause should pass the caught exception as a parameter.",
        Justification = "Resolving S6667 results in S2139." +
        "Solution for S2139 requires exception handling in the catch block which in this case is only used for logging.")]
    [SuppressMessage(
        "Security",
        "S2077:SQL queries should not be dynamically formatted",
        Justification = "Only dialect-quoted identifiers are interpolated; values are bound.")]
    public Task AddAsync(T item, ISession session, long? setDocumentId = null) =>
        RunTransactionAsync(session, async (connection, transaction, dialect, name) =>
        {
            _documentIdKey ??= dialect.QuoteForColumnName("DocumentId");
            _columns ??= string.Join(", ", _properties.Keys.Select(dialect.QuoteForColumnName));

            var documentId = setDocumentId ?? (item as IIndex).GetAddedDocuments().Single().Id;
            var sql = $"INSERT INTO {name} ({_documentIdKey}, {_columns}) VALUES (@DocumentId, {_keys});";
            var parameters = new DynamicParameters(item);
            parameters.Add("DocumentId", documentId);

            if (connection == null) return -1;

            try
            {
                return await connection.ExecuteAsync(sql, parameters, transaction);
            }
            catch
            {
                _logger.LogError(
                    "Failed to execute the following SQL query:\n{Sql}\nArguments:\n{Item}",
                    sql,
                    JsonSerializer.Serialize(item));
                throw;
            }
        });

    [SuppressMessage(
        "Security",
        "S2077:SQL queries should not be dynamically formatted",
        Justification = "Only dialect-quoted index identifiers are interpolated; the value is bound.")]
    public Task RemoveAsync(string columnName, object? value, ISession session)
    {
        ArgumentNullException.ThrowIfNull(columnName);
        if (columnName is not (nameof(MapIndex.Id) or "DocumentId") && !_properties.ContainsKey(columnName))
        {
            throw new ArgumentException("The column must correspond to an index property, Id, or DocumentId.", nameof(columnName));
        }

        return RunTransactionAsync(session, (connection, transaction, dialect, name) =>
            connection?.ExecuteAsync(
                $"DELETE FROM {name} WHERE {dialect.QuoteForColumnName(columnName)} = @value",
                new { value },
                transaction) ?? Task.FromResult(-1));
    }

    private async Task<TOut> RunTransactionAsync<TOut>(
        ISession? session,
        Func<DbConnection?, DbTransaction, ISqlDialect, string?, Task<TOut>> request)
    {
        async Task<TOut> Run(
            DbTransaction transaction,
            bool doCommit,
            Func<DbConnection?, DbTransaction, ISqlDialect, string?, Task<TOut>> request)
        {
            _tablePrefix ??= session?.Store.Configuration.TablePrefix;
            var dialect = session?.Store.Configuration.SqlDialect ?? new SqliteDialect();
            var quotedTableName = dialect.QuoteForTableName(
                _tablePrefix + _type.Name,
                session?.Store.Configuration.Schema);

            var result = await request(transaction.Connection, transaction, dialect, quotedTableName);
            if (doCommit) await transaction.CommitAsync();
            return result;
        }

        if (session != null) return await Run(await session.BeginTransactionAsync(), doCommit: false, request);

        await using var connection = _dbAccessor.CreateConnection();
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();
        return await Run(transaction, doCommit: true, request);
    }
}
