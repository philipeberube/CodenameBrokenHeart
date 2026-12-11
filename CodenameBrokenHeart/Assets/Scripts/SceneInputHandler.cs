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
    

    private bool isMainMenuOpen = false;

    private void Start()
    {
        
        
            
            SceneManager.LoadSceneAsync(2,LoadSceneMode.Additive);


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
            ToggleMainMenu();

        }


        if(Input.GetKeyDown(KeyCode.C))
        {


            if (camera.enabled)
            {
                camera.enabled = false;
                Time.timeScale = 1.0f;
                gameObject.GetComponent<PlayerHealth>().RecalculateStat();
            }
            else
            {
                camera.enabled = true;

                Time.timeScale = 0.01f;
            }



        }


       



    }

    public void ToggleMainMenu()
    {
        if (!isMainMenuOpen)
        {
            SceneManager.LoadScene(0, LoadSceneMode.Additive);
            Time.timeScale = 0.01f; // Optional: pauses gameplay while browsing
            isMainMenuOpen = true;
                
        }
        else
        {      
            Time.timeScale = 1f; // Resumes gameplay
            isMainMenuOpen = false;
            SceneManager.UnloadSceneAsync(0);
        }
    }


    private IEnumerator getCam()
    {
        yield return new WaitForSeconds(lagtime);


        camera = Camera.main;
        camera.enabled = false;
    }


}
