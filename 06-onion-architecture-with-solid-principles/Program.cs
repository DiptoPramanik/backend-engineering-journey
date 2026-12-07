
using System;
using System.Collections.Generic;

// ============================================================
//                         MODEL OVERVIEW
// ============================================================
//
// Student:
//      StudentId, Name, Email
//
// Trainer:
//      TrainerId, Name, Email
//
// Course:
//      CourseId, Name, Description
//
// Models represent the structure of the data.
// Each model contains properties to store its information.
//
// ============================================================
//                       FAKE DATABASE
// ============================================================

public class Database
{
    // These IList properties store collections of objects.
    // They work as in-memory tables in this example.
    public IList<Student>students;
    public IList<Course>courses;
    public IList<Trainer>trainers;

    public Database()
    {
        // Constructor initializes three empty lists.
        // Initially, no student, course, or trainer exists.
        //
        // List<T> is used as the concrete implementation
        // of the IList<T> interface.

        students = new List<Student>();
        courses = new List<Course>();
        trainers = new List<Trainer>();
    }
}

// ============================================================
//                           MODELS
// ============================================================

// Student model represents a student and its information.
public class Student
{
    public int StudentId {get; set; }
    public string Name {get; set; }
    public string Email {get; set; } 
}

// Trainer model represents a trainer and its information.
public class Trainer
{
    public int TrainerId {get; set; }
    public string Name {get; set; }
    public string Email {get; set; } 
}

// Course model represents a course and its information.
public class Course
{
    public int CourseId {get; set; }
    public string Name {get; set; }
    public string Description {get; set; } 
}


// ============================================================
//                         REPOSITORY INTERFACES
// ============================================================
//
// Interfaces define WHAT operations a repository must provide.
// They do not define HOW those operations are implemented.
//
// This helps achieve abstraction and loose coupling.
//

public interface IStudentRepository
{
    void AddStudent (Student student);
    void RemoveStudent (Student student);
    Student UpdateStudent (Student student); 
    IList<Student>GetAllStudents();
}

public interface ITrainerRepository
{
    void Add (Trainer trainer);
    void Remove (Trainer trainer);
    Trainer Update (Trainer trainer); 
}

public interface ICourseRepository
{
    void Add (Course course);
    void Remove (Course course);
    Course  Update (Course course); 
}


// ============================================================
//                          SERVICE INTERFACES
// ============================================================
//
// Service interfaces define the operations available
// in the business logic layer.
//
// Controllers depend on these interfaces instead of
// depending directly on concrete service classes.
//

public interface IStudentService
{
    void AddStudent(Student student);
    void RemoveStudent(Student student);
    Student UpdateStudent(Student student);
    IList<Student>GetAllStudents();
}

public interface ITrainerService
{
    void Add(Trainer trainer);
    void Remove(Trainer trainer);
    Trainer Update(Trainer trainer);
}

public interface ICourseService
{
    void Add(Course course);
    void Remove(Course course);
    Course Update(Course course);
}


// ============================================================
//                         REPOSITORIES
// ============================================================
//
// Repository layer is responsible for data access.
//
// It communicates with the Database and performs
// Add, Remove, Update, and Get operations.
//
// ============================================================

public class StudentRepository : IStudentRepository
{
    // Stores a reference to the Database object.
    // This repository will work with the same Database
    // object that was passed through its constructor.
    Database _db;

    public StudentRepository (Database db)
    {
        // Constructor Injection:
        // The Database object is received from outside.
        // _db now refers to that same Database object.
        _db = db;
    }

    public void AddStudent (Student student)
    {
        Console.WriteLine("StudentRepository.AddStudent()");

        // Adds the received Student object to the students list.
        _db.students.Add (student);
    }

    public void RemoveStudent (Student student)
    {
        // Removes the specified Student object from the list.
        _db.students.Remove(student);
    }

    public Student UpdateStudent (Student student)
    {
        // Update logic should be implemented here.
        // Currently, it simply returns the same Student object.
        return student;
    }

    public IList<Student> GetAllStudents()
    {
        // Returns the students list from the Database.
        return _db.students;
    }

}

public class TrainerRepository : ITrainerRepository
{
    // Reference to the shared Database object.
    Database _db;

    public TrainerRepository (Database db)
    {
        // Receives the Database object through Constructor Injection.
        _db = db;
    }

    public void Add (Trainer trainer)
    {
        // Adds a Trainer object to the trainers list.
        _db.trainers.Add(trainer);
    }

