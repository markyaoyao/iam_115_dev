namespace Med3Core.IAMNC.Business.Models.Dtos
{
    public class FunctionDeleteItemDto
    {
        public string FunctionId { get; set; }
        public string FunctionName { get; set; }
        public string FunctionDesc { get; set; }
        public string FunctionPrgPath { get; set; }
        public bool RemoteCallFlag { get; set; }
        public string Level { get; set; }
        public bool IsLeaf { get; set; }
    }
}
