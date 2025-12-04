using System;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000148 RID: 328
	internal sealed class ReplSubBuffer
	{
		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000AB0 RID: 2736 RVA: 0x00031E11 File Offset: 0x00030011
		public ReplBufferKind Kind { get; }

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000AB1 RID: 2737 RVA: 0x00031E19 File Offset: 0x00030019
		public Span Span { get; }

		// Token: 0x06000AB2 RID: 2738 RVA: 0x00031E21 File Offset: 0x00030021
		public ReplSubBuffer(ReplBufferKind kind, int start, int end)
		{
			this.Kind = kind;
			this.Span = Span.FromBounds(start, end);
		}
	}
}
