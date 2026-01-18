using StudentManagement.DTOs;
using StudentManagement.Models;
using StudentManagement.Repositories;

namespace StudentManagement.Services
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentDto>> GetAllStudentsAsync();
        Task<StudentDto> GetStudentByIdAsync(int id);
        Task<StudentDto> CreateStudentAsync(CreateStudentDto createStudentDto);
        Task<StudentDto> UpdateStudentAsync(int id, UpdateStudentDto updateStudentDto);
        Task<bool> DeleteStudentAsync(int id);
    }

    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IClassRepository _classRepository;

        public StudentService(IStudentRepository studentRepository, IClassRepository classRepository)
        {
            _studentRepository = studentRepository;
            _classRepository = classRepository;
        }

        public async Task<IEnumerable<StudentDto>> GetAllStudentsAsync()
        {
            var students = await _studentRepository.GetAllAsync();
            var result = new List<StudentDto>();

            foreach (var student in students)
            {
                var classEntity = await _classRepository.GetByIdAsync(student.ClassId);
                result.Add(new StudentDto
                {
                    Id = student.Id,
                    FullName = student.FullName,
                    Email = student.Email,
                    DateOfBirth = student.DateOfBirth,
                    ClassId = student.ClassId,
                    ClassName = classEntity?.Name ?? "Không xác định"
                });
            }

            return result;
        }

        public async Task<StudentDto> GetStudentByIdAsync(int id)
        {
            var student = await _studentRepository.GetStudentWithClassAsync(id);
            if (student == null)
                return null;

            return new StudentDto
            {
                Id = student.Id,
                FullName = student.FullName,
                Email = student.Email,
                DateOfBirth = student.DateOfBirth,
                ClassId = student.ClassId,
                ClassName = student.Class?.Name ?? "Không xác định"
            };
        }

        public async Task<StudentDto> CreateStudentAsync(CreateStudentDto createStudentDto)
        {
            // Validate class exists
            var classEntity = await _classRepository.GetByIdAsync(createStudentDto.ClassId);
            if (classEntity == null)
                throw new Exception("Không tìm thấy lớp học");

            var student = new Student
            {
                FullName = createStudentDto.FullName,
                Email = createStudentDto.Email,
                DateOfBirth = createStudentDto.DateOfBirth,
                ClassId = createStudentDto.ClassId
            };

            await _studentRepository.AddAsync(student);
            await _studentRepository.SaveAsync();

            return new StudentDto
            {
                Id = student.Id,
                FullName = student.FullName,
                Email = student.Email,
                DateOfBirth = student.DateOfBirth,
                ClassId = student.ClassId,
                ClassName = classEntity.Name
            };
        }

        public async Task<StudentDto> UpdateStudentAsync(int id, UpdateStudentDto updateStudentDto)
        {
            var student = await _studentRepository.GetByIdAsync(id);
            if (student == null)
                throw new Exception("Không tìm thấy sinh viên");

            // Validate class exists if ClassId is being changed
            if (student.ClassId != updateStudentDto.ClassId)
            {
                var classEntity = await _classRepository.GetByIdAsync(updateStudentDto.ClassId);
                if (classEntity == null)
                    throw new Exception("Không tìm thấy lớp học");
            }

            student.FullName = updateStudentDto.FullName;
            student.Email = updateStudentDto.Email;
            student.DateOfBirth = updateStudentDto.DateOfBirth;
            student.ClassId = updateStudentDto.ClassId;

            await _studentRepository.UpdateAsync(student);
            await _studentRepository.SaveAsync();

            var updatedStudent = await _studentRepository.GetStudentWithClassAsync(id);
            return new StudentDto
            {
                Id = updatedStudent.Id,
                FullName = updatedStudent.FullName,
                Email = updatedStudent.Email,
                DateOfBirth = updatedStudent.DateOfBirth,
                ClassId = updatedStudent.ClassId,
                ClassName = updatedStudent.Class?.Name ?? "Không xác định"
            };
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            var student = await _studentRepository.GetByIdAsync(id);
            if (student == null)
                return false;

            await _studentRepository.DeleteAsync(id);
            await _studentRepository.SaveAsync();
            return true;
        }
    }
}
