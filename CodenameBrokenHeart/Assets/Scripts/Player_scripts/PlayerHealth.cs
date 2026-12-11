using Assets.Scripts.Basic_Stat_scripts;
using UnityEngine;

public class PlayerHealth : Health, IUpdateStats
{
    [SerializeField] public int maxHealthTotal; //Max health + buffs

    int prevhpb = 0;
    int curhpb = 0;

    public void Heal(int healingAmt)
    {
        currentHealth += healingAmt;
    }

    public void RecalculateStat()
    {
        curhpb = gameObject.GetComponent<Inventory>().healthBonus;


        if (curhpb != prevhpb)
        {
            currentHealth += curhpb - prevhpb;
            prevhpb = curhpb;
        }
        


            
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
