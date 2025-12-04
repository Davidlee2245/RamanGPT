using System;
using System.Collections.Generic;
using System.Xml.Xsl.Qil;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000419 RID: 1049
	internal class TemplateMatch
	{
		// Token: 0x17000C6C RID: 3180
		// (get) Token: 0x06002ADC RID: 10972 RVA: 0x0014965B File Offset: 0x0014825B
		public XmlNodeKindFlags NodeKind
		{
			get
			{
				return this._nodeKind;
			}
		}

		// Token: 0x17000C6D RID: 3181
		// (get) Token: 0x06002ADD RID: 10973 RVA: 0x00149663 File Offset: 0x00148263
		public QilName QName
		{
			get
			{
				return this._qname;
			}
		}

		// Token: 0x17000C6E RID: 3182
		// (get) Token: 0x06002ADE RID: 10974 RVA: 0x0014966B File Offset: 0x0014826B
		public QilIterator Iterator
		{
			get
			{
				return this._iterator;
			}
		}

		// Token: 0x17000C6F RID: 3183
		// (get) Token: 0x06002ADF RID: 10975 RVA: 0x00149673 File Offset: 0x00148273
		public QilNode Condition
		{
			get
			{
				return this._condition;
			}
		}

		// Token: 0x17000C70 RID: 3184
		// (get) Token: 0x06002AE0 RID: 10976 RVA: 0x0014967B File Offset: 0x0014827B
		public QilFunction TemplateFunction
		{
			get
			{
				return this._template.Function;
			}
		}

		// Token: 0x06002AE1 RID: 10977 RVA: 0x00149688 File Offset: 0x00148288
		public TemplateMatch(Template template, QilLoop filter)
		{
			this._template = template;
			this._priority = (double.IsNaN(template.Priority) ? XPathPatternBuilder.GetPriority(filter) : template.Priority);
			this._iterator = filter.Variable;
			this._condition = filter.Body;
			XPathPatternBuilder.CleanAnnotation(filter);
			this.NipOffTypeNameCheck();
		}

		// Token: 0x06002AE2 RID: 10978 RVA: 0x001496E8 File Offset: 0x001482E8
		private void NipOffTypeNameCheck()
		{
			QilBinary[] array = new QilBinary[4];
			int num = -1;
			QilNode qilNode = this._condition;
			this._nodeKind = XmlNodeKindFlags.None;
			this._qname = null;
			while (qilNode.NodeType == QilNodeType.And)
			{
				qilNode = (array[++num & 3] = (QilBinary)qilNode).Left;
			}
			if (qilNode.NodeType != QilNodeType.IsType)
			{
				return;
			}
			QilBinary qilBinary = (QilBinary)qilNode;
			if (qilBinary.Left != this._iterator || qilBinary.Right.NodeType != QilNodeType.LiteralType)
			{
				return;
			}
			XmlNodeKindFlags nodeKinds = qilBinary.Right.XmlType.NodeKinds;
			if (!Bits.ExactlyOne((uint)nodeKinds))
			{
				return;
			}
			this._nodeKind = nodeKinds;
			QilBinary qilBinary2 = array[num & 3];
			if (qilBinary2 != null && qilBinary2.Right.NodeType == QilNodeType.Eq)
			{
				QilBinary qilBinary3 = (QilBinary)qilBinary2.Right;
				if (qilBinary3.Left.NodeType == QilNodeType.NameOf && ((QilUnary)qilBinary3.Left).Child == this._iterator && qilBinary3.Right.NodeType == QilNodeType.LiteralQName)
				{
					this._qname = (QilName)((QilLiteral)qilBinary3.Right).Value;
					num--;
				}
			}
			QilBinary qilBinary4 = array[num & 3];
			QilBinary qilBinary5 = array[num - 1 & 3];
			if (qilBinary5 != null)
			{
				qilBinary5.Left = qilBinary4.Right;
				return;
			}
			if (qilBinary4 != null)
			{
				this._condition = qilBinary4.Right;
				return;
			}
			this._condition = null;
		}

		// Token: 0x04001825 RID: 6181
		public static readonly TemplateMatch.TemplateMatchComparer Comparer = new TemplateMatch.TemplateMatchComparer();

		// Token: 0x04001826 RID: 6182
		private readonly Template _template;

		// Token: 0x04001827 RID: 6183
		private readonly double _priority;

		// Token: 0x04001828 RID: 6184
		private XmlNodeKindFlags _nodeKind;

		// Token: 0x04001829 RID: 6185
		private QilName _qname;

		// Token: 0x0400182A RID: 6186
		private readonly QilIterator _iterator;

		// Token: 0x0400182B RID: 6187
		private QilNode _condition;

		// Token: 0x0200041A RID: 1050
		internal class TemplateMatchComparer : IComparer<TemplateMatch>
		{
			// Token: 0x06002AE4 RID: 10980 RVA: 0x00149860 File Offset: 0x00148460
			public int Compare(TemplateMatch x, TemplateMatch y)
			{
				if (x._priority > y._priority)
				{
					return 1;
				}
				if (x._priority >= y._priority)
				{
					return x._template.OrderNumber - y._template.OrderNumber;
				}
				return -1;
			}
		}
	}
}
