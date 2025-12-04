using System;
using System.Collections.Generic;

namespace System.Xml
{
	// Token: 0x0200013C RID: 316
	internal class XmlAsyncCheckReaderWithLineInfoNS : XmlAsyncCheckReaderWithLineInfo, IXmlNamespaceResolver
	{
		// Token: 0x06000E19 RID: 3609 RVA: 0x000A332E File Offset: 0x000A1F2E
		public XmlAsyncCheckReaderWithLineInfoNS(XmlReader reader) : base(reader)
		{
			this._readerAsIXmlNamespaceResolver = (IXmlNamespaceResolver)reader;
		}

		// Token: 0x06000E1A RID: 3610 RVA: 0x000A3343 File Offset: 0x000A1F43
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return this._readerAsIXmlNamespaceResolver.GetNamespacesInScope(scope);
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x000A3351 File Offset: 0x000A1F51
		string IXmlNamespaceResolver.LookupNamespace(string prefix)
		{
			return this._readerAsIXmlNamespaceResolver.LookupNamespace(prefix);
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x000A335F File Offset: 0x000A1F5F
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			return this._readerAsIXmlNamespaceResolver.LookupPrefix(namespaceName);
		}

		// Token: 0x040005CF RID: 1487
		private readonly IXmlNamespaceResolver _readerAsIXmlNamespaceResolver;
	}
}
