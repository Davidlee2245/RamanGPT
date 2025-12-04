using System;
using System.Windows;
using System.Windows.Controls;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000C4 RID: 196
	internal sealed class BottomRightCornerMargin : Canvas, IWpfTextViewMargin, ITextViewMargin, IDisposable
	{
		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000730 RID: 1840 RVA: 0x000212C0 File Offset: 0x0001F4C0
		public bool Enabled
		{
			get
			{
				return this.wpfTextViewHost.TextView.Options.IsHorizontalScrollBarEnabled();
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000731 RID: 1841 RVA: 0x000212D7 File Offset: 0x0001F4D7
		public double MarginSize
		{
			get
			{
				return base.ActualHeight;
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000732 RID: 1842 RVA: 0x000212DF File Offset: 0x0001F4DF
		public FrameworkElement VisualElement
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x000212E4 File Offset: 0x0001F4E4
		public BottomRightCornerMargin(IWpfTextViewHost wpfTextViewHost)
		{
			if (wpfTextViewHost == null)
			{
				throw new ArgumentNullException("wpfTextViewHost");
			}
			this.wpfTextViewHost = wpfTextViewHost;
			wpfTextViewHost.TextView.Options.OptionChanged += this.Options_OptionChanged;
			base.SetResourceReference(Panel.BackgroundProperty, "EnvironmentScrollBarBackground");
			this.UpdateVisibility();
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x0002133F File Offset: 0x0001F53F
		private void UpdateVisibility()
		{
			base.Visibility = (this.Enabled ? Visibility.Visible : Visibility.Collapsed);
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x00021353 File Offset: 0x0001F553
		public ITextViewMargin GetTextViewMargin(string marginName)
		{
			if (!StringComparer.OrdinalIgnoreCase.Equals("BottomRightCornerMargin", marginName))
			{
				return null;
			}
			return this;
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x0002136A File Offset: 0x0001F56A
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "TextViewHost/HorizontalScrollBar")
			{
				this.UpdateVisibility();
			}
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x00021384 File Offset: 0x0001F584
		public void Dispose()
		{
			this.wpfTextViewHost.TextView.Options.OptionChanged -= this.Options_OptionChanged;
		}

		// Token: 0x04000262 RID: 610
		public const string NAME = "BottomRightCornerMargin";

		// Token: 0x04000263 RID: 611
		private readonly IWpfTextViewHost wpfTextViewHost;
	}
}
