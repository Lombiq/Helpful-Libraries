using System.Collections.Generic;

namespace Lombiq.HelpfulLibraries.AspNetCore.Security;

/// <summary>
/// An optional content security policy provider that provides configuration to allow the usage of X (Twitter) social
/// widgets.
/// </summary>
public class XWidgetsContentSecurityPolicyProvider : WidgetsContentSecurityPolicyProvider
{
    protected override IEnumerable<string> Platform { get; } = ["platform.twitter.com", "syndication.twitter.com"];
}
