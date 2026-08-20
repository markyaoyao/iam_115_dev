using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1070;
using Med3Core.IAMNC.Business.Queries.IAMNC1070;
using Med3Core.IAMNC.Domain.Entity;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMNC1070N01Repository
    {
        /// <summary>
        /// 檢查 TYPE_ID 是否已存在
        /// </summary>
        Task<bool> CheckTypeIdExists(string TypeId);

        /// <summary>
        /// 檢查是否有業務類別已經被代理人的單據使用，已使用就不可以刪除
        /// </summary>
        Task<bool> CheckTypeIdExistsIn1060(string TypeId);

        /// <summary>
        /// 查詢列表
        /// </summary>
        Task<PagedEntityResult<QyeryResult1070Dto>> GetAgentTypeList(IAMNC1070QueryDto QueryDto, LoginContext loginContext);

        /// <summary>
        /// 取得單筆
        /// </summary>
        Task<QyeryResult1070Dto> GetAgentTypeDetail(string TypeId);

        /// <summary>
        /// 新增
        /// </summary>
        Task<int> CreateAgentType(IAMNC1070AddDto AddDto, LoginContext loginContext);

        /// <summary>
        /// 更新
        /// </summary>
        Task<int> UpdateAgentType(IAMNC1070AddDto AddDto, LoginContext loginContext);

        /// <summary>
        /// 刪除
        /// </summary>
        Task<int> DeleteAgentType(string TypeId, LoginContext loginContext);
    }
}
