using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebApplication1.DTOs.Student.Request;
using WebApplication1.DTOs.Student.Response;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
    public class StudentService : IStudentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<StudentService> _logger;

        public StudentService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<StudentService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<StudentResponse>> GetAllStudentsAsync()
        {
            _logger.LogInformation("Getting all students");
            var students = await _unitOfWork.Students.GetQueryable()
                .Include(s => s.Dept)
                .ToListAsync();
            return _mapper.Map<IEnumerable<StudentResponse>>(students);
        }

        public async Task<StudentResponse?> GetStudentByIdAsync(int id)
        {
            _logger.LogInformation("Getting student by id: {Id}", id);
            var student = await _unitOfWork.Students.GetQueryable()
                .Include(s => s.Dept)
                .FirstOrDefaultAsync(s => s.StId == id);
            if (student == null) return null;
            return _mapper.Map<StudentResponse>(student);
        }

        public async Task<StudentResponse> CreateStudentAsync(CreateStudentRequest request)
        {
            _logger.LogInformation("Creating new student with email: {Email}", request.StEmail);

            var student = _mapper.Map<Student>(request);

            await _unitOfWork.Students.AddAsync(student);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<StudentResponse>(student);
        }

        public async Task UpdateStudentAsync(int id, UpdateStudentRequest request)
        {
            _logger.LogInformation("Updating student with id: {Id}", id);
            var student = await _unitOfWork.Students.GetByIdAsync(id);
            if (student == null)
            {
                throw new KeyNotFoundException($"Student with ID {id} not found");
            }

            _mapper.Map(request, student);
            _unitOfWork.Students.Update(student);
            await _unitOfWork.CompleteAsync();
        }

        public async Task DeleteStudentAsync(int id)
        {
            _logger.LogInformation("Deleting student with id: {Id}", id);
            var student = await _unitOfWork.Students.GetByIdAsync(id);
            if (student == null)
            {
                throw new KeyNotFoundException($"Student with ID {id} not found");
            }

            _unitOfWork.Students.Delete(student);
            await _unitOfWork.CompleteAsync();
        }

        public async Task EnrollInCourseAsync(int studentId, int courseId)
        {
            _logger.LogInformation("Enrolling student {StudentId} in course {CourseId}", studentId, courseId);
            
            var studentExists = await _unitOfWork.Students.ExistsAsync(s => s.StId == studentId);
            if (!studentExists)
                throw new KeyNotFoundException($"Student with ID {studentId} not found");

            var courseExists = await _unitOfWork.Courses.ExistsAsync(c => c.CrsId == courseId);
            if (!courseExists)
                throw new KeyNotFoundException($"Course with ID {courseId} not found");

            var alreadyEnrolled = await _unitOfWork.StudCourses.ExistsAsync(sc => sc.StId == studentId && sc.CrsId == courseId);
            if (alreadyEnrolled)
                throw new InvalidOperationException("Student is already enrolled in this course");

            var enrollment = new StudCourse
            {
                StId = studentId,
                CrsId = courseId,
                Grade = null
            };

            await _unitOfWork.StudCourses.AddAsync(enrollment);
            await _unitOfWork.CompleteAsync();
        }
    }
}
