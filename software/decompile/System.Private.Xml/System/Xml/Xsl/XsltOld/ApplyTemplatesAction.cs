using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000454 RID: 1108
	internal class ApplyTemplatesAction : ContainerAction
	{
		// Token: 0x06002D59 RID: 11609 RVA: 0x0015B1D2 File Offset: 0x00159DD2
		internal static ApplyTemplatesAction BuiltInRule()
		{
			return ApplyTemplatesAction.s_BuiltInRule;
		}

		// Token: 0x06002D5A RID: 11610 RVA: 0x0015B1D9 File Offset: 0x00159DD9
		internal static ApplyTemplatesAction BuiltInRule(XmlQualifiedName mode)
		{
			if (!(mode == null) && !mode.IsEmpty)
			{
				return new ApplyTemplatesAction(mode);
			}
			return ApplyTemplatesAction.BuiltInRule();
		}

		// Token: 0x06002D5B RID: 11611 RVA: 0x0015B1F8 File Offset: 0x00159DF8
		internal ApplyTemplatesAction()
		{
		}

		// Token: 0x06002D5C RID: 11612 RVA: 0x0015B207 File Offset: 0x00159E07
		private ApplyTemplatesAction(XmlQualifiedName mode)
		{
			this._mode = mode;
		}

		// Token: 0x06002D5D RID: 11613 RVA: 0x0015B21D File Offset: 0x00159E1D
		internal override void Compile(Compiler compiler)
		{
			base.CompileAttributes(compiler);
			this.CompileContent(compiler);
		}

		// Token: 0x06002D5E RID: 11614 RVA: 0x0015B230 File Offset: 0x00159E30
		internal override bool CompileAttribute(Compiler compiler)
		{
			string localName = compiler.Input.LocalName;
			string value = compiler.Input.Value;
			if (Ref.Equal(localName, compiler.Atoms.Select))
			{
				this._selectKey = compiler.AddQuery(value);
			}
			else
			{
				if (!Ref.Equal(localName, compiler.Atoms.Mode))
				{
					return false;
				}
				if (compiler.AllowBuiltInMode && value == "*")
				{
					this._mode = Compiler.BuiltInMode;
				}
				else
				{
					this._mode = compiler.CreateXPathQName(value);
				}
			}
			return true;
		}

		// Token: 0x06002D5F RID: 11615 RVA: 0x0015B2C0 File Offset: 0x00159EC0
		private void CompileContent(Compiler compiler)
		{
			NavigatorInput input = compiler.Input;
			if (compiler.Recurse())
			{
				for (;;)
				{
					XPathNodeType nodeType = input.NodeType;
					if (nodeType != XPathNodeType.Element)
					{
						if (nodeType - XPathNodeType.SignificantWhitespace > 3)
						{
							break;
						}
					}
					else
					{
						compiler.PushNamespaceScope();
						string namespaceURI = input.NamespaceURI;
						string localName = input.LocalName;
						if (!Ref.Equal(namespaceURI, input.Atoms.UriXsl))
						{
							goto IL_AC;
						}
						if (Ref.Equal(localName, input.Atoms.Sort))
						{
							base.AddAction(compiler.CreateSortAction());
						}
						else
						{
							if (!Ref.Equal(localName, input.Atoms.WithParam))
							{
								goto IL_A5;
							}
							WithParamAction withParamAction = compiler.CreateWithParamAction();
							base.CheckDuplicateParams(withParamAction.Name);
							base.AddAction(withParamAction);
						}
						compiler.PopScope();
					}
					if (!compiler.Advance())
					{
						goto Block_6;
					}
				}
				throw XsltException.Create(SR.Xslt_InvalidContents, new string[]
				{
					"apply-templates"
				});
				IL_A5:
				throw compiler.UnexpectedKeyword();
				IL_AC:
				throw compiler.UnexpectedKeyword();
				Block_6:
				compiler.ToParent();
			}
		}

		// Token: 0x06002D60 RID: 11616 RVA: 0x0015B3B4 File Offset: 0x00159FB4
		internal override void Execute(Processor processor, ActionFrame frame)
		{
			switch (frame.State)
			{
			case 0:
				processor.ResetParams();
				processor.InitSortArray();
				if (this.containedActions != null && this.containedActions.Count > 0)
				{
					processor.PushActionFrame(frame);
					frame.State = 2;
					return;
				}
				break;
			case 1:
				return;
			case 2:
				break;
			case 3:
				goto IL_C2;
			case 4:
				goto IL_DB;
			case 5:
				frame.State = 3;
				goto IL_C2;
			default:
				return;
			}
			if (this._selectKey == -1)
			{
				if (!frame.Node.HasChildren)
				{
					frame.Finished();
					return;
				}
				frame.InitNewNodeSet(frame.Node.SelectChildren(XPathNodeType.All));
			}
			else
			{
				frame.InitNewNodeSet(processor.StartQuery(frame.NodeSet, this._selectKey));
			}
			if (processor.SortArray.Count != 0)
			{
				frame.SortNewNodeSet(processor, processor.SortArray);
			}
			frame.State = 3;
			IL_C2:
			if (!frame.NewNextNode(processor))
			{
				frame.Finished();
				return;
			}
			frame.State = 4;
			IL_DB:
			processor.PushTemplateLookup(frame.NewNodeSet, this._mode, null);
			frame.State = 5;
		}

		// Token: 0x04001975 RID: 6517
		private int _selectKey = -1;

		// Token: 0x04001976 RID: 6518
		private XmlQualifiedName _mode;

		// Token: 0x04001977 RID: 6519
		private static readonly ApplyTemplatesAction s_BuiltInRule = new ApplyTemplatesAction();
	}
}
