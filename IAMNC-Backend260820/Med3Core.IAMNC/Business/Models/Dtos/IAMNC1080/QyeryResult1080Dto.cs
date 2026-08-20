namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC1080
{
    public class QyeryResult1080Dto
    {
        /// <summary>資料識別KEY</summary>
        public string Row_Id { get; set; }

        /// <summary>轉調離職人員代號</summary>
        public string UserId { get; set; }

        /// <summary>轉調離職人員名稱</summary>
        public string UserName { get; set; }

        /// <summary>轉調離職類別</summary>
        public string LeaveKind { get; set; }

        /// <summary>轉調離職日期</summary>
        public string LeaveDate { get; set; }

        /// <summary>轉調單位代號</summary>
        public string OuId { get; set; }

        /// <summary>轉調單位名稱</summary>
        public string OuName { get; set; }

        /// <summary>處理註記; N:9002未處理; Y:9002已處理</summary>
        public string ProcMark { get; set; }

        /// <summary>建立日期(轉成民國年月日)</summary>
        public string CreateDate { get; set; }

        /// <summary>建立人員</summary>
        public string CreateUserId { get; set; }

        /// <summary>建立人員名稱</summary>
        public string CreateUserName { get; set; }

        /// <summary>異動日期(轉成民國年月日)</summary>
        public string TxtDate { get; set; }

        /// <summary>異動人員</summary>
        public string TxtUserId { get; set; }

        /// <summary>異動人員名稱</summary>
        public string TxtUserName { get; set; }

        /// <summary>處理人員</summary>
        public string ProcUserId { get; set; }

        /// <summary>處理人員(轉成民國年月日)</summary>
        public string ProcDate { get; set; }
    }
}
