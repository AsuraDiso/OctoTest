using System.Threading;
using Cysharp.Threading.Tasks;

namespace Persistence
{
    public interface IPersistenceService
    {
        void Save<T>(string key, T obj);
        UniTask<bool> SaveAndWrite<T>(string key, T obj);
        T Get<T>(string key);
        UniTask<bool> SaveAll(CancellationToken token);
    }
}