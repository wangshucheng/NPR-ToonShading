//
//IKCtrlRightHand.cs
//
//Sample script for IK Control of Unity-Chan's right hand.
//
//2014/06/20 N.Kobayashi
//
using UnityEngine;

namespace UnityChan
{
	[RequireComponent(typeof(Animator))]
	public class IKCtrlRightHand : MonoBehaviour
	{
		private Animator anim;
		public Transform targetObj = null;
		public bool isIkActive = false;
		[Range(0f, 1f)]
		public float mixWeight = 1.0f;

		void Awake()
		{
			anim = GetComponent<Animator>();
		}

		void Update()
		{
			mixWeight = Mathf.Clamp01(mixWeight);
		}

		void OnAnimatorIK(int layerIndex)
		{
			if (anim == null)
				anim = GetComponent<Animator>();

			if (isIkActive && targetObj != null && anim != null)
			{
				anim.SetIKPositionWeight(AvatarIKGoal.RightHand, mixWeight);
				anim.SetIKRotationWeight(AvatarIKGoal.RightHand, mixWeight);
				anim.SetIKPosition(AvatarIKGoal.RightHand, targetObj.position);
				anim.SetIKRotation(AvatarIKGoal.RightHand, targetObj.rotation);
			}
			else if (anim != null)
			{
				anim.SetIKPositionWeight(AvatarIKGoal.RightHand, 0f);
				anim.SetIKRotationWeight(AvatarIKGoal.RightHand, 0f);
			}
		}

		void OnGUI()
		{
			Rect rect1 = new Rect(10, Screen.height - 20, 400, 30);
			isIkActive = GUI.Toggle(rect1, isIkActive, "IK Active");
		}
	}
}
