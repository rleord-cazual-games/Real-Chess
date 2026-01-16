using SonicDash.Cameras;
using SonicDash.Player;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Skybox
{
	public class SkyboxController : MonoBehaviour
	{
		[SerializeField]
		public Material m_lowSkyboxMaterial;

		[SerializeField]
		private GameObject m_verticalRotator;

		[SerializeField]
		private GameObject m_model;

		[SerializeField]
		private float m_horizontalRotationSpeed = 0.1f;

		[SerializeField]
		private float m_verticalRotationStrength = 1f;

		[SerializeField]
		private float m_heightBasedRotationStrength = 0.15f;

		private void Awake()
		{
			HLEventDispatch.RegisterInterest("ResetToOrigin", this);
		}

		private void OnDestroy()
		{
			HLEventDispatch.UnregisterAllInterests(this);
		}

		private void Event_ResetToOrigin(Matrix4x4 resetTransform)
		{
			Matrix4x4 matrix = resetTransform * base.transform.localToWorldMatrix;
			base.transform.position = Vector3Extensions.ExtractTranslationFromMatrix(ref matrix);
			base.transform.rotation = QuaternionExtensions.ExtractRotationFromMatrix(ref matrix);
		}

		private void LateUpdate()
		{
			if (!(MonoSingleton<Team>.Instance == null) && !(MonoSingleton<Team>.Instance.CurrentCharacter == null) && !(CameraController.Instance == null))
			{
				Vector3 position = CameraController.Instance.MainCamera.transform.position;
				m_verticalRotator.transform.position = new Vector3(position.x, m_verticalRotator.transform.position.y, position.z);
				Vector3 eulerAngles = m_model.transform.localRotation.eulerAngles;
				float num = m_horizontalRotationSpeed * MonoSingleton<Team>.Instance.CurrentCharacter.MainTrackMovementController.SpeedMultiplier;
				Vector3 vector = new Vector3(0f - eulerAngles.x, num * Time.deltaTime * (0f - GlobalBendShader.Instance.HorizontalOffset), 0f - eulerAngles.z);
				eulerAngles += vector;
				m_model.transform.localRotation = Quaternion.Euler(eulerAngles);
				m_verticalRotator.transform.rotation = Quaternion.Euler(m_verticalRotationStrength * (GlobalBendShader.Instance.VerticalOffset + 10f) + m_heightBasedRotationStrength * position.y, 0f, 0f);
			}
		}
	}
}
