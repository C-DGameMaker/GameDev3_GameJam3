using UnityEngine;
/// <summary>
/// Done by: Charlie Dobson
/// Controls the camera
/// </summary>
public class CameraController : MonoBehaviour
{
    // Variables
    [Header("Camera Controller")]
    public Transform playerCharacter;
    public Vector3 offset;

    // Makes sure playerCharacter is not null and that the offset is set to something
    private void Start()
    {
        if(playerCharacter == null)
        {
            Debug.Log("Player is null");
        }

        offset = Quaternion.Inverse(playerCharacter.rotation) * (transform.position - playerCharacter.position);

    }

    // Moves the camera in relation to the player
    private void LateUpdate()
    {
        Vector3 cameraOffset = playerCharacter.rotation * offset;
        transform.position = playerCharacter.position + cameraOffset;

        transform.LookAt(playerCharacter.position);
    }
}
