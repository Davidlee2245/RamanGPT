using System;

namespace dnlib.DotNet
{
	// Token: 0x020000AF RID: 175
	public interface IMethodDefOrRef : ICodedToken, IMDTokenProvider, IHasCustomAttribute, ICustomAttributeType, IMethod, ITokenOperand, IFullName, IGenericParameterProvider, IIsTypeOrMethod, IMemberRef, IOwnerModule
	{
		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000813 RID: 2067
		int MethodDefOrRefTag { get; }
	}
}
