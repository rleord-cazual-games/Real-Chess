using System;
using System.Collections.Generic;
using SonicDash.Player;
using SonicDash.Track;
using UnityEngine;

public class SimpleGestureMonitor
{
	private enum State
	{
		Null = 0,
		Idle = 1,
		TrackingActiveTouch = 2,
		WaitingForNoTouch = 3
	}

	private enum GestureDirection
	{
		None = 0,
		Up = 1,
		Down = 2,
		Left = 3,
		Right = 4
	}

	private class TapDetectionData
	{
		public Vector2 m_fingerDownPoint;

		public float m_fingerDownTime;

		public int m_fingerID;

		public bool m_tapInvalid;

		public bool m_tapFinished;

		public bool m_tapHold;
	}

	private struct FakeTouch
	{
		public int fingerId;

		public TouchPhase phase;

		public Vector2 position;
	}

	private struct TouchWrapper
	{
		[NonSerialized]
		public Touch Touch;
	}

	private const int c_maxTapTouchesToProcess = 5;

	private List<TapDetectionData> m_tapData = new List<TapDetectionData>(5);

	private State m_currentState;

	private State m_nextState;

	private float m_stateTimer;

	private bool m_touched;

	private Vector2 m_touchPosition = Vector2.zero;

	private Vector2 m_touchDelta = Vector2.zero;

	private Vector2 m_gestureStartPosition = Vector2.zero;

	private Vector2 m_gestureStartPositionDelta = Vector2.zero;

	private float m_gestureTime;

	private float m_gestureActivationLengthInPixelsHorizontal;

	private float m_gestureActivationLengthInPixelsVertical;

	private float m_tapDeactivationLengthInPixels;

	private float m_tapDeactivationTimeInSeconds = 0.25f;

	private float m_gestureTimeout = 2f;

	private bool m_swipeLeft;

	private bool m_swipeRight;

	private bool m_swipeUp;

	private bool m_swipeDown;

	private int m_nextGestureIdentifier = 1;

	private int m_currentGestureIdentifier;

	private bool m_tap;

	private bool m_doubleTap;

	private float m_tapX;

	private float m_tapY;

	private float m_tapDuration;

	private float m_doubleTapTimer;

	private bool m_hold;

	private float m_holdX;

	private float m_holdY;

	private float m_holdDuration;

	private const int MaxNumContinuousGestures = 2;

	private int m_numContinuousGestures;

	private GestureDirection m_lastGestureDirection;

	private Vector3 m_lastGestureLength = Vector2.zero;

	private int m_fingureIdForCurrentTouch = -1;

	private int m_prevNumTouches;

	private Vector3 m_tilt = Vector3.zero;

	private int m_consumeTapsNumUpdates;

	private float m_debugAutoChangeLaneTimer;

	private static SimpleGestureMonitor s_instance;

	public float TapX
	{
		get
		{
			return m_tapX;
		}
	}

	public float TapY
	{
		get
		{
			return m_tapY;
		}
	}

	public float DoubleTapTimeLimit { get; set; }

	public Vector2 GestureStartPosition
	{
		get
		{
			return m_gestureStartPosition;
		}
	}

	public Vector2 GestureStartPositionDelta
	{
		get
		{
			return m_gestureStartPositionDelta;
		}
	}

	public Vector2 TouchPosition
	{
		get
		{
			return m_touchPosition;
		}
	}

	public Vector2 TouchDelta
	{
		get
		{
			return m_touchDelta;
		}
	}

	public bool DontSwapTouches { get; set; }

	public Vector2 TouchVector
	{
		get
		{
			return m_lastGestureLength;
		}
	}

	public float TapDuration
	{
		get
		{
			return m_tapDuration;
		}
	}

	public bool SwipeUpDetected
	{
		get
		{
			return m_swipeUp;
		}
	}

	public bool SwipeDownDetected
	{
		get
		{
			return m_swipeDown;
		}
	}

