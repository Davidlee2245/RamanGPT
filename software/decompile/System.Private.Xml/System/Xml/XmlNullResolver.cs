using System;
using System.Net;

namespace System.Xml
{
	// Token: 0x02000107 RID: 263
	internal class XmlNullResolver : XmlResolver
	{
		// Token: 0x06000C70 RID: 3184 RVA: 0x0009F0C3 File Offset: 0x0009DCC3
		private XmlNullResolver()
		{
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x0009F0CB File Offset: 0x0009DCCB
		public override object GetEntity(Uri absoluteUri, string role, Type ofObjectToReturn)
		{
			throw new XmlException(SR.Xml_NullResolver, string.Empty);
		}

		// Token: 0x17000552 RID: 1362
		// (set) Token: 0x06000C72 RID: 3186 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override ICredentials Credentials
		{
			set
			{
			}
		}

		// Token: 0x0400050B RID: 1291
		public static readonly XmlNullResolver Singleton = new XmlNullResolver();
	}
}
