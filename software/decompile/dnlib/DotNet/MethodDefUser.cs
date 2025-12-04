using System;
using dnlib.Utils;

namespace dnlib.DotNet
{
	// Token: 0x020000E4 RID: 228
	public class MethodDefUser : MethodDef
	{
		// Token: 0x06000ABB RID: 2747 RVA: 0x0001B495 File Offset: 0x00019695
		public MethodDefUser()
		{
			this.paramDefs = new LazyList<ParamDef>(this);
			this.genericParameters = new LazyList<GenericParam>(this);
			this.parameterList = new ParameterList(this, null);
			this.semAttrs = (0 | MethodDef.SEMATTRS_INITD);
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x0001B4CF File Offset: 0x000196CF
		public MethodDefUser(UTF8String name) : this(name, null, MethodImplAttributes.IL, MethodAttributes.PrivateScope)
		{
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x0001B4DB File Offset: 0x000196DB
		public MethodDefUser(UTF8String name, MethodSig methodSig) : this(name, methodSig, MethodImplAttributes.IL, MethodAttributes.PrivateScope)
		{
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x0001B4E7 File Offset: 0x000196E7
		public MethodDefUser(UTF8String name, MethodSig methodSig, MethodAttributes flags) : this(name, methodSig, MethodImplAttributes.IL, flags)
		{
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x0001B4F3 File Offset: 0x000196F3
		public MethodDefUser(UTF8String name, MethodSig methodSig, MethodImplAttributes implFlags) : this(name, methodSig, implFlags, MethodAttributes.PrivateScope)
		{
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x0001B500 File Offset: 0x00019700
		public MethodDefUser(UTF8String name, MethodSig methodSig, MethodImplAttributes implFlags, MethodAttributes flags)
		{
			this.name = name;
			this.signature = methodSig;
			this.paramDefs = new LazyList<ParamDef>(this);
			this.genericParameters = new LazyList<GenericParam>(this);
			this.implAttributes = (int)implFlags;
			this.attributes = (int)flags;
			this.parameterList = new ParameterList(this, null);
			this.semAttrs = (0 | MethodDef.SEMATTRS_INITD);
		}
	}
}
