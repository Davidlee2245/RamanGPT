using System;

namespace dnlib.DotNet
{
	// Token: 0x02000082 RID: 130
	public class FieldDefUser : FieldDef
	{
		// Token: 0x0600067E RID: 1662 RVA: 0x0000FE8F File Offset: 0x0000E08F
		public FieldDefUser()
		{
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x0000FE97 File Offset: 0x0000E097
		public FieldDefUser(UTF8String name) : this(name, null)
		{
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x0000FEA1 File Offset: 0x0000E0A1
		public FieldDefUser(UTF8String name, FieldSig signature) : this(name, signature, FieldAttributes.PrivateScope)
		{
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x0000FEAC File Offset: 0x0000E0AC
		public FieldDefUser(UTF8String name, FieldSig signature, FieldAttributes attributes)
		{
			this.name = name;
			this.signature = signature;
			this.attributes = (int)attributes;
		}
	}
}
