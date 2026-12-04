//DRY
//KISS
//YAGNI
//SOLID
        //Single Responsibility Principle (SRP)
        //Open Closed Principle (OCP)
        //Liskov Substitution Principle (LSP)
        //Interface Segregation Principle (ISP)
        //Dependency Inversion Principle (DIP)

/*
//DRY --> Don't Repeat Yourself
// t is a software design principle that encourages avoiding code duplication by writing common logic once
// and reusing it through methods, classes, or inheritance. It improves code reusability and maintainability.
using System; 
public class Student 
{ 
    private string name;  
    private int age;  
    public Student(string name,int age)
    {
        this.name = name;
        this.age = age; 
    }
    public void ShowInfo() 
    { 
        Console.WriteLine("Name: " + name); 
        Console.WriteLine("Age: " + age);
    } 
} 

public class JIPCStudent : Student 
{
    public JIPCStudent(string name,int age) : base(name,age){}
    
    public void GiveQuiz()
    {
        Console.WriteLine("Give Quiz");
    }
}
public class CPStudent : Student
{
    public CPStudent(string name,int age) : base(name,age){}
    public void GiveContest()
    {
        Console.WriteLine("Give Contest");
    }
}
class Program 
{ 
    
    public static void Main() 
    { 
        JIPCStudent jipcStudent = new JIPCStudent("Dipto",27);
        jipcStudent.ShowInfo();
        jipcStudent.GiveQuiz();

        CPStudent cpStudent = new CPStudent("Pritom",27);
        cpStudent.ShowInfo();
        cpStudent.GiveContest();
        

    } 
}
*/
/*
//KISS --> Keep It Simple, Stupid
//It is a software design principle that encourages writing simple, clean, 
//and easy-to-understand code. It avoids unnecessary complexity by breaking complex logic into smaller, manageable methods.
using System;

public class PriceCalculator
{
    public double Price { get; set; }
    public double DiscountPercentage {get; set; }
    public double TaxPercentage {get; set; }


   

    /*
    public double Calculate()
    {
        //suppose Discount Logic 50 lines
        double discount = Price * DiscountPercentage / 100;

        //suppose Tax Logic 50 lines
        double tax = Price * TaxPercentage / 100;

        return Price - discount + tax;
    }
    */

    /*public double CalculateDiscount()
    {
        //suppose Discount Logic 50 lines
        double discount = Price * DiscountPercentage / 100;
        return discount;
    }

    public double CalculateTax()
    {
        //suppose Tax Logic 50 lines
        double tax = Price * TaxPercentage / 100;
        return tax;
    }


    public double Calculate()
    {
       double discount = CalculateDiscount();
       double tax = CalculateTax();

        return Price - discount + tax;
    }
    

}

class Program
{
    public static void Main()
    {
        PriceCalculator calculator = new PriceCalculator
        {
            Price = 1000,
            DiscountPercentage = 10,
            TaxPercentage = 5
        };

        Console.WriteLine(calculator.Calculate());
    }
}
*/
/*
//YAGNI --> You Aren't Gonna Need It
// It is a software design principle that says we should implement only the features that 
// are currently required, rather than adding unnecessary features based on future assumptions. 
// It helps reduce code complexity and improves maintainability.

using System;

// YAGNI: Implement only the functionality that is currently needed.

public class Student
{
    public string Name { get; set; }
    public int Age { get; set; }

    // Currently required functionality
    public void ShowInfo()
    {
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Age: " + Age);
    }

    
    // // Unnecessary features for now.
    // // We can implement them later when actually required.

    // public void GenerateCertificate() { }

    // public void SendEmail() { }

    // public void ExportToPDF() { }

    // public void GenerateIDCard() { }
    
}

class Program
{
    public static void Main()
    {
        Student student = new Student
        {
            Name = "Dipto",
            Age = 27
        };

        // Use only the currently required functionality.
        student.ShowInfo();
    }
}
*/

