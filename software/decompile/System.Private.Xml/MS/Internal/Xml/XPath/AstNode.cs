using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000008 RID: 8
	internal abstract class AstNode
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000B RID: 11
		public abstract AstNode.AstType Type { get; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000C RID: 12
		public abstract XPathResultType ReturnType { get; }

		// Token: 0x02000009 RID: 9
		public enum AstType
		{
			// Token: 0x04000005 RID: 5
			Axis,
			// Token: 0x04000006 RID: 6
			Operator,
			// Token: 0x04000007 RID: 7
			Filter,
			// Token: 0x04000008 RID: 8
			ConstantOperand,
			// Token: 0x04000009 RID: 9
			Function,
			// Token: 0x0400000A RID: 10
			Group,
			// Token: 0x0400000B RID: 11
			Root,
			// Token: 0x0400000C RID: 12
			Variable,
			// Token: 0x0400000D RID: 13
			Error
		}
	}
}
