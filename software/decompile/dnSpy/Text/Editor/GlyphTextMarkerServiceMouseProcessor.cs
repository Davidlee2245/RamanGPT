using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Threading;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000F5 RID: 245
	internal sealed class GlyphTextMarkerServiceMouseProcessor : MouseProcessorBase, IGlyphTextMarkerListener, IMarginContextMenuHandler, IGlyphTextMarkerSpanProvider
	{
		// Token: 0x06000850 RID: 2128 RVA: 0x00025CFC File Offset: 0x00023EFC
		public GlyphTextMarkerServiceMouseProcessor(IGlyphTextMarkerServiceImpl glyphTextMarkerServiceImpl, IWpfTextViewHost wpfTextViewHost, IWpfTextViewMargin margin)
		{
			if (glyphTextMarkerServiceImpl == null)
			{
				throw new ArgumentNullException("glyphTextMarkerServiceImpl");
			}
			if (wpfTextViewHost == null)
			{
				throw new ArgumentNullException("wpfTextViewHost");
			}
			this.glyphTextViewMarkerService = GlyphTextViewMarkerService.GetOrCreate(glyphTextMarkerServiceImpl, wpfTextViewHost.TextView);
			this.wpfTextViewHost = wpfTextViewHost;
			if (margin == null)
			{
				throw new ArgumentNullException("margin");
			}
			this.margin = margin;
			this.toolTipDispatcherTimer = new DispatcherTimer(DispatcherPriority.Normal, margin.VisualElement.Dispatcher);
			this.popup = new Popup
			{
				AllowsTransparency = true
			};
			List<IGlyphTextMarkerMouseProcessor> list = new List<IGlyphTextMarkerMouseProcessor>();
			foreach (Lazy<IGlyphTextMarkerMouseProcessorProvider, IGlyphTextMarkerMouseProcessorProviderMetadata> lazy in glyphTextMarkerServiceImpl.GlyphTextMarkerMouseProcessorProviders)
			{
				if (lazy.Metadata.TextViewRoles == null || wpfTextViewHost.TextView.Roles.ContainsAny(lazy.Metadata.TextViewRoles))
				{
					IGlyphTextMarkerMouseProcessor mouseProcessor = lazy.Value.GetAssociatedMouseProcessor(wpfTextViewHost, margin);
					if (mouseProcessor != null)
					{
						list.Add(mouseProcessor);
					}
				}
			}
			this.glyphTextMarkerMouseProcessors = list.ToArray();
			wpfTextViewHost.TextView.Closed += this.TextView_Closed;
			wpfTextViewHost.TextView.LayoutChanged += this.TextView_LayoutChanged;
			this.toolTipDispatcherTimer.Tick += this.ToolTipDispatcherTimer_Tick;
			this.popup.Closed += this.Popup_Closed;
			this.glyphTextViewMarkerService.AddGlyphTextMarkerListener(this);
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x00025E5C File Offset: 0x0002405C
		SnapshotSpan IGlyphTextMarkerSpanProvider.GetSpan(IGlyphTextMarker marker)
		{
			return this.glyphTextViewMarkerService.GetSpan(marker);
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x00025E6A File Offset: 0x0002406A
		private IWpfTextViewLine GetLine(MouseEventArgs e)
		{
			return this.GetLine(e.GetPosition(this.margin.VisualElement));
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x00025E84 File Offset: 0x00024084
		private IWpfTextViewLine GetLine(Point point)
		{
			if (point.X < 0.0 || point.X >= this.margin.MarginSize)
			{
				return null;
			}
			IWpfTextViewLine wpfLine = this.wpfTextViewHost.TextView.TextViewLines.GetTextViewLineContainingYCoordinate(point.Y + this.wpfTextViewHost.TextView.ViewportTop) as IWpfTextViewLine;
			if (wpfLine == null || !wpfLine.IsVisible())
			{
				return null;
			}
			return wpfLine;
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x00025EFA File Offset: 0x000240FA
		public IEnumerable<GuidObject> GetContextMenuObjects(Point marginRelativePoint)
		{
			IWpfTextViewLine line = this.GetLine(marginRelativePoint);
			if (line == null)
			{
				yield break;
			}
			IGlyphTextMarkerImpl[] markers = this.glyphTextViewMarkerService.GetSortedGlyphTextMarkers(line);
			if (markers.Length != 0)
			{
				GlyphTextMarkerServiceMouseProcessor.GlyphTextMarkerHandlerContext glyphTextMarkerHandlerContext = new GlyphTextMarkerServiceMouseProcessor.GlyphTextMarkerHandlerContext(this.wpfTextViewHost, this.margin, line, this);
				foreach (IGlyphTextMarkerImpl marker in markers)
				{
					foreach (GuidObject o in marker.Handler.GetContextMenuObjects(glyphTextMarkerHandlerContext, marker, marginRelativePoint))
					{
						yield return o;
					}
					IEnumerator<GuidObject> enumerator = null;
				}
				IGlyphTextMarkerImpl[] array = null;
				glyphTextMarkerHandlerContext = null;
			}
			if (this.glyphTextMarkerMouseProcessors.Length != 0)
			{
				IWpfTextViewHost host = this.wpfTextViewHost;
				IWpfTextViewMargin wpfTextViewMargin = this.margin;
				IWpfTextViewLine line2 = line;
				IGlyphTextMarker[] markers2 = markers;
				GlyphTextMarkerServiceMouseProcessor.GlyphTextMarkerMouseProcessorContext context = new GlyphTextMarkerServiceMouseProcessor.GlyphTextMarkerMouseProcessorContext(host, wpfTextViewMargin, line2, markers2, this);
				foreach (IGlyphTextMarkerMouseProcessor processor in this.glyphTextMarkerMouseProcessors)
				{
					foreach (GuidObject o2 in processor.GetContextMenuObjects(context, marginRelativePoint))
					{
						yield return o2;
					}
					IEnumerator<GuidObject> enumerator = null;
				}
				IGlyphTextMarkerMouseProcessor[] array2 = null;
				context = null;
			}
			yield break;
			yield break;
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x00025F14 File Offset: 0x00024114
		public override void PostprocessMouseDown(MouseButtonEventArgs e)
		{
			this.CloseToolTip(true);
			IWpfTextViewLine line = this.GetLine(e);
			if (line == null)
			{
				return;
			}
			IGlyphTextMarkerImpl[] markers = this.glyphTextViewMarkerService.GetSortedGlyphTextMarkers(line);
			IGlyphTextMarkerHandlerContext glyphTextMarkerHandlerContext = null;
			foreach (IGlyphTextMarkerImpl marker in markers)
			{
				if (marker.Handler.MouseProcessor != null)
				{
					if (glyphTextMarkerHandlerContext == null)
					{
						glyphTextMarkerHandlerContext = new GlyphTextMarkerServiceMouseProcessor.GlyphTextMarkerHandlerContext(this.wpfTextViewHost, this.margin, line, this);
					}
					marker.Handler.MouseProcessor.OnMouseDown(glyphTextMarkerHandlerContext, marker, e);
					if (e.Handled)
					{
						return;
					}
				}
			}
			if (this.glyphTextMarkerMouseProcessors.Length != 0)
			{
				IWpfTextViewHost host = this.wpfTextViewHost;
				IWpfTextViewMargin wpfTextViewMargin = this.margin;
				IWpfTextViewLine line2 = line;
				IGlyphTextMarker[] markers2 = markers;
				GlyphTextMarkerServiceMouseProcessor.GlyphTextMarkerMouseProcessorContext context = new GlyphTextMarkerServiceMouseProcessor.GlyphTextMarkerMouseProcessorContext(host, wpfTextViewMargin, line2, markers2, this);
				IGlyphTextMarkerMouseProcessor[] array2 = this.glyphTextMarkerMouseProcessors;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].OnMouseDown(context, e);
					if (e.Handled)
					{
						return;
					}
				}
			}
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x00025FF4 File Offset: 0x000241F4
		public override void PostprocessMouseUp(MouseButtonEventArgs e)
		{
			this.CloseToolTip(true);
			IWpfTextViewLine line = this.GetLine(e);
			if (line == null)
			{
				return;
			}
			IGlyphTextMarkerImpl[] markers = this.glyphTextViewMarkerService.GetSortedGlyphTextMarkers(line);
			IGlyphTextMarkerHandlerContext glyphTextMarkerHandlerContext = null;
			foreach (IGlyphTextMarkerImpl marker in markers)
			{
				if (marker.Handler.MouseProcessor != null)
				{
					if (glyphTextMarkerHandlerContext == null)
					{
						glyphTextMarkerHandlerContext = new GlyphTextMarkerServiceMouseProcessor.GlyphTextMarkerHandlerContext(this.wpfTextViewHost, this.margin, line, this);
					}
					marker.Handler.MouseProcessor.OnMouseUp(glyphTextMarkerHandlerContext, marker, e);
					if (e.Handled)
					{
						return;
					}
				}
			}
			if (this.glyphTextMarkerMouseProcessors.Length != 0)
			{
				IWpfTextViewHost host = this.wpfTextViewHost;
				IWpfTextViewMargin wpfTextViewMargin = this.margin;
				IWpfTextViewLine line2 = line;
				IGlyphTextMarker[] markers2 = markers;
				GlyphTextMarkerServiceMouseProcessor.GlyphTextMarkerMouseProcessorContext context = new GlyphTextMarkerServiceMouseProcessor.GlyphTextMarkerMouseProcessorContext(host, wpfTextViewMargin, line2, markers2, this);
				IGlyphTextMarkerMouseProcessor[] array2 = this.glyphTextMarkerMouseProcessors;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].OnMouseUp(context, e);
					if (e.Handled)
					{
						return;
					}
				}
			}
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x000260D4 File Offset: 0x000242D4
		public override void PostprocessMouseLeftButtonDown(MouseButtonEventArgs e)
		{
			this.CloseToolTip(true);
			IWpfTextViewLine line = this.GetLine(e);
			if (line == null)
			{
				return;
			}
			IGlyphTextMarkerImpl[] markers = this.glyphTextViewMarkerService.GetSortedGlyphTextMarkers(line);
			IGlyphTextMarkerHandlerContext glyphTextMarkerHandlerContext = null;
			foreach (IGlyphTextMarkerImpl marker in markers)
			{
				if (marker.Handler.MouseProcessor != null)
				{
					if (glyphTextMarkerHandlerContext == null)
					{
						glyphTextMarkerHandlerContext = new GlyphTextMarkerServiceMouseProcessor.GlyphTextMarkerHandlerContext(this.wpfTextViewHost, this.margin, line, this);
					}
					marker.Handler.MouseProcessor.OnMouseLeftButtonDown(glyphTextMarkerHandlerContext, marker, e);
					if (e.Handled)
					{
						return;
					}
				}
			}
			if (this.glyphTextMarkerMouseProcessors.Length != 0)
			{
				IWpfTextViewHost host = this.wpfTextViewHost;
				IWpfTextViewMargin wpfTextViewMargin = this.margin;
				IWpfTextViewLine line2 = line;
				IGlyphTextMarker[] markers2 = markers;
				GlyphTextMarkerServiceMouseProcessor.GlyphTextMarkerMouseProcessorContext context = new GlyphTextMarkerServiceMouseProcessor.GlyphTextMarkerMouseProcessorContext(host, wpfTextViewMargin, line2, markers2, this);
				IGlyphTextMarkerMouseProcessor[] array2 = this.glyphTextMarkerMouseProcessors;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].OnMouseLeftButtonDown(context, e);
					if (e.Handled)
					{
						return;
					}
				}
			}
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x000261B4 File Offset: 0x000243B4
		public override void PostprocessMouseLeftButtonUp(MouseButtonEventArgs e)
		{
			this.CloseToolTip(true);
			IWpfTextViewLine line = this.GetLine(e);
			if (line == null)
			{
				return;
			}
			IGlyphTextMarkerImpl[] markers = this.glyphTextViewMarkerService.GetSortedGlyphTextMarkers(line);
			IGlyphTextMarkerHandlerContext glyphTextMarkerHandlerContext = null;
			foreach (IGlyphTextMarkerImpl marker in markers)
			{
				if (marker.Handler.MouseProcessor != null)
				{
					if (glyphTextMarkerHandlerContext == null)
					{
						glyphTextMarkerHandlerContext = new GlyphTextMarkerServiceMouseProcessor.GlyphTextMarkerHandlerContext(this.wpfTextViewHost, this.margin, line, this);
					}
					marker.Handler.MouseProcessor.OnMouseLeftButtonUp(glyphTextMarkerHandlerContext, marker, e);
					if (e.Handled)
					{
						return;
					}
				}
			}
			if (this.glyphTextMarkerMouseProcessors.Length != 0)
			{
				IWpfTextViewHost host = this.wpfTextViewHost;
				IWpfTextViewMargin wpfTextViewMargin = this.margin;
				IWpfTextViewLine line2 = line;
				IGlyphTextMarker[] markers2 = markers;
				GlyphTextMarkerServiceMouseProcessor.GlyphTextMarkerMouseProcessorContext context = new GlyphTextMarkerServiceMouseProcessor.GlyphTextMarkerMouseProcessorContext(host, wpfTextViewMargin, line2, markers2, this);
				IGlyphTextMarkerMouseProcessor[] array2 = this.glyphTextMarkerMouseProcessors;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].OnMouseLeftButtonUp(context, e);
					if (e.Handled)
					{
						return;
					}
				}
			}
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x00026294 File Offset: 0x00024494
		public override void PostprocessMouseRightButtonDown(MouseButtonEventArgs e)
		{
			this.CloseToolTip(true);
			IWpfTextViewLine line = this.GetLine(e);
			if (line == null)
			{
				return;
			}
			IGlyphTextMarkerImpl[] markers = this.glyphTextViewMarkerService.GetSortedGlyphTextMarkers(line);
			IGlyphTextMarkerHandlerContext glyphTextMarkerHandlerContext = null;
			foreach (IGlyphTextMarkerImpl marker in markers)
			{
				if (marker.Handler.MouseProcessor != null)
				{
					if (glyphTextMarkerHandlerContext == null)
					{
						glyphTextMarkerHandlerContext = new GlyphTextMarkerServiceMouseProcessor.GlyphTextMarkerHandlerContext(this.wpfTextViewHost, this.margin, line, this);
					}
					marker.Handler.MouseProcessor.OnMouseRightButtonDown(glyphTextMarkerHandlerContext, marker, e);
					if (e.Handled)
					{
						return;
					}
				}
			}
			if (this.glyphTextMarkerMouseProcessors.Length != 0)
			{
				IWpfTextViewHost host = this.wpfTextViewHost;
				IWpfTextViewMargin wpfTextViewMargin = this.margin;
				IWpfTextViewLine line2 = line;
				IGlyphTextMarker[] markers2 = markers;
				GlyphTextMarkerServiceMouseProcessor.GlyphTextMarkerMouseProcessorContext context = new GlyphTextMarkerServiceMouseProcessor.GlyphTextMarkerMouseProcessorContext(host, wpfTextViewMargin, line2, markers2, this);
				IGlyphTextMarkerMouseProcessor[] array2 = this.glyphTextMarkerMouseProcessors;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].OnMouseRightButtonDown(context, e);
					if (e.Handled)
					{
						return;
					}
				}
			}
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x00026374 File Offset: 0x00024574
		public override void PostprocessMouseRightButtonUp(MouseButtonEventArgs e)
		{
			this.CloseToolTip(true);
			IWpfTextViewLine line = this.GetLine(e);
			if (line == null)
			{
				return;
			}
			IGlyphTextMarkerImpl[] markers = this.glyphTextViewMarkerService.GetSortedGlyphTextMarkers(line);
			IGlyphTextMarkerHandlerContext glyphTextMarkerHandlerContext = null;
			foreach (IGlyphTextMarkerImpl marker in markers)
			{
				if (marker.Handler.MouseProcessor != null)
				{
					if (glyphTextMarkerHandlerContext == null)
					{
						glyphTextMarkerHandlerContext = new GlyphTextMarkerServiceMouseProcessor.GlyphTextMarkerHandlerContext(this.wpfTextViewHost, this.margin, line, this);
					}
					marker.Handler.MouseProcessor.OnMouseRightButtonUp(glyphTextMarkerHandlerContext, marker, e);
					if (e.Handled)
					{
						return;
					}
				}
			}
			if (this.glyphTextMarkerMouseProcessors.Length != 0)
			{
				IWpfTextViewHost host = this.wpfTextViewHost;
				IWpfTextViewMargin wpfTextViewMargin = this.margin;
				IWpfTextViewLine line2 = line;
				IGlyphTextMarker[] markers2 = markers;
				GlyphTextMarkerServiceMouseProcessor.GlyphTextMarkerMouseProcessorContext context = new GlyphTextMarkerServiceMouseProcessor.GlyphTextMarkerMouseProcessorContext(host, wpfTextViewMargin, line2, markers2, this);
				IGlyphTextMarkerMouseProcessor[] array2 = this.glyphTextMarkerMouseProcessors;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].OnMouseRightButtonUp(context, e);
					if (e.Handled)
					{
						return;
					}
				}
			}
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x00026454 File Offset: 0x00024654
		public override void PostprocessMouseMove(MouseEventArgs e)
		{
			this.UpdateLine(e);
			IWpfTextViewLine line = this.GetLine(e);
			if (line == null)
			{
				return;
			}
			IGlyphTextMarkerImpl[] markers = this.glyphTextViewMarkerService.GetSortedGlyphTextMarkers(line);
			IGlyphTextMarkerHandlerContext glyphTextMarkerHandlerContext = null;
			foreach (IGlyphTextMarkerImpl marker in markers)
			{
				if (marker.Handler.MouseProcessor != null)
				{
					if (glyphTextMarkerHandlerContext == null)
					{
						glyphTextMarkerHandlerContext = new GlyphTextMarkerServiceMouseProcessor.GlyphTextMarkerHandlerContext(this.wpfTextViewHost, this.margin, line, this);
					}
					marker.Handler.MouseProcessor.OnMouseMove(glyphTextMarkerHandlerContext, marker, e);
					if (e.Handled)
					{
						return;
					}
				}
			}
			if (this.glyphTextMarkerMouseProcessors.Length != 0)
			{
				IWpfTextViewHost host = this.wpfTextViewHost;
				IWpfTextViewMargin wpfTextViewMargin = this.margin;
				IWpfTextViewLine line2 = line;
				IGlyphTextMarker[] markers2 = markers;
				GlyphTextMarkerServiceMouseProcessor.GlyphTextMarkerMouseProcessorContext context = new GlyphTextMarkerServiceMouseProcessor.GlyphTextMarkerMouseProcessorContext(host, wpfTextViewMargin, line2, markers2, this);
				IGlyphTextMarkerMouseProcessor[] array2 = this.glyphTextMarkerMouseProcessors;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].OnMouseMove(context, e);
					if (e.Handled)
					{
						return;
					}
				}
			}
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x00026534 File Offset: 0x00024734
		public override void PostprocessMouseEnter(MouseEventArgs e)
		{
			if (this.glyphTextMarkerMouseProcessors.Length != 0)
			{
				IWpfTextViewLine line = this.GetLine(e);
				if (line == null)
				{
					return;
				}
				IGlyphTextMarkerImpl[] markers = this.glyphTextViewMarkerService.GetSortedGlyphTextMarkers(line);
				IWpfTextViewHost host = this.wpfTextViewHost;
				IWpfTextViewMargin wpfTextViewMargin = this.margin;
				IWpfTextViewLine line2 = line;
				IGlyphTextMarker[] markers2 = markers;
				GlyphTextMarkerServiceMouseProcessor.GlyphTextMarkerMouseProcessorContext context = new GlyphTextMarkerServiceMouseProcessor.GlyphTextMarkerMouseProcessorContext(host, wpfTextViewMargin, line2, markers2, this);
				IGlyphTextMarkerMouseProcessor[] array = this.glyphTextMarkerMouseProcessors;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].OnMouseEnter(context, e);
					if (e.Handled)
					{
						return;
					}
				}
			}
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x000265AC File Offset: 0x000247AC
		public override void PostprocessMouseLeave(MouseEventArgs e)
		{
			this.CloseToolTip(true);
			if (this.glyphTextMarkerMouseProcessors.Length != 0)
			{
				IWpfTextViewLine line = this.GetLine(e);
				if (line == null)
				{
					return;
				}
				IGlyphTextMarkerImpl[] markers = this.glyphTextViewMarkerService.GetSortedGlyphTextMarkers(line);
				IWpfTextViewHost host = this.wpfTextViewHost;
				IWpfTextViewMargin wpfTextViewMargin = this.margin;
				IWpfTextViewLine line2 = line;
				IGlyphTextMarker[] markers2 = markers;
				GlyphTextMarkerServiceMouseProcessor.GlyphTextMarkerMouseProcessorContext context = new GlyphTextMarkerServiceMouseProcessor.GlyphTextMarkerMouseProcessorContext(host, wpfTextViewMargin, line2, markers2, this);
				IGlyphTextMarkerMouseProcessor[] array = this.glyphTextMarkerMouseProcessors;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].OnMouseLeave(context, e);
					if (e.Handled)
					{
						return;
					}
				}
			}
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x00026629 File Offset: 0x00024829
		private void UpdateToolTipLine()
		{
			this.UpdateLine(new MouseEventArgs(Mouse.PrimaryDevice, 0));
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x0002663C File Offset: 0x0002483C
		private void UpdateLine(MouseEventArgs e)
		{
			IWpfTextViewLine line = this.GetLine(e);
			if (line == null)
			{
				this.CloseToolTip(true);
				return;
			}
			if (this.toolTipLine != line)
			{
				this.CloseToolTip(true);
				this.toolTipLine = line;
				this.toolTipDispatcherTimer.Interval = TimeSpan.FromMilliseconds(150.0);
				this.toolTipDispatcherTimer.Start();
			}
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x00026697 File Offset: 0x00024897
		private void ClosePopup()
		{
			this.popup.IsOpen = false;
			this.popup.Visibility = Visibility.Collapsed;
			this.popup.Child = null;
			this.popupMarker = null;
			this.popupTopViewLinePosition = -1;
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x000266CB File Offset: 0x000248CB
		private void CloseToolTip(bool clearLine = true)
		{
			if (this.toolTip != null)
			{
				this.toolTip.IsOpen = false;
			}
			this.toolTip = null;
			this.toolTipMarker = null;
			if (clearLine)
			{
				this.toolTipLine = null;
			}
			this.toolTipDispatcherTimer.Stop();
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x00026704 File Offset: 0x00024904
		private void ToolTipDispatcherTimer_Tick(object sender, EventArgs e)
		{
			if (this.wpfTextViewHost.IsClosed || this.toolTipLine == null || this.toolTipDispatcherTimer != sender)
			{
				this.CloseToolTip(true);
				return;
			}
			this.CloseToolTip(false);
			this.UpdateToolTipContent(this.toolTipLine);
			this.UpdatePopupContent(this.toolTipLine);
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x00026758 File Offset: 0x00024958
		private void UpdateToolTipContent(IWpfTextViewLine line)
		{
			IGlyphTextMarkerHandlerContext glyphTextMarkerHandlerContext = null;
			foreach (IGlyphTextMarkerImpl marker in this.glyphTextViewMarkerService.GetSortedGlyphTextMarkers(line))
			{
				if (glyphTextMarkerHandlerContext == null)
				{
					glyphTextMarkerHandlerContext = new GlyphTextMarkerServiceMouseProcessor.GlyphTextMarkerHandlerContext(this.wpfTextViewHost, this.margin, line, this);
				}
				GlyphTextMarkerToolTip toolTipInfo = marker.Handler.GetToolTipContent(glyphTextMarkerHandlerContext, marker);
				if (toolTipInfo != null)
				{
					this.toolTipMarker = marker;
					this.toolTip = new ToolTip();
					PopupHelper.SetScaleTransform(this.wpfTextViewHost.TextView, this.toolTip);
					string toolTipContentString = toolTipInfo.Content as string;
					if (toolTipContentString != null)
					{
						this.toolTip.Content = new TextBlock
						{
							Text = toolTipContentString,
							TextWrapping = TextWrapping.Wrap
						};
					}
					else
					{
						this.toolTip.Content = toolTipInfo.Content;
					}
					Style toolTipStyle = toolTipInfo.Style as Style;
					if (toolTipStyle != null)
					{
						this.toolTip.Style = toolTipStyle;
					}
					else
					{
						this.toolTip.SetResourceReference(FrameworkElement.StyleProperty, toolTipInfo.Style ?? "GlyphTextMarkerToolTipStyle");
					}
					this.toolTip.Placement = PlacementMode.Relative;
					this.toolTip.PlacementTarget = this.margin.VisualElement;
					this.toolTip.HorizontalOffset = 0.0;
					this.toolTip.VerticalOffset = this.toolTipLine.TextBottom - this.wpfTextViewHost.TextView.ViewportTop + 1.0;
					this.toolTip.IsOpen = true;
					return;
				}
			}
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x000268DC File Offset: 0x00024ADC
		private void UpdatePopupContent(IWpfTextViewLine line)
		{
			IGlyphTextMarkerHandlerContext glyphTextMarkerHandlerContext = null;
			foreach (IGlyphTextMarkerImpl marker in this.glyphTextViewMarkerService.GetSortedGlyphTextMarkers(line))
			{
				if (glyphTextMarkerHandlerContext == null)
				{
					glyphTextMarkerHandlerContext = new GlyphTextMarkerServiceMouseProcessor.GlyphTextMarkerHandlerContext(this.wpfTextViewHost, this.margin, line, this);
				}
				FrameworkElement popupContent = marker.Handler.GetPopupContent(glyphTextMarkerHandlerContext, marker);
				if (popupContent != null)
				{
					this.AddPopupContent(line, marker, popupContent);
					return;
				}
			}
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x00026940 File Offset: 0x00024B40
		private void AddPopupContent(IWpfTextViewLine line, IGlyphTextMarker marker, FrameworkElement popupContent)
		{
			this.popup.IsOpen = false;
			this.popupTopViewLinePosition = this.wpfTextViewHost.TextView.TextViewLines.FirstVisibleLine.Start.Position;
			this.popupMarker = marker;
			this.popup.Child = popupContent;
			this.popup.Placement = PlacementMode.Relative;
			this.popup.PlacementTarget = this.margin.VisualElement;
			this.popup.HorizontalOffset = this.margin.VisualElement.Width - 1.0;
			double popupContentHeight = popupContent.Height;
			if (double.IsNaN(popupContentHeight))
			{
				popupContentHeight = 0.0;
			}
			this.popup.VerticalOffset = line.TextTop - this.wpfTextViewHost.TextView.ViewportTop + 1.0 - popupContentHeight;
			this.popup.Visibility = Visibility.Visible;
			PopupHelper.SetScaleTransform(this.wpfTextViewHost.TextView, this.popup);
			this.popup.IsOpen = true;
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x00026A50 File Offset: 0x00024C50
		private void TextView_LayoutChanged(object sender, TextViewLayoutChangedEventArgs e)
		{
			bool flag = this.toolTipLine != null || this.popup.IsOpen;
			if (this.popup.IsOpen)
			{
				if (e.OldSnapshot != e.NewSnapshot)
				{
					this.ClosePopup();
				}
				if (e.VerticalTranslation)
				{
					this.ClosePopup();
				}
				if (this.popupTopViewLinePosition != this.wpfTextViewHost.TextView.TextViewLines.FirstVisibleLine.Start.Position)
				{
					this.ClosePopup();
				}
			}
			if (flag)
			{
				this.UpdateToolTipLine();
			}
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x00026ADA File Offset: 0x00024CDA
		void IGlyphTextMarkerListener.OnAdded(IEnumerable<IGlyphTextMarkerImpl> markers)
		{
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x00026ADC File Offset: 0x00024CDC
		void IGlyphTextMarkerListener.OnRemoved(IEnumerable<IGlyphTextMarkerImpl> markers)
		{
			bool refresh = false;
			bool closePopup = false;
			bool closeToolTip = false;
			foreach (IGlyphTextMarkerImpl marker in markers)
			{
				if (this.popupMarker == marker)
				{
					closePopup = true;
					refresh = true;
				}
				if (this.toolTipMarker == marker)
				{
					closeToolTip = true;
					refresh = true;
				}
			}
			if (closePopup)
			{
				this.ClosePopup();
			}
			if (closeToolTip)
			{
				this.CloseToolTip(true);
			}
			if (refresh)
			{
				this.UpdateToolTipLine();
			}
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x00026B5C File Offset: 0x00024D5C
		private void Popup_Closed(object sender, EventArgs e)
		{
			this.ClosePopup();
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x00026B64 File Offset: 0x00024D64
		private void TextView_Closed(object sender, EventArgs e)
		{
			this.glyphTextViewMarkerService.RemoveGlyphTextMarkerListener(this);
			this.CloseToolTip(true);
			this.ClosePopup();
			this.wpfTextViewHost.TextView.Closed -= this.TextView_Closed;
			this.wpfTextViewHost.TextView.LayoutChanged -= this.TextView_LayoutChanged;
			this.toolTipDispatcherTimer.Tick -= this.ToolTipDispatcherTimer_Tick;
			this.popup.Closed -= this.Popup_Closed;
		}

		// Token: 0x040002BD RID: 701
		private readonly GlyphTextViewMarkerService glyphTextViewMarkerService;

		// Token: 0x040002BE RID: 702
		private readonly IWpfTextViewHost wpfTextViewHost;

		// Token: 0x040002BF RID: 703
		private readonly IWpfTextViewMargin margin;

		// Token: 0x040002C0 RID: 704
		private readonly IGlyphTextMarkerMouseProcessor[] glyphTextMarkerMouseProcessors;

		// Token: 0x040002C1 RID: 705
		private readonly Popup popup;

		// Token: 0x040002C2 RID: 706
		private IGlyphTextMarker popupMarker;

		// Token: 0x040002C3 RID: 707
		private int popupTopViewLinePosition;

		// Token: 0x040002C4 RID: 708
		private ToolTip toolTip;

		// Token: 0x040002C5 RID: 709
		private IGlyphTextMarker toolTipMarker;

		// Token: 0x040002C6 RID: 710
		private IWpfTextViewLine toolTipLine;

		// Token: 0x040002C7 RID: 711
		private readonly DispatcherTimer toolTipDispatcherTimer;

		// Token: 0x040002C8 RID: 712
		private const int TOOLTIP_WAIT_MILLISECONDS = 150;

		// Token: 0x020007D7 RID: 2007
		private sealed class GlyphTextMarkerHandlerContext : IGlyphTextMarkerHandlerContext
		{
			// Token: 0x1700104B RID: 4171
			// (get) Token: 0x06003BA8 RID: 15272 RVA: 0x000E6C7E File Offset: 0x000E4E7E
			public IWpfTextViewHost Host { get; }

			// Token: 0x1700104C RID: 4172
			// (get) Token: 0x06003BA9 RID: 15273 RVA: 0x000E6C86 File Offset: 0x000E4E86
			public IWpfTextView TextView
			{
				get
				{
					return this.Host.TextView;
				}
			}

			// Token: 0x1700104D RID: 4173
			// (get) Token: 0x06003BAA RID: 15274 RVA: 0x000E6C93 File Offset: 0x000E4E93
			public IWpfTextViewMargin Margin { get; }

			// Token: 0x1700104E RID: 4174
			// (get) Token: 0x06003BAB RID: 15275 RVA: 0x000E6C9B File Offset: 0x000E4E9B
			public IWpfTextViewLine Line { get; }

			// Token: 0x1700104F RID: 4175
			// (get) Token: 0x06003BAC RID: 15276 RVA: 0x000E6CA3 File Offset: 0x000E4EA3
			public IGlyphTextMarkerSpanProvider SpanProvider { get; }

			// Token: 0x06003BAD RID: 15277 RVA: 0x000E6CAB File Offset: 0x000E4EAB
			public GlyphTextMarkerHandlerContext(IWpfTextViewHost host, IWpfTextViewMargin margin, IWpfTextViewLine line, IGlyphTextMarkerSpanProvider spanProvider)
			{
				this.Host = host;
				this.Margin = margin;
				this.Line = line;
				this.SpanProvider = spanProvider;
			}
		}

		// Token: 0x020007D8 RID: 2008
		private sealed class GlyphTextMarkerMouseProcessorContext : IGlyphTextMarkerMouseProcessorContext
		{
			// Token: 0x17001050 RID: 4176
			// (get) Token: 0x06003BAE RID: 15278 RVA: 0x000E6CD0 File Offset: 0x000E4ED0
			public IWpfTextViewHost Host { get; }

			// Token: 0x17001051 RID: 4177
			// (get) Token: 0x06003BAF RID: 15279 RVA: 0x000E6CD8 File Offset: 0x000E4ED8
			public IWpfTextView TextView
			{
				get
				{
					return this.Host.TextView;
				}
			}

			// Token: 0x17001052 RID: 4178
			// (get) Token: 0x06003BB0 RID: 15280 RVA: 0x000E6CE5 File Offset: 0x000E4EE5
			public IWpfTextViewMargin Margin { get; }

			// Token: 0x17001053 RID: 4179
			// (get) Token: 0x06003BB1 RID: 15281 RVA: 0x000E6CED File Offset: 0x000E4EED
			public IWpfTextViewLine Line { get; }

			// Token: 0x17001054 RID: 4180
			// (get) Token: 0x06003BB2 RID: 15282 RVA: 0x000E6CF5 File Offset: 0x000E4EF5
			public IGlyphTextMarker[] Markers { get; }

			// Token: 0x17001055 RID: 4181
			// (get) Token: 0x06003BB3 RID: 15283 RVA: 0x000E6CFD File Offset: 0x000E4EFD
			public IGlyphTextMarkerSpanProvider SpanProvider { get; }

			// Token: 0x06003BB4 RID: 15284 RVA: 0x000E6D05 File Offset: 0x000E4F05
			public GlyphTextMarkerMouseProcessorContext(IWpfTextViewHost host, IWpfTextViewMargin margin, IWpfTextViewLine line, IGlyphTextMarker[] markers, IGlyphTextMarkerSpanProvider spanProvider)
			{
				this.Host = host;
				this.Margin = margin;
				this.Line = line;
				this.Markers = markers;
				this.SpanProvider = spanProvider;
			}
		}
	}
}
