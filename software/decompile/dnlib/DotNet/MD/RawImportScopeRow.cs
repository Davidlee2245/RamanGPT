using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x020002A3 RID: 675
	public readonly struct RawImportScopeRow
	{
		// Token: 0x06001F22 RID: 7970 RVA: 0x0005FA8F File Offset: 0x0005DC8F
		public RawImportScopeRow(uint Parent, uint Imports)
		{
			this.Parent = Parent;
			this.Imports = Imports;
		}

		// Token: 0x1700092D RID: 2349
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
						result = this.Imports;
					}
				}
				else
				{
					result = this.Parent;
				}
				return result;
			}
		}

		// Token: 0x04000C84 RID: 3204
		public readonly uint Parent;

		// Token: 0x04000C85 RID: 3205
		public readonly uint Imports;
	}
}
