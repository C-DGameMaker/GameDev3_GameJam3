using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// Done by: Charlie Dobsom
/// A list when can be added to/subtracted from, showing the players inventory
/// </summary>
public class Inventory : MonoBehaviour
{
    // Variables
    public static Inventory playerInventory { get; private set; }

    public List<string> itemGotten = new List<string>();

    private void Start()
    {
        if(playerInventory == null)
        {
            playerInventory = this;
        }
    }
    // Adds item to inventory
    public void AddToInventory(string itemName)
    {
        itemGotten.Add(itemName);
    }

    // Removes item from inventory
    public void RemoveFromInventory(string itemName)
    {
        foreach(var item in itemGotten)
        {
            if(itemName == item)
            {
                itemGotten.Remove(item);
            }
        }
    }
}
