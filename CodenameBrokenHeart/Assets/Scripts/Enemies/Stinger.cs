using Unity.VisualScripting;
using UnityEngine;

public class Stinger : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private Transform stingerLoc;
    private Transform Playerloc;
    private Rigidbody2D rb;

    void Start()
    {

        stingerLoc = GetComponent<Transform>();
        rb = GetComponent<Rigidbody2D>();
        GameObject player = GameObject.FindWithTag("Player");

        if (player != null)
        {

            Playerloc = player.GetComponent<Transform>();

            Vector2 direction = ((Vector2)Playerloc.position - rb.position).normalized;

            transform.right = (Vector2)direction ;
            transform.rotation *= Quaternion.Euler(0f,0f,180f) ;

            rb.linearVelocity = direction * 3;

        }
        



    }

    // Update is called once per frame
    void Update()
    {
        

        




    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
            

        if (collision.gameObject.CompareTag("Hitbox") && !GetComponent<enemyHealth>().isDead)
        {
            Debug.Log("Hit an enemy!");
            PlayerHealth playerhealth = collision.gameObject.GetComponentInParent<PlayerHealth>();
            playerhealth.TakeDamage(1);
        }
        




    }
}
