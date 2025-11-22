using System.Threading;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public PlayerController PlayerController { get; set; }
    private float despawnTimer = 20;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Crystal"))
        {
            PlayerController.GainAmmo(collision.gameObject.GetComponent<Base_Breakable>().value);
        }
    }
    private void FixedUpdate()
    {
        despawnTimer -= Time.deltaTime;
        if (despawnTimer < 0)
        { Destroy(gameObject); }
    }
}
