namespace cqrs_and_mediatr.notification
{
    public record ProductCreatedNotification(Guid Id): MediatR.INotification;
    
}
