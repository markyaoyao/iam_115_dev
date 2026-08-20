using Microsoft.AspNetCore.Mvc;

namespace Med3Core.IAMNC.Business.Queries
{
    public class UsersOfSameUnitQuery
    {
        [FromQuery]
        public string OrgBranchCode { get; set; }

        [FromQuery]
        public string OrgOuId { get; set; }

        [FromQuery]
        public string? BranchCode { get; set; }

        [FromQuery]
        public string? UserId { get; set; }

        [FromQuery]
        public string? SearchMethod { get; set; }
    }
}
