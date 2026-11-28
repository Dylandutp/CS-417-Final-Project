using Shared;
using UnityEngine;
using UnityEngine.AI;

namespace Dylan
{
    [RequireComponent(typeof(NavMeshAgent), typeof(ShipControl))]
    [DefaultExecutionOrder(5)]
    public class ShipAutopilot : MonoBehaviour
    {
        private const float StoppedSpeed = 0.05f;

        private enum Mode { Manual, Navigating, Braking }

        [SerializeField] private Stat shipSpeed;

        private NavMeshAgent agent;
        private Mode mode;

        public Transform ActivePort { get; private set; }
        internal bool IsAutopilot => mode != Mode.Manual;

        void Awake() => agent = GetComponent<NavMeshAgent>();

        internal void SelectPort(PortDiscovery port)
        {
            if (!port.IsDiscovered) return;

            Transform destination = port.transform;
            if (destination == ActivePort)
            {
                CancelAutopilot();
                return;
            }

            if (!agent.isOnNavMesh || !agent.SetDestination(destination.position)) return;

            mode = Mode.Navigating;
            ActivePort = destination;
            shipSpeed.SetValue(0f);
        }

        public void CancelAutopilot()
        {
            if (mode != Mode.Navigating) return;

            if (agent.isOnNavMesh)
            {
                Vector3 velocity = agent.velocity;
                agent.ResetPath();
                agent.velocity = velocity;
            }
            mode = Mode.Braking;
            ActivePort = null;
        }

        internal void TakeManualControl()
        {
            if (mode == Mode.Braking) ReleaseShip();
        }

        void Update()
        {
            if (!IsAutopilot) return;
            if (!agent.isOnNavMesh)
            {
                ReleaseShip();
                return;
            }

            bool stopped = agent.velocity.sqrMagnitude <= StoppedSpeed * StoppedSpeed;
            if (mode == Mode.Braking)
            {
                if (stopped) ReleaseShip();
                return;
            }

            if (agent.pathPending) return;
            if (!agent.hasPath)
            {
                ReleaseShip();
                return;
            }

            if (stopped && agent.remainingDistance <= agent.stoppingDistance + 0.01f)
                ReleaseShip();
        }

        void OnDisable()
        {
            if (IsAutopilot) ReleaseShip();
        }

        private void ReleaseShip()
        {
            if (agent.isOnNavMesh)
            {
                agent.ResetPath();
                agent.velocity = Vector3.zero;
            }
            mode = Mode.Manual;
            ActivePort = null;
        }
    }
}
