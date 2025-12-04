using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x020000AC RID: 172
	public interface IHasDeclSecurity : ICodedToken, IMDTokenProvider, IHasCustomAttribute, IFullName
	{
		// Token: 0x170002CB RID: 715
		// (get) Token: 0x0600080E RID: 2062
		int HasDeclSecurityTag { get; }

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x0600080F RID: 2063
		IList<DeclSecurity> DeclSecurities { get; }

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000810 RID: 2064
		bool HasDeclSecurities { get; }
	}
}
