using System;
using System.Collections.Generic;

namespace System.Xml
{
	// Token: 0x0200013A RID: 314
	internal class XmlAsyncCheckReaderWithNS : XmlAsyncCheckReader, IXmlNamespaceResolver
	{
		// Token: 0x06000E11 RID: 3601 RVA: 0x000A32B3 File Offset: 0x000A1EB3
		public XmlAsyncCheckReaderWithNS(XmlReader reader) : base(reader)
		{
			this._readerAsIXmlNamespaceResolver = (IXmlNamespaceResolver)reader;
		}

		// Token: 0x06000E12 RID: 3602 RVA: 0x000A32C8 File Offset: 0x000A1EC8
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return this._readerAsIXmlNamespaceResolver.GetNamespacesInScope(scope);
		}

		// Token: 0x06000E13 RID: 3603 RVA: 0x000A32D6 File Offset: 0x000A1ED6
		string IXmlNamespaceResolver.LookupNamespace(string prefix)
		{
			return this._readerAsIXmlNamespaceResolver.LookupNamespace(prefix);
		}

		// Token: 0x06000E14 RID: 3604 RVA: 0x000A32E4 File Offset: 0x000A1EE4
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			return this._readerAsIXmlNamespaceResolver.LookupPrefix(namespaceName);
		}

		// Token: 0x040005CD RID: 1485
		private readonly IXmlNamespaceResolver _readerAsIXmlNamespaceResolver;
	}
}
