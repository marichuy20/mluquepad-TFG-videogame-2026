using System.Linq;
using UnityEngine;

public class RoomContentGenerator : MonoBehaviour
{
    public GameObject WolfEnemyPrefab;
    public GameObject OwlEnemyPrefab;
    public GameObject CatEnemyPrefab;
    public GameObject EmptyBoxPrefab;
    public GameObject AppleBoxPrefab;
    public GameObject WatermelonBoxPrefab;
    private GameObject[] roomBoxes;
    private int numEnemies = 0;
    private int numBoxes = 0;
    private PositionsGenerator positionsGenerator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    public void PositionBunnyPlayer(GameObject player)
    {
        if(player != null)
        {
            // Position the player at the burrow entrace
            player.transform.position = new Vector3(-9f, -0.17f, 0);
        }
    }

    public void GenerateRoomContent(RoomDificulty roomDifficulty)
    {
        GameObject[] enemiesPrefabs = new GameObject[] {WolfEnemyPrefab, OwlEnemyPrefab, CatEnemyPrefab};
        numEnemies = Random.Range(roomDifficulty.minEnemies, roomDifficulty.maxEnemies + 1);
        numBoxes = Random.Range(roomDifficulty.minBoxes, roomDifficulty.maxBoxes + 1);
        roomBoxes = new GameObject[numBoxes];
        //Init Position generator class
        positionsGenerator = new PositionsGenerator();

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
                    Instantiate(AppleBoxPrefab, positionsGenerator.SpawnPositionBox(),Quaternion.identity);
                    // Decrease significantly probability for next box
                    roomDifficulty.probApples = roomDifficulty.probApples - 0.5f;
                }
            }

            if(roomDifficulty.probWatermelons > 0f && roomBoxes.Contains(WatermelonBoxPrefab) == false)
            {
                //Generate random value between 0 and 1
                float randomValue = Random.value;
                if(randomValue <= roomDifficulty.probWatermelons)
                {
                    roomBoxes[i] = WatermelonBoxPrefab;
                    Instantiate(WatermelonBoxPrefab,positionsGenerator.SpawnPositionBox(),Quaternion.identity);
                    // Decrease significantly probability for next box
                    roomDifficulty.probWatermelons = roomDifficulty.probWatermelons - 0.5f;
                }
            }

            if(roomBoxes[i] == null)
            {
                roomBoxes[i] = EmptyBoxPrefab;
                Instantiate(EmptyBoxPrefab,positionsGenerator.SpawnPositionBox(), Quaternion.identity);
            }
        }

        // Generate enemies based on priority - order in the array: Wolf is first, then Owl, then Cat. 
        // TODO: Prioritise cat enemies because they are box
        for(int i = 0; i < numEnemies; i++)
        {
            if(enemiesPrefabs[i % enemiesPrefabs.Length] == OwlEnemyPrefab)
            {
                Instantiate(enemiesPrefabs[i % enemiesPrefabs.Length], positionsGenerator.SpawnPositionLongDistanceEnemy(), Quaternion.identity);
            }else if(enemiesPrefabs[i % enemiesPrefabs.Length] == CatEnemyPrefab)
            {
                Instantiate(enemiesPrefabs[i % enemiesPrefabs.Length], positionsGenerator.SpawnPositionBox(), Quaternion.identity);
            }
            else
            {
                Instantiate(enemiesPrefabs[i % enemiesPrefabs.Length], positionsGenerator.ObjectPosition(), Quaternion.identity);
            }
        }
    }
}
