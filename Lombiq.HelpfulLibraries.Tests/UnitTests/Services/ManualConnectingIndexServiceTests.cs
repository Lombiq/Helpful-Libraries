using Lombiq.HelpfulLibraries.OrchardCore.Data;
using Lombiq.HelpfulLibraries.Tests.Models;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using OrchardCore.Data;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using YesSql;
using YesSql.Services;

namespace Lombiq.HelpfulLibraries.Tests.UnitTests.Services;

public class ManualConnectingIndexServiceTests : IClassFixture<ManualConnectingIndexServiceFixture>
{
    public const string NamePrefix = "test_";

    private static readonly int[] Numbers = [3, 6];

    private readonly ManualConnectingIndexServiceFixture _fixture;

    public ManualConnectingIndexServiceTests(ManualConnectingIndexServiceFixture fixture) => _fixture = fixture;

    [Fact]
    public Task RemoveAsyncRejectsUnknownColumnNames()
    {
        var service = new ManualConnectingIndexService<TestDocumentIndex>(
            Mock.Of<IDbConnectionAccessor>(),
            NullLogger<ManualConnectingIndexService<TestDocumentIndex>>.Instance);

        return Assert.ThrowsAsync<ArgumentException>(
            "columnName",
            () => service.RemoveAsync("UnknownColumn", value: 1, session: null));
    }

    [Fact]
    public Task IndicesShouldHaveMatchingDocuments() => _fixture.SessionAsync(async session =>
    {
        var indices = (await session.QueryIndex<TestDocumentIndex>().ListAsync(TestContext.Current.CancellationToken)).ToList();
        indices.ShouldNotBeEmpty();

        IDictionary<string, TestDocument> documents =
            (await session.Query<TestDocument, TestDocumentIndex>().ListAsync(TestContext.Current.CancellationToken))
            .Where(document => document.Name != null)
            .ToDictionary(document => document.Name!);

        foreach (var index in indices)
        {
            documents.ShouldContainKey(NamePrefix + index.Number.ToTechnicalString());
        }
    });

    [Fact]
    public Task AllIndexShouldRetrieveItsDocument() => _fixture.SessionAsync(async session =>
    {
        // In the example 3's index was intentionally skipped and 6's index was deleted after the fact.
        var numbers = Enumerable.Range(0, 10).Where(i => i is not 3 and not 6).ToList();
        var query = session.Query<TestDocument, TestDocumentIndex>(index => index.Number.IsIn(numbers));
        var list = await query.ListAsync(TestContext.Current.CancellationToken);
        var documents = list.ToList();
        documents.Select(document => document.Name)
            .ShouldBe(_fixture.Documents.Where((_, index) => index is not 3 and not 6).Select(document => document.Name));
    });

    [Fact]
    public Task MissingOrDeletedIndexShouldNotRetrieveAnyDocument() => _fixture.SessionAsync(async session =>
    {
        var documents = (await session
                .Query<TestDocument, TestDocumentIndex>(index => index.Number.IsIn(Numbers))
                .ListAsync(TestContext.Current.CancellationToken))
            .AsList();
        documents.ShouldBeEmpty();
    });
}
