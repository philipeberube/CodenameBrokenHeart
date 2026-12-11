using System.Net.NetworkInformation;
using UnityEngine;
using System.Collections;

public class Wasp : MonoBehaviour
{
    [SerializeField] Player player;
    [SerializeField] Transform playerLoc;
    [SerializeField] Transform waspLoc;
    [SerializeField] SpriteRenderer waspSprite;
    [SerializeField] float attackInt = 3.5f;
    [SerializeField] GameObject stinger;

    [SerializeField] float viewDistance = 10f;
    [SerializeField] LayerMask obstacleMask;
    private LineRenderer lineRenderer;
    enemyHealth ehp;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ehp = GetComponent<enemyHealth>();
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 2;

        StartCoroutine(Shoot());

        player = GameObject.FindWithTag("Player").GetComponent<Player>();
        playerLoc = player.GetComponent<Transform>();


    }

    // Update is called once per frame
    void Update()
    {
        if (playerLoc.position.x > waspLoc.position.x )
        {
            waspSprite.flipX = false;
        }
        else
        {
            waspSprite.flipX = true;
        }


        









        


    }





    private IEnumerator Shoot()
    {
        while (true)
        {

            yield return new WaitForSeconds(0.1f);

            while (canSeePlayer())
            {
                // Wait for the specified interval before spawning
                yield return new WaitForSeconds(1.9f);

               
                if (canSeePlayer() && !ehp.isDead)
                {

                    

                    Vector3 spawnPosition = new Vector3(transform.position.x, transform.position.y, transform.position.z);

                    // birth sloth
                    Instantiate(stinger, spawnPosition, Quaternion.identity);

                }
                

            }
            
        }
    }



    public bool canSeePlayer()
    {

        //if no player, false
        if (player == null) return false;

        //if player too far, false
        float distanceToPlayer = Vector2.Distance(waspLoc.position, playerLoc.position);
        if (distanceToPlayer > viewDistance) return false;


        //if no walls in way, true
        RaycastHit2D hit = Physics2D.Linecast(waspLoc.position, playerLoc.position, obstacleMask);

        if (hit.collider == null ) return true;

        return false;


    }






}
