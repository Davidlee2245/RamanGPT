using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Xml.Xsl.Qil;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000445 RID: 1093
	internal sealed class XslAstRewriter
	{
		// Token: 0x06002C49 RID: 11337 RVA: 0x0015362C File Offset: 0x0015222C
		[MemberNotNull("_compiler")]
		public void Rewrite(Compiler compiler)
		{
			this._compiler = compiler;
			this._scope = new CompilerScopeManager<VarPar>();
			this._newTemplates = new Stack<Template>();
			using (List<ProtoTemplate>.Enumerator enumerator = compiler.AllTemplates.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ProtoTemplate node = enumerator.Current;
					this._scope.EnterScope();
					this.CheckNodeCost(node);
				}
				goto IL_9C;
			}
			IL_5F:
			Template template = this._newTemplates.Pop();
			compiler.AllTemplates.Add(template);
			compiler.NamedTemplates.Add(template.Name, template);
			this._scope.EnterScope();
			this.CheckNodeCost(template);
			IL_9C:
			if (this._newTemplates.Count <= 0)
			{
				return;
			}
			goto IL_5F;
		}

		// Token: 0x06002C4A RID: 11338 RVA: 0x001536F4 File Offset: 0x001522F4
		private static int NodeCostForXPath(string xpath)
		{
			int num = 0;
			if (xpath != null)
			{
				num = 2;
				for (int i = 2; i < xpath.Length; i += 2)
				{
					if (xpath[i] == '/' || xpath[i - 1] == '/')
					{
						num += 2;
					}
				}
			}
			return num;
		}

		// Token: 0x06002C4B RID: 11339 RVA: 0x00153736 File Offset: 0x00152336
		private static bool NodeTypeTest(XslNodeType nodetype, int flags)
		{
			return (flags >> (int)nodetype & 1) != 0;
		}

		// Token: 0x06002C4C RID: 11340 RVA: 0x00153744 File Offset: 0x00152344
		private int CheckNodeCost(XslNode node)
		{
			this._scope.EnterScope(node.Namespaces);
			bool flag = false;
			int num = 1;
			if (XslAstRewriter.NodeTypeTest(node.NodeType, -247451132))
			{
				num += XslAstRewriter.NodeCostForXPath(node.Select);
			}
			IList<XslNode> content = node.Content;
			int num2 = content.Count - 1;
			int i = 0;
			while (i <= num2)
			{
				XslNode xslNode = content[i];
				int num3 = this.CheckNodeCost(xslNode);
				num += num3;
				if (flag && num > 100)
				{
					if (i < num2 || num3 > 1)
					{
						this.Refactor(node, i);
						num -= num3;
						num++;
						break;
					}
					break;
				}
				else
				{
					if (xslNode.NodeType == XslNodeType.Variable || xslNode.NodeType == XslNodeType.Param)
					{
						this._scope.AddVariable(xslNode.Name, (VarPar)xslNode);
						if (xslNode.NodeType == XslNodeType.Param)
						{
							num -= num3;
						}
					}
					else if (!flag)
					{
						flag = XslAstRewriter.NodeTypeTest(node.NodeType, -1025034872);
					}
					i++;
				}
			}
			this._scope.ExitScope();
			return num;
		}

		// Token: 0x06002C4D RID: 11341 RVA: 0x00153850 File Offset: 0x00152450
		private void Refactor(XslNode parent, int split)
		{
			List<XslNode> list = (List<XslNode>)parent.Content;
			XslNode xslNode = list[split];
			QilName name = AstFactory.QName("generated", this._compiler.CreatePhantomNamespace(), "compiler");
			XsltInput.ContextInfo contextInfo = new XsltInput.ContextInfo(xslNode.SourceLine);
			XslNodeEx xslNodeEx = AstFactory.CallTemplate(name, contextInfo);
			XsltLoader.SetInfo(xslNodeEx, null, contextInfo);
			Template template = AstFactory.Template(name, null, XsltLoader.nullMode, double.NaN, xslNode.XslVersion);
			XsltLoader.SetInfo(template, null, contextInfo);
			this._newTemplates.Push(template);
			template.SetContent(new List<XslNode>(list.Count - split + 8));
			foreach (CompilerScopeManager<VarPar>.ScopeRecord scopeRecord in this._scope.GetActiveRecords())
			{
				if (!scopeRecord.IsVariable)
				{
					template.Namespaces = new NsDecl(template.Namespaces, scopeRecord.ncName, scopeRecord.nsUri);
				}
				else
				{
					VarPar value = scopeRecord.value;
					if (!this._compiler.IsPhantomNamespace(value.Name.NamespaceUri))
					{
						QilName qilName = AstFactory.QName(value.Name.LocalName, value.Name.NamespaceUri, value.Name.Prefix);
						VarPar varPar = AstFactory.VarPar(XslNodeType.WithParam, qilName, "$" + qilName.QualifiedName, XslVersion.Version10);
						XsltLoader.SetInfo(varPar, null, contextInfo);
						varPar.Namespaces = value.Namespaces;
						xslNodeEx.AddContent(varPar);
						VarPar varPar2 = AstFactory.VarPar(XslNodeType.Param, qilName, null, XslVersion.Version10);
						XsltLoader.SetInfo(varPar2, null, contextInfo);
						varPar2.Namespaces = value.Namespaces;
						template.AddContent(varPar2);
					}
				}
			}
			for (int i = split; i < list.Count; i++)
			{
				template.AddContent(list[i]);
			}
			list[split] = xslNodeEx;
			list.RemoveRange(split + 1, list.Count - split - 1);
		}

		// Token: 0x04001910 RID: 6416
		private CompilerScopeManager<VarPar> _scope;

		// Token: 0x04001911 RID: 6417
		private Stack<Template> _newTemplates;

		// Token: 0x04001912 RID: 6418
		private Compiler _compiler;
	}
}