/*
using System;

// SOLID PRINCIPLES
// S - Single Responsibility Principle (SRP)
//
// Definition:
// A class should have only one responsibility
// and only one reason to change.
//
// Example:
// Instead of handling student management, course enrollment,
// payment, and notification in one class,
// we separate each responsibility into different classes.

// Responsible for Payment Management
public class Payment
{
    public void PayTuition()
    {
        Console.WriteLine("Tuition Paid");
    }
}

// Responsible for Email Notification
public class Notification
{
    public void EmailNotification()
    {
        Console.WriteLine("Email Sent");
    }
}

// Responsible for Course Enrollment
public class Course
{
    public void EnrollCourse()
    {
        Console.WriteLine("Course Enrolled");
    }
}

// Responsible for Student Management
public class Student
{
    public void ShowInfo()
    {
        Console.WriteLine("Student Information");
    }

    public void AddStudent()
    {
        Console.WriteLine("Student Added");
    }

    /*
    // These methods are commented out because
    // they belong to different responsibilities.

    public void EnrollCourse()
    {
        Console.WriteLine("Course Enrolled");
    }

    public void PayTuition()
    {
        Console.WriteLine("Tuition Paid");
    }

    public void EmailNotification()
    {
        Console.WriteLine("Email Sent");
    }
    */
//}

// Conclusion:
// Each class has a separate responsibility.
// Student       -> Student Management
// Course        -> Course Enrollment
// Payment       -> Payment Management
// Notification  -> Email Notification
//
// Benefits of SRP:
// 1. Improves code maintainability.
// 2. Makes code easier to understand and test.
// 3. Reduces the impact of changes.
// 4. Promotes clean and organized code.
/*
class Program
{
    public static void Main()
    {
        // Create Student object
        Student student = new Student();
        student.ShowInfo();
        student.AddStudent();

        // Create Course object
        Course course = new Course();
        course.EnrollCourse();

        // Create Payment object
        Payment payment = new Payment();
        payment.PayTuition();

        // Create Notification object
        Notification notification = new Notification();
        notification.EmailNotification();
    }
}
*/

