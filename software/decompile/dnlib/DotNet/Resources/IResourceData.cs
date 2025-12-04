using System;
using System.IO;
using System.Runtime.Serialization;
using dnlib.IO;

namespace dnlib.DotNet.Resources
{
	// Token: 0x020001BA RID: 442
	public interface IResourceData : IFileSection
	{
		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x06001818 RID: 6168
		ResourceTypeCode Code { get; }

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x06001819 RID: 6169
		// (set) Token: 0x0600181A RID: 6170
		FileOffset StartOffset { get; set; }

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x0600181B RID: 6171
		// (set) Token: 0x0600181C RID: 6172
		FileOffset EndOffset { get; set; }

		// Token: 0x0600181D RID: 6173
		void WriteData(BinaryWriter writer, IFormatter formatter);
	}
}
