using UnityEngine;

public class SlothHealth : Health
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public override void TakeDamage(int dmg)
    {
        this.currentHealth -= dmg;
        onTakeDamage.Invoke();

        if (currentHealth < 1)
        {
            isDead = true;

        }

    }

}
