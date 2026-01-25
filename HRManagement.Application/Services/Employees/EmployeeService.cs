using AutoMapper;
using HRManagement.Application.Dtos.Employees;
using HRManagement.Application.Dtos.Shared;
using HRManagement.Application.Factories.Interfaces.Employees;
using HRManagement.Application.Interfaces.Employees;
using HRManagement.Application.Services.Abstraction;
using HRManagement.Domain.Enums.Employees;
using HRManagement.Domain.Interfaces.Repositories.Employees;
using HRManagement.Domain.Interfaces.UnitOfWork;
using HRManagement.Domain.Models.Employees;
using HRManagement.Domain.Specifications.Absraction;

namespace HRManagement.Application.Services.Employees;

public class EmployeeService(
    IEmployeeRepository repository,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IEmployeeFactory employeeFactory,
    ICitizenEmployeeRepository citizenEmployeeRepository,
    IResidentEmployeeRepository residentEmployeeRepository,
    IOverseasEmployeeRepository overseasEmployeeRepository) :
    BaseService<CreateEmployeeDto, EmployeeDto, EmployeeDto, EmployeeDto, Employee,
        int>(repository, unitOfWork, mapper),
    IEmployeeService
{
    private readonly IEmployeeRepository _repository = repository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IMapper _mapper = mapper;
    private readonly IEmployeeFactory _employeeFactory = employeeFactory;
    private readonly ICitizenEmployeeRepository _citizenEmployeeRepository = citizenEmployeeRepository;
    private readonly IResidentEmployeeRepository _residentEmployeeRepository = residentEmployeeRepository;
    private readonly IOverseasEmployeeRepository _overseasEmployeeRepository = overseasEmployeeRepository;

    public async override Task<ResultDto<CreateEmployeeDto>> CreateAsync(CreateEmployeeDto createDto)
    {
        return await ExecuteServiceCallAsync(
            operationName: "Create Employee",
            action: async () =>
            {
                var employee = _employeeFactory.CreateEmployee(createDto);

                await _repository.CreateAsync(employee);

                var residencyData = _employeeFactory.CreateResidencySpecificDataAsync(createDto, employee);

                await AddResidencySpecificDataAsync(residencyData);

                await _unitOfWork.Complete();

                return _mapper.Map<CreateEmployeeDto>(employee);
            });
    }

    public async override Task<ResultDto<EmployeeDto>> GetAsync(int id)
    {
        return await ExecuteServiceCallAsync(
            operationName: "Get Employee",
            action: async () =>
            {
                var employee = await _repository.GetAsync(id, new BaseSpecification<Employee>
                {
                    Includes =
                    [
                        e => e.ResidencyStatus,
                        e => e.PersonalInfo,
                        e => e.EmploymentInfo,
                        e => e.ContractInfo,
                        e => e.SalaryInfo,
                        e => e.ResidencyInfo
                    ]
                }) ?? throw new ArgumentException($"Employee with ID {id} not found");
                var employeeDto = _mapper.Map<EmployeeDto>(employee);

                await MapResidencySpecificDataAsync(employee.Id, employee.ResidencyStatus, employeeDto);

                return employeeDto;
            });
    }

    public async override Task<ResultDto<IEnumerable<EmployeeDto>>> GetAllAsync()
    {
        return await ExecuteServiceCallAsync<IEnumerable<EmployeeDto>>(
            operationName: "Get All Employees",
            action: async () =>
            {
                var employees = await _repository.GetAllAsync();
                var employeeDtos = new List<EmployeeDto>();

                foreach (var employee in employees)
                {
                    var employeeDto = _mapper.Map<EmployeeDto>(employee);

                    await MapResidencySpecificDataAsync(employee.Id,
                        employee.ResidencyStatus, employeeDto);

                    employeeDtos.Add(employeeDto);
                }

                return employeeDtos;
            });
    }

    private async Task AddResidencySpecificDataAsync<T>(T residencyData) where T : class
    {
        switch (residencyData)
        {
            case CitizenEmployee citizen:
                await _citizenEmployeeRepository.CreateAsync(citizen);
                break;
            case ResidentEmployee resident:
                await _residentEmployeeRepository.CreateAsync(resident);
                break;
            case OverseasEmployee overseas:
                await _overseasEmployeeRepository.CreateAsync(overseas);
                break;
            default:
                throw new ArgumentException($"Unsupported residency data type: {typeof(T).Name}");
        }
    }

    private async Task MapResidencySpecificDataAsync(int employeeId, ResidencyStatus residencyStatus, EmployeeDto employeeDto)
    {
        var residencyData = await GetResidencySpecificDataAsync(employeeId, residencyStatus);

        switch (residencyData)
        {
            case CitizenEmployee citizen:
                _mapper.Map(citizen, employeeDto);
                break;

            case ResidentEmployee resident:
                _mapper.Map(resident, employeeDto);
                break;

            case OverseasEmployee overseas:
                _mapper.Map(overseas, employeeDto);
                break;
        }
    }

    private async Task<dynamic?> GetResidencySpecificDataAsync(int employeeId,
        ResidencyStatus residencyStatus)
    {
        return residencyStatus switch
        {
            ResidencyStatus.Citizen => await _citizenEmployeeRepository.GetAsync(employeeId),
            ResidencyStatus.Resident => await _residentEmployeeRepository.GetAsync(employeeId),
            ResidencyStatus.OverSeasEmployee => await _overseasEmployeeRepository.GetAsync(employeeId),
            _ => null
        };
    }
}
