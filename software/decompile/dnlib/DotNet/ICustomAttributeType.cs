using System;

namespace dnlib.DotNet
{
	// Token: 0x020000B2 RID: 178
	public interface ICustomAttributeType : ICodedToken, IMDTokenProvider, IHasCustomAttribute, IMethod, ITokenOperand, IFullName, IGenericParameterProvider, IIsTypeOrMethod, IMemberRef, IOwnerModule
	{
		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000819 RID: 2073
		int CustomAttributeTypeTag { get; }
	}
}
