using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Queries.IAMNC4020;
using Med3Core.IAMNC.Business.ViewModel;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMNC4020Service
    {
        Task<ApiResponseVM<List<OptionDto>>> GetSystemCodeList();
        Task<ApiResponseVM<List<OptionDto>>> GetProcCodeList(string systemCode);
        Task<ApiResponseVM<object>> GetProcDescList(string systemCode, string? proccode, int PageIndex, int PageSize);
        Task<ApiResponseVM<ProcDescSuccessRespons>> InsertProcDesciInfo(ProcDescQuery req);
        Task<ApiResponseVM<ProcDescSuccessRespons>> UpdateProcDesciInfo(ProcDescQuery req);
        Task<ApiResponseVM<ApprovalSuccessResponse>> DeleteProcDesciInfo(string SysyemCode, string ProcCode);
    }
}
