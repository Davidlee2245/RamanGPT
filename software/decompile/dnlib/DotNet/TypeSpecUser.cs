using System;

namespace dnlib.DotNet
{
	// Token: 0x02000156 RID: 342
	public class TypeSpecUser : TypeSpec
	{
		// Token: 0x060012A0 RID: 4768 RVA: 0x00031331 File Offset: 0x0002F531
		public TypeSpecUser()
		{
		}

		// Token: 0x060012A1 RID: 4769 RVA: 0x00031339 File Offset: 0x0002F539
		public TypeSpecUser(TypeSig typeSig)
		{
			this.typeSig = typeSig;
			this.extraData = null;
			this.typeSigAndExtraData_isInitialized = true;
		}
	}
}
