using UnityEngine;

/// <summary>
/// Memutar model 3D piring Isi Piringku secara halus pada tampilan pratinjau Main Menu.
/// </summary>
public class MenuPlate3DPreview : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 22f;

    private void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
    }
}
