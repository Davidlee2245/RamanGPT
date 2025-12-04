using System;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Text.Tagging.Xml
{
	// Token: 0x02000056 RID: 86
	internal readonly struct XamlSpan
	{
		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060002FF RID: 767 RVA: 0x000107ED File Offset: 0x0000E9ED
		public SnapshotSpan Span { get; }

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000300 RID: 768 RVA: 0x000107F5 File Offset: 0x0000E9F5
		public XamlKind Kind { get; }

		// Token: 0x06000301 RID: 769 RVA: 0x000107FD File Offset: 0x0000E9FD
		public XamlSpan(SnapshotSpan span, XamlKind kind)
		{
			this.Span = span;
			this.Kind = kind;
		}
	}
}
