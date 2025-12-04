using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x020002A5 RID: 677
	public readonly struct RawCustomDebugInformationRow
	{
		// Token: 0x06001F26 RID: 7974 RVA: 0x0005FB07 File Offset: 0x0005DD07
		public RawCustomDebugInformationRow(uint Parent, uint Kind, uint Value)
		{
			this.Parent = Parent;
			this.Kind = Kind;
			this.Value = Value;
		}

		// Token: 0x1700092F RID: 2351
		public uint this[int index]
		{
			get
			{
				uint result;
				switch (index)
				{
				case 0:
					result = this.Parent;
					break;
				case 1:
					result = this.Kind;
					break;
				case 2:
					result = this.Value;
					break;
				default:
					result = 0U;
					break;
				}
				return result;
			}
		}

		// Token: 0x04000C88 RID: 3208
		public readonly uint Parent;

		// Token: 0x04000C89 RID: 3209
		public readonly uint Kind;

		// Token: 0x04000C8A RID: 3210
		public readonly uint Value;
	}
}
