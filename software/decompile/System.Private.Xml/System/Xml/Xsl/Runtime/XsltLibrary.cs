using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Xml.XPath;
using System.Xml.Xsl.Xslt;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x0200052C RID: 1324
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class XsltLibrary
	{
		// Token: 0x06003443 RID: 13379 RVA: 0x0017689C File Offset: 0x0017549C
		internal XsltLibrary(XmlQueryRuntime runtime)
		{
			this._runtime = runtime;
		}

		// Token: 0x06003444 RID: 13380 RVA: 0x001768AC File Offset: 0x001754AC
		public string FormatMessage(string res, IList<string> args)
		{
			string[] array = new string[args.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = args[i];
			}
			return XslTransformException.CreateMessage(res, array);
		}

		// Token: 0x06003445 RID: 13381 RVA: 0x001768E4 File Offset: 0x001754E4
		public int CheckScriptNamespace(string nsUri)
		{
			if (this._runtime.ExternalContext.GetLateBoundObject(nsUri) != null)
			{
				throw new XslTransformException(SR.Xslt_ScriptAndExtensionClash, new string[]
				{
					nsUri
				});
			}
			return 0;
		}

		// Token: 0x06003446 RID: 13382 RVA: 0x0017690F File Offset: 0x0017550F
		public bool ElementAvailable(XmlQualifiedName name)
		{
			return QilGenerator.IsElementAvailable(name);
		}

		// Token: 0x06003447 RID: 13383 RVA: 0x00176918 File Offset: 0x00175518
		public bool FunctionAvailable(XmlQualifiedName name)
		{
			if (this._functionsAvail == null)
			{
				this._functionsAvail = new HybridDictionary();
			}
			else
			{
				object obj = this._functionsAvail[name];
				if (obj != null)
				{
					return (bool)obj;
				}
			}
			bool flag = this.FunctionAvailableHelper(name);
			this._functionsAvail[name] = flag;
			return flag;
		}

		// Token: 0x06003448 RID: 13384 RVA: 0x0017696C File Offset: 0x0017556C
		private bool FunctionAvailableHelper(XmlQualifiedName name)
		{
			return QilGenerator.IsFunctionAvailable(name.Name, name.Namespace) || (name.Namespace.Length != 0 && !(name.Namespace == "http://www.w3.org/1999/XSL/Transform") && (this._runtime.ExternalContext.LateBoundFunctionExists(name.Name, name.Namespace) || this._runtime.EarlyBoundFunctionExists(name.Name, name.Namespace)));
		}

		// Token: 0x06003449 RID: 13385 RVA: 0x001769E6 File Offset: 0x001755E6
		public int RegisterDecimalFormat(XmlQualifiedName name, string infinitySymbol, string nanSymbol, string characters)
		{
			if (this._decimalFormats == null)
			{
				this._decimalFormats = new Dictionary<XmlQualifiedName, DecimalFormat>();
			}
			this._decimalFormats.Add(name, this.CreateDecimalFormat(infinitySymbol, nanSymbol, characters));
			return 0;
		}

		// Token: 0x0600344A RID: 13386 RVA: 0x00176A14 File Offset: 0x00175614
		private DecimalFormat CreateDecimalFormat(string infinitySymbol, string nanSymbol, string characters)
		{
			NumberFormatInfo numberFormatInfo = new NumberFormatInfo();
			numberFormatInfo.NumberDecimalSeparator = char.ToString(characters[0]);
			numberFormatInfo.NumberGroupSeparator = char.ToString(characters[1]);
			numberFormatInfo.PositiveInfinitySymbol = infinitySymbol;
			numberFormatInfo.NegativeSign = char.ToString(characters[7]);
			numberFormatInfo.NaNSymbol = nanSymbol;
			numberFormatInfo.PercentSymbol = char.ToString(characters[2]);
			numberFormatInfo.PerMilleSymbol = char.ToString(characters[3]);
			numberFormatInfo.NegativeInfinitySymbol = numberFormatInfo.NegativeSign + numberFormatInfo.PositiveInfinitySymbol;
			return new DecimalFormat(numberFormatInfo, characters[5], characters[4], characters[6]);
		}

		// Token: 0x0600344B RID: 13387 RVA: 0x00176AC1 File Offset: 0x001756C1
		public double RegisterDecimalFormatter(string formatPicture, string infinitySymbol, string nanSymbol, string characters)
		{
			if (this._decimalFormatters == null)
			{
				this._decimalFormatters = new List<DecimalFormatter>();
			}
			this._decimalFormatters.Add(new DecimalFormatter(formatPicture, this.CreateDecimalFormat(infinitySymbol, nanSymbol, characters)));
			return (double)(this._decimalFormatters.Count - 1);
		}

		// Token: 0x0600344C RID: 13388 RVA: 0x00176B00 File Offset: 0x00175700
		public string FormatNumberStatic(double value, double decimalFormatterIndex)
		{
			int index = (int)decimalFormatterIndex;
			return this._decimalFormatters[index].Format(value);
		}

		// Token: 0x0600344D RID: 13389 RVA: 0x00176B24 File Offset: 0x00175724
		public string FormatNumberDynamic(double value, string formatPicture, XmlQualifiedName decimalFormatName, string errorMessageName)
		{
			DecimalFormat decimalFormat;
			if (this._decimalFormats == null || !this._decimalFormats.TryGetValue(decimalFormatName, out decimalFormat))
			{
				throw new XslTransformException(SR.Xslt_NoDecimalFormat, new string[]
				{
					errorMessageName
				});
			}
			DecimalFormatter decimalFormatter = new DecimalFormatter(formatPicture, decimalFormat);
			return decimalFormatter.Format(value);
		}

		// Token: 0x0600344E RID: 13390 RVA: 0x00176B70 File Offset: 0x00175770
		public string NumberFormat(IList<XPathItem> value, string formatString, double lang, string letterValue, string groupingSeparator, double groupingSize)
		{
			NumberFormatter numberFormatter = new NumberFormatter(formatString, (int)lang, letterValue, groupingSeparator, (int)groupingSize);
			return numberFormatter.FormatSequence(value);
		}

		// Token: 0x0600344F RID: 13391 RVA: 0x00176B94 File Offset: 0x00175794
		public int LangToLcid(string lang, bool forwardCompatibility)
		{
			return XsltLibrary.LangToLcidInternal(lang, forwardCompatibility, null);
		}

		// Token: 0x06003450 RID: 13392 RVA: 0x00176BA0 File Offset: 0x001757A0
		internal static int LangToLcidInternal(string lang, bool forwardCompatibility, IErrorHelper errorHelper)
		{
			int result = 127;
			if (lang != null)
			{
				if (lang.Length == 0)
				{
					if (!forwardCompatibility)
					{
						if (errorHelper == null)
						{
							throw new XslTransformException(SR.Xslt_InvalidAttrValue, new string[]
							{
								"lang",
								lang
							});
						}
						errorHelper.ReportError(SR.Xslt_InvalidAttrValue, new string[]
						{
							"lang",
							lang
						});
					}
				}
				else
				{
					try
					{
						result = new CultureInfo(lang).LCID;
					}
					catch (ArgumentException)
					{
						if (!forwardCompatibility)
						{
							if (errorHelper == null)
							{
								throw new XslTransformException(SR.Xslt_InvalidLanguage, new string[]
								{
									lang
								});
							}
							errorHelper.ReportError(SR.Xslt_InvalidLanguage, new string[]
							{
								lang
							});
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06003451 RID: 13393 RVA: 0x00176C58 File Offset: 0x00175858
		internal static string LangToNameInternal(string lang, bool forwardCompatibility, IErrorHelper errorHelper)
		{
			string result = "";
			if (lang != null)
			{
				if (lang.Length == 0)
				{
					if (!forwardCompatibility)
					{
						if (errorHelper == null)
						{
							throw new XslTransformException(SR.Xslt_InvalidAttrValue, new string[]
							{
								"lang",
								lang
							});
						}
						errorHelper.ReportError(SR.Xslt_InvalidAttrValue, new string[]
						{
							"lang",
							lang
						});
					}
				}
				else
				{
					try
					{
						result = new CultureInfo(lang).Name;
					}
					catch (ArgumentException)
					{
						if (!forwardCompatibility)
						{
							if (errorHelper == null)
							{
								throw new XslTransformException(SR.Xslt_InvalidLanguage, new string[]
								{
									lang
								});
							}
							errorHelper.ReportError(SR.Xslt_InvalidLanguage, new string[]
							{
								lang
							});
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06003452 RID: 13394 RVA: 0x00176D14 File Offset: 0x00175914
		private static TypeCode GetTypeCode(XPathItem item)
		{
			Type valueType = item.ValueType;
			if (valueType == XsltConvert.StringType)
			{
				return TypeCode.String;
			}
			if (valueType == XsltConvert.DoubleType)
			{
				return TypeCode.Double;
			}
			return TypeCode.Boolean;
		}

		// Token: 0x06003453 RID: 13395 RVA: 0x00176D49 File Offset: 0x00175949
		private static TypeCode WeakestTypeCode(TypeCode typeCode1, TypeCode typeCode2)
		{
			if (typeCode1 >= typeCode2)
			{
				return typeCode2;
			}
			return typeCode1;
		}

		// Token: 0x06003454 RID: 13396 RVA: 0x00176D54 File Offset: 0x00175954
		private static bool CompareNumbers(XsltLibrary.ComparisonOperator op, double left, double right)
		{
			bool result;
			switch (op)
			{
			case XsltLibrary.ComparisonOperator.Eq:
				result = (left == right);
				break;
			case XsltLibrary.ComparisonOperator.Ne:
				result = (left != right);
				break;
			case XsltLibrary.ComparisonOperator.Lt:
				result = (left < right);
				break;
			case XsltLibrary.ComparisonOperator.Le:
				result = (left <= right);
				break;
			case XsltLibrary.ComparisonOperator.Gt:
				result = (left > right);
				break;
			default:
				result = (left >= right);
				break;
			}
			return result;
		}

		// Token: 0x06003455 RID: 13397 RVA: 0x00176DB0 File Offset: 0x001759B0
		private static bool CompareValues(XsltLibrary.ComparisonOperator op, XPathItem left, XPathItem right, TypeCode compType)
		{
			if (compType == TypeCode.Double)
			{
				return XsltLibrary.CompareNumbers(op, XsltConvert.ToDouble(left), XsltConvert.ToDouble(right));
			}
			if (compType == TypeCode.String)
			{
				return XsltConvert.ToString(left) == XsltConvert.ToString(right) == (op == XsltLibrary.ComparisonOperator.Eq);
			}
			return XsltConvert.ToBoolean(left) == XsltConvert.ToBoolean(right) == (op == XsltLibrary.ComparisonOperator.Eq);
		}

		// Token: 0x06003456 RID: 13398 RVA: 0x00176E08 File Offset: 0x00175A08
		private static bool CompareNodeSetAndValue(XsltLibrary.ComparisonOperator op, IList<XPathNavigator> nodeset, XPathItem val, TypeCode compType)
		{
			if (compType == TypeCode.Boolean)
			{
				return XsltLibrary.CompareNumbers(op, (double)((nodeset.Count != 0) ? 1 : 0), (double)(XsltConvert.ToBoolean(val) ? 1 : 0));
			}
			int count = nodeset.Count;
			for (int i = 0; i < count; i++)
			{
				if (XsltLibrary.CompareValues(op, nodeset[i], val, compType))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003457 RID: 13399 RVA: 0x00176E64 File Offset: 0x00175A64
		private static bool CompareNodeSetAndNodeSet(XsltLibrary.ComparisonOperator op, IList<XPathNavigator> left, IList<XPathNavigator> right, TypeCode compType)
		{
			int count = left.Count;
			int count2 = right.Count;
			for (int i = 0; i < count; i++)
			{
				for (int j = 0; j < count2; j++)
				{
					if (XsltLibrary.CompareValues(op, left[i], right[j], compType))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06003458 RID: 13400 RVA: 0x00176EB4 File Offset: 0x00175AB4
		public bool EqualityOperator(double opCode, IList<XPathItem> left, IList<XPathItem> right)
		{
			XsltLibrary.ComparisonOperator op = (XsltLibrary.ComparisonOperator)opCode;
			if (XsltLibrary.IsNodeSetOrRtf(left))
			{
				if (XsltLibrary.IsNodeSetOrRtf(right))
				{
					return XsltLibrary.CompareNodeSetAndNodeSet(op, XsltLibrary.ToNodeSetOrRtf(left), XsltLibrary.ToNodeSetOrRtf(right), TypeCode.String);
				}
				XPathItem xpathItem = right[0];
				return XsltLibrary.CompareNodeSetAndValue(op, XsltLibrary.ToNodeSetOrRtf(left), xpathItem, XsltLibrary.GetTypeCode(xpathItem));
			}
			else
			{
				if (XsltLibrary.IsNodeSetOrRtf(right))
				{
					XPathItem xpathItem2 = left[0];
					return XsltLibrary.CompareNodeSetAndValue(op, XsltLibrary.ToNodeSetOrRtf(right), xpathItem2, XsltLibrary.GetTypeCode(xpathItem2));
				}
				XPathItem xpathItem3 = left[0];
				XPathItem xpathItem4 = right[0];
				return XsltLibrary.CompareValues(op, xpathItem3, xpathItem4, XsltLibrary.WeakestTypeCode(XsltLibrary.GetTypeCode(xpathItem3), XsltLibrary.GetTypeCode(xpathItem4)));
			}
		}

		// Token: 0x06003459 RID: 13401 RVA: 0x00176F58 File Offset: 0x00175B58
		private static XsltLibrary.ComparisonOperator InvertOperator(XsltLibrary.ComparisonOperator op)
		{
			XsltLibrary.ComparisonOperator result;
			switch (op)
			{
			case XsltLibrary.ComparisonOperator.Lt:
				result = XsltLibrary.ComparisonOperator.Gt;
				break;
			case XsltLibrary.ComparisonOperator.Le:
				result = XsltLibrary.ComparisonOperator.Ge;
				break;
			case XsltLibrary.ComparisonOperator.Gt:
				result = XsltLibrary.ComparisonOperator.Lt;
				break;
			case XsltLibrary.ComparisonOperator.Ge:
				result = XsltLibrary.ComparisonOperator.Le;
				break;
			default:
				result = op;
				break;
			}
			return result;
		}

		// Token: 0x0600345A RID: 13402 RVA: 0x00176F94 File Offset: 0x00175B94
		public bool RelationalOperator(double opCode, IList<XPathItem> left, IList<XPathItem> right)
		{
			XsltLibrary.ComparisonOperator op = (XsltLibrary.ComparisonOperator)opCode;
			if (XsltLibrary.IsNodeSetOrRtf(left))
			{
				if (XsltLibrary.IsNodeSetOrRtf(right))
				{
					return XsltLibrary.CompareNodeSetAndNodeSet(op, XsltLibrary.ToNodeSetOrRtf(left), XsltLibrary.ToNodeSetOrRtf(right), TypeCode.Double);
				}
				XPathItem xpathItem = right[0];
				return XsltLibrary.CompareNodeSetAndValue(op, XsltLibrary.ToNodeSetOrRtf(left), xpathItem, XsltLibrary.WeakestTypeCode(XsltLibrary.GetTypeCode(xpathItem), TypeCode.Double));
			}
			else
			{
				if (XsltLibrary.IsNodeSetOrRtf(right))
				{
					XPathItem xpathItem2 = left[0];
					op = XsltLibrary.InvertOperator(op);
					return XsltLibrary.CompareNodeSetAndValue(op, XsltLibrary.ToNodeSetOrRtf(right), xpathItem2, XsltLibrary.WeakestTypeCode(XsltLibrary.GetTypeCode(xpathItem2), TypeCode.Double));
				}
				XPathItem left2 = left[0];
				XPathItem right2 = right[0];
				return XsltLibrary.CompareValues(op, left2, right2, TypeCode.Double);
			}
		}

		// Token: 0x0600345B RID: 13403 RVA: 0x0017703C File Offset: 0x00175C3C
		public bool IsSameNodeSort(XPathNavigator nav1, XPathNavigator nav2)
		{
			XPathNodeType nodeType = nav1.NodeType;
			XPathNodeType nodeType2 = nav2.NodeType;
			if (XPathNodeType.Text <= nodeType && nodeType <= XPathNodeType.Whitespace)
			{
				return XPathNodeType.Text <= nodeType2 && nodeType2 <= XPathNodeType.Whitespace;
			}
			return nodeType == nodeType2 && Ref.Equal(nav1.LocalName, nav2.LocalName) && Ref.Equal(nav1.NamespaceURI, nav2.NamespaceURI);
		}

		// Token: 0x0600345C RID: 13404 RVA: 0x00177097 File Offset: 0x00175C97
		private static bool IsNodeSetOrRtf(IList<XPathItem> val)
		{
			return val.Count != 1 || val[0].IsNode;
		}

		// Token: 0x0600345D RID: 13405 RVA: 0x001770B0 File Offset: 0x00175CB0
		private static IList<XPathNavigator> ToNodeSetOrRtf(IList<XPathItem> val)
		{
			return XmlILStorageConverter.ItemsToNavigators(val);
		}

		// Token: 0x04001D67 RID: 7527
		private readonly XmlQueryRuntime _runtime;

		// Token: 0x04001D68 RID: 7528
		private HybridDictionary _functionsAvail;

		// Token: 0x04001D69 RID: 7529
		private Dictionary<XmlQualifiedName, DecimalFormat> _decimalFormats;

		// Token: 0x04001D6A RID: 7530
		private List<DecimalFormatter> _decimalFormatters;

		// Token: 0x0200052D RID: 1325
		internal enum ComparisonOperator
		{
			// Token: 0x04001D6C RID: 7532
			Eq,
			// Token: 0x04001D6D RID: 7533
			Ne,
			// Token: 0x04001D6E RID: 7534
			Lt,
			// Token: 0x04001D6F RID: 7535
			Le,
			// Token: 0x04001D70 RID: 7536
			Gt,
			// Token: 0x04001D71 RID: 7537
			Ge
		}
	}
}
