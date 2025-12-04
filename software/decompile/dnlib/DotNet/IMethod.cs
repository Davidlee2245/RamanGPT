using System;

namespace dnlib.DotNet
{
	// Token: 0x020000A5 RID: 165
	public interface IMethod : ICodedToken, IMDTokenProvider, ITokenOperand, IFullName, IGenericParameterProvider, IIsTypeOrMethod, IMemberRef, IOwnerModule
	{
		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000801 RID: 2049
		// (set) Token: 0x06000802 RID: 2050
		MethodSig MethodSig { get; set; }
	}
}
