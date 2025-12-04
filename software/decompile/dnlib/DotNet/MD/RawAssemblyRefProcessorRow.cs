using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000295 RID: 661
	public readonly struct RawAssemblyRefProcessorRow
	{
		// Token: 0x06001F05 RID: 7941 RVA: 0x0005F571 File Offset: 0x0005D771
		public RawAssemblyRefProcessorRow(uint Processor, uint AssemblyRef)
		{
			this.Processor = Processor;
			this.AssemblyRef = AssemblyRef;
		}

		// Token: 0x1700091F RID: 2335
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
						result = this.AssemblyRef;
					}
				}
				else
				{
					result = this.Processor;
				}
				return result;
			}
		}

		// Token: 0x04000C56 RID: 3158
		public readonly uint Processor;

		// Token: 0x04000C57 RID: 3159
		public readonly uint AssemblyRef;
	}
}
