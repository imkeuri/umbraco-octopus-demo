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
        builder.AddNotificationAsyncHandler<UmbracoApplicationStartedNotification, PublishStarterContentHandler>();
}

public class PublishStarterContentHandler(
    IContentService contentService,
    IContentPublishingService publishingService,
    IRuntimeState runtimeState,
    ILogger<PublishStarterContentHandler> logger)
    : INotificationAsyncHandler<UmbracoApplicationStartedNotification>
{
    public async Task HandleAsync(UmbracoApplicationStartedNotification notification, CancellationToken cancellationToken)
    {
        if (runtimeState.Level != RuntimeLevel.Run)
        {
            return;
        }

        foreach (IContent root in contentService.GetRootContent().Where(c => !c.Published))
        {
            var result = await publishingService.PublishBranchAsync(
                root.Key, ["*"], PublishBranchFilter.IncludeUnpublished, Constants.Security.SuperUserKey, false);
            logger.LogInformation("Published starter content under {Root}: {Status}", root.Name, result.Status);
        }
    }
}
