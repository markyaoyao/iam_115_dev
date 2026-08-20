using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.IAMNC2040;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMNC2040N01Repository
    {
        Task<List<PersonnelExtensionOfPeriodEntity>> GetPersonnelExtensionOfPeriod(PersonnelExtensionOfPeriodQuery data);
        Task<bool> InsertPersonnelExtensionOfPeriod(string applyNo, PersonnelExtensionOfPeriodRequsetDto request, ReviewFlowCtrl reviewFlow);
    }
}
