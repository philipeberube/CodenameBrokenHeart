using UnityEngine;

public class despawnArea : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Sloth") || other.gameObject.CompareTag("Wasp") || other.gameObject.CompareTag("Player") || other.gameObject.CompareTag("Bear"))
        {
            Destroy(other.gameObject);
        }
        
    }


    // Update is called once per frame
    void Update()
    {
        
    }




}
