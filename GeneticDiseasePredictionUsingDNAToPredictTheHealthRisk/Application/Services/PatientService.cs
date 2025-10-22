using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Interfaces.IRepositories;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Interfaces.IService;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Response;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Domain.Models;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.DTOs;

namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Services
{
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _patientRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PatientService(IPatientRepository patientRepository, IRoleRepository roleRepository, IUserRepository userRepository, IUnitOfWork unitOfWork)
        {
            _patientRepository = patientRepository;
            _roleRepository = roleRepository;
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<BaseResponse> CreatePatient(RegisterDto registerDto)
        {
            var getExistingEmail = await _userRepository.GetUserAsync( x => x.Email == registerDto.Email);
            if (getExistingEmail == null)
            {
                return new BaseResponse
                {
                    Message = "Invalid input",
                    Status = false
                };
            }
            var passwordSalt = BCrypt.Net.BCrypt.GenerateSalt();
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password, passwordSalt);

            var user = new User
            {
                Username = $"{registerDto.FirstName} {registerDto.LastName}",
                Email = registerDto.Email,
                PasswordSalt = passwordSalt,
                PasswordHash = passwordHash
            };

            await _userRepository.CreateUserAsync(user);

            var patient = new Patient
            {
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                Email = registerDto.Email,  
            };

            await _patientRepository.CreatePatientAsync(patient);

            var getRole = await _roleRepository.GetRoleAsync(x => x.RoleName == "Patient");
            if(getRole == null)
            {
                return new BaseResponse
                {
                    Message = "Role not match",
                    Status = false
                };
            }

            var userRole = new UserRole
            {
                UserId = user.Id,
                RoleId = getRole.Id
            };
            user.UserRoles.Add(userRole);
            await _unitOfWork.SaveChangesAsync();

            return new BaseResponse
            {
                Message = "Registration  successful",
                Status = true
            };
        }

        public async Task<BaseResponse> DeleteStudent(Guid Id)
        {
            var getPatient = await _patientRepository.GetPatientByIdAsync(Id);
            if(getPatient == null)
            {
                return new BaseResponse
                {
                    Message = "Patient not found",
                    Status = false
                };
            }

            _patientRepository.DeletePatientAsync(getPatient);
            return new BaseResponse
            {
                Message = "Patient deleted successfully",
                Status = true
            };
        }

        public async Task<BaseResponse<ICollection<PatientResponse>>> GetAllPatients()
        {
            var getPatients = await _patientRepository.GetAllPatientsAsync();
            if(getPatients == null)
            {
                return new BaseResponse<ICollection<PatientResponse>>
                {
                    Message = "Patient not found",
                    Status = false
                };
            }

            var patients = getPatients.Select(x => new PatientResponse
            {
                Id = x.Id,
                UserName = $"{x.FirstName} {x.LastName}",
                Email = x.Email,
            }).ToList();

            return new BaseResponse<ICollection<PatientResponse>>
            {
                Data = patients,
                Message = "Patients retrieved successfully",
                Status = true
            };
        }

        public async Task<BaseResponse<PatientResponse>> GetPatientById(Guid Id)
        {
            var getPatient = await _patientRepository.GetPatientByIdAsync(Id);
            if (getPatient == null)
            {
                return new BaseResponse<PatientResponse>
                {
                    Message = "Patient not found",
                    Status = false
                };
            }

            var patient = new PatientResponse
            {
                Id = getPatient.Id,
                UserName = $"{getPatient.FirstName} {getPatient.LastName}",
                Email = getPatient.Email
            };

            return new BaseResponse<PatientResponse>
            {
                Data = patient,
                Message = "Patient retrieved successfully",
                Status = true
            };
        }
    }
}
