using System;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Text.Operations
{
	// Token: 0x02000079 RID: 121
	internal readonly struct ChangeInfo
	{
		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x0001354D File Offset: 0x0001174D
		public INormalizedTextChangeCollection Collection { get; }

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000434 RID: 1076 RVA: 0x00013555 File Offset: 0x00011755
		public int BeforeVersionNumber { get; }

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x0001355D File Offset: 0x0001175D
		public int AfterVersionNumber { get; }

		// Token: 0x06000436 RID: 1078 RVA: 0x00013565 File Offset: 0x00011765
		public ChangeInfo(INormalizedTextChangeCollection collection, int beforeVersionNumber, int afterVersionNumber)
		{
			this.Collection = collection;
			this.BeforeVersionNumber = beforeVersionNumber;
			this.AfterVersionNumber = afterVersionNumber;
		}
	}
}
