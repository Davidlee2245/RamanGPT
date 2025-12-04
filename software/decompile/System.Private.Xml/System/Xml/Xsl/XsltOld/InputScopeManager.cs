using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000475 RID: 1141
	internal class InputScopeManager
	{
		// Token: 0x06002E80 RID: 11904 RVA: 0x0016034A File Offset: 0x0015EF4A
		public InputScopeManager(XPathNavigator navigator, InputScope rootScope)
		{
			this._navigator = navigator;
			this._scopeStack = rootScope;
		}

		// Token: 0x17000CBE RID: 3262
		// (get) Token: 0x06002E81 RID: 11905 RVA: 0x0016036B File Offset: 0x0015EF6B
		internal InputScope CurrentScope
		{
			get
			{
				return this._scopeStack;
			}
		}

		// Token: 0x17000CBF RID: 3263
		// (get) Token: 0x06002E82 RID: 11906 RVA: 0x00160373 File Offset: 0x0015EF73
		internal InputScope VariableScope
		{
			get
			{
				return this._scopeStack.Parent;
			}
		}

		// Token: 0x06002E83 RID: 11907 RVA: 0x00160380 File Offset: 0x0015EF80
		internal InputScopeManager Clone()
		{
			return new InputScopeManager(this._navigator, null)
			{
				_scopeStack = this._scopeStack,
				_defaultNS = this._defaultNS
			};
		}

		// Token: 0x17000CC0 RID: 3264
		// (get) Token: 0x06002E84 RID: 11908 RVA: 0x001603B3 File Offset: 0x0015EFB3
		public XPathNavigator Navigator
		{
			get
			{
				return this._navigator;
			}
		}

		// Token: 0x06002E85 RID: 11909 RVA: 0x001603BB File Offset: 0x0015EFBB
		internal InputScope PushScope()
		{
			this._scopeStack = new InputScope(this._scopeStack);
			return this._scopeStack;
		}

		// Token: 0x06002E86 RID: 11910 RVA: 0x001603D4 File Offset: 0x0015EFD4
		internal void PopScope()
		{
			if (this._scopeStack == null)
			{
				return;
			}
			for (NamespaceDecl namespaceDecl = this._scopeStack.Scopes; namespaceDecl != null; namespaceDecl = namespaceDecl.Next)
			{
				this._defaultNS = namespaceDecl.PrevDefaultNsUri;
			}
			this._scopeStack = this._scopeStack.Parent;
		}

		// Token: 0x06002E87 RID: 11911 RVA: 0x0016041F File Offset: 0x0015F01F
		internal void PushNamespace(string prefix, string nspace)
		{
			this._scopeStack.AddNamespace(prefix, nspace, this._defaultNS);
			if (prefix == null || prefix.Length == 0)
			{
				this._defaultNS = nspace;
			}
		}

		// Token: 0x17000CC1 RID: 3265
		// (get) Token: 0x06002E88 RID: 11912 RVA: 0x00160447 File Offset: 0x0015F047
		public string DefaultNamespace
		{
			get
			{
				return this._defaultNS;
			}
		}

		// Token: 0x06002E89 RID: 11913 RVA: 0x00160450 File Offset: 0x0015F050
		private string ResolveNonEmptyPrefix(string prefix)
		{
			if (prefix == "xml")
			{
				return "http://www.w3.org/XML/1998/namespace";
			}
			if (prefix == "xmlns")
			{
				return "http://www.w3.org/2000/xmlns/";
			}
			for (InputScope inputScope = this._scopeStack; inputScope != null; inputScope = inputScope.Parent)
			{
				string text = inputScope.ResolveNonAtom(prefix);
				if (text != null)
				{
					return text;
				}
			}
			throw XsltException.Create(SR.Xslt_InvalidPrefix, new string[]
			{
				prefix
			});
		}

		// Token: 0x06002E8A RID: 11914 RVA: 0x001604B7 File Offset: 0x0015F0B7
		public string ResolveXmlNamespace(string prefix)
		{
			if (prefix.Length == 0)
			{
				return this._defaultNS;
			}
			return this.ResolveNonEmptyPrefix(prefix);
		}

		// Token: 0x06002E8B RID: 11915 RVA: 0x001604CF File Offset: 0x0015F0CF
		public string ResolveXPathNamespace(string prefix)
		{
			if (prefix.Length == 0)
			{
				return string.Empty;
			}
			return this.ResolveNonEmptyPrefix(prefix);
		}

		// Token: 0x06002E8C RID: 11916 RVA: 0x001604E8 File Offset: 0x0015F0E8
		internal void InsertExtensionNamespaces(string[] nsList)
		{
			for (int i = 0; i < nsList.Length; i++)
			{
				this._scopeStack.InsertExtensionNamespace(nsList[i]);
			}
		}

		// Token: 0x06002E8D RID: 11917 RVA: 0x00160514 File Offset: 0x0015F114
		internal bool IsExtensionNamespace(string nspace)
		{
			for (InputScope inputScope = this._scopeStack; inputScope != null; inputScope = inputScope.Parent)
			{
				if (inputScope.IsExtensionNamespace(nspace))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002E8E RID: 11918 RVA: 0x00160540 File Offset: 0x0015F140
		internal void InsertExcludedNamespaces(string[] nsList)
		{
			for (int i = 0; i < nsList.Length; i++)
			{
				this._scopeStack.InsertExcludedNamespace(nsList[i]);
			}
		}

		// Token: 0x06002E8F RID: 11919 RVA: 0x0016056C File Offset: 0x0015F16C
		internal bool IsExcludedNamespace(string nspace)
		{
			for (InputScope inputScope = this._scopeStack; inputScope != null; inputScope = inputScope.Parent)
			{
				if (inputScope.IsExcludedNamespace(nspace))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x040019E5 RID: 6629
		private InputScope _scopeStack;

		// Token: 0x040019E6 RID: 6630
		private string _defaultNS = string.Empty;

		// Token: 0x040019E7 RID: 6631
		private readonly XPathNavigator _navigator;
	}
}
