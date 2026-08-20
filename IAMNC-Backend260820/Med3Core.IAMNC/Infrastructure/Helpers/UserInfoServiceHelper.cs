using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;

namespace Med3Core.IAMNC.Infrastructure.Helpers
{
    public class UserInfoServiceHelper : IUserInfoServiceHelper
    {
        private readonly IIAMCommonRepository _repository;
        private readonly ILogger<UserInfoServiceHelper> _logger;

        public UserInfoServiceHelper(IIAMCommonRepository repository, ILogger<UserInfoServiceHelper> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        //public async Task<List<T>> GetUserInfos<T>(
        //      IEnumerable<Dictionary<string, object>> data
        //    , Func<Dictionary<string, object>, string> userIdSelector
        //    , Func<Dictionary<string, object>, string> ouISelector
        //    , Func<Dictionary<string, object>, string> branchCodeSelector
        //    , Func<UserInfoEntity, T> mapper)
        //{
        //    var userKeySet = new HashSet<string>();
        //    var userInfoList = new List<T>();

        //    foreach (var row in data)
        //    {
        //        var userId = userIdSelector(row);
        //        var ouId = ouISelector(row);
        //        var branchCode = branchCodeSelector(row);

        //        // 任一欄位為空則跳過
        //        if(string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(ouId) || string.IsNullOrWhiteSpace(branchCode))
        //        {
        //            continue;
        //        }

        //        var userKey = $"{userId}|{ouId}|{branchCode}";

        //        // userKeySet內容不會重複
        //        // 判斷是否為重複查詢
        //        if (userKeySet.Add(userKey))
        //        {
        //            try
        //            {
        //                var info = await _repository.GetUserInfo(userId, ouId, branchCode);
        //                if (info != null)
        //                {
        //                    userInfoList.Add(mapper(info));
        //                }
        //            }
        //            catch(Exception ex)
        //            {
        //                _logger.LogError(ex, $"查詢使用者資訊失敗: {userId}, {ouId}, {branchCode}");
        //            }
        //        }
        //    }

        //    return userInfoList;
        //}

        public async Task<List<TResult>> GetUserInfos<TSource, TResult>(
            IEnumerable<TSource> data,
            Func<TSource, string> userIdSelector,
            Func<TSource, string> ouIdSelector,
            Func<TSource, string> branchCodeSelector,
            Func<UserInfoEntity, TResult>? mapper = null)
        {
            var userKeySet = new HashSet<string>();
            var userInfoList = new List<TResult>();

            foreach (var row in data)
            {
                var userId = userIdSelector(row);
                var ouId = ouIdSelector(row);
                var branchCode = branchCodeSelector(row);

                if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(ouId) || string.IsNullOrWhiteSpace(branchCode))
                {
                    continue;
                }

                var userKey = $"{userId}|{ouId}|{branchCode}";

                if (userKeySet.Add(userKey))
                {
                    try
                    {
                        var info = await _repository.GetUserInfo(userId, branchCode, ouId);
                        if (info != null)
                        {
                            if (mapper != null)
                            {
                                userInfoList.Add(mapper(info));
                            }
                            else if (typeof(TResult) == typeof(Dictionary<string, object>))
                            {
                                userInfoList.Add((TResult)(object)info);
                            }
                            else
                            {
                                throw new InvalidOperationException("未提供 mapper 且 TResult 不是 Dictionary<string, object>");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"查詢使用者資訊失敗: {userId}, {ouId}, {branchCode}");
                    }
                }
            }

            return userInfoList;
        }
    }
}