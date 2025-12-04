using System;
using System.Runtime.CompilerServices;
using System.Xml.XPath;

namespace System.Xml.Xsl
{
	// Token: 0x020003DF RID: 991
	[NullableContext(1)]
	public interface IXsltContextVariable
	{
		// Token: 0x17000BE1 RID: 3041
		// (get) Token: 0x060028E1 RID: 10465
		bool IsLocal { get; }

		// Token: 0x17000BE2 RID: 3042
		// (get) Token: 0x060028E2 RID: 10466
		bool IsParam { get; }

		// Token: 0x17000BE3 RID: 3043
		// (get) Token: 0x060028E3 RID: 10467
		XPathResultType VariableType { get; }

		// Token: 0x060028E4 RID: 10468
		object Evaluate(XsltContext xsltContext);
	}
}
