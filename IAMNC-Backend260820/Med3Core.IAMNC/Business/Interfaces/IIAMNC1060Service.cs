using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1060;
using Med3Core.IAMNC.Business.Queries.IAMNC1060;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain.Entity;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMNC1060Service
    {
        Task<ApiResponseVM<InitData1060Dto>> InitData(LoginContext loginContext);

        /// <summary>
        /// 讀取代理人設定基本資訊
        /// </summary>
        Task<ApiResponseVM<object>> GetDelegate(LoginContext loginContext, IAMNC1060QueryDto QueryDto);

        /// <summary>
        /// 讀取單筆代理人設定基本資訊
        /// </summary>
        Task<ApiResponseVM<object>> GetDelegateDetail(string RowId);

        /// <summary>
        /// 新增代理人設定基本資訊
        /// </summary>
        Task<ApiResponseVM<Update1060ResultDto>> CreateDelegate(IAMNC1060AddDto AddDto, LoginContext loginContext);

        /// <summary>
        /// 更新代理人設定基本資訊
        /// </summary>
        Task<ApiResponseVM<Update1060ResultDto>> UpdateDelegate(IAMNC1060UpdateDto UpDto, LoginContext loginContext);

        /// <summary>
        /// 刪除代理人設定基本資訊
        /// </summary>
        Task<ApiResponseVM<int>> DeleteDelegate(string RowId, LoginContext loginContext);

        Task<ApiResponseVM<PagedEntityResult<UserSameOuid1060Dto>>> GetUsers(IAMNC1060QueryUnitDto query);
    }
}
