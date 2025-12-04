using System;
using System.Collections;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000015 RID: 21
	internal class CompiledXpathExpr : XPathExpression
	{
		// Token: 0x06000068 RID: 104 RVA: 0x00070D4A File Offset: 0x0006F94A
		internal CompiledXpathExpr(Query query, string expression, bool needContext)
		{
			this._query = query;
			this._expr = expression;
			this._needContext = needContext;
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00070D67 File Offset: 0x0006F967
		internal Query QueryTree
		{
			get
			{
				if (this._needContext)
				{
					throw XPathException.Create(SR.Xp_NoContext);
				}
				return this._query;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00070D82 File Offset: 0x0006F982
		public override string Expression
		{
			get
			{
				return this._expr;
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00070D8A File Offset: 0x0006F98A
		public virtual void CheckErrors()
		{
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00070D8C File Offset: 0x0006F98C
		public override void AddSort(object expr, IComparer comparer)
		{
			string text = expr as string;
			Query evalQuery;
			if (text != null)
			{
				evalQuery = new QueryBuilder().Build(text, out this._needContext);
			}
			else
			{
				CompiledXpathExpr compiledXpathExpr = expr as CompiledXpathExpr;
				if (compiledXpathExpr == null)
				{
					throw XPathException.Create(SR.Xp_BadQueryObject);
				}
				evalQuery = compiledXpathExpr.QueryTree;
			}
			SortQuery sortQuery = this._query as SortQuery;
			if (sortQuery == null)
			{
				sortQuery = (this._query = new SortQuery(this._query));
			}
			sortQuery.AddSort(evalQuery, comparer);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00070DFF File Offset: 0x0006F9FF
		public override void AddSort(object expr, XmlSortOrder order, XmlCaseOrder caseOrder, string lang, XmlDataType dataType)
		{
			this.AddSort(expr, new XPathComparerHelper(order, caseOrder, lang, dataType));
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00070E13 File Offset: 0x0006FA13
		public override XPathExpression Clone()
		{
			return new CompiledXpathExpr(Query.Clone(this._query), this._expr, this._needContext);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00070E31 File Offset: 0x0006FA31
		public override void SetContext(XmlNamespaceManager nsManager)
		{
			this.SetContext(nsManager);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00070E3C File Offset: 0x0006FA3C
		public override void SetContext(IXmlNamespaceResolver nsResolver)
		{
			XsltContext xsltContext = nsResolver as XsltContext;
			if (xsltContext == null)
			{
				if (nsResolver == null)
				{
					nsResolver = new XmlNamespaceManager(new NameTable());
				}
				xsltContext = new CompiledXpathExpr.UndefinedXsltContext(nsResolver);
			}
			this._query.SetXsltContext(xsltContext);
			this._needContext = false;
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00070E7C File Offset: 0x0006FA7C
		public override XPathResultType ReturnType
		{
			get
			{
				return this._query.StaticType;
			}
		}

		// Token: 0x0400003A RID: 58
		private Query _query;

		// Token: 0x0400003B RID: 59
		private readonly string _expr;

		// Token: 0x0400003C RID: 60
		private bool _needContext;

		// Token: 0x02000016 RID: 22
		private class UndefinedXsltContext : XsltContext
		{
			// Token: 0x06000072 RID: 114 RVA: 0x00070E89 File Offset: 0x0006FA89
			public UndefinedXsltContext(IXmlNamespaceResolver nsResolver) : base(false)
			{
				this._nsResolver = nsResolver;
			}

			// Token: 0x17000022 RID: 34
			// (get) Token: 0x06000073 RID: 115 RVA: 0x00070E99 File Offset: 0x0006FA99
			public override string DefaultNamespace
			{
				get
				{
					return string.Empty;
				}
			}

			// Token: 0x06000074 RID: 116 RVA: 0x00070EA0 File Offset: 0x0006FAA0
			public override string LookupNamespace(string prefix)
			{
				if (prefix.Length == 0)
				{
					return string.Empty;
				}
				string text = this._nsResolver.LookupNamespace(prefix);
				if (text == null)
				{
					throw XPathException.Create(SR.XmlUndefinedAlias, prefix);
				}
				return text;
			}

			// Token: 0x06000075 RID: 117 RVA: 0x00070ED8 File Offset: 0x0006FAD8
			public override IXsltContextVariable ResolveVariable(string prefix, string name)
			{
				throw XPathException.Create(SR.Xp_UndefinedXsltContext);
			}

			// Token: 0x06000076 RID: 118 RVA: 0x00070ED8 File Offset: 0x0006FAD8
			public override IXsltContextFunction ResolveFunction(string prefix, string name, XPathResultType[] ArgTypes)
			{
				throw XPathException.Create(SR.Xp_UndefinedXsltContext);
			}

			// Token: 0x17000023 RID: 35
			// (get) Token: 0x06000077 RID: 119 RVA: 0x00070238 File Offset: 0x0006EE38
			public override bool Whitespace
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06000078 RID: 120 RVA: 0x00070238 File Offset: 0x0006EE38
			public override bool PreserveWhitespace(XPathNavigator node)
			{
				return false;
			}

			// Token: 0x06000079 RID: 121 RVA: 0x00070EE4 File Offset: 0x0006FAE4
			public override int CompareDocument(string baseUri, string nextbaseUri)
			{
				return string.CompareOrdinal(baseUri, nextbaseUri);
			}

			// Token: 0x0400003D RID: 61
			private readonly IXmlNamespaceResolver _nsResolver;
		}
	}
}
