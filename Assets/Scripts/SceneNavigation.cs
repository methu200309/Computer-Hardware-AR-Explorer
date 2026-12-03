
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneNavigation : MonoBehaviour
{
    public void OpenHomeScene()
    {
        SceneManager.LoadScene("HomeScene");
    }

    public void OpenLearningScene()
    {
        SceneManager.LoadScene("LearningScene");
    }

    public void OpenPreQuizScene()
    {
        SceneManager.LoadScene("PreQuizScene");
    }

    public void OpenPostQuizScene()
    {
        SceneManager.LoadScene("PostQuizScene");
    }

    public void OpenGPULessonScene()
    {
        SceneManager.LoadScene("GPULessonScene 1");
    }

    public void OpenSettingsScene()
    {
        SceneManager.LoadScene("SettingsScene");
    }

    public void OpenCPULessonScene()
    {
        SceneManager.LoadScene("CPULessonScene");
    }

    // CPU AR Scene Navigation
    public void OpenCPUARScene()
    {
        SceneManager.LoadScene("CPUARScene");
    }
}
