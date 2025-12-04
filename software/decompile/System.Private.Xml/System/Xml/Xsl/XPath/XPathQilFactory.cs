using System;
using System.Xml.Schema;
using System.Xml.Xsl.Qil;
using System.Xml.Xsl.Runtime;

namespace System.Xml.Xsl.XPath
{
	// Token: 0x020004C5 RID: 1221
	internal class XPathQilFactory : QilPatternFactory
	{
		// Token: 0x0600311A RID: 12570 RVA: 0x0016BF30 File Offset: 0x0016AB30
		public XPathQilFactory(QilFactory f, bool debug) : base(f, debug)
		{
		}

		// Token: 0x0600311B RID: 12571 RVA: 0x0016BF3A File Offset: 0x0016AB3A
		public QilNode Error(string res, QilNode args)
		{
			return base.Error(this.InvokeFormatMessage(base.String(res), args));
		}

		// Token: 0x0600311C RID: 12572 RVA: 0x0016BF50 File Offset: 0x0016AB50
		public QilNode Error(ISourceLineInfo lineInfo, string res, params string[] args)
		{
			return base.Error(base.String(XslLoadException.CreateMessage(lineInfo, res, args)));
		}

		// Token: 0x0600311D RID: 12573 RVA: 0x0016BF68 File Offset: 0x0016AB68
		public QilIterator FirstNode(QilNode n)
		{
			QilIterator qilIterator = base.For(base.DocOrderDistinct(n));
			return base.For(base.Filter(qilIterator, base.Eq(base.PositionOf(qilIterator), base.Int32(1))));
		}

		// Token: 0x0600311E RID: 12574 RVA: 0x0016BFA4 File Offset: 0x0016ABA4
		public bool IsAnyType(QilNode n)
		{
			XmlQueryType xmlType = n.XmlType;
			return !xmlType.IsStrict && !xmlType.IsNode;
		}

		// Token: 0x0600311F RID: 12575 RVA: 0x0016BFD0 File Offset: 0x0016ABD0
		public bool CannotBeNodeSet(QilNode n)
		{
			XmlQueryType xmlType = n.XmlType;
			return xmlType.IsAtomicValue && !xmlType.IsEmpty && !(n is QilIterator);
		}

		// Token: 0x06003120 RID: 12576 RVA: 0x0016C004 File Offset: 0x0016AC04
		public QilNode SafeDocOrderDistinct(QilNode n)
		{
			XmlQueryType xmlType = n.XmlType;
			if (xmlType.MaybeMany)
			{
				if (xmlType.IsNode && xmlType.IsNotRtf)
				{
					return base.DocOrderDistinct(n);
				}
				if (!xmlType.IsAtomicValue)
				{
					QilIterator qilIterator;
					return base.Loop(qilIterator = base.Let(n), base.Conditional(base.Gt(base.Length(qilIterator), base.Int32(1)), base.DocOrderDistinct(base.TypeAssert(qilIterator, XmlQueryTypeFactory.NodeNotRtfS)), qilIterator));
				}
			}
			return n;
		}

		// Token: 0x06003121 RID: 12577 RVA: 0x0016C07E File Offset: 0x0016AC7E
		public QilNode InvokeFormatMessage(QilNode res, QilNode args)
		{
			return base.XsltInvokeEarlyBound(base.QName("format-message"), XsltMethods.FormatMessage, XmlQueryTypeFactory.StringX, new QilNode[]
			{
				res,
				args
			});
		}

		// Token: 0x06003122 RID: 12578 RVA: 0x0016C0AC File Offset: 0x0016ACAC
		public QilNode InvokeEqualityOperator(QilNodeType op, QilNode left, QilNode right)
		{
			left = base.TypeAssert(left, XmlQueryTypeFactory.ItemS);
			right = base.TypeAssert(right, XmlQueryTypeFactory.ItemS);
			double num;
			if (op == QilNodeType.Eq)
			{
				num = 0.0;
			}
			else
			{
				num = 1.0;
			}
			double val = num;
			return base.XsltInvokeEarlyBound(base.QName("EqualityOperator"), XsltMethods.EqualityOperator, XmlQueryTypeFactory.BooleanX, new QilNode[]
			{
				base.Double(val),
				left,
				right
			});
		}

