using System;
using System.Runtime.CompilerServices;
using System.Xml.XPath;

namespace System.Xml.Xsl
{
	// Token: 0x020003E0 RID: 992
	[NullableContext(1)]
	[Nullable(0)]
	public abstract class XsltContext : XmlNamespaceManager
	{
		// Token: 0x060028E5 RID: 10469 RVA: 0x0013FF88 File Offset: 0x0013EB88
		protected XsltContext(NameTable table) : base(table)
		{
		}

		// Token: 0x060028E6 RID: 10470 RVA: 0x0013FF91 File Offset: 0x0013EB91
		protected XsltContext() : base(new NameTable())
		{
		}

		// Token: 0x060028E7 RID: 10471 RVA: 0x000BF6D9 File Offset: 0x000BE2D9
		internal XsltContext(bool dummy)
		{
		}

		// Token: 0x060028E8 RID: 10472
		public abstract IXsltContextVariable ResolveVariable(string prefix, string name);

		// Token: 0x060028E9 RID: 10473
		public abstract IXsltContextFunction ResolveFunction(string prefix, string name, XPathResultType[] ArgTypes);

		// Token: 0x17000BE4 RID: 3044
		// (get) Token: 0x060028EA RID: 10474
		public abstract bool Whitespace { get; }

		// Token: 0x060028EB RID: 10475
		public abstract bool PreserveWhitespace(XPathNavigator node);

		// Token: 0x060028EC RID: 10476
		public abstract int CompareDocument(string baseUri, string nextbaseUri);
	}
}
