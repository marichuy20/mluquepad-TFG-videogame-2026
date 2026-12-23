using UnityEngine;

public class Box : MonoBehaviour
{
    protected float damage = 5f;
    protected bool playerIsClose;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        UpdateDamage();

        if(damage <= 0)
        {
            Destroy(this.gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerIsClose = true;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerIsClose = false;
        }
    }

    protected void UpdateDamage()
    {
        if(playerIsClose && GameObject.FindGameObjectWithTag("Player").GetComponent<Player>().currentState == PlayerState.attack)
        {
            if(damage >= 0f)
            {
                damage--;
            }
        }
    }
}
