using System;

namespace MS.Internal.Ink.InkSerializedFormat
{
	// Token: 0x02000368 RID: 872
	internal struct GorillaAlgoByte
	{
		// Token: 0x0600246A RID: 9322 RVA: 0x00102B9B File Offset: 0x0010119B
		public GorillaAlgoByte(uint bitCount, uint padCount)
		{
			this.BitCount = bitCount;
			this.PadCount = padCount;
		}

		// Token: 0x04001762 RID: 5986
		public uint BitCount;

		// Token: 0x04001763 RID: 5987
		public uint PadCount;
	}
}
