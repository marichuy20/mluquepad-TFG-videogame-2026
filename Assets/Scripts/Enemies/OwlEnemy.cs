using UnityEngine;

public class OwlEnemy : Enemy
{
    private Arrow arrow;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        base.Init();
        //Initial state
        currentState = EnemyState.attack;
        arrow = GetComponentInChildren<Arrow>();
    }

    // Update is called once per frame
    void Update()
    {
        StateSwitching();
        UpdateAnimation();
        UpdateHealthBar();
    }

    protected void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Owl only throw arrows if player is not close - inside Circle collider
            currentState = EnemyState.idle;
        }
    }

    protected void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Resume attack when player is more far away
            currentState = EnemyState.attack;
        }
    }

    protected void UpdateAnimation()
    {
        enemyAnimator.SetBool("isDead", currentState == EnemyState.dead);
        enemyAnimator.SetBool("isAttacking", currentState == EnemyState.attack);
    }
    public override void UpdateIdle()
    {
        //Arrow attack is deactivated
        arrow.gameObject.SetActive(false);
        if(health <= 0)
        {
            currentState = EnemyState.dead;
        }
    }

    public override void UpdateAttack()
    {
        //Arrow attack is resumed
        arrow.gameObject.SetActive(true);
        if(health <= 0)
        {
            currentState = EnemyState.dead;
        }
    }
}
