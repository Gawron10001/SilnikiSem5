using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerBounce : MonoBehaviour
{

    public float bounceForce = 12.0f;
    public float protectTime = 0.5f;

    private Rigidbody2D body;
    private int zonesInside;
    private float protectedUntil;

    public bool CanBounce => zonesInside > 0;
    public bool IsProtected => Time.time < protectedUntil;
    public GameObject bounceCommunicat;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }    

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        zonesInside = 0;
    }

    public void EnterZone()
    {
        zonesInside++;
        Debug.Log("EnterZone");

        bounceCommunicat.SetActive(true);
    }

    public void ExitZone()
    {
        zonesInside = Mathf.Max(0, zonesInside - 1);
        Debug.Log("ExitZone");
        bounceCommunicat.SetActive(false);
    }

    private void OnJump()
    {
        if(!CanBounce) return;

        body.linearVelocityY = 0f;
        body.AddForce(Vector2.up * bounceForce, ForceMode2D.Impulse);
        protectedUntil = Time.time + protectTime;
    }
}
