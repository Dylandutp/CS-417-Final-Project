using System.Linq;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Locomotion;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

namespace Dylan
{
    public sealed class XRControls : MonoBehaviour
    {
        [SerializeField] private XROrigin xrOrigin;
        [SerializeField] private PlayerInput playerInput;

        private (GameObject target, bool wasActive)[] interactors;
        private (Behaviour target, bool wasEnabled)[] behaviours;
        private InputAction[] pausedActions;
        private bool tutorialSuspendedRig;

        internal bool RigSuspended => interactors != null;

        internal InputActionMap GeneralActions => playerInput.actions.FindActionMap("General", true);
        internal InputActionMap HelmActions => playerInput.actions.FindActionMap("Helm", true);
        internal InputActionMap MapActions => playerInput.actions.FindActionMap("Map", true);

        void OnEnable() => playerInput.ActivateInput();

        void OnDisable()
        {
            pausedActions = null;
            SetRigSuspended(false);
            playerInput.DeactivateInput();
            playerInput.currentActionMap = null;
        }

        internal bool SwitchActionMap(InputActionMap modeActions)
        {
            if (RigSuspended || modeActions.asset != playerInput.actions) return false;
            SetRigSuspended(true);
            playerInput.currentActionMap = modeActions;
            return true;
        }

        internal void Restore()
        {
            var current = playerInput.currentActionMap;
            if (current == null || current == GeneralActions) return;

            playerInput.currentActionMap = GeneralActions;
            if (pausedActions == null) SetRigSuspended(false);
            else
            {
                tutorialSuspendedRig = true;
                PauseCurrentMap();
            }
        }

        internal void PauseForTutorial()
        {
            if (!isActiveAndEnabled || pausedActions != null) return;
            tutorialSuspendedRig = !RigSuspended;
            PauseCurrentMap();
        }

        private void PauseCurrentMap()
        {
            var map = playerInput.currentActionMap;
            pausedActions = map == null ? System.Array.Empty<InputAction>()
                : map.actions.Where(action => action.enabled).ToArray();
            SetRigSuspended(true);
            map?.Disable();
        }

        internal void ResumeAfterTutorial()
        {
            if (pausedActions == null) return;
            if (tutorialSuspendedRig) SetRigSuspended(false);
            if (playerInput.inputIsActive)
                foreach (var action in pausedActions) action.Enable();
            pausedActions = null;
        }

        private void SetRigSuspended(bool suspended)
        {
            if (suspended == RigSuspended) return;
            if (suspended)
            {
                interactors = xrOrigin.GetComponentsInChildren<XRBaseInteractor>(true)
                    .Select(interactor => interactor.gameObject).Distinct()
                    .Select(target => (target, target.activeSelf)).ToArray();
                behaviours = xrOrigin.GetComponentsInChildren<ControllerInputActionManager>(true).Cast<Behaviour>()
                    .Concat(xrOrigin.GetComponentsInChildren<LocomotionProvider>(true))
                    .Select(target => (target, target.enabled)).ToArray();
            }

            foreach (var (target, wasEnabled) in behaviours)
                if (target) target.enabled = !suspended && wasEnabled;
            foreach (var (target, wasActive) in interactors)
                if (target) target.SetActive(!suspended && wasActive);

            if (!suspended)
            {
                interactors = null;
                behaviours = null;
            }
        }
    }
}
