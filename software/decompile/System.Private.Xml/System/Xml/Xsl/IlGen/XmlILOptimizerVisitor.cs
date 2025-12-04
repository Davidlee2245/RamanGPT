using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Xml.Schema;
using System.Xml.Xsl.Qil;
using System.Xml.Xsl.Runtime;

namespace System.Xml.Xsl.IlGen
{
	// Token: 0x0200056B RID: 1387
	internal class XmlILOptimizerVisitor : QilPatternVisitor
	{
		// Token: 0x06003856 RID: 14422 RVA: 0x00180D84 File Offset: 0x0017F984
		private static QilPatternVisitor.QilPatterns CreatePatternsNoOpt()
		{
			QilPatternVisitor.QilPatterns qilPatterns = new QilPatternVisitor.QilPatterns(141, false);
			qilPatterns.Add(104);
			qilPatterns.Add(88);
			qilPatterns.Add(97);
			qilPatterns.Add(71);
			qilPatterns.Add(70);
			qilPatterns.Add(58);
			qilPatterns.Add(96);
			qilPatterns.Add(79);
			qilPatterns.Add(78);
			qilPatterns.Add(91);
			qilPatterns.Add(93);
			qilPatterns.Add(134);
			qilPatterns.Add(118);
			qilPatterns.Add(112);
			qilPatterns.Add(41);
			qilPatterns.Add(48);
			qilPatterns.Add(15);
			qilPatterns.Add(8);
			qilPatterns.Add(23);
			qilPatterns.Add(24);
			qilPatterns.Add(7);
			qilPatterns.Add(18);
			return qilPatterns;
		}

		// Token: 0x06003857 RID: 14423 RVA: 0x00180E50 File Offset: 0x0017FA50
		public XmlILOptimizerVisitor(QilExpression qil, bool optimize) : base(optimize ? XmlILOptimizerVisitor.s_patternsOpt : XmlILOptimizerVisitor.s_patternsNoOpt, qil.Factory)
		{
			this._qil = qil;
			this._elemAnalyzer = new XmlILElementAnalyzer(qil.Factory);
			this._contentAnalyzer = new XmlILStateAnalyzer(qil.Factory);
			this._nmspAnalyzer = new XmlILNamespaceAnalyzer();
		}

		// Token: 0x06003858 RID: 14424 RVA: 0x00180EC4 File Offset: 0x0017FAC4
		public QilExpression Optimize()
		{
			QilExpression qilExpression = (QilExpression)this.Visit(this._qil);
			if (this[XmlILOptimization.TailCall])
			{
				TailCallAnalyzer.Analyze(qilExpression);
			}
			return qilExpression;
		}

		// Token: 0x06003859 RID: 14425 RVA: 0x00180EF4 File Offset: 0x0017FAF4
		protected override QilNode Visit(QilNode nd)
		{
			if (nd != null && this[XmlILOptimization.EliminateNamespaceDecl])
			{
				QilNodeType nodeType = nd.NodeType;
				if (nodeType != QilNodeType.QilExpression)
				{
					if (nodeType != QilNodeType.ElementCtor)
					{
						if (nodeType == QilNodeType.DocumentCtor)
						{
							this._nmspAnalyzer.Analyze(nd, true);
						}
					}
					else if (!XmlILConstructInfo.Read(nd).IsNamespaceInScope)
					{
						this._nmspAnalyzer.Analyze(nd, false);
					}
				}
				else
				{
					this._nmspAnalyzer.Analyze(((QilExpression)nd).Root, true);
				}
			}
			return base.Visit(nd);
		}

		// Token: 0x0600385A RID: 14426 RVA: 0x00180F70 File Offset: 0x0017FB70
		protected override QilNode VisitReference(QilNode oldNode)
		{
			QilNode qilNode = this._subs.FindReplacement(oldNode);
			if (qilNode == null)
			{
				qilNode = oldNode;
			}
			if (this[XmlILOptimization.EliminateLiteralVariables] && qilNode != null && (qilNode.NodeType == QilNodeType.Let || qilNode.NodeType == QilNodeType.For))
			{
				QilNode binding = ((QilIterator)oldNode).Binding;
				if (this.IsLiteral(binding))
				{
					return this.Replace(XmlILOptimization.EliminateLiteralVariables, qilNode, binding.ShallowClone(this.f));
				}
			}
			if (this[XmlILOptimization.EliminateUnusedGlobals] && this.IsGlobalValue(qilNode))
			{
				OptimizerPatterns.Write(qilNode).AddPattern(OptimizerPatternName.IsReferenced);
			}
			return base.VisitReference(qilNode);
		}

		// Token: 0x0600385B RID: 14427 RVA: 0x00181000 File Offset: 0x0017FC00
		protected bool AllowReplace(XmlILOptimization pattern, QilNode original)
		{
			return base.AllowReplace((int)pattern, original);
		}

		// Token: 0x0600385C RID: 14428 RVA: 0x0018100A File Offset: 0x0017FC0A
		protected QilNode Replace(XmlILOptimization pattern, QilNode original, QilNode replacement)
		{
			return base.Replace((int)pattern, original, replacement);
		}

		// Token: 0x0600385D RID: 14429 RVA: 0x00181018 File Offset: 0x0017FC18
		[return: NotNullIfNotNull("node")]
		protected override QilNode NoReplace(QilNode node)
		{
			if (node != null)
			{
				QilNodeType nodeType = node.NodeType;
				if (nodeType <= QilNodeType.Invoke)
				{
					if (nodeType - QilNodeType.Error > 1)
					{
						if (nodeType != QilNodeType.Invoke)
						{
							goto IL_66;
						}
						if (!((QilInvoke)node).Function.MaybeSideEffects)
						{
							goto IL_66;
						}
					}
				}
				else if (nodeType != QilNodeType.XsltInvokeLateBound)
				{
					if (nodeType != QilNodeType.XsltInvokeEarlyBound)
					{
						goto IL_66;
					}
					if (((QilInvokeEarlyBound)node).Name.NamespaceUri.Length == 0)
					{
						goto IL_66;
					}
				}
				IL_2C:
				OptimizerPatterns.Write(node).AddPattern(OptimizerPatternName.MaybeSideEffects);
				return node;
				IL_66:
				for (int i = 0; i < node.Count; i++)
				{
					if (node[i] != null && OptimizerPatterns.Read(node[i]).MatchesPattern(OptimizerPatternName.MaybeSideEffects))
					{
						goto IL_2C;
					}
				}
			}
			return node;
		}

		// Token: 0x0600385E RID: 14430 RVA: 0x001810BB File Offset: 0x0017FCBB
		protected override void RecalculateType(QilNode node, XmlQueryType oldType)
		{
			if (node.NodeType != QilNodeType.Let || !this._qil.GlobalVariableList.Contains(node))
			{
				base.RecalculateType(node, oldType);
			}
		}