    public void Remove (Trainer trainer)
    {
        // Removes the specified Trainer object.
        _db.trainers.Remove(trainer);
    }

    public Trainer Update (Trainer trainer)
    {
        // Update logic should be implemented here.
        return trainer;
    }

}

public class CourseRepository : ICourseRepository
{
    // Reference to the shared Database object.
    Database _db;

    public CourseRepository (Database db)
    {
        // Receives the Database object through Constructor Injection.
        _db = db;
    }

    public void Add (Course course)
    {
        // Adds a Course object to the courses list.
        _db.courses.Add(course);
    }

    public void Remove (Course course)
    {
        // Removes the specified Course object.
        _db.courses.Remove(course);
    }

    public Course Update (Course course)
    {
        // Update logic should be implemented here.
        return course;
    }

}


// ============================================================
//                   SERVICES -> BUSINESS LOGIC
// ============================================================
//
// Service layer contains business logic.
//
// It receives requests from the Controller and communicates
// with the Repository to perform data-related operations.
//
// The Service depends on repository interfaces,
// not directly on concrete repository classes.
//
// ============================================================

public class StudentService : IStudentService 
{
    // Holds a reference to an object that implements
    // the IStudentRepository interface.
    IStudentRepository _studentRepository;

    public StudentService (IStudentRepository studentRepository )
    {
        // Constructor Injection:
        // The repository object is passed from outside.
        // This avoids creating StudentRepository inside the service.
        _studentRepository = studentRepository;
    }

    public void AddStudent (Student student)
    {
        // Business logic can be written here.
        Console.WriteLine("StudentService.AddStudent()");

        // Passes the Student object to the Repository.
        // The Repository is responsible for storing the data.
        _studentRepository.AddStudent(student);
    }

    public void RemoveStudent (Student student)
    {
        // Business logic can be written here.

        // Requests the Repository to remove the Student.
        _studentRepository.RemoveStudent(student);
    }

    public Student UpdateStudent (Student student)
    {
        // Business logic can be written here.

        // Calls the Repository and returns its result.
        return _studentRepository.UpdateStudent(student);
    }

    public IList<Student> GetAllStudents()
    {
        // Requests all students from the Repository.
        // Returns the result to the Controller.
        return _studentRepository.GetAllStudents();
    }
}


public class TrainerService : ITrainerService
{
    // Holds a reference to the Trainer Repository abstraction.
    ITrainerRepository _trainerRepository;

    public TrainerService (ITrainerRepository trainerRepository )
    {
        // Receives the repository object through Constructor Injection.
        _trainerRepository = trainerRepository;
    }

    public void Add (Trainer trainer)
    {
        // Business logic can be written here.

        // Passes the Trainer object to the Repository.
        _trainerRepository.Add(trainer);
    }

    public void Remove (Trainer trainer)
    {
        // Business logic can be written here.

        // Requests the Repository to remove the Trainer.
        _trainerRepository.Remove(trainer);
    }

    public Trainer Update (Trainer trainer)
    {
        // Business logic can be written here.

        // Calls the Repository and returns the updated result.
        return _trainerRepository.Update(trainer);
    }
}

public class CourseService : ICourseService
{
    // Holds a reference to the Course Repository abstraction.
    ICourseRepository _courseRepository;

    public CourseService (ICourseRepository courseRepository )
    {
        // Receives the repository object through Constructor Injection.
        _courseRepository = courseRepository;
    }

    public void Add (Course course)
    {
        // Business logic can be written here.

        // Passes the Course object to the Repository.
        _courseRepository.Add(course);
    }

    public void Remove (Course course)
    {
        // Business logic can be written here.

        // Requests the Repository to remove the Course.
        _courseRepository.Remove(course);
    }

    public Course Update (Course course)
    {
        // Business logic can be written here.

        // Calls the Repository and returns the result.
        return _courseRepository.Update(course);
    }
}


// ============================================================
//                         CONTROLLERS
// ============================================================
//
// Controller layer handles incoming requests.
//
// It receives requests and forwards them to the Service layer.
// Controllers do not directly access the Database or Repository.
//
// ============================================================

public class StudentController
{
    // Holds a reference to the Student Service abstraction.
    IStudentService _studentService;

   public StudentController (IStudentService studentService) 
   {
        // Constructor Injection:
        // Receives the service object from outside.
        _studentService = studentService;
   } 

