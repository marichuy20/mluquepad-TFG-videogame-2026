using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public enum PlayerState
{
    idle,
    hidden,
    walk,
    attack,
    dead
}
//TODO: Create caracter class and add dead(), health, animator...
public class Player : MonoBehaviour
{
    // Stores the current singleton instance
    private static Player instance;

    // Read-only public access
    public static Player Instance => instance;
    public PlayerState currentState;
    private float speed = 3f;
    private float maxHealth = 100f;
    private float health = 100f;
    private Enemy closerEnemy = null;
    private Rigidbody2D rb;
    private Vector2 movement;
    public Animator mainHeroAnimator;
    public GameObject gameOverMessage;
    //Player has five lives - five hearts
    public GameObject[] heartsFills = new GameObject[5];
    public bool isAttackedByFront = false;
    public bool isAttackedByBehind = false;

    void Awake()
    {
        // Does another instance already exist?
        if(instance && instance != this)
        {
            // Destroy myself
            Destroy(this.gameObject.transform.parent.gameObject);
            return;
        }

        // Otherwise store my reference and make me DontDestroyOnLoad
        instance = this;
        DontDestroyOnLoad(this.gameObject.transform.parent.gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ResetPlayer();
        currentState = PlayerState.idle;
        rb = GetComponent<Rigidbody2D>();
        mainHeroAnimator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocity = movement * speed;
        
        StateSwitching();
        FlipSprite();
        UpdateAnimation();
        HarmEnemy();
        UpdateHealthBar();
    }

    protected void StateSwitching()
    {
        switch(currentState)
        {
            case PlayerState.idle:
            Idle();
            break;

            case PlayerState.walk:
            Walk();
            break;

            case PlayerState.attack:
            Attack();
            break;

            //Final state: Dead event is played as Animation event
            case PlayerState.dead:
            Dead();
            break;
        }
    }

    private void Idle()
    {
        if(movement.x > 0 || movement.y > 0 || movement.x < 0 || movement.y < 0)
        {
            currentState = PlayerState.walk;
        }else if(Input.GetKeyDown(KeyCode.Z))
        {
            //Player can only attack when being in idle state
            currentState = PlayerState.attack;
            mainHeroAnimator.SetTrigger("isAttacking");
        }else if(health <= 0f)
        {
            currentState = PlayerState.dead;
        }
    }

    private void Walk()
    {
        if(movement.x == 0 && movement.y == 0)
        {
            currentState = PlayerState.idle;
        }else if(health <= 0f)
        {
            currentState = PlayerState.dead;
        }
    }

    private void Attack()
    {
        if(!Input.GetKeyDown(KeyCode.Z))
        {
            currentState = PlayerState.idle;
        }else if(health <= 0f)
        {
            currentState = PlayerState.dead;
        }
    }

    private void Dead()
    {
        if(health == maxHealth)
        {
            currentState = PlayerState.idle;
        }
    }

    private void FlipSprite()
    {
       if(movement.x < 0 && movement.y == 0)
        {
            this.gameObject.GetComponent<SpriteRenderer>().flipX = true;
            // Box collider is attacking front
            //Box Collider Offset has to be negative
            if(this.gameObject.GetComponent<BoxCollider2D>().offset.x > 0)
            {
                this.gameObject.GetComponent<BoxCollider2D>().offset = new Vector2(-this.gameObject.GetComponent<BoxCollider2D>().offset.x,this.gameObject.GetComponent<BoxCollider2D>().offset.y);
            }
            
        // Is moving left - rotate sprite x   
        }else if(movement.x > 0 && movement.y == 0)
        {
            this.gameObject.GetComponent<SpriteRenderer>().flipX = false;
            //Box Collider Ofset has to be positive
            if(this.gameObject.GetComponent<BoxCollider2D>().offset.x < 0)
            {
                this.gameObject.GetComponent<BoxCollider2D>().offset = new Vector2(-this.gameObject.GetComponent<BoxCollider2D>().offset.x,this.gameObject.GetComponent<BoxCollider2D>().offset.y);
            }
        } 
    }

    private void UpdateAnimation()
    {
        mainHeroAnimator.SetBool("isMoving", currentState==PlayerState.walk);
        mainHeroAnimator.SetBool("isDead", currentState==PlayerState.dead);
    }

    public void Move(InputAction.CallbackContext context)
    {
        movement = context.ReadValue<Vector2>();
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            closerEnemy = null;
        }
    }

