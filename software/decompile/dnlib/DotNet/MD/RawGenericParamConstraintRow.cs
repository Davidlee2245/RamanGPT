using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x0200029D RID: 669
	public readonly struct RawGenericParamConstraintRow
	{
		// Token: 0x06001F16 RID: 7958 RVA: 0x0005F87F File Offset: 0x0005DA7F
		public RawGenericParamConstraintRow(uint Owner, uint Constraint)
		{
			this.Owner = Owner;
			this.Constraint = Constraint;
		}

		// Token: 0x17000927 RID: 2343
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
						result = this.Constraint;
					}
				}
				else
				{
					result = this.Owner;
				}
				return result;
			}
		}

		// Token: 0x04000C71 RID: 3185
		public readonly uint Owner;

		// Token: 0x04000C72 RID: 3186
		public readonly uint Constraint;
	}
}
