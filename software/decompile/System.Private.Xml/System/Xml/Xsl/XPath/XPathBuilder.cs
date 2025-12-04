using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Xml.Schema;
using System.Xml.XPath;
using System.Xml.Xsl.Qil;

namespace System.Xml.Xsl.XPath
{
	// Token: 0x020004BC RID: 1212
	internal class XPathBuilder : IXPathBuilder<QilNode>, IXPathEnvironment, IFocus
	{
		// Token: 0x060030C7 RID: 12487 RVA: 0x0016965F File Offset: 0x0016825F
		QilNode IFocus.GetCurrent()
		{
			return this.GetCurrentNode();
		}

		// Token: 0x060030C8 RID: 12488 RVA: 0x00169667 File Offset: 0x00168267
		QilNode IFocus.GetPosition()
		{
			return this.GetCurrentPosition();
		}

		// Token: 0x060030C9 RID: 12489 RVA: 0x0016966F File Offset: 0x0016826F
		QilNode IFocus.GetLast()
		{
			return this.GetLastPosition();
		}

		// Token: 0x17000D44 RID: 3396
		// (get) Token: 0x060030CA RID: 12490 RVA: 0x00169677 File Offset: 0x00168277
		XPathQilFactory IXPathEnvironment.Factory
		{
			get
			{
				return this._f;
			}
		}

		// Token: 0x060030CB RID: 12491 RVA: 0x0016967F File Offset: 0x0016827F
		QilNode IXPathEnvironment.ResolveVariable(string prefix, string name)
		{
			return this.Variable(prefix, name);
		}

		// Token: 0x060030CC RID: 12492 RVA: 0x0007140A File Offset: 0x0007000A
		QilNode IXPathEnvironment.ResolveFunction(string prefix, string name, IList<QilNode> args, IFocus env)
		{
			return null;
		}

		// Token: 0x060030CD RID: 12493 RVA: 0x00169689 File Offset: 0x00168289
		string IXPathEnvironment.ResolvePrefix(string prefix)
		{
			return this._environment.ResolvePrefix(prefix);
		}

		// Token: 0x060030CE RID: 12494 RVA: 0x00169698 File Offset: 0x00168298
		public XPathBuilder(IXPathEnvironment environment)
		{
			this._environment = environment;
			this._f = this._environment.Factory;
			this.fixupCurrent = this._f.Unknown(XmlQueryTypeFactory.NodeNotRtf);
			this.fixupPosition = this._f.Unknown(XmlQueryTypeFactory.DoubleX);
			this.fixupLast = this._f.Unknown(XmlQueryTypeFactory.DoubleX);
			this._fixupVisitor = new XPathBuilder.FixupVisitor(this._f, this.fixupCurrent, this.fixupPosition, this.fixupLast);
		}

		// Token: 0x060030CF RID: 12495 RVA: 0x00169728 File Offset: 0x00168328
		public virtual void StartBuild()
		{
			this._inTheBuild = true;
			this.numFixupCurrent = (this.numFixupPosition = (this.numFixupLast = 0));
		}

		// Token: 0x060030D0 RID: 12496 RVA: 0x00169758 File Offset: 0x00168358
		[return: NotNullIfNotNull("result")]
		public virtual QilNode EndBuild(QilNode result)
		{
			if (result == null)
			{
				this._inTheBuild = false;
				return result;
			}
			if (result.XmlType.MaybeMany && result.XmlType.IsNode && result.XmlType.IsNotRtf)
			{
				result = this._f.DocOrderDistinct(result);
			}
			result = this._fixupVisitor.Fixup(result, this._environment);
			this.numFixupCurrent -= this._fixupVisitor.numCurrent;
			this.numFixupPosition -= this._fixupVisitor.numPosition;
			this.numFixupLast -= this._fixupVisitor.numLast;
			this._inTheBuild = false;
			return result;
		}

		// Token: 0x060030D1 RID: 12497 RVA: 0x0016980A File Offset: 0x0016840A
		private QilNode GetCurrentNode()
		{
			this.numFixupCurrent++;
			return this.fixupCurrent;
		}

		// Token: 0x060030D2 RID: 12498 RVA: 0x00169820 File Offset: 0x00168420
		private QilNode GetCurrentPosition()
		{
			this.numFixupPosition++;
			return this.fixupPosition;
		}

		// Token: 0x060030D3 RID: 12499 RVA: 0x00169836 File Offset: 0x00168436
		private QilNode GetLastPosition()
		{
			this.numFixupLast++;
			return this.fixupLast;
		}

		// Token: 0x060030D4 RID: 12500 RVA: 0x0016984C File Offset: 0x0016844C
		public virtual QilNode String(string value)
		{
			return this._f.String(value);
		}

		// Token: 0x060030D5 RID: 12501 RVA: 0x0016985A File Offset: 0x0016845A
		public virtual QilNode Number(double value)
		{
			return this._f.Double(value);
		}

		// Token: 0x060030D6 RID: 12502 RVA: 0x00169868 File Offset: 0x00168468
		public virtual QilNode Operator(XPathOperator op, QilNode left, QilNode right)
		{
			switch (XPathBuilder.s_operatorGroup[(int)op])
			{
			case XPathBuilder.XPathOperatorGroup.Logical:
				return this.LogicalOperator(op, left, right);
			case XPathBuilder.XPathOperatorGroup.Equality:
				return this.EqualityOperator(op, left, right);
			case XPathBuilder.XPathOperatorGroup.Relational:
				return this.RelationalOperator(op, left, right);
			case XPathBuilder.XPathOperatorGroup.Arithmetic:
				return this.ArithmeticOperator(op, left, right);
			case XPathBuilder.XPathOperatorGroup.Negate:
				return this.NegateOperator(op, left);
			case XPathBuilder.XPathOperatorGroup.Union:
				return this.UnionOperator(op, left, right);
			default:
				return null;
			}
		}

		// Token: 0x060030D7 RID: 12503 RVA: 0x001698DB File Offset: 0x001684DB
		private QilNode LogicalOperator(XPathOperator op, QilNode left, QilNode right)
		{
			left = this._f.ConvertToBoolean(left);
			right = this._f.ConvertToBoolean(right);
			if (op != XPathOperator.Or)
			{
				return this._f.And(left, right);
			}
			return this._f.Or(left, right);
		}

