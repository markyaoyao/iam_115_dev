using Pipelines.Sockets.Unofficial.Arenas;

namespace Med3Core.IAMNC.Business.Models.ApplyFlowDtos
{
    public class ApplyFlowCtrl
    {
        public ApplyFlowCtrl()
        {
            InitDefault();
        }

        /*
        public ApplyFlowCtrl(string applyNo, string formType, string applyType,int stepNo, string? applyDesc, string submitterId, string submitterBranchCode, bool multiUserMark)
        {
            InitDefault();
            ApplyNo = applyNo;
            FormType = formType;
            ApplyType = applyType;
            ApplyDesc = applyDesc;
            AgentUserId = submitterId;
            AgentBranchCode = submitterBranchCode;
            MultiUserMark = multiUserMark;
            StepNo = stepNo;
        }
        */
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
            StepNo = 0;
        }


        public bool ResultAgree { get; set; }
        public bool ResultExecureMark { get; set; }

        public string? ResultMessage { get; set; }

        public bool ResultError { get; set; }

        //public ReviewResult 

        // 送件者 Submmiter
      //  public string AgentBranchCode { get; set; } // 送件者分區別
     //   public string AgentUserId { get; set; } // 送件者代號
     //   public string AgentOuId { get; set; } // 送件者組織代號
    //    public string AgentOrgLevel { get; set; } // 送件者職等

        //  申請使用者 Applyer
        public string? ApplyBranchCode { get; set; }  // 使用者分區別
        public string? ApplyerId { get; set; } // 使用者代碼 -- 多人申請取第一位
        public string? ApplyOuId { get; set; } // 使用者組織代碼 -- 多人申請取第一位

        // ApplyInfo
        public string ApplyNo { get; set; } // 申請表單編號

        public int   SeqNo { get; set; } // 申請表單(會審)序號
        public int   StepNo { get; set; } // 申請表單序號依主表單0
        public string BusCode { get; set; } // 系統代碼
        public string FormType { get; set; } // 申請表單類別
        public string ApplyType { get; set; } // 申請類型
     //   public string? ApplyDesc { get; set; } // 申請原因說明
        public bool JointReveiwMark { get; set; } // 會審
        public bool MultiUserMark { get; set; } // 多人申請註記

        // FlowCtrl
        public string ThisReviewOrder { get; set; }
        public int ThisStepNo { get; set; }
        public string ThisReviewBranchCode { get; set; }
        public string ThisReviewOuId { get; set; }
        public string ThisReviewerId { get; set; }
        public string ThisReviewOrgLevel { get; set; }

        public string? ThisExecBranchCode { get; set; }
        public string? ThisExecReviewerId { get; set; }
        public string? ThisExecReviewOuId { get; set; }

        public string NextReviewOrder { get; set; } // 下一個審核階段
        public int NextStepNo { get; set; }
        public string? NextReviewBranchCode { get; set; } // 下一個審核者分區別
        public string? NextReviewerId { get; set; } // 下一個審核者代碼
        public string? NextReviewerName { get; set; }
        public string? NextReviewOuId { get; set; }
        public string? NextReviewOuName { get; set; }
        public string? NextReviewOrgName { get; set; }
        public string? NextReviewOrgLevel { get; set; } // 下一個審核者職等

        // CreaterInfo
        public string TxtSourseID { get; set; }  // 來自哪個code的資料
        
        /// <summary>
        /// 審核註記
        /// 0-未審查、1-同意、2-不同意
        /// </summary>
        public string DecideMark { get; set; }       // 審查決定
        
        public string ReviewComment { get; set; }        // 審查意見
        
       // public string? JointReviewReason { get; set; }
        public string? Memo { get; set; }
        public string SendHigherApproval { get; set; }   // 是否送上級主管決行
        public string LoginUserId { get; set; }          // 當前登入者ID

        // 白名單
        public string? ResetPwdMark { get; set; } //重設密碼註記
        public string? WListMark { get; set; } //白名單註記
        public DateTime? WListSDate { get; set; } //白名單起日
        public DateTime? WListEDate { get; set; } //白名單迄日

        public string? UserRoleBranchCode { get; set; }

        /// <summary>
        /// 為新流程增加的欄位
        /// </summary>
        
        //public string? SeqNo { get; set; }   //表單序號         
        public string? ApplyDate { get; set; }  //申請日期

        /// <summary>
        /// 審核流程標註
        ///1:申請(填表送件)
        ///2:主管初核
        ///3:初核會審(主管初核完成後)
        ///4.會審結束
        ///9:結案(核定決行/不同意)               
        ///</summary>
        public string? FlowStatus { get; set; }  
        public DateTime? ReviewDate { get; set; }
        public string? ExecureMark { get; set; }  //決行註記 Y/N
        public string? ProxyId { get; set; }   //代理人帳號
        public string? CreateUser { get; set; }
        public string? CreateDate { get; set; }
        public string? TxtUser { get; set; }
        public string? TxtDate { get; set; }
        public string? TxtMark { get; set; }  //紀錄類型 I:新增;U更新;D刪除
        public string? LogUser { get; set; }
        public string? LogDate { get; set; }


    }
 



}
