using di_app.Services;
using Microsoft.EntityFrameworkCore;

public interface IStudentService
{
    public IEnumerable<Student> GetStudents();
    public Student? GetStudentById(int id);
    public Student? AddStudent(Student student);
    public Student? EditStudent(int id, Student student);
    public Student? DeleteStudent(int id);
}

public class StudentService: IStudentService
{
    private readonly StudentsContext _scontext;

    public StudentService(StudentsContext scontext)
    {
        _scontext = scontext;
    }

    public IEnumerable<Student> GetStudents()
    {
        return _scontext.Students.Include(s => s.Books).ToList();
    }

    public Student? GetStudentById(int id)
    {
        return _scontext.Students.Include(s => s.Books).FirstOrDefault(x => x.Id == id);
    }

    public Student? AddStudent(Student student)
    {
        if (student == null)
        {
            return null;
        }
        _scontext.Students.Add(student);
        _scontext.SaveChanges();
        return student;
    }

    public Student? EditStudent(int id, Student student)
    {
        Student? oldstudent = _scontext.Students.Include(x => x.Books).FirstOrDefault(x => x.Id == id);
        if (oldstudent == null)
        {
            return null;
        }
        oldstudent.Name = student.Name;
        oldstudent.Age = student.Age;

        oldstudent.Books.Clear();

    foreach (var book in student.Books)
    {
        oldstudent.Books.Add(new Book
        {
            Title = book.Title,
            Price = book.Price,
            Author = book.Author
        });
    }


        _scontext.SaveChanges();
        return oldstudent;
    }

    public Student? DeleteStudent(int id)
    {
        Student? student = _scontext.Students.FirstOrDefault(x => x.Id == id);
          if (student == null)
            {
                return null;
            }
            _scontext.Students.Remove(student);
            _scontext.SaveChanges();
            return student;
        
    }


}
