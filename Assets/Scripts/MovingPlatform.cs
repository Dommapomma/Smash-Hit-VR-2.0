using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField]
    private float speed = 5f;
    [SerializeField]
    private float scalingFactor = 1.0f;
    [SerializeField]
    private float currentSpeed = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentSpeed = speed;
    }

    // Update is called once per frame
    void Update()
    {
        currentSpeed += scalingFactor * Time.deltaTime;
        transform.Translate(Vector3.forward.normalized * currentSpeed * Time.deltaTime, Space.World);
    }
}
