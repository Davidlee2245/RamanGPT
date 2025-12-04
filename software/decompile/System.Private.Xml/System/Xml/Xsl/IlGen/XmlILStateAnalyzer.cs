using System;
using System.Xml.Xsl.Qil;

namespace System.Xml.Xsl.IlGen
{
	// Token: 0x02000565 RID: 1381
	internal class XmlILStateAnalyzer
	{
		// Token: 0x06003832 RID: 14386 RVA: 0x0017FE11 File Offset: 0x0017EA11
		public XmlILStateAnalyzer(QilFactory fac)
		{
			this.fac = fac;
		}

		// Token: 0x06003833 RID: 14387 RVA: 0x0017FE20 File Offset: 0x0017EA20
		public virtual QilNode Analyze(QilNode ndConstr, QilNode ndContent)
		{
			if (ndConstr == null)
			{
				this.parentInfo = null;
				this.xstates = PossibleXmlStates.WithinSequence;
				this.withinElem = false;
				ndContent = this.AnalyzeContent(ndContent);
			}
			else
			{
				this.parentInfo = XmlILConstructInfo.Write(ndConstr);
				if (ndConstr.NodeType == QilNodeType.Function)
				{
					this.parentInfo.ConstructMethod = XmlILConstructMethod.Writer;
					PossibleXmlStates possibleXmlStates = PossibleXmlStates.None;
					foreach (object obj in this.parentInfo.CallersInfo)
					{
						XmlILConstructInfo xmlILConstructInfo = (XmlILConstructInfo)obj;
						if (possibleXmlStates == PossibleXmlStates.None)
						{
							possibleXmlStates = xmlILConstructInfo.InitialStates;
						}
						else if (possibleXmlStates != xmlILConstructInfo.InitialStates)
						{
							possibleXmlStates = PossibleXmlStates.Any;
						}
						xmlILConstructInfo.PushToWriterFirst = true;
					}
					this.parentInfo.InitialStates = possibleXmlStates;
				}
				else
				{
					if (ndConstr.NodeType != QilNodeType.Choice)
					{
						this.parentInfo.InitialStates = (this.parentInfo.FinalStates = PossibleXmlStates.WithinSequence);
					}
					if (ndConstr.NodeType != QilNodeType.RtfCtor)
					{
						this.parentInfo.ConstructMethod = XmlILConstructMethod.WriterThenIterator;
					}
				}
				this.withinElem = (ndConstr.NodeType == QilNodeType.ElementCtor);
				QilNodeType nodeType = ndConstr.NodeType;
				if (nodeType <= QilNodeType.Function)
				{
					if (nodeType != QilNodeType.Choice)
					{
						if (nodeType == QilNodeType.Function)
						{
							this.xstates = this.parentInfo.InitialStates;
						}
					}
					else
					{
						this.xstates = PossibleXmlStates.Any;
					}
				}
				else
				{
					switch (nodeType)
					{
					case QilNodeType.ElementCtor:
						this.xstates = PossibleXmlStates.EnumAttrs;
						break;
					case QilNodeType.AttributeCtor:
						this.xstates = PossibleXmlStates.WithinAttr;
						break;
					case QilNodeType.CommentCtor:
						this.xstates = PossibleXmlStates.WithinComment;
						break;
					case QilNodeType.PICtor:
						this.xstates = PossibleXmlStates.WithinPI;
						break;
					case QilNodeType.TextCtor:
					case QilNodeType.RawTextCtor:
					case QilNodeType.NamespaceDecl:
						break;
					case QilNodeType.DocumentCtor:
						this.xstates = PossibleXmlStates.WithinContent;
						break;
					case QilNodeType.RtfCtor:
						this.xstates = PossibleXmlStates.WithinContent;
						break;
					default:
						if (nodeType != QilNodeType.XsltCopy)
						{
							if (nodeType != QilNodeType.XsltCopyOf)
							{
							}
						}
						else
						{
							this.xstates = PossibleXmlStates.Any;
						}
						break;
					}
				}
				if (ndContent != null)
				{
					ndContent = this.AnalyzeContent(ndContent);
				}
				if (ndConstr.NodeType == QilNodeType.Choice)
				{
					this.AnalyzeChoice(ndConstr as QilChoice, this.parentInfo);
				}
				if (ndConstr.NodeType == QilNodeType.Function)
				{
					this.parentInfo.FinalStates = this.xstates;
				}
			}
			return ndContent;
		}

