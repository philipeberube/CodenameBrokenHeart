using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{


    [SerializeField] public int maximumBaseHealth = 5; //for player: this will be used as a baseline as default health amt
    [SerializeField] public int currentHealth;
    [SerializeField] public bool isDead = false;
    [SerializeField] UnityEvent onDeath;
    [SerializeField] protected UnityEvent onTakeDamage;


    void Start()
    {
        currentHealth = maximumBaseHealth;
    }

    /*
    public void RegenerateHealth(int amount)
    {
        currentHealth += amount;
        if (currentHealth > maximumHealth)
        {
            currentHealth = maximumHealth;
        }
        else if (currentHealth < 0) 
        {
            currentHealth = 0;
        }
    }*/

    public virtual void TakeDamage(int dmg)
    {
        this.currentHealth -= dmg;
        onTakeDamage.Invoke();

        if (currentHealth < 1)
        {
            isDead = true;
            
        }

    }
    protected virtual void Die()
    {
        onDeath.Invoke();
        Destroy(this.gameObject);
    }
    // Update is called once per frame


    void Update()
    {
        if (currentHealth < 1)
        {
            isDead = true;
            GetComponent<Rigidbody2D>().gravityScale = 1;
            GetComponent<BoxCollider2D>().isTrigger = true;
        }


    }
}
