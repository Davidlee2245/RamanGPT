using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Editor.OptionsExtensionMethods;
using dnSpy.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200046E RID: 1134
	internal sealed class VerticalScrollBarMargin : WpfHexViewMargin
	{
		// Token: 0x17000ADF RID: 2783
		// (get) Token: 0x0600259B RID: 9627 RVA: 0x0009E416 File Offset: 0x0009C616
		public override bool Enabled
		{
			get
			{
				return this.wpfHexViewHost.HexView.Options.IsVerticalScrollBarEnabled();
			}
		}

		// Token: 0x17000AE0 RID: 2784
		// (get) Token: 0x0600259C RID: 9628 RVA: 0x0009E42D File Offset: 0x0009C62D
		public override double MarginSize
		{
			get
			{
				return this.theScrollBar.ActualWidth;
			}
		}

		// Token: 0x17000AE1 RID: 2785
		// (get) Token: 0x0600259D RID: 9629 RVA: 0x0009E43A File Offset: 0x0009C63A
		public override FrameworkElement VisualElement
		{
			get
			{
				return this.theScrollBar;
			}
		}

		// Token: 0x17000AE2 RID: 2786
		// (get) Token: 0x0600259E RID: 9630 RVA: 0x0009E442 File Offset: 0x0009C642
		private HexBufferPoint FirstVisibleLinePoint
		{
			get
			{
				HexViewLineCollection hexViewLines = this.wpfHexViewHost.HexView.HexViewLines;
				if (hexViewLines == null)
				{
					return this.wpfHexViewHost.HexView.BufferLines.GetBufferPositionFromLineNumber(0);
				}
				return hexViewLines.FirstVisibleLine.BufferStart;
			}
		}

		// Token: 0x0600259F RID: 9631 RVA: 0x0009E480 File Offset: 0x0009C680
		public VerticalScrollBarMargin(HexScrollMapFactoryService scrollMapFactoryService, WpfHexViewHost wpfHexViewHost)
		{
			if (scrollMapFactoryService == null)
			{
				throw new ArgumentNullException("scrollMapFactoryService");
			}
			this.theScrollBar = new VerticalScrollBarMargin.TheScrollBar(this);
			if (wpfHexViewHost == null)
			{
				throw new ArgumentNullException("wpfHexViewHost");
			}
			this.wpfHexViewHost = wpfHexViewHost;
			this.scrollMap = scrollMapFactoryService.Create(wpfHexViewHost.HexView);
			this.theScrollBar.IsVisibleChanged += this.VerticalScrollBarMargin_IsVisibleChanged;
			wpfHexViewHost.HexView.Options.OptionChanged += this.Options_OptionChanged;
			this.theScrollBar.SetResourceReference(FrameworkElement.StyleProperty, typeof(ScrollBar));
			this.theScrollBar.HorizontalAlignment = HorizontalAlignment.Center;
			this.theScrollBar.Orientation = Orientation.Vertical;
			this.theScrollBar.SmallChange = 1.0;
			this.UpdateVisibility();
		}

		// Token: 0x060025A0 RID: 9632 RVA: 0x0009E554 File Offset: 0x0009C754
		private void UpdateVisibility()
		{
			this.theScrollBar.Visibility = (this.Enabled ? Visibility.Visible : Visibility.Collapsed);
		}

		// Token: 0x060025A1 RID: 9633 RVA: 0x0009E56D File Offset: 0x0009C76D
		public override HexViewMargin GetHexViewMargin(string marginName)
		{
			if (!StringComparer.OrdinalIgnoreCase.Equals("hex-VerticalScrollBar", marginName))
			{
				return null;
			}
			return this;
		}

		// Token: 0x060025A2 RID: 9634 RVA: 0x0009E584 File Offset: 0x0009C784
		private void ScrollMap_MappingChanged(object sender, EventArgs e)
		{
			this.UpdateMinMax();
		}

		// Token: 0x060025A3 RID: 9635 RVA: 0x0009E58C File Offset: 0x0009C78C
		private void UpdateMinMax()
		{
			this.theScrollBar.Minimum = this.scrollMap.Start;
			this.theScrollBar.Maximum = this.scrollMap.End;
		}

		// Token: 0x060025A4 RID: 9636 RVA: 0x0009E5BC File Offset: 0x0009C7BC
		private void OnScroll(ScrollEventArgs e)
		{
			if (!this.Enabled)
			{
				return;
			}
			switch (e.ScrollEventType)
			{
			case ScrollEventType.LargeDecrement:
				this.wpfHexViewHost.HexView.ViewScroller.ScrollViewportVerticallyByPage(ScrollDirection.Up);
				return;
			case ScrollEventType.LargeIncrement:
				this.wpfHexViewHost.HexView.ViewScroller.ScrollViewportVerticallyByPage(ScrollDirection.Down);
				return;
			case ScrollEventType.SmallDecrement:
				this.wpfHexViewHost.HexView.ViewScroller.ScrollViewportVerticallyByLine(ScrollDirection.Up);
				return;
			case ScrollEventType.SmallIncrement:
				this.wpfHexViewHost.HexView.ViewScroller.ScrollViewportVerticallyByLine(ScrollDirection.Down);
				return;
			}
			HexBufferPoint bufferPosition = this.scrollMap.GetBufferPositionAtCoordinate(e.NewValue);
			this.wpfHexViewHost.HexView.DisplayHexLineContainingBufferPosition(bufferPosition, 0.0, ViewRelativePosition.Top);
		}

		// Token: 0x060025A5 RID: 9637 RVA: 0x0009E682 File Offset: 0x0009C882
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "HexViewHost/VerticalScrollBar")
			{
				this.UpdateVisibility();
			}
		}

		// Token: 0x060025A6 RID: 9638 RVA: 0x0009E69C File Offset: 0x0009C89C
		private void VerticalScrollBarMargin_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			if (this.theScrollBar.Visibility == Visibility.Visible)
			{
				this.RegisterEvents();
				this.UpdateMinMax();
				this.theScrollBar.LargeChange = this.scrollMap.ThumbSize;
				this.theScrollBar.ViewportSize = this.scrollMap.ThumbSize;
				this.theScrollBar.Value = this.scrollMap.GetCoordinateAtBufferPosition(this.FirstVisibleLinePoint);
				return;
			}
			this.UnregisterEvents();
		}

		// Token: 0x060025A7 RID: 9639 RVA: 0x0009E714 File Offset: 0x0009C914
		private void HexView_LayoutChanged(object sender, HexViewLayoutChangedEventArgs e)
		{
			this.theScrollBar.LargeChange = this.scrollMap.ThumbSize;
			this.theScrollBar.ViewportSize = this.scrollMap.ThumbSize;
			this.theScrollBar.Value = this.scrollMap.GetCoordinateAtBufferPosition(this.FirstVisibleLinePoint);
		}

		// Token: 0x060025A8 RID: 9640 RVA: 0x0009E76C File Offset: 0x0009C96C
		private void RegisterEvents()
		{
			if (this.hasRegisteredEvents)
			{
				return;
			}
			if (this.wpfHexViewHost.IsClosed)
			{
				return;
			}
			this.hasRegisteredEvents = true;
			this.wpfHexViewHost.HexView.LayoutChanged += this.HexView_LayoutChanged;
			this.scrollMap.MappingChanged += this.ScrollMap_MappingChanged;
		}

		// Token: 0x060025A9 RID: 9641 RVA: 0x0009E7CA File Offset: 0x0009C9CA
		private void UnregisterEvents()
		{
			this.hasRegisteredEvents = false;
			this.wpfHexViewHost.HexView.LayoutChanged -= this.HexView_LayoutChanged;
			this.scrollMap.MappingChanged -= this.ScrollMap_MappingChanged;
		}

		// Token: 0x060025AA RID: 9642 RVA: 0x0009E808 File Offset: 0x0009CA08
		protected override void DisposeCore()
		{
			this.theScrollBar.IsVisibleChanged -= this.VerticalScrollBarMargin_IsVisibleChanged;
			this.wpfHexViewHost.HexView.Options.OptionChanged -= this.Options_OptionChanged;
			this.UnregisterEvents();
			IDisposable disposable = this.scrollMap as IDisposable;
			if (disposable == null)
			{
				return;
			}
			disposable.Dispose();
		}

		// Token: 0x04000E91 RID: 3729
		private readonly VerticalScrollBarMargin.TheScrollBar theScrollBar;

		// Token: 0x04000E92 RID: 3730
		private readonly WpfHexViewHost wpfHexViewHost;

		// Token: 0x04000E93 RID: 3731
		private readonly HexScrollMap scrollMap;

		// Token: 0x04000E94 RID: 3732
		private bool hasRegisteredEvents;

		// Token: 0x02000AAF RID: 2735
		private sealed class TheScrollBar : DsScrollBar
		{
			// Token: 0x0600446B RID: 17515 RVA: 0x000FE746 File Offset: 0x000FC946
			public TheScrollBar(VerticalScrollBarMargin owner)
			{
				this.owner = owner;
				this.Add(ScrollBar.LineUpCommand, ScrollEventType.SmallDecrement);
				this.Add(ScrollBar.LineDownCommand, ScrollEventType.SmallIncrement);
				this.Add(ScrollBar.PageUpCommand, ScrollEventType.LargeDecrement);
				this.Add(ScrollBar.PageDownCommand, ScrollEventType.LargeIncrement);
			}

			// Token: 0x0600446C RID: 17516 RVA: 0x000FE788 File Offset: 0x000FC988
			private void Add(RoutedCommand routedCommand, ScrollEventType @event)
			{
				base.CommandBindings.Add(new CommandBinding(routedCommand, delegate(object s, ExecutedRoutedEventArgs e)
				{
					this.owner.OnScroll(new ScrollEventArgs(@event, this.Value));
				}, delegate(object s, CanExecuteRoutedEventArgs e)
				{
					e.CanExecute = true;
				}));
			}

			// Token: 0x0600446D RID: 17517 RVA: 0x000FE7E6 File Offset: 0x000FC9E6
			protected override void OnScroll(ScrollEventArgs e)
			{
				this.owner.OnScroll(e);
			}

			// Token: 0x04001E5A RID: 7770
			private readonly VerticalScrollBarMargin owner;
		}
	}
}
