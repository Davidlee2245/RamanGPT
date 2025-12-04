using System;
using System.Windows.Automation.Peers;
using System.Windows.Media;
using System.Windows.Threading;
using MS.Internal.FontCache;
using MS.Internal.PresentationCore;
using MS.Internal.Text.TextInterface;
using MS.Utility;

namespace System.Windows
{
	// Token: 0x020003D2 RID: 978
	internal sealed class ContextLayoutManager : DispatcherObject
	{
		// Token: 0x060028F4 RID: 10484 RVA: 0x00113E42 File Offset: 0x00112442
		internal ContextLayoutManager()
		{
			this._shutdownHandler = new EventHandler(this.OnDispatcherShutdown);
			base.Dispatcher.ShutdownFinished += this._shutdownHandler;
		}

		// Token: 0x060028F5 RID: 10485 RVA: 0x00113E70 File Offset: 0x00112470
		private void OnDispatcherShutdown(object sender, EventArgs e)
		{
			if (this._shutdownHandler != null)
			{
				base.Dispatcher.ShutdownFinished -= this._shutdownHandler;
			}
			this._shutdownHandler = null;
			this._layoutEvents = null;
			this._measureQueue = null;
			this._arrangeQueue = null;
			this._sizeChangedChain = null;
			this._isDead = true;
		}

		// Token: 0x060028F6 RID: 10486 RVA: 0x00113EC0 File Offset: 0x001124C0
		internal static ContextLayoutManager From(Dispatcher dispatcher)
		{
			ContextLayoutManager contextLayoutManager = dispatcher.Reserved3 as ContextLayoutManager;
			if (contextLayoutManager == null)
			{
				if (Dispatcher.CurrentDispatcher != dispatcher)
				{
					throw new InvalidOperationException();
				}
				contextLayoutManager = new ContextLayoutManager();
				dispatcher.Reserved3 = contextLayoutManager;
			}
			return contextLayoutManager;
		}

		// Token: 0x060028F7 RID: 10487 RVA: 0x00113EF8 File Offset: 0x001124F8
		private void setForceLayout(UIElement e)
		{
			this._forceLayoutElement = e;
		}

		// Token: 0x060028F8 RID: 10488 RVA: 0x00113F04 File Offset: 0x00112504
		private void markTreeDirty(UIElement e)
		{
			for (;;)
			{
				UIElement uielement = e.GetUIParentNo3DTraversal() as UIElement;
				if (uielement == null)
				{
					break;
				}
				e = uielement;
			}
			this.markTreeDirtyHelper(e);
			this.MeasureQueue.Add(e);
			this.ArrangeQueue.Add(e);
		}

		// Token: 0x060028F9 RID: 10489 RVA: 0x00113F44 File Offset: 0x00112544
		private void markTreeDirtyHelper(Visual v)
		{
			if (v != null)
			{
				if (v.CheckFlagsAnd(VisualFlags.IsUIElement))
				{
					UIElement uielement = (UIElement)v;
					uielement.InvalidateMeasureInternal();
					uielement.InvalidateArrangeInternal();
				}
				int internalVisualChildrenCount = v.InternalVisualChildrenCount;
				for (int i = 0; i < internalVisualChildrenCount; i++)
				{
					Visual visual = v.InternalGetVisualChild(i);
					if (visual != null)
					{
						this.markTreeDirtyHelper(visual);
					}
				}
			}
		}

		// Token: 0x060028FA RID: 10490 RVA: 0x00113F93 File Offset: 0x00112593
		private void NeedsRecalc()
		{
			if (!this._layoutRequestPosted && !this._isUpdating)
			{
				MediaContext.From(base.Dispatcher).BeginInvokeOnRender(ContextLayoutManager._updateCallback, this);
				this._layoutRequestPosted = true;
			}
		}

