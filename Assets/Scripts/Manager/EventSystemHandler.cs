using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;

/// <summary>
/// Done by: Charlie Dobson
/// Only used by other scripts to set the Event system to select the first button there, so you can access everything. 
/// </summary>
public class EventSystemHandler : MonoBehaviour
{
    // Because I have only keyboard ui controls, this sets the game object to be the first button in the event system. 
   public void SetButton(GameObject button)
    {
        EventSystem.current.SetSelectedGameObject(button);
        Debug.Log(button);
    }
}
