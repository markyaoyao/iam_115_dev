using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.ApplyFlowDtos;
using System.Data;
using System.Text;

namespace Med3Core.IAMNC.Business.EF.Service.ApplyFlow
{
    public partial class IAMNCApplyFlowService
    {
        #region SendMail
        public async Task<int> SendReviewMail(IDbTransaction transaction, string applyNo, ApplyFlowCtrlDto ctrl, string errorMsg = "")
        {
            try
            {
                // Validate input  
                if (string.IsNullOrEmpty(applyNo))
                    return SetError(ref errorMsg, "1：申請單號空值錯誤");

                if (string.IsNullOrEmpty(ctrl.TxtSourseID))
                    return SetError(ref errorMsg, "2：來源應用程式代碼空值錯誤");

                if (string.IsNullOrEmpty(ctrl.NextReviewOrder))
                    return SetError(ref errorMsg, "3：審查層級別不可為空值");

                // 讀取審查申請單資料  
                var reviewData = await _repository.GetApplicationData(applyNo);
                if (reviewData == null)
                {
                    return SetError(ref errorMsg, "4：查無申請表單資料");
                }

                // 取得審查結果  
                var reviewResult = await _repository.GetReviewResult(applyNo);
                if (reviewResult == null)
                {
                    return SetError(ref errorMsg, "5：查無審查結果資料");
                }

                // Determine review role  
                string sendExmRole = DetermineReviewRole(ctrl.NextReviewOrder);

                // 取得審核者名單  
                var reviewUsers = await _repository.GetReviewRoleUsers(
                    ctrl.NextReviewOrder,
                    reviewData.ApplyBranchCode,
                    reviewData.SubmitBranchCode,
                    sendExmRole,
                    ctrl.ReviewUserId
                );


                if (reviewUsers == null)
                {
                    return 0;
                }

                // Prepare email content  
                string subject = PrepareEmailSubject(applyNo, ctrl, reviewData, reviewResult);
                string content = PrepareEmailContent(applyNo, ctrl, reviewData, reviewResult);

                // Send emails  

                int sendCount = 0;
                // 寫入IAM寄件明細檔
                foreach (string userId in reviewUsers)
                {
                    // 檢查讀取排除發信名單

                    // objSendMail.BatchNo = IAMFlowLib.IAMILogNo ' 讀取本次流水批號
                    // 處理 IEnumerable<string> 的邏輯  
                    var emailDetail = new ReviewEmail
                    {
                        UserId = userId,
                        RecvUsrID = userId,
                        ApSourceID = ctrl.TxtSourseID,
                        //QueryIndex = $"{ctrl.TxtSourseID}_{batchNo}",
                        Email = string.Empty // 清空內容
                    };

                    //寄信
                    sendCount++;
                }

                // 如果有成功寄件，更新寄件主檔
                if (sendCount > 0)
                {
                    var emailMaster = new ReviewEmail
                    {
                        // objSendMail.BatchNo = IAMFlowLib.IAMILogNo ' 讀取本次流水批號
                        Subject = subject,
                        Content = content,
                        SendCount = sendCount.ToString(),
                        ApSourceID = ctrl.TxtSourseID,
                        SendUserName = string.Empty,
                        //QueryIndex = $"{ctrl.TxtSourseID}_{batchNo}"
                    };

                    //int masterResult = await WriteMasterToBatchMail(transaction, emailMaster);
                    //if (masterResult != 0)
                    //{
                    //    throw new Exception("IAM_WriteMasterToBatchMail 失敗");
                    //}
                }

                //return sendCount;

                return 0; // Success  
            }
            catch (Exception ex)
            {
                errorMsg = ex.ToString();
                return 9; // Error  
            }
        }
        #endregion

        #region Private
        private int SetError(ref string errorMsg, string message)
        {
            errorMsg = message;
            return int.Parse(message.Split('：')[0]);
        }

        // 查詢檢查角色
        private string DetermineReviewRole(string exmLevel)
        {
            return exmLevel switch
            {
                "A1" => "IAM_EXM_A1", //申請單位主管
                "B1" => "IAM_EXM_B1", //資訊管理
                "C1" => "IAM_EXM_C1", //作管(資訊規劃科)人員
                "C2" => "IAM_EXM_C2", //作管(資訊規劃科)單位主管
                "M" or "Z" => "A0",
                _ => string.Empty
            };
        }

        // Email主旨
        private string PrepareEmailSubject(string applyNo, ApplyFlowCtrlDto ctrl, ApplyDataDto data, ReviewResult result)
        {
            string subject = $"醫療IAM權限申請單({applyNo})";
            if (ctrl.NextReviewOrder == "Z")
            {
                subject += "處理完畢通知";
                if (result.DecideMark != "1")
                {
                    subject += $"({result.DecideName})";
                }

                subject += $"{data.CreateDate} 申請";
            }
            else if (ctrl.NextReviewOrder == "M")
            {
                subject += "已授權通知";
                subject += $"{data.CreateDate} 申請";
            }
            else
            {
                subject += "待處理通知";
                subject += $"{data.CreateDate} 申請";
            }

            return subject;
        }

        // Email內容
        private string PrepareEmailContent(string applyNo, ApplyFlowCtrlDto ctrl, ApplyDataDto data, ReviewResult result)
        {
            var content = new StringBuilder();
            content.AppendLine($"處理層級別：{ctrl.NextReviewOrder}");
            content.AppendLine($"申請日期：{data.CreateDate}");
            content.AppendLine($"表單類別：{data.FormType}");
            content.AppendLine($"表單編號：{applyNo}");
            content.AppendLine($"填 表 人：{data.SubmitterId} {data.SubmitterName}");
            content.AppendLine($"申請原因：{data.ApplyDesc}");

            if (ctrl.NextReviewOrder == "Z")
            {
                content.AppendLine($"核定日期：{result.ReviewDate}");
                content.AppendLine($"核定結果：{result.DecideMark} {result.DecideName}");
                content.AppendLine($"核定意見：{result.ReviewComment}");
            }
            else
            {
                content.AppendLine("請點擊下方[醫療資訊系統]入口網址，以登入審查申請資料：");
                content.AppendLine($"{data.SubmitBranchCode}");
                content.AppendLine("【備註】：");
                content.AppendLine("\t(1).煩請登入後至「IAM應用系統權限管控子系統」->「51000電子化權限審查」->「I5100權限審查作業」執行審查。");
                content.AppendLine("\t(2).茲因批次發信作業於每半小時啟動執行一次，故會延遲收到本信件。");
            }

            return content.ToString();
        }
    }
    #endregion Private

}