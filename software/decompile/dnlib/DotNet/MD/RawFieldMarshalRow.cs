using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x0200027E RID: 638
	public readonly struct RawFieldMarshalRow
	{
		// Token: 0x06001ED7 RID: 7895 RVA: 0x0005EE6F File Offset: 0x0005D06F
		public RawFieldMarshalRow(uint Parent, uint NativeType)
		{
			this.Parent = Parent;
			this.NativeType = NativeType;
		}

		// Token: 0x17000908 RID: 2312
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
						result = this.NativeType;
					}
				}
				else
				{
					result = this.Parent;
				}
				return result;
			}
		}

		// Token: 0x04000C18 RID: 3096
		public readonly uint Parent;

		// Token: 0x04000C19 RID: 3097
		public readonly uint NativeType;
	}
}