		// Token: 0x06003834 RID: 14388 RVA: 0x00180034 File Offset: 0x0017EC34
		protected virtual QilNode AnalyzeContent(QilNode nd)
		{
			QilNodeType nodeType = nd.NodeType;
			if (nodeType - QilNodeType.For <= 2)
			{
				nd = this.fac.Nop(nd);
			}
			XmlILConstructInfo xmlILConstructInfo = XmlILConstructInfo.Write(nd);
			xmlILConstructInfo.ParentInfo = this.parentInfo;
			xmlILConstructInfo.PushToWriterLast = true;
			xmlILConstructInfo.InitialStates = this.xstates;
			QilNodeType nodeType2 = nd.NodeType;
			if (nodeType2 <= QilNodeType.Warning)
			{
				if (nodeType2 != QilNodeType.Nop)
				{
					if (nodeType2 - QilNodeType.Error <= 1)
					{
						xmlILConstructInfo.ConstructMethod = XmlILConstructMethod.Writer;
						goto IL_101;
					}
				}
				else
				{
					QilNode child = (nd as QilUnary).Child;
					QilNodeType nodeType3 = child.NodeType;
					if (nodeType3 - QilNodeType.For <= 2)
					{
						this.AnalyzeCopy(nd, xmlILConstructInfo);
						goto IL_101;
					}
					xmlILConstructInfo.ConstructMethod = XmlILConstructMethod.Writer;
					this.AnalyzeContent(child);
					goto IL_101;
				}
			}
			else
			{
				switch (nodeType2)
				{
				case QilNodeType.Conditional:
					this.AnalyzeConditional(nd as QilTernary, xmlILConstructInfo);
					goto IL_101;
				case QilNodeType.Choice:
					this.AnalyzeChoice(nd as QilChoice, xmlILConstructInfo);
					goto IL_101;
				case QilNodeType.Length:
					break;
				case QilNodeType.Sequence:
					this.AnalyzeSequence(nd as QilList, xmlILConstructInfo);
					goto IL_101;
				default:
					if (nodeType2 == QilNodeType.Loop)
					{
						this.AnalyzeLoop(nd as QilLoop, xmlILConstructInfo);
						goto IL_101;
					}
					break;
				}
			}
			this.AnalyzeCopy(nd, xmlILConstructInfo);
			IL_101:
			xmlILConstructInfo.FinalStates = this.xstates;
			return nd;
		}

		// Token: 0x06003835 RID: 14389 RVA: 0x00180150 File Offset: 0x0017ED50
		protected virtual void AnalyzeLoop(QilLoop ndLoop, XmlILConstructInfo info)
		{
			XmlQueryType xmlType = ndLoop.XmlType;
			info.ConstructMethod = XmlILConstructMethod.Writer;
			if (!xmlType.IsSingleton)
			{
				this.StartLoop(xmlType, info);
			}
			ndLoop.Body = this.AnalyzeContent(ndLoop.Body);
			if (!xmlType.IsSingleton)
			{
				this.EndLoop(xmlType, info);
			}
		}

		// Token: 0x06003836 RID: 14390 RVA: 0x001801A0 File Offset: 0x0017EDA0
		protected virtual void AnalyzeSequence(QilList ndSeq, XmlILConstructInfo info)
		{
			info.ConstructMethod = XmlILConstructMethod.Writer;
			for (int i = 0; i < ndSeq.Count; i++)
			{
				ndSeq[i] = this.AnalyzeContent(ndSeq[i]);
			}
		}

