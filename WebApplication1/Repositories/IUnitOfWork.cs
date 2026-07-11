using System;
using System.Threading.Tasks;
using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<Student> Students { get; }
        IGenericRepository<Instructor> Instructors { get; }
        IGenericRepository<Course> Courses { get; }
        IGenericRepository<Department> Departments { get; }
        IGenericRepository<Topic> Topics { get; }
        IGenericRepository<StudCourse> StudCourses { get; }
        IGenericRepository<InsCourse> InsCourses { get; }
        
        Task<int> CompleteAsync();
    }
}
