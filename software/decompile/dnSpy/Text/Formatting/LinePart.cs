using System;
using System.Windows.Media.TextFormatting;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Formatting
{
	// Token: 0x020000AB RID: 171
	internal readonly struct LinePart
	{
		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000653 RID: 1619 RVA: 0x0001CA5C File Offset: 0x0001AC5C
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

		// Token: 0x06000654 RID: 1620 RVA: 0x0001CA81 File Offset: 0x0001AC81
		public LinePart(int index, int column, Span span, IAdornmentElement adornmentElement, TextRunProperties textRunProperties)
		{
			this.Index = index;
			this.Column = column;
			this.Span = span;
			this.AdornmentElement = adornmentElement;
			this.TextRunProperties = textRunProperties;
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x0001CAA8 File Offset: 0x0001ACA8
		public LinePart(int index, int column, Span span, TextRunProperties textRunProperties)
		{
			this.Index = index;
			this.Column = column;
			this.Span = span;
			this.AdornmentElement = null;
			this.TextRunProperties = textRunProperties;
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x0001CAD0 File Offset: 0x0001ACD0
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

		// Token: 0x06000657 RID: 1623 RVA: 0x0001CB90 File Offset: 0x0001AD90
		public override string ToString()
		{
			if (this.AdornmentElement != null)
			{
				return this.Span.ToString() + " " + this.AdornmentElement.ToString();
			}
			return this.Span.ToString();
		}

		// Token: 0x040001FA RID: 506
		public readonly int Column;

		// Token: 0x040001FB RID: 507
		public readonly Span Span;

		// Token: 0x040001FC RID: 508
		public readonly IAdornmentElement AdornmentElement;

		// Token: 0x040001FD RID: 509
		public readonly TextRunProperties TextRunProperties;

		// Token: 0x040001FE RID: 510
		public readonly int Index;
	}
}
