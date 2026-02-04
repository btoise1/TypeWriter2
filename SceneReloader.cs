using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class SceneReloader : MonoBehaviour
{
    public void ReloadScene()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);
    }
}