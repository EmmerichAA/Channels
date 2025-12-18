using System.Threading.Channels;

public class EventBus
{
    private readonly Channel<Message> _bus = Channel.CreateBounded<Message>(CreateChannelOptions());

    private static BoundedChannelOptions CreateChannelOptions() => new(10)
    {
        AllowSynchronousContinuations = true,
        Capacity = 10,
        FullMode = BoundedChannelFullMode.DropWrite,
        SingleReader = false,
        SingleWriter = false
    };

    public Channel<Message> Bus => _bus;
}

public record Message(Guid Id, string Text, object Value);
