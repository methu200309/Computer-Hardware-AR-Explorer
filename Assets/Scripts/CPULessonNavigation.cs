
using UnityEngine;
using UnityEngine.SceneManagement;

public class CPULessonNavigation : MonoBehaviour
{
    public void GoBack()
    {
        SceneManager.LoadScene("LearningScene");
    }
}
