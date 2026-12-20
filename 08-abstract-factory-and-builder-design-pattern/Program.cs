//Abstract Factory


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
        // Creates three EmailNotify objects and passes them
        // to NotifyContext through its constructor.
        //
        // NOTE:
        // If object creation requires complex operations such as
        // database access, configuration loading, or initialization,
        // this method can become complicated.
        //
        // In that situation, a separate Factory can handle
        // the complex object creation logic.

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
*/
/*
//Abstract Factory method -> Implementation
using System;
using System.Collections.Generic;


// Abstract Factory Design Pattern
// Provides an interface for creating a family of related objects
// without specifying their concrete classes.


// Product Interfaces
// These interfaces define the operations that each notification component must implement.
// Each notification type can provide its own implementation.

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


// Concrete Product: Email Notification
// Implements all three notification operations: Send, Log, and Save.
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


// Concrete Product: SMS Notification
// Provides SMS-specific implementations of Send, Log, and Save.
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


// Concrete Product: Push Notification
// Implements ISend and ILog.
// It does not implement ISave because Push Notification
// does not require database saving in this example.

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


// Concrete Product: WhatsApp Notification
// Implements sending and logging operations.
// It does not provide a database-saving operation.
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


// Context Class
// NotifyContext receives notification objects through its constructor.
// It does not need to know whether the objects are Email, SMS,
// Push, or WhatsApp implementations.
//
// This is possible because it depends on interfaces (abstractions),
// not on concrete notification classes.

public class NotifyContext
{
    public ISend send { get; set; }
    public ILog log { get; set; }
    public ISave save { get; set; }

    // Constructor Injection:
    // Receives the required notification components from outside.
    public NotifyContext(ISend send, ILog log, ISave save)
    {
        this.send = send;
        this.log = log;
        this.save = save;
    }

    // Executes the notification workflow.
    // First sends the notification, then logs it.
    // Database saving is optional because some notification types
    // do not support the ISave interface.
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


// Abstract Factory Interface
// Defines a common contract for creating a family of related products.
//
// Every concrete notification factory must provide methods
// to create Send, Log, and Save components.
//
// The return types are interfaces rather than concrete classes.
// This allows different factories to return different implementations.

public interface INotificationFactory
{
    public ISend CreateSend();
    public ILog CreateLog();
    public ISave CreateSave();
}


// Concrete Factory: Email
// Responsible for creating a family of Email notification objects.
//
// All returned objects belong to the Email notification family.

public class EmailNotificationFactory : INotificationFactory
{
    public ISend CreateSend()
    {
        return new EmailNotify { Email = "test@example.com" };
    }

    public ILog CreateLog()
    {
        return new EmailNotify { Email = "test@example.com" };
    }

    public ISave CreateSave()
    {
        return new EmailNotify { Email = "test@example.com" };
    }
}


// Concrete Factory: SMS
// Responsible for creating SMS-related notification objects.
// It creates the Send, Log, and Save components for SMS.

public class SMSNotificationFactory : INotificationFactory
{
    public ISend CreateSend()
    {
        return new SMSNotify { Phone = "01772454194" };
    }

    public ILog CreateLog()
    {
        return new SMSNotify { Phone = "01772454194" };
    }

    public ISave CreateSave()
    {
        return new SMSNotify { Phone = "01772454194" };
    }
}


// Concrete Factory: Push Notification
// Creates Push notification components.
//
// Push supports Send and Log but does not support Save.
// Therefore, CreateSave() returns null.

public class PushNotificationFactory : INotificationFactory
{
    public ISend CreateSend()
    {
        return new PushNotify { Token = "38737374397" };
    }

    public ILog CreateLog()
    {
        return new PushNotify { Token = "38737374397" };
    }

    public ISave CreateSave()
    {
        return null;
    }
}


// Concrete Factory: WhatsApp
// Creates WhatsApp notification components.
// WhatsApp supports Send and Log but does not support Save.

public class WhatsappNotificationFactory : INotificationFactory
{
    public ISend CreateSend()
    {
        return new WhatsappNotify { Phone = "01772454194" };
    }

    public ILog CreateLog()
    {
        return new WhatsappNotify { Phone = "01772454194" };
    }

    public ISave CreateSave()
    {
        return null;
    }
}



// Notification Context Creator Interface
// Defines a common method for creating a NotifyContext.
//
// Its implementations decide which concrete factory to use
// and how to construct the final NotifyContext.

public interface INotificationContextCreator
{
    public NotifyContext Create();
}


// Email Context Creator
// Responsible for creating a complete Email NotifyContext.
//
// Step 1: Creates the EmailNotificationFactory.
// Step 2: Requests Send, Log, and Save objects from that factory.
// Step 3: Injects those objects into NotifyContext.
// Step 4: Returns the fully configured context.

public class EmailNotificationContextCreator : INotificationContextCreator
{
    public NotifyContext Create()
    {
        INotificationFactory factory = new EmailNotificationFactory();

        return new NotifyContext
        (
           factory.CreateSend(),
           factory.CreateLog(),
           factory.CreateSave()
        );
    }
}



// SMS Context Creator
// Follows the same creation process as Email,
// but uses SMSNotificationFactory instead.
//
// The creation logic remains consistent,
// while the concrete product family changes.

public class SMSNotificationContextCreator : INotificationContextCreator
{
    public NotifyContext Create()
    {
        INotificationFactory factory = new SMSNotificationFactory();
        return new NotifyContext
        (
            factory.CreateSend(),
            factory.CreateLog(),
            factory.CreateSave()
        );
    }
}



// Push Context Creator
// Uses PushNotificationFactory to create the Push notification family.
//
// Since Push does not support database saving,
// CreateSave() returns null and NotifyContext handles it safely.

public class PushNotificationContextCreator : INotificationContextCreator
{
    public NotifyContext Create()
    {
        INotificationFactory factory = new PushNotificationFactory();
        return new NotifyContext
        (
            factory.CreateSend(),
            factory.CreateLog(),
            factory.CreateSave()
        );
    }
}



// WhatsApp Context Creator
// Uses WhatsappNotificationFactory to create WhatsApp notification objects.
// It follows the same context creation structure as the other creators.

public class WhatsappNotificationContextCreator : INotificationContextCreator
{
    public NotifyContext Create()
    {
        INotificationFactory factory = new WhatsappNotificationFactory();
        return new NotifyContext
        (
            factory.CreateSend(),
            factory.CreateLog(),
            factory.CreateSave()
        );
    }
}



// Main Program
// Demonstrates how different notification contexts are created
// and processed without directly creating concrete notification objects.
//
// The Main method depends on INotificationContextCreator,
// while each concrete creator handles the actual factory selection.

class Program
{
    public static void Main()
    {

        // Create Email notification context.
        INotificationContextCreator emailCreator = new EmailNotificationContextCreator();
        NotifyContext emailContext = emailCreator.Create();

        // Create SMS notification context.
        INotificationContextCreator SMSCreator = new SMSNotificationContextCreator();
        NotifyContext SMSContext = SMSCreator.Create();

        // Create Push notification context.
        INotificationContextCreator pushCreator = new PushNotificationContextCreator();
        NotifyContext pushContext = pushCreator.Create();

        // Create WhatsApp notification context.
        INotificationContextCreator WhatsappCreator = new WhatsappNotificationContextCreator();
        NotifyContext WhatsappContext = WhatsappCreator.Create();

        // Execute the notification workflow for each context.
        // Each context uses its own family of notification objects.

        emailContext.Process();
        SMSContext.Process();
        pushContext.Process();
        WhatsappContext.Process();
    }
}
*/
/*
//Builder -> Implementation


using System;
using System.Collections.Generic;

public class HttpRequest
{
    public string Method;
    public string Uri;
    public IDictionary<string, string> Headers = new Dictionary<string, string>();
    public string Body;

    // Problem: Passing multiple arguments to a constructor can be confusing.
    // We must remember the correct order of parameters when creating an object.
    // Passing arguments in the wrong order may assign incorrect values.
    public HttpRequest(string method, string uri, IDictionary<string, string> headers, string body)
    {
        Method = method;
        Uri = uri;
        Headers = headers;
        Body = body;
    }
}

class Program
{
    public static void Main()
    {
        HttpRequest request = new HttpRequest(
            "GET",
            "/getdata",
            new Dictionary<string, string>
            {
                { "Accept", "application/json" },
                { "Authorization", "Bearer token123" }
            },
            ""
        );

        Console.WriteLine("Method: " + request.Method);
        Console.WriteLine("Uri: " + request.Uri);
        Console.WriteLine("Body: " + request.Body);

        Console.WriteLine("Request Headers:");

        foreach (var header in request.Headers)
        {
            Console.WriteLine(header.Key + ": " + header.Value);
        }
    }
}
*/
/*
// Builder -> Implementation

using System;
using System.Collections.Generic;

// Product class: Represents the complex object that we want to create.
public class HttpRequest
{
    // These fields store the basic properties of an HTTP request.
    public string Method;
    public string Uri;

    // Dictionary stores HTTP headers as Key-Value pairs.
    public IDictionary<string, string> Headers = new Dictionary<string, string>();

    // Stores the request body.
    public string Body;

    // Sends the request information (here, we only display it).
    public void Send()
    {
        Console.WriteLine("Sending request............");
        Console.WriteLine("Method: " + Method);
        Console.WriteLine("Uri: " + Uri);

        // Display all headers using foreach.
        foreach (var header in Headers)
        {
            // Key represents the header name, and Value represents its value.
            Console.WriteLine(header.Key + ": " + header.Value);
        }

        Console.WriteLine("Body: " + Body);
    }
}

// Builder class: Responsible for constructing the HttpRequest object step by step.
public class HttpRequestBuilder
{
    // Creates an HttpRequest object that will be configured by the builder.
    private HttpRequest request = new HttpRequest();

    // Sets the HTTP method (GET, POST, PUT, DELETE, etc.).
    public HttpRequestBuilder SetMethod(string method)
    {
        request.Method = method;

        // Returns the current builder object to support method chaining.
        return this;
    }

    // Sets the request URL.
    public HttpRequestBuilder SetUri(string uri)
    {
        request.Uri = uri;

        // Returns the current builder object to support method chaining.
        return this;
    }

    // Adds a header to the HTTP request.
    public HttpRequestBuilder AddHeader(string Key, string value)
    {
        request.Headers.Add(Key, value);

        // Returns the current builder object to support method chaining.
        return this;
    }

    // Sets the request body.
    public HttpRequestBuilder SetBody(string body)
    {
        request.Body = body;

        // Returns the current builder object to support method chaining.
        return this;
    }

    // Finalizes the construction process and returns the HttpRequest object.
    public HttpRequest Build()
    {
        return request;
    }
}

// Client class: Uses the builder to create and configure an HttpRequest object.
class Program
{
    public static void Main()
    {
        // Create a new builder object.
        HttpRequestBuilder builder = new HttpRequestBuilder();

        // Configure the HttpRequest object step by step.
        builder.SetMethod("POST");
        builder.SetUri("http://example.com");
        builder.AddHeader("Content-Type", "application/json");
        builder.SetBody("{\"key\":\"value\"}");

        // Build() returns the fully configured HttpRequest object.
        HttpRequest request = builder.Build();

        // Use the constructed HttpRequest object.
        request.Send();
    }
}
*/
/*
// Builder -> Implementation (Method Chaining)

using System;
using System.Collections.Generic;

// Product class: Represents the object that we want to build.
public class HttpRequest
{
    // Stores the HTTP request method, URL, headers, and body.
    public string Method;
    public string Uri;
    public IDictionary<string, string> Headers = new Dictionary<string, string>();
    public string Body;

    // Displays the constructed HTTP request information.
    public void Send()
    {
        Console.WriteLine("Sending request............");
        Console.WriteLine("Method: " + Method);
        Console.WriteLine("Uri: " + Uri);

        // Iterate through the dictionary to display all HTTP headers.
        foreach (var header in Headers)
        {
            // Key represents the header name, and Value represents its value.
            Console.WriteLine(header.Key + ": " + header.Value);
        }

        Console.WriteLine("Body: " + Body);
    }
   
}

// Builder class: Builds the HttpRequest object step by step.
public class HttpRequestBuilder
{
    // Creates an HttpRequest object that will be configured by the builder.
    private HttpRequest request = new HttpRequest();

    // Sets the HTTP request method (GET, POST, PUT, DELETE, etc.).
    public HttpRequestBuilder SetMethod(string method)
    {
        request.Method = method;

        // Returns the current builder instance to enable method chaining.
        return this;
    }

    // Sets the URL of the HTTP request.
    public HttpRequestBuilder SetUri(string uri)
    {
        request.Uri = uri;

        // Returns the same builder instance for the next method call.
        return this;
    }

    // Adds a header to the HTTP request.
    public HttpRequestBuilder AddHeader(string Key, string value)
    {
        request.Headers.Add(Key, value);

        // Returns the same builder instance to continue method chaining.
        return this;
    }

    // Sets the body of the HTTP request.
    public HttpRequestBuilder SetBody(string body)
    {
        request.Body = body;

        // Returns the same builder instance for the next configuration.
        return this;
    }

    // Completes the building process and returns the configured HttpRequest object.
    public HttpRequest Build()
    {
        return request;
    }
}

// Client class: Uses the builder to construct an HttpRequest object.
class Program
{
    public static void Main()
    {
        // Create a builder, configure the request, and build the final object.
        // Method chaining allows multiple builder methods to be called in a single statement.
        HttpRequest request = new HttpRequestBuilder()
        .SetMethod("POST")
        .SetUri("http://example.com")
        .AddHeader("Content-Type", "application/json")
        .SetBody("{\"key\":\"value\"}")
        .Build();

        // Use the final constructed HttpRequest object.
        request.Send();
    }
}
*/

