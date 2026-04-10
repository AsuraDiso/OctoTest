using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace EntityBehaviour
{
    public class EntityManagerUsageExample : MonoBehaviour
    {
        [SerializeField] private LifecycleTracker _lifecycleTracker;
        [SerializeField] private int _entitiesToSpawn;
        private IEntityManager _entityManager;

        private readonly List<LifecycleTracker> _spawned = new();

        private void Start()
        {
            _entityManager = new EntityManager();
            Test(destroyCancellationToken).Forget();
        }

        private async UniTaskVoid Test(CancellationToken cancellationToken)
        {
            for (var i = 0; i < _entitiesToSpawn; i++)
            {
                var ent = Instantiate(_lifecycleTracker);
                _entityManager.Register(ent);
                ent.gameObject.SetActive(i % 3 == 0);
                _spawned.Add(ent);
            }
            Log();

            await UniTask.Delay(TimeSpan.FromSeconds(1), cancellationToken: cancellationToken);

            foreach (var ent in _spawned)
                ent.gameObject.SetActive(true);
            Log();

            await UniTask.Delay(TimeSpan.FromSeconds(1), cancellationToken: cancellationToken);
            
            for (var i = 0; i < 3; i++)
                Destroy(_spawned[i].gameObject);
            Log();
        }

        private void Log() => Debug.Log($"Active Entities: {_entityManager.ActiveEntities.Count}/{_entitiesToSpawn}");
    }
}