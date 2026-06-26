//
// Mecanimのアニメーションデータが、原点で移動しない場合の Rigidbody付きコントローラ
// サンプル
// 2014/03/13 N.Kobyasahi
//
using UnityEngine;
using System.Collections;

namespace UnityChan
{
	[RequireComponent(typeof(Animator))]
	[RequireComponent(typeof(CapsuleCollider))]
	[RequireComponent(typeof(Rigidbody))]

	public class UnityChanControlScriptWithRgidBody : MonoBehaviour
	{

		public float animSpeed = 1.5f;
		public float lookSmoother = 3.0f;
		public bool useCurves = true;
		public float useCurvesHeight = 0.5f;

		public float forwardSpeed = 7.0f;
		public float backwardSpeed = 2.0f;
		public float rotateSpeed = 2.0f;
		public float jumpPower = 3.0f;
		private CapsuleCollider col;
		private Rigidbody rb;
		private Vector3 velocity;
		private float orgColHight;
		private Vector3 orgVectColCenter;
		private Animator anim;
		private AnimatorStateInfo currentBaseState;

		private GameObject cameraObject;
		
		static int idleState = Animator.StringToHash("Base Layer.Idle");
		static int locoState = Animator.StringToHash("Base Layer.Locomotion");
		static int jumpState = Animator.StringToHash("Base Layer.Jump");
		static int restState = Animator.StringToHash("Base Layer.Rest");

		void Start()
		{
			anim = GetComponent<Animator>();
			col = GetComponent<CapsuleCollider>();
			rb = GetComponent<Rigidbody>();
			cameraObject = GameObject.FindWithTag("MainCamera");

			if (col != null)
			{
				orgColHight = col.height;
				orgVectColCenter = col.center;
			}

			if (anim == null)
			{
				Debug.LogError("Animator component not found on " + gameObject.name);
				enabled = false;
			}
		}

		void FixedUpdate()
		{
			if (anim == null || col == null || rb == null)
				return;

			float h = Input.GetAxis("Horizontal");
			float v = Input.GetAxis("Vertical");
			anim.SetFloat("Speed", v);
			anim.SetFloat("Direction", h);
			anim.speed = animSpeed;
			currentBaseState = anim.GetCurrentAnimatorStateInfo(0);
			rb.useGravity = true;

			velocity = new Vector3(0, 0, v);
			velocity = transform.TransformDirection(velocity);

			if (v > 0.1f)
			{
				velocity *= forwardSpeed;
			}
			else if (v < -0.1f)
			{
				velocity *= backwardSpeed;
			}
		
			if (Input.GetButtonDown("Jump"))
			{
				if (currentBaseState.fullPathHash == locoState)
				{
					if (!anim.IsInTransition(0))
					{
						rb.AddForce(Vector3.up * jumpPower, ForceMode.VelocityChange);
						anim.SetBool("Jump", true);
					}
				}
			}

			transform.localPosition += velocity * Time.fixedDeltaTime;
			transform.Rotate(0, h * rotateSpeed, 0);

			if (currentBaseState.fullPathHash == locoState)
			{
				if (useCurves)
				{
					resetCollider();
				}
			}
			else if (currentBaseState.fullPathHash == jumpState)
			{
				if (cameraObject != null)
					cameraObject.SendMessage("setCameraPositionJumpView", SendMessageOptions.DontRequireReceiver);

				if (!anim.IsInTransition(0))
				{
					if (useCurves)
					{
						float jumpHeight = anim.GetFloat("JumpHeight");
						float gravityControl = anim.GetFloat("GravityControl");
						if (gravityControl > 0)
							rb.useGravity = false;
										
						Ray ray = new Ray(transform.position + Vector3.up, -Vector3.up);
						if (Physics.Raycast(ray, out RaycastHit hitInfo))
						{
							if (hitInfo.distance > useCurvesHeight)
							{
								col.height = orgColHight - jumpHeight;
								float adjCenterY = orgVectColCenter.y + jumpHeight;
								col.center = new Vector3(0, adjCenterY, 0);
							}
							else
							{
								resetCollider();
							}
						}
					}
					anim.SetBool("Jump", false);
				}
			}
			else if (currentBaseState.fullPathHash == idleState)
			{
				if (useCurves)
				{
					resetCollider();
				}
				if (Input.GetButtonDown("Jump"))
				{
					anim.SetBool("Rest", true);
				}
			}
			else if (currentBaseState.fullPathHash == restState)
			{
				if (!anim.IsInTransition(0))
				{
					anim.SetBool("Rest", false);
				}
			}
		}

		void OnGUI()
		{
			GUI.Box(new Rect(Screen.width - 260, 10, 250, 150), "Interaction");
			GUI.Label(new Rect(Screen.width - 245, 30, 250, 30), "Up/Down Arrow : Go Forward/Go Back");
			GUI.Label(new Rect(Screen.width - 245, 50, 250, 30), "Left/Right Arrow : Turn Left/Turn Right");
			GUI.Label(new Rect(Screen.width - 245, 70, 250, 30), "Hit Space key while Running : Jump");
			GUI.Label(new Rect(Screen.width - 245, 90, 250, 30), "Hit Space key while Stopping : Rest");
			GUI.Label(new Rect(Screen.width - 245, 110, 250, 30), "Left Control : Front Camera");
			GUI.Label(new Rect(Screen.width - 245, 130, 250, 30), "Alt : LookAt Camera");
		}

		void resetCollider()
		{
			if (col != null)
			{
				col.height = orgColHight;
				col.center = orgVectColCenter;
			}
		}
	}
}
