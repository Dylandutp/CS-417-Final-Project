using System;
using UnityEngine;

namespace Shared
{
    [CreateAssetMenu(fileName = "Burning Events", menuName = "Events/Burning Events")]
    public class BurningEvents : ScriptableObject
    {
        private int count;

        public bool HasFire => count > 0;
        public event Action<bool> OnFireStateChanged;

        public void AddFire()
        {
            count++;
            if (count == 1) OnFireStateChanged?.Invoke(true);
        }

        public void RemoveFire()
        {
            count--;
            if (count == 0) OnFireStateChanged?.Invoke(false);
        }
    }
}
