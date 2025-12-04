using System;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x0200054C RID: 1356
	internal abstract class QilVisitor
	{
		// Token: 0x060036DC RID: 14044 RVA: 0x0017ADB7 File Offset: 0x001799B7
		protected virtual QilNode VisitAssumeReference(QilNode expr)
		{
			if (expr is QilReference)
			{
				return this.VisitReference(expr);
			}
			return this.Visit(expr);
		}

		// Token: 0x060036DD RID: 14045 RVA: 0x0017ADD0 File Offset: 0x001799D0
		protected virtual QilNode VisitChildren(QilNode parent)
		{
			for (int i = 0; i < parent.Count; i++)
			{
				if (this.IsReference(parent, i))
				{
					this.VisitReference(parent[i]);
				}
				else
				{
					this.Visit(parent[i]);
				}
			}
			return parent;
		}

		// Token: 0x060036DE RID: 14046 RVA: 0x0017AE18 File Offset: 0x00179A18
		protected virtual bool IsReference(QilNode parent, int childNum)
		{
			QilNode qilNode = parent[childNum];
			if (qilNode != null)
			{
				QilNodeType nodeType = qilNode.NodeType;
				if (nodeType - QilNodeType.For <= 2)
				{
					QilNodeType nodeType2 = parent.NodeType;
					return nodeType2 - QilNodeType.GlobalVariableList > 1 && nodeType2 != QilNodeType.FormalParameterList && (nodeType2 - QilNodeType.Loop > 2 || childNum == 1);
				}
				if (nodeType == QilNodeType.Function)
				{
					return parent.NodeType == QilNodeType.Invoke;
				}
			}
			return false;
		}

		// Token: 0x060036DF RID: 14047 RVA: 0x0017AE74 File Offset: 0x00179A74
		protected virtual QilNode Visit(QilNode n)
		{
			if (n == null)
			{
				return this.VisitNull();
			}
			QilNode result;
			switch (n.NodeType)
			{
			case QilNodeType.QilExpression:
				result = this.VisitQilExpression((QilExpression)n);
				break;
			case QilNodeType.FunctionList:
				result = this.VisitFunctionList((QilList)n);
				break;
			case QilNodeType.GlobalVariableList:
				result = this.VisitGlobalVariableList((QilList)n);
				break;
			case QilNodeType.GlobalParameterList:
				result = this.VisitGlobalParameterList((QilList)n);
				break;
			case QilNodeType.ActualParameterList:
				result = this.VisitActualParameterList((QilList)n);
				break;
			case QilNodeType.FormalParameterList:
				result = this.VisitFormalParameterList((QilList)n);
				break;
			case QilNodeType.SortKeyList:
				result = this.VisitSortKeyList((QilList)n);
				break;
			case QilNodeType.BranchList:
				result = this.VisitBranchList((QilList)n);
				break;
			case QilNodeType.OptimizeBarrier:
				result = this.VisitOptimizeBarrier((QilUnary)n);
				break;
			case QilNodeType.Unknown:
				result = this.VisitUnknown(n);
				break;
			case QilNodeType.DataSource:
				result = this.VisitDataSource((QilDataSource)n);
				break;
			case QilNodeType.Nop:
				result = this.VisitNop((QilUnary)n);
				break;
			case QilNodeType.Error:
				result = this.VisitError((QilUnary)n);
				break;
			case QilNodeType.Warning:
				result = this.VisitWarning((QilUnary)n);
				break;
			case QilNodeType.For:
				result = this.VisitFor((QilIterator)n);
				break;
			case QilNodeType.Let:
				result = this.VisitLet((QilIterator)n);
				break;
			case QilNodeType.Parameter:
				result = this.VisitParameter((QilParameter)n);
				break;
			case QilNodeType.PositionOf:
				result = this.VisitPositionOf((QilUnary)n);
				break;
			case QilNodeType.True:
				result = this.VisitTrue(n);
				break;
			case QilNodeType.False:
				result = this.VisitFalse(n);
				break;
			case QilNodeType.LiteralString:
				result = this.VisitLiteralString((QilLiteral)n);
				break;
			case QilNodeType.LiteralInt32:
				result = this.VisitLiteralInt32((QilLiteral)n);
				break;
			case QilNodeType.LiteralInt64:
				result = this.VisitLiteralInt64((QilLiteral)n);
				break;
			case QilNodeType.LiteralDouble:
				result = this.VisitLiteralDouble((QilLiteral)n);
				break;
			case QilNodeType.LiteralDecimal:
				result = this.VisitLiteralDecimal((QilLiteral)n);
				break;
			case QilNodeType.LiteralQName:
				result = this.VisitLiteralQName((QilName)n);
				break;
			case QilNodeType.LiteralType:
				result = this.VisitLiteralType((QilLiteral)n);
				break;
			case QilNodeType.LiteralObject:
				result = this.VisitLiteralObject((QilLiteral)n);
				break;
			case QilNodeType.And:
				result = this.VisitAnd((QilBinary)n);
				break;
			case QilNodeType.Or:
				result = this.VisitOr((QilBinary)n);
				break;
			case QilNodeType.Not:
				result = this.VisitNot((QilUnary)n);
				break;
			case QilNodeType.Conditional:
				result = this.VisitConditional((QilTernary)n);
				break;
			case QilNodeType.Choice:
				result = this.VisitChoice((QilChoice)n);
				break;
			case QilNodeType.Length:
				result = this.VisitLength((QilUnary)n);
				break;
			case QilNodeType.Sequence:
				result = this.VisitSequence((QilList)n);
				break;
			case QilNodeType.Union:
				result = this.VisitUnion((QilBinary)n);
				break;
			case QilNodeType.Intersection:
				result = this.VisitIntersection((QilBinary)n);
				break;
			case QilNodeType.Difference:
				result = this.VisitDifference((QilBinary)n);
				break;
			case QilNodeType.Average:
				result = this.VisitAverage((QilUnary)n);
				break;
			case QilNodeType.Sum:
				result = this.VisitSum((QilUnary)n);
				break;
			case QilNodeType.Minimum:
				result = this.VisitMinimum((QilUnary)n);
				break;
			case QilNodeType.Maximum:
				result = this.VisitMaximum((QilUnary)n);
				break;
			case QilNodeType.Negate:
				result = this.VisitNegate((QilUnary)n);
				break;
			case QilNodeType.Add:
				result = this.VisitAdd((QilBinary)n);
				break;
			case QilNodeType.Subtract:
				result = this.VisitSubtract((QilBinary)n);
				break;
			case QilNodeType.Multiply:
				result = this.VisitMultiply((QilBinary)n);
				break;
			case QilNodeType.Divide:
				result = this.VisitDivide((QilBinary)n);
				break;
			case QilNodeType.Modulo:
				result = this.VisitModulo((QilBinary)n);
				break;
			case QilNodeType.StrLength:
				result = this.VisitStrLength((QilUnary)n);
				break;
			case QilNodeType.StrConcat:
				result = this.VisitStrConcat((QilStrConcat)n);
				break;
			case QilNodeType.StrParseQName:
				result = this.VisitStrParseQName((QilBinary)n);
				break;
			case QilNodeType.Ne:
				result = this.VisitNe((QilBinary)n);
				break;
			case QilNodeType.Eq:
				result = this.VisitEq((QilBinary)n);
				break;
			case QilNodeType.Gt:
				result = this.VisitGt((QilBinary)n);
				break;
			case QilNodeType.Ge:
				result = this.VisitGe((QilBinary)n);
				break;
			case QilNodeType.Lt:
				result = this.VisitLt((QilBinary)n);
				break;
			case QilNodeType.Le:
				result = this.VisitLe((QilBinary)n);
				break;
			case QilNodeType.Is:
				result = this.VisitIs((QilBinary)n);
				break;
			case QilNodeType.After:
				result = this.VisitAfter((QilBinary)n);
				break;
			case QilNodeType.Before:
				result = this.VisitBefore((QilBinary)n);
				break;
			case QilNodeType.Loop:
				result = this.VisitLoop((QilLoop)n);
				break;
			case QilNodeType.Filter:
				result = this.VisitFilter((QilLoop)n);
				break;
			case QilNodeType.Sort:
				result = this.VisitSort((QilLoop)n);
				break;
			case QilNodeType.SortKey:
				result = this.VisitSortKey((QilSortKey)n);
				break;
			case QilNodeType.DocOrderDistinct:
				result = this.VisitDocOrderDistinct((QilUnary)n);
				break;
			case QilNodeType.Function:
				result = this.VisitFunction((QilFunction)n);
				break;
			case QilNodeType.Invoke:
				result = this.VisitInvoke((QilInvoke)n);
				break;
			case QilNodeType.Content:
				result = this.VisitContent((QilUnary)n);
				break;
			case QilNodeType.Attribute:
				result = this.VisitAttribute((QilBinary)n);
				break;
			case QilNodeType.Parent:
				result = this.VisitParent((QilUnary)n);
				break;
			case QilNodeType.Root:
				result = this.VisitRoot((QilUnary)n);
				break;
			case QilNodeType.XmlContext:
				result = this.VisitXmlContext(n);
				break;
			case QilNodeType.Descendant:
				result = this.VisitDescendant((QilUnary)n);
				break;
			case QilNodeType.DescendantOrSelf:
				result = this.VisitDescendantOrSelf((QilUnary)n);
				break;
			case QilNodeType.Ancestor:
				result = this.VisitAncestor((QilUnary)n);
				break;
			case QilNodeType.AncestorOrSelf:
				result = this.VisitAncestorOrSelf((QilUnary)n);
				break;
			case QilNodeType.Preceding:
				result = this.VisitPreceding((QilUnary)n);
				break;
			case QilNodeType.FollowingSibling:
				result = this.VisitFollowingSibling((QilUnary)n);
				break;
			case QilNodeType.PrecedingSibling:
				result = this.VisitPrecedingSibling((QilUnary)n);
				break;
			case QilNodeType.NodeRange:
				result = this.VisitNodeRange((QilBinary)n);
				break;
			case QilNodeType.Deref:
				result = this.VisitDeref((QilBinary)n);
				break;
			case QilNodeType.ElementCtor:
				result = this.VisitElementCtor((QilBinary)n);
				break;
			case QilNodeType.AttributeCtor:
				result = this.VisitAttributeCtor((QilBinary)n);
				break;
			case QilNodeType.CommentCtor:
				result = this.VisitCommentCtor((QilUnary)n);
				break;
			case QilNodeType.PICtor:
				result = this.VisitPICtor((QilBinary)n);
				break;
			case QilNodeType.TextCtor:
				result = this.VisitTextCtor((QilUnary)n);
				break;
			case QilNodeType.RawTextCtor:
				result = this.VisitRawTextCtor((QilUnary)n);
				break;
			case QilNodeType.DocumentCtor:
				result = this.VisitDocumentCtor((QilUnary)n);
				break;
			case QilNodeType.NamespaceDecl:
				result = this.VisitNamespaceDecl((QilBinary)n);
				break;
			case QilNodeType.RtfCtor:
				result = this.VisitRtfCtor((QilBinary)n);
				break;
			case QilNodeType.NameOf:
				result = this.VisitNameOf((QilUnary)n);
				break;
			case QilNodeType.LocalNameOf:
				result = this.VisitLocalNameOf((QilUnary)n);
				break;
			case QilNodeType.NamespaceUriOf:
				result = this.VisitNamespaceUriOf((QilUnary)n);
				break;
			case QilNodeType.PrefixOf:
				result = this.VisitPrefixOf((QilUnary)n);
				break;
			case QilNodeType.TypeAssert:
				result = this.VisitTypeAssert((QilTargetType)n);
				break;
			case QilNodeType.IsType:
				result = this.VisitIsType((QilTargetType)n);
				break;
			case QilNodeType.IsEmpty:
				result = this.VisitIsEmpty((QilUnary)n);
				break;
			case QilNodeType.XPathNodeValue:
				result = this.VisitXPathNodeValue((QilUnary)n);
				break;
			case QilNodeType.XPathFollowing:
				result = this.VisitXPathFollowing((QilUnary)n);
				break;
			case QilNodeType.XPathPreceding:
				result = this.VisitXPathPreceding((QilUnary)n);
				break;
			case QilNodeType.XPathNamespace:
				result = this.VisitXPathNamespace((QilUnary)n);
				break;
			case QilNodeType.XsltGenerateId:
				result = this.VisitXsltGenerateId((QilUnary)n);
				break;
			case QilNodeType.XsltInvokeLateBound:
				result = this.VisitXsltInvokeLateBound((QilInvokeLateBound)n);
				break;
			case QilNodeType.XsltInvokeEarlyBound:
				result = this.VisitXsltInvokeEarlyBound((QilInvokeEarlyBound)n);
				break;
			case QilNodeType.XsltCopy:
				result = this.VisitXsltCopy((QilBinary)n);
				break;
			case QilNodeType.XsltCopyOf:
				result = this.VisitXsltCopyOf((QilUnary)n);
				break;
			case QilNodeType.XsltConvert:
				result = this.VisitXsltConvert((QilTargetType)n);
				break;
			default:
				result = this.VisitUnknown(n);
				break;
			}
			return result;
		}

		// Token: 0x060036E0 RID: 14048 RVA: 0x0017B7AC File Offset: 0x0017A3AC
		protected virtual QilNode VisitReference(QilNode n)
		{
			if (n == null)
			{
				return this.VisitNull();
			}
			QilNodeType nodeType = n.NodeType;
			QilNode result;
			switch (nodeType)
			{
			case QilNodeType.For:
				result = this.VisitForReference((QilIterator)n);
				break;
			case QilNodeType.Let:
				result = this.VisitLetReference((QilIterator)n);
				break;
			case QilNodeType.Parameter:
				result = this.VisitParameterReference((QilParameter)n);
				break;
			default:
				if (nodeType != QilNodeType.Function)
				{
					result = this.VisitUnknown(n);
				}
				else
				{
					result = this.VisitFunctionReference((QilFunction)n);
				}
				break;
			}
			return result;
		}

		// Token: 0x060036E1 RID: 14049 RVA: 0x0007140A File Offset: 0x0007000A
		protected virtual QilNode VisitNull()
		{
			return null;
		}

		// Token: 0x060036E2 RID: 14050 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitQilExpression(QilExpression n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x060036E3 RID: 14051 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitFunctionList(QilList n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x060036E4 RID: 14052 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitGlobalVariableList(QilList n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x060036E5 RID: 14053 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitGlobalParameterList(QilList n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x060036E6 RID: 14054 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitActualParameterList(QilList n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x060036E7 RID: 14055 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitFormalParameterList(QilList n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x060036E8 RID: 14056 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitSortKeyList(QilList n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x060036E9 RID: 14057 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitBranchList(QilList n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x060036EA RID: 14058 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitOptimizeBarrier(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x060036EB RID: 14059 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitUnknown(QilNode n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x060036EC RID: 14060 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitDataSource(QilDataSource n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x060036ED RID: 14061 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitNop(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x060036EE RID: 14062 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitError(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x060036EF RID: 14063 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitWarning(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x060036F0 RID: 14064 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitFor(QilIterator n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x060036F1 RID: 14065 RVA: 0x00071083 File Offset: 0x0006FC83
		protected virtual QilNode VisitForReference(QilIterator n)
		{
			return n;
		}

		// Token: 0x060036F2 RID: 14066 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitLet(QilIterator n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x060036F3 RID: 14067 RVA: 0x00071083 File Offset: 0x0006FC83
		protected virtual QilNode VisitLetReference(QilIterator n)
		{
			return n;
		}

		// Token: 0x060036F4 RID: 14068 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitParameter(QilParameter n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x060036F5 RID: 14069 RVA: 0x00071083 File Offset: 0x0006FC83
		protected virtual QilNode VisitParameterReference(QilParameter n)
		{
			return n;
		}

		// Token: 0x060036F6 RID: 14070 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitPositionOf(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x060036F7 RID: 14071 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitTrue(QilNode n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x060036F8 RID: 14072 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitFalse(QilNode n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x060036F9 RID: 14073 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitLiteralString(QilLiteral n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x060036FA RID: 14074 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitLiteralInt32(QilLiteral n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x060036FB RID: 14075 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitLiteralInt64(QilLiteral n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x060036FC RID: 14076 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitLiteralDouble(QilLiteral n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x060036FD RID: 14077 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitLiteralDecimal(QilLiteral n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x060036FE RID: 14078 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitLiteralQName(QilName n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x060036FF RID: 14079 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitLiteralType(QilLiteral n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003700 RID: 14080 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitLiteralObject(QilLiteral n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003701 RID: 14081 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitAnd(QilBinary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003702 RID: 14082 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitOr(QilBinary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003703 RID: 14083 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitNot(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003704 RID: 14084 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitConditional(QilTernary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003705 RID: 14085 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitChoice(QilChoice n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003706 RID: 14086 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitLength(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003707 RID: 14087 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitSequence(QilList n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003708 RID: 14088 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitUnion(QilBinary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003709 RID: 14089 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitIntersection(QilBinary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x0600370A RID: 14090 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitDifference(QilBinary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x0600370B RID: 14091 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitAverage(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x0600370C RID: 14092 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitSum(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x0600370D RID: 14093 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitMinimum(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x0600370E RID: 14094 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitMaximum(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x0600370F RID: 14095 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitNegate(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003710 RID: 14096 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitAdd(QilBinary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003711 RID: 14097 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitSubtract(QilBinary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003712 RID: 14098 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitMultiply(QilBinary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003713 RID: 14099 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitDivide(QilBinary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003714 RID: 14100 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitModulo(QilBinary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003715 RID: 14101 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitStrLength(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003716 RID: 14102 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitStrConcat(QilStrConcat n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003717 RID: 14103 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitStrParseQName(QilBinary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003718 RID: 14104 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitNe(QilBinary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003719 RID: 14105 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitEq(QilBinary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x0600371A RID: 14106 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitGt(QilBinary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x0600371B RID: 14107 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitGe(QilBinary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x0600371C RID: 14108 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitLt(QilBinary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x0600371D RID: 14109 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitLe(QilBinary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x0600371E RID: 14110 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitIs(QilBinary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x0600371F RID: 14111 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitAfter(QilBinary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003720 RID: 14112 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitBefore(QilBinary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003721 RID: 14113 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitLoop(QilLoop n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003722 RID: 14114 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitFilter(QilLoop n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003723 RID: 14115 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitSort(QilLoop n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003724 RID: 14116 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitSortKey(QilSortKey n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003725 RID: 14117 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitDocOrderDistinct(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003726 RID: 14118 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitFunction(QilFunction n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003727 RID: 14119 RVA: 0x00071083 File Offset: 0x0006FC83
		protected virtual QilNode VisitFunctionReference(QilFunction n)
		{
			return n;
		}

		// Token: 0x06003728 RID: 14120 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitInvoke(QilInvoke n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003729 RID: 14121 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitContent(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x0600372A RID: 14122 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitAttribute(QilBinary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x0600372B RID: 14123 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitParent(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x0600372C RID: 14124 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitRoot(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x0600372D RID: 14125 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitXmlContext(QilNode n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x0600372E RID: 14126 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitDescendant(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x0600372F RID: 14127 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitDescendantOrSelf(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003730 RID: 14128 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitAncestor(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003731 RID: 14129 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitAncestorOrSelf(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003732 RID: 14130 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitPreceding(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003733 RID: 14131 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitFollowingSibling(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003734 RID: 14132 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitPrecedingSibling(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003735 RID: 14133 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitNodeRange(QilBinary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003736 RID: 14134 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitDeref(QilBinary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003737 RID: 14135 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitElementCtor(QilBinary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003738 RID: 14136 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitAttributeCtor(QilBinary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003739 RID: 14137 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitCommentCtor(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x0600373A RID: 14138 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitPICtor(QilBinary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x0600373B RID: 14139 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitTextCtor(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x0600373C RID: 14140 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitRawTextCtor(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x0600373D RID: 14141 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitDocumentCtor(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x0600373E RID: 14142 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitNamespaceDecl(QilBinary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x0600373F RID: 14143 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitRtfCtor(QilBinary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003740 RID: 14144 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitNameOf(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003741 RID: 14145 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitLocalNameOf(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003742 RID: 14146 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitNamespaceUriOf(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003743 RID: 14147 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitPrefixOf(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003744 RID: 14148 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitTypeAssert(QilTargetType n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003745 RID: 14149 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitIsType(QilTargetType n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003746 RID: 14150 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitIsEmpty(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003747 RID: 14151 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitXPathNodeValue(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003748 RID: 14152 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitXPathFollowing(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003749 RID: 14153 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitXPathPreceding(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x0600374A RID: 14154 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitXPathNamespace(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x0600374B RID: 14155 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitXsltGenerateId(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x0600374C RID: 14156 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitXsltInvokeLateBound(QilInvokeLateBound n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x0600374D RID: 14157 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitXsltInvokeEarlyBound(QilInvokeEarlyBound n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x0600374E RID: 14158 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitXsltCopy(QilBinary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x0600374F RID: 14159 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitXsltCopyOf(QilUnary n)
		{
			return this.VisitChildren(n);
		}

		// Token: 0x06003750 RID: 14160 RVA: 0x0017B82B File Offset: 0x0017A42B
		protected virtual QilNode VisitXsltConvert(QilTargetType n)
		{
			return this.VisitChildren(n);
		}
	}
}
