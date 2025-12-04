using System;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000480 RID: 1152
	internal class OutKeywords
	{
		// Token: 0x06002EDA RID: 11994 RVA: 0x00161B0C File Offset: 0x0016070C
		internal OutKeywords(XmlNameTable nameTable)
		{
			this._AtomEmpty = nameTable.Add(string.Empty);
			this._AtomLang = nameTable.Add("lang");
			this._AtomSpace = nameTable.Add("space");
			this._AtomXmlns = nameTable.Add("xmlns");
			this._AtomXml = nameTable.Add("xml");
			this._AtomXmlNamespace = nameTable.Add("http://www.w3.org/XML/1998/namespace");
			this._AtomXmlnsNamespace = nameTable.Add("http://www.w3.org/2000/xmlns/");
		}

		// Token: 0x17000CD6 RID: 3286
		// (get) Token: 0x06002EDB RID: 11995 RVA: 0x00161B96 File Offset: 0x00160796
		internal string Empty
		{
			get
			{
				return this._AtomEmpty;
			}
		}

		// Token: 0x17000CD7 RID: 3287
		// (get) Token: 0x06002EDC RID: 11996 RVA: 0x00161B9E File Offset: 0x0016079E
		internal string Lang
		{
			get
			{
				return this._AtomLang;
			}
		}

		// Token: 0x17000CD8 RID: 3288
		// (get) Token: 0x06002EDD RID: 11997 RVA: 0x00161BA6 File Offset: 0x001607A6
		internal string Space
		{
			get
			{
				return this._AtomSpace;
			}
		}

		// Token: 0x17000CD9 RID: 3289
		// (get) Token: 0x06002EDE RID: 11998 RVA: 0x00161BAE File Offset: 0x001607AE
		internal string Xmlns
		{
			get
			{
				return this._AtomXmlns;
			}
		}

		// Token: 0x17000CDA RID: 3290
		// (get) Token: 0x06002EDF RID: 11999 RVA: 0x00161BB6 File Offset: 0x001607B6
		internal string Xml
		{
			get
			{
				return this._AtomXml;
			}
		}

		// Token: 0x17000CDB RID: 3291
		// (get) Token: 0x06002EE0 RID: 12000 RVA: 0x00161BBE File Offset: 0x001607BE
		internal string XmlNamespace
		{
			get
			{
				return this._AtomXmlNamespace;
			}
		}

		// Token: 0x17000CDC RID: 3292
		// (get) Token: 0x06002EE1 RID: 12001 RVA: 0x00161BC6 File Offset: 0x001607C6
		internal string XmlnsNamespace
		{
			get
			{
				return this._AtomXmlnsNamespace;
			}
		}

		// Token: 0x04001A17 RID: 6679
		private readonly string _AtomEmpty;

		// Token: 0x04001A18 RID: 6680
		private readonly string _AtomLang;

		// Token: 0x04001A19 RID: 6681
		private readonly string _AtomSpace;

		// Token: 0x04001A1A RID: 6682
		private readonly string _AtomXmlns;

		// Token: 0x04001A1B RID: 6683
		private readonly string _AtomXml;

		// Token: 0x04001A1C RID: 6684
		private readonly string _AtomXmlNamespace;

		// Token: 0x04001A1D RID: 6685
		private readonly string _AtomXmlnsNamespace;
	}
}