		// Token: 0x060030D8 RID: 12504 RVA: 0x00169918 File Offset: 0x00168518
		private QilNode CompareValues(XPathOperator op, QilNode left, QilNode right, XmlTypeCode compType)
		{
			left = this._f.ConvertToType(compType, left);
			right = this._f.ConvertToType(compType, right);
			switch (op)
			{
			case XPathOperator.Eq:
				return this._f.Eq(left, right);
			case XPathOperator.Ne:
				return this._f.Ne(left, right);
			case XPathOperator.Lt:
				return this._f.Lt(left, right);
			case XPathOperator.Le:
				return this._f.Le(left, right);
			case XPathOperator.Gt:
				return this._f.Gt(left, right);
			case XPathOperator.Ge:
				return this._f.Ge(left, right);
			default:
				return null;
			}
		}

		// Token: 0x060030D9 RID: 12505 RVA: 0x001699BC File Offset: 0x001685BC
		private QilNode CompareNodeSetAndValue(XPathOperator op, QilNode nodeset, QilNode val, XmlTypeCode compType)
		{
			if (compType == XmlTypeCode.Boolean || nodeset.XmlType.IsSingleton)
			{
				return this.CompareValues(op, nodeset, val, compType);
			}
			QilIterator qilIterator = this._f.For(nodeset);
			return this._f.Not(this._f.IsEmpty(this._f.Filter(qilIterator, this.CompareValues(op, this._f.XPathNodeValue(qilIterator), val, compType))));
		}

		// Token: 0x060030DA RID: 12506 RVA: 0x00169A2D File Offset: 0x0016862D
		private static XPathOperator InvertOp(XPathOperator op)
		{
			if (op == XPathOperator.Lt)
			{
				return XPathOperator.Gt;
			}
			if (op == XPathOperator.Le)
			{
				return XPathOperator.Ge;
			}
			if (op == XPathOperator.Gt)
			{
				return XPathOperator.Lt;
			}
			if (op != XPathOperator.Ge)
			{
				return op;
			}
			return XPathOperator.Le;
		}

		// Token: 0x060030DB RID: 12507 RVA: 0x00169A48 File Offset: 0x00168648
		private QilNode CompareNodeSetAndNodeSet(XPathOperator op, QilNode left, QilNode right, XmlTypeCode compType)
		{
			if (right.XmlType.IsSingleton)
			{
				return this.CompareNodeSetAndValue(op, left, right, compType);
			}
			if (left.XmlType.IsSingleton)
			{
				op = XPathBuilder.InvertOp(op);
				return this.CompareNodeSetAndValue(op, right, left, compType);
			}
			QilIterator qilIterator = this._f.For(left);
			QilIterator qilIterator2 = this._f.For(right);
			return this._f.Not(this._f.IsEmpty(this._f.Loop(qilIterator, this._f.Filter(qilIterator2, this.CompareValues(op, this._f.XPathNodeValue(qilIterator), this._f.XPathNodeValue(qilIterator2), compType)))));
		}

		// Token: 0x060030DC RID: 12508 RVA: 0x00169AF8 File Offset: 0x001686F8
		private QilNode EqualityOperator(XPathOperator op, QilNode left, QilNode right)
		{
			XmlQueryType xmlType = left.XmlType;
			XmlQueryType xmlType2 = right.XmlType;
			if (this._f.IsAnyType(left) || this._f.IsAnyType(right))
			{
				return this._f.InvokeEqualityOperator(XPathBuilder.s_qilOperator[(int)op], left, right);
			}
			if (xmlType.IsNode && xmlType2.IsNode)
			{
				return this.CompareNodeSetAndNodeSet(op, left, right, XmlTypeCode.String);
			}
			if (xmlType.IsNode)
			{
				return this.CompareNodeSetAndValue(op, left, right, xmlType2.TypeCode);
			}
			if (xmlType2.IsNode)
			{
				return this.CompareNodeSetAndValue(op, right, left, xmlType.TypeCode);
			}
			XmlTypeCode compType = (xmlType.TypeCode == XmlTypeCode.Boolean || xmlType2.TypeCode == XmlTypeCode.Boolean) ? XmlTypeCode.Boolean : ((xmlType.TypeCode == XmlTypeCode.Double || xmlType2.TypeCode == XmlTypeCode.Double) ? XmlTypeCode.Double : XmlTypeCode.String);
			return this.CompareValues(op, left, right, compType);
		}

		// Token: 0x060030DD RID: 12509 RVA: 0x00169BD0 File Offset: 0x001687D0
		private QilNode RelationalOperator(XPathOperator op, QilNode left, QilNode right)
		{
			XmlQueryType xmlType = left.XmlType;
			XmlQueryType xmlType2 = right.XmlType;
			if (this._f.IsAnyType(left) || this._f.IsAnyType(right))
			{
				return this._f.InvokeRelationalOperator(XPathBuilder.s_qilOperator[(int)op], left, right);
			}
			if (xmlType.IsNode && xmlType2.IsNode)
			{
				return this.CompareNodeSetAndNodeSet(op, left, right, XmlTypeCode.Double);
			}
			if (xmlType.IsNode)
			{
				XmlTypeCode compType = (xmlType2.TypeCode == XmlTypeCode.Boolean) ? XmlTypeCode.Boolean : XmlTypeCode.Double;
				return this.CompareNodeSetAndValue(op, left, right, compType);
			}
			if (xmlType2.IsNode)
			{
				XmlTypeCode compType2 = (xmlType.TypeCode == XmlTypeCode.Boolean) ? XmlTypeCode.Boolean : XmlTypeCode.Double;
				op = XPathBuilder.InvertOp(op);
				return this.CompareNodeSetAndValue(op, right, left, compType2);
			}
			return this.CompareValues(op, left, right, XmlTypeCode.Double);
		}

		// Token: 0x060030DE RID: 12510 RVA: 0x00169C93 File Offset: 0x00168893
		private QilNode NegateOperator(XPathOperator op, QilNode left)
		{
			return this._f.Negate(this._f.ConvertToNumber(left));
		}

		// Token: 0x060030DF RID: 12511 RVA: 0x00169CAC File Offset: 0x001688AC
		private QilNode ArithmeticOperator(XPathOperator op, QilNode left, QilNode right)
		{
			left = this._f.ConvertToNumber(left);
			right = this._f.ConvertToNumber(right);
			switch (op)
			{
			case XPathOperator.Plus:
				return this._f.Add(left, right);
			case XPathOperator.Minus:
				return this._f.Subtract(left, right);
			case XPathOperator.Multiply:
				return this._f.Multiply(left, right);
			case XPathOperator.Divide:
				return this._f.Divide(left, right);
			case XPathOperator.Modulo:
				return this._f.Modulo(left, right);
			default:
				return null;
			}
		}

