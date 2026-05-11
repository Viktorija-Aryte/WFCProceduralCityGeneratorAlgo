using UnityEngine;

public class SimplePrefabCreator : MonoBehaviour
{
    [ContextMenu("Create Simple Road Prefabs")]
    public void CreateRoadPrefabs()
    {
        CreateRoadStraight();
        CreateRoadCorner();
        CreateRoadIntersection();
        CreateGrass();
        CreateHouse();
    }

    private void CreateRoadStraight()
    {
        GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
        road.transform.localScale = new Vector3(2f, 0.1f, 10f);
        road.GetComponent<Renderer>().material.color = Color.gray;
        road.name = "Road_Straight";
    }

    private void CreateRoadCorner()
    {
        GameObject corner = new GameObject("Road_Corner");
        
        GameObject part1 = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part1.transform.SetParent(corner.transform);
        part1.transform.localPosition = new Vector3(-2.5f, 0, 2.5f);
        part1.transform.localScale = new Vector3(5f, 0.1f, 2f);
        part1.GetComponent<Renderer>().material.color = Color.gray;

        GameObject part2 = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part2.transform.SetParent(corner.transform);
        part2.transform.localPosition = new Vector3(2.5f, 0, -2.5f);
        part2.transform.localScale = new Vector3(2f, 0.1f, 5f);
        part2.GetComponent<Renderer>().material.color = Color.gray;
    }

    private void CreateRoadIntersection()
    {
        GameObject intersection = new GameObject("Road_Intersection");
        
        GameObject cross1 = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cross1.transform.SetParent(intersection.transform);
        cross1.transform.localScale = new Vector3(2f, 0.1f, 10f);
        cross1.GetComponent<Renderer>().material.color = Color.gray;

        GameObject cross2 = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cross2.transform.SetParent(intersection.transform);
        cross2.transform.localScale = new Vector3(10f, 0.1f, 2f);
        cross2.GetComponent<Renderer>().material.color = Color.gray;
    }

    private void CreateGrass()
    {
        GameObject grass = GameObject.CreatePrimitive(PrimitiveType.Cube);
        grass.transform.localScale = new Vector3(10f, 0.05f, 10f);
        grass.GetComponent<Renderer>().material.color = new Color(0.4f, 0.7f, 0.3f);
        grass.name = "Grass";
    }

    private void CreateHouse()
    {
        GameObject house = new GameObject("House");
        
        GameObject base_ = GameObject.CreatePrimitive(PrimitiveType.Cube);
        base_.transform.SetParent(house.transform);
        base_.transform.localScale = new Vector3(6f, 4f, 6f);
        base_.transform.localPosition = new Vector3(0, 2f, 0);
        base_.GetComponent<Renderer>().material.color = new Color(0.8f, 0.6f, 0.4f);

        GameObject roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
        roof.transform.SetParent(house.transform);
        roof.transform.localScale = new Vector3(7f, 1f, 7f);
        roof.transform.localPosition = new Vector3(0, 4.5f, 0);
        roof.GetComponent<Renderer>().material.color = new Color(0.6f, 0.3f, 0.2f);
    }
}
