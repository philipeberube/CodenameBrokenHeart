using UnityEngine;
using UnityEngine.LowLevel;

public class Bear : MonoBehaviour
{


    [SerializeField] float speed = 3f;
    float actSpeed = 3f;
    Rigidbody2D rb;
    Transform bearLoc;
    Transform playerLoc;
    [SerializeField] float range = 5f;
    float distanceToPlayer;
    float nextAnimOcc = 0f;
    [SerializeField] public bool isTransitionMuted = false;
    Animator animator;

    [SerializeField] public Collider2D[] attackColliders;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        bearLoc = GetComponent<Transform>();



        GameObject player = GameObject.FindWithTag("Player");

        if (player != null)
        {

            playerLoc = player.GetComponent<Transform>();

        }


    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time >= nextAnimOcc)
        {
            isTransitionMuted = false;
            actSpeed = speed;

        }






        float distanceToPlayer = Vector2.Distance(bearLoc.position, playerLoc.position);

        if (distanceToPlayer < range && isTransitionMuted == false)
        {
            attack();
        }





        
    }




    void attack()
    {

        animator.Play("bearBrawl");
        isTransitionMuted = true;
        nextAnimOcc = Time.time + 0.5f;
        LaunchAttack(attackColliders[0]);

    }




    private void LaunchAttack(Collider2D col)
    {
        Rigidbody2D test;
        Collider2D[] cols = Physics2D.OverlapBoxAll(col.bounds.center, col.bounds.extents * 2, 0, LayerMask.GetMask("Hitbox")); //tofix
        foreach (Collider2D c in cols)
        {

            Debug.Log(c.name);

            if (c.gameObject.CompareTag("Player"))
            {

                Debug.Log("hit player!");

                PlayerHealth php = c.gameObject.GetComponent<PlayerHealth>();

                php.TakeDamage(1);

                if (php.isDead)
                {
                    test = c.gameObject.GetComponent<Rigidbody2D>();
                    test.linearVelocity = new Vector2(test.linearVelocity.x + transform.localScale.x + rb.linearVelocityX, 3 + rb.linearVelocityY);

                }


            }


        }

    }




}