		// Token: 0x060030E0 RID: 12512 RVA: 0x00169D3C File Offset: 0x0016893C
		private QilNode UnionOperator(XPathOperator op, QilNode left, QilNode right)
		{
			if (left == null)
			{
				return this._f.EnsureNodeSet(right);
			}
			left = this._f.EnsureNodeSet(left);
			right = this._f.EnsureNodeSet(right);
			if (left.NodeType == QilNodeType.Sequence)
			{
				((QilList)left).Add(right);
				return left;
			}
			return this._f.Union(left, right);
		}

		// Token: 0x060030E1 RID: 12513 RVA: 0x00169D9A File Offset: 0x0016899A
		public static XmlNodeKindFlags AxisTypeMask(XmlNodeKindFlags inputTypeMask, XPathNodeType nodeType, XPathAxis xpathAxis)
		{
			return inputTypeMask & XPathBuilder.s_XPathNodeType2QilXmlNodeKind[(int)nodeType] & XPathBuilder.s_XPathAxisMask[(int)xpathAxis];
		}

		// Token: 0x060030E2 RID: 12514 RVA: 0x00169DB0 File Offset: 0x001689B0
		private QilNode BuildAxisFilter(QilNode qilAxis, XPathAxis xpathAxis, XPathNodeType nodeType, string name, string nsUri)
		{
			XmlNodeKindFlags nodeKinds = qilAxis.XmlType.NodeKinds;
			XmlNodeKindFlags xmlNodeKindFlags = XPathBuilder.AxisTypeMask(nodeKinds, nodeType, xpathAxis);
			if (xmlNodeKindFlags == XmlNodeKindFlags.None)
			{
				return this._f.Sequence();
			}
			QilIterator expr;
			if (xmlNodeKindFlags != nodeKinds)
			{
				qilAxis = this._f.Filter(expr = this._f.For(qilAxis), this._f.IsType(expr, XmlQueryTypeFactory.NodeChoice(xmlNodeKindFlags)));
				qilAxis.XmlType = XmlQueryTypeFactory.PrimeProduct(XmlQueryTypeFactory.NodeChoice(xmlNodeKindFlags), qilAxis.XmlType.Cardinality);
				if (qilAxis.NodeType == QilNodeType.Filter)
				{
					QilLoop qilLoop = (QilLoop)qilAxis;
					qilLoop.Body = this._f.And(qilLoop.Body, (name != null && nsUri != null) ? this._f.Eq(this._f.NameOf(expr), this._f.QName(name, nsUri)) : ((nsUri != null) ? this._f.Eq(this._f.NamespaceUriOf(expr), this._f.String(nsUri)) : ((name != null) ? this._f.Eq(this._f.LocalNameOf(expr), this._f.String(name)) : this._f.True())));
					return qilLoop;
				}
			}
			return this._f.Filter(expr = this._f.For(qilAxis), (name != null && nsUri != null) ? this._f.Eq(this._f.NameOf(expr), this._f.QName(name, nsUri)) : ((nsUri != null) ? this._f.Eq(this._f.NamespaceUriOf(expr), this._f.String(nsUri)) : ((name != null) ? this._f.Eq(this._f.LocalNameOf(expr), this._f.String(name)) : this._f.True())));
		}

		// Token: 0x060030E3 RID: 12515 RVA: 0x00169F98 File Offset: 0x00168B98
		private QilNode BuildAxis(XPathAxis xpathAxis, XPathNodeType nodeType, string nsUri, string name)
		{
			QilNode currentNode = this.GetCurrentNode();
			QilNode qilAxis;
			switch (xpathAxis)
			{
			case XPathAxis.Ancestor:
				qilAxis = this._f.Ancestor(currentNode);
				break;
			case XPathAxis.AncestorOrSelf:
				qilAxis = this._f.AncestorOrSelf(currentNode);
				break;
			case XPathAxis.Attribute:
				qilAxis = this._f.Content(currentNode);
				break;
			case XPathAxis.Child:
				qilAxis = this._f.Content(currentNode);
				break;
			case XPathAxis.Descendant:
				qilAxis = this._f.Descendant(currentNode);
				break;
			case XPathAxis.DescendantOrSelf:
				qilAxis = this._f.DescendantOrSelf(currentNode);
				break;
			case XPathAxis.Following:
				qilAxis = this._f.XPathFollowing(currentNode);
				break;
			case XPathAxis.FollowingSibling:
				qilAxis = this._f.FollowingSibling(currentNode);
				break;
			case XPathAxis.Namespace:
				qilAxis = this._f.XPathNamespace(currentNode);
				break;
			case XPathAxis.Parent:
				qilAxis = this._f.Parent(currentNode);
				break;
			case XPathAxis.Preceding:
				qilAxis = this._f.XPathPreceding(currentNode);
				break;
			case XPathAxis.PrecedingSibling:
				qilAxis = this._f.PrecedingSibling(currentNode);
				break;
			case XPathAxis.Self:
				qilAxis = currentNode;
				break;
			case XPathAxis.Root:
				return this._f.Root(currentNode);
			default:
				qilAxis = null;
				break;
			}
			QilNode qilNode = this.BuildAxisFilter(qilAxis, xpathAxis, nodeType, name, nsUri);
			if (xpathAxis == XPathAxis.Ancestor || xpathAxis == XPathAxis.Preceding || xpathAxis == XPathAxis.AncestorOrSelf || xpathAxis == XPathAxis.PrecedingSibling)
			{
				qilNode = this._f.BaseFactory.DocOrderDistinct(qilNode);
			}
			return qilNode;
		}

		// Token: 0x060030E4 RID: 12516 RVA: 0x0016A0F8 File Offset: 0x00168CF8
		public virtual QilNode Axis(XPathAxis xpathAxis, XPathNodeType nodeType, string prefix, string name)
		{
			string nsUri = (prefix == null) ? null : this._environment.ResolvePrefix(prefix);
			return this.BuildAxis(xpathAxis, nodeType, nsUri, name);
		}

		// Token: 0x060030E5 RID: 12517 RVA: 0x0016A124 File Offset: 0x00168D24
		public virtual QilNode JoinStep(QilNode left, QilNode right)
		{
			QilIterator qilIterator = this._f.For(this._f.EnsureNodeSet(left));
			right = this._fixupVisitor.Fixup(right, qilIterator, null);
			this.numFixupCurrent -= this._fixupVisitor.numCurrent;
			this.numFixupPosition -= this._fixupVisitor.numPosition;
			this.numFixupLast -= this._fixupVisitor.numLast;
			return this._f.DocOrderDistinct(this._f.Loop(qilIterator, right));
		}