// Singleton Design Pattern + ISP + Abstract Factory Design Pattern
// + Builder Design Pattern + Factory Method-style Creator


using System;
using System.Collections.Generic;


// Singleton Design Pattern
// Logger provides a single shared instance for the entire application.

public interface ILogger {
    public void Log(string message);
}

public class Logger : ILogger {

    // Private constructor prevents creating Logger objects from outside this class.
    private Logger() {}

    // Static variable stores the single Logger instance.
    private static Logger _instance = null;

    // Lock object prevents multiple threads from creating instances simultaneously.
    private static readonly object _lock = new object();

    public static Logger GetInstance() {

        // First check: Avoid unnecessary locking if an instance already exists.
        if (_instance == null) {

            // Only one thread can enter this critical section at a time.
            lock (_lock) {

                // Second check: Another thread might have created the instance
                // while the current thread was waiting for the lock.
                if (_instance == null) {

                    // Creating the Logger instance only once.
                    _instance = new Logger();
                }
            }
        }

        // Returning the existing Logger instance.
        return _instance;
    }

    // Writes a log message to the console.
    public void Log(string message) {
        Console.WriteLine("This is from log - {0}",message);
    }
}


// Interface Segregation Principle (ISP)
// Separating notification responsibilities into smaller interfaces.
// A class only implements the functionalities it actually needs.

