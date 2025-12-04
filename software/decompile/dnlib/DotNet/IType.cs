using System;

namespace dnlib.DotNet
{
	// Token: 0x020000CA RID: 202
	public interface IType : IFullName, IOwnerModule, ICodedToken, IMDTokenProvider, IGenericParameterProvider, IIsTypeOrMethod, IContainsGenericParameter
	{
		// Token: 0x17000321 RID: 801
		// (get) Token: 0x060008D3 RID: 2259
		bool IsValueType { get; }

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x060008D4 RID: 2260
		string TypeName { get; }

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x060008D5 RID: 2261
		string ReflectionName { get; }

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x060008D6 RID: 2262
		string Namespace { get; }

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x060008D7 RID: 2263
		string ReflectionNamespace { get; }

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x060008D8 RID: 2264
		string ReflectionFullName { get; }

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x060008D9 RID: 2265
		string AssemblyQualifiedName { get; }

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x060008DA RID: 2266
		IAssembly DefinitionAssembly { get; }

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x060008DB RID: 2267
		IScope Scope { get; }

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x060008DC RID: 2268
		ITypeDefOrRef ScopeType { get; }

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x060008DD RID: 2269
		bool IsPrimitive { get; }
	}
}
