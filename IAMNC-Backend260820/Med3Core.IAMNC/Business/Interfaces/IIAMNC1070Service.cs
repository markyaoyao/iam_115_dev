using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1070;
using Med3Core.IAMNC.Business.Queries.IAMNC1070;
using Med3Core.IAMNC.Business.ViewModel;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMNC1070Service
    {
        /// <summary>
        /// 查詢列表
        /// </summary>
        Task<ApiResponseVM<object>> GetAgentTypeList(LoginContext loginContext, IAMNC1070QueryDto QueryDto);

        /// <summary>
        /// 讀取單筆
        /// </summary>
        Task<ApiResponseVM<object>> GetAgentTypeDetail(string TypeId);

        /// <summary>
        /// 新增
        /// </summary>
        Task<ApiResponseVM<object>> CreateAgentType(IAMNC1070AddDto AddDto, LoginContext loginContext);

        /// <summary>
        /// 更新
        /// </summary>
        Task<ApiResponseVM<object>> UpdateAgentType(IAMNC1070AddDto AddDto, LoginContext loginContext);

        /// <summary>
        /// 刪除
        /// </summary>
        Task<ApiResponseVM<int>> DeleteAgentType(string TypeId, LoginContext loginContext);
    }
}
