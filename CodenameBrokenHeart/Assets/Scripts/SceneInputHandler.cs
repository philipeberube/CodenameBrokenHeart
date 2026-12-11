using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneInputHandler : MonoBehaviour
{
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) 
        {
            SceneManager.LoadScene(0);

        }

        if(Input.GetKeyDown(KeyCode.C))
        {
            SceneManager.LoadScene(2);

        }

      
    }
}
