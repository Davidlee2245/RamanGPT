using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x0200027B RID: 635
	public readonly struct RawMemberRefRow
	{
		// Token: 0x06001ED1 RID: 7889 RVA: 0x0005ED53 File Offset: 0x0005CF53
		public RawMemberRefRow(uint Class, uint Name, uint Signature)
		{
			this.Class = Class;
			this.Name = Name;
			this.Signature = Signature;
		}

		// Token: 0x17000905 RID: 2309
		public uint this[int index]
		{
			get
			{
				uint result;
				switch (index)
				{
				case 0:
					result = this.Class;
					break;
				case 1:
					result = this.Name;
					break;
				case 2:
					result = this.Signature;
					break;
				default:
					result = 0U;
					break;
				}
				return result;
			}
		}

		// Token: 0x04000C0E RID: 3086
		public readonly uint Class;

		// Token: 0x04000C0F RID: 3087
		public readonly uint Name;

		// Token: 0x04000C10 RID: 3088
		public readonly uint Signature;
	}
}
