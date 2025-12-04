using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x020002A1 RID: 673
	public readonly struct RawLocalVariableRow
	{
		// Token: 0x06001F1E RID: 7966 RVA: 0x0005F9FA File Offset: 0x0005DBFA
		public RawLocalVariableRow(ushort Attributes, ushort Index, uint Name)
		{
			this.Attributes = Attributes;
			this.Index = Index;
			this.Name = Name;
		}

		// Token: 0x1700092B RID: 2347
		public uint this[int index]
		{
			get
			{
				uint result;
				switch (index)
				{
				case 0:
					result = (uint)this.Attributes;
					break;
				case 1:
					result = (uint)this.Index;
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

		// Token: 0x04000C7F RID: 3199
		public readonly ushort Attributes;

		// Token: 0x04000C80 RID: 3200
		public readonly ushort Index;

		// Token: 0x04000C81 RID: 3201
		public readonly uint Name;
	}
}
