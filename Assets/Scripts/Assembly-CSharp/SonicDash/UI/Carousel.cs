using SonicDash.Cameras;
using SonicDash.Constants;
using SonicDash.Inventory;
using SonicDash.Player;
using SonicDash.UI.Content;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SonicDash.UI
{
	public class Carousel : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IEventSystemHandler
	{
		[SerializeField]
		protected GameObject[] CarouselElements;

		[SerializeField]
		private float DecellerationRate = 0.3f;

		[SerializeField]
		private float CenteringSpeed = 10f;

		[SerializeField]
		private float ElementPadding;

		[SerializeField]
		private AnimationClip SelectionAnimation;

		[SerializeField]
		private AnimationClip DeSelectionAnimation;

		[SerializeField]
		private bool UseSelectionAnims = true;

		private const string selectAnimName = "select";

		private const string deselectAnimName = "deselect";

		private bool IsDragging;

		private bool m_CenteringSelectedTile;

		private float m_DragVelocity;

		private const float ratio = 100f;

		private float m_elementsWidth;

		protected bool elementspositioned;

		private int m_currentlySelected = -1;

		private float m_prevDelta;

		public int NumElements
		{
			get
			{
				return CarouselElements.Length;
			}
		}

		public void OnBeginDrag(PointerEventData data)
		{
			IsDragging = true;
		}

		public void OnEndDrag(PointerEventData data)
		{
			IsDragging = false;
			if (!m_CenteringSelectedTile)
			{
				m_DragVelocity = data.delta.x / 100f;
			}
		}

		public void OnDrag(PointerEventData data)
		{
			m_DragVelocity = data.delta.x / 100f;
			if (m_DragVelocity != m_prevDelta)
			{
				MoveCarouselElements(m_DragVelocity);
				m_prevDelta = m_DragVelocity;
			}
		}

		private void SetupElements()
		{
			if (!(CameraController.Instance != null) || !(CameraController.Instance.MainCamera != null))
			{
				return;
			}
			Camera mainCamera = CameraController.Instance.MainCamera;
			float num = mainCamera.orthographicSize * (float)Screen.width / (float)Screen.height;
			float num2 = mainCamera.transform.position.x + num;
			float num3 = mainCamera.transform.position.x - num;
			m_elementsWidth = num2 - num3;
			float num4 = 0f;
			if (CarouselElements.Length > 0)
			{
				m_elementsWidth += m_elementsWidth / (float)CarouselElements.Length;
				RectTransform component = CarouselElements[0].GetComponent<RectTransform>();
				Vector3[] array = new Vector3[4];
				component.GetWorldCorners(array);
				float num5 = float.MaxValue;
				float num6 = float.MinValue;
				for (int i = 0; i < array.Length; i++)
				{
					num5 = Mathf.Min(num5, array[i].x);
					num6 = Mathf.Max(num5, array[i].x);
				}
				float num7 = num6 - num5 + ElementPadding;
				num4 = num7 * (float)CarouselElements.Length;
				if (num4 > m_elementsWidth)
				{
					m_elementsWidth = num4;
					num2 = base.transform.position.x + num4 / 2f;
					num3 = base.transform.position.x - num4 / 2f;
				}
			}
			float num8 = num3;
			for (int j = 0; j < CarouselElements.Length; j++)
			{
				CarouselElements[j].transform.position = new Vector3(num8, base.transform.position.y, base.transform.position.z);
				num8 += m_elementsWidth / (float)CarouselElements.Length;
				if (SelectionAnimation != null && DeSelectionAnimation != null)
				{
					CarouselElements[j].gameObject.AddComponent<Animation>();
					CarouselElements[j].GetComponent<Animation>().AddClip(SelectionAnimation, "select");
					CarouselElements[j].GetComponent<Animation>().AddClip(DeSelectionAnimation, "deselect");
				}
			}
			elementspositioned = true;
		}

		public void Update()
		{
			if (!elementspositioned)
			{
				SetupElements();
			}
			if (!IsDragging)
			{
				MoveCarouselElements(m_DragVelocity);
			}
			if (m_CenteringSelectedTile)
			{
				if ((m_DragVelocity < 0f && CarouselElements[m_currentlySelected].transform.position.x <= base.transform.position.x) || (m_DragVelocity > 0f && CarouselElements[m_currentlySelected].transform.position.x >= base.transform.position.x))
				{
					m_CenteringSelectedTile = false;
					m_DragVelocity = 0f;
					MoveCarouselElements(base.transform.position.x - CarouselElements[m_currentlySelected].transform.position.x);
				}
			}
			else if (!IsDragging && m_DragVelocity != 0f)
			{
				if (m_DragVelocity < 0f)
				{
					m_DragVelocity += DecellerationRate;
					m_DragVelocity = Mathf.Min(m_DragVelocity, 0f);
				}
				else
				{
					m_DragVelocity -= DecellerationRate;
					m_DragVelocity = Mathf.Max(m_DragVelocity, 0f);
				}
			}
		}

		private void MoveCarouselElements(float velocity)
		{
			for (int i = 0; i < CarouselElements.Length; i++)
			{
				Vector3 position = CarouselElements[i].transform.position;
				position.x += velocity;
				if (m_DragVelocity > 0f && position.x >= base.transform.position.x + m_elementsWidth / 2f)
				{
					position.x -= m_elementsWidth;
				}
				if (m_DragVelocity < 0f && position.x <= base.transform.position.x - m_elementsWidth / 2f)
				{
					position.x += m_elementsWidth;
				}
				CarouselElements[i].transform.position = new Vector3(position.x, position.y, position.y);
			}
		}

		public void OnCharacterSlotChanged(CharacterDefines.Type character)
		{
			for (int i = 0; i < CarouselElements.Length; i++)
			{
				CharacterSelectionButton componentInChildren = CarouselElements[i].GetComponentInChildren<CharacterSelectionButton>();
				if (componentInChildren != null && componentInChildren.GetCharacter() == character)
				{
					SetCarouselElementSelected(CarouselElements[i]);
				}
			}
		}

		public void CenterOnCharacter(CharacterDefines.Type character)
		{
			for (int i = 0; i < CarouselElements.Length; i++)
			{
				CharacterSelectionButton componentInChildren = CarouselElements[i].GetComponentInChildren<CharacterSelectionButton>();
				if (componentInChildren != null && componentInChildren.GetCharacter() == character)
				{
					m_currentlySelected = i;
					m_CenteringSelectedTile = true;
					m_DragVelocity = (base.transform.position.x - CarouselElements[i].transform.position.x) / CenteringSpeed;
					break;
				}
			}
		}

		public virtual void UpdatePurchaseStatus()
		{
			for (int i = 0; i < CarouselElements.Length; i++)
			{
				CharacterSelectionButton componentInChildren = CarouselElements[i].GetComponentInChildren<CharacterSelectionButton>();
				if (componentInChildren != null)
				{
					CharacterUnlockCostsBinding componentInChildren2 = CarouselElements[i].GetComponentInChildren<CharacterUnlockCostsBinding>();
					int unlocksAtLevel = MonoSingleton<CharacterInformationController>.Instance.GetTeamSwapCharacterInformation(componentInChildren.GetCharacter()).m_unlocksAtLevel;
					componentInChildren2.SetPurchaseCostText(MonoSingleton<CharacterUnLocks>.Instance.GetCharacterCost(componentInChildren.GetCharacter()).ToString());
					componentInChildren2.SetLevelUnlockedAtText(unlocksAtLevel.ToString());
					if (PlayerState.Instance.GetXPLevel >= unlocksAtLevel || MonoSingleton<CharacterUnLocks>.Instance.GetIsUnlocked(componentInChildren.GetCharacter()))
					{
						componentInChildren2.SetIsLocked(false);
						componentInChildren2.SetPurchaseGroupEnable(!MonoSingleton<CharacterUnLocks>.Instance.GetIsUnlocked(componentInChildren.GetCharacter()));
					}
					else
					{
						componentInChildren2.SetPurchaseGroupEnable(false);
						componentInChildren2.SetIsLocked(true);
					}
				}
			}
		}

		public virtual void UpdateLockedStatus()
		{
			for (int i = 0; i < CarouselElements.Length; i++)
			{
				CharacterSelectionButton componentInChildren = CarouselElements[i].GetComponentInChildren<CharacterSelectionButton>();
				if (componentInChildren != null)
				{
					CharacterSpecificContent componentInChildren2 = CarouselElements[i].GetComponentInChildren<CharacterSpecificContent>();
					componentInChildren2.Lock(!MonoSingleton<CharacterUnLocks>.Instance.GetIsUnlocked(componentInChildren.GetCharacter()));
				}
			}
		}

		public void SetCarouselElementSelected(GameObject element)
		{
			if (m_currentlySelected >= 0 && DeSelectionAnimation != null && UseSelectionAnims)
			{
				CarouselElements[m_currentlySelected].GetComponent<Animation>().Play("deselect");
			}
			if (!(SelectionAnimation != null) || !UseSelectionAnims)
			{
				return;
			}
			for (int i = 0; i < CarouselElements.Length; i++)
			{
				if (element.transform.IsChildOf(CarouselElements[i].transform))
				{
					CarouselElements[i].GetComponent<Animation>().Play("select");
					m_currentlySelected = i;
					m_CenteringSelectedTile = true;
					m_DragVelocity = (base.transform.position.x - CarouselElements[i].transform.position.x) / CenteringSpeed;
				}
			}
		}

		public GameObject GetElement(int index)
		{
			if (index >= 0 && index < CarouselElements.Length)
			{
				return CarouselElements[index];
			}
			return null;
		}
	}
}
