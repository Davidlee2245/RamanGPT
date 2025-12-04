using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000274 RID: 628
	public readonly struct RawFieldPtrRow
	{
		// Token: 0x06001EC3 RID: 7875 RVA: 0x0005EB62 File Offset: 0x0005CD62
		public RawFieldPtrRow(uint Field)
		{
			this.Field = Field;
		}

		// Token: 0x170008FE RID: 2302
		public uint this[int index]
		{
			get
			{
				uint result;
				if (index == 0)
				{
					result = this.Field;
				}
				else
				{
					result = 0U;
				}
				return result;
			}
		}

		// Token: 0x04000BFD RID: 3069
		public readonly uint Field;
	}
}
