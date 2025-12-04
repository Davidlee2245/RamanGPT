using System;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000143 RID: 323
	internal readonly struct SpanAndClassificationType
	{
		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000A9E RID: 2718 RVA: 0x00031A6C File Offset: 0x0002FC6C
		public int Offset { get; }

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000A9F RID: 2719 RVA: 0x00031A74 File Offset: 0x0002FC74
		public int Length { get; }

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000AA0 RID: 2720 RVA: 0x00031A7C File Offset: 0x0002FC7C
		public IClassificationType ClassificationType { get; }

		// Token: 0x06000AA1 RID: 2721 RVA: 0x00031A84 File Offset: 0x0002FC84
		public SpanAndClassificationType(int offset, int length, IClassificationType classificationType)
		{
			this.Offset = offset;
			this.Length = length;
			this.ClassificationType = classificationType;
		}
	}
}
