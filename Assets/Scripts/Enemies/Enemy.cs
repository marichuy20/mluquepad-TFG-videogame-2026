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
    protected Player player;
    protected Animator enemyAnimator;
    public EnemyState currentState;
    public UnityEngine.UI.Image fillBar;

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
            UpdateHidden();
            break;

            case EnemyState.idle:
            UpdateIdle();
            break;

            case EnemyState.walk:
            UpdateWalk();
            break;

            case EnemyState.attack:
            UpdateAttack();
            break;

            //Final state: Dead event is played as Animation event
            case EnemyState.dead:
            UpdateDead();
            return;
        }
    }

    //Functions will change based on enemies logic
    public virtual void UpdateHidden()
    {

    }

    public virtual void UpdateIdle()
    {

    }

    public virtual void UpdateWalk()
    {
    }

    public virtual void UpdateAttack()
    {
    }

    public virtual void UpdateDead()
    {
    }

    // Function called in Animation using Animation event
    protected void Dead()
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

    public void DecreaseHealth(float impact)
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
