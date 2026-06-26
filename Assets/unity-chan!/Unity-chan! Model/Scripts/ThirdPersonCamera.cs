//
// Unityちゃん用の三人称カメラ
// 
// 2013/06/07 N.Kobyasahi
//
using UnityEngine;

namespace UnityChan
{
	public class ThirdPersonCamera : MonoBehaviour
	{
		public float smooth = 3f;
		Transform standardPos;
		Transform frontPos;
		Transform jumpPos;

		bool bQuickSwitch = false;

		void Start()
		{
			GameObject camPosObj = GameObject.Find("CamPos");
			if (camPosObj != null)
			{
				standardPos = camPosObj.transform;
				transform.position = standardPos.position;
				transform.forward = standardPos.forward;
			}

			GameObject frontPosObj = GameObject.Find("FrontPos");
			if (frontPosObj != null)
				frontPos = frontPosObj.transform;

			GameObject jumpPosObj = GameObject.Find("JumpPos");
			if (jumpPosObj != null)
				jumpPos = jumpPosObj.transform;
		}

		void FixedUpdate()
		{
			if (standardPos == null)
				return;

			if (Input.GetButton("Fire1"))
			{
				setCameraPositionFrontView();
			}
			else if (Input.GetButton("Fire2"))
			{
				setCameraPositionJumpView();
			}
			else
			{
				setCameraPositionNormalView();
			}
		}

		void setCameraPositionNormalView()
		{
			if (bQuickSwitch == false)
			{
				transform.position = Vector3.Lerp(transform.position, standardPos.position, Time.fixedDeltaTime * smooth);
				transform.forward = Vector3.Lerp(transform.forward, standardPos.forward, Time.fixedDeltaTime * smooth);
			}
			else
			{
				transform.position = standardPos.position;
				transform.forward = standardPos.forward;
				bQuickSwitch = false;
			}
		}

		void setCameraPositionFrontView()
		{
			if (frontPos == null)
				return;
			bQuickSwitch = true;
			transform.position = frontPos.position;
			transform.forward = frontPos.forward;
		}

		void setCameraPositionJumpView()
		{
			if (jumpPos == null)
				return;
			bQuickSwitch = false;
			transform.position = Vector3.Lerp(transform.position, jumpPos.position, Time.fixedDeltaTime * smooth);
			transform.forward = Vector3.Lerp(transform.forward, jumpPos.forward, Time.fixedDeltaTime * smooth);
		}
	}
}
