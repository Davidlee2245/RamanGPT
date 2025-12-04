using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x0200028B RID: 651
	public readonly struct RawModuleRefRow
	{
		// Token: 0x06001EF1 RID: 7921 RVA: 0x0005F1DB File Offset: 0x0005D3DB
		public RawModuleRefRow(uint Name)
		{
			this.Name = Name;
		}

		// Token: 0x17000915 RID: 2325
		public uint this[int index]
		{
			get
			{
				uint result;
				if (index == 0)
				{
					result = this.Name;
				}
				else
				{
					result = 0U;
				}
				return result;
			}
		}

		// Token: 0x04000C35 RID: 3125
		public readonly uint Name;
	}
}
