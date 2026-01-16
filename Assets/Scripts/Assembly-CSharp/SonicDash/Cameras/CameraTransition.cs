using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Cameras
{
	public abstract class CameraTransition : MonoBehaviour
	{
		[SerializeField]
		[BitMaskNonFlags(typeof(CameraStates))]
		private BitFlags32 m_validTransitionSources = BitFlags32.AllSelectedNonFlags<CameraStates>();

		public bool TransitionInProgress { get; protected set; }

		public abstract void Prepare(Camera camera, CameraProxy newProxy);

		public abstract LightweightTransform ProcessTransformTransition(LightweightTransform from, LightweightTransform to);

		public abstract float ProcessFOVTransition(float from, float to);

		public bool IsValidForTransitionFrom(CameraStates state)
		{
			return m_validTransitionSources.isIndexSet((int)state);
		}
	}
}
