using UnityEngine;
using UnityEngine.SceneManagement;
public class ChangeSceneToMenu : MonoBehaviour
{
  public void GoToMenu()
    {
        SceneManager.LoadScene("menu");
    }
}
