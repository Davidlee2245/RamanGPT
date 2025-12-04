using System;
using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Adornments;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Adornments
{
	// Token: 0x020001D6 RID: 470
	internal sealed class ToolTipProvider : IToolTipProvider
	{
		// Token: 0x06000FD1 RID: 4049 RVA: 0x00047414 File Offset: 0x00045614
		public ToolTipProvider(IWpfTextView wpfTextView)
		{
			if (wpfTextView == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			this.wpfTextView = wpfTextView;
			this.spaceReservationManager = wpfTextView.GetSpaceReservationManager("ToolTip");
		}

		// Token: 0x06000FD2 RID: 4050 RVA: 0x00047443 File Offset: 0x00045643
		public void ClearToolTip()
		{
			if (this.toolTipAgent != null)
			{
				this.spaceReservationManager.RemoveAgent(this.toolTipAgent);
			}
		}

		// Token: 0x06000FD3 RID: 4051 RVA: 0x0004745F File Offset: 0x0004565F
		public void ShowToolTip(ITrackingSpan span, object toolTipContent)
		{
			if (span == null)
			{
				throw new ArgumentNullException("span");
			}
			if (toolTipContent == null)
			{
				throw new ArgumentNullException("toolTipContent");
			}
			this.ShowToolTip(span, toolTipContent, PopupStyles.None);
		}

		// Token: 0x06000FD4 RID: 4052 RVA: 0x00047488 File Offset: 0x00045688
		public void ShowToolTip(ITrackingSpan span, object toolTipContent, PopupStyles style)
		{
			if (span == null)
			{
				throw new ArgumentNullException("span");
			}
			if (toolTipContent == null)
			{
				throw new ArgumentNullException("toolTipContent");
			}
			if ((style & (PopupStyles.DismissOnMouseLeaveText | PopupStyles.DismissOnMouseLeaveTextOrContent)) == (PopupStyles.DismissOnMouseLeaveText | PopupStyles.DismissOnMouseLeaveTextOrContent))
			{
				throw new ArgumentOutOfRangeException("style");
			}
			this.ClearToolTip();
			UIElement uiElement = this.GetUIElement(toolTipContent);
			if (uiElement == null)
			{
				throw new ArgumentException();
			}
			this.spaceReservationManager.AgentChanged += this.SpaceReservationManager_AgentChanged;
			this.toolTipAgent = this.spaceReservationManager.CreatePopupAgent(span, style, uiElement);
			this.spaceReservationManager.AddAgent(this.toolTipAgent);
		}

		// Token: 0x06000FD5 RID: 4053 RVA: 0x00047517 File Offset: 0x00045717
		private void SpaceReservationManager_AgentChanged(object sender, SpaceReservationAgentChangedEventArgs e)
		{
			if (e.OldAgent == this.toolTipAgent)
			{
				this.spaceReservationManager.AgentChanged -= this.SpaceReservationManager_AgentChanged;
				this.toolTipAgent = null;
			}
		}

		// Token: 0x06000FD6 RID: 4054 RVA: 0x00047548 File Offset: 0x00045748
		private UIElement GetUIElement(object toolTipContent)
		{
			UIElement elem = toolTipContent as UIElement;
			if (elem != null)
			{
				return elem;
			}
			string s = toolTipContent as string;
			if (s != null)
			{
				return this.CreateUIElement(s);
			}
			return null;
		}

		// Token: 0x06000FD7 RID: 4055 RVA: 0x00047574 File Offset: 0x00045774
		private UIElement CreateUIElement(string s)
		{
			Border border = new Border();
			border.Child = new TextBlock
			{
				Text = s,
				Padding = new Thickness(1.0)
			};
			border.BorderThickness = new Thickness(1.0);
			border.SetResourceReference(Control.BackgroundProperty, "ToolTipBackground");
			border.SetResourceReference(Control.ForegroundProperty, "ToolTipForeground");
			border.SetResourceReference(Border.BorderBrushProperty, "ToolTipBorderBrush");
			return border;
		}

		// Token: 0x040006C0 RID: 1728
		private readonly IWpfTextView wpfTextView;

		// Token: 0x040006C1 RID: 1729
		private readonly ISpaceReservationManager spaceReservationManager;

		// Token: 0x040006C2 RID: 1730
		private ISpaceReservationAgent toolTipAgent;

		// Token: 0x040006C3 RID: 1731
		[Export(typeof(SpaceReservationManagerDefinition))]
		[Name("ToolTip")]
		private static readonly SpaceReservationManagerDefinition toolTipSpaceReservationManagerDefinition;
	}
}
