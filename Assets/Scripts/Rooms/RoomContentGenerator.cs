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
    private RoomDificulty roomDifficulty;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Get current room difficulty settings
        roomDifficulty = GetComponent<RoomDificulty>();
        // WolfEnemyPrefab = Resources.Load<GameObject>("GameObjects/WolfEnemy");
        // OwlEnemyPrefab = Resources.Load<GameObject>("GameObjects/OwlEnemy");
        // CatEnemyPrefab = Resources.Load<GameObject>("GameObjects/CatEnemy");
        // EmptyBoxPrefab = Resources.Load<GameObject>("GameObjects/EmptyBox");
        // AppleBoxPrefab = Resources.Load<GameObject>("GameObjects/AppleBox");
        // WatermelonBoxPrefab = Resources.Load<GameObject>("GameObjects/WatermelonBox");
        GenerateContent();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void GenerateContent()
    {
        GameObject[] enemiesPrefabs = {WolfEnemyPrefab, OwlEnemyPrefab, CatEnemyPrefab};
        int numEnemies = Random.Range(roomDifficulty.minEnemies, roomDifficulty.maxEnemies + 1);
        int numBoxes = Random.Range(roomDifficulty.minBoxes, roomDifficulty.maxBoxes + 1);
        GameObject[] roomBoxes = new GameObject[numBoxes];
        Debug.Log("boxes: " + numBoxes);

        // Is this type of generation good? Priority based.
        // Generate enemies based on priority - order in the array: Wolf is first, then Owl, then Cat. 
        for(int i = 0; i < numEnemies; i++)
        {
            Instantiate(enemiesPrefabs[i % enemiesPrefabs.Length]);
        }

        // TODO improve
        // Generate boxes based on probability
        for(int i = 0; i < numBoxes; i++)
        {
            if(!roomBoxes.Contains(AppleBoxPrefab))
            {
                roomBoxes[i] = AppleBoxPrefab;
                Instantiate(AppleBoxPrefab);
            }else if (!roomBoxes.Contains(WatermelonBoxPrefab) && roomDifficulty.probWatermelons == 1f)
            {
                roomBoxes[i] = WatermelonBoxPrefab;
                Instantiate(WatermelonBoxPrefab);
            }else
            {
                roomBoxes[i] = EmptyBoxPrefab;
                Instantiate(EmptyBoxPrefab);
            }
        }
    }
}
