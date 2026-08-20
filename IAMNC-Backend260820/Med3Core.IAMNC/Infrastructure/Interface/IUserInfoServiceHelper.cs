using Med3Core.IAMNC.Domain.Entity;

namespace Med3Core.IAMNC.Infrastructure.Interface
{
    public interface IUserInfoServiceHelper
    {
        //Task<List<T>> GetUserInfos<T>(IEnumerable<Dictionary<string, object>> data
        //           , Func<Dictionary<string, object>, string> userIdSelector
        //           , Func<Dictionary<string, object>, string> ouISelector
        //           , Func<Dictionary<string, object>, string> branchCodeSelector
        //           , Func<UserInfoEntity, T> mapper);
        Task<List<TResult>> GetUserInfos<TSource, TResult>(
            IEnumerable<TSource> data,
            Func<TSource, string> userIdSelector,
            Func<TSource, string> ouIdSelector,
            Func<TSource, string> branchCodeSelector,
            Func<UserInfoEntity, TResult>? mapper = null);
    }
}