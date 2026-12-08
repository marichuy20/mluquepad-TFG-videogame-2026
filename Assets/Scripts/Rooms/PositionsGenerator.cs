using System.Collections.Generic;
using UnityEngine;

public class PositionsGenerator
{
    private float xSpread = 0f;
    private float ySpread = 0f;
    private List<Vector3> positionsInventory;
    private List<float> spawnZonesX;
    private List<float> spawnZonesY;

    public PositionsGenerator()
    {
        xSpread = 7.5f;
        ySpread = 3.7f;
        // TODO: Check if positions are being added correctly
        positionsInventory = new List<Vector3>();
        spawnZonesX = new List<float>();
        spawnZonesY = new List<float>();
        // Generate spawn areas for boxes and hidden enemies
        GenerateBoxSpwanAreas();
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

    //For long Distance Enemy, they will be placed close to walls and corners
    //to give more space for long distance attacks
    public Vector3 SpawnPositionLongDistanceEnemy()
    {
        float[] cornerY = {ySpread,-ySpread};
        //Pos1: Close to wall up and down
        Vector3 pos1 = new Vector3(Random.Range(xSpread,-xSpread),cornerY[Random.Range(0,cornerY.Length)],0);
        //Pos2: Close to right corners or exit
        Vector3 pos2 = new Vector3(xSpread,Random.Range(ySpread,-ySpread),0);
        Vector3[] possiblePositions = new Vector3[]{pos1,pos2};
        //Choose randomly between two possitions
        Vector3 itemPosition = possiblePositions[Random.Range(0,possiblePositions.Length)];

        //Generate new position if already taken = saved in positions inventory
        while(positionsInventory.Contains(itemPosition))
        {
            pos1 = new Vector3(Random.Range(xSpread,-xSpread),cornerY[Random.Range(0,cornerY.Length)],0);
            pos2 = new Vector3(xSpread,Random.Range(ySpread,-ySpread),0);
            possiblePositions = new Vector3[]{pos1,pos2};
            //Choose randomly between two possitions
            itemPosition = possiblePositions[Random.Range(0,possiblePositions.Length)];
        }

        positionsInventory.Add(itemPosition);
        return itemPosition;
    }

    public Vector3 SpawnPositionBox()
    {
        // Generate position with available spawn zones
        Vector3 itemPosition = new Vector3(spawnZonesX.ToArray()[Random.Range(0,spawnZonesX.ToArray().Length)],spawnZonesY.ToArray()[Random.Range(0,spawnZonesY.ToArray().Length)],0);
        
        while(positionsInventory.Contains(itemPosition))
        {
            itemPosition = new Vector3(spawnZonesX.ToArray()[Random.Range(0,spawnZonesX.ToArray().Length)],spawnZonesY[Random.Range(0,spawnZonesY.Count)],0);
        }

        positionsInventory.Add(itemPosition);
        return itemPosition;
    }

    private void GenerateBoxSpwanAreas()
    {
        float aux = xSpread - 0.5f;
        // Horizontal gap bewteen spawn zones is 2.0f
        // These are generated until max horizontal space - 2.5 
        // to not generate spawn zone close burrow entrace
        while(aux >= -xSpread+2.5)
        {
            spawnZonesX.Add(aux);
            aux = aux - 2.0f;
        } 

        // Verticañ gap bewteen spawn zones is 2.5f
        // These are generated until max vertical space
        aux = ySpread;
        while(aux >= -ySpread)
        {
            spawnZonesY.Add(aux);
            aux = aux - 2.5f;
        }
    }
}
