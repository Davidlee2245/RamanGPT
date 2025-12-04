using System;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000034 RID: 52
	internal sealed class NumericExpr : ValueQuery
	{
		// Token: 0x06000155 RID: 341 RVA: 0x000734A8 File Offset: 0x000720A8
		public NumericExpr(Operator.Op op, Query opnd1, Query opnd2)
		{
			if (opnd1.StaticType != XPathResultType.Number)
			{
				opnd1 = new NumberFunctions(Function.FunctionType.FuncNumber, opnd1);
			}
			if (opnd2.StaticType != XPathResultType.Number)
			{
				opnd2 = new NumberFunctions(Function.FunctionType.FuncNumber, opnd2);
			}
			this._op = op;
			this._opnd1 = opnd1;
			this._opnd2 = opnd2;
		}

		// Token: 0x06000156 RID: 342 RVA: 0x000734F4 File Offset: 0x000720F4
		private NumericExpr(NumericExpr other) : base(other)
		{
			this._op = other._op;
			this._opnd1 = Query.Clone(other._opnd1);
			this._opnd2 = Query.Clone(other._opnd2);
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0007352B File Offset: 0x0007212B
		public override void SetXsltContext(XsltContext context)
		{
			this._opnd1.SetXsltContext(context);
			this._opnd2.SetXsltContext(context);
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00073545 File Offset: 0x00072145
		public override object Evaluate(XPathNodeIterator nodeIterator)
		{
			return NumericExpr.GetValue(this._op, XmlConvert.ToXPathDouble(this._opnd1.Evaluate(nodeIterator)), XmlConvert.ToXPathDouble(this._opnd2.Evaluate(nodeIterator)));
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0007357C File Offset: 0x0007217C
		private static double GetValue(Operator.Op op, double n1, double n2)
		{
			double result;
			switch (op)
			{
			case Operator.Op.PLUS:
				result = n1 + n2;
				break;
			case Operator.Op.MINUS:
				result = n1 - n2;
				break;
			case Operator.Op.MUL:
				result = n1 * n2;
				break;
			case Operator.Op.DIV:
				result = n1 / n2;
				break;
			case Operator.Op.MOD:
				result = n1 % n2;
				break;
			default:
				result = 0.0;
				break;
			}
			return result;
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600015A RID: 346 RVA: 0x00070238 File Offset: 0x0006EE38
		public override XPathResultType StaticType
		{
			get
			{
				return XPathResultType.Number;
			}
		}

		// Token: 0x0600015B RID: 347 RVA: 0x000735D1 File Offset: 0x000721D1
		public override XPathNodeIterator Clone()
		{
			return new NumericExpr(this);
		}

		// Token: 0x04000091 RID: 145
		private readonly Operator.Op _op;

		// Token: 0x04000092 RID: 146
		private readonly Query _opnd1;

		// Token: 0x04000093 RID: 147
		private readonly Query _opnd2;
	}
}
