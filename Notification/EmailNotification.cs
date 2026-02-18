namespace Notification;

public class EmailNotification:INotification
{
    List<string> _emails;
    public EmailNotification(List<string> emails)
    {
        _emails = emails;
    }

    public void Send(string message)
    {
        foreach (var email in _emails)
        {
            System.Console.WriteLine($"The message \"{message}\" is sended to {email}");
        }
    }
}
