using Assets.Scripts.Game_Management_Scripts;
using UnityEngine;
using UnityEngine.Events;

public class Chest : MonoBehaviour
{
    Collider2D chestCol;
    Inventory inventory;
    private KeyCode interactKey = KeyCode.F;
    //Animator chestOpen;
    private bool playerInRange = false;

    private void Start()
    {
        GameObject playerObj = GameObject.Find("player");
        if (playerObj != null)
        {
            inventory = playerObj.GetComponent<Inventory>();
        }
        
    }
    private void update()
    {
        Debug.Log("F pressed. Player in range: " + playerInRange);
        if (Input.GetKeyDown(interactKey) && playerInRange)
        {
            OpenChest();
        }
    }

    void OpenChest()
    {
        // TO DO : insert chest animation here...

        //To spawn the itm in a random spot in a chosen space in the inventory ui scene
        int xParameter = RNG.Instance.Next(70, 76);
        int yParameter = RNG.Instance.Next(36, 41);

        switch(RNG.Instance.Next(1,4))
        {
            case 1: inventory.CollectItem(GameObject.Find("Speed_Buff"), new Vector3(xParameter, yParameter, 0 )); Debug.Log("Speed_Buff"); break;

            case 2: inventory.CollectItem(GameObject.Find("Health_Shard"), new Vector3(xParameter, yParameter, 0)); Debug.Log("Health_Shard"); break;

            case 3: inventory.CollectItem(GameObject.Find("Damage_Shard"), new Vector3(xParameter, yParameter, 0)); Debug.Log("Damage_Shard"); break;
        }

    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }

}
