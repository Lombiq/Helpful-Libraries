using Microsoft.AspNetCore.Mvc.Localization;
using OrchardCore.DisplayManagement.Notify;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Lombiq.HelpfulLibraries.OrchardCore.DependencyInjection;

public class NullNotifier : INotifier
{
    public ValueTask AddAsync(NotifyType type, LocalizedHtmlString message) => ValueTask.CompletedTask;

    public IList<NotifyEntry> List() => [];
}
