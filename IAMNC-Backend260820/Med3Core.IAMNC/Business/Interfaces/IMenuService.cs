using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IMenuService
    {
        Task<MenuTreeResponseDto?> GetUserMenuTree(LoginContext loginContext);
    }
}
