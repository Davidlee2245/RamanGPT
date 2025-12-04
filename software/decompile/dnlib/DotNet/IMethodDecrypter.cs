using System;
using System.Collections.Generic;
using dnlib.DotNet.Emit;
using dnlib.PE;

namespace dnlib.DotNet
{
	// Token: 0x020000B8 RID: 184
	public interface IMethodDecrypter
	{
		// Token: 0x0600083B RID: 2107
		bool GetMethodBody(uint rid, RVA rva, IList<Parameter> parameters, GenericParamContext gpContext, out MethodBody methodBody);
	}
}
