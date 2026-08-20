namespace Med3Core.IAMNC.Business.EF.Helper
{
    public interface IDictionaryToEntityHelper
    {
        T Convert<T>(Dictionary<string, object> dict) where T : new();
    }
}