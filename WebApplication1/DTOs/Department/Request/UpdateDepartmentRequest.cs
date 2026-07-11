using System;

namespace WebApplication1.DTOs.Department.Request
{
    public class UpdateDepartmentRequest
    {
        public int DeptId { get; set; }
        public string DeptName { get; set; }
        public string DeptDesc { get; set; }
        public string DeptLocation { get; set; }
        public int? DeptManager { get; set; }
        public DateOnly? ManagerHiredate { get; set; }
    }
}
