using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x0200027C RID: 636
	public readonly struct RawConstantRow
	{
		// Token: 0x06001ED3 RID: 7891 RVA: 0x0005EDAB File Offset: 0x0005CFAB
		public RawConstantRow(byte Type, byte Padding, uint Parent, uint Value)
		{
			this.Type = Type;
			this.Padding = Padding;
			this.Parent = Parent;
			this.Value = Value;
		}

		// Token: 0x17000906 RID: 2310
		public uint this[int index]
		{
			get
			{
				uint result;
				switch (index)
				{
				case 0:
					result = (uint)this.Type;
					break;
				case 1:
					result = (uint)this.Padding;
					break;
				case 2:
					result = this.Parent;
					break;
				case 3:
					result = this.Value;
					break;
				default:
					result = 0U;
					break;
				}
				return result;
			}
		}

		// Token: 0x04000C11 RID: 3089
		public readonly byte Type;

		// Token: 0x04000C12 RID: 3090
		public readonly byte Padding;

		// Token: 0x04000C13 RID: 3091
		public readonly uint Parent;

		// Token: 0x04000C14 RID: 3092
		public readonly uint Value;
	}
}
