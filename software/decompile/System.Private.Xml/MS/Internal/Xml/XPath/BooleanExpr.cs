using System;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x0200000E RID: 14
	internal sealed class BooleanExpr : ValueQuery
	{
		// Token: 0x06000030 RID: 48 RVA: 0x000704FC File Offset: 0x0006F0FC
		public BooleanExpr(Operator.Op op, Query opnd1, Query opnd2)
		{
			if (opnd1.StaticType != XPathResultType.Boolean)
			{
				opnd1 = new BooleanFunctions(Function.FunctionType.FuncBoolean, opnd1);
			}
			if (opnd2.StaticType != XPathResultType.Boolean)
			{
				opnd2 = new BooleanFunctions(Function.FunctionType.FuncBoolean, opnd2);
			}
			this._opnd1 = opnd1;
			this._opnd2 = opnd2;
			this._isOr = (op == Operator.Op.OR);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x0007054B File Offset: 0x0006F14B
		private BooleanExpr(BooleanExpr other) : base(other)
		{
			this._opnd1 = Query.Clone(other._opnd1);
			this._opnd2 = Query.Clone(other._opnd2);
			this._isOr = other._isOr;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00070582 File Offset: 0x0006F182
		public override void SetXsltContext(XsltContext context)
		{
			this._opnd1.SetXsltContext(context);
			this._opnd2.SetXsltContext(context);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x0007059C File Offset: 0x0006F19C
		public override object Evaluate(XPathNodeIterator nodeIterator)
		{
			object obj = this._opnd1.Evaluate(nodeIterator);
			if ((bool)obj == this._isOr)
			{
				return obj;
			}
			return this._opnd2.Evaluate(nodeIterator);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000705D2 File Offset: 0x0006F1D2
		public override XPathNodeIterator Clone()
		{
			return new BooleanExpr(this);
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000035 RID: 53 RVA: 0x000705DA File Offset: 0x0006F1DA
		public override XPathResultType StaticType
		{
			get
			{
				return XPathResultType.Boolean;
			}
		}

		// Token: 0x0400002D RID: 45
		private readonly Query _opnd1;

		// Token: 0x0400002E RID: 46
		private readonly Query _opnd2;

		// Token: 0x0400002F RID: 47
		private readonly bool _isOr;
	}
}
