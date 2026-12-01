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

    public float viewDistance = 10f;
    public LayerMask obstacleMask;
    private LineRenderer lineRenderer;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 2;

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


        StartCoroutine(Shoot());









        // Cast a ray in the direction the object is facing (transform.right for 2D)
        RaycastHit2D hit = Physics2D.Raycast(transform.position, transform.right, viewDistance, obstacleMask);

        // Set the start point of the line
        lineRenderer.SetPosition(0, transform.position);

        if (hit.collider != null)
        {
            // Stop the line at the wall/obstacle it hit
            lineRenderer.SetPosition(1, hit.point);
        }
        else
        {
            // Draw the line to its maximum distance
            lineRenderer.SetPosition(1, transform.position + transform.right * viewDistance);
        }


    }





    private IEnumerator Shoot()
    {
        while (true)
        {
            // Wait for the specified interval before spawning
            yield return new WaitForSeconds(attackInt);


            

            Vector3 spawnPosition = new Vector3(transform.position.x, transform.position.y, transform.position.z);

            // birth sloth
            Instantiate(stinger, spawnPosition, Quaternion.identity);
        }
    }




}
