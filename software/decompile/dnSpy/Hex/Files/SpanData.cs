using System;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex.Files
{
	// Token: 0x020003AC RID: 940
	internal readonly struct SpanData<TData>
	{
		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x06002009 RID: 8201 RVA: 0x0007DF66 File Offset: 0x0007C166
		public HexSpan Span { get; }

		// Token: 0x1700094A RID: 2378
		// (get) Token: 0x0600200A RID: 8202 RVA: 0x0007DF6E File Offset: 0x0007C16E
		public TData Data { get; }

		// Token: 0x0600200B RID: 8203 RVA: 0x0007DF76 File Offset: 0x0007C176
		public SpanData(HexSpan span, TData data)
		{
			this.Span = span;
			this.Data = data;
		}

		// Token: 0x0600200C RID: 8204 RVA: 0x0007DF88 File Offset: 0x0007C188
		public override string ToString()
		{
			return "[" + this.Span.ToString() + "]";
		}
	}
}