public interface ISend {
    public void Send();
}

public interface ILog {
    public void Log();
}

public interface ISave {
    public void Save();
}


// EmailNotify implements all three notification responsibilities.
public class EmailNotify : ISend, ILog, ISave {
    public string Email { get; set; }

    // Sends an email notification.
    public void Send() {
        Console.WriteLine("Sending email to " + Email);
    }

    // Uses the Singleton Logger instance to log email information.
    public void Log() {
        ILogger logger = Logger.GetInstance();
        logger.Log("Logging email to " + Email);
    }

    // Saves email-related information.
    public void Save() {
        Console.WriteLine("Saving db to " + Email);
    }
}


// SMS notification supports Send, Log, and Save operations.
public class SMSNotify : ISend, ILog, ISave {
    public string Phone { get; set; }

    // Sends an SMS notification.
    public void Send() {
        Console.WriteLine("Sending SMS to " + Phone);
    }

    // Logs SMS notification information using the Singleton Logger.
    public void Log() {
        ILogger logger = Logger.GetInstance();
        logger.Log("Logging SMS to " + Phone);
    }

    // Saves SMS-related information.
    public void Save() {
        Console.WriteLine("Saving db to " + Phone);
    }
}


// Push notification does not support the Save operation.
// It implements only the interfaces it needs (ISP).
public class PushNotify : ISend, ILog {
    public string Token { get; set; }

