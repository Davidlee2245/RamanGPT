using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x0200029F RID: 671
	public readonly struct RawMethodDebugInformationRow
	{
		// Token: 0x06001F1A RID: 7962 RVA: 0x0005F928 File Offset: 0x0005DB28
		public RawMethodDebugInformationRow(uint Document, uint SequencePoints)
		{
			this.Document = Document;
			this.SequencePoints = SequencePoints;
		}

		// Token: 0x17000929 RID: 2345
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
						result = this.SequencePoints;
					}
				}
				else
				{
					result = this.Document;
				}
				return result;
			}
		}

		// Token: 0x04000C77 RID: 3191
		public readonly uint Document;

		// Token: 0x04000C78 RID: 3192
		public readonly uint SequencePoints;
	}
}
