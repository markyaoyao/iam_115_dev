using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Infrastructure.Helpers;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Oth.Common.Interfaces;

namespace Med3Core.IAMNC.Domain.Entity.IAMNC2030
{
    public class UserAccountChangeApplicationEntity
    {
        /// <summary>申請單號</summary>
        public string ApplyNo { get; set; }

        /// <summary>表單類型</summary>
        public string FormType { get; set; }

        /// <summary>申請類型</summary>
        public string ApplyType { get; set; }

        /// <summary>使用者ID</summary>
        public string? ApplyUserId { get; set; }

        /// <summary>使用者名稱</summary>
        public string? ApplyUserName { get; set; }

        /// <summary>分區別</summary>
        public string ApplyBranchCode { get; set; }

        /// <summary>使用者組織單位</summary>
        public string? ApplyOuId { get; set; }

        /// <summary>申請說明</summary>
        public string? ApplyDesc { get; set; }

        /// <summary>代理人ID</summary>
        public string? SubmitterId { get; set; }

        /// <summary>代理人姓名</summary>
        /// 
        public string? SubmitterName { get; set; }

        /// <summary>代理分區別</summary>
        public string? SubmitterBranchCode { get; set; }

        /// <summary>代理人所屬單位</summary>
        public string? SubmitterOuId { get; set; }

        /// <summary></summary>
        public string? SubmitterOrgLevelId { get; set; }

        /// <summary>流程狀態</summary>
        public string? FlowStatus { get; set; }

        /// <summary>流程狀態名稱</summary>
        public string? FlowStatusName { get; set; }

        /// <summary>申請日期</summary>
        public string? ApplyDate { get; set; }

        /// <summary>核定日期</summary>
        public string? DecideDate { get; set; }

        /// <summary>核定註記</summary>
        public string? DecideMark { get; set; }

        /// <summary>核定註記名稱</summary>
        public string? DecideMarkName { get; set; }

        /// <summary>起始日期</summary>
        public string? SDate { get; set; }

        /// <summary>結束日期</summary>
        public string? EDate { get; set; }

        /// <summary>多人申請註記</summary>
        public string? MultiUserMark { get; set; }


        /// <summary>使用者類別</summary>
        public string? UserKind { get; set; }

        /// <summary>主管帳號</summary>
        public string? MgrUserId { get; set; }

        /// <summary>主管名稱</summary>
        public string? MgrUserName { get; set; }

        /// <summary>使用者描述</summary>
        public string? UserDesc { get; set; }

        /// <summary>重設密碼註記</summary>
        public string? ResetPwdMark { get; set; }

        /// <summary>白名單註記</summary>
        public string? WListMark { get; set; }

        /// <summary>白名單開始日期</summary>
        public string? WListSDate { get; set; }

        /// <summary>白名單結束日期</summary>
        public string? WListEDate { get; set; }

        /// <summary>印表機群組</summary>
        public string? PrinterGroup { get; set; }       
    }
}
