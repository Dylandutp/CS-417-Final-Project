using System.Collections.Generic;
using UnityEngine;

namespace Dylan
{
    [RequireComponent(typeof(CapsuleCollider))]
    public sealed class PortDiscovery : MonoBehaviour
    {
        private static readonly HashSet<(string Scene, int Number)> discoveredPorts = new();

        [SerializeField] private BoxCollider boatHull;
        [SerializeField] private SailingEvents sailingEvents;

        private (string Scene, int Number) portId;

        internal bool IsDiscovered => discoveredPorts.Contains(portId);

        internal void AssignId(int number) => portId = (gameObject.scene.path, number);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ResetDiscoveries() => discoveredPorts.Clear();

        void OnTriggerEnter(Collider other)
        {
            if (other == boatHull && portId.Number > 0 && discoveredPorts.Add(portId))
                sailingEvents.OnPortDiscovered.Invoke(this);
        }
    }
}
