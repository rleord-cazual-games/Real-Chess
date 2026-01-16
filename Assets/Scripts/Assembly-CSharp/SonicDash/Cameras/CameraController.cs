using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Cameras
{
	public class CameraController : MonoBehaviour
	{
		[SerializeField]
		private Camera m_mainCamera;

		private CameraProxy m_proxy;

		private CameraProxy m_secondaryProxy;

		private float m_secondaryProxyWeight;

		private CameraTransition m_cameraTransition;

		public static CameraController Instance { get; private set; }

		public bool CameraEnabled { get; set; }

		public CameraProxy MainProxy
		{
			get
			{
				return m_proxy;
			}
		}

		public Camera MainCamera
		{
			get
			{
				return m_mainCamera;
			}
		}

		public void Awake()
		{
			Instance = this;
			m_mainCamera.enabled = false;
			HLEventDispatch.RegisterInterest("ResetToOrigin", this);
		}

		public void setProxy(CameraProxy proxy, CameraTransition transition = null)
		{
			m_proxy = proxy;
			m_secondaryProxy = null;
			m_secondaryProxyWeight = 0f;
			m_cameraTransition = transition;
			if (m_cameraTransition != null)
			{
				m_cameraTransition.Prepare(m_mainCamera, proxy);
			}
		}

		public void setSecondaryProxy(CameraProxy proxy, float initialWeight = 0f)
		{
			m_secondaryProxy = proxy;
			m_secondaryProxyWeight = initialWeight;
		}

		public void setSecondaryProxyWeight(float weight)
		{
			m_secondaryProxyWeight = weight;
		}

		public float getSecondaryProxyWeight()
		{
			return m_secondaryProxyWeight;
		}

		public void LateUpdate()
		{
			m_mainCamera.enabled = CameraEnabled;
			if (!(m_proxy != null))
			{
				return;
			}
			Vector3 vector = m_proxy.transform.position;
			Quaternion quaternion = m_proxy.transform.rotation;
			if (m_secondaryProxy != null)
			{
				vector = Vector3.Lerp(vector, m_secondaryProxy.transform.position, m_secondaryProxyWeight);
				quaternion = Quaternion.Lerp(quaternion, m_secondaryProxy.transform.rotation, m_secondaryProxyWeight);
			}
			LightweightTransform to = new LightweightTransform(vector, quaternion);
			if ((bool)m_cameraTransition)
			{
				to = m_cameraTransition.ProcessTransformTransition(new LightweightTransform(base.transform), to);
			}
			base.transform.position = to.Location;
			base.transform.rotation = to.Orientation;
			if ((bool)m_mainCamera)
			{
				float num = m_proxy.getFieldOfView();
				if ((bool)m_cameraTransition)
				{
					num = m_cameraTransition.ProcessFOVTransition(m_mainCamera.fieldOfView, num);
				}
				m_mainCamera.fieldOfView = num;
			}
		}

		public bool isCameraTransitioning()
		{
			if ((bool)m_cameraTransition)
			{
				return m_cameraTransition.TransitionInProgress;
			}
			return true;
		}

		private void Event_ResetToOrigin(Matrix4x4 resetTransform)
		{
			Matrix4x4 matrix = resetTransform * base.transform.localToWorldMatrix;
			base.transform.position = Vector3Extensions.ExtractTranslationFromMatrix(ref matrix);
			base.transform.rotation = QuaternionExtensions.ExtractRotationFromMatrix(ref matrix);
		}
	}
}
