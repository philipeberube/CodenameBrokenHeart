using UnityEngine;
using System.Collections.Generic;
using System.Text;
using Assets.Scripts.Game_Management_Scripts;
using Assets.Scripts.Basic_Stat_scripts;

public class Chest : MonoBehaviour
{
    [SerializeField] private Animator chestAnimator;

    [SerializeField] private GameObject[] lootPrefabs;
    [SerializeField] private KeyCode openChest = KeyCode.V;

    private bool isOpened = false;
    private bool isPlayerNearby = false;

    private void Update()
    {
        if(isPlayerNearby && !isOpened && Input.GetKeyDown(openChest))
        {
            OpenChest();
        }
    }

    private void OpenChest()
    {
        isOpened = true;
        if (chestAnimator != null)
            chestAnimator.SetTrigger("Open");

        SpawnLoot();
    }

    private void SpawnLoot() 
    {
        if ( lootPrefabs == null || lootPrefabs.Length == 0) return;

        foreach (var item in lootPrefabs) 
        {
            
            switch(RNG.Instance.Next(0, 100))
            {
                case < 33:
                    //Inventory.CollectItem(GameObject.Find();
                    break;
                case < 66:
                    break;
                case < 99:
                    break;
                default:
                    break;

            }
        }
    }
}
