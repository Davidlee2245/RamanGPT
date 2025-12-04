using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace System.Xml
{
	// Token: 0x0200014E RID: 334
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlParserContext
	{
		// Token: 0x06000F34 RID: 3892 RVA: 0x000A7AF8 File Offset: 0x000A66F8
		[NullableContext(2)]
		public XmlParserContext(XmlNameTable nt, XmlNamespaceManager nsMgr, string xmlLang, XmlSpace xmlSpace) : this(nt, nsMgr, null, null, null, null, string.Empty, xmlLang, xmlSpace)
		{
		}

		// Token: 0x06000F35 RID: 3893 RVA: 0x000A7B1C File Offset: 0x000A671C
		[NullableContext(2)]
		public XmlParserContext(XmlNameTable nt, XmlNamespaceManager nsMgr, string xmlLang, XmlSpace xmlSpace, Encoding enc) : this(nt, nsMgr, null, null, null, null, string.Empty, xmlLang, xmlSpace, enc)
		{
		}

		// Token: 0x06000F36 RID: 3894 RVA: 0x000A7B40 File Offset: 0x000A6740
		[NullableContext(2)]
		public XmlParserContext(XmlNameTable nt, XmlNamespaceManager nsMgr, string docTypeName, string pubId, string sysId, string internalSubset, string baseURI, string xmlLang, XmlSpace xmlSpace) : this(nt, nsMgr, docTypeName, pubId, sysId, internalSubset, baseURI, xmlLang, xmlSpace, null)
		{
		}

		// Token: 0x06000F37 RID: 3895 RVA: 0x000A7B64 File Offset: 0x000A6764
		[NullableContext(2)]
		public XmlParserContext(XmlNameTable nt, XmlNamespaceManager nsMgr, string docTypeName, string pubId, string sysId, string internalSubset, string baseURI, string xmlLang, XmlSpace xmlSpace, Encoding enc)
		{
			if (nsMgr != null)
			{
				if (nt == null)
				{
					this._nt = nsMgr.NameTable;
				}
				else
				{
					if (nt != nsMgr.NameTable)
					{
						throw new XmlException(SR.Xml_NotSameNametable, string.Empty);
					}
					this._nt = nt;
				}
			}
			else
			{
				this._nt = nt;
			}
			this._nsMgr = nsMgr;
			this._docTypeName = ((docTypeName == null) ? string.Empty : docTypeName);
			this._pubId = ((pubId == null) ? string.Empty : pubId);
			this._sysId = ((sysId == null) ? string.Empty : sysId);
			this._internalSubset = ((internalSubset == null) ? string.Empty : internalSubset);
			this._baseURI = ((baseURI == null) ? string.Empty : baseURI);
			this._xmlLang = ((xmlLang == null) ? string.Empty : xmlLang);
			this._xmlSpace = xmlSpace;
			this._encoding = enc;
		}

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06000F38 RID: 3896 RVA: 0x000A7C7D File Offset: 0x000A687D
		// (set) Token: 0x06000F39 RID: 3897 RVA: 0x000A7C85 File Offset: 0x000A6885
		[Nullable(2)]
		public XmlNameTable NameTable
		{
			[NullableContext(2)]
			get
			{
				return this._nt;
			}
			[NullableContext(2)]
			set
			{
				this._nt = value;
			}
		}

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06000F3A RID: 3898 RVA: 0x000A7C8E File Offset: 0x000A688E
		// (set) Token: 0x06000F3B RID: 3899 RVA: 0x000A7C96 File Offset: 0x000A6896
		[Nullable(2)]
		public XmlNamespaceManager NamespaceManager
		{
			[NullableContext(2)]
			get
			{
				return this._nsMgr;
			}
			[NullableContext(2)]
			set
			{
				this._nsMgr = value;
			}
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06000F3C RID: 3900 RVA: 0x000A7C9F File Offset: 0x000A689F
		// (set) Token: 0x06000F3D RID: 3901 RVA: 0x000A7CA7 File Offset: 0x000A68A7
		public string DocTypeName
		{
			get
			{
				return this._docTypeName;
			}
			[param: AllowNull]
			set
			{
				this._docTypeName = ((value == null) ? string.Empty : value);
			}
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06000F3E RID: 3902 RVA: 0x000A7CBA File Offset: 0x000A68BA
		// (set) Token: 0x06000F3F RID: 3903 RVA: 0x000A7CC2 File Offset: 0x000A68C2
		public string PublicId
		{
			get
			{
				return this._pubId;
			}
			[param: AllowNull]
			set
			{
				this._pubId = ((value == null) ? string.Empty : value);
			}
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06000F40 RID: 3904 RVA: 0x000A7CD5 File Offset: 0x000A68D5
		// (set) Token: 0x06000F41 RID: 3905 RVA: 0x000A7CDD File Offset: 0x000A68DD
		public string SystemId
		{
			get
			{
				return this._sysId;
			}
			[param: AllowNull]
			set
			{
				this._sysId = ((value == null) ? string.Empty : value);
			}
		}

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06000F42 RID: 3906 RVA: 0x000A7CF0 File Offset: 0x000A68F0
		// (set) Token: 0x06000F43 RID: 3907 RVA: 0x000A7CF8 File Offset: 0x000A68F8
		public string BaseURI
		{
			get
			{
				return this._baseURI;
			}
			[param: AllowNull]
			set
			{
				this._baseURI = ((value == null) ? string.Empty : value);
			}
		}

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06000F44 RID: 3908 RVA: 0x000A7D0B File Offset: 0x000A690B
		// (set) Token: 0x06000F45 RID: 3909 RVA: 0x000A7D13 File Offset: 0x000A6913
		public string InternalSubset
		{
			get
			{
				return this._internalSubset;
			}
			[param: AllowNull]
			set
			{
				this._internalSubset = ((value == null) ? string.Empty : value);
			}
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06000F46 RID: 3910 RVA: 0x000A7D26 File Offset: 0x000A6926
		// (set) Token: 0x06000F47 RID: 3911 RVA: 0x000A7D2E File Offset: 0x000A692E
		public string XmlLang
		{
			get
			{
				return this._xmlLang;
			}
			[param: AllowNull]
			set
			{
				this._xmlLang = ((value == null) ? string.Empty : value);
			}
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06000F48 RID: 3912 RVA: 0x000A7D41 File Offset: 0x000A6941
		// (set) Token: 0x06000F49 RID: 3913 RVA: 0x000A7D49 File Offset: 0x000A6949
		public XmlSpace XmlSpace
		{
			get
			{
				return this._xmlSpace;
			}
			set
			{
				this._xmlSpace = value;
			}
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06000F4A RID: 3914 RVA: 0x000A7D52 File Offset: 0x000A6952
		// (set) Token: 0x06000F4B RID: 3915 RVA: 0x000A7D5A File Offset: 0x000A695A
		[Nullable(2)]
		public Encoding Encoding
		{
			[NullableContext(2)]
			get
			{
				return this._encoding;
			}
			[NullableContext(2)]
			set
			{
				this._encoding = value;
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06000F4C RID: 3916 RVA: 0x000A7D63 File Offset: 0x000A6963
		internal bool HasDtdInfo
		{
			get
			{
				return this._internalSubset != string.Empty || this._pubId != string.Empty || this._sysId != string.Empty;
			}
		}

		// Token: 0x04000640 RID: 1600
		private XmlNameTable _nt;

		// Token: 0x04000641 RID: 1601
		private XmlNamespaceManager _nsMgr;

		// Token: 0x04000642 RID: 1602
		private string _docTypeName = string.Empty;

		// Token: 0x04000643 RID: 1603
		private string _pubId = string.Empty;

		// Token: 0x04000644 RID: 1604
		private string _sysId = string.Empty;

		// Token: 0x04000645 RID: 1605
		private string _internalSubset = string.Empty;

		// Token: 0x04000646 RID: 1606
		private string _xmlLang = string.Empty;

		// Token: 0x04000647 RID: 1607
		private XmlSpace _xmlSpace;

		// Token: 0x04000648 RID: 1608
		private string _baseURI = string.Empty;

		// Token: 0x04000649 RID: 1609
		private Encoding _encoding;
	}
}
