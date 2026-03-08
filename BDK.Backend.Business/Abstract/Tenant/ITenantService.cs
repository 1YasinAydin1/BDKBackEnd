using BDK.Backend.Core.Utilities;
using BDK.Backend.Entities.Dtos;

namespace BDK.Backend.Business.Abstract
{
    public interface ITenantService
    {
        IResult AddWithUser(TenantAddDto dto);
    }
}
