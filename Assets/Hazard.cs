using UnityEngine;

public class Hazard : MonoBehaviour
{
    public int damage = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out PlayerHealth health))
        {
            if(collision.TryGetComponent(out PlayerBounce bounce) && bounce.IsProtected) return;

            health.AddHealth(-damage);
        }
    }
}
