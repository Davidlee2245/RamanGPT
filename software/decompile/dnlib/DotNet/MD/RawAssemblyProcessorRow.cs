using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000292 RID: 658
	public readonly struct RawAssemblyProcessorRow
	{
		// Token: 0x06001EFF RID: 7935 RVA: 0x0005F411 File Offset: 0x0005D611
		public RawAssemblyProcessorRow(uint Processor)
		{
			this.Processor = Processor;
		}

		// Token: 0x1700091C RID: 2332
		public uint this[int index]
		{
			get
			{
				uint result;
				if (index == 0)
				{
					result = this.Processor;
				}
				else
				{
					result = 0U;
				}
				return result;
			}
		}

		// Token: 0x04000C49 RID: 3145
		public readonly uint Processor;
	}
}
