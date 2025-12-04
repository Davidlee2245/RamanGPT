using System;
using System.Collections.Generic;
using System.Reflection;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x02000540 RID: 1344
	internal class QilPatternFactory
	{
		// Token: 0x0600355B RID: 13659 RVA: 0x00178FEA File Offset: 0x00177BEA
		public QilPatternFactory(QilFactory f, bool debug)
		{
			this._f = f;
			this._debug = debug;
		}

		// Token: 0x17000E05 RID: 3589
		// (get) Token: 0x0600355C RID: 13660 RVA: 0x00179000 File Offset: 0x00177C00
		public QilFactory BaseFactory
		{
			get
			{
				return this._f;
			}
		}

		// Token: 0x0600355D RID: 13661 RVA: 0x00179008 File Offset: 0x00177C08
		public QilLiteral String(string val)
		{
			return this._f.LiteralString(val);
		}

		// Token: 0x0600355E RID: 13662 RVA: 0x00179016 File Offset: 0x00177C16
		public QilLiteral Int32(int val)
		{
			return this._f.LiteralInt32(val);
		}

		// Token: 0x0600355F RID: 13663 RVA: 0x00179024 File Offset: 0x00177C24
		public QilLiteral Double(double val)
		{
			return this._f.LiteralDouble(val);
		}

		// Token: 0x06003560 RID: 13664 RVA: 0x00179032 File Offset: 0x00177C32
		public QilName QName(string local, string uri, string prefix)
		{
			return this._f.LiteralQName(local, uri, prefix);
		}

		// Token: 0x06003561 RID: 13665 RVA: 0x00179042 File Offset: 0x00177C42
		public QilName QName(string local, string uri)
		{
			return this._f.LiteralQName(local, uri, string.Empty);
		}

		// Token: 0x06003562 RID: 13666 RVA: 0x00179056 File Offset: 0x00177C56
		public QilName QName(string local)
		{
			return this._f.LiteralQName(local, string.Empty, string.Empty);
		}

		// Token: 0x06003563 RID: 13667 RVA: 0x0017906E File Offset: 0x00177C6E
		public QilNode Unknown(XmlQueryType t)
		{
			return this._f.Unknown(t);
		}

		// Token: 0x06003564 RID: 13668 RVA: 0x0017907C File Offset: 0x00177C7C
		public QilExpression QilExpression(QilNode root, QilFactory factory)
		{
			return this._f.QilExpression(root, factory);
		}

		// Token: 0x06003565 RID: 13669 RVA: 0x0017908B File Offset: 0x00177C8B
		public QilList FunctionList()
		{
			return this._f.FunctionList();
		}

		// Token: 0x06003566 RID: 13670 RVA: 0x00179098 File Offset: 0x00177C98
		public QilList GlobalVariableList()
		{
			return this._f.GlobalVariableList();
		}

		// Token: 0x06003567 RID: 13671 RVA: 0x001790A5 File Offset: 0x00177CA5
		public QilList GlobalParameterList()
		{
			return this._f.GlobalParameterList();
		}

		// Token: 0x06003568 RID: 13672 RVA: 0x001790B2 File Offset: 0x00177CB2
		public QilList ActualParameterList()
		{
			return this._f.ActualParameterList();
		}

		// Token: 0x06003569 RID: 13673 RVA: 0x001790C0 File Offset: 0x00177CC0
		public QilList ActualParameterList(QilNode arg1, QilNode arg2)
		{
			QilList qilList = this._f.ActualParameterList();
			qilList.Add(arg1);
			qilList.Add(arg2);
			return qilList;
		}

		// Token: 0x0600356A RID: 13674 RVA: 0x001790E8 File Offset: 0x00177CE8
		public QilList ActualParameterList(params QilNode[] args)
		{
			return this._f.ActualParameterList(args);
		}

		// Token: 0x0600356B RID: 13675 RVA: 0x001790F6 File Offset: 0x00177CF6
		public QilList FormalParameterList()
		{
			return this._f.FormalParameterList();
		}

		// Token: 0x0600356C RID: 13676 RVA: 0x00179104 File Offset: 0x00177D04
		public QilList FormalParameterList(QilNode arg1, QilNode arg2)
		{
			QilList qilList = this._f.FormalParameterList();
			qilList.Add(arg1);
			qilList.Add(arg2);
			return qilList;
		}

		// Token: 0x0600356D RID: 13677 RVA: 0x0017912C File Offset: 0x00177D2C
		public QilList FormalParameterList(params QilNode[] args)
		{
			return this._f.FormalParameterList(args);
		}

		// Token: 0x0600356E RID: 13678 RVA: 0x0017913A File Offset: 0x00177D3A
		public QilList BranchList(params QilNode[] args)
		{
			return this._f.BranchList(args);
		}

		// Token: 0x0600356F RID: 13679 RVA: 0x00179148 File Offset: 0x00177D48
		public QilNode OptimizeBarrier(QilNode child)
		{
			return this._f.OptimizeBarrier(child);
		}

		// Token: 0x06003570 RID: 13680 RVA: 0x00179156 File Offset: 0x00177D56
		public QilNode DataSource(QilNode name, QilNode baseUri)
		{
			return this._f.DataSource(name, baseUri);
		}

		// Token: 0x06003571 RID: 13681 RVA: 0x00179165 File Offset: 0x00177D65
		public QilNode Nop(QilNode child)
		{
			return this._f.Nop(child);
		}

		// Token: 0x06003572 RID: 13682 RVA: 0x00179173 File Offset: 0x00177D73
		public QilNode Error(QilNode text)
		{
			return this._f.Error(text);
		}

		// Token: 0x06003573 RID: 13683 RVA: 0x00179181 File Offset: 0x00177D81
		public QilNode Warning(QilNode text)
		{
			return this._f.Warning(text);
		}

		// Token: 0x06003574 RID: 13684 RVA: 0x0017918F File Offset: 0x00177D8F
		public QilIterator For(QilNode binding)
		{
			return this._f.For(binding);
		}

		// Token: 0x06003575 RID: 13685 RVA: 0x0017919D File Offset: 0x00177D9D
		public QilIterator Let(QilNode binding)
		{
			return this._f.Let(binding);
		}

		// Token: 0x06003576 RID: 13686 RVA: 0x001791AB File Offset: 0x00177DAB
		public QilParameter Parameter(XmlQueryType t)
		{
			return this._f.Parameter(t);
		}

		// Token: 0x06003577 RID: 13687 RVA: 0x001791B9 File Offset: 0x00177DB9
		public QilParameter Parameter(QilNode defaultValue, QilName name, XmlQueryType t)
		{
			return this._f.Parameter(defaultValue, name, t);
		}

		// Token: 0x06003578 RID: 13688 RVA: 0x001791C9 File Offset: 0x00177DC9
		public QilNode PositionOf(QilIterator expr)
		{
			return this._f.PositionOf(expr);
		}

		// Token: 0x06003579 RID: 13689 RVA: 0x001791D7 File Offset: 0x00177DD7
		public QilNode True()
		{
			return this._f.True();
		}

		// Token: 0x0600357A RID: 13690 RVA: 0x001791E4 File Offset: 0x00177DE4
		public QilNode False()
		{
			return this._f.False();
		}

		// Token: 0x0600357B RID: 13691 RVA: 0x001791F1 File Offset: 0x00177DF1
		public QilNode Boolean(bool b)
		{
			if (!b)
			{
				return this.False();
			}
			return this.True();
		}

		// Token: 0x0600357C RID: 13692 RVA: 0x00070D8A File Offset: 0x0006F98A
		private static void CheckLogicArg(QilNode arg)
		{
		}

		// Token: 0x0600357D RID: 13693 RVA: 0x00179204 File Offset: 0x00177E04
		public QilNode And(QilNode left, QilNode right)
		{
			QilPatternFactory.CheckLogicArg(left);
			QilPatternFactory.CheckLogicArg(right);
			if (!this._debug)
			{
				if (left.NodeType == QilNodeType.True || right.NodeType == QilNodeType.False)
				{
					return right;
				}
				if (left.NodeType == QilNodeType.False || right.NodeType == QilNodeType.True)
				{
					return left;
				}
			}
			return this._f.And(left, right);
		}

		// Token: 0x0600357E RID: 13694 RVA: 0x00179260 File Offset: 0x00177E60
		public QilNode Or(QilNode left, QilNode right)
		{
			QilPatternFactory.CheckLogicArg(left);
			QilPatternFactory.CheckLogicArg(right);
			if (!this._debug)
			{
				if (left.NodeType == QilNodeType.True || right.NodeType == QilNodeType.False)
				{
					return left;
				}
				if (left.NodeType == QilNodeType.False || right.NodeType == QilNodeType.True)
				{
					return right;
				}
			}
			return this._f.Or(left, right);
		}

		// Token: 0x0600357F RID: 13695 RVA: 0x001792BC File Offset: 0x00177EBC
		public QilNode Not(QilNode child)
		{
			if (!this._debug)
			{
				QilNodeType nodeType = child.NodeType;
				if (nodeType == QilNodeType.True)
				{
					return this._f.False();
				}
				if (nodeType == QilNodeType.False)
				{
					return this._f.True();
				}
				if (nodeType == QilNodeType.Not)
				{
					return ((QilUnary)child).Child;
				}
			}
			return this._f.Not(child);
		}

		// Token: 0x06003580 RID: 13696 RVA: 0x0017931C File Offset: 0x00177F1C
		public QilNode Conditional(QilNode condition, QilNode trueBranch, QilNode falseBranch)
		{
			if (!this._debug)
			{
				QilNodeType nodeType = condition.NodeType;
				if (nodeType == QilNodeType.True)
				{
					return trueBranch;
				}
				if (nodeType == QilNodeType.False)
				{
					return falseBranch;
				}
				if (nodeType == QilNodeType.Not)
				{
					return this.Conditional(((QilUnary)condition).Child, falseBranch, trueBranch);
				}
			}
			return this._f.Conditional(condition, trueBranch, falseBranch);
		}

		// Token: 0x06003581 RID: 13697 RVA: 0x00179370 File Offset: 0x00177F70
		public QilNode Choice(QilNode expr, QilList branches)
		{
			if (!this._debug)
			{
				int count = branches.Count;
				if (count == 1)
				{
					return this._f.Loop(this._f.Let(expr), branches[0]);
				}
				if (count == 2)
				{
					return this._f.Conditional(this._f.Eq(expr, this._f.LiteralInt32(0)), branches[0], branches[1]);
				}
			}
			return this._f.Choice(expr, branches);
		}

		// Token: 0x06003582 RID: 13698 RVA: 0x001793F4 File Offset: 0x00177FF4
		public QilNode Length(QilNode child)
		{
			return this._f.Length(child);
		}

		// Token: 0x06003583 RID: 13699 RVA: 0x00179402 File Offset: 0x00178002
		public QilNode Sequence()
		{
			return this._f.Sequence();
		}

		// Token: 0x06003584 RID: 13700 RVA: 0x00179410 File Offset: 0x00178010
		public QilNode Sequence(QilNode child)
		{
			if (!this._debug)
			{
				return child;
			}
			QilList qilList = this._f.Sequence();
			qilList.Add(child);
			return qilList;
		}

		// Token: 0x06003585 RID: 13701 RVA: 0x0017943C File Offset: 0x0017803C
		public QilNode Sequence(QilNode child1, QilNode child2)
		{
			QilList qilList = this._f.Sequence();
			qilList.Add(child1);
			qilList.Add(child2);
			return qilList;
		}

		// Token: 0x06003586 RID: 13702 RVA: 0x00179464 File Offset: 0x00178064
		public QilNode Sequence(params QilNode[] args)
		{
			if (!this._debug)
			{
				int num = args.Length;
				if (num == 0)
				{
					return this._f.Sequence();
				}
				if (num == 1)
				{
					return args[0];
				}
			}
			QilList qilList = this._f.Sequence();
			foreach (QilNode node in args)
			{
				qilList.Add(node);
			}
			return qilList;
		}

		// Token: 0x06003587 RID: 13703 RVA: 0x001794C0 File Offset: 0x001780C0
		public QilNode Union(QilNode left, QilNode right)
		{
			return this._f.Union(left, right);
		}

		// Token: 0x06003588 RID: 13704 RVA: 0x001794CF File Offset: 0x001780CF
		public QilNode Sum(QilNode collection)
		{
			return this._f.Sum(collection);
		}

		// Token: 0x06003589 RID: 13705 RVA: 0x001794DD File Offset: 0x001780DD
		public QilNode Negate(QilNode child)
		{
			return this._f.Negate(child);
		}

		// Token: 0x0600358A RID: 13706 RVA: 0x001794EB File Offset: 0x001780EB
		public QilNode Add(QilNode left, QilNode right)
		{
			return this._f.Add(left, right);
		}

		// Token: 0x0600358B RID: 13707 RVA: 0x001794FA File Offset: 0x001780FA
		public QilNode Subtract(QilNode left, QilNode right)
		{
			return this._f.Subtract(left, right);
		}

		// Token: 0x0600358C RID: 13708 RVA: 0x00179509 File Offset: 0x00178109
		public QilNode Multiply(QilNode left, QilNode right)
		{
			return this._f.Multiply(left, right);
		}

		// Token: 0x0600358D RID: 13709 RVA: 0x00179518 File Offset: 0x00178118
		public QilNode Divide(QilNode left, QilNode right)
		{
			return this._f.Divide(left, right);
		}

		// Token: 0x0600358E RID: 13710 RVA: 0x00179527 File Offset: 0x00178127
		public QilNode Modulo(QilNode left, QilNode right)
		{
			return this._f.Modulo(left, right);
		}

		// Token: 0x0600358F RID: 13711 RVA: 0x00179536 File Offset: 0x00178136
		public QilNode StrLength(QilNode str)
		{
			return this._f.StrLength(str);
		}

		// Token: 0x06003590 RID: 13712 RVA: 0x00179544 File Offset: 0x00178144
		public QilNode StrConcat(QilNode values)
		{
			if (!this._debug && values.XmlType.IsSingleton)
			{
				return values;
			}
			return this._f.StrConcat(values);
		}

		// Token: 0x06003591 RID: 13713 RVA: 0x00179569 File Offset: 0x00178169
		public QilNode StrConcat(params QilNode[] args)
		{
			return this.StrConcat(args);
		}

		// Token: 0x06003592 RID: 13714 RVA: 0x00179574 File Offset: 0x00178174
		public QilNode StrConcat(IList<QilNode> args)
		{
			if (!this._debug)
			{
				int count = args.Count;
				if (count == 0)
				{
					return this._f.LiteralString(string.Empty);
				}
				if (count == 1)
				{
					return this.StrConcat(args[0]);
				}
			}
			return this.StrConcat(this._f.Sequence(args));
		}

		// Token: 0x06003593 RID: 13715 RVA: 0x001795CA File Offset: 0x001781CA
		public QilNode StrParseQName(QilNode str, QilNode ns)
		{
			return this._f.StrParseQName(str, ns);
		}

		// Token: 0x06003594 RID: 13716 RVA: 0x001795D9 File Offset: 0x001781D9
		public QilNode Ne(QilNode left, QilNode right)
		{
			return this._f.Ne(left, right);
		}

		// Token: 0x06003595 RID: 13717 RVA: 0x001795E8 File Offset: 0x001781E8
		public QilNode Eq(QilNode left, QilNode right)
		{
			return this._f.Eq(left, right);
		}

		// Token: 0x06003596 RID: 13718 RVA: 0x001795F7 File Offset: 0x001781F7
		public QilNode Gt(QilNode left, QilNode right)
		{
			return this._f.Gt(left, right);
		}

		// Token: 0x06003597 RID: 13719 RVA: 0x00179606 File Offset: 0x00178206
		public QilNode Ge(QilNode left, QilNode right)
		{
			return this._f.Ge(left, right);
		}

		// Token: 0x06003598 RID: 13720 RVA: 0x00179615 File Offset: 0x00178215
		public QilNode Lt(QilNode left, QilNode right)
		{
			return this._f.Lt(left, right);
		}

		// Token: 0x06003599 RID: 13721 RVA: 0x00179624 File Offset: 0x00178224
		public QilNode Le(QilNode left, QilNode right)
		{
			return this._f.Le(left, right);
		}

		// Token: 0x0600359A RID: 13722 RVA: 0x00179633 File Offset: 0x00178233
		public QilNode Is(QilNode left, QilNode right)
		{
			return this._f.Is(left, right);
		}

		// Token: 0x0600359B RID: 13723 RVA: 0x00179642 File Offset: 0x00178242
		public QilNode Before(QilNode left, QilNode right)
		{
			return this._f.Before(left, right);
		}

		// Token: 0x0600359C RID: 13724 RVA: 0x00179651 File Offset: 0x00178251
		public QilNode Loop(QilIterator variable, QilNode body)
		{
			if (!this._debug && body == variable.Binding)
			{
				return body;
			}
			return this._f.Loop(variable, body);
		}

		// Token: 0x0600359D RID: 13725 RVA: 0x00179673 File Offset: 0x00178273
		public QilNode Filter(QilIterator variable, QilNode expr)
		{
			if (!this._debug && expr.NodeType == QilNodeType.True)
			{
				return variable.Binding;
			}
			return this._f.Filter(variable, expr);
		}

		// Token: 0x0600359E RID: 13726 RVA: 0x0017969B File Offset: 0x0017829B
		public QilNode Sort(QilIterator iter, QilNode keys)
		{
			return this._f.Sort(iter, keys);
		}

		// Token: 0x0600359F RID: 13727 RVA: 0x001796AA File Offset: 0x001782AA
		public QilSortKey SortKey(QilNode key, QilNode collation)
		{
			return this._f.SortKey(key, collation);
		}

		// Token: 0x060035A0 RID: 13728 RVA: 0x001796B9 File Offset: 0x001782B9
		public QilNode DocOrderDistinct(QilNode collection)
		{
			if (collection.NodeType == QilNodeType.DocOrderDistinct)
			{
				return collection;
			}
			return this._f.DocOrderDistinct(collection);
		}

		// Token: 0x060035A1 RID: 13729 RVA: 0x001796D3 File Offset: 0x001782D3
		public QilFunction Function(QilList args, QilNode sideEffects, XmlQueryType resultType)
		{
			return this._f.Function(args, sideEffects, resultType);
		}

		// Token: 0x060035A2 RID: 13730 RVA: 0x001796E3 File Offset: 0x001782E3
		public QilFunction Function(QilList args, QilNode defn, QilNode sideEffects)
		{
			return this._f.Function(args, defn, sideEffects, defn.XmlType);
		}

		// Token: 0x060035A3 RID: 13731 RVA: 0x001796F9 File Offset: 0x001782F9
		public QilNode Invoke(QilFunction func, QilList args)
		{
			return this._f.Invoke(func, args);
		}

		// Token: 0x060035A4 RID: 13732 RVA: 0x00179708 File Offset: 0x00178308
		public QilNode Content(QilNode context)
		{
			return this._f.Content(context);
		}

		// Token: 0x060035A5 RID: 13733 RVA: 0x00179716 File Offset: 0x00178316
		public QilNode Parent(QilNode context)
		{
			return this._f.Parent(context);
		}

		// Token: 0x060035A6 RID: 13734 RVA: 0x00179724 File Offset: 0x00178324
		public QilNode Root(QilNode context)
		{
			return this._f.Root(context);
		}

		// Token: 0x060035A7 RID: 13735 RVA: 0x00179732 File Offset: 0x00178332
		public QilNode XmlContext()
		{
			return this._f.XmlContext();
		}

		// Token: 0x060035A8 RID: 13736 RVA: 0x0017973F File Offset: 0x0017833F
		public QilNode Descendant(QilNode expr)
		{
			return this._f.Descendant(expr);
		}

		// Token: 0x060035A9 RID: 13737 RVA: 0x0017974D File Offset: 0x0017834D
		public QilNode DescendantOrSelf(QilNode context)
		{
			return this._f.DescendantOrSelf(context);
		}

		// Token: 0x060035AA RID: 13738 RVA: 0x0017975B File Offset: 0x0017835B
		public QilNode Ancestor(QilNode expr)
		{
			return this._f.Ancestor(expr);
		}

		// Token: 0x060035AB RID: 13739 RVA: 0x00179769 File Offset: 0x00178369
		public QilNode AncestorOrSelf(QilNode expr)
		{
			return this._f.AncestorOrSelf(expr);
		}

		// Token: 0x060035AC RID: 13740 RVA: 0x00179777 File Offset: 0x00178377
		public QilNode Preceding(QilNode expr)
		{
			return this._f.Preceding(expr);
		}

		// Token: 0x060035AD RID: 13741 RVA: 0x00179785 File Offset: 0x00178385
		public QilNode FollowingSibling(QilNode expr)
		{
			return this._f.FollowingSibling(expr);
		}

		// Token: 0x060035AE RID: 13742 RVA: 0x00179793 File Offset: 0x00178393
		public QilNode PrecedingSibling(QilNode expr)
		{
			return this._f.PrecedingSibling(expr);
		}

		// Token: 0x060035AF RID: 13743 RVA: 0x001797A1 File Offset: 0x001783A1
		public QilNode NodeRange(QilNode left, QilNode right)
		{
			return this._f.NodeRange(left, right);
		}

		// Token: 0x060035B0 RID: 13744 RVA: 0x001797B0 File Offset: 0x001783B0
		public QilBinary Deref(QilNode context, QilNode id)
		{
			return this._f.Deref(context, id);
		}

		// Token: 0x060035B1 RID: 13745 RVA: 0x001797BF File Offset: 0x001783BF
		public QilNode ElementCtor(QilNode name, QilNode content)
		{
			return this._f.ElementCtor(name, content);
		}

		// Token: 0x060035B2 RID: 13746 RVA: 0x001797CE File Offset: 0x001783CE
		public QilNode AttributeCtor(QilNode name, QilNode val)
		{
			return this._f.AttributeCtor(name, val);
		}

		// Token: 0x060035B3 RID: 13747 RVA: 0x001797DD File Offset: 0x001783DD
		public QilNode CommentCtor(QilNode content)
		{
			return this._f.CommentCtor(content);
		}

		// Token: 0x060035B4 RID: 13748 RVA: 0x001797EB File Offset: 0x001783EB
		public QilNode PICtor(QilNode name, QilNode content)
		{
			return this._f.PICtor(name, content);
		}

		// Token: 0x060035B5 RID: 13749 RVA: 0x001797FA File Offset: 0x001783FA
		public QilNode TextCtor(QilNode content)
		{
			return this._f.TextCtor(content);
		}

		// Token: 0x060035B6 RID: 13750 RVA: 0x00179808 File Offset: 0x00178408
		public QilNode RawTextCtor(QilNode content)
		{
			return this._f.RawTextCtor(content);
		}

		// Token: 0x060035B7 RID: 13751 RVA: 0x00179816 File Offset: 0x00178416
		public QilNode DocumentCtor(QilNode child)
		{
			return this._f.DocumentCtor(child);
		}

		// Token: 0x060035B8 RID: 13752 RVA: 0x00179824 File Offset: 0x00178424
		public QilNode NamespaceDecl(QilNode prefix, QilNode uri)
		{
			return this._f.NamespaceDecl(prefix, uri);
		}

		// Token: 0x060035B9 RID: 13753 RVA: 0x00179833 File Offset: 0x00178433
		public QilNode RtfCtor(QilNode content, QilNode baseUri)
		{
			return this._f.RtfCtor(content, baseUri);
		}

		// Token: 0x060035BA RID: 13754 RVA: 0x00179842 File Offset: 0x00178442
		public QilNode NameOf(QilNode expr)
		{
			return this._f.NameOf(expr);
		}

		// Token: 0x060035BB RID: 13755 RVA: 0x00179850 File Offset: 0x00178450
		public QilNode LocalNameOf(QilNode expr)
		{
			return this._f.LocalNameOf(expr);
		}

		// Token: 0x060035BC RID: 13756 RVA: 0x0017985E File Offset: 0x0017845E
		public QilNode NamespaceUriOf(QilNode expr)
		{
			return this._f.NamespaceUriOf(expr);
		}

		// Token: 0x060035BD RID: 13757 RVA: 0x0017986C File Offset: 0x0017846C
		public QilNode PrefixOf(QilNode expr)
		{
			return this._f.PrefixOf(expr);
		}

		// Token: 0x060035BE RID: 13758 RVA: 0x0017987A File Offset: 0x0017847A
		public QilNode TypeAssert(QilNode expr, XmlQueryType t)
		{
			return this._f.TypeAssert(expr, t);
		}

		// Token: 0x060035BF RID: 13759 RVA: 0x00179889 File Offset: 0x00178489
		public QilNode IsType(QilNode expr, XmlQueryType t)
		{
			return this._f.IsType(expr, t);
		}

		// Token: 0x060035C0 RID: 13760 RVA: 0x00179898 File Offset: 0x00178498
		public QilNode IsEmpty(QilNode set)
		{
			return this._f.IsEmpty(set);
		}

		// Token: 0x060035C1 RID: 13761 RVA: 0x001798A6 File Offset: 0x001784A6
		public QilNode XPathNodeValue(QilNode expr)
		{
			return this._f.XPathNodeValue(expr);
		}

		// Token: 0x060035C2 RID: 13762 RVA: 0x001798B4 File Offset: 0x001784B4
		public QilNode XPathFollowing(QilNode expr)
		{
			return this._f.XPathFollowing(expr);
		}

		// Token: 0x060035C3 RID: 13763 RVA: 0x001798C2 File Offset: 0x001784C2
		public QilNode XPathNamespace(QilNode expr)
		{
			return this._f.XPathNamespace(expr);
		}

		// Token: 0x060035C4 RID: 13764 RVA: 0x001798D0 File Offset: 0x001784D0
		public QilNode XPathPreceding(QilNode expr)
		{
			return this._f.XPathPreceding(expr);
		}

		// Token: 0x060035C5 RID: 13765 RVA: 0x001798DE File Offset: 0x001784DE
		public QilNode XsltGenerateId(QilNode expr)
		{
			return this._f.XsltGenerateId(expr);
		}

		// Token: 0x060035C6 RID: 13766 RVA: 0x001798EC File Offset: 0x001784EC
		public QilNode XsltInvokeEarlyBound(QilNode name, MethodInfo d, XmlQueryType t, IList<QilNode> args)
		{
			QilList qilList = this._f.ActualParameterList();
			qilList.Add(args);
			return this._f.XsltInvokeEarlyBound(name, this._f.LiteralObject(d), qilList, t);
		}

		// Token: 0x060035C7 RID: 13767 RVA: 0x00179928 File Offset: 0x00178528
		public QilNode XsltInvokeLateBound(QilNode name, IList<QilNode> args)
		{
			QilList qilList = this._f.ActualParameterList();
			qilList.Add(args);
			return this._f.XsltInvokeLateBound(name, qilList);
		}

		// Token: 0x060035C8 RID: 13768 RVA: 0x00179955 File Offset: 0x00178555
		public QilNode XsltCopy(QilNode expr, QilNode content)
		{
			return this._f.XsltCopy(expr, content);
		}

		// Token: 0x060035C9 RID: 13769 RVA: 0x00179964 File Offset: 0x00178564
		public QilNode XsltCopyOf(QilNode expr)
		{
			return this._f.XsltCopyOf(expr);
		}

		// Token: 0x060035CA RID: 13770 RVA: 0x00179972 File Offset: 0x00178572
		public QilNode XsltConvert(QilNode expr, XmlQueryType t)
		{
			return this._f.XsltConvert(expr, t);
		}

		// Token: 0x04001DFB RID: 7675
		private readonly bool _debug;

		// Token: 0x04001DFC RID: 7676
		private readonly QilFactory _f;
	}
}
