using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Adornments;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002EB RID: 747
	internal sealed class IntellisenseSessionStack : IIntellisenseSessionStack
	{
		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x06001988 RID: 6536 RVA: 0x00064B1D File Offset: 0x00062D1D
		public ReadOnlyObservableCollection<IIntellisenseSession> Sessions { get; }

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x06001989 RID: 6537 RVA: 0x00064B25 File Offset: 0x00062D25
		public IIntellisenseSession TopSession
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

		// Token: 0x0600198A RID: 6538 RVA: 0x00064B44 File Offset: 0x00062D44
		public IntellisenseSessionStack(IWpfTextView wpfTextView)
		{
			if (wpfTextView == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			this.wpfTextView = wpfTextView;
			this.sessions = new ObservableCollection<IIntellisenseSession>();
			this.commandTargetFilter = new IntellisenseSessionStack.CommandTargetFilter(this);
			this.sessionStates = new List<IntellisenseSessionStack.SessionState>();
			this.clearOpacityTimer = new DispatcherTimer(DispatcherPriority.Background, wpfTextView.VisualElement.Dispatcher);
			this.clearOpacityTimer.Interval = TimeSpan.FromMilliseconds(250.0);
			this.clearOpacityTimer.Tick += this.ClearOpacityTimer_Tick;
			this.Sessions = new ReadOnlyObservableCollection<IIntellisenseSession>(this.sessions);
			wpfTextView.Closed += this.WpfTextView_Closed;
			wpfTextView.VisualElement.KeyDown += this.VisualElement_KeyDown;
			wpfTextView.VisualElement.KeyUp += this.VisualElement_KeyUp;
		}

		// Token: 0x0600198B RID: 6539 RVA: 0x00064C27 File Offset: 0x00062E27
		private void ClearOpacityTimer_Tick(object sender, EventArgs e)
		{
			this.clearOpacityTimer.Stop();
			if (this.wpfTextView.IsClosed)
			{
				return;
			}
			this.SetOpacity(0.3);
		}

		// Token: 0x0600198C RID: 6540 RVA: 0x00064C51 File Offset: 0x00062E51
		private void VisualElement_KeyUp(object sender, KeyEventArgs e)
		{
			if (this.wpfTextView.IsClosed)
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

		// Token: 0x0600198D RID: 6541 RVA: 0x00064C84 File Offset: 0x00062E84
		private void VisualElement_KeyDown(object sender, KeyEventArgs e)
		{
			if (this.wpfTextView.IsClosed)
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

		// Token: 0x0600198E RID: 6542 RVA: 0x00064CF7 File Offset: 0x00062EF7
		private void StopClearOpacityTimer()
		{
			if (!this.clearOpacityTimer.IsEnabled)
			{
				return;
			}
			this.clearOpacityTimer.Stop();
			this.SetOpacity(1.0);
		}

		// Token: 0x0600198F RID: 6543 RVA: 0x00064D24 File Offset: 0x00062F24
		private void SetOpacity(double opacity)
		{
			bool newIsInClearOpacityMode = opacity != 1.0;
			if (this.isInClearOpacityMode == newIsInClearOpacityMode)
			{
				return;
			}
			this.isInClearOpacityMode = newIsInClearOpacityMode;
			IIntellisenseSession[] array = this.sessions.ToArray<IIntellisenseSession>();
			for (int i = 0; i < array.Length; i++)
			{
				IPopupIntellisensePresenter popupPresenter = array[i].Presenter as IPopupIntellisensePresenter;
				if (popupPresenter != null)
				{
					popupPresenter.Opacity = opacity;
				}
			}
		}

		// Token: 0x06001990 RID: 6544 RVA: 0x00064D84 File Offset: 0x00062F84
		private bool ExecuteKeyboardCommand(IntellisenseKeyboardCommand command)
		{
			foreach (IIntellisenseSession intellisenseSession in this.sessions)
			{
				IIntellisenseCommandTarget intellisenseCommandTarget = intellisenseSession.Presenter as IIntellisenseCommandTarget;
				if (intellisenseCommandTarget != null && intellisenseCommandTarget.ExecuteKeyboardCommand(command))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001991 RID: 6545 RVA: 0x00064DEC File Offset: 0x00062FEC
		public void PushSession(IIntellisenseSession session)
		{
			if (this.wpfTextView.IsClosed)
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

		// Token: 0x06001992 RID: 6546 RVA: 0x00064E7E File Offset: 0x0006307E
		public IIntellisenseSession PopSession()
		{
			if (this.wpfTextView.IsClosed)
			{
				throw new InvalidOperationException();
			}
			if (this.sessions.Count == 0)
			{
				return null;
			}
			IIntellisenseSession result = this.sessions[0];
			this.RemoveSessionAt(0);
			return result;
		}

		// Token: 0x06001993 RID: 6547 RVA: 0x00064EB8 File Offset: 0x000630B8
		public void MoveSessionToTop(IIntellisenseSession session)
		{
			if (this.wpfTextView.IsClosed)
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

		// Token: 0x06001994 RID: 6548 RVA: 0x00064F0E File Offset: 0x0006310E
		public void CollapseAllSessions()
		{
			if (this.wpfTextView.IsClosed)
			{
				throw new InvalidOperationException();
			}
			this.CollapseAllSessionsCore();
		}

		// Token: 0x06001995 RID: 6549 RVA: 0x00064F2C File Offset: 0x0006312C
		private void CollapseAllSessionsCore()
		{
			IIntellisenseSession[] allSessions = this.sessions.ToArray<IIntellisenseSession>();
			for (int i = allSessions.Length - 1; i >= 0; i--)
			{
				allSessions[i].Collapse();
			}
		}

		// Token: 0x06001996 RID: 6550 RVA: 0x00064F5D File Offset: 0x0006315D
		private void Session_PresenterChanged(object sender, EventArgs e)
		{
			if (this.wpfTextView.IsClosed)
			{
				return;
			}
			this.PresenterUpdated((IIntellisenseSession)sender);
		}

		// Token: 0x06001997 RID: 6551 RVA: 0x00064F7C File Offset: 0x0006317C
		private int GetSessionStateIndex(IIntellisenseSession session)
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

		// Token: 0x06001998 RID: 6552 RVA: 0x00064FB8 File Offset: 0x000631B8
		private IntellisenseSessionStack.SessionState GetSessionState(IIntellisenseSession session)
		{
			int index = this.GetSessionStateIndex(session);
			if (index >= 0)
			{
				return this.sessionStates[index];
			}
			IntellisenseSessionStack.SessionState sessionState = new IntellisenseSessionStack.SessionState(session);
			this.sessionStates.Add(sessionState);
			return sessionState;
		}

		// Token: 0x06001999 RID: 6553 RVA: 0x00064FF4 File Offset: 0x000631F4
		private IntellisenseSessionStack.SessionState TryGetSessionState(ISpaceReservationAgent agent)
		{
			foreach (IntellisenseSessionStack.SessionState sessionState in this.sessionStates)
			{
				if (sessionState.SpaceReservationAgent == agent)
				{
					return sessionState;
				}
			}
			return null;
		}

		// Token: 0x0600199A RID: 6554 RVA: 0x00065050 File Offset: 0x00063250
		private IntellisenseSessionStack.SessionState TryGetSessionState(IPopupIntellisensePresenter popupPresenter)
		{
			foreach (IntellisenseSessionStack.SessionState sessionState in this.sessionStates)
			{
				if (sessionState.PopupIntellisensePresenter == popupPresenter)
				{
					return sessionState;
				}
			}
			return null;
		}

		// Token: 0x0600199B RID: 6555 RVA: 0x000650AC File Offset: 0x000632AC
		private void PresenterUpdated(IIntellisenseSession session)
		{
			IntellisenseSessionStack.SessionState sessionState = this.GetSessionState(session);
			if (sessionState.SpaceReservationAgent != null)
			{
				sessionState.SpaceReservationManager.RemoveAgent(sessionState.SpaceReservationAgent);
			}
			IIntellisensePresenter presenter = session.Presenter;
			IPopupIntellisensePresenter popupPresenter = presenter as IPopupIntellisensePresenter;
			if (popupPresenter != null)
			{
				if (sessionState.SpaceReservationManager == null)
				{
					sessionState.SetSpaceReservationManager(this.wpfTextView.GetSpaceReservationManager(popupPresenter.SpaceReservationManagerName));
					sessionState.SpaceReservationManager.AgentChanged += this.SpaceReservationManager_AgentChanged;
				}
				this.UnregisterPopupIntellisensePresenterEvents(sessionState.PopupIntellisensePresenter);
				sessionState.PopupIntellisensePresenter = popupPresenter;
				this.RegisterPopupIntellisensePresenterEvents(sessionState.PopupIntellisensePresenter);
				ITrackingSpan presentationSpan = popupPresenter.PresentationSpan;
				UIElement surfaceElement = popupPresenter.SurfaceElement;
				if (presentationSpan != null && surfaceElement != null)
				{
					sessionState.SpaceReservationAgent = sessionState.SpaceReservationManager.CreatePopupAgent(presentationSpan, popupPresenter.PopupStyles, surfaceElement);
					sessionState.SpaceReservationManager.AddAgent(sessionState.SpaceReservationAgent);
					return;
				}
			}
			else
			{
				ICustomIntellisensePresenter customPresenter = presenter as ICustomIntellisensePresenter;
				if (customPresenter != null)
				{
					customPresenter.Render();
				}
			}
		}

		// Token: 0x0600199C RID: 6556 RVA: 0x00065199 File Offset: 0x00063399
		private void RegisterPopupIntellisensePresenterEvents(IPopupIntellisensePresenter popupPresenter)
		{
			if (popupPresenter != null)
			{
				popupPresenter.PopupStylesChanged += this.PopupIntellisensePresenter_PopupStylesChanged;
				popupPresenter.PresentationSpanChanged += this.PopupIntellisensePresenter_PresentationSpanChanged;
				popupPresenter.SurfaceElementChanged += this.PopupIntellisensePresenter_SurfaceElementChanged;
			}
		}

		// Token: 0x0600199D RID: 6557 RVA: 0x000651D4 File Offset: 0x000633D4
		private void UnregisterPopupIntellisensePresenterEvents(IPopupIntellisensePresenter popupPresenter)
		{
			if (popupPresenter != null)
			{
				popupPresenter.PopupStylesChanged -= this.PopupIntellisensePresenter_PopupStylesChanged;
				popupPresenter.PresentationSpanChanged -= this.PopupIntellisensePresenter_PresentationSpanChanged;
				popupPresenter.SurfaceElementChanged -= this.PopupIntellisensePresenter_SurfaceElementChanged;
			}
		}

		// Token: 0x0600199E RID: 6558 RVA: 0x0006520F File Offset: 0x0006340F
		private void PopupIntellisensePresenter_SurfaceElementChanged(object sender, EventArgs e)
		{
			this.PopupIntellisensePresenter_PropertyChanged((IPopupIntellisensePresenter)sender, "SurfaceElement");
		}

		// Token: 0x0600199F RID: 6559 RVA: 0x00065222 File Offset: 0x00063422
		private void PopupIntellisensePresenter_PresentationSpanChanged(object sender, EventArgs e)
		{
			this.PopupIntellisensePresenter_PropertyChanged((IPopupIntellisensePresenter)sender, "PresentationSpan");
		}

		// Token: 0x060019A0 RID: 6560 RVA: 0x00065235 File Offset: 0x00063435
		private void PopupIntellisensePresenter_PopupStylesChanged(object sender, ValueChangedEventArgs<PopupStyles> e)
		{
			this.PopupIntellisensePresenter_PropertyChanged((IPopupIntellisensePresenter)sender, "PopupStyles");
		}

		// Token: 0x060019A1 RID: 6561 RVA: 0x00065248 File Offset: 0x00063448
		private void PopupIntellisensePresenter_PropertyChanged(IPopupIntellisensePresenter popupPresenter, string propertyName)
		{
			if (this.wpfTextView.IsClosed)
			{
				this.UnregisterPopupIntellisensePresenterEvents(popupPresenter);
				return;
			}
			IntellisenseSessionStack.SessionState sessionState = this.TryGetSessionState(popupPresenter);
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
			ITrackingSpan presentationSpan = popupPresenter.PresentationSpan;
			if (presentationSpan == null || sessionState.SpaceReservationAgent == null)
			{
				this.PresenterUpdated(popupPresenter.Session);
				return;
			}
			sessionState.SpaceReservationManager.UpdatePopupAgent(sessionState.SpaceReservationAgent, presentationSpan, popupPresenter.PopupStyles);
		}

		// Token: 0x060019A2 RID: 6562 RVA: 0x000652E4 File Offset: 0x000634E4
		private void SpaceReservationManager_AgentChanged(object sender, SpaceReservationAgentChangedEventArgs e)
		{
			if (this.wpfTextView.IsClosed)
			{
				return;
			}
			IntellisenseSessionStack.SessionState sessionState = this.TryGetSessionState(e.OldAgent);
			if (sessionState != null)
			{
				sessionState.SpaceReservationAgent = null;
				sessionState.Session.Dismiss();
			}
		}

		// Token: 0x060019A3 RID: 6563 RVA: 0x00065324 File Offset: 0x00063524
		private void Session_Dismissed(object sender, EventArgs e)
		{
			IIntellisenseSession session = sender as IIntellisenseSession;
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

		// Token: 0x060019A4 RID: 6564 RVA: 0x00065358 File Offset: 0x00063558
		private void RemoveSessionAt(int index)
		{
			IIntellisenseSession session = this.sessions[index];
			this.sessions.RemoveAt(index);
			session.Dismissed -= this.Session_Dismissed;
			session.PresenterChanged -= this.Session_PresenterChanged;
			IntellisenseSessionStack.SessionState sessionState = this.GetSessionState(session);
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

		// Token: 0x060019A5 RID: 6565 RVA: 0x00065414 File Offset: 0x00063614
		private void WpfTextView_Closed(object sender, EventArgs e)
		{
			this.clearOpacityTimer.Stop();
			this.CollapseAllSessionsCore();
			while (this.sessions.Count > 0)
			{
				this.RemoveSessionAt(this.sessions.Count - 1);
			}
			this.commandTargetFilter.Destroy();
			this.wpfTextView.Closed -= this.WpfTextView_Closed;
			this.wpfTextView.VisualElement.KeyDown -= this.VisualElement_KeyDown;
			this.wpfTextView.VisualElement.KeyUp -= this.VisualElement_KeyUp;
		}

		// Token: 0x040009A1 RID: 2465
		private readonly IWpfTextView wpfTextView;

		// Token: 0x040009A2 RID: 2466
		private readonly ObservableCollection<IIntellisenseSession> sessions;

		// Token: 0x040009A3 RID: 2467
		private readonly IntellisenseSessionStack.CommandTargetFilter commandTargetFilter;

		// Token: 0x040009A4 RID: 2468
		private readonly List<IntellisenseSessionStack.SessionState> sessionStates;

		// Token: 0x040009A5 RID: 2469
		private readonly DispatcherTimer clearOpacityTimer;

		// Token: 0x040009A6 RID: 2470
		private const double clearOpacityIntervalMilliSecs = 250.0;

		// Token: 0x040009A7 RID: 2471
		private bool isInClearOpacityMode;

		// Token: 0x02000A05 RID: 2565
		private sealed class CommandTargetFilter : ICommandTargetFilter, ICommandTarget, IDisposable
		{
			// Token: 0x06004112 RID: 16658 RVA: 0x000F2A05 File Offset: 0x000F0C05
			public CommandTargetFilter(IntellisenseSessionStack owner)
			{
				this.owner = owner;
				this.wpfTextView = (owner.wpfTextView as IDsWpfTextView);
			}

			// Token: 0x06004113 RID: 16659 RVA: 0x000F2A25 File Offset: 0x000F0C25
			public void HookKeyboard()
			{
				if (this.hasHookedKeyboard)
				{
					return;
				}
				if (this.wpfTextView == null)
				{
					return;
				}
				this.wpfTextView.CommandTarget.AddFilter(this, 46000.0);
				this.hasHookedKeyboard = true;
			}

			// Token: 0x06004114 RID: 16660 RVA: 0x000F2A5A File Offset: 0x000F0C5A
			public void UnhookKeyboard()
			{
				if (!this.hasHookedKeyboard)
				{
					return;
				}
				if (this.wpfTextView == null)
				{
					return;
				}
				this.wpfTextView.CommandTarget.RemoveFilter(this);
				this.hasHookedKeyboard = false;
			}

			// Token: 0x06004115 RID: 16661 RVA: 0x000F2A88 File Offset: 0x000F0C88
			public CommandTargetStatus CanExecute(Guid group, int cmdId)
			{
				if (group == CommandConstants.TextEditorGroup && IntellisenseSessionStack.CommandTargetFilter.TryGetIntellisenseKeyboardCommand((TextEditorIds)cmdId) != null)
				{
					return CommandTargetStatus.Handled;
				}
				return CommandTargetStatus.NotHandled;
			}

			// Token: 0x06004116 RID: 16662 RVA: 0x000F2AB8 File Offset: 0x000F0CB8
			public CommandTargetStatus Execute(Guid group, int cmdId, object args)
			{
				object result = null;
				return this.Execute(group, cmdId, args, ref result);
			}

			// Token: 0x06004117 RID: 16663 RVA: 0x000F2AD4 File Offset: 0x000F0CD4
			public CommandTargetStatus Execute(Guid group, int cmdId, object args, ref object result)
			{
				if (group == CommandConstants.TextEditorGroup)
				{
					IntellisenseKeyboardCommand? command = IntellisenseSessionStack.CommandTargetFilter.TryGetIntellisenseKeyboardCommand((TextEditorIds)cmdId);
					if (command != null && this.owner.ExecuteKeyboardCommand(command.Value))
					{
						return CommandTargetStatus.Handled;
					}
				}
				return CommandTargetStatus.NotHandled;
			}

			// Token: 0x06004118 RID: 16664 RVA: 0x000F2B18 File Offset: 0x000F0D18
			private static IntellisenseKeyboardCommand? TryGetIntellisenseKeyboardCommand(TextEditorIds cmdId)
			{
				if (cmdId <= TextEditorIds.BOL)
				{
					if (cmdId <= TextEditorIds.UP)
					{
						if (cmdId == TextEditorIds.RETURN)
						{
							return new IntellisenseKeyboardCommand?(IntellisenseKeyboardCommand.Enter);
						}
						if (cmdId == TextEditorIds.UP)
						{
							return new IntellisenseKeyboardCommand?(IntellisenseKeyboardCommand.Up);
						}
					}
					else
					{
						if (cmdId == TextEditorIds.DOWN)
						{
							return new IntellisenseKeyboardCommand?(IntellisenseKeyboardCommand.Down);
						}
						if (cmdId == TextEditorIds.BOL)
						{
							return new IntellisenseKeyboardCommand?(IntellisenseKeyboardCommand.Home);
						}
					}
				}
				else if (cmdId <= TextEditorIds.BOTTOMLINE)
				{
					if (cmdId == TextEditorIds.EOL)
					{
						return new IntellisenseKeyboardCommand?(IntellisenseKeyboardCommand.End);
					}
					switch (cmdId)
					{
					case TextEditorIds.PAGEUP:
						return new IntellisenseKeyboardCommand?(IntellisenseKeyboardCommand.PageUp);
					case TextEditorIds.PAGEDN:
						return new IntellisenseKeyboardCommand?(IntellisenseKeyboardCommand.PageDown);
					case TextEditorIds.TOPLINE:
						return new IntellisenseKeyboardCommand?(IntellisenseKeyboardCommand.TopLine);
					case TextEditorIds.BOTTOMLINE:
						return new IntellisenseKeyboardCommand?(IntellisenseKeyboardCommand.BottomLine);
					}
				}
				else
				{
					if (cmdId == TextEditorIds.CANCEL)
					{
						return new IntellisenseKeyboardCommand?(IntellisenseKeyboardCommand.Escape);
					}
					if (cmdId == TextEditorIds.DECREASEFILTER)
					{
						return new IntellisenseKeyboardCommand?(IntellisenseKeyboardCommand.DecreaseFilterLevel);
					}
					if (cmdId == TextEditorIds.INCREASEFILTER)
					{
						return new IntellisenseKeyboardCommand?(IntellisenseKeyboardCommand.IncreaseFilterLevel);
					}
				}
				return null;
			}

			// Token: 0x06004119 RID: 16665 RVA: 0x000F2BF1 File Offset: 0x000F0DF1
			public void SetNextCommandTarget(ICommandTarget commandTarget)
			{
			}

			// Token: 0x0600411A RID: 16666 RVA: 0x000F2BF3 File Offset: 0x000F0DF3
			void IDisposable.Dispose()
			{
			}

			// Token: 0x0600411B RID: 16667 RVA: 0x000F2BF5 File Offset: 0x000F0DF5
			public void Destroy()
			{
				this.UnhookKeyboard();
			}

			// Token: 0x04001B5E RID: 7006
			private readonly IntellisenseSessionStack owner;

			// Token: 0x04001B5F RID: 7007
			private readonly IDsWpfTextView wpfTextView;

			// Token: 0x04001B60 RID: 7008
			private bool hasHookedKeyboard;
		}

		// Token: 0x02000A06 RID: 2566
		private sealed class SessionState
		{
			// Token: 0x1700111A RID: 4378
			// (get) Token: 0x0600411C RID: 16668 RVA: 0x000F2BFD File Offset: 0x000F0DFD
			public IIntellisenseSession Session { get; }

			// Token: 0x1700111B RID: 4379
			// (get) Token: 0x0600411D RID: 16669 RVA: 0x000F2C05 File Offset: 0x000F0E05
			// (set) Token: 0x0600411E RID: 16670 RVA: 0x000F2C0D File Offset: 0x000F0E0D
			public ISpaceReservationManager SpaceReservationManager { get; private set; }

			// Token: 0x1700111C RID: 4380
			// (get) Token: 0x0600411F RID: 16671 RVA: 0x000F2C16 File Offset: 0x000F0E16
			// (set) Token: 0x06004120 RID: 16672 RVA: 0x000F2C1E File Offset: 0x000F0E1E
			public IPopupIntellisensePresenter PopupIntellisensePresenter { get; set; }

			// Token: 0x06004121 RID: 16673 RVA: 0x000F2C27 File Offset: 0x000F0E27
			public SessionState(IIntellisenseSession session)
			{
				this.Session = session;
			}

			// Token: 0x06004122 RID: 16674 RVA: 0x000F2C36 File Offset: 0x000F0E36
			public void SetSpaceReservationManager(ISpaceReservationManager manager)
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

			// Token: 0x04001B63 RID: 7011
			public ISpaceReservationAgent SpaceReservationAgent;
		}
	}
}
