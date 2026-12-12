using UnityEngine;
using UnityEngine.SceneManagement;

public class RoomDificulty
{
    private float difficultyIndex = 0.0f;
    private int totalRooms = 0;
    private int currentRoomIndex = 0;
    public int minEnemies = 0;
    public int maxEnemies = 0;
    public int numEnemies = 0;
    public int minBoxes = 0;
    public int maxBoxes = 0;
    public float probApples = 0.0f;
    public float probWatermelons = 0.0f;
    public int enemyCapacity = 0;

    public RoomDificulty()
    {
        // Calculate Dificulty Index and create difficulty params for current room
        DifficultyIndex();
        SetDifficulty();
    }

    private void DifficultyIndex()
    {
        totalRooms = SceneManager.sceneCountInBuildSettings - 2; //Not counting Intro scene and Final scene
        currentRoomIndex = SceneManager.GetActiveScene().buildIndex;
        difficultyIndex = (float)(currentRoomIndex - 1) / (float)(totalRooms - 1);
    }

    private void SetDifficulty()
    {
        // Set the difficulty parameters based on the difficulty index
        // Minimun of enemies is 3 to ensure player faces the three types of enemies in every room
        numEnemies = Mathf.RoundToInt(Mathf.Lerp(4, 4+(totalRooms-1), difficultyIndex));
        
        // Minimun of boxes is 1 to ensure each room has at least one box.
        minBoxes = 2;
        maxBoxes = 3;

        //Prob of apples is higher in the first rooms, while prob of watermelon increases with room number
        probApples = Mathf.Lerp(1.0f, 0.5f, difficultyIndex);
        probWatermelons = Mathf.Lerp(0.0f, 1.0f, difficultyIndex);

        //TODO: Maybe it's not necessary?
        enemyCapacity = Mathf.RoundToInt(Mathf.Lerp(6, 15, difficultyIndex));
        Debug.Log($"Difficulty Index: {difficultyIndex}, Num Enemies: {numEnemies}, Min Boxes: {minBoxes}, Max Boxes: {maxBoxes}, Prob Apples: {probApples}, Prob Watermelons: {probWatermelons}, Enemy Capacity: {enemyCapacity}");
        //Debug.Log($"Difficulty Index: {difficultyIndex}, Min Enemies: {minEnemies}, Max Enemies: {maxEnemies}, Min Boxes: {minBoxes}, Max Boxes: {maxBoxes}, Prob Apples: {probApples}, Prob Watermelons: {probWatermelons}, Enemy Capacity: {enemyCapacity}");
    }
}
