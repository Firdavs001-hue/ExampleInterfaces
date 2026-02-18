namespace Notification;

public class phoneNotification:INotification
{
    List<string> _phoneNumbers;

    public phoneNotification(List<string> phoneNumbers)
    {
        _phoneNumbers = phoneNumbers;
    }

    public void Send(string message)
    {
        foreach (var phoneNumber in _phoneNumbers)
        {
            Console.WriteLine($"The message \"{message}\" is sended to {phoneNumber} ");
        }
    }
}