		// Token: 0x06003123 RID: 12579 RVA: 0x0016C128 File Offset: 0x0016AD28
		public QilNode InvokeRelationalOperator(QilNodeType op, QilNode left, QilNode right)
		{
			left = base.TypeAssert(left, XmlQueryTypeFactory.ItemS);
			right = base.TypeAssert(right, XmlQueryTypeFactory.ItemS);
			double num;
			switch (op)
			{
			case QilNodeType.Gt:
				num = 4.0;
				goto IL_65;
			case QilNodeType.Lt:
				num = 2.0;
				goto IL_65;
			case QilNodeType.Le:
				num = 3.0;
				goto IL_65;
			}
			num = 5.0;
			IL_65:
			double val = num;
			return base.XsltInvokeEarlyBound(base.QName("RelationalOperator"), XsltMethods.RelationalOperator, XmlQueryTypeFactory.BooleanX, new QilNode[]
			{
				base.Double(val),
				left,
				right
			});
		}

		// Token: 0x06003124 RID: 12580 RVA: 0x0016C1D0 File Offset: 0x0016ADD0
		public QilNode ConvertToType(XmlTypeCode requiredType, QilNode n)
		{
			if (requiredType == XmlTypeCode.Item)
			{
				return n;
			}
			if (requiredType != XmlTypeCode.Node)
			{
				switch (requiredType)
				{
				case XmlTypeCode.String:
					return this.ConvertToString(n);
				case XmlTypeCode.Boolean:
					return this.ConvertToBoolean(n);
				case XmlTypeCode.Double:
					return this.ConvertToNumber(n);
				}
				return null;
			}
			return this.EnsureNodeSet(n);
		}

		// Token: 0x06003125 RID: 12581 RVA: 0x0016C228 File Offset: 0x0016AE28
		public QilNode ConvertToString(QilNode n)
		{
			switch (n.XmlType.TypeCode)
			{
			case XmlTypeCode.String:
				return n;
			case XmlTypeCode.Boolean:
				if (n.NodeType == QilNodeType.True)
				{
					return base.String("true");
				}
				if (n.NodeType != QilNodeType.False)
				{
					return base.Conditional(n, base.String("true"), base.String("false"));
				}
				return base.String("false");
			case XmlTypeCode.Double:
				if (n.NodeType != QilNodeType.LiteralDouble)
				{
					return base.XsltConvert(n, XmlQueryTypeFactory.StringX);
				}
				return base.String(XPathConvert.DoubleToString((QilLiteral)n));
			}
			if (n.XmlType.IsNode)
			{
				return base.XPathNodeValue(this.SafeDocOrderDistinct(n));
			}
			return base.XsltConvert(n, XmlQueryTypeFactory.StringX);
		}

		// Token: 0x06003126 RID: 12582 RVA: 0x0016C304 File Offset: 0x0016AF04
		public QilNode ConvertToBoolean(QilNode n)
		{
			switch (n.XmlType.TypeCode)
			{
			case XmlTypeCode.String:
				if (n.NodeType != QilNodeType.LiteralString)
				{
					return base.Ne(base.StrLength(n), base.Int32(0));
				}
				return base.Boolean(((QilLiteral)n).Length != 0);
			case XmlTypeCode.Boolean:
				return n;
			case XmlTypeCode.Double:
				if (n.NodeType != QilNodeType.LiteralDouble)
				{
					QilIterator qilIterator;
					return base.Loop(qilIterator = base.Let(n), base.Or(base.Lt(qilIterator, base.Double(0.0)), base.Lt(base.Double(0.0), qilIterator)));
				}
				return base.Boolean((QilLiteral)n < 0.0 || 0.0 < (QilLiteral)n);
			}
			if (n.XmlType.IsNode)
			{
				return base.Not(base.IsEmpty(n));
			}
			return base.XsltConvert(n, XmlQueryTypeFactory.BooleanX);
		}

