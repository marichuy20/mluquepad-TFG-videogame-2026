using UnityEngine;

public class FullBox : Box
{
    private Fruit fruit;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fruit = this.gameObject.transform.GetChild(0).gameObject.GetComponent<Fruit>();
        fruit.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        UpdateDamage(); 

        if(damage <= 0)
        {
            fruit.gameObject.SetActive(true);
            transform.DetachChildren();
            Destroy(this.gameObject);
        }
    }
}
