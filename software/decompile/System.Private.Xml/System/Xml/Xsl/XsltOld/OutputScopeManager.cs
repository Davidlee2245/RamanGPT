using System;
using System.Globalization;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000482 RID: 1154
	internal class OutputScopeManager
	{
		// Token: 0x17000CE5 RID: 3301
		// (get) Token: 0x06002EF3 RID: 12019 RVA: 0x00161D0E File Offset: 0x0016090E
		internal string DefaultNamespace
		{
			get
			{
				return this._defaultNS;
			}
		}

		// Token: 0x17000CE6 RID: 3302
		// (get) Token: 0x06002EF4 RID: 12020 RVA: 0x00161D16 File Offset: 0x00160916
		internal OutputScope CurrentElementScope
		{
			get
			{
				return (OutputScope)this._elementScopesStack.Peek();
			}
		}

		// Token: 0x17000CE7 RID: 3303
		// (get) Token: 0x06002EF5 RID: 12021 RVA: 0x00161D28 File Offset: 0x00160928
		internal XmlSpace XmlSpace
		{
			get
			{
				return this.CurrentElementScope.Space;
			}
		}

		// Token: 0x17000CE8 RID: 3304
		// (get) Token: 0x06002EF6 RID: 12022 RVA: 0x00161D35 File Offset: 0x00160935
		internal string XmlLang
		{
			get
			{
				return this.CurrentElementScope.Lang;
			}
		}

		// Token: 0x06002EF7 RID: 12023 RVA: 0x00161D44 File Offset: 0x00160944
		internal OutputScopeManager(XmlNameTable nameTable, OutKeywords atoms)
		{
			this._elementScopesStack = new HWStack(10);
			this._nameTable = nameTable;
			this._atoms = atoms;
			this._defaultNS = this._atoms.Empty;
			OutputScope outputScope = (OutputScope)this._elementScopesStack.Push();
			if (outputScope == null)
			{
				outputScope = new OutputScope();
				this._elementScopesStack.AddToTop(outputScope);
			}
			outputScope.Init(string.Empty, string.Empty, string.Empty, XmlSpace.None, string.Empty, false);
		}

		// Token: 0x06002EF8 RID: 12024 RVA: 0x00161DC5 File Offset: 0x001609C5
		internal void PushNamespace(string prefix, string nspace)
		{
			this.CurrentElementScope.AddNamespace(prefix, nspace, this._defaultNS);
			if (prefix == null || prefix.Length == 0)
			{
				this._defaultNS = nspace;
			}
		}

		// Token: 0x06002EF9 RID: 12025 RVA: 0x00161DF0 File Offset: 0x001609F0
		internal void PushScope(string name, string nspace, string prefix)
		{
			OutputScope currentElementScope = this.CurrentElementScope;
			OutputScope outputScope = (OutputScope)this._elementScopesStack.Push();
			if (outputScope == null)
			{
				outputScope = new OutputScope();
				this._elementScopesStack.AddToTop(outputScope);
			}
			outputScope.Init(name, nspace, prefix, currentElementScope.Space, currentElementScope.Lang, currentElementScope.Mixed);
		}

		// Token: 0x06002EFA RID: 12026 RVA: 0x00161E48 File Offset: 0x00160A48
		internal void PopScope()
		{
			OutputScope outputScope = (OutputScope)this._elementScopesStack.Pop();
			for (NamespaceDecl namespaceDecl = outputScope.Scopes; namespaceDecl != null; namespaceDecl = namespaceDecl.Next)
			{
				this._defaultNS = namespaceDecl.PrevDefaultNsUri;
			}
		}

		// Token: 0x06002EFB RID: 12027 RVA: 0x00161E88 File Offset: 0x00160A88
		internal string ResolveNamespace(string prefix)
		{
			bool flag;
			return this.ResolveNamespace(prefix, out flag);
		}

		// Token: 0x06002EFC RID: 12028 RVA: 0x00161EA0 File Offset: 0x00160AA0
		internal string ResolveNamespace(string prefix, out bool thisScope)
		{
			thisScope = true;
			if (prefix == null || prefix.Length == 0)
			{
				return this._defaultNS;
			}
			if (Ref.Equal(prefix, this._atoms.Xml))
			{
				return this._atoms.XmlNamespace;
			}
			if (Ref.Equal(prefix, this._atoms.Xmlns))
			{
				return this._atoms.XmlnsNamespace;
			}
			for (int i = this._elementScopesStack.Length - 1; i >= 0; i--)
			{
				OutputScope outputScope = (OutputScope)this._elementScopesStack[i];
				string text = outputScope.ResolveAtom(prefix);
				if (text != null)
				{
					thisScope = (i == this._elementScopesStack.Length - 1);
					return text;
				}
			}
			return null;
		}

		// Token: 0x06002EFD RID: 12029 RVA: 0x00161F4C File Offset: 0x00160B4C
		internal bool FindPrefix(string nspace, out string prefix)
		{
			int num = this._elementScopesStack.Length - 1;
			while (0 <= num)
			{
				OutputScope outputScope = (OutputScope)this._elementScopesStack[num];
				string text = null;
				if (outputScope.FindPrefix(nspace, out text))
				{
					string text2 = this.ResolveNamespace(text);
					if (text2 != null && Ref.Equal(text2, nspace))
					{
						prefix = text;
						return true;
					}
					break;
				}
				else
				{
					num--;
				}
			}
			prefix = null;
			return false;
		}

		// Token: 0x06002EFE RID: 12030 RVA: 0x00161FB0 File Offset: 0x00160BB0
		internal string GeneratePrefix(string format)
		{
			string array;
			do
			{
				IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
				int prefixIndex = this._prefixIndex;
				this._prefixIndex = prefixIndex + 1;
				array = string.Format(invariantCulture, format, prefixIndex);
			}
			while (this._nameTable.Get(array) != null);
			return this._nameTable.Add(array);
		}

		// Token: 0x04001A26 RID: 6694
		private readonly HWStack _elementScopesStack;

		// Token: 0x04001A27 RID: 6695
		private string _defaultNS;

		// Token: 0x04001A28 RID: 6696
		private readonly OutKeywords _atoms;

		// Token: 0x04001A29 RID: 6697
		private readonly XmlNameTable _nameTable;

		// Token: 0x04001A2A RID: 6698
		private int _prefixIndex;
	}
}
