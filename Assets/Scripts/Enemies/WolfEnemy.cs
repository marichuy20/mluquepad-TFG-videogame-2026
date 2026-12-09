using UnityEngine;

public class WolfEnemy : ShortDistanceEnemy
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        base.InitShortDistanceEnemy();
        //Starting state
        currentState = EnemyState.idle;
        attackImpact = 1f;
    }

    // Update is called once per frame
    void Update()
    {
        //TODO: Wolf attack front of player
        UpdateDestination(player.transform.position + new Vector3(1.0f, 0, 0));

        StateSwitching();
        UpdateAnimation();
        UpdateHealthBar();
    }
}