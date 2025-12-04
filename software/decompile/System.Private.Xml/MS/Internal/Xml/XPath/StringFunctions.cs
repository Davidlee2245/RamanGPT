using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000046 RID: 70
	internal sealed class StringFunctions : ValueQuery
	{
		// Token: 0x060001C2 RID: 450 RVA: 0x00074B71 File Offset: 0x00073771
		public StringFunctions(Function.FunctionType funcType, IList<Query> argList)
		{
			this._funcType = funcType;
			this._argList = argList;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00074B88 File Offset: 0x00073788
		private StringFunctions(StringFunctions other) : base(other)
		{
			this._funcType = other._funcType;
			Query[] array = new Query[other._argList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Query.Clone(other._argList[i]);
			}
			this._argList = array;
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00074BE4 File Offset: 0x000737E4
		public override void SetXsltContext(XsltContext context)
		{
			for (int i = 0; i < this._argList.Count; i++)
			{
				this._argList[i].SetXsltContext(context);
			}
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00074C1C File Offset: 0x0007381C
		public override object Evaluate(XPathNodeIterator nodeIterator)
		{
			switch (this._funcType)
			{
			case Function.FunctionType.FuncString:
				return this.toString(nodeIterator);
			case Function.FunctionType.FuncConcat:
				return this.Concat(nodeIterator);
			case Function.FunctionType.FuncStartsWith:
				return this.StartsWith(nodeIterator);
			case Function.FunctionType.FuncContains:
				return this.Contains(nodeIterator);
			case Function.FunctionType.FuncSubstringBefore:
				return this.SubstringBefore(nodeIterator);
			case Function.FunctionType.FuncSubstringAfter:
				return this.SubstringAfter(nodeIterator);
			case Function.FunctionType.FuncSubstring:
				return this.Substring(nodeIterator);
			case Function.FunctionType.FuncStringLength:
				return this.StringLength(nodeIterator);
			case Function.FunctionType.FuncNormalize:
				return this.Normalize(nodeIterator);
			case Function.FunctionType.FuncTranslate:
				return this.Translate(nodeIterator);
			}
			return string.Empty;
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00074CF0 File Offset: 0x000738F0
		internal static string toString(double num)
		{
			return num.ToString("R", NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00074D03 File Offset: 0x00073903
		internal static string toString(bool b)
		{
			if (!b)
			{
				return "false";
			}
			return "true";
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00074D14 File Offset: 0x00073914
		private string toString(XPathNodeIterator nodeIterator)
		{
			if (this._argList.Count <= 0)
			{
				return nodeIterator.Current.Value;
			}
			object obj = this._argList[0].Evaluate(nodeIterator);
			switch (base.GetXPathType(obj))
			{
			case XPathResultType.String:
				return (string)obj;
			case XPathResultType.Boolean:
				if (!(bool)obj)
				{
					return "false";
				}
				return "true";
			case XPathResultType.NodeSet:
			{
				XPathNavigator xpathNavigator = this._argList[0].Advance();
				if (xpathNavigator == null)
				{
					return string.Empty;
				}
				return xpathNavigator.Value;
			}
			case (XPathResultType)4:
				return ((XPathNavigator)obj).Value;
			default:
				return StringFunctions.toString((double)obj);
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x00074DC7 File Offset: 0x000739C7
		public override XPathResultType StaticType
		{
			get
			{
				if (this._funcType == Function.FunctionType.FuncStringLength)
				{
					return XPathResultType.Number;
				}
				if (this._funcType == Function.FunctionType.FuncStartsWith || this._funcType == Function.FunctionType.FuncContains)
				{
					return XPathResultType.Boolean;
				}
				return XPathResultType.String;
			}
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00074DEC File Offset: 0x000739EC
		private string Concat(XPathNodeIterator nodeIterator)
		{
			int i = 0;
			StringBuilder stringBuilder = new StringBuilder();
			while (i < this._argList.Count)
			{
				stringBuilder.Append(this._argList[i++].Evaluate(nodeIterator).ToString());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00074E3C File Offset: 0x00073A3C
		private bool StartsWith(XPathNodeIterator nodeIterator)
		{
			string text = this._argList[0].Evaluate(nodeIterator).ToString();
			string text2 = this._argList[1].Evaluate(nodeIterator).ToString();
			return text.Length >= text2.Length && string.CompareOrdinal(text, 0, text2, 0, text2.Length) == 0;
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00074E9C File Offset: 0x00073A9C
		private bool Contains(XPathNodeIterator nodeIterator)
		{
			string source = this._argList[0].Evaluate(nodeIterator).ToString();
			string value = this._argList[1].Evaluate(nodeIterator).ToString();
			return StringFunctions.s_compareInfo.IndexOf(source, value, CompareOptions.Ordinal) >= 0;
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00074EF0 File Offset: 0x00073AF0
		private string SubstringBefore(XPathNodeIterator nodeIterator)
		{
			string text = this._argList[0].Evaluate(nodeIterator).ToString();
			string text2 = this._argList[1].Evaluate(nodeIterator).ToString();
			if (text2.Length == 0)
			{
				return text2;
			}
			int num = StringFunctions.s_compareInfo.IndexOf(text, text2, CompareOptions.Ordinal);
			if (num >= 1)
			{
				return text.Substring(0, num);
			}
			return string.Empty;
		}

		// Token: 0x060001CE RID: 462 RVA: 0x00074F5C File Offset: 0x00073B5C
		private string SubstringAfter(XPathNodeIterator nodeIterator)
		{
			string text = this._argList[0].Evaluate(nodeIterator).ToString();
			string text2 = this._argList[1].Evaluate(nodeIterator).ToString();
			if (text2.Length == 0)
			{
				return text;
			}
			int num = StringFunctions.s_compareInfo.IndexOf(text, text2, CompareOptions.Ordinal);
			if (num >= 0)
			{
				return text.Substring(num + text2.Length);
			}
			return string.Empty;
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00074FD0 File Offset: 0x00073BD0
		private string Substring(XPathNodeIterator nodeIterator)
		{
			string text = this._argList[0].Evaluate(nodeIterator).ToString();
			double num = XmlConvert.XPathRound(XmlConvert.ToXPathDouble(this._argList[1].Evaluate(nodeIterator))) - 1.0;
			if (double.IsNaN(num) || (double)text.Length <= num)
			{
				return string.Empty;
			}
			if (this._argList.Count != 3)
			{
				if (num < 0.0)
				{
					num = 0.0;
				}
				return text.Substring((int)num);
			}
			double num2 = XmlConvert.XPathRound(XmlConvert.ToXPathDouble(this._argList[2].Evaluate(nodeIterator)));
			if (double.IsNaN(num2))
			{
				return string.Empty;
			}
			if (num < 0.0 || num2 < 0.0)
			{
				num2 = num + num2;
				if (num2 <= 0.0)
				{
					return string.Empty;
				}
				num = 0.0;
			}
			double num3 = (double)text.Length - num;
			if (num2 > num3)
			{
				num2 = num3;
			}
			return text.Substring((int)num, (int)num2);
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x000750DE File Offset: 0x00073CDE
		private double StringLength(XPathNodeIterator nodeIterator)
		{
			if (this._argList.Count > 0)
			{
				return (double)this._argList[0].Evaluate(nodeIterator).ToString().Length;
			}
			return (double)nodeIterator.Current.Value.Length;
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00075120 File Offset: 0x00073D20
		private string Normalize(XPathNodeIterator nodeIterator)
		{
			string text;
			if (this._argList.Count > 0)
			{
				text = this._argList[0].Evaluate(nodeIterator).ToString();
			}
			else
			{
				text = nodeIterator.Current.Value;
			}
			int num = -1;
			char[] array = text.ToCharArray();
			bool flag = false;
			XmlCharType instance = XmlCharType.Instance;
			for (int i = 0; i < array.Length; i++)
			{
				if (!instance.IsWhiteSpace(array[i]))
				{
					flag = true;
					num++;
					array[num] = array[i];
				}
				else if (flag)
				{
					flag = false;
					num++;
					array[num] = ' ';
				}
			}
			if (num > -1 && array[num] == ' ')
			{
				num--;
			}
			return new string(array, 0, num + 1);
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x000751C8 File Offset: 0x00073DC8
		private string Translate(XPathNodeIterator nodeIterator)
		{
			string text = this._argList[0].Evaluate(nodeIterator).ToString();
			string text2 = this._argList[1].Evaluate(nodeIterator).ToString();
			string text3 = this._argList[2].Evaluate(nodeIterator).ToString();
			int num = -1;
			char[] array = text.ToCharArray();
			for (int i = 0; i < array.Length; i++)
			{
				int num2 = text2.IndexOf(array[i]);
				if (num2 != -1)
				{
					if (num2 < text3.Length)
					{
						num++;
						array[num] = text3[num2];
					}
				}
				else
				{
					num++;
					array[num] = array[i];
				}
			}
			return new string(array, 0, num + 1);
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00075280 File Offset: 0x00073E80
		public override XPathNodeIterator Clone()
		{
			return new StringFunctions(this);
		}

		// Token: 0x040000CF RID: 207
		private readonly Function.FunctionType _funcType;

		// Token: 0x040000D0 RID: 208
		private readonly IList<Query> _argList;

		// Token: 0x040000D1 RID: 209
		private static readonly CompareInfo s_compareInfo = CultureInfo.InvariantCulture.CompareInfo;
	}
}
