using System;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet.Writer
{
	// Token: 0x02000175 RID: 373
	public interface IChunk
	{
		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x060013E9 RID: 5097
		FileOffset FileOffset { get; }

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x060013EA RID: 5098
		RVA RVA { get; }

		// Token: 0x060013EB RID: 5099
		void SetOffset(FileOffset offset, RVA rva);

		// Token: 0x060013EC RID: 5100
		uint GetFileLength();

		// Token: 0x060013ED RID: 5101
		uint GetVirtualSize();

		// Token: 0x060013EE RID: 5102
		void WriteTo(DataWriter writer);
	}
}
