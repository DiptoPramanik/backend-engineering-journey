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