		// Token: 0x0600385F RID: 14431 RVA: 0x001810E4 File Offset: 0x0017FCE4
		protected override QilNode VisitQilExpression(QilExpression local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.EliminateUnusedGlobals] && this.AllowReplace(XmlILOptimization.EliminateUnusedGlobals, local0))
			{
				XmlILOptimizerVisitor.EliminateUnusedGlobals(local0.GlobalVariableList);
				XmlILOptimizerVisitor.EliminateUnusedGlobals(local0.GlobalParameterList);
				XmlILOptimizerVisitor.EliminateUnusedGlobals(local0.FunctionList);
			}
			if (this[XmlILOptimization.AnnotateConstruction] && this.AllowReplace(XmlILOptimization.AnnotateConstruction, local0))
			{
				foreach (QilNode qilNode2 in local0.FunctionList)
				{
					QilFunction qilFunction = (QilFunction)qilNode2;
					if (this.IsConstructedExpression(qilFunction.Definition))
					{
						qilFunction.Definition = this._contentAnalyzer.Analyze(qilFunction, qilFunction.Definition);
					}
				}
				local0.Root = this._contentAnalyzer.Analyze(null, local0.Root);
				XmlILConstructInfo.Write(local0.Root).PushToWriterLast = true;
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003860 RID: 14432 RVA: 0x001811DC File Offset: 0x0017FDDC
		protected override QilNode VisitOptimizeBarrier(QilUnary local0)
		{
			QilNode ndSrc = local0[0];
			if (this[XmlILOptimization.AnnotateBarrier] && this.AllowReplace(XmlILOptimization.AnnotateBarrier, local0))
			{
				OptimizerPatterns.Inherit(ndSrc, local0, OptimizerPatternName.IsDocOrderDistinct);
				OptimizerPatterns.Inherit(ndSrc, local0, OptimizerPatternName.SameDepth);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003861 RID: 14433 RVA: 0x0018121C File Offset: 0x0017FE1C
		protected override QilNode VisitDataSource(QilDataSource local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.FoldNone] && qilNode2.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode2)));
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003862 RID: 14434 RVA: 0x001812BC File Offset: 0x0017FEBC
		protected override QilNode VisitNop(QilUnary local0)
		{
			QilNode replacement = local0[0];
			if (this[XmlILOptimization.EliminateNop] && this.AllowReplace(XmlILOptimization.EliminateNop, local0))
			{
				return this.Replace(XmlILOptimization.EliminateNop, local0, replacement);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003863 RID: 14435 RVA: 0x001812F8 File Offset: 0x0017FEF8
		protected override QilNode VisitError(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003864 RID: 14436 RVA: 0x001812F8 File Offset: 0x0017FEF8
		protected override QilNode VisitWarning(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003865 RID: 14437 RVA: 0x00181354 File Offset: 0x0017FF54
		protected override QilNode VisitLet(QilIterator local0)
		{
			QilNode ndSrc = local0[0];
			if (local0.XmlType.IsSingleton && !this.IsGlobalVariable(local0) && this[XmlILOptimization.NormalizeSingletonLet] && this.AllowReplace(XmlILOptimization.NormalizeSingletonLet, local0))
			{
				local0.NodeType = QilNodeType.For;
				this.VisitFor(local0);
			}
			if (this[XmlILOptimization.AnnotateLet] && this.AllowReplace(XmlILOptimization.AnnotateLet, local0))
			{
				OptimizerPatterns.Inherit(ndSrc, local0, OptimizerPatternName.Step);
				OptimizerPatterns.Inherit(ndSrc, local0, OptimizerPatternName.IsDocOrderDistinct);
				OptimizerPatterns.Inherit(ndSrc, local0, OptimizerPatternName.SameDepth);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003866 RID: 14438 RVA: 0x001813E0 File Offset: 0x0017FFE0
		protected override QilNode VisitPositionOf(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.EliminatePositionOf] && qilNode.NodeType != QilNodeType.For && this.AllowReplace(XmlILOptimization.EliminatePositionOf, local0))
			{
				return this.Replace(XmlILOptimization.EliminatePositionOf, local0, this.VisitLiteralInt32(this.f.LiteralInt32(1)));
			}
			if (this[XmlILOptimization.EliminatePositionOf] && qilNode.NodeType == QilNodeType.For)
			{
				QilNode qilNode2 = qilNode[0];
				if (qilNode2.XmlType.IsSingleton && this.AllowReplace(XmlILOptimization.EliminatePositionOf, local0))
				{
					return this.Replace(XmlILOptimization.EliminatePositionOf, local0, this.VisitLiteralInt32(this.f.LiteralInt32(1)));
				}
			}
			if (this[XmlILOptimization.AnnotatePositionalIterator] && this.AllowReplace(XmlILOptimization.AnnotatePositionalIterator, local0))
			{
				OptimizerPatterns.Write(qilNode).AddPattern(OptimizerPatternName.IsPositional);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003867 RID: 14439 RVA: 0x001814A8 File Offset: 0x001800A8
		protected override QilNode VisitAnd(QilBinary local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.FoldNone] && qilNode2.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode2)));
			}
			if (this[XmlILOptimization.EliminateAnd] && qilNode.NodeType == QilNodeType.True && this.AllowReplace(XmlILOptimization.EliminateAnd, local0))
			{
				return this.Replace(XmlILOptimization.EliminateAnd, local0, qilNode2);
			}
			if (this[XmlILOptimization.EliminateAnd] && qilNode.NodeType == QilNodeType.False && this.AllowReplace(XmlILOptimization.EliminateAnd, local0))
			{
				return this.Replace(XmlILOptimization.EliminateAnd, local0, qilNode);
			}
			if (this[XmlILOptimization.EliminateAnd] && qilNode2.NodeType == QilNodeType.True && this.AllowReplace(XmlILOptimization.EliminateAnd, local0))
			{
				return this.Replace(XmlILOptimization.EliminateAnd, local0, qilNode);
			}
			if (this[XmlILOptimization.EliminateAnd] && qilNode2.NodeType == QilNodeType.False && this.AllowReplace(XmlILOptimization.EliminateAnd, local0))
			{
				return this.Replace(XmlILOptimization.EliminateAnd, local0, qilNode2);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003868 RID: 14440 RVA: 0x001815F0 File Offset: 0x001801F0
		protected override QilNode VisitOr(QilBinary local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.FoldNone] && qilNode2.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode2)));
			}
			if (this[XmlILOptimization.EliminateOr] && qilNode.NodeType == QilNodeType.True && this.AllowReplace(XmlILOptimization.EliminateOr, local0))
			{
				return this.Replace(XmlILOptimization.EliminateOr, local0, qilNode);
			}
			if (this[XmlILOptimization.EliminateOr] && qilNode.NodeType == QilNodeType.False && this.AllowReplace(XmlILOptimization.EliminateOr, local0))
			{
				return this.Replace(XmlILOptimization.EliminateOr, local0, qilNode2);
			}
			if (this[XmlILOptimization.EliminateOr] && qilNode2.NodeType == QilNodeType.True && this.AllowReplace(XmlILOptimization.EliminateOr, local0))
			{
				return this.Replace(XmlILOptimization.EliminateOr, local0, qilNode2);
			}
			if (this[XmlILOptimization.EliminateOr] && qilNode2.NodeType == QilNodeType.False && this.AllowReplace(XmlILOptimization.EliminateOr, local0))
			{
				return this.Replace(XmlILOptimization.EliminateOr, local0, qilNode);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003869 RID: 14441 RVA: 0x00181738 File Offset: 0x00180338
		protected override QilNode VisitNot(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.EliminateNot] && qilNode.NodeType == QilNodeType.True && this.AllowReplace(XmlILOptimization.EliminateNot, local0))
			{
				return this.Replace(XmlILOptimization.EliminateNot, local0, this.VisitFalse(this.f.False()));
			}
			if (this[XmlILOptimization.EliminateNot] && qilNode.NodeType == QilNodeType.False && this.AllowReplace(XmlILOptimization.EliminateNot, local0))
			{
				return this.Replace(XmlILOptimization.EliminateNot, local0, this.VisitTrue(this.f.True()));
			}
			return this.NoReplace(local0);
		}

		// Token: 0x0600386A RID: 14442 RVA: 0x00181808 File Offset: 0x00180408
		protected override QilNode VisitConditional(QilTernary local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			QilNode qilNode3 = local0[2];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.EliminateConditional] && qilNode.NodeType == QilNodeType.True && this.AllowReplace(XmlILOptimization.EliminateConditional, local0))
			{
				return this.Replace(XmlILOptimization.EliminateConditional, local0, qilNode2);
			}
			if (this[XmlILOptimization.EliminateConditional] && qilNode.NodeType == QilNodeType.False && this.AllowReplace(XmlILOptimization.EliminateConditional, local0))
			{
				return this.Replace(XmlILOptimization.EliminateConditional, local0, qilNode3);
			}
			if (this[XmlILOptimization.EliminateConditional] && qilNode2.NodeType == QilNodeType.True && qilNode3.NodeType == QilNodeType.False && this.AllowReplace(XmlILOptimization.EliminateConditional, local0))
			{
				return this.Replace(XmlILOptimization.EliminateConditional, local0, qilNode);
			}
			if (this[XmlILOptimization.EliminateConditional] && qilNode2.NodeType == QilNodeType.False && qilNode3.NodeType == QilNodeType.True && this.AllowReplace(XmlILOptimization.EliminateConditional, local0))
			{
				return this.Replace(XmlILOptimization.EliminateConditional, local0, this.VisitNot(this.f.Not(qilNode)));
			}
			if (this[XmlILOptimization.FoldConditionalNot] && qilNode.NodeType == QilNodeType.Not)
			{
				QilNode left = qilNode[0];
				if (this.AllowReplace(XmlILOptimization.FoldConditionalNot, local0))
				{
					return this.Replace(XmlILOptimization.FoldConditionalNot, local0, this.VisitConditional(this.f.Conditional(left, qilNode3, qilNode2)));
				}
			}
			if (this[XmlILOptimization.NormalizeConditionalText] && qilNode2.NodeType == QilNodeType.TextCtor)
			{
				QilNode center = qilNode2[0];
				if (qilNode3.NodeType == QilNodeType.TextCtor)
				{
					QilNode right = qilNode3[0];
					if (this.AllowReplace(XmlILOptimization.NormalizeConditionalText, local0))
					{
						return this.Replace(XmlILOptimization.NormalizeConditionalText, local0, this.VisitTextCtor(this.f.TextCtor(this.VisitConditional(this.f.Conditional(qilNode, center, right)))));
					}
				}
			}
			return this.NoReplace(local0);
		}

		// Token: 0x0600386B RID: 14443 RVA: 0x001819F0 File Offset: 0x001805F0
		protected override QilNode VisitChoice(QilChoice local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.AnnotateConstruction] && this.AllowReplace(XmlILOptimization.AnnotateConstruction, local0))
			{
				this._contentAnalyzer.Analyze(local0, null);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x0600386C RID: 14444 RVA: 0x00181A38 File Offset: 0x00180638
		protected override QilNode VisitLength(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.EliminateLength] && qilNode.NodeType == QilNodeType.Sequence && qilNode.Count == 0 && this.AllowReplace(XmlILOptimization.EliminateLength, local0))
			{
				return this.Replace(XmlILOptimization.EliminateLength, local0, this.VisitLiteralInt32(this.f.LiteralInt32(0)));
			}
			if (this[XmlILOptimization.EliminateLength] && qilNode.XmlType.IsSingleton && !OptimizerPatterns.Read(qilNode).MatchesPattern(OptimizerPatternName.MaybeSideEffects) && this.AllowReplace(XmlILOptimization.EliminateLength, local0))
			{
				return this.Replace(XmlILOptimization.EliminateLength, local0, this.VisitLiteralInt32(this.f.LiteralInt32(1)));
			}
			if (this[XmlILOptimization.IntroducePrecedingDod] && !this.IsDocOrderDistinct(qilNode) && (this.IsStepPattern(qilNode, QilNodeType.XPathPreceding) || this.IsStepPattern(qilNode, QilNodeType.PrecedingSibling)) && this.AllowReplace(XmlILOptimization.IntroducePrecedingDod, local0))
			{
				return this.Replace(XmlILOptimization.IntroducePrecedingDod, local0, this.VisitLength(this.f.Length(this.VisitDocOrderDistinct(this.f.DocOrderDistinct(qilNode)))));
			}
			return this.NoReplace(local0);
		}

		// Token: 0x0600386D RID: 14445 RVA: 0x00181B84 File Offset: 0x00180784
		protected override QilNode VisitSequence(QilList local0)
		{
			if (local0.Count == 1 && this[XmlILOptimization.EliminateSequence] && this.AllowReplace(XmlILOptimization.EliminateSequence, local0))
			{
				return this.Replace(XmlILOptimization.EliminateSequence, local0, local0[0]);
			}
			if (this.HasNestedSequence(local0) && this[XmlILOptimization.NormalizeNestedSequences] && this.AllowReplace(XmlILOptimization.NormalizeNestedSequences, local0))
			{
				QilNode qilNode = this.VisitSequence(this.f.Sequence());
				foreach (QilNode qilNode2 in local0)
				{
					if (qilNode2.NodeType == QilNodeType.Sequence)
					{
						qilNode.Add(qilNode2);
					}
					else
					{
						qilNode.Add(qilNode2);
					}
				}
				qilNode = this.VisitSequence((QilList)qilNode);
				return this.Replace(XmlILOptimization.NormalizeNestedSequences, local0, qilNode);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x0600386E RID: 14446 RVA: 0x00181C6C File Offset: 0x0018086C
		protected override QilNode VisitUnion(QilBinary local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.FoldNone] && qilNode2.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode2)));
			}
			if (this[XmlILOptimization.EliminateUnion] && qilNode2 == qilNode && this.AllowReplace(XmlILOptimization.EliminateUnion, local0))
			{
				return this.Replace(XmlILOptimization.EliminateUnion, local0, this.VisitDocOrderDistinct(this.f.DocOrderDistinct(qilNode)));
			}
			if (this[XmlILOptimization.EliminateUnion] && qilNode.NodeType == QilNodeType.Sequence && qilNode.Count == 0 && this.AllowReplace(XmlILOptimization.EliminateUnion, local0))
			{
				return this.Replace(XmlILOptimization.EliminateUnion, local0, this.VisitDocOrderDistinct(this.f.DocOrderDistinct(qilNode2)));
			}
			if (this[XmlILOptimization.EliminateUnion] && qilNode2.NodeType == QilNodeType.Sequence && qilNode2.Count == 0 && this.AllowReplace(XmlILOptimization.EliminateUnion, local0))
			{
				return this.Replace(XmlILOptimization.EliminateUnion, local0, this.VisitDocOrderDistinct(this.f.DocOrderDistinct(qilNode)));
			}
			if (this[XmlILOptimization.EliminateUnion] && qilNode.NodeType == QilNodeType.XmlContext && qilNode2.NodeType == QilNodeType.XmlContext && this.AllowReplace(XmlILOptimization.EliminateUnion, local0))
			{
				return this.Replace(XmlILOptimization.EliminateUnion, local0, qilNode);
			}
			if (this[XmlILOptimization.NormalizeUnion] && (!this.IsDocOrderDistinct(qilNode) || !this.IsDocOrderDistinct(qilNode2)) && this.AllowReplace(XmlILOptimization.NormalizeUnion, local0))
			{
				return this.Replace(XmlILOptimization.NormalizeUnion, local0, this.VisitUnion(this.f.Union(this.VisitDocOrderDistinct(this.f.DocOrderDistinct(qilNode)), this.VisitDocOrderDistinct(this.f.DocOrderDistinct(qilNode2)))));
			}
			if (this[XmlILOptimization.AnnotateUnion] && this.AllowReplace(XmlILOptimization.AnnotateUnion, local0))
			{
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.IsDocOrderDistinct);
			}
			if (this[XmlILOptimization.AnnotateUnionContent] && (this.IsStepPattern(qilNode, QilNodeType.Content) || this.IsStepPattern(qilNode, QilNodeType.Union)) && (this.IsStepPattern(qilNode2, QilNodeType.Content) || this.IsStepPattern(qilNode2, QilNodeType.Union)) && OptimizerPatterns.Read(qilNode).GetArgument(OptimizerPatternArgument.StepInput) == OptimizerPatterns.Read(qilNode2).GetArgument(OptimizerPatternArgument.StepInput) && this.AllowReplace(XmlILOptimization.AnnotateUnionContent, local0))
			{
				this.AddStepPattern(local0, (QilNode)OptimizerPatterns.Read(qilNode).GetArgument(OptimizerPatternArgument.StepInput));
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.SameDepth);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x0600386F RID: 14447 RVA: 0x00181F0C File Offset: 0x00180B0C
		protected override QilNode VisitIntersection(QilBinary local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.FoldNone] && qilNode2.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode2)));
			}
			if (this[XmlILOptimization.EliminateIntersection] && qilNode2 == qilNode && this.AllowReplace(XmlILOptimization.EliminateIntersection, local0))
			{
				return this.Replace(XmlILOptimization.EliminateIntersection, local0, this.VisitDocOrderDistinct(this.f.DocOrderDistinct(qilNode)));
			}
			if (this[XmlILOptimization.EliminateIntersection] && qilNode.NodeType == QilNodeType.Sequence && qilNode.Count == 0 && this.AllowReplace(XmlILOptimization.EliminateIntersection, local0))
			{
				return this.Replace(XmlILOptimization.EliminateIntersection, local0, qilNode);
			}
			if (this[XmlILOptimization.EliminateIntersection] && qilNode2.NodeType == QilNodeType.Sequence && qilNode2.Count == 0 && this.AllowReplace(XmlILOptimization.EliminateIntersection, local0))
			{
				return this.Replace(XmlILOptimization.EliminateIntersection, local0, qilNode2);
			}
			if (this[XmlILOptimization.EliminateIntersection] && qilNode.NodeType == QilNodeType.XmlContext && qilNode2.NodeType == QilNodeType.XmlContext && this.AllowReplace(XmlILOptimization.EliminateIntersection, local0))
			{
				return this.Replace(XmlILOptimization.EliminateIntersection, local0, qilNode);
			}
			if (this[XmlILOptimization.NormalizeIntersect] && (!this.IsDocOrderDistinct(qilNode) || !this.IsDocOrderDistinct(qilNode2)) && this.AllowReplace(XmlILOptimization.NormalizeIntersect, local0))
			{
				return this.Replace(XmlILOptimization.NormalizeIntersect, local0, this.VisitIntersection(this.f.Intersection(this.VisitDocOrderDistinct(this.f.DocOrderDistinct(qilNode)), this.VisitDocOrderDistinct(this.f.DocOrderDistinct(qilNode2)))));
			}
			if (this[XmlILOptimization.AnnotateIntersect] && this.AllowReplace(XmlILOptimization.AnnotateIntersect, local0))
			{
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.IsDocOrderDistinct);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003870 RID: 14448 RVA: 0x00182100 File Offset: 0x00180D00
		protected override QilNode VisitDifference(QilBinary local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.FoldNone] && qilNode2.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode2)));
			}
			if (this[XmlILOptimization.EliminateDifference] && qilNode.NodeType == QilNodeType.Sequence && qilNode.Count == 0 && this.AllowReplace(XmlILOptimization.EliminateDifference, local0))
			{
				return this.Replace(XmlILOptimization.EliminateDifference, local0, qilNode);
			}
			if (this[XmlILOptimization.EliminateDifference] && qilNode2.NodeType == QilNodeType.Sequence && qilNode2.Count == 0 && this.AllowReplace(XmlILOptimization.EliminateDifference, local0))
			{
				return this.Replace(XmlILOptimization.EliminateDifference, local0, this.VisitDocOrderDistinct(this.f.DocOrderDistinct(qilNode)));
			}
			if (this[XmlILOptimization.EliminateDifference] && qilNode2 == qilNode && this.AllowReplace(XmlILOptimization.EliminateDifference, local0))
			{
				return this.Replace(XmlILOptimization.EliminateDifference, local0, this.VisitSequence(this.f.Sequence()));
			}
			if (this[XmlILOptimization.EliminateDifference] && qilNode.NodeType == QilNodeType.XmlContext && qilNode2.NodeType == QilNodeType.XmlContext && this.AllowReplace(XmlILOptimization.EliminateDifference, local0))
			{
				return this.Replace(XmlILOptimization.EliminateDifference, local0, this.VisitSequence(this.f.Sequence()));
			}
			if (this[XmlILOptimization.NormalizeDifference] && (!this.IsDocOrderDistinct(qilNode) || !this.IsDocOrderDistinct(qilNode2)) && this.AllowReplace(XmlILOptimization.NormalizeDifference, local0))
			{
				return this.Replace(XmlILOptimization.NormalizeDifference, local0, this.VisitDifference(this.f.Difference(this.VisitDocOrderDistinct(this.f.DocOrderDistinct(qilNode)), this.VisitDocOrderDistinct(this.f.DocOrderDistinct(qilNode2)))));
			}
			if (this[XmlILOptimization.AnnotateDifference] && this.AllowReplace(XmlILOptimization.AnnotateDifference, local0))
			{
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.IsDocOrderDistinct);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003871 RID: 14449 RVA: 0x00182314 File Offset: 0x00180F14
		protected override QilNode VisitAverage(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.EliminateAverage] && qilNode.XmlType.Cardinality == XmlQueryCardinality.Zero && this.AllowReplace(XmlILOptimization.EliminateAverage, local0))
			{
				return this.Replace(XmlILOptimization.EliminateAverage, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003872 RID: 14450 RVA: 0x001823B8 File Offset: 0x00180FB8
		protected override QilNode VisitSum(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.EliminateSum] && qilNode.XmlType.Cardinality == XmlQueryCardinality.Zero && this.AllowReplace(XmlILOptimization.EliminateSum, local0))
			{
				return this.Replace(XmlILOptimization.EliminateSum, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003873 RID: 14451 RVA: 0x0018245C File Offset: 0x0018105C
		protected override QilNode VisitMinimum(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.EliminateMinimum] && qilNode.XmlType.Cardinality == XmlQueryCardinality.Zero && this.AllowReplace(XmlILOptimization.EliminateMinimum, local0))
			{
				return this.Replace(XmlILOptimization.EliminateMinimum, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003874 RID: 14452 RVA: 0x00182500 File Offset: 0x00181100
		protected override QilNode VisitMaximum(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.EliminateMaximum] && qilNode.XmlType.Cardinality == XmlQueryCardinality.Zero && this.AllowReplace(XmlILOptimization.EliminateMaximum, local0))
			{
				return this.Replace(XmlILOptimization.EliminateMaximum, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003875 RID: 14453 RVA: 0x001825A4 File Offset: 0x001811A4
		protected override QilNode VisitNegate(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.EliminateNegate] && qilNode.NodeType == QilNodeType.LiteralDecimal)
			{
				decimal d = (decimal)((QilLiteral)qilNode).Value;
				if (this.AllowReplace(XmlILOptimization.EliminateNegate, local0))
				{
					return this.Replace(XmlILOptimization.EliminateNegate, local0, this.VisitLiteralDecimal(this.f.LiteralDecimal(-d)));
				}
			}
			if (this[XmlILOptimization.EliminateNegate] && qilNode.NodeType == QilNodeType.LiteralDouble)
			{
				double num = (double)((QilLiteral)qilNode).Value;
				if (this.AllowReplace(XmlILOptimization.EliminateNegate, local0))
				{
					return this.Replace(XmlILOptimization.EliminateNegate, local0, this.VisitLiteralDouble(this.f.LiteralDouble(-num)));
				}
			}
			if (this[XmlILOptimization.EliminateNegate] && qilNode.NodeType == QilNodeType.LiteralInt32)
			{
				int num2 = (int)((QilLiteral)qilNode).Value;
				if (this.AllowReplace(XmlILOptimization.EliminateNegate, local0))
				{
					return this.Replace(XmlILOptimization.EliminateNegate, local0, this.VisitLiteralInt32(this.f.LiteralInt32(-num2)));
				}
			}
			if (this[XmlILOptimization.EliminateNegate] && qilNode.NodeType == QilNodeType.LiteralInt64)
			{
				long num3 = (long)((QilLiteral)qilNode).Value;
				if (this.AllowReplace(XmlILOptimization.EliminateNegate, local0))
				{
					return this.Replace(XmlILOptimization.EliminateNegate, local0, this.VisitLiteralInt64(this.f.LiteralInt64(-num3)));
				}
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003876 RID: 14454 RVA: 0x00182738 File Offset: 0x00181338
		protected override QilNode VisitAdd(QilBinary local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.FoldNone] && qilNode2.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode2)));
			}
			if (this[XmlILOptimization.EliminateAdd] && this.IsLiteral(qilNode) && this.IsLiteral(qilNode2) && this.CanFoldArithmetic(QilNodeType.Add, (QilLiteral)qilNode, (QilLiteral)qilNode2) && this.AllowReplace(XmlILOptimization.EliminateAdd, local0))
			{
				return this.Replace(XmlILOptimization.EliminateAdd, local0, this.FoldArithmetic(QilNodeType.Add, (QilLiteral)qilNode, (QilLiteral)qilNode2));
			}
			if (this[XmlILOptimization.NormalizeAddLiteral] && this.IsLiteral(qilNode) && !this.IsLiteral(qilNode2) && this.AllowReplace(XmlILOptimization.NormalizeAddLiteral, local0))
			{
				return this.Replace(XmlILOptimization.NormalizeAddLiteral, local0, this.VisitAdd(this.f.Add(qilNode2, qilNode)));
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003877 RID: 14455 RVA: 0x00182878 File Offset: 0x00181478
		protected override QilNode VisitSubtract(QilBinary local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.FoldNone] && qilNode2.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode2)));
			}
			if (this[XmlILOptimization.EliminateSubtract] && this.IsLiteral(qilNode) && this.IsLiteral(qilNode2) && this.CanFoldArithmetic(QilNodeType.Subtract, (QilLiteral)qilNode, (QilLiteral)qilNode2) && this.AllowReplace(XmlILOptimization.EliminateSubtract, local0))
			{
				return this.Replace(XmlILOptimization.EliminateSubtract, local0, this.FoldArithmetic(QilNodeType.Subtract, (QilLiteral)qilNode, (QilLiteral)qilNode2));
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003878 RID: 14456 RVA: 0x00182974 File Offset: 0x00181574
		protected override QilNode VisitMultiply(QilBinary local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.FoldNone] && qilNode2.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode2)));
			}
			if (this[XmlILOptimization.EliminateMultiply] && this.IsLiteral(qilNode) && this.IsLiteral(qilNode2) && this.CanFoldArithmetic(QilNodeType.Multiply, (QilLiteral)qilNode, (QilLiteral)qilNode2) && this.AllowReplace(XmlILOptimization.EliminateMultiply, local0))
			{
				return this.Replace(XmlILOptimization.EliminateMultiply, local0, this.FoldArithmetic(QilNodeType.Multiply, (QilLiteral)qilNode, (QilLiteral)qilNode2));
			}
			if (this[XmlILOptimization.NormalizeMultiplyLiteral] && this.IsLiteral(qilNode) && !this.IsLiteral(qilNode2) && this.AllowReplace(XmlILOptimization.NormalizeMultiplyLiteral, local0))
			{
				return this.Replace(XmlILOptimization.NormalizeMultiplyLiteral, local0, this.VisitMultiply(this.f.Multiply(qilNode2, qilNode)));
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003879 RID: 14457 RVA: 0x00182ABC File Offset: 0x001816BC
		protected override QilNode VisitDivide(QilBinary local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.FoldNone] && qilNode2.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode2)));
			}
			if (this[XmlILOptimization.EliminateDivide] && this.IsLiteral(qilNode) && this.IsLiteral(qilNode2) && this.CanFoldArithmetic(QilNodeType.Divide, (QilLiteral)qilNode, (QilLiteral)qilNode2) && this.AllowReplace(XmlILOptimization.EliminateDivide, local0))
			{
				return this.Replace(XmlILOptimization.EliminateDivide, local0, this.FoldArithmetic(QilNodeType.Divide, (QilLiteral)qilNode, (QilLiteral)qilNode2));
			}
			return this.NoReplace(local0);
		}

		// Token: 0x0600387A RID: 14458 RVA: 0x00182BB8 File Offset: 0x001817B8
		protected override QilNode VisitModulo(QilBinary local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.FoldNone] && qilNode2.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode2)));
			}
			if (this[XmlILOptimization.EliminateModulo] && this.IsLiteral(qilNode) && this.IsLiteral(qilNode2) && this.CanFoldArithmetic(QilNodeType.Modulo, (QilLiteral)qilNode, (QilLiteral)qilNode2) && this.AllowReplace(XmlILOptimization.EliminateModulo, local0))
			{
				return this.Replace(XmlILOptimization.EliminateModulo, local0, this.FoldArithmetic(QilNodeType.Modulo, (QilLiteral)qilNode, (QilLiteral)qilNode2));
			}
			return this.NoReplace(local0);
		}

		// Token: 0x0600387B RID: 14459 RVA: 0x00182CB4 File Offset: 0x001818B4
		protected override QilNode VisitStrLength(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.EliminateStrLength] && qilNode.NodeType == QilNodeType.LiteralString)
			{
				string text = (string)((QilLiteral)qilNode).Value;
				if (this.AllowReplace(XmlILOptimization.EliminateStrLength, local0))
				{
					return this.Replace(XmlILOptimization.EliminateStrLength, local0, this.VisitLiteralInt32(this.f.LiteralInt32(text.Length)));
				}
			}
			return this.NoReplace(local0);
		}

		// Token: 0x0600387C RID: 14460 RVA: 0x00182D60 File Offset: 0x00181960
		protected override QilNode VisitStrConcat(QilStrConcat local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.FoldNone] && qilNode2.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode2)));
			}
			if (qilNode2.XmlType.IsSingleton && this[XmlILOptimization.EliminateStrConcatSingle] && this.AllowReplace(XmlILOptimization.EliminateStrConcatSingle, local0))
			{
				return this.Replace(XmlILOptimization.EliminateStrConcatSingle, local0, this.VisitNop(this.f.Nop(qilNode2)));
			}
			if (this[XmlILOptimization.EliminateStrConcat] && qilNode.NodeType == QilNodeType.LiteralString)
			{
				string delimiter = (string)((QilLiteral)qilNode).Value;
				if (qilNode2.NodeType == QilNodeType.Sequence && this.AreLiteralArgs(qilNode2) && this.AllowReplace(XmlILOptimization.EliminateStrConcat, local0))
				{
					StringConcat stringConcat = default(StringConcat);
					stringConcat.Delimiter = delimiter;
					foreach (QilNode qilNode3 in qilNode2)
					{
						QilLiteral literal = (QilLiteral)qilNode3;
						stringConcat.Concat(literal);
					}
					return this.Replace(XmlILOptimization.EliminateStrConcat, local0, this.VisitLiteralString(this.f.LiteralString(stringConcat.GetResult())));
				}
			}
			return this.NoReplace(local0);
		}

		// Token: 0x0600387D RID: 14461 RVA: 0x0018121C File Offset: 0x0017FE1C
		protected override QilNode VisitStrParseQName(QilBinary local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.FoldNone] && qilNode2.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode2)));
			}
			return this.NoReplace(local0);
		}

		// Token: 0x0600387E RID: 14462 RVA: 0x00182F0C File Offset: 0x00181B0C
		protected override QilNode VisitNe(QilBinary local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.FoldNone] && qilNode2.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode2)));
			}
			if (this[XmlILOptimization.EliminateNe] && this.IsLiteral(qilNode) && this.IsLiteral(qilNode2) && this.AllowReplace(XmlILOptimization.EliminateNe, local0))
			{
				return this.Replace(XmlILOptimization.EliminateNe, local0, this.FoldComparison(QilNodeType.Ne, qilNode, qilNode2));
			}
			if (this[XmlILOptimization.NormalizeNeLiteral] && this.IsLiteral(qilNode) && !this.IsLiteral(qilNode2) && this.AllowReplace(XmlILOptimization.NormalizeNeLiteral, local0))
			{
				return this.Replace(XmlILOptimization.NormalizeNeLiteral, local0, this.VisitNe(this.f.Ne(qilNode2, qilNode)));
			}
			if (this[XmlILOptimization.NormalizeXsltConvertNe] && qilNode.NodeType == QilNodeType.XsltConvert)
			{
				QilNode qilNode3 = qilNode[0];
				QilNode qilNode4 = qilNode[1];
				if (qilNode4.NodeType == QilNodeType.LiteralType)
				{
					XmlQueryType typ = (XmlQueryType)((QilLiteral)qilNode4).Value;
					if (this.IsPrimitiveNumeric(qilNode3.XmlType) && this.IsPrimitiveNumeric(typ) && this.IsLiteral(qilNode2) && this.CanFoldXsltConvertNonLossy(qilNode2, qilNode3.XmlType) && this.AllowReplace(XmlILOptimization.NormalizeXsltConvertNe, local0))
					{
						return this.Replace(XmlILOptimization.NormalizeXsltConvertNe, local0, this.VisitNe(this.f.Ne(qilNode3, this.FoldXsltConvert(qilNode2, qilNode3.XmlType))));
					}
				}
			}
			if (this[XmlILOptimization.NormalizeIdNe] && qilNode.NodeType == QilNodeType.XsltGenerateId)
			{
				QilNode qilNode5 = qilNode[0];
				if (qilNode5.XmlType.IsSingleton && qilNode2.NodeType == QilNodeType.XsltGenerateId)
				{
					QilNode qilNode6 = qilNode2[0];
					if (qilNode6.XmlType.IsSingleton && this.AllowReplace(XmlILOptimization.NormalizeIdNe, local0))
					{
						return this.Replace(XmlILOptimization.NormalizeIdNe, local0, this.VisitNot(this.f.Not(this.VisitIs(this.f.Is(qilNode5, qilNode6)))));
					}
				}
			}
			if (this[XmlILOptimization.NormalizeLengthNe] && qilNode.NodeType == QilNodeType.Length)
			{
				QilNode child = qilNode[0];
				if (qilNode2.NodeType == QilNodeType.LiteralInt32 && (int)((QilLiteral)qilNode2).Value == 0 && this.AllowReplace(XmlILOptimization.NormalizeLengthNe, local0))
				{
					return this.Replace(XmlILOptimization.NormalizeLengthNe, local0, this.VisitNot(this.f.Not(this.VisitIsEmpty(this.f.IsEmpty(child)))));
				}
			}
			if (this[XmlILOptimization.AnnotateMaxLengthNe] && qilNode.NodeType == QilNodeType.Length && qilNode2.NodeType == QilNodeType.LiteralInt32)
			{
				int num = (int)((QilLiteral)qilNode2).Value;
				if (this.AllowReplace(XmlILOptimization.AnnotateMaxLengthNe, local0))
				{
					OptimizerPatterns.Write(qilNode).AddPattern(OptimizerPatternName.MaxPosition);
					OptimizerPatterns.Write(qilNode).AddArgument(OptimizerPatternArgument.ElementQName, num);
				}
			}
			return this.NoReplace(local0);
		}

		// Token: 0x0600387F RID: 14463 RVA: 0x00183240 File Offset: 0x00181E40
		protected override QilNode VisitEq(QilBinary local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.FoldNone] && qilNode2.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode2)));
			}
			if (this[XmlILOptimization.EliminateEq] && this.IsLiteral(qilNode) && this.IsLiteral(qilNode2) && this.AllowReplace(XmlILOptimization.EliminateEq, local0))
			{
				return this.Replace(XmlILOptimization.EliminateEq, local0, this.FoldComparison(QilNodeType.Eq, qilNode, qilNode2));
			}
			if (this[XmlILOptimization.NormalizeEqLiteral] && this.IsLiteral(qilNode) && !this.IsLiteral(qilNode2) && this.AllowReplace(XmlILOptimization.NormalizeEqLiteral, local0))
			{
				return this.Replace(XmlILOptimization.NormalizeEqLiteral, local0, this.VisitEq(this.f.Eq(qilNode2, qilNode)));
			}
			if (this[XmlILOptimization.NormalizeXsltConvertEq] && qilNode.NodeType == QilNodeType.XsltConvert)
			{
				QilNode qilNode3 = qilNode[0];
				QilNode qilNode4 = qilNode[1];
				if (qilNode4.NodeType == QilNodeType.LiteralType)
				{
					XmlQueryType typ = (XmlQueryType)((QilLiteral)qilNode4).Value;
					if (this.IsPrimitiveNumeric(qilNode3.XmlType) && this.IsPrimitiveNumeric(typ) && this.IsLiteral(qilNode2) && this.CanFoldXsltConvertNonLossy(qilNode2, qilNode3.XmlType) && this.AllowReplace(XmlILOptimization.NormalizeXsltConvertEq, local0))
					{
						return this.Replace(XmlILOptimization.NormalizeXsltConvertEq, local0, this.VisitEq(this.f.Eq(qilNode3, this.FoldXsltConvert(qilNode2, qilNode3.XmlType))));
					}
				}
			}
			if (this[XmlILOptimization.NormalizeAddEq] && qilNode.NodeType == QilNodeType.Add)
			{
				QilNode left = qilNode[0];
				QilNode qilNode5 = qilNode[1];
				if (this.IsLiteral(qilNode5) && this.IsLiteral(qilNode2) && this.CanFoldArithmetic(QilNodeType.Subtract, (QilLiteral)qilNode2, (QilLiteral)qilNode5) && this.AllowReplace(XmlILOptimization.NormalizeAddEq, local0))
				{
					return this.Replace(XmlILOptimization.NormalizeAddEq, local0, this.VisitEq(this.f.Eq(left, this.FoldArithmetic(QilNodeType.Subtract, (QilLiteral)qilNode2, (QilLiteral)qilNode5))));
				}
			}
			if (this[XmlILOptimization.NormalizeIdEq] && qilNode.NodeType == QilNodeType.XsltGenerateId)
			{
				QilNode qilNode6 = qilNode[0];
				if (qilNode6.XmlType.IsSingleton && qilNode2.NodeType == QilNodeType.XsltGenerateId)
				{
					QilNode qilNode7 = qilNode2[0];
					if (qilNode7.XmlType.IsSingleton && this.AllowReplace(XmlILOptimization.NormalizeIdEq, local0))
					{
						return this.Replace(XmlILOptimization.NormalizeIdEq, local0, this.VisitIs(this.f.Is(qilNode6, qilNode7)));
					}
				}
			}
			if (this[XmlILOptimization.NormalizeIdEq] && qilNode.NodeType == QilNodeType.XsltGenerateId)
			{
				QilNode qilNode8 = qilNode[0];
				if (qilNode8.XmlType.IsSingleton && qilNode2.NodeType == QilNodeType.StrConcat)
				{
					QilNode qilNode9 = qilNode2[1];
					if (qilNode9.NodeType == QilNodeType.Loop)
					{
						QilNode qilNode10 = qilNode9[0];
						QilNode qilNode11 = qilNode9[1];
						if (qilNode10.NodeType == QilNodeType.For)
						{
							QilNode qilNode12 = qilNode10[0];
							if (!qilNode12.XmlType.MaybeMany && qilNode11.NodeType == QilNodeType.XsltGenerateId)
							{
								QilNode qilNode13 = qilNode11[0];
								if (qilNode13 == qilNode10 && this.AllowReplace(XmlILOptimization.NormalizeIdEq, local0))
								{
									QilNode qilNode14 = this.VisitFor(this.f.For(qilNode12));
									return this.Replace(XmlILOptimization.NormalizeIdEq, local0, this.VisitNot(this.f.Not(this.VisitIsEmpty(this.f.IsEmpty(this.VisitFilter(this.f.Filter(qilNode14, this.VisitIs(this.f.Is(qilNode8, qilNode14)))))))));
								}
							}
						}
					}
				}
			}
			if (this[XmlILOptimization.NormalizeIdEq] && qilNode.NodeType == QilNodeType.StrConcat)
			{
				QilNode qilNode15 = qilNode[1];
				if (qilNode15.NodeType == QilNodeType.Loop)
				{
					QilNode qilNode16 = qilNode15[0];
					QilNode qilNode17 = qilNode15[1];
					if (qilNode16.NodeType == QilNodeType.For)
					{
						QilNode qilNode18 = qilNode16[0];
						if (!qilNode18.XmlType.MaybeMany && qilNode17.NodeType == QilNodeType.XsltGenerateId)
						{
							QilNode qilNode19 = qilNode17[0];
							if (qilNode19 == qilNode16 && qilNode2.NodeType == QilNodeType.XsltGenerateId)
							{
								QilNode qilNode20 = qilNode2[0];
								if (qilNode20.XmlType.IsSingleton && this.AllowReplace(XmlILOptimization.NormalizeIdEq, local0))
								{
									QilNode qilNode21 = this.VisitFor(this.f.For(qilNode18));
									return this.Replace(XmlILOptimization.NormalizeIdEq, local0, this.VisitNot(this.f.Not(this.VisitIsEmpty(this.f.IsEmpty(this.VisitFilter(this.f.Filter(qilNode21, this.VisitIs(this.f.Is(qilNode20, qilNode21)))))))));
								}
							}
						}
					}
				}
			}
			if (this[XmlILOptimization.NormalizeMuenchian] && qilNode.NodeType == QilNodeType.Length)
			{
				QilNode qilNode22 = qilNode[0];
				if (qilNode22.NodeType == QilNodeType.Union)
				{
					QilNode qilNode23 = qilNode22[0];
					QilNode qilNode24 = qilNode22[1];
					if (qilNode23.XmlType.IsSingleton && !qilNode24.XmlType.MaybeMany && qilNode2.NodeType == QilNodeType.LiteralInt32)
					{
						int num = (int)((QilLiteral)qilNode2).Value;
						if (num == 1 && this.AllowReplace(XmlILOptimization.NormalizeMuenchian, local0))
						{
							QilNode qilNode25 = this.VisitFor(this.f.For(qilNode24));
							return this.Replace(XmlILOptimization.NormalizeMuenchian, local0, this.VisitIsEmpty(this.f.IsEmpty(this.VisitFilter(this.f.Filter(qilNode25, this.VisitNot(this.f.Not(this.VisitIs(this.f.Is(qilNode23, qilNode25)))))))));
						}
					}
				}
			}
			if (this[XmlILOptimization.NormalizeMuenchian] && qilNode.NodeType == QilNodeType.Length)
			{
				QilNode qilNode26 = qilNode[0];
				if (qilNode26.NodeType == QilNodeType.Union)
				{
					QilNode qilNode27 = qilNode26[0];
					QilNode qilNode28 = qilNode26[1];
					if (!qilNode27.XmlType.MaybeMany && qilNode28.XmlType.IsSingleton && qilNode2.NodeType == QilNodeType.LiteralInt32)
					{
						int num2 = (int)((QilLiteral)qilNode2).Value;
						if (num2 == 1 && this.AllowReplace(XmlILOptimization.NormalizeMuenchian, local0))
						{
							QilNode qilNode29 = this.VisitFor(this.f.For(qilNode27));
							return this.Replace(XmlILOptimization.NormalizeMuenchian, local0, this.VisitIsEmpty(this.f.IsEmpty(this.VisitFilter(this.f.Filter(qilNode29, this.VisitNot(this.f.Not(this.VisitIs(this.f.Is(qilNode29, qilNode28)))))))));
						}
					}
				}
			}
			if (this[XmlILOptimization.AnnotateMaxLengthEq] && qilNode.NodeType == QilNodeType.Length && qilNode2.NodeType == QilNodeType.LiteralInt32)
			{
				int num3 = (int)((QilLiteral)qilNode2).Value;
				if (this.AllowReplace(XmlILOptimization.AnnotateMaxLengthEq, local0))
				{
					OptimizerPatterns.Write(qilNode).AddPattern(OptimizerPatternName.MaxPosition);
					OptimizerPatterns.Write(qilNode).AddArgument(OptimizerPatternArgument.ElementQName, num3);
				}
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003880 RID: 14464 RVA: 0x001839D4 File Offset: 0x001825D4
		protected override QilNode VisitGt(QilBinary local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.FoldNone] && qilNode2.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode2)));
			}
			if (this[XmlILOptimization.EliminateGt] && this.IsLiteral(qilNode) && this.IsLiteral(qilNode2) && this.AllowReplace(XmlILOptimization.EliminateGt, local0))
			{
				return this.Replace(XmlILOptimization.EliminateGt, local0, this.FoldComparison(QilNodeType.Gt, qilNode, qilNode2));
			}
			if (this[XmlILOptimization.NormalizeGtLiteral] && this.IsLiteral(qilNode) && !this.IsLiteral(qilNode2) && this.AllowReplace(XmlILOptimization.NormalizeGtLiteral, local0))
			{
				return this.Replace(XmlILOptimization.NormalizeGtLiteral, local0, this.VisitLt(this.f.Lt(qilNode2, qilNode)));
			}
			if (this[XmlILOptimization.NormalizeXsltConvertGt] && qilNode.NodeType == QilNodeType.XsltConvert)
			{
				QilNode qilNode3 = qilNode[0];
				QilNode qilNode4 = qilNode[1];
				if (qilNode4.NodeType == QilNodeType.LiteralType)
				{
					XmlQueryType typ = (XmlQueryType)((QilLiteral)qilNode4).Value;
					if (this.IsPrimitiveNumeric(qilNode3.XmlType) && this.IsPrimitiveNumeric(typ) && this.IsLiteral(qilNode2) && this.CanFoldXsltConvertNonLossy(qilNode2, qilNode3.XmlType) && this.AllowReplace(XmlILOptimization.NormalizeXsltConvertGt, local0))
					{
						return this.Replace(XmlILOptimization.NormalizeXsltConvertGt, local0, this.VisitGt(this.f.Gt(qilNode3, this.FoldXsltConvert(qilNode2, qilNode3.XmlType))));
					}
				}
			}
			if (this[XmlILOptimization.NormalizeLengthGt] && qilNode.NodeType == QilNodeType.Length)
			{
				QilNode child = qilNode[0];
				if (qilNode2.NodeType == QilNodeType.LiteralInt32 && (int)((QilLiteral)qilNode2).Value == 0 && this.AllowReplace(XmlILOptimization.NormalizeLengthGt, local0))
				{
					return this.Replace(XmlILOptimization.NormalizeLengthGt, local0, this.VisitNot(this.f.Not(this.VisitIsEmpty(this.f.IsEmpty(child)))));
				}
			}
			if (this[XmlILOptimization.AnnotateMaxLengthGt] && qilNode.NodeType == QilNodeType.Length && qilNode2.NodeType == QilNodeType.LiteralInt32)
			{
				int num = (int)((QilLiteral)qilNode2).Value;
				if (this.AllowReplace(XmlILOptimization.AnnotateMaxLengthGt, local0))
				{
					OptimizerPatterns.Write(qilNode).AddPattern(OptimizerPatternName.MaxPosition);
					OptimizerPatterns.Write(qilNode).AddArgument(OptimizerPatternArgument.ElementQName, num);
				}
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003881 RID: 14465 RVA: 0x00183C78 File Offset: 0x00182878
		protected override QilNode VisitGe(QilBinary local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.FoldNone] && qilNode2.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode2)));
			}
			if (this[XmlILOptimization.EliminateGe] && this.IsLiteral(qilNode) && this.IsLiteral(qilNode2) && this.AllowReplace(XmlILOptimization.EliminateGe, local0))
			{
				return this.Replace(XmlILOptimization.EliminateGe, local0, this.FoldComparison(QilNodeType.Ge, qilNode, qilNode2));
			}
			if (this[XmlILOptimization.NormalizeGeLiteral] && this.IsLiteral(qilNode) && !this.IsLiteral(qilNode2) && this.AllowReplace(XmlILOptimization.NormalizeGeLiteral, local0))
			{
				return this.Replace(XmlILOptimization.NormalizeGeLiteral, local0, this.VisitLe(this.f.Le(qilNode2, qilNode)));
			}
			if (this[XmlILOptimization.NormalizeXsltConvertGe] && qilNode.NodeType == QilNodeType.XsltConvert)
			{
				QilNode qilNode3 = qilNode[0];
				QilNode qilNode4 = qilNode[1];
				if (qilNode4.NodeType == QilNodeType.LiteralType)
				{
					XmlQueryType typ = (XmlQueryType)((QilLiteral)qilNode4).Value;
					if (this.IsPrimitiveNumeric(qilNode3.XmlType) && this.IsPrimitiveNumeric(typ) && this.IsLiteral(qilNode2) && this.CanFoldXsltConvertNonLossy(qilNode2, qilNode3.XmlType) && this.AllowReplace(XmlILOptimization.NormalizeXsltConvertGe, local0))
					{
						return this.Replace(XmlILOptimization.NormalizeXsltConvertGe, local0, this.VisitGe(this.f.Ge(qilNode3, this.FoldXsltConvert(qilNode2, qilNode3.XmlType))));
					}
				}
			}
			if (this[XmlILOptimization.AnnotateMaxLengthGe] && qilNode.NodeType == QilNodeType.Length && qilNode2.NodeType == QilNodeType.LiteralInt32)
			{
				int num = (int)((QilLiteral)qilNode2).Value;
				if (this.AllowReplace(XmlILOptimization.AnnotateMaxLengthGe, local0))
				{
					OptimizerPatterns.Write(qilNode).AddPattern(OptimizerPatternName.MaxPosition);
					OptimizerPatterns.Write(qilNode).AddArgument(OptimizerPatternArgument.ElementQName, num);
				}
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003882 RID: 14466 RVA: 0x00183EA8 File Offset: 0x00182AA8
		protected override QilNode VisitLt(QilBinary local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.FoldNone] && qilNode2.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode2)));
			}
			if (this[XmlILOptimization.EliminateLt] && this.IsLiteral(qilNode) && this.IsLiteral(qilNode2) && this.AllowReplace(XmlILOptimization.EliminateLt, local0))
			{
				return this.Replace(XmlILOptimization.EliminateLt, local0, this.FoldComparison(QilNodeType.Lt, qilNode, qilNode2));
			}
			if (this[XmlILOptimization.NormalizeLtLiteral] && this.IsLiteral(qilNode) && !this.IsLiteral(qilNode2) && this.AllowReplace(XmlILOptimization.NormalizeLtLiteral, local0))
			{
				return this.Replace(XmlILOptimization.NormalizeLtLiteral, local0, this.VisitGt(this.f.Gt(qilNode2, qilNode)));
			}
			if (this[XmlILOptimization.NormalizeXsltConvertLt] && qilNode.NodeType == QilNodeType.XsltConvert)
			{
				QilNode qilNode3 = qilNode[0];
				QilNode qilNode4 = qilNode[1];
				if (qilNode4.NodeType == QilNodeType.LiteralType)
				{
					XmlQueryType typ = (XmlQueryType)((QilLiteral)qilNode4).Value;
					if (this.IsPrimitiveNumeric(qilNode3.XmlType) && this.IsPrimitiveNumeric(typ) && this.IsLiteral(qilNode2) && this.CanFoldXsltConvertNonLossy(qilNode2, qilNode3.XmlType) && this.AllowReplace(XmlILOptimization.NormalizeXsltConvertLt, local0))
					{
						return this.Replace(XmlILOptimization.NormalizeXsltConvertLt, local0, this.VisitLt(this.f.Lt(qilNode3, this.FoldXsltConvert(qilNode2, qilNode3.XmlType))));
					}
				}
			}
			if (this[XmlILOptimization.AnnotateMaxLengthLt] && qilNode.NodeType == QilNodeType.Length && qilNode2.NodeType == QilNodeType.LiteralInt32)
			{
				int num = (int)((QilLiteral)qilNode2).Value;
				if (this.AllowReplace(XmlILOptimization.AnnotateMaxLengthLt, local0))
				{
					OptimizerPatterns.Write(qilNode).AddPattern(OptimizerPatternName.MaxPosition);
					OptimizerPatterns.Write(qilNode).AddArgument(OptimizerPatternArgument.ElementQName, num);
				}
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003883 RID: 14467 RVA: 0x001840D8 File Offset: 0x00182CD8
		protected override QilNode VisitLe(QilBinary local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.FoldNone] && qilNode2.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode2)));
			}
			if (this[XmlILOptimization.EliminateLe] && this.IsLiteral(qilNode) && this.IsLiteral(qilNode2) && this.AllowReplace(XmlILOptimization.EliminateLe, local0))
			{
				return this.Replace(XmlILOptimization.EliminateLe, local0, this.FoldComparison(QilNodeType.Le, qilNode, qilNode2));
			}
			if (this[XmlILOptimization.NormalizeLeLiteral] && this.IsLiteral(qilNode) && !this.IsLiteral(qilNode2) && this.AllowReplace(XmlILOptimization.NormalizeLeLiteral, local0))
			{
				return this.Replace(XmlILOptimization.NormalizeLeLiteral, local0, this.VisitGe(this.f.Ge(qilNode2, qilNode)));
			}
			if (this[XmlILOptimization.NormalizeXsltConvertLe] && qilNode.NodeType == QilNodeType.XsltConvert)
			{
				QilNode qilNode3 = qilNode[0];
				QilNode qilNode4 = qilNode[1];
				if (qilNode4.NodeType == QilNodeType.LiteralType)
				{
					XmlQueryType typ = (XmlQueryType)((QilLiteral)qilNode4).Value;
					if (this.IsPrimitiveNumeric(qilNode3.XmlType) && this.IsPrimitiveNumeric(typ) && this.IsLiteral(qilNode2) && this.CanFoldXsltConvertNonLossy(qilNode2, qilNode3.XmlType) && this.AllowReplace(XmlILOptimization.NormalizeXsltConvertLe, local0))
					{
						return this.Replace(XmlILOptimization.NormalizeXsltConvertLe, local0, this.VisitLe(this.f.Le(qilNode3, this.FoldXsltConvert(qilNode2, qilNode3.XmlType))));
					}
				}
			}
			if (this[XmlILOptimization.AnnotateMaxLengthLe] && qilNode.NodeType == QilNodeType.Length && qilNode2.NodeType == QilNodeType.LiteralInt32)
			{
				int num = (int)((QilLiteral)qilNode2).Value;
				if (this.AllowReplace(XmlILOptimization.AnnotateMaxLengthLe, local0))
				{
					OptimizerPatterns.Write(qilNode).AddPattern(OptimizerPatternName.MaxPosition);
					OptimizerPatterns.Write(qilNode).AddArgument(OptimizerPatternArgument.ElementQName, num);
				}
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003884 RID: 14468 RVA: 0x00184308 File Offset: 0x00182F08
		protected override QilNode VisitIs(QilBinary local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.FoldNone] && qilNode2.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode2)));
			}
			if (this[XmlILOptimization.EliminateIs] && qilNode2 == qilNode && this.AllowReplace(XmlILOptimization.EliminateIs, local0))
			{
				return this.Replace(XmlILOptimization.EliminateIs, local0, this.VisitTrue(this.f.True()));
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003885 RID: 14469 RVA: 0x001843DC File Offset: 0x00182FDC
		protected override QilNode VisitAfter(QilBinary local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.FoldNone] && qilNode2.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode2)));
			}
			if (this[XmlILOptimization.EliminateAfter] && qilNode2 == qilNode && this.AllowReplace(XmlILOptimization.EliminateAfter, local0))
			{
				return this.Replace(XmlILOptimization.EliminateAfter, local0, this.VisitFalse(this.f.False()));
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003886 RID: 14470 RVA: 0x001844B0 File Offset: 0x001830B0
		protected override QilNode VisitBefore(QilBinary local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.FoldNone] && qilNode2.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode2)));
			}
			if (this[XmlILOptimization.EliminateBefore] && qilNode2 == qilNode && this.AllowReplace(XmlILOptimization.EliminateBefore, local0))
			{
				return this.Replace(XmlILOptimization.EliminateBefore, local0, this.VisitFalse(this.f.False()));
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003887 RID: 14471 RVA: 0x00184584 File Offset: 0x00183184
		protected override QilNode VisitLoop(QilLoop local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode[0])));
			}
			if (this[XmlILOptimization.EliminateIterator] && qilNode.NodeType == QilNodeType.For)
			{
				QilNode qilNode3 = qilNode[0];
				if (qilNode3.NodeType == QilNodeType.For && !OptimizerPatterns.Read(qilNode).MatchesPattern(OptimizerPatternName.IsPositional) && this.AllowReplace(XmlILOptimization.EliminateIterator, local0))
				{
					return this.Replace(XmlILOptimization.EliminateIterator, local0, this.Subs(qilNode2, qilNode, qilNode3));
				}
			}
			if (this[XmlILOptimization.EliminateLoop] && qilNode.NodeType == QilNodeType.For)
			{
				QilNode qilNode4 = qilNode[0];
				if (qilNode4.NodeType == QilNodeType.Sequence && qilNode4.Count == 0 && this.AllowReplace(XmlILOptimization.EliminateLoop, local0))
				{
					return this.Replace(XmlILOptimization.EliminateLoop, local0, this.VisitSequence(this.f.Sequence()));
				}
			}
			if (this[XmlILOptimization.EliminateLoop] && !OptimizerPatterns.Read(qilNode).MatchesPattern(OptimizerPatternName.MaybeSideEffects) && qilNode2.NodeType == QilNodeType.Sequence && qilNode2.Count == 0 && this.AllowReplace(XmlILOptimization.EliminateLoop, local0))
			{
				return this.Replace(XmlILOptimization.EliminateLoop, local0, this.VisitSequence(this.f.Sequence()));
			}
			if (this[XmlILOptimization.EliminateLoop] && qilNode2 == qilNode && this.AllowReplace(XmlILOptimization.EliminateLoop, local0))
			{
				return this.Replace(XmlILOptimization.EliminateLoop, local0, qilNode[0]);
			}
			if (this[XmlILOptimization.NormalizeLoopText] && qilNode.NodeType == QilNodeType.For)
			{
				QilNode qilNode5 = qilNode[0];
				if (qilNode5.XmlType.IsSingleton && qilNode2.NodeType == QilNodeType.TextCtor)
				{
					QilNode body = qilNode2[0];
					if (this.AllowReplace(XmlILOptimization.NormalizeLoopText, local0))
					{
						return this.Replace(XmlILOptimization.NormalizeLoopText, local0, this.VisitTextCtor(this.f.TextCtor(this.VisitLoop(this.f.Loop(qilNode, body)))));
					}
				}
			}
			if (this[XmlILOptimization.EliminateIteratorUsedAtMostOnce] && (qilNode.NodeType == QilNodeType.Let || qilNode[0].XmlType.IsSingleton) && !OptimizerPatterns.Read(qilNode).MatchesPattern(OptimizerPatternName.MaybeSideEffects) && this._nodeCounter.Count(qilNode2, qilNode) <= 1 && this.AllowReplace(XmlILOptimization.EliminateIteratorUsedAtMostOnce, local0))
			{
				return this.Replace(XmlILOptimization.EliminateIteratorUsedAtMostOnce, local0, this.Subs(qilNode2, qilNode, qilNode[0]));
			}
			if (this[XmlILOptimization.NormalizeLoopConditional] && qilNode2.NodeType == QilNodeType.Conditional)
			{
				QilNode child = qilNode2[0];
				QilNode qilNode6 = qilNode2[1];
				QilNode qilNode7 = qilNode2[2];
				if (qilNode6.NodeType == QilNodeType.Sequence && qilNode6.Count == 0 && qilNode7 == qilNode && this.AllowReplace(XmlILOptimization.NormalizeLoopConditional, local0))
				{
					return this.Replace(XmlILOptimization.NormalizeLoopConditional, local0, this.VisitFilter(this.f.Filter(qilNode, this.VisitNot(this.f.Not(child)))));
				}
			}
			if (this[XmlILOptimization.NormalizeLoopConditional] && qilNode2.NodeType == QilNodeType.Conditional)
			{
				QilNode body2 = qilNode2[0];
				QilNode qilNode8 = qilNode2[1];
				QilNode qilNode9 = qilNode2[2];
				if (qilNode8 == qilNode && qilNode9.NodeType == QilNodeType.Sequence && qilNode9.Count == 0 && this.AllowReplace(XmlILOptimization.NormalizeLoopConditional, local0))
				{
					return this.Replace(XmlILOptimization.NormalizeLoopConditional, local0, this.VisitFilter(this.f.Filter(qilNode, body2)));
				}
			}
			if (this[XmlILOptimization.NormalizeLoopConditional] && qilNode.NodeType == QilNodeType.For && qilNode2.NodeType == QilNodeType.Conditional)
			{
				QilNode child2 = qilNode2[0];
				QilNode qilNode10 = qilNode2[1];
				QilNode expr = qilNode2[2];
				if (qilNode10.NodeType == QilNodeType.Sequence && qilNode10.Count == 0 && this.NonPositional(expr, qilNode) && this.AllowReplace(XmlILOptimization.NormalizeLoopConditional, local0))
				{
					QilNode qilNode11 = this.VisitFor(this.f.For(this.VisitFilter(this.f.Filter(qilNode, this.VisitNot(this.f.Not(child2))))));
					return this.Replace(XmlILOptimization.NormalizeLoopConditional, local0, this.VisitLoop(this.f.Loop(qilNode11, this.Subs(expr, qilNode, qilNode11))));
				}
			}
			if (this[XmlILOptimization.NormalizeLoopConditional] && qilNode.NodeType == QilNodeType.For && qilNode2.NodeType == QilNodeType.Conditional)
			{
				QilNode body3 = qilNode2[0];
				QilNode expr2 = qilNode2[1];
				QilNode qilNode12 = qilNode2[2];
				if (this.NonPositional(expr2, qilNode) && qilNode12.NodeType == QilNodeType.Sequence && qilNode12.Count == 0 && this.AllowReplace(XmlILOptimization.NormalizeLoopConditional, local0))
				{
					QilNode qilNode13 = this.VisitFor(this.f.For(this.VisitFilter(this.f.Filter(qilNode, body3))));
					return this.Replace(XmlILOptimization.NormalizeLoopConditional, local0, this.VisitLoop(this.f.Loop(qilNode13, this.Subs(expr2, qilNode, qilNode13))));
				}
			}
			if (this[XmlILOptimization.NormalizeLoopLoop] && qilNode2.NodeType == QilNodeType.Loop)
			{
				QilNode qilNode14 = qilNode2[0];
				QilNode expr3 = qilNode2[1];
				if (qilNode14.NodeType == QilNodeType.For)
				{
					QilNode body4 = qilNode14[0];
					if (!this.DependsOn(expr3, qilNode) && this.NonPositional(expr3, qilNode14) && this.AllowReplace(XmlILOptimization.NormalizeLoopLoop, local0))
					{
						QilNode qilNode15 = this.VisitFor(this.f.For(this.VisitLoop(this.f.Loop(qilNode, body4))));
						return this.Replace(XmlILOptimization.NormalizeLoopLoop, local0, this.VisitLoop(this.f.Loop(qilNode15, this.Subs(expr3, qilNode14, qilNode15))));
					}
				}
			}
			if (this[XmlILOptimization.AnnotateSingletonLoop] && qilNode.NodeType == QilNodeType.For)
			{
				QilNode qilNode16 = qilNode[0];
				if (!qilNode16.XmlType.MaybeMany && this.AllowReplace(XmlILOptimization.AnnotateSingletonLoop, local0))
				{
					OptimizerPatterns.Inherit(qilNode2, local0, OptimizerPatternName.IsDocOrderDistinct);
					OptimizerPatterns.Inherit(qilNode2, local0, OptimizerPatternName.SameDepth);
				}
			}
			if (this[XmlILOptimization.AnnotateRootLoop] && this.IsStepPattern(qilNode2, QilNodeType.Root) && this.AllowReplace(XmlILOptimization.AnnotateRootLoop, local0))
			{
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.SameDepth);
			}
			if (this[XmlILOptimization.AnnotateContentLoop] && qilNode.NodeType == QilNodeType.For)
			{
				QilNode qilNode17 = qilNode[0];
				if (OptimizerPatterns.Read(qilNode17).MatchesPattern(OptimizerPatternName.SameDepth) && (this.IsStepPattern(qilNode2, QilNodeType.Content) || this.IsStepPattern(qilNode2, QilNodeType.Union)) && qilNode == OptimizerPatterns.Read(qilNode2).GetArgument(OptimizerPatternArgument.StepInput) && this.AllowReplace(XmlILOptimization.AnnotateContentLoop, local0))
				{
					OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.SameDepth);
					OptimizerPatterns.Inherit(qilNode17, local0, OptimizerPatternName.IsDocOrderDistinct);
				}
			}
			if (this[XmlILOptimization.AnnotateAttrNmspLoop] && qilNode.NodeType == QilNodeType.For)
			{
				QilNode ndSrc = qilNode[0];
				if ((this.IsStepPattern(qilNode2, QilNodeType.Attribute) || this.IsStepPattern(qilNode2, QilNodeType.XPathNamespace) || OptimizerPatterns.Read(qilNode2).MatchesPattern(OptimizerPatternName.FilterAttributeKind)) && qilNode == OptimizerPatterns.Read(qilNode2).GetArgument(OptimizerPatternArgument.StepInput) && this.AllowReplace(XmlILOptimization.AnnotateAttrNmspLoop, local0))
				{
					OptimizerPatterns.Inherit(ndSrc, local0, OptimizerPatternName.SameDepth);
					OptimizerPatterns.Inherit(ndSrc, local0, OptimizerPatternName.IsDocOrderDistinct);
				}
			}
			if (this[XmlILOptimization.AnnotateDescendantLoop] && qilNode.NodeType == QilNodeType.For)
			{
				QilNode qilNode18 = qilNode[0];
				if (OptimizerPatterns.Read(qilNode18).MatchesPattern(OptimizerPatternName.SameDepth) && (this.IsStepPattern(qilNode2, QilNodeType.Descendant) || this.IsStepPattern(qilNode2, QilNodeType.DescendantOrSelf)) && qilNode == OptimizerPatterns.Read(qilNode2).GetArgument(OptimizerPatternArgument.StepInput) && this.AllowReplace(XmlILOptimization.AnnotateDescendantLoop, local0))
				{
					OptimizerPatterns.Inherit(qilNode18, local0, OptimizerPatternName.IsDocOrderDistinct);
				}
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003888 RID: 14472 RVA: 0x00184CD8 File Offset: 0x001838D8
		protected override QilNode VisitFilter(QilLoop local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode[0])));
			}
			if (this[XmlILOptimization.FoldNone] && qilNode2.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitLoop(this.f.Loop(qilNode, qilNode2)));
			}
			if (this[XmlILOptimization.EliminateFilter] && !OptimizerPatterns.Read(qilNode).MatchesPattern(OptimizerPatternName.MaybeSideEffects) && qilNode2.NodeType == QilNodeType.False && this.AllowReplace(XmlILOptimization.EliminateFilter, local0))
			{
				return this.Replace(XmlILOptimization.EliminateFilter, local0, this.VisitSequence(this.f.Sequence()));
			}
			if (this[XmlILOptimization.EliminateFilter] && qilNode2.NodeType == QilNodeType.True && this.AllowReplace(XmlILOptimization.EliminateFilter, local0))
			{
				return this.Replace(XmlILOptimization.EliminateFilter, local0, qilNode[0]);
			}
			if (this[XmlILOptimization.NormalizeAttribute] && qilNode.NodeType == QilNodeType.For)
			{
				QilNode qilNode3 = qilNode[0];
				if (qilNode3.NodeType == QilNodeType.Content)
				{
					QilNode left = qilNode3[0];
					if (qilNode2.NodeType == QilNodeType.And)
					{
						QilNode qilNode4 = qilNode2[0];
						QilNode qilNode5 = qilNode2[1];
						if (qilNode4.NodeType == QilNodeType.IsType)
						{
							QilNode qilNode6 = qilNode4[0];
							QilNode qilNode7 = qilNode4[1];
							if (qilNode6 == qilNode && qilNode7.NodeType == QilNodeType.LiteralType)
							{
								XmlQueryType left2 = (XmlQueryType)((QilLiteral)qilNode7).Value;
								if (left2 == XmlQueryTypeFactory.Attribute && qilNode5.NodeType == QilNodeType.Eq)
								{
									QilNode qilNode8 = qilNode5[0];
									QilNode qilNode9 = qilNode5[1];
									if (qilNode8.NodeType == QilNodeType.NameOf)
									{
										QilNode qilNode10 = qilNode8[0];
										if (qilNode10 == qilNode && qilNode9.NodeType == QilNodeType.LiteralQName && this.AllowReplace(XmlILOptimization.NormalizeAttribute, local0))
										{
											return this.Replace(XmlILOptimization.NormalizeAttribute, local0, this.VisitAttribute(this.f.Attribute(left, qilNode9)));
										}
									}
								}
							}
						}
					}
				}
			}
			if (this[XmlILOptimization.CommuteFilterLoop] && qilNode.NodeType == QilNodeType.For)
			{
				QilNode qilNode11 = qilNode[0];
				if (qilNode11.NodeType == QilNodeType.Loop)
				{
					QilNode variable = qilNode11[0];
					QilNode binding = qilNode11[1];
					if (this.NonPositional(qilNode2, qilNode) && !this.IsDocOrderDistinct(qilNode11) && this.AllowReplace(XmlILOptimization.CommuteFilterLoop, local0))
					{
						QilNode qilNode12 = this.VisitFor(this.f.For(binding));
						return this.Replace(XmlILOptimization.CommuteFilterLoop, local0, this.VisitLoop(this.f.Loop(variable, this.VisitFilter(this.f.Filter(qilNode12, this.Subs(qilNode2, qilNode, qilNode12))))));
					}
				}
			}
			if (this[XmlILOptimization.NormalizeLoopInvariant] && !OptimizerPatterns.Read(qilNode).MatchesPattern(OptimizerPatternName.MaybeSideEffects) && qilNode[0].NodeType != QilNodeType.OptimizeBarrier && !this.DependsOn(qilNode2, qilNode) && !OptimizerPatterns.Read(qilNode2).MatchesPattern(OptimizerPatternName.MaybeSideEffects) && this.AllowReplace(XmlILOptimization.NormalizeLoopInvariant, local0))
			{
				return this.Replace(XmlILOptimization.NormalizeLoopInvariant, local0, this.VisitConditional(this.f.Conditional(qilNode2, qilNode[0], this.VisitSequence(this.f.Sequence()))));
			}
			if (this[XmlILOptimization.AnnotateMaxPositionEq] && qilNode2.NodeType == QilNodeType.Eq)
			{
				QilNode qilNode13 = qilNode2[0];
				QilNode qilNode14 = qilNode2[1];
				if (qilNode13.NodeType == QilNodeType.PositionOf)
				{
					QilNode qilNode15 = qilNode13[0];
					if (qilNode15 == qilNode && qilNode14.NodeType == QilNodeType.LiteralInt32)
					{
						int num = (int)((QilLiteral)qilNode14).Value;
						if (this.AllowReplace(XmlILOptimization.AnnotateMaxPositionEq, local0))
						{
							OptimizerPatterns.Write(qilNode).AddPattern(OptimizerPatternName.MaxPosition);
							OptimizerPatterns.Write(qilNode).AddArgument(OptimizerPatternArgument.ElementQName, num);
						}
					}
				}
			}
			if (this[XmlILOptimization.AnnotateMaxPositionLe] && qilNode2.NodeType == QilNodeType.Le)
			{
				QilNode qilNode16 = qilNode2[0];
				QilNode qilNode17 = qilNode2[1];
				if (qilNode16.NodeType == QilNodeType.PositionOf)
				{
					QilNode qilNode18 = qilNode16[0];
					if (qilNode18 == qilNode && qilNode17.NodeType == QilNodeType.LiteralInt32)
					{
						int num2 = (int)((QilLiteral)qilNode17).Value;
						if (this.AllowReplace(XmlILOptimization.AnnotateMaxPositionLe, local0))
						{
							OptimizerPatterns.Write(qilNode).AddPattern(OptimizerPatternName.MaxPosition);
							OptimizerPatterns.Write(qilNode).AddArgument(OptimizerPatternArgument.ElementQName, num2);
						}
					}
				}
			}
			if (this[XmlILOptimization.AnnotateMaxPositionLt] && qilNode2.NodeType == QilNodeType.Lt)
			{
				QilNode qilNode19 = qilNode2[0];
				QilNode qilNode20 = qilNode2[1];
				if (qilNode19.NodeType == QilNodeType.PositionOf)
				{
					QilNode qilNode21 = qilNode19[0];
					if (qilNode21 == qilNode && qilNode20.NodeType == QilNodeType.LiteralInt32)
					{
						int num3 = (int)((QilLiteral)qilNode20).Value;
						if (this.AllowReplace(XmlILOptimization.AnnotateMaxPositionLt, local0))
						{
							OptimizerPatterns.Write(qilNode).AddPattern(OptimizerPatternName.MaxPosition);
							OptimizerPatterns.Write(qilNode).AddArgument(OptimizerPatternArgument.ElementQName, num3 - 1);
						}
					}
				}
			}
			if (this[XmlILOptimization.AnnotateFilter] && qilNode.NodeType == QilNodeType.For)
			{
				QilNode ndSrc = qilNode[0];
				if (this.AllowReplace(XmlILOptimization.AnnotateFilter, local0))
				{
					OptimizerPatterns.Inherit(ndSrc, local0, OptimizerPatternName.Step);
					OptimizerPatterns.Inherit(ndSrc, local0, OptimizerPatternName.IsDocOrderDistinct);
					OptimizerPatterns.Inherit(ndSrc, local0, OptimizerPatternName.SameDepth);
				}
			}
			if (this[XmlILOptimization.AnnotateFilterElements] && qilNode.NodeType == QilNodeType.For)
			{
				QilNode nd = qilNode[0];
				if (OptimizerPatterns.Read(nd).MatchesPattern(OptimizerPatternName.Axis) && qilNode2.NodeType == QilNodeType.And)
				{
					QilNode qilNode22 = qilNode2[0];
					QilNode qilNode23 = qilNode2[1];
					if (qilNode22.NodeType == QilNodeType.IsType)
					{
						QilNode qilNode24 = qilNode22[0];
						QilNode qilNode25 = qilNode22[1];
						if (qilNode24 == qilNode && qilNode25.NodeType == QilNodeType.LiteralType)
						{
							XmlQueryType left3 = (XmlQueryType)((QilLiteral)qilNode25).Value;
							if (left3 == XmlQueryTypeFactory.Element && qilNode23.NodeType == QilNodeType.Eq)
							{
								QilNode qilNode26 = qilNode23[0];
								QilNode qilNode27 = qilNode23[1];
								if (qilNode26.NodeType == QilNodeType.NameOf)
								{
									QilNode qilNode28 = qilNode26[0];
									if (qilNode28 == qilNode && qilNode27.NodeType == QilNodeType.LiteralQName && this.AllowReplace(XmlILOptimization.AnnotateFilterElements, local0))
									{
										OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.FilterElements);
										OptimizerPatterns.Write(local0).AddArgument(OptimizerPatternArgument.ElementQName, qilNode27);
									}
								}
							}
						}
					}
				}
			}
			if (this[XmlILOptimization.AnnotateFilterContentKind] && qilNode.NodeType == QilNodeType.For)
			{
				QilNode nd2 = qilNode[0];
				if (OptimizerPatterns.Read(nd2).MatchesPattern(OptimizerPatternName.Axis) && qilNode2.NodeType == QilNodeType.IsType)
				{
					QilNode qilNode29 = qilNode2[0];
					QilNode qilNode30 = qilNode2[1];
					if (qilNode29 == qilNode && qilNode30.NodeType == QilNodeType.LiteralType)
					{
						XmlQueryType xmlQueryType = (XmlQueryType)((QilLiteral)qilNode30).Value;
						if (this.MatchesContentTest(xmlQueryType) && this.AllowReplace(XmlILOptimization.AnnotateFilterContentKind, local0))
						{
							OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.FilterContentKind);
							OptimizerPatterns.Write(local0).AddArgument(OptimizerPatternArgument.ElementQName, xmlQueryType);
						}
					}
				}
			}
			if (this[XmlILOptimization.AnnotateFilterAttributeKind] && qilNode.NodeType == QilNodeType.For)
			{
				QilNode qilNode31 = qilNode[0];
				if (qilNode31.NodeType == QilNodeType.Content && qilNode2.NodeType == QilNodeType.IsType)
				{
					QilNode qilNode32 = qilNode2[0];
					QilNode qilNode33 = qilNode2[1];
					if (qilNode32 == qilNode && qilNode33.NodeType == QilNodeType.LiteralType)
					{
						XmlQueryType left4 = (XmlQueryType)((QilLiteral)qilNode33).Value;
						if (left4 == XmlQueryTypeFactory.Attribute && this.AllowReplace(XmlILOptimization.AnnotateFilterAttributeKind, local0))
						{
							OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.FilterAttributeKind);
						}
					}
				}
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003889 RID: 14473 RVA: 0x00185474 File Offset: 0x00184074
		protected override QilNode VisitSort(QilLoop local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode[0])));
			}
			if (this[XmlILOptimization.EliminateSort] && qilNode.NodeType == QilNodeType.For)
			{
				QilNode qilNode3 = qilNode[0];
				if (qilNode3.XmlType.IsSingleton && this.AllowReplace(XmlILOptimization.EliminateSort, local0))
				{
					return this.Replace(XmlILOptimization.EliminateSort, local0, this.VisitNop(this.f.Nop(qilNode3)));
				}
			}
			return this.NoReplace(local0);
		}

		// Token: 0x0600388A RID: 14474 RVA: 0x0018552C File Offset: 0x0018412C
		protected override QilNode VisitSortKey(QilSortKey local0)
		{
			QilNode qilNode = local0[0];
			QilNode collation = local0[1];
			if (this[XmlILOptimization.NormalizeSortXsltConvert] && qilNode.NodeType == QilNodeType.XsltConvert)
			{
				QilNode qilNode2 = qilNode[0];
				QilNode qilNode3 = qilNode[1];
				if (qilNode3.NodeType == QilNodeType.LiteralType)
				{
					XmlQueryType left = (XmlQueryType)((QilLiteral)qilNode3).Value;
					if (qilNode2.XmlType == XmlQueryTypeFactory.IntX && left == XmlQueryTypeFactory.DoubleX && this.AllowReplace(XmlILOptimization.NormalizeSortXsltConvert, local0))
					{
						return this.Replace(XmlILOptimization.NormalizeSortXsltConvert, local0, this.VisitSortKey(this.f.SortKey(qilNode2, collation)));
					}
				}
			}
			return this.NoReplace(local0);
		}

		// Token: 0x0600388B RID: 14475 RVA: 0x001855E4 File Offset: 0x001841E4
		protected override QilNode VisitDocOrderDistinct(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.EliminateDod] && this.IsDocOrderDistinct(qilNode) && this.AllowReplace(XmlILOptimization.EliminateDod, local0))
			{
				return this.Replace(XmlILOptimization.EliminateDod, local0, qilNode);
			}
			if (this[XmlILOptimization.FoldNamedDescendants] && qilNode.NodeType == QilNodeType.Loop)
			{
				QilNode qilNode2 = qilNode[0];
				QilNode qilNode3 = qilNode[1];
				if (qilNode2.NodeType == QilNodeType.For)
				{
					QilNode qilNode4 = qilNode2[0];
					if (qilNode4.NodeType == QilNodeType.Loop)
					{
						QilNode variable = qilNode4[0];
						QilNode qilNode5 = qilNode4[1];
						if (qilNode5.NodeType == QilNodeType.DescendantOrSelf)
						{
							QilNode child = qilNode5[0];
							if (qilNode3.NodeType == QilNodeType.Filter)
							{
								QilNode refOld = qilNode3[0];
								QilNode expr = qilNode3[1];
								if ((OptimizerPatterns.Read(qilNode3).MatchesPattern(OptimizerPatternName.FilterElements) || OptimizerPatterns.Read(qilNode3).MatchesPattern(OptimizerPatternName.FilterContentKind)) && this.IsStepPattern(qilNode3, QilNodeType.Content) && this.AllowReplace(XmlILOptimization.FoldNamedDescendants, local0))
								{
									QilNode qilNode6 = this.VisitFor(this.f.For(this.VisitDescendant(this.f.Descendant(child))));
									return this.Replace(XmlILOptimization.FoldNamedDescendants, local0, this.VisitDocOrderDistinct(this.f.DocOrderDistinct(this.VisitLoop(this.f.Loop(variable, this.VisitFilter(this.f.Filter(qilNode6, this.Subs(expr, refOld, qilNode6))))))));
								}
							}
						}
					}
				}
			}
			if (this[XmlILOptimization.FoldNamedDescendants] && qilNode.NodeType == QilNodeType.Loop)
			{
				QilNode qilNode7 = qilNode[0];
				QilNode qilNode8 = qilNode[1];
				if (qilNode7.NodeType == QilNodeType.For)
				{
					QilNode qilNode9 = qilNode7[0];
					if (qilNode9.NodeType == QilNodeType.DescendantOrSelf)
					{
						QilNode child2 = qilNode9[0];
						if (qilNode8.NodeType == QilNodeType.Filter)
						{
							QilNode refOld2 = qilNode8[0];
							QilNode expr2 = qilNode8[1];
							if ((OptimizerPatterns.Read(qilNode8).MatchesPattern(OptimizerPatternName.FilterElements) || OptimizerPatterns.Read(qilNode8).MatchesPattern(OptimizerPatternName.FilterContentKind)) && this.IsStepPattern(qilNode8, QilNodeType.Content) && this.AllowReplace(XmlILOptimization.FoldNamedDescendants, local0))
							{
								QilNode qilNode10 = this.VisitFor(this.f.For(this.VisitDescendant(this.f.Descendant(child2))));
								return this.Replace(XmlILOptimization.FoldNamedDescendants, local0, this.VisitFilter(this.f.Filter(qilNode10, this.Subs(expr2, refOld2, qilNode10))));
							}
						}
					}
				}
			}
			if (this[XmlILOptimization.CommuteDodFilter] && qilNode.NodeType == QilNodeType.Filter)
			{
				QilNode qilNode11 = qilNode[0];
				QilNode expr3 = qilNode[1];
				if (qilNode11.NodeType == QilNodeType.For)
				{
					QilNode child3 = qilNode11[0];
					if (!OptimizerPatterns.Read(qilNode11).MatchesPattern(OptimizerPatternName.IsPositional) && !OptimizerPatterns.Read(qilNode).MatchesPattern(OptimizerPatternName.FilterElements) && !OptimizerPatterns.Read(qilNode).MatchesPattern(OptimizerPatternName.FilterContentKind) && !OptimizerPatterns.Read(qilNode).MatchesPattern(OptimizerPatternName.FilterAttributeKind) && this.AllowReplace(XmlILOptimization.CommuteDodFilter, local0))
					{
						QilNode qilNode12 = this.VisitFor(this.f.For(this.VisitDocOrderDistinct(this.f.DocOrderDistinct(child3))));
						return this.Replace(XmlILOptimization.CommuteDodFilter, local0, this.VisitFilter(this.f.Filter(qilNode12, this.Subs(expr3, qilNode11, qilNode12))));
					}
				}
			}
			if (this[XmlILOptimization.CommuteDodFilter] && qilNode.NodeType == QilNodeType.Loop)
			{
				QilNode qilNode13 = qilNode[0];
				QilNode qilNode14 = qilNode[1];
				if (qilNode14.NodeType == QilNodeType.Filter)
				{
					QilNode qilNode15 = qilNode14[0];
					QilNode expr4 = qilNode14[1];
					if (qilNode15.NodeType == QilNodeType.For)
					{
						QilNode body = qilNode15[0];
						if (!OptimizerPatterns.Read(qilNode15).MatchesPattern(OptimizerPatternName.IsPositional) && !this.DependsOn(expr4, qilNode13) && !OptimizerPatterns.Read(qilNode14).MatchesPattern(OptimizerPatternName.FilterElements) && !OptimizerPatterns.Read(qilNode14).MatchesPattern(OptimizerPatternName.FilterContentKind) && !OptimizerPatterns.Read(qilNode14).MatchesPattern(OptimizerPatternName.FilterAttributeKind) && this.AllowReplace(XmlILOptimization.CommuteDodFilter, local0))
						{
							QilNode qilNode16 = this.VisitFor(this.f.For(this.VisitDocOrderDistinct(this.f.DocOrderDistinct(this.VisitLoop(this.f.Loop(qilNode13, body))))));
							return this.Replace(XmlILOptimization.CommuteDodFilter, local0, this.VisitFilter(this.f.Filter(qilNode16, this.Subs(expr4, qilNode15, qilNode16))));
						}
					}
				}
			}
			if (this[XmlILOptimization.IntroduceDod] && qilNode.NodeType == QilNodeType.Loop)
			{
				QilNode qilNode17 = qilNode[0];
				QilNode expr5 = qilNode[1];
				if (qilNode17.NodeType == QilNodeType.For)
				{
					QilNode qilNode18 = qilNode17[0];
					if (!this.IsDocOrderDistinct(qilNode18) && !OptimizerPatterns.Read(qilNode17).MatchesPattern(OptimizerPatternName.IsPositional) && qilNode18.XmlType.IsSubtypeOf(XmlQueryTypeFactory.NodeNotRtfS) && !OptimizerPatterns.Read(qilNode).MatchesPattern(OptimizerPatternName.FilterElements) && !OptimizerPatterns.Read(qilNode).MatchesPattern(OptimizerPatternName.FilterContentKind) && !OptimizerPatterns.Read(qilNode).MatchesPattern(OptimizerPatternName.FilterAttributeKind) && this.AllowReplace(XmlILOptimization.IntroduceDod, local0))
					{
						QilNode qilNode19 = this.VisitFor(this.f.For(this.VisitDocOrderDistinct(this.f.DocOrderDistinct(qilNode18))));
						return this.Replace(XmlILOptimization.IntroduceDod, local0, this.VisitDocOrderDistinct(this.f.DocOrderDistinct(this.VisitLoop(this.f.Loop(qilNode19, this.Subs(expr5, qilNode17, qilNode19))))));
					}
				}
			}
			if (this[XmlILOptimization.IntroducePrecedingDod] && qilNode.NodeType == QilNodeType.Loop)
			{
				QilNode variable2 = qilNode[0];
				QilNode qilNode20 = qilNode[1];
				if (!this.IsDocOrderDistinct(qilNode20) && this.IsStepPattern(qilNode20, QilNodeType.PrecedingSibling) && this.AllowReplace(XmlILOptimization.IntroducePrecedingDod, local0))
				{
					return this.Replace(XmlILOptimization.IntroducePrecedingDod, local0, this.VisitDocOrderDistinct(this.f.DocOrderDistinct(this.VisitLoop(this.f.Loop(variable2, this.VisitDocOrderDistinct(this.f.DocOrderDistinct(qilNode20)))))));
				}
			}
			if (this[XmlILOptimization.EliminateReturnDod] && qilNode.NodeType == QilNodeType.Loop)
			{
				QilNode variable3 = qilNode[0];
				QilNode qilNode21 = qilNode[1];
				if (qilNode21.NodeType == QilNodeType.DocOrderDistinct)
				{
					QilNode qilNode22 = qilNode21[0];
					if (!this.IsStepPattern(qilNode22, QilNodeType.PrecedingSibling) && this.AllowReplace(XmlILOptimization.EliminateReturnDod, local0))
					{
						return this.Replace(XmlILOptimization.EliminateReturnDod, local0, this.VisitDocOrderDistinct(this.f.DocOrderDistinct(this.VisitLoop(this.f.Loop(variable3, qilNode22)))));
					}
				}
			}
			if (this[XmlILOptimization.AnnotateDod] && this.AllowReplace(XmlILOptimization.AnnotateDod, local0))
			{
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.IsDocOrderDistinct);
				OptimizerPatterns.Inherit(qilNode, local0, OptimizerPatternName.SameDepth);
			}
			if (this[XmlILOptimization.AnnotateDodReverse] && this.AllowDodReverse(qilNode) && this.AllowReplace(XmlILOptimization.AnnotateDodReverse, local0))
			{
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.DodReverse);
				OptimizerPatterns.Write(local0).AddArgument(OptimizerPatternArgument.ElementQName, qilNode);
			}
			if (this[XmlILOptimization.AnnotateJoinAndDod] && qilNode.NodeType == QilNodeType.Loop)
			{
				QilNode qilNode23 = qilNode[0];
				QilNode qilNode24 = qilNode[1];
				if (qilNode23.NodeType == QilNodeType.For)
				{
					QilNode nd = qilNode23[0];
					if (this.IsDocOrderDistinct(nd) && this.AllowJoinAndDod(qilNode24) && qilNode23 == OptimizerPatterns.Read(qilNode24).GetArgument(OptimizerPatternArgument.StepInput) && this.AllowReplace(XmlILOptimization.AnnotateJoinAndDod, local0))
					{
						OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.JoinAndDod);
						OptimizerPatterns.Write(local0).AddArgument(OptimizerPatternArgument.ElementQName, qilNode24);
					}
				}
			}
			if (this[XmlILOptimization.AnnotateDodMerge] && qilNode.NodeType == QilNodeType.Loop)
			{
				QilNode qilNode25 = qilNode[1];
				if (qilNode25.NodeType == QilNodeType.Invoke && this.IsDocOrderDistinct(qilNode25) && this.AllowReplace(XmlILOptimization.AnnotateDodMerge, local0))
				{
					OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.DodMerge);
				}
			}
			return this.NoReplace(local0);
		}

		// Token: 0x0600388C RID: 14476 RVA: 0x00185DF0 File Offset: 0x001849F0
		protected override QilNode VisitFunction(QilFunction local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			QilNode qilNode3 = local0[2];
			XmlQueryType xmlType = local0.XmlType;
			if (local0.XmlType.IsSubtypeOf(XmlQueryTypeFactory.NodeS) && this[XmlILOptimization.AnnotateIndex1] && qilNode.Count == 2 && qilNode[0].XmlType.IsSubtypeOf(XmlQueryTypeFactory.Node) && qilNode[1].XmlType == XmlQueryTypeFactory.StringX && qilNode2.NodeType == QilNodeType.Filter)
			{
				QilNode qilNode4 = qilNode2[0];
				QilNode qilNode5 = qilNode2[1];
				if (qilNode4.NodeType == QilNodeType.For)
				{
					QilNode expr = qilNode4[0];
					if (qilNode5.NodeType == QilNodeType.Not)
					{
						QilNode qilNode6 = qilNode5[0];
						if (qilNode6.NodeType == QilNodeType.IsEmpty)
						{
							QilNode qilNode7 = qilNode6[0];
							if (qilNode7.NodeType == QilNodeType.Filter)
							{
								QilNode qilNode8 = qilNode7[0];
								QilNode qilNode9 = qilNode7[1];
								if (qilNode8.NodeType == QilNodeType.For)
								{
									QilNode qilNode10 = qilNode8[0];
									if (qilNode9.NodeType == QilNodeType.Eq)
									{
										QilNode qilNode11 = qilNode9[0];
										QilNode qilNode12 = qilNode9[1];
										if (qilNode11 == qilNode8 && qilNode12.NodeType == QilNodeType.Parameter && qilNode12 == qilNode[1] && this.IsDocOrderDistinct(qilNode2) && this.AllowReplace(XmlILOptimization.AnnotateIndex1, local0))
										{
											XmlILOptimizerVisitor.EqualityIndexVisitor equalityIndexVisitor = new XmlILOptimizerVisitor.EqualityIndexVisitor();
											if (equalityIndexVisitor.Scan(expr, qilNode[0], qilNode12) && equalityIndexVisitor.Scan(qilNode10, qilNode[0], qilNode12))
											{
												OptimizerPatterns optimizerPatterns = OptimizerPatterns.Write(qilNode2);
												optimizerPatterns.AddPattern(OptimizerPatternName.EqualityIndex);
												optimizerPatterns.AddArgument(OptimizerPatternArgument.StepNode, qilNode4);
												optimizerPatterns.AddArgument(OptimizerPatternArgument.StepInput, qilNode10);
											}
										}
									}
								}
							}
						}
					}
				}
			}
			if (local0.XmlType.IsSubtypeOf(XmlQueryTypeFactory.NodeS) && this[XmlILOptimization.AnnotateIndex2] && qilNode.Count == 2 && qilNode[0].XmlType == XmlQueryTypeFactory.Node && qilNode[1].XmlType == XmlQueryTypeFactory.StringX && qilNode2.NodeType == QilNodeType.Filter)
			{
				QilNode qilNode13 = qilNode2[0];
				QilNode qilNode14 = qilNode2[1];
				if (qilNode13.NodeType == QilNodeType.For)
				{
					QilNode expr2 = qilNode13[0];
					if (qilNode14.NodeType == QilNodeType.Eq)
					{
						QilNode qilNode15 = qilNode14[0];
						QilNode qilNode16 = qilNode14[1];
						if (qilNode16.NodeType == QilNodeType.Parameter && qilNode16 == qilNode[1] && this.IsDocOrderDistinct(qilNode2) && this.AllowReplace(XmlILOptimization.AnnotateIndex2, local0))
						{
							XmlILOptimizerVisitor.EqualityIndexVisitor equalityIndexVisitor2 = new XmlILOptimizerVisitor.EqualityIndexVisitor();
							if (equalityIndexVisitor2.Scan(expr2, qilNode[0], qilNode16) && equalityIndexVisitor2.Scan(qilNode15, qilNode[0], qilNode16))
							{
								OptimizerPatterns optimizerPatterns2 = OptimizerPatterns.Write(qilNode2);
								optimizerPatterns2.AddPattern(OptimizerPatternName.EqualityIndex);
								optimizerPatterns2.AddArgument(OptimizerPatternArgument.StepNode, qilNode13);
								optimizerPatterns2.AddArgument(OptimizerPatternArgument.StepInput, qilNode15);
							}
						}
					}
				}
			}
			return this.NoReplace(local0);
		}

		// Token: 0x0600388D RID: 14477 RVA: 0x00186108 File Offset: 0x00184D08
		protected override QilNode VisitInvoke(QilInvoke local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.NormalizeInvokeEmpty] && qilNode.NodeType == QilNodeType.Function)
			{
				QilNode qilNode3 = qilNode[1];
				if (qilNode3.NodeType == QilNodeType.Sequence && qilNode3.Count == 0 && this.AllowReplace(XmlILOptimization.NormalizeInvokeEmpty, local0))
				{
					return this.Replace(XmlILOptimization.NormalizeInvokeEmpty, local0, this.VisitSequence(this.f.Sequence()));
				}
			}
			if (this[XmlILOptimization.AnnotateTrackCallers] && this.AllowReplace(XmlILOptimization.AnnotateTrackCallers, local0))
			{
				XmlILConstructInfo.Write(qilNode).CallersInfo.Add(XmlILConstructInfo.Write(local0));
			}
			if (this[XmlILOptimization.AnnotateInvoke] && qilNode.NodeType == QilNodeType.Function)
			{
				QilNode ndSrc = qilNode[1];
				if (this.AllowReplace(XmlILOptimization.AnnotateInvoke, local0))
				{
					OptimizerPatterns.Inherit(ndSrc, local0, OptimizerPatternName.IsDocOrderDistinct);
					OptimizerPatterns.Inherit(ndSrc, local0, OptimizerPatternName.SameDepth);
				}
			}
			return this.NoReplace(local0);
		}

		// Token: 0x0600388E RID: 14478 RVA: 0x001861E4 File Offset: 0x00184DE4
		protected override QilNode VisitContent(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.AnnotateContent] && this.AllowReplace(XmlILOptimization.AnnotateContent, local0))
			{
				this.AddStepPattern(local0, qilNode);
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.Axis);
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.IsDocOrderDistinct);
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.SameDepth);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x0600388F RID: 14479 RVA: 0x00186284 File Offset: 0x00184E84
		protected override QilNode VisitAttribute(QilBinary local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.FoldNone] && qilNode2.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode2)));
			}
			if (this[XmlILOptimization.AnnotateAttribute] && this.AllowReplace(XmlILOptimization.AnnotateAttribute, local0))
			{
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.Axis);
				this.AddStepPattern(local0, qilNode);
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.IsDocOrderDistinct);
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.SameDepth);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003890 RID: 14480 RVA: 0x00186368 File Offset: 0x00184F68
		protected override QilNode VisitParent(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.AnnotateParent] && this.AllowReplace(XmlILOptimization.AnnotateParent, local0))
			{
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.Axis);
				this.AddStepPattern(local0, qilNode);
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.IsDocOrderDistinct);
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.SameDepth);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003891 RID: 14481 RVA: 0x00186408 File Offset: 0x00185008
		protected override QilNode VisitRoot(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.AnnotateRoot] && this.AllowReplace(XmlILOptimization.AnnotateRoot, local0))
			{
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.Axis);
				this.AddStepPattern(local0, qilNode);
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.IsDocOrderDistinct);
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.SameDepth);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003892 RID: 14482 RVA: 0x001864A8 File Offset: 0x001850A8
		protected override QilNode VisitDescendant(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.AnnotateDescendant] && this.AllowReplace(XmlILOptimization.AnnotateDescendant, local0))
			{
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.Axis);
				this.AddStepPattern(local0, qilNode);
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.IsDocOrderDistinct);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003893 RID: 14483 RVA: 0x00186538 File Offset: 0x00185138
		protected override QilNode VisitDescendantOrSelf(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.AnnotateDescendantSelf] && this.AllowReplace(XmlILOptimization.AnnotateDescendantSelf, local0))
			{
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.Axis);
				this.AddStepPattern(local0, qilNode);
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.IsDocOrderDistinct);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003894 RID: 14484 RVA: 0x001865C8 File Offset: 0x001851C8
		protected override QilNode VisitAncestor(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.AnnotateAncestor] && this.AllowReplace(XmlILOptimization.AnnotateAncestor, local0))
			{
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.Axis);
				this.AddStepPattern(local0, qilNode);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003895 RID: 14485 RVA: 0x0018664C File Offset: 0x0018524C
		protected override QilNode VisitAncestorOrSelf(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.AnnotateAncestorSelf] && this.AllowReplace(XmlILOptimization.AnnotateAncestorSelf, local0))
			{
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.Axis);
				this.AddStepPattern(local0, qilNode);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003896 RID: 14486 RVA: 0x001866D0 File Offset: 0x001852D0
		protected override QilNode VisitPreceding(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.AnnotatePreceding] && this.AllowReplace(XmlILOptimization.AnnotatePreceding, local0))
			{
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.Axis);
				this.AddStepPattern(local0, qilNode);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003897 RID: 14487 RVA: 0x00186754 File Offset: 0x00185354
		protected override QilNode VisitFollowingSibling(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.AnnotateFollowingSibling] && this.AllowReplace(XmlILOptimization.AnnotateFollowingSibling, local0))
			{
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.Axis);
				this.AddStepPattern(local0, qilNode);
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.IsDocOrderDistinct);
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.SameDepth);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003898 RID: 14488 RVA: 0x001867F4 File Offset: 0x001853F4
		protected override QilNode VisitPrecedingSibling(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.AnnotatePrecedingSibling] && this.AllowReplace(XmlILOptimization.AnnotatePrecedingSibling, local0))
			{
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.Axis);
				this.AddStepPattern(local0, qilNode);
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.SameDepth);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x06003899 RID: 14489 RVA: 0x00186888 File Offset: 0x00185488
		protected override QilNode VisitNodeRange(QilBinary local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.FoldNone] && qilNode2.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode2)));
			}
			if (this[XmlILOptimization.AnnotateNodeRange] && this.AllowReplace(XmlILOptimization.AnnotateNodeRange, local0))
			{
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.Axis);
				this.AddStepPattern(local0, qilNode);
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.IsDocOrderDistinct);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x0600389A RID: 14490 RVA: 0x0018121C File Offset: 0x0017FE1C
		protected override QilNode VisitDeref(QilBinary local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.FoldNone] && qilNode2.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode2)));
			}
			return this.NoReplace(local0);
		}

		// Token: 0x0600389B RID: 14491 RVA: 0x00186960 File Offset: 0x00185560
		protected override QilNode VisitElementCtor(QilBinary local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.FoldNone] && qilNode2.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode2)));
			}
			if (this[XmlILOptimization.AnnotateConstruction] && this.AllowReplace(XmlILOptimization.AnnotateConstruction, local0))
			{
				local0.Right = this._elemAnalyzer.Analyze(local0, qilNode2);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x0600389C RID: 14492 RVA: 0x00186A28 File Offset: 0x00185628
		protected override QilNode VisitAttributeCtor(QilBinary local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.FoldNone] && qilNode2.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode2)));
			}
			if (this[XmlILOptimization.AnnotateConstruction] && this.AllowReplace(XmlILOptimization.AnnotateConstruction, local0))
			{
				local0.Right = this._contentAnalyzer.Analyze(local0, qilNode2);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x0600389D RID: 14493 RVA: 0x00186AF0 File Offset: 0x001856F0
		protected override QilNode VisitCommentCtor(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.AnnotateConstruction] && this.AllowReplace(XmlILOptimization.AnnotateConstruction, local0))
			{
				local0.Child = this._contentAnalyzer.Analyze(local0, qilNode);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x0600389E RID: 14494 RVA: 0x00186A28 File Offset: 0x00185628
		protected override QilNode VisitPICtor(QilBinary local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.FoldNone] && qilNode2.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode2)));
			}
			if (this[XmlILOptimization.AnnotateConstruction] && this.AllowReplace(XmlILOptimization.AnnotateConstruction, local0))
			{
				local0.Right = this._contentAnalyzer.Analyze(local0, qilNode2);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x0600389F RID: 14495 RVA: 0x00186B70 File Offset: 0x00185770
		protected override QilNode VisitTextCtor(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.AnnotateConstruction] && this.AllowReplace(XmlILOptimization.AnnotateConstruction, local0))
			{
				this._contentAnalyzer.Analyze(local0, null);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x060038A0 RID: 14496 RVA: 0x00186B70 File Offset: 0x00185770
		protected override QilNode VisitRawTextCtor(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.AnnotateConstruction] && this.AllowReplace(XmlILOptimization.AnnotateConstruction, local0))
			{
				this._contentAnalyzer.Analyze(local0, null);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x060038A1 RID: 14497 RVA: 0x00186AF0 File Offset: 0x001856F0
		protected override QilNode VisitDocumentCtor(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.AnnotateConstruction] && this.AllowReplace(XmlILOptimization.AnnotateConstruction, local0))
			{
				local0.Child = this._contentAnalyzer.Analyze(local0, qilNode);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x060038A2 RID: 14498 RVA: 0x00186BEC File Offset: 0x001857EC
		protected override QilNode VisitNamespaceDecl(QilBinary local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.FoldNone] && qilNode2.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode2)));
			}
			if (XmlILConstructInfo.Read(local0).IsNamespaceInScope && this[XmlILOptimization.EliminateNamespaceDecl] && this.AllowReplace(XmlILOptimization.EliminateNamespaceDecl, local0))
			{
				return this.Replace(XmlILOptimization.EliminateNamespaceDecl, local0, this.VisitSequence(this.f.Sequence()));
			}
			if (this[XmlILOptimization.AnnotateConstruction] && this.AllowReplace(XmlILOptimization.AnnotateConstruction, local0))
			{
				this._contentAnalyzer.Analyze(local0, null);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x060038A3 RID: 14499 RVA: 0x00186CEC File Offset: 0x001858EC
		protected override QilNode VisitRtfCtor(QilBinary local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.AnnotateConstruction] && this.AllowReplace(XmlILOptimization.AnnotateConstruction, local0))
			{
				local0.Left = this._contentAnalyzer.Analyze(local0, qilNode);
			}
			if (this[XmlILOptimization.AnnotateSingleTextRtf] && qilNode.NodeType == QilNodeType.TextCtor)
			{
				QilNode arg = qilNode[0];
				if (this.AllowReplace(XmlILOptimization.AnnotateSingleTextRtf, local0))
				{
					OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.SingleTextRtf);
					OptimizerPatterns.Write(local0).AddArgument(OptimizerPatternArgument.ElementQName, arg);
					XmlILConstructInfo.Write(local0).PullFromIteratorFirst = true;
				}
			}
			return this.NoReplace(local0);
		}

		// Token: 0x060038A4 RID: 14500 RVA: 0x001812F8 File Offset: 0x0017FEF8
		protected override QilNode VisitNameOf(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			return this.NoReplace(local0);
		}

		// Token: 0x060038A5 RID: 14501 RVA: 0x001812F8 File Offset: 0x0017FEF8
		protected override QilNode VisitLocalNameOf(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			return this.NoReplace(local0);
		}

		// Token: 0x060038A6 RID: 14502 RVA: 0x001812F8 File Offset: 0x0017FEF8
		protected override QilNode VisitNamespaceUriOf(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			return this.NoReplace(local0);
		}

		// Token: 0x060038A7 RID: 14503 RVA: 0x001812F8 File Offset: 0x0017FEF8
		protected override QilNode VisitPrefixOf(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			return this.NoReplace(local0);
		}

		// Token: 0x060038A8 RID: 14504 RVA: 0x00186DC4 File Offset: 0x001859C4
		protected override QilNode VisitTypeAssert(QilTargetType local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.EliminateTypeAssert] && qilNode2.NodeType == QilNodeType.LiteralType)
			{
				XmlQueryType baseType = (XmlQueryType)((QilLiteral)qilNode2).Value;
				if (qilNode.XmlType.NeverSubtypeOf(baseType) && this.AllowReplace(XmlILOptimization.EliminateTypeAssert, local0))
				{
					return this.Replace(XmlILOptimization.EliminateTypeAssert, local0, this.VisitError(this.f.Error(this.VisitLiteralString(this.f.LiteralString(string.Empty)))));
				}
			}
			if (this[XmlILOptimization.EliminateTypeAssert] && qilNode2.NodeType == QilNodeType.LiteralType)
			{
				XmlQueryType xmlQueryType = (XmlQueryType)((QilLiteral)qilNode2).Value;
				if (qilNode.XmlType.Prime.NeverSubtypeOf(xmlQueryType.Prime) && this.AllowReplace(XmlILOptimization.EliminateTypeAssert, local0))
				{
					return this.Replace(XmlILOptimization.EliminateTypeAssert, local0, this.VisitConditional(this.f.Conditional(this.VisitIsEmpty(this.f.IsEmpty(qilNode)), this.VisitSequence(this.f.Sequence()), this.VisitError(this.f.Error(this.VisitLiteralString(this.f.LiteralString(string.Empty)))))));
				}
			}
			if (this[XmlILOptimization.EliminateTypeAssertOptional] && qilNode2.NodeType == QilNodeType.LiteralType)
			{
				XmlQueryType baseType2 = (XmlQueryType)((QilLiteral)qilNode2).Value;
				if (qilNode.XmlType.IsSubtypeOf(baseType2) && this.AllowReplace(XmlILOptimization.EliminateTypeAssertOptional, local0))
				{
					return this.Replace(XmlILOptimization.EliminateTypeAssertOptional, local0, qilNode);
				}
			}
			return this.NoReplace(local0);
		}

		// Token: 0x060038A9 RID: 14505 RVA: 0x00186F94 File Offset: 0x00185B94
		protected override QilNode VisitIsType(QilTargetType local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.EliminateIsType] && !OptimizerPatterns.Read(qilNode).MatchesPattern(OptimizerPatternName.MaybeSideEffects) && qilNode2.NodeType == QilNodeType.LiteralType)
			{
				XmlQueryType baseType = (XmlQueryType)((QilLiteral)qilNode2).Value;
				if (qilNode.XmlType.IsSubtypeOf(baseType) && this.AllowReplace(XmlILOptimization.EliminateIsType, local0))
				{
					return this.Replace(XmlILOptimization.EliminateIsType, local0, this.VisitTrue(this.f.True()));
				}
			}
			if (this[XmlILOptimization.EliminateIsType] && !OptimizerPatterns.Read(qilNode).MatchesPattern(OptimizerPatternName.MaybeSideEffects) && qilNode2.NodeType == QilNodeType.LiteralType)
			{
				XmlQueryType baseType2 = (XmlQueryType)((QilLiteral)qilNode2).Value;
				if (qilNode.XmlType.NeverSubtypeOf(baseType2) && this.AllowReplace(XmlILOptimization.EliminateIsType, local0))
				{
					return this.Replace(XmlILOptimization.EliminateIsType, local0, this.VisitFalse(this.f.False()));
				}
			}
			if (this[XmlILOptimization.EliminateIsType] && qilNode2.NodeType == QilNodeType.LiteralType)
			{
				XmlQueryType xmlQueryType = (XmlQueryType)((QilLiteral)qilNode2).Value;
				if (qilNode.XmlType.Prime.NeverSubtypeOf(xmlQueryType.Prime) && this.AllowReplace(XmlILOptimization.EliminateIsType, local0))
				{
					return this.Replace(XmlILOptimization.EliminateIsType, local0, this.VisitIsEmpty(this.f.IsEmpty(qilNode)));
				}
			}
			if (this[XmlILOptimization.EliminateIsType] && OptimizerPatterns.Read(qilNode).MatchesPattern(OptimizerPatternName.MaybeSideEffects) && qilNode2.NodeType == QilNodeType.LiteralType)
			{
				XmlQueryType baseType3 = (XmlQueryType)((QilLiteral)qilNode2).Value;
				if (qilNode.XmlType.IsSubtypeOf(baseType3) && this.AllowReplace(XmlILOptimization.EliminateIsType, local0))
				{
					return this.Replace(XmlILOptimization.EliminateIsType, local0, this.VisitLoop(this.f.Loop(this.VisitLet(this.f.Let(qilNode)), this.VisitTrue(this.f.True()))));
				}
			}
			if (this[XmlILOptimization.EliminateIsType] && OptimizerPatterns.Read(qilNode).MatchesPattern(OptimizerPatternName.MaybeSideEffects) && qilNode2.NodeType == QilNodeType.LiteralType)
			{
				XmlQueryType baseType4 = (XmlQueryType)((QilLiteral)qilNode2).Value;
				if (qilNode.XmlType.NeverSubtypeOf(baseType4) && this.AllowReplace(XmlILOptimization.EliminateIsType, local0))
				{
					return this.Replace(XmlILOptimization.EliminateIsType, local0, this.VisitLoop(this.f.Loop(this.VisitLet(this.f.Let(qilNode)), this.VisitFalse(this.f.False()))));
				}
			}
			return this.NoReplace(local0);
		}

		// Token: 0x060038AA RID: 14506 RVA: 0x0018724C File Offset: 0x00185E4C
		protected override QilNode VisitIsEmpty(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.EliminateIsEmpty] && qilNode.NodeType == QilNodeType.Sequence && qilNode.Count == 0 && this.AllowReplace(XmlILOptimization.EliminateIsEmpty, local0))
			{
				return this.Replace(XmlILOptimization.EliminateIsEmpty, local0, this.VisitTrue(this.f.True()));
			}
			if (this[XmlILOptimization.EliminateIsEmpty] && !qilNode.XmlType.MaybeEmpty && !OptimizerPatterns.Read(qilNode).MatchesPattern(OptimizerPatternName.MaybeSideEffects) && this.AllowReplace(XmlILOptimization.EliminateIsEmpty, local0))
			{
				return this.Replace(XmlILOptimization.EliminateIsEmpty, local0, this.VisitFalse(this.f.False()));
			}
			if (this[XmlILOptimization.EliminateIsEmpty] && !qilNode.XmlType.MaybeEmpty && this.AllowReplace(XmlILOptimization.EliminateIsEmpty, local0))
			{
				return this.Replace(XmlILOptimization.EliminateIsEmpty, local0, this.VisitLoop(this.f.Loop(this.VisitLet(this.f.Let(qilNode)), this.VisitFalse(this.f.False()))));
			}
			return this.NoReplace(local0);
		}

		// Token: 0x060038AB RID: 14507 RVA: 0x001812F8 File Offset: 0x0017FEF8
		protected override QilNode VisitXPathNodeValue(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			return this.NoReplace(local0);
		}

		// Token: 0x060038AC RID: 14508 RVA: 0x00187394 File Offset: 0x00185F94
		protected override QilNode VisitXPathFollowing(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.AnnotateXPathFollowing] && this.AllowReplace(XmlILOptimization.AnnotateXPathFollowing, local0))
			{
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.Axis);
				this.AddStepPattern(local0, qilNode);
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.IsDocOrderDistinct);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x060038AD RID: 14509 RVA: 0x00187424 File Offset: 0x00186024
		protected override QilNode VisitXPathPreceding(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.AnnotateXPathPreceding] && this.AllowReplace(XmlILOptimization.AnnotateXPathPreceding, local0))
			{
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.Axis);
				this.AddStepPattern(local0, qilNode);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x060038AE RID: 14510 RVA: 0x001874A8 File Offset: 0x001860A8
		protected override QilNode VisitXPathNamespace(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.AnnotateNamespace] && this.AllowReplace(XmlILOptimization.AnnotateNamespace, local0))
			{
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.Axis);
				this.AddStepPattern(local0, qilNode);
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.IsDocOrderDistinct);
				OptimizerPatterns.Write(local0).AddPattern(OptimizerPatternName.SameDepth);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x060038AF RID: 14511 RVA: 0x001812F8 File Offset: 0x0017FEF8
		protected override QilNode VisitXsltGenerateId(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			return this.NoReplace(local0);
		}

		// Token: 0x060038B0 RID: 14512 RVA: 0x00186A28 File Offset: 0x00185628
		protected override QilNode VisitXsltCopy(QilBinary local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.FoldNone] && qilNode2.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode2)));
			}
			if (this[XmlILOptimization.AnnotateConstruction] && this.AllowReplace(XmlILOptimization.AnnotateConstruction, local0))
			{
				local0.Right = this._contentAnalyzer.Analyze(local0, qilNode2);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x060038B1 RID: 14513 RVA: 0x00186B70 File Offset: 0x00185770
		protected override QilNode VisitXsltCopyOf(QilUnary local0)
		{
			QilNode qilNode = local0[0];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.AnnotateConstruction] && this.AllowReplace(XmlILOptimization.AnnotateConstruction, local0))
			{
				this._contentAnalyzer.Analyze(local0, null);
			}
			return this.NoReplace(local0);
		}

		// Token: 0x060038B2 RID: 14514 RVA: 0x00187548 File Offset: 0x00186148
		protected override QilNode VisitXsltConvert(QilTargetType local0)
		{
			QilNode qilNode = local0[0];
			QilNode qilNode2 = local0[1];
			if (this[XmlILOptimization.FoldNone] && qilNode.XmlType == XmlQueryTypeFactory.None && this.AllowReplace(XmlILOptimization.FoldNone, local0))
			{
				return this.Replace(XmlILOptimization.FoldNone, local0, this.VisitNop(this.f.Nop(qilNode)));
			}
			if (this[XmlILOptimization.FoldXsltConvertLiteral] && this.IsLiteral(qilNode) && qilNode2.NodeType == QilNodeType.LiteralType)
			{
				XmlQueryType typTarget = (XmlQueryType)((QilLiteral)qilNode2).Value;
				if (this.CanFoldXsltConvert(qilNode, typTarget) && this.AllowReplace(XmlILOptimization.FoldXsltConvertLiteral, local0))
				{
					return this.Replace(XmlILOptimization.FoldXsltConvertLiteral, local0, this.FoldXsltConvert(qilNode, typTarget));
				}
			}
			if (this[XmlILOptimization.EliminateXsltConvert] && qilNode2.NodeType == QilNodeType.LiteralType)
			{
				XmlQueryType right = (XmlQueryType)((QilLiteral)qilNode2).Value;
				if (qilNode.XmlType == right && this.AllowReplace(XmlILOptimization.EliminateXsltConvert, local0))
				{
					return this.Replace(XmlILOptimization.EliminateXsltConvert, local0, qilNode);
				}
			}
			return this.NoReplace(local0);
		}

		// Token: 0x17000E4B RID: 3659
		private bool this[XmlILOptimization ann]
		{
			get
			{
				return base.Patterns.IsSet((int)ann);
			}
		}

		// Token: 0x060038B4 RID: 14516 RVA: 0x00187656 File Offset: 0x00186256
		private bool DependsOn(QilNode expr, QilNode target)
		{
			return new XmlILOptimizerVisitor.NodeFinder().Find(expr, target);
		}

		// Token: 0x060038B5 RID: 14517 RVA: 0x00187664 File Offset: 0x00186264
		protected bool NonPositional(QilNode expr, QilNode iter)
		{
			return !new XmlILOptimizerVisitor.PositionOfFinder().Find(expr, iter);
		}

		// Token: 0x060038B6 RID: 14518 RVA: 0x00187678 File Offset: 0x00186278
		private QilNode Subs(QilNode expr, QilNode refOld, QilNode refNew)
		{
			this._subs.AddSubstitutionPair(refOld, refNew);
			QilNode result;
			if (expr is QilReference)
			{
				result = this.VisitReference(expr);
			}
			else
			{
				result = this.Visit(expr);
			}
			this._subs.RemoveLastSubstitutionPair();
			return result;
		}

		// Token: 0x060038B7 RID: 14519 RVA: 0x001876B8 File Offset: 0x001862B8
		private bool IsGlobalVariable(QilIterator iter)
		{
			return this._qil.GlobalVariableList.Contains(iter);
		}

		// Token: 0x060038B8 RID: 14520 RVA: 0x001876CB File Offset: 0x001862CB
		private bool IsGlobalValue(QilNode nd)
		{
			if (nd.NodeType == QilNodeType.Let)
			{
				return this._qil.GlobalVariableList.Contains(nd);
			}
			return nd.NodeType == QilNodeType.Parameter && this._qil.GlobalParameterList.Contains(nd);
		}

		// Token: 0x060038B9 RID: 14521 RVA: 0x00187708 File Offset: 0x00186308
		private bool IsPrimitiveNumeric(XmlQueryType typ)
		{
			return typ == XmlQueryTypeFactory.IntX || typ == XmlQueryTypeFactory.IntegerX || typ == XmlQueryTypeFactory.DecimalX || typ == XmlQueryTypeFactory.FloatX || typ == XmlQueryTypeFactory.DoubleX;
		}

		// Token: 0x060038BA RID: 14522 RVA: 0x00187764 File Offset: 0x00186364
		private bool MatchesContentTest(XmlQueryType typ)
		{
			return typ == XmlQueryTypeFactory.Element || typ == XmlQueryTypeFactory.Text || typ == XmlQueryTypeFactory.Comment || typ == XmlQueryTypeFactory.PI || typ == XmlQueryTypeFactory.Content;
		}

		// Token: 0x060038BB RID: 14523 RVA: 0x001877C0 File Offset: 0x001863C0
		private bool IsConstructedExpression(QilNode nd)
		{
			if (this._qil.IsDebug)
			{
				return true;
			}
			if (nd.XmlType.IsNode)
			{
				QilNodeType nodeType = nd.NodeType;
				if (nodeType <= QilNodeType.Loop)
				{
					switch (nodeType)
					{
					case QilNodeType.Conditional:
						break;
					case QilNodeType.Choice:
						return true;
					case QilNodeType.Length:
						return false;
					case QilNodeType.Sequence:
						if (nd.Count == 0)
						{
							return true;
						}
						using (IEnumerator<QilNode> enumerator = nd.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								QilNode nd2 = enumerator.Current;
								if (this.IsConstructedExpression(nd2))
								{
									return true;
								}
							}
							return false;
						}
						break;
					default:
						if (nodeType != QilNodeType.Loop)
						{
							return false;
						}
						return this.IsConstructedExpression(((QilLoop)nd).Body);
					}
					QilTernary qilTernary = (QilTernary)nd;
					return this.IsConstructedExpression(qilTernary.Center) || this.IsConstructedExpression(qilTernary.Right);
				}
				if (nodeType == QilNodeType.Invoke)
				{
					return !((QilInvoke)nd).Function.XmlType.IsAtomicValue;
				}
				if (nodeType - QilNodeType.ElementCtor > 7 && nodeType - QilNodeType.XsltCopy > 1)
				{
					return false;
				}
				return true;
			}
			return false;
		}

		// Token: 0x060038BC RID: 14524 RVA: 0x001878D8 File Offset: 0x001864D8
		private bool IsLiteral(QilNode nd)
		{
			QilNodeType nodeType = nd.NodeType;
			return nodeType - QilNodeType.True <= 7;
		}

		// Token: 0x060038BD RID: 14525 RVA: 0x001878F8 File Offset: 0x001864F8
		private bool AreLiteralArgs(QilNode nd)
		{
			foreach (QilNode nd2 in nd)
			{
				if (!this.IsLiteral(nd2))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060038BE RID: 14526 RVA: 0x0018794C File Offset: 0x0018654C
		private object ExtractLiteralValue(QilNode nd)
		{
			if (nd.NodeType == QilNodeType.True)
			{
				return true;
			}
			if (nd.NodeType == QilNodeType.False)
			{
				return false;
			}
			if (nd.NodeType == QilNodeType.LiteralQName)
			{
				return nd;
			}
			return ((QilLiteral)nd).Value;
		}

		// Token: 0x060038BF RID: 14527 RVA: 0x00187988 File Offset: 0x00186588
		private bool HasNestedSequence(QilNode nd)
		{
			foreach (QilNode qilNode in nd)
			{
				if (qilNode.NodeType == QilNodeType.Sequence)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060038C0 RID: 14528 RVA: 0x001879DC File Offset: 0x001865DC
		private bool AllowJoinAndDod(QilNode nd)
		{
			OptimizerPatterns optimizerPatterns = OptimizerPatterns.Read(nd);
			return (optimizerPatterns.MatchesPattern(OptimizerPatternName.FilterElements) || optimizerPatterns.MatchesPattern(OptimizerPatternName.FilterContentKind)) && (this.IsStepPattern(optimizerPatterns, QilNodeType.DescendantOrSelf) || this.IsStepPattern(optimizerPatterns, QilNodeType.Descendant) || this.IsStepPattern(optimizerPatterns, QilNodeType.Content) || this.IsStepPattern(optimizerPatterns, QilNodeType.XPathPreceding) || this.IsStepPattern(optimizerPatterns, QilNodeType.XPathFollowing) || this.IsStepPattern(optimizerPatterns, QilNodeType.FollowingSibling));
		}

		// Token: 0x060038C1 RID: 14529 RVA: 0x00187A48 File Offset: 0x00186648
		private bool AllowDodReverse(QilNode nd)
		{
			OptimizerPatterns optimizerPatterns = OptimizerPatterns.Read(nd);
			return (optimizerPatterns.MatchesPattern(OptimizerPatternName.Axis) || optimizerPatterns.MatchesPattern(OptimizerPatternName.FilterElements) || optimizerPatterns.MatchesPattern(OptimizerPatternName.FilterContentKind)) && (this.IsStepPattern(optimizerPatterns, QilNodeType.Ancestor) || this.IsStepPattern(optimizerPatterns, QilNodeType.AncestorOrSelf) || this.IsStepPattern(optimizerPatterns, QilNodeType.XPathPreceding) || this.IsStepPattern(optimizerPatterns, QilNodeType.PrecedingSibling));
		}

		// Token: 0x060038C2 RID: 14530 RVA: 0x00187AA7 File Offset: 0x001866A7
		private bool CanFoldXsltConvert(QilNode ndLiteral, XmlQueryType typTarget)
		{
			return this.FoldXsltConvert(ndLiteral, typTarget).NodeType != QilNodeType.XsltConvert;
		}

		// Token: 0x060038C3 RID: 14531 RVA: 0x00187AC0 File Offset: 0x001866C0
		private bool CanFoldXsltConvertNonLossy(QilNode ndLiteral, XmlQueryType typTarget)
		{
			QilNode qilNode = this.FoldXsltConvert(ndLiteral, typTarget);
			if (qilNode.NodeType == QilNodeType.XsltConvert)
			{
				return false;
			}
			qilNode = this.FoldXsltConvert(qilNode, ndLiteral.XmlType);
			return qilNode.NodeType != QilNodeType.XsltConvert && this.ExtractLiteralValue(ndLiteral).Equals(this.ExtractLiteralValue(qilNode));
		}

		// Token: 0x060038C4 RID: 14532 RVA: 0x00187B10 File Offset: 0x00186710
		private QilNode FoldXsltConvert(QilNode ndLiteral, XmlQueryType typTarget)
		{
			try
			{
				if (typTarget.IsAtomicValue)
				{
					XmlAtomicValue xmlAtomicValue = new XmlAtomicValue(ndLiteral.XmlType.SchemaType, this.ExtractLiteralValue(ndLiteral));
					xmlAtomicValue = XsltConvert.ConvertToType(xmlAtomicValue, typTarget);
					if (typTarget == XmlQueryTypeFactory.StringX)
					{
						return this.f.LiteralString(xmlAtomicValue.Value);
					}
					if (typTarget == XmlQueryTypeFactory.IntX)
					{
						return this.f.LiteralInt32(xmlAtomicValue.ValueAsInt);
					}
					if (typTarget == XmlQueryTypeFactory.IntegerX)
					{
						return this.f.LiteralInt64(xmlAtomicValue.ValueAsLong);
					}
					if (typTarget == XmlQueryTypeFactory.DecimalX)
					{
						return this.f.LiteralDecimal((decimal)xmlAtomicValue.ValueAs(XsltConvert.DecimalType));
					}
					if (typTarget == XmlQueryTypeFactory.DoubleX)
					{
						return this.f.LiteralDouble(xmlAtomicValue.ValueAsDouble);
					}
					if (typTarget == XmlQueryTypeFactory.BooleanX)
					{
						return xmlAtomicValue.ValueAsBoolean ? this.f.True() : this.f.False();
					}
				}
			}
			catch (OverflowException)
			{
			}
			catch (FormatException)
			{
			}
			return this.f.XsltConvert(ndLiteral, typTarget);
		}

		// Token: 0x060038C5 RID: 14533 RVA: 0x00187C7C File Offset: 0x0018687C
		private QilNode FoldComparison(QilNodeType opType, QilNode left, QilNode right)
		{
			object obj = this.ExtractLiteralValue(left);
			object obj2 = this.ExtractLiteralValue(right);
			if (left.NodeType == QilNodeType.LiteralDouble && (double.IsNaN((double)obj) || double.IsNaN((double)obj2)))
			{
				if (opType != QilNodeType.Ne)
				{
					return this.f.False();
				}
				return this.f.True();
			}
			else if (opType == QilNodeType.Eq)
			{
				if (!obj.Equals(obj2))
				{
					return this.f.False();
				}
				return this.f.True();
			}
			else if (opType == QilNodeType.Ne)
			{
				if (!obj.Equals(obj2))
				{
					return this.f.True();
				}
				return this.f.False();
			}
			else
			{
				int num;
				if (left.NodeType == QilNodeType.LiteralString)
				{
					num = string.CompareOrdinal((string)obj, (string)obj2);
				}
				else
				{
					num = ((IComparable)obj).CompareTo(obj2);
				}
				switch (opType)
				{
				case QilNodeType.Gt:
					if (num <= 0)
					{
						return this.f.False();
					}
					return this.f.True();
				case QilNodeType.Ge:
					if (num < 0)
					{
						return this.f.False();
					}
					return this.f.True();
				case QilNodeType.Lt:
					if (num >= 0)
					{
						return this.f.False();
					}
					return this.f.True();
				case QilNodeType.Le:
					if (num > 0)
					{
						return this.f.False();
					}
					return this.f.True();
				default:
					return null;
				}
			}
		}

		// Token: 0x060038C6 RID: 14534 RVA: 0x00187DDD File Offset: 0x001869DD
		private bool CanFoldArithmetic(QilNodeType opType, QilLiteral left, QilLiteral right)
		{
			return this.FoldArithmetic(opType, left, right) is QilLiteral;
		}

		// Token: 0x060038C7 RID: 14535 RVA: 0x00187DF0 File Offset: 0x001869F0
		private QilNode FoldArithmetic(QilNodeType opType, QilLiteral left, QilLiteral right)
		{
			checked
			{
				try
				{
					switch (left.NodeType)
					{
					case QilNodeType.LiteralInt32:
					{
						int num = left;
						int num2 = right;
						switch (opType)
						{
						case QilNodeType.Add:
							return this.f.LiteralInt32(num + num2);
						case QilNodeType.Subtract:
							return this.f.LiteralInt32(num - num2);
						case QilNodeType.Multiply:
							return this.f.LiteralInt32(num * num2);
						case QilNodeType.Divide:
							return this.f.LiteralInt32(num / num2);
						case QilNodeType.Modulo:
							return this.f.LiteralInt32(num % num2);
						}
						break;
					}
					case QilNodeType.LiteralInt64:
					{
						long num3 = left;
						long num4 = right;
						switch (opType)
						{
						case QilNodeType.Add:
							return this.f.LiteralInt64(num3 + num4);
						case QilNodeType.Subtract:
							return this.f.LiteralInt64(num3 - num4);
						case QilNodeType.Multiply:
							return this.f.LiteralInt64(num3 * num4);
						case QilNodeType.Divide:
							return this.f.LiteralInt64(num3 / num4);
						case QilNodeType.Modulo:
							return this.f.LiteralInt64(num3 % num4);
						}
						break;
					}
					case QilNodeType.LiteralDouble:
					{
						double num5 = left;
						double num6 = right;
						unchecked
						{
							switch (opType)
							{
							case QilNodeType.Add:
								return this.f.LiteralDouble(num5 + num6);
							case QilNodeType.Subtract:
								return this.f.LiteralDouble(num5 - num6);
							case QilNodeType.Multiply:
								return this.f.LiteralDouble(num5 * num6);
							case QilNodeType.Divide:
								return this.f.LiteralDouble(num5 / num6);
							case QilNodeType.Modulo:
								return this.f.LiteralDouble(num5 % num6);
							}
							break;
						}
					}
					case QilNodeType.LiteralDecimal:
					{
						decimal d = left;
						decimal d2 = right;
						switch (opType)
						{
						case QilNodeType.Add:
							return this.f.LiteralDecimal(d + d2);
						case QilNodeType.Subtract:
							return this.f.LiteralDecimal(d - d2);
						case QilNodeType.Multiply:
							return this.f.LiteralDecimal(d * d2);
						case QilNodeType.Divide:
							return this.f.LiteralDecimal(d / d2);
						case QilNodeType.Modulo:
							return this.f.LiteralDecimal(d % d2);
						}
						break;
					}
					}
				}
				catch (OverflowException)
				{
				}
				catch (DivideByZeroException)
				{
				}
				switch (opType)
				{
				case QilNodeType.Add:
					return this.f.Add(left, right);
				case QilNodeType.Subtract:
					return this.f.Subtract(left, right);
				case QilNodeType.Multiply:
					return this.f.Multiply(left, right);
				case QilNodeType.Divide:
					return this.f.Divide(left, right);
				case QilNodeType.Modulo:
					return this.f.Modulo(left, right);
				default:
					return null;
				}
				QilNode result;
				return result;
			}
		}

		// Token: 0x060038C8 RID: 14536 RVA: 0x00188148 File Offset: 0x00186D48
		private void AddStepPattern(QilNode nd, QilNode input)
		{
			OptimizerPatterns optimizerPatterns = OptimizerPatterns.Write(nd);
			optimizerPatterns.AddPattern(OptimizerPatternName.Step);
			optimizerPatterns.AddArgument(OptimizerPatternArgument.StepNode, nd);
			optimizerPatterns.AddArgument(OptimizerPatternArgument.StepInput, input);
		}

		// Token: 0x060038C9 RID: 14537 RVA: 0x00188174 File Offset: 0x00186D74
		private bool IsDocOrderDistinct(QilNode nd)
		{
			return OptimizerPatterns.Read(nd).MatchesPattern(OptimizerPatternName.IsDocOrderDistinct);
		}

		// Token: 0x060038CA RID: 14538 RVA: 0x00188182 File Offset: 0x00186D82
		private bool IsStepPattern(QilNode nd, QilNodeType stepType)
		{
			return this.IsStepPattern(OptimizerPatterns.Read(nd), stepType);
		}

		// Token: 0x060038CB RID: 14539 RVA: 0x00188191 File Offset: 0x00186D91
		private bool IsStepPattern(OptimizerPatterns patt, QilNodeType stepType)
		{
			return patt.MatchesPattern(OptimizerPatternName.Step) && ((QilNode)patt.GetArgument(OptimizerPatternArgument.StepNode)).NodeType == stepType;
		}

		// Token: 0x060038CC RID: 14540 RVA: 0x001881B4 File Offset: 0x00186DB4
		private static void EliminateUnusedGlobals(IList<QilNode> globals)
		{
			int num = 0;
			for (int i = 0; i < globals.Count; i++)
			{
				QilNode qilNode = globals[i];
				bool flag;
				if (qilNode.NodeType == QilNodeType.Function)
				{
					flag = (XmlILConstructInfo.Read(qilNode).CallersInfo.Count != 0);
				}
				else
				{
					OptimizerPatterns optimizerPatterns = OptimizerPatterns.Read(qilNode);
					flag = (optimizerPatterns.MatchesPattern(OptimizerPatternName.IsReferenced) || optimizerPatterns.MatchesPattern(OptimizerPatternName.MaybeSideEffects));
				}
				if (flag)
				{
					if (num < i)
					{
						globals[num] = globals[i];
					}
					num++;
				}
			}
			for (int j = globals.Count - 1; j >= num; j--)
			{
				globals.RemoveAt(j);
			}
		}

		// Token: 0x0400201C RID: 8220
		private static readonly QilPatternVisitor.QilPatterns s_patternsNoOpt = XmlILOptimizerVisitor.CreatePatternsNoOpt();

		// Token: 0x0400201D RID: 8221
		private static readonly QilPatternVisitor.QilPatterns s_patternsOpt = new QilPatternVisitor.QilPatterns(141, true);

		// Token: 0x0400201E RID: 8222
		private readonly QilExpression _qil;

		// Token: 0x0400201F RID: 8223
		private readonly XmlILElementAnalyzer _elemAnalyzer;

		// Token: 0x04002020 RID: 8224
		private readonly XmlILStateAnalyzer _contentAnalyzer;

		// Token: 0x04002021 RID: 8225
		private readonly XmlILNamespaceAnalyzer _nmspAnalyzer;

		// Token: 0x04002022 RID: 8226
		private readonly XmlILOptimizerVisitor.NodeCounter _nodeCounter = new XmlILOptimizerVisitor.NodeCounter();

		// Token: 0x04002023 RID: 8227
		private readonly SubstitutionList _subs = new SubstitutionList();

		// Token: 0x0200056C RID: 1388
		private class NodeCounter : QilVisitor
		{
			// Token: 0x060038CE RID: 14542 RVA: 0x00188270 File Offset: 0x00186E70
			public int Count(QilNode expr, QilNode target)
			{
				this.cnt = 0;
				this.target = target;
				this.Visit(expr);
				return this.cnt;
			}

			// Token: 0x060038CF RID: 14543 RVA: 0x0018828E File Offset: 0x00186E8E
			protected override QilNode Visit(QilNode n)
			{
				if (n == null)
				{
					return null;
				}
				if (n == this.target)
				{
					this.cnt++;
				}
				return this.VisitChildren(n);
			}

			// Token: 0x060038D0 RID: 14544 RVA: 0x001882B3 File Offset: 0x00186EB3
			protected override QilNode VisitReference(QilNode n)
			{
				if (n == this.target)
				{
					this.cnt++;
				}
				return n;
			}

			// Token: 0x04002024 RID: 8228
			protected QilNode target;

			// Token: 0x04002025 RID: 8229
			protected int cnt;
		}

		// Token: 0x0200056D RID: 1389
		private class NodeFinder : QilVisitor
		{
			// Token: 0x060038D2 RID: 14546 RVA: 0x001882CD File Offset: 0x00186ECD
			public bool Find(QilNode expr, QilNode target)
			{
				this.result = false;
				this.target = target;
				this.parent = null;
				this.VisitAssumeReference(expr);
				return this.result;
			}

			// Token: 0x060038D3 RID: 14547 RVA: 0x001882F4 File Offset: 0x00186EF4
			protected override QilNode Visit(QilNode expr)
			{
				if (!this.result)
				{
					if (expr == this.target)
					{
						this.result = this.OnFound(expr);
					}
					if (!this.result)
					{
						QilNode qilNode = this.parent;
						this.parent = expr;
						this.VisitChildren(expr);
						this.parent = qilNode;
					}
				}
				return expr;
			}

			// Token: 0x060038D4 RID: 14548 RVA: 0x00188345 File Offset: 0x00186F45
			protected override QilNode VisitReference(QilNode expr)
			{
				if (expr == this.target)
				{
					this.result = this.OnFound(expr);
				}
				return expr;
			}

			// Token: 0x060038D5 RID: 14549 RVA: 0x0007108E File Offset: 0x0006FC8E
			protected virtual bool OnFound(QilNode expr)
			{
				return true;
			}

			// Token: 0x04002026 RID: 8230
			protected bool result;

			// Token: 0x04002027 RID: 8231
			protected QilNode target;

			// Token: 0x04002028 RID: 8232
			protected QilNode parent;
		}

		// Token: 0x0200056E RID: 1390
		private class PositionOfFinder : XmlILOptimizerVisitor.NodeFinder
		{
			// Token: 0x060038D7 RID: 14551 RVA: 0x0018835E File Offset: 0x00186F5E
			protected override bool OnFound(QilNode expr)
			{
				return this.parent != null && this.parent.NodeType == QilNodeType.PositionOf;
			}
		}

		// Token: 0x0200056F RID: 1391
		private class EqualityIndexVisitor : QilVisitor
		{
			// Token: 0x060038D9 RID: 14553 RVA: 0x00188381 File Offset: 0x00186F81
			public bool Scan(QilNode expr, QilNode ctxt, QilNode key)
			{
				this.result = true;
				this.ctxt = ctxt;
				this.key = key;
				this.Visit(expr);
				return this.result;
			}

			// Token: 0x060038DA RID: 14554 RVA: 0x001883A6 File Offset: 0x00186FA6
			protected override QilNode VisitReference(QilNode expr)
			{
				if (this.result && (expr == this.key || expr == this.ctxt))
				{
					this.result = false;
					return expr;
				}
				return expr;
			}

			// Token: 0x060038DB RID: 14555 RVA: 0x001883CC File Offset: 0x00186FCC
			protected override QilNode VisitRoot(QilUnary root)
			{
				if (root.Child == this.ctxt)
				{
					return root;
				}
				return this.VisitChildren(root);
			}

			// Token: 0x04002029 RID: 8233
			protected bool result;

			// Token: 0x0400202A RID: 8234
			protected QilNode ctxt;

			// Token: 0x0400202B RID: 8235
			protected QilNode key;
		}
	}
}
