using HRManagement.Application.Dtos.Shared;
using HRManagement.Application.Dtos.Users;
using HRManagement.Application.Interfaces.Abstraction;
using HRManagement.Domain.Models.Users;

namespace HRManagement.Application.Interfaces.Users;

public interface IUserService : IBaseService<User, UserDto, int>
{
    Task<ResultDto<UserDto>> GetUserByRoleAsync(int userId, int roleId);
    Task<ResultDto<IEnumerable<UserDto>>> GetAllUsersByRoleAsync(int roleId);
    Task<ResultDto<LoggedInDto>> LoginAsync(LoginDto model);
    Task<ResultDto<bool>> ResetPasswordAsync(ResetPasswordDto resetPasswordDto);
    Task<ResultDto<bool>> ForgotPasswordAsync(ForgotPasswordDto forgotPasswordDto);
}
