using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000279 RID: 633
	public readonly struct RawParamRow
	{
		// Token: 0x06001ECD RID: 7885 RVA: 0x0005ECC0 File Offset: 0x0005CEC0
		public RawParamRow(ushort Flags, ushort Sequence, uint Name)
		{
			this.Flags = Flags;
			this.Sequence = Sequence;
			this.Name = Name;
		}

		// Token: 0x17000903 RID: 2307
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
					result = (uint)this.Sequence;
					break;
				case 2:
					result = this.Name;
					break;
				default:
					result = 0U;
					break;
				}
				return result;
			}
		}

		// Token: 0x04000C09 RID: 3081
		public readonly ushort Flags;

		// Token: 0x04000C0A RID: 3082
		public readonly ushort Sequence;

		// Token: 0x04000C0B RID: 3083
		public readonly uint Name;
	}
}
