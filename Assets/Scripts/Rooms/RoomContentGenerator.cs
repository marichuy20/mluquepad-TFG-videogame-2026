using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using System.Linq;

public class RoomContentGenerator : MonoBehaviour
{
    public GameObject WolfEnemyPrefab;
    public GameObject OwlEnemyPrefab;
    public GameObject CatEnemyPrefab;
    public GameObject EmptyBoxPrefab;
    public GameObject AppleBoxPrefab;
    public GameObject WatermelonBoxPrefab;
    private int[] enemiesCost;
    private GameObject[] roomBoxes;
    private List<GameObject> roomEnemies;
    private int numBoxes = 0;
    private PositionsGenerator positionsGenerator;
    private GameObject[] enemiesPrefabs;
    public Tilemap floor;
    public void InitContentGeneration(GameObject player, RoomDificulty roomDifficulty)
    {
        GenerateEnemiesCost();
        PositionPlayer(player);
        GenerateRoomContent(roomDifficulty);
    }

    private void PositionPlayer(GameObject player)
    {
        if(player != null)
        {
            // Position the player at the burrow entrace
            player.transform.position = new Vector3(-9f, -0.17f, 0);
        }
    }

    private void GenerateEnemiesCost()
    {
        //Init enemies prefab and Position generator class
        //TODO: Is there a way to automate prioritise the Long Distance enemy? 
        // And better way to create this array?

        //Cost is the index of this array, plus 1
        //Cost is get based on enemies attack impact (how much value they decrease of players health)
        enemiesPrefabs = new GameObject[] {OwlEnemyPrefab,WolfEnemyPrefab,CatEnemyPrefab};
    }

    private void GenerateRoomContent(RoomDificulty roomDifficulty)
    {
        positionsGenerator = new PositionsGenerator(floor);
        //Generate boxes num based on difficulty index
        numBoxes = Random.Range(roomDifficulty.minBoxes, roomDifficulty.maxBoxes + 1);
        // Create array with final num of boxes for the room
        roomBoxes = new GameObject[numBoxes];

        // Generate enemies based enemy costs and room capacity
        List<int> enemiesCost = new List<int>(){0};
        // Debug.Log("ENEMY CAPACITY: "+roomDifficulty.enemyCapacity);
        // Debug.Log("ENEMY SUM: "+enemiesCost.Sum());
        // Debug.Log("PREFAB LENGT: "+enemiesPrefabs.Length);
        while(enemiesCost.Sum() != roomDifficulty.enemyCapacity)
        {
            while(enemiesCost.Sum() < roomDifficulty.enemyCapacity)
            {
                int rndm = Random.Range(0,enemiesPrefabs.Length)+1;
                //Debug.Log("RANDOM: "+rndm);
                enemiesCost.Add(rndm);
            }

            //Create new variation if enemies sum does not fill room capacity
            if(enemiesCost.Sum() != roomDifficulty.enemyCapacity)
            {
                //Debug.Log("ARRAY EMPTYS");
                enemiesCost = new List<int>(){0};
            }
        }

        InstantiateAllEnemies(enemiesCost);
        
        // Generate boxes based on probability and placed them in available spawn zones
        for(int i = 0; i < numBoxes; i++)
        {
            if(roomDifficulty.probApples > 0f)
            {
                //Generate random value between 0 and 1
                float randomValue = Random.value;
                if(randomValue <= roomDifficulty.probApples)
                {
                    roomBoxes[i] = AppleBoxPrefab;
                    Instantiate(AppleBoxPrefab, positionsGenerator.SpawnPosition(),Quaternion.identity);
                    roomDifficulty.probApples -= 0.5f;
                }
            }

            if(roomDifficulty.probWatermelons > 0f)
            {
                //Generate random value between 0 and 1
                float randomValue = Random.value;
                if(randomValue <= roomDifficulty.probWatermelons)
                {
                    roomBoxes[i] = WatermelonBoxPrefab;
                    Instantiate(WatermelonBoxPrefab,positionsGenerator.SpawnPosition(),Quaternion.identity);
                    roomDifficulty.probWatermelons -= 0.5f;
                }
            }

            //If no full box was added, add empty box
            if(roomBoxes[i] == null)
            {
                roomBoxes[i] = EmptyBoxPrefab;
                Instantiate(EmptyBoxPrefab,positionsGenerator.SpawnPosition(), Quaternion.identity);
            }
        }
    }

    //Enemies are instantiated based on priority, in the order of prefab array
    //First, all the Long Distane enemies are generated (Owl)
    //Second, all the Cat enemies are generated
    //Finally, all the Wolfs enemies are generated
    private void InstantiateAllEnemies(List<int> cost)
    {
        for(int x = 0; x < enemiesPrefabs.Length; x++)
        {
            //Debug.Log("PREFAB:"+enemiesPrefabs[x]);
            for(int y = 0; y < cost.ToArray().Length; y++)
            {
                //Debug.Log("ENEMIES LIST:"+cost.ToArray()[y]);
                if(x+1 == cost.ToArray()[y])
                {
                    if(enemiesPrefabs[x] == OwlEnemyPrefab)
                    {
                        Instantiate(enemiesPrefabs[x], positionsGenerator.SpawnPositionLongDistanceEnemy(), Quaternion.identity);
                    }else
                    {
                        Instantiate(enemiesPrefabs[x], positionsGenerator.SpawnPosition(), Quaternion.identity);
                    }
                }
            }
        }
    }
}
