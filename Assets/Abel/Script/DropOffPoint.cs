using UnityEngine;

public class DropOffPoint : MonoBehaviour
{
    public GameObject dropOfPointPrefab;
    public Vector3[] dropOffPoints; 
    private Vector3 currentDropoffPoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void GetDropOffPoint()
    {
        currentDropoffPoint = dropOffPoints[Random.Range(0, dropOffPoints.Length)];
        Instantiate(dropOfPointPrefab,currentDropoffPoint,Quaternion.identity);
    }
}
