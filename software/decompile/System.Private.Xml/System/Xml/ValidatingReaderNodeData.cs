using System;
using System.Diagnostics.CodeAnalysis;

namespace System.Xml
{
	// Token: 0x02000136 RID: 310
	internal class ValidatingReaderNodeData
	{
		// Token: 0x06000D7C RID: 3452 RVA: 0x000A256B File Offset: 0x000A116B
		public ValidatingReaderNodeData()
		{
			this.Clear(XmlNodeType.None);
		}

		// Token: 0x06000D7D RID: 3453 RVA: 0x000A257A File Offset: 0x000A117A
		public ValidatingReaderNodeData(XmlNodeType nodeType)
		{
			this.Clear(nodeType);
		}

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x06000D7E RID: 3454 RVA: 0x000A2589 File Offset: 0x000A1189
		// (set) Token: 0x06000D7F RID: 3455 RVA: 0x000A2591 File Offset: 0x000A1191
		public string LocalName
		{
			get
			{
				return this._localName;
			}
			set
			{
				this._localName = value;
			}
		}

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x06000D80 RID: 3456 RVA: 0x000A259A File Offset: 0x000A119A
		// (set) Token: 0x06000D81 RID: 3457 RVA: 0x000A25A2 File Offset: 0x000A11A2
		public string Namespace
		{
			get
			{
				return this._namespaceUri;
			}
			set
			{
				this._namespaceUri = value;
			}
		}

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06000D82 RID: 3458 RVA: 0x000A25AB File Offset: 0x000A11AB
		// (set) Token: 0x06000D83 RID: 3459 RVA: 0x000A25B3 File Offset: 0x000A11B3
		public string Prefix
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

		// Token: 0x06000D84 RID: 3460 RVA: 0x000A25BC File Offset: 0x000A11BC
		public string GetAtomizedNameWPrefix(XmlNameTable nameTable)
		{
			if (this._nameWPrefix == null)
			{
				if (this._prefix.Length == 0)
				{
					this._nameWPrefix = this._localName;
				}
				else
				{
					this._nameWPrefix = nameTable.Add(this._prefix + ":" + this._localName);
				}
			}
			return this._nameWPrefix;
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06000D85 RID: 3461 RVA: 0x000A2614 File Offset: 0x000A1214
		// (set) Token: 0x06000D86 RID: 3462 RVA: 0x000A261C File Offset: 0x000A121C
		public int Depth
		{
			get
			{
				return this._depth;
			}
			set
			{
				this._depth = value;
			}
		}

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x06000D87 RID: 3463 RVA: 0x000A2625 File Offset: 0x000A1225
		// (set) Token: 0x06000D88 RID: 3464 RVA: 0x000A262D File Offset: 0x000A122D
		public string RawValue
		{
			get
			{
				return this._rawValue;
			}
			set
			{
				this._rawValue = value;
			}
		}

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x06000D89 RID: 3465 RVA: 0x000A2636 File Offset: 0x000A1236
		public string OriginalStringValue
		{
			get
			{
				return this._originalStringValue;
			}
		}

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06000D8A RID: 3466 RVA: 0x000A263E File Offset: 0x000A123E
		// (set) Token: 0x06000D8B RID: 3467 RVA: 0x000A2646 File Offset: 0x000A1246
		public XmlNodeType NodeType
		{
			get
			{
				return this._nodeType;
			}
			set
			{
				this._nodeType = value;
			}
		}

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06000D8C RID: 3468 RVA: 0x000A264F File Offset: 0x000A124F
		// (set) Token: 0x06000D8D RID: 3469 RVA: 0x000A2657 File Offset: 0x000A1257
		public AttributePSVIInfo AttInfo
		{
			get
			{
				return this._attributePSVIInfo;
			}
			set
			{
				this._attributePSVIInfo = value;
			}
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x06000D8E RID: 3470 RVA: 0x000A2660 File Offset: 0x000A1260
		public int LineNumber
		{
			get
			{
				return this._lineNo;
			}
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06000D8F RID: 3471 RVA: 0x000A2668 File Offset: 0x000A1268
		public int LinePosition
		{
			get
			{
				return this._linePos;
			}
		}

		// Token: 0x06000D90 RID: 3472 RVA: 0x000A2670 File Offset: 0x000A1270
		[MemberNotNull("_localName")]
		[MemberNotNull("_prefix")]
		[MemberNotNull("_namespaceUri")]
		[MemberNotNull("_rawValue")]
		internal void Clear(XmlNodeType nodeType)
		{
			this._nodeType = nodeType;
			this._localName = string.Empty;
			this._prefix = string.Empty;
			this._namespaceUri = string.Empty;
			this._rawValue = string.Empty;
			if (this._attributePSVIInfo != null)
			{
				this._attributePSVIInfo.Reset();
			}
			this._nameWPrefix = null;
			this._lineNo = 0;
			this._linePos = 0;
		}

		// Token: 0x06000D91 RID: 3473 RVA: 0x000A26D8 File Offset: 0x000A12D8
		internal void SetLineInfo(int lineNo, int linePos)
		{
			this._lineNo = lineNo;
			this._linePos = linePos;
		}

		// Token: 0x06000D92 RID: 3474 RVA: 0x000A26E8 File Offset: 0x000A12E8
		internal void SetLineInfo(IXmlLineInfo lineInfo)
		{
			if (lineInfo != null)
			{
				this._lineNo = lineInfo.LineNumber;
				this._linePos = lineInfo.LinePosition;
			}
		}

		// Token: 0x06000D93 RID: 3475 RVA: 0x000A2705 File Offset: 0x000A1305
		internal void SetItemData(string localName, string prefix, string ns, int depth)
		{
			this._localName = localName;
			this._prefix = prefix;
			this._namespaceUri = ns;
			this._depth = depth;
			this._rawValue = string.Empty;
		}

		// Token: 0x06000D94 RID: 3476 RVA: 0x000A272F File Offset: 0x000A132F
		internal void SetItemData(string value)
		{
			this.SetItemData(value, value);
		}

		// Token: 0x06000D95 RID: 3477 RVA: 0x000A2739 File Offset: 0x000A1339
		internal void SetItemData(string value, string originalStringValue)
		{
			this._rawValue = value;
			this._originalStringValue = originalStringValue;
		}

		// Token: 0x040005B6 RID: 1462
		private string _localName;

		// Token: 0x040005B7 RID: 1463
		private string _namespaceUri;

		// Token: 0x040005B8 RID: 1464
		private string _prefix;

		// Token: 0x040005B9 RID: 1465
		private string _nameWPrefix;

		// Token: 0x040005BA RID: 1466
		private string _rawValue;

		// Token: 0x040005BB RID: 1467
		private string _originalStringValue;

		// Token: 0x040005BC RID: 1468
		private int _depth;

		// Token: 0x040005BD RID: 1469
		private AttributePSVIInfo _attributePSVIInfo;

		// Token: 0x040005BE RID: 1470
		private XmlNodeType _nodeType;

		// Token: 0x040005BF RID: 1471
		private int _lineNo;

		// Token: 0x040005C0 RID: 1472
		private int _linePos;
	}
}
