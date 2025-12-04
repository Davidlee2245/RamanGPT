using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000035 RID: 53
	internal class Operand : AstNode
	{
		// Token: 0x0600015C RID: 348 RVA: 0x000735D9 File Offset: 0x000721D9
		public Operand(string val)
		{
			this._type = XPathResultType.String;
			this._val = val;
		}

		// Token: 0x0600015D RID: 349 RVA: 0x000735EF File Offset: 0x000721EF
		public Operand(double val)
		{
			this._type = XPathResultType.Number;
			this._val = val;
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600015E RID: 350 RVA: 0x0007023B File Offset: 0x0006EE3B
		public override AstNode.AstType Type
		{
			get
			{
				return AstNode.AstType.ConstantOperand;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600015F RID: 351 RVA: 0x0007360A File Offset: 0x0007220A
		public override XPathResultType ReturnType
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000160 RID: 352 RVA: 0x00073612 File Offset: 0x00072212
		public object OperandValue
		{
			get
			{
				return this._val;
			}
		}

		// Token: 0x04000094 RID: 148
		private readonly XPathResultType _type;

		// Token: 0x04000095 RID: 149
		private readonly object _val;
	}
}
