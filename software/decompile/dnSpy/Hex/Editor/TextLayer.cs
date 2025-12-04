using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Formatting;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200046B RID: 1131
	internal sealed class TextLayer : UIElement
	{
		// Token: 0x06002592 RID: 9618 RVA: 0x0009E210 File Offset: 0x0009C410
		public TextLayer(HexAdornmentLayer adornmentLayer)
		{
			if (adornmentLayer == null)
			{
				throw new ArgumentNullException("adornmentLayer");
			}
			this.lines = new List<TextLayer.LineInfo>();
			adornmentLayer.AddAdornment(AdornmentPositioningBehavior.OwnerControlled, null, null, this, null);
		}

		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x06002593 RID: 9619 RVA: 0x0009E250 File Offset: 0x0009C450
		protected override int VisualChildrenCount
		{
			get
			{
				return this.lines.Count;
			}
		}

		// Token: 0x06002594 RID: 9620 RVA: 0x0009E260 File Offset: 0x0009C460
		protected override Visual GetVisualChild(int index)
		{
			return this.lines[index].Visual;
		}

		// Token: 0x06002595 RID: 9621 RVA: 0x0009E284 File Offset: 0x0009C484
		public void AddVisibleLines(List<WpfHexViewLine> allVisibleLines)
		{
			HashSet<HexFormattedLine> currentLinesHash = new HashSet<HexFormattedLine>();
			foreach (TextLayer.LineInfo info in this.lines)
			{
				currentLinesHash.Add(info.Line);
			}
			HashSet<HexFormattedLine> newLinesHash = new HashSet<HexFormattedLine>(allVisibleLines.Cast<HexFormattedLine>());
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
			foreach (WpfHexViewLine wpfHexViewLine in allVisibleLines)
			{
				HexFormattedLine line = (HexFormattedLine)wpfHexViewLine;
				this.lines.Add(new TextLayer.LineInfo(line));
				if (!currentLinesHash.Contains(line))
				{
					base.AddVisualChild(line.GetOrCreateVisual());
				}
			}
		}

		// Token: 0x06002596 RID: 9622 RVA: 0x0009E3D4 File Offset: 0x0009C5D4
		public void Dispose()
		{
		}

		// Token: 0x04000E8E RID: 3726
		private readonly List<TextLayer.LineInfo> lines;

		// Token: 0x02000AAE RID: 2734
		private readonly struct LineInfo
		{
			// Token: 0x170011E5 RID: 4581
			// (get) Token: 0x06004468 RID: 17512 RVA: 0x000FE721 File Offset: 0x000FC921
			public HexFormattedLine Line { get; }

			// Token: 0x170011E6 RID: 4582
			// (get) Token: 0x06004469 RID: 17513 RVA: 0x000FE729 File Offset: 0x000FC929
			public Visual Visual { get; }

			// Token: 0x0600446A RID: 17514 RVA: 0x000FE731 File Offset: 0x000FC931
			public LineInfo(HexFormattedLine line)
			{
				this.Line = line;
				this.Visual = line.GetOrCreateVisual();
			}
		}
	}
}
