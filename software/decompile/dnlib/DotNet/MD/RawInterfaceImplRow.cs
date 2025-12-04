using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x0200027A RID: 634
	public readonly struct RawInterfaceImplRow
	{
		// Token: 0x06001ECF RID: 7887 RVA: 0x0005ED17 File Offset: 0x0005CF17
		public RawInterfaceImplRow(uint Class, uint Interface)
		{
			this.Class = Class;
			this.Interface = Interface;
		}

		// Token: 0x17000904 RID: 2308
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
						result = this.Interface;
					}
				}
				else
				{
					result = this.Class;
				}
				return result;
			}
		}

		// Token: 0x04000C0C RID: 3084
		public readonly uint Class;

		// Token: 0x04000C0D RID: 3085
		public readonly uint Interface;
	}
}
