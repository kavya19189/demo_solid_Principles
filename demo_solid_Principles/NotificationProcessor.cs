using System;

internal class NotificationProcessor
{
    private INotifier notifier;

    public NotificationProcessor(INotifier notifier)
    {
        this.notifier = notifier;
    }

    internal void Process(string v)
    {
        throw new NotImplementedException();
    }
}