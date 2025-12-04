using System;

namespace dnlib.DotNet
{
	// Token: 0x02000106 RID: 262
	public class PropertyDefUser : PropertyDef
	{
		// Token: 0x06000DEE RID: 3566 RVA: 0x00022FA0 File Offset: 0x000211A0
		public PropertyDefUser()
		{
		}

		// Token: 0x06000DEF RID: 3567 RVA: 0x00022FA8 File Offset: 0x000211A8
		public PropertyDefUser(UTF8String name) : this(name, null)
		{
		}

		// Token: 0x06000DF0 RID: 3568 RVA: 0x00022FB2 File Offset: 0x000211B2
		public PropertyDefUser(UTF8String name, PropertySig sig) : this(name, sig, (PropertyAttributes)0)
		{
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x00022FBD File Offset: 0x000211BD
		public PropertyDefUser(UTF8String name, PropertySig sig, PropertyAttributes flags)
		{
			this.name = name;
			this.type = sig;
			this.attributes = (int)flags;
		}
	}
}
