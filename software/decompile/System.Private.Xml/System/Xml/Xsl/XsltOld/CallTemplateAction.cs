using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x0200045B RID: 1115
	internal class CallTemplateAction : ContainerAction
	{
		// Token: 0x06002D8D RID: 11661 RVA: 0x0015BE9D File Offset: 0x0015AA9D
		internal override void Compile(Compiler compiler)
		{
			base.CompileAttributes(compiler);
			base.CheckRequiredAttribute(compiler, this._name, "name");
			this.CompileContent(compiler);
		}

		// Token: 0x06002D8E RID: 11662 RVA: 0x0015BEC0 File Offset: 0x0015AAC0
		internal override bool CompileAttribute(Compiler compiler)
		{
			string localName = compiler.Input.LocalName;
			string value = compiler.Input.Value;
			if (Ref.Equal(localName, compiler.Atoms.Name))
			{
				this._name = compiler.CreateXPathQName(value);
				return true;
			}
			return false;
		}

		// Token: 0x06002D8F RID: 11663 RVA: 0x0015BF0C File Offset: 0x0015AB0C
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
						if (!Ref.Equal(namespaceURI, input.Atoms.UriXsl) || !Ref.Equal(localName, input.Atoms.WithParam))
						{
							goto IL_81;
						}
						WithParamAction withParamAction = compiler.CreateWithParamAction();
						base.CheckDuplicateParams(withParamAction.Name);
						base.AddAction(withParamAction);
						compiler.PopScope();
					}
					if (!compiler.Advance())
					{
						goto Block_5;
					}
				}
				throw XsltException.Create(SR.Xslt_InvalidContents, new string[]
				{
					"call-template"
				});
				IL_81:
				throw compiler.UnexpectedKeyword();
				Block_5:
				compiler.ToParent();
			}
		}

		// Token: 0x06002D90 RID: 11664 RVA: 0x0015BFD4 File Offset: 0x0015ABD4
		internal override void Execute(Processor processor, ActionFrame frame)
		{
			switch (frame.State)
			{
			case 0:
				processor.ResetParams();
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
				frame.Finished();
				return;
			default:
				return;
			}
			TemplateAction templateAction = processor.Stylesheet.FindTemplate(this._name);
			if (templateAction != null)
			{
				frame.State = 3;
				processor.PushActionFrame(templateAction, frame.NodeSet);
				return;
			}
			throw XsltException.Create(SR.Xslt_InvalidCallTemplate, new string[]
			{
				this._name.ToString()
			});
		}

		// Token: 0x04001994 RID: 6548
		private XmlQualifiedName _name;
	}
}
