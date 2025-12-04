using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000276 RID: 630
	public readonly struct RawMethodPtrRow
	{
		// Token: 0x06001EC7 RID: 7879 RVA: 0x0005EBDF File Offset: 0x0005CDDF
		public RawMethodPtrRow(uint Method)
		{
			this.Method = Method;
		}

		// Token: 0x17000900 RID: 2304
		public uint this[int index]
		{
			get
			{
				uint result;
				if (index == 0)
				{
					result = this.Method;
				}
				else
				{
					result = 0U;
				}
				return result;
			}
		}

		// Token: 0x04000C01 RID: 3073
		public readonly uint Method;
	}
}
