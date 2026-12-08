using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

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

    void CollectItem(BuffItem buffItem)
    {
        ownedItems.Add(buffItem);
        Instantiate(buffItem);
    }

    void EquipItem(BuffItem buffItem)
    {
        equippedBuffs.Add(buffItem);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
