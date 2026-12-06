using UnityEngine;
using UnityEngine.SceneManagement;

public class RoomDificulty : MonoBehaviour
{
    private float difficultyIndex = 0.0f;
    private int totalRooms = 0;
    private int currentRoomIndex = 0;
    public int minEnemies = 0;
    public int maxEnemies = 0;
    public int minBoxes = 0;
    public int maxBoxes = 0;
    public float probApples = 0.0f;
    public float probWatermelons = 0.0f;
    public int enemyCapacity = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        totalRooms = SceneManager.sceneCountInBuildSettings - 1;
        currentRoomIndex = SceneManager.GetActiveScene().buildIndex;
        DifficultyIndex(currentRoomIndex, totalRooms); 
        SetDifficulty();
    }

    private void DifficultyIndex(int currentRoomIndex, int totalRooms)
    {
        difficultyIndex = (float)(currentRoomIndex - 1) / (float)(totalRooms - 1);
    }

    private void SetDifficulty()
    {
        // Set the difficulty parameters based on the difficulty index
        // Minimun of enemies is 3 to ensure player faces the three types of enemies in every room
        minEnemies = 3;
        maxEnemies = Mathf.RoundToInt(Mathf.Lerp(3, 10, difficultyIndex));
        
        // Minimun of boxes is 1 to ensure each room has at least one box.
        minBoxes = 1;
        maxBoxes = Mathf.RoundToInt(Mathf.Lerp(2, 4, difficultyIndex));

        // Apples are always present in the room, but watermelons appear more frequently as the difficulty increases.
        probApples = 1f;
        probWatermelons = Mathf.Lerp(0f, 1f, difficultyIndex);

        //TODO: Maybe it's not necessary?
        enemyCapacity = Mathf.RoundToInt(Mathf.Lerp(6, 15, difficultyIndex));
        Debug.Log($"Difficulty Index: {difficultyIndex}, Min Enemies: {minEnemies}, Max Enemies: {maxEnemies}, Min Boxes: {minBoxes}, Max Boxes: {maxBoxes}, Prob Apples: {probApples}, Prob Watermelons: {probWatermelons}, Enemy Capacity: {enemyCapacity}");
    }
}
