namespace Med3Core.IAMNC.Business.Queries.IAMNC4010
{
    public class BulletinListItemDto
    {

        /// <summary>iami_bulletin.msg_seq</summary>
        public int MsgSeq { get; set; }

        /// <summary>系統別</summary>
        public string ApId { get; set; } = default!;

        /// <summary>系統名稱</summary>
        public string? ApName { get; set; }

        /// <summary>呈現方式代碼（'1'、'2'、'X'…）</summary>
        public string DisplayType { get; set; } = default!;

        /// <summary>公告主旨</summary>
        public string Subject { get; set; } = default!;

        /// <summary>公告起日</summary>
        public string? ValidSDate { get; set; }

        /// <summary>公告迄日</summary>
        public string? ValidEDate { get; set; }

        /// <summary>更新日期</summary>
        public string? TxtDate { get; set; }

        /// <summary>是否置頂</summary>
        public string? IsTop { get; set; }

        /// <summary>置頂排序</summary>
        public int? TopOrder { get; set; }
    }
}
