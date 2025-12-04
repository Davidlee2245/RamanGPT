using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Intellisense;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text.Adornments;

namespace dnSpy.Hex.Intellisense
{
	// Token: 0x02000367 RID: 871
	internal sealed class HexIntellisenseSessionStackImpl : HexIntellisenseSessionStack
	{
		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x06001E04 RID: 7684 RVA: 0x0007545D File Offset: 0x0007365D
		public override ReadOnlyObservableCollection<HexIntellisenseSession> Sessions { get; }

		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x06001E05 RID: 7685 RVA: 0x00075465 File Offset: 0x00073665
		public override HexIntellisenseSession TopSession
		{
			get
			{
				if (this.sessions.Count != 0)
				{
					return this.sessions[0];
				}
				return null;
			}
		}

		// Token: 0x06001E06 RID: 7686 RVA: 0x00075484 File Offset: 0x00073684
		public HexIntellisenseSessionStackImpl(WpfHexView wpfHexView)
		{
			if (wpfHexView == null)
			{
				throw new ArgumentNullException("wpfHexView");
			}
			this.wpfHexView = wpfHexView;
			this.sessions = new ObservableCollection<HexIntellisenseSession>();
			this.commandTargetFilter = new HexIntellisenseSessionStackImpl.CommandTargetFilter(this);
			this.sessionStates = new List<HexIntellisenseSessionStackImpl.SessionState>();
			this.clearOpacityTimer = new DispatcherTimer(DispatcherPriority.Background, wpfHexView.VisualElement.Dispatcher);
			this.clearOpacityTimer.Interval = TimeSpan.FromMilliseconds(250.0);
			this.clearOpacityTimer.Tick += this.ClearOpacityTimer_Tick;
			this.Sessions = new ReadOnlyObservableCollection<HexIntellisenseSession>(this.sessions);
			wpfHexView.Closed += this.WpfHexView_Closed;
			wpfHexView.VisualElement.KeyDown += this.VisualElement_KeyDown;
			wpfHexView.VisualElement.KeyUp += this.VisualElement_KeyUp;
		}

		// Token: 0x06001E07 RID: 7687 RVA: 0x00075567 File Offset: 0x00073767
		private void ClearOpacityTimer_Tick(object sender, EventArgs e)
		{
			this.clearOpacityTimer.Stop();
			if (this.wpfHexView.IsClosed)
			{
				return;
			}
			this.SetOpacity(0.3);
		}

		// Token: 0x06001E08 RID: 7688 RVA: 0x00075591 File Offset: 0x00073791
		private void VisualElement_KeyUp(object sender, KeyEventArgs e)
		{
			if (this.wpfHexView.IsClosed)
			{
				return;
			}
			if (this.clearOpacityTimer.IsEnabled)
			{
				this.StopClearOpacityTimer();
				return;
			}
			this.SetOpacity(1.0);
		}

		// Token: 0x06001E09 RID: 7689 RVA: 0x000755C4 File Offset: 0x000737C4
		private void VisualElement_KeyDown(object sender, KeyEventArgs e)
		{
			if (this.wpfHexView.IsClosed)
			{
				return;
			}
			Key key = (e.Key == Key.System) ? e.SystemKey : e.Key;
			if ((key == Key.LeftCtrl || key == Key.RightCtrl) && e.KeyboardDevice.Modifiers == ModifierKeys.Control)
			{
				if (!this.clearOpacityTimer.IsEnabled)
				{
					this.clearOpacityTimer.Start();
					return;
				}
			}
			else
			{
				this.StopClearOpacityTimer();
			}
		}

		// Token: 0x06001E0A RID: 7690 RVA: 0x00075637 File Offset: 0x00073837
		private void StopClearOpacityTimer()
		{
			if (!this.clearOpacityTimer.IsEnabled)
			{
				return;
			}
			this.clearOpacityTimer.Stop();
			this.SetOpacity(1.0);
		}

