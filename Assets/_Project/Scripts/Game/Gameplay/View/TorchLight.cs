using UnityEngine;

namespace Game.Gameplay.View
{
	[RequireComponent(typeof(Light))]
	public sealed class TorchLight : MonoBehaviour
	{
		private static readonly Vector3[] ProbeDirections =
		{
			Vector3.forward,
			Vector3.left,
			Vector3.right,
			(Vector3.forward + Vector3.left).normalized,
			(Vector3.forward + Vector3.right).normalized
		};

		[SerializeField] private Transform _viewer;
		[SerializeField, Range(0f, 1f)] private float _flickerStrength = 0.25f;
		[SerializeField, Min(0f)] private float _flickerSpeed = 4f;
		[SerializeField, Min(0.1f)] private float _fullIntensityDistance = 1f;
		[SerializeField, Min(0.1f)] private float _adaptationSpeed = 6f;
		[SerializeField] private LayerMask _obstacleMask = Physics.DefaultRaycastLayers;

		private Light _light;
		private float _baseIntensity;
		private float _proximity = 1f;

		private void Awake()
		{
			_light = GetComponent<Light>();
			_baseIntensity = _light.intensity;
		}

		private void Update()
		{
			_proximity = Mathf.MoveTowards(_proximity, GetProximityFactor(), _adaptationSpeed * Time.deltaTime);
			_light.intensity = _baseIntensity * _proximity * GetFlickerFactor();
		}

		private float GetFlickerFactor()
		{
			return Mathf.Lerp(1f - _flickerStrength, 1f, Mathf.PerlinNoise1D(Time.time * _flickerSpeed));
		}

		private float GetProximityFactor()
		{
			var nearest = _fullIntensityDistance;

			foreach (var direction in ProbeDirections)
			{
				var ray = new Ray(_viewer.position, _viewer.TransformDirection(direction));

				if (Physics.Raycast(ray, out var hit, nearest, _obstacleMask, QueryTriggerInteraction.Ignore))
					nearest = hit.distance;
			}

			var ratio = nearest / _fullIntensityDistance;

			return ratio * ratio;
		}
	}
}
