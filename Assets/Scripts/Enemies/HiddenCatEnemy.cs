using UnityEngine;

public class HiddenCatEnemy : ShortDistanceEnemy
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Initialize the enemy: Cat starts hiidden, so the animator is disabled and the cat is not visible
        base.InitShortDistanceEnemy();
        //Initial state
        currentState = EnemyState.hidden;
        this.gameObject.SetActive(true);
        attackImpact = 1.5f;
    }

    // Update is called once per frame
    void Update()
    {
        if(currentState != EnemyState.hidden && agent.enabled == true)
        {
            EnemyPositioning();
        }

        ShowCat();
        StateSwitching();
        UpdateAnimation();
        UpdateHealthBar();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            //Cat changes state when player gets closer
            currentState = EnemyState.idle;
        }
    }

    // //TODO: Cat can only receive impact when is shown
    // void OnCollisionEnter2D(Collision2D collision)
    // {
    //     if (collision.gameObject.CompareTag("Player"))
    //     {
    //         //Cat changes state when player gets closer
    //         currentState = EnemyState.idle;
    //     }
    // }

    private void ShowCat()
    {
        if(currentState == EnemyState.idle)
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
        enemyAnimator.SetBool("isHidden", currentState == EnemyState.hidden);
        fillBar.transform.parent.gameObject.SetActive(true);
        agent.enabled = true;
        this.gameObject.GetComponent<CircleCollider2D>().enabled = false;
        this.gameObject.GetComponent<BoxCollider2D>().enabled = true;
        this.gameObject.GetComponent<PolygonCollider2D>().enabled = false;
    }

    public override void Hidden()
    {
        // Disable the NavMeshAgent and health bar when the cat is hidden
        agent.enabled = false;
        fillBar.transform.parent.gameObject.SetActive(false);
        // Circle Collider is used to detect the player when the cat is hidden, 
        // while Box Collider is used when the cat is revealed
        this.gameObject.GetComponent<CircleCollider2D>().enabled = true;
        this.gameObject.GetComponent<BoxCollider2D>().enabled = false;
        this.gameObject.GetComponent<PolygonCollider2D>().enabled = true;
        // Disable animator to only show static box
        enemyAnimator.SetBool("isHidden", currentState==EnemyState.hidden);
        this.gameObject.GetComponent<Animator>().enabled = false;
    }
}
