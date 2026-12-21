using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using System.Linq;

public class RoomContentGenerator : MonoBehaviour
{
    public GameObject owlEnemyPrefab;
    public GameObject catEnemyPrefab;
    public GameObject wolfEnemyPrefab;
    public GameObject EmptyBoxPrefab;
    public GameObject AppleBoxPrefab;
    public GameObject WatermelonBoxPrefab;
    private GameObject[] enemiesPrefabsList;
    private GameObject[] roomBoxes;
    private int numBoxes = 0;
    private PositionsGenerator positionsGenerator;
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
        //Initi prefab list unorganized
        enemiesPrefabsList = new GameObject[]{owlEnemyPrefab,catEnemyPrefab,wolfEnemyPrefab};

        //Organised prefabs list based on enemies attack cost - upward
        for(int x = 0; x < enemiesPrefabsList.Length; x++)
        {
            for(int y = x; y < enemiesPrefabsList.Length; y++)
            {
                //Sort enemies list based on their attackImpact value - upward
                if(enemiesPrefabsList[y].GetComponentInChildren<Enemy>().attackImpact < enemiesPrefabsList[x].GetComponentInChildren<Enemy>().attackImpact)
                {
                    //Interchange position when next one value is lower
                    GameObject aux = enemiesPrefabsList[x];
                    enemiesPrefabsList[x] = enemiesPrefabsList[y];
                    enemiesPrefabsList[y] = aux;
                }
            }
        }

        foreach(var enemy in enemiesPrefabsList)
        {
            Debug.Log("GAME OBJECT: "+ enemy);
        }
    }

    private void GenerateRoomContent(RoomDificulty roomDifficulty)
    {
        positionsGenerator = new PositionsGenerator(floor);
        // Create array with final num of boxes for the room
        roomBoxes = new GameObject[Random.Range(roomDifficulty.minBoxes, roomDifficulty.maxBoxes + 1)];

        // Generate enemies based enemy costs and room capacity
        List<int> finalEnemiesCost = new List<int>(){0};
        while(finalEnemiesCost.Sum() != roomDifficulty.enemyCapacity)
        {
            while(finalEnemiesCost.Sum() < roomDifficulty.enemyCapacity)
            {
                int rndm = Random.Range(0,enemiesPrefabsList.Length)+1;
                Debug.Log("RAND: "+rndm);
                finalEnemiesCost.Add(rndm);
            }

            //Create new variation if enemies sum does not fill room capacity
            if(finalEnemiesCost.Sum() != roomDifficulty.enemyCapacity)
            {
                Debug.Log("NEW LIST GENERATED");
                finalEnemiesCost = new List<int>(){0};
            }
        }

        InstantiateAllEnemies(finalEnemiesCost);
        
        // Generate boxes based on probability and placed them in available spawn zones
        for(int i = 0; i < roomBoxes.Length; i++)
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

    //Enemies are instantiated based on priority, in the order of prefab list
    //First, all the Long Distane enemies are generated (Owl)
    //Then, the rest of the enemies are generated
    private void InstantiateAllEnemies(List<int> cost)
    {
        //First iterate through the list and instantiate all the Long Distance Enemies
        for(int i = 1; i < cost.ToArray().Length; i++)
        {
            for(int y = 0; y < enemiesPrefabsList.Length; y++)
            {
                int auxY = y;
                //For our current system, Long Distance Enemy don't have Short Distance Enemy components
                if(cost.ToArray()[i] == auxY+1 && !enemiesPrefabsList[y].GetComponentInChildren<ShortDistanceEnemy>())
                {
                    Debug.Log("LONG DISTANCE ENEMY CREATED");
                    Instantiate(enemiesPrefabsList[y], positionsGenerator.SpawnPositionLongDistanceEnemy(), Quaternion.identity);
                }
            }
        }

        //Lastly iterate again through the list and instantiate all the Long Distance Enemies
        for(int y = 1; y < cost.ToArray().Length; y++)
        {
            Debug.Log("REST OF ENEMIES GENERATED: "+ cost.ToArray()[y]);
            int aux = cost.ToArray()[y]-1;
            Debug.Log("AUX: "+aux);
            //Cost is the index in the prefab list, plus 1
            if(enemiesPrefabsList[aux].GetComponentInChildren<ShortDistanceEnemy>())
            {
                Instantiate(enemiesPrefabsList[aux], positionsGenerator.SpawnPosition(), Quaternion.identity);
            }
        }
    }
}
