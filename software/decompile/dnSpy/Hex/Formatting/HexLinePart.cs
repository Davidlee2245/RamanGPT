using System;
using System.Windows.Media.TextFormatting;
using dnSpy.Contracts.Hex.Formatting;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Hex.Formatting
{
	// Token: 0x02000399 RID: 921
	internal readonly struct HexLinePart
	{
		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x06001F67 RID: 8039 RVA: 0x0007AF38 File Offset: 0x00079138
		public int ColumnLength
		{
			get
			{
				if (this.AdornmentElement == null)
				{
					return this.Span.Length;
				}
				return 1;
			}
		}

		// Token: 0x06001F68 RID: 8040 RVA: 0x0007AF5D File Offset: 0x0007915D
		public HexLinePart(int index, int column, Span span, HexAdornmentElement adornmentElement, TextRunProperties textRunProperties)
		{
			this.Index = index;
			this.Column = column;
			this.Span = span;
			this.AdornmentElement = adornmentElement;
			this.TextRunProperties = textRunProperties;
		}

		// Token: 0x06001F69 RID: 8041 RVA: 0x0007AF84 File Offset: 0x00079184
		public HexLinePart(int index, int column, Span span, TextRunProperties textRunProperties)
		{
			this.Index = index;
			this.Column = column;
			this.Span = span;
			this.AdornmentElement = null;
			this.TextRunProperties = textRunProperties;
		}

		// Token: 0x06001F6A RID: 8042 RVA: 0x0007AFAC File Offset: 0x000791AC
		public bool BelongsTo(int lineIndex)
		{
			if (this.AdornmentElement == null || this.Span.Length != 0)
			{
				return this.Span.Start <= lineIndex && lineIndex < this.Span.End;
			}
			PositionAffinity affinity = this.AdornmentElement.Affinity;
			if (affinity == PositionAffinity.Predecessor)
			{
				return (this.Span.Start == 0 && lineIndex == 0) || this.Span.Start == lineIndex + 1;
			}
			if (affinity != PositionAffinity.Successor)
			{
				throw new InvalidOperationException(string.Format("Invalid {0}: {1}", "PositionAffinity", this.AdornmentElement.Affinity));
			}
			return this.Span.Start == lineIndex;
		}

		// Token: 0x06001F6B RID: 8043 RVA: 0x0007B06C File Offset: 0x0007926C
		public override string ToString()
		{
			if (this.AdornmentElement != null)
			{
				return this.Span.ToString() + " " + this.AdornmentElement.ToString();
			}
			return this.Span.ToString();
		}

		// Token: 0x04000B96 RID: 2966
		public readonly int Column;

		// Token: 0x04000B97 RID: 2967
		public readonly Span Span;

		// Token: 0x04000B98 RID: 2968
		public readonly HexAdornmentElement AdornmentElement;

		// Token: 0x04000B99 RID: 2969
		public readonly TextRunProperties TextRunProperties;

		// Token: 0x04000B9A RID: 2970
		public readonly int Index;
	}
}
