using UnityEngine;
using UnityEngine.SceneManagement;

public class ScriptContoller : MonoBehaviour
{
    
    public void NextLevel()
    {
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex + 1);
    }
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadSceneAsync(sceneName);
    }
}

