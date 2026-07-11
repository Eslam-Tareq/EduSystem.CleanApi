using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebApplication1.DTOs.Course.Request;
using WebApplication1.DTOs.Course.Response;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
    public class CourseService : ICourseService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CourseService> _logger;

        public CourseService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<CourseService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<CourseResponse>> GetAllCoursesAsync()
        {
            _logger.LogInformation("Getting all courses");
            var courses = await _unitOfWork.Courses.GetQueryable()
                .Include(c => c.Top)
                .Include(c => c.StudCourses)
                .ToListAsync();
            return _mapper.Map<IEnumerable<CourseResponse>>(courses);
        }

        public async Task<CourseResponse?> GetCourseByIdAsync(int id)
        {
            _logger.LogInformation("Getting course by id: {Id}", id);
            var course = await _unitOfWork.Courses.GetQueryable()
                .Include(c => c.Top)
                .Include(c => c.StudCourses)
                .FirstOrDefaultAsync(c => c.CrsId == id);
            if (course == null) return null;
            return _mapper.Map<CourseResponse>(course);
        }

        public async Task<CourseResponse> CreateCourseAsync(CreateCourseRequest request)
        {
            _logger.LogInformation("Creating course: {Name}", request.CrsName);

            var exists = await _unitOfWork.Courses.ExistsAsync(c => c.CrsId == request.CrsId);
            if (exists)
            {
                throw new InvalidOperationException($"Course with ID {request.CrsId} already exists");
            }

            var course = _mapper.Map<Course>(request);
            await _unitOfWork.Courses.AddAsync(course);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<CourseResponse>(course);
        }

        public async Task UpdateCourseAsync(int id, UpdateCourseRequest request)
        {
            _logger.LogInformation("Updating course with id: {Id}", id);
            var course = await _unitOfWork.Courses.GetByIdAsync(id);
            if (course == null)
            {
                throw new KeyNotFoundException($"Course with ID {id} not found");
            }

            _mapper.Map(request, course);
            _unitOfWork.Courses.Update(course);
            await _unitOfWork.CompleteAsync();
        }

        public async Task DeleteCourseAsync(int id)
        {
            _logger.LogInformation("Deleting course with id: {Id}", id);
            var course = await _unitOfWork.Courses.GetByIdAsync(id);
            if (course == null)
            {
                throw new KeyNotFoundException($"Course with ID {id} not found");
            }

            _unitOfWork.Courses.Delete(course);
            await _unitOfWork.CompleteAsync();
        }

        public async Task<IEnumerable<CourseResponse>> GetTopCoursesAsync(int count)
        {
            _logger.LogInformation("Getting top {Count} courses by enrollment count", count);
            var courses = await _unitOfWork.Courses.GetQueryable()
                .Include(c => c.Top)
                .Include(c => c.StudCourses)
                .OrderByDescending(c => c.StudCourses.Count)
                .Take(count)
                .ToListAsync();

            return _mapper.Map<IEnumerable<CourseResponse>>(courses);
        }
    }
}
