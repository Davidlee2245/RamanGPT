using System;
using System.Collections.Generic;

namespace System.Xml
{
	// Token: 0x02000148 RID: 328
	internal class XmlCharCheckingReaderWithNS : XmlCharCheckingReader, IXmlNamespaceResolver
	{
		// Token: 0x06000ED2 RID: 3794 RVA: 0x000A630E File Offset: 0x000A4F0E
		internal XmlCharCheckingReaderWithNS(XmlReader reader, IXmlNamespaceResolver readerAsNSResolver, bool checkCharacters, bool ignoreWhitespace, bool ignoreComments, bool ignorePis, DtdProcessing dtdProcessing) : base(reader, checkCharacters, ignoreWhitespace, ignoreComments, ignorePis, dtdProcessing)
		{
			this.readerAsNSResolver = readerAsNSResolver;
		}

		// Token: 0x06000ED3 RID: 3795 RVA: 0x000A6327 File Offset: 0x000A4F27
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return this.readerAsNSResolver.GetNamespacesInScope(scope);
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x000A6335 File Offset: 0x000A4F35
		string IXmlNamespaceResolver.LookupNamespace(string prefix)
		{
			return this.readerAsNSResolver.LookupNamespace(prefix);
		}

		// Token: 0x06000ED5 RID: 3797 RVA: 0x000A6343 File Offset: 0x000A4F43
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			return this.readerAsNSResolver.LookupPrefix(namespaceName);
		}

		// Token: 0x0400060E RID: 1550
		internal IXmlNamespaceResolver readerAsNSResolver;
	}
}
