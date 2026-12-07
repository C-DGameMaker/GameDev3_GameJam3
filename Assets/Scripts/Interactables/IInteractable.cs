using Unity.VisualScripting;
using UnityEngine;
/// <summary>
/// Done by: Charlie Dobson
/// So you can interact, interface that all interactables take after
/// </summary>
public interface IInteractable
{
    void Interact();
    void ShowPrompt();
    void HidePrompt();
}
