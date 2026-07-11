using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebApplication1.DTOs.Instructor.Request;
using WebApplication1.DTOs.Instructor.Response;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
    public class InstructorService : IInstructorService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<InstructorService> _logger;

        public InstructorService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<InstructorService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<InstructorResponse>> GetAllInstructorsAsync()
        {
            _logger.LogInformation("Getting all instructors");
            var instructors = await _unitOfWork.Instructors.GetQueryable()
                .Include(i => i.Dept)
                .ToListAsync();
            return _mapper.Map<IEnumerable<InstructorResponse>>(instructors);
        }

        public async Task<InstructorResponse?> GetInstructorByIdAsync(int id)
        {
            _logger.LogInformation("Getting instructor by id: {Id}", id);
            var instructor = await _unitOfWork.Instructors.GetQueryable()
                .Include(i => i.Dept)
                .FirstOrDefaultAsync(i => i.InsId == id);
            if (instructor == null) return null;
            return _mapper.Map<InstructorResponse>(instructor);
        }

        public async Task<InstructorResponse> CreateInstructorAsync(CreateInstructorRequest request)
        {
            _logger.LogInformation("Creating instructor: {Name}", request.InsName);

            int nextId = 1;
            var allInstructors = await _unitOfWork.Instructors.GetAllAsync();
            if (allInstructors.Any())
            {
                nextId = allInstructors.Max(i => i.InsId) + 1;
            }

            var instructor = _mapper.Map<Instructor>(request);
            instructor.InsId = nextId;

            await _unitOfWork.Instructors.AddAsync(instructor);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<InstructorResponse>(instructor);
        }

        public async Task UpdateInstructorAsync(int id, UpdateInstructorRequest request)
        {
            _logger.LogInformation("Updating instructor with id: {Id}", id);
            var instructor = await _unitOfWork.Instructors.GetByIdAsync(id);
            if (instructor == null)
            {
                throw new KeyNotFoundException($"Instructor with ID {id} not found");
            }

            _mapper.Map(request, instructor);
            _unitOfWork.Instructors.Update(instructor);
            await _unitOfWork.CompleteAsync();
        }

        public async Task DeleteInstructorAsync(int id)
        {
            _logger.LogInformation("Deleting instructor with id: {Id}", id);
            var instructor = await _unitOfWork.Instructors.GetByIdAsync(id);
            if (instructor == null)
            {
                throw new KeyNotFoundException($"Instructor with ID {id} not found");
            }

            _unitOfWork.Instructors.Delete(instructor);
            await _unitOfWork.CompleteAsync();
        }

        public async Task AssignGradeAsync(int instructorId, AssignGradeRequest request)
        {
            _logger.LogInformation("Instructor {InstructorId} assigning grade {Grade} to student {StudentId} in course {CourseId}",
                instructorId, request.Grade, request.StudentId, request.CourseId);

            // Verify instructor teaches the course
            var teachesCourse = await _unitOfWork.InsCourses.ExistsAsync(ic => ic.InsId == instructorId && ic.CrsId == request.CourseId);
            if (!teachesCourse)
            {
                throw new UnauthorizedAccessException($"Instructor with ID {instructorId} does not teach Course ID {request.CourseId}");
            }

            // Find enrollment
            var enrollments = await _unitOfWork.StudCourses.FindAsync(sc => sc.StId == request.StudentId && sc.CrsId == request.CourseId);
            var enrollment = enrollments.FirstOrDefault();
            if (enrollment == null)
            {
                throw new KeyNotFoundException($"Student with ID {request.StudentId} is not enrolled in Course ID {request.CourseId}");
            }

            enrollment.Grade = request.Grade;
            _unitOfWork.StudCourses.Update(enrollment);
            await _unitOfWork.CompleteAsync();
        }
    }
}
