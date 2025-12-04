using System;

namespace dnlib.DotNet
{
	// Token: 0x02000092 RID: 146
	public class GenericParamConstraintUser : GenericParamConstraint
	{
		// Token: 0x060007B5 RID: 1973 RVA: 0x00015788 File Offset: 0x00013988
		public GenericParamConstraintUser()
		{
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x00015790 File Offset: 0x00013990
		public GenericParamConstraintUser(ITypeDefOrRef constraint)
		{
			this.constraint = constraint;
		}
	}
}
