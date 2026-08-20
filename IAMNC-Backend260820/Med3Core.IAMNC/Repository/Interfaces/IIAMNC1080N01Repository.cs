using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1080;
using Med3Core.IAMNC.Business.Queries.IAMNC1080;
using Med3Core.IAMNC.Domain.Entity;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMNC1080N01Repository
    {
        /// <summary>
        /// 更新/刪除前先檢查是否有資料存在，是否可更新/刪除
        /// </summary>
        /// <param name="UserId"></param>
        /// <param name="LeaveDate"></param>
        /// <param name="LeaveKind"></param>
        /// <param name="Action">
        /// I => 新增
        /// U => 更新
        /// D => 刪除
        /// </param>
        /// <returns>
        /// true : 可更新/刪除
        /// false : 不可更新/刪除
        /// </returns>
        Task<bool> CheckUserExterCanEdit(string UserId, string LeaveDate, string LeaveKind, string Action);

        /// <summary>
        /// 利用 ROWID 查詢單筆，取得目前資料，主要是用於更新/刪除前
        /// </summary>
        Task<QyeryResult1080Dto> GetUserExterDetailByRowId(string RowId);

        /// <summary>
        /// 查詢列表
        /// </summary>
        Task<PagedEntityResult<QyeryResult1080Dto>> GetUserExterList(IAMNC1080QueryDto QueryDto, LoginContext loginContext);

        /// <summary>
        /// 查詢單筆
        /// </summary>
        Task<QyeryResult1080Dto> GetUserExterDetail(string UserId, string LeaveDate, string LeaveKind);

        /// <summary>
        /// 新增
        /// </summary>
        Task<int> CreateUserExter(IAMNC1080AddDto AddDto, LoginContext loginContext);

        /// <summary>
        /// 更新
        /// </summary>
        Task<int> UpdateUserExter(IAMNC1080AddDto AddDto, string Row_Id, LoginContext loginContext);

        /// <summary>
        /// 刪除
        /// </summary>
        Task<int> DeleteUserExter(string RowId, LoginContext loginContext);
    }
}
