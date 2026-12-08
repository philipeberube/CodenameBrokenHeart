using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Inventory : MonoBehaviour
{

    [SerializeField] public int healthBonus;
    [SerializeField] public int damageBonus;
    [SerializeField] public float speedBonus;
    
    [SerializeField] public List<BuffItem> ownedItems;
    [SerializeField] public List<BuffItem> equippedBuffs;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void CollectItem(BuffItem buffItem)
    {
        ownedItems.Add(buffItem);
        Instantiate(buffItem);
    }

    public void EquipItem(BuffItem buffItem)
    {
        equippedBuffs.Add(buffItem);
    }

    private void InstantiateInInventory(BuffItem itm)
    {
        // work in progress : testing pending chest script
        Instantiate(itm);
        SceneManager.MoveGameObjectToScene(itm.gameObject, SceneManager.GetSceneByName("inventory_UI"));
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
