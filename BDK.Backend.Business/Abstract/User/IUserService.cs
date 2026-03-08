using BDK.Backend.Core.Utilities;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;

namespace BDK.Backend.Business.Abstract
{
    public interface IUserService
    {
        IDataResult<IQueryable<UserVm>> GetListQueryableOdata();
        IResult AddTenantFirstUser(User user, Tenant tenant);
        User GetByMail(string email);
        IDataResult<bool> UserAdminControl();
        IDataResult<User> ActiveStatusChange(Guid id);
        IDataResult<User> Delete(Guid id);
        IDataResult<UserVm> GetById(Guid id);
        IDataResult<User> Update(UserUpdateDto user);
        IDataResult<User> Add(UserAddDto dto);
        IDataResult<User> UpdateAuthority(UserUpdateAuthorityDto user);
    }
}
