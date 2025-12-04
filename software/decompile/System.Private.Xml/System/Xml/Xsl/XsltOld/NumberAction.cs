using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using System.Xml.XPath;
using System.Xml.Xsl.Runtime;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x0200047D RID: 1149
	internal class NumberAction : ContainerAction
	{
		// Token: 0x06002EC1 RID: 11969 RVA: 0x00160C5C File Offset: 0x0015F85C
		internal override bool CompileAttribute(Compiler compiler)
		{
			string localName = compiler.Input.LocalName;
			string value = compiler.Input.Value;
			if (Ref.Equal(localName, compiler.Atoms.Level))
			{
				if (value != "any" && value != "multiple" && value != "single")
				{
					throw XsltException.Create(SR.Xslt_InvalidAttrValue, new string[]
					{
						"level",
						value
					});
				}
				this._level = value;
			}
			else if (Ref.Equal(localName, compiler.Atoms.Count))
			{
				this._countPattern = value;
				this._countKey = compiler.AddQuery(value, true, true, true);
			}
			else if (Ref.Equal(localName, compiler.Atoms.From))
			{
				this._from = value;
				this._fromKey = compiler.AddQuery(value, true, true, true);
			}
			else if (Ref.Equal(localName, compiler.Atoms.Value))
			{
				this._value = value;
				this._valueKey = compiler.AddQuery(value);
			}
			else if (Ref.Equal(localName, compiler.Atoms.Format))
			{
				this._formatAvt = Avt.CompileAvt(compiler, value);
			}
			else if (Ref.Equal(localName, compiler.Atoms.Lang))
			{
				this._langAvt = Avt.CompileAvt(compiler, value);
			}
			else if (Ref.Equal(localName, compiler.Atoms.LetterValue))
			{
				this._letterAvt = Avt.CompileAvt(compiler, value);
			}
			else if (Ref.Equal(localName, compiler.Atoms.GroupingSeparator))
			{
				this._groupingSepAvt = Avt.CompileAvt(compiler, value);
			}
			else
			{
				if (!Ref.Equal(localName, compiler.Atoms.GroupingSize))
				{
					return false;
				}
				this._groupingSizeAvt = Avt.CompileAvt(compiler, value);
			}
			return true;
		}

		// Token: 0x06002EC2 RID: 11970 RVA: 0x00160E20 File Offset: 0x0015FA20
		internal override void Compile(Compiler compiler)
		{
			base.CompileAttributes(compiler);
			base.CheckEmpty(compiler);
			this._forwardCompatibility = compiler.ForwardCompatibility;
			this._formatTokens = NumberAction.ParseFormat(CompiledAction.PrecalculateAvt(ref this._formatAvt));
			this._letter = this.ParseLetter(CompiledAction.PrecalculateAvt(ref this._letterAvt));
			this._lang = CompiledAction.PrecalculateAvt(ref this._langAvt);
			this._groupingSep = CompiledAction.PrecalculateAvt(ref this._groupingSepAvt);
			if (this._groupingSep != null && this._groupingSep.Length > 1)
			{
				throw XsltException.Create(SR.Xslt_CharAttribute, new string[]
				{
					"grouping-separator"
				});
			}
			this._groupingSize = CompiledAction.PrecalculateAvt(ref this._groupingSizeAvt);
		}

		// Token: 0x06002EC3 RID: 11971 RVA: 0x00160ED8 File Offset: 0x0015FAD8
		private int numberAny(Processor processor, ActionFrame frame)
		{
			int num = 0;
			XPathNavigator xpathNavigator = frame.Node;
			if (xpathNavigator.NodeType == XPathNodeType.Attribute || xpathNavigator.NodeType == XPathNodeType.Namespace)
			{
				xpathNavigator = xpathNavigator.Clone();
				xpathNavigator.MoveToParent();
			}
			XPathNavigator xpathNavigator2 = xpathNavigator.Clone();
			if (this._fromKey != -1)
			{
				bool flag = false;
				while (!processor.Matches(xpathNavigator2, this._fromKey))
				{
					if (!xpathNavigator2.MoveToParent())
					{
						IL_56:
						XPathNodeIterator xpathNodeIterator = xpathNavigator2.SelectDescendants(XPathNodeType.All, true);
						while (xpathNodeIterator.MoveNext())
						{
							if (processor.Matches(xpathNodeIterator.Current, this._fromKey))
							{
								flag = true;
								num = 0;
							}
							else if (this.MatchCountKey(processor, frame.Node, xpathNodeIterator.Current))
							{
								num++;
							}
							if (xpathNodeIterator.Current.IsSamePosition(xpathNavigator))
							{
								break;
							}
						}
						if (!flag)
						{
							return 0;
						}
						return num;
					}
				}
				flag = true;
				goto IL_56;
			}
			xpathNavigator2.MoveToRoot();
			XPathNodeIterator xpathNodeIterator2 = xpathNavigator2.SelectDescendants(XPathNodeType.All, true);
			while (xpathNodeIterator2.MoveNext())
			{
				if (this.MatchCountKey(processor, frame.Node, xpathNodeIterator2.Current))
				{
					num++;
				}
				if (xpathNodeIterator2.Current.IsSamePosition(xpathNavigator))
				{
					break;
				}
			}
			return num;
		}

		// Token: 0x06002EC4 RID: 11972 RVA: 0x00160FE2 File Offset: 0x0015FBE2
		private bool checkFrom(Processor processor, XPathNavigator nav)
		{
			if (this._fromKey == -1)
			{
				return true;
			}
			while (!processor.Matches(nav, this._fromKey))
			{
				if (!nav.MoveToParent())
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002EC5 RID: 11973 RVA: 0x00161009 File Offset: 0x0015FC09
		private bool moveToCount(XPathNavigator nav, Processor processor, XPathNavigator contextNode)
		{
			while (this._fromKey == -1 || !processor.Matches(nav, this._fromKey))
			{
				if (this.MatchCountKey(processor, contextNode, nav))
				{
					return true;
				}
				if (!nav.MoveToParent())
				{
					return false;
				}
			}
			return false;
		}

		// Token: 0x06002EC6 RID: 11974 RVA: 0x0016103C File Offset: 0x0015FC3C
		private int numberCount(XPathNavigator nav, Processor processor, XPathNavigator contextNode)
		{
			XPathNavigator xpathNavigator = nav.Clone();
			int num = 1;
			if (xpathNavigator.MoveToParent())
			{
				xpathNavigator.MoveToFirstChild();
				while (!xpathNavigator.IsSamePosition(nav))
				{
					if (this.MatchCountKey(processor, contextNode, xpathNavigator))
					{
						num++;
					}
					if (!xpathNavigator.MoveToNext())
					{
						break;
					}
				}
			}
			return num;
		}

		// Token: 0x06002EC7 RID: 11975 RVA: 0x00161084 File Offset: 0x0015FC84
		private static object SimplifyValue(object value)
		{
			if (Type.GetTypeCode(value.GetType()) == TypeCode.Object)
			{
				XPathNodeIterator xpathNodeIterator = value as XPathNodeIterator;
				if (xpathNodeIterator != null)
				{
					if (xpathNodeIterator.MoveNext())
					{
						return xpathNodeIterator.Current.Value;
					}
					return string.Empty;
				}
				else
				{
					XPathNavigator xpathNavigator = value as XPathNavigator;
					if (xpathNavigator != null)
					{
						return xpathNavigator.Value;
					}
				}
			}
			return value;
		}

		// Token: 0x06002EC8 RID: 11976 RVA: 0x001610D8 File Offset: 0x0015FCD8
		internal override void Execute(Processor processor, ActionFrame frame)
		{
			ArrayList numberList = processor.NumberList;
			int state = frame.State;
			if (state != 0)
			{
				if (state != 2)
				{
					return;
				}
			}
			else
			{
				numberList.Clear();
				if (this._valueKey != -1)
				{
					numberList.Add(NumberAction.SimplifyValue(processor.Evaluate(frame, this._valueKey)));
				}
				else if (this._level == "any")
				{
					int num = this.numberAny(processor, frame);
					if (num != 0)
					{
						numberList.Add(num);
					}
				}
				else
				{
					bool flag = this._level == "multiple";
					XPathNavigator node = frame.Node;
					XPathNavigator xpathNavigator = frame.Node.Clone();
					if (xpathNavigator.NodeType == XPathNodeType.Attribute || xpathNavigator.NodeType == XPathNodeType.Namespace)
					{
						xpathNavigator.MoveToParent();
					}
					while (this.moveToCount(xpathNavigator, processor, node))
					{
						numberList.Insert(0, this.numberCount(xpathNavigator, processor, node));
						if (!flag || !xpathNavigator.MoveToParent())
						{
							break;
						}
					}
					if (!this.checkFrom(processor, xpathNavigator))
					{
						numberList.Clear();
					}
				}
				frame.StoredOutput = NumberAction.Format(numberList, (this._formatAvt == null) ? this._formatTokens : NumberAction.ParseFormat(this._formatAvt.Evaluate(processor, frame)), (this._langAvt == null) ? this._lang : this._langAvt.Evaluate(processor, frame), (this._letterAvt == null) ? this._letter : this.ParseLetter(this._letterAvt.Evaluate(processor, frame)), (this._groupingSepAvt == null) ? this._groupingSep : this._groupingSepAvt.Evaluate(processor, frame), (this._groupingSizeAvt == null) ? this._groupingSize : this._groupingSizeAvt.Evaluate(processor, frame));
			}
			if (!processor.TextEvent(frame.StoredOutput))
			{
				frame.State = 2;
				return;
			}
			frame.Finished();
		}

		// Token: 0x06002EC9 RID: 11977 RVA: 0x001612A8 File Offset: 0x0015FEA8
		private bool MatchCountKey(Processor processor, XPathNavigator contextNode, XPathNavigator nav)
		{
			if (this._countKey != -1)
			{
				return processor.Matches(nav, this._countKey);
			}
			return contextNode.Name == nav.Name && this.BasicNodeType(contextNode.NodeType) == this.BasicNodeType(nav.NodeType);
		}

		// Token: 0x06002ECA RID: 11978 RVA: 0x001612FC File Offset: 0x0015FEFC
		private XPathNodeType BasicNodeType(XPathNodeType type)
		{
			if (type == XPathNodeType.SignificantWhitespace || type == XPathNodeType.Whitespace)
			{
				return XPathNodeType.Text;
			}
			return type;
		}

		// Token: 0x06002ECB RID: 11979 RVA: 0x0016130C File Offset: 0x0015FF0C
		private static string Format(ArrayList numberlist, List<NumberAction.FormatInfo> tokens, string lang, string letter, string groupingSep, string groupingSize)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			if (tokens != null)
			{
				num = tokens.Count;
			}
			NumberAction.NumberingFormat numberingFormat = new NumberAction.NumberingFormat();
			if (groupingSize != null)
			{
				try
				{
					numberingFormat.setGroupingSize(Convert.ToInt32(groupingSize, CultureInfo.InvariantCulture));
				}
				catch (FormatException)
				{
				}
				catch (OverflowException)
				{
				}
			}
			if (groupingSep != null)
			{
				int length = groupingSep.Length;
				numberingFormat.setGroupingSeparator(groupingSep);
			}
			if (0 < num)
			{
				NumberAction.FormatInfo formatInfo = tokens[0];
				NumberAction.FormatInfo formatInfo2 = null;
				if (num % 2 == 1)
				{
					formatInfo2 = tokens[num - 1];
					num--;
				}
				NumberAction.FormatInfo formatInfo3 = (2 < num) ? tokens[num - 2] : NumberAction.s_defaultSeparator;
				NumberAction.FormatInfo formatInfo4 = (0 < num) ? tokens[num - 1] : NumberAction.s_defaultFormat;
				if (formatInfo != null)
				{
					stringBuilder.Append(formatInfo.formatString);
				}
				int count = numberlist.Count;
				for (int i = 0; i < count; i++)
				{
					int num2 = i * 2;
					bool flag = num2 < num;
					if (0 < i)
					{
						NumberAction.FormatInfo formatInfo5 = flag ? tokens[num2] : formatInfo3;
						stringBuilder.Append(formatInfo5.formatString);
					}
					NumberAction.FormatInfo formatInfo6 = flag ? tokens[num2 + 1] : formatInfo4;
					numberingFormat.setNumberingType(formatInfo6.numSequence);
					numberingFormat.setMinLen(formatInfo6.length);
					stringBuilder.Append(numberingFormat.FormatItem(numberlist[i]));
				}
				if (formatInfo2 != null)
				{
					stringBuilder.Append(formatInfo2.formatString);
				}
			}
			else
			{
				numberingFormat.setNumberingType(NumberingSequence.FirstDecimal);
				for (int j = 0; j < numberlist.Count; j++)
				{
					if (j != 0)
					{
						stringBuilder.Append('.');
					}
					stringBuilder.Append(numberingFormat.FormatItem(numberlist[j]));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06002ECC RID: 11980 RVA: 0x001614D0 File Offset: 0x001600D0
		private static void mapFormatToken(string wsToken, int startLen, int tokLen, out NumberingSequence seq, out int pminlen)
		{
			char c = wsToken[startLen];
			bool flag = false;
			pminlen = 1;
			seq = NumberingSequence.Nil;
			int num = (int)c;
			if (num <= 2406)
			{
				if (num != 48 && num != 2406)
				{
					goto IL_71;
				}
			}
			else if (num != 3664 && num != 51067 && num != 65296)
			{
				goto IL_71;
			}
			do
			{
				pminlen++;
			}
			while (--tokLen > 0 && c == wsToken[++startLen]);
			if (wsToken[startLen] != c + '\u0001')
			{
				flag = true;
			}
			IL_71:
			if (!flag)
			{
				int num2 = (int)wsToken[startLen];
				if (num2 <= 3665)
				{
					if (num2 <= 1072)
					{
						if (num2 <= 73)
						{
							if (num2 == 49)
							{
								seq = NumberingSequence.FirstDecimal;
								goto IL_31F;
							}
							if (num2 == 65)
							{
								seq = NumberingSequence.FirstAlpha;
								goto IL_31F;
							}
							if (num2 == 73)
							{
								seq = NumberingSequence.FirstSpecial;
								goto IL_31F;
							}
						}
						else if (num2 <= 105)
						{
							if (num2 == 97)
							{
								seq = NumberingSequence.LCLetter;
								goto IL_31F;
							}
							if (num2 == 105)
							{
								seq = NumberingSequence.LCRoman;
								goto IL_31F;
							}
						}
						else
						{
							if (num2 == 1040)
							{
								seq = NumberingSequence.UCRus;
								goto IL_31F;
							}
							if (num2 == 1072)
							{
								seq = NumberingSequence.LCRus;
								goto IL_31F;
							}
						}
					}
					else if (num2 <= 2309)
					{
						if (num2 == 1488)
						{
							seq = NumberingSequence.Hebrew;
							goto IL_31F;
						}
						if (num2 == 1571)
						{
							seq = NumberingSequence.ArabicScript;
							goto IL_31F;
						}
						if (num2 == 2309)
						{
							seq = NumberingSequence.Hindi2;
							goto IL_31F;
						}
					}
					else if (num2 <= 2407)
					{
						if (num2 == 2325)
						{
							seq = NumberingSequence.Hindi1;
							goto IL_31F;
						}
						if (num2 == 2407)
						{
							seq = NumberingSequence.Hindi3;
							goto IL_31F;
						}
					}
					else
					{
						if (num2 == 3585)
						{
							seq = NumberingSequence.Thai1;
							goto IL_31F;
						}
						if (num2 == 3665)
						{
							seq = NumberingSequence.Thai2;
							goto IL_31F;
						}
					}
				}
				else if (num2 <= 23376)
				{
					if (num2 <= 12593)
					{
						if (num2 == 12450)
						{
							seq = NumberingSequence.DAiueo;
							goto IL_31F;
						}
						if (num2 == 12452)
						{
							seq = NumberingSequence.DIroha;
							goto IL_31F;
						}
						if (num2 == 12593)
						{
							seq = NumberingSequence.DChosung;
							goto IL_31F;
						}
					}
					else if (num2 <= 22769)
					{
						if (num2 == 19968)
						{
							seq = NumberingSequence.FEDecimal;
							goto IL_31F;
						}
						if (num2 == 22769)
						{
							seq = NumberingSequence.DbNum3;
							goto IL_31F;
						}
					}
					else
					{
						if (num2 == 22777)
						{
							seq = NumberingSequence.ChnCmplx;
							goto IL_31F;
						}
						if (num2 == 23376)
						{
							seq = NumberingSequence.Zodiac2;
							goto IL_31F;
						}
					}
				}
				else if (num2 <= 51068)
				{
					if (num2 != 30002)
					{
						if (num2 == 44032)
						{
							seq = NumberingSequence.Ganada;
							goto IL_31F;
						}
						if (num2 == 51068)
						{
							seq = NumberingSequence.KorDbNum1;
							goto IL_31F;
						}
					}
					else
					{
						if (tokLen > 1 && wsToken[startLen + 1] == '子')
						{
							seq = NumberingSequence.Zodiac3;
							tokLen--;
							startLen++;
							goto IL_31F;
						}
						seq = NumberingSequence.Zodiac1;
						goto IL_31F;
					}
				}
				else if (num2 <= 65297)
				{
					if (num2 == 54616)
					{
						seq = NumberingSequence.KorDbNum3;
						goto IL_31F;
					}
					if (num2 == 65297)
					{
						seq = NumberingSequence.DArabic;
						goto IL_31F;
					}
				}
				else
				{
					if (num2 == 65393)
					{
						seq = NumberingSequence.Aiueo;
						goto IL_31F;
					}
					if (num2 == 65394)
					{
						seq = NumberingSequence.Iroha;
						goto IL_31F;
					}
				}
				seq = NumberingSequence.FirstDecimal;
			}
			IL_31F:
			if (flag)
			{
				seq = NumberingSequence.FirstDecimal;
				pminlen = 0;
			}
		}

		// Token: 0x06002ECD RID: 11981 RVA: 0x00161808 File Offset: 0x00160408
		[return: NotNullIfNotNull("formatString")]
		private static List<NumberAction.FormatInfo> ParseFormat(string formatString)
		{
			if (formatString == null || formatString.Length == 0)
			{
				return null;
			}
			int i = 0;
			bool flag = CharUtil.IsAlphaNumeric(formatString[i]);
			List<NumberAction.FormatInfo> list = new List<NumberAction.FormatInfo>();
			int num = 0;
			if (flag)
			{
				list.Add(null);
			}
			while (i <= formatString.Length)
			{
				bool flag2 = (i < formatString.Length) ? CharUtil.IsAlphaNumeric(formatString[i]) : (!flag);
				if (flag != flag2)
				{
					NumberAction.FormatInfo formatInfo = new NumberAction.FormatInfo();
					if (flag)
					{
						NumberAction.mapFormatToken(formatString, num, i - num, out formatInfo.numSequence, out formatInfo.length);
					}
					else
					{
						formatInfo.isSeparator = true;
						formatInfo.formatString = formatString.Substring(num, i - num);
					}
					num = i;
					i++;
					list.Add(formatInfo);
					flag = flag2;
				}
				else
				{
					i++;
				}
			}
			return list;
		}

		// Token: 0x06002ECE RID: 11982 RVA: 0x001618C8 File Offset: 0x001604C8
		private string ParseLetter(string letter)
		{
			if (letter == null || letter == "traditional" || letter == "alphabetic")
			{
				return letter;
			}
			if (!this._forwardCompatibility)
			{
				throw XsltException.Create(SR.Xslt_InvalidAttrValue, new string[]
				{
					"letter-value",
					letter
				});
			}
			return null;
		}

		// Token: 0x040019FB RID: 6651
		private static readonly NumberAction.FormatInfo s_defaultFormat = new NumberAction.FormatInfo(false, "0");

		// Token: 0x040019FC RID: 6652
		private static readonly NumberAction.FormatInfo s_defaultSeparator = new NumberAction.FormatInfo(true, ".");

		// Token: 0x040019FD RID: 6653
		private string _level;

		// Token: 0x040019FE RID: 6654
		private string _countPattern;

		// Token: 0x040019FF RID: 6655
		private int _countKey = -1;

		// Token: 0x04001A00 RID: 6656
		private string _from;

		// Token: 0x04001A01 RID: 6657
		private int _fromKey = -1;

		// Token: 0x04001A02 RID: 6658
		private string _value;

		// Token: 0x04001A03 RID: 6659
		private int _valueKey = -1;

		// Token: 0x04001A04 RID: 6660
		private Avt _formatAvt;

		// Token: 0x04001A05 RID: 6661
		private Avt _langAvt;

		// Token: 0x04001A06 RID: 6662
		private Avt _letterAvt;

		// Token: 0x04001A07 RID: 6663
		private Avt _groupingSepAvt;

		// Token: 0x04001A08 RID: 6664
		private Avt _groupingSizeAvt;

		// Token: 0x04001A09 RID: 6665
		private List<NumberAction.FormatInfo> _formatTokens;

		// Token: 0x04001A0A RID: 6666
		private string _lang;

		// Token: 0x04001A0B RID: 6667
		private string _letter;

		// Token: 0x04001A0C RID: 6668
		private string _groupingSep;

		// Token: 0x04001A0D RID: 6669
		private string _groupingSize;

		// Token: 0x04001A0E RID: 6670
		private bool _forwardCompatibility;

		// Token: 0x0200047E RID: 1150
		internal class FormatInfo
		{
			// Token: 0x06002ED1 RID: 11985 RVA: 0x00161959 File Offset: 0x00160559
			public FormatInfo(bool isSeparator, string formatString)
			{
				this.isSeparator = isSeparator;
				this.formatString = formatString;
			}

			// Token: 0x06002ED2 RID: 11986 RVA: 0x000700C8 File Offset: 0x0006ECC8
			public FormatInfo()
			{
			}

			// Token: 0x04001A0F RID: 6671
			public bool isSeparator;

			// Token: 0x04001A10 RID: 6672
			public NumberingSequence numSequence;

			// Token: 0x04001A11 RID: 6673
			public int length;

			// Token: 0x04001A12 RID: 6674
			public string formatString;
		}

		// Token: 0x0200047F RID: 1151
		private class NumberingFormat : NumberFormatterBase
		{
			// Token: 0x06002ED3 RID: 11987 RVA: 0x0016196F File Offset: 0x0016056F
			internal NumberingFormat()
			{
			}

			// Token: 0x06002ED4 RID: 11988 RVA: 0x00161977 File Offset: 0x00160577
			internal void setNumberingType(NumberingSequence seq)
			{
				this._seq = seq;
			}

			// Token: 0x06002ED5 RID: 11989 RVA: 0x00161980 File Offset: 0x00160580
			internal void setMinLen(int cMinLen)
			{
				this._cMinLen = cMinLen;
			}

			// Token: 0x06002ED6 RID: 11990 RVA: 0x00161989 File Offset: 0x00160589
			internal void setGroupingSeparator(string separator)
			{
				this._separator = separator;
			}

			// Token: 0x06002ED7 RID: 11991 RVA: 0x00161992 File Offset: 0x00160592
			internal void setGroupingSize(int sizeGroup)
			{
				if (0 <= sizeGroup && sizeGroup <= 9)
				{
					this._sizeGroup = sizeGroup;
				}
			}

			// Token: 0x06002ED8 RID: 11992 RVA: 0x001619A4 File Offset: 0x001605A4
			internal string FormatItem(object value)
			{
				double num;
				if (value is int)
				{
					num = (double)((int)value);
				}
				else
				{
					num = XmlConvert.ToXPathDouble(value);
					if (0.5 > num || double.IsPositiveInfinity(num))
					{
						return XmlConvert.ToXPathString(value);
					}
					num = XmlConvert.XPathRound(num);
				}
				NumberingSequence seq = this._seq;
				if (seq != NumberingSequence.FirstDecimal)
				{
					if (seq - NumberingSequence.FirstAlpha > 1)
					{
						if (seq - NumberingSequence.FirstSpecial <= 1)
						{
							if (num <= 32767.0)
							{
								StringBuilder stringBuilder = new StringBuilder();
								NumberFormatterBase.ConvertToRoman(stringBuilder, num, this._seq == NumberingSequence.FirstSpecial);
								return stringBuilder.ToString();
							}
						}
					}
					else if (num <= 2147483647.0)
					{
						StringBuilder stringBuilder2 = new StringBuilder();
						NumberFormatterBase.ConvertToAlphabetic(stringBuilder2, num, (this._seq == NumberingSequence.FirstAlpha) ? 'A' : 'a', 26);
						return stringBuilder2.ToString();
					}
				}
				return NumberAction.NumberingFormat.ConvertToArabic(num, this._cMinLen, this._sizeGroup, this._separator);
			}

			// Token: 0x06002ED9 RID: 11993 RVA: 0x00161A7C File Offset: 0x0016067C
			private static string ConvertToArabic(double val, int minLength, int groupSize, string groupSeparator)
			{
				string text;
				if (groupSize != 0 && groupSeparator != null)
				{
					NumberFormatInfo numberFormatInfo = new NumberFormatInfo();
					numberFormatInfo.NumberGroupSizes = new int[]
					{
						groupSize
					};
					numberFormatInfo.NumberGroupSeparator = groupSeparator;
					if (Math.Floor(val) == val)
					{
						numberFormatInfo.NumberDecimalDigits = 0;
					}
					text = val.ToString("N", numberFormatInfo);
				}
				else
				{
					text = Convert.ToString(val, CultureInfo.InvariantCulture);
				}
				if (text.Length >= minLength)
				{
					return text;
				}
				StringBuilder stringBuilder = new StringBuilder(minLength);
				stringBuilder.Append('0', minLength - text.Length);
				stringBuilder.Append(text);
				return stringBuilder.ToString();
			}

			// Token: 0x04001A13 RID: 6675
			private NumberingSequence _seq;

			// Token: 0x04001A14 RID: 6676
			private int _cMinLen;

			// Token: 0x04001A15 RID: 6677
			private string _separator;

			// Token: 0x04001A16 RID: 6678
			private int _sizeGroup;
		}
	}
}
