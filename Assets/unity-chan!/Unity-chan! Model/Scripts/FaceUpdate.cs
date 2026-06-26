using UnityEngine;

namespace UnityChan
{
	public class FaceUpdate : MonoBehaviour
	{
		public AnimationClip[] animations;
		Animator anim;
		public float delayWeight = 0.2f;
		public bool isKeepFace = false;

		float current = 0;

		void Start()
		{
			anim = GetComponent<Animator>();
		}

		void OnGUI()
		{
			if (anim == null || animations == null)
				return;

			float boxHeight = 25 * (animations.Length + 2);
			GUILayout.Box("Face Update", GUILayout.Width(170), GUILayout.Height(boxHeight));
			Rect screenRect = new Rect(10, 25, 150, 25 * (animations.Length + 1));
			GUILayout.BeginArea(screenRect);
			foreach (var animation in animations)
			{
				if (animation != null && GUILayout.RepeatButton(animation.name))
				{
					anim.CrossFade(animation.name, 0);
				}
			}
			isKeepFace = GUILayout.Toggle(isKeepFace, " Keep Face");
			GUILayout.EndArea();
		}

		void Update()
		{
			if (anim == null)
				return;

			if (Input.GetMouseButton(0))
			{
				current = 1;
			}
			else if (!isKeepFace)
			{
				current = Mathf.Lerp(current, 0, delayWeight);
			}
			anim.SetLayerWeight(1, current);
		}

		public void OnCallChangeFace(string str)
		{
			if (animations == null)
				return;

			bool found = false;
			foreach (var animation in animations)
			{
				if (animation != null && str == animation.name)
				{
					ChangeFace(str);
					found = true;
					break;
				}
			}

			if (!found)
			{
				ChangeFace("default@unitychan");
			}
		}

		void ChangeFace(string str)
		{
			isKeepFace = true;
			current = 1;
			if (anim != null)
			{
				anim.CrossFade(str, 0);
			}
		}
	}
}
