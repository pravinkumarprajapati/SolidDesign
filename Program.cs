public class NotificationService
{
    public void LogNotification(string message)
    {
        Console.WriteLine($"Logging notification: {message}");
    }
    public void SendNotification(string Type, string message)
    {
        if(Type == "Email")
        {
            Console.WriteLine($"Email send {message}");
        }
        else if(Type == "SMS")
        {
            Console.WriteLine($"SMS Send {message}");
        }
        else if(Type == "Push")
        {
            Console.WriteLine($"Push Notification send");
        }        
    }
}

public class Email: Notification
{
    public override INotificationService Creator()
    {
        return new EmailNotificationService();
    }

}

public class SMS : Notification
{
    public override INotificationService Creator()
    {
        return new SMSNotificationService();
    }
}

public class PushNotification: Notification 
{
    public override INotificationService Creator()
    {
        return new PushNotificationService();
    }
}

public abstract class Notification
{
    public abstract INotificationService Creator();
}

public class Program
{
    public static void Main(string[] args)
    {
        ILogger logger = new Logger();
        INotificationService emailService = new Email().Creator();
        emailService.SendNotification("Hello via Email");
        logger.Log("Email notification sent.");
        INotificationService smsService = new SMS().Creator();
        smsService.SendNotification("Hello via SMS");
        logger.Log("SMS notification sent.");
        INotificationService pushService = new PushNotification().Creator();
        pushService.SendNotification("Hello via Push Notification");
        logger.Log("Push notification sent.");
    }
}
public class Logger : ILogger
{
    public void Log(string message)
    {
        Console.WriteLine($"Logging notification: {message}");
    }
}

public class NotificationServiceV1
{
    private readonly INotificationService _notificationService;
    public NotificationServiceV1(INotificationService service)
    {
        _notificationService = service;
    }
}

public interface ILogger
{
    void Log(string message);
}

public interface INotificationService
{     
    void SendNotification(string message);
}

public class EmailNotificationService : INotificationService
{
    public void SendNotification(string message)
    {
        Console.WriteLine($"Email send {message}");
    }
}

public class SMSNotificationService : INotificationService
{
    public void SendNotification(string message)
    {
        Console.WriteLine($"SMS Send {message}");
    }
}

public class PushNotificationService : INotificationService
{
    public void SendNotification(string message)
    {
        Console.WriteLine($"Push Notification send {message}");
    }
}