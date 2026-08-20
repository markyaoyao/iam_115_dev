namespace Med3Core.IAMNC.Domain.Entity
{
    public class PxxtCodeEntity
    {
        public string? SUB_SYS { get; set; } = null;
        public string? DATA_TYPE { get; set; } = null;
        public string? CODE { get; set; }
        public string? CODE_CNAME { get; set; }
        public string? CODE_ENAME { get; set; }
        public string? LIST_CTEXT { get; set; }      
        public int? VALID_S_DATE { get; set; }       
        public int? VALID_E_DATE { get; set; }
        public string? BRANCH_CODE { get; set; }
    }
}