using FluentValidation;
using WebApplication1.DTOs.Auth.Request;
using WebApplication1.DTOs.Course.Request;
using WebApplication1.DTOs.Department.Request;
using WebApplication1.DTOs.Instructor.Request;
using WebApplication1.DTOs.Student.Request;
using WebApplication1.DTOs.Topic.Request;

namespace WebApplication1.Validation
{
    public class RegisterStudentRequestValidator : AbstractValidator<RegisterStudentRequest>
    {
        public RegisterStudentRequestValidator()
        {
            RuleFor(x => x.Name).NotEmpty().Length(3, 50);
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
            RuleFor(x => x.Age).InclusiveBetween(15, 60);
            RuleFor(x => x.Address).NotEmpty().MaximumLength(100);
        }
    }

    public class RegisterInstructorRequestValidator : AbstractValidator<RegisterInstructorRequest>
    {
        public RegisterInstructorRequestValidator()
        {
            RuleFor(x => x.Name).NotEmpty().Length(3, 50);
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
            RuleFor(x => x.Degree).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Salary).GreaterThan(0);
        }
    }

    public class LoginRequestValidator : AbstractValidator<LoginRequest>
    {
        public LoginRequestValidator()
        {
            RuleFor(x => x.UserName).NotEmpty();
            RuleFor(x => x.Password).NotEmpty();
        }
    }

    public class CreateStudentRequestValidator : AbstractValidator<CreateStudentRequest>
    {
        public CreateStudentRequestValidator()
        {
            RuleFor(x => x.StFname).NotEmpty().MaximumLength(50);
            RuleFor(x => x.StLname).NotEmpty().MaximumLength(10);
            RuleFor(x => x.StAge).InclusiveBetween(15, 60);
            RuleFor(x => x.StAddress).NotEmpty().MaximumLength(100);
            RuleFor(x => x.StEmail).NotEmpty().EmailAddress();
        }
    }

    public class UpdateStudentRequestValidator : AbstractValidator<UpdateStudentRequest>
    {
        public UpdateStudentRequestValidator()
        {
            RuleFor(x => x.StId).NotEmpty();
            RuleFor(x => x.StFname).NotEmpty().MaximumLength(50);
            RuleFor(x => x.StLname).NotEmpty().MaximumLength(10);
            RuleFor(x => x.StAge).InclusiveBetween(15, 60);
            RuleFor(x => x.StAddress).NotEmpty().MaximumLength(100);
            RuleFor(x => x.StEmail).NotEmpty().EmailAddress();
        }
    }

    public class CreateInstructorRequestValidator : AbstractValidator<CreateInstructorRequest>
    {
        public CreateInstructorRequestValidator()
        {
            RuleFor(x => x.InsName).NotEmpty().MaximumLength(50);
            RuleFor(x => x.InsDegree).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Salary).GreaterThan(0);
        }
    }

    public class UpdateInstructorRequestValidator : AbstractValidator<UpdateInstructorRequest>
    {
        public UpdateInstructorRequestValidator()
        {
            RuleFor(x => x.InsId).NotEmpty();
            RuleFor(x => x.InsName).NotEmpty().MaximumLength(50);
            RuleFor(x => x.InsDegree).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Salary).GreaterThan(0);
        }
    }

    public class CreateCourseRequestValidator : AbstractValidator<CreateCourseRequest>
    {
        public CreateCourseRequestValidator()
        {
            RuleFor(x => x.CrsId).NotEmpty();
            RuleFor(x => x.CrsName).NotEmpty().MaximumLength(50);
            RuleFor(x => x.CrsDuration).NotEmpty().InclusiveBetween(1, 200);
        }
    }

    public class UpdateCourseRequestValidator : AbstractValidator<UpdateCourseRequest>
    {
        public UpdateCourseRequestValidator()
        {
            RuleFor(x => x.CrsId).NotEmpty();
            RuleFor(x => x.CrsName).NotEmpty().MaximumLength(50);
            RuleFor(x => x.CrsDuration).NotEmpty().InclusiveBetween(1, 200);
        }
    }

    public class CreateDepartmentRequestValidator : AbstractValidator<CreateDepartmentRequest>
    {
        public CreateDepartmentRequestValidator()
        {
            RuleFor(x => x.DeptId).NotEmpty();
            RuleFor(x => x.DeptName).NotEmpty().MaximumLength(50);
            RuleFor(x => x.DeptDesc).NotEmpty().MaximumLength(100);
            RuleFor(x => x.DeptLocation).NotEmpty().MaximumLength(50);
        }
    }

    public class UpdateDepartmentRequestValidator : AbstractValidator<UpdateDepartmentRequest>
    {
        public UpdateDepartmentRequestValidator()
        {
            RuleFor(x => x.DeptId).NotEmpty();
            RuleFor(x => x.DeptName).NotEmpty().MaximumLength(50);
            RuleFor(x => x.DeptDesc).NotEmpty().MaximumLength(100);
            RuleFor(x => x.DeptLocation).NotEmpty().MaximumLength(50);
        }
    }

    public class CreateTopicRequestValidator : AbstractValidator<CreateTopicRequest>
    {
        public CreateTopicRequestValidator()
        {
            RuleFor(x => x.TopId).NotEmpty();
            RuleFor(x => x.TopName).NotEmpty().MaximumLength(50);
        }
    }

    public class UpdateTopicRequestValidator : AbstractValidator<UpdateTopicRequest>
    {
        public UpdateTopicRequestValidator()
        {
            RuleFor(x => x.TopId).NotEmpty();
            RuleFor(x => x.TopName).NotEmpty().MaximumLength(50);
        }
    }
}
