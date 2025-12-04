using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200012C RID: 300
	internal static class MarkerHelper
	{
		// Token: 0x060009B0 RID: 2480 RVA: 0x0002C218 File Offset: 0x0002A418
		public static bool IsMultiLineSpan(ITextView textView, SnapshotSpan bufferSpan)
		{
			ITextViewLine textViewLineContainingBufferPosition = textView.GetTextViewLineContainingBufferPosition(bufferSpan.Start);
			ITextViewLine line2 = textView.GetTextViewLineContainingBufferPosition(bufferSpan.End);
			return textViewLineContainingBufferPosition.ExtentIncludingLineBreak != line2.ExtentIncludingLineBreak;
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x0002C250 File Offset: 0x0002A450
		public static Geometry CreateGeometry(IWpfTextView textView, VirtualSnapshotSpan span, bool isMultiLine, bool clipToViewport = false)
		{
			Thickness padding = isMultiLine ? MarkerHelper.LineMarkerPadding : MarkerHelper.TextMarkerPadding;
			VirtualSnapshotPoint pos = span.Start;
			PathGeometry geo = null;
			bool createOutlinedPath = false;
			while (pos <= span.End)
			{
				IWpfTextViewLine line = textView.GetTextViewLineContainingBufferPosition(pos.Position);
				bool useVspaces = line.IsLastDocumentLine();
				VirtualSnapshotSpan lineExtent = new VirtualSnapshotSpan(new VirtualSnapshotPoint(line.Start), new VirtualSnapshotPoint(line.EndIncludingLineBreak, useVspaces ? span.End.VirtualSpaces : 0));
				VirtualSnapshotSpan? extentTmp = lineExtent.Intersection(new VirtualSnapshotSpan(pos, span.End));
				if (line.VisibilityState != VisibilityState.Unattached && extentTmp != null && extentTmp.Value.Length != 0)
				{
					VirtualSnapshotSpan extent = extentTmp.Value;
					Collection<TextBounds> textBounds;
					if (extent.Start.IsInVirtualSpace)
					{
						double leading = line.TextRight + (double)extent.Start.VirtualSpaces * textView.FormattedLineSource.ColumnWidth;
						double width = line.EndOfLineWidth;
						int vspaces = span.End.VirtualSpaces - span.Start.VirtualSpaces;
						if (vspaces > 0)
						{
							width = (double)vspaces * textView.FormattedLineSource.ColumnWidth;
						}
						textBounds = new Collection<TextBounds>();
						textBounds.Add(new TextBounds(leading, line.Top, width, line.Height, line.TextTop, line.TextHeight));
					}
					else if (extent.End.IsInVirtualSpace)
					{
						textBounds = line.GetNormalizedTextBounds(extent.SnapshotSpan);
						double width2 = (double)extent.End.VirtualSpaces * textView.FormattedLineSource.ColumnWidth;
						textBounds.Add(new TextBounds(line.TextRight, line.Top, width2, line.Height, line.TextTop, line.TextHeight));
					}
					else
					{
						textBounds = line.GetNormalizedTextBounds(extent.SnapshotSpan);
					}
					MarkerHelper.AddGeometries(textView, textBounds, isMultiLine, clipToViewport, padding, SystemParameters.CaretWidth, ref geo, ref createOutlinedPath);
				}
				if (line.IsLastDocumentLine())
				{
					break;
				}
				pos = new VirtualSnapshotPoint(line.GetPointAfterLineBreak());
			}
			if (createOutlinedPath)
			{
				geo = geo.GetOutlinedPathGeometry();
			}
			if (geo != null && geo.CanFreeze)
			{
				geo.Freeze();
			}
			return geo;
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x0002C4AC File Offset: 0x0002A6AC
		public static Geometry CreateBoxGeometry(IWpfTextView textView, IList<VirtualSnapshotSpan> spans, bool isMultiLine, bool clipToViewport = false)
		{
			Thickness padding = isMultiLine ? MarkerHelper.LineMarkerPadding : MarkerHelper.TextMarkerPadding;
			PathGeometry geo = null;
			bool createOutlinedPath = false;
			foreach (VirtualSnapshotSpan span in spans)
			{
				IWpfTextViewLine line = textView.GetTextViewLineContainingBufferPosition(span.SnapshotSpan.Start);
				VirtualSnapshotSpan lineExtent = new VirtualSnapshotSpan(new VirtualSnapshotPoint(line.Start), new VirtualSnapshotPoint(line.EndIncludingLineBreak, span.End.VirtualSpaces));
				VirtualSnapshotSpan? extentTmp = lineExtent.Intersection(span);
				if (line.VisibilityState != VisibilityState.Unattached && extentTmp != null)
				{
					VirtualSnapshotSpan extent = extentTmp.Value;
					Collection<TextBounds> textBounds;
					if (extent.Start.IsInVirtualSpace)
					{
						double leading = line.TextRight + (double)extent.Start.VirtualSpaces * textView.FormattedLineSource.ColumnWidth;
						double width = line.EndOfLineWidth;
						int vspaces = span.End.VirtualSpaces - span.Start.VirtualSpaces;
						if (vspaces > 0)
						{
							width = (double)vspaces * textView.FormattedLineSource.ColumnWidth;
						}
						textBounds = new Collection<TextBounds>();
						textBounds.Add(new TextBounds(leading, line.Top, width, line.Height, line.TextTop, line.TextHeight));
					}
					else if (extent.End.IsInVirtualSpace)
					{
						textBounds = line.GetNormalizedTextBounds(extent.SnapshotSpan);
						double width2 = (double)extent.End.VirtualSpaces * textView.FormattedLineSource.ColumnWidth;
						textBounds.Add(new TextBounds(line.TextRight, line.Top, width2, line.Height, line.TextTop, line.TextHeight));
					}
					else
					{
						textBounds = line.GetNormalizedTextBounds(extent.SnapshotSpan);
					}
					MarkerHelper.AddGeometries(textView, textBounds, isMultiLine, clipToViewport, padding, SystemParameters.CaretWidth, ref geo, ref createOutlinedPath);
				}
			}
			if (createOutlinedPath)
			{
				geo = geo.GetOutlinedPathGeometry();
			}
			if (geo != null && geo.CanFreeze)
			{
				geo.Freeze();
			}
			return geo;
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x0002C6F4 File Offset: 0x0002A8F4
		public static void AddGeometries(IWpfTextView textView, Collection<TextBounds> textBounds, bool isLineGeometry, bool clipToViewport, Thickness padding, double minWidth, ref PathGeometry geo, ref bool createOutlinedPath)
		{
			foreach (TextBounds bounds in textBounds)
			{
				double left = bounds.Left - padding.Left;
				double right = bounds.Right + padding.Right;
				double top;
				double bottom;
				if (isLineGeometry)
				{
					top = bounds.Top - padding.Top;
					bottom = bounds.Bottom + padding.Bottom;
				}
				else
				{
					top = bounds.TextTop - padding.Top;
					bottom = bounds.TextBottom + padding.Bottom;
				}
				if (right - left < minWidth)
				{
					right = left + minWidth;
				}
				if (clipToViewport)
				{
					left = Math.Max(left, textView.ViewportLeft);
					right = Math.Min(right, textView.ViewportRight);
				}
				if (right > left && bottom > top)
				{
					double width = Math.Min(right - left, 1000000.0);
					double height = Math.Min(bottom - top, 1000000.0);
					if (geo == null)
					{
						geo = new PathGeometry
						{
							FillRule = FillRule.Nonzero
						};
					}
					else
					{
						createOutlinedPath = true;
					}
					geo.AddGeometry(new RectangleGeometry(new Rect(left, top, width, height)));
				}
			}
		}

		// Token: 0x04000340 RID: 832
		public static readonly Thickness LineMarkerPadding = default(Thickness);

		// Token: 0x04000341 RID: 833
		public static readonly Thickness TextMarkerPadding = new Thickness(0.0, 0.0, 0.0, 1.0);
	}
}
