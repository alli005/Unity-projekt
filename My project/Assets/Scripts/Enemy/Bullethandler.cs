using UnityEngine;

public class Bullethandler : MonoBehaviour
{
    [SerializeField] private float duration = 10f;
    [SerializeField] private float speed = 20;
    [SerializeField] private int damage = 10;
    private void Start()
    {
        Destroy(gameObject, duration);
    }

    public void SetDirection(Vector3 direction)
    {
        
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.linearVelocity = direction * speed;
    }
}
