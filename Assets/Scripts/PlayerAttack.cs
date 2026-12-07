using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Done by: Charlie Dobson
/// To be able to have the player attack, though you cant see it in the final game
/// </summary>
public class PlayerAttack : MonoBehaviour
{
    // Variables
    public bool canAttack;
    public float cooldownTime;

    // If context is preformed, checks to see if you can attack. If you can, would do the attack, then set the bool to false and start the cooldown timer. If not, then just doesn't attack
    public void Attack(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            if (canAttack == false)
            {
                Debug.Log("Cant attack");
                return;
            }

            Debug.Log("Attacked");
            canAttack = false;

            StartCoroutine(Cooldown(cooldownTime));
        }
    }

    // Waits for a certain amount of seconds before allowing you to attack again
    IEnumerator Cooldown(float timeToCooldown)
    {
        yield return new WaitForSeconds(timeToCooldown);
        canAttack = true;
        Debug.Log("Can attack again");
        yield break;
    }
}
