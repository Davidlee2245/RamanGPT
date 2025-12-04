using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000287 RID: 647
	public readonly struct RawPropertyPtrRow
	{
		// Token: 0x06001EE9 RID: 7913 RVA: 0x0005F0AF File Offset: 0x0005D2AF
		public RawPropertyPtrRow(uint Property)
		{
			this.Property = Property;
		}

		// Token: 0x17000911 RID: 2321
		public uint this[int index]
		{
			get
			{
				uint result;
				if (index == 0)
				{
					result = this.Property;
				}
				else
				{
					result = 0U;
				}
				return result;
			}
		}

		// Token: 0x04000C2B RID: 3115
		public readonly uint Property;
	}
}
