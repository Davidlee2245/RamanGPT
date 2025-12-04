using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000289 RID: 649
	public readonly struct RawMethodSemanticsRow
	{
		// Token: 0x06001EED RID: 7917 RVA: 0x0005F12B File Offset: 0x0005D32B
		public RawMethodSemanticsRow(ushort Semantic, uint Method, uint Association)
		{
			this.Semantic = Semantic;
			this.Method = Method;
			this.Association = Association;
		}

		// Token: 0x17000913 RID: 2323
		public uint this[int index]
		{
			get
			{
				uint result;
				switch (index)
				{
				case 0:
					result = (uint)this.Semantic;
					break;
				case 1:
					result = this.Method;
					break;
				case 2:
					result = this.Association;
					break;
				default:
					result = 0U;
					break;
				}
				return result;
			}
		}

		// Token: 0x04000C2F RID: 3119
		public readonly ushort Semantic;

		// Token: 0x04000C30 RID: 3120
		public readonly uint Method;

		// Token: 0x04000C31 RID: 3121
		public readonly uint Association;
	}
}
