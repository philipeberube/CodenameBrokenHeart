using Assets.Scripts.Game_Management_Scripts;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class Chest : MonoBehaviour
{
    Collider2D chestCol;
    Inventory inventory;
    private KeyCode interactKey = KeyCode.F;
    //Animator chestOpen;
    Scene uiScene;
    private bool playerInRange = false;

    [SerializeField] GameObject healthShard;
    [SerializeField] GameObject speedShard;
    [SerializeField] GameObject damageShard;

    [SerializeField] bool opened = false;


    private void Start()
    {
        uiScene = SceneManager.GetSceneByName("inventory_ui");
        chestCol = GetComponent<Collider2D>();

        GameObject playerObj = GameObject.Find("player");
        if (playerObj != null)
        {
            inventory = playerObj.GetComponent<Inventory>();
        }
    }

    private void Update()
    {

        /*
        //Debug.Log("F pressed. Player in range: " + playerInRange);
        if (Input.GetKeyDown(interactKey) && playerInRange && !opened)
        {
            
            OpenChest();
        }



        */
    }

    void OpenChest()
    {
        
        for (int i = 0; i<3 ; i++)
        {
            int xParameter = RNG.Instance.Next(70, 76);
            int yParameter = RNG.Instance.Next(36, 41);

            switch (RNG.Instance.Next(1, 4))
            {
                case 1:
                    inventory.CollectItem(speedShard, new Vector3(xParameter, yParameter, 0));
                    Debug.Log("Speed_buff selected"); break;

                case 2:
                    inventory.CollectItem(healthShard, new Vector3(xParameter, yParameter, 0));
                    Debug.Log("Health buff selected"); break;

                case 3:
                    inventory.CollectItem(damageShard, new Vector3(xParameter, yParameter, 0));
                    Debug.Log("dmg buff selected"); break;
            }
        }
        
        // TO DO : insert chest animation here...

        //To spawn the itm in a random spot in a chosen space in the inventory ui scene
        
        

        
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if(Input.GetKeyDown(KeyCode.F) && !opened)
        {
            opened = true;
            Debug.Log("collision and input detected");
            OpenChest();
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
