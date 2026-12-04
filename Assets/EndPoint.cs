using UnityEngine;
using UnityEngine.SceneManagement;

public class EndPoint : MonoBehaviour
{
    public string levelName = "New Scene";
    private void OnTriggerEnter2D(Collider2D collision)
    {
        SceneManager.LoadScene(levelName, LoadSceneMode.Single);
    }
}
