using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class GrogmanControler : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Transform player;
    private NavMeshAgent agent;
    private Animator animator;
    private RoomGeneration roomGeneration;
    private Vector3 grogPos;
    private float timeSinceLostPlayer;
    private Vector3 destinationPos;
    private AudioSource audioSource;
    [SerializeField] private float detectionRange = 20f;
     private enum EnemyState
    {
        Rushing,
        Following,
        Waiting
    }
    private EnemyState eState = EnemyState.Waiting;
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        roomGeneration = GameObject.Find("RoomGeneration").GetComponent<RoomGeneration>();
        audioSource = transform.GetComponent<AudioSource>();
    }

    // Update is called once per frame
    private void OnTriggerEnter(Collider other)
    {
        print("Collided with trigger");
        if(other.tag == "Connector")
        {
            MoveToNextRoom();
        }
    }
    void Update()
    {
        var distanceToPlayer = Vector3.Distance(player.position, transform.position);

        Debug.DrawLine(transform.position, agent.pathEndPosition);
        switch (eState)
        {
            case EnemyState.Rushing: 

                if(distanceToPlayer <= detectionRange && CanSeePlayer())
                {
                    eState = EnemyState.Following;
                    agent.ResetPath();
                    agent.SetDestination(player.position);
                    break;
                }
                if (!agent.pathPending && agent.hasPath && agent.pathStatus == NavMeshPathStatus.PathComplete && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
                {
                    print("Despawning");
                    print($"PendingPath:{agent.pathPending}   Distance to Player:{distanceToPlayer}");
                    agent.enabled = false;
                    transform.position = new Vector3(0f, 0f, 0f);
                    eState = EnemyState.Waiting;
                }
                break;

            case EnemyState.Following: 
                FollowPlayer();
                if(distanceToPlayer <= 5)
                {
                    AttackPlayer();
                }
                break;
                
        }
    }
    private void FollowPlayer(){
        agent.SetDestination(player.position);
    }
    public IEnumerator StartRush()
    {
        print(roomGeneration.roomList[roomGeneration.currentRoomIndex-2]);
        gameObject.transform.position = roomGeneration.roomList[roomGeneration.currentRoomIndex-2].transform.position;
        print("StartRush waiting...");
        audioSource.Play();
        yield return new WaitForSeconds(5f);
        print("StartRush");
        agent.enabled = true;
        eState = EnemyState.Rushing;
        destinationPos = roomGeneration.roomList[roomGeneration.currentRoomIndex+2].transform.position;
        agent.SetDestination(destinationPos);
    }
    private bool CanSeePlayer()
    {
        return HasClearPathToPlayer();
    }
    private bool HasClearPathToPlayer()
    {
        Vector3 origin = transform.position + Vector3.up * 1.5f;
        Vector3 target = player.position + Vector3.up * 1f;

        Vector3 dirToPlayer = target - origin;

        if (Physics.Raycast(origin, dirToPlayer.normalized,
            out RaycastHit hit, dirToPlayer.magnitude))
        {
            return hit.transform == player || hit.transform.IsChildOf(player);
        }

        return true;
    }
    private void MoveToNextRoom()
    {
        agent.enabled = false;
        transform.position = transform.position + transform.forward * 2;
        agent.enabled = true;
        agent.SetDestination(destinationPos);
        print("Move to next room...");
    }
    public void Spawn()
    {
        StartCoroutine(StartRush());
    }
    private void AttackPlayer()
    {
        player.GetComponent<HealthHandler>().TakeDamage(100);
    }
}
