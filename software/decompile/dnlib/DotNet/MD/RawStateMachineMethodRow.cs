using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x020002A4 RID: 676
	public readonly struct RawStateMachineMethodRow
	{
		// Token: 0x06001F24 RID: 7972 RVA: 0x0005FACB File Offset: 0x0005DCCB
		public RawStateMachineMethodRow(uint MoveNextMethod, uint KickoffMethod)
		{
			this.MoveNextMethod = MoveNextMethod;
			this.KickoffMethod = KickoffMethod;
		}

		// Token: 0x1700092E RID: 2350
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
						result = this.KickoffMethod;
					}
				}
				else
				{
					result = this.MoveNextMethod;
				}
				return result;
			}
		}

		// Token: 0x04000C86 RID: 3206
		public readonly uint MoveNextMethod;

		// Token: 0x04000C87 RID: 3207
		public readonly uint KickoffMethod;
	}
}
