using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System.Threading.Tasks;
using static Lombiq.HelpfulLibraries.AspNetCore.Security.ContentSecurityPolicyDirectives;

namespace Lombiq.HelpfulLibraries.AspNetCore.Security;

public class ImageContentSecurityPolicyProvider : IContentSecurityPolicyProvider
{
    public IList<string> Allowed { get; init; } = [];

    public ValueTask UpdateAsync(IDictionary<string, string> securityPolicies, HttpContext context)
    {
        CspHelper.MergeValues(securityPolicies, ImgSrc, Allowed);

        return ValueTask.CompletedTask;
    }
}

public static class ImageContentSecurityPolicyProviderExtensions
{
    public static IServiceCollection AddImageContentSecurityPolicyProvider(
        this IServiceCollection services,
        params string[] allowed) =>
        services.AddScoped<IContentSecurityPolicyProvider, ImageContentSecurityPolicyProvider>(_ => new()
        {
            Allowed = allowed,
        });
}