		// Token: 0x060030E6 RID: 12518 RVA: 0x0016A1BC File Offset: 0x00168DBC
		public virtual QilNode Predicate(QilNode nodeset, QilNode predicate, bool isReverseStep)
		{
			if (isReverseStep)
			{
				nodeset = ((QilUnary)nodeset).Child;
			}
			predicate = XPathBuilder.PredicateToBoolean(predicate, this._f, this);
			return XPathBuilder.BuildOnePredicate(nodeset, predicate, isReverseStep, this._f, this._fixupVisitor, ref this.numFixupCurrent, ref this.numFixupPosition, ref this.numFixupLast);
		}

		// Token: 0x060030E7 RID: 12519 RVA: 0x0016A210 File Offset: 0x00168E10
		public static QilNode PredicateToBoolean(QilNode predicate, XPathQilFactory f, IXPathEnvironment env)
		{
			if (!f.IsAnyType(predicate))
			{
				if (predicate.XmlType.TypeCode == XmlTypeCode.Double)
				{
					predicate = f.Eq(env.GetPosition(), predicate);
				}
				else
				{
					predicate = f.ConvertToBoolean(predicate);
				}
			}
			else
			{
				QilIterator qilIterator;
				predicate = f.Loop(qilIterator = f.Let(predicate), f.Conditional(f.IsType(qilIterator, XmlQueryTypeFactory.Double), f.Eq(env.GetPosition(), f.TypeAssert(qilIterator, XmlQueryTypeFactory.DoubleX)), f.ConvertToBoolean(qilIterator)));
			}
			return predicate;
		}

		// Token: 0x060030E8 RID: 12520 RVA: 0x0016A294 File Offset: 0x00168E94
		public static QilNode BuildOnePredicate(QilNode nodeset, QilNode predicate, bool isReverseStep, XPathQilFactory f, XPathBuilder.FixupVisitor fixupVisitor, ref int numFixupCurrent, ref int numFixupPosition, ref int numFixupLast)
		{
			nodeset = f.EnsureNodeSet(nodeset);
			QilNode qilNode;
			if (numFixupLast != 0 && fixupVisitor.CountUnfixedLast(predicate) != 0)
			{
				QilIterator qilIterator = f.Let(nodeset);
				QilIterator qilIterator2 = f.Let(f.XsltConvert(f.Length(qilIterator), XmlQueryTypeFactory.DoubleX));
				QilIterator qilIterator3 = f.For(qilIterator);
				predicate = fixupVisitor.Fixup(predicate, qilIterator3, qilIterator2);
				numFixupCurrent -= fixupVisitor.numCurrent;
				numFixupPosition -= fixupVisitor.numPosition;
				numFixupLast -= fixupVisitor.numLast;
				qilNode = f.Loop(qilIterator, f.Loop(qilIterator2, f.Filter(qilIterator3, predicate)));
			}
			else
			{
				QilIterator qilIterator4 = f.For(nodeset);
				predicate = fixupVisitor.Fixup(predicate, qilIterator4, null);
				numFixupCurrent -= fixupVisitor.numCurrent;
				numFixupPosition -= fixupVisitor.numPosition;
				numFixupLast -= fixupVisitor.numLast;
				qilNode = f.Filter(qilIterator4, predicate);
			}
			if (isReverseStep)
			{
				qilNode = f.DocOrderDistinct(qilNode);
			}
			return qilNode;
		}

		// Token: 0x060030E9 RID: 12521 RVA: 0x0016A38A File Offset: 0x00168F8A
		public virtual QilNode Variable(string prefix, string name)
		{
			return this._environment.ResolveVariable(prefix, name);
		}

		// Token: 0x060030EA RID: 12522 RVA: 0x0016A39C File Offset: 0x00168F9C
		public virtual QilNode Function(string prefix, string name, IList<QilNode> args)
		{
			XPathBuilder.FunctionInfo<XPathBuilder.FuncId> functionInfo;
			if (prefix.Length != 0 || !XPathBuilder.FunctionTable.TryGetValue(name, out functionInfo))
			{
				return this._environment.ResolveFunction(prefix, name, args, this);
			}
			functionInfo.CastArguments(args, name, this._f);
			switch (functionInfo.id)
			{
			case XPathBuilder.FuncId.Last:
				return this.GetLastPosition();
			case XPathBuilder.FuncId.Position:
				return this.GetCurrentPosition();
			case XPathBuilder.FuncId.Count:
				return this._f.XsltConvert(this._f.Length(this._f.DocOrderDistinct(args[0])), XmlQueryTypeFactory.DoubleX);
			case XPathBuilder.FuncId.LocalName:
				if (args.Count != 0)
				{
					return this.LocalNameOfFirstNode(args[0]);
				}
				return this._f.LocalNameOf(this.GetCurrentNode());
			case XPathBuilder.FuncId.NamespaceUri:
				if (args.Count != 0)
				{
					return this.NamespaceOfFirstNode(args[0]);
				}
				return this._f.NamespaceUriOf(this.GetCurrentNode());
			case XPathBuilder.FuncId.Name:
				if (args.Count != 0)
				{
					return this.NameOfFirstNode(args[0]);
				}
				return this.NameOf(this.GetCurrentNode());
			case XPathBuilder.FuncId.String:
				if (args.Count != 0)
				{
					return this._f.ConvertToString(args[0]);
				}
				return this._f.XPathNodeValue(this.GetCurrentNode());
			case XPathBuilder.FuncId.Number:
				if (args.Count != 0)
				{
					return this._f.ConvertToNumber(args[0]);
				}
				return this._f.XsltConvert(this._f.XPathNodeValue(this.GetCurrentNode()), XmlQueryTypeFactory.DoubleX);
			case XPathBuilder.FuncId.Boolean:
				return this._f.ConvertToBoolean(args[0]);
			case XPathBuilder.FuncId.True:
				return this._f.True();
			case XPathBuilder.FuncId.False:
				return this._f.False();
			case XPathBuilder.FuncId.Not:
				return this._f.Not(args[0]);
			case XPathBuilder.FuncId.Id:
				return this._f.DocOrderDistinct(this._f.Id(this.GetCurrentNode(), args[0]));
			case XPathBuilder.FuncId.Concat:
				return this._f.StrConcat(args);
			case XPathBuilder.FuncId.StartsWith:
				return this._f.InvokeStartsWith(args[0], args[1]);
			case XPathBuilder.FuncId.Contains:
				return this._f.InvokeContains(args[0], args[1]);
			case XPathBuilder.FuncId.SubstringBefore:
				return this._f.InvokeSubstringBefore(args[0], args[1]);
			case XPathBuilder.FuncId.SubstringAfter:
				return this._f.InvokeSubstringAfter(args[0], args[1]);
			case XPathBuilder.FuncId.Substring:
				if (args.Count != 2)
				{
					return this._f.InvokeSubstring(args[0], args[1], args[2]);
				}
				return this._f.InvokeSubstring(args[0], args[1]);
			case XPathBuilder.FuncId.StringLength:
				return this._f.XsltConvert(this._f.StrLength((args.Count == 0) ? this._f.XPathNodeValue(this.GetCurrentNode()) : args[0]), XmlQueryTypeFactory.DoubleX);
			case XPathBuilder.FuncId.Normalize:
				return this._f.InvokeNormalizeSpace((args.Count == 0) ? this._f.XPathNodeValue(this.GetCurrentNode()) : args[0]);
			case XPathBuilder.FuncId.Translate:
				return this._f.InvokeTranslate(args[0], args[1], args[2]);
			case XPathBuilder.FuncId.Lang:
				return this._f.InvokeLang(args[0], this.GetCurrentNode());
			case XPathBuilder.FuncId.Sum:
				return this.Sum(this._f.DocOrderDistinct(args[0]));
			case XPathBuilder.FuncId.Floor:
				return this._f.InvokeFloor(args[0]);
			case XPathBuilder.FuncId.Ceiling:
				return this._f.InvokeCeiling(args[0]);
			case XPathBuilder.FuncId.Round:
				return this._f.InvokeRound(args[0]);
			default:
				return null;
			}
		}