    // Sends a push notification.
    public void Send() {
        Console.WriteLine("Sending Push to " + Token);
    }

    // Logs push notification information.
    public void Log() {
        ILogger logger = Logger.GetInstance();
        logger.Log("Logging Push to " + Token);
    }
}


// WhatsApp notification also supports only Send and Log operations.
public class WhatsappNotify : ISend, ILog {
    public string Phone { get; set; }

    // Sends a WhatsApp notification.
    public void Send() {
        Console.WriteLine("Sending Whatsapp to " + Phone);
    }

    // Logs WhatsApp notification information.
    public void Log() {
        ILogger logger = Logger.GetInstance();
        logger.Log("Logging Whatsapp to " + Phone);
    }
}


// Notification Context
// Holds the notification components and coordinates their execution.
public class NotifyContext {

    // Stores the notification sender.
    public ISend send { get; set; }

    // Stores the notification logger.
    public ILog log { get; set; }

    // Stores the optional notification saver.
    public ISave save { get; set; }

    // Constructor receives all required notification components.
    public NotifyContext(ISend send, ILog log, ISave save) {
        this.send = send;
        this.log = log;
        this.save = save;
    }

    // Executes the notification workflow.
    public void Process() {

        // First, send the notification.
        send.Send();

        // Then, log the notification information.
        log.Log();

        // Save the information only if a Save component is available.
        // Push and WhatsApp notifications do not support this operation.
        if(save != null) {
            save.Save();
        }
    }
}


