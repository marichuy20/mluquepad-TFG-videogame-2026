using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    //TODO: Turn private
    private GameObject[] wolfEnemies;
    private GameObject[] owlEnemies;
    private GameObject[] catEnemies;
    private GameObject[] boxes;
    private GameObject key;
    public GameObject InstructionsCanvas;
    private RoomDificulty roomDifficulty;
    private RoomContentGenerator roomContentGenerator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        key = GameObject.FindGameObjectWithTag("Key");
        key.SetActive(false);
        InstructionsCanvas.SetActive(false);

        // Get current room difficulty settings after calculating difficulty index for specific room
        roomDifficulty = this.gameObject.GetComponent<RoomDificulty>();
        roomDifficulty.DifficultyIndex();
        roomDifficulty.SetDifficulty();

        // Generate room content based on the difficulty settings
        roomContentGenerator = this.gameObject.GetComponent<RoomContentGenerator>();
        roomContentGenerator.PositionBunnyPlayer(GameObject.FindGameObjectWithTag("Player"));
        roomContentGenerator.GenerateRoomContent(roomDifficulty);
        
        //Only shown for first room
        StartCoroutine(ShowInitialInstructions());
        GetCurrentEnemies();
    }

    // Update is called once per frame
    void Update()
    {
        EnemiesControl();
        GetCurrentEnemies();
    }

    private void GetCurrentEnemies()
    {
        wolfEnemies = GameObject.FindGameObjectsWithTag("Wolf");
        catEnemies = GameObject.FindGameObjectsWithTag("Cat");
        owlEnemies = GameObject.FindGameObjectsWithTag("Owl");
        boxes = GameObject.FindGameObjectsWithTag("Box");
    }

    private void EnemiesControl()
    {
        // Next room unlocks when all enemies are defeated
        if(wolfEnemies.Length == 0 && owlEnemies.Length == 0 && catEnemies.Length == 0 && boxes.Length == 0)
        {
            //Show key sprite that would unlock the next room
            key.SetActive(true);
            //Show Congratulation final message only in first room
            if(SceneManager.GetActiveScene().buildIndex == 1)
            {
                InstructionsCanvas.SetActive(true);
                InstructionsCanvas.GetComponentInChildren<Text>().text = "Congratulations, you cleared your first room!! Pick the key, go to the next room and explore again";
            }
        }
    }

    //Only shown for first room
    private IEnumerator ShowInitialInstructions()
    {
        if(SceneManager.GetActiveScene().buildIndex == 1)
        {
            InstructionsCanvas.SetActive(true);
            InstructionsCanvas.GetComponentInChildren<Text>().text = "Hurry!! Defeat all the enemies to move to the next room. Press Z when an enemy is close";
            yield return new WaitForSeconds(5);
            InstructionsCanvas.GetComponentInChildren<Text>().text = "Make sure to open all the boxes for surprises!";
            yield return new WaitForSeconds(5);
            InstructionsCanvas.SetActive(false);
        }
    }

}
