using UnityEngine;
using UnityEngine.SceneManagement;
public class ChangeScene : MonoBehaviour 
{
    //Función para ir a la escena del gameplay
    public void GoTogameplay()
    {
        SceneManager.LoadScene("gameplay");
    }
}
