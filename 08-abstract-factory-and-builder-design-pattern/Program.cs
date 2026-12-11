using System;
using System.Collections.Generic;


public interface ISend
{
    public void Send();
}

public interface ILog
{
    public void Log();
}

public interface ISave
{
    public void Save();
}


public class EmailNotify : ISend, ILog, ISave
{
    public string Email { get; set; }

    public void Send()
    {
        Console.WriteLine("Sending Email to " + Email);
    }

    public void Log()
    {
        Console.WriteLine("Logging Email to " + Email);
    }

    public void Save()
    {
        Console.WriteLine("Saving DB to " + Email);
    }
}


public class SMSNotify : ISend, ILog, ISave
{
    public string Phone { get; set; }

    public void Send()
    {
        Console.WriteLine("Sending SMS to " + Phone);
    }

    public void Log()
    {
        Console.WriteLine("Logging SMS to " + Phone);
    }

    public void Save()
    {
        Console.WriteLine("Saving DB to " + Phone);
    }
}



public class PushNotify : ISend, ILog
{
    public string Token { get; set; }

    public void Send()
    {
        Console.WriteLine("Sending Push to " + Token);
    }

    public void Log()
    {
        Console.WriteLine("Logging Push to " + Token);
    }
}



public class NotifyContext
{
    public ISend send { get; set; }
    public ILog log { get; set; }
    public ISave save { get; set; }

    public NotifyContext(ISend send, ILog log, ISave save)
    {
        this.send = send;
        this.log = log;
        this.save = save;
    }

    public void Process()
    {
        send.Send();
        log.Log();

        if (save != null)
        {
            save.Save();
        }
    }
}


public interface INotificationContextCreator
{
    public NotifyContext Create();
}



public class EmailNotificationContextCreator : INotificationContextCreator
{
    public NotifyContext Create()
    {
        return new NotifyContext
        (
            new EmailNotify { Email = "test@example.com" },
            new EmailNotify { Email = "test@example.com" },
            new EmailNotify { Email = "test@example.com" }
        );
    }
}



public class SMSNotificationContextCreator : INotificationContextCreator
{
    public NotifyContext Create()
    {
        return new NotifyContext
        (
            new SMSNotify { Phone = "01772454194" },
            new SMSNotify { Phone = "01772454194" },
            new SMSNotify { Phone = "01772454194" }
        );
    }
}



public class PushNotificationContextCreator : INotificationContextCreator
{
    public NotifyContext Create()
    {
        return new NotifyContext
        (
            new PushNotify { Token = "38737374397" },
            new PushNotify { Token = "38737374397" },
            null
        );
    }
}



class Program
{
    public static void Main()
    {

        INotificationContextCreator emailCreator = new EmailNotificationContextCreator();
        NotifyContext emailContext = emailCreator.Create();

        INotificationContextCreator SMSCreator = new SMSNotificationContextCreator();
        NotifyContext SMSContext = SMSCreator.Create();

        INotificationContextCreator pushCreator = new PushNotificationContextCreator();
        NotifyContext pushContext = pushCreator.Create();


        emailContext.Process();
        SMSContext.Process();
        pushContext.Process();
    }
}
