using System;
using UnityEngine;
using UnityEngine.InputSystem;
using CricketElite.Core;
using CricketElite.Batting;

namespace CricketElite.Input
{
    public struct ShotInputData
    {
        public Vector2 ShotDirection;
        public FootPosition FootPosition;
        public ShotType ShotTypeHint;
        public float TimingDeltaMs;
    }

    /// <summary>Gesture-based batting input with front/back foot toggle.</summary>
    public class BattingInputController : MonoBehaviour
    {
        public event Action<ShotInputData> OnShotInput;

        [SerializeField] private float swipeThreshold = 50f;
        [SerializeField] private ShotPowerMeter powerMeter;

        private Vector2 _touchStart;
        private float _deliveryTimestamp;
        private FootPosition _foot = FootPosition.FrontFoot;
        private bool _isTouching;

        public void OnDeliveryReleased() => _deliveryTimestamp = Time.time * 1000f;

        private void Update()
        {
            if (Touchscreen.current != null)
                HandleTouch(Touchscreen.current.primaryTouch);
            else if (Mouse.current != null)
                HandleMouse(Mouse.current);
        }

        private void HandleTouch(UnityEngine.InputSystem.Controls.TouchControl touch)
        {
            if (touch.press.wasPressedThisFrame)
            {
                _touchStart = touch.position.ReadValue();
                _isTouching = true;
                powerMeter.StartCharge();
            }
            else if (touch.press.wasReleasedThisFrame && _isTouching)
            {
                Vector2 end = touch.position.ReadValue();
                ProcessSwipe(end - _touchStart);
                _isTouching = false;
            }
        }

        private void HandleMouse(Mouse mouse)
        {
            if (mouse.leftButton.wasPressedThisFrame)
            {
                _touchStart = mouse.position.ReadValue();
                _isTouching = true;
                powerMeter.StartCharge();
            }
            else if (mouse.leftButton.wasReleasedThisFrame && _isTouching)
            {
                ProcessSwipe(mouse.position.ReadValue() - _touchStart);
                _isTouching = false;
            }

            if (mouse.rightButton.wasPressedThisFrame)
                ToggleFoot();
        }

        private void ProcessSwipe(Vector2 delta)
        {
            if (delta.magnitude < swipeThreshold) return;

            float timingDelta = Time.time * 1000f - _deliveryTimestamp;
            powerMeter.ReleaseCharge();

            OnShotInput?.Invoke(new ShotInputData
            {
                ShotDirection = delta.normalized,
                FootPosition = _foot,
                TimingDeltaMs = timingDelta
            });
        }

        public void ToggleFoot() =>
            _foot = _foot == FootPosition.FrontFoot ? FootPosition.BackFoot : FootPosition.FrontFoot;
    }
}