		// Token: 0x06003127 RID: 12583 RVA: 0x0016C428 File Offset: 0x0016B028
		public QilNode ConvertToNumber(QilNode n)
		{
			switch (n.XmlType.TypeCode)
			{
			case XmlTypeCode.String:
				return base.XsltConvert(n, XmlQueryTypeFactory.DoubleX);
			case XmlTypeCode.Boolean:
				if (n.NodeType == QilNodeType.True)
				{
					return base.Double(1.0);
				}
				if (n.NodeType != QilNodeType.False)
				{
					return base.Conditional(n, base.Double(1.0), base.Double(0.0));
				}
				return base.Double(0.0);
			case XmlTypeCode.Double:
				return n;
			}
			if (n.XmlType.IsNode)
			{
				return base.XsltConvert(base.XPathNodeValue(this.SafeDocOrderDistinct(n)), XmlQueryTypeFactory.DoubleX);
			}
			return base.XsltConvert(n, XmlQueryTypeFactory.DoubleX);
		}

		// Token: 0x06003128 RID: 12584 RVA: 0x0016C4FB File Offset: 0x0016B0FB
		public QilNode ConvertToNode(QilNode n)
		{
			if (n.XmlType.IsNode && n.XmlType.IsNotRtf && n.XmlType.IsSingleton)
			{
				return n;
			}
			return base.XsltConvert(n, XmlQueryTypeFactory.NodeNotRtf);
		}

		// Token: 0x06003129 RID: 12585 RVA: 0x0016C532 File Offset: 0x0016B132
		public QilNode ConvertToNodeSet(QilNode n)
		{
			if (n.XmlType.IsNode && n.XmlType.IsNotRtf)
			{
				return n;
			}
			return base.XsltConvert(n, XmlQueryTypeFactory.NodeNotRtfS);
		}

		// Token: 0x0600312A RID: 12586 RVA: 0x0016C55C File Offset: 0x0016B15C
		public QilNode TryEnsureNodeSet(QilNode n)
		{
			if (n.XmlType.IsNode && n.XmlType.IsNotRtf)
			{
				return n;
			}
			if (this.CannotBeNodeSet(n))
			{
				return null;
			}
			return this.InvokeEnsureNodeSet(n);
		}

		// Token: 0x0600312B RID: 12587 RVA: 0x0016C58C File Offset: 0x0016B18C
		public QilNode EnsureNodeSet(QilNode n)
		{
			QilNode qilNode = this.TryEnsureNodeSet(n);
			if (qilNode == null)
			{
				throw new XPathCompileException(SR.XPath_NodeSetExpected, Array.Empty<string>());
			}
			return qilNode;
		}

		// Token: 0x0600312C RID: 12588 RVA: 0x0016C5B5 File Offset: 0x0016B1B5
		public QilNode InvokeEnsureNodeSet(QilNode n)
		{
			return base.XsltInvokeEarlyBound(base.QName("ensure-node-set"), XsltMethods.EnsureNodeSet, XmlQueryTypeFactory.NodeSDod, new QilNode[]
			{
				n
			});
		}

		// Token: 0x0600312D RID: 12589 RVA: 0x0016C5DC File Offset: 0x0016B1DC
		public QilNode Id(QilNode context, QilNode id)
		{
			if (id.XmlType.IsSingleton)
			{
				return base.Deref(context, this.ConvertToString(id));
			}
			QilIterator n;
			return base.Loop(n = base.For(id), base.Deref(context, this.ConvertToString(n)));
		}

		// Token: 0x0600312E RID: 12590 RVA: 0x0016C622 File Offset: 0x0016B222
		public QilNode InvokeStartsWith(QilNode str1, QilNode str2)
		{
			return base.XsltInvokeEarlyBound(base.QName("starts-with"), XsltMethods.StartsWith, XmlQueryTypeFactory.BooleanX, new QilNode[]
			{
				str1,
				str2
			});
		}

		// Token: 0x0600312F RID: 12591 RVA: 0x0016C64D File Offset: 0x0016B24D
		public QilNode InvokeContains(QilNode str1, QilNode str2)
		{
			return base.XsltInvokeEarlyBound(base.QName("contains"), XsltMethods.Contains, XmlQueryTypeFactory.BooleanX, new QilNode[]
			{
				str1,
				str2
			});
		}

