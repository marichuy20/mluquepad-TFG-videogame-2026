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
        // Minimun of boxes is 1 to ensure each room has at least one box.
        minBoxes = 2;
        maxBoxes = 3;

        //Prob of apples stay high to ensure health boosters in every room
        //Watermelons are more rare items, the prob increases with the room
        probApples = Mathf.Lerp(1.0f, 1.0f, difficultyIndex);
        probWatermelons = Mathf.Lerp(0.0f, 1.0f, difficultyIndex);

        //Enemy capacity for each room - it increases two quantities for each room
        //For first room, capacity is 6 and for the rest the number is doubled
        enemyCapacity = Mathf.RoundToInt(Mathf.Lerp(6, 6+((totalRooms-1)*2), difficultyIndex));
        Debug.Log($"Difficulty Index: {difficultyIndex}, Num Enemies: {numEnemies}, Min Boxes: {minBoxes}, Max Boxes: {maxBoxes}, Prob Apples: {probApples}, Prob Watermelons: {probWatermelons}, Enemy Capacity: {enemyCapacity}");
    }
}
