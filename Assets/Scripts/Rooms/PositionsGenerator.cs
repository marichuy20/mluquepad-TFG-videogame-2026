using System.Collections.Generic;
using UnityEngine;

public class PositionsGenerator
{
    private float xSpread = 0f;
    private float ySpread = 0f;
    private List<Vector3> positionsInventory;

    public PositionsGenerator()
    {
        xSpread = 7.5f;
        ySpread = 3.7f;
        positionsInventory = new List<Vector3>();
    }

    public Vector3 ObjectPosition()
    {
        Vector3 itemPosition = new Vector3(Random.Range(xSpread,-xSpread),Random.Range(ySpread,-ySpread),0);
        while(positionsInventory.Contains(itemPosition))
        {
            itemPosition = new Vector3(Random.Range(xSpread,-xSpread),Random.Range(ySpread,-ySpread),0);
        }

        positionsInventory.Add(itemPosition);
        return itemPosition;
    }
}
