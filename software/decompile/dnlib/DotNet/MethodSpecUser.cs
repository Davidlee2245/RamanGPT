using System;

namespace dnlib.DotNet
{
	// Token: 0x020000ED RID: 237
	public class MethodSpecUser : MethodSpec
	{
		// Token: 0x06000B0E RID: 2830 RVA: 0x0001C190 File Offset: 0x0001A390
		public MethodSpecUser()
		{
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x0001C198 File Offset: 0x0001A398
		public MethodSpecUser(IMethodDefOrRef method) : this(method, null)
		{
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x0001C1A2 File Offset: 0x0001A3A2
		public MethodSpecUser(IMethodDefOrRef method, GenericInstMethodSig sig)
		{
			this.method = method;
			this.instantiation = sig;
		}
	}
}
