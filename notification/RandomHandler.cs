namespace cqrs_and_mediatr.notification
{
    public class RandomHandler(ILogger<RandomHandler> logger) : MediatR.INotificationHandler<ProductCreatedNotification>
    {
        public Task Handle(ProductCreatedNotification notification, CancellationToken cancellationToken)
        {
            logger.LogInformation($"Random Handler Invoked for Product Id:,,,, Handling notification for product Creation {notification.Id}", notification.Id);
            return Task.CompletedTask;
        }
    }
    
}
