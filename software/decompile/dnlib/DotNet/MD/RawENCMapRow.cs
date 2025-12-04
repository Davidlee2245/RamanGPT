using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000290 RID: 656
	public readonly struct RawENCMapRow
	{
		// Token: 0x06001EFB RID: 7931 RVA: 0x0005F30B File Offset: 0x0005D50B
		public RawENCMapRow(uint Token)
		{
			this.Token = Token;
		}

		// Token: 0x1700091A RID: 2330
		public uint this[int index]
		{
			get
			{
				uint result;
				if (index == 0)
				{
					result = this.Token;
				}
				else
				{
					result = 0U;
				}
				return result;
			}
		}

		// Token: 0x04000C3F RID: 3135
		public readonly uint Token;
	}
}
