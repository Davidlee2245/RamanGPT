using System;

namespace dnlib.DotNet
{
	// Token: 0x020000CD RID: 205
	public interface ITypeDefFinder
	{
		// Token: 0x060008E0 RID: 2272
		TypeDef Find(string fullName, bool isReflectionName);

		// Token: 0x060008E1 RID: 2273
		TypeDef Find(TypeRef typeRef);
	}
}
