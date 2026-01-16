using System;
using System.Collections.Generic;
using SonicDash.Analytics;
using UnityEngine;

namespace SonicDash.UI
{
	public class PageStackSystem<T> where T : GuiPage
	{
		public delegate void OnPageLoaded(T success);

		public enum State
		{
			Empty = 0,
			Open = 1,
			OpeningPage = 2,
			ClosingPage = 3
		}

		public class GuiPageRecord
		{
			public int m_identifier;

			public object m_data;

			public OnPageLoaded m_onLoadedCallback;

			public GuiPageRecord(int identifier, object data, OnPageLoaded callback)
			{
				m_identifier = identifier;
				m_data = data;
				m_onLoadedCallback = callback;
			}
		}

		private State m_state;

		private bool m_removeFromStack;

		private List<GuiPageRecord> m_pending = new List<GuiPageRecord>();

		private T m_currentPage;

		private LinkedList<GuiPageRecord> m_pageQueue = new LinkedList<GuiPageRecord>();

		private bool m_pendingCloseCurrentPage;

		private bool m_pendingCloseCurrentPageRemoveFromStack;

		public T CurrentPage
		{
			get
			{
				return m_currentPage;
			}
		}

		public GuiPageRecord CurrentPagePair
		{
			get
			{
				return (m_pageQueue.Count <= 0) ? null : m_pageQueue.Last.Value;
			}
		}

		public int CurrentPageID
		{
			get
			{
				return (m_pageQueue.Count > 0) ? m_pageQueue.Last.Value.m_identifier : 0;
			}
		}

		public int NextPageID
		{
			get
			{
				if (m_pending.Count > 0)
				{
					return m_pending[m_pending.Count - 1].m_identifier;
				}
				if (m_pageQueue.Count > 1)
				{
					return m_pageQueue.Last.Previous.Value.m_identifier;
				}
				return 0;
			}
		}

		public bool CanMoveBack
		{
			get
			{
				return m_pageQueue.Count > 1;
			}
		}

		public bool IsTransitioning
		{
			get
			{
				return CurrentState == State.ClosingPage || CurrentState == State.OpeningPage;
			}
		}

		public bool IsOpen
		{
			get
			{
				return CurrentState == State.Open;
			}
		}

		public bool IsOpening
		{
			get
			{
				return CurrentState == State.OpeningPage;
			}
		}

		public bool Empty
		{
			get
			{
				return PageCount == 0;
			}
		}

		public int PageCount
		{
			get
			{
				return m_pageQueue.Count;
			}
		}

		public State CurrentState
		{
			get
			{
				return m_state;
			}
		}

		public event Action OnSystemClosed = delegate
		{
		};

		public event Action OnSystemOpened = delegate
		{
		};

		protected void AddPage(int identifier, object data, OnPageLoaded callback, bool replaceCurrent)
		{
			if ((IsTransitioning && m_pending.Count > 0 && replaceCurrent) || CurrentPageID == identifier)
			{
				return;
			}
			if (m_pageQueue.Count > 0)
			{
				m_pending.Add(new GuiPageRecord(identifier, data, callback));
				if (!IsTransitioning)
				{
					CloseCurrent(replaceCurrent);
				}
			}
			else
			{
				this.OnSystemOpened();
				OnNoLongerEmpty();
				m_pageQueue.AddLast(new GuiPageRecord(identifier, data, callback));
				OpenNext();
			}
		}

		protected void AddPageBeforeCurrent(int identifier, object data, OnPageLoaded callback)
		{
			if (m_pageQueue.Count > 0)
			{
				m_pageQueue.AddBefore(m_pageQueue.Last, new GuiPageRecord(identifier, data, callback));
			}
			else
			{
				AddPage(identifier, data, callback, false);
			}
		}

		protected void AddPageAtBase(int identifier, object data, OnPageLoaded callback)
		{
			if (m_pageQueue.Count > 0)
			{
				m_pageQueue.AddFirst(new GuiPageRecord(identifier, data, callback));
			}
			else
			{
				AddPage(identifier, data, callback, false);
			}
		}

		protected void MoveToPreviousPage()
		{
			if (m_state == State.Open)
			{
				CloseCurrent(true);
			}
		}

