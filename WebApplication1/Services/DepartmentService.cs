using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebApplication1.DTOs.Department.Request;
using WebApplication1.DTOs.Department.Response;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<DepartmentService> _logger;

        public DepartmentService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<DepartmentService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<DepartmentResponse>> GetAllDepartmentsAsync()
        {
            _logger.LogInformation("Getting all departments");
            var departments = await _unitOfWork.Departments.GetQueryable()
                .Include(d => d.DeptManagerNavigation)
                .ToListAsync();
            return _mapper.Map<IEnumerable<DepartmentResponse>>(departments);
        }

        public async Task<DepartmentResponse?> GetDepartmentByIdAsync(int id)
        {
            _logger.LogInformation("Getting department by id: {Id}", id);
            var department = await _unitOfWork.Departments.GetQueryable()
                .Include(d => d.DeptManagerNavigation)
                .FirstOrDefaultAsync(d => d.DeptId == id);
            if (department == null) return null;
            return _mapper.Map<DepartmentResponse>(department);
        }

        public async Task<DepartmentResponse> CreateDepartmentAsync(CreateDepartmentRequest request)
        {
            _logger.LogInformation("Creating department: {Name}", request.DeptName);

            var exists = await _unitOfWork.Departments.ExistsAsync(d => d.DeptId == request.DeptId);
            if (exists)
            {
                throw new InvalidOperationException($"Department with ID {request.DeptId} already exists");
            }

            var department = _mapper.Map<Department>(request);
            await _unitOfWork.Departments.AddAsync(department);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<DepartmentResponse>(department);
        }

        public async Task UpdateDepartmentAsync(int id, UpdateDepartmentRequest request)
        {
            _logger.LogInformation("Updating department with id: {Id}", id);
            var department = await _unitOfWork.Departments.GetByIdAsync(id);
            if (department == null)
            {
                throw new KeyNotFoundException($"Department with ID {id} not found");
            }

            _mapper.Map(request, department);
            _unitOfWork.Departments.Update(department);
            await _unitOfWork.CompleteAsync();
        }

        public async Task DeleteDepartmentAsync(int id)
        {
            _logger.LogInformation("Deleting department with id: {Id}", id);
            var department = await _unitOfWork.Departments.GetByIdAsync(id);
            if (department == null)
            {
                throw new KeyNotFoundException($"Department with ID {id} not found");
            }

            _unitOfWork.Departments.Delete(department);
            await _unitOfWork.CompleteAsync();
        }
    }
}