	public bool SwipeLeftDetected
	{
		get
		{
			return m_swipeLeft;
		}
	}

	public bool SwipeRightDetected
	{
		get
		{
			return m_swipeRight;
		}
	}

	public int CurrentGestureIdentifier
	{
		get
		{
			return m_currentGestureIdentifier;
		}
	}

	public bool HoldDetected
	{
		get
		{
			return m_hold;
		}
	}

	public float HoldX
	{
		get
		{
			return m_holdX;
		}
	}

	public float HoldY
	{
		get
		{
			return m_holdY;
		}
	}

	public float HoldDuration
	{
		get
		{
			return m_holdDuration;
		}
	}

	public float GestureActivationLengthInPixelsHorizontal
	{
		get
		{
			return m_gestureActivationLengthInPixelsHorizontal;
		}
		set
		{
			m_gestureActivationLengthInPixelsHorizontal = value;
		}
	}

	public float GestureActivationLengthInPixelsVertical
	{
		get
		{
			return m_gestureActivationLengthInPixelsVertical;
		}
		set
		{
			m_gestureActivationLengthInPixelsVertical = value;
		}
	}

	public float TapDeactivationLengthInPixels
	{
		get
		{
			return m_tapDeactivationLengthInPixels;
		}
		set
		{
			m_tapDeactivationLengthInPixels = value;
		}
	}

	public float TapDeactivationTimeInSeconds
	{
		get
		{
			return m_tapDeactivationTimeInSeconds;
		}
		set
		{
			m_tapDeactivationTimeInSeconds = value;
		}
	}

	public float GestureTimeout
	{
		get
		{
			return m_gestureTimeout;
		}
		set
		{
			m_gestureTimeout = value;
		}
	}

	public Vector3 Tilt
	{
		get
		{
			return m_tilt;
		}
	}

	public float NumRawTouches
	{
		get
		{
			return Input.touchCount;
		}
	}

	public static SimpleGestureMonitor Instance
	{
		get
		{
			if (s_instance == null)
			{
				s_instance = new SimpleGestureMonitor(1f, 1f);
			}
			return s_instance;
		}
	}

	public SimpleGestureMonitor(float swipeDistanceScaleHorizontal, float swipeDistanceScaleVertical)
	{
		SetSwipeDistanceScales(swipeDistanceScaleHorizontal, swipeDistanceScaleVertical);
		Reset();
		if (SystemInfo.supportsGyroscope)
		{
			Input.gyro.enabled = false;
		}
	}

	public bool TapDetected()
	{
		return m_tap;
	}

	public bool DoubleTapDetected()
	{
		return m_doubleTap;
	}

	public void RequestGyroEnabled()
	{
		if (SystemInfo.supportsGyroscope)
		{
			Input.gyro.enabled = true;
		}
	}

	public void RequestGyroDisabled()
	{
		if (SystemInfo.supportsGyroscope)
		{
			Input.gyro.enabled = false;
		}
	}

	public void SetSwipeDistanceScales(float swipeDistanceScaleHorizontal, float swipeDistanceScaleVertical)
	{
		float num = 0.03937008f;
		float num2 = 3f;
		float num3 = num2 * num;
		m_gestureActivationLengthInPixelsHorizontal = Screen.dpi * num3;
		m_gestureActivationLengthInPixelsVertical = Screen.dpi * num3;
		if (m_gestureActivationLengthInPixelsHorizontal < 1f)
		{
			m_gestureActivationLengthInPixelsHorizontal = (float)Screen.width * 0.1f;
		}
		if (m_gestureActivationLengthInPixelsVertical < 1f)
		{
			m_gestureActivationLengthInPixelsVertical = (float)Screen.width * 0.1f;
		}
		m_tapDeactivationLengthInPixels = Mathf.Min(m_gestureActivationLengthInPixelsHorizontal, m_gestureActivationLengthInPixelsVertical) * 0.9f;
		m_gestureActivationLengthInPixelsHorizontal *= swipeDistanceScaleHorizontal;
		m_gestureActivationLengthInPixelsVertical *= swipeDistanceScaleVertical;
	}

