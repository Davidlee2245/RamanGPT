using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x0200029C RID: 668
	public readonly struct RawMethodSpecRow
	{
		// Token: 0x06001F14 RID: 7956 RVA: 0x0005F841 File Offset: 0x0005DA41
		public RawMethodSpecRow(uint Method, uint Instantiation)
		{
			this.Method = Method;
			this.Instantiation = Instantiation;
		}

		// Token: 0x17000926 RID: 2342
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
						result = this.Instantiation;
					}
				}
				else
				{
					result = this.Method;
				}
				return result;
			}
		}

		// Token: 0x04000C6F RID: 3183
		public readonly uint Method;

		// Token: 0x04000C70 RID: 3184
		public readonly uint Instantiation;
	}
}
