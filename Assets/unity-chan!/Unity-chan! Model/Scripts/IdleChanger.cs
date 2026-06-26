using UnityEngine;
using System.Collections;

namespace UnityChan
{
	[RequireComponent(typeof(Animator))]
	public class IdleChanger : MonoBehaviour
	{
		private Animator anim;
		private AnimatorStateInfo currentState;
		private AnimatorStateInfo previousState;
		public bool _random = false;
		public float _threshold = 0.5f;
		public float _interval = 10f;
		private Coroutine randomCoroutine;

		void Start()
		{
			anim = GetComponent<Animator>();
			if (anim != null)
			{
				currentState = anim.GetCurrentAnimatorStateInfo(0);
				previousState = currentState;
			}
			randomCoroutine = StartCoroutine(RandomChange());
		}

		void OnDisable()
		{
			if (randomCoroutine != null)
			{
				StopCoroutine(randomCoroutine);
				randomCoroutine = null;
			}
		}

		void Update()
		{
			if (anim == null)
				return;

			if (Input.GetKeyDown("up") || Input.GetButton("Jump"))
			{
				anim.SetBool("Next", true);
			}

			if (Input.GetKeyDown("down"))
			{
				anim.SetBool("Back", true);
			}

			if (anim.GetBool("Next"))
			{
				currentState = anim.GetCurrentAnimatorStateInfo(0);
				if (previousState.fullPathHash != currentState.fullPathHash)
				{
					anim.SetBool("Next", false);
					previousState = currentState;
				}
			}

			if (anim.GetBool("Back"))
			{
				currentState = anim.GetCurrentAnimatorStateInfo(0);
				if (previousState.fullPathHash != currentState.fullPathHash)
				{
					anim.SetBool("Back", false);
					previousState = currentState;
				}
			}
		}

		void OnGUI()
		{
			if (anim == null)
				return;

			GUI.Box(new Rect(Screen.width - 110, 10, 100, 90), "Change Motion");
			if (GUI.Button(new Rect(Screen.width - 100, 40, 80, 20), "Next"))
				anim.SetBool("Next", true);
			if (GUI.Button(new Rect(Screen.width - 100, 70, 80, 20), "Back"))
				anim.SetBool("Back", true);
		}

		IEnumerator RandomChange()
		{
			while (true)
			{
				if (_random && anim != null)
				{
					float _seed = Random.Range(0.0f, 1.0f);
					if (_seed < _threshold)
					{
						anim.SetBool("Back", true);
					}
					else if (_seed >= _threshold)
					{
						anim.SetBool("Next", true);
					}
				}
				yield return new WaitForSeconds(_interval);
			}
		}
	}
}
