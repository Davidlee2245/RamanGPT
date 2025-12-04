using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000037 RID: 55
	internal class Operator : AstNode
	{
		// Token: 0x06000165 RID: 357 RVA: 0x0007363F File Offset: 0x0007223F
		public static Operator.Op InvertOperator(Operator.Op op)
		{
			return Operator.s_invertOp[(int)op];
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00073648 File Offset: 0x00072248
		public Operator(Operator.Op op, AstNode opnd1, AstNode opnd2)
		{
			this._opType = op;
			this._opnd1 = opnd1;
			this._opnd2 = opnd2;
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000167 RID: 359 RVA: 0x0007108E File Offset: 0x0006FC8E
		public override AstNode.AstType Type
		{
			get
			{
				return AstNode.AstType.Operator;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000168 RID: 360 RVA: 0x00073665 File Offset: 0x00072265
		public override XPathResultType ReturnType
		{
			get
			{
				if (this._opType <= Operator.Op.GE)
				{
					return XPathResultType.Boolean;
				}
				if (this._opType <= Operator.Op.MOD)
				{
					return XPathResultType.Number;
				}
				return XPathResultType.NodeSet;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000169 RID: 361 RVA: 0x0007367F File Offset: 0x0007227F
		public Operator.Op OperatorType
		{
			get
			{
				return this._opType;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600016A RID: 362 RVA: 0x00073687 File Offset: 0x00072287
		public AstNode Operand1
		{
			get
			{
				return this._opnd1;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600016B RID: 363 RVA: 0x0007368F File Offset: 0x0007228F
		public AstNode Operand2
		{
			get
			{
				return this._opnd2;
			}
		}

		// Token: 0x04000097 RID: 151
		private static readonly Operator.Op[] s_invertOp = new Operator.Op[]
		{
			Operator.Op.INVALID,
			Operator.Op.INVALID,
			Operator.Op.INVALID,
			Operator.Op.EQ,
			Operator.Op.NE,
			Operator.Op.GT,
			Operator.Op.GE,
			Operator.Op.LT,
			Operator.Op.LE
		};

		// Token: 0x04000098 RID: 152
		private readonly Operator.Op _opType;

		// Token: 0x04000099 RID: 153
		private readonly AstNode _opnd1;

		// Token: 0x0400009A RID: 154
		private readonly AstNode _opnd2;

		// Token: 0x02000038 RID: 56
		public enum Op
		{
			// Token: 0x0400009C RID: 156
			INVALID,
			// Token: 0x0400009D RID: 157
			OR,
			// Token: 0x0400009E RID: 158
			AND,
			// Token: 0x0400009F RID: 159
			EQ,
			// Token: 0x040000A0 RID: 160
			NE,
			// Token: 0x040000A1 RID: 161
			LT,
			// Token: 0x040000A2 RID: 162
			LE,
			// Token: 0x040000A3 RID: 163
			GT,
			// Token: 0x040000A4 RID: 164
			GE,
			// Token: 0x040000A5 RID: 165
			PLUS,
			// Token: 0x040000A6 RID: 166
			MINUS,
			// Token: 0x040000A7 RID: 167
			MUL,
			// Token: 0x040000A8 RID: 168
			DIV,
			// Token: 0x040000A9 RID: 169
			MOD,
			// Token: 0x040000AA RID: 170
			UNION
		}
	}
}
