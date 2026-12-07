using UnityEngine;

public class HiddenCatEnemy : ShortDistanceEnemy
{
    private bool isHidden = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Initialize the enemy: Cat starts hiidden, so the animator is disabled and the cat is not visible
        base.init();
        this.gameObject.SetActive(true);
        // Disable the NavMeshAgent and health bar when the cat is hidden
        agent.enabled = false;
        fillBar.transform.parent.gameObject.SetActive(false);
        // Circle Collider is used to detect the player when the cat is hidden, 
        // while Box Collider is used when the cat is revealed
        this.gameObject.GetComponent<CircleCollider2D>().enabled = true;
        this.gameObject.GetComponent<BoxCollider2D>().enabled = false;
        // Disable animator to only show static box
        enemyAnimator.SetBool("isHidden", isHidden);
        this.gameObject.GetComponent<Animator>().enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        ShowCat();
        SetStates();
        HarmPlayer();
        UpdateHealthBar();
        StartCoroutine(Dead());

        if(isHidden == false && agent.enabled == true)
        {
            SetDestination(player.transform.position + new Vector3(-0.5f, 0, 0));
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isHidden = false;
        }
    }

    private void ShowCat()
    {
        if(isHidden == false)
        {
            // Enable the Animator component of the cat GameObject 
            //And play the cat peeking animation
            this.gameObject.GetComponent<Animator>().enabled = true;
            // Set up cat out of the box after 1.5 seconds to 
            // allow the peeking animation to play before the cat is fully revealed
            Invoke(nameof(SetUpCat),1.5f);
        }
    }

    private void SetUpCat()
    {
        enemyAnimator.SetBool("isHidden", isHidden);
        fillBar.transform.parent.gameObject.SetActive(true);
        agent.enabled = true;
        this.gameObject.GetComponent<CircleCollider2D>().enabled = false;
        this.gameObject.GetComponent<BoxCollider2D>().enabled = true;
    }
}