	private void ResetGestureFlags()
	{
		m_swipeLeft = false;
		m_swipeRight = false;
		m_swipeUp = false;
		m_swipeDown = false;
		m_tap = false;
		m_doubleTap = false;
		m_tapDuration = 0f;
		m_hold = false;
		m_holdDuration = 0f;
	}

	public void Reset()
	{
		m_nextState = State.Idle;
		m_currentState = State.Idle;
		ResetGestureFlags();
		m_fingureIdForCurrentTouch = -1;
		m_prevNumTouches = 0;
		m_stateTimer = 0f;
		m_currentGestureIdentifier = 0;
	}

	public void ConsumeTap()
	{
		m_tap = false;
		m_tapDuration = 0f;
		m_hold = false;
		m_holdDuration = 0f;
	}

	public void ConsumeTaps(int numUpdates)
	{
		m_tap = false;
		m_hold = false;
		m_holdDuration = 0f;
		m_consumeTapsNumUpdates = numUpdates;
	}

	public void ConsumeSwipeLeft()
	{
		m_swipeLeft = false;
	}

	public void ConsumeSwipeRight()
	{
		m_swipeRight = false;
	}

	public void HandleTapDetection()
	{
		m_doubleTapTimer -= TimeDelta.Independent;
		for (int i = 0; i < m_tapData.Count; i++)
		{
			m_tapData[i].m_tapFinished = true;
		}
		TouchWrapper touch2 = default(TouchWrapper);
		for (int j = 0; j < Input.touchCount; j++)
		{
			Touch touch = Input.touches[j];
			touch2.Touch = touch;
			ProcessTapForTouch(ref touch2);
		}
		int num = 0;
		while (num < m_tapData.Count)
		{
			if (m_tapData[num].m_tapFinished)
			{
				if (!m_tap && !m_tapData[num].m_tapInvalid)
				{
					m_tap = true;
					m_tapX = m_tapData[num].m_fingerDownPoint.x;
					m_tapY = m_tapData[num].m_fingerDownPoint.y;
					if (m_doubleTapTimer > 0f)
					{
						m_doubleTap = true;
					}
					else
					{
						m_doubleTapTimer = DoubleTapTimeLimit;
						m_doubleTap = false;
					}
				}
				m_tapData.RemoveAt(num);
			}
			else
			{
				if (!m_hold && m_tapData[num].m_tapHold)
				{
					m_hold = true;
					m_holdX = m_tapData[num].m_fingerDownPoint.x;
					m_holdY = m_tapData[num].m_fingerDownPoint.y;
					m_holdDuration = m_tapData[num].m_fingerDownTime;
				}
				else
				{
					m_tapDuration = m_tapData[num].m_fingerDownTime;
				}
				num++;
			}
		}
		if (m_consumeTapsNumUpdates > 0)
		{
			ConsumeTap();
			m_consumeTapsNumUpdates--;
		}
	}

	private void HandleTilt()
	{
		m_tilt = Input.acceleration;
	}

	private void ProcessTapForTouch(ref TouchWrapper touch)
	{
		for (int i = 0; i < m_tapData.Count; i++)
		{
			if (m_tapData[i].m_fingerID != touch.Touch.fingerId)
			{
				continue;
			}
			if (touch.Touch.phase == TouchPhase.Ended || touch.Touch.phase == TouchPhase.Canceled)
			{
				m_tapData[i].m_tapFinished = true;
				return;
			}
			m_tapData[i].m_tapFinished = false;
			m_tapData[i].m_fingerDownTime += TimeDelta.Independent;
			if (!m_tapData[i].m_tapInvalid)
			{
				Vector2 vector = touch.Touch.position - m_tapData[i].m_fingerDownPoint;
				float fingerDownTime = m_tapData[i].m_fingerDownTime;
				if (vector.magnitude > m_tapDeactivationLengthInPixels)
				{
					m_tapData[i].m_tapInvalid = true;
				}
				if (fingerDownTime > m_tapDeactivationTimeInSeconds)
				{
					m_tapData[i].m_tapHold = true;
				}
			}
			return;
		}
		if (m_tapData.Count < 5)
		{
			TapDetectionData tapDetectionData = new TapDetectionData();
			tapDetectionData.m_fingerDownPoint = touch.Touch.position;
			tapDetectionData.m_fingerDownTime = 0f;
			tapDetectionData.m_fingerID = touch.Touch.fingerId;
			tapDetectionData.m_tapInvalid = false;
			tapDetectionData.m_tapFinished = false;
			tapDetectionData.m_tapHold = false;
			m_tapData.Add(tapDetectionData);
		}
	}

