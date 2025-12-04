using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x020002A2 RID: 674
	public readonly struct RawLocalConstantRow
	{
		// Token: 0x06001F20 RID: 7968 RVA: 0x0005FA53 File Offset: 0x0005DC53
		public RawLocalConstantRow(uint Name, uint Signature)
		{
			this.Name = Name;
			this.Signature = Signature;
		}

		// Token: 0x1700092C RID: 2348
		public uint this[int index]
		{
			get
			{
				uint result;
				if (index != 0)
				{
					if (index != 1)
					{
						result = 0U;
					}
					else
					{
						result = this.Signature;
					}
				}
				else
				{
					result = this.Name;
				}
				return result;
			}
		}

		// Token: 0x04000C82 RID: 3202
		public readonly uint Name;

		// Token: 0x04000C83 RID: 3203
		public readonly uint Signature;
	}
}
