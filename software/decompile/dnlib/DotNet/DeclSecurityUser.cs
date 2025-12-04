using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x02000075 RID: 117
	public class DeclSecurityUser : DeclSecurity
	{
		// Token: 0x06000545 RID: 1349 RVA: 0x0000E1E9 File Offset: 0x0000C3E9
		public DeclSecurityUser()
		{
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x0000E1F1 File Offset: 0x0000C3F1
		public DeclSecurityUser(SecurityAction action, IList<SecurityAttribute> securityAttrs)
		{
			this.action = action;
			this.securityAttributes = securityAttrs;
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x0000E207 File Offset: 0x0000C407
		public override byte[] GetBlob()
		{
			return null;
		}
	}
}
