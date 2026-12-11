using UnityEngine;
using UnityEngine.Events;

public class enemyHealth : Health
{
    [SerializeField] public int maxHealthTotal; //Max health + buffs
    

    public void Heal(int healingAmt)
    {
        currentHealth += healingAmt;
    }


    public override void TakeDamage(int dmg)
    {
        this.currentHealth -= dmg;
        onTakeDamage.Invoke();

        if (currentHealth > 1)
        {
            isDead = true;
            this.GetComponent<Rigidbody2D>().gravityScale = 1;
            this.GetComponent<BoxCollider2D>().isTrigger = true;

        }

    }

    protected override void Die()
    {
        base.Die();

    }
}
