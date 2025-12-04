using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Reflection.Emit;
using System.Xml.Schema;
using System.Xml.XPath;
using System.Xml.Xsl.Qil;
using System.Xml.Xsl.Runtime;

namespace System.Xml.Xsl.IlGen
{
	// Token: 0x02000571 RID: 1393
	internal class XmlILVisitor : QilVisitor
	{
		// Token: 0x060038DF RID: 14559 RVA: 0x00188A7C File Offset: 0x0018767C
		public void Visit(QilExpression qil, GenerateHelper helper, MethodInfo methRoot)
		{
			this._qil = qil;
			this._helper = helper;
			this._iterNested = null;
			this._indexId = 0;
			this.PrepareGlobalValues(qil.GlobalParameterList);
			this.PrepareGlobalValues(qil.GlobalVariableList);
			this.VisitGlobalValues(qil.GlobalParameterList);
			this.VisitGlobalValues(qil.GlobalVariableList);
			foreach (QilNode qilNode in qil.FunctionList)
			{
				QilFunction ndFunc = (QilFunction)qilNode;
				this.Function(ndFunc);
			}
			this._helper.MethodBegin(methRoot, null, true);
			this.StartNestedIterator(qil.Root);
			this.Visit(qil.Root);
			this.EndNestedIterator(qil.Root);
			this._helper.MethodEnd();
		}

		// Token: 0x060038E0 RID: 14560 RVA: 0x00188B58 File Offset: 0x00187758
		private void PrepareGlobalValues(QilList globalIterators)
		{
			foreach (QilNode qilNode in globalIterators)
			{
				QilIterator qilIterator = (QilIterator)qilNode;
				MethodInfo functionBinding = XmlILAnnotation.Write(qilIterator).FunctionBinding;
				IteratorDescriptor iteratorDescriptor = new IteratorDescriptor(this._helper);
				iteratorDescriptor.Storage = StorageDescriptor.Global(functionBinding, this.GetItemStorageType(qilIterator), !qilIterator.XmlType.IsSingleton);
				XmlILAnnotation.Write(qilIterator).CachedIteratorDescriptor = iteratorDescriptor;
			}
		}

		// Token: 0x060038E1 RID: 14561 RVA: 0x00188BE4 File Offset: 0x001877E4
		private void VisitGlobalValues(QilList globalIterators)
		{
			foreach (QilNode qilNode in globalIterators)
			{
				QilIterator qilIterator = (QilIterator)qilNode;
				QilParameter qilParameter = qilIterator as QilParameter;
				MethodInfo globalLocation = XmlILAnnotation.Write(qilIterator).CachedIteratorDescriptor.Storage.GlobalLocation;
				bool isCached = !qilIterator.XmlType.IsSingleton;
				int num = this._helper.StaticData.DeclareGlobalValue(qilIterator.DebugName);
				this._helper.MethodBegin(globalLocation, qilIterator.SourceLine, false);
				Label label = this._helper.DefineLabel();
				Label label2 = this._helper.DefineLabel();
				this._helper.LoadQueryRuntime();
				this._helper.LoadInteger(num);
				this._helper.Call(XmlILMethods.GlobalComputed);
				this._helper.Emit(OpCodes.Brtrue, label);
				this.StartNestedIterator(qilIterator);
				if (qilParameter != null)
				{
					LocalBuilder locBldr = this._helper.DeclareLocal("$$$param", typeof(object));
					this._helper.CallGetParameter(qilParameter.Name.LocalName, qilParameter.Name.NamespaceUri);
					this._helper.Emit(OpCodes.Stloc, locBldr);
					this._helper.Emit(OpCodes.Ldloc, locBldr);
					this._helper.Emit(OpCodes.Brfalse, label2);
					this._helper.LoadQueryRuntime();
					this._helper.LoadInteger(num);
					this._helper.LoadQueryRuntime();
					this._helper.LoadInteger(this._helper.StaticData.DeclareXmlType(XmlQueryTypeFactory.ItemS));
					this._helper.Emit(OpCodes.Ldloc, locBldr);
					this._helper.Call(XmlILMethods.ChangeTypeXsltResult);
					this._helper.CallSetGlobalValue(typeof(object));
					this._helper.EmitUnconditionalBranch(OpCodes.Br, label);
				}
				this._helper.MarkLabel(label2);
				if (qilIterator.Binding != null)
				{
					this._helper.LoadQueryRuntime();
					this._helper.LoadInteger(num);
					this.NestedVisitEnsureStack(qilIterator.Binding, this.GetItemStorageType(qilIterator), isCached);
					this._helper.CallSetGlobalValue(this.GetStorageType(qilIterator));
				}
				else
				{
					this._helper.LoadQueryRuntime();
					GenerateHelper helper = this._helper;
					OpCode ldstr = OpCodes.Ldstr;
					string xmlIl_UnknownParam = SR.XmlIl_UnknownParam;
					object[] args = new string[]
					{
						qilParameter.Name.LocalName,
						qilParameter.Name.NamespaceUri
					};
					helper.Emit(ldstr, SR.Format(xmlIl_UnknownParam, args));
					this._helper.Call(XmlILMethods.ThrowException);
				}
				this.EndNestedIterator(qilIterator);
				this._helper.MarkLabel(label);
				this._helper.CallGetGlobalValue(num, this.GetStorageType(qilIterator));
				this._helper.MethodEnd();
			}
		}

		// Token: 0x060038E2 RID: 14562 RVA: 0x00188EEC File Offset: 0x00187AEC
		private void Function(QilFunction ndFunc)
		{
			foreach (QilNode qilNode in ndFunc.Arguments)
			{
				QilIterator qilIterator = (QilIterator)qilNode;
				IteratorDescriptor iteratorDescriptor = new IteratorDescriptor(this._helper);
				int num = XmlILAnnotation.Write(qilIterator).ArgumentPosition + 1;
				iteratorDescriptor.Storage = StorageDescriptor.Parameter(num, this.GetItemStorageType(qilIterator), !qilIterator.XmlType.IsSingleton);
				XmlILAnnotation.Write(qilIterator).CachedIteratorDescriptor = iteratorDescriptor;
			}
			MethodInfo functionBinding = XmlILAnnotation.Write(ndFunc).FunctionBinding;
			bool flag = XmlILConstructInfo.Read(ndFunc).ConstructMethod == XmlILConstructMethod.Writer;
			this._helper.MethodBegin(functionBinding, ndFunc.SourceLine, flag);
			foreach (QilNode qilNode2 in ndFunc.Arguments)
			{
				QilIterator qilIterator2 = (QilIterator)qilNode2;
				if (this._qil.IsDebug && qilIterator2.SourceLine != null)
				{
					this._helper.DebugSequencePoint(qilIterator2.SourceLine);
				}
				if (qilIterator2.Binding != null)
				{
					int num = (qilIterator2.Annotation as XmlILAnnotation).ArgumentPosition + 1;
					Label label = this._helper.DefineLabel();
					this._helper.LoadQueryRuntime();
					this._helper.LoadParameter(num);
					this._helper.LoadInteger(29);
					this._helper.Call(XmlILMethods.SeqMatchesCode);
					this._helper.Emit(OpCodes.Brfalse, label);
					this.StartNestedIterator(qilIterator2);
					this.NestedVisitEnsureStack(qilIterator2.Binding, this.GetItemStorageType(qilIterator2), !qilIterator2.XmlType.IsSingleton);
					this.EndNestedIterator(qilIterator2);
					this._helper.SetParameter(num);
					this._helper.MarkLabel(label);
				}
			}
			this.StartNestedIterator(ndFunc);
			if (flag)
			{
				this.NestedVisit(ndFunc.Definition);
			}
			else
			{
				this.NestedVisitEnsureStack(ndFunc.Definition, this.GetItemStorageType(ndFunc), !ndFunc.XmlType.IsSingleton);
			}
			this.EndNestedIterator(ndFunc);
			this._helper.MethodEnd();
		}

		// Token: 0x060038E3 RID: 14563 RVA: 0x0018914C File Offset: 0x00187D4C
		protected override QilNode Visit(QilNode nd)
		{
			if (nd == null)
			{
				return null;
			}
			if (this._qil.IsDebug && nd.SourceLine != null && !(nd is QilIterator))
			{
				this._helper.DebugSequencePoint(nd.SourceLine);
			}
			switch (XmlILConstructInfo.Read(nd).ConstructMethod)
			{
			case XmlILConstructMethod.WriterThenIterator:
				this.NestedConstruction(nd);
				return nd;
			case XmlILConstructMethod.IteratorThenWriter:
				this.CopySequence(nd);
				return nd;
			}
			base.Visit(nd);
			return nd;
		}

		// Token: 0x060038E4 RID: 14564 RVA: 0x00071083 File Offset: 0x0006FC83
		protected override QilNode VisitChildren(QilNode parent)
		{
			return parent;
		}

		// Token: 0x060038E5 RID: 14565 RVA: 0x001891CB File Offset: 0x00187DCB
		private void NestedConstruction(QilNode nd)
		{
			this._helper.CallStartSequenceConstruction();
			base.Visit(nd);
			this._helper.CallEndSequenceConstruction();
			this._iterCurr.Storage = StorageDescriptor.Stack(typeof(XPathItem), true);
		}

		// Token: 0x060038E6 RID: 14566 RVA: 0x00189208 File Offset: 0x00187E08
		private void CopySequence(QilNode nd)
		{
			XmlQueryType xmlType = nd.XmlType;
			bool hasOnEnd;
			Label lblOnEnd;
			this.StartWriterLoop(nd, out hasOnEnd, out lblOnEnd);
			if (xmlType.IsSingleton)
			{
				this._helper.LoadQueryOutput();
				base.Visit(nd);
				this._iterCurr.EnsureItemStorageType(nd.XmlType, typeof(XPathItem));
			}
			else
			{
				base.Visit(nd);
				this._iterCurr.EnsureItemStorageType(nd.XmlType, typeof(XPathItem));
				this._iterCurr.EnsureNoStackNoCache("$$$copyTemp");
				this._helper.LoadQueryOutput();
			}
			this._iterCurr.EnsureStackNoCache();
			this._helper.Call(XmlILMethods.WriteItem);
			this.EndWriterLoop(nd, hasOnEnd, lblOnEnd);
		}

		// Token: 0x060038E7 RID: 14567 RVA: 0x001892C4 File Offset: 0x00187EC4
		protected override QilNode VisitDataSource(QilDataSource ndSrc)
		{
			this._helper.LoadQueryContext();
			this.NestedVisitEnsureStack(ndSrc.Name);
			this.NestedVisitEnsureStack(ndSrc.BaseUri);
			this._helper.Call(XmlILMethods.GetDataSource);
			LocalBuilder localBuilder = this._helper.DeclareLocal("$$$navDoc", typeof(XPathNavigator));
			this._helper.Emit(OpCodes.Stloc, localBuilder);
			this._helper.Emit(OpCodes.Ldloc, localBuilder);
			this._helper.Emit(OpCodes.Brfalse, this._iterCurr.GetLabelNext());
			this._iterCurr.Storage = StorageDescriptor.Local(localBuilder, typeof(XPathNavigator), false);
			return ndSrc;
		}

		// Token: 0x060038E8 RID: 14568 RVA: 0x00189379 File Offset: 0x00187F79
		protected override QilNode VisitNop(QilUnary ndNop)
		{
			return this.Visit(ndNop.Child);
		}

		// Token: 0x060038E9 RID: 14569 RVA: 0x00189379 File Offset: 0x00187F79
		protected override QilNode VisitOptimizeBarrier(QilUnary ndBarrier)
		{
			return this.Visit(ndBarrier.Child);
		}

		// Token: 0x060038EA RID: 14570 RVA: 0x00189388 File Offset: 0x00187F88
		protected override QilNode VisitError(QilUnary ndErr)
		{
			this._helper.LoadQueryRuntime();
			this.NestedVisitEnsureStack(ndErr.Child);
			this._helper.Call(XmlILMethods.ThrowException);
			if (XmlILConstructInfo.Read(ndErr).ConstructMethod == XmlILConstructMethod.Writer)
			{
				this._iterCurr.Storage = StorageDescriptor.None();
			}
			else
			{
				this._helper.Emit(OpCodes.Ldnull);
				this._iterCurr.Storage = StorageDescriptor.Stack(typeof(XPathItem), false);
			}
			return ndErr;
		}

		// Token: 0x060038EB RID: 14571 RVA: 0x00189408 File Offset: 0x00188008
		protected override QilNode VisitWarning(QilUnary ndWarning)
		{
			this._helper.LoadQueryRuntime();
			this.NestedVisitEnsureStack(ndWarning.Child);
			this._helper.Call(XmlILMethods.SendMessage);
			if (XmlILConstructInfo.Read(ndWarning).ConstructMethod == XmlILConstructMethod.Writer)
			{
				this._iterCurr.Storage = StorageDescriptor.None();
			}
			else
			{
				this.VisitEmpty(ndWarning);
			}
			return ndWarning;
		}

		// Token: 0x060038EC RID: 14572 RVA: 0x00189464 File Offset: 0x00188064
		protected override QilNode VisitTrue(QilNode ndTrue)
		{
			if (this._iterCurr.CurrentBranchingContext != BranchingContext.None)
			{
				this._helper.EmitUnconditionalBranch((this._iterCurr.CurrentBranchingContext == BranchingContext.OnTrue) ? OpCodes.Brtrue : OpCodes.Brfalse, this._iterCurr.LabelBranch);
				this._iterCurr.Storage = StorageDescriptor.None();
			}
			else
			{
				this._helper.LoadBoolean(true);
				this._iterCurr.Storage = StorageDescriptor.Stack(typeof(bool), false);
			}
			return ndTrue;
		}

		// Token: 0x060038ED RID: 14573 RVA: 0x001894E8 File Offset: 0x001880E8
		protected override QilNode VisitFalse(QilNode ndFalse)
		{
			if (this._iterCurr.CurrentBranchingContext != BranchingContext.None)
			{
				this._helper.EmitUnconditionalBranch((this._iterCurr.CurrentBranchingContext == BranchingContext.OnFalse) ? OpCodes.Brtrue : OpCodes.Brfalse, this._iterCurr.LabelBranch);
				this._iterCurr.Storage = StorageDescriptor.None();
			}
			else
			{
				this._helper.LoadBoolean(false);
				this._iterCurr.Storage = StorageDescriptor.Stack(typeof(bool), false);
			}
			return ndFalse;
		}

		// Token: 0x060038EE RID: 14574 RVA: 0x0018956C File Offset: 0x0018816C
		protected override QilNode VisitLiteralString(QilLiteral ndStr)
		{
			this._helper.Emit(OpCodes.Ldstr, ndStr);
			this._iterCurr.Storage = StorageDescriptor.Stack(typeof(string), false);
			return ndStr;
		}

		// Token: 0x060038EF RID: 14575 RVA: 0x001895A0 File Offset: 0x001881A0
		protected override QilNode VisitLiteralInt32(QilLiteral ndInt)
		{
			this._helper.LoadInteger(ndInt);
			this._iterCurr.Storage = StorageDescriptor.Stack(typeof(int), false);
			return ndInt;
		}

		// Token: 0x060038F0 RID: 14576 RVA: 0x001895CF File Offset: 0x001881CF
		protected override QilNode VisitLiteralInt64(QilLiteral ndLong)
		{
			this._helper.Emit(OpCodes.Ldc_I8, ndLong);
			this._iterCurr.Storage = StorageDescriptor.Stack(typeof(long), false);
			return ndLong;
		}

		// Token: 0x060038F1 RID: 14577 RVA: 0x00189603 File Offset: 0x00188203
		protected override QilNode VisitLiteralDouble(QilLiteral ndDbl)
		{
			this._helper.Emit(OpCodes.Ldc_R8, ndDbl);
			this._iterCurr.Storage = StorageDescriptor.Stack(typeof(double), false);
			return ndDbl;
		}

		// Token: 0x060038F2 RID: 14578 RVA: 0x00189638 File Offset: 0x00188238
		protected override QilNode VisitLiteralDecimal(QilLiteral ndDec)
		{
			this._helper.ConstructLiteralDecimal(ndDec);
			this._iterCurr.Storage = StorageDescriptor.Stack(typeof(decimal), false);
			return ndDec;
		}

		// Token: 0x060038F3 RID: 14579 RVA: 0x00189667 File Offset: 0x00188267
		protected override QilNode VisitLiteralQName(QilName ndQName)
		{
			this._helper.ConstructLiteralQName(ndQName.LocalName, ndQName.NamespaceUri);
			this._iterCurr.Storage = StorageDescriptor.Stack(typeof(XmlQualifiedName), false);
			return ndQName;
		}

		// Token: 0x060038F4 RID: 14580 RVA: 0x0018969C File Offset: 0x0018829C
		protected override QilNode VisitAnd(QilBinary ndAnd)
		{
			IteratorDescriptor iterCurr = this._iterCurr;
			this.StartNestedIterator(ndAnd.Left);
			Label lblOnFalse = this.StartConjunctiveTests(iterCurr.CurrentBranchingContext, iterCurr.LabelBranch);
			this.Visit(ndAnd.Left);
			this.EndNestedIterator(ndAnd.Left);
			this.StartNestedIterator(ndAnd.Right);
			this.StartLastConjunctiveTest(iterCurr.CurrentBranchingContext, iterCurr.LabelBranch, lblOnFalse);
			this.Visit(ndAnd.Right);
			this.EndNestedIterator(ndAnd.Right);
			this.EndConjunctiveTests(iterCurr.CurrentBranchingContext, iterCurr.LabelBranch, lblOnFalse);
			return ndAnd;
		}

		// Token: 0x060038F5 RID: 14581 RVA: 0x00189734 File Offset: 0x00188334
		private Label StartConjunctiveTests(BranchingContext brctxt, Label lblBranch)
		{
			if (brctxt == BranchingContext.OnFalse)
			{
				this._iterCurr.SetBranching(BranchingContext.OnFalse, lblBranch);
				return lblBranch;
			}
			Label label = this._helper.DefineLabel();
			this._iterCurr.SetBranching(BranchingContext.OnFalse, label);
			return label;
		}

		// Token: 0x060038F6 RID: 14582 RVA: 0x0018976E File Offset: 0x0018836E
		private void StartLastConjunctiveTest(BranchingContext brctxt, Label lblBranch, Label lblOnFalse)
		{
			if (brctxt == BranchingContext.OnTrue)
			{
				this._iterCurr.SetBranching(BranchingContext.OnTrue, lblBranch);
				return;
			}
			this._iterCurr.SetBranching(BranchingContext.OnFalse, lblOnFalse);
		}

		// Token: 0x060038F7 RID: 14583 RVA: 0x00189790 File Offset: 0x00188390
		private void EndConjunctiveTests(BranchingContext brctxt, Label lblBranch, Label lblOnFalse)
		{
			switch (brctxt)
			{
			case BranchingContext.None:
				this._helper.ConvBranchToBool(lblOnFalse, false);
				this._iterCurr.Storage = StorageDescriptor.Stack(typeof(bool), false);
				return;
			case BranchingContext.OnTrue:
				this._helper.MarkLabel(lblOnFalse);
				break;
			case BranchingContext.OnFalse:
				break;
			default:
				return;
			}
			this._iterCurr.Storage = StorageDescriptor.None();
		}

