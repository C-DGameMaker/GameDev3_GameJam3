using TMPro;
using UnityEngine;
/// <summary>
/// Done by: Charlie Dobson
/// Interactable for pickup, but mostly for quest
/// </summary>
public class Interactable_QuestPickup : MonoBehaviour, IInteractable
{
    [SerializeField] string itemName;
    public TextMeshProUGUI promptText;
    public void Interact() //Adds the item to your inventory
    {
        Inventory.playerInventory.AddToInventory(itemName);
        Destroy(gameObject);
        Debug.Log("You got cat.");
    }

    public void ShowPrompt() //Shows prompt
    {
        promptText.text = "E";
    }
    public void HidePrompt() //Hide prompt
    {
        promptText.text = "";
    }
}
