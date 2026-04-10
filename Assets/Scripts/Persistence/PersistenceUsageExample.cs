using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Persistence
{
    public class Health
    {
        public float CurrentHealth { get; set; }
        public float MaxHealth { get; set; }
    }
    
    public class PersistenceUsageExample : MonoBehaviour
    {
        private IPersistenceService _persistenceService;

        private void Awake()
        {
            _persistenceService = new PersistenceService();
            var test = _persistenceService.Get<Health>(nameof(Health));
            if (test != null) 
                Debug.Log($"Loaded data: {test.CurrentHealth}/{test.MaxHealth}");
            else 
                Debug.LogError($"Failed to load data: {nameof(Health)}");
        }
        
        public void SaveHealth()
        {
            var test = new Health
            {
                CurrentHealth = 100,
                MaxHealth = 200,
            };
            _persistenceService.Save(nameof(Health), test);
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (!pauseStatus)
                return;
            
            FlushSaveData(destroyCancellationToken).Forget();
        }

        private async UniTask FlushSaveData(CancellationToken token)
        {
            var success = await _persistenceService.SaveAll(token);
            Debug.Log($"Persistence data saved: {success}");
        }
    }
}