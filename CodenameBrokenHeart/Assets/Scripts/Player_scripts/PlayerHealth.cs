using Assets.Scripts.Basic_Stat_scripts;
using UnityEngine;

public class PlayerHealth : Health, IUpdateStats
{
    [SerializeField] public int maxHealthTotal; //Max health + buffs

    public void Heal(int healingAmt)
    {
        currentHealth += healingAmt;
    }

    public void RecalculateStat()
    {
        maxHealthTotal = maximumBaseHealth + this.gameObject.GetComponent<Player>().inventory.healthBonus;
        currentHealth += gameObject.GetComponent<Inventory>().healthBonus;
    }

    protected override void Die()
    {
        base.Die();
        //Change Scene to gameover scene --> main menu 

    }

    private void Update()
    {
        

        if (currentHealth < 1)
        {
            isDead = true;
            GetComponent<Rigidbody2D>().gravityScale = 1;
            GetComponent<BoxCollider2D>().isTrigger = true;
        }

    }






}
