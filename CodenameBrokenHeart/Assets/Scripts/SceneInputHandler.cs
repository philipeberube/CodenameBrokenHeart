using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneInputHandler : MonoBehaviour
{    
    
    private bool isInventoryOpen = false;
    private bool isMainMenuOpen = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleMainMenu();
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            ToggleInventory();
        }
    

    }

    public void ToggleInventory()
    {
        if (!isInventoryOpen)
        {
            SceneManager.LoadScene(2, LoadSceneMode.Additive);
            Time.timeScale = 0f; // Optional: pauses gameplay while browsing
            isInventoryOpen = true;
        }
        else
        {
            SceneManager.UnloadSceneAsync(2);
            Time.timeScale = 1f; // Resumes gameplay
            isInventoryOpen = false;
        }
    }

    public void ToggleMainMenu()
    {
        if (!isMainMenuOpen)
        {
            SceneManager.LoadScene(0, LoadSceneMode.Additive);
            Time.timeScale = 0f; // Optional: pauses gameplay while browsing
            isMainMenuOpen = true;
        }
        else
        {
            SceneManager.UnloadSceneAsync(0);
            Time.timeScale = 1f; // Resumes gameplay
            isMainMenuOpen = false;
        }
    }

}
