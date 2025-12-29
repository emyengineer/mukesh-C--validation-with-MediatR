namespace cqrs_and_mediatr.notification
{
    public class StockAssignedHandler(ILogger<StockAssignedHandler> logger) : MediatR.INotificationHandler<ProductCreatedNotification>
    {
        public Task Handle(ProductCreatedNotification notification, CancellationToken cancellationToken)
        {
            logger.LogInformation("Stock assigned for Product Id ,,,  Handling Notification For Product Creation: {ProductId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}
