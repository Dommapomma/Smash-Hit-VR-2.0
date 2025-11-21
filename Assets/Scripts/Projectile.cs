using System.Threading;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public PlayerController PlayerController { get; set; }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Crystal"))
        {
            PlayerController.GainAmmo(collision.gameObject.GetComponent<Base_Breakable>().value);
        }
    }
}
