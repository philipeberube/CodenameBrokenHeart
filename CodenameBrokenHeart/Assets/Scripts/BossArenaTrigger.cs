using System.Threading;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;

public class BossArenaTrigger : MonoBehaviour
{
    [SerializeField] GameObject bear;
    int count = 0;

    [SerializeField] CinemachineCamera forestcam;
    [SerializeField] CinemachineCamera bosscam;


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

            Vector3 spawnPosition = new Vector3(245, 4, 0);

            Instantiate(bear, spawnPosition, Quaternion.identity);

            forestcam.enabled = false;
            bosscam.enabled = true;


        }





    }



}
