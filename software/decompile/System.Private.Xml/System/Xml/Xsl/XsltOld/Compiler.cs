using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml.XPath;
using System.Xml.Xsl.Runtime;
using System.Xml.Xsl.Xslt;
using MS.Internal.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000461 RID: 1121
	internal class Compiler
	{
		// Token: 0x17000CA5 RID: 3237
		// (get) Token: 0x06002DA1 RID: 11681 RVA: 0x0015C39A File Offset: 0x0015AF9A
		internal KeywordsTable Atoms
		{
			get
			{
				return this._atoms;
			}
		}

		// Token: 0x17000CA6 RID: 3238
		// (get) Token: 0x06002DA2 RID: 11682 RVA: 0x0015C3A2 File Offset: 0x0015AFA2
		// (set) Token: 0x06002DA3 RID: 11683 RVA: 0x0015C3AA File Offset: 0x0015AFAA
		internal int Stylesheetid
		{
			get
			{
				return this._stylesheetid;
			}
			set
			{
				this._stylesheetid = value;
			}
		}

		// Token: 0x17000CA7 RID: 3239
		// (get) Token: 0x06002DA4 RID: 11684 RVA: 0x0015C3B3 File Offset: 0x0015AFB3
		internal NavigatorInput Document
		{
			get
			{
				return this._input;
			}
		}

		// Token: 0x17000CA8 RID: 3240
		// (get) Token: 0x06002DA5 RID: 11685 RVA: 0x0015C3B3 File Offset: 0x0015AFB3
		internal NavigatorInput Input
		{
			get
			{
				return this._input;
			}
		}

		// Token: 0x06002DA6 RID: 11686 RVA: 0x0015C3BB File Offset: 0x0015AFBB
		internal bool Advance()
		{
			return this.Document.Advance();
		}

		// Token: 0x06002DA7 RID: 11687 RVA: 0x0015C3C8 File Offset: 0x0015AFC8
		internal bool Recurse()
		{
			return this.Document.Recurse();
		}

		// Token: 0x06002DA8 RID: 11688 RVA: 0x0015C3D5 File Offset: 0x0015AFD5
		internal bool ToParent()
		{
			return this.Document.ToParent();
		}

		// Token: 0x17000CA9 RID: 3241
		// (get) Token: 0x06002DA9 RID: 11689 RVA: 0x0015C3E2 File Offset: 0x0015AFE2
		internal Stylesheet CompiledStylesheet
		{
			get
			{
				return this.stylesheet;
			}
		}

		// Token: 0x17000CAA RID: 3242
		// (get) Token: 0x06002DAA RID: 11690 RVA: 0x0015C3EA File Offset: 0x0015AFEA
		// (set) Token: 0x06002DAB RID: 11691 RVA: 0x0015C3F2 File Offset: 0x0015AFF2
		internal RootAction RootAction
		{
			get
			{
				return this._rootAction;
			}
			set
			{
				this._rootAction = value;
				this._currentTemplate = this._rootAction;
			}
		}

		// Token: 0x17000CAB RID: 3243
		// (get) Token: 0x06002DAC RID: 11692 RVA: 0x0015C407 File Offset: 0x0015B007
		internal List<TheQuery> QueryStore
		{
			get
			{
				return this._queryStore;
			}
		}

		// Token: 0x06002DAD RID: 11693 RVA: 0x0015C40F File Offset: 0x0015B00F
		internal string GetUnicRtfId()
		{
			this._rtfCount++;
			return this._rtfCount.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06002DAE RID: 11694 RVA: 0x0015C430 File Offset: 0x0015B030
		internal void Compile(NavigatorInput input, XmlResolver xmlResolver)
		{
			this._xmlResolver = xmlResolver;
			this.PushInputDocument(input);
			this._rootScope = this._scopeManager.PushScope();
			this._queryStore = new List<TheQuery>();
			try
			{
				this.rootStylesheet = new Stylesheet();
				this.PushStylesheet(this.rootStylesheet);
				try
				{
					this.CreateRootAction();
				}
				catch (XsltCompileException)
				{
					throw;
				}
				catch (Exception inner)
				{
					throw new XsltCompileException(inner, this.Input.BaseURI, this.Input.LineNumber, this.Input.LinePosition);
				}
				this.stylesheet.ProcessTemplates();
				this._rootAction.PorcessAttributeSets(this.rootStylesheet);
				this.stylesheet.SortWhiteSpace();
				if (this._globalNamespaceAliasTable != null)
				{
					this.stylesheet.ReplaceNamespaceAlias(this);
					this._rootAction.ReplaceNamespaceAlias(this);
				}
			}
			finally
			{
				this.PopInputDocument();
			}
		}

		// Token: 0x17000CAC RID: 3244
		// (get) Token: 0x06002DAF RID: 11695 RVA: 0x0015C52C File Offset: 0x0015B12C
		// (set) Token: 0x06002DB0 RID: 11696 RVA: 0x0015C53E File Offset: 0x0015B13E
		internal bool ForwardCompatibility
		{
			get
			{
				return this._scopeManager.CurrentScope.ForwardCompatibility;
			}
			set
			{
				this._scopeManager.CurrentScope.ForwardCompatibility = value;
			}
		}

		// Token: 0x17000CAD RID: 3245
		// (get) Token: 0x06002DB1 RID: 11697 RVA: 0x0015C551 File Offset: 0x0015B151
		// (set) Token: 0x06002DB2 RID: 11698 RVA: 0x0015C563 File Offset: 0x0015B163
		internal bool CanHaveApplyImports
		{
			get
			{
				return this._scopeManager.CurrentScope.CanHaveApplyImports;
			}
			set
			{
				this._scopeManager.CurrentScope.CanHaveApplyImports = value;
			}
		}

		// Token: 0x06002DB3 RID: 11699 RVA: 0x0015C578 File Offset: 0x0015B178
		internal void InsertExtensionNamespace(string value)
		{
			string[] array = this.ResolvePrefixes(value);
			if (array != null)
			{
				this._scopeManager.InsertExtensionNamespaces(array);
			}
		}

		// Token: 0x06002DB4 RID: 11700 RVA: 0x0015C59C File Offset: 0x0015B19C
		internal void InsertExcludedNamespace(string value)
		{
			string[] array = this.ResolvePrefixes(value);
			if (array != null)
			{
				this._scopeManager.InsertExcludedNamespaces(array);
			}
		}

		// Token: 0x06002DB5 RID: 11701 RVA: 0x0015C5C0 File Offset: 0x0015B1C0
		internal void InsertExtensionNamespace()
		{
			this.InsertExtensionNamespace(this.Input.Navigator.GetAttribute(this.Input.Atoms.ExtensionElementPrefixes, this.Input.Atoms.UriXsl));
		}

		// Token: 0x06002DB6 RID: 11702 RVA: 0x0015C5F8 File Offset: 0x0015B1F8
		internal void InsertExcludedNamespace()
		{
			this.InsertExcludedNamespace(this.Input.Navigator.GetAttribute(this.Input.Atoms.ExcludeResultPrefixes, this.Input.Atoms.UriXsl));
		}

		// Token: 0x06002DB7 RID: 11703 RVA: 0x0015C630 File Offset: 0x0015B230
		internal bool IsExtensionNamespace(string nspace)
		{
			return this._scopeManager.IsExtensionNamespace(nspace);
		}

		// Token: 0x06002DB8 RID: 11704 RVA: 0x0015C63E File Offset: 0x0015B23E
		internal bool IsExcludedNamespace(string nspace)
		{
			return this._scopeManager.IsExcludedNamespace(nspace);
		}

		// Token: 0x06002DB9 RID: 11705 RVA: 0x0015C64C File Offset: 0x0015B24C
		internal void PushLiteralScope()
		{
			this.PushNamespaceScope();
			string attribute = this.Input.Navigator.GetAttribute(this.Atoms.Version, this.Atoms.UriXsl);
			if (attribute.Length != 0)
			{
				this.ForwardCompatibility = (attribute != "1.0");
			}
		}

		// Token: 0x06002DBA RID: 11706 RVA: 0x0015C6A0 File Offset: 0x0015B2A0
		internal void PushNamespaceScope()
		{
			this._scopeManager.PushScope();
			NavigatorInput input = this.Input;
			if (input.MoveToFirstNamespace())
			{
				do
				{
					this._scopeManager.PushNamespace(input.LocalName, input.Value);
				}
				while (input.MoveToNextNamespace());
				input.ToParent();
			}
		}

		// Token: 0x06002DBB RID: 11707 RVA: 0x0015C6EE File Offset: 0x0015B2EE
		internal virtual void PopScope()
		{
			this._currentTemplate.ReleaseVariableSlots(this._scopeManager.CurrentScope.GetVeriablesCount());
			this._scopeManager.PopScope();
		}

		// Token: 0x06002DBC RID: 11708 RVA: 0x0015C716 File Offset: 0x0015B316
		internal InputScopeManager CloneScopeManager()
		{
			return this._scopeManager.Clone();
		}

		// Token: 0x06002DBD RID: 11709 RVA: 0x0015C724 File Offset: 0x0015B324
		internal int InsertVariable(VariableAction variable)
		{
			InputScope inputScope;
			if (variable.IsGlobal)
			{
				inputScope = this._rootScope;
			}
			else
			{
				inputScope = this._scopeManager.VariableScope;
			}
			VariableAction variableAction = inputScope.ResolveVariable(variable.Name);
			if (variableAction != null)
			{
				if (!variableAction.IsGlobal)
				{
					throw XsltException.Create(SR.Xslt_DupVarName, new string[]
					{
						variable.NameStr
					});
				}
				if (variable.IsGlobal)
				{
					if (variable.Stylesheetid == variableAction.Stylesheetid)
					{
						throw XsltException.Create(SR.Xslt_DupVarName, new string[]
						{
							variable.NameStr
						});
					}
					if (variable.Stylesheetid < variableAction.Stylesheetid)
					{
						inputScope.InsertVariable(variable);
						return variableAction.VarKey;
					}
					return -1;
				}
			}
			inputScope.InsertVariable(variable);
			return this._currentTemplate.AllocateVariableSlot();
		}

		// Token: 0x06002DBE RID: 11710 RVA: 0x0015C7E0 File Offset: 0x0015B3E0
		internal void AddNamespaceAlias(string StylesheetURI, NamespaceInfo AliasInfo)
		{
			if (this._globalNamespaceAliasTable == null)
			{
				this._globalNamespaceAliasTable = new Hashtable();
			}
			NamespaceInfo namespaceInfo = this._globalNamespaceAliasTable[StylesheetURI] as NamespaceInfo;
			if (namespaceInfo == null || AliasInfo.stylesheetId <= namespaceInfo.stylesheetId)
			{
				this._globalNamespaceAliasTable[StylesheetURI] = AliasInfo;
			}
		}

		// Token: 0x06002DBF RID: 11711 RVA: 0x0015C830 File Offset: 0x0015B430
		internal bool IsNamespaceAlias(string StylesheetURI)
		{
			return this._globalNamespaceAliasTable != null && this._globalNamespaceAliasTable.Contains(StylesheetURI);
		}

		// Token: 0x06002DC0 RID: 11712 RVA: 0x0015C848 File Offset: 0x0015B448
		internal NamespaceInfo FindNamespaceAlias(string StylesheetURI)
		{
			if (this._globalNamespaceAliasTable != null)
			{
				return (NamespaceInfo)this._globalNamespaceAliasTable[StylesheetURI];
			}
			return null;
		}

		// Token: 0x06002DC1 RID: 11713 RVA: 0x0015C865 File Offset: 0x0015B465
		internal string ResolveXmlNamespace(string prefix)
		{
			return this._scopeManager.ResolveXmlNamespace(prefix);
		}

		// Token: 0x06002DC2 RID: 11714 RVA: 0x0015C873 File Offset: 0x0015B473
		internal string ResolveXPathNamespace(string prefix)
		{
			return this._scopeManager.ResolveXPathNamespace(prefix);
		}

		// Token: 0x17000CAE RID: 3246
		// (get) Token: 0x06002DC3 RID: 11715 RVA: 0x0015C881 File Offset: 0x0015B481
		internal string DefaultNamespace
		{
			get
			{
				return this._scopeManager.DefaultNamespace;
			}
		}

		// Token: 0x06002DC4 RID: 11716 RVA: 0x0015C88E File Offset: 0x0015B48E
		internal void InsertKey(XmlQualifiedName name, int MatchKey, int UseKey)
		{
			this._rootAction.InsertKey(name, MatchKey, UseKey);
		}

		// Token: 0x06002DC5 RID: 11717 RVA: 0x0015C89E File Offset: 0x0015B49E
		internal void AddDecimalFormat(XmlQualifiedName name, DecimalFormat formatinfo)
		{
			this._rootAction.AddDecimalFormat(name, formatinfo);
		}

		// Token: 0x06002DC6 RID: 11718 RVA: 0x0015C8B0 File Offset: 0x0015B4B0
		private string[] ResolvePrefixes(string tokens)
		{
			if (tokens == null || tokens.Length == 0)
			{
				return null;
			}
			string[] array = XmlConvert.SplitString(tokens);
			try
			{
				for (int i = 0; i < array.Length; i++)
				{
					string text = array[i];
					array[i] = this._scopeManager.ResolveXmlNamespace((text == "#default") ? string.Empty : text);
				}
			}
			catch (XsltException)
			{
				if (!this.ForwardCompatibility)
				{
					throw;
				}
				return null;
			}
			return array;
		}

		// Token: 0x06002DC7 RID: 11719 RVA: 0x0015C92C File Offset: 0x0015B52C
		internal bool GetYesNo(string value)
		{
			if (value == "yes")
			{
				return true;
			}
			if (value == "no")
			{
				return false;
			}
			throw XsltException.Create(SR.Xslt_InvalidAttrValue, new string[]
			{
				this.Input.LocalName,
				value
			});
		}

		// Token: 0x06002DC8 RID: 11720 RVA: 0x0015C97C File Offset: 0x0015B57C
		internal string GetSingleAttribute(string attributeAtom)
		{
			NavigatorInput input = this.Input;
			string localName = input.LocalName;
			string text = null;
			if (input.MoveToFirstAttribute())
			{
				string localName2;
				for (;;)
				{
					string namespaceURI = input.NamespaceURI;
					localName2 = input.LocalName;
					if (namespaceURI.Length == 0)
					{
						if (Ref.Equal(localName2, attributeAtom))
						{
							text = input.Value;
						}
						else if (!this.ForwardCompatibility)
						{
							break;
						}
					}
					if (!input.MoveToNextAttribute())
					{
						goto Block_4;
					}
				}
				throw XsltException.Create(SR.Xslt_InvalidAttribute, new string[]
				{
					localName2,
					localName
				});
				Block_4:
				input.ToParent();
			}
			if (text == null)
			{
				throw XsltException.Create(SR.Xslt_MissingAttribute, new string[]
				{
					attributeAtom
				});
			}
			return text;
		}

		// Token: 0x06002DC9 RID: 11721 RVA: 0x0015CA18 File Offset: 0x0015B618
		internal XmlQualifiedName CreateXPathQName(string qname)
		{
			string prefix;
			string name;
			PrefixQName.ParseQualifiedName(qname, out prefix, out name);
			return new XmlQualifiedName(name, this._scopeManager.ResolveXPathNamespace(prefix));
		}

		// Token: 0x06002DCA RID: 11722 RVA: 0x0015CA44 File Offset: 0x0015B644
		internal XmlQualifiedName CreateXmlQName(string qname)
		{
			string prefix;
			string name;
			PrefixQName.ParseQualifiedName(qname, out prefix, out name);
			return new XmlQualifiedName(name, this._scopeManager.ResolveXmlNamespace(prefix));
		}

		// Token: 0x06002DCB RID: 11723 RVA: 0x0015CA70 File Offset: 0x0015B670
		internal static XPathDocument LoadDocument(XmlTextReaderImpl reader)
		{
			reader.EntityHandling = EntityHandling.ExpandEntities;
			reader.XmlValidatingReaderCompatibilityMode = true;
			XPathDocument result;
			try
			{
				result = new XPathDocument(reader, XmlSpace.Preserve);
			}
			finally
			{
				reader.Close();
			}
			return result;
		}

		// Token: 0x06002DCC RID: 11724 RVA: 0x0015CAB0 File Offset: 0x0015B6B0
		private void AddDocumentURI(string href)
		{
			this._documentURIs.Add(href, null);
		}

		// Token: 0x06002DCD RID: 11725 RVA: 0x0015CABF File Offset: 0x0015B6BF
		private void RemoveDocumentURI(string href)
		{
			this._documentURIs.Remove(href);
		}

		// Token: 0x06002DCE RID: 11726 RVA: 0x0015CACD File Offset: 0x0015B6CD
		internal bool IsCircularReference(string href)
		{
			return this._documentURIs.Contains(href);
		}

		// Token: 0x06002DCF RID: 11727 RVA: 0x0015CADC File Offset: 0x0015B6DC
		internal Uri ResolveUri(string relativeUri)
		{
			string baseURI = this.Input.BaseURI;
			Uri uri = this._xmlResolver.ResolveUri((baseURI.Length != 0) ? this._xmlResolver.ResolveUri(null, baseURI) : null, relativeUri);
			if (uri == null)
			{
				throw XsltException.Create(SR.Xslt_CantResolve, new string[]
				{
					relativeUri
				});
			}
			return uri;
		}

		// Token: 0x06002DD0 RID: 11728 RVA: 0x0015CB3C File Offset: 0x0015B73C
		internal NavigatorInput ResolveDocument(Uri absoluteUri)
		{
			object entity = this._xmlResolver.GetEntity(absoluteUri, null, null);
			string text = absoluteUri.ToString();
			if (entity is Stream)
			{
				return new NavigatorInput(Compiler.LoadDocument(new XmlTextReaderImpl(text, (Stream)entity)
				{
					XmlResolver = this._xmlResolver
				}).CreateNavigator(), text, this._rootScope);
			}
			if (entity is XPathNavigator)
			{
				return new NavigatorInput((XPathNavigator)entity, text, this._rootScope);
			}
			throw XsltException.Create(SR.Xslt_CantResolve, new string[]
			{
				text
			});
		}

		// Token: 0x06002DD1 RID: 11729 RVA: 0x0015CBC8 File Offset: 0x0015B7C8
		internal void PushInputDocument(NavigatorInput newInput)
		{
			string href = newInput.Href;
			this.AddDocumentURI(href);
			newInput.Next = this._input;
			this._input = newInput;
			this._atoms = this._input.Atoms;
			this._scopeManager = this._input.InputScopeManager;
		}

		// Token: 0x06002DD2 RID: 11730 RVA: 0x0015CC18 File Offset: 0x0015B818
		internal void PopInputDocument()
		{
			NavigatorInput input = this._input;
			this._input = input.Next;
			input.Next = null;
			if (this._input != null)
			{
				this._atoms = this._input.Atoms;
				this._scopeManager = this._input.InputScopeManager;
			}
			else
			{
				this._atoms = null;
				this._scopeManager = null;
			}
			this.RemoveDocumentURI(input.Href);
			input.Close();
		}

		// Token: 0x06002DD3 RID: 11731 RVA: 0x0015CC8B File Offset: 0x0015B88B
		internal void PushStylesheet(Stylesheet stylesheet)
		{
			if (this._stylesheets == null)
			{
				this._stylesheets = new Stack<Stylesheet>();
			}
			this._stylesheets.Push(stylesheet);
			this.stylesheet = stylesheet;
		}

		// Token: 0x06002DD4 RID: 11732 RVA: 0x0015CCB4 File Offset: 0x0015B8B4
		internal Stylesheet PopStylesheet()
		{
			Stylesheet result = this._stylesheets.Pop();
			this.stylesheet = this._stylesheets.Peek();
			return result;
		}

		// Token: 0x06002DD5 RID: 11733 RVA: 0x0015CCDF File Offset: 0x0015B8DF
		internal void AddAttributeSet(AttributeSetAction attributeSet)
		{
			this.stylesheet.AddAttributeSet(attributeSet);
		}

		// Token: 0x06002DD6 RID: 11734 RVA: 0x0015CCED File Offset: 0x0015B8ED
		internal void AddTemplate(TemplateAction template)
		{
			this.stylesheet.AddTemplate(template);
		}

		// Token: 0x06002DD7 RID: 11735 RVA: 0x0015CCFB File Offset: 0x0015B8FB
		internal void BeginTemplate(TemplateAction template)
		{
			this._currentTemplate = template;
			this._currentMode = template.Mode;
			this.CanHaveApplyImports = (template.MatchKey != -1);
		}

		// Token: 0x06002DD8 RID: 11736 RVA: 0x0015CD22 File Offset: 0x0015B922
		internal void EndTemplate()
		{
			this._currentTemplate = this._rootAction;
		}

		// Token: 0x17000CAF RID: 3247
		// (get) Token: 0x06002DD9 RID: 11737 RVA: 0x0015CD30 File Offset: 0x0015B930
		internal XmlQualifiedName CurrentMode
		{
			get
			{
				return this._currentMode;
			}
		}

		// Token: 0x06002DDA RID: 11738 RVA: 0x0015CD38 File Offset: 0x0015B938
		internal int AddQuery(string xpathQuery)
		{
			return this.AddQuery(xpathQuery, true, true, false);
		}

		// Token: 0x06002DDB RID: 11739 RVA: 0x0015CD44 File Offset: 0x0015B944
		internal int AddQuery(string xpathQuery, bool allowVar, bool allowKey, bool isPattern)
		{
			CompiledXpathExpr compiledQuery;
			try
			{
				compiledQuery = new CompiledXpathExpr(isPattern ? this._queryBuilder.BuildPatternQuery(xpathQuery, allowVar, allowKey) : this._queryBuilder.Build(xpathQuery, allowVar, allowKey), xpathQuery, false);
			}
			catch (XPathException inner)
			{
				if (!this.ForwardCompatibility)
				{
					throw XsltException.Create(SR.Xslt_InvalidXPath, new string[]
					{
						xpathQuery
					}, inner);
				}
				compiledQuery = new Compiler.ErrorXPathExpression(xpathQuery, this.Input.BaseURI, this.Input.LineNumber, this.Input.LinePosition);
			}
			this._queryStore.Add(new TheQuery(compiledQuery, this._scopeManager));
			return this._queryStore.Count - 1;
		}

		// Token: 0x06002DDC RID: 11740 RVA: 0x0015CDFC File Offset: 0x0015B9FC
		internal int AddStringQuery(string xpathQuery)
		{
			string xpathQuery2 = XmlCharType.Instance.IsOnlyWhitespace(xpathQuery) ? xpathQuery : ("string(" + xpathQuery + ")");
			return this.AddQuery(xpathQuery2);
		}

		// Token: 0x06002DDD RID: 11741 RVA: 0x0015CE34 File Offset: 0x0015BA34
		internal int AddBooleanQuery(string xpathQuery)
		{
			string xpathQuery2 = XmlCharType.Instance.IsOnlyWhitespace(xpathQuery) ? xpathQuery : ("boolean(" + xpathQuery + ")");
			return this.AddQuery(xpathQuery2);
		}

		// Token: 0x06002DDE RID: 11742 RVA: 0x0015CE6C File Offset: 0x0015BA6C
		internal void AddScript(string source, ScriptingLanguage lang, string ns, string fileName, int lineNumber)
		{
			Compiler.ValidateExtensionNamespace(ns);
			for (ScriptingLanguage scriptingLanguage = ScriptingLanguage.JScript; scriptingLanguage <= ScriptingLanguage.CSharp; scriptingLanguage++)
			{
				Hashtable hashtable = this._typeDeclsByLang[(int)scriptingLanguage];
				if (lang == scriptingLanguage)
				{
					throw new PlatformNotSupportedException(SR.CompilingScriptsNotSupported);
				}
				if (hashtable.Contains(ns))
				{
					throw XsltException.Create(SR.Xslt_ScriptMixedLanguages, new string[]
					{
						ns
					});
				}
			}
		}

		// Token: 0x06002DDF RID: 11743 RVA: 0x0015CEC1 File Offset: 0x0015BAC1
		private static void ValidateExtensionNamespace(string nsUri)
		{
			if (nsUri.Length == 0 || nsUri == "http://www.w3.org/1999/XSL/Transform")
			{
				throw XsltException.Create(SR.Xslt_InvalidExtensionNamespace, Array.Empty<string>());
			}
			XmlConvert.ToUri(nsUri);
		}

		// Token: 0x06002DE0 RID: 11744 RVA: 0x0015CEF0 File Offset: 0x0015BAF0
		public string GetNsAlias(ref string prefix)
		{
			if (prefix == "#default")
			{
				prefix = string.Empty;
				return this.DefaultNamespace;
			}
			if (!PrefixQName.ValidatePrefix(prefix))
			{
				throw XsltException.Create(SR.Xslt_InvalidAttrValue, new string[]
				{
					this._input.LocalName,
					prefix
				});
			}
			return this.ResolveXPathNamespace(prefix);
		}

		// Token: 0x06002DE1 RID: 11745 RVA: 0x0015CF50 File Offset: 0x0015BB50
		private static void getTextLex(string avt, ref int start, StringBuilder lex)
		{
			int length = avt.Length;
			int i;
			for (i = start; i < length; i++)
			{
				char c = avt[i];
				if (c == '{')
				{
					if (i + 1 >= length || avt[i + 1] != '{')
					{
						break;
					}
					i++;
				}
				else if (c == '}')
				{
					if (i + 1 >= length || avt[i + 1] != '}')
					{
						throw XsltException.Create(SR.Xslt_SingleRightAvt, new string[]
						{
							avt
						});
					}
					i++;
				}
				lex.Append(c);
			}
			start = i;
		}

		// Token: 0x06002DE2 RID: 11746 RVA: 0x0015CFD8 File Offset: 0x0015BBD8
		private static void getXPathLex(string avt, ref int start, StringBuilder lex)
		{
			int length = avt.Length;
			int num = 0;
			for (int i = start + 1; i < length; i++)
			{
				char c = avt[i];
				switch (num)
				{
				case 0:
					if (c <= '\'')
					{
						if (c != '"')
						{
							if (c == '\'')
							{
								num = 1;
							}
						}
						else
						{
							num = 2;
						}
					}
					else
					{
						if (c == '{')
						{
							throw XsltException.Create(SR.Xslt_NestedAvt, new string[]
							{
								avt
							});
						}
						if (c == '}')
						{
							i++;
							if (i == start + 2)
							{
								throw XsltException.Create(SR.Xslt_EmptyAvtExpr, new string[]
								{
									avt
								});
							}
							lex.Append(avt, start + 1, i - start - 2);
							start = i;
							return;
						}
					}
					break;
				case 1:
					if (c == '\'')
					{
						num = 0;
					}
					break;
				case 2:
					if (c == '"')
					{
						num = 0;
					}
					break;
				}
			}
			throw XsltException.Create((num == 0) ? SR.Xslt_OpenBracesAvt : SR.Xslt_OpenLiteralAvt, new string[]
			{
				avt
			});
		}

		// Token: 0x06002DE3 RID: 11747 RVA: 0x0015D0C0 File Offset: 0x0015BCC0
		private static bool GetNextAvtLex(string avt, ref int start, StringBuilder lex, out bool isAvt)
		{
			isAvt = false;
			if (start == avt.Length)
			{
				return false;
			}
			lex.Length = 0;
			Compiler.getTextLex(avt, ref start, lex);
			if (lex.Length == 0)
			{
				isAvt = true;
				Compiler.getXPathLex(avt, ref start, lex);
			}
			return true;
		}

		// Token: 0x06002DE4 RID: 11748 RVA: 0x0015D0F4 File Offset: 0x0015BCF4
		internal ArrayList CompileAvt(string avtText, out bool constant)
		{
			ArrayList arrayList = new ArrayList();
			constant = true;
			int num = 0;
			bool flag;
			while (Compiler.GetNextAvtLex(avtText, ref num, this.AvtStringBuilder, out flag))
			{
				string text = this.AvtStringBuilder.ToString();
				if (flag)
				{
					arrayList.Add(new AvtEvent(this.AddStringQuery(text)));
					constant = false;
				}
				else
				{
					arrayList.Add(new TextEvent(text));
				}
			}
			return arrayList;
		}

		// Token: 0x06002DE5 RID: 11749 RVA: 0x0015D158 File Offset: 0x0015BD58
		internal ArrayList CompileAvt(string avtText)
		{
			bool flag;
			return this.CompileAvt(avtText, out flag);
		}

		// Token: 0x06002DE6 RID: 11750 RVA: 0x0015D170 File Offset: 0x0015BD70
		public virtual ApplyImportsAction CreateApplyImportsAction()
		{
			ApplyImportsAction applyImportsAction = new ApplyImportsAction();
			applyImportsAction.Compile(this);
			return applyImportsAction;
		}

		// Token: 0x06002DE7 RID: 11751 RVA: 0x0015D18C File Offset: 0x0015BD8C
		public virtual ApplyTemplatesAction CreateApplyTemplatesAction()
		{
			ApplyTemplatesAction applyTemplatesAction = new ApplyTemplatesAction();
			applyTemplatesAction.Compile(this);
			return applyTemplatesAction;
		}

		// Token: 0x06002DE8 RID: 11752 RVA: 0x0015D1A8 File Offset: 0x0015BDA8
		public virtual AttributeAction CreateAttributeAction()
		{
			AttributeAction attributeAction = new AttributeAction();
			attributeAction.Compile(this);
			return attributeAction;
		}

		// Token: 0x06002DE9 RID: 11753 RVA: 0x0015D1C4 File Offset: 0x0015BDC4
		public virtual AttributeSetAction CreateAttributeSetAction()
		{
			AttributeSetAction attributeSetAction = new AttributeSetAction();
			attributeSetAction.Compile(this);
			return attributeSetAction;
		}

		// Token: 0x06002DEA RID: 11754 RVA: 0x0015D1E0 File Offset: 0x0015BDE0
		public virtual CallTemplateAction CreateCallTemplateAction()
		{
			CallTemplateAction callTemplateAction = new CallTemplateAction();
			callTemplateAction.Compile(this);
			return callTemplateAction;
		}

		// Token: 0x06002DEB RID: 11755 RVA: 0x0015D1FC File Offset: 0x0015BDFC
		public virtual ChooseAction CreateChooseAction()
		{
			ChooseAction chooseAction = new ChooseAction();
			chooseAction.Compile(this);
			return chooseAction;
		}

		// Token: 0x06002DEC RID: 11756 RVA: 0x0015D218 File Offset: 0x0015BE18
		public virtual CommentAction CreateCommentAction()
		{
			CommentAction commentAction = new CommentAction();
			commentAction.Compile(this);
			return commentAction;
		}

		// Token: 0x06002DED RID: 11757 RVA: 0x0015D234 File Offset: 0x0015BE34
		public virtual CopyAction CreateCopyAction()
		{
			CopyAction copyAction = new CopyAction();
			copyAction.Compile(this);
			return copyAction;
		}

		// Token: 0x06002DEE RID: 11758 RVA: 0x0015D250 File Offset: 0x0015BE50
		public virtual CopyOfAction CreateCopyOfAction()
		{
			CopyOfAction copyOfAction = new CopyOfAction();
			copyOfAction.Compile(this);
			return copyOfAction;
		}

		// Token: 0x06002DEF RID: 11759 RVA: 0x0015D26C File Offset: 0x0015BE6C
		public virtual ElementAction CreateElementAction()
		{
			ElementAction elementAction = new ElementAction();
			elementAction.Compile(this);
			return elementAction;
		}

		// Token: 0x06002DF0 RID: 11760 RVA: 0x0015D288 File Offset: 0x0015BE88
		public virtual ForEachAction CreateForEachAction()
		{
			ForEachAction forEachAction = new ForEachAction();
			forEachAction.Compile(this);
			return forEachAction;
		}

		// Token: 0x06002DF1 RID: 11761 RVA: 0x0015D2A4 File Offset: 0x0015BEA4
		public virtual IfAction CreateIfAction(IfAction.ConditionType type)
		{
			IfAction ifAction = new IfAction(type);
			ifAction.Compile(this);
			return ifAction;
		}

		// Token: 0x06002DF2 RID: 11762 RVA: 0x0015D2C0 File Offset: 0x0015BEC0
		public virtual MessageAction CreateMessageAction()
		{
			MessageAction messageAction = new MessageAction();
			messageAction.Compile(this);
			return messageAction;
		}

		// Token: 0x06002DF3 RID: 11763 RVA: 0x0015D2DC File Offset: 0x0015BEDC
		public virtual NewInstructionAction CreateNewInstructionAction()
		{
			NewInstructionAction newInstructionAction = new NewInstructionAction();
			newInstructionAction.Compile(this);
			return newInstructionAction;
		}

		// Token: 0x06002DF4 RID: 11764 RVA: 0x0015D2F8 File Offset: 0x0015BEF8
		public virtual NumberAction CreateNumberAction()
		{
			NumberAction numberAction = new NumberAction();
			numberAction.Compile(this);
			return numberAction;
		}

		// Token: 0x06002DF5 RID: 11765 RVA: 0x0015D314 File Offset: 0x0015BF14
		public virtual ProcessingInstructionAction CreateProcessingInstructionAction()
		{
			ProcessingInstructionAction processingInstructionAction = new ProcessingInstructionAction();
			processingInstructionAction.Compile(this);
			return processingInstructionAction;
		}

		// Token: 0x06002DF6 RID: 11766 RVA: 0x0015D32F File Offset: 0x0015BF2F
		public virtual void CreateRootAction()
		{
			this.RootAction = new RootAction();
			this.RootAction.Compile(this);
		}

		// Token: 0x06002DF7 RID: 11767 RVA: 0x0015D348 File Offset: 0x0015BF48
		public virtual SortAction CreateSortAction()
		{
			SortAction sortAction = new SortAction();
			sortAction.Compile(this);
			return sortAction;
		}

		// Token: 0x06002DF8 RID: 11768 RVA: 0x0015D364 File Offset: 0x0015BF64
		public virtual TemplateAction CreateTemplateAction()
		{
			TemplateAction templateAction = new TemplateAction();
			templateAction.Compile(this);
			return templateAction;
		}

		// Token: 0x06002DF9 RID: 11769 RVA: 0x0015D380 File Offset: 0x0015BF80
		public virtual TemplateAction CreateSingleTemplateAction()
		{
			TemplateAction templateAction = new TemplateAction();
			templateAction.CompileSingle(this);
			return templateAction;
		}

		// Token: 0x06002DFA RID: 11770 RVA: 0x0015D39C File Offset: 0x0015BF9C
		public virtual TextAction CreateTextAction()
		{
			TextAction textAction = new TextAction();
			textAction.Compile(this);
			return textAction;
		}

		// Token: 0x06002DFB RID: 11771 RVA: 0x0015D3B8 File Offset: 0x0015BFB8
		public virtual UseAttributeSetsAction CreateUseAttributeSetsAction()
		{
			UseAttributeSetsAction useAttributeSetsAction = new UseAttributeSetsAction();
			useAttributeSetsAction.Compile(this);
			return useAttributeSetsAction;
		}

		// Token: 0x06002DFC RID: 11772 RVA: 0x0015D3D4 File Offset: 0x0015BFD4
		public virtual ValueOfAction CreateValueOfAction()
		{
			ValueOfAction valueOfAction = new ValueOfAction();
			valueOfAction.Compile(this);
			return valueOfAction;
		}

		// Token: 0x06002DFD RID: 11773 RVA: 0x0015D3F0 File Offset: 0x0015BFF0
		public virtual VariableAction CreateVariableAction(VariableType type)
		{
			VariableAction variableAction = new VariableAction(type);
			variableAction.Compile(this);
			if (variableAction.VarKey != -1)
			{
				return variableAction;
			}
			return null;
		}

		// Token: 0x06002DFE RID: 11774 RVA: 0x0015D418 File Offset: 0x0015C018
		public virtual WithParamAction CreateWithParamAction()
		{
			WithParamAction withParamAction = new WithParamAction();
			withParamAction.Compile(this);
			return withParamAction;
		}

		// Token: 0x06002DFF RID: 11775 RVA: 0x0015D433 File Offset: 0x0015C033
		public virtual BeginEvent CreateBeginEvent()
		{
			return new BeginEvent(this);
		}

		// Token: 0x06002E00 RID: 11776 RVA: 0x0015D43B File Offset: 0x0015C03B
		public virtual TextEvent CreateTextEvent()
		{
			return new TextEvent(this);
		}

		// Token: 0x06002E01 RID: 11777 RVA: 0x0015D444 File Offset: 0x0015C044
		public XsltException UnexpectedKeyword()
		{
			XPathNavigator xpathNavigator = this.Input.Navigator.Clone();
			string name = xpathNavigator.Name;
			xpathNavigator.MoveToParent();
			string name2 = xpathNavigator.Name;
			return XsltException.Create(SR.Xslt_UnexpectedKeyword, new string[]
			{
				name,
				name2
			});
		}

		// Token: 0x0400199E RID: 6558
		internal StringBuilder AvtStringBuilder = new StringBuilder();

		// Token: 0x0400199F RID: 6559
		private int _stylesheetid;

		// Token: 0x040019A0 RID: 6560
		private InputScope _rootScope;

		// Token: 0x040019A1 RID: 6561
		private XmlResolver _xmlResolver;

		// Token: 0x040019A2 RID: 6562
		private TemplateBaseAction _currentTemplate;

		// Token: 0x040019A3 RID: 6563
		private XmlQualifiedName _currentMode;

		// Token: 0x040019A4 RID: 6564
		private Hashtable _globalNamespaceAliasTable;

		// Token: 0x040019A5 RID: 6565
		private Stack<Stylesheet> _stylesheets;

		// Token: 0x040019A6 RID: 6566
		private readonly HybridDictionary _documentURIs = new HybridDictionary();

		// Token: 0x040019A7 RID: 6567
		private NavigatorInput _input;

		// Token: 0x040019A8 RID: 6568
		private KeywordsTable _atoms;

		// Token: 0x040019A9 RID: 6569
		private InputScopeManager _scopeManager;

		// Token: 0x040019AA RID: 6570
		internal Stylesheet stylesheet;

		// Token: 0x040019AB RID: 6571
		internal Stylesheet rootStylesheet;

		// Token: 0x040019AC RID: 6572
		private RootAction _rootAction;

		// Token: 0x040019AD RID: 6573
		private List<TheQuery> _queryStore;

		// Token: 0x040019AE RID: 6574
		private readonly QueryBuilder _queryBuilder = new QueryBuilder();

		// Token: 0x040019AF RID: 6575
		private int _rtfCount;

		// Token: 0x040019B0 RID: 6576
		public bool AllowBuiltInMode;

		// Token: 0x040019B1 RID: 6577
		public static XmlQualifiedName BuiltInMode = new XmlQualifiedName("*", string.Empty);

		// Token: 0x040019B2 RID: 6578
		private readonly Hashtable[] _typeDeclsByLang = new Hashtable[]
		{
			new Hashtable(),
			new Hashtable(),
			new Hashtable()
		};

		// Token: 0x02000462 RID: 1122
		internal class ErrorXPathExpression : CompiledXpathExpr
		{
			// Token: 0x06002E04 RID: 11780 RVA: 0x0015D4FE File Offset: 0x0015C0FE
			public ErrorXPathExpression(string expression, string baseUri, int lineNumber, int linePosition) : base(null, expression, false)
			{
				this._baseUri = baseUri;
				this._lineNumber = lineNumber;
				this._linePosition = linePosition;
			}

			// Token: 0x06002E05 RID: 11781 RVA: 0x0007140D File Offset: 0x0007000D
			public override XPathExpression Clone()
			{
				return this;
			}

			// Token: 0x06002E06 RID: 11782 RVA: 0x0015D51F File Offset: 0x0015C11F
			public override void CheckErrors()
			{
				throw new XsltException(SR.Xslt_InvalidXPath, new string[]
				{
					this.Expression
				}, this._baseUri, this._linePosition, this._lineNumber, null);
			}

			// Token: 0x040019B3 RID: 6579
			private readonly string _baseUri;

			// Token: 0x040019B4 RID: 6580
			private readonly int _lineNumber;

			// Token: 0x040019B5 RID: 6581
			private readonly int _linePosition;
		}
	}
}
