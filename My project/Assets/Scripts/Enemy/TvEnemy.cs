using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class TvEnemy : MonoBehaviour
{
    private Transform player;
    private NavMeshAgent agent;
    private bool moveState = false;
    [SerializeField] private ParticleSystem pS;
    private Rigidbody rb;
    [SerializeField] private GameObject redScreen;
    [SerializeField] private GameObject greenScreen;
    [SerializeField] private GameObject warningScreen;
    private bool hasDamaged = false;
    private float oldagentSpeed;
    void Start()
    {
        player = GameObject.Find("Player").transform;
        agent = transform.GetComponent<NavMeshAgent>();
        rb = player.GetComponent<Rigidbody>();
        oldagentSpeed = agent.speed;
        StartCoroutine(StateCycle());
    }

    // Update is called once per frame
    void Update()
    {
        if(PlayerisMoving && moveState == false)
        {
            AttackPlayer();
        }
        FollowPlayer();
    }
    private IEnumerator StateCycle()
    {
        while (true)
        {
            DisplayGreen();
            yield return new WaitForSeconds(Random.Range(2, 9));
            DisplayWarning();
            yield return new WaitForSeconds(2);
            DisplayRed();
            yield return new WaitForSeconds(4);
        }
    }
    private void DisplayWarning()
    {
        redScreen.SetActive(false);
        greenScreen.SetActive(false);
        warningScreen.SetActive(true);
        moveState = true;
    }
    private void DisplayRed()
    {
        redScreen.SetActive(true);
        greenScreen.SetActive(false);
        warningScreen.SetActive(false);
        moveState = false;
        agent.speed = 0;
    }
    private void DisplayGreen()
    {
        redScreen.SetActive(false);
        greenScreen.SetActive(true);
        warningScreen.SetActive(false);
        moveState = true;
        hasDamaged = false;
        agent.speed = oldagentSpeed;
    }
    private void FollowPlayer()
    {
        agent.SetDestination(player.position);
    }
    private void AttackPlayer()
    {
        if(hasDamaged == false)
        {
            pS.Play();  
            StartCoroutine(DamagePlayer());
            //agent.speed = 1;
            hasDamaged = true;
        }
    }
    private bool PlayerisMoving
    {
        get 
        {
            return rb.linearVelocity.magnitude > 0.1f;
        }
    }
    private IEnumerator DamagePlayer()
    {
        yield return new WaitForSeconds(2);
        player.GetComponent<HealthHandler>().TakeDamage(100, "Gunter"); 
    }
}