	public void Update()
	{
		ResetGestureFlags();
		if (m_currentState != m_nextState)
		{
			m_currentState = m_nextState;
			m_stateTimer = 0f;
		}
		else
		{
			m_stateTimer += TimeDelta.Independent;
		}
		ReadRawInput();
		switch (m_currentState)
		{
		case State.Idle:
			m_nextState = HandleIdleState();
			break;
		case State.TrackingActiveTouch:
			m_nextState = handleActiveTouchState();
			break;
		case State.WaitingForNoTouch:
			m_nextState = HandleWaitingForNoTouchState();
			break;
		}
		HandleTapDetection();
		HandleTilt();
		m_prevNumTouches = Input.touchCount;
	}

	private void ReadRawInput()
	{
		if (Input.touchCount > 0)
		{
			if (m_prevNumTouches != Input.touchCount)
			{
				m_gestureTime = 0f;
			}
			if (m_touched)
			{
				int num = -1;
				float num2 = 0f;
				if (DontSwapTouches)
				{
					for (int i = 0; i < Input.touchCount; i++)
					{
						Touch touch = Input.touches[i];
						if (touch.fingerId == m_fingureIdForCurrentTouch)
						{
							num = i;
							break;
						}
					}
				}
				if (num == -1)
				{
					for (int j = 0; j < Input.touchCount; j++)
					{
						Touch touch2 = Input.touches[j];
						float num3 = touch2.deltaPosition.SqrMagnitude();
						if (num < 0 || num2 < num3)
						{
							num2 = num3;
							num = j;
						}
					}
				}
				Touch touch3 = Input.touches[num];
				m_touchPosition = touch3.position;
				m_touchDelta = touch3.deltaPosition;
				if (touch3.fingerId != m_fingureIdForCurrentTouch)
				{
					ResetGesture();
					m_fingureIdForCurrentTouch = touch3.fingerId;
				}
			}
			else
			{
				Touch touch4 = Input.touches[0];
				m_touchPosition = touch4.position;
				m_touchDelta = touch4.deltaPosition;
				m_fingureIdForCurrentTouch = touch4.fingerId;
				m_touched = true;
			}
		}
		else
		{
			m_touched = false;
			m_touchPosition = Vector2.zero;
		}
		if (Input.touchCount == 0 || Input.touchCount != m_prevNumTouches)
		{
			m_lastGestureDirection = GestureDirection.None;
			m_numContinuousGestures = 0;
		}
	}

	private void ResetGesture()
	{
		m_gestureStartPosition = m_touchPosition;
		m_gestureStartPositionDelta = m_touchDelta;
		m_gestureTime = 0f;
	}

	private void BeginGesture()
	{
		ResetGesture();
		m_currentGestureIdentifier = m_nextGestureIdentifier++;
	}

	private void EndGesture()
	{
		m_currentGestureIdentifier = 0;
	}

