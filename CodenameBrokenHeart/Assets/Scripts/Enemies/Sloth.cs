using UnityEngine;

public class Sloth : MonoBehaviour
{
    [SerializeField] DamageDealer dd;
    [SerializeField] Collider2D slothCol;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dd = GetComponent<DamageDealer>();
        slothCol = GetComponent<Collider2D>();
    }

    // Update is called once per frame
    void Update()
    {


        
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        /*if (other.gameObject.CompareTag("Player"))
        {
            PlayerHealth playerhealth = other.gameObject.GetComponent<PlayerHealth>();
            playerhealth.Heal(-1);

        }*/

    }


}
