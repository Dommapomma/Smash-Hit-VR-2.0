using UnityEngine;

public class Door : Base_Breakable
{
    [SerializeField]
    private GameObject doorPart;
    [SerializeField]
    private GameObject triggerPart;

    public override void OnCollisionEnter(Collision collision)
    {
        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.thisCollider.gameObject == triggerPart && contact.otherCollider.CompareTag("Marble")) 
            {
                Break();
                break;
            }

        }
    }

    public override void Break()
    {
        Destroy(doorPart);
    }
}
