using UnityEngine;

public class Fruit : MonoBehaviour
{
    private float healthBoost;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //TODO: Different fruits with different power ups or they have the same
        if(this.gameObject.tag == "Apple")
        {
            healthBoost = 10f;
        }else if(this.gameObject.tag == "Watermelon")
        {
            healthBoost = 20f;
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<Player>().IncreaseHealth(healthBoost);
            Destroy(this.gameObject);
        }
    }
}
