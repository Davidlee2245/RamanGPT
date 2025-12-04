using System;

namespace dnlib.DotNet
{
	// Token: 0x020000A8 RID: 168
	public interface ITypeDefOrRef : ICodedToken, IMDTokenProvider, IHasCustomAttribute, IMemberRefParent, IFullName, IType, IOwnerModule, IGenericParameterProvider, IIsTypeOrMethod, IContainsGenericParameter, ITokenOperand, IMemberRef
	{
		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000803 RID: 2051
		int TypeDefOrRefTag { get; }
	}
}