/*
using System;

// ============================================================
// SOLID PRINCIPLES + DRY
// ============================================================
//
// DRY  = Don't Repeat Yourself
// SRP  = Single Responsibility Principle
// OCP  = Open/Closed Principle
// DIP  = Dependency Inversion Principle
//
// This example demonstrates DRY, SRP, OCP and DIP.
//
// ============================================================


// DIP + OCP:
// INotification is an abstraction (interface).
// Different notification classes implement this interface.
// New notification types can be added without modifying
// the existing NotificationContext class.

public interface INotification
{
    public void Send();
    public void Log();
    public void Save();
}


// SRP:
// EmailNotification is responsible for Email notification only.
//
// OCP:
// It implements the INotification abstraction.
// New notification types can be added without changing
// existing notification processing logic.

public class EmailNotification : INotification
{
    public void Send()
    {
        Console.WriteLine("Email Send");
    }

    public void Log()
    {
        Console.WriteLine("Email Log");
    }

    public void Save()
    {
        Console.WriteLine("Email Save");
    }
}


// SRP:
// SMSNotification is responsible for SMS notification only.
//
// OCP:
// It provides its own implementation of INotification.

public class SMSNotification : INotification
{
    public void Send()
    {
        Console.WriteLine("SMS Send");
    }

    public void Log()
    {
        Console.WriteLine("SMS Log");
    }

    public void Save()
    {
        Console.WriteLine("SMS Save");
    }
}


// SRP:
// whatsAppNotification is responsible for WhatsApp notification only.
//
// OCP:
// It implements the same abstraction without modifying
// NotificationContext.

public class whatsAppNotification : INotification
{
    public void Send()
    {
        Console.WriteLine("WhatsApp Send");
    }

    public void Log()
    {
        Console.WriteLine("WhatsApp Log");
    }

    public void Save()
    {
        Console.WriteLine("WhatsApp Save");
    }
}


// SRP:
// PushAppNotification is responsible for Push notification only.
//
// OCP:
// It can be used by NotificationContext through INotification.

public class PushAppNotification : INotification
{
    public void Send()
    {
        Console.WriteLine("Push Send");
    }

    public void Log()
    {
        Console.WriteLine("Push Log");
    }

    public void Save()
    {
        Console.WriteLine("Push Save");
    }
}


// DRY:
// Instead of repeating Send(), Log(), and Save()
// for every notification type in Main(),
// we created a common NotificationContext class.
//
// SRP:
// NotificationContext is responsible for processing notifications.
//
// DIP:
// NotificationContext depends on the INotification abstraction,
// not on concrete classes like EmailNotification or SMSNotification.
//
// Dependency Injection:
// The INotification dependency is provided through the constructor.
// This is called Constructor Injection.

public class NotificationContext
{
    private INotification _notification;

    public NotificationContext(INotification notification)
    {
        _notification = notification;
    }

    // DRY:
    // Common notification processing logic is written only once.
    //
    // OCP:
    // This method works with any class implementing INotification.
    // No modification is needed when a new notification type is added.
    //
    // DIP:
    // Method calls are made through the INotification abstraction.

    public void Process()
    {
        _notification.Send();
        _notification.Log();
        _notification.Save();
    }
}


class Program
{
    public static void Main()
    {
        // Without NotificationContext:
        // We would need to call Send(), Log(), and Save()
        // separately for every notification object.

        // INotification emailNotification = new EmailNotification();
        // emailNotification.Send();
        // emailNotification.Log();
        // emailNotification.Save();

        // INotification smsNotification = new SMSNotification();
        // smsNotification.Send();
        // smsNotification.Log();
        // smsNotification.Save();

        // INotification WhatsAppNotification = new whatsAppNotification();
        // WhatsAppNotification.Send();
        // WhatsAppNotification.Log();
        // WhatsAppNotification.Save();


        // Solving the DRY violation using a class named "NotificationContext".

        // Email Notification
        NotificationContext notificationContext =
            new NotificationContext(new EmailNotification());

        notificationContext.Process();


        // SMS Notification
        notificationContext =
            new NotificationContext(new SMSNotification());

        notificationContext.Process();


        // WhatsApp Notification
        notificationContext =
            new NotificationContext(new whatsAppNotification());

        notificationContext.Process();


        // Push Notification
        notificationContext =
            new NotificationContext(new PushAppNotification());

        notificationContext.Process();

    }
}


// ============================================================
// SUMMARY: PRINCIPLES USED IN THIS EXAMPLE
// ============================================================
//
// 1. DRY:
//    Common Send(), Log(), and Save() processing logic
//    is written once in NotificationContext.
//
// 2. SRP:
//    Each notification class handles its own notification type.
//    NotificationContext handles notification processing.
//
// 3. OCP:
//    New notification classes can be added by implementing
//    INotification without modifying NotificationContext.
//
// 4. DIP:
//    NotificationContext depends on the INotification interface
//    instead of depending on concrete notification classes.
//
// 5. DEPENDENCY INJECTION:
//    Notification dependency is provided through the constructor.
//
// ============================================================

*/
/*
using System;


public interface INotification
{
    public void Send();
    public void Log();
    public void Save();
}

// ============================================================
//                  EMAIL NOTIFICATION
// ============================================================
//
// EmailNotification implements the INotification interface.
// It provides its own implementation of Send(), Log(), and Save().

public class EmailNotification : INotification
{
    public void Send()
    {
        Console.WriteLine("Email Send");
    }

    public void Log()
    {
        Console.WriteLine("Email Log");
    }

    public void Save()
    {
        Console.WriteLine("Email Save");
    }
}

// ============================================================
//                  SMS NOTIFICATION
// ============================================================
//
// SMSNotification also implements INotification.
// It provides its own implementation of all three methods.

public class SMSNotification : INotification
{
    public void Send()
    {
        Console.WriteLine("SMS Send");
    }

    public void Log()
    {
        Console.WriteLine("SMS Log");
    }

    public void Save()
    {
        Console.WriteLine("SMS Save");
    }
}

// ============================================================
//                WHATSAPP NOTIFICATION
// ============================================================
//
// whatsAppNotification implements INotification.
// It provides its own implementation of all three methods.

public class whatsAppNotification : INotification
{
    public void Send()
    {
        Console.WriteLine("WhatsApp Send");
    }

    public void Log()
    {
        Console.WriteLine("WhatsApp Log");
    }

    public void Save()
    {
        Console.WriteLine("WhatsApp Save");
    }
}

// ============================================================
//                  PUSH APP NOTIFICATION
// ============================================================
//
// PushAppNotification implements INotification.
//
// ISP (Interface Segregation Principle) Violation:
//
// Suppose PushAppNotification does not need the Save() functionality.
// However, because INotification contains the Save() method,
// this class is still forced to implement it.
//
// We provide an empty implementation of Save() just to satisfy
// the interface contract.
//
// This violates ISP because a class should not be forced to
// implement methods that it does not need.
//
// If we completely remove the Save() method from this class,
// a compilation error will occur because INotification requires
// every implementing class to define all its methods.

public class PushAppNotification : INotification
{
    public void Send()
    {
        Console.WriteLine("Push Send");
    }

    public void Log()
    {
        Console.WriteLine("Push Log");
    }

    public void Save(){ } /// That violates the ISP 
    // and also If the discard the Save() method then get compilation error
}


public class NotificationContext
{
    private INotification _notification;

    public NotificationContext(INotification notification)
    {
        _notification = notification;
    }


    public void Process()
    {
        _notification.Send();
        _notification.Log();
        _notification.Save();
    }
}


class Program
{
    public static void Main()
    {

        // INotification emailNotification = new EmailNotification();
        // emailNotification.Send();
        // emailNotification.Log();
        // emailNotification.Save();

        // INotification smsNotification = new SMSNotification();
        // smsNotification.Send();
        // smsNotification.Log();
        // smsNotification.Save();

        // INotification WhatsAppNotification = new whatsAppNotification();
        // WhatsAppNotification.Send();
        // WhatsAppNotification.Log();
        // WhatsAppNotification.Save();



        
        NotificationContext notificationContext =
            new NotificationContext(new EmailNotification());

        notificationContext.Process();


        
        notificationContext =
            new NotificationContext(new SMSNotification());

        notificationContext.Process();


        
        notificationContext =
            new NotificationContext(new whatsAppNotification());

        notificationContext.Process();


        
        notificationContext =
            new NotificationContext(new PushAppNotification());

        notificationContext.Process();

    }
}
*/
/*
using System;

// DRY (Don't Repeat Yourself)
// Common notification processing logic is written once
// inside NotificationContext and reused for different notification types.

// ISP (Interface Segregation Principle)
// Instead of creating one large interface containing all methods,
// we divide it into smaller interfaces.
// A class only implements the interfaces it actually needs.


// public interface INotification
// {
//     public void Send();
//     public void Log();
//     public void Save();
// }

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


// SRP (Single Responsibility Principle)
// EmailNotification is responsible for email notifications only.
// It implements Send, Log, and Save functionalities for email.

public class EmailNotification : ISend, ILog, ISave
{
    public void Send()
    {
        Console.WriteLine("Email Send");
    }

    public void Log()
    {
        Console.WriteLine("Email Log");
    }

    public void Save()
    {
        Console.WriteLine("Email Save");
    }
}


// SRP (Single Responsibility Principle)
// SMSNotification is responsible for SMS notifications only.

public class SMSNotification : ISend, ILog, ISave
{
    public void Send()
    {
        Console.WriteLine("SMS Send");
    }

    public void Log()
    {
        Console.WriteLine("SMS Log");
    }

    public void Save()
    {
        Console.WriteLine("SMS Save");
    }
}


// SRP (Single Responsibility Principle)
// whatsAppNotification is responsible for WhatsApp notifications only.

public class whatsAppNotification : ISend, ILog, ISave
{
    public void Send()
    {
        Console.WriteLine("WhatsApp Send");
    }

    public void Log()
    {
        Console.WriteLine("WhatsApp Log");
    }

    public void Save()
    {
        Console.WriteLine("WhatsApp Save");
    }
}


// ISP (Interface Segregation Principle)
// PushAppNotification only needs ISend and ILog.
// It does not need ISave, so it is not forced to implement Save().
// This avoids unnecessary method implementation.

public class PushAppNotification : ISend, ILog
{
    public void Send()
    {
        Console.WriteLine("Push Send");
    }

    public void Log()
    {
        Console.WriteLine("Push Log");
    }


}


// SRP (Single Responsibility Principle)
// NotificationContext is responsible for coordinating
// the notification processing operation.
//
// DIP (Dependency Inversion Principle)
// NotificationContext depends on abstractions (ISend, ILog, ISave)
// instead of depending directly on concrete notification classes.
//
// Constructor Dependency Injection
// Dependencies are provided through the constructor.
//
// OCP (Open/Closed Principle)
// New notification types can be added by implementing the required
// interfaces without modifying the existing NotificationContext.
//
// KISS (Keep It Simple, Stupid)
// Separate interfaces and a simple Process() method
// make the code easier to understand and maintain.

public class NotificationContext
{
    private ISend _send {get; set; }
    private ILog _log {get; set; }
    private ISave _save {get; set; }

    public NotificationContext(ISend send, ILog log, ISave save)
    {
        _send = send;
        _log = log;
        _save = save; 
    }


    public void Process()
    {
        // DRY: Common notification processing logic is written once.
        // KISS: Simple and clear method execution.

        _send.Send();
        _log.Log();

        // ISP: Save is optional.
        // If the notification supports ISave, Save() will execute.
        // Otherwise, the Save() operation will be skipped.

        if(_save != null)
        {
            _save.Save();
        }  
    }
}


// OCP (Open/Closed Principle)
// The same NotificationContext can process different notification types
// without changing its existing Process() method.
//
// DIP (Dependency Inversion Principle)
// Concrete notification objects are supplied from Main()
// through constructor injection.
//
// DRY: The same Process() method is reused for all notification types.

class Program
{
    public static void Main()
    {
        // Email notification
        NotificationContext emailNotifyContext = new NotificationContext(

            new EmailNotification(),
            new EmailNotification(),
            new EmailNotification()
        );
        emailNotifyContext.Process();


        // SMS notification
        NotificationContext smsNotifyContext = new NotificationContext(

            new SMSNotification(),
            new SMSNotification(),
            new SMSNotification()
        );
        smsNotifyContext.Process();      

        // WhatsApp notification
        NotificationContext WhatsAppNotifyContext = new NotificationContext(

            new whatsAppNotification(),
            new whatsAppNotification(),
            new whatsAppNotification()
        );
        WhatsAppNotifyContext.Process();

        // Push notification
        // PushAppNotification only supports ISend and ILog.
        // Therefore, null is passed for the optional ISave dependency.

         NotificationContext PushNotifyContext = new NotificationContext(

            new PushAppNotification(),
            new PushAppNotification(),
            null
        );
        PushNotifyContext.Process();

    }
}
*/
/*
// D - Dependency Inversion 

using System;

public class Student
{
    public string Name {get; set; }
    public string Email {get; set; }
    public string Phone {get; set; }
}

public class StudentRepository
{
    public void AddStudent (Student student)
    {
        Console.WriteLine($"Student {student.Name} added.");
    }
}

public class StudentService
{
    private StudentRepository _studentRepository;

    public StudentService (StudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    public void AddStudent (Student student)
    {
        _studentRepository.AddStudent(student);
    }
}

class Program
{
    public static void Main()
    {
        StudentRepository studentRepository = new StudentRepository();
        StudentService studentService = new StudentService(studentRepository);
        Student student = new Student
        {
            Name = "Dipto",
            Email = "dipto2002134@gmail.com",
            Phone = "01772454194"
        };
        studentService.AddStudent(student);


    }
}
*/
/*
//DIP


using System;

// ======================================================
//                  STUDENT MODEL
// ======================================================

// The Student class stores information about a student.
public class Student
{
    public string Name {get; set; }
    public string Email {get; set; }
    public string Phone {get; set; }
}

// ======================================================
//              REPOSITORY ABSTRACTION
// ======================================================

// IStudentRepository is an interface.
// It defines a contract that any implementing Repository
// class must provide an AddStudent() method.
//
// DIP: We depend on an abstraction instead of a
// specific Repository implementation.
public interface IStudentRepository
{
    public void AddStudent (Student student);
}

// ======================================================
//                  REPOSITORY LAYER
// ======================================================

// StudentRepository implements the IStudentRepository interface.
// Its responsibility is to handle student data storage.
//
// In a real application, this class would contain database
// operations such as INSERT, UPDATE, DELETE, and SELECT.
// Here, we only display a message in the console.
public class StudentRepository : IStudentRepository
{
    public void AddStudent (Student student)
    {
        Console.WriteLine($"Student {student.Name} added.");
    }
}

// ======================================================
//                SERVICE ABSTRACTION
// ======================================================

// IStudentService is an interface for the Service Layer.
// It defines a contract that the StudentService class must follow.
//
// Other classes can also implement this interface
// with different service implementations.
public interface IStudentService
{
    public void AddStudent (Student student); 
}

// ======================================================
//                    SERVICE LAYER
// ======================================================

// StudentService implements the IStudentService interface.
// Its responsibility is to handle student-related business logic.
public class StudentService : IStudentService
{
    // DIP:
    // Instead of depending directly on StudentRepository,
    // StudentService depends on the IStudentRepository abstraction.
    //
    // This reduces tight coupling between the two classes.
    private IStudentRepository _studentRepository;

    // Constructor Dependency Injection:
    // The IStudentRepository dependency is provided through
    // the constructor from outside the class.
    public StudentService (IStudentRepository studentRepository)
    {
        // Store the injected Repository object in the private field.
        _studentRepository = studentRepository;
    }

    // Service method for adding a student.
    // Business validation or other business rules
    // can be implemented here.
    public void AddStudent (Student student)
    {
        // The Service Layer does not directly perform database operations.
        // It delegates the data storage responsibility to the Repository.
        _studentRepository.AddStudent(student);
    }
}

// ======================================================
//                      MAIN METHOD
// ======================================================

class Program
{
    public static void Main()
    {
        // Create an object of StudentRepository.
        // Use the IStudentRepository interface as the reference type.
        IStudentRepository studentRepository = new StudentRepository();

        // Inject the Repository object into StudentService
        // through Constructor Dependency Injection.
        //
        // IStudentService is used as the reference type
        // instead of depending directly on StudentService.
        IStudentService studentService = new StudentService(studentRepository);

        // Create a Student object and assign values
        // to its properties using an object initializer.
        Student student = new Student
        {
            Name = "Dipto",
            Email = "dipto2002134@gmail.com",
            Phone = "01772454194"
        };

        // Call the AddStudent() method from the Service Layer.
        // The Service delegates the request to the Repository.
        studentService.AddStudent(student);
    }
}
*/
/*
// DIP - Dependency Inversion Principle
// DIP reduces tight coupling between the Service and Repository layers.
//It makes the application flexible, maintainable, and testable by allowing different Repository implementations without changing the business logic.
using System;


public class Student
{
    public string Name {get; set; }
    public string Email {get; set; }
    public string Phone {get; set; }
    public string Id {get; set; }
}


// Abstraction: Defines a common contract for all Student Repository implementations.
// Any Repository class implementing this interface must provide these methods.
//
// DIP Benefit:
// StudentService does not need to know which database or Repository implementation
// will perform these operations.
public interface IStudentRepository
{
    public void AddStudent (Student student);
    public void UpdateStudent (Student student);
    public void DeleteStudent (int id);
}


// Concrete Repository Implementation.
// Responsible for handling student data operations.
//
// This class implements IStudentRepository.
// In a real application, these methods could perform database operations.
//
// DIP Benefit:
// We can create another Repository implementation (e.g., SqlStudentRepository
// or MongoStudentRepository) without changing the StudentService class.
public class StudentRepository : IStudentRepository
{
    public void AddStudent (Student student)
    {
        Console.WriteLine($"Student {student.Name} added.");
    }

    public void UpdateStudent (Student student)
    {
        Console.WriteLine($"Student {student.Name} updated.");
    }

    public void DeleteStudent (int id)
    {
        Console.WriteLine($"Student {id} deleted.");
    }
}


// Service Abstraction.
// Defines the operations that the Student Service must provide.
//
// This allows other classes to depend on IStudentService
// instead of depending directly on the StudentService implementation.
public interface IStudentService
{
    public void AddStudent (Student student); 
    public void UpdateStudent (Student student);
    public void DeleteStudent (int id);
}


// High-Level Module: Handles student-related business logic.
//
// DIP:
// StudentService depends on the IStudentRepository abstraction,
// not directly on the concrete StudentRepository class.
//
// Benefit:
// This reduces tight coupling between the Service and Repository layers.
public class StudentService : IStudentService
{

    // Dependency on an abstraction instead of a concrete class.
    //
    // Loose Coupling:
    // StudentService does not depend on a specific Repository implementation.
    // Any class implementing IStudentRepository can be injected here.
    private IStudentRepository _studentRepository;

    // Constructor Dependency Injection:
    // The Repository dependency is provided from outside through the constructor.
    //
    // Benefit:
    // We can easily replace StudentRepository with another implementation
    // without modifying the internal logic of StudentService.
    public StudentService (IStudentRepository studentRepository)
    {
        // Store the injected Repository dependency.
        _studentRepository = studentRepository;
    }

    // Delegates the Add operation to the Repository.
    // StudentService does not directly handle database operations.
    public void AddStudent (Student student)
    {
        _studentRepository.AddStudent(student);
    }

    // Delegates the Update operation to the Repository.
    public void UpdateStudent (Student student)
    {
        _studentRepository.UpdateStudent(student);
    }

    // Delegates the Delete operation to the Repository.
    public void DeleteStudent (int id)
    {
         _studentRepository.DeleteStudent(id);
    }
}


class Program
{
    public static void Main()
    {

        // Create a concrete Repository object.
        // The interface is used as the reference type.
        IStudentRepository studentRepository = new StudentRepository();

        // Inject the Repository dependency into StudentService.
        //
        // Dependency Injection:
        // The Service receives its dependency from outside
        // instead of creating the Repository object internally.
        IStudentService studentService = new StudentService(studentRepository);

        // Create a Student object and assign its properties.
        Student student = new Student
        {
            Name = "Dipto",
            Email = "dipto2002134@gmail.com",
            Phone = "01772454194"
        };

        // Call the AddStudent method through the Service abstraction.
        studentService.AddStudent(student);
    }
}
*/

//Liskov Substitution Principle
//LSP states that objects of a child class should be replaceable with objects 
// of their parent class without changing the correctness or expected behavior of the program.
using System;


public interface ICourse
{
    public double Access();
}


public class JIPCCourse : ICourse
{
    private string auth {get; set; }

    public JIPCCourse (string auth)
    {
        this.auth = auth;
    }

    public void Access()
    {
        // Checking Authentication
        Console.WriteLine("Accessing JIPC Course");
        Console.WriteLine("Accessing JIPC Course");
    }
}

public class BootCampCourse : ICourse
{

    public void Access()
    {
        // No need Checking Authentication
        
        Console.WriteLine("Accessing JIPC Course");
    }
}
class Program
{
    public static void Main()
    {
        string auth = "ABC123";

        ICourse jipc = new JIPCCourse(auth);

        ICourse bootcamp = new BootCampCourse();

        bootcamp.Access();

        jipc.Access();
    }
}

