using UnityEngine;

public class EnergyGun : MonoBehaviour
{
    public float range = 20f;
    public float voltage = 9f;
    public LineRenderer energyBeam;
    public ParticleSystem shotEffect;
    public AudioSource fireSound;

    private Camera fpsCamera;

    void Start()
    {
        fpsCamera = Camera.main;
        if (energyBeam != null)
            energyBeam.enabled = false;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // Left mouse click
        {
            ShootEnergy();
        }
    }

    void ShootEnergy()
    {
        if (fireSound != null) fireSound.Play();
        if (shotEffect != null) shotEffect.Play();

        RaycastHit hit;
        if (Physics.Raycast(fpsCamera.transform.position, fpsCamera.transform.forward, out hit, range))
        {
            VoltageDevice device = hit.collider.GetComponent<VoltageDevice>();

            if (energyBeam != null)
            {
                StartCoroutine(BeamEffect(hit.point));
            }

            if (device != null)
            {
                device.ApplyVoltage(voltage);
            }
        }
    }

    System.Collections.IEnumerator BeamEffect(Vector3 hitPoint)
    {
        energyBeam.enabled = true;
        energyBeam.SetPosition(0, transform.position);
        energyBeam.SetPosition(1, hitPoint);

        yield return new WaitForSeconds(0.1f);
        energyBeam.enabled = false;
    }
}

