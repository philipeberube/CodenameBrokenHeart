using NUnit.Framework;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.Events;
public class PlayerBuffApplicationHandler : MonoBehaviour
{
    [SerializeField] DropZoneObjectHandler dropZoneHandler;

    [SerializeField] Inventory inventory;

    [SerializeField] Player player;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        this.inventory = GameObject.Find("player").GetComponent<Inventory>();

        this.player = GameObject.Find("player").GetComponent<Player>();

        SetBonuses();
        

    }



    void SetBonuses()
    {

        //applying the remaining bonuses whhile verifying they arent already there
        foreach (BuffItem b in inventory.equippedBuffs)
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
        }

    }

    public void ApplyBonusToStats()
    {
        player.health.maxHealthTotal = player.health.maximumBaseHealth + this.inventory.healthBonus;
        player.speed = player.speed + this.inventory.speedBonus;
        player.attack.maxDmg = player.health.maximumBaseHealth + this.inventory.damageBonus;
    }

    // Update is called once per frame
    void Update()
    {

    }
}
