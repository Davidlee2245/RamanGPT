using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000042 RID: 66
	internal class Root : AstNode
	{
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x00074775 File Offset: 0x00073375
		public override AstNode.AstType Type
		{
			get
			{
				return AstNode.AstType.Root;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x0007023B File Offset: 0x0006EE3B
		public override XPathResultType ReturnType
		{
			get
			{
				return XPathResultType.NodeSet;
			}
		}
	}
}