		// Token: 0x06003130 RID: 12592 RVA: 0x0016C678 File Offset: 0x0016B278
		public QilNode InvokeSubstringBefore(QilNode str1, QilNode str2)
		{
			return base.XsltInvokeEarlyBound(base.QName("substring-before"), XsltMethods.SubstringBefore, XmlQueryTypeFactory.StringX, new QilNode[]
			{
				str1,
				str2
			});
		}

		// Token: 0x06003131 RID: 12593 RVA: 0x0016C6A3 File Offset: 0x0016B2A3
		public QilNode InvokeSubstringAfter(QilNode str1, QilNode str2)
		{
			return base.XsltInvokeEarlyBound(base.QName("substring-after"), XsltMethods.SubstringAfter, XmlQueryTypeFactory.StringX, new QilNode[]
			{
				str1,
				str2
			});
		}

		// Token: 0x06003132 RID: 12594 RVA: 0x0016C6CE File Offset: 0x0016B2CE
		public QilNode InvokeSubstring(QilNode str, QilNode start)
		{
			return base.XsltInvokeEarlyBound(base.QName("substring"), XsltMethods.Substring2, XmlQueryTypeFactory.StringX, new QilNode[]
			{
				str,
				start
			});
		}

		// Token: 0x06003133 RID: 12595 RVA: 0x0016C6F9 File Offset: 0x0016B2F9
		public QilNode InvokeSubstring(QilNode str, QilNode start, QilNode length)
		{
			return base.XsltInvokeEarlyBound(base.QName("substring"), XsltMethods.Substring3, XmlQueryTypeFactory.StringX, new QilNode[]
			{
				str,
				start,
				length
			});
		}

		// Token: 0x06003134 RID: 12596 RVA: 0x0016C728 File Offset: 0x0016B328
		public QilNode InvokeNormalizeSpace(QilNode str)
		{
			return base.XsltInvokeEarlyBound(base.QName("normalize-space"), XsltMethods.NormalizeSpace, XmlQueryTypeFactory.StringX, new QilNode[]
			{
				str
			});
		}

		// Token: 0x06003135 RID: 12597 RVA: 0x0016C74F File Offset: 0x0016B34F
		public QilNode InvokeTranslate(QilNode str1, QilNode str2, QilNode str3)
		{
			return base.XsltInvokeEarlyBound(base.QName("translate"), XsltMethods.Translate, XmlQueryTypeFactory.StringX, new QilNode[]
			{
				str1,
				str2,
				str3
			});
		}

		// Token: 0x06003136 RID: 12598 RVA: 0x0016C77E File Offset: 0x0016B37E
		public QilNode InvokeLang(QilNode lang, QilNode context)
		{
			return base.XsltInvokeEarlyBound(base.QName("lang"), XsltMethods.Lang, XmlQueryTypeFactory.BooleanX, new QilNode[]
			{
				lang,
				context
			});
		}

		// Token: 0x06003137 RID: 12599 RVA: 0x0016C7A9 File Offset: 0x0016B3A9
		public QilNode InvokeFloor(QilNode value)
		{
			return base.XsltInvokeEarlyBound(base.QName("floor"), XsltMethods.Floor, XmlQueryTypeFactory.DoubleX, new QilNode[]
			{
				value
			});
		}

		// Token: 0x06003138 RID: 12600 RVA: 0x0016C7D0 File Offset: 0x0016B3D0
		public QilNode InvokeCeiling(QilNode value)
		{
			return base.XsltInvokeEarlyBound(base.QName("ceiling"), XsltMethods.Ceiling, XmlQueryTypeFactory.DoubleX, new QilNode[]
			{
				value
			});
		}

		// Token: 0x06003139 RID: 12601 RVA: 0x0016C7F7 File Offset: 0x0016B3F7
		public QilNode InvokeRound(QilNode value)
		{
			return base.XsltInvokeEarlyBound(base.QName("round"), XsltMethods.Round, XmlQueryTypeFactory.DoubleX, new QilNode[]
			{
				value
			});
		}
	}
}
