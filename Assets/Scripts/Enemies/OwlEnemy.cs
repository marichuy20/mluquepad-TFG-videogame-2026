using UnityEngine;

//TODO: Improve colliders - zones of attack for the player
public class OwlEnemy : Enemy
{
    private Arrow arrow;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        base.Init();
        //Initial state
        currentState = EnemyState.attack;
        attackImpact = 0.5f;
        arrow = GetComponentInChildren<Arrow>();
    }

    // Update is called once per frame
    void Update()
    {
        StateSwitching();
        UpdateAnimation();
        UpdateHealthBar();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Owl only throw arrows if player is not close - inside Circle collider
            currentState = EnemyState.idle;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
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
    public override void Idle()
    {
        //Arrow attack is deactivated
        arrow.gameObject.SetActive(false);
        if(health <= 0)
        {
            currentState = EnemyState.dead;
        }
    }

    public override void Attack()
    {
        //Arrow attack is resumed
        arrow.gameObject.SetActive(true);
        if(health <= 0)
        {
            currentState = EnemyState.dead;
        }
    }

    public override void Dead()
    {
        arrow.gameObject.SetActive(false);
    }
}
