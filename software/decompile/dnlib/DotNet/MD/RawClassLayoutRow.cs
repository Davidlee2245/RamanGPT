using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000280 RID: 640
	public readonly struct RawClassLayoutRow
	{
		// Token: 0x06001EDB RID: 7899 RVA: 0x0005EF03 File Offset: 0x0005D103
		public RawClassLayoutRow(ushort PackingSize, uint ClassSize, uint Parent)
		{
			this.PackingSize = PackingSize;
			this.ClassSize = ClassSize;
			this.Parent = Parent;
		}

		// Token: 0x1700090A RID: 2314
		public uint this[int index]
		{
			get
			{
				uint result;
				switch (index)
				{
				case 0:
					result = (uint)this.PackingSize;
					break;
				case 1:
					result = this.ClassSize;
					break;
				case 2:
					result = this.Parent;
					break;
				default:
					result = 0U;
					break;
				}
				return result;
			}
		}

		// Token: 0x04000C1D RID: 3101
		public readonly ushort PackingSize;

		// Token: 0x04000C1E RID: 3102
		public readonly uint ClassSize;

		// Token: 0x04000C1F RID: 3103
		public readonly uint Parent;
	}
}
