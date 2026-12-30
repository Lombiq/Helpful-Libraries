using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using static Lombiq.HelpfulLibraries.AspNetCore.Security.ContentSecurityPolicyDirectives;

namespace Lombiq.HelpfulLibraries.AspNetCore.Security;

/// <summary>
/// An optional content security policy provider that provides configuration to allow the usage of certain widgets.
/// </summary>
public abstract class WidgetsContentSecurityPolicyProvider : IContentSecurityPolicyProvider
{
    protected abstract IEnumerable<string> Platform { get; }

    public ValueTask UpdateAsync(IDictionary<string, string> securityPolicies, HttpContext context)
    {
        CspHelper.MergeValues(securityPolicies, FrameSrc, Platform);
        CspHelper.MergeValues(securityPolicies, ImgSrc, Platform);
        CspHelper.MergeValues(securityPolicies, StyleSrc, Platform);
        CspHelper.MergeValues(securityPolicies, ScriptSrc, Platform);

        return ValueTask.CompletedTask;
    }
}