	private void UpdateGestures(Vector2 startToCurrent)
	{
		if (!m_touched)
		{
			return;
		}
		GestureDirection gestureDirection = GestureDirection.None;
		float num = 0f;
		if (startToCurrent.x > num)
		{
			num = startToCurrent.x;
			gestureDirection = GestureDirection.Right;
		}
		if (startToCurrent.x < 0f - num)
		{
			num = 0f - startToCurrent.x;
			gestureDirection = GestureDirection.Left;
		}
		if (startToCurrent.y > num)
		{
			num = startToCurrent.y;
			gestureDirection = GestureDirection.Up;
		}
		if (startToCurrent.y < 0f - num)
		{
			num = 0f - startToCurrent.y;
			gestureDirection = GestureDirection.Down;
		}
		if (num > Mathf.Min(m_gestureActivationLengthInPixelsHorizontal, m_gestureActivationLengthInPixelsVertical) && ((m_numContinuousGestures > 0 && m_lastGestureDirection != gestureDirection) || m_numContinuousGestures == 0))
		{
			switch (gestureDirection)
			{
			case GestureDirection.Up:
				if (num > m_gestureActivationLengthInPixelsVertical)
				{
					m_swipeUp = true;
				}
				break;
			case GestureDirection.Down:
				if (num > m_gestureActivationLengthInPixelsVertical)
				{
					m_swipeDown = true;
				}
				break;
			case GestureDirection.Left:
				if (num > m_gestureActivationLengthInPixelsHorizontal)
				{
					m_swipeLeft = true;
				}
				break;
			case GestureDirection.Right:
				if (num > m_gestureActivationLengthInPixelsHorizontal)
				{
					m_swipeRight = true;
				}
				break;
			}
		}
		m_gestureTime += TimeDelta.Independent;
		if (GestureDetected())
		{
			m_lastGestureDirection = gestureDirection;
			m_lastGestureLength = startToCurrent;
			m_numContinuousGestures++;
		}
	}

	private bool GestureDetected()
	{
		return m_swipeLeft || m_swipeRight || m_swipeUp || m_swipeDown || m_tap || m_hold;
	}

	private bool GestureTimedOut()
	{
		return m_gestureTime > m_gestureTimeout;
	}

	private State HandleIdleState()
	{
		if (TracksManager.Instance != null && TracksManager.Instance.m_debugAutoRunResetDiffAndAutoSelectChar && TracksManager.Instance.IsRunning)
		{
			if (m_debugAutoChangeLaneTimer > 3f)
			{
				m_debugAutoChangeLaneTimer = 0f;
				int num = 0;
				switch ((!(MonoSingleton<Team>.Instance != null) || !(MonoSingleton<Team>.Instance.CurrentCharacter != null) || MonoSingleton<Team>.Instance.CurrentCharacter.CurrentLane != TrackPiece.Lane.Middle) ? UnityEngine.Random.Range(0, 3) : UnityEngine.Random.Range(0, 2))
				{
				case 0:
					m_swipeLeft = true;
					break;
				case 1:
					m_swipeRight = true;
					break;
				}
			}
			else
			{
				m_debugAutoChangeLaneTimer += Time.deltaTime;
			}
		}
		if (m_touched)
		{
			BeginGesture();
			UpdateGestures(m_gestureStartPositionDelta);
			if (GestureDetected())
			{
				return State.WaitingForNoTouch;
			}
			return State.TrackingActiveTouch;
		}
		return State.Idle;
	}

	private State handleActiveTouchState()
	{
		UpdateGestures(m_gestureStartPositionDelta + (m_touchPosition - m_gestureStartPosition));
		if (m_touched)
		{
			if (GestureDetected())
			{
				return State.WaitingForNoTouch;
			}
			if (GestureTimedOut())
			{
				return State.WaitingForNoTouch;
			}
			return State.TrackingActiveTouch;
		}
		return State.Idle;
	}

	private State HandleWaitingForNoTouchState()
	{
		if (Input.touchCount >= m_prevNumTouches)
		{
			if (m_numContinuousGestures < 2)
			{
				EndGesture();
				return State.Idle;
			}
			return State.WaitingForNoTouch;
		}
		EndGesture();
		return State.Idle;
	}
}