		// Token: 0x060038F8 RID: 14584 RVA: 0x001897F8 File Offset: 0x001883F8
		protected override QilNode VisitOr(QilBinary ndOr)
		{
			Label label = default(Label);
			BranchingContext currentBranchingContext = this._iterCurr.CurrentBranchingContext;
			if (currentBranchingContext != BranchingContext.OnTrue)
			{
				if (currentBranchingContext == BranchingContext.OnFalse)
				{
					label = this._helper.DefineLabel();
					this.NestedVisitWithBranch(ndOr.Left, BranchingContext.OnTrue, label);
				}
				else
				{
					label = this._helper.DefineLabel();
					this.NestedVisitWithBranch(ndOr.Left, BranchingContext.OnTrue, label);
				}
			}
			else
			{
				this.NestedVisitWithBranch(ndOr.Left, BranchingContext.OnTrue, this._iterCurr.LabelBranch);
			}
			BranchingContext currentBranchingContext2 = this._iterCurr.CurrentBranchingContext;
			if (currentBranchingContext2 != BranchingContext.OnTrue)
			{
				if (currentBranchingContext2 == BranchingContext.OnFalse)
				{
					this.NestedVisitWithBranch(ndOr.Right, BranchingContext.OnFalse, this._iterCurr.LabelBranch);
				}
				else
				{
					this.NestedVisitWithBranch(ndOr.Right, BranchingContext.OnTrue, label);
				}
			}
			else
			{
				this.NestedVisitWithBranch(ndOr.Right, BranchingContext.OnTrue, this._iterCurr.LabelBranch);
			}
			switch (this._iterCurr.CurrentBranchingContext)
			{
			case BranchingContext.None:
				this._helper.ConvBranchToBool(label, true);
				this._iterCurr.Storage = StorageDescriptor.Stack(typeof(bool), false);
				return ndOr;
			case BranchingContext.OnTrue:
				break;
			case BranchingContext.OnFalse:
				this._helper.MarkLabel(label);
				break;
			default:
				return ndOr;
			}
			this._iterCurr.Storage = StorageDescriptor.None();
			return ndOr;
		}

		// Token: 0x060038F9 RID: 14585 RVA: 0x00189930 File Offset: 0x00188530
		protected override QilNode VisitNot(QilUnary ndNot)
		{
			Label lblBranch = default(Label);
			BranchingContext currentBranchingContext = this._iterCurr.CurrentBranchingContext;
			if (currentBranchingContext != BranchingContext.OnTrue)
			{
				if (currentBranchingContext == BranchingContext.OnFalse)
				{
					this.NestedVisitWithBranch(ndNot.Child, BranchingContext.OnTrue, this._iterCurr.LabelBranch);
				}
				else
				{
					lblBranch = this._helper.DefineLabel();
					this.NestedVisitWithBranch(ndNot.Child, BranchingContext.OnTrue, lblBranch);
				}
			}
			else
			{
				this.NestedVisitWithBranch(ndNot.Child, BranchingContext.OnFalse, this._iterCurr.LabelBranch);
			}
			if (this._iterCurr.CurrentBranchingContext == BranchingContext.None)
			{
				this._helper.ConvBranchToBool(lblBranch, false);
				this._iterCurr.Storage = StorageDescriptor.Stack(typeof(bool), false);
			}
			else
			{
				this._iterCurr.Storage = StorageDescriptor.None();
			}
			return ndNot;
		}

		// Token: 0x060038FA RID: 14586 RVA: 0x001899F0 File Offset: 0x001885F0
		protected override QilNode VisitConditional(QilTernary ndCond)
		{
			XmlILConstructInfo xmlILConstructInfo = XmlILConstructInfo.Read(ndCond);
			if (xmlILConstructInfo.ConstructMethod == XmlILConstructMethod.Writer)
			{
				Label label = this._helper.DefineLabel();
				this.NestedVisitWithBranch(ndCond.Left, BranchingContext.OnFalse, label);
				this.NestedVisit(ndCond.Center);
				if (ndCond.Right.NodeType == QilNodeType.Sequence && ndCond.Right.Count == 0)
				{
					this._helper.MarkLabel(label);
					this.NestedVisit(ndCond.Right);
				}
				else
				{
					Label label2 = this._helper.DefineLabel();
					this._helper.EmitUnconditionalBranch(OpCodes.Br, label2);
					this._helper.MarkLabel(label);
					this.NestedVisit(ndCond.Right);
					this._helper.MarkLabel(label2);
				}
				this._iterCurr.Storage = StorageDescriptor.None();
			}
			else
			{
				LocalBuilder localBuilder = null;
				LocalBuilder localBuilder2 = null;
				Type itemStorageType = this.GetItemStorageType(ndCond);
				Label label3 = this._helper.DefineLabel();
				if (ndCond.XmlType.IsSingleton)
				{
					this.NestedVisitWithBranch(ndCond.Left, BranchingContext.OnFalse, label3);
				}
				else
				{
					localBuilder2 = this._helper.DeclareLocal("$$$cond", itemStorageType);
					localBuilder = this._helper.DeclareLocal("$$$boolResult", typeof(bool));
					this.NestedVisitEnsureLocal(ndCond.Left, localBuilder);
					this._helper.Emit(OpCodes.Ldloc, localBuilder);
					this._helper.Emit(OpCodes.Brfalse, label3);
				}
				this.ConditionalBranch(ndCond.Center, itemStorageType, localBuilder2);
				IteratorDescriptor iterNested = this._iterNested;
				Label label4 = this._helper.DefineLabel();
				this._helper.EmitUnconditionalBranch(OpCodes.Br, label4);
				this._helper.MarkLabel(label3);
				this.ConditionalBranch(ndCond.Right, itemStorageType, localBuilder2);
				if (!ndCond.XmlType.IsSingleton)
				{
					this._helper.EmitUnconditionalBranch(OpCodes.Brtrue, label4);
					Label label5 = this._helper.DefineLabel();
					this._helper.MarkLabel(label5);
					this._helper.Emit(OpCodes.Ldloc, localBuilder);
					this._helper.Emit(OpCodes.Brtrue, iterNested.GetLabelNext());
					this._helper.EmitUnconditionalBranch(OpCodes.Br, this._iterNested.GetLabelNext());
					this._iterCurr.SetIterator(label5, StorageDescriptor.Local(localBuilder2, itemStorageType, false));
				}
				this._helper.MarkLabel(label4);
			}
			return ndCond;
		}

		// Token: 0x060038FB RID: 14587 RVA: 0x00189C58 File Offset: 0x00188858
		private void ConditionalBranch(QilNode ndBranch, Type itemStorageType, LocalBuilder locResult)
		{
			if (locResult != null)
			{
				this.NestedVisit(ndBranch, this._iterCurr.GetLabelNext());
				this._iterCurr.EnsureItemStorageType(ndBranch.XmlType, itemStorageType);
				this._iterCurr.EnsureLocalNoCache(locResult);
				return;
			}
			if (this._iterCurr.IsBranching)
			{
				this.NestedVisitWithBranch(ndBranch, this._iterCurr.CurrentBranchingContext, this._iterCurr.LabelBranch);
				return;
			}
			this.NestedVisitEnsureStack(ndBranch, itemStorageType, false);
		}

		// Token: 0x060038FC RID: 14588 RVA: 0x00189CD0 File Offset: 0x001888D0
		protected override QilNode VisitChoice(QilChoice ndChoice)
		{
			this.NestedVisit(ndChoice.Expression);
			QilNode branches = ndChoice.Branches;
			int num = branches.Count - 1;
			Label[] array = new Label[num];
			int i;
			for (i = 0; i < num; i++)
			{
				array[i] = this._helper.DefineLabel();
			}
			Label label = this._helper.DefineLabel();
			Label label2 = this._helper.DefineLabel();
			this._helper.Emit(OpCodes.Switch, array);
			this._helper.EmitUnconditionalBranch(OpCodes.Br, label);
			for (i = 0; i < num; i++)
			{
				this._helper.MarkLabel(array[i]);
				this.NestedVisit(branches[i]);
				this._helper.EmitUnconditionalBranch(OpCodes.Br, label2);
			}
			this._helper.MarkLabel(label);
			this.NestedVisit(branches[i]);
			this._helper.MarkLabel(label2);
			this._iterCurr.Storage = StorageDescriptor.None();
			return ndChoice;
		}

		// Token: 0x060038FD RID: 14589 RVA: 0x00189DDC File Offset: 0x001889DC
		protected override QilNode VisitLength(QilUnary ndSetLen)
		{
			Label label = this._helper.DefineLabel();
			OptimizerPatterns optimizerPatterns = OptimizerPatterns.Read(ndSetLen);
			if (this.CachesResult(ndSetLen.Child))
			{
				this.NestedVisitEnsureStack(ndSetLen.Child);
				this._helper.CallCacheCount(this._iterNested.Storage.ItemStorageType);
			}
			else
			{
				this._helper.Emit(OpCodes.Ldc_I4_0);
				this.StartNestedIterator(ndSetLen.Child, label);
				this.Visit(ndSetLen.Child);
				this._iterCurr.EnsureNoCache();
				this._iterCurr.DiscardStack();
				this._helper.Emit(OpCodes.Ldc_I4_1);
				this._helper.Emit(OpCodes.Add);
				if (optimizerPatterns.MatchesPattern(OptimizerPatternName.MaxPosition))
				{
					this._helper.Emit(OpCodes.Dup);
					this._helper.LoadInteger((int)optimizerPatterns.GetArgument(OptimizerPatternArgument.ElementQName));
					this._helper.Emit(OpCodes.Bgt, label);
				}
				this._iterCurr.LoopToEnd(label);
				this.EndNestedIterator(ndSetLen.Child);
			}
			this._iterCurr.Storage = StorageDescriptor.Stack(typeof(int), false);
			return ndSetLen;
		}

		// Token: 0x060038FE RID: 14590 RVA: 0x00189F10 File Offset: 0x00188B10
		protected override QilNode VisitSequence(QilList ndSeq)
		{
			if (XmlILConstructInfo.Read(ndSeq).ConstructMethod == XmlILConstructMethod.Writer)
			{
				using (IEnumerator<QilNode> enumerator = ndSeq.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						QilNode nd = enumerator.Current;
						this.NestedVisit(nd);
					}
					return ndSeq;
				}
			}
			if (ndSeq.Count == 0)
			{
				this.VisitEmpty(ndSeq);
			}
			else
			{
				this.Sequence(ndSeq);
			}
			return ndSeq;
		}

		// Token: 0x060038FF RID: 14591 RVA: 0x00189F80 File Offset: 0x00188B80
		private void VisitEmpty(QilNode nd)
		{
			this._helper.EmitUnconditionalBranch(OpCodes.Brtrue, this._iterCurr.GetLabelNext());
			this._helper.Emit(OpCodes.Ldnull);
			this._iterCurr.Storage = StorageDescriptor.Stack(typeof(XPathItem), false);
		}

		// Token: 0x06003900 RID: 14592 RVA: 0x00189FD4 File Offset: 0x00188BD4
		private void Sequence(QilList ndSeq)
		{
			Label label = default(Label);
			Type itemStorageType = this.GetItemStorageType(ndSeq);
			if (ndSeq.XmlType.IsSingleton)
			{
				foreach (QilNode qilNode in ndSeq)
				{
					if (qilNode.XmlType.IsSingleton)
					{
						this.NestedVisitEnsureStack(qilNode);
					}
					else
					{
						label = this._helper.DefineLabel();
						this.NestedVisit(qilNode, label);
						this._iterCurr.DiscardStack();
						this._helper.MarkLabel(label);
					}
				}
				this._iterCurr.Storage = StorageDescriptor.Stack(itemStorageType, false);
				return;
			}
			LocalBuilder localBuilder = this._helper.DeclareLocal("$$$itemList", itemStorageType);
			LocalBuilder locBldr = this._helper.DeclareLocal("$$$idxList", typeof(int));
			Label[] array = new Label[ndSeq.Count];
			Label label2 = this._helper.DefineLabel();
			for (int i = 0; i < ndSeq.Count; i++)
			{
				if (i != 0)
				{
					this._helper.MarkLabel(label);
				}
				if (i == ndSeq.Count - 1)
				{
					label = this._iterCurr.GetLabelNext();
				}
				else
				{
					label = this._helper.DefineLabel();
				}
				this._helper.LoadInteger(i);
				this._helper.Emit(OpCodes.Stloc, locBldr);
				this.NestedVisit(ndSeq[i], label);
				this._iterCurr.EnsureItemStorageType(ndSeq[i].XmlType, itemStorageType);
				this._iterCurr.EnsureLocalNoCache(localBuilder);
				array[i] = this._iterNested.GetLabelNext();
				this._helper.EmitUnconditionalBranch(OpCodes.Brtrue, label2);
			}
			Label label3 = this._helper.DefineLabel();
			this._helper.MarkLabel(label3);
			this._helper.Emit(OpCodes.Ldloc, locBldr);
			this._helper.Emit(OpCodes.Switch, array);
			this._helper.MarkLabel(label2);
			this._iterCurr.SetIterator(label3, StorageDescriptor.Local(localBuilder, itemStorageType, false));
		}

		// Token: 0x06003901 RID: 14593 RVA: 0x0018A208 File Offset: 0x00188E08
		protected override QilNode VisitUnion(QilBinary ndUnion)
		{
			return this.CreateSetIterator(ndUnion, "$$$iterUnion", typeof(UnionIterator), XmlILMethods.UnionCreate, XmlILMethods.UnionNext);
		}

		// Token: 0x06003902 RID: 14594 RVA: 0x0018A22A File Offset: 0x00188E2A
		protected override QilNode VisitIntersection(QilBinary ndInter)
		{
			return this.CreateSetIterator(ndInter, "$$$iterInter", typeof(IntersectIterator), XmlILMethods.InterCreate, XmlILMethods.InterNext);
		}

		// Token: 0x06003903 RID: 14595 RVA: 0x0018A24C File Offset: 0x00188E4C
		protected override QilNode VisitDifference(QilBinary ndDiff)
		{
			return this.CreateSetIterator(ndDiff, "$$$iterDiff", typeof(DifferenceIterator), XmlILMethods.DiffCreate, XmlILMethods.DiffNext);
		}

		// Token: 0x06003904 RID: 14596 RVA: 0x0018A270 File Offset: 0x00188E70
		private QilNode CreateSetIterator(QilBinary ndSet, string iterName, Type iterType, MethodInfo methCreate, MethodInfo methNext)
		{
			LocalBuilder localBuilder = this._helper.DeclareLocal(iterName, iterType);
			LocalBuilder localBuilder2 = this._helper.DeclareLocal("$$$navSet", typeof(XPathNavigator));
			this._helper.Emit(OpCodes.Ldloca, localBuilder);
			this._helper.LoadQueryRuntime();
			this._helper.Call(methCreate);
			Label label = this._helper.DefineLabel();
			Label label2 = this._helper.DefineLabel();
			Label label3 = this._helper.DefineLabel();
			this.NestedVisit(ndSet.Left, label);
			Label labelNext = this._iterNested.GetLabelNext();
			this._iterCurr.EnsureLocal(localBuilder2);
			this._helper.EmitUnconditionalBranch(OpCodes.Brtrue, label2);
			this._helper.MarkLabel(label3);
			this.NestedVisit(ndSet.Right, label);
			Label labelNext2 = this._iterNested.GetLabelNext();
			this._iterCurr.EnsureLocal(localBuilder2);
			this._helper.EmitUnconditionalBranch(OpCodes.Brtrue, label2);
			this._helper.MarkLabel(label);
			this._helper.Emit(OpCodes.Ldnull);
			this._helper.Emit(OpCodes.Stloc, localBuilder2);
			this._helper.MarkLabel(label2);
			this._helper.Emit(OpCodes.Ldloca, localBuilder);
			this._helper.Emit(OpCodes.Ldloc, localBuilder2);
			this._helper.Call(methNext);
			if (ndSet.XmlType.IsSingleton)
			{
				this._helper.Emit(OpCodes.Switch, new Label[]
				{
					label3,
					labelNext,
					labelNext2
				});
				this._iterCurr.Storage = StorageDescriptor.Current(localBuilder, typeof(XPathNavigator));
			}
			else
			{
				this._helper.Emit(OpCodes.Switch, new Label[]
				{
					this._iterCurr.GetLabelNext(),
					label3,
					labelNext,
					labelNext2
				});
				this._iterCurr.SetIterator(label, StorageDescriptor.Current(localBuilder, typeof(XPathNavigator)));
			}
			return ndSet;
		}

		// Token: 0x06003905 RID: 14597 RVA: 0x0018A494 File Offset: 0x00189094
		protected override QilNode VisitAverage(QilUnary ndAvg)
		{
			XmlILStorageMethods xmlILStorageMethods = XmlILMethods.StorageMethods[this.GetItemStorageType(ndAvg)];
			return this.CreateAggregator(ndAvg, "$$$aggAvg", xmlILStorageMethods, xmlILStorageMethods.AggAvg, xmlILStorageMethods.AggAvgResult);
		}

		// Token: 0x06003906 RID: 14598 RVA: 0x0018A4CC File Offset: 0x001890CC
		protected override QilNode VisitSum(QilUnary ndSum)
		{
			XmlILStorageMethods xmlILStorageMethods = XmlILMethods.StorageMethods[this.GetItemStorageType(ndSum)];
			return this.CreateAggregator(ndSum, "$$$aggSum", xmlILStorageMethods, xmlILStorageMethods.AggSum, xmlILStorageMethods.AggSumResult);
		}

		// Token: 0x06003907 RID: 14599 RVA: 0x0018A504 File Offset: 0x00189104
		protected override QilNode VisitMinimum(QilUnary ndMin)
		{
			XmlILStorageMethods xmlILStorageMethods = XmlILMethods.StorageMethods[this.GetItemStorageType(ndMin)];
			return this.CreateAggregator(ndMin, "$$$aggMin", xmlILStorageMethods, xmlILStorageMethods.AggMin, xmlILStorageMethods.AggMinResult);
		}

		// Token: 0x06003908 RID: 14600 RVA: 0x0018A53C File Offset: 0x0018913C
		protected override QilNode VisitMaximum(QilUnary ndMax)
		{
			XmlILStorageMethods xmlILStorageMethods = XmlILMethods.StorageMethods[this.GetItemStorageType(ndMax)];
			return this.CreateAggregator(ndMax, "$$$aggMax", xmlILStorageMethods, xmlILStorageMethods.AggMax, xmlILStorageMethods.AggMaxResult);
		}

		// Token: 0x06003909 RID: 14601 RVA: 0x0018A574 File Offset: 0x00189174
		private QilNode CreateAggregator(QilUnary ndAgg, string aggName, XmlILStorageMethods methods, MethodInfo methAgg, MethodInfo methResult)
		{
			Label lblOnEnd = this._helper.DefineLabel();
			Type declaringType = methAgg.DeclaringType;
			LocalBuilder locBldr = this._helper.DeclareLocal(aggName, declaringType);
			this._helper.Emit(OpCodes.Ldloca, locBldr);
			this._helper.Call(methods.AggCreate);
			this.StartNestedIterator(ndAgg.Child, lblOnEnd);
			this._helper.Emit(OpCodes.Ldloca, locBldr);
			this.Visit(ndAgg.Child);
			this._iterCurr.EnsureStackNoCache();
			this._iterCurr.EnsureItemStorageType(ndAgg.XmlType, this.GetItemStorageType(ndAgg));
			this._helper.Call(methAgg);
			this._helper.Emit(OpCodes.Ldloca, locBldr);
			this._iterCurr.LoopToEnd(lblOnEnd);
			this.EndNestedIterator(ndAgg.Child);
			if (ndAgg.XmlType.MaybeEmpty)
			{
				this._helper.Call(methods.AggIsEmpty);
				this._helper.Emit(OpCodes.Brtrue, this._iterCurr.GetLabelNext());
				this._helper.Emit(OpCodes.Ldloca, locBldr);
			}
			this._helper.Call(methResult);
			this._iterCurr.Storage = StorageDescriptor.Stack(this.GetItemStorageType(ndAgg), false);
			return ndAgg;
		}

