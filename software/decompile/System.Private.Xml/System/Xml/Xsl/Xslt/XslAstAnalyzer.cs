using System;
using System.Collections.Generic;
using System.Xml.XPath;
using System.Xml.Xsl.Qil;
using System.Xml.Xsl.Runtime;
using System.Xml.Xsl.XPath;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000440 RID: 1088
	internal class XslAstAnalyzer : XslVisitor<XslFlags>
	{
		// Token: 0x06002C08 RID: 11272 RVA: 0x00151D44 File Offset: 0x00150944
		public XslFlags Analyze(Compiler compiler)
		{
			this._compiler = compiler;
			this._scope = new CompilerScopeManager<VarPar>();
			this._xpathAnalyzer = new XslAstAnalyzer.XPathAnalyzer(compiler, this._scope);
			foreach (VarPar varPar in compiler.ExternalPars)
			{
				this._scope.AddVariable(varPar.Name, varPar);
			}
			foreach (VarPar varPar2 in compiler.GlobalVars)
			{
				this._scope.AddVariable(varPar2.Name, varPar2);
			}
			foreach (VarPar varPar3 in compiler.ExternalPars)
			{
				this.Visit(varPar3);
				varPar3.Flags |= XslFlags.TypeFilter;
			}
			foreach (VarPar node in compiler.GlobalVars)
			{
				this.Visit(node);
			}
			XslFlags xslFlags = XslFlags.None;
			foreach (ProtoTemplate protoTemplate in compiler.AllTemplates)
			{
				this._currentTemplate = protoTemplate;
				xslFlags |= this.Visit(protoTemplate);
			}
			foreach (ProtoTemplate protoTemplate2 in compiler.AllTemplates)
			{
				foreach (XslNode xslNode in protoTemplate2.Content)
				{
					if (xslNode.NodeType != XslNodeType.Text)
					{
						if (xslNode.NodeType != XslNodeType.Param)
						{
							break;
						}
						VarPar varPar4 = (VarPar)xslNode;
						if ((varPar4.Flags & XslFlags.MayBeDefault) != XslFlags.None)
						{
							varPar4.Flags |= varPar4.DefValueFlags;
						}
					}
				}
			}
			for (int num = 32; num != 0; num >>= 1)
			{
				this._dataFlow.PropagateFlag((XslFlags)num);
			}
			this._dataFlow = null;
			foreach (KeyValuePair<Template, Stylesheet> keyValuePair in this._fwdApplyImportsGraph)
			{
				foreach (Stylesheet sheet in keyValuePair.Value.Imports)
				{
					this.AddImportDependencies(sheet, keyValuePair.Key);
				}
			}
			this._fwdApplyImportsGraph = null;
			if ((xslFlags & XslFlags.Current) != XslFlags.None)
			{
				this._revCall0Graph.PropagateFlag(XslFlags.Current);
			}
			if ((xslFlags & XslFlags.Position) != XslFlags.None)
			{
				this._revCall0Graph.PropagateFlag(XslFlags.Position);
			}
			if ((xslFlags & XslFlags.Last) != XslFlags.None)
			{
				this._revCall0Graph.PropagateFlag(XslFlags.Last);
			}
			if ((xslFlags & XslFlags.SideEffects) != XslFlags.None)
			{
				this.PropagateSideEffectsFlag();
			}
			this._revCall0Graph = null;
			this._revCall1Graph = null;
			this._revApplyTemplatesGraph = null;
			this.FillModeFlags(compiler.Root.ModeFlags, compiler.Root.Imports[0]);
			return xslFlags;
		}

		// Token: 0x06002C09 RID: 11273 RVA: 0x001520F4 File Offset: 0x00150CF4
		private void AddImportDependencies(Stylesheet sheet, Template focusDonor)
		{
			foreach (Template template in sheet.Templates)
			{
				if (template.Mode.Equals(focusDonor.Mode))
				{
					this._revCall0Graph.AddEdge(template, focusDonor);
				}
			}
			foreach (Stylesheet sheet2 in sheet.Imports)
			{
				this.AddImportDependencies(sheet2, focusDonor);
			}
		}

		// Token: 0x06002C0A RID: 11274 RVA: 0x00152184 File Offset: 0x00150D84
		private void FillModeFlags(Dictionary<QilName, XslFlags> parentModeFlags, Stylesheet sheet)
		{
			foreach (Stylesheet sheet2 in sheet.Imports)
			{
				this.FillModeFlags(sheet.ModeFlags, sheet2);
			}
			foreach (KeyValuePair<QilName, XslFlags> keyValuePair in sheet.ModeFlags)
			{
				XslFlags xslFlags;
				if (!parentModeFlags.TryGetValue(keyValuePair.Key, out xslFlags))
				{
					xslFlags = XslFlags.None;
				}
				parentModeFlags[keyValuePair.Key] = (xslFlags | keyValuePair.Value);
			}
			foreach (Template template in sheet.Templates)
			{
				XslFlags xslFlags2 = template.Flags & (XslFlags.Current | XslFlags.Position | XslFlags.Last | XslFlags.SideEffects);
				if (xslFlags2 != XslFlags.None)
				{
					XslFlags xslFlags3;
					if (!parentModeFlags.TryGetValue(template.Mode, out xslFlags3))
					{
						xslFlags3 = XslFlags.None;
					}
					parentModeFlags[template.Mode] = (xslFlags3 | xslFlags2);
				}
			}
		}

		// Token: 0x06002C0B RID: 11275 RVA: 0x00152298 File Offset: 0x00150E98
		protected override XslFlags Visit(XslNode node)
		{
			this._scope.EnterScope(node.Namespaces);
			XslFlags result = base.Visit(node);
			this._scope.ExitScope();
			if (this._currentTemplate != null && (node.NodeType == XslNodeType.Variable || node.NodeType == XslNodeType.Param))
			{
				this._scope.AddVariable(node.Name, (VarPar)node);
			}
			return result;
		}

		// Token: 0x06002C0C RID: 11276 RVA: 0x00152300 File Offset: 0x00150F00
		protected override XslFlags VisitChildren(XslNode node)
		{
			XslFlags xslFlags = XslFlags.None;
			foreach (XslNode node2 in node.Content)
			{
				xslFlags |= this.Visit(node2);
			}
			return xslFlags;
		}

		// Token: 0x06002C0D RID: 11277 RVA: 0x00152354 File Offset: 0x00150F54
		protected override XslFlags VisitAttributeSet(AttributeSet node)
		{
			node.Flags = this.VisitChildren(node);
			return node.Flags;
		}

		// Token: 0x06002C0E RID: 11278 RVA: 0x00152354 File Offset: 0x00150F54
		protected override XslFlags VisitTemplate(Template node)
		{
			node.Flags = this.VisitChildren(node);
			return node.Flags;
		}

		// Token: 0x06002C0F RID: 11279 RVA: 0x00152369 File Offset: 0x00150F69
		protected override XslFlags VisitApplyImports(XslNode node)
		{
			this._fwdApplyImportsGraph[(Template)this._currentTemplate] = (Stylesheet)node.Arg;
			return XslFlags.Rtf | XslFlags.Current | XslFlags.HasCalls;
		}

		// Token: 0x06002C10 RID: 11280 RVA: 0x00152394 File Offset: 0x00150F94
		protected override XslFlags VisitApplyTemplates(XslNode node)
		{
			XslFlags xslFlags = this.ProcessExpr(node.Select);
			foreach (XslNode xslNode in node.Content)
			{
				xslFlags |= this.Visit(xslNode);
				if (xslNode.NodeType == XslNodeType.WithParam)
				{
					XslAstAnalyzer.ModeName key = new XslAstAnalyzer.ModeName(node.Name, xslNode.Name);
					VarPar varPar;
					if (!this._applyTemplatesParams.TryGetValue(key, out varPar))
					{
						varPar = (this._applyTemplatesParams[key] = AstFactory.WithParam(xslNode.Name));
					}
					if (this._typeDonor != null)
					{
						this._dataFlow.AddEdge(this._typeDonor, varPar);
					}
					else
					{
						varPar.Flags |= (xslNode.Flags & XslFlags.TypeFilter);
					}
				}
			}
			if (this._currentTemplate != null)
			{
				this.AddApplyTemplatesEdge(node.Name, this._currentTemplate);
			}
			return XslFlags.Rtf | XslFlags.HasCalls | xslFlags;
		}

		// Token: 0x06002C11 RID: 11281 RVA: 0x00152498 File Offset: 0x00151098
		protected override XslFlags VisitAttribute(NodeCtor node)
		{
			return XslFlags.Rtf | this.ProcessAvt(node.NameAvt) | this.ProcessAvt(node.NsAvt) | this.VisitChildren(node);
		}

		// Token: 0x06002C12 RID: 11282 RVA: 0x001524C0 File Offset: 0x001510C0
		protected override XslFlags VisitCallTemplate(XslNode node)
		{
			XslFlags xslFlags = XslFlags.None;
			Template template;
			if (this._compiler.NamedTemplates.TryGetValue(node.Name, out template) && this._currentTemplate != null)
			{
				if (this._forEachDepth == 0)
				{
					this._revCall0Graph.AddEdge(template, this._currentTemplate);
				}
				else
				{
					this._revCall1Graph.AddEdge(template, this._currentTemplate);
				}
			}
			VarPar[] array = new VarPar[node.Content.Count];
			int num = 0;
			foreach (XslNode node2 in node.Content)
			{
				xslFlags |= this.Visit(node2);
				array[num++] = this._typeDonor;
			}
			if (template != null)
			{
				foreach (XslNode xslNode in template.Content)
				{
					if (xslNode.NodeType != XslNodeType.Text)
					{
						if (xslNode.NodeType != XslNodeType.Param)
						{
							break;
						}
						VarPar varPar = (VarPar)xslNode;
						VarPar varPar2 = null;
						num = 0;
						foreach (XslNode xslNode2 in node.Content)
						{
							if (xslNode2.Name.Equals(varPar.Name))
							{
								varPar2 = (VarPar)xslNode2;
								this._typeDonor = array[num];
								break;
							}
							num++;
						}
						if (varPar2 != null)
						{
							if (this._typeDonor != null)
							{
								this._dataFlow.AddEdge(this._typeDonor, varPar);
							}
							else
							{
								varPar.Flags |= (varPar2.Flags & XslFlags.TypeFilter);
							}
						}
						else
						{
							varPar.Flags |= XslFlags.MayBeDefault;
						}
					}
				}
			}
			return XslFlags.Rtf | XslFlags.HasCalls | xslFlags;
		}

		// Token: 0x06002C13 RID: 11283 RVA: 0x001526BC File Offset: 0x001512BC
		protected override XslFlags VisitComment(XslNode node)
		{
			return XslFlags.Rtf | this.VisitChildren(node);
		}

		// Token: 0x06002C14 RID: 11284 RVA: 0x001526C8 File Offset: 0x001512C8
		protected override XslFlags VisitCopy(XslNode node)
		{
			return XslFlags.Rtf | XslFlags.Current | this.VisitChildren(node);
		}

		// Token: 0x06002C15 RID: 11285 RVA: 0x001526D7 File Offset: 0x001512D7
		protected override XslFlags VisitCopyOf(XslNode node)
		{
			return XslFlags.Rtf | this.ProcessExpr(node.Select);
		}

		// Token: 0x06002C16 RID: 11286 RVA: 0x00152498 File Offset: 0x00151098
		protected override XslFlags VisitElement(NodeCtor node)
		{
			return XslFlags.Rtf | this.ProcessAvt(node.NameAvt) | this.ProcessAvt(node.NsAvt) | this.VisitChildren(node);
		}

		// Token: 0x06002C17 RID: 11287 RVA: 0x001526E8 File Offset: 0x001512E8
		protected override XslFlags VisitError(XslNode node)
		{
			return (this.VisitChildren(node) & ~(XslFlags.String | XslFlags.Number | XslFlags.Boolean | XslFlags.Node | XslFlags.Nodeset | XslFlags.Rtf)) | XslFlags.SideEffects;
		}

		// Token: 0x06002C18 RID: 11288 RVA: 0x001526FC File Offset: 0x001512FC
		protected override XslFlags VisitForEach(XslNode node)
		{
			XslFlags xslFlags = this.ProcessExpr(node.Select);
			this._forEachDepth++;
			foreach (XslNode xslNode in node.Content)
			{
				if (xslNode.NodeType == XslNodeType.Sort)
				{
					xslFlags |= this.Visit(xslNode);
				}
				else
				{
					xslFlags |= (this.Visit(xslNode) & ~(XslFlags.Current | XslFlags.Position | XslFlags.Last));
				}
			}
			this._forEachDepth--;
			return xslFlags;
		}

		// Token: 0x06002C19 RID: 11289 RVA: 0x00152794 File Offset: 0x00151394
		protected override XslFlags VisitIf(XslNode node)
		{
			return this.ProcessExpr(node.Select) | this.VisitChildren(node);
		}

		// Token: 0x06002C1A RID: 11290 RVA: 0x001527AA File Offset: 0x001513AA
		protected override XslFlags VisitLiteralAttribute(XslNode node)
		{
			return XslFlags.Rtf | this.ProcessAvt(node.Select) | this.VisitChildren(node);
		}

		// Token: 0x06002C1B RID: 11291 RVA: 0x001526BC File Offset: 0x001512BC
		protected override XslFlags VisitLiteralElement(XslNode node)
		{
			return XslFlags.Rtf | this.VisitChildren(node);
		}

		// Token: 0x06002C1C RID: 11292 RVA: 0x001526E8 File Offset: 0x001512E8
		protected override XslFlags VisitMessage(XslNode node)
		{
			return (this.VisitChildren(node) & ~(XslFlags.String | XslFlags.Number | XslFlags.Boolean | XslFlags.Node | XslFlags.Nodeset | XslFlags.Rtf)) | XslFlags.SideEffects;
		}

		// Token: 0x06002C1D RID: 11293 RVA: 0x001527C4 File Offset: 0x001513C4
		protected override XslFlags VisitNumber(Number node)
		{
			return XslFlags.Rtf | this.ProcessPattern(node.Count) | this.ProcessPattern(node.From) | ((node.Value != null) ? this.ProcessExpr(node.Value) : XslFlags.Current) | this.ProcessAvt(node.Format) | this.ProcessAvt(node.Lang) | this.ProcessAvt(node.LetterValue) | this.ProcessAvt(node.GroupingSeparator) | this.ProcessAvt(node.GroupingSize);
		}

		// Token: 0x06002C1E RID: 11294 RVA: 0x001527AA File Offset: 0x001513AA
		protected override XslFlags VisitPI(XslNode node)
		{
			return XslFlags.Rtf | this.ProcessAvt(node.Select) | this.VisitChildren(node);
		}

		// Token: 0x06002C1F RID: 11295 RVA: 0x0015284C File Offset: 0x0015144C
		protected override XslFlags VisitSort(Sort node)
		{
			return (this.ProcessExpr(node.Select) & ~(XslFlags.Current | XslFlags.Position | XslFlags.Last)) | this.ProcessAvt(node.Lang) | this.ProcessAvt(node.DataType) | this.ProcessAvt(node.Order) | this.ProcessAvt(node.CaseOrder);
		}

		// Token: 0x06002C20 RID: 11296 RVA: 0x001526BC File Offset: 0x001512BC
		protected override XslFlags VisitText(Text node)
		{
			return XslFlags.Rtf | this.VisitChildren(node);
		}

		// Token: 0x06002C21 RID: 11297 RVA: 0x001528A0 File Offset: 0x001514A0
		protected override XslFlags VisitUseAttributeSet(XslNode node)
		{
			AttributeSet v;
			if (this._compiler.AttributeSets.TryGetValue(node.Name, out v) && this._currentTemplate != null)
			{
				if (this._forEachDepth == 0)
				{
					this._revCall0Graph.AddEdge(v, this._currentTemplate);
				}
				else
				{
					this._revCall1Graph.AddEdge(v, this._currentTemplate);
				}
			}
			return XslFlags.Rtf | XslFlags.HasCalls;
		}

		// Token: 0x06002C22 RID: 11298 RVA: 0x001526D7 File Offset: 0x001512D7
		protected override XslFlags VisitValueOf(XslNode node)
		{
			return XslFlags.Rtf | this.ProcessExpr(node.Select);
		}

		// Token: 0x06002C23 RID: 11299 RVA: 0x001526D7 File Offset: 0x001512D7
		protected override XslFlags VisitValueOfDoe(XslNode node)
		{
			return XslFlags.Rtf | this.ProcessExpr(node.Select);
		}

		// Token: 0x06002C24 RID: 11300 RVA: 0x00152904 File Offset: 0x00151504
		protected override XslFlags VisitParam(VarPar node)
		{
			Template template = this._currentTemplate as Template;
			if (template != null && template.Match != null)
			{
				node.Flags |= XslFlags.MayBeDefault;
				XslAstAnalyzer.ModeName key = new XslAstAnalyzer.ModeName(template.Mode, node.Name);
				VarPar v;
				if (!this._applyTemplatesParams.TryGetValue(key, out v))
				{
					v = (this._applyTemplatesParams[key] = AstFactory.WithParam(node.Name));
				}
				this._dataFlow.AddEdge(v, node);
			}
			node.DefValueFlags = this.ProcessVarPar(node);
			return node.DefValueFlags & ~(XslFlags.String | XslFlags.Number | XslFlags.Boolean | XslFlags.Node | XslFlags.Nodeset | XslFlags.Rtf);
		}

		// Token: 0x06002C25 RID: 11301 RVA: 0x0015299B File Offset: 0x0015159B
		protected override XslFlags VisitVariable(VarPar node)
		{
			node.Flags = this.ProcessVarPar(node);
			return node.Flags & ~(XslFlags.String | XslFlags.Number | XslFlags.Boolean | XslFlags.Node | XslFlags.Nodeset | XslFlags.Rtf);
		}

		// Token: 0x06002C26 RID: 11302 RVA: 0x0015299B File Offset: 0x0015159B
		protected override XslFlags VisitWithParam(VarPar node)
		{
			node.Flags = this.ProcessVarPar(node);
			return node.Flags & ~(XslFlags.String | XslFlags.Number | XslFlags.Boolean | XslFlags.Node | XslFlags.Nodeset | XslFlags.Rtf);
		}

		// Token: 0x06002C27 RID: 11303 RVA: 0x001529B4 File Offset: 0x001515B4
		private XslFlags ProcessVarPar(VarPar node)
		{
			XslFlags result;
			if (node.Select != null)
			{
				if (node.Content.Count != 0)
				{
					result = (this._xpathAnalyzer.Analyze(node.Select) | this.VisitChildren(node) | XslFlags.TypeFilter);
					this._typeDonor = null;
				}
				else
				{
					result = this._xpathAnalyzer.Analyze(node.Select);
					this._typeDonor = this._xpathAnalyzer.TypeDonor;
					if (this._typeDonor != null && node.NodeType != XslNodeType.WithParam)
					{
						this._dataFlow.AddEdge(this._typeDonor, node);
					}
				}
			}
			else if (node.Content.Count != 0)
			{
				result = (XslFlags.Rtf | this.VisitChildren(node));
				this._typeDonor = null;
			}
			else
			{
				result = XslFlags.String;
				this._typeDonor = null;
			}
			return result;
		}

		// Token: 0x06002C28 RID: 11304 RVA: 0x00152A70 File Offset: 0x00151670
		private XslFlags ProcessExpr(string expr)
		{
			return this._xpathAnalyzer.Analyze(expr) & ~(XslFlags.String | XslFlags.Number | XslFlags.Boolean | XslFlags.Node | XslFlags.Nodeset | XslFlags.Rtf);
		}

		// Token: 0x06002C29 RID: 11305 RVA: 0x00152A81 File Offset: 0x00151681
		private XslFlags ProcessAvt(string avt)
		{
			return this._xpathAnalyzer.AnalyzeAvt(avt) & ~(XslFlags.String | XslFlags.Number | XslFlags.Boolean | XslFlags.Node | XslFlags.Nodeset | XslFlags.Rtf);
		}

		// Token: 0x06002C2A RID: 11306 RVA: 0x00152A92 File Offset: 0x00151692
		private XslFlags ProcessPattern(string pattern)
		{
			return this._xpathAnalyzer.Analyze(pattern) & ~(XslFlags.String | XslFlags.Number | XslFlags.Boolean | XslFlags.Node | XslFlags.Nodeset | XslFlags.Rtf) & ~(XslFlags.Current | XslFlags.Position | XslFlags.Last);
		}

		// Token: 0x06002C2B RID: 11307 RVA: 0x00152AAC File Offset: 0x001516AC
		private void AddApplyTemplatesEdge(QilName mode, ProtoTemplate dependentTemplate)
		{
			List<ProtoTemplate> list;
			if (!this._revApplyTemplatesGraph.TryGetValue(mode, out list))
			{
				list = new List<ProtoTemplate>();
				this._revApplyTemplatesGraph.Add(mode, list);
			}
			else if (list[list.Count - 1] == dependentTemplate)
			{
				return;
			}
			list.Add(dependentTemplate);
		}

		// Token: 0x06002C2C RID: 11308 RVA: 0x00152AF8 File Offset: 0x001516F8
		private void PropagateSideEffectsFlag()
		{
			foreach (ProtoTemplate protoTemplate in this._revCall0Graph.Keys)
			{
				protoTemplate.Flags &= ~XslFlags.Stop;
			}
			foreach (ProtoTemplate protoTemplate2 in this._revCall1Graph.Keys)
			{
				protoTemplate2.Flags &= ~XslFlags.Stop;
			}
			foreach (ProtoTemplate protoTemplate3 in this._revCall0Graph.Keys)
			{
				if ((protoTemplate3.Flags & XslFlags.Stop) == XslFlags.None && (protoTemplate3.Flags & XslFlags.SideEffects) != XslFlags.None)
				{
					this.DepthFirstSearch(protoTemplate3);
				}
			}
			foreach (ProtoTemplate protoTemplate4 in this._revCall1Graph.Keys)
			{
				if ((protoTemplate4.Flags & XslFlags.Stop) == XslFlags.None && (protoTemplate4.Flags & XslFlags.SideEffects) != XslFlags.None)
				{
					this.DepthFirstSearch(protoTemplate4);
				}
			}
		}

		// Token: 0x06002C2D RID: 11309 RVA: 0x00152C80 File Offset: 0x00151880
		private void DepthFirstSearch(ProtoTemplate t)
		{
			t.Flags |= (XslFlags.SideEffects | XslFlags.Stop);
			foreach (ProtoTemplate protoTemplate in this._revCall0Graph.GetAdjList(t))
			{
				if ((protoTemplate.Flags & XslFlags.Stop) == XslFlags.None)
				{
					this.DepthFirstSearch(protoTemplate);
				}
			}
			foreach (ProtoTemplate protoTemplate2 in this._revCall1Graph.GetAdjList(t))
			{
				if ((protoTemplate2.Flags & XslFlags.Stop) == XslFlags.None)
				{
					this.DepthFirstSearch(protoTemplate2);
				}
			}
			Template template = t as Template;
			List<ProtoTemplate> list;
			if (template != null && this._revApplyTemplatesGraph.TryGetValue(template.Mode, out list))
			{
				this._revApplyTemplatesGraph.Remove(template.Mode);
				foreach (ProtoTemplate protoTemplate3 in list)
				{
					if ((protoTemplate3.Flags & XslFlags.Stop) == XslFlags.None)
					{
						this.DepthFirstSearch(protoTemplate3);
					}
				}
			}
		}

		// Token: 0x040018F9 RID: 6393
		private CompilerScopeManager<VarPar> _scope;

		// Token: 0x040018FA RID: 6394
		private Compiler _compiler;

		// Token: 0x040018FB RID: 6395
		private int _forEachDepth;

		// Token: 0x040018FC RID: 6396
		private XslAstAnalyzer.XPathAnalyzer _xpathAnalyzer;

		// Token: 0x040018FD RID: 6397
		private ProtoTemplate _currentTemplate;

		// Token: 0x040018FE RID: 6398
		private VarPar _typeDonor;

		// Token: 0x040018FF RID: 6399
		private XslAstAnalyzer.Graph<ProtoTemplate> _revCall0Graph = new XslAstAnalyzer.Graph<ProtoTemplate>();

		// Token: 0x04001900 RID: 6400
		private XslAstAnalyzer.Graph<ProtoTemplate> _revCall1Graph = new XslAstAnalyzer.Graph<ProtoTemplate>();

		// Token: 0x04001901 RID: 6401
		private Dictionary<Template, Stylesheet> _fwdApplyImportsGraph = new Dictionary<Template, Stylesheet>();

		// Token: 0x04001902 RID: 6402
		private Dictionary<QilName, List<ProtoTemplate>> _revApplyTemplatesGraph = new Dictionary<QilName, List<ProtoTemplate>>();

		// Token: 0x04001903 RID: 6403
		private XslAstAnalyzer.Graph<VarPar> _dataFlow = new XslAstAnalyzer.Graph<VarPar>();

		// Token: 0x04001904 RID: 6404
		private readonly Dictionary<XslAstAnalyzer.ModeName, VarPar> _applyTemplatesParams = new Dictionary<XslAstAnalyzer.ModeName, VarPar>();

		// Token: 0x02000441 RID: 1089
		internal class Graph<V> : Dictionary<V, List<V>> where V : XslNode
		{
			// Token: 0x06002C2F RID: 11311 RVA: 0x00152E24 File Offset: 0x00151A24
			public IEnumerable<V> GetAdjList(V v)
			{
				List<V> list;
				if (base.TryGetValue(v, out list) && list != null)
				{
					return list;
				}
				return XslAstAnalyzer.Graph<V>.s_empty;
			}

			// Token: 0x06002C30 RID: 11312 RVA: 0x00152E48 File Offset: 0x00151A48
			public void AddEdge(V v1, V v2)
			{
				if (v1 == v2)
				{
					return;
				}
				List<V> list;
				if (!base.TryGetValue(v1, out list) || list == null)
				{
					list = (base[v1] = new List<V>());
				}
				list.Add(v2);
				if (!base.TryGetValue(v2, out list))
				{
					base[v2] = null;
				}
			}

			// Token: 0x06002C31 RID: 11313 RVA: 0x00152E9C File Offset: 0x00151A9C
			public void PropagateFlag(XslFlags flag)
			{
				foreach (V v in base.Keys)
				{
					v.Flags &= ~XslFlags.Stop;
				}
				foreach (V v2 in base.Keys)
				{
					if ((v2.Flags & XslFlags.Stop) == XslFlags.None && (v2.Flags & flag) != XslFlags.None)
					{
						this.DepthFirstSearch(v2, flag);
					}
				}
			}

			// Token: 0x06002C32 RID: 11314 RVA: 0x00152F64 File Offset: 0x00151B64
			private void DepthFirstSearch(V v, XslFlags flag)
			{
				v.Flags |= (flag | XslFlags.Stop);
				foreach (V v2 in this.GetAdjList(v))
				{
					if ((v2.Flags & XslFlags.Stop) == XslFlags.None)
					{
						this.DepthFirstSearch(v2, flag);
					}
				}
			}

			// Token: 0x04001905 RID: 6405
			private static readonly IList<V> s_empty = new List<V>().AsReadOnly();
		}

		// Token: 0x02000442 RID: 1090
		internal struct ModeName
		{
			// Token: 0x06002C35 RID: 11317 RVA: 0x00152FF9 File Offset: 0x00151BF9
			public ModeName(QilName mode, QilName name)
			{
				this.Mode = mode;
				this.Name = name;
			}

			// Token: 0x06002C36 RID: 11318 RVA: 0x00153009 File Offset: 0x00151C09
			public override int GetHashCode()
			{
				return this.Mode.GetHashCode() ^ this.Name.GetHashCode();
			}

			// Token: 0x04001906 RID: 6406
			public QilName Mode;

			// Token: 0x04001907 RID: 6407
			public QilName Name;
		}

		// Token: 0x02000443 RID: 1091
		internal readonly struct NullErrorHelper : IErrorHelper
		{
			// Token: 0x06002C37 RID: 11319 RVA: 0x00070D8A File Offset: 0x0006F98A
			public void ReportError(string res, params string[] args)
			{
			}
		}

		// Token: 0x02000444 RID: 1092
		internal class XPathAnalyzer : IXPathBuilder<XslFlags>
		{
			// Token: 0x17000C7C RID: 3196
			// (get) Token: 0x06002C38 RID: 11320 RVA: 0x00153022 File Offset: 0x00151C22
			public VarPar TypeDonor
			{
				get
				{
					return this._typeDonor;
				}
			}

			// Token: 0x06002C39 RID: 11321 RVA: 0x0015302A File Offset: 0x00151C2A
			public XPathAnalyzer(Compiler compiler, CompilerScopeManager<VarPar> scope)
			{
				this._compiler = compiler;
				this._scope = scope;
			}

			// Token: 0x06002C3A RID: 11322 RVA: 0x0015304C File Offset: 0x00151C4C
			public XslFlags Analyze(string xpathExpr)
			{
				this._typeDonor = null;
				if (xpathExpr == null)
				{
					return XslFlags.None;
				}
				XslFlags result;
				try
				{
					this._xsltCurrentNeeded = false;
					XPathScanner scanner = new XPathScanner(xpathExpr);
					XslFlags xslFlags = this._xpathParser.Parse(scanner, this, LexKind.Eof);
					if (this._xsltCurrentNeeded)
					{
						xslFlags |= XslFlags.Current;
					}
					result = xslFlags;
				}
				catch (XslLoadException)
				{
					result = (XslFlags.String | XslFlags.Number | XslFlags.Boolean | XslFlags.Node | XslFlags.Nodeset | XslFlags.Rtf | XslFlags.Current | XslFlags.Position | XslFlags.Last);
				}
				return result;
			}

			// Token: 0x06002C3B RID: 11323 RVA: 0x001530B4 File Offset: 0x00151CB4
			public XslFlags AnalyzeAvt(string source)
			{
				this._typeDonor = null;
				if (source == null)
				{
					return XslFlags.None;
				}
				XslFlags result;
				try
				{
					this._xsltCurrentNeeded = false;
					XslFlags xslFlags = XslFlags.None;
					int i = 0;
					while (i < source.Length)
					{
						i = source.IndexOf('{', i);
						if (i == -1)
						{
							break;
						}
						i++;
						if (i < source.Length && source[i] == '{')
						{
							i++;
						}
						else if (i < source.Length)
						{
							XPathScanner xpathScanner = new XPathScanner(source, i);
							xslFlags |= this._xpathParser.Parse(xpathScanner, this, LexKind.RBrace);
							i = xpathScanner.LexStart + 1;
						}
					}
					if (this._xsltCurrentNeeded)
					{
						xslFlags |= XslFlags.Current;
					}
					result = (xslFlags & ~(XslFlags.String | XslFlags.Number | XslFlags.Boolean | XslFlags.Node | XslFlags.Nodeset | XslFlags.Rtf));
				}
				catch (XslLoadException)
				{
					result = XslFlags.FocusFilter;
				}
				return result;
			}

			// Token: 0x06002C3C RID: 11324 RVA: 0x00153170 File Offset: 0x00151D70
			private VarPar ResolveVariable(string prefix, string name)
			{
				string text = this.ResolvePrefix(prefix);
				if (text == null)
				{
					return null;
				}
				return this._scope.LookupVariable(name, text);
			}

			// Token: 0x06002C3D RID: 11325 RVA: 0x00153197 File Offset: 0x00151D97
			private string ResolvePrefix(string prefix)
			{
				if (prefix.Length == 0)
				{
					return string.Empty;
				}
				return this._scope.LookupNamespace(prefix);
			}

			// Token: 0x06002C3E RID: 11326 RVA: 0x00070D8A File Offset: 0x0006F98A
			public virtual void StartBuild()
			{
			}

			// Token: 0x06002C3F RID: 11327 RVA: 0x00071083 File Offset: 0x0006FC83
			public virtual XslFlags EndBuild(XslFlags result)
			{
				return result;
			}

			// Token: 0x06002C40 RID: 11328 RVA: 0x001531B3 File Offset: 0x00151DB3
			public virtual XslFlags String(string value)
			{
				this._typeDonor = null;
				return XslFlags.String;
			}

			// Token: 0x06002C41 RID: 11329 RVA: 0x001531BD File Offset: 0x00151DBD
			public virtual XslFlags Number(double value)
			{
				this._typeDonor = null;
				return XslFlags.Number;
			}

			// Token: 0x06002C42 RID: 11330 RVA: 0x001531C8 File Offset: 0x00151DC8
			public virtual XslFlags Operator(XPathOperator op, XslFlags left, XslFlags right)
			{
				this._typeDonor = null;
				XslFlags xslFlags = (left | right) & ~(XslFlags.String | XslFlags.Number | XslFlags.Boolean | XslFlags.Node | XslFlags.Nodeset | XslFlags.Rtf);
				return xslFlags | XslAstAnalyzer.XPathAnalyzer.s_operatorType[(int)op];
			}

			// Token: 0x06002C43 RID: 11331 RVA: 0x001531EC File Offset: 0x00151DEC
			public virtual XslFlags Axis(XPathAxis xpathAxis, XPathNodeType nodeType, string prefix, string name)
			{
				this._typeDonor = null;
				if (xpathAxis == XPathAxis.Self && nodeType == XPathNodeType.All && prefix == null && name == null)
				{
					return XslFlags.Node | XslFlags.Current;
				}
				return XslFlags.Nodeset | XslFlags.Current;
			}

			// Token: 0x06002C44 RID: 11332 RVA: 0x00153211 File Offset: 0x00151E11
			public virtual XslFlags JoinStep(XslFlags left, XslFlags right)
			{
				this._typeDonor = null;
				return (left & ~(XslFlags.String | XslFlags.Number | XslFlags.Boolean | XslFlags.Node | XslFlags.Nodeset | XslFlags.Rtf)) | XslFlags.Nodeset;
			}

			// Token: 0x06002C45 RID: 11333 RVA: 0x00153221 File Offset: 0x00151E21
			public virtual XslFlags Predicate(XslFlags nodeset, XslFlags predicate, bool isReverseStep)
			{
				this._typeDonor = null;
				return (nodeset & ~(XslFlags.String | XslFlags.Number | XslFlags.Boolean | XslFlags.Node | XslFlags.Nodeset | XslFlags.Rtf)) | XslFlags.Nodeset | (predicate & XslFlags.SideEffects);
			}

			// Token: 0x06002C46 RID: 11334 RVA: 0x00153239 File Offset: 0x00151E39
			public virtual XslFlags Variable(string prefix, string name)
			{
				this._typeDonor = this.ResolveVariable(prefix, name);
				if (this._typeDonor == null)
				{
					return XslFlags.TypeFilter;
				}
				return XslFlags.None;
			}

			// Token: 0x06002C47 RID: 11335 RVA: 0x00153258 File Offset: 0x00151E58
			public virtual XslFlags Function(string prefix, string name, IList<XslFlags> args)
			{
				this._typeDonor = null;
				XslFlags xslFlags = XslFlags.None;
				foreach (XslFlags xslFlags2 in args)
				{
					xslFlags |= xslFlags2;
				}
				XslFlags xslFlags3 = XslFlags.None;
				if (prefix.Length == 0)
				{
					XPathBuilder.FunctionInfo<XPathBuilder.FuncId> functionInfo;
					XPathBuilder.FunctionInfo<QilGenerator.FuncId> functionInfo2;
					if (XPathBuilder.FunctionTable.TryGetValue(name, out functionInfo))
					{
						XPathBuilder.FuncId id = functionInfo.id;
						xslFlags3 = XslAstAnalyzer.XPathAnalyzer.s_XPathFunctionFlags[(int)id];
						if (args.Count == 0 && (id == XPathBuilder.FuncId.LocalName || id == XPathBuilder.FuncId.NamespaceUri || id == XPathBuilder.FuncId.Name || id == XPathBuilder.FuncId.String || id == XPathBuilder.FuncId.Number || id == XPathBuilder.FuncId.StringLength || id == XPathBuilder.FuncId.Normalize))
						{
							xslFlags3 |= XslFlags.Current;
						}
					}
					else if (QilGenerator.FunctionTable.TryGetValue(name, out functionInfo2))
					{
						QilGenerator.FuncId id2 = functionInfo2.id;
						xslFlags3 = XslAstAnalyzer.XPathAnalyzer.s_xsltFunctionFlags[(int)id2];
						if (id2 == QilGenerator.FuncId.Current)
						{
							this._xsltCurrentNeeded = true;
						}
						else if (id2 == QilGenerator.FuncId.GenerateId && args.Count == 0)
						{
							xslFlags3 |= XslFlags.Current;
						}
					}
				}
				else
				{
					string text = this.ResolvePrefix(prefix);
					if (text == "urn:schemas-microsoft-com:xslt")
					{
						uint num = <PrivateImplementationDetails>.ComputeStringHash(name);
						if (num <= 1033099933U)
						{
							if (num <= 467038368U)
							{
								if (num != 325300801U)
								{
									if (num == 467038368U)
									{
										if (name == "number")
										{
											xslFlags3 = XslFlags.Number;
										}
									}
								}
								else if (name == "format-date")
								{
									xslFlags3 = XslFlags.String;
								}
							}
							else if (num != 999037500U)
							{
								if (num == 1033099933U)
								{
									if (name == "utc")
									{
										xslFlags3 = XslFlags.String;
									}
								}
							}
							else if (name == "local-name")
							{
								xslFlags3 = XslFlags.String;
							}
						}
						else if (num <= 2518485839U)
						{
							if (num != 2056321742U)
							{
								if (num == 2518485839U)
								{
									if (name == "namespace-uri")
									{
										xslFlags3 = (XslFlags.String | XslFlags.Current);
									}
								}
							}
							else if (name == "string-compare")
							{
								xslFlags3 = XslFlags.Number;
							}
						}
						else if (num != 3208980016U)
						{
							if (num == 3804234668U)
							{
								if (name == "format-time")
								{
									xslFlags3 = XslFlags.String;
								}
							}
						}
						else if (name == "node-set")
						{
							xslFlags3 = XslFlags.Nodeset;
						}
					}
					else if (text == "http://exslt.org/common")
					{
						if (!(name == "node-set"))
						{
							if (name == "object-type")
							{
								xslFlags3 = XslFlags.String;
							}
						}
						else
						{
							xslFlags3 = XslFlags.Nodeset;
						}
					}
					if (xslFlags3 == XslFlags.None)
					{
						xslFlags3 = XslFlags.TypeFilter;
						if (this._compiler.Settings.EnableScript && text != null)
						{
							XmlExtensionFunction xmlExtensionFunction = this._compiler.Scripts.ResolveFunction(name, text, args.Count, default(XslAstAnalyzer.NullErrorHelper));
							if (xmlExtensionFunction != null)
							{
								XmlQueryType xmlReturnType = xmlExtensionFunction.XmlReturnType;
								if (xmlReturnType == XmlQueryTypeFactory.StringX)
								{
									xslFlags3 = XslFlags.String;
								}
								else if (xmlReturnType == XmlQueryTypeFactory.DoubleX)
								{
									xslFlags3 = XslFlags.Number;
								}
								else if (xmlReturnType == XmlQueryTypeFactory.BooleanX)
								{
									xslFlags3 = XslFlags.Boolean;
								}
								else if (xmlReturnType == XmlQueryTypeFactory.NodeNotRtf)
								{
									xslFlags3 = XslFlags.Node;
								}
								else if (xmlReturnType == XmlQueryTypeFactory.NodeSDod)
								{
									xslFlags3 = XslFlags.Nodeset;
								}
								else if (xmlReturnType == XmlQueryTypeFactory.ItemS)
								{
									xslFlags3 = XslFlags.TypeFilter;
								}
								else if (xmlReturnType == XmlQueryTypeFactory.Empty)
								{
									xslFlags3 = XslFlags.Nodeset;
								}
							}
						}
						xslFlags3 |= XslFlags.SideEffects;
					}
				}
				return (xslFlags & ~(XslFlags.String | XslFlags.Number | XslFlags.Boolean | XslFlags.Node | XslFlags.Nodeset | XslFlags.Rtf)) | xslFlags3;
			}

			// Token: 0x04001908 RID: 6408
			private readonly XPathParser<XslFlags> _xpathParser = new XPathParser<XslFlags>();

			// Token: 0x04001909 RID: 6409
			private readonly CompilerScopeManager<VarPar> _scope;

			// Token: 0x0400190A RID: 6410
			private readonly Compiler _compiler;

			// Token: 0x0400190B RID: 6411
			private bool _xsltCurrentNeeded;

			// Token: 0x0400190C RID: 6412
			private VarPar _typeDonor;

			// Token: 0x0400190D RID: 6413
			private static readonly XslFlags[] s_operatorType = new XslFlags[]
			{
				XslFlags.TypeFilter,
				XslFlags.Boolean,
				XslFlags.Boolean,
				XslFlags.Boolean,
				XslFlags.Boolean,
				XslFlags.Boolean,
				XslFlags.Boolean,
				XslFlags.Boolean,
				XslFlags.Boolean,
				XslFlags.Number,
				XslFlags.Number,
				XslFlags.Number,
				XslFlags.Number,
				XslFlags.Number,
				XslFlags.Number,
				XslFlags.Nodeset
			};

			// Token: 0x0400190E RID: 6414
			private static readonly XslFlags[] s_XPathFunctionFlags = new XslFlags[]
			{
				XslFlags.Number | XslFlags.Last,
				XslFlags.Number | XslFlags.Position,
				XslFlags.Number,
				XslFlags.String,
				XslFlags.String,
				XslFlags.String,
				XslFlags.String,
				XslFlags.Number,
				XslFlags.Boolean,
				XslFlags.Boolean,
				XslFlags.Boolean,
				XslFlags.Boolean,
				XslFlags.Nodeset | XslFlags.Current,
				XslFlags.String,
				XslFlags.Boolean,
				XslFlags.Boolean,
				XslFlags.String,
				XslFlags.String,
				XslFlags.String,
				XslFlags.Number,
				XslFlags.String,
				XslFlags.String,
				XslFlags.Boolean | XslFlags.Current,
				XslFlags.Number,
				XslFlags.Number,
				XslFlags.Number,
				XslFlags.Number
			};

			// Token: 0x0400190F RID: 6415
			private static readonly XslFlags[] s_xsltFunctionFlags = new XslFlags[]
			{
				XslFlags.Node,
				XslFlags.Nodeset,
				XslFlags.Nodeset | XslFlags.Current,
				XslFlags.String,
				XslFlags.String,
				XslFlags.String,
				XslFlags.String | XslFlags.Number,
				XslFlags.Boolean,
				XslFlags.Boolean
			};
		}
	}
}
