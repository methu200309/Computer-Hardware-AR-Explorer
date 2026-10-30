
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneNavigation : MonoBehaviour
{
    public void OpenLearningScene()
    {
        SceneManager.LoadScene("LearningScene");
    }

    public void OpenHomeScene()
    {
        SceneManager.LoadScene("HomeScene");
    }
}