		// Token: 0x0600390A RID: 14602 RVA: 0x0018A6B9 File Offset: 0x001892B9
		protected override QilNode VisitNegate(QilUnary ndNeg)
		{
			this.NestedVisitEnsureStack(ndNeg.Child);
			this._helper.CallArithmeticOp(QilNodeType.Negate, ndNeg.XmlType.TypeCode);
			this._iterCurr.Storage = StorageDescriptor.Stack(this.GetItemStorageType(ndNeg), false);
			return ndNeg;
		}

		// Token: 0x0600390B RID: 14603 RVA: 0x0018A6F8 File Offset: 0x001892F8
		protected override QilNode VisitAdd(QilBinary ndPlus)
		{
			return this.ArithmeticOp(ndPlus);
		}

		// Token: 0x0600390C RID: 14604 RVA: 0x0018A6F8 File Offset: 0x001892F8
		protected override QilNode VisitSubtract(QilBinary ndMinus)
		{
			return this.ArithmeticOp(ndMinus);
		}

		// Token: 0x0600390D RID: 14605 RVA: 0x0018A6F8 File Offset: 0x001892F8
		protected override QilNode VisitMultiply(QilBinary ndMul)
		{
			return this.ArithmeticOp(ndMul);
		}

		// Token: 0x0600390E RID: 14606 RVA: 0x0018A6F8 File Offset: 0x001892F8
		protected override QilNode VisitDivide(QilBinary ndDiv)
		{
			return this.ArithmeticOp(ndDiv);
		}

		// Token: 0x0600390F RID: 14607 RVA: 0x0018A6F8 File Offset: 0x001892F8
		protected override QilNode VisitModulo(QilBinary ndMod)
		{
			return this.ArithmeticOp(ndMod);
		}

		// Token: 0x06003910 RID: 14608 RVA: 0x0018A704 File Offset: 0x00189304
		private QilNode ArithmeticOp(QilBinary ndOp)
		{
			this.NestedVisitEnsureStack(ndOp.Left, ndOp.Right);
			this._helper.CallArithmeticOp(ndOp.NodeType, ndOp.XmlType.TypeCode);
			this._iterCurr.Storage = StorageDescriptor.Stack(this.GetItemStorageType(ndOp), false);
			return ndOp;
		}

		// Token: 0x06003911 RID: 14609 RVA: 0x0018A758 File Offset: 0x00189358
		protected override QilNode VisitStrLength(QilUnary ndLen)
		{
			this.NestedVisitEnsureStack(ndLen.Child);
			this._helper.Call(XmlILMethods.StrLen);
			this._iterCurr.Storage = StorageDescriptor.Stack(typeof(int), false);
			return ndLen;
		}

