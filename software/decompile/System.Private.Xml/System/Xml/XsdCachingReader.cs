using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x02000238 RID: 568
	internal class XsdCachingReader : XmlReader, IXmlLineInfo
	{
		// Token: 0x060017BB RID: 6075 RVA: 0x000E35FA File Offset: 0x000E21FA
		internal XsdCachingReader(XmlReader reader, IXmlLineInfo lineInfo, CachingEventHandler handlerMethod)
		{
			this._coreReader = reader;
			this._lineInfo = lineInfo;
			this._cacheHandler = handlerMethod;
			this._attributeEvents = new ValidatingReaderNodeData[8];
			this._contentEvents = new ValidatingReaderNodeData[4];
			this.Init();
		}

		// Token: 0x060017BC RID: 6076 RVA: 0x000E3638 File Offset: 0x000E2238
		[MemberNotNull("_coreReaderNameTable")]
		private void Init()
		{
			this._coreReaderNameTable = this._coreReader.NameTable;
			this._cacheState = XsdCachingReader.CachingReaderState.Init;
			this._contentIndex = 0;
			this._currentAttrIndex = -1;
			this._currentContentIndex = -1;
			this._attributeCount = 0;
			this._cachedNode = null;
			this._readAhead = false;
			if (this._coreReader.NodeType == XmlNodeType.Element)
			{
				ValidatingReaderNodeData validatingReaderNodeData = this.AddContent(this._coreReader.NodeType);
				validatingReaderNodeData.SetItemData(this._coreReader.LocalName, this._coreReader.Prefix, this._coreReader.NamespaceURI, this._coreReader.Depth);
				validatingReaderNodeData.SetLineInfo(this._lineInfo);
				this.RecordAttributes();
			}
		}

		// Token: 0x060017BD RID: 6077 RVA: 0x000E36EB File Offset: 0x000E22EB
		internal void Reset(XmlReader reader)
		{
			this._coreReader = reader;
			this.Init();
		}

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x060017BE RID: 6078 RVA: 0x000E36FA File Offset: 0x000E22FA
		public override XmlReaderSettings Settings
		{
			get
			{
				return this._coreReader.Settings;
			}
		}

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x060017BF RID: 6079 RVA: 0x000E3707 File Offset: 0x000E2307
		public override XmlNodeType NodeType
		{
			get
			{
				return this._cachedNode.NodeType;
			}
		}

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x060017C0 RID: 6080 RVA: 0x000E3714 File Offset: 0x000E2314
		public override string Name
		{
			get
			{
				return this._cachedNode.GetAtomizedNameWPrefix(this._coreReaderNameTable);
			}
		}

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x060017C1 RID: 6081 RVA: 0x000E3727 File Offset: 0x000E2327
		public override string LocalName
		{
			get
			{
				return this._cachedNode.LocalName;
			}
		}

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x060017C2 RID: 6082 RVA: 0x000E3734 File Offset: 0x000E2334
		public override string NamespaceURI
		{
			get
			{
				return this._cachedNode.Namespace;
			}
		}

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x060017C3 RID: 6083 RVA: 0x000E3741 File Offset: 0x000E2341
		public override string Prefix
		{
			get
			{
				return this._cachedNode.Prefix;
			}
		}

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x060017C4 RID: 6084 RVA: 0x000E374E File Offset: 0x000E234E
		public override bool HasValue
		{
			get
			{
				return XmlReader.HasValueInternal(this._cachedNode.NodeType);
			}
		}

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x060017C5 RID: 6085 RVA: 0x000E3760 File Offset: 0x000E2360
		public override string Value
		{
			get
			{
				if (!this._returnOriginalStringValues)
				{
					return this._cachedNode.RawValue;
				}
				return this._cachedNode.OriginalStringValue;
			}
		}

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x060017C6 RID: 6086 RVA: 0x000E3781 File Offset: 0x000E2381
		public override int Depth
		{
			get
			{
				return this._cachedNode.Depth;
			}
		}

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x060017C7 RID: 6087 RVA: 0x000E378E File Offset: 0x000E238E
		public override string BaseURI
		{
			get
			{
				return this._coreReader.BaseURI;
			}
		}

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x060017C8 RID: 6088 RVA: 0x00070238 File Offset: 0x0006EE38
		public override bool IsEmptyElement
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x060017C9 RID: 6089 RVA: 0x00070238 File Offset: 0x0006EE38
		public override bool IsDefault
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x060017CA RID: 6090 RVA: 0x000E379B File Offset: 0x000E239B
		public override char QuoteChar
		{
			get
			{
				return this._coreReader.QuoteChar;
			}
		}

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x060017CB RID: 6091 RVA: 0x000E37A8 File Offset: 0x000E23A8
		public override XmlSpace XmlSpace
		{
			get
			{
				return this._coreReader.XmlSpace;
			}
		}

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x060017CC RID: 6092 RVA: 0x000E37B5 File Offset: 0x000E23B5
		public override string XmlLang
		{
			get
			{
				return this._coreReader.XmlLang;
			}
		}

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x060017CD RID: 6093 RVA: 0x000E37C2 File Offset: 0x000E23C2
		public override int AttributeCount
		{
			get
			{
				return this._attributeCount;
			}
		}

		// Token: 0x060017CE RID: 6094 RVA: 0x000E37CC File Offset: 0x000E23CC
		public override string GetAttribute(string name)
		{
			int num;
			if (!name.Contains(':'))
			{
				num = this.GetAttributeIndexWithoutPrefix(name);
			}
			else
			{
				num = this.GetAttributeIndexWithPrefix(name);
			}
			if (num < 0)
			{
				return null;
			}
			return this._attributeEvents[num].RawValue;
		}

		// Token: 0x060017CF RID: 6095 RVA: 0x000E3808 File Offset: 0x000E2408
		public override string GetAttribute(string name, string namespaceURI)
		{
			namespaceURI = ((namespaceURI == null) ? string.Empty : this._coreReaderNameTable.Get(namespaceURI));
			string strB = this._coreReaderNameTable.Get(name);
			for (int i = 0; i < this._attributeCount; i++)
			{
				ValidatingReaderNodeData validatingReaderNodeData = this._attributeEvents[i];
				if (Ref.Equal(validatingReaderNodeData.LocalName, strB) && Ref.Equal(validatingReaderNodeData.Namespace, namespaceURI))
				{
					return validatingReaderNodeData.RawValue;
				}
			}
			return null;
		}

		// Token: 0x060017D0 RID: 6096 RVA: 0x000E3878 File Offset: 0x000E2478
		public override string GetAttribute(int i)
		{
			if (i < 0 || i >= this._attributeCount)
			{
				throw new ArgumentOutOfRangeException("i");
			}
			return this._attributeEvents[i].RawValue;
		}

		// Token: 0x1700077E RID: 1918
		public override string this[int i]
		{
			get
			{
				return this.GetAttribute(i);
			}
		}

		// Token: 0x1700077F RID: 1919
		public override string this[string name, string namespaceURI]
		{
			get
			{
				return this.GetAttribute(name, namespaceURI);
			}
		}

		// Token: 0x060017D3 RID: 6099 RVA: 0x000E38A0 File Offset: 0x000E24A0
		public override bool MoveToAttribute(string name)
		{
			int num;
			if (!name.Contains(':'))
			{
				num = this.GetAttributeIndexWithoutPrefix(name);
			}
			else
			{
				num = this.GetAttributeIndexWithPrefix(name);
			}
			if (num >= 0)
			{
				this._currentAttrIndex = num;
				this._cachedNode = this._attributeEvents[num];
				return true;
			}
			return false;
		}

		// Token: 0x060017D4 RID: 6100 RVA: 0x000E38E8 File Offset: 0x000E24E8
		public override bool MoveToAttribute(string name, string ns)
		{
			ns = ((ns == null) ? string.Empty : this._coreReaderNameTable.Get(ns));
			string strB = this._coreReaderNameTable.Get(name);
			for (int i = 0; i < this._attributeCount; i++)
			{
				ValidatingReaderNodeData validatingReaderNodeData = this._attributeEvents[i];
				if (Ref.Equal(validatingReaderNodeData.LocalName, strB) && Ref.Equal(validatingReaderNodeData.Namespace, ns))
				{
					this._currentAttrIndex = i;
					this._cachedNode = this._attributeEvents[i];
					return true;
				}
			}
			return false;
		}

		// Token: 0x060017D5 RID: 6101 RVA: 0x000E3968 File Offset: 0x000E2568
		public override void MoveToAttribute(int i)
		{
			if (i < 0 || i >= this._attributeCount)
			{
				throw new ArgumentOutOfRangeException("i");
			}
			this._currentAttrIndex = i;
			this._cachedNode = this._attributeEvents[i];
		}

		// Token: 0x060017D6 RID: 6102 RVA: 0x000E3997 File Offset: 0x000E2597
		public override bool MoveToFirstAttribute()
		{
			if (this._attributeCount == 0)
			{
				return false;
			}
			this._currentAttrIndex = 0;
			this._cachedNode = this._attributeEvents[0];
			return true;
		}

		// Token: 0x060017D7 RID: 6103 RVA: 0x000E39BC File Offset: 0x000E25BC
		public override bool MoveToNextAttribute()
		{
			if (this._currentAttrIndex + 1 < this._attributeCount)
			{
				ValidatingReaderNodeData[] attributeEvents = this._attributeEvents;
				int num = this._currentAttrIndex + 1;
				this._currentAttrIndex = num;
				this._cachedNode = attributeEvents[num];
				return true;
			}
			return false;
		}

		// Token: 0x060017D8 RID: 6104 RVA: 0x000E39FA File Offset: 0x000E25FA
		public override bool MoveToElement()
		{
			if (this._cacheState != XsdCachingReader.CachingReaderState.Replay || this._cachedNode.NodeType != XmlNodeType.Attribute)
			{
				return false;
			}
			this._currentContentIndex = 0;
			this._currentAttrIndex = -1;
			this.Read();
			return true;
		}

		// Token: 0x060017D9 RID: 6105 RVA: 0x000E3A2C File Offset: 0x000E262C
		public override bool Read()
		{
			switch (this._cacheState)
			{
			case XsdCachingReader.CachingReaderState.Init:
				this._cacheState = XsdCachingReader.CachingReaderState.Record;
				break;
			case XsdCachingReader.CachingReaderState.Record:
				break;
			case XsdCachingReader.CachingReaderState.Replay:
				if (this._currentContentIndex >= this._contentIndex)
				{
					this._cacheState = XsdCachingReader.CachingReaderState.ReaderClosed;
					this._cacheHandler(this);
					return (this._coreReader.NodeType == XmlNodeType.Element && !this._readAhead) || this._coreReader.Read();
				}
				this._cachedNode = this._contentEvents[this._currentContentIndex];
				if (this._currentContentIndex > 0)
				{
					this.ClearAttributesInfo();
				}
				this._currentContentIndex++;
				return true;
			default:
				return false;
			}
			ValidatingReaderNodeData validatingReaderNodeData = null;
			if (this._coreReader.Read())
			{
				switch (this._coreReader.NodeType)
				{
				case XmlNodeType.Element:
					this._cacheState = XsdCachingReader.CachingReaderState.ReaderClosed;
					return false;
				case XmlNodeType.Text:
				case XmlNodeType.CDATA:
				case XmlNodeType.ProcessingInstruction:
				case XmlNodeType.Comment:
				case XmlNodeType.Whitespace:
				case XmlNodeType.SignificantWhitespace:
					validatingReaderNodeData = this.AddContent(this._coreReader.NodeType);
					validatingReaderNodeData.SetItemData(this._coreReader.Value);
					validatingReaderNodeData.SetLineInfo(this._lineInfo);
					validatingReaderNodeData.Depth = this._coreReader.Depth;
					break;
				case XmlNodeType.EndElement:
					validatingReaderNodeData = this.AddContent(this._coreReader.NodeType);
					validatingReaderNodeData.SetItemData(this._coreReader.LocalName, this._coreReader.Prefix, this._coreReader.NamespaceURI, this._coreReader.Depth);
					validatingReaderNodeData.SetLineInfo(this._lineInfo);
					break;
				}
				this._cachedNode = validatingReaderNodeData;
				return true;
			}
			this._cacheState = XsdCachingReader.CachingReaderState.ReaderClosed;
			return false;
		}

		// Token: 0x060017DA RID: 6106 RVA: 0x000E3BEC File Offset: 0x000E27EC
		internal ValidatingReaderNodeData RecordTextNode(string textValue, string originalStringValue, int depth, int lineNo, int linePos)
		{
			ValidatingReaderNodeData validatingReaderNodeData = this.AddContent(XmlNodeType.Text);
			validatingReaderNodeData.SetItemData(textValue, originalStringValue);
			validatingReaderNodeData.SetLineInfo(lineNo, linePos);
			validatingReaderNodeData.Depth = depth;
			return validatingReaderNodeData;
		}

		// Token: 0x060017DB RID: 6107 RVA: 0x000E3C1C File Offset: 0x000E281C
		internal void SwitchTextNodeAndEndElement(string textValue, string originalStringValue)
		{
			ValidatingReaderNodeData validatingReaderNodeData = this.RecordTextNode(textValue, originalStringValue, this._coreReader.Depth + 1, 0, 0);
			int num = this._contentIndex - 2;
			ValidatingReaderNodeData validatingReaderNodeData2 = this._contentEvents[num];
			this._contentEvents[num] = validatingReaderNodeData;
			this._contentEvents[this._contentIndex - 1] = validatingReaderNodeData2;
		}

		// Token: 0x060017DC RID: 6108 RVA: 0x000E3C6C File Offset: 0x000E286C
		internal void RecordEndElementNode()
		{
			ValidatingReaderNodeData validatingReaderNodeData = this.AddContent(XmlNodeType.EndElement);
			validatingReaderNodeData.SetItemData(this._coreReader.LocalName, this._coreReader.Prefix, this._coreReader.NamespaceURI, this._coreReader.Depth);
			validatingReaderNodeData.SetLineInfo(this._coreReader as IXmlLineInfo);
			if (this._coreReader.IsEmptyElement)
			{
				this._readAhead = true;
			}
		}

		// Token: 0x060017DD RID: 6109 RVA: 0x000E3CDC File Offset: 0x000E28DC
		internal string ReadOriginalContentAsString()
		{
			this._returnOriginalStringValues = true;
			string result = base.InternalReadContentAsString();
			this._returnOriginalStringValues = false;
			return result;
		}

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x060017DE RID: 6110 RVA: 0x000E3CFF File Offset: 0x000E28FF
		public override bool EOF
		{
			get
			{
				return this._cacheState == XsdCachingReader.CachingReaderState.ReaderClosed && this._coreReader.EOF;
			}
		}

		// Token: 0x060017DF RID: 6111 RVA: 0x000E3D17 File Offset: 0x000E2917
		public override void Close()
		{
			this._coreReader.Close();
			this._cacheState = XsdCachingReader.CachingReaderState.ReaderClosed;
		}

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x060017E0 RID: 6112 RVA: 0x000E3D2B File Offset: 0x000E292B
		public override ReadState ReadState
		{
			get
			{
				return this._coreReader.ReadState;
			}
		}

		// Token: 0x060017E1 RID: 6113 RVA: 0x000E3D38 File Offset: 0x000E2938
		public override void Skip()
		{
			XmlNodeType nodeType = this._cachedNode.NodeType;
			if (nodeType != XmlNodeType.Element)
			{
				if (nodeType != XmlNodeType.Attribute)
				{
					this.Read();
					return;
				}
				this.MoveToElement();
			}
			if (this._coreReader.NodeType != XmlNodeType.EndElement && !this._readAhead)
			{
				int num = this._coreReader.Depth - 1;
				while (this._coreReader.Read() && this._coreReader.Depth > num)
				{
				}
			}
			this._coreReader.Read();
			this._cacheState = XsdCachingReader.CachingReaderState.ReaderClosed;
			this._cacheHandler(this);
		}

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x060017E2 RID: 6114 RVA: 0x000E3DCB File Offset: 0x000E29CB
		public override XmlNameTable NameTable
		{
			get
			{
				return this._coreReaderNameTable;
			}
		}

		// Token: 0x060017E3 RID: 6115 RVA: 0x000E3DD3 File Offset: 0x000E29D3
		public override string LookupNamespace(string prefix)
		{
			return this._coreReader.LookupNamespace(prefix);
		}

		// Token: 0x060017E4 RID: 6116 RVA: 0x00074700 File Offset: 0x00073300
		public override void ResolveEntity()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x060017E5 RID: 6117 RVA: 0x000E3DE1 File Offset: 0x000E29E1
		public override bool ReadAttributeValue()
		{
			if (this._cachedNode.NodeType != XmlNodeType.Attribute)
			{
				return false;
			}
			this._cachedNode = this.CreateDummyTextNode(this._cachedNode.RawValue, this._cachedNode.Depth + 1);
			return true;
		}

		// Token: 0x060017E6 RID: 6118 RVA: 0x0007108E File Offset: 0x0006FC8E
		bool IXmlLineInfo.HasLineInfo()
		{
			return true;
		}

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x060017E7 RID: 6119 RVA: 0x000E3E18 File Offset: 0x000E2A18
		int IXmlLineInfo.LineNumber
		{
			get
			{
				return this._cachedNode.LineNumber;
			}
		}

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x060017E8 RID: 6120 RVA: 0x000E3E25 File Offset: 0x000E2A25
		int IXmlLineInfo.LinePosition
		{
			get
			{
				return this._cachedNode.LinePosition;
			}
		}

		// Token: 0x060017E9 RID: 6121 RVA: 0x000E3E32 File Offset: 0x000E2A32
		internal void SetToReplayMode()
		{
			this._cacheState = XsdCachingReader.CachingReaderState.Replay;
			this._currentContentIndex = 0;
			this._currentAttrIndex = -1;
			this.Read();
		}

		// Token: 0x060017EA RID: 6122 RVA: 0x000E3E50 File Offset: 0x000E2A50
		internal XmlReader GetCoreReader()
		{
			return this._coreReader;
		}

		// Token: 0x060017EB RID: 6123 RVA: 0x000E3E58 File Offset: 0x000E2A58
		internal IXmlLineInfo GetLineInfo()
		{
			return this._lineInfo;
		}

		// Token: 0x060017EC RID: 6124 RVA: 0x000E3E60 File Offset: 0x000E2A60
		private void ClearAttributesInfo()
		{
			this._attributeCount = 0;
			this._currentAttrIndex = -1;
		}

		// Token: 0x060017ED RID: 6125 RVA: 0x000E3E70 File Offset: 0x000E2A70
		private ValidatingReaderNodeData AddAttribute(int attIndex)
		{
			ValidatingReaderNodeData validatingReaderNodeData = this._attributeEvents[attIndex];
			if (validatingReaderNodeData != null)
			{
				validatingReaderNodeData.Clear(XmlNodeType.Attribute);
				return validatingReaderNodeData;
			}
			if (attIndex >= this._attributeEvents.Length - 1)
			{
				ValidatingReaderNodeData[] array = new ValidatingReaderNodeData[this._attributeEvents.Length * 2];
				Array.Copy(this._attributeEvents, array, this._attributeEvents.Length);
				this._attributeEvents = array;
			}
			validatingReaderNodeData = this._attributeEvents[attIndex];
			if (validatingReaderNodeData == null)
			{
				validatingReaderNodeData = new ValidatingReaderNodeData(XmlNodeType.Attribute);
				this._attributeEvents[attIndex] = validatingReaderNodeData;
			}
			return validatingReaderNodeData;
		}

		// Token: 0x060017EE RID: 6126 RVA: 0x000E3EE8 File Offset: 0x000E2AE8
		private ValidatingReaderNodeData AddContent(XmlNodeType nodeType)
		{
			ValidatingReaderNodeData validatingReaderNodeData = this._contentEvents[this._contentIndex];
			if (validatingReaderNodeData != null)
			{
				validatingReaderNodeData.Clear(nodeType);
				this._contentIndex++;
				return validatingReaderNodeData;
			}
			if (this._contentIndex >= this._contentEvents.Length - 1)
			{
				ValidatingReaderNodeData[] array = new ValidatingReaderNodeData[this._contentEvents.Length * 2];
				Array.Copy(this._contentEvents, array, this._contentEvents.Length);
				this._contentEvents = array;
			}
			validatingReaderNodeData = this._contentEvents[this._contentIndex];
			if (validatingReaderNodeData == null)
			{
				validatingReaderNodeData = new ValidatingReaderNodeData(nodeType);
				this._contentEvents[this._contentIndex] = validatingReaderNodeData;
			}
			this._contentIndex++;
			return validatingReaderNodeData;
		}

		// Token: 0x060017EF RID: 6127 RVA: 0x000E3F90 File Offset: 0x000E2B90
		private void RecordAttributes()
		{
			this._attributeCount = this._coreReader.AttributeCount;
			if (this._coreReader.MoveToFirstAttribute())
			{
				int num = 0;
				do
				{
					ValidatingReaderNodeData validatingReaderNodeData = this.AddAttribute(num);
					validatingReaderNodeData.SetItemData(this._coreReader.LocalName, this._coreReader.Prefix, this._coreReader.NamespaceURI, this._coreReader.Depth);
					validatingReaderNodeData.SetLineInfo(this._lineInfo);
					validatingReaderNodeData.RawValue = this._coreReader.Value;
					num++;
				}
				while (this._coreReader.MoveToNextAttribute());
				this._coreReader.MoveToElement();
			}
		}

		// Token: 0x060017F0 RID: 6128 RVA: 0x000E4034 File Offset: 0x000E2C34
		private int GetAttributeIndexWithoutPrefix(string name)
		{
			string text = this._coreReaderNameTable.Get(name);
			if (text == null)
			{
				return -1;
			}
			for (int i = 0; i < this._attributeCount; i++)
			{
				ValidatingReaderNodeData validatingReaderNodeData = this._attributeEvents[i];
				if (Ref.Equal(validatingReaderNodeData.LocalName, text) && validatingReaderNodeData.Prefix.Length == 0)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060017F1 RID: 6129 RVA: 0x000E408C File Offset: 0x000E2C8C
		private int GetAttributeIndexWithPrefix(string name)
		{
			string text = this._coreReaderNameTable.Get(name);
			if (text == null)
			{
				return -1;
			}
			for (int i = 0; i < this._attributeCount; i++)
			{
				ValidatingReaderNodeData validatingReaderNodeData = this._attributeEvents[i];
				if (Ref.Equal(validatingReaderNodeData.GetAtomizedNameWPrefix(this._coreReaderNameTable), text))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060017F2 RID: 6130 RVA: 0x000E40DC File Offset: 0x000E2CDC
		private ValidatingReaderNodeData CreateDummyTextNode(string attributeValue, int depth)
		{
			if (this._textNode == null)
			{
				this._textNode = new ValidatingReaderNodeData(XmlNodeType.Text);
			}
			this._textNode.Depth = depth;
			this._textNode.RawValue = attributeValue;
			return this._textNode;
		}

		// Token: 0x060017F3 RID: 6131 RVA: 0x000E4110 File Offset: 0x000E2D10
		public override Task<string> GetValueAsync()
		{
			if (this._returnOriginalStringValues)
			{
				return Task.FromResult<string>(this._cachedNode.OriginalStringValue);
			}
			return Task.FromResult<string>(this._cachedNode.RawValue);
		}

		// Token: 0x060017F4 RID: 6132 RVA: 0x000E413C File Offset: 0x000E2D3C
		public override Task<bool> ReadAsync()
		{
			XsdCachingReader.<ReadAsync>d__98 <ReadAsync>d__;
			<ReadAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<ReadAsync>d__.<>4__this = this;
			<ReadAsync>d__.<>1__state = -1;
			<ReadAsync>d__.<>t__builder.Start<XsdCachingReader.<ReadAsync>d__98>(ref <ReadAsync>d__);
			return <ReadAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060017F5 RID: 6133 RVA: 0x000E4180 File Offset: 0x000E2D80
		public override Task SkipAsync()
		{
			XsdCachingReader.<SkipAsync>d__99 <SkipAsync>d__;
			<SkipAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<SkipAsync>d__.<>4__this = this;
			<SkipAsync>d__.<>1__state = -1;
			<SkipAsync>d__.<>t__builder.Start<XsdCachingReader.<SkipAsync>d__99>(ref <SkipAsync>d__);
			return <SkipAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060017F6 RID: 6134 RVA: 0x000E41C3 File Offset: 0x000E2DC3
		internal Task SetToReplayModeAsync()
		{
			this._cacheState = XsdCachingReader.CachingReaderState.Replay;
			this._currentContentIndex = 0;
			this._currentAttrIndex = -1;
			return this.ReadAsync();
		}

		// Token: 0x04000CDF RID: 3295
		private XmlReader _coreReader;

		// Token: 0x04000CE0 RID: 3296
		private XmlNameTable _coreReaderNameTable;

		// Token: 0x04000CE1 RID: 3297
		private ValidatingReaderNodeData[] _contentEvents;

		// Token: 0x04000CE2 RID: 3298
		private ValidatingReaderNodeData[] _attributeEvents;

		// Token: 0x04000CE3 RID: 3299
		private ValidatingReaderNodeData _cachedNode;

		// Token: 0x04000CE4 RID: 3300
		private XsdCachingReader.CachingReaderState _cacheState;

		// Token: 0x04000CE5 RID: 3301
		private int _contentIndex;

		// Token: 0x04000CE6 RID: 3302
		private int _attributeCount;

		// Token: 0x04000CE7 RID: 3303
		private bool _returnOriginalStringValues;

		// Token: 0x04000CE8 RID: 3304
		private readonly CachingEventHandler _cacheHandler;

		// Token: 0x04000CE9 RID: 3305
		private int _currentAttrIndex;

		// Token: 0x04000CEA RID: 3306
		private int _currentContentIndex;

		// Token: 0x04000CEB RID: 3307
		private bool _readAhead;

		// Token: 0x04000CEC RID: 3308
		private readonly IXmlLineInfo _lineInfo;

		// Token: 0x04000CED RID: 3309
		private ValidatingReaderNodeData _textNode;

		// Token: 0x02000239 RID: 569
		private enum CachingReaderState
		{
			// Token: 0x04000CEF RID: 3311
			None,
			// Token: 0x04000CF0 RID: 3312
			Init,
			// Token: 0x04000CF1 RID: 3313
			Record,
			// Token: 0x04000CF2 RID: 3314
			Replay,
			// Token: 0x04000CF3 RID: 3315
			ReaderClosed,
			// Token: 0x04000CF4 RID: 3316
			Error
		}
	}
}
