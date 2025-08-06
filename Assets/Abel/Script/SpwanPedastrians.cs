using UnityEngine;

public class SpwanPedastrians : MonoBehaviour
{
    public GameObject pedestrianPrefab;
    public Vector3[] spwanlocations;
    private Vector3 currentSpwanLocation;
    private float spwanIntervel = 5;
    private float spwanTime = 0 ;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      
    }

    // Update is called once per frame
    void Update()
    {
        
        //Debug.Log(Time.fixedTime);
        if (Time.fixedTime > spwanTime)
        {
            Debug.Log("spwan");
            currentSpwanLocation = spwanlocations[Random.Range(0, spwanlocations.Length)];
            Instantiate(pedestrianPrefab, currentSpwanLocation, Quaternion.identity);
            spwanTime += spwanIntervel;
        }
    }
}
