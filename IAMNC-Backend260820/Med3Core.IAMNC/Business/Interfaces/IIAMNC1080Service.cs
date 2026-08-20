using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1080;
using Med3Core.IAMNC.Business.Queries.IAMNC1080;
using Med3Core.IAMNC.Business.ViewModel;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMNC1080Service
    {
        /// <summary>
        /// 初始化資料
        /// </summary>
        Task<ApiResponseVM<InitData1080Dto>> InitData(LoginContext loginContext);

        /// <summary>
        /// 查詢列表
        /// </summary>
        Task<ApiResponseVM<object>> GetUserExterList(LoginContext loginContext, IAMNC1080QueryDto QueryDto);

        /// <summary>
        /// 查詢單筆
        /// </summary>
        Task<ApiResponseVM<object>> GetUserExterDetail(string UserId, string LeaveDate, string LeaveKind);

        /// <summary>
        /// 新增
        /// </summary>
        Task<ApiResponseVM<object>> CreateUserExter(IAMNC1080AddDto AddDto, LoginContext loginContext);

        /// <summary>
        /// 更新
        /// </summary>
        Task<ApiResponseVM<object>> UpdateUserExter(IAMNC1080AddDto AddDto, string RowId, LoginContext loginContext);

        /// <summary>
        /// 刪除
        /// </summary>
        Task<ApiResponseVM<object>> DeleteUserExter(string RowId, LoginContext loginContext);
    }
}