		// Token: 0x060030EB RID: 12523 RVA: 0x0016A790 File Offset: 0x00169390
		private QilNode LocalNameOfFirstNode(QilNode arg)
		{
			if (arg.XmlType.IsSingleton)
			{
				return this._f.LocalNameOf(arg);
			}
			QilIterator expr;
			return this._f.StrConcat(this._f.Loop(expr = this._f.FirstNode(arg), this._f.LocalNameOf(expr)));
		}

		// Token: 0x060030EC RID: 12524 RVA: 0x0016A7E8 File Offset: 0x001693E8
		private QilNode NamespaceOfFirstNode(QilNode arg)
		{
			if (arg.XmlType.IsSingleton)
			{
				return this._f.NamespaceUriOf(arg);
			}
			QilIterator expr;
			return this._f.StrConcat(this._f.Loop(expr = this._f.FirstNode(arg), this._f.NamespaceUriOf(expr)));
		}

		// Token: 0x060030ED RID: 12525 RVA: 0x0016A840 File Offset: 0x00169440
		private QilNode NameOf(QilNode arg)
		{
			if (arg is QilIterator)
			{
				QilIterator qilIterator;
				QilIterator qilIterator2;
				return this._f.Loop(qilIterator = this._f.Let(this._f.PrefixOf(arg)), this._f.Loop(qilIterator2 = this._f.Let(this._f.LocalNameOf(arg)), this._f.Conditional(this._f.Eq(this._f.StrLength(qilIterator), this._f.Int32(0)), qilIterator2, this._f.StrConcat(new QilNode[]
				{
					qilIterator,
					this._f.String(":"),
					qilIterator2
				}))));
			}
			QilIterator qilIterator3 = this._f.Let(arg);
			return this._f.Loop(qilIterator3, this.NameOf(qilIterator3));
		}

		// Token: 0x060030EE RID: 12526 RVA: 0x0016A91C File Offset: 0x0016951C
		private QilNode NameOfFirstNode(QilNode arg)
		{
			if (arg.XmlType.IsSingleton)
			{
				return this.NameOf(arg);
			}
			QilIterator arg2;
			return this._f.StrConcat(this._f.Loop(arg2 = this._f.FirstNode(arg), this.NameOf(arg2)));
		}

		// Token: 0x060030EF RID: 12527 RVA: 0x0016A96C File Offset: 0x0016956C
		private QilNode Sum(QilNode arg)
		{
			QilIterator n;
			return this._f.Sum(this._f.Sequence(this._f.Double(0.0), this._f.Loop(n = this._f.For(arg), this._f.ConvertToNumber(n))));
		}

