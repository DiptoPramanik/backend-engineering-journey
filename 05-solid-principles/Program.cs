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

// ============================================================

