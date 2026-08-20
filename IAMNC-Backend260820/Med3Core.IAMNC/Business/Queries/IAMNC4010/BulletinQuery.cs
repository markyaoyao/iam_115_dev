namespace Med3Core.IAMNC.Business.Queries.IAMNC4010
{
    public class BulletinQuery
    {
        public string? TypeName { get; set; }          // ddlTypeName
        public string? Implement { get; set; }         // 呈現方式 ddlImplement
        public string? ValidateStart { get; set; }     // yyyy/MM/dd
        public string? ValidateEnd { get; set; }       // yyyy/MM/dd
        public bool OnlyCurrentValid { get; set; }     // ckIsValidate
        public string? DisplayOrder { get; set; }      // "A" or others
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }
}
