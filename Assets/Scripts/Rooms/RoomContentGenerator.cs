using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class RoomContentGenerator : MonoBehaviour
{
    public GameObject WolfEnemyPrefab;
    public GameObject OwlEnemyPrefab;
    public GameObject CatEnemyPrefab;
    public GameObject EmptyBoxPrefab;
    public GameObject AppleBoxPrefab;
    public GameObject WatermelonBoxPrefab;
    private GameObject[] roomBoxes;
    private GameObject[] roomEnemies;
    private int numEnemies = 0;
    private int numBoxes = 0;
    private PositionsGenerator positionsGenerator;
    private GameObject[] enemiesPrefabs;
    public Tilemap floor;
    public void InitContentGeneration(GameObject player, RoomDificulty roomDifficulty)
    {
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

    private void GenerateRoomContent(RoomDificulty roomDifficulty)
    {
        //Init enemies prefab and Position generator class
        enemiesPrefabs = new GameObject[] {OwlEnemyPrefab,CatEnemyPrefab,WolfEnemyPrefab};
        positionsGenerator = new PositionsGenerator(floor);
        //Generate enemies range based on difficulty index
        numEnemies = Random.Range(roomDifficulty.minEnemies, roomDifficulty.maxEnemies + 1);
        numBoxes = Random.Range(roomDifficulty.minBoxes, roomDifficulty.maxBoxes + 1);
        // Create array with final enemies and boxes of the room
        roomEnemies = new GameObject[numEnemies];
        roomBoxes = new GameObject[numBoxes];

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
                    roomDifficulty.probApples -= 0.3f;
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
                    roomDifficulty.probWatermelons -= 0.3f;
                }
            }

            //If no full box was added, add empty box
            if(roomBoxes[i] == null)
            {
                roomBoxes[i] = EmptyBoxPrefab;
                Instantiate(EmptyBoxPrefab,positionsGenerator.SpawnPosition(), Quaternion.identity);
            }
        }

        // Generate enemies based on priority - order in the prefab array: Cat, then Owl, then Wolf. 
        for(int i = 0; i < roomEnemies.Length; i++)
        {
            if(enemiesPrefabs[i % enemiesPrefabs.Length] == OwlEnemyPrefab)
            {
                roomEnemies[i] = OwlEnemyPrefab;
            }else if(enemiesPrefabs[i % enemiesPrefabs.Length] == CatEnemyPrefab)
            {
                roomEnemies[i] = CatEnemyPrefab;
            }
            else
            {
                roomEnemies[i] = WolfEnemyPrefab;
            }
        }

        InstantiateAllEnemies();
    }

    //Enemies are instantiated based on priority, in the order of prefab array
    //First, all the Owl enemies are generated
    //Second, all the Cat enemies are generated
    //Finally, all the Wolfs enemies are generated
    private void InstantiateAllEnemies()
    {
        for(int x = 0; x < enemiesPrefabs.Length; x++)
        {
            for(int y = 0; y < roomEnemies.Length; y++)
            {
                if(enemiesPrefabs[x] == roomEnemies[y])
                {
                    if(roomEnemies[y] == CatEnemyPrefab)
                    {
                        Instantiate(CatEnemyPrefab, positionsGenerator.SpawnPosition(), Quaternion.identity);
                    }else if(roomEnemies[y] == OwlEnemyPrefab)
                    {
                        Instantiate(OwlEnemyPrefab, positionsGenerator.SpawnPositionLongDistanceEnemy(), Quaternion.identity);
                    }else if(roomEnemies[y] == WolfEnemyPrefab)
                    {
                        Instantiate(WolfEnemyPrefab, positionsGenerator.SpawnPosition(), Quaternion.identity);
                    }
                }
            }
        }
    }
}
