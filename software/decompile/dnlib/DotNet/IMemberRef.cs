using System;

namespace dnlib.DotNet
{
	// Token: 0x020000A0 RID: 160
	public interface IMemberRef : ICodedToken, IMDTokenProvider, IFullName, IOwnerModule, IIsTypeOrMethod
	{
		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x060007F1 RID: 2033
		ITypeDefOrRef DeclaringType { get; }

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x060007F2 RID: 2034
		bool IsField { get; }

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x060007F3 RID: 2035
		bool IsTypeSpec { get; }

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x060007F4 RID: 2036
		bool IsTypeRef { get; }

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x060007F5 RID: 2037
		bool IsTypeDef { get; }

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x060007F6 RID: 2038
		bool IsMethodSpec { get; }

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x060007F7 RID: 2039
		bool IsMethodDef { get; }

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x060007F8 RID: 2040
		bool IsMemberRef { get; }

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x060007F9 RID: 2041
		bool IsFieldDef { get; }

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x060007FA RID: 2042
		bool IsPropertyDef { get; }

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x060007FB RID: 2043
		bool IsEventDef { get; }

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x060007FC RID: 2044
		bool IsGenericParam { get; }
	}
}
