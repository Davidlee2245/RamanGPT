using System;

namespace dnlib.DotNet
{
	// Token: 0x020000EA RID: 234
	public struct MethodOverride
	{
		// Token: 0x06000AE4 RID: 2788 RVA: 0x0001BEF5 File Offset: 0x0001A0F5
		public MethodOverride(IMethodDefOrRef methodBody, IMethodDefOrRef methodDeclaration)
		{
			this.MethodBody = methodBody;
			this.MethodDeclaration = methodDeclaration;
		}

		// Token: 0x0400035A RID: 858
		public IMethodDefOrRef MethodBody;

		// Token: 0x0400035B RID: 859
		public IMethodDefOrRef MethodDeclaration;
	}
}
