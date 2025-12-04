using System;
using System.Diagnostics;
using System.Windows.Input;
using dnSpy.Contracts.App;
using dnSpy.Properties;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200016D RID: 365
	internal sealed class UriMouseProcessor : MouseProcessorBase
	{
		// Token: 0x06000BFE RID: 3070 RVA: 0x000377E8 File Offset: 0x000359E8
		public UriMouseProcessor(IWpfTextView wpfTextView, IViewTagAggregatorFactoryService viewTagAggregatorFactoryService, IMessageBoxService messageBoxService)
		{
			if (wpfTextView == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			this.wpfTextView = wpfTextView;
			if (messageBoxService == null)
			{
				throw new ArgumentNullException("messageBoxService");
			}
			this.messageBoxService = messageBoxService;
			if (viewTagAggregatorFactoryService == null)
			{
				throw new ArgumentNullException("viewTagAggregatorFactoryService");
			}
			this.viewTagAggregatorFactoryService = viewTagAggregatorFactoryService;
			this.origCursor = wpfTextView.VisualElement.Cursor;
			wpfTextView.VisualElement.PreviewKeyDown += this.VisualElement_PreviewKeyDown;
			wpfTextView.VisualElement.PreviewKeyUp += this.VisualElement_PreviewKeyUp;
			wpfTextView.Closed += this.WpfTextView_Closed;
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000BFF RID: 3071 RVA: 0x0003788E File Offset: 0x00035A8E
		// (set) Token: 0x06000C00 RID: 3072 RVA: 0x00037896 File Offset: 0x00035A96
		private bool IsControlDown
		{
			get
			{
				return this.isControlDown;
			}
			set
			{
				if (this.isControlDown != value)
				{
					this.isControlDown = value;
					this.UpdateCursor(UriMouseProcessor.defaultMouseEventArgs);
				}
			}
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x000378B3 File Offset: 0x00035AB3
		private void UpdateIsControlDown(KeyEventArgs e)
		{
			this.IsControlDown = ((e.KeyboardDevice.Modifiers & ModifierKeys.Control) > ModifierKeys.None);
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x000378CB File Offset: 0x00035ACB
		private void VisualElement_PreviewKeyUp(object sender, KeyEventArgs e)
		{
			this.UpdateIsControlDown(e);
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x000378D4 File Offset: 0x00035AD4
		private void VisualElement_PreviewKeyDown(object sender, KeyEventArgs e)
		{
			this.UpdateIsControlDown(e);
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x000378E0 File Offset: 0x00035AE0
		private IMappingTagSpan<IUrlTag> GetUriSpan(MouseEventArgs e)
		{
			if (!this.IsControlDown)
			{
				return null;
			}
			MouseLocation loc = MouseLocation.Create(this.wpfTextView, e, false);
			if (loc.Position.VirtualSpaces > 0)
			{
				return null;
			}
			return UriHelper.GetUri(this.viewTagAggregatorFactoryService, this.wpfTextView, loc.Position.Position);
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x00037938 File Offset: 0x00035B38
		private void UpdateCursor(MouseEventArgs e)
		{
			if (this.GetUriSpan(e) == null)
			{
				if (this.hasWrittenCursor)
				{
					this.wpfTextView.VisualElement.Cursor = this.origCursor;
					this.hasWrittenCursor = false;
					return;
				}
			}
			else if (!this.hasWrittenCursor)
			{
				this.wpfTextView.VisualElement.Cursor = Cursors.Hand;
				this.hasWrittenCursor = true;
			}
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x00037998 File Offset: 0x00035B98
		public override void PostprocessMouseMove(MouseEventArgs e)
		{
			this.UpdateCursor(e);
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x000379A4 File Offset: 0x00035BA4
		public override void PreprocessMouseLeftButtonDown(MouseButtonEventArgs e)
		{
			if (e.Handled)
			{
				return;
			}
			IMappingTagSpan<IUrlTag> tagSpan = this.GetUriSpan(e);
			if (tagSpan == null)
			{
				return;
			}
			e.Handled = true;
			this.StartBrowser(tagSpan.Tag.Url);
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x000379E0 File Offset: 0x00035BE0
		private void StartBrowser(Uri uri)
		{
			try
			{
				if (uri.IsAbsoluteUri)
				{
					Process.Start(new ProcessStartInfo(uri.AbsoluteUri)
					{
						UseShellExecute = true
					});
				}
			}
			catch
			{
				this.messageBoxService.Show(dnSpy_Resources.CouldNotStartBrowser, MsgBoxButton.OK, null);
			}
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x00037A38 File Offset: 0x00035C38
		private void WpfTextView_Closed(object sender, EventArgs e)
		{
			this.wpfTextView.VisualElement.PreviewKeyDown -= this.VisualElement_PreviewKeyDown;
			this.wpfTextView.VisualElement.PreviewKeyUp -= this.VisualElement_PreviewKeyUp;
			this.wpfTextView.Closed -= this.WpfTextView_Closed;
		}

		// Token: 0x0400042B RID: 1067
		private readonly IWpfTextView wpfTextView;

		// Token: 0x0400042C RID: 1068
		private readonly IViewTagAggregatorFactoryService viewTagAggregatorFactoryService;

		// Token: 0x0400042D RID: 1069
		private readonly IMessageBoxService messageBoxService;

		// Token: 0x0400042E RID: 1070
		private readonly Cursor origCursor;

		// Token: 0x0400042F RID: 1071
		private bool hasWrittenCursor;

		// Token: 0x04000430 RID: 1072
		private bool isControlDown;

		// Token: 0x04000431 RID: 1073
		private static readonly MouseEventArgs defaultMouseEventArgs = new MouseEventArgs(Mouse.PrimaryDevice, 0);
	}
}
