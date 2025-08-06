using UnityEngine;

public class PedestrianController : MonoBehaviour
{
    private GameManager gameManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>();
        //Destroy(gameObject, 4);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    /*private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log(collision.gameObject.tag);
        if (collision.gameObject.tag == "Player")
        {
            Debug.Log(collision.gameObject.tag);
            Debug.Log("car hit");
        }
        else if (collision.gameObject.tag == "door")
        {
            Debug.Log(collision.gameObject.tag);
            Debug.Log("enter car");
            GameManager gameManager = FindAnyObjectByType<GameManager>();
            gameManager.PedestrinEnterIntoCar();
            Destroy(this.gameObject);
            //this.gameObject.SetActive(false);
        }
    }*/

    private void OnTriggerEnter2D(Collider2D collision)
    {

        Debug.Log(collision.gameObject.tag);

        
        //if(!gameManager.IsPassengerInsideTheCar() && collision.gameObject.tag == "door")
        //{
        //    Debug.Log(collision.gameObject.tag);
        //    Debug.Log("enter car");
        //    gameManager.PedestrinEnterIntoCar();
        //    Destroy(this.gameObject);
        //    //this.gameObject.SetActive(false);
        //}
        //else
        //{
        //    Debug.Log(collision.gameObject.tag);
        //    Debug.Log("car hit");
        //    Destroy(this.gameObject);
        //}
      
    }

}
