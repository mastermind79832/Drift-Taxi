using UnityEngine;

public class GameManager : MonoBehaviour
{

    [SerializeField] CarController carController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PedestrinEnterIntoCar()
    {
        GetComponent<DropOffPoint>().GetDropOffPoint();
        //carController.PassengerEnteredCar(true);
    }

    //    public bool IsPassengerInsideTheCar()
    //    {
    //        return carController.paassengerStatus();
    //    }
}
