
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class CarHandler : MonoBehaviour
{
    private NavMeshAgent agent;

    [SerializeField] private GameObject player;
    [SerializeField] private GameObject soundEngine;

    private bool damageStarted = false;

    private void Start()
    {
        player = GameObject.Find("Player");
        agent = GetComponent<NavMeshAgent>();
        agent.enabled = true;
        
    }

    private void Update()
    {
        Drive(player.transform);
    }

    private void Drive(Transform target)
    {
        agent.SetDestination(target.position);

        if (!damageStarted)
        {
            damageStarted = true;
            StartCoroutine(DamagePlayer());
            soundEngine.GetComponent<AudioSource>().Play();
        }
    }

    private IEnumerator DamagePlayer()
    {
        yield return new WaitForSeconds(2f);

        player.GetComponent<HealthHandler>().TakeDamage(100, "Walking on Red");
        Destroy(transform.gameObject);
    }
}
