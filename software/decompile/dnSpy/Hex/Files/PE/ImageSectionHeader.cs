using System;

namespace dnSpy.Hex.Files.PE
{
	// Token: 0x020003B0 RID: 944
	internal readonly struct ImageSectionHeader
	{
		// Token: 0x1700094D RID: 2381
		// (get) Token: 0x06002016 RID: 8214 RVA: 0x0007E1DD File Offset: 0x0007C3DD
		public uint VirtualSize { get; }

		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x06002017 RID: 8215 RVA: 0x0007E1E5 File Offset: 0x0007C3E5
		public uint VirtualAddress { get; }

		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x06002018 RID: 8216 RVA: 0x0007E1ED File Offset: 0x0007C3ED
		public uint SizeOfRawData { get; }

		// Token: 0x17000950 RID: 2384
		// (get) Token: 0x06002019 RID: 8217 RVA: 0x0007E1F5 File Offset: 0x0007C3F5
		public uint PointerToRawData { get; }

		// Token: 0x0600201A RID: 8218 RVA: 0x0007E1FD File Offset: 0x0007C3FD
		public ImageSectionHeader(uint virtualSize, uint virtualAddress, uint sizeOfRawData, uint pointerToRawData)
		{
			this.VirtualSize = virtualSize;
			this.VirtualAddress = virtualAddress;
			this.SizeOfRawData = sizeOfRawData;
			this.PointerToRawData = pointerToRawData;
		}
	}
}
