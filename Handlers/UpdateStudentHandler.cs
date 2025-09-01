using MediatR;
using StudentManagement.Cqrs.Api.Commands;
using StudentManagement.Cqrs.Api.Models;
using StudentManagement.Cqrs.Api.Repository;
using StudentManagement.CQRS.Cosmos.Application.Commands;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
namespace StudentManagement.Cqrs.Api.Handlers
{
    public class UpdateStudentHandler : IRequestHandler<UpdateStudentCommand, Student>
    {
        private readonly IStudentRepository _repository;

        public UpdateStudentHandler(IStudentRepository repository)
        {
            _repository = repository;
        }
        public async Task<Student?> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
        {
            var student = await _repository.GetByIdAsync(request.Id);
            if (student == null) return null;

            student.FirstName = request.FirstName;
            student.LastName = request.LastName;
            student.ClassName = request.ClassName;

            return await _repository.UpdateAsync(student);
        }
    }
}
