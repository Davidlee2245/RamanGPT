using System;
using dnlib.Utils;

namespace dnlib.DotNet
{
	// Token: 0x0200008E RID: 142
	public class GenericParamUser : GenericParam
	{
		// Token: 0x06000797 RID: 1943 RVA: 0x000153B1 File Offset: 0x000135B1
		public GenericParamUser()
		{
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x000153B9 File Offset: 0x000135B9
		public GenericParamUser(ushort number) : this(number, GenericParamAttributes.NonVariant)
		{
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x000153C3 File Offset: 0x000135C3
		public GenericParamUser(ushort number, GenericParamAttributes flags) : this(number, flags, UTF8String.Empty)
		{
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x000153D2 File Offset: 0x000135D2
		public GenericParamUser(ushort number, GenericParamAttributes flags, UTF8String name)
		{
			this.genericParamConstraints = new LazyList<GenericParamConstraint>(this);
			this.number = number;
			this.attributes = (int)flags;
			this.name = name;
		}
	}
}
