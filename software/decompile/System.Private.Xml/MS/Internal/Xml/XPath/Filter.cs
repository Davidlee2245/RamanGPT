using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000020 RID: 32
	internal class Filter : AstNode
	{
		// Token: 0x060000B7 RID: 183 RVA: 0x0007194B File Offset: 0x0007054B
		public Filter(AstNode input, AstNode condition)
		{
			this._input = input;
			this._condition = condition;
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x000705DA File Offset: 0x0006F1DA
		public override AstNode.AstType Type
		{
			get
			{
				return AstNode.AstType.Filter;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x0007023B File Offset: 0x0006EE3B
		public override XPathResultType ReturnType
		{
			get
			{
				return XPathResultType.NodeSet;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00071961 File Offset: 0x00070561
		public AstNode Input
		{
			get
			{
				return this._input;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00071969 File Offset: 0x00070569
		public AstNode Condition
		{
			get
			{
				return this._condition;
			}
		}

		// Token: 0x0400004D RID: 77
		private readonly AstNode _input;

		// Token: 0x0400004E RID: 78
		private readonly AstNode _condition;
	}
}