// Abstract Factory Design Pattern
// Defines a common contract for creating a family of related notification objects.
public interface INotificationFactory {

    // Creates a notification sender.
    ISend CreateSender();

    // Creates a notification logger.
    ILog CreateLogger();

    // Creates a notification saver.
    ISave CreateSaver();
}


// Concrete Factory: Creates Email-related notification components.
public class EmailFactory : INotificationFactory {

    // Creates and configures an Email sender object.
    public ISend CreateSender() {
        return new EmailNotify { Email = "test@test.com" };
    }

    // Creates and configures an Email logger object.
    public ILog CreateLogger() {
        return new EmailNotify { Email = "test@test.com" };
    }

    // Creates and configures an Email saver object.
    public ISave CreateSaver() {
        return new EmailNotify { Email = "test@test.com" };
    }
}


// Concrete Factory: Creates SMS-related notification components.
public class SMSFactory : INotificationFactory {

    // Creates and configures an SMS sender object.
    public ISend CreateSender() {
        return new SMSNotify { Phone = "123456789" };
    }

    // Creates and configures an SMS logger object.
    public ILog CreateLogger() {
        return new SMSNotify { Phone = "123456789" };
    }

    // Creates and configures an SMS saver object.
    public ISave CreateSaver() {
        return new SMSNotify { Phone = "123456789" };
    }
}


// Concrete Factory: Creates Push-related notification components.
public class PushFactory : INotificationFactory {

    // Creates and configures a Push sender object.
    public ISend CreateSender() {
        return new PushNotify { Token = "123456789" };
    }

    // Creates and configures a Push logger object.
    public ILog CreateLogger() {
        return new PushNotify { Token = "123456789" };
    }

    // Push notification does not support saving.
    // Returning null indicates that no saver component is available.
    public ISave CreateSaver() {
        return null; // Not supported
    }
}


// Concrete Factory: Creates WhatsApp-related notification components.
public class WhatsappFactory : INotificationFactory {

    // Creates and configures a WhatsApp sender object.
    public ISend CreateSender() {
        return new WhatsappNotify { Phone = "123456789" };
    }

    // Creates and configures a WhatsApp logger object.
    public ILog CreateLogger() {
        return new WhatsappNotify { Phone = "123456789" };
    }

    // WhatsApp notification does not support saving.
    public ISave CreateSaver() {
        return null;
    }
}


// Builder Design Pattern
// Defines the steps required to construct a NotifyContext object.
public interface INotificationContextBuilder
{
    // Sets the notification sender.
    NotificationContextBuilder SetSender(ISend sender);

    // Sets the notification logger.
    NotificationContextBuilder SetLogger(ILog logger);

    // Sets the optional notification saver.
    NotificationContextBuilder SetSaver(ISave saver);

    // Builds and returns the final NotifyContext object.
    public NotifyContext Build();
}


// Concrete Builder: Responsible for constructing NotifyContext.
public class NotificationContextBuilder : INotificationContextBuilder {

    // Temporary storage for the components during the building process.
    private ISend _sender = null;
    private ILog _logger = null;
    private ISave _saver = null;

    // Stores the sender and returns the current Builder object.
    // Returning 'this' enables method chaining.
    public NotificationContextBuilder SetSender(ISend sender) {
        _sender = sender;
        return this;
    }

