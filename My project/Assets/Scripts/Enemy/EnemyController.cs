using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform[] patrolPoints;
    [Header("Settings")]
    [SerializeField] private float patrolWaitTime = 8.5f;
    [SerializeField] private float stopAtDistance = 0.5f;

    private bool isPlaying;
    private NavMeshAgent agent;
    private Animator animator;
    private int currentPatrolIndex;
    private bool isWaiting;
    //private int slumptal = Random.Range(1, 11);
    private int randomNum;
    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = transform.GetChild(0).GetComponent<Animator>();
        
    }
    private void Start()
    {
        GoToNextPatrolPoint();
    }

    private void Update()
    {
        Patrol();
    }
    private void Patrol()
    {
        if(isWaiting) return;
        if(!agent.pathPending && agent.remainingDistance <= stopAtDistance)
        {
            StartCoroutine(WaitAtPatrolPoint());
        }
    }

    private IEnumerator WaitAtPatrolPoint()
    {
        animator.SetBool("walking", false);
        isWaiting = true;
        agent.isStopped = true;

        yield return new WaitForSeconds(patrolWaitTime);
        agent.isStopped = false;
        GoToNextPatrolPoint();
        isWaiting = false;
        if(Random.Range(1, 3) == 2)
        {
            animator.SetBool("scooba", true);
        }
    }
    private void GoToNextPatrolPoint()
    {

        if(patrolPoints.Length == 0) return;

        agent.SetDestination(patrolPoints[currentPatrolIndex].position);
        currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
        animator.SetBool("scooba", false);
        animator.SetBool("walking", true);

    }
}
