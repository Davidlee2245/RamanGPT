using System;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x02000541 RID: 1345
	internal abstract class QilPatternVisitor : QilReplaceVisitor
	{
		// Token: 0x060035CB RID: 13771 RVA: 0x00179981 File Offset: 0x00178581
		public QilPatternVisitor(QilPatternVisitor.QilPatterns patterns, QilFactory f) : base(f)
		{
			this.Patterns = patterns;
		}

		// Token: 0x17000E06 RID: 3590
		// (get) Token: 0x060035CC RID: 13772 RVA: 0x0017999C File Offset: 0x0017859C
		// (set) Token: 0x060035CD RID: 13773 RVA: 0x001799A4 File Offset: 0x001785A4
		public QilPatternVisitor.QilPatterns Patterns { get; set; }

		// Token: 0x17000E07 RID: 3591
		// (get) Token: 0x060035CE RID: 13774 RVA: 0x001799AD File Offset: 0x001785AD
		public int Threshold { get; } = int.MaxValue;

		// Token: 0x17000E08 RID: 3592
		// (get) Token: 0x060035CF RID: 13775 RVA: 0x001799B5 File Offset: 0x001785B5
		// (set) Token: 0x060035D0 RID: 13776 RVA: 0x001799BD File Offset: 0x001785BD
		public int ReplacementCount { get; private set; }

		// Token: 0x17000E09 RID: 3593
		// (set) Token: 0x060035D1 RID: 13777 RVA: 0x001799C6 File Offset: 0x001785C6
		private int LastReplacement
		{
			[CompilerGenerated]
			set
			{
				this.<LastReplacement>k__BackingField = value;
			}
		}

		// Token: 0x17000E0A RID: 3594
		// (get) Token: 0x060035D2 RID: 13778 RVA: 0x001799CF File Offset: 0x001785CF
		public bool Matching
		{
			get
			{
				return this.ReplacementCount < this.Threshold;
			}
		}

		// Token: 0x060035D3 RID: 13779 RVA: 0x001799E0 File Offset: 0x001785E0
		protected virtual bool AllowReplace(int pattern, QilNode original)
		{
			if (this.Matching)
			{
				int replacementCount = this.ReplacementCount;
				this.ReplacementCount = replacementCount + 1;
				this.LastReplacement = pattern;
				return true;
			}
			return false;
		}

		// Token: 0x060035D4 RID: 13780 RVA: 0x00179A0F File Offset: 0x0017860F
		protected virtual QilNode Replace(int pattern, QilNode original, QilNode replacement)
		{
			replacement.SourceLine = original.SourceLine;
			return replacement;
		}

		// Token: 0x060035D5 RID: 13781 RVA: 0x00071083 File Offset: 0x0006FC83
		[return: NotNullIfNotNull("node")]
		protected virtual QilNode NoReplace(QilNode node)
		{
			return node;
		}

		// Token: 0x060035D6 RID: 13782 RVA: 0x00179A1E File Offset: 0x0017861E
		protected override QilNode Visit(QilNode node)
		{
			if (node == null)
			{
				return this.VisitNull();
			}
			node = this.VisitChildren(node);
			return base.Visit(node);
		}

		// Token: 0x060035D7 RID: 13783 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitQilExpression(QilExpression n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035D8 RID: 13784 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitFunctionList(QilList n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035D9 RID: 13785 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitGlobalVariableList(QilList n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035DA RID: 13786 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitGlobalParameterList(QilList n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035DB RID: 13787 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitActualParameterList(QilList n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035DC RID: 13788 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitFormalParameterList(QilList n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035DD RID: 13789 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitSortKeyList(QilList n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035DE RID: 13790 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitBranchList(QilList n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035DF RID: 13791 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitOptimizeBarrier(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035E0 RID: 13792 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitUnknown(QilNode n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035E1 RID: 13793 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitDataSource(QilDataSource n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035E2 RID: 13794 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitNop(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035E3 RID: 13795 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitError(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035E4 RID: 13796 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitWarning(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035E5 RID: 13797 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitFor(QilIterator n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035E6 RID: 13798 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitForReference(QilIterator n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035E7 RID: 13799 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitLet(QilIterator n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035E8 RID: 13800 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitLetReference(QilIterator n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035E9 RID: 13801 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitParameter(QilParameter n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035EA RID: 13802 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitParameterReference(QilParameter n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035EB RID: 13803 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitPositionOf(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035EC RID: 13804 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitTrue(QilNode n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035ED RID: 13805 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitFalse(QilNode n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035EE RID: 13806 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitLiteralString(QilLiteral n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035EF RID: 13807 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitLiteralInt32(QilLiteral n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035F0 RID: 13808 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitLiteralInt64(QilLiteral n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035F1 RID: 13809 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitLiteralDouble(QilLiteral n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035F2 RID: 13810 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitLiteralDecimal(QilLiteral n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035F3 RID: 13811 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitLiteralQName(QilName n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035F4 RID: 13812 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitLiteralType(QilLiteral n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035F5 RID: 13813 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitLiteralObject(QilLiteral n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035F6 RID: 13814 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitAnd(QilBinary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035F7 RID: 13815 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitOr(QilBinary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035F8 RID: 13816 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitNot(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035F9 RID: 13817 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitConditional(QilTernary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035FA RID: 13818 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitChoice(QilChoice n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035FB RID: 13819 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitLength(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035FC RID: 13820 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitSequence(QilList n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035FD RID: 13821 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitUnion(QilBinary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035FE RID: 13822 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitIntersection(QilBinary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x060035FF RID: 13823 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitDifference(QilBinary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003600 RID: 13824 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitAverage(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003601 RID: 13825 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitSum(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003602 RID: 13826 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitMinimum(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003603 RID: 13827 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitMaximum(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003604 RID: 13828 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitNegate(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003605 RID: 13829 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitAdd(QilBinary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003606 RID: 13830 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitSubtract(QilBinary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003607 RID: 13831 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitMultiply(QilBinary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003608 RID: 13832 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitDivide(QilBinary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003609 RID: 13833 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitModulo(QilBinary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x0600360A RID: 13834 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitStrLength(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x0600360B RID: 13835 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitStrConcat(QilStrConcat n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x0600360C RID: 13836 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitStrParseQName(QilBinary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x0600360D RID: 13837 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitNe(QilBinary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x0600360E RID: 13838 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitEq(QilBinary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x0600360F RID: 13839 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitGt(QilBinary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003610 RID: 13840 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitGe(QilBinary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003611 RID: 13841 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitLt(QilBinary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003612 RID: 13842 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitLe(QilBinary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003613 RID: 13843 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitIs(QilBinary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003614 RID: 13844 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitAfter(QilBinary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003615 RID: 13845 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitBefore(QilBinary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003616 RID: 13846 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitLoop(QilLoop n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003617 RID: 13847 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitFilter(QilLoop n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003618 RID: 13848 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitSort(QilLoop n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003619 RID: 13849 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitSortKey(QilSortKey n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x0600361A RID: 13850 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitDocOrderDistinct(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x0600361B RID: 13851 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitFunction(QilFunction n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x0600361C RID: 13852 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitFunctionReference(QilFunction n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x0600361D RID: 13853 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitInvoke(QilInvoke n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x0600361E RID: 13854 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitContent(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x0600361F RID: 13855 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitAttribute(QilBinary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003620 RID: 13856 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitParent(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003621 RID: 13857 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitRoot(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003622 RID: 13858 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitXmlContext(QilNode n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003623 RID: 13859 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitDescendant(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003624 RID: 13860 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitDescendantOrSelf(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003625 RID: 13861 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitAncestor(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003626 RID: 13862 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitAncestorOrSelf(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003627 RID: 13863 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitPreceding(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003628 RID: 13864 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitFollowingSibling(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003629 RID: 13865 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitPrecedingSibling(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x0600362A RID: 13866 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitNodeRange(QilBinary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x0600362B RID: 13867 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitDeref(QilBinary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x0600362C RID: 13868 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitElementCtor(QilBinary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x0600362D RID: 13869 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitAttributeCtor(QilBinary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x0600362E RID: 13870 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitCommentCtor(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x0600362F RID: 13871 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitPICtor(QilBinary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003630 RID: 13872 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitTextCtor(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003631 RID: 13873 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitRawTextCtor(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003632 RID: 13874 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitDocumentCtor(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003633 RID: 13875 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitNamespaceDecl(QilBinary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003634 RID: 13876 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitRtfCtor(QilBinary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003635 RID: 13877 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitNameOf(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003636 RID: 13878 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitLocalNameOf(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003637 RID: 13879 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitNamespaceUriOf(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003638 RID: 13880 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitPrefixOf(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003639 RID: 13881 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitTypeAssert(QilTargetType n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x0600363A RID: 13882 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitIsType(QilTargetType n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x0600363B RID: 13883 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitIsEmpty(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x0600363C RID: 13884 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitXPathNodeValue(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x0600363D RID: 13885 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitXPathFollowing(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x0600363E RID: 13886 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitXPathPreceding(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x0600363F RID: 13887 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitXPathNamespace(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003640 RID: 13888 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitXsltGenerateId(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003641 RID: 13889 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitXsltInvokeLateBound(QilInvokeLateBound n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003642 RID: 13890 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitXsltInvokeEarlyBound(QilInvokeEarlyBound n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003643 RID: 13891 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitXsltCopy(QilBinary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003644 RID: 13892 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitXsltCopyOf(QilUnary n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x06003645 RID: 13893 RVA: 0x00179A3A File Offset: 0x0017863A
		protected override QilNode VisitXsltConvert(QilTargetType n)
		{
			return this.NoReplace(n);
		}

		// Token: 0x02000542 RID: 1346
		internal sealed class QilPatterns
		{
			// Token: 0x06003646 RID: 13894 RVA: 0x00179A43 File Offset: 0x00178643
			public QilPatterns(int szBits, bool allSet)
			{
				this._bits = new BitArray(szBits, allSet);
			}

			// Token: 0x06003647 RID: 13895 RVA: 0x00179A58 File Offset: 0x00178658
			public void Add(int i)
			{
				this._bits.Set(i, true);
			}

			// Token: 0x06003648 RID: 13896 RVA: 0x00179A67 File Offset: 0x00178667
			public bool IsSet(int i)
			{
				return this._bits[i];
			}

			// Token: 0x04001E01 RID: 7681
			private readonly BitArray _bits;
		}
	}
}