    void OnTriggerStay2D(Collider2D collision)
    {
       if (collision.gameObject.CompareTag("Enemy"))
        {
            closerEnemy = collision.gameObject.GetComponent<Enemy>();
        } 
    }
    private void HarmEnemy()
    {
        if(closerEnemy != null && currentState == PlayerState.attack)
        {
            //TODO: Check if param is correct
            closerEnemy.DecreaseHealth(10f);
        }
    }

    //TODO: Improve this function?
    private void UpdateHealthBar()
    {
        if(health <= 100f && health >=80f)
        {
            //Fill last heart
            heartsFills[4].GetComponent<UnityEngine.UI.Image>().fillAmount = (health-80)/20;
            //Make sure the other hearts are fill
            heartsFills[3].GetComponent<UnityEngine.UI.Image>().fillAmount = 1;
            heartsFills[2].GetComponent<UnityEngine.UI.Image>().fillAmount = 1;
            heartsFills[1].GetComponent<UnityEngine.UI.Image>().fillAmount = 1;
            heartsFills[0].GetComponent<UnityEngine.UI.Image>().fillAmount = 1;
        }else if(health < 80f && health >= 60f)
        {
            //Make sure the last heart is empty
            heartsFills[4].GetComponent<UnityEngine.UI.Image>().fillAmount = 0;
            //Fill fourth hearlt
            heartsFills[3].GetComponent<UnityEngine.UI.Image>().fillAmount = (health-60)/20;
            heartsFills[2].GetComponent<UnityEngine.UI.Image>().fillAmount = 1;
            heartsFills[1].GetComponent<UnityEngine.UI.Image>().fillAmount = 1;
            heartsFills[0].GetComponent<UnityEngine.UI.Image>().fillAmount = 1;
        }else if(health < 60f && health >= 40f)
        {
            //Make sure the last hearts are empty
            heartsFills[4].GetComponent<UnityEngine.UI.Image>().fillAmount = 0;
            heartsFills[3].GetComponent<UnityEngine.UI.Image>().fillAmount = 0;
            //Fill third hearlt
            heartsFills[2].GetComponent<UnityEngine.UI.Image>().fillAmount = (health-40)/20;
            heartsFills[1].GetComponent<UnityEngine.UI.Image>().fillAmount = 1;
            heartsFills[0].GetComponent<UnityEngine.UI.Image>().fillAmount = 1;
        }
        else if(health < 40f && health >= 20f)
        {
            //Make sure the last hearts are empty
            heartsFills[4].GetComponent<UnityEngine.UI.Image>().fillAmount = 0;
            heartsFills[3].GetComponent<UnityEngine.UI.Image>().fillAmount = 0;
            heartsFills[2].GetComponent<UnityEngine.UI.Image>().fillAmount = 0;
            //Fill second heart
            heartsFills[1].GetComponent<UnityEngine.UI.Image>().fillAmount = (health-20)/20;
            heartsFills[0].GetComponent<UnityEngine.UI.Image>().fillAmount = 1;
        }
        else if(health < 20f && health >= 0f)
        {
            //Make sure the last hearts are empty
            heartsFills[4].GetComponent<UnityEngine.UI.Image>().fillAmount = 0;
            heartsFills[3].GetComponent<UnityEngine.UI.Image>().fillAmount = 0;
            heartsFills[2].GetComponent<UnityEngine.UI.Image>().fillAmount = 0;
            heartsFills[1].GetComponent<UnityEngine.UI.Image>().fillAmount = 0;
            //Fill first heart
            heartsFills[0].GetComponent<UnityEngine.UI.Image>().fillAmount = (health-0)/20;
        }
    }

    //Function call in an Animation event
    public void ShowGameOverMessage()
    {
        if(currentState == PlayerState.dead && !gameOverMessage.gameObject.activeSelf)
        {
            gameOverMessage.SetActive(true);
        }
    }

    public void IncreaseHealth(float powerUp)
    {
        health += powerUp;
        if(health > maxHealth)
        {
            health = maxHealth;
        }
    }

    public void DecreaseHealth(float impact)
    {
        if(health >= 0f)
        {
            health -= impact;
        }else if (health <= 0)
        {
            currentState = PlayerState.dead;
        }
    }

    public float GetHealth()
    {
        return health;
    } 

    public void ResetPlayer()
    {
        this.gameObject.transform.parent.gameObject.SetActive(true);
        health = maxHealth;
        gameOverMessage.SetActive(false);
        isAttackedByBehind = false;
        isAttackedByFront = false;
    }

    public void TurnOff()
    {
        this.gameObject.transform.parent.gameObject.SetActive(false);
    }
}
