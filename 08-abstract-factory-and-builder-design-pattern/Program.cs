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