		// Token: 0x060030F0 RID: 12528 RVA: 0x0016A9C8 File Offset: 0x001695C8
		private static Dictionary<string, XPathBuilder.FunctionInfo<XPathBuilder.FuncId>> CreateFunctionTable()
		{
			return new Dictionary<string, XPathBuilder.FunctionInfo<XPathBuilder.FuncId>>(36)
			{
				{
					"last",
					new XPathBuilder.FunctionInfo<XPathBuilder.FuncId>(XPathBuilder.FuncId.Last, 0, 0, null)
				},
				{
					"position",
					new XPathBuilder.FunctionInfo<XPathBuilder.FuncId>(XPathBuilder.FuncId.Position, 0, 0, null)
				},
				{
					"name",
					new XPathBuilder.FunctionInfo<XPathBuilder.FuncId>(XPathBuilder.FuncId.Name, 0, 1, XPathBuilder.argNodeSet)
				},
				{
					"namespace-uri",
					new XPathBuilder.FunctionInfo<XPathBuilder.FuncId>(XPathBuilder.FuncId.NamespaceUri, 0, 1, XPathBuilder.argNodeSet)
				},
				{
					"local-name",
					new XPathBuilder.FunctionInfo<XPathBuilder.FuncId>(XPathBuilder.FuncId.LocalName, 0, 1, XPathBuilder.argNodeSet)
				},
				{
					"count",
					new XPathBuilder.FunctionInfo<XPathBuilder.FuncId>(XPathBuilder.FuncId.Count, 1, 1, XPathBuilder.argNodeSet)
				},
				{
					"id",
					new XPathBuilder.FunctionInfo<XPathBuilder.FuncId>(XPathBuilder.FuncId.Id, 1, 1, XPathBuilder.argAny)
				},
				{
					"string",
					new XPathBuilder.FunctionInfo<XPathBuilder.FuncId>(XPathBuilder.FuncId.String, 0, 1, XPathBuilder.argAny)
				},
				{
					"concat",
					new XPathBuilder.FunctionInfo<XPathBuilder.FuncId>(XPathBuilder.FuncId.Concat, 2, int.MaxValue, null)
				},
				{
					"starts-with",
					new XPathBuilder.FunctionInfo<XPathBuilder.FuncId>(XPathBuilder.FuncId.StartsWith, 2, 2, XPathBuilder.argString2)
				},
				{
					"contains",
					new XPathBuilder.FunctionInfo<XPathBuilder.FuncId>(XPathBuilder.FuncId.Contains, 2, 2, XPathBuilder.argString2)
				},
				{
					"substring-before",
					new XPathBuilder.FunctionInfo<XPathBuilder.FuncId>(XPathBuilder.FuncId.SubstringBefore, 2, 2, XPathBuilder.argString2)
				},
				{
					"substring-after",
					new XPathBuilder.FunctionInfo<XPathBuilder.FuncId>(XPathBuilder.FuncId.SubstringAfter, 2, 2, XPathBuilder.argString2)
				},
				{
					"substring",
					new XPathBuilder.FunctionInfo<XPathBuilder.FuncId>(XPathBuilder.FuncId.Substring, 2, 3, XPathBuilder.argFnSubstr)
				},
				{
					"string-length",
					new XPathBuilder.FunctionInfo<XPathBuilder.FuncId>(XPathBuilder.FuncId.StringLength, 0, 1, XPathBuilder.argString)
				},
				{
					"normalize-space",
					new XPathBuilder.FunctionInfo<XPathBuilder.FuncId>(XPathBuilder.FuncId.Normalize, 0, 1, XPathBuilder.argString)
				},
				{
					"translate",
					new XPathBuilder.FunctionInfo<XPathBuilder.FuncId>(XPathBuilder.FuncId.Translate, 3, 3, XPathBuilder.argString3)
				},
				{
					"boolean",
					new XPathBuilder.FunctionInfo<XPathBuilder.FuncId>(XPathBuilder.FuncId.Boolean, 1, 1, XPathBuilder.argAny)
				},
				{
					"not",
					new XPathBuilder.FunctionInfo<XPathBuilder.FuncId>(XPathBuilder.FuncId.Not, 1, 1, XPathBuilder.argBoolean)
				},
				{
					"true",
					new XPathBuilder.FunctionInfo<XPathBuilder.FuncId>(XPathBuilder.FuncId.True, 0, 0, null)
				},
				{
					"false",
					new XPathBuilder.FunctionInfo<XPathBuilder.FuncId>(XPathBuilder.FuncId.False, 0, 0, null)
				},
				{
					"lang",
					new XPathBuilder.FunctionInfo<XPathBuilder.FuncId>(XPathBuilder.FuncId.Lang, 1, 1, XPathBuilder.argString)
				},
				{
					"number",
					new XPathBuilder.FunctionInfo<XPathBuilder.FuncId>(XPathBuilder.FuncId.Number, 0, 1, XPathBuilder.argAny)
				},
				{
					"sum",
					new XPathBuilder.FunctionInfo<XPathBuilder.FuncId>(XPathBuilder.FuncId.Sum, 1, 1, XPathBuilder.argNodeSet)
				},
				{
					"floor",
					new XPathBuilder.FunctionInfo<XPathBuilder.FuncId>(XPathBuilder.FuncId.Floor, 1, 1, XPathBuilder.argDouble)
				},
				{
					"ceiling",
					new XPathBuilder.FunctionInfo<XPathBuilder.FuncId>(XPathBuilder.FuncId.Ceiling, 1, 1, XPathBuilder.argDouble)
				},
				{
					"round",
					new XPathBuilder.FunctionInfo<XPathBuilder.FuncId>(XPathBuilder.FuncId.Round, 1, 1, XPathBuilder.argDouble)
				}
			};
		}

		// Token: 0x060030F1 RID: 12529 RVA: 0x0016AC68 File Offset: 0x00169868
		public static bool IsFunctionAvailable(string localName, string nsUri)
		{
			return nsUri.Length == 0 && XPathBuilder.FunctionTable.ContainsKey(localName);
		}

		// Token: 0x04001B11 RID: 6929
		private readonly XPathQilFactory _f;

		// Token: 0x04001B12 RID: 6930
		private readonly IXPathEnvironment _environment;

		// Token: 0x04001B13 RID: 6931
		private bool _inTheBuild;

		// Token: 0x04001B14 RID: 6932
		protected QilNode fixupCurrent;

		// Token: 0x04001B15 RID: 6933
		protected QilNode fixupPosition;

		// Token: 0x04001B16 RID: 6934
		protected QilNode fixupLast;

		// Token: 0x04001B17 RID: 6935
		protected int numFixupCurrent;

		// Token: 0x04001B18 RID: 6936
		protected int numFixupPosition;

		// Token: 0x04001B19 RID: 6937
		protected int numFixupLast;

		// Token: 0x04001B1A RID: 6938
		private readonly XPathBuilder.FixupVisitor _fixupVisitor;

		// Token: 0x04001B1B RID: 6939
		private static readonly XmlNodeKindFlags[] s_XPathNodeType2QilXmlNodeKind = new XmlNodeKindFlags[]
		{
			XmlNodeKindFlags.Document,
			XmlNodeKindFlags.Element,
			XmlNodeKindFlags.Attribute,
			XmlNodeKindFlags.Namespace,
			XmlNodeKindFlags.Text,
			XmlNodeKindFlags.Text,
			XmlNodeKindFlags.Text,
			XmlNodeKindFlags.PI,
			XmlNodeKindFlags.Comment,
			XmlNodeKindFlags.Any
		};

		// Token: 0x04001B1C RID: 6940
		private static readonly XPathBuilder.XPathOperatorGroup[] s_operatorGroup = new XPathBuilder.XPathOperatorGroup[]
		{
			XPathBuilder.XPathOperatorGroup.Unknown,
			XPathBuilder.XPathOperatorGroup.Logical,
			XPathBuilder.XPathOperatorGroup.Logical,
			XPathBuilder.XPathOperatorGroup.Equality,
			XPathBuilder.XPathOperatorGroup.Equality,
			XPathBuilder.XPathOperatorGroup.Relational,
			XPathBuilder.XPathOperatorGroup.Relational,
			XPathBuilder.XPathOperatorGroup.Relational,
			XPathBuilder.XPathOperatorGroup.Relational,
			XPathBuilder.XPathOperatorGroup.Arithmetic,
			XPathBuilder.XPathOperatorGroup.Arithmetic,
			XPathBuilder.XPathOperatorGroup.Arithmetic,
			XPathBuilder.XPathOperatorGroup.Arithmetic,
			XPathBuilder.XPathOperatorGroup.Arithmetic,
			XPathBuilder.XPathOperatorGroup.Negate,
			XPathBuilder.XPathOperatorGroup.Union
		};

