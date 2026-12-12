using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PositionsGenerator
{
    private float xSpread = 0f;
    private float ySpread = 0f;
    private List<Vector3> positionsInventory;
    private List<float> spawnZonesX;
    private List<float> spawnZonesY;
    public Tilemap floor;

    public PositionsGenerator(Tilemap floor)
    {
        this.floor = floor;
        floor.CompressBounds();
        // Get floor x size and y size, with 0.2 gap
        xSpread = Mathf.Floor((-floor.CellToWorld(floor.cellBounds.min).x))-0.2f;
        ySpread = Mathf.Floor((-floor.CellToWorld(floor.cellBounds.min).y))-0.2f;
        //Debug.Log("TILEMAP FLOOR BOUND: "+(xSpread)+", "+(ySpread));
        // TODO: Check if positions are being added correctly
        positionsInventory = new List<Vector3>();
        spawnZonesX = new List<float>();
        spawnZonesY = new List<float>();
        // Generate spawn areas for boxes and hidden enemies
        GenerateBoxSpwanAreas();
    }

    //For long Distance Enemy, they will be placed close to walls and corners
    //to give more space for long distance attacks
    public Vector3 SpawnPositionLongDistanceEnemy()
    {
        //Get corners and walls Y  values: First and last value added to spawn inventory
        //Debug.Log("Corners: "+spawnZonesY.ToArray()[0]+ ", "+spawnZonesY.ToArray()[spawnZonesY.ToArray().Length-1]);
        float[] cornerY = {spawnZonesY.ToArray()[0],spawnZonesY.ToArray()[spawnZonesY.ToArray().Length-1]};
        //Pos1: Close to wall up and down
        Vector3 pos1 = new Vector3(spawnZonesX.ToArray()[Random.Range(0,spawnZonesX.ToArray().Length)],cornerY[Random.Range(0,cornerY.Length)],0);
        //Pos2: Close to right corners or exit
        Vector3 pos2 = new Vector3(spawnZonesX.ToArray()[0],spawnZonesY.ToArray()[Random.Range(0,spawnZonesY.ToArray().Length)],0);
        Vector3[] possiblePositions = new Vector3[]{pos1,pos2};
        //Choose randomly between two possitions
        Vector3 itemPosition = possiblePositions[Random.Range(0,possiblePositions.Length)];

        //Generate new position if already taken = saved in positions inventory
        while(positionsInventory.Contains(itemPosition))
        {
            pos1 = new Vector3(spawnZonesX.ToArray()[Random.Range(0,spawnZonesX.ToArray().Length)],cornerY[Random.Range(0,cornerY.Length)],0);
            pos2 =  new Vector3(spawnZonesX.ToArray()[0],spawnZonesY.ToArray()[Random.Range(0,spawnZonesY.ToArray().Length)],0);
            possiblePositions = new Vector3[]{pos1,pos2};
            //Choose randomly between two possitions
            itemPosition = possiblePositions[Random.Range(0,possiblePositions.Length)];
        }

        positionsInventory.Add(itemPosition);
        return itemPosition;
    }

    public Vector3 SpawnPosition()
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
        float aux = xSpread;
        //Debug.Log("SPAWN X GENERATION");
        // Horizontal gap bewteen spawn zones is 1.5f
        // These are generated until max horizontal space - 2.5 
        // to not generate spawn zone close to burrow entrace
        while(aux >= -xSpread+2.5)
        {
            //Debug.Log("X: "+aux);
            spawnZonesX.Add(aux);
            aux = aux - 2.5f;
        } 

        // Vertical gap bewteen spawn zones is 1.5f
        // These are generated until max vertical space
        aux = ySpread;
        //Debug.Log("SPAWN Y GENERATION");
        while(aux >= -ySpread)
        {
            //Debug.Log("Y: "+aux);
            spawnZonesY.Add(aux);
            aux = aux - 2.5f;
        }

        //Make sure the last Y coordenate is added
        spawnZonesY.Add(-ySpread);
    }
}
