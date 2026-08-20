using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Domain.Entity;

namespace Med3Core.IAMNC.Infrastructure.Extensions
{
    /// <summary>
    /// FunEntity（IAMCO_FUN）專用擴充方法（IAMNC1020 專屬）
    /// 邏輯比照 FunctionEntityExtensions，欄位改為 MGR_OU_ID0~MGR_OU_ID6
    /// </summary>
    public static class FunEntityExtensions
    {
        /// <summary>
        /// 分區別組室別區分：依組室代碼首字母(A~G)對映 MGR_OU_ID0~6
        /// </summary>
        public static void MapToEntity(this IEnumerable<string>? list, FunEntity entity, bool overwriteExisting = false, bool resetExisting = true)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            if (resetExisting)
            {
                entity.MGR_OU_ID0 = entity.MGR_OU_ID1 = entity.MGR_OU_ID2 =
                entity.MGR_OU_ID3 = entity.MGR_OU_ID4 = entity.MGR_OU_ID5 = entity.MGR_OU_ID6 = null;
            }

            var setters = new Action<string?>[] {
            v => entity.MGR_OU_ID0 = string.IsNullOrWhiteSpace(v) ? null : v,
            v => entity.MGR_OU_ID1 = string.IsNullOrWhiteSpace(v) ? null : v,
            v => entity.MGR_OU_ID2 = string.IsNullOrWhiteSpace(v) ? null : v,
            v => entity.MGR_OU_ID3 = string.IsNullOrWhiteSpace(v) ? null : v,
            v => entity.MGR_OU_ID4 = string.IsNullOrWhiteSpace(v) ? null : v,
            v => entity.MGR_OU_ID5 = string.IsNullOrWhiteSpace(v) ? null : v,
            v => entity.MGR_OU_ID6 = string.IsNullOrWhiteSpace(v) ? null : v,
        };

            var getters = new Func<string?>[] {
            () => entity.MGR_OU_ID0, () => entity.MGR_OU_ID1, () => entity.MGR_OU_ID2,
            () => entity.MGR_OU_ID3, () => entity.MGR_OU_ID4, () => entity.MGR_OU_ID5,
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
        public static List<FunctionBranchOuCodesDto> ToBranchOuList(this FunEntity entity)
        {
            var result = new List<FunctionBranchOuCodesDto>();

            if (entity == null)
                return null;

            string?[] arr = new[]
            {
                entity.MGR_OU_ID0,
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

        /// <summary>
        /// 是否為權責設定作業（過渡推導）：IAMCO_FUN 無 IS_AUTH_FUNCTION 欄位，
        /// 以 MGR_OU_ID0~6 是否有值判定
        /// TODO(待確認#2)：SA 確認「是否為權責設定作業」的正式存放方式後調整
        /// </summary>
        public static bool HasAuthOu(this FunEntity entity)
        {
            if (entity == null) return false;

            return !string.IsNullOrWhiteSpace(entity.MGR_OU_ID0)
                || !string.IsNullOrWhiteSpace(entity.MGR_OU_ID1)
                || !string.IsNullOrWhiteSpace(entity.MGR_OU_ID2)
                || !string.IsNullOrWhiteSpace(entity.MGR_OU_ID3)
                || !string.IsNullOrWhiteSpace(entity.MGR_OU_ID4)
                || !string.IsNullOrWhiteSpace(entity.MGR_OU_ID5)
                || !string.IsNullOrWhiteSpace(entity.MGR_OU_ID6);
        }
    }
}
