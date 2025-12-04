using System;
using System.Collections.Generic;
using System.Xml.Xsl.Qil;

namespace System.Xml.Xsl.XPath
{
	// Token: 0x020004BA RID: 1210
	internal interface IXPathEnvironment : IFocus
	{
		// Token: 0x17000D43 RID: 3395
		// (get) Token: 0x060030C3 RID: 12483
		XPathQilFactory Factory { get; }

		// Token: 0x060030C4 RID: 12484
		QilNode ResolveVariable(string prefix, string name);

		// Token: 0x060030C5 RID: 12485
		QilNode ResolveFunction(string prefix, string name, IList<QilNode> args, IFocus env);

		// Token: 0x060030C6 RID: 12486
		string ResolvePrefix(string prefix);
	}
}
