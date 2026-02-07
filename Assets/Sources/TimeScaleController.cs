using UnityEngine;
using UnityEngine.InputSystem;

namespace SuperCold
{
    /// <summary>
    /// Updates our time scale using mouse delta
    /// </summary>
    public class TimeScaleController : MonoBehaviour
    {
        [SerializeField] private InputActionReference MouseDeltaReference;
        [SerializeField] float DeltaDamping = 15f;
        [SerializeField] private float Sensitivity;
        [SerializeField] private float MinTimeScale = 0, MaxTimeScale = 1;

        Vector2 SmoothedDelta;
        private float FixedTimeStap;

        private void Start()
        {
            FixedTimeStap = Time.fixedDeltaTime;
            Physics2D.simulationMode = SimulationMode2D.Script;
        }

        private void Update()
        {
            var delta = MouseDeltaReference.action.ReadValue<Vector2>();
            SmoothedDelta = Vector2.Lerp(SmoothedDelta, delta, 1f - Mathf.Exp(-DeltaDamping * UnityEngine.Time.deltaTime));

            float deltaMagnitude = SmoothedDelta.magnitude;

            Time.timeScale = Mathf.Clamp(deltaMagnitude * Sensitivity, MinTimeScale, MaxTimeScale);
            Physics2D.Simulate(Time.deltaTime);
        }
    }
}