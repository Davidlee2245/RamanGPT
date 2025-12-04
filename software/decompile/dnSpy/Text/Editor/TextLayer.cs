using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000159 RID: 345
	internal sealed class TextLayer : UIElement
	{
		// Token: 0x06000B7A RID: 2938 RVA: 0x000351D4 File Offset: 0x000333D4
		public TextLayer(IAdornmentLayer adornmentLayer)
		{
			if (adornmentLayer == null)
			{
				throw new ArgumentNullException("adornmentLayer");
			}
			this.lines = new List<TextLayer.LineInfo>();
			adornmentLayer.AddAdornment(AdornmentPositioningBehavior.OwnerControlled, null, null, this, null);
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000B7B RID: 2939 RVA: 0x00035214 File Offset: 0x00033414
		protected override int VisualChildrenCount
		{
			get
			{
				return this.lines.Count;
			}
		}

		// Token: 0x06000B7C RID: 2940 RVA: 0x00035224 File Offset: 0x00033424
		protected override Visual GetVisualChild(int index)
		{
			return this.lines[index].Visual;
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x00035248 File Offset: 0x00033448
		public void AddVisibleLines(List<IWpfTextViewLine> allVisibleLines)
		{
			HashSet<IFormattedLine> currentLinesHash = new HashSet<IFormattedLine>();
			foreach (TextLayer.LineInfo info in this.lines)
			{
				currentLinesHash.Add(info.Line);
			}
			HashSet<IFormattedLine> newLinesHash = new HashSet<IFormattedLine>(allVisibleLines.Cast<IFormattedLine>());
			foreach (TextLayer.LineInfo info2 in this.lines)
			{
				if (!newLinesHash.Contains(info2.Line))
				{
					base.RemoveVisualChild(info2.Visual);
					if (info2.Line.IsValid)
					{
						info2.Line.RemoveVisual();
					}
				}
			}
			this.lines.Clear();
			foreach (IWpfTextViewLine wpfTextViewLine in allVisibleLines)
			{
				IFormattedLine line = (IFormattedLine)wpfTextViewLine;
				this.lines.Add(new TextLayer.LineInfo(line));
				if (!currentLinesHash.Contains(line))
				{
					base.AddVisualChild(line.GetOrCreateVisual());
				}
			}
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x00035398 File Offset: 0x00033598
		public void Dispose()
		{
		}

		// Token: 0x040003F8 RID: 1016
		private readonly List<TextLayer.LineInfo> lines;

		// Token: 0x0200080F RID: 2063
		private readonly struct LineInfo
		{
			// Token: 0x17001087 RID: 4231
			// (get) Token: 0x06003CBC RID: 15548 RVA: 0x000EA031 File Offset: 0x000E8231
			public IFormattedLine Line { get; }

			// Token: 0x17001088 RID: 4232
			// (get) Token: 0x06003CBD RID: 15549 RVA: 0x000EA039 File Offset: 0x000E8239
			public Visual Visual { get; }

			// Token: 0x06003CBE RID: 15550 RVA: 0x000EA041 File Offset: 0x000E8241
			public LineInfo(IFormattedLine line)
			{
				this.Line = line;
				this.Visual = line.GetOrCreateVisual();
			}
		}
	}
}
