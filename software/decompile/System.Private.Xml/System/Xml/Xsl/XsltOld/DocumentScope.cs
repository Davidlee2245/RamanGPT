using System;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x0200046B RID: 1131
	internal class DocumentScope
	{
		// Token: 0x17000CB0 RID: 3248
		// (get) Token: 0x06002E45 RID: 11845 RVA: 0x0015F19A File Offset: 0x0015DD9A
		internal NamespaceDecl Scopes
		{
			get
			{
				return this.scopes;
			}
		}

		// Token: 0x06002E46 RID: 11846 RVA: 0x0015F1A2 File Offset: 0x0015DDA2
		internal NamespaceDecl AddNamespace(string prefix, string uri, string prevDefaultNsUri)
		{
			this.scopes = new NamespaceDecl(prefix, uri, prevDefaultNsUri, this.scopes);
			return this.scopes;
		}

		// Token: 0x06002E47 RID: 11847 RVA: 0x0015F1C0 File Offset: 0x0015DDC0
		internal string ResolveAtom(string prefix)
		{
			for (NamespaceDecl next = this.scopes; next != null; next = next.Next)
			{
				if (Ref.Equal(next.Prefix, prefix))
				{
					return next.Uri;
				}
			}
			return null;
		}

		// Token: 0x06002E48 RID: 11848 RVA: 0x0015F1F8 File Offset: 0x0015DDF8
		internal string ResolveNonAtom(string prefix)
		{
			for (NamespaceDecl next = this.scopes; next != null; next = next.Next)
			{
				if (next.Prefix == prefix)
				{
					return next.Uri;
				}
			}
			return null;
		}

		// Token: 0x040019C2 RID: 6594
		protected NamespaceDecl scopes;
	}
}
