using System;
using System.Collections.Generic;
using System.Xaml;

namespace MS.Internal.Xaml.Parser
{
	// Token: 0x020000C9 RID: 201
	internal class NamespacePrefixLookup : INamespacePrefixLookup
	{
		// Token: 0x060008D1 RID: 2257 RVA: 0x00038404 File Offset: 0x00037204
		public NamespacePrefixLookup(out IEnumerable<NamespaceDeclaration> newNamespaces, Func<string, string> nsResolver)
		{
			newNamespaces = (this._newNamespaces = new List<NamespaceDeclaration>());
			this._nsResolver = nsResolver;
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x00038430 File Offset: 0x00037230
		public string LookupPrefix(string ns)
		{
			string text;
			do
			{
				string str = "prefix";
				int num = this.n;
				this.n = num + 1;
				text = str + num.ToString();
			}
			while (this._nsResolver(text) != null);
			this._newNamespaces.Add(new NamespaceDeclaration(ns, text));
			return text;
		}

		// Token: 0x0400043B RID: 1083
		private readonly List<NamespaceDeclaration> _newNamespaces;

		// Token: 0x0400043C RID: 1084
		private readonly Func<string, string> _nsResolver;

		// Token: 0x0400043D RID: 1085
		private int n;
	}
}
