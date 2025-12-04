using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Xml.XPath;
using System.Xml.Xsl.Qil;
using System.Xml.Xsl.XPath;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000429 RID: 1065
	internal class XPathPatternBuilder : XPathPatternParser.IPatternBuilder, IXPathBuilder<QilNode>
	{
		// Token: 0x06002B9E RID: 11166 RVA: 0x001508DC File Offset: 0x0014F4DC
		public XPathPatternBuilder(IXPathEnvironment environment)
		{
			this._environment = environment;
			this._f = environment.Factory;
			this._predicateEnvironment = new XPathPatternBuilder.XPathPredicateEnvironment(environment);
			this._predicateBuilder = new XPathBuilder(this._predicateEnvironment);
			this._fixupNode = this._f.Unknown(XmlQueryTypeFactory.NodeNotRtfS);
		}

		// Token: 0x17000C77 RID: 3191
		// (get) Token: 0x06002B9F RID: 11167 RVA: 0x00150935 File Offset: 0x0014F535
		public QilNode FixupNode
		{
			get
			{
				return this._fixupNode;
			}
		}

		// Token: 0x06002BA0 RID: 11168 RVA: 0x0015093D File Offset: 0x0014F53D
		public virtual void StartBuild()
		{
			this._inTheBuild = true;
		}

		// Token: 0x06002BA1 RID: 11169 RVA: 0x00150946 File Offset: 0x0014F546
		private void FixupFilterBinding(QilLoop filter, QilNode newBinding)
		{
			filter.Variable.Binding = newBinding;
		}

		// Token: 0x06002BA2 RID: 11170 RVA: 0x00150954 File Offset: 0x0014F554
		[return: NotNullIfNotNull("result")]
		public virtual QilNode EndBuild(QilNode result)
		{
			this._inTheBuild = false;
			return result;
		}

		// Token: 0x06002BA3 RID: 11171 RVA: 0x00150960 File Offset: 0x0014F560
		public QilNode Operator(XPathOperator op, QilNode left, QilNode right)
		{
			if (left.NodeType == QilNodeType.Sequence)
			{
				((QilList)left).Add(right);
				return left;
			}
			return this._f.Sequence(left, right);
		}

		// Token: 0x06002BA4 RID: 11172 RVA: 0x00150988 File Offset: 0x0014F588
		private static QilLoop BuildAxisFilter(QilPatternFactory f, QilIterator itr, XPathAxis xpathAxis, XPathNodeType nodeType, string name, string nsUri)
		{
			QilNode right = (name != null && nsUri != null) ? f.Eq(f.NameOf(itr), f.QName(name, nsUri)) : ((nsUri != null) ? f.Eq(f.NamespaceUriOf(itr), f.String(nsUri)) : ((name != null) ? f.Eq(f.LocalNameOf(itr), f.String(name)) : f.True()));
			XmlNodeKindFlags xmlNodeKindFlags = XPathBuilder.AxisTypeMask(itr.XmlType.NodeKinds, nodeType, xpathAxis);
			QilNode left = (xmlNodeKindFlags == XmlNodeKindFlags.None) ? f.False() : ((xmlNodeKindFlags == itr.XmlType.NodeKinds) ? f.True() : f.IsType(itr, XmlQueryTypeFactory.NodeChoice(xmlNodeKindFlags)));
			QilLoop qilLoop = f.BaseFactory.Filter(itr, f.And(left, right));
			qilLoop.XmlType = XmlQueryTypeFactory.PrimeProduct(XmlQueryTypeFactory.NodeChoice(xmlNodeKindFlags), qilLoop.XmlType.Cardinality);
			return qilLoop;
		}

		// Token: 0x06002BA5 RID: 11173 RVA: 0x00150A68 File Offset: 0x0014F668
		public QilNode Axis(XPathAxis xpathAxis, XPathNodeType nodeType, string prefix, string name)
		{
			if (xpathAxis != XPathAxis.DescendantOrSelf)
			{
				QilLoop qilLoop;
				double priority;
				if (xpathAxis != XPathAxis.Root)
				{
					string nsUri = (prefix == null) ? null : this._environment.ResolvePrefix(prefix);
					qilLoop = XPathPatternBuilder.BuildAxisFilter(this._f, this._f.For(this._fixupNode), xpathAxis, nodeType, name, nsUri);
					if (nodeType - XPathNodeType.Element > 1)
					{
						if (nodeType != XPathNodeType.ProcessingInstruction)
						{
							priority = -0.5;
						}
						else
						{
							priority = ((name != null) ? 0.0 : -0.5);
						}
					}
					else if (name != null)
					{
						priority = 0.0;
					}
					else if (prefix != null)
					{
						priority = -0.25;
					}
					else
					{
						priority = -0.5;
					}
				}
				else
				{
					QilIterator expr;
					qilLoop = this._f.BaseFactory.Filter(expr = this._f.For(this._fixupNode), this._f.IsType(expr, XmlQueryTypeFactory.Document));
					priority = 0.5;
				}
				XPathPatternBuilder.SetPriority(qilLoop, priority);
				XPathPatternBuilder.SetLastParent(qilLoop, qilLoop);
				return qilLoop;
			}
			return this._f.Nop(this._fixupNode);
		}

		// Token: 0x06002BA6 RID: 11174 RVA: 0x00150B78 File Offset: 0x0014F778
		public QilNode JoinStep(QilNode left, QilNode right)
		{
			if (left.NodeType == QilNodeType.Nop)
			{
				QilUnary qilUnary = (QilUnary)left;
				qilUnary.Child = right;
				return qilUnary;
			}
			XPathPatternBuilder.CleanAnnotation(left);
			QilLoop qilLoop = (QilLoop)left;
			bool flag = false;
			if (right.NodeType == QilNodeType.Nop)
			{
				flag = true;
				QilUnary qilUnary2 = (QilUnary)right;
				right = qilUnary2.Child;
			}
			QilLoop lastParent = XPathPatternBuilder.GetLastParent(right);
			this.FixupFilterBinding(qilLoop, flag ? this._f.Ancestor(lastParent.Variable) : this._f.Parent(lastParent.Variable));
			lastParent.Body = this._f.And(lastParent.Body, this._f.Not(this._f.IsEmpty(qilLoop)));
			XPathPatternBuilder.SetPriority(right, 0.5);
			XPathPatternBuilder.SetLastParent(right, qilLoop);
			return right;
		}

		// Token: 0x06002BA7 RID: 11175 RVA: 0x0007140A File Offset: 0x0007000A
		QilNode IXPathBuilder<QilNode>.Predicate(QilNode node, QilNode condition, bool isReverseStep)
		{
			return null;
		}

		// Token: 0x06002BA8 RID: 11176 RVA: 0x00150C48 File Offset: 0x0014F848
		public QilNode BuildPredicates(QilNode nodeset, List<QilNode> predicates)
		{
			List<QilNode> list = new List<QilNode>(predicates.Count);
			foreach (QilNode predicate in predicates)
			{
				list.Add(XPathBuilder.PredicateToBoolean(predicate, this._f, this._predicateEnvironment));
			}
			QilLoop qilLoop = (QilLoop)nodeset;
			QilIterator variable = qilLoop.Variable;
			if (this._predicateEnvironment.numFixupLast == 0 && this._predicateEnvironment.numFixupPosition == 0)
			{
				foreach (QilNode right in list)
				{
					qilLoop.Body = this._f.And(qilLoop.Body, right);
				}
				qilLoop.Body = this._predicateEnvironment.fixupVisitor.Fixup(qilLoop.Body, variable, null);
			}
			else
			{
				QilIterator qilIterator = this._f.For(this._f.Parent(variable));
				QilNode binding = this._f.Content(qilIterator);
				QilLoop qilLoop2 = (QilLoop)nodeset.DeepClone(this._f.BaseFactory);
				qilLoop2.Variable.Binding = binding;
				qilLoop2 = (QilLoop)this._f.Loop(qilIterator, qilLoop2);
				QilNode qilNode = qilLoop2;
				foreach (QilNode predicate2 in list)
				{
					qilNode = XPathBuilder.BuildOnePredicate(qilNode, predicate2, false, this._f, this._predicateEnvironment.fixupVisitor, ref this._predicateEnvironment.numFixupCurrent, ref this._predicateEnvironment.numFixupPosition, ref this._predicateEnvironment.numFixupLast);
				}
				QilIterator qilIterator2 = this._f.For(qilNode);
				QilNode set = this._f.Filter(qilIterator2, this._f.Is(qilIterator2, variable));
				qilLoop.Body = this._f.Not(this._f.IsEmpty(set));
				qilLoop.Body = this._f.And(this._f.IsType(variable, qilLoop.XmlType), qilLoop.Body);
			}
			XPathPatternBuilder.SetPriority(nodeset, 0.5);
			return nodeset;
		}

		// Token: 0x06002BA9 RID: 11177 RVA: 0x00150EB4 File Offset: 0x0014FAB4
		public QilNode Function(string prefix, string name, IList<QilNode> args)
		{
			QilIterator qilIterator = this._f.For(this._fixupNode);
			QilNode binding;
			if (name == "id")
			{
				binding = this._f.Id(qilIterator, args[0]);
			}
			else
			{
				binding = this._environment.ResolveFunction(prefix, name, args, new XPathPatternBuilder.XsltFunctionFocus(qilIterator));
			}
			QilIterator left;
			QilLoop qilLoop = this._f.BaseFactory.Filter(qilIterator, this._f.Not(this._f.IsEmpty(this._f.Filter(left = this._f.For(binding), this._f.Is(left, qilIterator)))));
			XPathPatternBuilder.SetPriority(qilLoop, 0.5);
			XPathPatternBuilder.SetLastParent(qilLoop, qilLoop);
			return qilLoop;
		}

		// Token: 0x06002BAA RID: 11178 RVA: 0x00150F70 File Offset: 0x0014FB70
		public QilNode String(string value)
		{
			return this._f.String(value);
		}

		// Token: 0x06002BAB RID: 11179 RVA: 0x00150F7E File Offset: 0x0014FB7E
		public QilNode Number(double value)
		{
			throw new XmlException(SR.Xml_InternalError);
		}

		// Token: 0x06002BAC RID: 11180 RVA: 0x00150F7E File Offset: 0x0014FB7E
		public QilNode Variable(string prefix, string name)
		{
			throw new XmlException(SR.Xml_InternalError);
		}

		// Token: 0x06002BAD RID: 11181 RVA: 0x00150F8C File Offset: 0x0014FB8C
		public static void SetPriority(QilNode node, double priority)
		{
			XPathPatternBuilder.Annotation annotation = ((XPathPatternBuilder.Annotation)node.Annotation) ?? new XPathPatternBuilder.Annotation();
			annotation.Priority = priority;
			node.Annotation = annotation;
		}

		// Token: 0x06002BAE RID: 11182 RVA: 0x00150FBC File Offset: 0x0014FBBC
		public static double GetPriority(QilNode node)
		{
			return ((XPathPatternBuilder.Annotation)node.Annotation).Priority;
		}

		// Token: 0x06002BAF RID: 11183 RVA: 0x00150FD0 File Offset: 0x0014FBD0
		private static void SetLastParent(QilNode node, QilLoop parent)
		{
			XPathPatternBuilder.Annotation annotation = ((XPathPatternBuilder.Annotation)node.Annotation) ?? new XPathPatternBuilder.Annotation();
			annotation.Parent = parent;
			node.Annotation = annotation;
		}

		// Token: 0x06002BB0 RID: 11184 RVA: 0x00151000 File Offset: 0x0014FC00
		private static QilLoop GetLastParent(QilNode node)
		{
			return ((XPathPatternBuilder.Annotation)node.Annotation).Parent;
		}

		// Token: 0x06002BB1 RID: 11185 RVA: 0x00151012 File Offset: 0x0014FC12
		public static void CleanAnnotation(QilNode node)
		{
			node.Annotation = null;
		}

		// Token: 0x06002BB2 RID: 11186 RVA: 0x0015101C File Offset: 0x0014FC1C
		public IXPathBuilder<QilNode> GetPredicateBuilder(QilNode ctx)
		{
			QilLoop qilLoop = (QilLoop)ctx;
			return this._predicateBuilder;
		}

		// Token: 0x0400188F RID: 6287
		private readonly XPathPatternBuilder.XPathPredicateEnvironment _predicateEnvironment;

		// Token: 0x04001890 RID: 6288
		private readonly XPathBuilder _predicateBuilder;

		// Token: 0x04001891 RID: 6289
		private bool _inTheBuild;

		// Token: 0x04001892 RID: 6290
		private readonly XPathQilFactory _f;

		// Token: 0x04001893 RID: 6291
		private readonly QilNode _fixupNode;

		// Token: 0x04001894 RID: 6292
		private readonly IXPathEnvironment _environment;

		// Token: 0x0200042A RID: 1066
		private class Annotation
		{
			// Token: 0x04001895 RID: 6293
			public double Priority;

			// Token: 0x04001896 RID: 6294
			public QilLoop Parent;
		}

		// Token: 0x0200042B RID: 1067
		private class XPathPredicateEnvironment : IXPathEnvironment, IFocus
		{
			// Token: 0x06002BB4 RID: 11188 RVA: 0x00151038 File Offset: 0x0014FC38
			public XPathPredicateEnvironment(IXPathEnvironment baseEnvironment)
			{
				this._baseEnvironment = baseEnvironment;
				this._f = baseEnvironment.Factory;
				this._fixupCurrent = this._f.Unknown(XmlQueryTypeFactory.NodeNotRtf);
				this._fixupPosition = this._f.Unknown(XmlQueryTypeFactory.DoubleX);
				this._fixupLast = this._f.Unknown(XmlQueryTypeFactory.DoubleX);
				this.fixupVisitor = new XPathBuilder.FixupVisitor(this._f, this._fixupCurrent, this._fixupPosition, this._fixupLast);
			}

			// Token: 0x17000C78 RID: 3192
			// (get) Token: 0x06002BB5 RID: 11189 RVA: 0x001510C3 File Offset: 0x0014FCC3
			public XPathQilFactory Factory
			{
				get
				{
					return this._f;
				}
			}

			// Token: 0x06002BB6 RID: 11190 RVA: 0x001510CB File Offset: 0x0014FCCB
			public QilNode ResolveVariable(string prefix, string name)
			{
				return this._baseEnvironment.ResolveVariable(prefix, name);
			}

			// Token: 0x06002BB7 RID: 11191 RVA: 0x001510DA File Offset: 0x0014FCDA
			public QilNode ResolveFunction(string prefix, string name, IList<QilNode> args, IFocus env)
			{
				return this._baseEnvironment.ResolveFunction(prefix, name, args, env);
			}

			// Token: 0x06002BB8 RID: 11192 RVA: 0x001510EC File Offset: 0x0014FCEC
			public string ResolvePrefix(string prefix)
			{
				return this._baseEnvironment.ResolvePrefix(prefix);
			}

			// Token: 0x06002BB9 RID: 11193 RVA: 0x001510FA File Offset: 0x0014FCFA
			public QilNode GetCurrent()
			{
				this.numFixupCurrent++;
				return this._fixupCurrent;
			}

			// Token: 0x06002BBA RID: 11194 RVA: 0x00151110 File Offset: 0x0014FD10
			public QilNode GetPosition()
			{
				this.numFixupPosition++;
				return this._fixupPosition;
			}

			// Token: 0x06002BBB RID: 11195 RVA: 0x00151126 File Offset: 0x0014FD26
			public QilNode GetLast()
			{
				this.numFixupLast++;
				return this._fixupLast;
			}

			// Token: 0x04001897 RID: 6295
			private readonly IXPathEnvironment _baseEnvironment;

			// Token: 0x04001898 RID: 6296
			private readonly XPathQilFactory _f;

			// Token: 0x04001899 RID: 6297
			public readonly XPathBuilder.FixupVisitor fixupVisitor;

			// Token: 0x0400189A RID: 6298
			private readonly QilNode _fixupCurrent;

			// Token: 0x0400189B RID: 6299
			private readonly QilNode _fixupPosition;

			// Token: 0x0400189C RID: 6300
			private readonly QilNode _fixupLast;

			// Token: 0x0400189D RID: 6301
			public int numFixupCurrent;

			// Token: 0x0400189E RID: 6302
			public int numFixupPosition;

			// Token: 0x0400189F RID: 6303
			public int numFixupLast;
		}

		// Token: 0x0200042C RID: 1068
		private class XsltFunctionFocus : IFocus
		{
			// Token: 0x06002BBC RID: 11196 RVA: 0x0015113C File Offset: 0x0014FD3C
			public XsltFunctionFocus(QilIterator current)
			{
				this._current = current;
			}

			// Token: 0x06002BBD RID: 11197 RVA: 0x0015114B File Offset: 0x0014FD4B
			public QilNode GetCurrent()
			{
				return this._current;
			}

			// Token: 0x06002BBE RID: 11198 RVA: 0x0007140A File Offset: 0x0007000A
			public QilNode GetPosition()
			{
				return null;
			}

			// Token: 0x06002BBF RID: 11199 RVA: 0x0007140A File Offset: 0x0007000A
			public QilNode GetLast()
			{
				return null;
			}

			// Token: 0x040018A0 RID: 6304
			private readonly QilIterator _current;
		}
	}
}
