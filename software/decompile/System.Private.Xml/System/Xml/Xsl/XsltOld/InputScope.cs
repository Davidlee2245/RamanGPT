using System;
using System.Collections;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000474 RID: 1140
	internal class InputScope : DocumentScope
	{
		// Token: 0x17000CBA RID: 3258
		// (get) Token: 0x06002E70 RID: 11888 RVA: 0x001601BA File Offset: 0x0015EDBA
		internal InputScope Parent
		{
			get
			{
				return this._parent;
			}
		}

		// Token: 0x17000CBB RID: 3259
		// (get) Token: 0x06002E71 RID: 11889 RVA: 0x001601C2 File Offset: 0x0015EDC2
		internal Hashtable Variables
		{
			get
			{
				return this._variables;
			}
		}

		// Token: 0x17000CBC RID: 3260
		// (get) Token: 0x06002E72 RID: 11890 RVA: 0x001601CA File Offset: 0x0015EDCA
		// (set) Token: 0x06002E73 RID: 11891 RVA: 0x001601D2 File Offset: 0x0015EDD2
		internal bool ForwardCompatibility
		{
			get
			{
				return this._forwardCompatibility;
			}
			set
			{
				this._forwardCompatibility = value;
			}
		}

		// Token: 0x17000CBD RID: 3261
		// (get) Token: 0x06002E74 RID: 11892 RVA: 0x001601DB File Offset: 0x0015EDDB
		// (set) Token: 0x06002E75 RID: 11893 RVA: 0x001601E3 File Offset: 0x0015EDE3
		internal bool CanHaveApplyImports
		{
			get
			{
				return this._canHaveApplyImports;
			}
			set
			{
				this._canHaveApplyImports = value;
			}
		}

		// Token: 0x06002E76 RID: 11894 RVA: 0x001601EC File Offset: 0x0015EDEC
		internal InputScope(InputScope parent)
		{
			this.Init(parent);
		}

		// Token: 0x06002E77 RID: 11895 RVA: 0x001601FB File Offset: 0x0015EDFB
		internal void Init(InputScope parent)
		{
			this.scopes = null;
			this._parent = parent;
			if (this._parent != null)
			{
				this._forwardCompatibility = this._parent._forwardCompatibility;
				this._canHaveApplyImports = this._parent._canHaveApplyImports;
			}
		}

		// Token: 0x06002E78 RID: 11896 RVA: 0x00160235 File Offset: 0x0015EE35
		internal void InsertExtensionNamespace(string nspace)
		{
			if (this._extensionNamespaces == null)
			{
				this._extensionNamespaces = new Hashtable();
			}
			this._extensionNamespaces[nspace] = null;
		}

		// Token: 0x06002E79 RID: 11897 RVA: 0x00160257 File Offset: 0x0015EE57
		internal bool IsExtensionNamespace(string nspace)
		{
			return this._extensionNamespaces != null && this._extensionNamespaces.Contains(nspace);
		}

		// Token: 0x06002E7A RID: 11898 RVA: 0x0016026F File Offset: 0x0015EE6F
		internal void InsertExcludedNamespace(string nspace)
		{
			if (this._excludedNamespaces == null)
			{
				this._excludedNamespaces = new Hashtable();
			}
			this._excludedNamespaces[nspace] = null;
		}

		// Token: 0x06002E7B RID: 11899 RVA: 0x00160291 File Offset: 0x0015EE91
		internal bool IsExcludedNamespace(string nspace)
		{
			return this._excludedNamespaces != null && this._excludedNamespaces.Contains(nspace);
		}

		// Token: 0x06002E7C RID: 11900 RVA: 0x001602A9 File Offset: 0x0015EEA9
		internal void InsertVariable(VariableAction variable)
		{
			if (this._variables == null)
			{
				this._variables = new Hashtable();
			}
			this._variables[variable.Name] = variable;
		}

		// Token: 0x06002E7D RID: 11901 RVA: 0x001602D0 File Offset: 0x0015EED0
		internal int GetVeriablesCount()
		{
			if (this._variables == null)
			{
				return 0;
			}
			return this._variables.Count;
		}

		// Token: 0x06002E7E RID: 11902 RVA: 0x001602E8 File Offset: 0x0015EEE8
		public VariableAction ResolveVariable(XmlQualifiedName qname)
		{
			for (InputScope inputScope = this; inputScope != null; inputScope = inputScope.Parent)
			{
				if (inputScope.Variables != null)
				{
					VariableAction variableAction = (VariableAction)inputScope.Variables[qname];
					if (variableAction != null)
					{
						return variableAction;
					}
				}
			}
			return null;
		}

		// Token: 0x06002E7F RID: 11903 RVA: 0x00160324 File Offset: 0x0015EF24
		public VariableAction ResolveGlobalVariable(XmlQualifiedName qname)
		{
			InputScope inputScope = null;
			for (InputScope inputScope2 = this; inputScope2 != null; inputScope2 = inputScope2.Parent)
			{
				inputScope = inputScope2;
			}
			return inputScope.ResolveVariable(qname);
		}

		// Token: 0x040019DF RID: 6623
		private InputScope _parent;

		// Token: 0x040019E0 RID: 6624
		private bool _forwardCompatibility;

		// Token: 0x040019E1 RID: 6625
		private bool _canHaveApplyImports;

		// Token: 0x040019E2 RID: 6626
		private Hashtable _variables;

		// Token: 0x040019E3 RID: 6627
		private Hashtable _extensionNamespaces;

		// Token: 0x040019E4 RID: 6628
		private Hashtable _excludedNamespaces;
	}
}
