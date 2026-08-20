using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1020;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.ViewModel;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMNC1020Service
    {
        Task<ApiResponseVM<IAMNC1020InitDataDto>> InitData(LoginContext loginContext);
        Task<ApiResponseVM<object>> GetFunctions(FunctionSearchQuery query);
        Task<ApiResponseVM<FunctionSearchDetailDto>> GetFunctionDetail(string systemId, string functionId);
        Task<ApiResponseVM<bool>> CreateFunction(FunctionSubmitQuery query, LoginContext loginContext);
        Task<ApiResponseVM<bool>> UpdateFunction(FunctionSubmitQuery query, LoginContext loginContext);
        Task<ApiResponseVM<bool>> DeleteFunction(string systemId, string functionId, LoginContext loginContext);
        Task<ApiResponseVM<CheckDeletePreviewDto>> CheckBeforeDelete(string systemId, string functionId);
        Task<bool> CheckFunctionExists(string systemId, string functionId);
        Task<ApiResponseVM<ParentFunctionValidationDto>> CheckParentFunctionExists(string systemId, string parentFunctionId);
        
        
        Task<ApiResponseVM<Import1020ResultWithDataDto>> ImportFunctionsFromCsv(CsvImportQuery query, LoginContext loginContext);


        Task<ApiResponseVM<Med3Core.IAMNC.Business.ViewModel.ParentFunctionDto>> GetParentFunctions(string systemId);

        Task<ApiResponseVM<Med3Core.IAMNC.Business.Models.Dtos.IAMNC1020.ParentFunctionDto>> GetParentFunctions02(string systemId);


        Task<ApiResponseVM<Med3Core.IAMNC.Business.ViewModel.FunctionTreeViewDto>> GetFunctionTreeView(string systemId, string? firstFolderId = null);
        
        Task<ApiResponseVM<List<ProgramPathItemDto>>> GetProgramPaths(string systemId);
        Task<ApiResponseVM<List<RoleByFunctionDto>>> GetRolesByFunction(string systemId, string functionId);
    }
}