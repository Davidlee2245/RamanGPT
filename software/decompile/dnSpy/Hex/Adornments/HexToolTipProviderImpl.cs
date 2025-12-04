using System;
using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Adornments;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Text.Adornments;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Adornments
{
	// Token: 0x020004F7 RID: 1271
	internal sealed class HexToolTipProviderImpl : HexToolTipProvider
	{
		// Token: 0x0600291E RID: 10526 RVA: 0x000AA265 File Offset: 0x000A8465
		public HexToolTipProviderImpl(WpfHexView wpfHexView)
		{
			if (wpfHexView == null)
			{
				throw new ArgumentNullException("wpfHexView");
			}
			this.wpfHexView = wpfHexView;
			this.spaceReservationManager = wpfHexView.GetSpaceReservationManager("ToolTip");
		}

		// Token: 0x0600291F RID: 10527 RVA: 0x000AA294 File Offset: 0x000A8494
		public override void ClearToolTip()
		{
			if (this.toolTipAgent != null)
			{
				this.spaceReservationManager.RemoveAgent(this.toolTipAgent);
			}
		}

		// Token: 0x06002920 RID: 10528 RVA: 0x000AA2B0 File Offset: 0x000A84B0
		public override void ShowToolTip(HexBufferSpan bufferSpan, HexSpanSelectionFlags flags, object toolTipContent, PopupStyles style)
		{
			if (bufferSpan.IsDefault)
			{
				throw new ArgumentException();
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
			this.toolTipAgent = this.spaceReservationManager.CreatePopupAgent(bufferSpan, flags, style, uiElement);
			this.spaceReservationManager.AddAgent(this.toolTipAgent);
		}

		// Token: 0x06002921 RID: 10529 RVA: 0x000AA343 File Offset: 0x000A8543
		private void SpaceReservationManager_AgentChanged(object sender, HexSpaceReservationAgentChangedEventArgs e)
		{
			if (e.OldAgent == this.toolTipAgent)
			{
				this.spaceReservationManager.AgentChanged -= this.SpaceReservationManager_AgentChanged;
				this.toolTipAgent = null;
			}
		}

		// Token: 0x06002922 RID: 10530 RVA: 0x000AA374 File Offset: 0x000A8574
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

		// Token: 0x06002923 RID: 10531 RVA: 0x000AA3A0 File Offset: 0x000A85A0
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

		// Token: 0x04000FD4 RID: 4052
		private readonly WpfHexView wpfHexView;

		// Token: 0x04000FD5 RID: 4053
		private readonly HexSpaceReservationManager spaceReservationManager;

		// Token: 0x04000FD6 RID: 4054
		private HexSpaceReservationAgent toolTipAgent;

		// Token: 0x04000FD7 RID: 4055
		[Export(typeof(HexSpaceReservationManagerDefinition))]
		[Name("ToolTip")]
		private static readonly HexSpaceReservationManagerDefinition toolTipSpaceReservationManagerDefinition;
	}
}
