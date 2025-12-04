using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x0200027F RID: 639
	public readonly struct RawDeclSecurityRow
	{
		// Token: 0x06001ED9 RID: 7897 RVA: 0x0005EEAB File Offset: 0x0005D0AB
		public RawDeclSecurityRow(short Action, uint Parent, uint PermissionSet)
		{
			this.Action = Action;
			this.Parent = Parent;
			this.PermissionSet = PermissionSet;
		}

		// Token: 0x17000909 RID: 2313
		public uint this[int index]
		{
			get
			{
				uint result;
				switch (index)
				{
				case 0:
					result = (uint)this.Action;
					break;
				case 1:
					result = this.Parent;
					break;
				case 2:
					result = this.PermissionSet;
					break;
				default:
					result = 0U;
					break;
				}
				return result;
			}
		}

		// Token: 0x04000C1A RID: 3098
		public readonly short Action;

		// Token: 0x04000C1B RID: 3099
		public readonly uint Parent;

		// Token: 0x04000C1C RID: 3100
		public readonly uint PermissionSet;
	}
}
