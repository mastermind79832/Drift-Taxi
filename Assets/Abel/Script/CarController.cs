using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
public class CarController : MonoBehaviour
{
   
    //Abel code

    //public float speed = 10f; // Speed of the car
    //public float rotationSpeed = 100f; // Rotation speed of the car
    [SerializeField] GameManager gameManager;
    private float moveSpeed = 50f;
    private float maxSpeed = 15f;
    private float drag = 0.98f;
    private float steerAngle = 20f;
    private float traction = 1;
    public bool passenger;

    private Vector3 moveForce;

    private void Start()
    {
        passenger = false;
    }

    void Update()
    {
        //fwd movement
        moveForce += transform.up * moveSpeed * Input.GetAxis("Vertical") * Time.deltaTime;
        transform.position += moveForce * Time.deltaTime;

        //steering
        float steeringInput = Input.GetAxis("Horizontal");
        transform.Rotate(Vector3.back * steeringInput * moveForce.magnitude * steerAngle * Time.deltaTime);

        //drag
        moveForce *= drag;
        moveForce = Vector3.ClampMagnitude(moveForce, maxSpeed);

        moveForce = Vector3.Lerp(moveForce.normalized, transform.up, traction * Time.deltaTime) * moveForce.magnitude;
             
        // Move the car forward and backward
        //float moveInput = Input.GetAxis("Vertical"); // W/S or Up/Down keys
        //transform.Translate(Vector2.up * moveInput * speed * Time.deltaTime);

        // Rotate the car left and right
        //float rotationInput = Input.GetAxis("Horizontal"); // A/D or Left/Right keys
        //transform.Rotate(Vector3.forward, -rotationInput * rotationSpeed * Time.deltaTime);
        
       
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Pedestrian")
        {
            //Debug.Log("hit");
            //collision.gameObject.SetActive(false);
        }
    }

    public void PassengerEnteredCar(bool entered)
    {
        passenger = entered;
    }

    public bool paassengerStatus()
    {
        return passenger;
    }



 //   public float acceleration = 35f; // Acceleration of the car
	//public float speed = 10f; // Speed of the car
 //   public float rotationSpeed = 100f; // Rotation speed of the car
 //   public float rotationThreshold = 0.1f; // Threshold to consider rotation
 //   public float driftRotationalAcceleration = 200f; // Acceleration for drifting rotation
 //   public float driftingAngularVelocity = 50f; // Angular velocity while drifting
	//public float SpinOutThreshold = 100f; // Threshold for spinning out

 //   private bool isSpinningOut = false; // Flag to check if the car is spinning out

	//private float inputHorizontal;
 //   private float inputVertical;
 //   private bool isDrifting = false;
 //   private Vector2 moveDirection;

 //   public Rigidbody2D rb;

	//private void Update()
	//{
	//	GetInput();

 //       if (isDrifting)
 //       {
 //           rb.linearDamping = 5f; // Reduce linear damping while drifting

 //           moveDirection = new Vector2(rb.linearVelocityX + transform.up.x, rb.linearVelocityY + transform.up.y).normalized * inputVertical; // Get the normalized direction based on input
	//		rb.linearVelocity = moveDirection * speed;
	//	}
	//	else
	//	{
 //           rb.linearDamping = 10f;
	//		moveDirection = transform.up * inputVertical;
	//	    rb.linearVelocity = moveDirection * speed;     
	//	}

	//	rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity, speed); // Limit the speed

 //       if (rb.linearVelocity.magnitude >= rotationThreshold)
 //       {
 //           if (isDrifting)
 //           {
 //               driftingAngularVelocity += inputHorizontal * driftRotationalAcceleration * Time.deltaTime;
 //               //Keep the car rotating while drifting

 //               driftingAngularVelocity = Mathf.Clamp(driftingAngularVelocity, -SpinOutThreshold, SpinOutThreshold); // Clamp to prevent excessive rotation
 //               rb.angularVelocity = driftingAngularVelocity;
 //               // spinng out if exessive rotation
 //               //if (Mathf.Abs(rb.angularVelocity) > SpinOutThreshold) // Example threshold for spinning out
 //               //{
 //               //	SpinOut();
 //               //}


 //           }
 //           else
 //           {
 //               // Normal steering
 //               rb.angularVelocity = inputHorizontal * rotationSpeed;
 //           }

 //       }
 //       else
 //       {
 //           rb.angularVelocity = 0;

	//	}
	//}

	//private void GetInput()
	//{
	//	inputHorizontal = -Input.GetAxis("Horizontal"); // A/D or Left/Right keys
	//	inputVertical = Input.GetAxis("Vertical"); // W/S or Up/Down keys
	//	if (Input.GetKeyDown(KeyCode.Space))
	//	{
	//		isDrifting = !isDrifting;
	//	}
	//}

	//private void SpinOut()
	//{
	//	//lose control of the car for a brief moment
 //       rb.angularVelocity = 0f; // Stop the car's rotation
 //       rb.linearVelocity = Vector2.zero; // Stop the car's movement
 //       isDrifting = false; // Disable drifting
 //       StartCoroutine(SpinOutCoroutine());
	//	// keep the car spining for a short duration

	//}

	//private IEnumerator SpinOutCoroutine()
	//{
 //       float spinOutDuration = 1.5f; // Duration of the spin out effect
 //       float elapsedTime = 0f;
 //       while (elapsedTime < spinOutDuration)
 //       {
 //           elapsedTime += Time.deltaTime;
 //           rb.angularVelocity = Mathf.Sin(elapsedTime * Mathf.PI / spinOutDuration) * SpinOutThreshold; // Oscillate angular velocity
 //           yield return null;
 //       }
 //       rb.angularVelocity = 0f; // Reset angular velocity after spin out
 //       isDrifting = false; // Ensure drifting is disabled after spin out
	//}
}

