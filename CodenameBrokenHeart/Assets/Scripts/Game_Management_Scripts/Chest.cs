using Assets.Scripts.Game_Management_Scripts;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class Chest : MonoBehaviour
{
    Collider2D chestCol;
    Inventory inventory;
    //Animator chestOpen;
    Scene uiScene;
    private void Start()
    {
        uiScene = SceneManager.GetSceneByName("inventory_ui");
        chestCol = GetComponent<Collider2D>();

        inventory = GameObject.Find("player").GetComponent<Inventory>();


    }

    void OpenChest()
    {
        // TO DO : insert chest animation here...

        //To spawn the itm in a random spot in a chosen space in the inventory ui scene
        int xParameter = RNG.Instance.Next(70, 76);
        int yParameter = RNG.Instance.Next(36, 41);

        switch(RNG.Instance.Next(1,4))
        {
            case 1: inventory.CollectItem(GameObject.Find("Speed_Buff"), new Vector3(xParameter, 0, yParameter));
                Debug.Log("Speed_buff selected"); break;

            case 2: inventory.CollectItem(GameObject.Find("Health_Shard"), new Vector3(xParameter, 0, yParameter));
                Debug.Log("Health buff selected"); break;

            case 3: inventory.CollectItem(GameObject.Find("Damage_Shard"), new Vector3(xParameter, 0, yParameter));
                Debug.Log("dmg buff selected");  break;
        }
        
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if(Input.GetKeyDown(KeyCode.F))
        {
            Debug.Log("collision and input detected");
            OpenChest();
        }
    }


}
