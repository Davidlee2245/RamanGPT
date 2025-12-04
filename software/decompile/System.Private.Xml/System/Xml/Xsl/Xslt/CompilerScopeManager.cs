using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Xml.Xsl.Qil;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x0200040C RID: 1036
	internal sealed class CompilerScopeManager<V>
	{
		// Token: 0x06002A91 RID: 10897 RVA: 0x00147EF8 File Offset: 0x00146AF8
		public CompilerScopeManager()
		{
			this._records[0].flags = CompilerScopeManager<V>.ScopeFlags.NsDecl;
			this._records[0].ncName = "xml";
			this._records[0].nsUri = "http://www.w3.org/XML/1998/namespace";
		}

		// Token: 0x06002A92 RID: 10898 RVA: 0x00147F58 File Offset: 0x00146B58
		public CompilerScopeManager(KeywordsTable atoms)
		{
			this._records[0].flags = CompilerScopeManager<V>.ScopeFlags.NsDecl;
			this._records[0].ncName = atoms.Xml;
			this._records[0].nsUri = atoms.UriXml;
		}

		// Token: 0x06002A93 RID: 10899 RVA: 0x00147FB9 File Offset: 0x00146BB9
		public void EnterScope()
		{
			this._lastScopes++;
		}

		// Token: 0x06002A94 RID: 10900 RVA: 0x00147FCC File Offset: 0x00146BCC
		public void ExitScope()
		{
			if (0 < this._lastScopes)
			{
				this._lastScopes--;
				return;
			}
			CompilerScopeManager<V>.ScopeRecord[] records;
			int num;
			do
			{
				records = this._records;
				num = this._lastRecord - 1;
				this._lastRecord = num;
			}
			while (records[num].scopeCount == 0);
			this._lastScopes = this._records[this._lastRecord].scopeCount;
			this._lastScopes--;
		}

		// Token: 0x06002A95 RID: 10901 RVA: 0x00148040 File Offset: 0x00146C40
		public bool EnterScope(NsDecl nsDecl)
		{
			this._lastScopes++;
			bool result = false;
			bool flag = false;
			while (nsDecl != null)
			{
				if (nsDecl.NsUri == null)
				{
					flag = true;
				}
				else if (nsDecl.Prefix == null)
				{
					this.AddExNamespace(nsDecl.NsUri);
				}
				else
				{
					result = true;
					this.AddNsDeclaration(nsDecl.Prefix, nsDecl.NsUri);
				}
				nsDecl = nsDecl.Prev;
			}
			if (flag)
			{
				this.AddExNamespace(null);
			}
			return result;
		}

		// Token: 0x06002A96 RID: 10902 RVA: 0x001480B0 File Offset: 0x00146CB0
		private void AddRecord()
		{
			this._records[this._lastRecord].scopeCount = this._lastScopes;
			int num = this._lastRecord + 1;
			this._lastRecord = num;
			if (num == this._records.Length)
			{
				CompilerScopeManager<V>.ScopeRecord[] array = new CompilerScopeManager<V>.ScopeRecord[this._lastRecord * 2];
				Array.Copy(this._records, array, this._lastRecord);
				this._records = array;
			}
			this._lastScopes = 0;
		}

		// Token: 0x06002A97 RID: 10903 RVA: 0x00148124 File Offset: 0x00146D24
		private void AddRecord(CompilerScopeManager<V>.ScopeFlags flag, string ncName, string uri, [AllowNull] V value)
		{
			CompilerScopeManager<V>.ScopeFlags scopeFlags = this._records[this._lastRecord].flags;
			if (this._lastScopes != 0 || (scopeFlags & CompilerScopeManager<V>.ScopeFlags.ExclusiveFlags) != (CompilerScopeManager<V>.ScopeFlags)0)
			{
				this.AddRecord();
				scopeFlags &= CompilerScopeManager<V>.ScopeFlags.InheritedFlags;
			}
			this._records[this._lastRecord].flags = (scopeFlags | flag);
			this._records[this._lastRecord].ncName = ncName;
			this._records[this._lastRecord].nsUri = uri;
			this._records[this._lastRecord].value = value;
		}

		// Token: 0x06002A98 RID: 10904 RVA: 0x001481C8 File Offset: 0x00146DC8
		private void SetFlag(CompilerScopeManager<V>.ScopeFlags flag, bool value)
		{
			CompilerScopeManager<V>.ScopeFlags scopeFlags = this._records[this._lastRecord].flags;
			if ((scopeFlags & flag) > (CompilerScopeManager<V>.ScopeFlags)0 != value)
			{
				if (this._lastScopes != 0)
				{
					this.AddRecord();
					scopeFlags &= CompilerScopeManager<V>.ScopeFlags.InheritedFlags;
				}
				if (flag == CompilerScopeManager<V>.ScopeFlags.CanHaveApplyImports)
				{
					scopeFlags ^= flag;
				}
				else
				{
					scopeFlags &= (CompilerScopeManager<V>.ScopeFlags)(-4);
					if (value)
					{
						scopeFlags |= flag;
					}
				}
				this._records[this._lastRecord].flags = scopeFlags;
			}
		}

		// Token: 0x06002A99 RID: 10905 RVA: 0x00148239 File Offset: 0x00146E39
		public void AddVariable(QilName varName, V value)
		{
			this.AddRecord(CompilerScopeManager<V>.ScopeFlags.Variable, varName.LocalName, varName.NamespaceUri, value);
		}

		// Token: 0x06002A9A RID: 10906 RVA: 0x00148250 File Offset: 0x00146E50
		private string LookupNamespace(string prefix, int from, int to)
		{
			int num = from;
			while (to <= num)
			{
				string a;
				string result;
				CompilerScopeManager<V>.ScopeFlags name = CompilerScopeManager<V>.GetName(ref this._records[num], out a, out result);
				if ((name & CompilerScopeManager<V>.ScopeFlags.NsDecl) != (CompilerScopeManager<V>.ScopeFlags)0 && a == prefix)
				{
					return result;
				}
				num--;
			}
			return null;
		}

		// Token: 0x06002A9B RID: 10907 RVA: 0x00148291 File Offset: 0x00146E91
		public string LookupNamespace(string prefix)
		{
			return this.LookupNamespace(prefix, this._lastRecord, 0);
		}

		// Token: 0x06002A9C RID: 10908 RVA: 0x001482A1 File Offset: 0x00146EA1
		private static CompilerScopeManager<V>.ScopeFlags GetName(ref CompilerScopeManager<V>.ScopeRecord re, out string prefix, out string nsUri)
		{
			prefix = re.ncName;
			nsUri = re.nsUri;
			return re.flags;
		}

		// Token: 0x06002A9D RID: 10909 RVA: 0x001482BC File Offset: 0x00146EBC
		public void AddNsDeclaration(string prefix, string nsUri)
		{
			this.AddRecord(CompilerScopeManager<V>.ScopeFlags.NsDecl, prefix, nsUri, default(V));
		}

		// Token: 0x06002A9E RID: 10910 RVA: 0x001482DC File Offset: 0x00146EDC
		public void AddExNamespace(string nsUri)
		{
			this.AddRecord(CompilerScopeManager<V>.ScopeFlags.NsExcl, null, nsUri, default(V));
		}

		// Token: 0x06002A9F RID: 10911 RVA: 0x001482FC File Offset: 0x00146EFC
		public bool IsExNamespace(string nsUri)
		{
			int num = 0;
			int num2 = this._lastRecord;
			while (0 <= num2)
			{
				string b;
				string text;
				CompilerScopeManager<V>.ScopeFlags name = CompilerScopeManager<V>.GetName(ref this._records[num2], out b, out text);
				if ((name & CompilerScopeManager<V>.ScopeFlags.NsExcl) != (CompilerScopeManager<V>.ScopeFlags)0)
				{
					if (text == nsUri)
					{
						return true;
					}
					if (text == null)
					{
						num = num2;
					}
				}
				else if (num != 0 && (name & CompilerScopeManager<V>.ScopeFlags.NsDecl) != (CompilerScopeManager<V>.ScopeFlags)0 && text == nsUri)
				{
					bool flag = false;
					for (int i = num2 + 1; i < num; i++)
					{
						string a;
						string text2;
						CompilerScopeManager<V>.ScopeFlags name2 = CompilerScopeManager<V>.GetName(ref this._records[i], out a, out text2);
						if ((name & CompilerScopeManager<V>.ScopeFlags.NsDecl) != (CompilerScopeManager<V>.ScopeFlags)0 && a == b)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						return true;
					}
				}
				num2--;
			}
			return false;
		}

		// Token: 0x06002AA0 RID: 10912 RVA: 0x001483B0 File Offset: 0x00146FB0
		private int SearchVariable(string localName, string uri)
		{
			int num = this._lastRecord;
			while (0 <= num)
			{
				string a;
				string a2;
				CompilerScopeManager<V>.ScopeFlags name = CompilerScopeManager<V>.GetName(ref this._records[num], out a, out a2);
				if ((name & CompilerScopeManager<V>.ScopeFlags.Variable) != (CompilerScopeManager<V>.ScopeFlags)0 && a == localName && a2 == uri)
				{
					return num;
				}
				num--;
			}
			return -1;
		}

		// Token: 0x06002AA1 RID: 10913 RVA: 0x00148400 File Offset: 0x00147000
		[return: MaybeNull]
		public V LookupVariable(string localName, string uri)
		{
			int num = this.SearchVariable(localName, uri);
			if (num >= 0)
			{
				return this._records[num].value;
			}
			return default(V);
		}

		// Token: 0x06002AA2 RID: 10914 RVA: 0x00148438 File Offset: 0x00147038
		public bool IsLocalVariable(string localName, string uri)
		{
			int num = this.SearchVariable(localName, uri);
			while (0 <= --num)
			{
				if (this._records[num].scopeCount != 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x06002AA3 RID: 10915 RVA: 0x0014846E File Offset: 0x0014706E
		// (set) Token: 0x06002AA4 RID: 10916 RVA: 0x0014848B File Offset: 0x0014708B
		public bool ForwardCompatibility
		{
			get
			{
				return (this._records[this._lastRecord].flags & CompilerScopeManager<V>.ScopeFlags.ForwardCompatibility) > (CompilerScopeManager<V>.ScopeFlags)0;
			}
			set
			{
				this.SetFlag(CompilerScopeManager<V>.ScopeFlags.ForwardCompatibility, value);
			}
		}

		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x06002AA5 RID: 10917 RVA: 0x00148495 File Offset: 0x00147095
		// (set) Token: 0x06002AA6 RID: 10918 RVA: 0x001484B2 File Offset: 0x001470B2
		public bool BackwardCompatibility
		{
			get
			{
				return (this._records[this._lastRecord].flags & CompilerScopeManager<V>.ScopeFlags.BackwardCompatibility) > (CompilerScopeManager<V>.ScopeFlags)0;
			}
			set
			{
				this.SetFlag(CompilerScopeManager<V>.ScopeFlags.BackwardCompatibility, value);
			}
		}

		// Token: 0x17000C64 RID: 3172
		// (get) Token: 0x06002AA7 RID: 10919 RVA: 0x001484BC File Offset: 0x001470BC
		// (set) Token: 0x06002AA8 RID: 10920 RVA: 0x001484D9 File Offset: 0x001470D9
		public bool CanHaveApplyImports
		{
			get
			{
				return (this._records[this._lastRecord].flags & CompilerScopeManager<V>.ScopeFlags.CanHaveApplyImports) > (CompilerScopeManager<V>.ScopeFlags)0;
			}
			set
			{
				this.SetFlag(CompilerScopeManager<V>.ScopeFlags.CanHaveApplyImports, value);
			}
		}

		// Token: 0x06002AA9 RID: 10921 RVA: 0x001484E3 File Offset: 0x001470E3
		internal IEnumerable<CompilerScopeManager<V>.ScopeRecord> GetActiveRecords()
		{
			int currentRecord = this._lastRecord + 1;
			for (;;)
			{
				int num = 0;
				int num2 = currentRecord - 1;
				currentRecord = num2;
				if (num >= num2)
				{
					break;
				}
				if (!this._records[currentRecord].IsNamespace || this.LookupNamespace(this._records[currentRecord].ncName, this._lastRecord, currentRecord + 1) == null)
				{
					yield return this._records[currentRecord];
				}
			}
			yield break;
		}

		// Token: 0x06002AAA RID: 10922 RVA: 0x001484F3 File Offset: 0x001470F3
		public CompilerScopeManager<V>.NamespaceEnumerator GetEnumerator()
		{
			return new CompilerScopeManager<V>.NamespaceEnumerator(this);
		}

		// Token: 0x0400177B RID: 6011
		private CompilerScopeManager<V>.ScopeRecord[] _records = new CompilerScopeManager<V>.ScopeRecord[32];

		// Token: 0x0400177C RID: 6012
		private int _lastRecord;

		// Token: 0x0400177D RID: 6013
		private int _lastScopes;

		// Token: 0x0200040D RID: 1037
		public enum ScopeFlags
		{
			// Token: 0x0400177F RID: 6015
			BackwardCompatibility = 1,
			// Token: 0x04001780 RID: 6016
			ForwardCompatibility,
			// Token: 0x04001781 RID: 6017
			CanHaveApplyImports = 4,
			// Token: 0x04001782 RID: 6018
			NsDecl = 16,
			// Token: 0x04001783 RID: 6019
			NsExcl = 32,
			// Token: 0x04001784 RID: 6020
			Variable = 64,
			// Token: 0x04001785 RID: 6021
			CompatibilityFlags = 3,
			// Token: 0x04001786 RID: 6022
			InheritedFlags = 7,
			// Token: 0x04001787 RID: 6023
			ExclusiveFlags = 112
		}

		// Token: 0x0200040E RID: 1038
		public struct ScopeRecord
		{
			// Token: 0x17000C65 RID: 3173
			// (get) Token: 0x06002AAB RID: 10923 RVA: 0x001484FB File Offset: 0x001470FB
			public bool IsVariable
			{
				get
				{
					return (this.flags & CompilerScopeManager<V>.ScopeFlags.Variable) > (CompilerScopeManager<V>.ScopeFlags)0;
				}
			}

			// Token: 0x17000C66 RID: 3174
			// (get) Token: 0x06002AAC RID: 10924 RVA: 0x00148509 File Offset: 0x00147109
			public bool IsNamespace
			{
				get
				{
					return (this.flags & CompilerScopeManager<V>.ScopeFlags.NsDecl) > (CompilerScopeManager<V>.ScopeFlags)0;
				}
			}

			// Token: 0x04001788 RID: 6024
			public int scopeCount;

			// Token: 0x04001789 RID: 6025
			public CompilerScopeManager<V>.ScopeFlags flags;

			// Token: 0x0400178A RID: 6026
			public string ncName;

			// Token: 0x0400178B RID: 6027
			public string nsUri;

			// Token: 0x0400178C RID: 6028
			[AllowNull]
			public V value;
		}

		// Token: 0x0200040F RID: 1039
		internal struct NamespaceEnumerator
		{
			// Token: 0x06002AAD RID: 10925 RVA: 0x00148517 File Offset: 0x00147117
			public NamespaceEnumerator(CompilerScopeManager<V> scope)
			{
				this._scope = scope;
				this._lastRecord = scope._lastRecord;
				this._currentRecord = this._lastRecord + 1;
			}

			// Token: 0x06002AAE RID: 10926 RVA: 0x0014853C File Offset: 0x0014713C
			public bool MoveNext()
			{
				do
				{
					int num = 0;
					int num2 = this._currentRecord - 1;
					this._currentRecord = num2;
					if (num >= num2)
					{
						return false;
					}
				}
				while (!this._scope._records[this._currentRecord].IsNamespace || this._scope.LookupNamespace(this._scope._records[this._currentRecord].ncName, this._lastRecord, this._currentRecord + 1) != null);
				return true;
			}

			// Token: 0x17000C67 RID: 3175
			// (get) Token: 0x06002AAF RID: 10927 RVA: 0x001485B5 File Offset: 0x001471B5
			public CompilerScopeManager<V>.ScopeRecord Current
			{
				get
				{
					return this._scope._records[this._currentRecord];
				}
			}

			// Token: 0x0400178D RID: 6029
			private readonly CompilerScopeManager<V> _scope;

			// Token: 0x0400178E RID: 6030
			private readonly int _lastRecord;

			// Token: 0x0400178F RID: 6031
			private int _currentRecord;
		}
	}
}
