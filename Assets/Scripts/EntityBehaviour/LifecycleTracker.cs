using System;
using UnityEngine;

namespace EntityBehaviour
{
    //Subscribing to events to track lifecycle of then object
    public class LifecycleTracker : MonoBehaviour
    {
        public event Action<LifecycleTracker> OnBecameActive;
        public event Action<LifecycleTracker> OnBecameInactive;
        public event Action<LifecycleTracker> OnDestroyed;

        private void OnEnable() => OnBecameActive?.Invoke(this);
        private void OnDisable() => OnBecameInactive?.Invoke(this);
        private void OnDestroy() => OnDestroyed?.Invoke(this);
    }
}

