using Med3Core.IAMNC.Domain.Entity;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IMenuRepository
    {
        Task<List<MenuFunctionEntity?>> GetUserMenuFunctions(string loginbranchCode, string loginUserId, string systemId, string busCode);

    }
}
