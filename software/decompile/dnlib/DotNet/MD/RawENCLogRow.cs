using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x0200028F RID: 655
	public readonly struct RawENCLogRow
	{
		// Token: 0x06001EF9 RID: 7929 RVA: 0x0005F2CF File Offset: 0x0005D4CF
		public RawENCLogRow(uint Token, uint FuncCode)
		{
			this.Token = Token;
			this.FuncCode = FuncCode;
		}

		// Token: 0x17000919 RID: 2329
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
						result = this.FuncCode;
					}
				}
				else
				{
					result = this.Token;
				}
				return result;
			}
		}

		// Token: 0x04000C3D RID: 3133
		public readonly uint Token;

		// Token: 0x04000C3E RID: 3134
		public readonly uint FuncCode;
	}
}
