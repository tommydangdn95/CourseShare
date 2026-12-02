using CourseShare.Services.Consts;
using CourseShare.Services.Dtos;
using CourseShare.Services.Dtos.ApplicationDtos._User;
using CourseShare.Services.Enums;
using CourseShare.Services.Identity;
using CourseShare.Services.Models._Users;
using CourseShare.Services.Models.Criterias;
using CourseShare.Services.Repositories;
using CourseShare.Services.Utils;
using CourseShare.Services.ViewModels._UserViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CourseShare.Services.Applications;

public class UserService : IUserService
{
    private const string UserNotFoundMessage = "Không tìm thấy người dùng.";

    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public UserListFilter GetListFilter()
    {
        var roleOptions = CreateRoleOptions(RoleConst.All);
        var allRolesOption = new SelectListItem("Tất cả vai trò", string.Empty);
        roleOptions.Insert(0, allRolesOption);

        var createUser = new CreateUser
        {
            RoleOptions = CreateRoleOptions(RoleConst.Assignable)
        };
        var filter = new UserListFilter
        {
            RoleOptions = roleOptions,
            StatusOptions = EnumHelper.ToSelectList<UserStatusFilter>(),
            CreateUser = createUser
        };
        return filter;
    }

    public async Task<IResultData<UserList>> GetListAsync(GetListUser query, Guid currentUserId)
    {
        var criteria = new GetListUserCriteria
        {
            Keyword = query.Keyword.TrimToNull(),
            Role = query.Role.TrimToNull(),
            Status = query.Status,
            Page = Paging.NormalizePage(query.Page),
            RowsPerPage = GetListUser.DefaultRowsPerPage
        };

        var pagedUsers = await _userRepository.GetListAsync(criteria);
        var userList = new UserList
        {
            Items = pagedUsers.Items.Select(user => ToViewItem(user, currentUserId)).ToList(),
            Paging = pagedUsers.ToPaging()
        };
        return ResultData<UserList>.SuccessData(userList);
    }

    public async Task<IResultData<Guid>> CreateAsync(CreateUser model, Guid currentUserId)
    {
        if (!RoleConst.Assignable.Contains(model.Role))
        {
            return ResultData<Guid>.InvalidField(nameof(CreateUser.Role), "Vai trò không hợp lệ.");
        }

        var email = model.Email.Trim();
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FullName = model.FullName.Trim(),
            CreatedDate = DateTime.UtcNow
        };

        var creationResult = await _userRepository.CreateAsync(user, model.Password, model.Role);
        if (!creationResult.Succeeded)
        {
            var fieldErrors = IdentityErrorFieldMapper.ToFieldErrors(creationResult.Errors, nameof(CreateUser.Password));
            return ResultData<Guid>.InvalidFields(fieldErrors);
        }

        return ResultData<Guid>.SuccessData("Đã thêm người dùng.", user.Id);
    }

    public async Task<IResult> ChangeRoleAsync(ChangeUserRole model, Guid currentUserId)
    {
        if (!RoleConst.Assignable.Contains(model.Role))
        {
            return Result.Failed("Chỉ đổi được giữa vai trò Học viên và Giảng viên.");
        }

        var userResult = await FindChangeableUserAsync(model.UserId, currentUserId,
            "Không thể đổi vai trò của chính mình.", "Không thể đổi vai trò của tài khoản Admin.");
        if (!userResult.IsSuccess)
        {
            return userResult;
        }

        var changeResult = await _userRepository.ChangeRoleAsync(userResult.Data!, model.Role);
        return ToResult(changeResult, $"Đã đổi vai trò thành {AccountService.RoleLabelOf(model.Role)}.");
    }

    public async Task<IResult> LockAsync(LockUser model, Guid currentUserId)
    {
        var userResult = await FindChangeableUserAsync(model.UserId, currentUserId,
            "Không thể khóa chính mình.", "Không thể khóa tài khoản Admin.");
        if (!userResult.IsSuccess)
        {
            return userResult;
        }

        var lockResult = await _userRepository.LockAsync(userResult.Data!);
        return ToResult(lockResult, "Đã khóa tài khoản.");
    }

    public async Task<IResult> UnlockAsync(UnlockUser model, Guid currentUserId)
    {
        var userResult = await FindChangeableUserAsync(model.UserId, currentUserId,
            "Không thể mở khóa chính mình.", "Không thể thay đổi tài khoản Admin.");
        if (!userResult.IsSuccess)
        {
            return userResult;
        }

        var unlockResult = await _userRepository.UnlockAsync(userResult.Data!);
        return ToResult(unlockResult, "Đã mở khóa tài khoản.");
    }

    private async Task<IResultData<ApplicationUser>> FindChangeableUserAsync(Guid userId, Guid currentUserId,
        string selfMessage, string adminMessage)
    {
        if (userId == currentUserId)
        {
            return ResultData<ApplicationUser>.Failed(selfMessage);
        }

        var user = await _userRepository.FindByIdAsync(userId);
        if (user is null)
        {
            return ResultData<ApplicationUser>.NotFound(UserNotFoundMessage);
        }

        var role = await _userRepository.GetRoleAsync(user);
        if (role == RoleConst.Admin)
        {
            return ResultData<ApplicationUser>.Forbidden(adminMessage);
        }

        return ResultData<ApplicationUser>.SuccessData(user);
    }

    private static IResult ToResult(IdentityResult identityResult, string successMessage)
    {
        if (identityResult.Succeeded)
        {
            return Result.Success(successMessage);
        }

        var errorMessage = identityResult.Errors.FirstOrDefault()?.Description ?? "Không lưu được thay đổi.";
        return Result.Failed(errorMessage);
    }

    private static List<SelectListItem> CreateRoleOptions(IReadOnlyList<string> roles)
    {
        var options = new List<SelectListItem>();
        foreach (var role in roles)
        {
            var roleLabel = AccountService.RoleLabelOf(role);
            var option = new SelectListItem(roleLabel, role);
            options.Add(option);
        }

        return options;
    }

    private static UserViewItem ToViewItem(UserItem user, Guid currentUserId)
    {
        var userViewItem = new UserViewItem
        {
            UserId = user.UserId,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role,
            RoleLabel = AccountService.RoleLabelOf(user.Role),
            IsLocked = ApplicationUser.IsPermanentLockout(user.LockoutEnd),
            IsCurrentUser = user.UserId == currentUserId,
            AvatarUrl = MediaUrls.ForAvatar(user.UserId, user.AvatarPath),
            CreatedDate = user.CreatedDate
        };
        return userViewItem;
    }
}
