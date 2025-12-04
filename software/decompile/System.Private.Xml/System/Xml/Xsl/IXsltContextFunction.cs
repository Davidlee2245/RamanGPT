using System;
using System.Runtime.CompilerServices;
using System.Xml.XPath;

namespace System.Xml.Xsl
{
	// Token: 0x020003DE RID: 990
	[NullableContext(1)]
	public interface IXsltContextFunction
	{
		// Token: 0x17000BDD RID: 3037
		// (get) Token: 0x060028DC RID: 10460
		int Minargs { get; }

		// Token: 0x17000BDE RID: 3038
		// (get) Token: 0x060028DD RID: 10461
		int Maxargs { get; }

		// Token: 0x17000BDF RID: 3039
		// (get) Token: 0x060028DE RID: 10462
		XPathResultType ReturnType { get; }

		// Token: 0x17000BE0 RID: 3040
		// (get) Token: 0x060028DF RID: 10463
		XPathResultType[] ArgTypes { get; }

		// Token: 0x060028E0 RID: 10464
		object Invoke(XsltContext xsltContext, object[] args, XPathNavigator docContext);
	}
}