    public void AddStudent (Student student)
    {
        Console.WriteLine("StudentController.AddStudent()");

        // Forwards the request to the Service layer.
        _studentService.AddStudent(student);
    }

    public void RemoveStudent (Student student)
    {
        // Forwards the remove request to the Service.
        _studentService.RemoveStudent(student);
    }

    public Student UpdateStudent (Student student)
    {
        // Forwards the update request and returns the result.
        return _studentService.UpdateStudent(student);
    }

    public IList<Student> GetAllStudents()
    {
        // Requests all students from the Service.
        // Returns the received list to the caller.
        return _studentService.GetAllStudents();
    }

}

public class TrainerController
{
    // Holds a reference to the Trainer Service abstraction.
    ITrainerService _trainerService;

    public TrainerController (ITrainerService trainerService)
    {
        // Receives the service object through Constructor Injection.
        _trainerService = trainerService;
    }

    public void Add (Trainer trainer)
    {
        // Forwards the request to the Service.
        _trainerService.Add(trainer);
    }

    public void Remove (Trainer trainer)
    {
        // Forwards the request to the Service.
        _trainerService.Remove(trainer);
    }

    public Trainer Update (Trainer trainer)
    {
        // Forwards the request and returns the result.
        return _trainerService.Update(trainer);
    }
}


public class CourseController
{
    // Holds a reference to the Course Service abstraction.
    ICourseService _courseService;

    public CourseController (ICourseService courseService)
    {
        // Receives the service object through Constructor Injection.
        _courseService = courseService;
    }

    public void Add (Course course)
    {
        // Forwards the request to the Service.
        _courseService.Add(course);
    }

    public void Remove (Course course)
    {
        // Forwards the request to the Service.
        _courseService.Remove(course);
    }

    public Course Update (Course course)
    {
        // Forwards the request and returns the result.
        return _courseService.Update(course);
    }
}



// ============================================================
//                           MAIN METHOD
// ============================================================

class Program
{
    public static void Main()
    {
        // STEP 1:
        // Create one Database object.
        // Its constructor initializes three empty lists:
        // students, courses, and trainers.
        Database db = new Database();

        // STEP 2:
        // Create StudentRepository and pass the Database object.
        // The repository receives the same Database object.
        //
        // The variable type is IStudentRepository,
        // but the actual object is StudentRepository.
        IStudentRepository studentRepository = new StudentRepository(db);

        // STEP 3:
        // Create StudentService and pass the repository object.
        // StudentService depends on the IStudentRepository interface.
        IStudentService studentService = new StudentService(studentRepository);

        // STEP 4:
        // Create StudentController and pass the service object.
        // StudentController depends on the IStudentService interface.
        StudentController studentController = new StudentController(studentService);

        // STEP 5:
        // Create the first Student object using an object initializer.
        Student student = new Student
        {
            StudentId = 1,
            Name = "Dipto",
            Email = "dipto2002134@gmail.com"
        };

        // STEP 6:
        // Create the second Student object.
        Student student2 = new Student
        {
            StudentId = 2,
            Name = "Pritom",
            Email = "pritom@gmail.com"
        };

        // STEP 7:
        // Call AddStudent through the Controller.
        //
        // Execution flow:
        // Main()
        //   -> StudentController.AddStudent()
        //      -> StudentService.AddStudent()
        //         -> StudentRepository.AddStudent()
        //            -> _db.students.Add(student)
        //
        // Finally, the Student object is stored in the Database list.
        studentController.AddStudent(student);

        // The same flow happens for the second Student object.
        studentController.AddStudent(student2);

        // STEP 8:
        // Request all students through the Controller.
        //
        // Return flow:
        // StudentRepository returns _db.students
        //   -> StudentService returns the list
        //      -> StudentController returns the list
        //         -> Main() receives the list
        //
        // The returned list refers to the same list in Database.
        IList<Student> students = studentController.GetAllStudents();

        // STEP 9:
        // foreach iterates through each Student object in the list.
        // First iteration: Dipto
        // Second iteration: Pritom
        foreach (var s in students)
        {
            // Display the details of the current Student.
            Console.WriteLine("Student Details : ");
            Console.WriteLine(s.Name);
            Console.WriteLine(s.Email);
            Console.WriteLine(s.StudentId);
            Console.WriteLine("------------------------------------------");
        }
    }
}


/*

N.B : This is an in-memory fake database. 
Data is stored in lists, not in SQL Server or another permanent database. When the program terminates, the data is lost.

*/