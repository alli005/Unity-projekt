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
    [SerializeField] private float detectionRange = 5f;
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

        
        switch (eState)
        {
            case EnemyState.Rushing: 

                if(distanceToPlayer <= detectionRange && CanSeePlayer())
                {
                    eState = EnemyState.Following;
                }
                // if(!agent.pathPending && agent.remainingDistance <= 1f)
                // {
                //     agent.enabled = false;
                //     transform.position = new Vector3(0f, 0f, 0f);
                //     eState = EnemyState.Waiting;
                // }
                break;

            case EnemyState.Following: 
                FollowPlayer();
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
        audioSource.Play();
        yield return new WaitForSeconds(5f);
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
        var dirToPlayer = player.position - transform.position;
        if(Physics.Raycast(transform.position, dirToPlayer.normalized, out RaycastHit hit, dirToPlayer.magnitude))
        {
            return hit.transform == player;
        }
        return true;
    }
    private void MoveToNextRoom()
    {
        agent.enabled = false;
        transform.position = transform.position + transform.forward * 2;
        agent.enabled = true;
        agent.SetDestination(destinationPos);
    }
    public void Spawn()
    {
        StartCoroutine(StartRush());
    }
}
