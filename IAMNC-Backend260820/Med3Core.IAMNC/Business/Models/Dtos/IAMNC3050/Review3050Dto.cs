using Med3Core.IAMNC.Business.Models.ApplyFlowDtos;

namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC3050
{
    /// <summary>
    /// 3050 申請單 Dto
    /// </summary>
    public class Review3050Dto
    {
        /// <summary>
        /// 申請日期
        /// </summary>
        public string CreateDate { get; set; }

        /// <summary>
        /// 申請單號
        /// </summary>
        public string ApplyNo { get; set; }

        /// <summary>
        /// 應用系統
        /// </summary>
        public string? ApId { get; set; } = null;

        /// <summary>
        /// 權限複製方式:0:完全取代、1:額外附加
        /// </summary>
        public string CopyType { get; set; }

        /// <summary>
        /// 複製來源帳號代號
        /// </summary>
        public string FromUserId { get; set; }

        /// <summary>
        /// 複製來源帳號名稱
        /// </summary>
        public string FromUserName { get; set; }

        /// <summary>
        /// 複製來源組織單位
        /// </summary>
        public string FromOuId { get; set; }

        /// <summary>
        /// 申請者帳號id(可能多筆)
        /// </summary>
        public string ApplyUserId { get; set; }

        /// <summary>
        /// 申請者帳號名稱(可能多筆)
        /// </summary>
        public string ApplyUserName { get; set; }

        /// <summary>
        /// 申請者帳號名稱(可能多筆)
        /// B111488-翁ＯＯ；B111221-魏ＯＯ
        /// </summary>
        public string ApplyUserNameList { get; set; }

        /// <summary>
        /// 填表人使用者代號
        /// </summary>
        public string CreateUser { get; set; }

        /// <summary>
        /// 填表人使用者名稱
        /// </summary>
        public string CreateName { get; set; }

        /// <summary>
        /// 異動人員代碼
        /// </summary>
        public string TxtUser { get; set; }

        /// <summary>
        /// 異動日期
        /// </summary>
        public string TxtDate { get; set; }

        /// <summary>
        /// 申請人數量
        /// </summary>
        public int ApplyCount { get; set; } = 0;

        /// <summary>
        /// 審查流程步驟記錄
        /// </summary>
        public List<ApplyStepDto> ReviewRecords { get; set; }
    }
}
