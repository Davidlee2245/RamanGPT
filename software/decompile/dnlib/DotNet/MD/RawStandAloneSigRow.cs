using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000282 RID: 642
	public readonly struct RawStandAloneSigRow
	{
		// Token: 0x06001EDF RID: 7903 RVA: 0x0005EF97 File Offset: 0x0005D197
		public RawStandAloneSigRow(uint Signature)
		{
			this.Signature = Signature;
		}

		// Token: 0x1700090C RID: 2316
		public uint this[int index]
		{
			get
			{
				uint result;
				if (index == 0)
				{
					result = this.Signature;
				}
				else
				{
					result = 0U;
				}
				return result;
			}
		}

		// Token: 0x04000C22 RID: 3106
		public readonly uint Signature;
	}
}
