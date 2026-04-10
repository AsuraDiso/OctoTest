using System.Collections.Generic;

namespace EntityBehaviour
{
    public class EntityManager : IEntityManager
    {
        private readonly HashSet<LifecycleTracker> _entities = new();
        public IReadOnlyCollection<LifecycleTracker> ActiveEntities => _entities;

        public void Register(LifecycleTracker lifecycleTracker)
        {
            lifecycleTracker.OnBecameActive += OnEntityBecameActive;
            lifecycleTracker.OnBecameInactive += OnEntityBecameInactive;
            lifecycleTracker.OnDestroyed += OnEntityDestroyed;

            if (lifecycleTracker.isActiveAndEnabled)
                _entities.Add(lifecycleTracker);
        }

        public void Unregister(LifecycleTracker lifecycleTracker)
        {
            lifecycleTracker.OnBecameActive -= OnEntityBecameActive;
            lifecycleTracker.OnBecameInactive -= OnEntityBecameInactive;
            lifecycleTracker.OnDestroyed -= OnEntityDestroyed;
            _entities.Remove(lifecycleTracker);
        }

        private void OnEntityBecameActive(LifecycleTracker obj) => _entities.Add(obj);
        private void OnEntityBecameInactive(LifecycleTracker obj) => _entities.Remove(obj);
        private void OnEntityDestroyed(LifecycleTracker obj) => Unregister(obj);
    }
}