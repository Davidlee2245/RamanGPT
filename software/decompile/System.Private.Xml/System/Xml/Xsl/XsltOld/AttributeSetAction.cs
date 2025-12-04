using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000456 RID: 1110
	internal class AttributeSetAction : ContainerAction
	{
		// Token: 0x17000C9B RID: 3227
		// (get) Token: 0x06002D67 RID: 11623 RVA: 0x0015B7E0 File Offset: 0x0015A3E0
		internal XmlQualifiedName Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x06002D68 RID: 11624 RVA: 0x0015B7E8 File Offset: 0x0015A3E8
		internal override void Compile(Compiler compiler)
		{
			base.CompileAttributes(compiler);
			base.CheckRequiredAttribute(compiler, this.name, "name");
			this.CompileContent(compiler);
		}

		// Token: 0x06002D69 RID: 11625 RVA: 0x0015B80C File Offset: 0x0015A40C
		internal override bool CompileAttribute(Compiler compiler)
		{
			string localName = compiler.Input.LocalName;
			string value = compiler.Input.Value;
			if (Ref.Equal(localName, compiler.Atoms.Name))
			{
				this.name = compiler.CreateXPathQName(value);
			}
			else
			{
				if (!Ref.Equal(localName, compiler.Atoms.UseAttributeSets))
				{
					return false;
				}
				base.AddAction(compiler.CreateUseAttributeSetsAction());
			}
			return true;
		}

		// Token: 0x06002D6A RID: 11626 RVA: 0x0015B878 File Offset: 0x0015A478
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
						if (!Ref.Equal(namespaceURI, input.Atoms.UriXsl) || !Ref.Equal(localName, input.Atoms.Attribute))
						{
							goto IL_6D;
						}
						base.AddAction(compiler.CreateAttributeAction());
						compiler.PopScope();
					}
					if (!compiler.Advance())
					{
						goto Block_5;
					}
				}
				throw XsltException.Create(SR.Xslt_InvalidContents, new string[]
				{
					"attribute-set"
				});
				IL_6D:
				throw compiler.UnexpectedKeyword();
				Block_5:
				compiler.ToParent();
			}
		}

		// Token: 0x06002D6B RID: 11627 RVA: 0x0015B92C File Offset: 0x0015A52C
		internal void Merge(AttributeSetAction attributeAction)
		{
			int num = 0;
			Action action;
			while ((action = attributeAction.GetAction(num)) != null)
			{
				base.AddAction(action);
				num++;
			}
		}

		// Token: 0x0400197E RID: 6526
		internal XmlQualifiedName name;
	}
}
