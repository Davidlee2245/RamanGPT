using System;
using System.Windows;
using System.Windows.Media;
using dnSpy.Text.Editor;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002E0 RID: 736
	internal sealed class CurrentLineSpaceReservationAgent : ISpaceReservationAgent
	{
		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x06001958 RID: 6488 RVA: 0x000643EC File Offset: 0x000625EC
		bool ISpaceReservationAgent.HasFocus
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x06001959 RID: 6489 RVA: 0x000643EF File Offset: 0x000625EF
		bool ISpaceReservationAgent.IsMouseOver
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1400006E RID: 110
		// (add) Token: 0x0600195A RID: 6490 RVA: 0x000643F2 File Offset: 0x000625F2
		// (remove) Token: 0x0600195B RID: 6491 RVA: 0x000643F4 File Offset: 0x000625F4
		event EventHandler ISpaceReservationAgent.GotFocus
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x1400006F RID: 111
		// (add) Token: 0x0600195C RID: 6492 RVA: 0x000643F6 File Offset: 0x000625F6
		// (remove) Token: 0x0600195D RID: 6493 RVA: 0x000643F8 File Offset: 0x000625F8
		event EventHandler ISpaceReservationAgent.LostFocus
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x0600195E RID: 6494 RVA: 0x000643FA File Offset: 0x000625FA
		// (set) Token: 0x0600195F RID: 6495 RVA: 0x00064404 File Offset: 0x00062604
		private int ActiveSessions
		{
			get
			{
				return this.activeSessions;
			}
			set
			{
				if (this.wpfTextView.IsClosed)
				{
					return;
				}
				if (value < 0)
				{
					throw new InvalidOperationException();
				}
				if (this.activeSessions == value)
				{
					return;
				}
				int num = this.activeSessions;
				this.activeSessions = value;
				if (num != 0 == (this.activeSessions != 0))
				{
					return;
				}
				if (this.activeSessions == 0)
				{
					this.wpfTextView.Caret.PositionChanged -= this.Caret_PositionChanged;
					this.spaceReservationManager.RemoveAgent(this);
					return;
				}
				if (this.spaceReservationManager == null)
				{
					this.spaceReservationManager = this.wpfTextView.GetSpaceReservationManager("currentline");
				}
				this.wpfTextView.Caret.PositionChanged += this.Caret_PositionChanged;
				this.spaceReservationManager.AddAgent(this);
			}
		}

		// Token: 0x06001960 RID: 6496 RVA: 0x000644C7 File Offset: 0x000626C7
		public CurrentLineSpaceReservationAgent(IWpfTextView wpfTextView)
		{
			if (wpfTextView == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			this.wpfTextView = wpfTextView;
			wpfTextView.Closed += this.WpfTextView_Closed;
		}

		// Token: 0x06001961 RID: 6497 RVA: 0x000644F7 File Offset: 0x000626F7
		void ISpaceReservationAgent.Hide()
		{
			this.wpfTextView.Caret.PositionChanged -= this.Caret_PositionChanged;
		}

		// Token: 0x06001962 RID: 6498 RVA: 0x00064515 File Offset: 0x00062715
		private void Caret_PositionChanged(object sender, CaretPositionChangedEventArgs e)
		{
			this.wpfTextView.QueueSpaceReservationStackRefresh();
		}

		// Token: 0x06001963 RID: 6499 RVA: 0x00064522 File Offset: 0x00062722
		private Rect WpfTextViewRectToScreenRect(Rect wpfTextViewRect)
		{
			wpfTextViewRect.X -= this.wpfTextView.ViewportLeft;
			wpfTextViewRect.Y -= this.wpfTextView.ViewportTop;
			return this.ToScreenRect(wpfTextViewRect);
		}

		// Token: 0x06001964 RID: 6500 RVA: 0x0006455D File Offset: 0x0006275D
		private Rect ToScreenRect(Rect wpfRect)
		{
			return new Rect(this.ToScreenPoint(wpfRect.TopLeft), this.ToScreenPoint(wpfRect.BottomRight));
		}

		// Token: 0x06001965 RID: 6501 RVA: 0x0006457E File Offset: 0x0006277E
		private Point ToScreenPoint(Point point)
		{
			return this.wpfTextView.VisualElement.PointToScreen(point);
		}

		// Token: 0x06001966 RID: 6502 RVA: 0x00064594 File Offset: 0x00062794
		Geometry ISpaceReservationAgent.PositionAndDisplay(Geometry reservedSpace)
		{
			if (this.wpfTextView.IsClosed)
			{
				return null;
			}
			ITextViewLine line = this.wpfTextView.Caret.ContainingTextViewLine;
			if (!line.IsVisible())
			{
				return Geometry.Empty;
			}
			Rect wpfLineRect = new Rect(this.wpfTextView.ViewportLeft, line.TextTop, this.wpfTextView.ViewportWidth, line.TextHeight);
			return new RectangleGeometry(this.WpfTextViewRectToScreenRect(wpfLineRect));
		}

		// Token: 0x06001967 RID: 6503 RVA: 0x00064604 File Offset: 0x00062804
		public static bool IsSupportedSession(IIntellisenseSession session)
		{
			return session is ICompletionSession || session is ISignatureHelpSession;
		}

		// Token: 0x06001968 RID: 6504 RVA: 0x0006461C File Offset: 0x0006281C
		public void SessionCreated(IIntellisenseSession session)
		{
			if (session == null)
			{
				throw new ArgumentNullException("session");
			}
			if (this.wpfTextView.IsClosed)
			{
				return;
			}
			if (session.IsDismissed)
			{
				return;
			}
			if (!CurrentLineSpaceReservationAgent.IsSupportedSession(session))
			{
				return;
			}
			session.Dismissed += this.Session_Dismissed;
			int num = this.ActiveSessions;
			this.ActiveSessions = num + 1;
		}

		// Token: 0x06001969 RID: 6505 RVA: 0x0006467C File Offset: 0x0006287C
		private void Session_Dismissed(object sender, EventArgs e)
		{
			((IIntellisenseSession)sender).Dismissed -= this.Session_Dismissed;
			int num = this.ActiveSessions;
			this.ActiveSessions = num - 1;
		}

		// Token: 0x0600196A RID: 6506 RVA: 0x000646B0 File Offset: 0x000628B0
		private void WpfTextView_Closed(object sender, EventArgs e)
		{
			this.wpfTextView.Closed -= this.WpfTextView_Closed;
			this.wpfTextView.Caret.PositionChanged -= this.Caret_PositionChanged;
		}

		// Token: 0x04000995 RID: 2453
		private readonly IWpfTextView wpfTextView;

		// Token: 0x04000996 RID: 2454
		private ISpaceReservationManager spaceReservationManager;

		// Token: 0x04000997 RID: 2455
		private int activeSessions;
	}
}
