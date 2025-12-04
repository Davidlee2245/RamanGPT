using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Xml.XPath;

namespace System.Xml.Xsl.XPath
{
	// Token: 0x020004B8 RID: 1208
	internal interface IXPathBuilder<Node>
	{
		// Token: 0x060030B6 RID: 12470
		void StartBuild();

		// Token: 0x060030B7 RID: 12471
		[return: MaybeNull]
		[return: NotNullIfNotNull("result")]
		Node EndBuild([AllowNull] Node result);

		// Token: 0x060030B8 RID: 12472
		Node String(string value);

		// Token: 0x060030B9 RID: 12473
		Node Number(double value);

		// Token: 0x060030BA RID: 12474
		Node Operator(XPathOperator op, [AllowNull] Node left, [AllowNull] Node right);

		// Token: 0x060030BB RID: 12475
		Node Axis(XPathAxis xpathAxis, XPathNodeType nodeType, string prefix, string name);

		// Token: 0x060030BC RID: 12476
		Node JoinStep(Node left, Node right);

		// Token: 0x060030BD RID: 12477
		Node Predicate(Node node, Node condition, bool reverseStep);

		// Token: 0x060030BE RID: 12478
		Node Variable(string prefix, string name);

		// Token: 0x060030BF RID: 12479
		Node Function(string prefix, string name, IList<Node> args);
	}
}
