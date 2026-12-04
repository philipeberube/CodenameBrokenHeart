using NUnit.Framework;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.Events;
public class BuffApplicationHandler : MonoBehaviour
{
    [SerializeField] DropZoneObjectHandler dropZoneHandler;

    [SerializeField] Inventory inventory;

    [SerializeField] Player player;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        SetBonuses();
        inventory = GetComponent<Inventory>();
        player = GetComponent<Player>();
    }



    void SetBonuses()
    {

        //checking inventory for any plates that were recently changed to active
        /*foreach (BuffItem item in player.plateInventory)
        {
            if (item.isApplied && !inappliedBuffs.Find(x => x.id == item.id))
            {
                appliedBuffs.Add(item);
            }
        }*/

        //verifying that all the bonuses applied are actually declared as active
        foreach (BuffItem item in inventory.equippedBuffs)
        {
            item.isAlreadyAdded = false;
            if (!item.isApplied)
            {
                switch (item.type)
                {
                    case BuffItemType.HealthBuff:
                        inventory.healthBonus -= Convert.ToInt32(item.buffAmt);
                        break;
                    case BuffItemType.SpeedBuff:
                        inventory.speedBonus -= item.buffAmt;
                        break;
                    case BuffItemType.DamageBuff:
                        inventory.damageBonus += Convert.ToInt32(item.buffAmt);
                        break;
                }
                inventory.equippedBuffs.Remove(item);
            }
        }

        //applying the remaining bonuses whhile verifying they arent already there
        foreach (BuffItem b in inventory.equippedBuffs)
        {
            if (!b.isAlreadyAdded)
            {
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

                b.isAlreadyAdded = true;
            }

        }

    }

    public void ApplyBonusToStats()
    {
        player.health.maxHealthTotal += inventory.healthBonus;
        player.speed += inventory.speedBonus;
        player.attack.maxDmg += inventory.damageBonus;
    }

    // Update is called once per frame
    void Update()
    {

    }
}