    // Stores the logger and returns the current Builder object.
    public NotificationContextBuilder SetLogger(ILog logger) {
        _logger = logger;
        return this;
    }

    // Stores the saver and returns the current Builder object.
    // The saver can be null for unsupported notification types.
    public NotificationContextBuilder SetSaver(ISave saver) {
        _saver = saver;
        return this;
    }

    // Creates the final NotifyContext using the configured components.
    public NotifyContext Build() {
        return new NotifyContext(_sender, _logger, _saver);
    }
}


// Factory Method-style Creator
// Defines a common contract for creating notification contexts.
public interface INotificationContextCreator {
    public NotifyContext Create();
}


// Concrete Creator: Creates an Email notification context.
public class EmailNotificationContextCreator : INotificationContextCreator {
    
    public NotifyContext Create() {

        // Selecting the Email factory to create Email-related components.
        INotificationFactory factory = new EmailFactory();

        // Using the Builder to assemble the Email notification context.
        // Each factory method creates the required Email component.
        // Build() combines all components into a NotifyContext object.
        NotifyContext notificationContext = new NotificationContextBuilder().
            SetSender(factory.CreateSender()).
            SetLogger(factory.CreateLogger()).
            SetSaver(factory.CreateSaver()).
            Build();

        // Returning the fully constructed Email notification context.
        return notificationContext;
    }
}


// Concrete Creator: Creates an SMS notification context.
public class SMSNotificationContextCreator : INotificationContextCreator {
    public NotifyContext Create() {

        // Selecting the SMS factory.
        INotificationFactory factory = new SMSFactory();

        // Creating and configuring the SMS notification context using Builder.
        INotificationContextBuilder notificationContextBuilder  = new NotificationContextBuilder().
            SetSender(factory.CreateSender()).
            SetLogger(factory.CreateLogger()).
            SetSaver(factory.CreateSaver());

        // Building and returning the SMS notification context.
        return notificationContextBuilder.Build();
    }
}


// Concrete Creator: Creates a Push notification context.
public class PushNotificationContextCreator : INotificationContextCreator {
    public NotifyContext Create() {

        // Selecting the Push factory.
        INotificationFactory factory = new PushFactory();

        // Creating the Push sender and logger.
        // CreateSaver() returns null because Push does not support saving.
        INotificationContextBuilder notificationContextBuilder  = new NotificationContextBuilder().
            SetSender(factory.CreateSender()).
            SetLogger(factory.CreateLogger()).
            SetSaver(factory.CreateSaver());

        // Building and returning the Push notification context.
        return notificationContextBuilder.Build();
    }
}


// Concrete Creator: Creates a WhatsApp notification context.
public class WhatsappNotificationContextCreator : INotificationContextCreator {
    public NotifyContext Create() {

        // Selecting the WhatsApp factory.
        INotificationFactory factory = new WhatsappFactory();

        // Creating the WhatsApp sender and logger.
        // The saver will be null because WhatsApp does not support saving.
        INotificationContextBuilder notificationContextBuilder  = new NotificationContextBuilder().
            SetSender(factory.CreateSender()).
            SetLogger(factory.CreateLogger()).
            SetSaver(factory.CreateSaver());

        // Building and returning the WhatsApp notification context.
        return notificationContextBuilder.Build();
    }
}


// Client Code
class Program {
    public static void Main () {

        // Creating the Email context creator through its interface.
        INotificationContextCreator emailCreator = new EmailNotificationContextCreator();

        // Creating the complete Email notification context.
        NotifyContext emailContext = emailCreator.Create();


        // Creating the SMS context creator.
        INotificationContextCreator smsCreator = new SMSNotificationContextCreator();

        // Creating the complete SMS notification context.
        NotifyContext smsContext = smsCreator.Create();


        // Creating the Push context creator.
        INotificationContextCreator pushCreator = new PushNotificationContextCreator();

        // Creating the complete Push notification context.
        NotifyContext pushContext = pushCreator.Create();


        // Creating the WhatsApp context creator.
        INotificationContextCreator whatsappCreator = new WhatsappNotificationContextCreator();

        // Creating the complete WhatsApp notification context.
        NotifyContext whatsappContext = whatsappCreator.Create();


        // Executing the notification workflows.
        // Each context uses its own sender, logger, and optional saver.
        emailContext.Process();
        smsContext.Process();
        pushContext.Process();
        whatsappContext.Process();
    }
}