		// Token: 0x06001E0B RID: 7691 RVA: 0x00075664 File Offset: 0x00073864
		private void SetOpacity(double opacity)
		{
			bool newIsInClearOpacityMode = opacity != 1.0;
			if (this.isInClearOpacityMode == newIsInClearOpacityMode)
			{
				return;
			}
			this.isInClearOpacityMode = newIsInClearOpacityMode;
			HexIntellisenseSession[] array = this.sessions.ToArray<HexIntellisenseSession>();
			for (int i = 0; i < array.Length; i++)
			{
				IHexPopupIntellisensePresenter popupPresenter = array[i].Presenter as IHexPopupIntellisensePresenter;
				if (popupPresenter != null)
				{
					popupPresenter.Opacity = opacity;
				}
			}
		}

		// Token: 0x06001E0C RID: 7692 RVA: 0x000756C4 File Offset: 0x000738C4
		private bool ExecuteKeyboardCommand(IntellisenseKeyboardCommand command)
		{
			foreach (HexIntellisenseSession hexIntellisenseSession in this.sessions)
			{
				IIntellisenseCommandTarget intellisenseCommandTarget = hexIntellisenseSession.Presenter as IIntellisenseCommandTarget;
				if (intellisenseCommandTarget != null && intellisenseCommandTarget.ExecuteKeyboardCommand(command))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001E0D RID: 7693 RVA: 0x0007572C File Offset: 0x0007392C
		public override void PushSession(HexIntellisenseSession session)
		{
			if (this.wpfHexView.IsClosed)
			{
				throw new InvalidOperationException();
			}
			if (session == null)
			{
				throw new ArgumentNullException("session");
			}
			if (this.sessions.Contains(session))
			{
				throw new InvalidOperationException();
			}
			if (this.sessions.Count == 0)
			{
				this.commandTargetFilter.HookKeyboard();
			}
			this.sessions.Insert(0, session);
			session.Dismissed += this.Session_Dismissed;
			session.PresenterChanged += this.Session_PresenterChanged;
			this.PresenterUpdated(session);
		}

		// Token: 0x06001E0E RID: 7694 RVA: 0x000757BE File Offset: 0x000739BE
		public override HexIntellisenseSession PopSession()
		{
			if (this.wpfHexView.IsClosed)
			{
				throw new InvalidOperationException();
			}
			if (this.sessions.Count == 0)
			{
				return null;
			}
			HexIntellisenseSession result = this.sessions[0];
			this.RemoveSessionAt(0);
			return result;
		}

		// Token: 0x06001E0F RID: 7695 RVA: 0x000757F8 File Offset: 0x000739F8
		public override void MoveSessionToTop(HexIntellisenseSession session)
		{
			if (this.wpfHexView.IsClosed)
			{
				throw new InvalidOperationException();
			}
			if (session == null)
			{
				throw new ArgumentNullException("session");
			}
			int index = this.sessions.IndexOf(session);
			if (index < 0)
			{
				throw new InvalidOperationException();
			}
			if (index == 0)
			{
				return;
			}
			this.sessions.Move(index, 0);
		}

		// Token: 0x06001E10 RID: 7696 RVA: 0x0007584E File Offset: 0x00073A4E
		public override void CollapseAllSessions()
		{
			if (this.wpfHexView.IsClosed)
			{
				throw new InvalidOperationException();
			}
			this.CollapseAllSessionsCore();
		}

		// Token: 0x06001E11 RID: 7697 RVA: 0x0007586C File Offset: 0x00073A6C
		private void CollapseAllSessionsCore()
		{
			HexIntellisenseSession[] allSessions = this.sessions.ToArray<HexIntellisenseSession>();
			for (int i = allSessions.Length - 1; i >= 0; i--)
			{
				allSessions[i].Collapse();
			}
		}

		// Token: 0x06001E12 RID: 7698 RVA: 0x0007589D File Offset: 0x00073A9D
		private void Session_PresenterChanged(object sender, EventArgs e)
		{
			if (this.wpfHexView.IsClosed)
			{
				return;
			}
			this.PresenterUpdated((HexIntellisenseSession)sender);
		}

		// Token: 0x06001E13 RID: 7699 RVA: 0x000758BC File Offset: 0x00073ABC
		private int GetSessionStateIndex(HexIntellisenseSession session)
		{
			for (int i = 0; i < this.sessionStates.Count; i++)
			{
				if (this.sessionStates[i].Session == session)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001E14 RID: 7700 RVA: 0x000758F8 File Offset: 0x00073AF8
		private HexIntellisenseSessionStackImpl.SessionState GetSessionState(HexIntellisenseSession session)
		{
			int index = this.GetSessionStateIndex(session);
			if (index >= 0)
			{
				return this.sessionStates[index];
			}
			HexIntellisenseSessionStackImpl.SessionState sessionState = new HexIntellisenseSessionStackImpl.SessionState(session);
			this.sessionStates.Add(sessionState);
			return sessionState;
		}

		// Token: 0x06001E15 RID: 7701 RVA: 0x00075934 File Offset: 0x00073B34
		private HexIntellisenseSessionStackImpl.SessionState TryGetSessionState(HexSpaceReservationAgent agent)
		{
			foreach (HexIntellisenseSessionStackImpl.SessionState sessionState in this.sessionStates)
			{
				if (sessionState.SpaceReservationAgent == agent)
				{
					return sessionState;
				}
			}
			return null;
		}

		// Token: 0x06001E16 RID: 7702 RVA: 0x00075990 File Offset: 0x00073B90
		private HexIntellisenseSessionStackImpl.SessionState TryGetSessionState(IHexPopupIntellisensePresenter popupPresenter)
		{
			foreach (HexIntellisenseSessionStackImpl.SessionState sessionState in this.sessionStates)
			{
				if (sessionState.PopupIntellisensePresenter == popupPresenter)
				{
					return sessionState;
				}
			}
			return null;
		}

		// Token: 0x06001E17 RID: 7703 RVA: 0x000759EC File Offset: 0x00073BEC
		private void PresenterUpdated(HexIntellisenseSession session)
		{
			HexIntellisenseSessionStackImpl.SessionState sessionState = this.GetSessionState(session);
			if (sessionState.SpaceReservationAgent != null)
			{
				sessionState.SpaceReservationManager.RemoveAgent(sessionState.SpaceReservationAgent);
			}
			HexIntellisensePresenter presenter = session.Presenter;
			IHexPopupIntellisensePresenter popupPresenter = presenter as IHexPopupIntellisensePresenter;
			if (popupPresenter != null)
			{
				if (sessionState.SpaceReservationManager == null)
				{
					sessionState.SetSpaceReservationManager(this.wpfHexView.GetSpaceReservationManager(popupPresenter.SpaceReservationManagerName));
					sessionState.SpaceReservationManager.AgentChanged += this.SpaceReservationManager_AgentChanged;
				}
				this.UnregisterPopupIntellisensePresenterEvents(sessionState.PopupIntellisensePresenter);
				sessionState.PopupIntellisensePresenter = popupPresenter;
				this.RegisterPopupIntellisensePresenterEvents(sessionState.PopupIntellisensePresenter);
				HexBufferSpanSelection presentationSpan = popupPresenter.PresentationSpan;
				UIElement surfaceElement = popupPresenter.SurfaceElement;
				if (!presentationSpan.IsDefault && surfaceElement != null)
				{
					sessionState.SpaceReservationAgent = sessionState.SpaceReservationManager.CreatePopupAgent(presentationSpan, popupPresenter.PopupStyles, surfaceElement);
					sessionState.SpaceReservationManager.AddAgent(sessionState.SpaceReservationAgent);
					return;
				}
			}
			else
			{
				IHexCustomIntellisensePresenter customPresenter = presenter as IHexCustomIntellisensePresenter;
				if (customPresenter != null)
				{
					customPresenter.Render();
				}
			}
		}

		// Token: 0x06001E18 RID: 7704 RVA: 0x00075ADF File Offset: 0x00073CDF
		private void RegisterPopupIntellisensePresenterEvents(IHexPopupIntellisensePresenter popupPresenter)
		{
			if (popupPresenter != null)
			{
				popupPresenter.PopupStylesChanged += this.PopupIntellisensePresenter_PopupStylesChanged;
				popupPresenter.PresentationSpanChanged += this.PopupIntellisensePresenter_PresentationSpanChanged;
				popupPresenter.SurfaceElementChanged += this.PopupIntellisensePresenter_SurfaceElementChanged;
			}
		}

		// Token: 0x06001E19 RID: 7705 RVA: 0x00075B1A File Offset: 0x00073D1A
		private void UnregisterPopupIntellisensePresenterEvents(IHexPopupIntellisensePresenter popupPresenter)
		{
			if (popupPresenter != null)
			{
				popupPresenter.PopupStylesChanged -= this.PopupIntellisensePresenter_PopupStylesChanged;
				popupPresenter.PresentationSpanChanged -= this.PopupIntellisensePresenter_PresentationSpanChanged;
				popupPresenter.SurfaceElementChanged -= this.PopupIntellisensePresenter_SurfaceElementChanged;
			}
		}

		// Token: 0x06001E1A RID: 7706 RVA: 0x00075B55 File Offset: 0x00073D55
		private void PopupIntellisensePresenter_SurfaceElementChanged(object sender, EventArgs e)
		{
			this.PopupIntellisensePresenter_PropertyChanged((IHexPopupIntellisensePresenter)sender, "SurfaceElement");
		}

		// Token: 0x06001E1B RID: 7707 RVA: 0x00075B68 File Offset: 0x00073D68
		private void PopupIntellisensePresenter_PresentationSpanChanged(object sender, EventArgs e)
		{
			this.PopupIntellisensePresenter_PropertyChanged((IHexPopupIntellisensePresenter)sender, "PresentationSpan");
		}

		// Token: 0x06001E1C RID: 7708 RVA: 0x00075B7B File Offset: 0x00073D7B
		private void PopupIntellisensePresenter_PopupStylesChanged(object sender, ValueChangedEventArgs<PopupStyles> e)
		{
			this.PopupIntellisensePresenter_PropertyChanged((IHexPopupIntellisensePresenter)sender, "PopupStyles");
		}

		// Token: 0x06001E1D RID: 7709 RVA: 0x00075B90 File Offset: 0x00073D90
		private void PopupIntellisensePresenter_PropertyChanged(IHexPopupIntellisensePresenter popupPresenter, string propertyName)
		{
			if (this.wpfHexView.IsClosed)
			{
				this.UnregisterPopupIntellisensePresenterEvents(popupPresenter);
				return;
			}
			HexIntellisenseSessionStackImpl.SessionState sessionState = this.TryGetSessionState(popupPresenter);
			if (sessionState == null)
			{
				return;
			}
			if (!(propertyName == "PresentationSpan") && !(propertyName == "PopupStyles"))
			{
				if (propertyName == "SurfaceElement")
				{
					this.PresenterUpdated(popupPresenter.Session);
				}
				return;
			}
			HexBufferSpanSelection presentationSpan = popupPresenter.PresentationSpan;
			if (presentationSpan.IsDefault || sessionState.SpaceReservationAgent == null)
			{
				this.PresenterUpdated(popupPresenter.Session);
				return;
			}
			sessionState.SpaceReservationManager.UpdatePopupAgent(sessionState.SpaceReservationAgent, presentationSpan, popupPresenter.PopupStyles);
		}

		// Token: 0x06001E1E RID: 7710 RVA: 0x00075C30 File Offset: 0x00073E30
		private void SpaceReservationManager_AgentChanged(object sender, HexSpaceReservationAgentChangedEventArgs e)
		{
			if (this.wpfHexView.IsClosed)
			{
				return;
			}
			HexIntellisenseSessionStackImpl.SessionState sessionState = this.TryGetSessionState(e.OldAgent);
			if (sessionState != null)
			{
				sessionState.SpaceReservationAgent = null;
				sessionState.Session.Dismiss();
			}
		}

		// Token: 0x06001E1F RID: 7711 RVA: 0x00075C70 File Offset: 0x00073E70
		private void Session_Dismissed(object sender, EventArgs e)
		{
			HexIntellisenseSession session = sender as HexIntellisenseSession;
			if (session == null)
			{
				return;
			}
			int index = this.sessions.IndexOf(session);
			if (index < 0)
			{
				return;
			}
			this.RemoveSessionAt(index);
		}

		// Token: 0x06001E20 RID: 7712 RVA: 0x00075CA4 File Offset: 0x00073EA4
		private void RemoveSessionAt(int index)
		{
			HexIntellisenseSession session = this.sessions[index];
			this.sessions.RemoveAt(index);
			session.Dismissed -= this.Session_Dismissed;
			session.PresenterChanged -= this.Session_PresenterChanged;
			HexIntellisenseSessionStackImpl.SessionState sessionState = this.GetSessionState(session);
			if (sessionState.SpaceReservationAgent != null)
			{
				sessionState.SpaceReservationManager.RemoveAgent(sessionState.SpaceReservationAgent);
			}
			if (sessionState.SpaceReservationManager != null)
			{
				sessionState.SpaceReservationManager.AgentChanged -= this.SpaceReservationManager_AgentChanged;
			}
			this.UnregisterPopupIntellisensePresenterEvents(sessionState.PopupIntellisensePresenter);
			this.sessionStates.Remove(sessionState);
			if (this.sessions.Count == 0)
			{
				this.commandTargetFilter.UnhookKeyboard();
			}
		}

		// Token: 0x06001E21 RID: 7713 RVA: 0x00075D60 File Offset: 0x00073F60
		private void WpfHexView_Closed(object sender, EventArgs e)
		{
			this.clearOpacityTimer.Stop();
			this.CollapseAllSessionsCore();
			while (this.sessions.Count > 0)
			{
				this.RemoveSessionAt(this.sessions.Count - 1);
			}
			this.commandTargetFilter.Destroy();
			this.wpfHexView.Closed -= this.WpfHexView_Closed;
			this.wpfHexView.VisualElement.KeyDown -= this.VisualElement_KeyDown;
			this.wpfHexView.VisualElement.KeyUp -= this.VisualElement_KeyUp;
		}

		// Token: 0x04000AEC RID: 2796
		private readonly WpfHexView wpfHexView;

		// Token: 0x04000AED RID: 2797
		private readonly ObservableCollection<HexIntellisenseSession> sessions;

		// Token: 0x04000AEE RID: 2798
		private readonly HexIntellisenseSessionStackImpl.CommandTargetFilter commandTargetFilter;

		// Token: 0x04000AEF RID: 2799
		private readonly List<HexIntellisenseSessionStackImpl.SessionState> sessionStates;

		// Token: 0x04000AF0 RID: 2800
		private readonly DispatcherTimer clearOpacityTimer;

		// Token: 0x04000AF1 RID: 2801
		private const double clearOpacityIntervalMilliSecs = 250.0;

		// Token: 0x04000AF2 RID: 2802
		private bool isInClearOpacityMode;

		// Token: 0x02000A34 RID: 2612
		private sealed class CommandTargetFilter : ICommandTargetFilter, ICommandTarget, IDisposable
		{
			// Token: 0x06004247 RID: 16967 RVA: 0x000F840B File Offset: 0x000F660B
			public CommandTargetFilter(HexIntellisenseSessionStackImpl owner)
			{
				this.owner = owner;
				this.wpfHexView = owner.wpfHexView;
			}

			// Token: 0x06004248 RID: 16968 RVA: 0x000F8426 File Offset: 0x000F6626
			public void HookKeyboard()
			{
				if (this.hasHookedKeyboard)
				{
					return;
				}
				if (this.wpfHexView == null)
				{
					return;
				}
				this.wpfHexView.CommandTarget.AddFilter(this, 46000.0);
				this.hasHookedKeyboard = true;
			}

			// Token: 0x06004249 RID: 16969 RVA: 0x000F845B File Offset: 0x000F665B
			public void UnhookKeyboard()
			{
				if (!this.hasHookedKeyboard)
				{
					return;
				}
				if (this.wpfHexView == null)
				{
					return;
				}
				this.wpfHexView.CommandTarget.RemoveFilter(this);
				this.hasHookedKeyboard = false;
			}

			// Token: 0x0600424A RID: 16970 RVA: 0x000F8488 File Offset: 0x000F6688
			public CommandTargetStatus CanExecute(Guid group, int cmdId)
			{
				if (group == CommandConstants.HexEditorGroup && HexIntellisenseSessionStackImpl.CommandTargetFilter.TryGetIntellisenseKeyboardCommand((HexEditorIds)cmdId) != null)
				{
					return CommandTargetStatus.Handled;
				}
				return CommandTargetStatus.NotHandled;
			}

			// Token: 0x0600424B RID: 16971 RVA: 0x000F84B8 File Offset: 0x000F66B8
			public CommandTargetStatus Execute(Guid group, int cmdId, object args)
			{
				object result = null;
				return this.Execute(group, cmdId, args, ref result);
			}

			// Token: 0x0600424C RID: 16972 RVA: 0x000F84D4 File Offset: 0x000F66D4
			public CommandTargetStatus Execute(Guid group, int cmdId, object args, ref object result)
			{
				if (group == CommandConstants.HexEditorGroup)
				{
					IntellisenseKeyboardCommand? command = HexIntellisenseSessionStackImpl.CommandTargetFilter.TryGetIntellisenseKeyboardCommand((HexEditorIds)cmdId);
					if (command != null && this.owner.ExecuteKeyboardCommand(command.Value))
					{
						return CommandTargetStatus.Handled;
					}
				}
				return CommandTargetStatus.NotHandled;
			}

			// Token: 0x0600424D RID: 16973 RVA: 0x000F8518 File Offset: 0x000F6718
			private static IntellisenseKeyboardCommand? TryGetIntellisenseKeyboardCommand(HexEditorIds cmdId)
			{
				if (cmdId <= HexEditorIds.DOWN)
				{
					if (cmdId == HexEditorIds.RETURN)
					{
						return new IntellisenseKeyboardCommand?(IntellisenseKeyboardCommand.Enter);
					}
					if (cmdId == HexEditorIds.UP)
					{
						return new IntellisenseKeyboardCommand?(IntellisenseKeyboardCommand.Up);
					}
					if (cmdId == HexEditorIds.DOWN)
					{
						return new IntellisenseKeyboardCommand?(IntellisenseKeyboardCommand.Down);
					}
				}
				else if (cmdId <= HexEditorIds.CANCEL)
				{
					switch (cmdId)
					{
					case HexEditorIds.BOL:
						return new IntellisenseKeyboardCommand?(IntellisenseKeyboardCommand.Home);
					case HexEditorIds.BOL_EXT:
					case HexEditorIds.EOL_EXT:
					case HexEditorIds.PAGEUP_EXT:
					case HexEditorIds.PAGEDN_EXT:
					case HexEditorIds.TOPLINE_EXT:
						break;
					case HexEditorIds.EOL:
						return new IntellisenseKeyboardCommand?(IntellisenseKeyboardCommand.End);
					case HexEditorIds.PAGEUP:
						return new IntellisenseKeyboardCommand?(IntellisenseKeyboardCommand.PageUp);
					case HexEditorIds.PAGEDN:
						return new IntellisenseKeyboardCommand?(IntellisenseKeyboardCommand.PageDown);
					case HexEditorIds.TOPLINE:
						return new IntellisenseKeyboardCommand?(IntellisenseKeyboardCommand.TopLine);
					case HexEditorIds.BOTTOMLINE:
						return new IntellisenseKeyboardCommand?(IntellisenseKeyboardCommand.BottomLine);
					default:
						if (cmdId == HexEditorIds.CANCEL)
						{
							return new IntellisenseKeyboardCommand?(IntellisenseKeyboardCommand.Escape);
						}
						break;
					}
				}
				else
				{
					if (cmdId == HexEditorIds.DECREASEFILTER)
					{
						return new IntellisenseKeyboardCommand?(IntellisenseKeyboardCommand.DecreaseFilterLevel);
					}
					if (cmdId == HexEditorIds.INCREASEFILTER)
					{
						return new IntellisenseKeyboardCommand?(IntellisenseKeyboardCommand.IncreaseFilterLevel);
					}
				}
				return null;
			}

			// Token: 0x0600424E RID: 16974 RVA: 0x000F85ED File Offset: 0x000F67ED
			public void SetNextCommandTarget(ICommandTarget commandTarget)
			{
			}

			// Token: 0x0600424F RID: 16975 RVA: 0x000F85EF File Offset: 0x000F67EF
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06004250 RID: 16976 RVA: 0x000F85F1 File Offset: 0x000F67F1
			public void Destroy()
			{
				this.UnhookKeyboard();
			}

			// Token: 0x04001CAA RID: 7338
			private readonly HexIntellisenseSessionStackImpl owner;

			// Token: 0x04001CAB RID: 7339
			private readonly WpfHexView wpfHexView;

			// Token: 0x04001CAC RID: 7340
			private bool hasHookedKeyboard;
		}

		// Token: 0x02000A35 RID: 2613
		private sealed class SessionState
		{
			// Token: 0x1700114F RID: 4431
			// (get) Token: 0x06004251 RID: 16977 RVA: 0x000F85F9 File Offset: 0x000F67F9
			public HexIntellisenseSession Session { get; }

			// Token: 0x17001150 RID: 4432
			// (get) Token: 0x06004252 RID: 16978 RVA: 0x000F8601 File Offset: 0x000F6801
			// (set) Token: 0x06004253 RID: 16979 RVA: 0x000F8609 File Offset: 0x000F6809
			public HexSpaceReservationManager SpaceReservationManager { get; private set; }

			// Token: 0x17001151 RID: 4433
			// (get) Token: 0x06004254 RID: 16980 RVA: 0x000F8612 File Offset: 0x000F6812
			// (set) Token: 0x06004255 RID: 16981 RVA: 0x000F861A File Offset: 0x000F681A
			public IHexPopupIntellisensePresenter PopupIntellisensePresenter { get; set; }

			// Token: 0x06004256 RID: 16982 RVA: 0x000F8623 File Offset: 0x000F6823
			public SessionState(HexIntellisenseSession session)
			{
				this.Session = session;
			}

			// Token: 0x06004257 RID: 16983 RVA: 0x000F8632 File Offset: 0x000F6832
			public void SetSpaceReservationManager(HexSpaceReservationManager manager)
			{
				if (this.SpaceReservationManager != null)
				{
					throw new InvalidOperationException();
				}
				if (manager == null)
				{
					throw new ArgumentNullException("manager");
				}
				this.SpaceReservationManager = manager;
			}

			// Token: 0x04001CAF RID: 7343
			public HexSpaceReservationAgent SpaceReservationAgent;
		}
	}
}
