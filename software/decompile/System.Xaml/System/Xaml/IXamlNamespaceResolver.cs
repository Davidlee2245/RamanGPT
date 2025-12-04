using System;
using System.Collections.Generic;

namespace System.Xaml
{
	// Token: 0x02000024 RID: 36
	public interface IXamlNamespaceResolver
	{
		// Token: 0x06000144 RID: 324
		string GetNamespace(string prefix);

		// Token: 0x06000145 RID: 325
		IEnumerable<NamespaceDeclaration> GetNamespacePrefixes();
	}
}
