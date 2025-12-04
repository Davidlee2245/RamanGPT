using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000175 RID: 373
	internal sealed class VerticalScrollBarMargin : DsScrollBar, IWpfTextViewMargin, ITextViewMargin, IDisposable
	{
		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000C22 RID: 3106 RVA: 0x00037E92 File Offset: 0x00036092
		public bool Enabled
		{
			get
			{
				return this.wpfTextViewHost.TextView.Options.IsVerticalScrollBarEnabled();
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000C23 RID: 3107 RVA: 0x00037EA9 File Offset: 0x000360A9
		public double MarginSize
		{
			get
			{
				return base.ActualWidth;
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000C24 RID: 3108 RVA: 0x00037EB1 File Offset: 0x000360B1
		public FrameworkElement VisualElement
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000C25 RID: 3109 RVA: 0x00037EB4 File Offset: 0x000360B4
		private SnapshotPoint FirstVisibleLinePoint
		{
			get
			{
				IWpfTextViewLineCollection textViewLines = this.wpfTextViewHost.TextView.TextViewLines;
				if (textViewLines == null)
				{
					return new SnapshotPoint(this.wpfTextViewHost.TextView.TextSnapshot, 0);
				}
				return textViewLines.FirstVisibleLine.Start;
			}
		}

		// Token: 0x06000C26 RID: 3110 RVA: 0x00037EEC File Offset: 0x000360EC
		public VerticalScrollBarMargin(IScrollMapFactoryService scrollMapFactoryService, IWpfTextViewHost wpfTextViewHost)
		{
			if (scrollMapFactoryService == null)
			{
				throw new ArgumentNullException("scrollMapFactoryService");
			}
			if (wpfTextViewHost == null)
			{
				throw new ArgumentNullException("wpfTextViewHost");
			}
			this.wpfTextViewHost = wpfTextViewHost;
			this.scrollMap = scrollMapFactoryService.Create(wpfTextViewHost.TextView, true);
			base.IsVisibleChanged += this.VerticalScrollBarMargin_IsVisibleChanged;
			wpfTextViewHost.TextView.Options.OptionChanged += this.Options_OptionChanged;
			base.SetResourceReference(FrameworkElement.StyleProperty, typeof(ScrollBar));
			base.HorizontalAlignment = HorizontalAlignment.Center;
			base.Orientation = Orientation.Vertical;
			base.SmallChange = 1.0;
			this.UpdateVisibility();
		}

		// Token: 0x06000C27 RID: 3111 RVA: 0x00037F9C File Offset: 0x0003619C
		private void UpdateVisibility()
		{
			base.Visibility = (this.Enabled ? Visibility.Visible : Visibility.Collapsed);
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x00037FB0 File Offset: 0x000361B0
		public ITextViewMargin GetTextViewMargin(string marginName)
		{
			if (!StringComparer.OrdinalIgnoreCase.Equals("VerticalScrollBar", marginName))
			{
				return null;
			}
			return this;
		}

		// Token: 0x06000C29 RID: 3113 RVA: 0x00037FC7 File Offset: 0x000361C7
		private void ScrollMap_MappingChanged(object sender, EventArgs e)
		{
			this.UpdateMinMax();
		}

		// Token: 0x06000C2A RID: 3114 RVA: 0x00037FCF File Offset: 0x000361CF
		private void UpdateMinMax()
		{
			base.Minimum = this.scrollMap.Start;
			base.Maximum = this.scrollMap.End;
		}

		// Token: 0x06000C2B RID: 3115 RVA: 0x00037FF4 File Offset: 0x000361F4
		protected override void OnScroll(ScrollEventArgs e)
		{
			if (!this.Enabled)
			{
				return;
			}
			switch (e.ScrollEventType)
			{
			case ScrollEventType.LargeDecrement:
				this.wpfTextViewHost.TextView.ViewScroller.ScrollViewportVerticallyByPage(ScrollDirection.Up);
				return;
			case ScrollEventType.LargeIncrement:
				this.wpfTextViewHost.TextView.ViewScroller.ScrollViewportVerticallyByPage(ScrollDirection.Down);
				return;
			case ScrollEventType.SmallDecrement:
				this.wpfTextViewHost.TextView.ViewScroller.ScrollViewportVerticallyByLine(ScrollDirection.Up);
				return;
			case ScrollEventType.SmallIncrement:
				this.wpfTextViewHost.TextView.ViewScroller.ScrollViewportVerticallyByLine(ScrollDirection.Down);
				return;
			}
			SnapshotPoint bufferPosition = this.scrollMap.GetBufferPositionAtCoordinate(e.NewValue);
			this.wpfTextViewHost.TextView.DisplayTextLineContainingBufferPosition(bufferPosition, 0.0, ViewRelativePosition.Top);
		}

		// Token: 0x06000C2C RID: 3116 RVA: 0x000380BA File Offset: 0x000362BA
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "TextViewHost/VerticalScrollBar")
			{
				this.UpdateVisibility();
			}
		}

		// Token: 0x06000C2D RID: 3117 RVA: 0x000380D4 File Offset: 0x000362D4
		private void VerticalScrollBarMargin_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			if (base.Visibility == Visibility.Visible)
			{
				this.RegisterEvents();
				this.UpdateMinMax();
				base.LargeChange = this.scrollMap.ThumbSize;
				base.ViewportSize = this.scrollMap.ThumbSize;
				base.Value = this.scrollMap.GetCoordinateAtBufferPosition(this.FirstVisibleLinePoint);
				return;
			}
			this.UnregisterEvents();
		}

		// Token: 0x06000C2E RID: 3118 RVA: 0x00038135 File Offset: 0x00036335
		private void TextView_LayoutChanged(object sender, TextViewLayoutChangedEventArgs e)
		{
			base.LargeChange = this.scrollMap.ThumbSize;
			base.ViewportSize = this.scrollMap.ThumbSize;
			base.Value = this.scrollMap.GetCoordinateAtBufferPosition(this.FirstVisibleLinePoint);
		}

		// Token: 0x06000C2F RID: 3119 RVA: 0x00038170 File Offset: 0x00036370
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
			this.scrollMap.MappingChanged += this.ScrollMap_MappingChanged;
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x000381CE File Offset: 0x000363CE
		private void UnregisterEvents()
		{
			this.hasRegisteredEvents = false;
			this.wpfTextViewHost.TextView.LayoutChanged -= this.TextView_LayoutChanged;
			this.scrollMap.MappingChanged -= this.ScrollMap_MappingChanged;
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x0003820C File Offset: 0x0003640C
		public void Dispose()
		{
			base.IsVisibleChanged -= this.VerticalScrollBarMargin_IsVisibleChanged;
			this.wpfTextViewHost.TextView.Options.OptionChanged -= this.Options_OptionChanged;
			this.UnregisterEvents();
			IDisposable disposable = this.scrollMap as IDisposable;
			if (disposable == null)
			{
				return;
			}
			disposable.Dispose();
		}

		// Token: 0x0400043C RID: 1084
		private readonly IWpfTextViewHost wpfTextViewHost;

		// Token: 0x0400043D RID: 1085
		private readonly IScrollMap scrollMap;

		// Token: 0x0400043E RID: 1086
		private bool hasRegisteredEvents;
	}
}
