using UnityEngine;

public class Sloth : MonoBehaviour
{



    [SerializeField] DamageDealer dd;
    [SerializeField] Collider2D slothCol;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    SlothHealth shp;

    void Start()
    {
        dd = GetComponent<DamageDealer>();
        slothCol = GetComponent<Collider2D>();
        shp = GetComponent<SlothHealth>();
    }

    // Update is called once per frame
    void Update()
    {


        
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Hitbox") && !shp.isDead)
        {
            PlayerHealth playerhealth = other.gameObject.GetComponentInParent<PlayerHealth>();
            playerhealth.TakeDamage(1);

        }

    }


}
