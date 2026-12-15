using UnityEngine;

namespace Game.Gameplay.Interaction
{
	public sealed class InteractionMarker : MonoBehaviour
	{
		[SerializeField] private GameObject _dot;
		[SerializeField] private GameObject _key;

		public Vector3 Position => transform.position;

		public void Show(bool revealed, bool focused)
		{
			_dot.SetActive(revealed && !focused);
			_key.SetActive(revealed && focused);
		}

		public void Face(Transform viewer)
		{
			transform.rotation = viewer.rotation;
			transform.localScale = Vector3.one * Vector3.Distance(viewer.position, transform.position);
		}
	}
}
