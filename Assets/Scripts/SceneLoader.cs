using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void Play()
    {
        SceneManager.LoadScene("CharacterCreator");
    }

    public void Exit()
    {
        Application.Quit();
    }
}