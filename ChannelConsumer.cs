using System.Threading.Channels;

public class ChannelConsumer<T>(EventBus eventBus)
{
    private readonly ChannelReader<Message> channelReader = eventBus.Bus.Reader;

    public async ValueTask<T> ConsumeAsync()
    {
        var message = await channelReader.ReadAsync();
        var result = message.Value;
        return (T)result;
    }
}