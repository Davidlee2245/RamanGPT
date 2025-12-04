using System;

namespace dnlib.DotNet
{
	// Token: 0x020000C9 RID: 201
	public interface ITokenResolver
	{
		// Token: 0x060008D2 RID: 2258
		IMDTokenProvider ResolveToken(uint token, GenericParamContext gpContext);
	}
}