		// Token: 0x04001B1D RID: 6941
		private static readonly QilNodeType[] s_qilOperator = new QilNodeType[]
		{
			QilNodeType.Unknown,
			QilNodeType.Or,
			QilNodeType.And,
			QilNodeType.Eq,
			QilNodeType.Ne,
			QilNodeType.Lt,
			QilNodeType.Le,
			QilNodeType.Gt,
			QilNodeType.Ge,
			QilNodeType.Add,
			QilNodeType.Subtract,
			QilNodeType.Multiply,
			QilNodeType.Divide,
			QilNodeType.Modulo,
			QilNodeType.Negate,
			QilNodeType.Sequence
		};

		// Token: 0x04001B1E RID: 6942
		private static readonly XmlNodeKindFlags[] s_XPathAxisMask = new XmlNodeKindFlags[]
		{
			XmlNodeKindFlags.None,
			XmlNodeKindFlags.Document | XmlNodeKindFlags.Element,
			XmlNodeKindFlags.Any,
			XmlNodeKindFlags.Attribute,
			XmlNodeKindFlags.Content,
			XmlNodeKindFlags.Content,
			XmlNodeKindFlags.Any,
			XmlNodeKindFlags.Content,
			XmlNodeKindFlags.Content,
			XmlNodeKindFlags.Namespace,
			XmlNodeKindFlags.Document | XmlNodeKindFlags.Element,
			XmlNodeKindFlags.Content,
			XmlNodeKindFlags.Content,
			XmlNodeKindFlags.Any,
			XmlNodeKindFlags.Document
		};

		// Token: 0x04001B1F RID: 6943
		public static readonly XmlTypeCode[] argAny = new XmlTypeCode[]
		{
			XmlTypeCode.Item
		};

		// Token: 0x04001B20 RID: 6944
		public static readonly XmlTypeCode[] argNodeSet = new XmlTypeCode[]
		{
			XmlTypeCode.Node
		};

		// Token: 0x04001B21 RID: 6945
		public static readonly XmlTypeCode[] argBoolean = new XmlTypeCode[]
		{
			XmlTypeCode.Boolean
		};

		// Token: 0x04001B22 RID: 6946
		public static readonly XmlTypeCode[] argDouble = new XmlTypeCode[]
		{
			XmlTypeCode.Double
		};

		// Token: 0x04001B23 RID: 6947
		public static readonly XmlTypeCode[] argString = new XmlTypeCode[]
		{
			XmlTypeCode.String
		};

		// Token: 0x04001B24 RID: 6948
		public static readonly XmlTypeCode[] argString2 = new XmlTypeCode[]
		{
			XmlTypeCode.String,
			XmlTypeCode.String
		};

		// Token: 0x04001B25 RID: 6949
		public static readonly XmlTypeCode[] argString3 = new XmlTypeCode[]
		{
			XmlTypeCode.String,
			XmlTypeCode.String,
			XmlTypeCode.String
		};

		// Token: 0x04001B26 RID: 6950
		public static readonly XmlTypeCode[] argFnSubstr = new XmlTypeCode[]
		{
			XmlTypeCode.String,
			XmlTypeCode.Double,
			XmlTypeCode.Double
		};

		// Token: 0x04001B27 RID: 6951
		public static Dictionary<string, XPathBuilder.FunctionInfo<XPathBuilder.FuncId>> FunctionTable = XPathBuilder.CreateFunctionTable();

		// Token: 0x020004BD RID: 1213
		private enum XPathOperatorGroup
		{
			// Token: 0x04001B29 RID: 6953
			Unknown,
			// Token: 0x04001B2A RID: 6954
			Logical,
			// Token: 0x04001B2B RID: 6955
			Equality,
			// Token: 0x04001B2C RID: 6956
			Relational,
			// Token: 0x04001B2D RID: 6957
			Arithmetic,
			// Token: 0x04001B2E RID: 6958
			Negate,
			// Token: 0x04001B2F RID: 6959
			Union
		}

		// Token: 0x020004BE RID: 1214
		internal enum FuncId
		{
			// Token: 0x04001B31 RID: 6961
			Last,
			// Token: 0x04001B32 RID: 6962
			Position,
			// Token: 0x04001B33 RID: 6963
			Count,
			// Token: 0x04001B34 RID: 6964
			LocalName,
			// Token: 0x04001B35 RID: 6965
			NamespaceUri,
			// Token: 0x04001B36 RID: 6966
			Name,
			// Token: 0x04001B37 RID: 6967
			String,
			// Token: 0x04001B38 RID: 6968
			Number,
			// Token: 0x04001B39 RID: 6969
			Boolean,
			// Token: 0x04001B3A RID: 6970
			True,
			// Token: 0x04001B3B RID: 6971
			False,
			// Token: 0x04001B3C RID: 6972
			Not,
			// Token: 0x04001B3D RID: 6973
			Id,
			// Token: 0x04001B3E RID: 6974
			Concat,
			// Token: 0x04001B3F RID: 6975
			StartsWith,
			// Token: 0x04001B40 RID: 6976
			Contains,
			// Token: 0x04001B41 RID: 6977
			SubstringBefore,
			// Token: 0x04001B42 RID: 6978
			SubstringAfter,
			// Token: 0x04001B43 RID: 6979
			Substring,
			// Token: 0x04001B44 RID: 6980
			StringLength,
			// Token: 0x04001B45 RID: 6981
			Normalize,
			// Token: 0x04001B46 RID: 6982
			Translate,
			// Token: 0x04001B47 RID: 6983
			Lang,
			// Token: 0x04001B48 RID: 6984
			Sum,
			// Token: 0x04001B49 RID: 6985
			Floor,
			// Token: 0x04001B4A RID: 6986
			Ceiling,
			// Token: 0x04001B4B RID: 6987
			Round
		}

