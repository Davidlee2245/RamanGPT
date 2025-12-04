using System;

namespace dnlib.DotNet
{
	// Token: 0x020000A3 RID: 163
	public interface IGenericParameterProvider : ICodedToken, IMDTokenProvider, IIsTypeOrMethod
	{
		// Token: 0x170002BF RID: 703
		// (get) Token: 0x060007FE RID: 2046
		int NumberOfGenericParameters { get; }
	}
}
