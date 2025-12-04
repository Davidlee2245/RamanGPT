using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x020000B4 RID: 180
	public interface ITypeOrMethodDef : ICodedToken, IMDTokenProvider, IHasCustomAttribute, IHasDeclSecurity, IFullName, IMemberRefParent, IMemberRef, IOwnerModule, IIsTypeOrMethod, IGenericParameterProvider
	{
		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x0600081B RID: 2075
		int TypeOrMethodDefTag { get; }

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x0600081C RID: 2076
		IList<GenericParam> GenericParameters { get; }

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x0600081D RID: 2077
		bool HasGenericParameters { get; }
	}
}
