//
//SpingManager.cs for unity-chan!
//
//Original Script is here:
//ricopin / SpingManager.cs
//Rocket Jump : http://rocketjump.skr.jp/unity3d/109/
//https://twitter.com/ricopin416
//
//Revised by N.Kobayashi 2014/06/24
//           Y.Ebata
//
using UnityEngine;
using System.Reflection;

namespace UnityChan
{
	public class SpringManager : MonoBehaviour
	{
		public float dynamicRatio = 1.0f;

		public float stiffnessForce;
		public AnimationCurve stiffnessCurve;
		public float dragForce;
		public AnimationCurve dragCurve;
		public SpringBone[] springBones;

		private FieldInfo stiffnessField;
		private FieldInfo dragField;
		private bool curvesInitialized = false;

		void Start()
		{
			InitializeCurves();
			UpdateParameters();
		}

		void InitializeCurves()
		{
			if (springBones == null || springBones.Length == 0)
				return;

			SpringBone firstBone = springBones[0];
			if (firstBone != null)
			{
				stiffnessField = typeof(SpringBone).GetField("stiffnessForce", BindingFlags.Instance | BindingFlags.Public);
				dragField = typeof(SpringBone).GetField("dragForce", BindingFlags.Instance | BindingFlags.Public);
			}
			curvesInitialized = true;
		}

		void Update()
		{
#if UNITY_EDITOR
			if (dynamicRatio >= 1.0f)
				dynamicRatio = 1.0f;
			else if (dynamicRatio <= 0.0f)
				dynamicRatio = 0.0f;
			UpdateParameters();
#endif
		}

		private void LateUpdate()
		{
			if (springBones == null)
				return;

			if (dynamicRatio != 0.0f)
			{
				for (int i = 0; i < springBones.Length; i++)
				{
					SpringBone bone = springBones[i];
					if (bone != null && dynamicRatio > bone.threshold)
					{
						bone.UpdateSpring();
					}
				}
			}
		}

		private void UpdateParameters()
		{
			if (springBones == null || springBones.Length == 0)
				return;

			if (!curvesInitialized)
				InitializeCurves();

			UpdateParameter(stiffnessField, stiffnessForce, stiffnessCurve);
			UpdateParameter(dragField, dragForce, dragCurve);
		}

		private void UpdateParameter(FieldInfo prop, float baseValue, AnimationCurve curve)
		{
			if (prop == null || curve == null || curve.length == 0)
				return;

			var start = curve.keys[0].time;
			var end = curve.keys[curve.length - 1].time;
			int boneCount = springBones.Length;

			for (int i = 0; i < boneCount; i++)
			{
				SpringBone bone = springBones[i];
				if (bone == null)
					continue;

				if (!bone.isUseEachBoneForceSettings)
				{
					float t = boneCount > 1 ? (end - start) * i / (boneCount - 1) : 0f;
					var scale = curve.Evaluate(start + t);
					prop.SetValue(bone, baseValue * scale);
				}
			}
		}
	}
}
