using Med3Core.IAMNC.Business.Interfaces;
using System.Text.Json.Serialization;

namespace Med3Core.IAMNC.Business.Queries.IAMNC2050
{
    public class InsertCopyPermissionsDto: IApplyFlowSource
    {
        [JsonIgnore]
        public bool IsNewFlowCase { get; set; } = true;

        /// <summary>
        /// 申請表單類別: E-複製他人權限申請表單
        /// </summary>
        public string FormType { get; set; } = "E";

        /// <summary>
        /// 申請類型,A-新增、D-移除
        /// </summary>
        public string ApplyType { get; set; }


        public string ApplyDate { get; set; }
        public string? ApplyDesc { get; set; }

        public string? BranchCode { get; set; }

        /// <summary>
        /// 填表人
        /// </summary>
        public string AgentBranchCode { get; set; }
        public string AgentUserId { get; set; }
        public string AgentOuId { get; set; }       

        /// <summary>多人申請註記</summary>
        [JsonIgnore]
        public string? MultiUserMark { get; set; }

        /// <summary>會審註記</summary>
        [JsonIgnore]
        public string? JointTrailMark { get; set; }

        /// <summary>批核層級</summary>
        [JsonIgnore]
        public string? ApproLevel { get; set; }

        /// <summary>審核流程說明</summary>
        [JsonIgnore]
        public string? FlowStatus { get; set; }

        /// <summary>審核註記</summary>
        [JsonIgnore]
        public string? ReviewMark { get; set; }

        /// <summary>審核意見</summary>
        [JsonIgnore]
        public string? ReviewDesc { get; set; }

        /// <summary>本審查單位</summary>
        [JsonIgnore]
        public string? ReviewOuId { get; set; }

        /// <summary>此Reviewer的分行代碼</summary>
        [JsonIgnore]
        public string? ReviewBranchCode { get; set; }

        /// <summary>決行註記</summary>
        [JsonIgnore]
        public string? ExecureMark { get; set; }

        /// <summary>下一關審核人員帳號</summary>
        [JsonIgnore]
        public string? NextReviewId { get; set; }

        /// <summary>下一關批核層級</summary>
        [JsonIgnore]
        public string? NextApproLevel { get; set; }

        /// <summary>下一關審核人員組織單位</summary>
        [JsonIgnore]
        public string? NextOuId { get; set; }

        /// <summary>下一關審核人員業務組別</summary>
        [JsonIgnore]
        public string? NextBranchCode { get; set; }

        /// <summary>代理人</summary>
        [JsonIgnore]
        public string? ProxyId { get; set; }

        /// <summary>填表人</summary>
        public string? CreateUser { get; set; }
         
        /// <summary>
        /// 申請系統代碼
        /// </summary>
        public string ApId { get; set; }      

        /// <summary>
        /// 申請者組織單位代碼
        /// </summary>
        public string ApplyOuId { get; set; }

        /// <summary>
        /// 申請者代碼，用；分隔
        /// EX: B110236-顏Ｏ慧；B110190-張Ｏ基
        /// </summary>
        public string ApplyUserId { get; set; }

        /// <summary>
        /// 申請者(們)
        /// </summary>
        [JsonIgnore]
        public List<string>? SelectedUsersId { get; set; } = [];

        /// <summary>
        /// 填表人職等
        /// </summary>
        [JsonIgnore]
        public string? SubmitOrgLevelId { get; set; }

        /// <summary>
        /// 複製來源-組織代碼
        /// </summary>
        public string? CopyOuId { get; set; }

        /// <summary>
        /// 複製來源-使用者代碼
        /// </summary>
        public string? CopyUserId { get; set; }

        /// <summary>
        /// 權限複製方式:1:完全取代、2:額外附加
        /// </summary>
        public string CopyType { get; set; }

        /// <summary>
        /// USER_DETAIL 資料集合
        /// 2050 不需要
        /// </summary>
        [JsonIgnore]
        public List<UserDetailInsertDto>? UserDetailList { get; set; } = new List<UserDetailInsertDto>();

        /// <summary>
        /// ApplyAcctReset
        /// 2050不需要
        /// </summary>
        public ApplyAcctResetDto ApplyAcctReset { get; set; } = new ApplyAcctResetDto();
    }
}
