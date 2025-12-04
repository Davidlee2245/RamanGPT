using System;
using System.Windows;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000153 RID: 339
	internal sealed class SpacerMargin : FrameworkElement, IWpfTextViewMargin, ITextViewMargin, IDisposable
	{
		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000AFF RID: 2815 RVA: 0x000330BF File Offset: 0x000312BF
		public bool Enabled
		{
			get
			{
				return this.wpfTextViewHost.TextView.Options.IsSelectionMarginEnabled();
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000B00 RID: 2816 RVA: 0x000330D6 File Offset: 0x000312D6
		public double MarginSize
		{
			get
			{
				return base.ActualWidth;
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000B01 RID: 2817 RVA: 0x000330DE File Offset: 0x000312DE
		public FrameworkElement VisualElement
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x000330E4 File Offset: 0x000312E4
		public SpacerMargin(IWpfTextViewHost wpfTextViewHost)
		{
			if (wpfTextViewHost == null)
			{
				throw new ArgumentNullException("wpfTextViewHost");
			}
			this.wpfTextViewHost = wpfTextViewHost;
			wpfTextViewHost.TextView.Options.OptionChanged += this.Options_OptionChanged;
			base.Width = 10.0;
			base.ClipToBounds = true;
			base.IsHitTestVisible = false;
			this.UpdateVisibility();
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x0003314C File Offset: 0x0003134C
		private void UpdateVisibility()
		{
			base.Visibility = (this.Enabled ? Visibility.Visible : Visibility.Collapsed);
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x00033160 File Offset: 0x00031360
		public ITextViewMargin GetTextViewMargin(string marginName)
		{
			if (!StringComparer.OrdinalIgnoreCase.Equals(marginName, "Spacer"))
			{
				return null;
			}
			return this;
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x00033177 File Offset: 0x00031377
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "TextViewHost/SelectionMargin")
			{
				this.UpdateVisibility();
			}
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x00033191 File Offset: 0x00031391
		public void Dispose()
		{
			this.wpfTextViewHost.TextView.Options.OptionChanged -= this.Options_OptionChanged;
		}

		// Token: 0x040003C0 RID: 960
		private const int SELECTION_MARGIN_WIDTH = 10;

		// Token: 0x040003C1 RID: 961
		private readonly IWpfTextViewHost wpfTextViewHost;
	}
}