		// Token: 0x060028FB RID: 10491 RVA: 0x00113FC2 File Offset: 0x001125C2
		private static object UpdateLayoutBackground(object arg)
		{
			((ContextLayoutManager)arg).NeedsRecalc();
			return null;
		}

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x060028FC RID: 10492 RVA: 0x00113FD0 File Offset: 0x001125D0
		private bool hasDirtiness
		{
			get
			{
				return !this.MeasureQueue.IsEmpty || !this.ArrangeQueue.IsEmpty;
			}
		}

		// Token: 0x060028FD RID: 10493 RVA: 0x00113FF0 File Offset: 0x001125F0
		internal void EnterMeasure()
		{
			base.Dispatcher._disableProcessingCount++;
			this._lastExceptionElement = null;
			this._measuresOnStack++;
			if (this._measuresOnStack > ContextLayoutManager.s_LayoutRecursionLimit)
			{
				throw new InvalidOperationException(SR.Get("LayoutManager_DeepRecursion", new object[]
				{
					ContextLayoutManager.s_LayoutRecursionLimit
				}));
			}
			this._firePostLayoutEvents = true;
		}

		// Token: 0x060028FE RID: 10494 RVA: 0x0011405C File Offset: 0x0011265C
		internal void ExitMeasure()
		{
			this._measuresOnStack--;
			base.Dispatcher._disableProcessingCount--;
		}

		// Token: 0x060028FF RID: 10495 RVA: 0x00114080 File Offset: 0x00112680
		internal void EnterArrange()
		{
			base.Dispatcher._disableProcessingCount++;
			this._lastExceptionElement = null;
			this._arrangesOnStack++;
			if (this._arrangesOnStack > ContextLayoutManager.s_LayoutRecursionLimit)
			{
				throw new InvalidOperationException(SR.Get("LayoutManager_DeepRecursion", new object[]
				{
					ContextLayoutManager.s_LayoutRecursionLimit
				}));
			}
			this._firePostLayoutEvents = true;
		}

		// Token: 0x06002900 RID: 10496 RVA: 0x001140EC File Offset: 0x001126EC
		internal void ExitArrange()
		{
			this._arrangesOnStack--;
			base.Dispatcher._disableProcessingCount--;
		}

