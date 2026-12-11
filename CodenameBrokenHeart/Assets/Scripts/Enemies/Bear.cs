using System.Collections;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;
using UnityEngine.LowLevel;

public class Bear : MonoBehaviour
{


    [SerializeField] float speed = 3f;
    float actSpeed = 3f;
    Rigidbody2D rb;
    Transform bearLoc;
    Transform playerLoc;
    [SerializeField] float range = 1f;
    float distanceToPlayer;
    float nextAnimOcc = 0f;
    [SerializeField] public bool isTransitionMuted = false;
    Animator animator;
    enemyHealth ehp;

    bool faceRight = true;

    [SerializeField] public Collider2D[] attackColliders;

    float input2;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        bearLoc = GetComponent<Transform>();
        ehp = GetComponent<enemyHealth>();



        GameObject player = GameObject.FindWithTag("Player");

        if (player != null)
        {

            playerLoc = player.GetComponent<Transform>();

        }

        StartCoroutine(turn());


    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time >= nextAnimOcc)
        {
            isTransitionMuted = false;
            actSpeed = speed;

        }


        input2 = rb.linearVelocityX;

        if (input2 != 0)
        {
            animator.SetBool("isRunning", true);
        }
        else
        {
            animator.SetBool("isRunning", false);
        }




        float distanceToPlayer = Vector2.Distance(bearLoc.position, playerLoc.position);

        if (distanceToPlayer < range && isTransitionMuted == false && !ehp.isDead)
        {
            attack();
        }
        else if (!isTransitionMuted && !ehp.isDead)
        {
            move();
        }




    }


    void move()
    {

        


        if (playerLoc.position.x > bearLoc.position.x && faceRight)
        {
            rb.linearVelocity = new Vector2(speed, rb.linearVelocityY);
        }
        else if (playerLoc.position.x < bearLoc.position.x && !faceRight)
        {
            rb.linearVelocity = new Vector2(-speed, rb.linearVelocityY);
        }

        if (input2 != 0)
        {
            animator.SetBool("isRunning", true);
        }
        else
        {
            animator.SetBool("isRunning", false);
        }


    }




    void attack()
    {

        animator.Play("bearBrawl");
        isTransitionMuted = true;
        nextAnimOcc = Time.time + 2f;
        StartCoroutine(windup());
        

    }




    private void LaunchAttack(Collider2D col)
    {
        Rigidbody2D playerCorpse;
        Collider2D[] cols = Physics2D.OverlapBoxAll(col.bounds.center, col.bounds.extents * 2, 0, LayerMask.GetMask("Hitbox")); //tofix
        foreach (Collider2D c in cols)
        {

            Debug.Log(c.name);

            if (c.gameObject.CompareTag("Hitbox"))
            {

                Debug.Log("hit player!");

                PlayerHealth php = c.gameObject.GetComponentInParent<PlayerHealth>();

                php.TakeDamage(1);

                if (php.isDead)
                {
                    playerCorpse = c.gameObject.GetComponentInParent<Rigidbody2D>();
                    playerCorpse.linearVelocity = new Vector2((playerCorpse.linearVelocity.x + rb.linearVelocityX+7) *transform.localScale.x, 7 + rb.linearVelocityY);

                }


            }


        }

    }


    IEnumerator turn()
    {
        while (true)
        {
            yield return new WaitForSeconds(1.8f);

            if (playerLoc.position.x > bearLoc.position.x)
            {
                yield return new WaitForSeconds(1.5f);
                transform.localScale = new Vector3(4, 4, 4);
                faceRight = true;

            }
            else
            {
                yield return new WaitForSeconds(1.5f);
                transform.localScale = new Vector3(-4, 4, 4);
                faceRight = false;
            }

            rb.constraints = RigidbodyConstraints2D.None;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;



        }
    }

    IEnumerator windup()
    {
        yield return new WaitForSeconds(1f);

        if (!ehp.isDead)
        {
            LaunchAttack(attackColliders[0]);
            animator.Play("bearBrawl2");
        }
        

    }



}
