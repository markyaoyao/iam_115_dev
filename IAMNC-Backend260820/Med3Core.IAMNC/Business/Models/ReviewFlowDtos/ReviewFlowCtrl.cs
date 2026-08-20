namespace Med3Core.IAMNC.Business.Models.ReviewFlowDtos
{
    public class ReviewFlowCtrl
    {
        public ReviewFlowCtrl()
        {
            InitDefault();
        }

        public ReviewFlowCtrl(string applyNo, string formType, string applyType, string? applyDesc, string submitterId, string submitterBranchCode, bool multiUserMark)
        {
            InitDefault();
            ApplyNo = applyNo;
            FormType = formType;
            ApplyType = applyType;
            ApplyDesc = applyDesc;
            SubmitterId = submitterId;
            SubmitBranchCode = submitterBranchCode;
            MultiUserMark = multiUserMark;
        }

        private void InitDefault()
        {
            ThisReviewOrder = "A0";
            NextReviewOrder = "A1";
            BusCode = "IAM";
            DecideMark = "0";
            ReviewComment = string.Empty;
            Memo = null;
            SendHigherApproval = string.Empty;
            LoginUserId = string.Empty;
        }

        // 送件者 Submmiter
        public string SubmitBranchCode { get; set; } // 送件者分區別
        public string SubmitterId { get; set; } // 送件者代號
        public string SubmitOuId { get; set; } // 送件者組織代號
        public string SubmitOrgLevelId { get; set; } // 送件者職等

        // 使用者 Applyer
        public string? ApplyBranchCode { get; set; }  // 使用者分區別
        public string? ApplyerId { get; set; } // 使用者代碼 -- 多人申請取第一位
        public string? ApplyOuId { get; set; } // 使用者組織代碼 -- 多人申請取第一位

        // ApplyInfo
        public string ApplyNo { get; set; } // 申請表單編號
        public string BusCode { get; set; } // 系統代碼
        public string FormType { get; set; } // 申請表單類別
        public string ApplyType { get; set; } // 申請類型
        public string? ApplyDesc { get; set; } // 申請原因說明
        public bool JointReveiwMark { get; set; } // 會審
        public bool MultiUserMark { get; set; } // 多人申請註記

        // FlowCtrl
        public string ThisReviewOrder { get; set; }
        public string ThisStepNo { get; set; }
        public string ThisReviewBranchCode { get; set; }
        public string ThisReviewOuId { get; set; }
        public string ThisReviewerId { get; set; }
        public string ThisReviewOrgLevelId { get; set; }

        public string ThisExecBranchCode { get; set; }
        public string ThisExecReviewerId { get; set; }
        public string ThisExecReviewOuId { get; set; }
        public string NextReviewOrder { get; set; } // 下一個審核階段
        public string NextStepNo { get; set; }
        public string? NextReviewBranchCode { get; set; } // 下一個審核者分區別
        public string? NextReviewerId { get; set; } // 下一個審核者代碼
        public string? NextReviewerName { get; set; }
        public string? NextReviewOuId { get; set; }
        public string? NextReviewOuName { get; set; }
        public string? NextReviewOrgName { get; set; }
        public string? NextReviewOrgLevelId { get; set; } // 下一個審核者職等

        // CreaterInfo
        public string TxtSourseID { get; set; }  // 來自哪個code的資料

        // 決定相關欄位
        public string DecideMark { get; set; }       // 審查決定
        public string ReviewComment { get; set; }        // 審查意見
        public string JointReviewMark { get; set; }      // 會審註記
        public string? JointReviewReason { get; set; }
        public string? Memo { get; set; }
        public string SendHigherApproval { get; set; }   // 是否送上級主管決行
        public string LoginUserId { get; set; }          // 當前登入者ID

        // 白名單
        public string? ResetPwdMark { get; set; } //重設密碼註記
        public string? WListMark { get; set; } //白名單註記
        public DateTime? WListSDate { get; set; } //白名單起日
        public DateTime? WListEDate { get; set; } //白名單迄日

        public string? UserRoleBranchCode { get; set; }
    }
}
