using Notification;

List<string> phoneNumbers = new List<string>(){"+79521475245", "+79638524142"};
INotification phones = new phoneNotification(phoneNumbers);

List<string> emails = new List<string>(){"hdbckn@mail.ru", "bcdshb@mail.com"};
INotification emails2 = new EmailNotification(emails);

List<INotification> notifications = new List<INotification>(){phones,emails2};

foreach (var notification in notifications)
{
    notification.Send("Today will rain");
}

