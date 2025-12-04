using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x0200029A RID: 666
	public readonly struct RawNestedClassRow
	{
		// Token: 0x06001F0F RID: 7951 RVA: 0x0005F760 File Offset: 0x0005D960
		public RawNestedClassRow(uint NestedClass, uint EnclosingClass)
		{
			this.NestedClass = NestedClass;
			this.EnclosingClass = EnclosingClass;
		}

		// Token: 0x17000924 RID: 2340
		public uint this[int index]
		{
			get
			{
				uint result;
				if (index != 0)
				{
					if (index != 1)
					{
						result = 0U;
					}
					else
					{
						result = this.EnclosingClass;
					}
				}
				else
				{
					result = this.NestedClass;
				}
				return result;
			}
		}

		// Token: 0x04000C68 RID: 3176
		public readonly uint NestedClass;

		// Token: 0x04000C69 RID: 3177
		public readonly uint EnclosingClass;
	}
}
