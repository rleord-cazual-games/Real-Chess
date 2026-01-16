using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace SonicDash.Utils
{
	public class StateMachine<T> where T : struct, IConvertible
	{
		private class StateInfo
		{
			public MethodInfo m_updateHandler;

			public MethodInfo m_lateUpdateHandler;

			public MethodInfo m_enterHandler;

			public MethodInfo m_exitHandler;

			public Dictionary<string, MethodInfo> m_extendedMethods;
		}

		private Dictionary<int, StateInfo> m_stateHandlers;

		private float m_timeInState;

		private int m_pendingState = Convert.ToInt32(default(T));

		private bool m_retriggerIfSame;

		private int m_state = Convert.ToInt32(default(T));

		private int m_previousState = Convert.ToInt32(default(T));

		private bool m_stateStarted;

		private object m_stateclass;

		private object[] m_parameterList = new object[1];

		public StateMachine(object stateclass)
		{
			if (!typeof(T).IsEnum)
			{
				throw new ArgumentException("T must be an enumerated type");
			}
			m_stateclass = stateclass;
			Type type = m_stateclass.GetType();
			m_stateHandlers = new Dictionary<int, StateInfo>();
			foreach (T value2 in Enum.GetValues(typeof(T)))
			{
				StateInfo value = new StateInfo
				{
					m_enterHandler = type.GetMethod("Enter_" + Enum.GetName(typeof(T), value2), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic),
					m_updateHandler = type.GetMethod("Update_" + Enum.GetName(typeof(T), value2), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic),
					m_lateUpdateHandler = type.GetMethod("LateUpdate_" + Enum.GetName(typeof(T), value2), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic),
					m_exitHandler = type.GetMethod("Exit_" + Enum.GetName(typeof(T), value2), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic),
					m_extendedMethods = null
				};
				m_stateHandlers.Add(Convert.ToInt32(value2), value);
			}
		}

		public void RegisterExtendedMethod(string name)
		{
			Type type = m_stateclass.GetType();
			foreach (T value in Enum.GetValues(typeof(T)))
			{
				int key = Convert.ToInt32(value);
				StateInfo stateInfo = m_stateHandlers[key];
				if (stateInfo.m_extendedMethods == null)
				{
					stateInfo.m_extendedMethods = new Dictionary<string, MethodInfo>();
				}
				stateInfo.m_extendedMethods.Add(name, type.GetMethod(name + "_" + Enum.GetName(typeof(T), value), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic));
				m_stateHandlers[key] = stateInfo;
			}
		}

		public void CallExtendedMethod(string name, object parameter = null)
		{
			StateInfo stateInfo = m_stateHandlers[m_state];
			if (stateInfo.m_extendedMethods != null && stateInfo.m_extendedMethods[name] != null)
			{
				m_parameterList[0] = parameter;
				stateInfo.m_extendedMethods[name].Invoke(m_stateclass, (parameter == null) ? null : m_parameterList);
			}
		}

		public R CallExtendedMethod<R>(string name, out bool validResult, object parameter = null)
		{
			StateInfo stateInfo = m_stateHandlers[m_state];
			if (stateInfo.m_extendedMethods != null && stateInfo.m_extendedMethods[name] != null)
			{
				validResult = true;
				m_parameterList[0] = parameter;
				return (R)stateInfo.m_extendedMethods[name].Invoke(m_stateclass, (parameter == null) ? null : m_parameterList);
			}
			validResult = false;
			return default(R);
		}

		public int getState()
		{
			return m_state;
		}

		public int getPreviousState()
		{
			return m_previousState;
		}

		public float getTimeInState()
		{
			return m_timeInState;
		}

		public void SetState(int newState, bool retriggerIfSame = false)
		{
			m_pendingState = newState;
			m_retriggerIfSame = retriggerIfSame;
		}

		public bool HasPendingState()
		{
			return !m_state.Equals(m_pendingState);
		}

		public int GetPendingState()
		{
			return m_pendingState;
		}

		public void UpdateStateChanges(bool forceStateChange = false)
		{
			if ((TimeScaler.Game != 0f || forceStateChange) && (!m_state.Equals(m_pendingState) || m_retriggerIfSame || !m_stateStarted))
			{
				if (m_stateHandlers[m_state].m_exitHandler != null)
				{
					m_stateHandlers[m_state].m_exitHandler.Invoke(m_stateclass, null);
				}
				m_previousState = m_state;
				m_state = m_pendingState;
				m_timeInState = 0f;
				m_retriggerIfSame = false;
				if (m_stateHandlers[m_state].m_enterHandler != null)
				{
					m_stateHandlers[m_state].m_enterHandler.Invoke(m_stateclass, null);
					m_stateStarted = true;
				}
			}
		}

		public void Update()
		{
			if (TimeScaler.Game != 0f)
			{
				m_timeInState += Time.deltaTime;
				if (m_stateHandlers[m_state].m_updateHandler != null)
				{
					m_stateHandlers[m_state].m_updateHandler.Invoke(m_stateclass, null);
				}
			}
		}

		public void LateUpdate()
		{
			if (TimeScaler.Game != 0f && m_stateHandlers[m_state].m_lateUpdateHandler != null)
			{
				m_stateHandlers[m_state].m_lateUpdateHandler.Invoke(m_stateclass, null);
			}
		}
	}
}
