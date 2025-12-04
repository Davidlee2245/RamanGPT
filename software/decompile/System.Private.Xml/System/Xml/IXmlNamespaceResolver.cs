using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace System.Xml
{
	// Token: 0x020000E5 RID: 229
	[NullableContext(1)]
	public interface IXmlNamespaceResolver
	{
		// Token: 0x06000B32 RID: 2866
		IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope);

		// Token: 0x06000B33 RID: 2867
		[return: Nullable(2)]
		string LookupNamespace(string prefix);

		// Token: 0x06000B34 RID: 2868
		[return: Nullable(2)]
		string LookupPrefix(string namespaceName);
	}
}
