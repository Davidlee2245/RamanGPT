using System;
using System.Diagnostics.CodeAnalysis;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000481 RID: 1153
	internal class OutputScope : DocumentScope
	{
		// Token: 0x17000CDD RID: 3293
		// (get) Token: 0x06002EE2 RID: 12002 RVA: 0x00161BCE File Offset: 0x001607CE
		internal string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000CDE RID: 3294
		// (get) Token: 0x06002EE3 RID: 12003 RVA: 0x00161BD6 File Offset: 0x001607D6
		internal string Namespace
		{
			get
			{
				return this._nsUri;
			}
		}

		// Token: 0x17000CDF RID: 3295
		// (get) Token: 0x06002EE4 RID: 12004 RVA: 0x00161BDE File Offset: 0x001607DE
		// (set) Token: 0x06002EE5 RID: 12005 RVA: 0x00161BE6 File Offset: 0x001607E6
		internal string Prefix
		{
			get
			{
				return this._prefix;
			}
			set
			{
				this._prefix = value;
			}
		}

		// Token: 0x17000CE0 RID: 3296
		// (get) Token: 0x06002EE6 RID: 12006 RVA: 0x00161BEF File Offset: 0x001607EF
		// (set) Token: 0x06002EE7 RID: 12007 RVA: 0x00161BF7 File Offset: 0x001607F7
		internal XmlSpace Space
		{
			get
			{
				return this._space;
			}
			set
			{
				this._space = value;
			}
		}

		// Token: 0x17000CE1 RID: 3297
		// (get) Token: 0x06002EE8 RID: 12008 RVA: 0x00161C00 File Offset: 0x00160800
		// (set) Token: 0x06002EE9 RID: 12009 RVA: 0x00161C08 File Offset: 0x00160808
		internal string Lang
		{
			get
			{
				return this._lang;
			}
			set
			{
				this._lang = value;
			}
		}

		// Token: 0x17000CE2 RID: 3298
		// (get) Token: 0x06002EEA RID: 12010 RVA: 0x00161C11 File Offset: 0x00160811
		// (set) Token: 0x06002EEB RID: 12011 RVA: 0x00161C19 File Offset: 0x00160819
		internal bool Mixed
		{
			get
			{
				return this._mixed;
			}
			set
			{
				this._mixed = value;
			}
		}

		// Token: 0x17000CE3 RID: 3299
		// (get) Token: 0x06002EEC RID: 12012 RVA: 0x00161C22 File Offset: 0x00160822
		// (set) Token: 0x06002EED RID: 12013 RVA: 0x00161C2A File Offset: 0x0016082A
		internal bool ToCData
		{
			get
			{
				return this._toCData;
			}
			set
			{
				this._toCData = value;
			}
		}

		// Token: 0x17000CE4 RID: 3300
		// (get) Token: 0x06002EEE RID: 12014 RVA: 0x00161C33 File Offset: 0x00160833
		// (set) Token: 0x06002EEF RID: 12015 RVA: 0x00161C3B File Offset: 0x0016083B
		internal HtmlElementProps HtmlElementProps
		{
			get
			{
				return this._htmlElementProps;
			}
			set
			{
				this._htmlElementProps = value;
			}
		}

		// Token: 0x06002EF0 RID: 12016 RVA: 0x00161C44 File Offset: 0x00160844
		internal OutputScope()
		{
			this.Init(string.Empty, string.Empty, string.Empty, XmlSpace.None, string.Empty, false);
		}

		// Token: 0x06002EF1 RID: 12017 RVA: 0x00161C68 File Offset: 0x00160868
		[MemberNotNull("_nsUri")]
		[MemberNotNull("_name")]
		[MemberNotNull("_prefix")]
		[MemberNotNull("_lang")]
		internal void Init(string name, string nspace, string prefix, XmlSpace space, string lang, bool mixed)
		{
			this.scopes = null;
			this._name = name;
			this._nsUri = nspace;
			this._prefix = prefix;
			this._space = space;
			this._lang = lang;
			this._mixed = mixed;
			this._toCData = false;
			this._htmlElementProps = null;
		}

		// Token: 0x06002EF2 RID: 12018 RVA: 0x00161CB8 File Offset: 0x001608B8
		internal bool FindPrefix(string urn, out string prefix)
		{
			for (NamespaceDecl namespaceDecl = this.scopes; namespaceDecl != null; namespaceDecl = namespaceDecl.Next)
			{
				if (Ref.Equal(namespaceDecl.Uri, urn) && namespaceDecl.Prefix != null && namespaceDecl.Prefix.Length > 0)
				{
					prefix = namespaceDecl.Prefix;
					return true;
				}
			}
			prefix = string.Empty;
			return false;
		}

		// Token: 0x04001A1E RID: 6686
		private string _name;

		// Token: 0x04001A1F RID: 6687
		private string _nsUri;

		// Token: 0x04001A20 RID: 6688
		private string _prefix;

		// Token: 0x04001A21 RID: 6689
		private XmlSpace _space;

		// Token: 0x04001A22 RID: 6690
		private string _lang;

		// Token: 0x04001A23 RID: 6691
		private bool _mixed;

		// Token: 0x04001A24 RID: 6692
		private bool _toCData;

		// Token: 0x04001A25 RID: 6693
		private HtmlElementProps _htmlElementProps;
	}
}
