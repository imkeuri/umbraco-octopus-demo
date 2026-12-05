using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Notifications;
using Umbraco.Cms.Core.Services;

namespace UmbracoDemo.Startup;

/// <summary>
/// The starter kit imports its content unpublished. On a fresh environment this
/// publishes the whole tree once, so a new deployment shows a working site.
/// Content that has already been published (or edited) is left alone.
/// </summary>
public class PublishStarterContentComposer : IComposer
{
    public void Compose(IUmbracoBuilder builder) =>
        builder.AddNotificationHandler<UmbracoApplicationStartedNotification, PublishStarterContentHandler>();
}

public class PublishStarterContentHandler(
    IContentService contentService,
    IRuntimeState runtimeState,
    ILogger<PublishStarterContentHandler> logger)
    : INotificationHandler<UmbracoApplicationStartedNotification>
{
    public void Handle(UmbracoApplicationStartedNotification notification)
    {
        if (runtimeState.Level != RuntimeLevel.Run)
        {
            return;
        }

        foreach (IContent root in contentService.GetRootContent())
        {
            if (root.Published)
            {
                continue;
            }

            IEnumerable<PublishResult> results = contentService.PublishBranch(
                root, PublishBranchFilter.IncludeUnpublished, ["*"], Constants.Security.SuperUserId);
            logger.LogInformation("Published starter content under {Root}: {Count} items", root.Name, results.Count(r => r.Success));
        }
    }
}
