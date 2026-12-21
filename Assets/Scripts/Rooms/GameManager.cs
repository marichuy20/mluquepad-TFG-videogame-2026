using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    private GameObject[] wolfEnemies;
    private GameObject[] owlEnemies;
    private GameObject[] catEnemies;
    private GameObject[] enemies;
    private GameObject[] boxes;
    private GameObject key;
    private RoomDificulty roomDifficulty;
    private RoomContentGenerator roomContentGenerator;
    public GameObject InstructionsCanvas;
    public GameObject predatorMessage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        key = GameObject.FindGameObjectWithTag("Key");
        key.SetActive(false);
        InstructionsCanvas.SetActive(false);

        // First, create room difficulty
        roomDifficulty = new RoomDificulty();

        // Then, based on the room difficulty, generate room content
        roomContentGenerator = this.gameObject.GetComponent<RoomContentGenerator>();
        roomContentGenerator.InitContentGeneration(GameObject.FindGameObjectWithTag("Player"), roomDifficulty);
        
        //Only shown for first room
        StartCoroutine(ShowInitialInstructions());
        GetCurrentEnemies();
    }

    // Update is called once per frame
    void Update()
    {
        GetCurrentEnemies();
        EnemiesControl();
    }

    private void GetCurrentEnemies()
    {
        //TODO: Generalise?
        wolfEnemies = GameObject.FindGameObjectsWithTag("Wolf");
        catEnemies = GameObject.FindGameObjectsWithTag("Cat");
        owlEnemies = GameObject.FindGameObjectsWithTag("Owl");
        boxes = GameObject.FindGameObjectsWithTag("Box");
    }

    private void EnemiesControl()
    {
        //TODO: Generalise?
        // Next room unlocks when all enemies are defeated
        if(wolfEnemies.Length == 0 && owlEnemies.Length == 0 && catEnemies.Length == 0 && boxes.Length == 0)
        {
            if(SceneManager.GetActiveScene().buildIndex < SceneManager.sceneCountInBuildSettings-1)
            {
                //Show key sprite that would unlock the next room
                key.SetActive(true);
            }

            //Show congratulation message
            CongratulationsMessage();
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

    // Only shown in first room and last room
    private void CongratulationsMessage()
    {
        //Show Congratulation final message only in first room
        if(SceneManager.GetActiveScene().buildIndex == 1)
        {
            InstructionsCanvas.SetActive(true);
            InstructionsCanvas.GetComponentInChildren<Text>().text = "Congratulations, you cleared your first room!! Pick the key, go to the next room and explore again";
        }
        //Show final congratulation message in last room
        else if(SceneManager.GetActiveScene().buildIndex == SceneManager.sceneCountInBuildSettings-2)
        {
            InstructionsCanvas.SetActive(true);
            InstructionsCanvas.GetComponentInChildren<Text>().text = "Congratulations, you beat the last room!! Move to the next one to finish the adventure";
        }
    }
}
