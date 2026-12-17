using UnityEngine;

public class HazardBounceZone : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.TryGetComponent(out PlayerBounce player))
        {
            player.EnterZone();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.TryGetComponent(out PlayerBounce player))
        {
            player.ExitZone();
        }
    }   
}
