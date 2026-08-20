namespace Med3Core.IAMNC.Business.Models.Dtos
{
    public class InitDataDto
    {
        public Dictionary<string, List<OptionDto>> Options { get; set; } = new();

        public List<OptionDto> SystemList => Options.GetValueOrDefault("SystemList", new List<OptionDto>());
        public List<OptionDto> BranchCodeList => Options.GetValueOrDefault("BranchCodeList", new List<OptionDto>());
        public List<OptionDto> RemoteCallFlag => Options.GetValueOrDefault("RemoteCallFlag", new List<OptionDto>());
        public List<OptionDto> TargetUserMark => Options.GetValueOrDefault("TargetUserMark", new List<OptionDto>());
        public List<OptionDto> OuKindList => Options.GetValueOrDefault("OuKindList", new List<OptionDto>());
    }
}