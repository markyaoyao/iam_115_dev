using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC3050;

namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC3050
{
    public class PermissionReviewCopyBody
    {


        public Review3050Dto ApplyUser { get; set; } = new Review3050Dto();
        /// <summary>
        /// 分區代碼清單
        /// </summary>
        public List<OptionDto> BranchCodeList { get; set; } = new List<OptionDto>();
        
        /// <summary>
        /// 系統代碼清單
        /// </summary>
        public List<OptionDto> SystemCodeList { get; set; } = new List<OptionDto>();
        
        /// <summary>
        /// 審查階層清單
        /// </summary>
        public List<OptionDto> ReviewOrderList { get; set; } = new List<OptionDto>();
        
        /// <summary>
        /// 可複製的使用者清單
        /// </summary>
        public List<UserWithOrgIdDto> CopyUserList { get; set; } = new List<UserWithOrgIdDto>();
        
        /// <summary>
        /// 已申請的角色清單
        /// </summary>
        public List<AppliedRolesEntity> AppliedRoles { get; set; } = new List<AppliedRolesEntity>();
        
        /// <summary>
        /// 已申請的使用者清單
        /// </summary>
        public List<AppliedUsersEntity> AppliedUsers { get; set; } = new List<AppliedUsersEntity>();
        
        /// <summary>
        /// 複製權限申請明細
        /// </summary>
        public Review3050Dto ApplyPermCopy { get; set; }
    }
}
