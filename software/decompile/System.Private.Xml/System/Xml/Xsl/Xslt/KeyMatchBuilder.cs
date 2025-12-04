using System;
using System.Diagnostics.CodeAnalysis;
using System.Xml.Xsl.Qil;
using System.Xml.Xsl.XPath;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000416 RID: 1046
	internal class KeyMatchBuilder : XPathBuilder, XPathPatternParser.IPatternBuilder, IXPathBuilder<QilNode>
	{
		// Token: 0x06002AD2 RID: 10962 RVA: 0x00148CCA File Offset: 0x001478CA
		public KeyMatchBuilder(IXPathEnvironment env) : base(env)
		{
			this._convertor = new KeyMatchBuilder.PathConvertor(env.Factory);
		}

		// Token: 0x06002AD3 RID: 10963 RVA: 0x00148CE4 File Offset: 0x001478E4
		public override void StartBuild()
		{
			if (this._depth == 0)
			{
				base.StartBuild();
			}
			this._depth++;
		}

		// Token: 0x06002AD4 RID: 10964 RVA: 0x00148D04 File Offset: 0x00147904
		[return: NotNullIfNotNull("result")]
		public override QilNode EndBuild(QilNode result)
		{
			this._depth--;
			if (result == null)
			{
				return base.EndBuild(result);
			}
			if (this._depth == 0)
			{
				result = this._convertor.ConvertReletive2Absolute(result, this.fixupCurrent);
				result = base.EndBuild(result);
			}
			return result;
		}

		// Token: 0x06002AD5 RID: 10965 RVA: 0x0007140D File Offset: 0x0007000D
		public virtual IXPathBuilder<QilNode> GetPredicateBuilder(QilNode ctx)
		{
			return this;
		}

		// Token: 0x040017AB RID: 6059
		private int _depth;

		// Token: 0x040017AC RID: 6060
		private readonly KeyMatchBuilder.PathConvertor _convertor;

		// Token: 0x02000417 RID: 1047
		internal class PathConvertor : QilReplaceVisitor
		{
			// Token: 0x06002AD6 RID: 10966 RVA: 0x00148D50 File Offset: 0x00147950
			public PathConvertor(XPathQilFactory f) : base(f.BaseFactory)
			{
				this.f = f;
			}

			// Token: 0x06002AD7 RID: 10967 RVA: 0x00148D65 File Offset: 0x00147965
			public QilNode ConvertReletive2Absolute(QilNode node, QilNode fixup)
			{
				QilDepthChecker.Check(node);
				this._fixup = fixup;
				return this.Visit(node);
			}

			// Token: 0x06002AD8 RID: 10968 RVA: 0x00148D7B File Offset: 0x0014797B
			protected override QilNode Visit(QilNode n)
			{
				if (n.NodeType == QilNodeType.Union || n.NodeType == QilNodeType.DocOrderDistinct || n.NodeType == QilNodeType.Filter || n.NodeType == QilNodeType.Loop)
				{
					return base.Visit(n);
				}
				return n;
			}

			// Token: 0x06002AD9 RID: 10969 RVA: 0x00148DB0 File Offset: 0x001479B0
			protected override QilNode VisitLoop(QilLoop n)
			{
				if (n.Variable.Binding.NodeType == QilNodeType.Root || n.Variable.Binding.NodeType == QilNodeType.Deref)
				{
					return n;
				}
				if (n.Variable.Binding.NodeType == QilNodeType.Content)
				{
					QilUnary qilUnary = (QilUnary)n.Variable.Binding;
					QilIterator qilIterator = this.f.For(this.f.DescendantOrSelf(this.f.Root(this._fixup)));
					qilUnary.Child = qilIterator;
					n.Variable.Binding = this.f.Loop(qilIterator, qilUnary);
					return n;
				}
				n.Variable.Binding = this.Visit(n.Variable.Binding);
				return n;
			}

			// Token: 0x06002ADA RID: 10970 RVA: 0x00148E72 File Offset: 0x00147A72
			protected override QilNode VisitFilter(QilLoop n)
			{
				return this.VisitLoop(n);
			}

			// Token: 0x040017AD RID: 6061
			private new readonly XPathQilFactory f;

			// Token: 0x040017AE RID: 6062
			private QilNode _fixup;
		}
	}
}
