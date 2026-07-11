using System;
using System.Threading.Tasks;
using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly EduDbContext _context;

        public IGenericRepository<Student> Students { get; }
        public IGenericRepository<Instructor> Instructors { get; }
        public IGenericRepository<Course> Courses { get; }
        public IGenericRepository<Department> Departments { get; }
        public IGenericRepository<Topic> Topics { get; }
        public IGenericRepository<StudCourse> StudCourses { get; }
        public IGenericRepository<InsCourse> InsCourses { get; }

        public UnitOfWork(EduDbContext context)
        {
            _context = context;
            Students = new GenericRepository<Student>(_context);
            Instructors = new GenericRepository<Instructor>(_context);
            Courses = new GenericRepository<Course>(_context);
            Departments = new GenericRepository<Department>(_context);
            Topics = new GenericRepository<Topic>(_context);
            StudCourses = new GenericRepository<StudCourse>(_context);
            InsCourses = new GenericRepository<InsCourse>(_context);
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
