using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Domain.Entity;

namespace Med3Core.IAMNC.Infrastructure.Extensions
{
    public static class FunctionEntityExtensions
    {
        /// <summary>
        /// 分區別組室別區分
        /// </summary>
        /// <param name="list"></param>
        /// <param name="entity"></param>
        /// <param name="overwriteExisting"></param>
        /// <param name="resetExisting"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void MapToEntity(this IEnumerable<string>? list, FunctionEntity entity, bool overwriteExisting = false, bool resetExisting = true)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            if (resetExisting)
            {
                entity.MGR_OU_ID = entity.MGR_OU_ID1 = entity.MGR_OU_ID2 =
                entity.MGR_OU_ID3 = entity.MGR_OU_ID4 = entity.MGR_OU_ID5 = entity.MGR_OU_ID6 = null;
            }

            var setters = new Action<string?>[] {
            v => entity.MGR_OU_ID  = string.IsNullOrWhiteSpace(v) ? null : v,
            v => entity.MGR_OU_ID1 = string.IsNullOrWhiteSpace(v) ? null : v,
            v => entity.MGR_OU_ID2 = string.IsNullOrWhiteSpace(v) ? null : v,
            v => entity.MGR_OU_ID3 = string.IsNullOrWhiteSpace(v) ? null : v,
            v => entity.MGR_OU_ID4 = string.IsNullOrWhiteSpace(v) ? null : v,
            v => entity.MGR_OU_ID5 = string.IsNullOrWhiteSpace(v) ? null : v,
            v => entity.MGR_OU_ID6 = string.IsNullOrWhiteSpace(v) ? null : v,
        };

            var getters = new Func<string?>[] {
            () => entity.MGR_OU_ID,  () => entity.MGR_OU_ID1, () => entity.MGR_OU_ID2,
            () => entity.MGR_OU_ID3, () => entity.MGR_OU_ID4,  () => entity.MGR_OU_ID5,
            () => entity.MGR_OU_ID6
        };

            foreach (var item in list ?? Enumerable.Empty<string>())
            {
                if (string.IsNullOrWhiteSpace(item)) continue;
                var c = char.ToUpperInvariant(item[0]);
                int idx = c - 'A'; // A->0, B->1, ...
                if (idx < 0 || idx >= setters.Length) continue; // 只處理 A..G
                if (!string.IsNullOrEmpty(getters[idx]())) continue; // 已有值則跳過
                setters[idx](item);
            }
        }

        /// <summary>
        /// 依照組別名稱取得分區別
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public static List<FunctionBranchOuCodesDto> ToBranchOuList(this FunctionEntity entity)
        {
            var result = new List<FunctionBranchOuCodesDto>();

            if (entity == null)
                return null;

            string?[] arr = new[]
            {
                entity.MGR_OU_ID,
                entity.MGR_OU_ID1,
                entity.MGR_OU_ID2,
                entity.MGR_OU_ID3,
                entity.MGR_OU_ID4,
                entity.MGR_OU_ID5,
                entity.MGR_OU_ID6
            };

            string branchCode = string.Empty;

            foreach (var raw in arr)
            {
                if (string.IsNullOrWhiteSpace(raw)) continue;

                string ou = raw.Trim();

                // 取第一個字母
                char first = char.ToUpperInvariant(ou[0]);

                if (first >= 'A' && first <= 'Z')
                {
                    branchCode = (first - 'A').ToString();
                }
                else
                {
                    branchCode = null;
                }

                result.Add(new FunctionBranchOuCodesDto
                {
                    BranchCode = branchCode,
                    OuId = ou
                });
            }

            return result;
        }
    }
}