		// Token: 0x020004BF RID: 1215
		internal class FixupVisitor : QilReplaceVisitor
		{
			// Token: 0x060030F3 RID: 12531 RVA: 0x0016AD82 File Offset: 0x00169982
			public FixupVisitor(QilPatternFactory f, QilNode fixupCurrent, QilNode fixupPosition, QilNode fixupLast) : base(f.BaseFactory)
			{
				this.f = f;
				this._fixupCurrent = fixupCurrent;
				this._fixupPosition = fixupPosition;
				this._fixupLast = fixupLast;
			}

			// Token: 0x060030F4 RID: 12532 RVA: 0x0016ADB0 File Offset: 0x001699B0
			public QilNode Fixup(QilNode inExpr, QilIterator current, QilNode last)
			{
				QilDepthChecker.Check(inExpr);
				this._current = current;
				this._last = last;
				this._justCount = false;
				this._environment = null;
				this.numCurrent = (this.numPosition = (this.numLast = 0));
				inExpr = this.VisitAssumeReference(inExpr);
				return inExpr;
			}

			// Token: 0x060030F5 RID: 12533 RVA: 0x0016AE04 File Offset: 0x00169A04
			public QilNode Fixup(QilNode inExpr, IXPathEnvironment environment)
			{
				QilDepthChecker.Check(inExpr);
				this._justCount = false;
				this._current = null;
				this._environment = environment;
				this.numCurrent = (this.numPosition = (this.numLast = 0));
				inExpr = this.VisitAssumeReference(inExpr);
				return inExpr;
			}

			// Token: 0x060030F6 RID: 12534 RVA: 0x0016AE50 File Offset: 0x00169A50
			public int CountUnfixedLast(QilNode inExpr)
			{
				this._justCount = true;
				this.numCurrent = (this.numPosition = (this.numLast = 0));
				this.VisitAssumeReference(inExpr);
				return this.numLast;
			}

			// Token: 0x060030F7 RID: 12535 RVA: 0x0016AE8C File Offset: 0x00169A8C
			protected override QilNode VisitUnknown(QilNode unknown)
			{
				if (unknown == this._fixupCurrent)
				{
					this.numCurrent++;
					if (!this._justCount)
					{
						if (this._environment != null)
						{
							unknown = this._environment.GetCurrent();
						}
						else if (this._current != null)
						{
							unknown = this._current;
						}
					}
				}
				else if (unknown == this._fixupPosition)
				{
					this.numPosition++;
					if (!this._justCount)
					{
						if (this._environment != null)
						{
							unknown = this._environment.GetPosition();
						}
						else if (this._current != null)
						{
							unknown = this.f.XsltConvert(this.f.PositionOf(this._current), XmlQueryTypeFactory.DoubleX);
						}
					}
				}
				else if (unknown == this._fixupLast)
				{
					this.numLast++;
					if (!this._justCount)
					{
						if (this._environment != null)
						{
							unknown = this._environment.GetLast();
						}
						else if (this._current != null)
						{
							unknown = this._last;
						}
					}
				}
				return unknown;
			}

			// Token: 0x04001B4C RID: 6988
			private new readonly QilPatternFactory f;

			// Token: 0x04001B4D RID: 6989
			private readonly QilNode _fixupCurrent;

			// Token: 0x04001B4E RID: 6990
			private readonly QilNode _fixupPosition;

			// Token: 0x04001B4F RID: 6991
			private readonly QilNode _fixupLast;

			// Token: 0x04001B50 RID: 6992
			private QilIterator _current;

			// Token: 0x04001B51 RID: 6993
			private QilNode _last;

			// Token: 0x04001B52 RID: 6994
			private bool _justCount;

			// Token: 0x04001B53 RID: 6995
			private IXPathEnvironment _environment;

			// Token: 0x04001B54 RID: 6996
			public int numCurrent;

			// Token: 0x04001B55 RID: 6997
			public int numPosition;

			// Token: 0x04001B56 RID: 6998
			public int numLast;
		}

		// Token: 0x020004C0 RID: 1216
		internal class FunctionInfo<T>
		{
			// Token: 0x060030F8 RID: 12536 RVA: 0x0016AF9A File Offset: 0x00169B9A
			public FunctionInfo(T id, int minArgs, int maxArgs, XmlTypeCode[] argTypes)
			{
				this.id = id;
				this.minArgs = minArgs;
				this.maxArgs = maxArgs;
				this.argTypes = argTypes;
			}

			// Token: 0x060030F9 RID: 12537 RVA: 0x0016AFC0 File Offset: 0x00169BC0
			public static void CheckArity(int minArgs, int maxArgs, string name, int numArgs)
			{
				if (minArgs <= numArgs && numArgs <= maxArgs)
				{
					return;
				}
				string resId;
				if (minArgs == maxArgs)
				{
					resId = SR.XPath_NArgsExpected;
				}
				else if (maxArgs == minArgs + 1)
				{
					resId = SR.XPath_NOrMArgsExpected;
				}
				else if (numArgs < minArgs)
				{
					resId = SR.XPath_AtLeastNArgsExpected;
				}
				else
				{
					resId = SR.XPath_AtMostMArgsExpected;
				}
				throw new XPathCompileException(resId, new string[]
				{
					name,
					minArgs.ToString(CultureInfo.InvariantCulture),
					maxArgs.ToString(CultureInfo.InvariantCulture)
				});
			}

			// Token: 0x060030FA RID: 12538 RVA: 0x0016B030 File Offset: 0x00169C30
			public void CastArguments(IList<QilNode> args, string name, XPathQilFactory f)
			{
				XPathBuilder.FunctionInfo<T>.CheckArity(this.minArgs, this.maxArgs, name, args.Count);
				if (this.maxArgs == 2147483647)
				{
					for (int i = 0; i < args.Count; i++)
					{
						args[i] = f.ConvertToType(XmlTypeCode.String, args[i]);
					}
					return;
				}
				for (int j = 0; j < args.Count; j++)
				{
					if (this.argTypes[j] == XmlTypeCode.Node && f.CannotBeNodeSet(args[j]))
					{
						throw new XPathCompileException(SR.XPath_NodeSetArgumentExpected, new string[]
						{
							name,
							(j + 1).ToString(CultureInfo.InvariantCulture)
						});
					}
					args[j] = f.ConvertToType(this.argTypes[j], args[j]);
				}
			}

			// Token: 0x04001B57 RID: 6999
			public T id;

			// Token: 0x04001B58 RID: 7000
			public int minArgs;

			// Token: 0x04001B59 RID: 7001
			public int maxArgs;

			// Token: 0x04001B5A RID: 7002
			public XmlTypeCode[] argTypes;
		}
	}
}
