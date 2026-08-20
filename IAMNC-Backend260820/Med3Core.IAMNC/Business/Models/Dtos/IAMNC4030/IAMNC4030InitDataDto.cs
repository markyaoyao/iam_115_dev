using Med3Core.IAMNC.Business.Queries.IAMNC4030;

namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC4030
{
    public class IAMNC4030InitDataDto
    {
        public List<OptionDto> SystemList { get; set; }

        public GetRuleLwodDto? RuleLwod { get; set; }

        public GetRuleAcctDto? RuleAcct { get; set; }
    }
}
