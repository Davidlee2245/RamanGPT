using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000278 RID: 632
	public readonly struct RawParamPtrRow
	{
		// Token: 0x06001ECB RID: 7883 RVA: 0x0005EC9A File Offset: 0x0005CE9A
		public RawParamPtrRow(uint Param)
		{
			this.Param = Param;
		}

		// Token: 0x17000902 RID: 2306
		public uint this[int index]
		{
			get
			{
				uint result;
				if (index == 0)
				{
					result = this.Param;
				}
				else
				{
					result = 0U;
				}
				return result;
			}
		}

		// Token: 0x04000C08 RID: 3080
		public readonly uint Param;
	}
}
