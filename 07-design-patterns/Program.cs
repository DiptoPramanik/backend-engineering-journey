/*
//Single Tone Idea
using System;

public class Logger
{
    public Logger()
    {
        // Every time a new Logger object is created,
        // the constructor is called.
        Console.WriteLine("Logger Created");
    }

    public void Log(string message)
    {
        // Prints the log message.
        Console.WriteLine(message);
    }
}

class Program
{
    public static void Main()
    {
        // Creating the first Logger object.
        Logger logger = new Logger();
        logger.Log("Hello, World!");

        // Creating another Logger object will create
        // a separate instance and call the constructor again.
        // Logger logger2 = new Logger();

        // Instead of creating multiple Logger objects,
        // we want to use a single shared Logger instance.

        // Why?
        // Multiple parts of an application may need logging.
        // A shared Logger can provide centralized logging
        // and avoid unnecessary object creation.

        // This is the main idea behind the Singleton Design Pattern:
        // 1. Allow only one instance of a class.
        // 2. Provide a global access point to that instance.
        // 3. Reuse the same instance throughout the application.

        // Note: Singleton alone does not guarantee
        // thread safety or sequential log writing.
        // Proper synchronization may be required
        // when multiple threads write logs simultaneously.

        logger.Log("Hello, Future Software Engineer!");
    }
}
*/
/*
//Single Tone -> Implementation
//// However, this implementation still has a potential issue.

using System;

public class Logger
{
    // Private constructor prevents other classes
    // from creating Logger objects using the 'new' keyword.
    private Logger ()
    {
        Console.WriteLine("Logger Created");
    }

    // Static variable belongs to the class, not to any object.
    // It stores the single Logger instance shared across the application.
    public static Logger _instance = null;

    // Static method allows us to access GetInstance()
    // without creating a Logger object.
    public static Logger GetInstance()
    {
        // Check whether a Logger instance already exists.
        if(_instance == null)
        {
            // If no instance exists, create a new Logger object.
            // The private constructor is accessible inside this class.
            _instance = new Logger();
        }

        // Return the existing Logger instance.
        // Every call returns the same object.
        return _instance;
    }

    public void Log (string message)
    {
        // Prints the given log message.
        Console.WriteLine(message);
    }
}


class Program
{
   public static void Main()
    {
        // Get the single Logger instance for the first time.
        // Since no instance exists, a new object will be created.
        Logger logger = Logger.GetInstance();

        // Get the same Logger instance again.
        // No new object will be created because _instance is not null.
        Logger logger2 = Logger.GetInstance();

        // Both logger and logger2 refer to the same Logger object.
        logger.Log("Hello World!");
        logger2.Log("Hello, Future Software Engineer!");
    }
}
*/
/*
//Single Tone -> Implementation
using System;
using System.Threading;

public class Logger
{
    // Private constructor prevents external classes
    // from creating Logger objects directly.
    private Logger ()
    {
        Console.WriteLine("Logger Created");
    }

    // Stores the single Logger instance shared across all threads.
    public static Logger _instance = null;

    // A shared lock object ensures that only one thread
    // can execute the critical section at a time.
    public static readonly object _lock = new object();

    public static Logger GetInstance() ///thread1, thread2, thread3
    {
        // First check: Avoid unnecessary locking
        // if the Logger instance has already been created.
        if(_instance == null) ///thread1, thread2, thread3
        {
            // Only one thread can enter this lock at a time.
            lock(_lock) ///thread1, thread2, thread3
            {
                // Second check: Another thread may have created
                // the instance while this thread was waiting for the lock.
                if(_instance == null)
                {
                    // Create the Logger instance only once.
                    _instance = new Logger();
                }
            }
        }

        // Return the same Logger instance to all threads.
        return _instance;
    }

    public void Log (string message)
    {
        // Prints the log message.
        Console.WriteLine(message);
    }
}


class Program
{
   public static void Main()
    {
        // Create three separate threads.
        Thread thread1 = new Thread( () => {
            Logger log1 = Logger.GetInstance();
        });

        Thread thread2 = new Thread( () => {
            Logger log2 = Logger.GetInstance();
        });

        Thread thread3 = new Thread( () => {
            Logger log3 = Logger.GetInstance();
        });

        // Start all three threads.
        thread1.Start();
        thread2.Start();
        thread3.Start();

        // Wait for all threads to complete their execution.
        thread1.Join();
        thread2.Join();
        thread3.Join();
    }
}
*/

