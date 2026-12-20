using UnityEngine;

public class Arrow : MonoBehaviour
{
    private Vector3 target;
    private bool hitsPlayer;
    public GameObject player;

    void OnEnable()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        //Arrow is placed closed to parent
        this.transform.position = new Vector3(this.transform.parent.position.x,this.transform.parent.position.y,this.transform.parent.position.z);
        //Get Player current position
        target = player.transform.position;
        //Arrow is pointing the direction of the player position
        this.transform.right = player.transform.position - this.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        ShootArrow();
        HarmPlayer();
        ResetArrow();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            hitsPlayer = true;
        }
    }

    private void HarmPlayer()
    {
        if(hitsPlayer)
        {
            //Decreases player health the amount for Enemy attack impact
            player.GetComponent<Player>().DecreaseHealth(GetComponentInParent<OwlEnemy>().attackImpact);
        }
    }

    private void ShootArrow()
    {
        //Arrow is directed to the player position
        this.transform.position = Vector2.MoveTowards(this.transform.position, target, 4.5f * Time.deltaTime);
    }

    private void ResetArrow()
    {
        if (this.transform.position == target || hitsPlayer)
        {
            this.transform.position = new Vector3(this.transform.parent.position.x,this.transform.parent.position.y,this.transform.parent.position.z);
            //Get Player current position
            target = player.transform.position;
            //Arrow is pointing the direction of the player position
            this.transform.right = player.transform.position - this.transform.position;
            hitsPlayer = false;
        }
    }
}