		protected void CloseAllPages()
		{
			if (!Empty)
			{
				GuiPageRecord[] collection = new GuiPageRecord[1] { CurrentPagePair };
				m_pageQueue = new LinkedList<GuiPageRecord>(collection);
				CloseCurrent(true);
			}
		}

		protected void CloseAllPagesExcept(int page)
		{
			if (!Empty)
			{
				GuiPageRecord[] collection = new GuiPageRecord[1] { CurrentPagePair };
				m_pageQueue = new LinkedList<GuiPageRecord>(collection);
				if (CurrentPageID != page)
				{
					CloseCurrent(true);
				}
			}
		}

		protected bool CanLeaveCurrentPage()
		{
			T currentPage = CurrentPage;
			return currentPage.CanLeavePage();
		}

		protected bool IsPageInStack(int identifier)
		{
			for (LinkedListNode<GuiPageRecord> linkedListNode = m_pageQueue.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
			{
				if (linkedListNode.Value.m_identifier == identifier)
				{
					return true;
				}
			}
			return false;
		}

		protected void CloseCurrent(bool removeFromStack)
		{
			if (m_state != State.ClosingPage)
			{
				if (m_state == State.OpeningPage)
				{
					m_pendingCloseCurrentPage = true;
					m_pendingCloseCurrentPageRemoveFromStack = removeFromStack;
				}
				else if (m_currentPage != null)
				{
					m_removeFromStack = removeFromStack;
					m_state = State.ClosingPage;
					m_currentPage.OnPageTransitionDelayElapsed += PageClosedHandler;
					m_currentPage.Hide();
					GuiPageRegistry.Instance.PrimePage(NextPageID);
					OnPageClosing();
				}
			}
		}

		private void PageClosedHandler(GuiPage page)
		{
			T currentPage = CurrentPage;
			currentPage.OnPageTransitionDelayElapsed -= PageClosedHandler;
			OnPageClosed();
			GuiPageRegistry.Instance.UnloadGuiPage(GuiList.IdentifierToCRC(m_currentPage.Identifier));
			if (m_removeFromStack)
			{
				m_pageQueue.RemoveLast();
			}
			m_currentPage = (T)null;
			while (m_pending.Count != 0)
			{
				if (IsPageInStack(m_pending[0].m_identifier))
				{
					while (CurrentPageID != m_pending[0].m_identifier)
					{
						m_pageQueue.RemoveLast();
					}
				}
				else
				{
					m_pageQueue.AddLast(m_pending[0]);
				}
				m_pending.RemoveAt(0);
			}
			if (m_pageQueue.Count > 0)
			{
				OpenNext();
				return;
			}
			m_state = State.Empty;
			OnEmpty();
			this.OnSystemClosed();
			Telemetry.UpdateTouchMetricsCurrentScreen();
		}

		private void OpenNext()
		{
			m_state = State.OpeningPage;
			GuiPageRecord guiPageData = m_pageQueue.Last.Value;
			GuiPageRegistry.Instance.LoadGuiPage<MenuPage>(guiPageData.m_identifier, delegate(GuiPage page)
			{
				if (guiPageData.m_onLoadedCallback != null)
				{
					guiPageData.m_onLoadedCallback((T)page);
				}
				m_currentPage = (T)page;
				m_currentPage.m_onShowComplete.AddListener(PageOpenedHandler);
				m_currentPage.Show(guiPageData.m_data);
				m_currentPage.SendMessage("OnShow", guiPageData.m_data, SendMessageOptions.DontRequireReceiver);
				OnPageOpening();
			});
		}

		private void PageOpenedHandler()
		{
			CurrentPage.m_onShowComplete.RemoveListener(PageOpenedHandler);
			m_state = State.Open;
			Telemetry.UpdateTouchMetricsCurrentScreen();
			OnPageOpened();
			if (m_pendingCloseCurrentPage)
			{
				CloseCurrent(m_pendingCloseCurrentPageRemoveFromStack);
				m_pendingCloseCurrentPage = false;
			}
		}

		protected virtual void OnPageOpening()
		{
		}

		protected virtual void OnPageOpened()
		{
		}

		protected virtual void OnPageClosing()
		{
		}

		protected virtual void OnPageClosed()
		{
		}

		protected virtual void OnNoLongerEmpty()
		{
		}

		protected virtual void OnEmpty()
		{
		}
	}
}
