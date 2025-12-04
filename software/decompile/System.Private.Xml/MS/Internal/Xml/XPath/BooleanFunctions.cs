using System;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x0200000F RID: 15
	internal sealed class BooleanFunctions : ValueQuery
	{
		// Token: 0x06000036 RID: 54 RVA: 0x000705DD File Offset: 0x0006F1DD
		public BooleanFunctions(Function.FunctionType funcType, Query arg)
		{
			this._arg = arg;
			this._funcType = funcType;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000705F3 File Offset: 0x0006F1F3
		private BooleanFunctions(BooleanFunctions other) : base(other)
		{
			this._arg = Query.Clone(other._arg);
			this._funcType = other._funcType;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00070619 File Offset: 0x0006F219
		public override void SetXsltContext(XsltContext context)
		{
			if (this._arg != null)
			{
				this._arg.SetXsltContext(context);
			}
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00070630 File Offset: 0x0006F230
		public override object Evaluate(XPathNodeIterator nodeIterator)
		{
			Function.FunctionType funcType = this._funcType;
			bool flag;
			switch (funcType)
			{
			case Function.FunctionType.FuncBoolean:
				flag = this.toBoolean(nodeIterator);
				goto IL_52;
			case Function.FunctionType.FuncNumber:
				break;
			case Function.FunctionType.FuncTrue:
				flag = true;
				goto IL_52;
			case Function.FunctionType.FuncFalse:
				flag = false;
				goto IL_52;
			case Function.FunctionType.FuncNot:
				flag = this.Not(nodeIterator);
				goto IL_52;
			default:
				if (funcType == Function.FunctionType.FuncLang)
				{
					flag = this.Lang(nodeIterator);
					goto IL_52;
				}
				break;
			}
			flag = false;
			IL_52:
			return flag;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00070695 File Offset: 0x0006F295
		internal static bool toBoolean(double number)
		{
			return number != 0.0 && !double.IsNaN(number);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000706AE File Offset: 0x0006F2AE
		internal static bool toBoolean(string str)
		{
			return str.Length > 0;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000706BC File Offset: 0x0006F2BC
		internal bool toBoolean(XPathNodeIterator nodeIterator)
		{
			object obj = this._arg.Evaluate(nodeIterator);
			if (obj is XPathNodeIterator)
			{
				return this._arg.Advance() != null;
			}
			string text = obj as string;
			if (text != null)
			{
				return BooleanFunctions.toBoolean(text);
			}
			if (obj is double)
			{
				return BooleanFunctions.toBoolean((double)obj);
			}
			return !(obj is bool) || (bool)obj;
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600003D RID: 61 RVA: 0x000705DA File Offset: 0x0006F1DA
		public override XPathResultType StaticType
		{
			get
			{
				return XPathResultType.Boolean;
			}
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00070722 File Offset: 0x0006F322
		private bool Not(XPathNodeIterator nodeIterator)
		{
			return !(bool)this._arg.Evaluate(nodeIterator);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00070738 File Offset: 0x0006F338
		private bool Lang(XPathNodeIterator nodeIterator)
		{
			string text = this._arg.Evaluate(nodeIterator).ToString();
			string xmlLang = nodeIterator.Current.XmlLang;
			return xmlLang.StartsWith(text, StringComparison.OrdinalIgnoreCase) && (xmlLang.Length == text.Length || xmlLang[text.Length] == '-');
		}

		// Token: 0x06000040 RID: 64 RVA: 0x0007078F File Offset: 0x0006F38F
		public override XPathNodeIterator Clone()
		{
			return new BooleanFunctions(this);
		}

		// Token: 0x04000030 RID: 48
		private readonly Query _arg;

		// Token: 0x04000031 RID: 49
		private readonly Function.FunctionType _funcType;
	}
}
