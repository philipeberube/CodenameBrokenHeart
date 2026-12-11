using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Inventory : MonoBehaviour
{

    [SerializeField] public int healthBonus;
    [SerializeField] public int damageBonus;
    [SerializeField] public float speedBonus;
    
    [SerializeField] public List<GameObject> ownedItems;
    [SerializeField] public List<GameObject> equippedBuffs;
    [SerializeField] Scene scene;

    //Scene InventoryScene = SceneManager.GetSceneByName("inventory_UI");
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scene = SceneManager.GetSceneByName("inventory_UI");
    }

    public void CollectItem(GameObject buffItem, Vector3 SpawnPos)
    {
        ownedItems.Add(buffItem);
        
        InstantiateInInventory(buffItem, SpawnPos);
        
    }

    public void EquipItem(GameObject buffItem)
    {
        buffItem.GetComponent<BuffItem>().isApplied = true;
        
        equippedBuffs.Add(buffItem);
    }

    public void UnequipItem(GameObject buffItem)
    {
        equippedBuffs.Remove(buffItem);

        buffItem.GetComponent<BuffItem>().isApplied = true;
    }

    private void InstantiateInInventory(GameObject itm, Vector3 spawnPos)
    {
        

        //GameObject newBuff = Instantiate(itm, spawnPos, Quaternion.identity);

        SceneManager.MoveGameObjectToScene(Instantiate(itm, spawnPos, Quaternion.identity), SceneManager.GetSceneByName("inventory_UI"));
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
