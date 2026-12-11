using NUnit.Framework;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.Events;
using Unity.VisualScripting;
public class PlayerBuffApplicationHandler : MonoBehaviour
{
    [SerializeField] DropZoneObjectHandler dropZoneHandler;

    [SerializeField] Inventory inventory;

    [SerializeField] Player player;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        

        player = GameObject.Find("player").GetComponent<Player>();
        inventory = player.gameObject.GetComponent<Inventory>();

        SetBonuses();
        

    }

    void Update()
    {
        SetBonuses();
    }


    void SetBonuses()
    {

        inventory.healthBonus = 0;
        inventory.damageBonus = 0;
        inventory.speedBonus = 0;

        //applying the remaining bonuses whhile verifying they arent already there
        foreach (GameObject go in inventory.equippedBuffs)
        {
            
            BuffItem b = go.GetComponent<BuffItem>();
            switch (b.type)
            {

                case BuffItemType.HealthBuff:
                    
                    inventory.healthBonus += Convert.ToInt32(b.buffAmt);
                    break;
                case BuffItemType.SpeedBuff:
                    
                    inventory.speedBonus += b.buffAmt;
                    break;
                case BuffItemType.DamageBuff:
                    
                    inventory.damageBonus += Convert.ToInt32(b.buffAmt);
                    break;
            }
        }

    }

    // Update is called once per frame
    
}
