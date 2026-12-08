using Assets.Scripts.Basic_Stat_scripts;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerDamageDealer : DamageDealer, IUpdateStats
{

    [SerializeField] public int maxDmgTotal;
    [SerializeField] private Player player;

    void Start()
    {
        player = GetComponent<Player>();
    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        base.OnTriggerEnter2D(other);
    }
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
