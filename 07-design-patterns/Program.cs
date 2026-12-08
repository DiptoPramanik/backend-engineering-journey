```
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
```