using System;
using System.Xml.XPath;
using MS.Internal.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000495 RID: 1173
	internal class TemplateAction : TemplateBaseAction
	{
		// Token: 0x17000D22 RID: 3362
		// (get) Token: 0x0600300E RID: 12302 RVA: 0x00166C9B File Offset: 0x0016589B
		internal int MatchKey
		{
			get
			{
				return this._matchKey;
			}
		}

		// Token: 0x17000D23 RID: 3363
		// (get) Token: 0x0600300F RID: 12303 RVA: 0x00166CA3 File Offset: 0x001658A3
		internal XmlQualifiedName Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000D24 RID: 3364
		// (get) Token: 0x06003010 RID: 12304 RVA: 0x00166CAB File Offset: 0x001658AB
		internal double Priority
		{
			get
			{
				return this._priority;
			}
		}

		// Token: 0x17000D25 RID: 3365
		// (get) Token: 0x06003011 RID: 12305 RVA: 0x00166CB3 File Offset: 0x001658B3
		internal XmlQualifiedName Mode
		{
			get
			{
				return this._mode;
			}
		}

		// Token: 0x17000D26 RID: 3366
		// (get) Token: 0x06003012 RID: 12306 RVA: 0x00166CBB File Offset: 0x001658BB
		// (set) Token: 0x06003013 RID: 12307 RVA: 0x00166CC3 File Offset: 0x001658C3
		internal int TemplateId
		{
			get
			{
				return this._templateId;
			}
			set
			{
				this._templateId = value;
			}
		}

		// Token: 0x06003014 RID: 12308 RVA: 0x00166CCC File Offset: 0x001658CC
		internal override void Compile(Compiler compiler)
		{
			base.CompileAttributes(compiler);
			if (this._matchKey == -1)
			{
				if (this._name == null)
				{
					throw XsltException.Create(SR.Xslt_TemplateNoAttrib, Array.Empty<string>());
				}
				if (this._mode != null)
				{
					throw XsltException.Create(SR.Xslt_InvalidModeAttribute, Array.Empty<string>());
				}
			}
			compiler.BeginTemplate(this);
			if (compiler.Recurse())
			{
				this.CompileParameters(compiler);
				base.CompileTemplate(compiler);
				compiler.ToParent();
			}
			compiler.EndTemplate();
			this.AnalyzePriority(compiler);
		}

		// Token: 0x06003015 RID: 12309 RVA: 0x00166D56 File Offset: 0x00165956
		internal virtual void CompileSingle(Compiler compiler)
		{
			this._matchKey = compiler.AddQuery("/", false, true, true);
			this._priority = 0.5;
			base.CompileOnceTemplate(compiler);
		}

		// Token: 0x06003016 RID: 12310 RVA: 0x00166D84 File Offset: 0x00165984
		internal override bool CompileAttribute(Compiler compiler)
		{
			string localName = compiler.Input.LocalName;
			string value = compiler.Input.Value;
			if (Ref.Equal(localName, compiler.Atoms.Match))
			{
				this._matchKey = compiler.AddQuery(value, false, true, true);
			}
			else if (Ref.Equal(localName, compiler.Atoms.Name))
			{
				this._name = compiler.CreateXPathQName(value);
			}
			else if (Ref.Equal(localName, compiler.Atoms.Priority))
			{
				this._priority = XmlConvert.ToXPathDouble(value);
				if (double.IsNaN(this._priority) && !compiler.ForwardCompatibility)
				{
					throw XsltException.Create(SR.Xslt_InvalidAttrValue, new string[]
					{
						"priority",
						value
					});
				}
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

		// Token: 0x06003017 RID: 12311 RVA: 0x00166E90 File Offset: 0x00165A90
		private void AnalyzePriority(Compiler compiler)
		{
			if (!double.IsNaN(this._priority) || this._matchKey == -1)
			{
				return;
			}
			TheQuery theQuery = compiler.QueryStore[this.MatchKey];
			CompiledXpathExpr compiledQuery = theQuery.CompiledQuery;
			Query query = compiledQuery.QueryTree;
			UnionExpr unionExpr;
			while ((unionExpr = (query as UnionExpr)) != null)
			{
				TemplateAction templateAction = this.CloneWithoutName();
				compiler.QueryStore.Add(new TheQuery(new CompiledXpathExpr(unionExpr.qy2, compiledQuery.Expression, false), theQuery._ScopeManager));
				templateAction._matchKey = compiler.QueryStore.Count - 1;
				templateAction._priority = unionExpr.qy2.XsltDefaultPriority;
				compiler.AddTemplate(templateAction);
				query = unionExpr.qy1;
			}
			if (compiledQuery.QueryTree != query)
			{
				compiler.QueryStore[this.MatchKey] = new TheQuery(new CompiledXpathExpr(query, compiledQuery.Expression, false), theQuery._ScopeManager);
			}
			this._priority = query.XsltDefaultPriority;
		}

		// Token: 0x06003018 RID: 12312 RVA: 0x00166F84 File Offset: 0x00165B84
		protected void CompileParameters(Compiler compiler)
		{
			NavigatorInput input = compiler.Input;
			for (;;)
			{
				switch (input.NodeType)
				{
				case XPathNodeType.Element:
					if (!Ref.Equal(input.NamespaceURI, input.Atoms.UriXsl) || !Ref.Equal(input.LocalName, input.Atoms.Param))
					{
						return;
					}
					compiler.PushNamespaceScope();
					base.AddAction(compiler.CreateVariableAction(VariableType.LocalParameter));
					compiler.PopScope();
					break;
				case XPathNodeType.Text:
					return;
				case XPathNodeType.SignificantWhitespace:
					base.AddEvent(compiler.CreateTextEvent());
					break;
				}
				if (!input.Advance())
				{
					return;
				}
			}
		}

		// Token: 0x06003019 RID: 12313 RVA: 0x00167024 File Offset: 0x00165C24
		private TemplateAction CloneWithoutName()
		{
			return new TemplateAction
			{
				containedActions = this.containedActions,
				_mode = this._mode,
				variableCount = this.variableCount,
				_replaceNSAliasesDone = true
			};
		}

		// Token: 0x0600301A RID: 12314 RVA: 0x00167063 File Offset: 0x00165C63
		internal override void ReplaceNamespaceAlias(Compiler compiler)
		{
			if (!this._replaceNSAliasesDone)
			{
				base.ReplaceNamespaceAlias(compiler);
				this._replaceNSAliasesDone = true;
			}
		}

		// Token: 0x0600301B RID: 12315 RVA: 0x0016707C File Offset: 0x00165C7C
		internal override void Execute(Processor processor, ActionFrame frame)
		{
			int state = frame.State;
			if (state != 0)
			{
				if (state != 1)
				{
					return;
				}
				frame.Finished();
				return;
			}
			else
			{
				if (this.variableCount > 0)
				{
					frame.AllocateVariables(this.variableCount);
				}
				if (this.containedActions != null && this.containedActions.Count > 0)
				{
					processor.PushActionFrame(frame);
					frame.State = 1;
					return;
				}
				frame.Finished();
				return;
			}
		}

		// Token: 0x04001AB2 RID: 6834
		private int _matchKey = -1;

		// Token: 0x04001AB3 RID: 6835
		private XmlQualifiedName _name;

		// Token: 0x04001AB4 RID: 6836
		private double _priority = double.NaN;

		// Token: 0x04001AB5 RID: 6837
		private XmlQualifiedName _mode;

		// Token: 0x04001AB6 RID: 6838
		private int _templateId;

		// Token: 0x04001AB7 RID: 6839
		private bool _replaceNSAliasesDone;
	}
}
