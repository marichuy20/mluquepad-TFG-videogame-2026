using UnityEngine;

public enum EnemyState
{
    idle,
    hidden,
    walk,
    attack,
    dead
}

public class Enemy : MonoBehaviour
{
    protected float health = 100f;
    public Player player;
    protected Animator enemyAnimator;
    public EnemyState currentState;
    public UnityEngine.UI.Image fillBar;
    public float attackImpact = 0f;

    public void Init()
    {
        enemyAnimator = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
    }

    //All enemies have states in common
    protected void StateSwitching()
    {
        switch(currentState)
        {
            case EnemyState.hidden:
            Hidden();
            break;

            case EnemyState.idle:
            Idle();
            break;

            case EnemyState.walk:
            Walk();
            break;

            case EnemyState.attack:
            Attack();
            break;

            //Final state: Dead event is played as Animation event
            case EnemyState.dead:
            Dead();
            return;
        }
    }

    //Functions will change based on enemies logic
    public virtual void Hidden()
    {

    }

    public virtual void Idle()
    {

    }

    public virtual void Walk()
    {
    }

    public virtual void Attack()
    {
    }

    public virtual void Dead()
    {
    }

    //Flip enemy attacking sprite based on players position
    protected void FlipAttackingSprite()
    {
        if(currentState == EnemyState.attack)
        {
            //Player is positioned on the left side of the enemy
            if(this.transform.position.x - player.transform.position.x > 0)
            {
                //Looks to the left
                this.gameObject.GetComponent<SpriteRenderer>().flipX = false;
            }
            //Player is positioned on the right side of the enemy
            else if(this.transform.position.x - player.transform.position.x < 0)
            {
                //Looks to the right
                this.gameObject.GetComponent<SpriteRenderer>().flipX = true;
            }
        }
    }

    // Function called in Animation using Animation event
    protected void DestroyObject()
    {
        if(health <= 0f)
        {
            Destroy(this.transform.parent.gameObject);
        }
    }

    protected void UpdateHealthBar()
    {
        if(health >= 0)
        {
            fillBar.fillAmount = health/100f;
        }
    }

    public virtual void DecreaseHealth(float impact)
    {
        if(health >=0)
        {
           health -= impact; 
        }
    }

    public float GetHealth()
    {
        return health;
    }
}
