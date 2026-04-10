using System.Collections.Generic;

namespace EntityBehaviour
{
    public interface IEntityManager
    {
        IReadOnlyCollection<LifecycleTracker> ActiveEntities { get; }
        void Register(LifecycleTracker lifecycleTracker);
        void Unregister(LifecycleTracker lifecycleTracker);
    }
}