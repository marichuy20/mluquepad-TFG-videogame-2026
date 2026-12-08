using UnityEngine;

public class FinalParchment : MonoBehaviour
{
    public GameObject predatorsMessage;
    public GameObject instructionsCanvas;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Player collides");
            instructionsCanvas.SetActive(false);
            predatorsMessage.SetActive(true);
        }
    }
}
