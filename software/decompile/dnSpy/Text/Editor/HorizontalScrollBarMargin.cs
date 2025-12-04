using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000106 RID: 262
	internal sealed class HorizontalScrollBarMargin : DsScrollBar, IWpfTextViewMargin, ITextViewMargin, IDisposable
	{
		// Token: 0x17000260 RID: 608
		// (get) Token: 0x060008CC RID: 2252 RVA: 0x00028AF7 File Offset: 0x00026CF7
		public bool Enabled
		{
			get
			{
				return this.wpfTextViewHost.TextView.Options.IsHorizontalScrollBarEnabled();
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x060008CD RID: 2253 RVA: 0x00028B0E File Offset: 0x00026D0E
		public double MarginSize
		{
			get
			{
				return base.ActualHeight;
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x060008CE RID: 2254 RVA: 0x00028B16 File Offset: 0x00026D16
		public FrameworkElement VisualElement
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x060008CF RID: 2255 RVA: 0x00028B19 File Offset: 0x00026D19
		private bool IsWordWrap
		{
			get
			{
				return (this.wpfTextViewHost.TextView.Options.WordWrapStyle() & WordWrapStyles.WordWrap) > WordWrapStyles.None;
			}
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x00028B38 File Offset: 0x00026D38
		public HorizontalScrollBarMargin(IWpfTextViewHost wpfTextViewHost)
		{
			if (wpfTextViewHost == null)
			{
				throw new ArgumentNullException("wpfTextViewHost");
			}
			this.wpfTextViewHost = wpfTextViewHost;
			base.IsVisibleChanged += this.HorizontalScrollBarMargin_IsVisibleChanged;
			wpfTextViewHost.TextView.Options.OptionChanged += this.Options_OptionChanged;
			base.SetResourceReference(FrameworkElement.StyleProperty, typeof(ScrollBar));
			base.VerticalAlignment = VerticalAlignment.Top;
			base.Orientation = Orientation.Horizontal;
			base.SmallChange = 12.0;
			base.Minimum = 0.0;
			this.UpdateVisibility();
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x00028BD6 File Offset: 0x00026DD6
		private void UpdateVisibility()
		{
			base.Visibility = (this.Enabled ? Visibility.Visible : Visibility.Collapsed);
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x00028BEA File Offset: 0x00026DEA
		public ITextViewMargin GetTextViewMargin(string marginName)
		{
			if (!StringComparer.OrdinalIgnoreCase.Equals("HorizontalScrollBar", marginName))
			{
				return null;
			}
			return this;
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x00028C01 File Offset: 0x00026E01
		protected override void OnScroll(ScrollEventArgs e)
		{
			if (!this.Enabled)
			{
				return;
			}
			this.wpfTextViewHost.TextView.ViewportLeft = base.Value;
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x00028C24 File Offset: 0x00026E24
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "TextViewHost/HorizontalScrollBar")
			{
				this.UpdateVisibility();
				return;
			}
			if (this.Enabled && e.OptionId == "TextView/WordWrapStyle")
			{
				base.IsEnabled = !this.IsWordWrap;
				this.UpdateMaximum();
			}
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x00028C7C File Offset: 0x00026E7C
		private void HorizontalScrollBarMargin_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			if (base.Visibility == Visibility.Visible)
			{
				this.RegisterEvents();
				base.IsEnabled = !this.IsWordWrap;
				base.LargeChange = this.wpfTextViewHost.TextView.ViewportWidth;
				base.ViewportSize = this.wpfTextViewHost.TextView.ViewportWidth;
				this.UpdateMaximum();
				base.Value = this.wpfTextViewHost.TextView.ViewportLeft;
				return;
			}
			this.UnregisterEvents();
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x00028CF8 File Offset: 0x00026EF8
		private void TextView_LayoutChanged(object sender, TextViewLayoutChangedEventArgs e)
		{
			base.LargeChange = this.wpfTextViewHost.TextView.ViewportWidth;
			base.ViewportSize = this.wpfTextViewHost.TextView.ViewportWidth;
			this.UpdateMaximum();
			base.Value = this.wpfTextViewHost.TextView.ViewportLeft;
		}

		// Token: 0x060008D7 RID: 2263 RVA: 0x00028D50 File Offset: 0x00026F50
		private void UpdateMaximum()
		{
			base.Maximum = (this.IsWordWrap ? 0.0 : Math.Max(this.wpfTextViewHost.TextView.ViewportLeft, this.wpfTextViewHost.TextView.MaxTextRightCoordinate - this.wpfTextViewHost.TextView.ViewportWidth + 200.0));
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x00028DB6 File Offset: 0x00026FB6
		private void RegisterEvents()
		{
			if (this.hasRegisteredEvents)
			{
				return;
			}
			if (this.wpfTextViewHost.IsClosed)
			{
				return;
			}
			this.hasRegisteredEvents = true;
			this.wpfTextViewHost.TextView.LayoutChanged += this.TextView_LayoutChanged;
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x00028DF2 File Offset: 0x00026FF2
		private void UnregisterEvents()
		{
			this.hasRegisteredEvents = false;
			this.wpfTextViewHost.TextView.LayoutChanged -= this.TextView_LayoutChanged;
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x00028E17 File Offset: 0x00027017
		public void Dispose()
		{
			base.IsVisibleChanged -= this.HorizontalScrollBarMargin_IsVisibleChanged;
			this.wpfTextViewHost.TextView.Options.OptionChanged -= this.Options_OptionChanged;
			this.UnregisterEvents();
		}

		// Token: 0x040002EC RID: 748
		private readonly IWpfTextViewHost wpfTextViewHost;

		// Token: 0x040002ED RID: 749
		private bool hasRegisteredEvents;
	}
}
