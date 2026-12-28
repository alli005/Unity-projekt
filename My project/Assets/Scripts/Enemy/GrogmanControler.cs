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
    private int groogRoomIndex;
    private bool moveCooldown = false;
    private bool hasPlayedAudio = false;
    [SerializeField] private float detectionRange = 20f;
    [SerializeField] private GameObject footstepSound;
    private Coroutine footstepsCoroutine;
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
        audioSource = transform.GetChild(0).transform.GetComponent<AudioSource>();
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

                if(player.GetComponent<Interact>().isHiding == false)
                {
                    eState = EnemyState.Following;
                    agent.ResetPath();
                    agent.SetDestination(player.position);
                    break;
                }
                else if (!agent.pathPending && agent.hasPath && agent.pathStatus == NavMeshPathStatus.PathComplete && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
                {
                    Despawn();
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
        if(groogRoomIndex == roomGeneration.currentRoomIndex)
        {
            print("Groogman and player in same room");
            agent.SetDestination(player.position);
            if(hasPlayedAudio == false)
            {
                audioSource.PlayOneShot(audioSource.clip);
                hasPlayedAudio = true;
            }
        }
        else
        {
            agent.SetDestination(roomGeneration.roomList[groogRoomIndex].transform.Find("Connectors").transform.Find("Connector2").transform.position);
        }
    }
    public IEnumerator StartRush()
    {
        groogRoomIndex = roomGeneration.currentRoomIndex-2;
        print(roomGeneration.roomList[roomGeneration.currentRoomIndex-2]);
        gameObject.transform.position = roomGeneration.roomList[roomGeneration.currentRoomIndex-2].transform.position;
        print("StartRush waiting...");
        audioSource.Play();

        yield return new WaitForSeconds(8f);
        print("StartRush");
        agent.enabled = true;
        eState = EnemyState.Rushing;
        destinationPos = roomGeneration.roomList[roomGeneration.currentRoomIndex+2].transform.position;
        agent.SetDestination(destinationPos);
        StartCoroutine(ForceEndRush());
        footstepsCoroutine = StartCoroutine(Footsteps());
    }
    private IEnumerator ForceEndRush()
    {
        yield return new WaitForSeconds(30f);
        if(agent.enabled == true)
        {
            Despawn();
            footstepSound.GetComponent<AudioSource>().Stop();
        }
    }
    private void Despawn()
    {
        print("Despawning");
        agent.enabled = false;
        transform.position = new Vector3(0f, 0f, 0f);
        eState = EnemyState.Waiting;
        if (footstepsCoroutine != null)
        {
            StopCoroutine(footstepsCoroutine);
            footstepsCoroutine = null;
        }
        footstepSound.GetComponent<AudioSource>().Stop();
    }

    private void MoveToNextRoom()
    {
        if(moveCooldown == false)
        {
            groogRoomIndex++;
            agent.enabled = false;
            transform.position = transform.position + transform.forward * 2;
            agent.enabled = true;
            agent.SetDestination(destinationPos);
            print("Move to next room...");
            StartCoroutine(MoveCooldown());
        }
        else{return;}
    }
    public void Spawn()
    {
        StartCoroutine(StartRush());
    }
    private void AttackPlayer()
    {
        player.GetComponent<HealthHandler>().TakeDamage(100, "Grogman");
    }
    private IEnumerator MoveCooldown()
    {
        moveCooldown = true;
        yield return new WaitForSeconds(1f);
        moveCooldown = false;
    }
    private IEnumerator Footsteps()
    {
        while (true)
        {
            footstepSound.GetComponent<AudioSource>().Play();
            yield return new WaitForSeconds(0.35f);
        }
    }
}
