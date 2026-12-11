using System.Collections;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.SceneManagement;



public class SceneInputHandler : MonoBehaviour
{

    [SerializeField] int sceneNumber;
    [SerializeField] int count = 0;
    [SerializeField] public Camera camera;
    [SerializeField] int lagtime;


    private void Start()
    {
        
        
            
            SceneManager.LoadScene(2,LoadSceneMode.Additive);


        StartCoroutine(getCam());

        

        

    }

    void Update()
    {

       // if (count == 0)
        //{


          //  camera = Camera.main;


            
           // count++;
           // SceneManager.SetActiveScene(SceneManager.GetSceneByName("Forest"));
            //camera.enabled = false;
            
            
       // }




        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene(0);

        }

        if(Input.GetKeyDown(KeyCode.C))
        {


            if (camera.enabled)
            {
                camera.enabled = false;
                Time.timeScale = 1.0f;
            }
            else
            {
                camera.enabled = true;

                Time.timeScale = 0f;
            }



        }


        



    }




    private IEnumerator getCam()
    {
        yield return new WaitForSeconds(lagtime);


        camera = Camera.main;
        camera.enabled = false;
    }


}
