namespace Sunny.Core
{
    public interface IKeyValueStore
    {
        string GetString(string key, string fallback);
        void SetString(string key, string value);
        void Save();
    }
}
