using System;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Text.Tagging.Xml
{
	// Token: 0x0200005C RID: 92
	internal readonly struct XmlSpanKind
	{
		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x0600031E RID: 798 RVA: 0x00010F2B File Offset: 0x0000F12B
		public Span Span { get; }

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x0600031F RID: 799 RVA: 0x00010F33 File Offset: 0x0000F133
		public XmlKind Kind { get; }

		// Token: 0x06000320 RID: 800 RVA: 0x00010F3B File Offset: 0x0000F13B
		public XmlSpanKind(Span span, XmlKind kind)
		{
			this.Span = span;
			this.Kind = kind;
		}
	}
}
