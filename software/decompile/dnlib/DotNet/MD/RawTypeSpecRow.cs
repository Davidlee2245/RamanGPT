using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x0200028C RID: 652
	public readonly struct RawTypeSpecRow
	{
		// Token: 0x06001EF3 RID: 7923 RVA: 0x0005F200 File Offset: 0x0005D400
		public RawTypeSpecRow(uint Signature)
		{
			this.Signature = Signature;
		}

		// Token: 0x17000916 RID: 2326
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

		// Token: 0x04000C36 RID: 3126
		public readonly uint Signature;
	}
}
