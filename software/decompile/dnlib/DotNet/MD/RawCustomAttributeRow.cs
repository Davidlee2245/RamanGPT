using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x0200027D RID: 637
	public readonly struct RawCustomAttributeRow
	{
		// Token: 0x06001ED5 RID: 7893 RVA: 0x0005EE18 File Offset: 0x0005D018
		public RawCustomAttributeRow(uint Parent, uint Type, uint Value)
		{
			this.Parent = Parent;
			this.Type = Type;
			this.Value = Value;
		}

		// Token: 0x17000907 RID: 2311
		public uint this[int index]
		{
			get
			{
				uint result;
				switch (index)
				{
				case 0:
					result = this.Parent;
					break;
				case 1:
					result = this.Type;
					break;
				case 2:
					result = this.Value;
					break;
				default:
					result = 0U;
					break;
				}
				return result;
			}
		}

		// Token: 0x04000C15 RID: 3093
		public readonly uint Parent;

		// Token: 0x04000C16 RID: 3094
		public readonly uint Type;

		// Token: 0x04000C17 RID: 3095
		public readonly uint Value;
	}
}
