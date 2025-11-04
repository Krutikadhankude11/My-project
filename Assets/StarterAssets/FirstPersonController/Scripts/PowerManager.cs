using UnityEngine;
using TMPro;

public class PowerManager : MonoBehaviour
{
    [Header("Device References")]
    public VoltageDevice[] devices;          // All the lamps/devices in your scene
    public TextMeshProUGUI cityPoweredText;  // "CITY POWERED!" UI text

    private bool cityPowered = false;        // To ensure it triggers only once

    void Start()
    {
        // Hide the "City Powered" message at the start
        if (cityPoweredText != null)
            cityPoweredText.gameObject.SetActive(false);
    }

    void Update()
    {
        // If already powered, skip check
        if (cityPowered) return;

        bool allPowered = true;

        // Check each device to see if it's powered
        foreach (VoltageDevice d in devices)
        {
            if (!d.isPowered) // make sure the variable in VoltageDevice is 'public bool isPowered'
            {
                allPowered = false;
                break;
            }
        }

        // If all lamps are powered for the first time
        if (allPowered)
        {
            cityPowered = true;

            // Show the UI message
            if (cityPoweredText != null)
                cityPoweredText.gameObject.SetActive(true);

            // Call GameManager to handle win sequence
            GameManager gm = FindObjectOfType<GameManager>();
            if (gm != null)
            {
                gm.OnCityPowered(); // ?? triggers win audio + HUD hide + restart delay
            }
        }
    }
}
