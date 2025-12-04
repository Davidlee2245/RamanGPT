using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x0200045C RID: 1116
	internal class ChooseAction : ContainerAction
	{
		// Token: 0x06002D92 RID: 11666 RVA: 0x0015C079 File Offset: 0x0015AC79
		internal override void Compile(Compiler compiler)
		{
			base.CompileAttributes(compiler);
			if (compiler.Recurse())
			{
				this.CompileConditions(compiler);
				compiler.ToParent();
			}
		}

		// Token: 0x06002D93 RID: 11667 RVA: 0x0015C098 File Offset: 0x0015AC98
		private void CompileConditions(Compiler compiler)
		{
			NavigatorInput input = compiler.Input;
			bool flag = false;
			bool flag2 = false;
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
						goto IL_CB;
					}
					IfAction action;
					if (Ref.Equal(localName, input.Atoms.When))
					{
						if (flag2)
						{
							goto Block_5;
						}
						action = compiler.CreateIfAction(IfAction.ConditionType.ConditionWhen);
						flag = true;
					}
					else
					{
						if (!Ref.Equal(localName, input.Atoms.Otherwise))
						{
							goto IL_BA;
						}
						if (flag2)
						{
							goto Block_7;
						}
						action = compiler.CreateIfAction(IfAction.ConditionType.ConditionOtherwise);
						flag2 = true;
					}
					base.AddAction(action);
					compiler.PopScope();
				}
				if (!compiler.Advance())
				{
					goto Block_8;
				}
			}
			throw XsltException.Create(SR.Xslt_InvalidContents, new string[]
			{
				"choose"
			});
			Block_5:
			throw XsltException.Create(SR.Xslt_WhenAfterOtherwise, Array.Empty<string>());
			Block_7:
			throw XsltException.Create(SR.Xslt_DupOtherwise, Array.Empty<string>());
			IL_BA:
			throw compiler.UnexpectedKeyword();
			IL_CB:
			throw compiler.UnexpectedKeyword();
			Block_8:
			if (!flag)
			{
				throw XsltException.Create(SR.Xslt_NoWhen, Array.Empty<string>());
			}
		}
	}
}