		// Token: 0x06003837 RID: 14391 RVA: 0x001801DC File Offset: 0x0017EDDC
		protected virtual void AnalyzeConditional(QilTernary ndCond, XmlILConstructInfo info)
		{
			info.ConstructMethod = XmlILConstructMethod.Writer;
			ndCond.Center = this.AnalyzeContent(ndCond.Center);
			PossibleXmlStates possibleXmlStates = this.xstates;
			this.xstates = info.InitialStates;
			ndCond.Right = this.AnalyzeContent(ndCond.Right);
			if (possibleXmlStates != this.xstates)
			{
				this.xstates = PossibleXmlStates.Any;
			}
		}

		// Token: 0x06003838 RID: 14392 RVA: 0x00180238 File Offset: 0x0017EE38
		protected virtual void AnalyzeChoice(QilChoice ndChoice, XmlILConstructInfo info)
		{
			int num = ndChoice.Branches.Count - 1;
			ndChoice.Branches[num] = this.AnalyzeContent(ndChoice.Branches[num]);
			PossibleXmlStates possibleXmlStates = this.xstates;
			while (--num >= 0)
			{
				this.xstates = info.InitialStates;
				ndChoice.Branches[num] = this.AnalyzeContent(ndChoice.Branches[num]);
				if (possibleXmlStates != this.xstates)
				{
					possibleXmlStates = PossibleXmlStates.Any;
				}
			}
			this.xstates = possibleXmlStates;
		}

		// Token: 0x06003839 RID: 14393 RVA: 0x001802C0 File Offset: 0x0017EEC0
		protected virtual void AnalyzeCopy(QilNode ndCopy, XmlILConstructInfo info)
		{
			XmlQueryType xmlType = ndCopy.XmlType;
			if (!xmlType.IsSingleton)
			{
				this.StartLoop(xmlType, info);
			}
			if (this.MaybeContent(xmlType))
			{
				if (this.MaybeAttrNmsp(xmlType))
				{
					if (this.xstates == PossibleXmlStates.EnumAttrs)
					{
						this.xstates = PossibleXmlStates.Any;
					}
				}
				else if (this.xstates == PossibleXmlStates.EnumAttrs || this.withinElem)
				{
					this.xstates = PossibleXmlStates.WithinContent;
				}
			}
			if (!xmlType.IsSingleton)
			{
				this.EndLoop(xmlType, info);
			}
		}

		// Token: 0x0600383A RID: 14394 RVA: 0x00180330 File Offset: 0x0017EF30
		private void StartLoop(XmlQueryType typ, XmlILConstructInfo info)
		{
			info.BeginLoopStates = this.xstates;
			if (typ.MaybeMany && this.xstates == PossibleXmlStates.EnumAttrs && this.MaybeContent(typ))
			{
				info.BeginLoopStates = (this.xstates = PossibleXmlStates.Any);
			}
		}

		// Token: 0x0600383B RID: 14395 RVA: 0x00180373 File Offset: 0x0017EF73
		private void EndLoop(XmlQueryType typ, XmlILConstructInfo info)
		{
			info.EndLoopStates = this.xstates;
			if (typ.MaybeEmpty && info.InitialStates != this.xstates)
			{
				this.xstates = PossibleXmlStates.Any;
			}
		}

		// Token: 0x0600383C RID: 14396 RVA: 0x0018039E File Offset: 0x0017EF9E
		private bool MaybeAttrNmsp(XmlQueryType typ)
		{
			return (typ.NodeKinds & (XmlNodeKindFlags.Attribute | XmlNodeKindFlags.Namespace)) > XmlNodeKindFlags.None;
		}

		// Token: 0x0600383D RID: 14397 RVA: 0x001803AC File Offset: 0x0017EFAC
		private bool MaybeContent(XmlQueryType typ)
		{
			return !typ.IsNode || (typ.NodeKinds & ~(XmlNodeKindFlags.Attribute | XmlNodeKindFlags.Namespace)) > XmlNodeKindFlags.None;
		}

		// Token: 0x04001F7A RID: 8058
		protected XmlILConstructInfo parentInfo;

		// Token: 0x04001F7B RID: 8059
		protected QilFactory fac;

		// Token: 0x04001F7C RID: 8060
		protected PossibleXmlStates xstates;

		// Token: 0x04001F7D RID: 8061
		protected bool withinElem;
	}
}
