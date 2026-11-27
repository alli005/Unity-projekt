
using Unity.VisualScripting;
using UnityEngine;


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
        spawnChance++;
        print("Calculating Spawning");
        if(roomNum <= 3)
        {
            return;
        }
        else if(roomNum == roomGeneration.specialRoomInterval || roomNum == roomGeneration.specialRoomInterval*2 || roomNum == roomGeneration.specialRoomInterval*3 || roomNum == roomGeneration.specialRoomInterval * 4)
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
            
            //Ta fram ett random tal, gör det ungefär 10% chans att öka. Gör så att chansen byggs upp efter varje rum, så nästa blir 20% nästa 30 osv. kolla också så att det skiljer sig minst 1-2 rum innan den spawnar något nytt igen.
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
