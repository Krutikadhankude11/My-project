using UnityEngine;

public class VoltageDevice : MonoBehaviour
{
    [Header("Voltage Settings")]
    public float requiredVoltage = 9f; // Voltage needed to power this device

    [Header("References")]
    public Light deviceLight;           // Reference to the Point Light
    public ParticleSystem sparkEffect;  // Reference to the Sparks particle system

    [Header("State")]
    public bool isPowered = false;      // Tracks whether this device is powered

    private void Start()
    {
        // Ensure light and sparks are OFF at the beginning
        if (deviceLight != null)
            deviceLight.enabled = false;

        if (sparkEffect != null)
            sparkEffect.Stop();

        isPowered = false;
    }

    public void ApplyVoltage(float inputVoltage)
    {
        // Check if voltage is sufficient and not already powered
        if (inputVoltage >= requiredVoltage && !isPowered)
        {
            isPowered = true;

            // Turn ON the light
            if (deviceLight != null)
                deviceLight.enabled = true;

            // Play spark effect once
            if (sparkEffect != null)
                sparkEffect.Play();

            // Optional: Debug message for testing
            Debug.Log($"{gameObject.name} is now powered!");
        }
    }
}
