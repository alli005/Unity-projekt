using Unity.VisualScripting;
using UnityEngine;

public class Bullethandler : MonoBehaviour
{
    [SerializeField] private float duration = 10f;
    [SerializeField] private float speed = 20f;
    [SerializeField] private int damage = 25;
    private HealthHandler healthHandler;
    private void Start()
    {
        Destroy(gameObject, duration);
    }

    public void SetDirection(Vector3 direction)
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.linearVelocity = direction * speed;
    }
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.transform.tag == "Player")
        {
            var healthHandler = collision.collider.GetComponent<HealthHandler>();
            healthHandler.TakeDamage(damage, "Oskis laser");
            Destroy(gameObject);
        }
    }

}
