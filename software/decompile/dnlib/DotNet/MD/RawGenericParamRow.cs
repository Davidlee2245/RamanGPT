using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x0200029B RID: 667
	public readonly struct RawGenericParamRow
	{
		// Token: 0x06001F11 RID: 7953 RVA: 0x0005F79B File Offset: 0x0005D99B
		public RawGenericParamRow(ushort Number, ushort Flags, uint Owner, uint Name, uint Kind)
		{
			this.Number = Number;
			this.Flags = Flags;
			this.Owner = Owner;
			this.Name = Name;
			this.Kind = Kind;
		}

		// Token: 0x06001F12 RID: 7954 RVA: 0x0005F7C2 File Offset: 0x0005D9C2
		public RawGenericParamRow(ushort Number, ushort Flags, uint Owner, uint Name)
		{
			this.Number = Number;
			this.Flags = Flags;
			this.Owner = Owner;
			this.Name = Name;
			this.Kind = 0U;
		}

		// Token: 0x17000925 RID: 2341
		public uint this[int index]
		{
			get
			{
				uint result;
				switch (index)
				{
				case 0:
					result = (uint)this.Number;
					break;
				case 1:
					result = (uint)this.Flags;
					break;
				case 2:
					result = this.Owner;
					break;
				case 3:
					result = this.Name;
					break;
				case 4:
					result = this.Kind;
					break;
				default:
					result = 0U;
					break;
				}
				return result;
			}
		}

		// Token: 0x04000C6A RID: 3178
		public readonly ushort Number;

		// Token: 0x04000C6B RID: 3179
		public readonly ushort Flags;

		// Token: 0x04000C6C RID: 3180
		public readonly uint Owner;

		// Token: 0x04000C6D RID: 3181
		public readonly uint Name;

		// Token: 0x04000C6E RID: 3182
		public readonly uint Kind;
	}
}
