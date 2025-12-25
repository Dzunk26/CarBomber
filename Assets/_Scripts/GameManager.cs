using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public virtual void ReloadSceenGameOver()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
