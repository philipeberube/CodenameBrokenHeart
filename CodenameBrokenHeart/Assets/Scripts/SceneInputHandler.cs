using UnityEngine;
using UnityEngine.SceneManagement;



public class SceneInputHandler : MonoBehaviour
{

    [SerializeField] int sceneNumber;
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) 
        {
            SceneManager.LoadScene(0);

        }

        if(Input.GetKeyDown(KeyCode.C))
        {
            if (sceneNumber == 1)
            {
                SceneManager.LoadScene(2);
            }
            else
            {
                SceneManager.LoadScene(1);
            }

            
        }

      
    }
}
