using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Log.Common.Logging;
using NLog;
using System.Diagnostics;

namespace Med3Core.IAMNC.Business.EF.Service
{
    public class MenuService : IMenuService
    {
        private readonly IMenuRepository _repository;
        private readonly IPxxtCodeRepository _pxxtCodeRepository;
        private readonly IIAMCommonService _commonService;
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private static readonly ActivitySource _activitySource = new("MenuService");

        public MenuService(IPxxtCodeRepository pxxtCodeRepository, IMenuRepository repository, IIAMCommonService commonService)
        {
            _pxxtCodeRepository = pxxtCodeRepository;
            _repository = repository;
            _commonService = commonService;
        }

        /// <summary>
        /// 取得IAM樹狀圖
        /// </summary>
        public async Task<MenuTreeResponseDto?> GetUserMenuTree(LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-GetUserMenuTree");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetUserMenuTree",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetUserMenuTree");

                        var systemId = "MED3";
                        var busCode = "IAM";

                        // 查詢使用者功能清單
                        var functionsTask = _repository.GetUserMenuFunctions(loginContext.BranchCode, loginContext.UserId, systemId, busCode);

                        // 2. 查詢 CoreDispatch 路由清單 REMOTE_CALL_FLAG
                        //var cboRemoteCallFlagTask = _commonService.tempPxxtCode(busCode, "003");
                        var cboRemoteCallFlagTask = _commonService.GetPxxtCode(busCode, "003");

                        await Task.WhenAll(functionsTask, cboRemoteCallFlagTask);

                        var functions = await functionsTask;
                        var cboRemoteCallFlag = await cboRemoteCallFlagTask;

                        if (functions == null || functions.Count == 0)
                        {
                            return null;
                        }

                        // 3. 分類功能 (正常授權 vs 單一授權)
                        var normalFunctions = functions
                            .Where(f => f.SINGLE_AUTH_FG == "N")
                            .ToList();

                        var singleAuthFunctions = functions
                            .Where(f => f.SINGLE_AUTH_FG == "Y")
                            .ToList();

                        // 4. 建立選單樹
                        var normalMenuTree = BuildMenuTree(normalFunctions, cboRemoteCallFlag);
                        var singleAuthMenuTree = BuildMenuTree(singleAuthFunctions, cboRemoteCallFlag);

                        var result = new MenuTreeResponseDto
                        {
                            NormalMenus = normalMenuTree,
                            SingleAuthMenus = singleAuthMenuTree,
                            TotalCount = functions.Count
                        };


                        _nLogger.Info("GetUserMenuTree 完成 - TotalCount={TotalCount}, NormalCount={NormalCount}, SingleAuthCount={SingleAuthCount}",
                            result.TotalCount, normalMenuTree.Count, singleAuthMenuTree.Count);

                        return result;
                    },
                    "取得使用者選單樹完成",
                    "取得使用者選單樹失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetUserMenuTree 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 建立選單樹（遞迴方法）- 使用有無子節點判斷節點類型
        /// </summary>
        /// <param name="functions">功能清單</param>
        /// <param name="remoteCallFlags">遠端呼叫標記清單</param>
        /// <param name="parentFunId">父功能ID（預設為 "ROOT" 表示根節點）</param>
        /// <returns>選單樹節點列表</returns>
        private List<MenuTreeNodeDto> BuildMenuTree(List<MenuFunctionEntity> functions, List<OptionDto> remoteCallFlags, string? parentFunId = "ROOT")
        {
            var result = new List<MenuTreeNodeDto>();

            // 找出當前父節點下的所有直接子節點
            var childFunctions = functions
                .Where(f => f.PARENT_FUN_ID == parentFunId)  // 🔥 修正：使用傳入的 parentFunId
                .OrderBy(f => f.SORT_ORDER)
                .ToList();

            foreach (var func in childFunctions)
            {
                // 🔍 先檢查是否有子節點（模擬 VB 的邏輯）
                var hasChildren = functions.Any(f => f.PARENT_FUN_ID == func.FUN_ID);

                // 🔥 根據有無子節點決定節點類型和屬性
                var nodeType = hasChildren ? "menu" : "function";
                var icon = hasChildren ? "folder" : "document";
                //var path = hasChildren ? null : func.PRG_PATH;  // 只有葉節點才有路徑
                //修改空路徑為string.Empty    
                var path = hasChildren ? string.Empty : (func.PRG_PATH ?? string.Empty);
                // 建立節點
                var node = new MenuTreeNodeDto
                {
                    Id = func.FUN_ID,
                    ParentId = func.PARENT_FUN_ID,
                    Label = func.FUN_NAME,
                    Icon = icon,
                    NodeType = nodeType,  // 🔥 基於子節點存在性決定
                    Path = path,         // 🔥 只有功能節點才有路徑
                    RemoteType = func.REMOTE_CALL_FLAG,
                    Description = func.FUN_DESC,
                    IsSingleAuth = func.SINGLE_AUTH_FG == "Y",
                    SortOrder = func.SORT_ORDER ?? 0,
                    MetaData = new Dictionary<string, object>
                    {
                        { "funId", func.FUN_ID },
                        { "busCode", func.BUS_CODE },
                        { "remoteCallFlag", func.REMOTE_CALL_FLAG ?? "" },
                        { "remoteCallName", GetRemoteCallName(func.REMOTE_CALL_FLAG, remoteCallFlags) },
                        { "hasChildren", hasChildren },  // 🔥 記錄是否有子節點
                        { "originalFunType", func.FUN_TYPE ?? "" }  // 🔥 保留原始 FUN_TYPE 供參考
                    }
                };

                // 🔥 如果有子節點，遞迴建立子樹
                if (hasChildren)
                {
                    node.Children = BuildMenuTree(functions, remoteCallFlags, func.FUN_ID);
                }

                result.Add(node);
            }

            return result;
        }

        /// <summary>
        /// 根據是否有子節點取得圖示（已整合到 BuildMenuTree 中）
        /// </summary>
        private string GetIconByType(string funType)
        {
            return funType switch
            {
                "M" => "folder",
                "F" => "document",
                _ => "document"
            };
        }

        /// <summary>
        /// 根據是否有子節點取得圖示
        /// </summary>
        private string GetIconByHasChildren(bool hasChildren)
        {
            return hasChildren ? "folder" : "document";
        }

        /// <summary>
        /// 取得遠端呼叫類型名稱
        /// </summary>
        private string GetRemoteCallName(string? remoteCallFlag, List<OptionDto> remoteCallFlags)
        {
            if (string.IsNullOrEmpty(remoteCallFlag))
                return string.Empty;

            var match = remoteCallFlags.FirstOrDefault(x => x.Value == remoteCallFlag);
            return match?.Label ?? remoteCallFlag;
        }
    }
}
