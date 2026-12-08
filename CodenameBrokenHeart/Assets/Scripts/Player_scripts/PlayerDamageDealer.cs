using Assets.Scripts.Basic_Stat_scripts;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerDamageDealer : DamageDealer, IUpdateStats
{

    [SerializeField] public int maxDmgTotal;
    [SerializeField] private Player player;

    public void RecalculateStat()
    {
        this.maxDmgTotal = this.maxDmg + player.inventory.damageBonus;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GetComponent<Player>();
    }

    // Update is called once per frame
    void Update()
    {
        RecalculateStat();
    }
}
