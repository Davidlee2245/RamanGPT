using System;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000033 RID: 51
	internal sealed class NumberFunctions : ValueQuery
	{
		// Token: 0x06000148 RID: 328 RVA: 0x0007325D File Offset: 0x00071E5D
		public NumberFunctions(Function.FunctionType ftype, Query arg)
		{
			this._arg = arg;
			this._ftype = ftype;
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00073273 File Offset: 0x00071E73
		private NumberFunctions(NumberFunctions other) : base(other)
		{
			this._arg = Query.Clone(other._arg);
			this._ftype = other._ftype;
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00073299 File Offset: 0x00071E99
		public override void SetXsltContext(XsltContext context)
		{
			if (this._arg != null)
			{
				this._arg.SetXsltContext(context);
			}
		}

		// Token: 0x0600014B RID: 331 RVA: 0x000732AF File Offset: 0x00071EAF
		internal static double Number(bool arg)
		{
			if (!arg)
			{
				return 0.0;
			}
			return 1.0;
		}

		// Token: 0x0600014C RID: 332 RVA: 0x000732C7 File Offset: 0x00071EC7
		internal static double Number(string arg)
		{
			return XmlConvert.ToXPathDouble(arg);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x000732D0 File Offset: 0x00071ED0
		public override object Evaluate(XPathNodeIterator nodeIterator)
		{
			Function.FunctionType ftype = this._ftype;
			object result;
			if (ftype != Function.FunctionType.FuncNumber)
			{
				switch (ftype)
				{
				case Function.FunctionType.FuncSum:
					result = this.Sum(nodeIterator);
					break;
				case Function.FunctionType.FuncFloor:
					result = this.Floor(nodeIterator);
					break;
				case Function.FunctionType.FuncCeiling:
					result = this.Ceiling(nodeIterator);
					break;
				case Function.FunctionType.FuncRound:
					result = this.Round(nodeIterator);
					break;
				default:
					throw new InvalidOperationException();
				}
			}
			else
			{
				result = this.Number(nodeIterator);
			}
			return result;
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00073358 File Offset: 0x00071F58
		private double Number(XPathNodeIterator nodeIterator)
		{
			if (this._arg == null)
			{
				return XmlConvert.ToXPathDouble(nodeIterator.Current.Value);
			}
			object obj = this._arg.Evaluate(nodeIterator);
			switch (base.GetXPathType(obj))
			{
			case XPathResultType.Number:
				return (double)obj;
			case XPathResultType.String:
				return NumberFunctions.Number((string)obj);
			case XPathResultType.Boolean:
				return NumberFunctions.Number((bool)obj);
			case XPathResultType.NodeSet:
			{
				XPathNavigator xpathNavigator = this._arg.Advance();
				if (xpathNavigator != null)
				{
					return NumberFunctions.Number(xpathNavigator.Value);
				}
				break;
			}
			case (XPathResultType)4:
				return NumberFunctions.Number(((XPathNavigator)obj).Value);
			}
			return double.NaN;
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00073404 File Offset: 0x00072004
		private double Sum(XPathNodeIterator nodeIterator)
		{
			double num = 0.0;
			this._arg.Evaluate(nodeIterator);
			XPathNavigator xpathNavigator;
			while ((xpathNavigator = this._arg.Advance()) != null)
			{
				num += NumberFunctions.Number(xpathNavigator.Value);
			}
			return num;
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00073448 File Offset: 0x00072048
		private double Floor(XPathNodeIterator nodeIterator)
		{
			return Math.Floor((double)this._arg.Evaluate(nodeIterator));
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00073460 File Offset: 0x00072060
		private double Ceiling(XPathNodeIterator nodeIterator)
		{
			return Math.Ceiling((double)this._arg.Evaluate(nodeIterator));
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00073478 File Offset: 0x00072078
		private double Round(XPathNodeIterator nodeIterator)
		{
			double value = XmlConvert.ToXPathDouble(this._arg.Evaluate(nodeIterator));
			return XmlConvert.XPathRound(value);
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000153 RID: 339 RVA: 0x00070238 File Offset: 0x0006EE38
		public override XPathResultType StaticType
		{
			get
			{
				return XPathResultType.Number;
			}
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0007349D File Offset: 0x0007209D
		public override XPathNodeIterator Clone()
		{
			return new NumberFunctions(this);
		}

		// Token: 0x0400008F RID: 143
		private readonly Query _arg;

		// Token: 0x04000090 RID: 144
		private readonly Function.FunctionType _ftype;
	}
}
