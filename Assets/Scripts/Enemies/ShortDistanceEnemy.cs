using UnityEngine;
using UnityEngine.AI;

public class ShortDistanceEnemy : Enemy
{
    
    public NavMeshAgent agent;
    protected float x = 0;
    protected float y = 0;
    protected bool isCloseToPlayer = false;
    protected float attackImpact = 0f;
    public Vector3 target = new Vector3(0f,0f,0f);
    
    public void InitShortDistanceEnemy()
    {
        base.Init();
        //Reload agent to place in current Mesh
        agent.enabled = false;
        agent.enabled = true;
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        x = agent.transform.position.x;
        y = agent.transform.position.y;
    }

    protected void EnemyPositioning()
    {
        if(agent.enabled == true)
        {
            if (!player.isAttackedByFront && target == new Vector3(0f,0f,0f))
            {
                target = new Vector3(1.0f, 0, 0);
                player.isAttackedByFront = true;
            }else if(!player.isAttackedByBehind && target == new Vector3(0f,0f,0f))
            {
                target = new Vector3(-1.0f, 0, 0);
                player.isAttackedByBehind = true;
            }

            if(target != new Vector3(0f,0f,0f))
            {
                UpdateDestination(player.transform.position+target);
            }
        }
    }

    protected void UpdateAnimation()
    {
        enemyAnimator.SetBool("isMoving", currentState == EnemyState.walk);
        enemyAnimator.SetBool("isDead", currentState == EnemyState.dead);
        enemyAnimator.SetBool("isAttacking", currentState == EnemyState.attack);
        FlipSprite();
    }

    //Flip animation sprite based on character walking direction
    //TODO: Improve character facing player when attacking
    protected void FlipSprite()
    {
        //Is moving left
        if(x > agent.transform.position.x)
        {
            this.gameObject.GetComponent<SpriteRenderer>().flipX = false;
        //Is moving right
        }else if (x < agent.transform.position.x)
        {
            this.gameObject.GetComponent<SpriteRenderer>().flipX = true;
        }

        x = agent.transform.position.x;
        y = agent.transform.position.y;
    }

    //Detects collision with Bunny body
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isCloseToPlayer = true;
        }
    }

    //Detects exit from collision
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isCloseToPlayer = false;
        }
    }

    // Function implemented in Animation event when sword is swung
    protected void HarmPlayer()
    {
        if(isCloseToPlayer && currentState == EnemyState.attack)
        {
            //TODO: Check if param could be better
            player.DecreaseHealth(attackImpact);
        }
    }

    protected void UpdateDestination(Vector3 newTarget)
    {
        agent.SetDestination(newTarget);
    }

    public override void UpdateIdle()
    {
       if(target != new Vector3(0f,0f,0f))
       {
            currentState = EnemyState.walk;
        }else if(health <= 0)
        {
            UpdatePlayerAvailableAttackZones();
            currentState = EnemyState.dead;
        }
    }

    public override void UpdateWalk()
    {
        if(this.gameObject.transform.parent.position == agent.destination)
        {
            //Enemy start attacking when arrives to destination
            currentState = EnemyState.attack;
        }else if(health <= 0)
        {
            UpdatePlayerAvailableAttackZones();
            currentState = EnemyState.dead;
        }
    }

    public override void UpdateAttack()
    {
        if(this.gameObject.transform.parent.position != agent.destination)
        {
            currentState = EnemyState.walk;
        }else if(health <= 0)
        {
            UpdatePlayerAvailableAttackZones();
            currentState = EnemyState.dead;
        }
    }

    public override void UpdateDead()
    {
        agent.enabled = false;
    }

    //Update player zone when enemy is defeated
    private void UpdatePlayerAvailableAttackZones()
    {
        if(target == new Vector3(1.0f, 0f, 0f))
        {
            player.isAttackedByFront = false;
        }else if(target == new Vector3(-1.0f, 0f, 0f))
        {
            player.isAttackedByBehind = false;
        }
    }
}
