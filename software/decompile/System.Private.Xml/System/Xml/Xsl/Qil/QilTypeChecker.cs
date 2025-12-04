using System;
using System.Xml.Schema;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x0200054A RID: 1354
	internal class QilTypeChecker
	{
		// Token: 0x06003668 RID: 13928 RVA: 0x00179F10 File Offset: 0x00178B10
		public XmlQueryType Check(QilNode n)
		{
			XmlQueryType result;
			switch (n.NodeType)
			{
			case QilNodeType.QilExpression:
				result = this.CheckQilExpression((QilExpression)n);
				break;
			case QilNodeType.FunctionList:
				result = this.CheckFunctionList((QilList)n);
				break;
			case QilNodeType.GlobalVariableList:
				result = this.CheckGlobalVariableList((QilList)n);
				break;
			case QilNodeType.GlobalParameterList:
				result = this.CheckGlobalParameterList((QilList)n);
				break;
			case QilNodeType.ActualParameterList:
				result = this.CheckActualParameterList((QilList)n);
				break;
			case QilNodeType.FormalParameterList:
				result = this.CheckFormalParameterList((QilList)n);
				break;
			case QilNodeType.SortKeyList:
				result = this.CheckSortKeyList((QilList)n);
				break;
			case QilNodeType.BranchList:
				result = this.CheckBranchList((QilList)n);
				break;
			case QilNodeType.OptimizeBarrier:
				result = this.CheckOptimizeBarrier((QilUnary)n);
				break;
			case QilNodeType.Unknown:
				result = this.CheckUnknown(n);
				break;
			case QilNodeType.DataSource:
				result = this.CheckDataSource((QilDataSource)n);
				break;
			case QilNodeType.Nop:
				result = this.CheckNop((QilUnary)n);
				break;
			case QilNodeType.Error:
				result = this.CheckError((QilUnary)n);
				break;
			case QilNodeType.Warning:
				result = this.CheckWarning((QilUnary)n);
				break;
			case QilNodeType.For:
				result = this.CheckFor((QilIterator)n);
				break;
			case QilNodeType.Let:
				result = this.CheckLet((QilIterator)n);
				break;
			case QilNodeType.Parameter:
				result = this.CheckParameter((QilParameter)n);
				break;
			case QilNodeType.PositionOf:
				result = this.CheckPositionOf((QilUnary)n);
				break;
			case QilNodeType.True:
				result = this.CheckTrue(n);
				break;
			case QilNodeType.False:
				result = this.CheckFalse(n);
				break;
			case QilNodeType.LiteralString:
				result = this.CheckLiteralString((QilLiteral)n);
				break;
			case QilNodeType.LiteralInt32:
				result = this.CheckLiteralInt32((QilLiteral)n);
				break;
			case QilNodeType.LiteralInt64:
				result = this.CheckLiteralInt64((QilLiteral)n);
				break;
			case QilNodeType.LiteralDouble:
				result = this.CheckLiteralDouble((QilLiteral)n);
				break;
			case QilNodeType.LiteralDecimal:
				result = this.CheckLiteralDecimal((QilLiteral)n);
				break;
			case QilNodeType.LiteralQName:
				result = this.CheckLiteralQName((QilName)n);
				break;
			case QilNodeType.LiteralType:
				result = this.CheckLiteralType((QilLiteral)n);
				break;
			case QilNodeType.LiteralObject:
				result = this.CheckLiteralObject((QilLiteral)n);
				break;
			case QilNodeType.And:
				result = this.CheckAnd((QilBinary)n);
				break;
			case QilNodeType.Or:
				result = this.CheckOr((QilBinary)n);
				break;
			case QilNodeType.Not:
				result = this.CheckNot((QilUnary)n);
				break;
			case QilNodeType.Conditional:
				result = this.CheckConditional((QilTernary)n);
				break;
			case QilNodeType.Choice:
				result = this.CheckChoice((QilChoice)n);
				break;
			case QilNodeType.Length:
				result = this.CheckLength((QilUnary)n);
				break;
			case QilNodeType.Sequence:
				result = this.CheckSequence((QilList)n);
				break;
			case QilNodeType.Union:
				result = this.CheckUnion((QilBinary)n);
				break;
			case QilNodeType.Intersection:
				result = this.CheckIntersection((QilBinary)n);
				break;
			case QilNodeType.Difference:
				result = this.CheckDifference((QilBinary)n);
				break;
			case QilNodeType.Average:
				result = this.CheckAverage((QilUnary)n);
				break;
			case QilNodeType.Sum:
				result = this.CheckSum((QilUnary)n);
				break;
			case QilNodeType.Minimum:
				result = this.CheckMinimum((QilUnary)n);
				break;
			case QilNodeType.Maximum:
				result = this.CheckMaximum((QilUnary)n);
				break;
			case QilNodeType.Negate:
				result = this.CheckNegate((QilUnary)n);
				break;
			case QilNodeType.Add:
				result = this.CheckAdd((QilBinary)n);
				break;
			case QilNodeType.Subtract:
				result = this.CheckSubtract((QilBinary)n);
				break;
			case QilNodeType.Multiply:
				result = this.CheckMultiply((QilBinary)n);
				break;
			case QilNodeType.Divide:
				result = this.CheckDivide((QilBinary)n);
				break;
			case QilNodeType.Modulo:
				result = this.CheckModulo((QilBinary)n);
				break;
			case QilNodeType.StrLength:
				result = this.CheckStrLength((QilUnary)n);
				break;
			case QilNodeType.StrConcat:
				result = this.CheckStrConcat((QilStrConcat)n);
				break;
			case QilNodeType.StrParseQName:
				result = this.CheckStrParseQName((QilBinary)n);
				break;
			case QilNodeType.Ne:
				result = this.CheckNe((QilBinary)n);
				break;
			case QilNodeType.Eq:
				result = this.CheckEq((QilBinary)n);
				break;
			case QilNodeType.Gt:
				result = this.CheckGt((QilBinary)n);
				break;
			case QilNodeType.Ge:
				result = this.CheckGe((QilBinary)n);
				break;
			case QilNodeType.Lt:
				result = this.CheckLt((QilBinary)n);
				break;
			case QilNodeType.Le:
				result = this.CheckLe((QilBinary)n);
				break;
			case QilNodeType.Is:
				result = this.CheckIs((QilBinary)n);
				break;
			case QilNodeType.After:
				result = this.CheckAfter((QilBinary)n);
				break;
			case QilNodeType.Before:
				result = this.CheckBefore((QilBinary)n);
				break;
			case QilNodeType.Loop:
				result = this.CheckLoop((QilLoop)n);
				break;
			case QilNodeType.Filter:
				result = this.CheckFilter((QilLoop)n);
				break;
			case QilNodeType.Sort:
				result = this.CheckSort((QilLoop)n);
				break;
			case QilNodeType.SortKey:
				result = this.CheckSortKey((QilSortKey)n);
				break;
			case QilNodeType.DocOrderDistinct:
				result = this.CheckDocOrderDistinct((QilUnary)n);
				break;
			case QilNodeType.Function:
				result = this.CheckFunction((QilFunction)n);
				break;
			case QilNodeType.Invoke:
				result = this.CheckInvoke((QilInvoke)n);
				break;
			case QilNodeType.Content:
				result = this.CheckContent((QilUnary)n);
				break;
			case QilNodeType.Attribute:
				result = this.CheckAttribute((QilBinary)n);
				break;
			case QilNodeType.Parent:
				result = this.CheckParent((QilUnary)n);
				break;
			case QilNodeType.Root:
				result = this.CheckRoot((QilUnary)n);
				break;
			case QilNodeType.XmlContext:
				result = this.CheckXmlContext(n);
				break;
			case QilNodeType.Descendant:
				result = this.CheckDescendant((QilUnary)n);
				break;
			case QilNodeType.DescendantOrSelf:
				result = this.CheckDescendantOrSelf((QilUnary)n);
				break;
			case QilNodeType.Ancestor:
				result = this.CheckAncestor((QilUnary)n);
				break;
			case QilNodeType.AncestorOrSelf:
				result = this.CheckAncestorOrSelf((QilUnary)n);
				break;
			case QilNodeType.Preceding:
				result = this.CheckPreceding((QilUnary)n);
				break;
			case QilNodeType.FollowingSibling:
				result = this.CheckFollowingSibling((QilUnary)n);
				break;
			case QilNodeType.PrecedingSibling:
				result = this.CheckPrecedingSibling((QilUnary)n);
				break;
			case QilNodeType.NodeRange:
				result = this.CheckNodeRange((QilBinary)n);
				break;
			case QilNodeType.Deref:
				result = this.CheckDeref((QilBinary)n);
				break;
			case QilNodeType.ElementCtor:
				result = this.CheckElementCtor((QilBinary)n);
				break;
			case QilNodeType.AttributeCtor:
				result = this.CheckAttributeCtor((QilBinary)n);
				break;
			case QilNodeType.CommentCtor:
				result = this.CheckCommentCtor((QilUnary)n);
				break;
			case QilNodeType.PICtor:
				result = this.CheckPICtor((QilBinary)n);
				break;
			case QilNodeType.TextCtor:
				result = this.CheckTextCtor((QilUnary)n);
				break;
			case QilNodeType.RawTextCtor:
				result = this.CheckRawTextCtor((QilUnary)n);
				break;
			case QilNodeType.DocumentCtor:
				result = this.CheckDocumentCtor((QilUnary)n);
				break;
			case QilNodeType.NamespaceDecl:
				result = this.CheckNamespaceDecl((QilBinary)n);
				break;
			case QilNodeType.RtfCtor:
				result = this.CheckRtfCtor((QilBinary)n);
				break;
			case QilNodeType.NameOf:
				result = this.CheckNameOf((QilUnary)n);
				break;
			case QilNodeType.LocalNameOf:
				result = this.CheckLocalNameOf((QilUnary)n);
				break;
			case QilNodeType.NamespaceUriOf:
				result = this.CheckNamespaceUriOf((QilUnary)n);
				break;
			case QilNodeType.PrefixOf:
				result = this.CheckPrefixOf((QilUnary)n);
				break;
			case QilNodeType.TypeAssert:
				result = this.CheckTypeAssert((QilTargetType)n);
				break;
			case QilNodeType.IsType:
				result = this.CheckIsType((QilTargetType)n);
				break;
			case QilNodeType.IsEmpty:
				result = this.CheckIsEmpty((QilUnary)n);
				break;
			case QilNodeType.XPathNodeValue:
				result = this.CheckXPathNodeValue((QilUnary)n);
				break;
			case QilNodeType.XPathFollowing:
				result = this.CheckXPathFollowing((QilUnary)n);
				break;
			case QilNodeType.XPathPreceding:
				result = this.CheckXPathPreceding((QilUnary)n);
				break;
			case QilNodeType.XPathNamespace:
				result = this.CheckXPathNamespace((QilUnary)n);
				break;
			case QilNodeType.XsltGenerateId:
				result = this.CheckXsltGenerateId((QilUnary)n);
				break;
			case QilNodeType.XsltInvokeLateBound:
				result = this.CheckXsltInvokeLateBound((QilInvokeLateBound)n);
				break;
			case QilNodeType.XsltInvokeEarlyBound:
				result = this.CheckXsltInvokeEarlyBound((QilInvokeEarlyBound)n);
				break;
			case QilNodeType.XsltCopy:
				result = this.CheckXsltCopy((QilBinary)n);
				break;
			case QilNodeType.XsltCopyOf:
				result = this.CheckXsltCopyOf((QilUnary)n);
				break;
			case QilNodeType.XsltConvert:
				result = this.CheckXsltConvert((QilTargetType)n);
				break;
			default:
				result = this.CheckUnknown(n);
				break;
			}
			return result;
		}

		// Token: 0x06003669 RID: 13929 RVA: 0x0017A83E File Offset: 0x0017943E
		public XmlQueryType CheckQilExpression(QilExpression node)
		{
			return XmlQueryTypeFactory.ItemS;
		}

		// Token: 0x0600366A RID: 13930 RVA: 0x0017A848 File Offset: 0x00179448
		public XmlQueryType CheckFunctionList(QilList node)
		{
			foreach (QilNode qilNode in node)
			{
			}
			return node.XmlType;
		}

		// Token: 0x0600366B RID: 13931 RVA: 0x0017A848 File Offset: 0x00179448
		public XmlQueryType CheckGlobalVariableList(QilList node)
		{
			foreach (QilNode qilNode in node)
			{
			}
			return node.XmlType;
		}

		// Token: 0x0600366C RID: 13932 RVA: 0x0017A848 File Offset: 0x00179448
		public XmlQueryType CheckGlobalParameterList(QilList node)
		{
			foreach (QilNode qilNode in node)
			{
			}
			return node.XmlType;
		}

		// Token: 0x0600366D RID: 13933 RVA: 0x0017A890 File Offset: 0x00179490
		public XmlQueryType CheckActualParameterList(QilList node)
		{
			return node.XmlType;
		}

		// Token: 0x0600366E RID: 13934 RVA: 0x0017A848 File Offset: 0x00179448
		public XmlQueryType CheckFormalParameterList(QilList node)
		{
			foreach (QilNode qilNode in node)
			{
			}
			return node.XmlType;
		}

		// Token: 0x0600366F RID: 13935 RVA: 0x0017A848 File Offset: 0x00179448
		public XmlQueryType CheckSortKeyList(QilList node)
		{
			foreach (QilNode qilNode in node)
			{
			}
			return node.XmlType;
		}

		// Token: 0x06003670 RID: 13936 RVA: 0x0017A890 File Offset: 0x00179490
		public XmlQueryType CheckBranchList(QilList node)
		{
			return node.XmlType;
		}

		// Token: 0x06003671 RID: 13937 RVA: 0x0017A898 File Offset: 0x00179498
		public XmlQueryType CheckOptimizeBarrier(QilUnary node)
		{
			return node.Child.XmlType;
		}

		// Token: 0x06003672 RID: 13938 RVA: 0x0017A890 File Offset: 0x00179490
		public XmlQueryType CheckUnknown(QilNode node)
		{
			return node.XmlType;
		}

		// Token: 0x06003673 RID: 13939 RVA: 0x0017A8A5 File Offset: 0x001794A5
		public XmlQueryType CheckDataSource(QilDataSource node)
		{
			return XmlQueryTypeFactory.NodeNotRtfQ;
		}

		// Token: 0x06003674 RID: 13940 RVA: 0x0017A898 File Offset: 0x00179498
		public XmlQueryType CheckNop(QilUnary node)
		{
			return node.Child.XmlType;
		}

		// Token: 0x06003675 RID: 13941 RVA: 0x0017A8AC File Offset: 0x001794AC
		public XmlQueryType CheckError(QilUnary node)
		{
			return XmlQueryTypeFactory.None;
		}

		// Token: 0x06003676 RID: 13942 RVA: 0x0017A8B3 File Offset: 0x001794B3
		public XmlQueryType CheckWarning(QilUnary node)
		{
			return XmlQueryTypeFactory.Empty;
		}

		// Token: 0x06003677 RID: 13943 RVA: 0x0017A8BA File Offset: 0x001794BA
		public XmlQueryType CheckFor(QilIterator node)
		{
			return node.Binding.XmlType.Prime;
		}

		// Token: 0x06003678 RID: 13944 RVA: 0x0017A8CC File Offset: 0x001794CC
		public XmlQueryType CheckLet(QilIterator node)
		{
			return node.Binding.XmlType;
		}

		// Token: 0x06003679 RID: 13945 RVA: 0x0017A890 File Offset: 0x00179490
		public XmlQueryType CheckParameter(QilParameter node)
		{
			return node.XmlType;
		}

		// Token: 0x0600367A RID: 13946 RVA: 0x0017A8D9 File Offset: 0x001794D9
		public XmlQueryType CheckPositionOf(QilUnary node)
		{
			return XmlQueryTypeFactory.IntX;
		}

		// Token: 0x0600367B RID: 13947 RVA: 0x0017A8E0 File Offset: 0x001794E0
		public XmlQueryType CheckTrue(QilNode node)
		{
			return XmlQueryTypeFactory.BooleanX;
		}

		// Token: 0x0600367C RID: 13948 RVA: 0x0017A8E0 File Offset: 0x001794E0
		public XmlQueryType CheckFalse(QilNode node)
		{
			return XmlQueryTypeFactory.BooleanX;
		}

		// Token: 0x0600367D RID: 13949 RVA: 0x0017A8E7 File Offset: 0x001794E7
		public XmlQueryType CheckLiteralString(QilLiteral node)
		{
			return XmlQueryTypeFactory.StringX;
		}

		// Token: 0x0600367E RID: 13950 RVA: 0x0017A8D9 File Offset: 0x001794D9
		public XmlQueryType CheckLiteralInt32(QilLiteral node)
		{
			return XmlQueryTypeFactory.IntX;
		}

		// Token: 0x0600367F RID: 13951 RVA: 0x0017A8EE File Offset: 0x001794EE
		public XmlQueryType CheckLiteralInt64(QilLiteral node)
		{
			return XmlQueryTypeFactory.IntegerX;
		}

		// Token: 0x06003680 RID: 13952 RVA: 0x0017A8F5 File Offset: 0x001794F5
		public XmlQueryType CheckLiteralDouble(QilLiteral node)
		{
			return XmlQueryTypeFactory.DoubleX;
		}

		// Token: 0x06003681 RID: 13953 RVA: 0x0017A8FC File Offset: 0x001794FC
		public XmlQueryType CheckLiteralDecimal(QilLiteral node)
		{
			return XmlQueryTypeFactory.DecimalX;
		}

		// Token: 0x06003682 RID: 13954 RVA: 0x0017A903 File Offset: 0x00179503
		public XmlQueryType CheckLiteralQName(QilName node)
		{
			return XmlQueryTypeFactory.QNameX;
		}

		// Token: 0x06003683 RID: 13955 RVA: 0x0017A90A File Offset: 0x0017950A
		public XmlQueryType CheckLiteralType(QilLiteral node)
		{
			return node;
		}

		// Token: 0x06003684 RID: 13956 RVA: 0x0017A83E File Offset: 0x0017943E
		public XmlQueryType CheckLiteralObject(QilLiteral node)
		{
			return XmlQueryTypeFactory.ItemS;
		}

		// Token: 0x06003685 RID: 13957 RVA: 0x0017A8E0 File Offset: 0x001794E0
		public XmlQueryType CheckAnd(QilBinary node)
		{
			return XmlQueryTypeFactory.BooleanX;
		}

		// Token: 0x06003686 RID: 13958 RVA: 0x0017A912 File Offset: 0x00179512
		public XmlQueryType CheckOr(QilBinary node)
		{
			return this.CheckAnd(node);
		}

		// Token: 0x06003687 RID: 13959 RVA: 0x0017A8E0 File Offset: 0x001794E0
		public XmlQueryType CheckNot(QilUnary node)
		{
			return XmlQueryTypeFactory.BooleanX;
		}

		// Token: 0x06003688 RID: 13960 RVA: 0x0017A91B File Offset: 0x0017951B
		public XmlQueryType CheckConditional(QilTernary node)
		{
			return XmlQueryTypeFactory.Choice(node.Center.XmlType, node.Right.XmlType);
		}

		// Token: 0x06003689 RID: 13961 RVA: 0x0017A938 File Offset: 0x00179538
		public XmlQueryType CheckChoice(QilChoice node)
		{
			return node.Branches.XmlType;
		}

		// Token: 0x0600368A RID: 13962 RVA: 0x0017A8D9 File Offset: 0x001794D9
		public XmlQueryType CheckLength(QilUnary node)
		{
			return XmlQueryTypeFactory.IntX;
		}

		// Token: 0x0600368B RID: 13963 RVA: 0x0017A890 File Offset: 0x00179490
		public XmlQueryType CheckSequence(QilList node)
		{
			return node.XmlType;
		}

		// Token: 0x0600368C RID: 13964 RVA: 0x0017A945 File Offset: 0x00179545
		public XmlQueryType CheckUnion(QilBinary node)
		{
			return this.DistinctType(XmlQueryTypeFactory.Sequence(node.Left.XmlType, node.Right.XmlType));
		}

		// Token: 0x0600368D RID: 13965 RVA: 0x0017A968 File Offset: 0x00179568
		public XmlQueryType CheckIntersection(QilBinary node)
		{
			return this.CheckUnion(node);
		}

		// Token: 0x0600368E RID: 13966 RVA: 0x0017A971 File Offset: 0x00179571
		public XmlQueryType CheckDifference(QilBinary node)
		{
			return XmlQueryTypeFactory.AtMost(node.Left.XmlType, node.Left.XmlType.Cardinality);
		}

		// Token: 0x0600368F RID: 13967 RVA: 0x0017A994 File Offset: 0x00179594
		public XmlQueryType CheckAverage(QilUnary node)
		{
			XmlQueryType xmlType = node.Child.XmlType;
			return XmlQueryTypeFactory.PrimeProduct(xmlType, xmlType.MaybeEmpty ? XmlQueryCardinality.ZeroOrOne : XmlQueryCardinality.One);
		}

		// Token: 0x06003690 RID: 13968 RVA: 0x0017A9C7 File Offset: 0x001795C7
		public XmlQueryType CheckSum(QilUnary node)
		{
			return this.CheckAverage(node);
		}

		// Token: 0x06003691 RID: 13969 RVA: 0x0017A9C7 File Offset: 0x001795C7
		public XmlQueryType CheckMinimum(QilUnary node)
		{
			return this.CheckAverage(node);
		}

		// Token: 0x06003692 RID: 13970 RVA: 0x0017A9C7 File Offset: 0x001795C7
		public XmlQueryType CheckMaximum(QilUnary node)
		{
			return this.CheckAverage(node);
		}

		// Token: 0x06003693 RID: 13971 RVA: 0x0017A898 File Offset: 0x00179498
		public XmlQueryType CheckNegate(QilUnary node)
		{
			return node.Child.XmlType;
		}

		// Token: 0x06003694 RID: 13972 RVA: 0x0017A9D0 File Offset: 0x001795D0
		public XmlQueryType CheckAdd(QilBinary node)
		{
			if (node.Left.XmlType.TypeCode != XmlTypeCode.None)
			{
				return node.Left.XmlType;
			}
			return node.Right.XmlType;
		}

		// Token: 0x06003695 RID: 13973 RVA: 0x0017A9FB File Offset: 0x001795FB
		public XmlQueryType CheckSubtract(QilBinary node)
		{
			return this.CheckAdd(node);
		}

		// Token: 0x06003696 RID: 13974 RVA: 0x0017A9FB File Offset: 0x001795FB
		public XmlQueryType CheckMultiply(QilBinary node)
		{
			return this.CheckAdd(node);
		}

		// Token: 0x06003697 RID: 13975 RVA: 0x0017A9FB File Offset: 0x001795FB
		public XmlQueryType CheckDivide(QilBinary node)
		{
			return this.CheckAdd(node);
		}

		// Token: 0x06003698 RID: 13976 RVA: 0x0017A9FB File Offset: 0x001795FB
		public XmlQueryType CheckModulo(QilBinary node)
		{
			return this.CheckAdd(node);
		}

		// Token: 0x06003699 RID: 13977 RVA: 0x0017A8D9 File Offset: 0x001794D9
		public XmlQueryType CheckStrLength(QilUnary node)
		{
			return XmlQueryTypeFactory.IntX;
		}

		// Token: 0x0600369A RID: 13978 RVA: 0x0017A8E7 File Offset: 0x001794E7
		public XmlQueryType CheckStrConcat(QilStrConcat node)
		{
			return XmlQueryTypeFactory.StringX;
		}

		// Token: 0x0600369B RID: 13979 RVA: 0x0017A903 File Offset: 0x00179503
		public XmlQueryType CheckStrParseQName(QilBinary node)
		{
			return XmlQueryTypeFactory.QNameX;
		}

		// Token: 0x0600369C RID: 13980 RVA: 0x0017A8E0 File Offset: 0x001794E0
		public XmlQueryType CheckNe(QilBinary node)
		{
			return XmlQueryTypeFactory.BooleanX;
		}

		// Token: 0x0600369D RID: 13981 RVA: 0x0017AA04 File Offset: 0x00179604
		public XmlQueryType CheckEq(QilBinary node)
		{
			return this.CheckNe(node);
		}

		// Token: 0x0600369E RID: 13982 RVA: 0x0017AA04 File Offset: 0x00179604
		public XmlQueryType CheckGt(QilBinary node)
		{
			return this.CheckNe(node);
		}

		// Token: 0x0600369F RID: 13983 RVA: 0x0017AA04 File Offset: 0x00179604
		public XmlQueryType CheckGe(QilBinary node)
		{
			return this.CheckNe(node);
		}

		// Token: 0x060036A0 RID: 13984 RVA: 0x0017AA04 File Offset: 0x00179604
		public XmlQueryType CheckLt(QilBinary node)
		{
			return this.CheckNe(node);
		}

		// Token: 0x060036A1 RID: 13985 RVA: 0x0017AA04 File Offset: 0x00179604
		public XmlQueryType CheckLe(QilBinary node)
		{
			return this.CheckNe(node);
		}

		// Token: 0x060036A2 RID: 13986 RVA: 0x0017A8E0 File Offset: 0x001794E0
		public XmlQueryType CheckIs(QilBinary node)
		{
			return XmlQueryTypeFactory.BooleanX;
		}

		// Token: 0x060036A3 RID: 13987 RVA: 0x0017AA0D File Offset: 0x0017960D
		public XmlQueryType CheckAfter(QilBinary node)
		{
			return this.CheckIs(node);
		}

		// Token: 0x060036A4 RID: 13988 RVA: 0x0017AA0D File Offset: 0x0017960D
		public XmlQueryType CheckBefore(QilBinary node)
		{
			return this.CheckIs(node);
		}

		// Token: 0x060036A5 RID: 13989 RVA: 0x0017AA18 File Offset: 0x00179618
		public XmlQueryType CheckLoop(QilLoop node)
		{
			XmlQueryType xmlType = node.Body.XmlType;
			XmlQueryCardinality left = (node.Variable.NodeType == QilNodeType.Let) ? XmlQueryCardinality.One : node.Variable.Binding.XmlType.Cardinality;
			return XmlQueryTypeFactory.PrimeProduct(xmlType, left * xmlType.Cardinality);
		}

		// Token: 0x060036A6 RID: 13990 RVA: 0x0017AA70 File Offset: 0x00179670
		public XmlQueryType CheckFilter(QilLoop node)
		{
			XmlQueryType xmlQueryType = this.FindFilterType(node.Variable, node.Body);
			if (xmlQueryType != null)
			{
				return xmlQueryType;
			}
			return XmlQueryTypeFactory.AtMost(node.Variable.Binding.XmlType, node.Variable.Binding.XmlType.Cardinality);
		}

		// Token: 0x060036A7 RID: 13991 RVA: 0x0017AAC8 File Offset: 0x001796C8
		public XmlQueryType CheckSort(QilLoop node)
		{
			XmlQueryType xmlType = node.Variable.Binding.XmlType;
			return XmlQueryTypeFactory.PrimeProduct(xmlType, xmlType.Cardinality);
		}

		// Token: 0x060036A8 RID: 13992 RVA: 0x0017AAF2 File Offset: 0x001796F2
		public XmlQueryType CheckSortKey(QilSortKey node)
		{
			return node.Key.XmlType;
		}

		// Token: 0x060036A9 RID: 13993 RVA: 0x0017AAFF File Offset: 0x001796FF
		public XmlQueryType CheckDocOrderDistinct(QilUnary node)
		{
			return this.DistinctType(node.Child.XmlType);
		}

		// Token: 0x060036AA RID: 13994 RVA: 0x0017A890 File Offset: 0x00179490
		public XmlQueryType CheckFunction(QilFunction node)
		{
			return node.XmlType;
		}

		// Token: 0x060036AB RID: 13995 RVA: 0x0017AB12 File Offset: 0x00179712
		public XmlQueryType CheckInvoke(QilInvoke node)
		{
			return node.Function.XmlType;
		}

		// Token: 0x060036AC RID: 13996 RVA: 0x0017AB1F File Offset: 0x0017971F
		public XmlQueryType CheckContent(QilUnary node)
		{
			return XmlQueryTypeFactory.AttributeOrContentS;
		}

		// Token: 0x060036AD RID: 13997 RVA: 0x0017AB26 File Offset: 0x00179726
		public XmlQueryType CheckAttribute(QilBinary node)
		{
			return XmlQueryTypeFactory.AttributeQ;
		}

		// Token: 0x060036AE RID: 13998 RVA: 0x0017AB2D File Offset: 0x0017972D
		public XmlQueryType CheckParent(QilUnary node)
		{
			return XmlQueryTypeFactory.DocumentOrElementQ;
		}

		// Token: 0x060036AF RID: 13999 RVA: 0x0017AB34 File Offset: 0x00179734
		public XmlQueryType CheckRoot(QilUnary node)
		{
			return XmlQueryTypeFactory.NodeNotRtf;
		}

		// Token: 0x060036B0 RID: 14000 RVA: 0x0017AB34 File Offset: 0x00179734
		public XmlQueryType CheckXmlContext(QilNode node)
		{
			return XmlQueryTypeFactory.NodeNotRtf;
		}

		// Token: 0x060036B1 RID: 14001 RVA: 0x0017AB3B File Offset: 0x0017973B
		public XmlQueryType CheckDescendant(QilUnary node)
		{
			return XmlQueryTypeFactory.ContentS;
		}

		// Token: 0x060036B2 RID: 14002 RVA: 0x0017AB42 File Offset: 0x00179742
		public XmlQueryType CheckDescendantOrSelf(QilUnary node)
		{
			return XmlQueryTypeFactory.Choice(node.Child.XmlType, XmlQueryTypeFactory.ContentS);
		}

		// Token: 0x060036B3 RID: 14003 RVA: 0x0017AB59 File Offset: 0x00179759
		public XmlQueryType CheckAncestor(QilUnary node)
		{
			return XmlQueryTypeFactory.DocumentOrElementS;
		}

		// Token: 0x060036B4 RID: 14004 RVA: 0x0017AB60 File Offset: 0x00179760
		public XmlQueryType CheckAncestorOrSelf(QilUnary node)
		{
			return XmlQueryTypeFactory.Choice(node.Child.XmlType, XmlQueryTypeFactory.DocumentOrElementS);
		}

		// Token: 0x060036B5 RID: 14005 RVA: 0x0017AB77 File Offset: 0x00179777
		public XmlQueryType CheckPreceding(QilUnary node)
		{
			return XmlQueryTypeFactory.DocumentOrContentS;
		}

		// Token: 0x060036B6 RID: 14006 RVA: 0x0017AB3B File Offset: 0x0017973B
		public XmlQueryType CheckFollowingSibling(QilUnary node)
		{
			return XmlQueryTypeFactory.ContentS;
		}

		// Token: 0x060036B7 RID: 14007 RVA: 0x0017AB3B File Offset: 0x0017973B
		public XmlQueryType CheckPrecedingSibling(QilUnary node)
		{
			return XmlQueryTypeFactory.ContentS;
		}

		// Token: 0x060036B8 RID: 14008 RVA: 0x0017AB7E File Offset: 0x0017977E
		public XmlQueryType CheckNodeRange(QilBinary node)
		{
			return XmlQueryTypeFactory.Choice(new XmlQueryType[]
			{
				node.Left.XmlType,
				XmlQueryTypeFactory.ContentS,
				node.Right.XmlType
			});
		}

		// Token: 0x060036B9 RID: 14009 RVA: 0x0017ABAF File Offset: 0x001797AF
		public XmlQueryType CheckDeref(QilBinary node)
		{
			return XmlQueryTypeFactory.ElementS;
		}

		// Token: 0x060036BA RID: 14010 RVA: 0x0017ABB6 File Offset: 0x001797B6
		public XmlQueryType CheckElementCtor(QilBinary node)
		{
			return XmlQueryTypeFactory.UntypedElement;
		}

		// Token: 0x060036BB RID: 14011 RVA: 0x0017ABBD File Offset: 0x001797BD
		public XmlQueryType CheckAttributeCtor(QilBinary node)
		{
			return XmlQueryTypeFactory.UntypedAttribute;
		}

		// Token: 0x060036BC RID: 14012 RVA: 0x0017ABC4 File Offset: 0x001797C4
		public XmlQueryType CheckCommentCtor(QilUnary node)
		{
			return XmlQueryTypeFactory.Comment;
		}

		// Token: 0x060036BD RID: 14013 RVA: 0x0017ABCB File Offset: 0x001797CB
		public XmlQueryType CheckPICtor(QilBinary node)
		{
			return XmlQueryTypeFactory.PI;
		}

		// Token: 0x060036BE RID: 14014 RVA: 0x0017ABD2 File Offset: 0x001797D2
		public XmlQueryType CheckTextCtor(QilUnary node)
		{
			return XmlQueryTypeFactory.Text;
		}

		// Token: 0x060036BF RID: 14015 RVA: 0x0017ABD2 File Offset: 0x001797D2
		public XmlQueryType CheckRawTextCtor(QilUnary node)
		{
			return XmlQueryTypeFactory.Text;
		}

		// Token: 0x060036C0 RID: 14016 RVA: 0x0017ABD9 File Offset: 0x001797D9
		public XmlQueryType CheckDocumentCtor(QilUnary node)
		{
			return XmlQueryTypeFactory.UntypedDocument;
		}

		// Token: 0x060036C1 RID: 14017 RVA: 0x0017ABE0 File Offset: 0x001797E0
		public XmlQueryType CheckNamespaceDecl(QilBinary node)
		{
			return XmlQueryTypeFactory.Namespace;
		}

		// Token: 0x060036C2 RID: 14018 RVA: 0x0017ABE7 File Offset: 0x001797E7
		public XmlQueryType CheckRtfCtor(QilBinary node)
		{
			return XmlQueryTypeFactory.Node;
		}

		// Token: 0x060036C3 RID: 14019 RVA: 0x0017A903 File Offset: 0x00179503
		public XmlQueryType CheckNameOf(QilUnary node)
		{
			return XmlQueryTypeFactory.QNameX;
		}

		// Token: 0x060036C4 RID: 14020 RVA: 0x0017A8E7 File Offset: 0x001794E7
		public XmlQueryType CheckLocalNameOf(QilUnary node)
		{
			return XmlQueryTypeFactory.StringX;
		}

		// Token: 0x060036C5 RID: 14021 RVA: 0x0017A8E7 File Offset: 0x001794E7
		public XmlQueryType CheckNamespaceUriOf(QilUnary node)
		{
			return XmlQueryTypeFactory.StringX;
		}

		// Token: 0x060036C6 RID: 14022 RVA: 0x0017A8E7 File Offset: 0x001794E7
		public XmlQueryType CheckPrefixOf(QilUnary node)
		{
			return XmlQueryTypeFactory.StringX;
		}

		// Token: 0x060036C7 RID: 14023 RVA: 0x0017ABEE File Offset: 0x001797EE
		public XmlQueryType CheckTypeAssert(QilTargetType node)
		{
			return node.TargetType;
		}

		// Token: 0x060036C8 RID: 14024 RVA: 0x0017A8E0 File Offset: 0x001794E0
		public XmlQueryType CheckIsType(QilTargetType node)
		{
			return XmlQueryTypeFactory.BooleanX;
		}

		// Token: 0x060036C9 RID: 14025 RVA: 0x0017A8E0 File Offset: 0x001794E0
		public XmlQueryType CheckIsEmpty(QilUnary node)
		{
			return XmlQueryTypeFactory.BooleanX;
		}

		// Token: 0x060036CA RID: 14026 RVA: 0x0017A8E7 File Offset: 0x001794E7
		public XmlQueryType CheckXPathNodeValue(QilUnary node)
		{
			return XmlQueryTypeFactory.StringX;
		}

		// Token: 0x060036CB RID: 14027 RVA: 0x0017AB3B File Offset: 0x0017973B
		public XmlQueryType CheckXPathFollowing(QilUnary node)
		{
			return XmlQueryTypeFactory.ContentS;
		}

		// Token: 0x060036CC RID: 14028 RVA: 0x0017AB3B File Offset: 0x0017973B
		public XmlQueryType CheckXPathPreceding(QilUnary node)
		{
			return XmlQueryTypeFactory.ContentS;
		}

		// Token: 0x060036CD RID: 14029 RVA: 0x0017ABF6 File Offset: 0x001797F6
		public XmlQueryType CheckXPathNamespace(QilUnary node)
		{
			return XmlQueryTypeFactory.NamespaceS;
		}

		// Token: 0x060036CE RID: 14030 RVA: 0x0017A8E7 File Offset: 0x001794E7
		public XmlQueryType CheckXsltGenerateId(QilUnary node)
		{
			return XmlQueryTypeFactory.StringX;
		}

		// Token: 0x060036CF RID: 14031 RVA: 0x0017A83E File Offset: 0x0017943E
		public XmlQueryType CheckXsltInvokeLateBound(QilInvokeLateBound node)
		{
			return XmlQueryTypeFactory.ItemS;
		}

		// Token: 0x060036D0 RID: 14032 RVA: 0x0017A890 File Offset: 0x00179490
		public XmlQueryType CheckXsltInvokeEarlyBound(QilInvokeEarlyBound node)
		{
			return node.XmlType;
		}

		// Token: 0x060036D1 RID: 14033 RVA: 0x0017ABFD File Offset: 0x001797FD
		public XmlQueryType CheckXsltCopy(QilBinary node)
		{
			return XmlQueryTypeFactory.Choice(node.Left.XmlType, node.Right.XmlType);
		}

		// Token: 0x060036D2 RID: 14034 RVA: 0x0017AC1A File Offset: 0x0017981A
		public XmlQueryType CheckXsltCopyOf(QilUnary node)
		{
			if ((node.Child.XmlType.NodeKinds & XmlNodeKindFlags.Document) != XmlNodeKindFlags.None)
			{
				return XmlQueryTypeFactory.NodeNotRtfS;
			}
			return node.Child.XmlType;
		}

		// Token: 0x060036D3 RID: 14035 RVA: 0x0017ABEE File Offset: 0x001797EE
		public XmlQueryType CheckXsltConvert(QilTargetType node)
		{
			return node.TargetType;
		}

		// Token: 0x060036D4 RID: 14036 RVA: 0x0017AC41 File Offset: 0x00179841
		private XmlQueryType DistinctType(XmlQueryType type)
		{
			if (type.Cardinality == XmlQueryCardinality.More)
			{
				return XmlQueryTypeFactory.PrimeProduct(type, XmlQueryCardinality.OneOrMore);
			}
			if (type.Cardinality == XmlQueryCardinality.NotOne)
			{
				return XmlQueryTypeFactory.PrimeProduct(type, XmlQueryCardinality.ZeroOrMore);
			}
			return type;
		}

		// Token: 0x060036D5 RID: 14037 RVA: 0x0017AC80 File Offset: 0x00179880
		private XmlQueryType FindFilterType(QilIterator variable, QilNode body)
		{
			if (body.XmlType.TypeCode == XmlTypeCode.None)
			{
				return XmlQueryTypeFactory.None;
			}
			QilNodeType nodeType = body.NodeType;
			if (nodeType <= QilNodeType.And)
			{
				if (nodeType == QilNodeType.False)
				{
					return XmlQueryTypeFactory.Empty;
				}
				if (nodeType == QilNodeType.And)
				{
					XmlQueryType xmlQueryType = this.FindFilterType(variable, ((QilBinary)body).Left);
					if (xmlQueryType != null)
					{
						return xmlQueryType;
					}
					return this.FindFilterType(variable, ((QilBinary)body).Right);
				}
			}
			else if (nodeType != QilNodeType.Eq)
			{
				if (nodeType == QilNodeType.IsType)
				{
					if (((QilTargetType)body).Source == variable)
					{
						return XmlQueryTypeFactory.AtMost(((QilTargetType)body).TargetType, variable.Binding.XmlType.Cardinality);
					}
				}
			}
			else
			{
				QilBinary qilBinary = (QilBinary)body;
				if (qilBinary.Left.NodeType == QilNodeType.PositionOf && ((QilUnary)qilBinary.Left).Child == variable)
				{
					return XmlQueryTypeFactory.AtMost(variable.Binding.XmlType, XmlQueryCardinality.ZeroOrOne);
				}
			}
			return null;
		}
	}
}
