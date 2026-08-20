using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Business.Queries;

namespace Med3Core.IAMNC.Business.Models.Dtos
{
    public class CustomRoleApplicationDetailDto
    {
        /// <summary>
        /// 申請單號
        /// </summary>
        public string ApplyNo { get; set; }
        /// <summary>
        /// 申請日期
        /// </summary>
        public string ApplyDate { get; set; }
        /// <summary>
        /// 申請原因
        /// </summary>
        public string ApplyDesc { get; set; }
        /// <summary>
        /// 申請性質 (A=新增, U=異動)
        /// </summary>
        public string ApplyType { get; set; }
        /// <summary>
        /// 流程狀態
        /// </summary>
        public string CurrentFlowOrder { get; set; }
        public string CurrentFlowOrderName { get; set; }
        public string DecideDate { get; set; }
        public string DecideMark { get; set; }
        public string DecideMarkName { get; set; }

        public string SystemId { get; set; }
        public string SubmitBranchCode { get; set; }
        /// <summary>
        /// 申請人代碼
        /// </summary>
        public string SubmitterId { get; set; }
        /// <summary>
        /// 申請人姓名
        /// </summary>
        public string SubmitterName { get; set; }

        /// <summary>
        /// 單位代號
        /// </summary>
        public string SubmitOuId { get; set; }
        /// <summary>
        /// 單位名稱
        /// </summary>
        public string SubmitOuName { get; set; }
        /// <summary>
        /// 功能權利清單
        /// </summary>
        public List<CustomFunctionDto> FunctionList { get; set; } = new();
        /// <summary>
        /// 會審單位清單
        /// </summary>
        public List<OrganizationDto> JointReviewList { get; set; } = new();
        /// <summary>
        ///  會審單位清單(審核資料)
        /// </summary>
        public List<JonintReviewListDto> jonintReviewOrderList { get; set; } = new ();
        /// <summary>
        /// 角色代碼
        /// </summary>
        public string RoleId { get; set; }
        public string RoleName { get; set; }
        public string RoleDesc { get; set; }
        /// <summary>
        /// 角色種類
        /// </summary>
        public string RoleKind { get; set; }
        /// <summary>
        /// 角色類別(預設:1,自訂:2)
        /// </summary>
        public string RoleType { get; set; }
    }

    public class CustomFunctionDto
    {
        public string FunctionId { get; set; }
        public string FunctionName { get; set; }
        public string FunctionDesc { get; set; }
        public List<string>? MgrOuId { get; set; }
        public string DataTxtMark { get; set; } // 異動
        public bool IsSensitiveMark { get; set; }   // 機敏標記         
        public List<string>? ButtonId { get; set; } // 異動，新增按鈕id列表
}
}
