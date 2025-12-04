using System;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x0200044F RID: 1103
	internal abstract class XslVisitor<T>
	{
		// Token: 0x06002D0A RID: 11530 RVA: 0x0015A9E8 File Offset: 0x001595E8
		protected virtual T Visit(XslNode node)
		{
			T result;
			switch (node.NodeType)
			{
			case XslNodeType.ApplyImports:
				result = this.VisitApplyImports(node);
				break;
			case XslNodeType.ApplyTemplates:
				result = this.VisitApplyTemplates(node);
				break;
			case XslNodeType.Attribute:
				result = this.VisitAttribute((NodeCtor)node);
				break;
			case XslNodeType.AttributeSet:
				result = this.VisitAttributeSet((AttributeSet)node);
				break;
			case XslNodeType.CallTemplate:
				result = this.VisitCallTemplate(node);
				break;
			case XslNodeType.Choose:
				result = this.VisitChoose(node);
				break;
			case XslNodeType.Comment:
				result = this.VisitComment(node);
				break;
			case XslNodeType.Copy:
				result = this.VisitCopy(node);
				break;
			case XslNodeType.CopyOf:
				result = this.VisitCopyOf(node);
				break;
			case XslNodeType.Element:
				result = this.VisitElement((NodeCtor)node);
				break;
			case XslNodeType.Error:
				result = this.VisitError(node);
				break;
			case XslNodeType.ForEach:
				result = this.VisitForEach(node);
				break;
			case XslNodeType.If:
				result = this.VisitIf(node);
				break;
			case XslNodeType.Key:
				result = this.VisitKey((Key)node);
				break;
			case XslNodeType.List:
				result = this.VisitList(node);
				break;
			case XslNodeType.LiteralAttribute:
				result = this.VisitLiteralAttribute(node);
				break;
			case XslNodeType.LiteralElement:
				result = this.VisitLiteralElement(node);
				break;
			case XslNodeType.Message:
				result = this.VisitMessage(node);
				break;
			case XslNodeType.Nop:
				result = this.VisitNop(node);
				break;
			case XslNodeType.Number:
				result = this.VisitNumber((Number)node);
				break;
			case XslNodeType.Otherwise:
				result = this.VisitOtherwise(node);
				break;
			case XslNodeType.Param:
				result = this.VisitParam((VarPar)node);
				break;
			case XslNodeType.PI:
				result = this.VisitPI(node);
				break;
			case XslNodeType.Sort:
				result = this.VisitSort((Sort)node);
				break;
			case XslNodeType.Template:
				result = this.VisitTemplate((Template)node);
				break;
			case XslNodeType.Text:
				result = this.VisitText((Text)node);
				break;
			case XslNodeType.UseAttributeSet:
				result = this.VisitUseAttributeSet(node);
				break;
			case XslNodeType.ValueOf:
				result = this.VisitValueOf(node);
				break;
			case XslNodeType.ValueOfDoe:
				result = this.VisitValueOfDoe(node);
				break;
			case XslNodeType.Variable:
				result = this.VisitVariable((VarPar)node);
				break;
			case XslNodeType.WithParam:
				result = this.VisitWithParam((VarPar)node);
				break;
			default:
				result = this.VisitUnknown(node);
				break;
			}
			return result;
		}

		// Token: 0x06002D0B RID: 11531 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitApplyImports(XslNode node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D0C RID: 11532 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitApplyTemplates(XslNode node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D0D RID: 11533 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitAttribute(NodeCtor node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D0E RID: 11534 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitAttributeSet(AttributeSet node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D0F RID: 11535 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitCallTemplate(XslNode node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D10 RID: 11536 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitChoose(XslNode node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D11 RID: 11537 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitComment(XslNode node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D12 RID: 11538 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitCopy(XslNode node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D13 RID: 11539 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitCopyOf(XslNode node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D14 RID: 11540 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitElement(NodeCtor node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D15 RID: 11541 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitError(XslNode node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D16 RID: 11542 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitForEach(XslNode node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D17 RID: 11543 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitIf(XslNode node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D18 RID: 11544 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitKey(Key node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D19 RID: 11545 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitList(XslNode node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D1A RID: 11546 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitLiteralAttribute(XslNode node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D1B RID: 11547 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitLiteralElement(XslNode node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D1C RID: 11548 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitMessage(XslNode node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D1D RID: 11549 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitNop(XslNode node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D1E RID: 11550 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitNumber(Number node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D1F RID: 11551 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitOtherwise(XslNode node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D20 RID: 11552 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitParam(VarPar node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D21 RID: 11553 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitPI(XslNode node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D22 RID: 11554 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitSort(Sort node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D23 RID: 11555 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitTemplate(Template node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D24 RID: 11556 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitText(Text node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D25 RID: 11557 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitUseAttributeSet(XslNode node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D26 RID: 11558 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitValueOf(XslNode node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D27 RID: 11559 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitValueOfDoe(XslNode node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D28 RID: 11560 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitVariable(VarPar node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D29 RID: 11561 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitWithParam(VarPar node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D2A RID: 11562 RVA: 0x0015AC3A File Offset: 0x0015983A
		protected virtual T VisitUnknown(XslNode node)
		{
			return this.VisitChildren(node);
		}

		// Token: 0x06002D2B RID: 11563 RVA: 0x0015AC44 File Offset: 0x00159844
		protected virtual T VisitChildren(XslNode node)
		{
			foreach (XslNode node2 in node.Content)
			{
				this.Visit(node2);
			}
			return default(T);
		}
	}
}
