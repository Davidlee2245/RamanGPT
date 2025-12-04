using System;

namespace dnlib.DotNet
{
	// Token: 0x020000A4 RID: 164
	public interface IField : ICodedToken, IMDTokenProvider, ITokenOperand, IFullName, IMemberRef, IOwnerModule, IIsTypeOrMethod
	{
		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x060007FF RID: 2047
		// (set) Token: 0x06000800 RID: 2048
		FieldSig FieldSig { get; set; }
	}
}