		// Token: 0x06003912 RID: 14610 RVA: 0x0018A794 File Offset: 0x00189394
		protected override QilNode VisitStrConcat(QilStrConcat ndStrConcat)
		{
			QilNode qilNode = ndStrConcat.Delimiter;
			if (qilNode.NodeType == QilNodeType.LiteralString && ((QilLiteral)qilNode).Length == 0)
			{
				qilNode = null;
			}
			QilNode values = ndStrConcat.Values;
			bool flag;
			if (values.NodeType == QilNodeType.Sequence && values.Count < 5)
			{
				flag = true;
				using (IEnumerator<QilNode> enumerator = values.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						QilNode qilNode2 = enumerator.Current;
						if (!qilNode2.XmlType.IsSingleton)
						{
							flag = false;
						}
					}
					goto IL_7D;
				}
			}
			flag = false;
			IL_7D:
			if (flag)
			{
				foreach (QilNode nd in values)
				{
					this.NestedVisitEnsureStack(nd);
				}
				this._helper.CallConcatStrings(values.Count);
			}
			else
			{
				LocalBuilder localBuilder = this._helper.DeclareLocal("$$$strcat", typeof(StringConcat));
				this._helper.Emit(OpCodes.Ldloca, localBuilder);
				this._helper.Call(XmlILMethods.StrCatClear);
				if (qilNode != null)
				{
					this._helper.Emit(OpCodes.Ldloca, localBuilder);
					this.NestedVisitEnsureStack(qilNode);
					this._helper.Call(XmlILMethods.StrCatDelim);
				}
				this._helper.Emit(OpCodes.Ldloca, localBuilder);
				if (values.NodeType == QilNodeType.Sequence)
				{
					using (IEnumerator<QilNode> enumerator3 = values.GetEnumerator())
					{
						while (enumerator3.MoveNext())
						{
							QilNode ndStr = enumerator3.Current;
							this.GenerateConcat(ndStr, localBuilder);
						}
						goto IL_185;
					}
				}
				this.GenerateConcat(values, localBuilder);
				IL_185:
				this._helper.Call(XmlILMethods.StrCatResult);
			}
			this._iterCurr.Storage = StorageDescriptor.Stack(typeof(string), false);
			return ndStrConcat;
		}

		// Token: 0x06003913 RID: 14611 RVA: 0x0018A97C File Offset: 0x0018957C
		private void GenerateConcat(QilNode ndStr, LocalBuilder locStringConcat)
		{
			Label lblOnEnd = this._helper.DefineLabel();
			this.StartNestedIterator(ndStr, lblOnEnd);
			this.Visit(ndStr);
			this._iterCurr.EnsureStackNoCache();
			this._iterCurr.EnsureItemStorageType(ndStr.XmlType, typeof(string));
			this._helper.Call(XmlILMethods.StrCatCat);
			this._helper.Emit(OpCodes.Ldloca, locStringConcat);
			this._iterCurr.LoopToEnd(lblOnEnd);
			this.EndNestedIterator(ndStr);
		}

		// Token: 0x06003914 RID: 14612 RVA: 0x0018A9FF File Offset: 0x001895FF
		protected override QilNode VisitStrParseQName(QilBinary ndParsedTagName)
		{
			this.VisitStrParseQName(ndParsedTagName, false);
			return ndParsedTagName;
		}

		// Token: 0x06003915 RID: 14613 RVA: 0x0018AA0C File Offset: 0x0018960C
		private void VisitStrParseQName(QilBinary ndParsedTagName, bool preservePrefix)
		{
			if (!preservePrefix)
			{
				this._helper.LoadQueryRuntime();
			}
			this.NestedVisitEnsureStack(ndParsedTagName.Left);
			if (ndParsedTagName.Right.XmlType.TypeCode == XmlTypeCode.String)
			{
				this.NestedVisitEnsureStack(ndParsedTagName.Right);
				if (!preservePrefix)
				{
					this._helper.CallParseTagName(GenerateNameType.TagNameAndNamespace);
				}
			}
			else
			{
				if (ndParsedTagName.Right.NodeType == QilNodeType.Sequence)
				{
					this._helper.LoadInteger(this._helper.StaticData.DeclarePrefixMappings(ndParsedTagName.Right));
				}
				else
				{
					this._helper.LoadInteger(this._helper.StaticData.DeclarePrefixMappings(new QilNode[]
					{
						ndParsedTagName.Right
					}));
				}
				if (!preservePrefix)
				{
					this._helper.CallParseTagName(GenerateNameType.TagNameAndMappings);
				}
			}
			this._iterCurr.Storage = StorageDescriptor.Stack(typeof(XmlQualifiedName), false);
		}

		// Token: 0x06003916 RID: 14614 RVA: 0x0018AAEA File Offset: 0x001896EA
		protected override QilNode VisitNe(QilBinary ndNe)
		{
			this.Compare(ndNe);
			return ndNe;
		}

		// Token: 0x06003917 RID: 14615 RVA: 0x0018AAEA File Offset: 0x001896EA
		protected override QilNode VisitEq(QilBinary ndEq)
		{
			this.Compare(ndEq);
			return ndEq;
		}

		// Token: 0x06003918 RID: 14616 RVA: 0x0018AAEA File Offset: 0x001896EA
		protected override QilNode VisitGt(QilBinary ndGt)
		{
			this.Compare(ndGt);
			return ndGt;
		}

		// Token: 0x06003919 RID: 14617 RVA: 0x0018AAEA File Offset: 0x001896EA
		protected override QilNode VisitGe(QilBinary ndGe)
		{
			this.Compare(ndGe);
			return ndGe;
		}

		// Token: 0x0600391A RID: 14618 RVA: 0x0018AAEA File Offset: 0x001896EA
		protected override QilNode VisitLt(QilBinary ndLt)
		{
			this.Compare(ndLt);
			return ndLt;
		}

		// Token: 0x0600391B RID: 14619 RVA: 0x0018AAEA File Offset: 0x001896EA
		protected override QilNode VisitLe(QilBinary ndLe)
		{
			this.Compare(ndLe);
			return ndLe;
		}

		// Token: 0x0600391C RID: 14620 RVA: 0x0018AAF4 File Offset: 0x001896F4
		private void Compare(QilBinary ndComp)
		{
			QilNodeType nodeType = ndComp.NodeType;
			if (nodeType == QilNodeType.Eq || nodeType == QilNodeType.Ne)
			{
				if (this.TryZeroCompare(nodeType, ndComp.Left, ndComp.Right))
				{
					return;
				}
				if (this.TryZeroCompare(nodeType, ndComp.Right, ndComp.Left))
				{
					return;
				}
				if (this.TryNameCompare(nodeType, ndComp.Left, ndComp.Right))
				{
					return;
				}
				if (this.TryNameCompare(nodeType, ndComp.Right, ndComp.Left))
				{
					return;
				}
			}
			this.NestedVisitEnsureStack(ndComp.Left, ndComp.Right);
			XmlTypeCode typeCode = ndComp.Left.XmlType.TypeCode;
			if (typeCode <= XmlTypeCode.QName)
			{
				switch (typeCode)
				{
				case XmlTypeCode.String:
				case XmlTypeCode.Decimal:
					break;
				case XmlTypeCode.Boolean:
				case XmlTypeCode.Double:
					goto IL_10D;
				case XmlTypeCode.Float:
					return;
				default:
					if (typeCode != XmlTypeCode.QName)
					{
						return;
					}
					break;
				}
				if (nodeType == QilNodeType.Eq || nodeType == QilNodeType.Ne)
				{
					this._helper.CallCompareEquals(typeCode);
					this.ZeroCompare((nodeType == QilNodeType.Eq) ? QilNodeType.Ne : QilNodeType.Eq, true);
					return;
				}
				this._helper.CallCompare(typeCode);
				this._helper.Emit(OpCodes.Ldc_I4_0);
				this.ClrCompare(nodeType, typeCode);
				return;
			}
			else if (typeCode != XmlTypeCode.Integer && typeCode != XmlTypeCode.Int)
			{
				return;
			}
			IL_10D:
			this.ClrCompare(nodeType, typeCode);
		}

		// Token: 0x0600391D RID: 14621 RVA: 0x0018AC16 File Offset: 0x00189816
		protected override QilNode VisitIs(QilBinary ndIs)
		{
			this.NestedVisitEnsureStack(ndIs.Left, ndIs.Right);
			this._helper.Call(XmlILMethods.NavSamePos);
			this.ZeroCompare(QilNodeType.Ne, true);
			return ndIs;
		}

		// Token: 0x0600391E RID: 14622 RVA: 0x0018AC44 File Offset: 0x00189844
		protected override QilNode VisitBefore(QilBinary ndBefore)
		{
			this.ComparePosition(ndBefore);
			return ndBefore;
		}

		// Token: 0x0600391F RID: 14623 RVA: 0x0018AC44 File Offset: 0x00189844
		protected override QilNode VisitAfter(QilBinary ndAfter)
		{
			this.ComparePosition(ndAfter);
			return ndAfter;
		}

		// Token: 0x06003920 RID: 14624 RVA: 0x0018AC50 File Offset: 0x00189850
		private void ComparePosition(QilBinary ndComp)
		{
			this._helper.LoadQueryRuntime();
			this.NestedVisitEnsureStack(ndComp.Left, ndComp.Right);
			this._helper.Call(XmlILMethods.CompPos);
			this._helper.LoadInteger(0);
			this.ClrCompare((ndComp.NodeType == QilNodeType.Before) ? QilNodeType.Lt : QilNodeType.Gt, XmlTypeCode.String);
		}

		// Token: 0x06003921 RID: 14625 RVA: 0x0018ACB0 File Offset: 0x001898B0
		protected override QilNode VisitFor(QilIterator ndFor)
		{
			IteratorDescriptor cachedIteratorDescriptor = XmlILAnnotation.Write(ndFor).CachedIteratorDescriptor;
			this._iterCurr.Storage = cachedIteratorDescriptor.Storage;
			if (this._iterCurr.Storage.Location == ItemLocation.Global)
			{
				this._iterCurr.EnsureStack();
			}
			return ndFor;
		}

		// Token: 0x06003922 RID: 14626 RVA: 0x0018ACFC File Offset: 0x001898FC
		protected override QilNode VisitLet(QilIterator ndLet)
		{
			return this.VisitFor(ndLet);
		}

		// Token: 0x06003923 RID: 14627 RVA: 0x0018ACFC File Offset: 0x001898FC
		protected override QilNode VisitParameter(QilParameter ndParameter)
		{
			return this.VisitFor(ndParameter);
		}

		// Token: 0x06003924 RID: 14628 RVA: 0x0018AD08 File Offset: 0x00189908
		protected override QilNode VisitLoop(QilLoop ndLoop)
		{
			bool hasOnEnd;
			Label lblOnEnd;
			this.StartWriterLoop(ndLoop, out hasOnEnd, out lblOnEnd);
			this.StartBinding(ndLoop.Variable);
			this.Visit(ndLoop.Body);
			this.EndBinding(ndLoop.Variable);
			this.EndWriterLoop(ndLoop, hasOnEnd, lblOnEnd);
			return ndLoop;
		}

		// Token: 0x06003925 RID: 14629 RVA: 0x0018AD50 File Offset: 0x00189950
		protected override QilNode VisitFilter(QilLoop ndFilter)
		{
			if (this.HandleFilterPatterns(ndFilter))
			{
				return ndFilter;
			}
			this.StartBinding(ndFilter.Variable);
			this._iterCurr.SetIterator(this._iterNested);
			this.StartNestedIterator(ndFilter.Body);
			this._iterCurr.SetBranching(BranchingContext.OnFalse, this._iterCurr.ParentIterator.GetLabelNext());
			this.Visit(ndFilter.Body);
			this.EndNestedIterator(ndFilter.Body);
			this.EndBinding(ndFilter.Variable);
			return ndFilter;
		}

		// Token: 0x06003926 RID: 14630 RVA: 0x0018ADD4 File Offset: 0x001899D4
		private bool HandleFilterPatterns(QilLoop ndFilter)
		{
			OptimizerPatterns optimizerPatterns = OptimizerPatterns.Read(ndFilter);
			bool flag = optimizerPatterns.MatchesPattern(OptimizerPatternName.FilterElements);
			if (flag || optimizerPatterns.MatchesPattern(OptimizerPatternName.FilterContentKind))
			{
				XmlNodeKindFlags xmlNodeKindFlags;
				QilName qilName;
				if (flag)
				{
					xmlNodeKindFlags = XmlNodeKindFlags.Element;
					qilName = (QilName)optimizerPatterns.GetArgument(OptimizerPatternArgument.ElementQName);
				}
				else
				{
					xmlNodeKindFlags = ((XmlQueryType)optimizerPatterns.GetArgument(OptimizerPatternArgument.ElementQName)).NodeKinds;
					qilName = null;
				}
				QilNode qilNode = (QilNode)optimizerPatterns.GetArgument(OptimizerPatternArgument.StepNode);
				QilNode qilNode2 = (QilNode)optimizerPatterns.GetArgument(OptimizerPatternArgument.StepInput);
				QilNodeType nodeType = qilNode.NodeType;
				switch (nodeType)
				{
				case QilNodeType.Content:
					if (flag)
					{
						LocalBuilder localBuilder = this._helper.DeclareLocal("$$$iterElemContent", typeof(ElementContentIterator));
						this._helper.Emit(OpCodes.Ldloca, localBuilder);
						this.NestedVisitEnsureStack(qilNode2);
						this._helper.CallGetAtomizedName(this._helper.StaticData.DeclareName(qilName.LocalName));
						this._helper.CallGetAtomizedName(this._helper.StaticData.DeclareName(qilName.NamespaceUri));
						this._helper.Call(XmlILMethods.ElemContentCreate);
						this.GenerateSimpleIterator(typeof(XPathNavigator), localBuilder, XmlILMethods.ElemContentNext);
					}
					else if (xmlNodeKindFlags == XmlNodeKindFlags.Content)
					{
						this.CreateSimpleIterator(qilNode2, "$$$iterContent", typeof(ContentIterator), XmlILMethods.ContentCreate, XmlILMethods.ContentNext);
					}
					else
					{
						LocalBuilder localBuilder = this._helper.DeclareLocal("$$$iterContent", typeof(NodeKindContentIterator));
						this._helper.Emit(OpCodes.Ldloca, localBuilder);
						this.NestedVisitEnsureStack(qilNode2);
						this._helper.LoadInteger((int)this.QilXmlToXPathNodeType(xmlNodeKindFlags));
						this._helper.Call(XmlILMethods.KindContentCreate);
						this.GenerateSimpleIterator(typeof(XPathNavigator), localBuilder, XmlILMethods.KindContentNext);
					}
					return true;
				case QilNodeType.Attribute:
				case QilNodeType.Root:
				case QilNodeType.XmlContext:
					break;
				case QilNodeType.Parent:
					this.CreateFilteredIterator(qilNode2, "$$$iterPar", typeof(ParentIterator), XmlILMethods.ParentCreate, XmlILMethods.ParentNext, xmlNodeKindFlags, qilName, TriState.Unknown, null);
					return true;
				case QilNodeType.Descendant:
				case QilNodeType.DescendantOrSelf:
					this.CreateFilteredIterator(qilNode2, "$$$iterDesc", typeof(DescendantIterator), XmlILMethods.DescCreate, XmlILMethods.DescNext, xmlNodeKindFlags, qilName, (qilNode.NodeType == QilNodeType.Descendant) ? TriState.False : TriState.True, null);
					return true;
				case QilNodeType.Ancestor:
				case QilNodeType.AncestorOrSelf:
					this.CreateFilteredIterator(qilNode2, "$$$iterAnc", typeof(AncestorIterator), XmlILMethods.AncCreate, XmlILMethods.AncNext, xmlNodeKindFlags, qilName, (qilNode.NodeType == QilNodeType.Ancestor) ? TriState.False : TriState.True, null);
					return true;
				case QilNodeType.Preceding:
					this.CreateFilteredIterator(qilNode2, "$$$iterPrec", typeof(PrecedingIterator), XmlILMethods.PrecCreate, XmlILMethods.PrecNext, xmlNodeKindFlags, qilName, TriState.Unknown, null);
					return true;
				case QilNodeType.FollowingSibling:
					this.CreateFilteredIterator(qilNode2, "$$$iterFollSib", typeof(FollowingSiblingIterator), XmlILMethods.FollSibCreate, XmlILMethods.FollSibNext, xmlNodeKindFlags, qilName, TriState.Unknown, null);
					return true;
				case QilNodeType.PrecedingSibling:
					this.CreateFilteredIterator(qilNode2, "$$$iterPreSib", typeof(PrecedingSiblingIterator), XmlILMethods.PreSibCreate, XmlILMethods.PreSibNext, xmlNodeKindFlags, qilName, TriState.Unknown, null);
					return true;
				case QilNodeType.NodeRange:
					this.CreateFilteredIterator(qilNode2, "$$$iterRange", typeof(NodeRangeIterator), XmlILMethods.NodeRangeCreate, XmlILMethods.NodeRangeNext, xmlNodeKindFlags, qilName, TriState.Unknown, ((QilBinary)qilNode).Right);
					return true;
				default:
					if (nodeType == QilNodeType.XPathFollowing)
					{
						this.CreateFilteredIterator(qilNode2, "$$$iterFoll", typeof(XPathFollowingIterator), XmlILMethods.XPFollCreate, XmlILMethods.XPFollNext, xmlNodeKindFlags, qilName, TriState.Unknown, null);
						return true;
					}
					if (nodeType == QilNodeType.XPathPreceding)
					{
						this.CreateFilteredIterator(qilNode2, "$$$iterPrec", typeof(XPathPrecedingIterator), XmlILMethods.XPPrecCreate, XmlILMethods.XPPrecNext, xmlNodeKindFlags, qilName, TriState.Unknown, null);
						return true;
					}
					break;
				}
			}
			else
			{
				if (optimizerPatterns.MatchesPattern(OptimizerPatternName.FilterAttributeKind))
				{
					QilNode qilNode2 = (QilNode)optimizerPatterns.GetArgument(OptimizerPatternArgument.StepInput);
					this.CreateSimpleIterator(qilNode2, "$$$iterAttr", typeof(AttributeIterator), XmlILMethods.AttrCreate, XmlILMethods.AttrNext);
					return true;
				}
				if (optimizerPatterns.MatchesPattern(OptimizerPatternName.EqualityIndex))
				{
					Label lblOnEnd = this._helper.DefineLabel();
					Label label = this._helper.DefineLabel();
					QilIterator qilIterator = (QilIterator)optimizerPatterns.GetArgument(OptimizerPatternArgument.StepNode);
					QilNode n = (QilNode)optimizerPatterns.GetArgument(OptimizerPatternArgument.StepInput);
					LocalBuilder locBldr = this._helper.DeclareLocal("$$$index", typeof(XmlILIndex));
					this._helper.LoadQueryRuntime();
					this._helper.Emit(OpCodes.Ldarg_1);
					this._helper.LoadInteger(this._indexId);
					this._helper.Emit(OpCodes.Ldloca, locBldr);
					this._helper.Call(XmlILMethods.FindIndex);
					this._helper.Emit(OpCodes.Brtrue, label);
					this._helper.LoadQueryRuntime();
					this._helper.Emit(OpCodes.Ldarg_1);
					this._helper.LoadInteger(this._indexId);
					this._helper.Emit(OpCodes.Ldloc, locBldr);
					this.StartNestedIterator(qilIterator, lblOnEnd);
					this.StartBinding(qilIterator);
					this.Visit(n);
					this._iterCurr.EnsureStackNoCache();
					this.VisitFor(qilIterator);
					this._iterCurr.EnsureStackNoCache();
					this._iterCurr.EnsureItemStorageType(qilIterator.XmlType, typeof(XPathNavigator));
					this._helper.Call(XmlILMethods.IndexAdd);
					this._helper.Emit(OpCodes.Ldloc, locBldr);
					this._iterCurr.LoopToEnd(lblOnEnd);
					this.EndBinding(qilIterator);
					this.EndNestedIterator(qilIterator);
					this._helper.Call(XmlILMethods.AddNewIndex);
					this._helper.MarkLabel(label);
					this._helper.Emit(OpCodes.Ldloc, locBldr);
					this._helper.Emit(OpCodes.Ldarg_2);
					this._helper.Call(XmlILMethods.IndexLookup);
					this._iterCurr.Storage = StorageDescriptor.Stack(typeof(XPathNavigator), true);
					this._indexId++;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003927 RID: 14631 RVA: 0x0018B3B0 File Offset: 0x00189FB0
		private void StartBinding(QilIterator ndIter)
		{
			OptimizerPatterns patt = OptimizerPatterns.Read(ndIter);
			if (this._qil.IsDebug && ndIter.SourceLine != null)
			{
				this._helper.DebugSequencePoint(ndIter.SourceLine);
			}
			if (ndIter.NodeType == QilNodeType.For || ndIter.XmlType.IsSingleton)
			{
				this.StartForBinding(ndIter, patt);
			}
			else
			{
				this.StartLetBinding(ndIter);
			}
			XmlILAnnotation.Write(ndIter).CachedIteratorDescriptor = this._iterNested;
		}

		// Token: 0x06003928 RID: 14632 RVA: 0x0018B424 File Offset: 0x0018A024
		private void StartForBinding(QilIterator ndFor, OptimizerPatterns patt)
		{
			LocalBuilder localBuilder = null;
			if (this._iterCurr.HasLabelNext)
			{
				this.StartNestedIterator(ndFor.Binding, this._iterCurr.GetLabelNext());
			}
			else
			{
				this.StartNestedIterator(ndFor.Binding);
			}
			if (patt.MatchesPattern(OptimizerPatternName.IsPositional))
			{
				localBuilder = this._helper.DeclareLocal("$$$pos", typeof(int));
				this._helper.Emit(OpCodes.Ldc_I4_0);
				this._helper.Emit(OpCodes.Stloc, localBuilder);
			}
			this.Visit(ndFor.Binding);
			if (this._qil.IsDebug && ndFor.DebugName != null)
			{
				this._helper.DebugStartScope();
				this._iterCurr.EnsureLocalNoCache("$$$for");
			}
			else
			{
				this._iterCurr.EnsureNoStackNoCache("$$$for");
			}
			if (patt.MatchesPattern(OptimizerPatternName.IsPositional))
			{
				this._helper.Emit(OpCodes.Ldloc, localBuilder);
				this._helper.Emit(OpCodes.Ldc_I4_1);
				this._helper.Emit(OpCodes.Add);
				this._helper.Emit(OpCodes.Stloc, localBuilder);
				if (patt.MatchesPattern(OptimizerPatternName.MaxPosition))
				{
					this._helper.Emit(OpCodes.Ldloc, localBuilder);
					this._helper.LoadInteger((int)patt.GetArgument(OptimizerPatternArgument.ElementQName));
					this._helper.Emit(OpCodes.Bgt, this._iterCurr.ParentIterator.GetLabelNext());
				}
				this._iterCurr.LocalPosition = localBuilder;
			}
			this.EndNestedIterator(ndFor.Binding);
			this._iterCurr.SetIterator(this._iterNested);
		}

		// Token: 0x06003929 RID: 14633 RVA: 0x0018B5C4 File Offset: 0x0018A1C4
		public void StartLetBinding(QilIterator ndLet)
		{
			this.StartNestedIterator(ndLet);
			this.NestedVisit(ndLet.Binding, this.GetItemStorageType(ndLet), !ndLet.XmlType.IsSingleton);
			if (this._qil.IsDebug && ndLet.DebugName != null)
			{
				this._helper.DebugStartScope();
				this._iterCurr.EnsureLocal("$$$cache");
			}
			else
			{
				this._iterCurr.EnsureNoStack("$$$cache");
			}
			this.EndNestedIterator(ndLet);
		}

		// Token: 0x0600392A RID: 14634 RVA: 0x0018B642 File Offset: 0x0018A242
		private void EndBinding(QilIterator ndIter)
		{
			if (this._qil.IsDebug && ndIter.DebugName != null)
			{
				this._helper.DebugEndScope();
			}
		}

		// Token: 0x0600392B RID: 14635 RVA: 0x0018B664 File Offset: 0x0018A264
		protected override QilNode VisitPositionOf(QilUnary ndPos)
		{
			QilIterator nd = ndPos.Child as QilIterator;
			LocalBuilder localPosition = XmlILAnnotation.Write(nd).CachedIteratorDescriptor.LocalPosition;
			this._iterCurr.Storage = StorageDescriptor.Local(localPosition, typeof(int), false);
			return ndPos;
		}

		// Token: 0x0600392C RID: 14636 RVA: 0x0018B6AC File Offset: 0x0018A2AC
		protected override QilNode VisitSort(QilLoop ndSort)
		{
			Type itemStorageType = this.GetItemStorageType(ndSort);
			Label lblOnEnd = this._helper.DefineLabel();
			XmlILStorageMethods xmlILStorageMethods = XmlILMethods.StorageMethods[itemStorageType];
			LocalBuilder localBuilder = this._helper.DeclareLocal("$$$cache", xmlILStorageMethods.SeqType);
			this._helper.Emit(OpCodes.Ldloc, localBuilder);
			this._helper.Call(xmlILStorageMethods.SeqReuse);
			this._helper.Emit(OpCodes.Stloc, localBuilder);
			this._helper.Emit(OpCodes.Ldloc, localBuilder);
			LocalBuilder localBuilder2 = this._helper.DeclareLocal("$$$keys", typeof(XmlSortKeyAccumulator));
			this._helper.Emit(OpCodes.Ldloca, localBuilder2);
			this._helper.Call(XmlILMethods.SortKeyCreate);
			this.StartNestedIterator(ndSort.Variable, lblOnEnd);
			this.StartBinding(ndSort.Variable);
			this._iterCurr.EnsureStackNoCache();
			this._iterCurr.EnsureItemStorageType(ndSort.Variable.XmlType, this.GetItemStorageType(ndSort.Variable));
			this._helper.Call(xmlILStorageMethods.SeqAdd);
			this._helper.Emit(OpCodes.Ldloca, localBuilder2);
			foreach (QilNode qilNode in ndSort.Body)
			{
				QilSortKey ndKey = (QilSortKey)qilNode;
				this.VisitSortKey(ndKey, localBuilder2);
			}
			this._helper.Call(XmlILMethods.SortKeyFinish);
			this._helper.Emit(OpCodes.Ldloc, localBuilder);
			this._iterCurr.LoopToEnd(lblOnEnd);
			this._helper.Emit(OpCodes.Pop);
			this._helper.Emit(OpCodes.Ldloc, localBuilder);
			this._helper.Emit(OpCodes.Ldloca, localBuilder2);
			this._helper.Call(XmlILMethods.SortKeyKeys);
			this._helper.Call(xmlILStorageMethods.SeqSortByKeys);
			this._iterCurr.Storage = StorageDescriptor.Local(localBuilder, itemStorageType, true);
			this.EndBinding(ndSort.Variable);
			this.EndNestedIterator(ndSort.Variable);
			this._iterCurr.SetIterator(this._iterNested);
			return ndSort;
		}

		// Token: 0x0600392D RID: 14637 RVA: 0x0018B8E8 File Offset: 0x0018A4E8
		private void VisitSortKey(QilSortKey ndKey, LocalBuilder locKeys)
		{
			this._helper.Emit(OpCodes.Ldloca, locKeys);
			if (ndKey.Collation.NodeType == QilNodeType.LiteralString)
			{
				this._helper.CallGetCollation(this._helper.StaticData.DeclareCollation((QilLiteral)ndKey.Collation));
			}
			else
			{
				this._helper.LoadQueryRuntime();
				this.NestedVisitEnsureStack(ndKey.Collation);
				this._helper.Call(XmlILMethods.CreateCollation);
			}
			if (ndKey.XmlType.IsSingleton)
			{
				this.NestedVisitEnsureStack(ndKey.Key);
				this._helper.AddSortKey(ndKey.Key.XmlType);
				return;
			}
			Label label = this._helper.DefineLabel();
			this.StartNestedIterator(ndKey.Key, label);
			this.Visit(ndKey.Key);
			this._iterCurr.EnsureStackNoCache();
			this._iterCurr.EnsureItemStorageType(ndKey.Key.XmlType, this.GetItemStorageType(ndKey.Key));
			this._helper.AddSortKey(ndKey.Key.XmlType);
			Label label2 = this._helper.DefineLabel();
			this._helper.EmitUnconditionalBranch(OpCodes.Br_S, label2);
			this._helper.MarkLabel(label);
			this._helper.AddSortKey(null);
			this._helper.MarkLabel(label2);
			this.EndNestedIterator(ndKey.Key);
		}

		// Token: 0x0600392E RID: 14638 RVA: 0x0018BA50 File Offset: 0x0018A650
		protected override QilNode VisitDocOrderDistinct(QilUnary ndDod)
		{
			if (ndDod.XmlType.IsSingleton)
			{
				return this.Visit(ndDod.Child);
			}
			if (this.HandleDodPatterns(ndDod))
			{
				return ndDod;
			}
			this._helper.LoadQueryRuntime();
			this.NestedVisitEnsureCache(ndDod.Child, typeof(XPathNavigator));
			this._iterCurr.EnsureStack();
			this._helper.Call(XmlILMethods.DocOrder);
			return ndDod;
		}

		// Token: 0x0600392F RID: 14639 RVA: 0x0018BAC0 File Offset: 0x0018A6C0
		private bool HandleDodPatterns(QilUnary ndDod)
		{
			OptimizerPatterns optimizerPatterns = OptimizerPatterns.Read(ndDod);
			bool flag = optimizerPatterns.MatchesPattern(OptimizerPatternName.JoinAndDod);
			if (flag || optimizerPatterns.MatchesPattern(OptimizerPatternName.DodReverse))
			{
				OptimizerPatterns optimizerPatterns2 = OptimizerPatterns.Read((QilNode)optimizerPatterns.GetArgument(OptimizerPatternArgument.ElementQName));
				XmlNodeKindFlags kinds;
				QilName ndName;
				if (optimizerPatterns2.MatchesPattern(OptimizerPatternName.FilterElements))
				{
					kinds = XmlNodeKindFlags.Element;
					ndName = (QilName)optimizerPatterns2.GetArgument(OptimizerPatternArgument.ElementQName);
				}
				else if (optimizerPatterns2.MatchesPattern(OptimizerPatternName.FilterContentKind))
				{
					kinds = ((XmlQueryType)optimizerPatterns2.GetArgument(OptimizerPatternArgument.ElementQName)).NodeKinds;
					ndName = null;
				}
				else
				{
					kinds = (((ndDod.XmlType.NodeKinds & XmlNodeKindFlags.Attribute) != XmlNodeKindFlags.None) ? XmlNodeKindFlags.Any : XmlNodeKindFlags.Content);
					ndName = null;
				}
				QilNode qilNode = (QilNode)optimizerPatterns2.GetArgument(OptimizerPatternArgument.StepNode);
				if (flag)
				{
					QilNodeType nodeType = qilNode.NodeType;
					if (nodeType <= QilNodeType.DescendantOrSelf)
					{
						if (nodeType == QilNodeType.Content)
						{
							this.CreateContainerIterator(ndDod, "$$$iterContent", typeof(ContentMergeIterator), XmlILMethods.ContentMergeCreate, XmlILMethods.ContentMergeNext, kinds, ndName, TriState.Unknown);
							return true;
						}
						if (nodeType - QilNodeType.Descendant <= 1)
						{
							this.CreateContainerIterator(ndDod, "$$$iterDesc", typeof(DescendantMergeIterator), XmlILMethods.DescMergeCreate, XmlILMethods.DescMergeNext, kinds, ndName, (qilNode.NodeType == QilNodeType.Descendant) ? TriState.False : TriState.True);
							return true;
						}
					}
					else
					{
						if (nodeType == QilNodeType.FollowingSibling)
						{
							this.CreateContainerIterator(ndDod, "$$$iterFollSib", typeof(FollowingSiblingMergeIterator), XmlILMethods.FollSibMergeCreate, XmlILMethods.FollSibMergeNext, kinds, ndName, TriState.Unknown);
							return true;
						}
						if (nodeType == QilNodeType.XPathFollowing)
						{
							this.CreateContainerIterator(ndDod, "$$$iterFoll", typeof(XPathFollowingMergeIterator), XmlILMethods.XPFollMergeCreate, XmlILMethods.XPFollMergeNext, kinds, ndName, TriState.Unknown);
							return true;
						}
						if (nodeType == QilNodeType.XPathPreceding)
						{
							this.CreateContainerIterator(ndDod, "$$$iterPrec", typeof(XPathPrecedingMergeIterator), XmlILMethods.XPPrecMergeCreate, XmlILMethods.XPPrecMergeNext, kinds, ndName, TriState.Unknown);
							return true;
						}
					}
				}
				else
				{
					QilNode ndCtxt = (QilNode)optimizerPatterns2.GetArgument(OptimizerPatternArgument.StepInput);
					QilNodeType nodeType2 = qilNode.NodeType;
					if (nodeType2 - QilNodeType.Ancestor <= 1)
					{
						this.CreateFilteredIterator(ndCtxt, "$$$iterAnc", typeof(AncestorDocOrderIterator), XmlILMethods.AncDOCreate, XmlILMethods.AncDONext, kinds, ndName, (qilNode.NodeType == QilNodeType.Ancestor) ? TriState.False : TriState.True, null);
						return true;
					}
					if (nodeType2 == QilNodeType.PrecedingSibling)
					{
						this.CreateFilteredIterator(ndCtxt, "$$$iterPreSib", typeof(PrecedingSiblingDocOrderIterator), XmlILMethods.PreSibDOCreate, XmlILMethods.PreSibDONext, kinds, ndName, TriState.Unknown, null);
						return true;
					}
					if (nodeType2 == QilNodeType.XPathPreceding)
					{
						this.CreateFilteredIterator(ndCtxt, "$$$iterPrec", typeof(XPathPrecedingDocOrderIterator), XmlILMethods.XPPrecDOCreate, XmlILMethods.XPPrecDONext, kinds, ndName, TriState.Unknown, null);
						return true;
					}
				}
			}
			else if (optimizerPatterns.MatchesPattern(OptimizerPatternName.DodMerge))
			{
				LocalBuilder locBldr = this._helper.DeclareLocal("$$$dodMerge", typeof(DodSequenceMerge));
				Label lblOnEnd = this._helper.DefineLabel();
				this._helper.Emit(OpCodes.Ldloca, locBldr);
				this._helper.LoadQueryRuntime();
				this._helper.Call(XmlILMethods.DodMergeCreate);
				this._helper.Emit(OpCodes.Ldloca, locBldr);
				this.StartNestedIterator(ndDod.Child, lblOnEnd);
				this.Visit(ndDod.Child);
				this._iterCurr.EnsureStack();
				this._helper.Call(XmlILMethods.DodMergeAdd);
				this._helper.Emit(OpCodes.Ldloca, locBldr);
				this._iterCurr.LoopToEnd(lblOnEnd);
				this.EndNestedIterator(ndDod.Child);
				this._helper.Call(XmlILMethods.DodMergeSeq);
				this._iterCurr.Storage = StorageDescriptor.Stack(typeof(XPathNavigator), true);
				return true;
			}
			return false;
		}

		// Token: 0x06003930 RID: 14640 RVA: 0x0018BE28 File Offset: 0x0018AA28
		protected override QilNode VisitInvoke(QilInvoke ndInvoke)
		{
			QilFunction function = ndInvoke.Function;
			MethodInfo functionBinding = XmlILAnnotation.Write(function).FunctionBinding;
			bool flag = XmlILConstructInfo.Read(function).ConstructMethod == XmlILConstructMethod.Writer;
			this._helper.LoadQueryRuntime();
			for (int i = 0; i < ndInvoke.Arguments.Count; i++)
			{
				QilNode nd = ndInvoke.Arguments[i];
				QilNode qilNode = ndInvoke.Function.Arguments[i];
				this.NestedVisitEnsureStack(nd, this.GetItemStorageType(qilNode), !qilNode.XmlType.IsSingleton);
			}
			if (OptimizerPatterns.Read(ndInvoke).MatchesPattern(OptimizerPatternName.TailCall))
			{
				this._helper.TailCall(functionBinding);
			}
			else
			{
				this._helper.Call(functionBinding);
			}
			if (!flag)
			{
				this._iterCurr.Storage = StorageDescriptor.Stack(this.GetItemStorageType(ndInvoke), !ndInvoke.XmlType.IsSingleton);
			}
			else
			{
				this._iterCurr.Storage = StorageDescriptor.None();
			}
			return ndInvoke;
		}

		// Token: 0x06003931 RID: 14641 RVA: 0x0018BF1C File Offset: 0x0018AB1C
		protected override QilNode VisitContent(QilUnary ndContent)
		{
			this.CreateSimpleIterator(ndContent.Child, "$$$iterAttrContent", typeof(AttributeContentIterator), XmlILMethods.AttrContentCreate, XmlILMethods.AttrContentNext);
			return ndContent;
		}

		// Token: 0x06003932 RID: 14642 RVA: 0x0018BF44 File Offset: 0x0018AB44
		protected override QilNode VisitAttribute(QilBinary ndAttr)
		{
			QilName qilName = ndAttr.Right as QilName;
			LocalBuilder localBuilder = this._helper.DeclareLocal("$$$navAttr", typeof(XPathNavigator));
			this.SyncToNavigator(localBuilder, ndAttr.Left);
			this._helper.Emit(OpCodes.Ldloc, localBuilder);
			this._helper.CallGetAtomizedName(this._helper.StaticData.DeclareName(qilName.LocalName));
			this._helper.CallGetAtomizedName(this._helper.StaticData.DeclareName(qilName.NamespaceUri));
			this._helper.Call(XmlILMethods.NavMoveAttr);
			this._helper.Emit(OpCodes.Brfalse, this._iterCurr.GetLabelNext());
			this._iterCurr.Storage = StorageDescriptor.Local(localBuilder, typeof(XPathNavigator), false);
			return ndAttr;
		}

		// Token: 0x06003933 RID: 14643 RVA: 0x0018C020 File Offset: 0x0018AC20
		protected override QilNode VisitParent(QilUnary ndParent)
		{
			LocalBuilder localBuilder = this._helper.DeclareLocal("$$$navParent", typeof(XPathNavigator));
			this.SyncToNavigator(localBuilder, ndParent.Child);
			this._helper.Emit(OpCodes.Ldloc, localBuilder);
			this._helper.Call(XmlILMethods.NavMoveParent);
			this._helper.Emit(OpCodes.Brfalse, this._iterCurr.GetLabelNext());
			this._iterCurr.Storage = StorageDescriptor.Local(localBuilder, typeof(XPathNavigator), false);
			return ndParent;
		}

		// Token: 0x06003934 RID: 14644 RVA: 0x0018C0B0 File Offset: 0x0018ACB0
		protected override QilNode VisitRoot(QilUnary ndRoot)
		{
			LocalBuilder localBuilder = this._helper.DeclareLocal("$$$navRoot", typeof(XPathNavigator));
			this.SyncToNavigator(localBuilder, ndRoot.Child);
			this._helper.Emit(OpCodes.Ldloc, localBuilder);
			this._helper.Call(XmlILMethods.NavMoveRoot);
			this._iterCurr.Storage = StorageDescriptor.Local(localBuilder, typeof(XPathNavigator), false);
			return ndRoot;
		}

		// Token: 0x06003935 RID: 14645 RVA: 0x0018C123 File Offset: 0x0018AD23
		protected override QilNode VisitXmlContext(QilNode ndCtxt)
		{
			this._helper.LoadQueryContext();
			this._helper.Call(XmlILMethods.GetDefaultDataSource);
			this._iterCurr.Storage = StorageDescriptor.Stack(typeof(XPathNavigator), false);
			return ndCtxt;
		}

		// Token: 0x06003936 RID: 14646 RVA: 0x0018C15C File Offset: 0x0018AD5C
		protected override QilNode VisitDescendant(QilUnary ndDesc)
		{
			this.CreateFilteredIterator(ndDesc.Child, "$$$iterDesc", typeof(DescendantIterator), XmlILMethods.DescCreate, XmlILMethods.DescNext, XmlNodeKindFlags.Any, null, TriState.False, null);
			return ndDesc;
		}

		// Token: 0x06003937 RID: 14647 RVA: 0x0018C194 File Offset: 0x0018AD94
		protected override QilNode VisitDescendantOrSelf(QilUnary ndDesc)
		{
			this.CreateFilteredIterator(ndDesc.Child, "$$$iterDesc", typeof(DescendantIterator), XmlILMethods.DescCreate, XmlILMethods.DescNext, XmlNodeKindFlags.Any, null, TriState.True, null);
			return ndDesc;
		}

		// Token: 0x06003938 RID: 14648 RVA: 0x0018C1CC File Offset: 0x0018ADCC
		protected override QilNode VisitAncestor(QilUnary ndAnc)
		{
			this.CreateFilteredIterator(ndAnc.Child, "$$$iterAnc", typeof(AncestorIterator), XmlILMethods.AncCreate, XmlILMethods.AncNext, XmlNodeKindFlags.Any, null, TriState.False, null);
			return ndAnc;
		}

		// Token: 0x06003939 RID: 14649 RVA: 0x0018C204 File Offset: 0x0018AE04
		protected override QilNode VisitAncestorOrSelf(QilUnary ndAnc)
		{
			this.CreateFilteredIterator(ndAnc.Child, "$$$iterAnc", typeof(AncestorIterator), XmlILMethods.AncCreate, XmlILMethods.AncNext, XmlNodeKindFlags.Any, null, TriState.True, null);
			return ndAnc;
		}

		// Token: 0x0600393A RID: 14650 RVA: 0x0018C23C File Offset: 0x0018AE3C
		protected override QilNode VisitPreceding(QilUnary ndPrec)
		{
			this.CreateFilteredIterator(ndPrec.Child, "$$$iterPrec", typeof(PrecedingIterator), XmlILMethods.PrecCreate, XmlILMethods.PrecNext, XmlNodeKindFlags.Any, null, TriState.Unknown, null);
			return ndPrec;
		}

		// Token: 0x0600393B RID: 14651 RVA: 0x0018C274 File Offset: 0x0018AE74
		protected override QilNode VisitFollowingSibling(QilUnary ndFollSib)
		{
			this.CreateFilteredIterator(ndFollSib.Child, "$$$iterFollSib", typeof(FollowingSiblingIterator), XmlILMethods.FollSibCreate, XmlILMethods.FollSibNext, XmlNodeKindFlags.Any, null, TriState.Unknown, null);
			return ndFollSib;
		}

		// Token: 0x0600393C RID: 14652 RVA: 0x0018C2AC File Offset: 0x0018AEAC
		protected override QilNode VisitPrecedingSibling(QilUnary ndPreSib)
		{
			this.CreateFilteredIterator(ndPreSib.Child, "$$$iterPreSib", typeof(PrecedingSiblingIterator), XmlILMethods.PreSibCreate, XmlILMethods.PreSibNext, XmlNodeKindFlags.Any, null, TriState.Unknown, null);
			return ndPreSib;
		}

		// Token: 0x0600393D RID: 14653 RVA: 0x0018C2E4 File Offset: 0x0018AEE4
		protected override QilNode VisitNodeRange(QilBinary ndRange)
		{
			this.CreateFilteredIterator(ndRange.Left, "$$$iterRange", typeof(NodeRangeIterator), XmlILMethods.NodeRangeCreate, XmlILMethods.NodeRangeNext, XmlNodeKindFlags.Any, null, TriState.Unknown, ndRange.Right);
			return ndRange;
		}

		// Token: 0x0600393E RID: 14654 RVA: 0x0018C324 File Offset: 0x0018AF24
		protected override QilNode VisitDeref(QilBinary ndDeref)
		{
			LocalBuilder localBuilder = this._helper.DeclareLocal("$$$iterId", typeof(IdIterator));
			this._helper.Emit(OpCodes.Ldloca, localBuilder);
			this.NestedVisitEnsureStack(ndDeref.Left);
			this.NestedVisitEnsureStack(ndDeref.Right);
			this._helper.Call(XmlILMethods.IdCreate);
			this.GenerateSimpleIterator(typeof(XPathNavigator), localBuilder, XmlILMethods.IdNext);
			return ndDeref;
		}

		// Token: 0x0600393F RID: 14655 RVA: 0x0018C39C File Offset: 0x0018AF9C
		protected override QilNode VisitElementCtor(QilBinary ndElem)
		{
			XmlILConstructInfo xmlILConstructInfo = XmlILConstructInfo.Read(ndElem);
			bool flag = this.CheckWithinContent(xmlILConstructInfo) || !xmlILConstructInfo.IsNamespaceInScope || this.ElementCachesAttributes(xmlILConstructInfo);
			if (XmlILConstructInfo.Read(ndElem.Right).FinalStates == PossibleXmlStates.Any)
			{
				flag = true;
			}
			if (xmlILConstructInfo.FinalStates == PossibleXmlStates.Any)
			{
				flag = true;
			}
			if (!flag)
			{
				this.BeforeStartChecks(ndElem);
			}
			GenerateNameType nameType = this.LoadNameAndType(XPathNodeType.Element, ndElem.Left, true, flag);
			this._helper.CallWriteStartElement(nameType, flag);
			this.NestedVisit(ndElem.Right);
			if (XmlILConstructInfo.Read(ndElem.Right).FinalStates == PossibleXmlStates.EnumAttrs && !flag)
			{
				this._helper.CallStartElementContent();
			}
			nameType = this.LoadNameAndType(XPathNodeType.Element, ndElem.Left, false, flag);
			this._helper.CallWriteEndElement(nameType, flag);
			if (!flag)
			{
				this.AfterEndChecks(ndElem);
			}
			this._iterCurr.Storage = StorageDescriptor.None();
			return ndElem;
		}

		// Token: 0x06003940 RID: 14656 RVA: 0x0018C478 File Offset: 0x0018B078
		protected override QilNode VisitAttributeCtor(QilBinary ndAttr)
		{
			XmlILConstructInfo xmlILConstructInfo = XmlILConstructInfo.Read(ndAttr);
			bool flag = this.CheckEnumAttrs(xmlILConstructInfo) || !xmlILConstructInfo.IsNamespaceInScope;
			if (!flag)
			{
				this.BeforeStartChecks(ndAttr);
			}
			GenerateNameType nameType = this.LoadNameAndType(XPathNodeType.Attribute, ndAttr.Left, true, flag);
			this._helper.CallWriteStartAttribute(nameType, flag);
			this.NestedVisit(ndAttr.Right);
			this._helper.CallWriteEndAttribute(flag);
			if (!flag)
			{
				this.AfterEndChecks(ndAttr);
			}
			this._iterCurr.Storage = StorageDescriptor.None();
			return ndAttr;
		}

		// Token: 0x06003941 RID: 14657 RVA: 0x0018C4FC File Offset: 0x0018B0FC
		protected override QilNode VisitCommentCtor(QilUnary ndComment)
		{
			this._helper.CallWriteStartComment();
			this.NestedVisit(ndComment.Child);
			this._helper.CallWriteEndComment();
			this._iterCurr.Storage = StorageDescriptor.None();
			return ndComment;
		}

		// Token: 0x06003942 RID: 14658 RVA: 0x0018C534 File Offset: 0x0018B134
		protected override QilNode VisitPICtor(QilBinary ndPI)
		{
			this._helper.LoadQueryOutput();
			this.NestedVisitEnsureStack(ndPI.Left);
			this._helper.CallWriteStartPI();
			this.NestedVisit(ndPI.Right);
			this._helper.CallWriteEndPI();
			this._iterCurr.Storage = StorageDescriptor.None();
			return ndPI;
		}

		// Token: 0x06003943 RID: 14659 RVA: 0x0018C58B File Offset: 0x0018B18B
		protected override QilNode VisitTextCtor(QilUnary ndText)
		{
			return this.VisitTextCtor(ndText, false);
		}

		// Token: 0x06003944 RID: 14660 RVA: 0x0018C595 File Offset: 0x0018B195
		protected override QilNode VisitRawTextCtor(QilUnary ndText)
		{
			return this.VisitTextCtor(ndText, true);
		}

		// Token: 0x06003945 RID: 14661 RVA: 0x0018C5A0 File Offset: 0x0018B1A0
		private QilNode VisitTextCtor(QilUnary ndText, bool disableOutputEscaping)
		{
			XmlILConstructInfo xmlILConstructInfo = XmlILConstructInfo.Read(ndText);
			PossibleXmlStates initialStates = xmlILConstructInfo.InitialStates;
			bool flag = initialStates - PossibleXmlStates.WithinAttr > 2 && this.CheckWithinContent(xmlILConstructInfo);
			if (!flag)
			{
				this.BeforeStartChecks(ndText);
			}
			this._helper.LoadQueryOutput();
			this.NestedVisitEnsureStack(ndText.Child);
			switch (xmlILConstructInfo.InitialStates)
			{
			case PossibleXmlStates.WithinAttr:
				this._helper.CallWriteString(false, flag);
				break;
			case PossibleXmlStates.WithinComment:
				this._helper.Call(XmlILMethods.CommentText);
				break;
			case PossibleXmlStates.WithinPI:
				this._helper.Call(XmlILMethods.PIText);
				break;
			default:
				this._helper.CallWriteString(disableOutputEscaping, flag);
				break;
			}
			if (!flag)
			{
				this.AfterEndChecks(ndText);
			}
			this._iterCurr.Storage = StorageDescriptor.None();
			return ndText;
		}

		// Token: 0x06003946 RID: 14662 RVA: 0x0018C666 File Offset: 0x0018B266
		protected override QilNode VisitDocumentCtor(QilUnary ndDoc)
		{
			this._helper.CallWriteStartRoot();
			this.NestedVisit(ndDoc.Child);
			this._helper.CallWriteEndRoot();
			this._iterCurr.Storage = StorageDescriptor.None();
			return ndDoc;
		}

		// Token: 0x06003947 RID: 14663 RVA: 0x0018C69C File Offset: 0x0018B29C
		protected override QilNode VisitNamespaceDecl(QilBinary ndNmsp)
		{
			XmlILConstructInfo info = XmlILConstructInfo.Read(ndNmsp);
			bool flag = this.CheckEnumAttrs(info) || this.MightHaveNamespacesAfterAttributes(info);
			if (!flag)
			{
				this.BeforeStartChecks(ndNmsp);
			}
			this._helper.LoadQueryOutput();
			this.NestedVisitEnsureStack(ndNmsp.Left);
			this.NestedVisitEnsureStack(ndNmsp.Right);
			this._helper.CallWriteNamespaceDecl(flag);
			if (!flag)
			{
				this.AfterEndChecks(ndNmsp);
			}
			this._iterCurr.Storage = StorageDescriptor.None();
			return ndNmsp;
		}

		// Token: 0x06003948 RID: 14664 RVA: 0x0018C718 File Offset: 0x0018B318
		protected override QilNode VisitRtfCtor(QilBinary ndRtf)
		{
			OptimizerPatterns optimizerPatterns = OptimizerPatterns.Read(ndRtf);
			string text = (QilLiteral)ndRtf.Right;
			if (optimizerPatterns.MatchesPattern(OptimizerPatternName.SingleTextRtf))
			{
				this._helper.LoadQueryRuntime();
				this.NestedVisitEnsureStack((QilNode)optimizerPatterns.GetArgument(OptimizerPatternArgument.ElementQName));
				this._helper.Emit(OpCodes.Ldstr, text);
				this._helper.Call(XmlILMethods.RtfConstr);
			}
			else
			{
				this._helper.CallStartRtfConstruction(text);
				this.NestedVisit(ndRtf.Left);
				this._helper.CallEndRtfConstruction();
			}
			this._iterCurr.Storage = StorageDescriptor.Stack(typeof(XPathNavigator), false);
			return ndRtf;
		}

		// Token: 0x06003949 RID: 14665 RVA: 0x0018C7C6 File Offset: 0x0018B3C6
		protected override QilNode VisitNameOf(QilUnary ndName)
		{
			return this.VisitNodeProperty(ndName);
		}

		// Token: 0x0600394A RID: 14666 RVA: 0x0018C7C6 File Offset: 0x0018B3C6
		protected override QilNode VisitLocalNameOf(QilUnary ndName)
		{
			return this.VisitNodeProperty(ndName);
		}

		// Token: 0x0600394B RID: 14667 RVA: 0x0018C7C6 File Offset: 0x0018B3C6
		protected override QilNode VisitNamespaceUriOf(QilUnary ndName)
		{
			return this.VisitNodeProperty(ndName);
		}

		// Token: 0x0600394C RID: 14668 RVA: 0x0018C7C6 File Offset: 0x0018B3C6
		protected override QilNode VisitPrefixOf(QilUnary ndName)
		{
			return this.VisitNodeProperty(ndName);
		}

		// Token: 0x0600394D RID: 14669 RVA: 0x0018C7D0 File Offset: 0x0018B3D0
		private QilNode VisitNodeProperty(QilUnary ndProp)
		{
			this.NestedVisitEnsureStack(ndProp.Child);
			switch (ndProp.NodeType)
			{
			case QilNodeType.NameOf:
				this._helper.Emit(OpCodes.Dup);
				this._helper.Call(XmlILMethods.NavLocalName);
				this._helper.Call(XmlILMethods.NavNmsp);
				this._helper.Construct(XmlILConstructors.QName);
				this._iterCurr.Storage = StorageDescriptor.Stack(typeof(XmlQualifiedName), false);
				break;
			case QilNodeType.LocalNameOf:
				this._helper.Call(XmlILMethods.NavLocalName);
				this._iterCurr.Storage = StorageDescriptor.Stack(typeof(string), false);
				break;
			case QilNodeType.NamespaceUriOf:
				this._helper.Call(XmlILMethods.NavNmsp);
				this._iterCurr.Storage = StorageDescriptor.Stack(typeof(string), false);
				break;
			case QilNodeType.PrefixOf:
				this._helper.Call(XmlILMethods.NavPrefix);
				this._iterCurr.Storage = StorageDescriptor.Stack(typeof(string), false);
				break;
			}
			return ndProp;
		}

		// Token: 0x0600394E RID: 14670 RVA: 0x0018C8F4 File Offset: 0x0018B4F4
		protected override QilNode VisitTypeAssert(QilTargetType ndTypeAssert)
		{
			if (!ndTypeAssert.Source.XmlType.IsSingleton && ndTypeAssert.XmlType.IsSingleton && !this._iterCurr.HasLabelNext)
			{
				Label label = this._helper.DefineLabel();
				this._helper.MarkLabel(label);
				this.NestedVisit(ndTypeAssert.Source, label);
			}
			else
			{
				this.Visit(ndTypeAssert.Source);
			}
			this._iterCurr.EnsureItemStorageType(ndTypeAssert.Source.XmlType, this.GetItemStorageType(ndTypeAssert));
			return ndTypeAssert;
		}

		// Token: 0x0600394F RID: 14671 RVA: 0x0018C980 File Offset: 0x0018B580
		protected override QilNode VisitIsType(QilTargetType ndIsType)
		{
			XmlQueryType xmlType = ndIsType.Source.XmlType;
			XmlQueryType targetType = ndIsType.TargetType;
			if (xmlType.IsSingleton && targetType == XmlQueryTypeFactory.Node)
			{
				this.NestedVisitEnsureStack(ndIsType.Source);
				this._helper.Call(XmlILMethods.ItemIsNode);
				this.ZeroCompare(QilNodeType.Ne, true);
				return ndIsType;
			}
			if (this.MatchesNodeKinds(ndIsType, xmlType, targetType))
			{
				return ndIsType;
			}
			XmlTypeCode xmlTypeCode;
			if (targetType == XmlQueryTypeFactory.Double)
			{
				xmlTypeCode = XmlTypeCode.Double;
			}
			else if (targetType == XmlQueryTypeFactory.String)
			{
				xmlTypeCode = XmlTypeCode.String;
			}
			else if (targetType == XmlQueryTypeFactory.Boolean)
			{
				xmlTypeCode = XmlTypeCode.Boolean;
			}
			else if (targetType == XmlQueryTypeFactory.Node)
			{
				xmlTypeCode = XmlTypeCode.Node;
			}
			else
			{
				xmlTypeCode = XmlTypeCode.None;
			}
			if (xmlTypeCode != XmlTypeCode.None)
			{
				this._helper.LoadQueryRuntime();
				this.NestedVisitEnsureStack(ndIsType.Source, typeof(XPathItem), !xmlType.IsSingleton);
				this._helper.LoadInteger((int)xmlTypeCode);
				this._helper.Call(xmlType.IsSingleton ? XmlILMethods.ItemMatchesCode : XmlILMethods.SeqMatchesCode);
				this.ZeroCompare(QilNodeType.Ne, true);
				return ndIsType;
			}
			this._helper.LoadQueryRuntime();
			this.NestedVisitEnsureStack(ndIsType.Source, typeof(XPathItem), !xmlType.IsSingleton);
			this._helper.LoadInteger(this._helper.StaticData.DeclareXmlType(targetType));
			this._helper.Call(xmlType.IsSingleton ? XmlILMethods.ItemMatchesType : XmlILMethods.SeqMatchesType);
			this.ZeroCompare(QilNodeType.Ne, true);
			return ndIsType;
		}

		// Token: 0x06003950 RID: 14672 RVA: 0x0018CAEC File Offset: 0x0018B6EC
		private bool MatchesNodeKinds(QilTargetType ndIsType, XmlQueryType typDerived, XmlQueryType typBase)
		{
			bool flag = true;
			if (!typBase.IsNode || !typBase.IsSingleton)
			{
				return false;
			}
			if (!typDerived.IsNode || !typDerived.IsSingleton || !typDerived.IsNotRtf)
			{
				return false;
			}
			XmlNodeKindFlags xmlNodeKindFlags = XmlNodeKindFlags.None;
			foreach (XmlQueryType xmlQueryType in typBase)
			{
				if (xmlQueryType == XmlQueryTypeFactory.Element)
				{
					xmlNodeKindFlags |= XmlNodeKindFlags.Element;
				}
				else if (xmlQueryType == XmlQueryTypeFactory.Attribute)
				{
					xmlNodeKindFlags |= XmlNodeKindFlags.Attribute;
				}
				else if (xmlQueryType == XmlQueryTypeFactory.Text)
				{
					xmlNodeKindFlags |= XmlNodeKindFlags.Text;
				}
				else if (xmlQueryType == XmlQueryTypeFactory.Document)
				{
					xmlNodeKindFlags |= XmlNodeKindFlags.Document;
				}
				else if (xmlQueryType == XmlQueryTypeFactory.Comment)
				{
					xmlNodeKindFlags |= XmlNodeKindFlags.Comment;
				}
				else if (xmlQueryType == XmlQueryTypeFactory.PI)
				{
					xmlNodeKindFlags |= XmlNodeKindFlags.PI;
				}
				else
				{
					if (xmlQueryType != XmlQueryTypeFactory.Namespace)
					{
						return false;
					}
					xmlNodeKindFlags |= XmlNodeKindFlags.Namespace;
				}
			}
			xmlNodeKindFlags = (typDerived.NodeKinds & xmlNodeKindFlags);
			if (!Bits.ExactlyOne((uint)xmlNodeKindFlags))
			{
				xmlNodeKindFlags = (~xmlNodeKindFlags & XmlNodeKindFlags.Any);
				flag = !flag;
			}
			XPathNodeType xpathNodeType;
			if (xmlNodeKindFlags <= XmlNodeKindFlags.Comment)
			{
				switch (xmlNodeKindFlags)
				{
				case XmlNodeKindFlags.Document:
					xpathNodeType = XPathNodeType.Root;
					goto IL_14A;
				case XmlNodeKindFlags.Element:
					xpathNodeType = XPathNodeType.Element;
					goto IL_14A;
				case XmlNodeKindFlags.Document | XmlNodeKindFlags.Element:
					break;
				case XmlNodeKindFlags.Attribute:
					xpathNodeType = XPathNodeType.Attribute;
					goto IL_14A;
				default:
					if (xmlNodeKindFlags == XmlNodeKindFlags.Comment)
					{
						xpathNodeType = XPathNodeType.Comment;
						goto IL_14A;
					}
					break;
				}
			}
			else
			{
				if (xmlNodeKindFlags == XmlNodeKindFlags.PI)
				{
					xpathNodeType = XPathNodeType.ProcessingInstruction;
					goto IL_14A;
				}
				if (xmlNodeKindFlags == XmlNodeKindFlags.Namespace)
				{
					xpathNodeType = XPathNodeType.Namespace;
					goto IL_14A;
				}
			}
			this._helper.Emit(OpCodes.Ldc_I4_1);
			xpathNodeType = XPathNodeType.All;
			IL_14A:
			this.NestedVisitEnsureStack(ndIsType.Source);
			this._helper.Call(XmlILMethods.NavType);
			if (xpathNodeType == XPathNodeType.All)
			{
				this._helper.Emit(OpCodes.Shl);
				int num = 0;
				if ((xmlNodeKindFlags & XmlNodeKindFlags.Document) != XmlNodeKindFlags.None)
				{
					num |= 1;
				}
				if ((xmlNodeKindFlags & XmlNodeKindFlags.Element) != XmlNodeKindFlags.None)
				{
					num |= 2;
				}
				if ((xmlNodeKindFlags & XmlNodeKindFlags.Attribute) != XmlNodeKindFlags.None)
				{
					num |= 4;
				}
				if ((xmlNodeKindFlags & XmlNodeKindFlags.Text) != XmlNodeKindFlags.None)
				{
					num |= 112;
				}
				if ((xmlNodeKindFlags & XmlNodeKindFlags.Comment) != XmlNodeKindFlags.None)
				{
					num |= 256;
				}
				if ((xmlNodeKindFlags & XmlNodeKindFlags.PI) != XmlNodeKindFlags.None)
				{
					num |= 128;
				}
				if ((xmlNodeKindFlags & XmlNodeKindFlags.Namespace) != XmlNodeKindFlags.None)
				{
					num |= 8;
				}
				this._helper.LoadInteger(num);
				this._helper.Emit(OpCodes.And);
				this.ZeroCompare(flag ? QilNodeType.Ne : QilNodeType.Eq, false);
			}
			else
			{
				this._helper.LoadInteger((int)xpathNodeType);
				this.ClrCompare(flag ? QilNodeType.Eq : QilNodeType.Ne, XmlTypeCode.Int);
			}
			return true;
		}

		// Token: 0x06003951 RID: 14673 RVA: 0x0018CD24 File Offset: 0x0018B924
		protected override QilNode VisitIsEmpty(QilUnary ndIsEmpty)
		{
			if (this.CachesResult(ndIsEmpty.Child))
			{
				this.NestedVisitEnsureStack(ndIsEmpty.Child);
				this._helper.CallCacheCount(this._iterNested.Storage.ItemStorageType);
				BranchingContext currentBranchingContext = this._iterCurr.CurrentBranchingContext;
				if (currentBranchingContext != BranchingContext.OnTrue)
				{
					if (currentBranchingContext == BranchingContext.OnFalse)
					{
						this._helper.TestAndBranch(0, this._iterCurr.LabelBranch, OpCodes.Bne_Un);
					}
					else
					{
						Label label = this._helper.DefineLabel();
						this._helper.Emit(OpCodes.Brfalse_S, label);
						this._helper.ConvBranchToBool(label, true);
					}
				}
				else
				{
					this._helper.TestAndBranch(0, this._iterCurr.LabelBranch, OpCodes.Beq);
				}
			}
			else
			{
				Label label2 = this._helper.DefineLabel();
				IteratorDescriptor iterCurr = this._iterCurr;
				if (iterCurr.CurrentBranchingContext == BranchingContext.OnTrue)
				{
					this.StartNestedIterator(ndIsEmpty.Child, this._iterCurr.LabelBranch);
				}
				else
				{
					this.StartNestedIterator(ndIsEmpty.Child, label2);
				}
				this.Visit(ndIsEmpty.Child);
				this._iterCurr.EnsureNoCache();
				this._iterCurr.DiscardStack();
				switch (iterCurr.CurrentBranchingContext)
				{
				case BranchingContext.None:
					this._helper.ConvBranchToBool(label2, true);
					break;
				case BranchingContext.OnFalse:
					this._helper.EmitUnconditionalBranch(OpCodes.Br, iterCurr.LabelBranch);
					this._helper.MarkLabel(label2);
					break;
				}
				this.EndNestedIterator(ndIsEmpty.Child);
			}
			if (this._iterCurr.IsBranching)
			{
				this._iterCurr.Storage = StorageDescriptor.None();
			}
			else
			{
				this._iterCurr.Storage = StorageDescriptor.Stack(typeof(bool), false);
			}
			return ndIsEmpty;
		}

		// Token: 0x06003952 RID: 14674 RVA: 0x0018CEF0 File Offset: 0x0018BAF0
		protected override QilNode VisitXPathNodeValue(QilUnary ndVal)
		{
			if (ndVal.Child.XmlType.IsSingleton)
			{
				this.NestedVisitEnsureStack(ndVal.Child, typeof(XPathNavigator), false);
				this._helper.Call(XmlILMethods.Value);
			}
			else
			{
				Label label = this._helper.DefineLabel();
				this.StartNestedIterator(ndVal.Child, label);
				this.Visit(ndVal.Child);
				this._iterCurr.EnsureStackNoCache();
				this._helper.Call(XmlILMethods.Value);
				Label label2 = this._helper.DefineLabel();
				this._helper.EmitUnconditionalBranch(OpCodes.Br, label2);
				this._helper.MarkLabel(label);
				this._helper.Emit(OpCodes.Ldstr, "");
				this._helper.MarkLabel(label2);
				this.EndNestedIterator(ndVal.Child);
			}
			this._iterCurr.Storage = StorageDescriptor.Stack(typeof(string), false);
			return ndVal;
		}

		// Token: 0x06003953 RID: 14675 RVA: 0x0018CFF0 File Offset: 0x0018BBF0
		protected override QilNode VisitXPathFollowing(QilUnary ndFoll)
		{
			this.CreateFilteredIterator(ndFoll.Child, "$$$iterFoll", typeof(XPathFollowingIterator), XmlILMethods.XPFollCreate, XmlILMethods.XPFollNext, XmlNodeKindFlags.Any, null, TriState.Unknown, null);
			return ndFoll;
		}

		// Token: 0x06003954 RID: 14676 RVA: 0x0018D028 File Offset: 0x0018BC28
		protected override QilNode VisitXPathPreceding(QilUnary ndPrec)
		{
			this.CreateFilteredIterator(ndPrec.Child, "$$$iterPrec", typeof(XPathPrecedingIterator), XmlILMethods.XPPrecCreate, XmlILMethods.XPPrecNext, XmlNodeKindFlags.Any, null, TriState.Unknown, null);
			return ndPrec;
		}

		// Token: 0x06003955 RID: 14677 RVA: 0x0018D060 File Offset: 0x0018BC60
		protected override QilNode VisitXPathNamespace(QilUnary ndNmsp)
		{
			this.CreateSimpleIterator(ndNmsp.Child, "$$$iterNmsp", typeof(NamespaceIterator), XmlILMethods.NmspCreate, XmlILMethods.NmspNext);
			return ndNmsp;
		}

		// Token: 0x06003956 RID: 14678 RVA: 0x0018D088 File Offset: 0x0018BC88
		protected override QilNode VisitXsltGenerateId(QilUnary ndGenId)
		{
			this._helper.LoadQueryRuntime();
			if (ndGenId.Child.XmlType.IsSingleton)
			{
				this.NestedVisitEnsureStack(ndGenId.Child, typeof(XPathNavigator), false);
				this._helper.Call(XmlILMethods.GenId);
			}
			else
			{
				Label label = this._helper.DefineLabel();
				this.StartNestedIterator(ndGenId.Child, label);
				this.Visit(ndGenId.Child);
				this._iterCurr.EnsureStackNoCache();
				this._iterCurr.EnsureItemStorageType(ndGenId.Child.XmlType, typeof(XPathNavigator));
				this._helper.Call(XmlILMethods.GenId);
				Label label2 = this._helper.DefineLabel();
				this._helper.EmitUnconditionalBranch(OpCodes.Br, label2);
				this._helper.MarkLabel(label);
				this._helper.Emit(OpCodes.Pop);
				this._helper.Emit(OpCodes.Ldstr, "");
				this._helper.MarkLabel(label2);
				this.EndNestedIterator(ndGenId.Child);
			}
			this._iterCurr.Storage = StorageDescriptor.Stack(typeof(string), false);
			return ndGenId;
		}

		// Token: 0x06003957 RID: 14679 RVA: 0x0018D1C4 File Offset: 0x0018BDC4
		protected override QilNode VisitXsltInvokeLateBound(QilInvokeLateBound ndInvoke)
		{
			LocalBuilder locBldr = this._helper.DeclareLocal("$$$args", typeof(IList<XPathItem>[]));
			QilName name = ndInvoke.Name;
			this._helper.LoadQueryContext();
			this._helper.Emit(OpCodes.Ldstr, name.LocalName);
			this._helper.Emit(OpCodes.Ldstr, name.NamespaceUri);
			this._helper.LoadInteger(ndInvoke.Arguments.Count);
			this._helper.Emit(OpCodes.Newarr, typeof(IList<XPathItem>));
			this._helper.Emit(OpCodes.Stloc, locBldr);
			for (int i = 0; i < ndInvoke.Arguments.Count; i++)
			{
				QilNode nd = ndInvoke.Arguments[i];
				this._helper.Emit(OpCodes.Ldloc, locBldr);
				this._helper.LoadInteger(i);
				this._helper.Emit(OpCodes.Ldelema, typeof(IList<XPathItem>));
				this.NestedVisitEnsureCache(nd, typeof(XPathItem));
				this._iterCurr.EnsureStack();
				this._helper.Emit(OpCodes.Stobj, typeof(IList<XPathItem>));
			}
			this._helper.Emit(OpCodes.Ldloc, locBldr);
			this._helper.Call(XmlILMethods.InvokeXsltLate);
			this._iterCurr.Storage = StorageDescriptor.Stack(typeof(XPathItem), true);
			return ndInvoke;
		}

		// Token: 0x06003958 RID: 14680 RVA: 0x0018D33C File Offset: 0x0018BF3C
		protected override QilNode VisitXsltInvokeEarlyBound(QilInvokeEarlyBound ndInvoke)
		{
			QilName name = ndInvoke.Name;
			XmlExtensionFunction xmlExtensionFunction = new XmlExtensionFunction(name.LocalName, name.NamespaceUri, ndInvoke.ClrMethod);
			Type clrReturnType = xmlExtensionFunction.ClrReturnType;
			Type storageType = this.GetStorageType(ndInvoke);
			if (clrReturnType != storageType && !ndInvoke.XmlType.IsEmpty)
			{
				this._helper.LoadQueryRuntime();
				this._helper.LoadInteger(this._helper.StaticData.DeclareXmlType(ndInvoke.XmlType));
			}
			if (!xmlExtensionFunction.Method.IsStatic)
			{
				if (name.NamespaceUri.Length == 0)
				{
					this._helper.LoadXsltLibrary();
				}
				else
				{
					this._helper.CallGetEarlyBoundObject(this._helper.StaticData.DeclareEarlyBound(name.NamespaceUri, xmlExtensionFunction.Method.DeclaringType), xmlExtensionFunction.Method.DeclaringType);
				}
			}
			for (int i = 0; i < ndInvoke.Arguments.Count; i++)
			{
				QilNode qilNode = ndInvoke.Arguments[i];
				XmlQueryType xmlArgumentType = xmlExtensionFunction.GetXmlArgumentType(i);
				Type clrArgumentType = xmlExtensionFunction.GetClrArgumentType(i);
				if (name.NamespaceUri.Length == 0)
				{
					Type itemStorageType = this.GetItemStorageType(qilNode);
					if (clrArgumentType == XmlILMethods.StorageMethods[itemStorageType].IListType)
					{
						this.NestedVisitEnsureStack(qilNode, itemStorageType, true);
					}
					else if (clrArgumentType == XmlILMethods.StorageMethods[typeof(XPathItem)].IListType)
					{
						this.NestedVisitEnsureStack(qilNode, typeof(XPathItem), true);
					}
					else if ((qilNode.XmlType.IsSingleton && clrArgumentType == itemStorageType) || qilNode.XmlType.TypeCode == XmlTypeCode.None)
					{
						this.NestedVisitEnsureStack(qilNode, clrArgumentType, false);
					}
					else if (qilNode.XmlType.IsSingleton && clrArgumentType == typeof(XPathItem))
					{
						this.NestedVisitEnsureStack(qilNode, typeof(XPathItem), false);
					}
				}
				else
				{
					Type storageType2 = this.GetStorageType(xmlArgumentType);
					if (xmlArgumentType.TypeCode == XmlTypeCode.Item || !clrArgumentType.IsAssignableFrom(storageType2))
					{
						this._helper.LoadQueryRuntime();
						this._helper.LoadInteger(this._helper.StaticData.DeclareXmlType(xmlArgumentType));
						this.NestedVisitEnsureStack(qilNode, this.GetItemStorageType(xmlArgumentType), !xmlArgumentType.IsSingleton);
						this._helper.TreatAs(storageType2, typeof(object));
						this._helper.LoadType(clrArgumentType);
						this._helper.Call(XmlILMethods.ChangeTypeXsltArg);
						this._helper.TreatAs(typeof(object), clrArgumentType);
					}
					else
					{
						this.NestedVisitEnsureStack(qilNode, this.GetItemStorageType(xmlArgumentType), !xmlArgumentType.IsSingleton);
					}
				}
			}
			this._helper.Call(xmlExtensionFunction.Method);
			if (ndInvoke.XmlType.IsEmpty)
			{
				this._helper.Emit(OpCodes.Ldsfld, XmlILMethods.StorageMethods[typeof(XPathItem)].SeqEmpty);
			}
			else if (clrReturnType != storageType)
			{
				this._helper.TreatAs(clrReturnType, typeof(object));
				this._helper.Call(XmlILMethods.ChangeTypeXsltResult);
				this._helper.TreatAs(typeof(object), storageType);
			}
			else if (name.NamespaceUri.Length != 0 && !clrReturnType.IsValueType)
			{
				Label label = this._helper.DefineLabel();
				this._helper.Emit(OpCodes.Dup);
				this._helper.Emit(OpCodes.Brtrue, label);
				this._helper.LoadQueryRuntime();
				this._helper.Emit(OpCodes.Ldstr, SR.Xslt_ItemNull);
				this._helper.Call(XmlILMethods.ThrowException);
				this._helper.MarkLabel(label);
			}
			this._iterCurr.Storage = StorageDescriptor.Stack(this.GetItemStorageType(ndInvoke), !ndInvoke.XmlType.IsSingleton);
			return ndInvoke;
		}

		// Token: 0x06003959 RID: 14681 RVA: 0x0018D758 File Offset: 0x0018C358
		protected override QilNode VisitXsltCopy(QilBinary ndCopy)
		{
			Label label = this._helper.DefineLabel();
			this._helper.LoadQueryOutput();
			this.NestedVisitEnsureStack(ndCopy.Left);
			this._helper.Call(XmlILMethods.StartCopy);
			this._helper.Emit(OpCodes.Brfalse, label);
			this.NestedVisit(ndCopy.Right);
			this._helper.LoadQueryOutput();
			this.NestedVisitEnsureStack(ndCopy.Left);
			this._helper.Call(XmlILMethods.EndCopy);
			this._helper.MarkLabel(label);
			this._iterCurr.Storage = StorageDescriptor.None();
			return ndCopy;
		}

		// Token: 0x0600395A RID: 14682 RVA: 0x0018D7F9 File Offset: 0x0018C3F9
		protected override QilNode VisitXsltCopyOf(QilUnary ndCopyOf)
		{
			this._helper.LoadQueryOutput();
			this.NestedVisitEnsureStack(ndCopyOf.Child);
			this._helper.Call(XmlILMethods.CopyOf);
			this._iterCurr.Storage = StorageDescriptor.None();
			return ndCopyOf;
		}

		// Token: 0x0600395B RID: 14683 RVA: 0x0018D834 File Offset: 0x0018C434
		protected override QilNode VisitXsltConvert(QilTargetType ndConv)
		{
			XmlQueryType xmlType = ndConv.Source.XmlType;
			XmlQueryType targetType = ndConv.TargetType;
			MethodInfo methodInfo;
			if (this.GetXsltConvertMethod(xmlType, targetType, out methodInfo))
			{
				this.NestedVisitEnsureStack(ndConv.Source);
			}
			else
			{
				this.NestedVisitEnsureStack(ndConv.Source, typeof(XPathItem), !xmlType.IsSingleton);
				this.GetXsltConvertMethod(xmlType.IsSingleton ? XmlQueryTypeFactory.Item : XmlQueryTypeFactory.ItemS, targetType, out methodInfo);
			}
			if (methodInfo != null)
			{
				this._helper.Call(methodInfo);
			}
			this._iterCurr.Storage = StorageDescriptor.Stack(this.GetItemStorageType(targetType), !targetType.IsSingleton);
			return ndConv;
		}

		// Token: 0x0600395C RID: 14684 RVA: 0x0018D8E4 File Offset: 0x0018C4E4
		private bool GetXsltConvertMethod(XmlQueryType typSrc, XmlQueryType typDst, out MethodInfo meth)
		{
			meth = null;
			if (typDst == XmlQueryTypeFactory.BooleanX)
			{
				if (typSrc == XmlQueryTypeFactory.Item)
				{
					meth = XmlILMethods.ItemToBool;
				}
				else if (typSrc == XmlQueryTypeFactory.ItemS)
				{
					meth = XmlILMethods.ItemsToBool;
				}
			}
			else if (typDst == XmlQueryTypeFactory.DateTimeX)
			{
				if (typSrc == XmlQueryTypeFactory.StringX)
				{
					meth = XmlILMethods.StrToDT;
				}
			}
			else if (typDst == XmlQueryTypeFactory.DecimalX)
			{
				if (typSrc == XmlQueryTypeFactory.DoubleX)
				{
					meth = XmlILMethods.DblToDec;
				}
			}
			else if (typDst == XmlQueryTypeFactory.DoubleX)
			{
				if (typSrc == XmlQueryTypeFactory.DecimalX)
				{
					meth = XmlILMethods.DecToDbl;
				}
				else if (typSrc == XmlQueryTypeFactory.IntX)
				{
					meth = XmlILMethods.IntToDbl;
				}
				else if (typSrc == XmlQueryTypeFactory.Item)
				{
					meth = XmlILMethods.ItemToDbl;
				}
				else if (typSrc == XmlQueryTypeFactory.ItemS)
				{
					meth = XmlILMethods.ItemsToDbl;
				}
				else if (typSrc == XmlQueryTypeFactory.LongX)
				{
					meth = XmlILMethods.LngToDbl;
				}
				else if (typSrc == XmlQueryTypeFactory.StringX)
				{
					meth = XmlILMethods.StrToDbl;
				}
			}
			else if (typDst == XmlQueryTypeFactory.IntX)
			{
				if (typSrc == XmlQueryTypeFactory.DoubleX)
				{
					meth = XmlILMethods.DblToInt;
				}
			}
			else if (typDst == XmlQueryTypeFactory.LongX)
			{
				if (typSrc == XmlQueryTypeFactory.DoubleX)
				{
					meth = XmlILMethods.DblToLng;
				}
			}
			else if (typDst == XmlQueryTypeFactory.NodeNotRtf)
			{
				if (typSrc == XmlQueryTypeFactory.Item)
				{
					meth = XmlILMethods.ItemToNode;
				}
				else if (typSrc == XmlQueryTypeFactory.ItemS)
				{
					meth = XmlILMethods.ItemsToNode;
				}
			}
			else if (typDst == XmlQueryTypeFactory.NodeSDod || typDst == XmlQueryTypeFactory.NodeNotRtfS)
			{
				if (typSrc == XmlQueryTypeFactory.Item)
				{
					meth = XmlILMethods.ItemToNodes;
				}
				else if (typSrc == XmlQueryTypeFactory.ItemS)
				{
					meth = XmlILMethods.ItemsToNodes;
				}
			}
			else if (typDst == XmlQueryTypeFactory.StringX)
			{
				if (typSrc == XmlQueryTypeFactory.DateTimeX)
				{
					meth = XmlILMethods.DTToStr;
				}
				else if (typSrc == XmlQueryTypeFactory.DoubleX)
				{
					meth = XmlILMethods.DblToStr;
				}
				else if (typSrc == XmlQueryTypeFactory.Item)
				{
					meth = XmlILMethods.ItemToStr;
				}
				else if (typSrc == XmlQueryTypeFactory.ItemS)
				{
					meth = XmlILMethods.ItemsToStr;
				}
			}
			return meth != null;
		}

		// Token: 0x0600395D RID: 14685 RVA: 0x0018DADA File Offset: 0x0018C6DA
		private void SyncToNavigator(LocalBuilder locNav, QilNode ndCtxt)
		{
			this._helper.Emit(OpCodes.Ldloc, locNav);
			this.NestedVisitEnsureStack(ndCtxt);
			this._helper.CallSyncToNavigator();
			this._helper.Emit(OpCodes.Stloc, locNav);
		}

		// Token: 0x0600395E RID: 14686 RVA: 0x0018DB10 File Offset: 0x0018C710
		private void CreateSimpleIterator(QilNode ndCtxt, string iterName, Type iterType, MethodInfo methCreate, MethodInfo methNext)
		{
			LocalBuilder localBuilder = this._helper.DeclareLocal(iterName, iterType);
			this._helper.Emit(OpCodes.Ldloca, localBuilder);
			this.NestedVisitEnsureStack(ndCtxt);
			this._helper.Call(methCreate);
			this.GenerateSimpleIterator(typeof(XPathNavigator), localBuilder, methNext);
		}

		// Token: 0x0600395F RID: 14687 RVA: 0x0018DB64 File Offset: 0x0018C764
		private void CreateFilteredIterator(QilNode ndCtxt, string iterName, Type iterType, MethodInfo methCreate, MethodInfo methNext, XmlNodeKindFlags kinds, QilName ndName, TriState orSelf, QilNode ndEnd)
		{
			LocalBuilder localBuilder = this._helper.DeclareLocal(iterName, iterType);
			this._helper.Emit(OpCodes.Ldloca, localBuilder);
			this.NestedVisitEnsureStack(ndCtxt);
			this.LoadSelectFilter(kinds, ndName);
			if (orSelf != TriState.Unknown)
			{
				this._helper.LoadBoolean(orSelf == TriState.True);
			}
			if (ndEnd != null)
			{
				this.NestedVisitEnsureStack(ndEnd);
			}
			this._helper.Call(methCreate);
			this.GenerateSimpleIterator(typeof(XPathNavigator), localBuilder, methNext);
		}

		// Token: 0x06003960 RID: 14688 RVA: 0x0018DBE4 File Offset: 0x0018C7E4
		private void CreateContainerIterator(QilUnary ndDod, string iterName, Type iterType, MethodInfo methCreate, MethodInfo methNext, XmlNodeKindFlags kinds, QilName ndName, TriState orSelf)
		{
			LocalBuilder localBuilder = this._helper.DeclareLocal(iterName, iterType);
			QilLoop qilLoop = (QilLoop)ndDod.Child;
			this._helper.Emit(OpCodes.Ldloca, localBuilder);
			this.LoadSelectFilter(kinds, ndName);
			if (orSelf != TriState.Unknown)
			{
				this._helper.LoadBoolean(orSelf == TriState.True);
			}
			this._helper.Call(methCreate);
			Label label = this._helper.DefineLabel();
			this.StartNestedIterator(qilLoop, label);
			this.StartBinding(qilLoop.Variable);
			this.EndBinding(qilLoop.Variable);
			this.EndNestedIterator(qilLoop.Variable);
			this._iterCurr.Storage = this._iterNested.Storage;
			this.GenerateContainerIterator(ndDod, localBuilder, label, methNext, typeof(XPathNavigator));
		}

		// Token: 0x06003961 RID: 14689 RVA: 0x0018DCAC File Offset: 0x0018C8AC
		private void GenerateSimpleIterator(Type itemStorageType, LocalBuilder locIter, MethodInfo methNext)
		{
			Label label = this._helper.DefineLabel();
			this._helper.MarkLabel(label);
			this._helper.Emit(OpCodes.Ldloca, locIter);
			this._helper.Call(methNext);
			this._helper.Emit(OpCodes.Brfalse, this._iterCurr.GetLabelNext());
			this._iterCurr.SetIterator(label, StorageDescriptor.Current(locIter, itemStorageType));
		}

		// Token: 0x06003962 RID: 14690 RVA: 0x0018DD1C File Offset: 0x0018C91C
		private void GenerateContainerIterator(QilNode nd, LocalBuilder locIter, Label lblOnEndNested, MethodInfo methNext, Type itemStorageType)
		{
			Label label = this._helper.DefineLabel();
			this._iterCurr.EnsureNoStackNoCache(nd.XmlType.IsNode ? "$$$navInput" : "$$$itemInput");
			this._helper.Emit(OpCodes.Ldloca, locIter);
			this._iterCurr.PushValue();
			this._helper.EmitUnconditionalBranch(OpCodes.Br, label);
			this._helper.MarkLabel(lblOnEndNested);
			this._helper.Emit(OpCodes.Ldloca, locIter);
			this._helper.Emit(OpCodes.Ldnull);
			this._helper.MarkLabel(label);
			this._helper.Call(methNext);
			if (nd.XmlType.IsSingleton)
			{
				this._helper.LoadInteger(1);
				this._helper.Emit(OpCodes.Beq, this._iterNested.GetLabelNext());
				this._iterCurr.Storage = StorageDescriptor.Current(locIter, itemStorageType);
				return;
			}
			this._helper.Emit(OpCodes.Switch, new Label[]
			{
				this._iterCurr.GetLabelNext(),
				this._iterNested.GetLabelNext()
			});
			this._iterCurr.SetIterator(lblOnEndNested, StorageDescriptor.Current(locIter, itemStorageType));
		}

		// Token: 0x06003963 RID: 14691 RVA: 0x0018DE64 File Offset: 0x0018CA64
		private GenerateNameType LoadNameAndType(XPathNodeType nodeType, QilNode ndName, bool isStart, bool callChk)
		{
			this._helper.LoadQueryOutput();
			GenerateNameType result = GenerateNameType.StackName;
			if (ndName.NodeType == QilNodeType.LiteralQName)
			{
				if (isStart || !callChk)
				{
					QilName qilName = ndName as QilName;
					string prefix = qilName.Prefix;
					string localName = qilName.LocalName;
					string namespaceUri = qilName.NamespaceUri;
					if (qilName.NamespaceUri.Length == 0)
					{
						this._helper.Emit(OpCodes.Ldstr, qilName.LocalName);
						return GenerateNameType.LiteralLocalName;
					}
					if (!ValidateNames.ValidateName(prefix, localName, namespaceUri, nodeType, ValidateNames.Flags.CheckPrefixMapping))
					{
						if (isStart)
						{
							this._helper.Emit(OpCodes.Ldstr, localName);
							this._helper.Emit(OpCodes.Ldstr, namespaceUri);
							this._helper.Construct(XmlILConstructors.QName);
							result = GenerateNameType.QName;
						}
					}
					else
					{
						this._helper.Emit(OpCodes.Ldstr, prefix);
						this._helper.Emit(OpCodes.Ldstr, localName);
						this._helper.Emit(OpCodes.Ldstr, namespaceUri);
						result = GenerateNameType.LiteralName;
					}
				}
			}
			else if (isStart)
			{
				if (ndName.NodeType == QilNodeType.NameOf)
				{
					this.NestedVisitEnsureStack((ndName as QilUnary).Child);
					result = GenerateNameType.CopiedName;
				}
				else if (ndName.NodeType == QilNodeType.StrParseQName)
				{
					this.VisitStrParseQName(ndName as QilBinary, true);
					if ((ndName as QilBinary).Right.XmlType.TypeCode == XmlTypeCode.String)
					{
						result = GenerateNameType.TagNameAndNamespace;
					}
					else
					{
						result = GenerateNameType.TagNameAndMappings;
					}
				}
				else
				{
					this.NestedVisitEnsureStack(ndName);
					result = GenerateNameType.QName;
				}
			}
			return result;
		}

		// Token: 0x06003964 RID: 14692 RVA: 0x0018DFC4 File Offset: 0x0018CBC4
		private bool TryZeroCompare(QilNodeType relOp, QilNode ndFirst, QilNode ndSecond)
		{
			switch (ndFirst.NodeType)
			{
			case QilNodeType.True:
				relOp = ((relOp == QilNodeType.Eq) ? QilNodeType.Ne : QilNodeType.Eq);
				goto IL_55;
			case QilNodeType.False:
				goto IL_55;
			case QilNodeType.LiteralInt32:
				if ((QilLiteral)ndFirst != 0)
				{
					return false;
				}
				goto IL_55;
			case QilNodeType.LiteralInt64:
				if ((QilLiteral)ndFirst != 0)
				{
					return false;
				}
				goto IL_55;
			}
			return false;
			IL_55:
			this.NestedVisitEnsureStack(ndSecond);
			this.ZeroCompare(relOp, ndSecond.XmlType.TypeCode == XmlTypeCode.Boolean);
			return true;
		}

		// Token: 0x06003965 RID: 14693 RVA: 0x0018E044 File Offset: 0x0018CC44
		private bool TryNameCompare(QilNodeType relOp, QilNode ndFirst, QilNode ndSecond)
		{
			if (ndFirst.NodeType == QilNodeType.NameOf)
			{
				QilNodeType nodeType = ndSecond.NodeType;
				if (nodeType == QilNodeType.LiteralQName || nodeType == QilNodeType.NameOf)
				{
					this._helper.LoadQueryRuntime();
					this.NestedVisitEnsureStack((ndFirst as QilUnary).Child);
					if (ndSecond.NodeType == QilNodeType.LiteralQName)
					{
						QilName qilName = ndSecond as QilName;
						this._helper.LoadInteger(this._helper.StaticData.DeclareName(qilName.LocalName));
						this._helper.LoadInteger(this._helper.StaticData.DeclareName(qilName.NamespaceUri));
						this._helper.Call(XmlILMethods.QNameEqualLit);
					}
					else
					{
						this.NestedVisitEnsureStack(ndSecond);
						this._helper.Call(XmlILMethods.QNameEqualNav);
					}
					this.ZeroCompare((relOp == QilNodeType.Eq) ? QilNodeType.Ne : QilNodeType.Eq, true);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003966 RID: 14694 RVA: 0x0018E120 File Offset: 0x0018CD20
		private void ClrCompare(QilNodeType relOp, XmlTypeCode code)
		{
			BranchingContext currentBranchingContext = this._iterCurr.CurrentBranchingContext;
			OpCode opcode;
			if (currentBranchingContext == BranchingContext.OnTrue)
			{
				switch (relOp)
				{
				case QilNodeType.Ne:
					opcode = OpCodes.Bne_Un;
					break;
				case QilNodeType.Eq:
					opcode = OpCodes.Beq;
					break;
				case QilNodeType.Gt:
					opcode = OpCodes.Bgt;
					break;
				case QilNodeType.Ge:
					opcode = OpCodes.Bge;
					break;
				case QilNodeType.Lt:
					opcode = OpCodes.Blt;
					break;
				case QilNodeType.Le:
					opcode = OpCodes.Ble;
					break;
				default:
					opcode = OpCodes.Nop;
					break;
				}
				this._helper.Emit(opcode, this._iterCurr.LabelBranch);
				this._iterCurr.Storage = StorageDescriptor.None();
				return;
			}
			if (currentBranchingContext == BranchingContext.OnFalse)
			{
				if (code == XmlTypeCode.Double || code == XmlTypeCode.Float)
				{
					switch (relOp)
					{
					case QilNodeType.Ne:
						opcode = OpCodes.Beq;
						break;
					case QilNodeType.Eq:
						opcode = OpCodes.Bne_Un;
						break;
					case QilNodeType.Gt:
						opcode = OpCodes.Ble_Un;
						break;
					case QilNodeType.Ge:
						opcode = OpCodes.Blt_Un;
						break;
					case QilNodeType.Lt:
						opcode = OpCodes.Bge_Un;
						break;
					case QilNodeType.Le:
						opcode = OpCodes.Bgt_Un;
						break;
					default:
						opcode = OpCodes.Nop;
						break;
					}
				}
				else
				{
					switch (relOp)
					{
					case QilNodeType.Ne:
						opcode = OpCodes.Beq;
						break;
					case QilNodeType.Eq:
						opcode = OpCodes.Bne_Un;
						break;
					case QilNodeType.Gt:
						opcode = OpCodes.Ble;
						break;
					case QilNodeType.Ge:
						opcode = OpCodes.Blt;
						break;
					case QilNodeType.Lt:
						opcode = OpCodes.Bge;
						break;
					case QilNodeType.Le:
						opcode = OpCodes.Bgt;
						break;
					default:
						opcode = OpCodes.Nop;
						break;
					}
				}
				this._helper.Emit(opcode, this._iterCurr.LabelBranch);
				this._iterCurr.Storage = StorageDescriptor.None();
				return;
			}
			switch (relOp)
			{
			case QilNodeType.Eq:
				this._helper.Emit(OpCodes.Ceq);
				goto IL_22D;
			case QilNodeType.Gt:
				this._helper.Emit(OpCodes.Cgt);
				goto IL_22D;
			case QilNodeType.Lt:
				this._helper.Emit(OpCodes.Clt);
				goto IL_22D;
			}
			if (relOp != QilNodeType.Ne)
			{
				if (relOp != QilNodeType.Ge)
				{
					if (relOp != QilNodeType.Le)
					{
						opcode = OpCodes.Nop;
					}
					else
					{
						opcode = OpCodes.Ble_S;
					}
				}
				else
				{
					opcode = OpCodes.Bge_S;
				}
			}
			else
			{
				opcode = OpCodes.Bne_Un_S;
			}
			Label label = this._helper.DefineLabel();
			this._helper.Emit(opcode, label);
			this._helper.ConvBranchToBool(label, true);
			IL_22D:
			this._iterCurr.Storage = StorageDescriptor.Stack(typeof(bool), false);
		}

		// Token: 0x06003967 RID: 14695 RVA: 0x0018E378 File Offset: 0x0018CF78
		private void ZeroCompare(QilNodeType relOp, bool isBoolVal)
		{
			BranchingContext currentBranchingContext = this._iterCurr.CurrentBranchingContext;
			if (currentBranchingContext == BranchingContext.OnTrue)
			{
				this._helper.Emit((relOp == QilNodeType.Eq) ? OpCodes.Brfalse : OpCodes.Brtrue, this._iterCurr.LabelBranch);
				this._iterCurr.Storage = StorageDescriptor.None();
				return;
			}
			if (currentBranchingContext != BranchingContext.OnFalse)
			{
				if (!isBoolVal || relOp == QilNodeType.Eq)
				{
					Label label = this._helper.DefineLabel();
					this._helper.Emit((relOp == QilNodeType.Eq) ? OpCodes.Brfalse : OpCodes.Brtrue, label);
					this._helper.ConvBranchToBool(label, true);
				}
				this._iterCurr.Storage = StorageDescriptor.Stack(typeof(bool), false);
				return;
			}
			this._helper.Emit((relOp == QilNodeType.Eq) ? OpCodes.Brtrue : OpCodes.Brfalse, this._iterCurr.LabelBranch);
			this._iterCurr.Storage = StorageDescriptor.None();
		}

		// Token: 0x06003968 RID: 14696 RVA: 0x0018E464 File Offset: 0x0018D064
		private void StartWriterLoop(QilNode nd, out bool hasOnEnd, out Label lblOnEnd)
		{
			XmlILConstructInfo xmlILConstructInfo = XmlILConstructInfo.Read(nd);
			hasOnEnd = false;
			lblOnEnd = default(Label);
			if (!xmlILConstructInfo.PushToWriterLast || nd.XmlType.IsSingleton)
			{
				return;
			}
			if (!this._iterCurr.HasLabelNext)
			{
				hasOnEnd = true;
				lblOnEnd = this._helper.DefineLabel();
				this._iterCurr.SetIterator(lblOnEnd, StorageDescriptor.None());
			}
		}

		// Token: 0x06003969 RID: 14697 RVA: 0x0018E4D0 File Offset: 0x0018D0D0
		private void EndWriterLoop(QilNode nd, bool hasOnEnd, Label lblOnEnd)
		{
			XmlILConstructInfo xmlILConstructInfo = XmlILConstructInfo.Read(nd);
			if (!xmlILConstructInfo.PushToWriterLast)
			{
				return;
			}
			this._iterCurr.Storage = StorageDescriptor.None();
			if (nd.XmlType.IsSingleton)
			{
				return;
			}
			if (hasOnEnd)
			{
				this._iterCurr.LoopToEnd(lblOnEnd);
			}
		}

		// Token: 0x0600396A RID: 14698 RVA: 0x0018E51A File Offset: 0x0018D11A
		private bool MightHaveNamespacesAfterAttributes(XmlILConstructInfo info)
		{
			if (info != null)
			{
				info = info.ParentElementInfo;
			}
			return info == null || info.MightHaveNamespacesAfterAttributes;
		}

		// Token: 0x0600396B RID: 14699 RVA: 0x0018E532 File Offset: 0x0018D132
		private bool ElementCachesAttributes(XmlILConstructInfo info)
		{
			return info.MightHaveDuplicateAttributes || info.MightHaveNamespacesAfterAttributes;
		}

		// Token: 0x0600396C RID: 14700 RVA: 0x0018E544 File Offset: 0x0018D144
		private void BeforeStartChecks(QilNode ndCtor)
		{
			PossibleXmlStates initialStates = XmlILConstructInfo.Read(ndCtor).InitialStates;
			if (initialStates == PossibleXmlStates.WithinSequence)
			{
				this._helper.CallStartTree(this.QilConstructorToNodeType(ndCtor.NodeType));
				return;
			}
			if (initialStates != PossibleXmlStates.EnumAttrs)
			{
				return;
			}
			QilNodeType nodeType = ndCtor.NodeType;
			if (nodeType == QilNodeType.ElementCtor || nodeType - QilNodeType.CommentCtor <= 3)
			{
				this._helper.CallStartElementContent();
			}
		}

		// Token: 0x0600396D RID: 14701 RVA: 0x0018E59C File Offset: 0x0018D19C
		private void AfterEndChecks(QilNode ndCtor)
		{
			if (XmlILConstructInfo.Read(ndCtor).FinalStates == PossibleXmlStates.WithinSequence)
			{
				this._helper.CallEndTree();
			}
		}

		// Token: 0x0600396E RID: 14702 RVA: 0x0018E5B8 File Offset: 0x0018D1B8
		private bool CheckWithinContent(XmlILConstructInfo info)
		{
			PossibleXmlStates initialStates = info.InitialStates;
			return initialStates - PossibleXmlStates.WithinSequence > 2;
		}

		// Token: 0x0600396F RID: 14703 RVA: 0x0018E5D8 File Offset: 0x0018D1D8
		private bool CheckEnumAttrs(XmlILConstructInfo info)
		{
			PossibleXmlStates initialStates = info.InitialStates;
			return initialStates - PossibleXmlStates.WithinSequence > 1;
		}

		// Token: 0x06003970 RID: 14704 RVA: 0x0018E5F5 File Offset: 0x0018D1F5
		private XPathNodeType QilXmlToXPathNodeType(XmlNodeKindFlags xmlTypes)
		{
			if (xmlTypes <= XmlNodeKindFlags.Attribute)
			{
				if (xmlTypes == XmlNodeKindFlags.Element)
				{
					return XPathNodeType.Element;
				}
				if (xmlTypes == XmlNodeKindFlags.Attribute)
				{
					return XPathNodeType.Attribute;
				}
			}
			else
			{
				if (xmlTypes == XmlNodeKindFlags.Text)
				{
					return XPathNodeType.Text;
				}
				if (xmlTypes == XmlNodeKindFlags.Comment)
				{
					return XPathNodeType.Comment;
				}
			}
			return XPathNodeType.ProcessingInstruction;
		}

		// Token: 0x06003971 RID: 14705 RVA: 0x0018E619 File Offset: 0x0018D219
		private XPathNodeType QilConstructorToNodeType(QilNodeType typ)
		{
			switch (typ)
			{
			case QilNodeType.ElementCtor:
				return XPathNodeType.Element;
			case QilNodeType.AttributeCtor:
				return XPathNodeType.Attribute;
			case QilNodeType.CommentCtor:
				return XPathNodeType.Comment;
			case QilNodeType.PICtor:
				return XPathNodeType.ProcessingInstruction;
			case QilNodeType.TextCtor:
				return XPathNodeType.Text;
			case QilNodeType.RawTextCtor:
				return XPathNodeType.Text;
			case QilNodeType.DocumentCtor:
				return XPathNodeType.Root;
			case QilNodeType.NamespaceDecl:
				return XPathNodeType.Namespace;
			default:
				return XPathNodeType.All;
			}
		}

		// Token: 0x06003972 RID: 14706 RVA: 0x0018E658 File Offset: 0x0018D258
		private void LoadSelectFilter(XmlNodeKindFlags xmlTypes, QilName ndName)
		{
			if (ndName != null)
			{
				this._helper.CallGetNameFilter(this._helper.StaticData.DeclareNameFilter(ndName.LocalName, ndName.NamespaceUri));
				return;
			}
			bool flag = XmlILVisitor.IsNodeTypeUnion(xmlTypes);
			if (!flag)
			{
				this._helper.CallGetTypeFilter(this.QilXmlToXPathNodeType(xmlTypes));
				return;
			}
			if ((xmlTypes & XmlNodeKindFlags.Attribute) != XmlNodeKindFlags.None)
			{
				this._helper.CallGetTypeFilter(XPathNodeType.All);
				return;
			}
			this._helper.CallGetTypeFilter(XPathNodeType.Attribute);
		}

		// Token: 0x06003973 RID: 14707 RVA: 0x0018E6D2 File Offset: 0x0018D2D2
		private static bool IsNodeTypeUnion(XmlNodeKindFlags xmlTypes)
		{
			return (xmlTypes & xmlTypes - 1) > XmlNodeKindFlags.None;
		}

		// Token: 0x06003974 RID: 14708 RVA: 0x0018E6DC File Offset: 0x0018D2DC
		[MemberNotNull("_iterCurr")]
		private void StartNestedIterator(QilNode nd)
		{
			IteratorDescriptor iterCurr = this._iterCurr;
			if (iterCurr == null)
			{
				this._iterCurr = new IteratorDescriptor(this._helper);
			}
			else
			{
				this._iterCurr = new IteratorDescriptor(iterCurr);
			}
			this._iterNested = null;
		}

		// Token: 0x06003975 RID: 14709 RVA: 0x0018E719 File Offset: 0x0018D319
		private void StartNestedIterator(QilNode nd, Label lblOnEnd)
		{
			this.StartNestedIterator(nd);
			this._iterCurr.SetIterator(lblOnEnd, StorageDescriptor.None());
		}

		// Token: 0x06003976 RID: 14710 RVA: 0x0018E734 File Offset: 0x0018D334
		private void EndNestedIterator(QilNode nd)
		{
			if (this._iterCurr.IsBranching && this._iterCurr.Storage.Location != ItemLocation.None)
			{
				this._iterCurr.EnsureItemStorageType(nd.XmlType, typeof(bool));
				this._iterCurr.EnsureStackNoCache();
				if (this._iterCurr.CurrentBranchingContext == BranchingContext.OnTrue)
				{
					this._helper.Emit(OpCodes.Brtrue, this._iterCurr.LabelBranch);
				}
				else
				{
					this._helper.Emit(OpCodes.Brfalse, this._iterCurr.LabelBranch);
				}
				this._iterCurr.Storage = StorageDescriptor.None();
			}
			this._iterNested = this._iterCurr;
			this._iterCurr = this._iterCurr.ParentIterator;
		}

		// Token: 0x06003977 RID: 14711 RVA: 0x0018E800 File Offset: 0x0018D400
		private void NestedVisit(QilNode nd, Type itemStorageType, bool isCached)
		{
			if (XmlILConstructInfo.Read(nd).PushToWriterLast)
			{
				this.StartNestedIterator(nd);
				this.Visit(nd);
				this.EndNestedIterator(nd);
				this._iterCurr.Storage = StorageDescriptor.None();
				return;
			}
			if (!isCached && nd.XmlType.IsSingleton)
			{
				this.StartNestedIterator(nd);
				this.Visit(nd);
				this._iterCurr.EnsureNoCache();
				this._iterCurr.EnsureItemStorageType(nd.XmlType, itemStorageType);
				this.EndNestedIterator(nd);
				this._iterCurr.Storage = this._iterNested.Storage;
				return;
			}
			this.NestedVisitEnsureCache(nd, itemStorageType);
		}

		// Token: 0x06003978 RID: 14712 RVA: 0x0018E8A3 File Offset: 0x0018D4A3
		private void NestedVisit(QilNode nd)
		{
			this.NestedVisit(nd, this.GetItemStorageType(nd), !nd.XmlType.IsSingleton);
		}

		// Token: 0x06003979 RID: 14713 RVA: 0x0018E8C4 File Offset: 0x0018D4C4
		private void NestedVisit(QilNode nd, Label lblOnEnd)
		{
			this.StartNestedIterator(nd, lblOnEnd);
			this.Visit(nd);
			this._iterCurr.EnsureNoCache();
			this._iterCurr.EnsureItemStorageType(nd.XmlType, this.GetItemStorageType(nd));
			this.EndNestedIterator(nd);
			this._iterCurr.Storage = this._iterNested.Storage;
		}

		// Token: 0x0600397A RID: 14714 RVA: 0x0018E921 File Offset: 0x0018D521
		private void NestedVisitEnsureStack(QilNode nd)
		{
			this.NestedVisit(nd);
			this._iterCurr.EnsureStack();
		}

		// Token: 0x0600397B RID: 14715 RVA: 0x0018E935 File Offset: 0x0018D535
		private void NestedVisitEnsureStack(QilNode ndLeft, QilNode ndRight)
		{
			this.NestedVisitEnsureStack(ndLeft);
			this.NestedVisitEnsureStack(ndRight);
		}

		// Token: 0x0600397C RID: 14716 RVA: 0x0018E945 File Offset: 0x0018D545
		private void NestedVisitEnsureStack(QilNode nd, Type itemStorageType, bool isCached)
		{
			this.NestedVisit(nd, itemStorageType, isCached);
			this._iterCurr.EnsureStack();
		}

		// Token: 0x0600397D RID: 14717 RVA: 0x0018E95B File Offset: 0x0018D55B
		private void NestedVisitEnsureLocal(QilNode nd, LocalBuilder loc)
		{
			this.NestedVisit(nd);
			this._iterCurr.EnsureLocal(loc);
		}

		// Token: 0x0600397E RID: 14718 RVA: 0x0018E970 File Offset: 0x0018D570
		private void NestedVisitWithBranch(QilNode nd, BranchingContext brctxt, Label lblBranch)
		{
			this.StartNestedIterator(nd);
			this._iterCurr.SetBranching(brctxt, lblBranch);
			this.Visit(nd);
			this.EndNestedIterator(nd);
			this._iterCurr.Storage = StorageDescriptor.None();
		}

		// Token: 0x0600397F RID: 14719 RVA: 0x0018E9A8 File Offset: 0x0018D5A8
		private void NestedVisitEnsureCache(QilNode nd, Type itemStorageType)
		{
			bool flag = this.CachesResult(nd);
			Label lblOnEnd = this._helper.DefineLabel();
			if (flag)
			{
				this.StartNestedIterator(nd);
				this.Visit(nd);
				this.EndNestedIterator(nd);
				this._iterCurr.Storage = this._iterNested.Storage;
				if (this._iterCurr.Storage.ItemStorageType == itemStorageType)
				{
					return;
				}
				if (this._iterCurr.Storage.ItemStorageType == typeof(XPathNavigator) || itemStorageType == typeof(XPathNavigator))
				{
					this._iterCurr.EnsureItemStorageType(nd.XmlType, itemStorageType);
					return;
				}
				this._iterCurr.EnsureNoStack("$$$cacheResult");
			}
			Type type = (this.GetItemStorageType(nd) == typeof(XPathNavigator)) ? typeof(XPathNavigator) : itemStorageType;
			XmlILStorageMethods xmlILStorageMethods = XmlILMethods.StorageMethods[type];
			LocalBuilder localBuilder = this._helper.DeclareLocal("$$$cache", xmlILStorageMethods.SeqType);
			this._helper.Emit(OpCodes.Ldloc, localBuilder);
			if (nd.XmlType.IsSingleton)
			{
				this.NestedVisitEnsureStack(nd, type, false);
				this._helper.Call(xmlILStorageMethods.SeqReuseSgl);
				this._helper.Emit(OpCodes.Stloc, localBuilder);
			}
			else
			{
				this._helper.Call(xmlILStorageMethods.SeqReuse);
				this._helper.Emit(OpCodes.Stloc, localBuilder);
				this._helper.Emit(OpCodes.Ldloc, localBuilder);
				this.StartNestedIterator(nd, lblOnEnd);
				if (flag)
				{
					this._iterCurr.Storage = this._iterCurr.ParentIterator.Storage;
				}
				else
				{
					this.Visit(nd);
				}
				this._iterCurr.EnsureItemStorageType(nd.XmlType, type);
				this._iterCurr.EnsureStackNoCache();
				this._helper.Call(xmlILStorageMethods.SeqAdd);
				this._helper.Emit(OpCodes.Ldloc, localBuilder);
				this._iterCurr.LoopToEnd(lblOnEnd);
				this.EndNestedIterator(nd);
				this._helper.Emit(OpCodes.Pop);
			}
			this._iterCurr.Storage = StorageDescriptor.Local(localBuilder, itemStorageType, true);
		}

		// Token: 0x06003980 RID: 14720 RVA: 0x0018EBE8 File Offset: 0x0018D7E8
		private bool CachesResult(QilNode nd)
		{
			QilNodeType nodeType = nd.NodeType;
			if (nodeType <= QilNodeType.DocOrderDistinct)
			{
				if (nodeType - QilNodeType.Let > 1)
				{
					OptimizerPatterns optimizerPatterns;
					if (nodeType == QilNodeType.Filter)
					{
						optimizerPatterns = OptimizerPatterns.Read(nd);
						return optimizerPatterns.MatchesPattern(OptimizerPatternName.EqualityIndex);
					}
					if (nodeType != QilNodeType.DocOrderDistinct)
					{
						return false;
					}
					if (nd.XmlType.IsSingleton)
					{
						return false;
					}
					optimizerPatterns = OptimizerPatterns.Read(nd);
					return !optimizerPatterns.MatchesPattern(OptimizerPatternName.JoinAndDod) && !optimizerPatterns.MatchesPattern(OptimizerPatternName.DodReverse);
				}
			}
			else if (nodeType != QilNodeType.Invoke)
			{
				if (nodeType == QilNodeType.TypeAssert)
				{
					QilTargetType qilTargetType = (QilTargetType)nd;
					return this.CachesResult(qilTargetType.Source) && this.GetItemStorageType(qilTargetType.Source) == this.GetItemStorageType(qilTargetType);
				}
				if (nodeType - QilNodeType.XsltInvokeLateBound > 1)
				{
					return false;
				}
			}
			return !nd.XmlType.IsSingleton;
		}

		// Token: 0x06003981 RID: 14721 RVA: 0x0018ECA3 File Offset: 0x0018D8A3
		private Type GetStorageType(QilNode nd)
		{
			return XmlILTypeHelper.GetStorageType(nd.XmlType);
		}

		// Token: 0x06003982 RID: 14722 RVA: 0x0018ECB0 File Offset: 0x0018D8B0
		private Type GetStorageType(XmlQueryType typ)
		{
			return XmlILTypeHelper.GetStorageType(typ);
		}

		// Token: 0x06003983 RID: 14723 RVA: 0x0018ECB8 File Offset: 0x0018D8B8
		private Type GetItemStorageType(QilNode nd)
		{
			return XmlILTypeHelper.GetStorageType(nd.XmlType.Prime);
		}

		// Token: 0x06003984 RID: 14724 RVA: 0x0018ECCA File Offset: 0x0018D8CA
		private Type GetItemStorageType(XmlQueryType typ)
		{
			return XmlILTypeHelper.GetStorageType(typ.Prime);
		}

		// Token: 0x0400202E RID: 8238
		private QilExpression _qil;

		// Token: 0x0400202F RID: 8239
		private GenerateHelper _helper;

		// Token: 0x04002030 RID: 8240
		private IteratorDescriptor _iterCurr;

		// Token: 0x04002031 RID: 8241
		private IteratorDescriptor _iterNested;

		// Token: 0x04002032 RID: 8242
		private int _indexId;
	}
}