//Factory Method
/*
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


class Program
{
    public static void Main()
    {

        NotifyContext notifyContextEmail = new NotifyContext
        (
            new EmailNotify { Email = "test@example.com" },
            new EmailNotify { Email = "test@example.com" },
            new EmailNotify { Email = "test@example.com" }
        );


        NotifyContext notifyContextSMS = new NotifyContext
        (
            new SMSNotify { Phone = "01772454194" },
            new SMSNotify { Phone = "01772454194" },
            new SMSNotify { Phone = "01772454194" }
        );

        // Problem:
        // The developer must remember which interfaces
        // each notification supports.
        //
        // The developer must also remember to pass null
        // when a notification does not support ISave.
        //
        // This makes object creation more complicated
        // and increases the developer's responsibility.

        NotifyContext notifyContextPush = new NotifyContext
        (
            new PushNotify { Token = "38737374397" },
            new PushNotify { Token = "38737374397" },
            null
        );


        notifyContextEmail.Process();
        notifyContextSMS.Process();
        notifyContextPush.Process();
    }
}
*/
/*
// Factory Method Design Pattern -> Implementation

using System;
using System.Collections.Generic;


// Step 1: Create separate interfaces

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


// Step 2: Concrete Products

// Email Notification supports Send, Log and Save.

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


// SMS Notification supports Send, Log and Save.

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


// Push Notification supports only Send and Log.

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


// Whatsapp Notification supports only Send and Log.

public class WhatsappNotify : ISend, ILog
{
    public string Phone { get; set; }

    public void Send()
    {
        Console.WriteLine("Sending Whatsapp to " + Phone);
    }

    public void Log()
    {
        Console.WriteLine("Logging Whatsapp to " + Phone);
    }
}


// Step 3: Create NotifyContext
//
// NotifyContext depends on interfaces rather than
// concrete notification classes.
//
// This provides loose coupling.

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

        // Save is optional.
        // Notifications without ISave can skip this operation.

        if (save != null)
        {
            save.Save();
        }
    }
}


// Step 4: Factory Interface
//
// This interface defines a common method for creating
// NotifyContext objects.
//
// Every concrete creator must implement the Create() method.
//
// The client does not need to know the internal object
// creation process.

public interface INotificationContextCreator
{
    public NotifyContext Create();
}


// Step 5: Concrete Factories


// Email Factory
//
// Responsible for creating an Email NotifyContext.
// All required dependencies are configured here.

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


// SMS Factory
//
// Responsible for creating an SMS NotifyContext.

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


// Push Factory
//
// Responsible for creating a Push NotifyContext.
//
// PushNotify does not implement ISave.
// Therefore, the Factory handles the null dependency.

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


// Whatsapp Factory
//
// Responsible for creating a Whatsapp NotifyContext.
//
// WhatsappNotify does not support ISave.
// The Factory handles this configuration.

public class WhatsappNotificationContextCreator : INotificationContextCreator
{
    public NotifyContext Create()
    {
        return new NotifyContext
        (
            new WhatsappNotify { Phone = "01772454194" },
            new WhatsappNotify { Phone = "01772454194" },
            null
        );
    }
}


// Step 6: Client Code

class Program
{
    public static void Main()
    {
        // Client selects the required Factory.
        // The Factory handles the internal object creation.

        INotificationContextCreator emailCreator = new EmailNotificationContextCreator();
        NotifyContext emailContext = emailCreator.Create();

        INotificationContextCreator SMSCreator = new SMSNotificationContextCreator();
        NotifyContext SMSContext = SMSCreator.Create();

        INotificationContextCreator pushCreator = new PushNotificationContextCreator();
        NotifyContext pushContext = pushCreator.Create();

        INotificationContextCreator WhatsappCreator = new WhatsappNotificationContextCreator();
        NotifyContext WhatsappContext = WhatsappCreator.Create();


        // Process notifications.
        // No need to manually configure ISend, ILog and ISave here.

        emailContext.Process();
        SMSContext.Process();
        pushContext.Process();
        WhatsappContext.Process();
    }
}
*/

// Factory Method and Singleton Design Pattern

using System;
using System.Collections.Generic;


// Logger Abstraction
// Other classes depend on ILogger instead of the concrete Logger class.

public interface ILogger
{
    public void Log(string message);
}


// Singleton Logger
// Ensures that only one Logger instance is created throughout the application.

public class Logger : ILogger
{
    private Logger()
    {
        Console.WriteLine("Logger Created");
    }

    // Stores the single Logger instance.
    // Initially, no Logger object exists.

    public static Logger _instance = null;

    // Lock object ensures that only one thread
    // can enter the critical section at a time.

    public static readonly object _lock = new object();


    // Double-Checked Locking
    // Ensures thread-safe Singleton object creation.

    public static Logger GetInstance()
    {
        // First check: Avoid unnecessary locking
        // if the Logger instance already exists.

        if (_instance == null)
        {
            lock (_lock)
            {
                // Second check: Another thread may have
                // already created the Logger instance
                // while this thread was waiting for the lock.

                if (_instance == null)
                {
                    // Create the Logger object only once.

                    _instance = new Logger();
                }
            }
        }

        // Return the existing single instance.

        return _instance;
    }


    // Common logging method.
    // DateTime.Now provides the current date and time.

    public void Log(string message)
    {
        Console.WriteLine($"[{DateTime.Now:dd MMM yyyy, hh:mm:ss tt}] [INFO] {message}");
    }

}


