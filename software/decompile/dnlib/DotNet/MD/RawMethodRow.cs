using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000277 RID: 631
	public readonly struct RawMethodRow
	{
		// Token: 0x06001EC9 RID: 7881 RVA: 0x0005EC04 File Offset: 0x0005CE04
		public RawMethodRow(uint RVA, ushort ImplFlags, ushort Flags, uint Name, uint Signature, uint ParamList)
		{
			this.RVA = RVA;
			this.ImplFlags = ImplFlags;
			this.Flags = Flags;
			this.Name = Name;
			this.Signature = Signature;
			this.ParamList = ParamList;
		}

		// Token: 0x17000901 RID: 2305
		public uint this[int index]
		{
			get
			{
				uint result;
				switch (index)
				{
				case 0:
					result = this.RVA;
					break;
				case 1:
					result = (uint)this.ImplFlags;
					break;
				case 2:
					result = (uint)this.Flags;
					break;
				case 3:
					result = this.Name;
					break;
				case 4:
					result = this.Signature;
					break;
				case 5:
					result = this.ParamList;
					break;
				default:
					result = 0U;
					break;
				}
				return result;
			}
		}

		// Token: 0x04000C02 RID: 3074
		public readonly uint RVA;

		// Token: 0x04000C03 RID: 3075
		public readonly ushort ImplFlags;

		// Token: 0x04000C04 RID: 3076
		public readonly ushort Flags;

		// Token: 0x04000C05 RID: 3077
		public readonly uint Name;

		// Token: 0x04000C06 RID: 3078
		public readonly uint Signature;

		// Token: 0x04000C07 RID: 3079
		public readonly uint ParamList;
	}
}
