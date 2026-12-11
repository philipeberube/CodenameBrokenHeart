using Assets.Scripts.Basic_Stat_scripts;
using Assets.Scripts.Game_Management_Scripts;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerDamageDealer : DamageDealer, IUpdateStats
{

    [SerializeField] public int maxDmgTotal;
    [SerializeField] private Player player;

    void Start()
    {
        player = GetComponent<Player>();

        RecalculateStat();
    }

    //protected override void OnTriggerEnter2D(Collider2D other)
    //{
    //     DealDamage(other, RNG.Instance.Next(minDmg, maxDmgTotal + 1));
    //}
    public void RecalculateStat()
    {
        this.maxDmgTotal = this.maxDmg + player.inventory.damageBonus;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created


    // Update is called once per frame
    void Update()
    {
        RecalculateStat();
    }
}
