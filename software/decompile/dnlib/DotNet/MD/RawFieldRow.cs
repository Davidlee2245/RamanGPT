using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000275 RID: 629
	public readonly struct RawFieldRow
	{
		// Token: 0x06001EC5 RID: 7877 RVA: 0x0005EB88 File Offset: 0x0005CD88
		public RawFieldRow(ushort Flags, uint Name, uint Signature)
		{
			this.Flags = Flags;
			this.Name = Name;
			this.Signature = Signature;
		}

		// Token: 0x170008FF RID: 2303
		public uint this[int index]
		{
			get
			{
				uint result;
				switch (index)
				{
				case 0:
					result = (uint)this.Flags;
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

		// Token: 0x04000BFE RID: 3070
		public readonly ushort Flags;

		// Token: 0x04000BFF RID: 3071
		public readonly uint Name;

		// Token: 0x04000C00 RID: 3072
		public readonly uint Signature;
	}
}
