using Unity.VisualScripting;
using UnityEngine;

public class Warp : MonoBehaviour
{

    [SerializeField] Transform playerloc;
    [SerializeField] int count = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {


        if (collision.gameObject.CompareTag("Hitbox") && count == 0)
        {

            count++;
            
            playerloc.position = new Vector3 (195, 4, 0);

            
        }





    }


}
