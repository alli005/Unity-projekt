using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

public class EnemyController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private Transform player;
    [Header("Settings")]
    [SerializeField] private float patrolWaitTime = 8.5f;
    [SerializeField] private float stopAtDistance = 0.5f;
    [SerializeField] private float detectionRange = 12f;
    [SerializeField] private float viewAngle = 120f;
    [SerializeField] private float loserPlayerTime = 5f;
    [SerializeField] private float slapTime = 3f;
    [SerializeField] private GameObject bulletModel;
    private Rigidbody bulletRb;
    [SerializeField] private GameObject shootPos;
    

    private enum EnemyState
    {
        Patrolling,
        Following,
        Attacking
    }

    private bool isPlaying;
    private NavMeshAgent agent;
    private Animator animator;
    private EnemyState eState = EnemyState.Patrolling;
    private int currentPatrolIndex;
    private bool isWaiting;
    private float timeSinceLostPlayer;
    private bool isAttacking;
    private bool slapCooldown = false;
    private HealthHandler healthHandler;
    [SerializeField] private float shootCooldown = 0.3f;
    private float shootTimer;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = transform.GetChild(0).GetComponent<Animator>();
        player = GameObject.Find("Player").transform;
        healthHandler = player.GetComponent<HealthHandler>();
    }
    private void Start()
    {
        GoToNextPatrolPoint();
    }

    private void Update()
    {
        var distanceToPlayer = Vector3.Distance(player.position, transform.position);

        switch (eState)
        {
            case EnemyState.Patrolling: 
                Patrol(); 
                if(distanceToPlayer <= detectionRange && CanSeePlayer())
                {
                    eState = EnemyState.Following;
                }
                break;

            case EnemyState.Following: 
                FollowPlayer();
                if (!CanSeePlayer())
                {
                    timeSinceLostPlayer += Time.deltaTime;
                    if(timeSinceLostPlayer >= loserPlayerTime)
                    {
                        eState = EnemyState.Patrolling;
                        GoToClosestPatrolPoint();
                    }
                }
                else
                {
                    timeSinceLostPlayer = 0f;
                }
                break;
            case EnemyState.Attacking:
                SlapPlayer();
                break;
        }
        float playerDistance = Vector3.Distance(player.position, transform.position);
        if(playerDistance <= 4)
        {
            SlapPlayer();
        }
        if (shootTimer > 0f)
        {
            shootTimer -= Time.deltaTime;
        }
        
    }
    private void ShootPlayer()
    {
        var dir = player.position + new Vector3(0,0.5f,0) - shootPos.transform.position;
        //print($"worldpos:{transform.position}    playerpos:{player.transform.position}      dir:{dir}");
        dir.Normalize();
        GameObject bullet = Instantiate(bulletModel, transform.Find("ShootPart1"));
        bullet.transform.position = shootPos.transform.position;
        bullet.GetComponent<Bullethandler>().SetDirection(dir);
    }
    private void SlapPlayer()
    {
        print("Player Slaped");
        if (!slapCooldown)
        {
            animator.SetBool("walking", false);
            animator.SetBool("hit", true);
            slapCooldown = true;
            animator.Play("SlapAnimation", 0, 0f);
            healthHandler.TakeDamage(70, "Oskis");
            StartCoroutine(SlapCooldown());
        }
        eState = EnemyState.Following;
    
    
    }
    private IEnumerator SlapCooldown()
    {
        yield return new WaitForSeconds(slapTime);
        slapCooldown = false;
    }
    private void FollowPlayer()
    {
        animator.SetBool("hit", false);
        animator.SetBool("walking", true);
        agent.SetDestination(player.position);
        if (CanSeePlayer() && shootTimer <= 0f)
        {
            ShootPlayer();
            shootTimer = shootCooldown;
        }
    }
    private void StartAttacking()
    {
        agent.isStopped = true;
        isAttacking = true;
        //animator. attackanimation
    }
    private void Attack()
    {
        agent.isStopped = true;
        var direction = (player.position - transform.position).normalized;
        direction.y = 0f;
        if(direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }
    private void OnBiteAnimationEnd()
    {
        isAttacking = false;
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

        isWaiting = false;

        if (eState != EnemyState.Patrolling)
        {
            agent.isStopped = false;
            yield break;
        }

        agent.isStopped = false;
        GoToNextPatrolPoint();

        if (Random.Range(1, 3) == 2)
        {
            animator.SetBool("scooba", true);
        }
    }
    private void GoToClosestPatrolPoint()
    {
        if(patrolPoints.Length == 0) return;
        var closestIndex = 0;
        var closestDistance = float.MaxValue;

        for(var i = 0; i < patrolPoints.Length; i++)
        {
            var distance = Vector3.Distance(transform.position, patrolPoints[i].position);
            if(distance < closestDistance)
            {
                closestDistance = distance;
                closestIndex = i;
            }
        }

        currentPatrolIndex = closestIndex;
        agent.SetDestination(patrolPoints[currentPatrolIndex].position);
    }
    private void GoToNextPatrolPoint()
    {

        if(patrolPoints.Length == 0) return;

        agent.SetDestination(patrolPoints[currentPatrolIndex].position);
        currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
        animator.SetBool("scooba", false);
        animator.SetBool("walking", true);

    }
    private bool CanSeePlayer()
    {
        return IsFacingPlayer() && HasClearPathToPlayer();
    }
    private bool IsFacingPlayer()
    {
        var dirToPlayer = (player.position - transform.position).normalized;
        var angle = Vector3.Angle(transform.forward, dirToPlayer);
        return angle <= viewAngle / 2;
    }
    private bool HasClearPathToPlayer()
    {
        var direction = player.position - transform.position;

        if (Physics.Raycast(
            transform.position,
            direction.normalized,
            out RaycastHit hit,
            direction.magnitude))
        {
            return hit.transform == player ||
                hit.transform.IsChildOf(player);
        }

        return true;
    }
}

