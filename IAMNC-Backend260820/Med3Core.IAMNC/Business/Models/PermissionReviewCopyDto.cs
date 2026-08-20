using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;

namespace Med3Core.IAMNC.Business.Models
{
    public class PermissionReviewCopyDto
    {
        
            public string ThisReviewOrder { get; set; }
            public string ThisReviewOrderName { get; set; }
            public string ApplyDate { get; set; }
            public string ApplyNo { get; set; }
            public string SubmitBranchCode { get; set; }
            public string SubmitterId { get; set; }
            public string SubmitterName { get; set; }
            public string SubmitOuId { get; set; }
            public string SubmitOuName { get; set; }
            public string SystemId { get; set; }
            public string ApplyType { get; set; }
            public string SDate { get; set; }
            public string EDate { get; set; }
            public bool MultiUserMark { get; set; }
            public string ApplyerId { get; set; }
            public string ApplyerName { get; set; }
            public string ApplyDesc { get; set; }
            public int AppliedUsersCount { get; set; }
            public int AppliedRolesCount { get; set; }
            public bool IsDecisionAuthorized { get; set; }
            public bool IdEnable { get; set; }
            public string CopyOuId { get; set; }
            public string CopyOuName { get; set; }
            public string CopyUserId { get; set; }
            public string CopyUserName { get; set; }
            public string UserRoleBranchCode { get; set; }

            public List<AppliedCopyUser> AppliedUsers { get; set; }
            public List<AppiedRoleDto> AppliedRoles { get; set; }
            public List<OptionDto> CopyUserList { get; set; }

            //審查流程紀錄
            public List<ReviewStepDto> ReviewRecords { get; set; }
            public List<OptionDto> BranchCodeList { get; set; }
            public List<OptionDto> SystemCodeList { get; set; }

            /// <summary>
            /// 權限複製方式:1:完全取代、2:額外附加
            /// </summary>
            public string CopyType { get; set; }
        }

       public class AppliedCopyUser
       {
            public string UserId { get; set; }
            public string UserName { get; set; }
            public string OuId { get; set; }
            public string OuName { get; set; }
            public string ValidSDate { get; set; }
            public string ValidEDate { get; set; }
      }
    
}
