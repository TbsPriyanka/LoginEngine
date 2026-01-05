using LoginEngine.Common.Helper;
using LoginEngine.Model.Role;

namespace LoginEngine.BAL.Interfaces
{
    public interface IUserRoleService
    {
        Task<ApiResponse<UserRoleResponseViewModel>> UserRoleCreateAsync(UserRoleRequest model);
        Task<ApiResponse<UserRoleResponse>> UserRoleListAsync(string? search, bool? Is_Active, int length, int page, string orderColumn, string orderDirection);
        Task<ApiResponse<UserRoleDeleteResponseViewModel>> UserRoleDeleteAsync(UserRoleDeleteRequestViewModel model);
        Task<ApiResponse<UserRoleResponseViewModel>> UserRoleByIdAsync(Guid? id);
    }
}