		// Token: 0x06002901 RID: 10497 RVA: 0x00114110 File Offset: 0x00112710
		internal void UpdateLayout()
		{
			base.VerifyAccess();
			if (this._isInUpdateLayout || this._measuresOnStack > 0 || this._arrangesOnStack > 0 || this._isDead)
			{
				return;
			}
			bool flag = false;
			long num = 0L;
			if (!this._isUpdating && EventTrace.IsEnabled(EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordLayout, EventTrace.Level.Info))
			{
				flag = true;
				num = PerfService.GetPerfElementID(this);
				EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientLayoutBegin, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordLayout, EventTrace.Level.Info, new object[]
				{
					num,
					EventTrace.LayoutSource.LayoutManager
				});
			}
			int num2 = 0;
			bool flag2 = true;
			UIElement uielement = null;
			try
			{
				this.invalidateTreeIfRecovering();
				while (this.hasDirtiness || this._firePostLayoutEvents)
				{
					if (++num2 > 153)
					{
						base.Dispatcher.BeginInvoke(DispatcherPriority.Background, ContextLayoutManager._updateLayoutBackground, this);
						uielement = null;
						flag2 = false;
						if (flag)
						{
							EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientLayoutAbort, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordLayout, EventTrace.Level.Info, new object[]
							{
								0,
								num2
							});
						}
						return;
					}
					this._isUpdating = true;
					this._isInUpdateLayout = true;
					if (flag)
					{
						EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientMeasureBegin, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordLayout, EventTrace.Level.Info, num);
					}
					using (base.Dispatcher.DisableProcessing())
					{
						int num3 = 0;
						DateTime utcNow = new DateTime(0L);
						TimeSpan timeSpan;
						for (;;)
						{
							if (++num3 > 153)
							{
								num3 = 0;
								if (utcNow.Ticks == 0L)
								{
									utcNow = DateTime.UtcNow;
								}
								else
								{
									timeSpan = DateTime.UtcNow - utcNow;
									if (timeSpan.Milliseconds > 306)
									{
										break;
									}
								}
							}
							uielement = this.MeasureQueue.GetTopMost();
							if (uielement == null)
							{
								goto IL_1E7;
							}
							uielement.Measure(uielement.PreviousConstraint);
						}
						base.Dispatcher.BeginInvoke(DispatcherPriority.Background, ContextLayoutManager._updateLayoutBackground, this);
						uielement = null;
						flag2 = false;
						if (flag)
						{
							EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientMeasureAbort, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordLayout, EventTrace.Level.Info, new object[]
							{
								timeSpan.Milliseconds,
								num3
							});
						}
						return;
						IL_1E7:
						if (flag)
						{
							EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientMeasureEnd, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordLayout, EventTrace.Level.Info, num3);
							EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientArrangeBegin, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordLayout, EventTrace.Level.Info, num);
						}
						num3 = 0;
						utcNow = new DateTime(0L);
						while (this.MeasureQueue.IsEmpty)
						{
							if (++num3 > 153)
							{
								num3 = 0;
								if (utcNow.Ticks == 0L)
								{
									utcNow = DateTime.UtcNow;
								}
								else
								{
									TimeSpan timeSpan2 = DateTime.UtcNow - utcNow;
									if (timeSpan2.Milliseconds > 306)
									{
										base.Dispatcher.BeginInvoke(DispatcherPriority.Background, ContextLayoutManager._updateLayoutBackground, this);
										uielement = null;
										flag2 = false;
										if (flag)
										{
											EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientArrangeAbort, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordLayout, EventTrace.Level.Info, new object[]
											{
												timeSpan2.Milliseconds,
												num3
											});
										}
										return;
									}
								}
							}
							uielement = this.ArrangeQueue.GetTopMost();
							if (uielement == null)
							{
								break;
							}
							Rect properArrangeRect = this.getProperArrangeRect(uielement);
							uielement.Arrange(properArrangeRect);
						}
						if (flag)
						{
							EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientArrangeEnd, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordLayout, EventTrace.Level.Info, num3);
						}
						if (!this.MeasureQueue.IsEmpty)
						{
							continue;
						}
						this._isInUpdateLayout = false;
					}
					this.fireSizeChangedEvents();
					if (!this.hasDirtiness)
					{
						this.fireLayoutUpdateEvent();
						if (!this.hasDirtiness)
						{
							this.fireAutomationEvents();
							if (!this.hasDirtiness)
							{
								this.fireSizeChangedEvents();
							}
						}
					}
				}
				uielement = null;
				flag2 = false;
			}
			finally
			{
				this._isUpdating = false;
				this._layoutRequestPosted = false;
				this._isInUpdateLayout = false;
				if (flag2)
				{
					if (flag)
					{
						EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientLayoutException, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordLayout, EventTrace.Level.Info, PerfService.GetPerfElementID(uielement));
					}
					this._gotException = true;
					this._forceLayoutElement = uielement;
					base.Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, ContextLayoutManager._updateLayoutBackground, this);
				}
			}
			Font.ResetFontFaceCache();
			BufferCache.Reset();
			if (flag)
			{
				EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientLayoutEnd, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordLayout, EventTrace.Level.Info);
			}
		}

		// Token: 0x06002902 RID: 10498 RVA: 0x00114568 File Offset: 0x00112B68
		private Rect getProperArrangeRect(UIElement element)
		{
			Rect previousArrangeRect = element.PreviousArrangeRect;
			if (element.GetUIParentNo3DTraversal() == null)
			{
				previousArrangeRect.X = (previousArrangeRect.Y = 0.0);
				if (double.IsPositiveInfinity(element.PreviousConstraint.Width))
				{
					previousArrangeRect.Width = element.DesiredSize.Width;
				}
				if (double.IsPositiveInfinity(element.PreviousConstraint.Height))
				{
					previousArrangeRect.Height = element.DesiredSize.Height;
				}
			}
			return previousArrangeRect;
		}

		// Token: 0x06002903 RID: 10499 RVA: 0x001145F3 File Offset: 0x00112BF3
		private void invalidateTreeIfRecovering()
		{
			if (this._forceLayoutElement != null || this._gotException)
			{
				if (this._forceLayoutElement != null)
				{
					this.markTreeDirty(this._forceLayoutElement);
				}
				this._forceLayoutElement = null;
				this._gotException = false;
			}
		}

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x06002904 RID: 10500 RVA: 0x00114627 File Offset: 0x00112C27
		internal ContextLayoutManager.LayoutQueue MeasureQueue
		{
			get
			{
				if (this._measureQueue == null)
				{
					this._measureQueue = new ContextLayoutManager.InternalMeasureQueue();
				}
				return this._measureQueue;
			}
		}

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x06002905 RID: 10501 RVA: 0x00114642 File Offset: 0x00112C42
		internal ContextLayoutManager.LayoutQueue ArrangeQueue
		{
			get
			{
				if (this._arrangeQueue == null)
				{
					this._arrangeQueue = new ContextLayoutManager.InternalArrangeQueue();
				}
				return this._arrangeQueue;
			}
		}

		// Token: 0x06002906 RID: 10502 RVA: 0x00114660 File Offset: 0x00112C60
		private static object UpdateLayoutCallback(object arg)
		{
			ContextLayoutManager contextLayoutManager = arg as ContextLayoutManager;
			if (contextLayoutManager != null)
			{
				contextLayoutManager.UpdateLayout();
			}
			return null;
		}

		// Token: 0x06002907 RID: 10503 RVA: 0x00114680 File Offset: 0x00112C80
		private void fireLayoutUpdateEvent()
		{
			if (this._inFireLayoutUpdated)
			{
				return;
			}
			EventTrace.EasyTraceEvent(EventTrace.Keyword.KeywordLayout, EventTrace.Level.Verbose, EventTrace.Event.WClientLayoutFireLayoutUpdatedBegin);
			try
			{
				this._inFireLayoutUpdated = true;
				foreach (LayoutEventList.ListItem listItem in this.LayoutEvents.CopyToArray())
				{
					EventHandler eventHandler = null;
					try
					{
						eventHandler = (EventHandler)listItem.Target;
					}
					catch (InvalidOperationException)
					{
						eventHandler = null;
					}
					if (eventHandler != null)
					{
						eventHandler(null, EventArgs.Empty);
						if (this.hasDirtiness)
						{
							break;
						}
					}
					else
					{
						this.LayoutEvents.Remove(listItem);
					}
				}
			}
			finally
			{
				this._inFireLayoutUpdated = false;
				EventTrace.EasyTraceEvent(EventTrace.Keyword.KeywordLayout, EventTrace.Level.Verbose, EventTrace.Event.WClientLayoutFireLayoutUpdatedEnd);
			}
		}

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x06002908 RID: 10504 RVA: 0x0011473C File Offset: 0x00112D3C
		internal LayoutEventList LayoutEvents
		{
			get
			{
				if (this._layoutEvents == null)
				{
					this._layoutEvents = new LayoutEventList();
				}
				return this._layoutEvents;
			}
		}

		// Token: 0x06002909 RID: 10505 RVA: 0x00114757 File Offset: 0x00112D57
		internal void AddToSizeChangedChain(SizeChangedInfo info)
		{
			info.Next = this._sizeChangedChain;
			this._sizeChangedChain = info;
		}

		// Token: 0x0600290A RID: 10506 RVA: 0x0011476C File Offset: 0x00112D6C
		private void fireSizeChangedEvents()
		{
			if (this._inFireSizeChanged)
			{
				return;
			}
			EventTrace.EasyTraceEvent(EventTrace.Keyword.KeywordLayout, EventTrace.Level.Verbose, EventTrace.Event.WClientLayoutFireSizeChangedBegin);
			try
			{
				this._inFireSizeChanged = true;
				while (this._sizeChangedChain != null)
				{
					SizeChangedInfo sizeChangedChain = this._sizeChangedChain;
					this._sizeChangedChain = sizeChangedChain.Next;
					sizeChangedChain.Element.sizeChangedInfo = null;
					sizeChangedChain.Element.OnRenderSizeChanged(sizeChangedChain);
					if (this.hasDirtiness)
					{
						break;
					}
				}
			}
			finally
			{
				this._inFireSizeChanged = false;
				EventTrace.EasyTraceEvent(EventTrace.Keyword.KeywordLayout, EventTrace.Level.Verbose, EventTrace.Event.WClientLayoutFireSizeChangedEnd);
			}
		}

		// Token: 0x0600290B RID: 10507 RVA: 0x00114804 File Offset: 0x00112E04
		private void fireAutomationEvents()
		{
			if (this._inFireAutomationEvents)
			{
				return;
			}
			EventTrace.EasyTraceEvent(EventTrace.Keyword.KeywordLayout, EventTrace.Level.Verbose, EventTrace.Event.WClientLayoutFireAutomationEventsBegin);
			try
			{
				this._inFireAutomationEvents = true;
				this._firePostLayoutEvents = false;
				foreach (LayoutEventList.ListItem listItem in this.AutomationEvents.CopyToArray())
				{
					AutomationPeer automationPeer = null;
					try
					{
						automationPeer = (AutomationPeer)listItem.Target;
					}
					catch (InvalidOperationException)
					{
						automationPeer = null;
					}
					if (automationPeer != null)
					{
						automationPeer.FireAutomationEvents();
						if (this.hasDirtiness)
						{
							break;
						}
					}
					else
					{
						this.AutomationEvents.Remove(listItem);
					}
				}
			}
			finally
			{
				this._inFireAutomationEvents = false;
				EventTrace.EasyTraceEvent(EventTrace.Keyword.KeywordLayout, EventTrace.Level.Verbose, EventTrace.Event.WClientLayoutFireAutomationEventsEnd);
			}
		}

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x0600290C RID: 10508 RVA: 0x001148C0 File Offset: 0x00112EC0
		internal LayoutEventList AutomationEvents
		{
			get
			{
				if (this._automationEvents == null)
				{
					this._automationEvents = new LayoutEventList();
				}
				return this._automationEvents;
			}
		}

		// Token: 0x0600290D RID: 10509 RVA: 0x001148DC File Offset: 0x00112EDC
		internal AutomationPeer[] GetAutomationRoots()
		{
			LayoutEventList.ListItem[] array = this.AutomationEvents.CopyToArray();
			AutomationPeer[] array2 = new AutomationPeer[array.Length];
			int num = 0;
			foreach (LayoutEventList.ListItem listItem in array)
			{
				AutomationPeer automationPeer = null;
				try
				{
					automationPeer = (AutomationPeer)listItem.Target;
				}
				catch (InvalidOperationException)
				{
					automationPeer = null;
				}
				if (automationPeer != null)
				{
					array2[num++] = automationPeer;
				}
			}
			return array2;
		}

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x0600290E RID: 10510 RVA: 0x0011494C File Offset: 0x00112F4C
		// (set) Token: 0x0600290F RID: 10511 RVA: 0x00114954 File Offset: 0x00112F54
		internal int AutomationSyncUpdateCounter
		{
			get
			{
				return this._automationSyncUpdateCounter;
			}
			set
			{
				this._automationSyncUpdateCounter = value;
			}
		}

		// Token: 0x06002910 RID: 10512 RVA: 0x0011495D File Offset: 0x00112F5D
		internal UIElement GetLastExceptionElement()
		{
			return this._lastExceptionElement;
		}

		// Token: 0x06002911 RID: 10513 RVA: 0x00114965 File Offset: 0x00112F65
		internal void SetLastExceptionElement(UIElement e)
		{
			this._lastExceptionElement = e;
		}

		// Token: 0x04001CEE RID: 7406
		private static DispatcherOperationCallback _updateCallback = new DispatcherOperationCallback(ContextLayoutManager.UpdateLayoutCallback);

		// Token: 0x04001CEF RID: 7407
		private LayoutEventList _layoutEvents;

		// Token: 0x04001CF0 RID: 7408
		private LayoutEventList _automationEvents;

		// Token: 0x04001CF1 RID: 7409
		private UIElement _forceLayoutElement;

		// Token: 0x04001CF2 RID: 7410
		private UIElement _lastExceptionElement;

		// Token: 0x04001CF3 RID: 7411
		private ContextLayoutManager.InternalMeasureQueue _measureQueue;

		// Token: 0x04001CF4 RID: 7412
		private ContextLayoutManager.InternalArrangeQueue _arrangeQueue;

		// Token: 0x04001CF5 RID: 7413
		private SizeChangedInfo _sizeChangedChain;

		// Token: 0x04001CF6 RID: 7414
		private static DispatcherOperationCallback _updateLayoutBackground = new DispatcherOperationCallback(ContextLayoutManager.UpdateLayoutBackground);

		// Token: 0x04001CF7 RID: 7415
		private EventHandler _shutdownHandler;

		// Token: 0x04001CF8 RID: 7416
		internal static int s_LayoutRecursionLimit = 4096;

		// Token: 0x04001CF9 RID: 7417
		private int _arrangesOnStack;

		// Token: 0x04001CFA RID: 7418
		private int _measuresOnStack;

		// Token: 0x04001CFB RID: 7419
		private int _automationSyncUpdateCounter;

		// Token: 0x04001CFC RID: 7420
		private bool _isDead;

		// Token: 0x04001CFD RID: 7421
		private bool _isUpdating;

		// Token: 0x04001CFE RID: 7422
		private bool _isInUpdateLayout;

		// Token: 0x04001CFF RID: 7423
		private bool _gotException;

		// Token: 0x04001D00 RID: 7424
		private bool _layoutRequestPosted;

		// Token: 0x04001D01 RID: 7425
		private bool _inFireLayoutUpdated;

		// Token: 0x04001D02 RID: 7426
		private bool _inFireSizeChanged;

		// Token: 0x04001D03 RID: 7427
		private bool _firePostLayoutEvents;

		// Token: 0x04001D04 RID: 7428
		private bool _inFireAutomationEvents;

		// Token: 0x020003D3 RID: 979
		internal abstract class LayoutQueue
		{
			// Token: 0x06002913 RID: 10515
			internal abstract ContextLayoutManager.LayoutQueue.Request getRequest(UIElement e);

			// Token: 0x06002914 RID: 10516
			internal abstract void setRequest(UIElement e, ContextLayoutManager.LayoutQueue.Request r);

			// Token: 0x06002915 RID: 10517
			internal abstract bool canRelyOnParentRecalc(UIElement parent);

			// Token: 0x06002916 RID: 10518
			internal abstract void invalidate(UIElement e);

			// Token: 0x06002917 RID: 10519 RVA: 0x0011499C File Offset: 0x00112F9C
			internal LayoutQueue()
			{
				for (int i = 0; i < 153; i++)
				{
					this._pocket = new ContextLayoutManager.LayoutQueue.Request
					{
						Next = this._pocket
					};
				}
				this._pocketSize = 153;
			}

			// Token: 0x06002918 RID: 10520 RVA: 0x001149E4 File Offset: 0x00112FE4
			private void _addRequest(UIElement e)
			{
				ContextLayoutManager.LayoutQueue.Request request = this._getNewRequest(e);
				if (request != null)
				{
					request.Next = this._head;
					if (this._head != null)
					{
						this._head.Prev = request;
					}
					this._head = request;
					this.setRequest(e, request);
				}
			}

			// Token: 0x06002919 RID: 10521 RVA: 0x00114A2C File Offset: 0x0011302C
			internal void Add(UIElement e)
			{
				if (this.getRequest(e) != null)
				{
					return;
				}
				if (e.CheckFlagsAnd(VisualFlags.IsLayoutSuspended))
				{
					return;
				}
				this.RemoveOrphans(e);
				UIElement uiparentWithinLayoutIsland = e.GetUIParentWithinLayoutIsland();
				if (uiparentWithinLayoutIsland != null && this.canRelyOnParentRecalc(uiparentWithinLayoutIsland))
				{
					return;
				}
				ContextLayoutManager contextLayoutManager = ContextLayoutManager.From(e.Dispatcher);
				if (contextLayoutManager._isDead)
				{
					return;
				}
				if (this._pocketSize > 8)
				{
					this._addRequest(e);
				}
				else
				{
					while (e != null)
					{
						UIElement uiparentWithinLayoutIsland2 = e.GetUIParentWithinLayoutIsland();
						this.invalidate(e);
						if (uiparentWithinLayoutIsland2 != null && uiparentWithinLayoutIsland2.Visibility != Visibility.Collapsed)
						{
							this.Remove(e);
						}
						else if (this.getRequest(e) == null)
						{
							this.RemoveOrphans(e);
							this._addRequest(e);
						}
						e = uiparentWithinLayoutIsland2;
					}
				}
				contextLayoutManager.NeedsRecalc();
			}

			// Token: 0x0600291A RID: 10522 RVA: 0x00114AD8 File Offset: 0x001130D8
			internal void Remove(UIElement e)
			{
				ContextLayoutManager.LayoutQueue.Request request = this.getRequest(e);
				if (request == null)
				{
					return;
				}
				this._removeRequest(request);
				this.setRequest(e, null);
			}

			// Token: 0x0600291B RID: 10523 RVA: 0x00114B00 File Offset: 0x00113100
			internal void RemoveOrphans(UIElement parent)
			{
				ContextLayoutManager.LayoutQueue.Request next;
				for (ContextLayoutManager.LayoutQueue.Request request = this._head; request != null; request = next)
				{
					UIElement target = request.Target;
					next = request.Next;
					ulong num = (ulong)parent.TreeLevel;
					if ((ulong)target.TreeLevel == num + 1UL && target.GetUIParentWithinLayoutIsland() == parent)
					{
						this._removeRequest(this.getRequest(target));
						this.setRequest(target, null);
					}
				}
			}

			// Token: 0x170007EB RID: 2027
			// (get) Token: 0x0600291C RID: 10524 RVA: 0x00114B5A File Offset: 0x0011315A
			internal bool IsEmpty
			{
				get
				{
					return this._head == null;
				}
			}

			// Token: 0x0600291D RID: 10525 RVA: 0x00114B68 File Offset: 0x00113168
			internal UIElement GetTopMost()
			{
				UIElement result = null;
				ulong num = ulong.MaxValue;
				for (ContextLayoutManager.LayoutQueue.Request request = this._head; request != null; request = request.Next)
				{
					ulong num2 = (ulong)request.Target.TreeLevel;
					if (num2 < num)
					{
						num = num2;
						result = request.Target;
					}
				}
				return result;
			}

			// Token: 0x0600291E RID: 10526 RVA: 0x00114BA8 File Offset: 0x001131A8
			private void _removeRequest(ContextLayoutManager.LayoutQueue.Request entry)
			{
				if (entry.Prev == null)
				{
					this._head = entry.Next;
				}
				else
				{
					entry.Prev.Next = entry.Next;
				}
				if (entry.Next != null)
				{
					entry.Next.Prev = entry.Prev;
				}
				this.ReuseRequest(entry);
			}

			// Token: 0x0600291F RID: 10527 RVA: 0x00114BFC File Offset: 0x001131FC
			private ContextLayoutManager.LayoutQueue.Request _getNewRequest(UIElement e)
			{
				ContextLayoutManager.LayoutQueue.Request request;
				if (this._pocket != null)
				{
					request = this._pocket;
					this._pocket = request.Next;
					this._pocketSize--;
					request.Next = (request.Prev = null);
				}
				else
				{
					ContextLayoutManager contextLayoutManager = ContextLayoutManager.From(e.Dispatcher);
					try
					{
						request = new ContextLayoutManager.LayoutQueue.Request();
					}
					catch (OutOfMemoryException)
					{
						if (contextLayoutManager != null)
						{
							contextLayoutManager.setForceLayout(e);
						}
						throw;
					}
				}
				request.Target = e;
				return request;
			}

			// Token: 0x06002920 RID: 10528 RVA: 0x00114C80 File Offset: 0x00113280
			private void ReuseRequest(ContextLayoutManager.LayoutQueue.Request r)
			{
				r.Target = null;
				if (this._pocketSize < 153)
				{
					r.Next = this._pocket;
					this._pocket = r;
					this._pocketSize++;
				}
			}

			// Token: 0x04001D05 RID: 7429
			private const int PocketCapacity = 153;

			// Token: 0x04001D06 RID: 7430
			private const int PocketReserve = 8;

			// Token: 0x04001D07 RID: 7431
			private ContextLayoutManager.LayoutQueue.Request _head;

			// Token: 0x04001D08 RID: 7432
			private ContextLayoutManager.LayoutQueue.Request _pocket;

			// Token: 0x04001D09 RID: 7433
			private int _pocketSize;

			// Token: 0x020003D4 RID: 980
			internal class Request
			{
				// Token: 0x04001D0A RID: 7434
				internal UIElement Target;

				// Token: 0x04001D0B RID: 7435
				internal ContextLayoutManager.LayoutQueue.Request Next;

				// Token: 0x04001D0C RID: 7436
				internal ContextLayoutManager.LayoutQueue.Request Prev;
			}
		}

		// Token: 0x02000455 RID: 1109
		internal class InternalMeasureQueue : ContextLayoutManager.LayoutQueue
		{
			// Token: 0x06002F45 RID: 12101 RVA: 0x0012A488 File Offset: 0x00128A88
			internal override void setRequest(UIElement e, ContextLayoutManager.LayoutQueue.Request r)
			{
				e.MeasureRequest = r;
			}

			// Token: 0x06002F46 RID: 12102 RVA: 0x0012A491 File Offset: 0x00128A91
			internal override ContextLayoutManager.LayoutQueue.Request getRequest(UIElement e)
			{
				return e.MeasureRequest;
			}

			// Token: 0x06002F47 RID: 12103 RVA: 0x0012A499 File Offset: 0x00128A99
			internal override bool canRelyOnParentRecalc(UIElement parent)
			{
				return !parent.IsMeasureValid && !parent.MeasureInProgress;
			}

			// Token: 0x06002F48 RID: 12104 RVA: 0x0012A4AE File Offset: 0x00128AAE
			internal override void invalidate(UIElement e)
			{
				e.InvalidateMeasureInternal();
			}
		}

		// Token: 0x02000456 RID: 1110
		internal class InternalArrangeQueue : ContextLayoutManager.LayoutQueue
		{
			// Token: 0x06002F4A RID: 12106 RVA: 0x0012A4BE File Offset: 0x00128ABE
			internal override void setRequest(UIElement e, ContextLayoutManager.LayoutQueue.Request r)
			{
				e.ArrangeRequest = r;
			}

			// Token: 0x06002F4B RID: 12107 RVA: 0x0012A4C7 File Offset: 0x00128AC7
			internal override ContextLayoutManager.LayoutQueue.Request getRequest(UIElement e)
			{
				return e.ArrangeRequest;
			}

			// Token: 0x06002F4C RID: 12108 RVA: 0x0012A4CF File Offset: 0x00128ACF
			internal override bool canRelyOnParentRecalc(UIElement parent)
			{
				return !parent.IsArrangeValid && !parent.ArrangeInProgress;
			}

			// Token: 0x06002F4D RID: 12109 RVA: 0x0012A4E4 File Offset: 0x00128AE4
			internal override void invalidate(UIElement e)
			{
				e.InvalidateArrangeInternal();
			}
		}
	}
}
