using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x0200002C RID: 44
	[DebuggerDisplay("{ToString()}")]
	internal abstract class Query : ResetableIterator
	{
		// Token: 0x060000F8 RID: 248 RVA: 0x00072396 File Offset: 0x00070F96
		public Query()
		{
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0007239E File Offset: 0x00070F9E
		protected Query(Query other) : base(other)
		{
		}

		// Token: 0x060000FA RID: 250 RVA: 0x000723A7 File Offset: 0x00070FA7
		public override bool MoveNext()
		{
			return this.Advance() != null;
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000FB RID: 251 RVA: 0x000723B4 File Offset: 0x00070FB4
		public override int Count
		{
			get
			{
				if (this.count == -1)
				{
					Query query = (Query)this.Clone();
					query.Reset();
					this.count = 0;
					while (query.MoveNext())
					{
						this.count++;
					}
				}
				return this.count;
			}
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00070D8A File Offset: 0x0006F98A
		public virtual void SetXsltContext(XsltContext context)
		{
		}

		// Token: 0x060000FD RID: 253
		public abstract object Evaluate(XPathNodeIterator nodeIterator);

		// Token: 0x060000FE RID: 254
		public abstract XPathNavigator Advance();

		// Token: 0x060000FF RID: 255 RVA: 0x00072401 File Offset: 0x00071001
		public virtual XPathNavigator MatchNode(XPathNavigator current)
		{
			throw XPathException.Create(SR.Xp_InvalidPattern);
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000100 RID: 256 RVA: 0x0007240D File Offset: 0x0007100D
		public virtual double XsltDefaultPriority
		{
			get
			{
				return 0.5;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000101 RID: 257
		public abstract XPathResultType StaticType { get; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000102 RID: 258 RVA: 0x00072418 File Offset: 0x00071018
		public virtual QueryProps Properties
		{
			get
			{
				return QueryProps.Merge;
			}
		}

		// Token: 0x06000103 RID: 259 RVA: 0x0007241C File Offset: 0x0007101C
		[return: NotNullIfNotNull("input")]
		public static Query Clone(Query input)
		{
			if (input != null)
			{
				return (Query)input.Clone();
			}
			return null;
		}

		// Token: 0x06000104 RID: 260 RVA: 0x0007242E File Offset: 0x0007102E
		[return: NotNullIfNotNull("input")]
		protected static XPathNodeIterator Clone(XPathNodeIterator input)
		{
			if (input != null)
			{
				return input.Clone();
			}
			return null;
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0007243B File Offset: 0x0007103B
		[return: NotNullIfNotNull("input")]
		protected static XPathNavigator Clone(XPathNavigator input)
		{
			if (input != null)
			{
				return input.Clone();
			}
			return null;
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00072448 File Offset: 0x00071048
		public static bool Insert(List<XPathNavigator> buffer, XPathNavigator nav)
		{
			int i = 0;
			int num = buffer.Count;
			if (num != 0)
			{
				XmlNodeOrder xmlNodeOrder = Query.CompareNodes(buffer[num - 1], nav);
				if (xmlNodeOrder == XmlNodeOrder.Before)
				{
					buffer.Add(nav.Clone());
					return true;
				}
				if (xmlNodeOrder == XmlNodeOrder.Same)
				{
					return false;
				}
				num--;
			}
			while (i < num)
			{
				int median = Query.GetMedian(i, num);
				XmlNodeOrder xmlNodeOrder2 = Query.CompareNodes(buffer[median], nav);
				if (xmlNodeOrder2 != XmlNodeOrder.Before)
				{
					if (xmlNodeOrder2 == XmlNodeOrder.Same)
					{
						return false;
					}
					num = median;
				}
				else
				{
					i = median + 1;
				}
			}
			buffer.Insert(i, nav.Clone());
			return true;
		}

		// Token: 0x06000107 RID: 263 RVA: 0x000724CA File Offset: 0x000710CA
		private static int GetMedian(int l, int r)
		{
			return (int)((uint)(l + r) >> 1);
		}

		// Token: 0x06000108 RID: 264 RVA: 0x000724D4 File Offset: 0x000710D4
		public static XmlNodeOrder CompareNodes(XPathNavigator l, XPathNavigator r)
		{
			XmlNodeOrder xmlNodeOrder = l.ComparePosition(r);
			if (xmlNodeOrder == XmlNodeOrder.Unknown)
			{
				XPathNavigator xpathNavigator = l.Clone();
				xpathNavigator.MoveToRoot();
				string baseURI = xpathNavigator.BaseURI;
				if (!xpathNavigator.MoveTo(r))
				{
					xpathNavigator = r.Clone();
				}
				xpathNavigator.MoveToRoot();
				string baseURI2 = xpathNavigator.BaseURI;
				int num = string.CompareOrdinal(baseURI, baseURI2);
				xmlNodeOrder = ((num < 0) ? XmlNodeOrder.Before : ((num > 0) ? XmlNodeOrder.After : XmlNodeOrder.Unknown));
			}
			return xmlNodeOrder;
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0007253A File Offset: 0x0007113A
		protected XPathResultType GetXPathType(object value)
		{
			if (value is XPathNodeIterator)
			{
				return XPathResultType.NodeSet;
			}
			if (value is string)
			{
				return XPathResultType.String;
			}
			if (value is double)
			{
				return XPathResultType.Number;
			}
			if (value is bool)
			{
				return XPathResultType.Boolean;
			}
			return (XPathResultType)4;
		}
	}
}
