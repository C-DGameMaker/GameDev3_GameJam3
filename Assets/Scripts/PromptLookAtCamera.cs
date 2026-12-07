using UnityEngine;
/// <summary>
/// DOne by: Charlie Dobson
/// lets the prompt canvas always looks at the camera
/// </summary>
public class PromptLookAtCamera : MonoBehaviour
{
    public Camera inGameCamera;

    private void Update()
    {
        transform.LookAt(transform.position + inGameCamera.transform.rotation * Vector3.forward, inGameCamera.transform.rotation * Vector3.up);
    }
}
