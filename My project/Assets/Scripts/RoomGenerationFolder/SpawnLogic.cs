
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;


public class SpawnLogic : MonoBehaviour
{
    [SerializeField] private RoomGeneration roomGeneration;
    [SerializeField] private GameObject grogMan;
    private int oldRoomNum = 0;
    private GrogmanControler grogmanControler;
    private int lastSpawnIndex;
    private float spawnChance = 0;
    private enum Entities{
        Grogman
    }
    private Entities entity;
    
    void Start()
    {
        roomGeneration = GameObject.Find("RoomGeneration").GetComponent<RoomGeneration>();
        grogmanControler = grogMan.GetComponent<GrogmanControler>();
    }
    void Update()
    {
       if(oldRoomNum != roomGeneration.currentRoomIndex)
        {
            SpawnCalculator(roomGeneration.currentRoomIndex);
        }
        oldRoomNum = roomGeneration.currentRoomIndex;
    }

    private void SpawnCalculator(int roomNum)
    {
        if(grogMan.GetComponent<NavMeshAgent>() == false)
        {
            spawnChance++;
            print("Calculating Spawning");
            if(roomNum <= 3)
            {
                return;
            }
            else if(roomNum == roomGeneration.specialRoomInterval || roomNum % roomGeneration.specialRoomInterval == 0 )
            {
                return;
            }
            else
            {
                if(Random.Range(1, 11) < spawnChance)
                {
                    print("Spawning Grogman");
                    SpawnEntity(roomNum);
                } 
            }
        }
        else
        {
            return;
        }
    }
    private void SpawnEntity(int roomNum)
    {
        lastSpawnIndex = roomNum;
        entity = (Entities)Random.Range(0, System.Enum.GetValues(typeof(Entities)).Length);
        if(entity == Entities.Grogman)
        {
            grogmanControler.Spawn();
        }
        spawnChance = 0;
    }
    //grogmanControler.StartCoroutine(grogmanControler.StartRush());
}
