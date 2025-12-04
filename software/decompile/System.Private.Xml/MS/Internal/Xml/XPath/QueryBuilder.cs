using System;
using System.Collections.Generic;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x0200003C RID: 60
	internal sealed class QueryBuilder
	{
		// Token: 0x0600017D RID: 381 RVA: 0x000739B8 File Offset: 0x000725B8
		private void Reset()
		{
			this._parseDepth = 0;
			this._needContext = false;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x000739C8 File Offset: 0x000725C8
		private Query ProcessAxis(Axis root, QueryBuilder.Flags flags, out QueryBuilder.Props props)
		{
			if (root.Prefix.Length > 0)
			{
				this._needContext = true;
			}
			this._firstInput = null;
			Query query;
			Query query2;
			if (root.Input != null)
			{
				QueryBuilder.Flags flags2 = QueryBuilder.Flags.None;
				if ((flags & QueryBuilder.Flags.PosFilter) == QueryBuilder.Flags.None)
				{
					Axis axis = root.Input as Axis;
					if (axis != null && root.TypeOfAxis == Axis.AxisType.Child && axis.TypeOfAxis == Axis.AxisType.DescendantOrSelf && axis.NodeType == XPathNodeType.All)
					{
						Query qyParent;
						if (axis.Input != null)
						{
							qyParent = this.ProcessNode(axis.Input, QueryBuilder.Flags.SmartDesc, out props);
						}
						else
						{
							qyParent = new ContextQuery();
							props = QueryBuilder.Props.None;
						}
						query = new DescendantQuery(qyParent, root.Name, root.Prefix, root.NodeType, false, axis.AbbrAxis);
						if ((props & QueryBuilder.Props.NonFlat) != QueryBuilder.Props.None)
						{
							query = new DocumentOrderQuery(query);
						}
						props |= QueryBuilder.Props.NonFlat;
						return query;
					}
					if (root.TypeOfAxis == Axis.AxisType.Descendant || root.TypeOfAxis == Axis.AxisType.DescendantOrSelf)
					{
						flags2 |= QueryBuilder.Flags.SmartDesc;
					}
				}
				query2 = this.ProcessNode(root.Input, flags2, out props);
			}
			else
			{
				query2 = new ContextQuery();
				props = QueryBuilder.Props.None;
			}
			switch (root.TypeOfAxis)
			{
			case Axis.AxisType.Ancestor:
				query = new XPathAncestorQuery(query2, root.Name, root.Prefix, root.NodeType, false);
				props |= QueryBuilder.Props.NonFlat;
				break;
			case Axis.AxisType.AncestorOrSelf:
				query = new XPathAncestorQuery(query2, root.Name, root.Prefix, root.NodeType, true);
				props |= QueryBuilder.Props.NonFlat;
				break;
			case Axis.AxisType.Attribute:
				query = new AttributeQuery(query2, root.Name, root.Prefix, root.NodeType);
				break;
			case Axis.AxisType.Child:
				if ((props & QueryBuilder.Props.NonFlat) != QueryBuilder.Props.None)
				{
					query = new CacheChildrenQuery(query2, root.Name, root.Prefix, root.NodeType);
				}
				else
				{
					query = new ChildrenQuery(query2, root.Name, root.Prefix, root.NodeType);
				}
				break;
			case Axis.AxisType.Descendant:
				if ((flags & QueryBuilder.Flags.SmartDesc) != QueryBuilder.Flags.None)
				{
					query = new DescendantOverDescendantQuery(query2, false, root.Name, root.Prefix, root.NodeType, false);
				}
				else
				{
					query = new DescendantQuery(query2, root.Name, root.Prefix, root.NodeType, false, false);
					if ((props & QueryBuilder.Props.NonFlat) != QueryBuilder.Props.None)
					{
						query = new DocumentOrderQuery(query);
					}
				}
				props |= QueryBuilder.Props.NonFlat;
				break;
			case Axis.AxisType.DescendantOrSelf:
				if ((flags & QueryBuilder.Flags.SmartDesc) != QueryBuilder.Flags.None)
				{
					query = new DescendantOverDescendantQuery(query2, true, root.Name, root.Prefix, root.NodeType, root.AbbrAxis);
				}
				else
				{
					query = new DescendantQuery(query2, root.Name, root.Prefix, root.NodeType, true, root.AbbrAxis);
					if ((props & QueryBuilder.Props.NonFlat) != QueryBuilder.Props.None)
					{
						query = new DocumentOrderQuery(query);
					}
				}
				props |= QueryBuilder.Props.NonFlat;
				break;
			case Axis.AxisType.Following:
				query = new FollowingQuery(query2, root.Name, root.Prefix, root.NodeType);
				props |= QueryBuilder.Props.NonFlat;
				break;
			case Axis.AxisType.FollowingSibling:
				query = new FollSiblingQuery(query2, root.Name, root.Prefix, root.NodeType);
				if ((props & QueryBuilder.Props.NonFlat) != QueryBuilder.Props.None)
				{
					query = new DocumentOrderQuery(query);
				}
				break;
			case Axis.AxisType.Namespace:
				if ((root.NodeType == XPathNodeType.All || root.NodeType == XPathNodeType.Element || root.NodeType == XPathNodeType.Attribute) && root.Prefix.Length == 0)
				{
					query = new NamespaceQuery(query2, root.Name, root.Prefix, root.NodeType);
				}
				else
				{
					query = new EmptyQuery();
				}
				break;
			case Axis.AxisType.Parent:
				query = new ParentQuery(query2, root.Name, root.Prefix, root.NodeType);
				break;
			case Axis.AxisType.Preceding:
				query = new PrecedingQuery(query2, root.Name, root.Prefix, root.NodeType);
				props |= QueryBuilder.Props.NonFlat;
				break;
			case Axis.AxisType.PrecedingSibling:
				query = new PreSiblingQuery(query2, root.Name, root.Prefix, root.NodeType);
				break;
			case Axis.AxisType.Self:
				query = new XPathSelfQuery(query2, root.Name, root.Prefix, root.NodeType);
				break;
			default:
				throw XPathException.Create(SR.Xp_NotSupported, this._query);
			}
			return query;
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00073D8B File Offset: 0x0007298B
		private static bool CanBeNumber(Query q)
		{
			return q.StaticType == XPathResultType.Any || q.StaticType == XPathResultType.Number;
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00073DA4 File Offset: 0x000729A4
		private Query ProcessFilter(Filter root, QueryBuilder.Flags flags, out QueryBuilder.Props props)
		{
			bool flag = (flags & QueryBuilder.Flags.Filter) == QueryBuilder.Flags.None;
			QueryBuilder.Props props2;
			Query query = this.ProcessNode(root.Condition, QueryBuilder.Flags.None, out props2);
			if (QueryBuilder.CanBeNumber(query) || (props2 & (QueryBuilder.Props)6) != QueryBuilder.Props.None)
			{
				props2 |= QueryBuilder.Props.HasPosition;
				flags |= QueryBuilder.Flags.PosFilter;
			}
			flags &= (QueryBuilder.Flags)(-2);
			Query query2 = this.ProcessNode(root.Input, flags | QueryBuilder.Flags.Filter, out props);
			if (root.Input.Type != AstNode.AstType.Filter)
			{
				props &= (QueryBuilder.Props)(-2);
			}
			if ((props2 & QueryBuilder.Props.HasPosition) != QueryBuilder.Props.None)
			{
				props |= QueryBuilder.Props.PosFilter;
			}
			FilterQuery filterQuery = query2 as FilterQuery;
			if (filterQuery != null && (props2 & QueryBuilder.Props.HasPosition) == QueryBuilder.Props.None && filterQuery.Condition.StaticType != XPathResultType.Any)
			{
				Query query3 = filterQuery.Condition;
				if (query3.StaticType == XPathResultType.Number)
				{
					query3 = new LogicalExpr(Operator.Op.EQ, new NodeFunctions(Function.FunctionType.FuncPosition, null), query3);
				}
				query = new BooleanExpr(Operator.Op.AND, query3, query);
				query2 = filterQuery.qyInput;
			}
			if ((props & QueryBuilder.Props.PosFilter) != QueryBuilder.Props.None && query2 is DocumentOrderQuery)
			{
				query2 = ((DocumentOrderQuery)query2).input;
			}
			if (this._firstInput == null)
			{
				this._firstInput = (query2 as BaseAxisQuery);
			}
			bool flag2 = (query2.Properties & QueryProps.Merge) > QueryProps.None;
			bool flag3 = (query2.Properties & QueryProps.Reverse) > QueryProps.None;
			if ((props2 & QueryBuilder.Props.HasPosition) != QueryBuilder.Props.None)
			{
				if (flag3)
				{
					query2 = new ReversePositionQuery(query2);
				}
				else if ((props2 & QueryBuilder.Props.HasLast) != QueryBuilder.Props.None)
				{
					query2 = new ForwardPositionQuery(query2);
				}
			}
			if (flag && this._firstInput != null)
			{
				if (flag2 && (props & QueryBuilder.Props.PosFilter) != QueryBuilder.Props.None)
				{
					query2 = new FilterQuery(query2, query, false);
					Query qyInput = this._firstInput.qyInput;
					if (!(qyInput is ContextQuery))
					{
						this._firstInput.qyInput = new ContextQuery();
						this._firstInput = null;
						return new MergeFilterQuery(qyInput, query2);
					}
					this._firstInput = null;
					return query2;
				}
				else
				{
					this._firstInput = null;
				}
			}
			return new FilterQuery(query2, query, (props2 & QueryBuilder.Props.HasPosition) == QueryBuilder.Props.None);
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00073F44 File Offset: 0x00072B44
		private Query ProcessOperator(Operator root, out QueryBuilder.Props props)
		{
			QueryBuilder.Props props2;
			Query query = this.ProcessNode(root.Operand1, QueryBuilder.Flags.None, out props2);
			QueryBuilder.Props props3;
			Query query2 = this.ProcessNode(root.Operand2, QueryBuilder.Flags.None, out props3);
			props = (props2 | props3);
			switch (root.OperatorType)
			{
			case Operator.Op.OR:
			case Operator.Op.AND:
				return new BooleanExpr(root.OperatorType, query, query2);
			case Operator.Op.EQ:
			case Operator.Op.NE:
			case Operator.Op.LT:
			case Operator.Op.LE:
			case Operator.Op.GT:
			case Operator.Op.GE:
				return new LogicalExpr(root.OperatorType, query, query2);
			case Operator.Op.PLUS:
			case Operator.Op.MINUS:
			case Operator.Op.MUL:
			case Operator.Op.DIV:
			case Operator.Op.MOD:
				return new NumericExpr(root.OperatorType, query, query2);
			case Operator.Op.UNION:
				props |= QueryBuilder.Props.NonFlat;
				return new UnionExpr(query, query2);
			default:
				return null;
			}
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00073FFA File Offset: 0x00072BFA
		private Query ProcessVariable(Variable root)
		{
			this._needContext = true;
			if (!this._allowVar)
			{
				throw XPathException.Create(SR.Xp_InvalidKeyPattern, this._query);
			}
			return new VariableQuery(root.Localname, root.Prefix);
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00074030 File Offset: 0x00072C30
		private Query ProcessFunction(Function root, out QueryBuilder.Props props)
		{
			props = QueryBuilder.Props.None;
			switch (root.TypeOfFunction)
			{
			case Function.FunctionType.FuncLast:
			{
				Query result = new NodeFunctions(root.TypeOfFunction, null);
				props |= QueryBuilder.Props.HasLast;
				return result;
			}
			case Function.FunctionType.FuncPosition:
			{
				Query result = new NodeFunctions(root.TypeOfFunction, null);
				props |= QueryBuilder.Props.HasPosition;
				return result;
			}
			case Function.FunctionType.FuncCount:
				return new NodeFunctions(Function.FunctionType.FuncCount, this.ProcessNode(root.ArgumentList[0], QueryBuilder.Flags.None, out props));
			case Function.FunctionType.FuncID:
			{
				Query result = new IDQuery(this.ProcessNode(root.ArgumentList[0], QueryBuilder.Flags.None, out props));
				props |= QueryBuilder.Props.NonFlat;
				return result;
			}
			case Function.FunctionType.FuncLocalName:
			case Function.FunctionType.FuncNameSpaceUri:
			case Function.FunctionType.FuncName:
				if (root.ArgumentList != null && root.ArgumentList.Count > 0)
				{
					return new NodeFunctions(root.TypeOfFunction, this.ProcessNode(root.ArgumentList[0], QueryBuilder.Flags.None, out props));
				}
				return new NodeFunctions(root.TypeOfFunction, null);
			case Function.FunctionType.FuncString:
			case Function.FunctionType.FuncConcat:
			case Function.FunctionType.FuncStartsWith:
			case Function.FunctionType.FuncContains:
			case Function.FunctionType.FuncSubstringBefore:
			case Function.FunctionType.FuncSubstringAfter:
			case Function.FunctionType.FuncSubstring:
			case Function.FunctionType.FuncStringLength:
			case Function.FunctionType.FuncNormalize:
			case Function.FunctionType.FuncTranslate:
				return new StringFunctions(root.TypeOfFunction, this.ProcessArguments(root.ArgumentList, out props));
			case Function.FunctionType.FuncBoolean:
			case Function.FunctionType.FuncNot:
			case Function.FunctionType.FuncLang:
				return new BooleanFunctions(root.TypeOfFunction, this.ProcessNode(root.ArgumentList[0], QueryBuilder.Flags.None, out props));
			case Function.FunctionType.FuncNumber:
			case Function.FunctionType.FuncSum:
			case Function.FunctionType.FuncFloor:
			case Function.FunctionType.FuncCeiling:
			case Function.FunctionType.FuncRound:
				if (root.ArgumentList != null && root.ArgumentList.Count > 0)
				{
					return new NumberFunctions(root.TypeOfFunction, this.ProcessNode(root.ArgumentList[0], QueryBuilder.Flags.None, out props));
				}
				return new NumberFunctions(Function.FunctionType.FuncNumber, null);
			case Function.FunctionType.FuncTrue:
			case Function.FunctionType.FuncFalse:
				return new BooleanFunctions(root.TypeOfFunction, null);
			case Function.FunctionType.FuncUserDefined:
			{
				this._needContext = true;
				if (!this._allowCurrent && root.Name == "current" && root.Prefix.Length == 0)
				{
					throw XPathException.Create(SR.Xp_CurrentNotAllowed);
				}
				if (!this._allowKey && root.Name == "key" && root.Prefix.Length == 0)
				{
					throw XPathException.Create(SR.Xp_InvalidKeyPattern, this._query);
				}
				Query result = new FunctionQuery(root.Prefix, root.Name, this.ProcessArguments(root.ArgumentList, out props));
				props |= QueryBuilder.Props.NonFlat;
				return result;
			}
			default:
				throw XPathException.Create(SR.Xp_NotSupported, this._query);
			}
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0007429C File Offset: 0x00072E9C
		private List<Query> ProcessArguments(List<AstNode> args, out QueryBuilder.Props props)
		{
			int count = args.Count;
			List<Query> list = new List<Query>(count);
			props = QueryBuilder.Props.None;
			for (int i = 0; i < count; i++)
			{
				QueryBuilder.Props props2;
				list.Add(this.ProcessNode(args[i], QueryBuilder.Flags.None, out props2));
				props |= props2;
			}
			return list;
		}

		// Token: 0x06000185 RID: 389 RVA: 0x000742E4 File Offset: 0x00072EE4
		private Query ProcessNode(AstNode root, QueryBuilder.Flags flags, out QueryBuilder.Props props)
		{
			int num = this._parseDepth + 1;
			this._parseDepth = num;
			if (num > 1024)
			{
				throw XPathException.Create(SR.Xp_QueryTooComplex);
			}
			Query result = null;
			props = QueryBuilder.Props.None;
			switch (root.Type)
			{
			case AstNode.AstType.Axis:
				result = this.ProcessAxis((Axis)root, flags, out props);
				break;
			case AstNode.AstType.Operator:
				result = this.ProcessOperator((Operator)root, out props);
				break;
			case AstNode.AstType.Filter:
				result = this.ProcessFilter((Filter)root, flags, out props);
				break;
			case AstNode.AstType.ConstantOperand:
				result = new OperandQuery(((Operand)root).OperandValue);
				break;
			case AstNode.AstType.Function:
				result = this.ProcessFunction((Function)root, out props);
				break;
			case AstNode.AstType.Group:
				result = new GroupQuery(this.ProcessNode(((Group)root).GroupNode, QueryBuilder.Flags.None, out props));
				break;
			case AstNode.AstType.Root:
				result = new AbsoluteQuery();
				break;
			case AstNode.AstType.Variable:
				result = this.ProcessVariable((Variable)root);
				break;
			}
			this._parseDepth--;
			return result;
		}

		// Token: 0x06000186 RID: 390 RVA: 0x000743E0 File Offset: 0x00072FE0
		private Query Build(AstNode root, string query)
		{
			this.Reset();
			this._query = query;
			QueryBuilder.Props props;
			return this.ProcessNode(root, QueryBuilder.Flags.None, out props);
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00074406 File Offset: 0x00073006
		internal Query Build(string query, bool allowVar, bool allowKey)
		{
			this._allowVar = allowVar;
			this._allowKey = allowKey;
			this._allowCurrent = true;
			return this.Build(XPathParser.ParseXPathExpression(query), query);
		}

		// Token: 0x06000188 RID: 392 RVA: 0x0007442C File Offset: 0x0007302C
		internal Query Build(string query, out bool needContext)
		{
			Query result = this.Build(query, true, true);
			needContext = this._needContext;
			return result;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0007444C File Offset: 0x0007304C
		internal Query BuildPatternQuery(string query, bool allowVar, bool allowKey)
		{
			this._allowVar = allowVar;
			this._allowKey = allowKey;
			this._allowCurrent = false;
			return this.Build(XPathParser.ParseXPathPattern(query), query);
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00074470 File Offset: 0x00073070
		internal Query BuildPatternQuery(string query, out bool needContext)
		{
			Query result = this.BuildPatternQuery(query, true, true);
			needContext = this._needContext;
			return result;
		}

		// Token: 0x040000AD RID: 173
		private string _query;

		// Token: 0x040000AE RID: 174
		private bool _allowVar;

		// Token: 0x040000AF RID: 175
		private bool _allowKey;

		// Token: 0x040000B0 RID: 176
		private bool _allowCurrent;

		// Token: 0x040000B1 RID: 177
		private bool _needContext;

		// Token: 0x040000B2 RID: 178
		private BaseAxisQuery _firstInput;

		// Token: 0x040000B3 RID: 179
		private int _parseDepth;

		// Token: 0x0200003D RID: 61
		private enum Flags
		{
			// Token: 0x040000B5 RID: 181
			None,
			// Token: 0x040000B6 RID: 182
			SmartDesc,
			// Token: 0x040000B7 RID: 183
			PosFilter,
			// Token: 0x040000B8 RID: 184
			Filter = 4
		}

		// Token: 0x0200003E RID: 62
		private enum Props
		{
			// Token: 0x040000BA RID: 186
			None,
			// Token: 0x040000BB RID: 187
			PosFilter,
			// Token: 0x040000BC RID: 188
			HasPosition,
			// Token: 0x040000BD RID: 189
			HasLast = 4,
			// Token: 0x040000BE RID: 190
			NonFlat = 8
		}
	}
}