// Separate interfaces follow the Interface Segregation Principle.

// Each interface represents a specific responsibility.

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


// Concrete Notification Class
// EmailNotify needs Send, Log and Save functionalities.

public class EmailNotify : ISend, ILog, ISave
{
    public string Email { get; set; }

    public void Send()
    {
        Console.WriteLine("Sending Email to " + Email);
    }

    public void Log()
    {
        // GetInstance() returns the same Singleton Logger.
        // No new Logger object is created here.

        ILogger logger = Logger.GetInstance();

        // Use the shared Logger to record Email activity.

        logger.Log("Logging Email to " + Email);
    }

    public void Save()
    {
        Console.WriteLine("Saving DB to " + Email);
    }
}


// SMS Notification
// Supports Send, Log and Save functionalities.

public class SMSNotify : ISend, ILog, ISave
{
    public string Phone { get; set; }

    public void Send()
    {
        Console.WriteLine("Sending SMS to " + Phone);
    }

    public void Log()
    {
        // Reuse the same Singleton Logger instance.

        ILogger logger = Logger.GetInstance();
        logger.Log("Logging SMS to " + Phone);
    }

    public void Save()
    {
        Console.WriteLine("Saving DB to " + Phone);
    }
}


// Push Notification
// Supports only Send and Log.
// Does not implement ISave because it does not need that functionality.

public class PushNotify : ISend, ILog
{
    public string Token { get; set; }

    public void Send()
    {
        Console.WriteLine("Sending Push to " + Token);
    }

    public void Log()
    {
        // Use the shared Singleton Logger.

        ILogger logger = Logger.GetInstance();
        logger.Log("Logging Push to " + Token);
    }

}


// Whatsapp Notification
// Supports only Send and Log.

public class WhatsappNotify : ISend, ILog
{
    public string Phone { get; set; }

    public void Send()
    {
        Console.WriteLine("Sending Whatsapp to " + Phone);
    }

    public void Log()
    {
        // Use the shared Singleton Logger.

        ILogger logger = Logger.GetInstance();
        logger.Log("Logging Whatsapp to " + Phone);
    }

}


// NotifyContext
// Context class depends on interfaces rather than concrete notification classes.
// This provides loose coupling.

public class NotifyContext
{
    public ISend send { get; set; }
    public ILog log { get; set; }
    public ISave save { get; set; }

    // Constructor Injection:
    // Required dependencies are provided through the constructor.

    public NotifyContext(ISend send, ILog log, ISave save)
    {
        this.send = send;
        this.log = log;
        this.save = save;
    }

    // Executes all notification operations.

    public void Process()
    {
        send.Send();
        log.Log();

        // Save is optional.
        // If the notification does not support ISave,
        // the save operation will be skipped.

        if (save != null)
        {
            save.Save();
        }
    }
}


// ==========================================
// FACTORY METHOD DESIGN PATTERN
// ==========================================


// Factory Interface
// Defines a common method for creating NotifyContext objects.
//
// Concrete Creator classes implement this interface
// and provide their own object creation logic.

public interface INotificationContextCreator
{
    public NotifyContext Create();
}


// Concrete Factory: Email

// Responsible for creating an Email NotifyContext.
// All required dependencies are configured inside the Factory.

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


// Concrete Factory: SMS
// Responsible for creating an SMS NotifyContext.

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


// Concrete Factory: Push
// PushNotify does not implement ISave.
// Therefore, the Factory passes null for the optional dependency.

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


// Concrete Factory: Whatsapp
// Creates a Whatsapp NotifyContext.
// WhatsappNotify does not require the ISave functionality.

public class WhatsappNotificationContextCreator : INotificationContextCreator
{
    public NotifyContext Create()
    {
        return new NotifyContext
        (
            new WhatsappNotify { Phone = "01772454194" },
            new WhatsappNotify { Phone = "01772454194" },
            null
        );
    }
}


// ==========================================
// CLIENT CODE
// ==========================================

class Program
{
    public static void Main()
    {

        // Select the Email Factory.
        // The Factory handles the internal object creation process.

        INotificationContextCreator emailCreator = new EmailNotificationContextCreator();
        NotifyContext emailContext = emailCreator.Create();


        // Select the SMS Factory.

        INotificationContextCreator SMSCreator = new SMSNotificationContextCreator();
        NotifyContext SMSContext = SMSCreator.Create();


        // Select the Push Factory.

        INotificationContextCreator pushCreator = new PushNotificationContextCreator();
        NotifyContext pushContext = pushCreator.Create();


        // Select the Whatsapp Factory.

        INotificationContextCreator WhatsappCreator = new WhatsappNotificationContextCreator();
        NotifyContext WhatsappContext = WhatsappCreator.Create();


        // Execute notification operations.
        // Each notification uses the same Singleton Logger instance.
        // The Logger is created only when the first Log() method is called.

        emailContext.Process();
        SMSContext.Process();
        pushContext.Process();
        WhatsappContext.Process();

    }
}