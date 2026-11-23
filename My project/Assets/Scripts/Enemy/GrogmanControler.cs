using System.Collections;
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
    }

    // Update is called once per frame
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
        yield return new WaitForSeconds(5f);
        agent.enabled = true;
        eState = EnemyState.Rushing;
        agent.SetDestination(roomGeneration.roomList[roomGeneration.currentRoomIndex+2].transform.position);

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
}
