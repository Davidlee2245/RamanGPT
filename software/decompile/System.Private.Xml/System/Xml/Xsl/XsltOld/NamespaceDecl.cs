using System;
using System.Diagnostics.CodeAnalysis;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000478 RID: 1144
	internal class NamespaceDecl
	{
		// Token: 0x17000CC2 RID: 3266
		// (get) Token: 0x06002E96 RID: 11926 RVA: 0x00160660 File Offset: 0x0015F260
		internal string Prefix
		{
			get
			{
				return this._prefix;
			}
		}

		// Token: 0x17000CC3 RID: 3267
		// (get) Token: 0x06002E97 RID: 11927 RVA: 0x00160668 File Offset: 0x0015F268
		internal string Uri
		{
			get
			{
				return this._nsUri;
			}
		}

		// Token: 0x17000CC4 RID: 3268
		// (get) Token: 0x06002E98 RID: 11928 RVA: 0x00160670 File Offset: 0x0015F270
		internal string PrevDefaultNsUri
		{
			get
			{
				return this._prevDefaultNsUri;
			}
		}

		// Token: 0x17000CC5 RID: 3269
		// (get) Token: 0x06002E99 RID: 11929 RVA: 0x00160678 File Offset: 0x0015F278
		internal NamespaceDecl Next
		{
			get
			{
				return this._next;
			}
		}

		// Token: 0x06002E9A RID: 11930 RVA: 0x00160680 File Offset: 0x0015F280
		internal NamespaceDecl(string prefix, string nsUri, string prevDefaultNsUri, NamespaceDecl next)
		{
			this.Init(prefix, nsUri, prevDefaultNsUri, next);
		}

		// Token: 0x06002E9B RID: 11931 RVA: 0x00160693 File Offset: 0x0015F293
		[MemberNotNull("_prefix")]
		[MemberNotNull("_nsUri")]
		[MemberNotNull("_prevDefaultNsUri")]
		internal void Init(string prefix, string nsUri, string prevDefaultNsUri, NamespaceDecl next)
		{
			this._prefix = prefix;
			this._nsUri = nsUri;
			this._prevDefaultNsUri = prevDefaultNsUri;
			this._next = next;
		}

		// Token: 0x040019E9 RID: 6633
		private string _prefix;

		// Token: 0x040019EA RID: 6634
		private string _nsUri;

		// Token: 0x040019EB RID: 6635
		private string _prevDefaultNsUri;

		// Token: 0x040019EC RID: 6636
		private NamespaceDecl _next;
	}
}
