using System.Threading.Channels;

public class ChannelProducer<T>(EventBus eventBus)
{
    private readonly ChannelWriter<Message> channelWriter = eventBus.Bus.Writer;

    public ValueTask WriteAsync(T message)
    {
        ArgumentNullException.ThrowIfNull(message);
        var baseMessage = new Message(Guid.NewGuid(), "any", message);
        return channelWriter.WriteAsync(baseMessage);
    }
}