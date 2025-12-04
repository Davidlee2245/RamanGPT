using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000027 RID: 39
	internal class Group : AstNode
	{
		// Token: 0x060000E1 RID: 225 RVA: 0x00072151 File Offset: 0x00070D51
		public Group(AstNode groupNode)
		{
			this._groupNode = groupNode;
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x00071693 File Offset: 0x00070293
		public override AstNode.AstType Type
		{
			get
			{
				return AstNode.AstType.Group;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x0007023B File Offset: 0x0006EE3B
		public override XPathResultType ReturnType
		{
			get
			{
				return XPathResultType.NodeSet;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x00072160 File Offset: 0x00070D60
		public AstNode GroupNode
		{
			get
			{
				return this._groupNode;
			}
		}

		// Token: 0x04000078 RID: 120
		private readonly AstNode _groupNode;
	}
}
