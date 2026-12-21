using UnityEngine;

public class FinalParchment : MonoBehaviour
{
    public GameObject predatorsMessage;
    public GameObject gameCreditsCanvas;
    private bool showPredatorMessage;
    private bool removePredatorMessage;
    private bool showGameCredits;

    //TODO: Improve/refactor class
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        showPredatorMessage = false;
        removePredatorMessage = false; 
        showGameCredits = false;
        predatorsMessage.GetComponentInChildren<CanvasGroup>().alpha = 0;
        // Position the player at the burrow entrace
        GameObject.FindGameObjectWithTag("Player").transform.position = new Vector3(-9f, -0.17f, 0);
    }

    // Update is called once per frame
    void Update()
    {
        if(showPredatorMessage && !showGameCredits)
        {
            predatorsMessage.GetComponentInChildren<CanvasGroup>().alpha += Time.deltaTime;
            if (predatorsMessage.GetComponentInChildren<CanvasGroup>().alpha == 1)
            {
                showPredatorMessage = false;
            } 
        }

        if(Input.GetKeyDown("space") && predatorsMessage.GetComponentInChildren<CanvasGroup>().alpha  == 1) {
            removePredatorMessage = true;
        }

        if(removePredatorMessage && !showGameCredits)
        {
            predatorsMessage.GetComponentInChildren<CanvasGroup>().alpha -= Time.deltaTime;
            if (predatorsMessage.GetComponentInChildren<CanvasGroup>().alpha == 0)
            {
                removePredatorMessage = false;
                gameCreditsCanvas.SetActive(true);
                showGameCredits = true;
            } 
        }

        if(showGameCredits)
        {
            gameCreditsCanvas.GetComponentInChildren<CanvasGroup>().alpha += Time.deltaTime;
            if (gameCreditsCanvas.GetComponentInChildren<CanvasGroup>().alpha == 1)
            {
                showGameCredits = false;
            } 
        }

        if(Input.GetKeyDown("space") && gameCreditsCanvas.GetComponentInChildren<CanvasGroup>().alpha  == 1) {
            Buttons button = new Buttons();
            button.GoToMainMenu();
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            predatorsMessage.SetActive(true);
            showPredatorMessage = true;
        }
    }
}
