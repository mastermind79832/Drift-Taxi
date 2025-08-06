using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class TopDownCarController : MonoBehaviour
{
	//public float speedForce = 15f;
	//public float torqueForce = -200f;
	//public float driftFactorSticky = 0.9f;
	//public float driftFactorSlippy = 1;
	//public float maxStickyVelocity = 2.5f;
	//public float minSlippyVelocity = 1.5f; // <--- Exercise for the viewer
	//public float maxSpeed = 15f; // Maximum speed of the car

	//// Use this for initialization
	//void Start()
	//{

	//}

	//void Update()
	//{
	//	// check for button up/down here, then set a bool that you will use in FixedUpdate
	//}

	//// Update is called once per frame
	//void FixedUpdate()
	//{


	//	Rigidbody2D rb = GetComponent<Rigidbody2D>();

	//	Debug.Log(RightVelocity().magnitude);

	//	float driftFactor = driftFactorSticky;
	//	if (RightVelocity().magnitude > maxStickyVelocity)
	//	{
	//		driftFactor = driftFactorSlippy;
	//	}

	//	rb.linearVelocity = ForwardVelocity() + RightVelocity() * driftFactor;

	//	if (Input.GetAxisRaw("Vertical") > 0)
	//	{
	//		rb.AddForce(transform.up * speedForce);

	//		// Consider using rb.AddForceAtPosition to apply force twice, at the position
	//		// of the rear tires/tyres
	//	}
	//	if (Input.GetAxisRaw("Vertical") < 0)
	//	{
	//		rb.AddForce(transform.up * -speedForce / 2f);

	//		// Consider using rb.AddForceAtPosition to apply force twice, at the position
	//		// of the rear tires/tyres
	//	}

	//	// If you are using positional wheels in your physics, then you probably
	//	// instead of adding angular momentum or torque, you'll instead want
	//	// to add left/right Force at the position of the two front tire/types
	//	// proportional to your current forward speed (you are converting some
	//	// forward speed into sideway force)
	//	float tf = Mathf.Lerp(0, torqueForce, rb.linearVelocity.magnitude / 2);
	//	rb.angularVelocity = Input.GetAxis("Horizontal") * tf;

	//	// Clamp the speed to the maximum speed
	//	if (rb.linearVelocity.magnitude > maxSpeed)
	//	{
	//		rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
	//	}

	//}

	//Vector2 ForwardVelocity()
	//{
	//	return transform.up * Vector2.Dot(GetComponent<Rigidbody2D>().linearVelocity, transform.up);
	//}

	//Vector2 RightVelocity()
	//{
	//	return transform.right * Vector2.Dot(GetComponent<Rigidbody2D>().linearVelocity, transform.right);
	//}


	[Header("References")]
	[Tooltip("Child transform that holds the car art/sprite.")]
	public Transform carSprite;   // assign your child sprite here

	[Header("Movement")]
	public float acceleration = 30f;   // forward push (N-ish)
	public float brakeForce = 40f;   // stronger opposite force
	public float maxSpeed = 16f;   // speed cap
	public float DriftSpeedFactor = 0.5f; // speed multiplier while drifting
	public ParticleSystem Smoke;

	[Header("Steering")]
	public float turnSpeed = 210f;         // base turn rate (deg/sec)
	public float driftTurnMultiplier = 1.7f; // tighter turn when drifting
	public float minTurnSpeedFactor = 0.25f; // turning when nearly stopped

	[Header("Damping (feel/inertia)")]
	public float linearDampingNormal = 0.2f; // coasting drag
	public float linearDampingDrift = 0.05f; // freer glide in drift
	public float angularDampingNormal = 1.0f;
	public float angularDampingDrift = 0.6f;

	[Header("Visual Lean")]
	public float visualMaxYaw = 12f;    // extra visual rotation (degrees) toward drift
	public float visualSmooth = 10f;    // higher = snappier visual response

	private Rigidbody2D rb;
	private float steer;        // A/D
	private float throttle;     // W/S
	private bool drifting;      // Space
	private float spriteYaw;    // current local Z for carSprite

	public GameObject BreakLight;

	void Awake()
	{
		rb = GetComponent<Rigidbody2D>();
		rb.gravityScale = 0f;
		rb.linearDamping = 0f;
		rb.angularDamping = angularDampingNormal;
		//rb.inertia = 0;
		//rb.centerOfMass = Vector2.one; // center of mass at origin
	}

	void Update()
	{
		// Inputs (inverted steer feels more natural for top‑down)
		steer = -Input.GetAxisRaw("Horizontal");
		throttle = Input.GetAxisRaw("Vertical");

		// Drift hold-to-drift (press to start, release to stop)
		if (Input.GetKeyDown(KeyCode.Space))
		{
			drifting = !drifting;
			BreakLight.SetActive(drifting);

			if(drifting) Smoke.Play();
			else Smoke.Stop();
		}
		//drifting = !Input.GetKeyUp(KeyCode.Space);
	}

	void FixedUpdate()
	{
		// ----- Inertia-based movement -----
		Vector2 forward = (Vector2)transform.up;

		if (throttle > 0f)
		{
			rb.AddForce(forward * (throttle * acceleration) * ((drifting) ? DriftSpeedFactor : 1), ForceMode2D.Force) ;
		}
		else if (throttle < 0f)
		{
			// Simple brake: apply force opposite current forward direction
			rb.AddForce(-forward * (Mathf.Abs(throttle) * brakeForce), ForceMode2D.Force);
		}

		// Cap speed (keeps arcade feel)
		float speed = rb.linearVelocity.magnitude;
		if (speed > maxSpeed)
		{
			rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
			speed = maxSpeed;
		}

		// ----- Steering with speed scaling + drift bonus -----
		float speedFactor = Mathf.InverseLerp(0f, maxSpeed, speed);
		speedFactor = Mathf.Max(speedFactor, minTurnSpeedFactor); // can still rotate when slow

		float turnRate = turnSpeed * (drifting ? driftTurnMultiplier : 1f);
		float deltaRot = steer * turnRate * speedFactor * Time.fixedDeltaTime;
		rb.MoveRotation(rb.rotation + deltaRot);

		// Damping modes (more glide while drifting)
		rb.linearDamping = drifting ? linearDampingDrift : linearDampingNormal;
		rb.angularDamping = drifting ? angularDampingDrift : angularDampingNormal;

		// ----- Visual over‑rotation on child sprite (style only) -----
		if (carSprite != null)
		{
			float targetYaw = drifting ? (steer * visualMaxYaw) : 0f;
			spriteYaw = Mathf.Lerp(spriteYaw, targetYaw, 1f - Mathf.Exp(-visualSmooth * Time.fixedDeltaTime));
			carSprite.localRotation = Quaternion.Euler(0f, 0f, spriteYaw);
		}
	}

}
