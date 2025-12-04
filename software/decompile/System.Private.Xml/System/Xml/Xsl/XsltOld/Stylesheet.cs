using System;
using System.Collections;
using System.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000493 RID: 1171
	internal class Stylesheet
	{
		// Token: 0x17000D1B RID: 3355
		// (get) Token: 0x06002FF8 RID: 12280 RVA: 0x001665E0 File Offset: 0x001651E0
		internal bool Whitespace
		{
			get
			{
				return this._whitespace;
			}
		}

		// Token: 0x17000D1C RID: 3356
		// (get) Token: 0x06002FF9 RID: 12281 RVA: 0x001665E8 File Offset: 0x001651E8
		internal ArrayList Imports
		{
			get
			{
				return this._imports;
			}
		}

		// Token: 0x17000D1D RID: 3357
		// (get) Token: 0x06002FFA RID: 12282 RVA: 0x001665F0 File Offset: 0x001651F0
		internal Hashtable AttributeSetTable
		{
			get
			{
				return this._attributeSetTable;
			}
		}

		// Token: 0x06002FFB RID: 12283 RVA: 0x001665F8 File Offset: 0x001651F8
		internal void AddSpace(Compiler compiler, string query, double Priority, bool PreserveSpace)
		{
			Stylesheet.WhitespaceElement whitespaceElement;
			if (this._queryKeyTable != null)
			{
				if (this._queryKeyTable.Contains(query))
				{
					whitespaceElement = (Stylesheet.WhitespaceElement)this._queryKeyTable[query];
					whitespaceElement.ReplaceValue(PreserveSpace);
					return;
				}
			}
			else
			{
				this._queryKeyTable = new Hashtable();
				this._whitespaceList = new ArrayList();
			}
			int key = compiler.AddQuery(query);
			whitespaceElement = new Stylesheet.WhitespaceElement(key, Priority, PreserveSpace);
			this._queryKeyTable[query] = whitespaceElement;
			this._whitespaceList.Add(whitespaceElement);
		}

		// Token: 0x06002FFC RID: 12284 RVA: 0x00166678 File Offset: 0x00165278
		internal void SortWhiteSpace()
		{
			if (this._queryKeyTable != null)
			{
				for (int i = 0; i < this._whitespaceList.Count; i++)
				{
					for (int j = this._whitespaceList.Count - 1; j > i; j--)
					{
						Stylesheet.WhitespaceElement whitespaceElement = (Stylesheet.WhitespaceElement)this._whitespaceList[j - 1];
						Stylesheet.WhitespaceElement whitespaceElement2 = (Stylesheet.WhitespaceElement)this._whitespaceList[j];
						if (whitespaceElement2.Priority < whitespaceElement.Priority)
						{
							this._whitespaceList[j - 1] = whitespaceElement2;
							this._whitespaceList[j] = whitespaceElement;
						}
					}
				}
				this._whitespace = true;
			}
			if (this._imports != null)
			{
				for (int k = this._imports.Count - 1; k >= 0; k--)
				{
					Stylesheet stylesheet = (Stylesheet)this._imports[k];
					if (stylesheet.Whitespace)
					{
						stylesheet.SortWhiteSpace();
						this._whitespace = true;
					}
				}
			}
		}

		// Token: 0x06002FFD RID: 12285 RVA: 0x00166764 File Offset: 0x00165364
		internal bool PreserveWhiteSpace(Processor proc, XPathNavigator node)
		{
			if (this._whitespaceList != null)
			{
				int num = this._whitespaceList.Count - 1;
				while (0 <= num)
				{
					Stylesheet.WhitespaceElement whitespaceElement = (Stylesheet.WhitespaceElement)this._whitespaceList[num];
					if (proc.Matches(node, whitespaceElement.Key))
					{
						return whitespaceElement.PreserveSpace;
					}
					num--;
				}
			}
			if (this._imports != null)
			{
				for (int i = this._imports.Count - 1; i >= 0; i--)
				{
					Stylesheet stylesheet = (Stylesheet)this._imports[i];
					if (!stylesheet.PreserveWhiteSpace(proc, node))
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06002FFE RID: 12286 RVA: 0x001667F8 File Offset: 0x001653F8
		internal void AddAttributeSet(AttributeSetAction attributeSet)
		{
			if (this._attributeSetTable == null)
			{
				this._attributeSetTable = new Hashtable();
			}
			if (!this._attributeSetTable.ContainsKey(attributeSet.Name))
			{
				this._attributeSetTable[attributeSet.Name] = attributeSet;
				return;
			}
			((AttributeSetAction)this._attributeSetTable[attributeSet.Name]).Merge(attributeSet);
		}

		// Token: 0x06002FFF RID: 12287 RVA: 0x0016685C File Offset: 0x0016545C
		internal void AddTemplate(TemplateAction template)
		{
			XmlQualifiedName xmlQualifiedName = template.Mode;
			if (template.Name != null)
			{
				if (this._templateNameTable.ContainsKey(template.Name))
				{
					throw XsltException.Create(SR.Xslt_DupTemplateName, new string[]
					{
						template.Name.ToString()
					});
				}
				this._templateNameTable[template.Name] = template;
			}
			if (template.MatchKey != -1)
			{
				if (this._modeManagers == null)
				{
					this._modeManagers = new Hashtable();
				}
				if (xmlQualifiedName == null)
				{
					xmlQualifiedName = XmlQualifiedName.Empty;
				}
				TemplateManager templateManager = (TemplateManager)this._modeManagers[xmlQualifiedName];
				if (templateManager == null)
				{
					templateManager = new TemplateManager(this, xmlQualifiedName);
					this._modeManagers[xmlQualifiedName] = templateManager;
					if (xmlQualifiedName.IsEmpty)
					{
						this._templates = templateManager;
					}
				}
				int num = this._templateCount + 1;
				this._templateCount = num;
				template.TemplateId = num;
				templateManager.AddTemplate(template);
			}
		}

		// Token: 0x06003000 RID: 12288 RVA: 0x00166948 File Offset: 0x00165548
		internal void ProcessTemplates()
		{
			if (this._modeManagers != null)
			{
				IDictionaryEnumerator enumerator = this._modeManagers.GetEnumerator();
				while (enumerator.MoveNext())
				{
					TemplateManager templateManager = (TemplateManager)enumerator.Value;
					templateManager.ProcessTemplates();
				}
			}
			if (this._imports != null)
			{
				for (int i = this._imports.Count - 1; i >= 0; i--)
				{
					Stylesheet stylesheet = (Stylesheet)this._imports[i];
					stylesheet.ProcessTemplates();
				}
			}
		}

		// Token: 0x06003001 RID: 12289 RVA: 0x001669C0 File Offset: 0x001655C0
		internal void ReplaceNamespaceAlias(Compiler compiler)
		{
			if (this._modeManagers != null)
			{
				IDictionaryEnumerator enumerator = this._modeManagers.GetEnumerator();
				while (enumerator.MoveNext())
				{
					TemplateManager templateManager = (TemplateManager)enumerator.Value;
					if (templateManager.templates != null)
					{
						for (int i = 0; i < templateManager.templates.Count; i++)
						{
							TemplateAction templateAction = (TemplateAction)templateManager.templates[i];
							templateAction.ReplaceNamespaceAlias(compiler);
						}
					}
				}
			}
			if (this._templateNameTable != null)
			{
				IDictionaryEnumerator enumerator2 = this._templateNameTable.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					TemplateAction templateAction2 = (TemplateAction)enumerator2.Value;
					templateAction2.ReplaceNamespaceAlias(compiler);
				}
			}
			if (this._imports != null)
			{
				for (int j = this._imports.Count - 1; j >= 0; j--)
				{
					Stylesheet stylesheet = (Stylesheet)this._imports[j];
					stylesheet.ReplaceNamespaceAlias(compiler);
				}
			}
		}

		// Token: 0x06003002 RID: 12290 RVA: 0x00166AA4 File Offset: 0x001656A4
		internal TemplateAction FindTemplate(Processor processor, XPathNavigator navigator, XmlQualifiedName mode)
		{
			TemplateAction templateAction = null;
			if (this._modeManagers != null)
			{
				TemplateManager templateManager = (TemplateManager)this._modeManagers[mode];
				if (templateManager != null)
				{
					templateAction = templateManager.FindTemplate(processor, navigator);
				}
			}
			if (templateAction == null)
			{
				templateAction = this.FindTemplateImports(processor, navigator, mode);
			}
			return templateAction;
		}

		// Token: 0x06003003 RID: 12291 RVA: 0x00166AE8 File Offset: 0x001656E8
		internal TemplateAction FindTemplateImports(Processor processor, XPathNavigator navigator, XmlQualifiedName mode)
		{
			TemplateAction templateAction = null;
			if (this._imports != null)
			{
				for (int i = this._imports.Count - 1; i >= 0; i--)
				{
					Stylesheet stylesheet = (Stylesheet)this._imports[i];
					templateAction = stylesheet.FindTemplate(processor, navigator, mode);
					if (templateAction != null)
					{
						return templateAction;
					}
				}
			}
			return templateAction;
		}

		// Token: 0x06003004 RID: 12292 RVA: 0x00166B3C File Offset: 0x0016573C
		internal TemplateAction FindTemplate(Processor processor, XPathNavigator navigator)
		{
			TemplateAction templateAction = null;
			if (this._templates != null)
			{
				templateAction = this._templates.FindTemplate(processor, navigator);
			}
			if (templateAction == null)
			{
				templateAction = this.FindTemplateImports(processor, navigator);
			}
			return templateAction;
		}

		// Token: 0x06003005 RID: 12293 RVA: 0x00166B70 File Offset: 0x00165770
		internal TemplateAction FindTemplate(XmlQualifiedName name)
		{
			TemplateAction templateAction = null;
			if (this._templateNameTable != null)
			{
				templateAction = (TemplateAction)this._templateNameTable[name];
			}
			if (templateAction == null && this._imports != null)
			{
				for (int i = this._imports.Count - 1; i >= 0; i--)
				{
					Stylesheet stylesheet = (Stylesheet)this._imports[i];
					templateAction = stylesheet.FindTemplate(name);
					if (templateAction != null)
					{
						return templateAction;
					}
				}
			}
			return templateAction;
		}

		// Token: 0x06003006 RID: 12294 RVA: 0x00166BDC File Offset: 0x001657DC
		internal TemplateAction FindTemplateImports(Processor processor, XPathNavigator navigator)
		{
			TemplateAction templateAction = null;
			if (this._imports != null)
			{
				for (int i = this._imports.Count - 1; i >= 0; i--)
				{
					Stylesheet stylesheet = (Stylesheet)this._imports[i];
					templateAction = stylesheet.FindTemplate(processor, navigator);
					if (templateAction != null)
					{
						return templateAction;
					}
				}
			}
			return templateAction;
		}

		// Token: 0x17000D1E RID: 3358
		// (get) Token: 0x06003007 RID: 12295 RVA: 0x00166C2C File Offset: 0x0016582C
		internal Hashtable ScriptObjectTypes
		{
			get
			{
				return this._scriptObjectTypes;
			}
		}

		// Token: 0x04001AA5 RID: 6821
		private readonly ArrayList _imports = new ArrayList();

		// Token: 0x04001AA6 RID: 6822
		private Hashtable _modeManagers;

		// Token: 0x04001AA7 RID: 6823
		private readonly Hashtable _templateNameTable = new Hashtable();

		// Token: 0x04001AA8 RID: 6824
		private Hashtable _attributeSetTable;

		// Token: 0x04001AA9 RID: 6825
		private int _templateCount;

		// Token: 0x04001AAA RID: 6826
		private Hashtable _queryKeyTable;

		// Token: 0x04001AAB RID: 6827
		private ArrayList _whitespaceList;

		// Token: 0x04001AAC RID: 6828
		private bool _whitespace;

		// Token: 0x04001AAD RID: 6829
		private readonly Hashtable _scriptObjectTypes = new Hashtable();

		// Token: 0x04001AAE RID: 6830
		private TemplateManager _templates;

		// Token: 0x02000494 RID: 1172
		private class WhitespaceElement
		{
			// Token: 0x17000D1F RID: 3359
			// (get) Token: 0x06003009 RID: 12297 RVA: 0x00166C5D File Offset: 0x0016585D
			internal double Priority
			{
				get
				{
					return this._priority;
				}
			}

			// Token: 0x17000D20 RID: 3360
			// (get) Token: 0x0600300A RID: 12298 RVA: 0x00166C65 File Offset: 0x00165865
			internal int Key
			{
				get
				{
					return this._key;
				}
			}

			// Token: 0x17000D21 RID: 3361
			// (get) Token: 0x0600300B RID: 12299 RVA: 0x00166C6D File Offset: 0x0016586D
			internal bool PreserveSpace
			{
				get
				{
					return this._preserveSpace;
				}
			}

			// Token: 0x0600300C RID: 12300 RVA: 0x00166C75 File Offset: 0x00165875
			internal WhitespaceElement(int Key, double priority, bool PreserveSpace)
			{
				this._key = Key;
				this._priority = priority;
				this._preserveSpace = PreserveSpace;
			}

			// Token: 0x0600300D RID: 12301 RVA: 0x00166C92 File Offset: 0x00165892
			internal void ReplaceValue(bool PreserveSpace)
			{
				this._preserveSpace = PreserveSpace;
			}

			// Token: 0x04001AAF RID: 6831
			private readonly int _key;

			// Token: 0x04001AB0 RID: 6832
			private readonly double _priority;

			// Token: 0x04001AB1 RID: 6833
			private bool _preserveSpace;
		}
	}
}
