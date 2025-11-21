using UnityEngine;

public class Base_Breakable : MonoBehaviour
{
    public int value = 3;

    public virtual void OnCollisionEnter(Collision collision)
    {
        Break();
    }
    public virtual void Break()
    {
         Destroy(gameObject);
    }
}
