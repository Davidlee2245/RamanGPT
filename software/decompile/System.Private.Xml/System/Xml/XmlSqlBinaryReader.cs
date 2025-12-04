using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x0200006F RID: 111
	internal sealed class XmlSqlBinaryReader : XmlReader, IXmlNamespaceResolver
	{
		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06000799 RID: 1945 RVA: 0x0007E9C0 File Offset: 0x0007D5C0
		private unsafe static ReadOnlySpan<byte> XsdKatmaiTimeScaleToValueLengthMap
		{
			get
			{
				return new ReadOnlySpan<byte>((void*)(&<PrivateImplementationDetails>.8A36CBC1D17EC6E1CCFE7D67F79FA9C8B2D7A41B04DD58A76970CEDC8189210D), 8);
			}
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x0007E9D0 File Offset: 0x0007D5D0
		public XmlSqlBinaryReader(Stream stream, byte[] data, int len, string baseUri, bool closeInput, XmlReaderSettings settings)
		{
			this._unicode = Encoding.Unicode;
			this._xmlCharType = XmlCharType.Instance;
			this._xnt = settings.NameTable;
			if (this._xnt == null)
			{
				this._xnt = new NameTable();
				this._xntFromSettings = false;
			}
			else
			{
				this._xntFromSettings = true;
			}
			this._xml = this._xnt.Add("xml");
			this._xmlns = this._xnt.Add("xmlns");
			this._nsxmlns = this._xnt.Add("http://www.w3.org/2000/xmlns/");
			this._baseUri = baseUri;
			this._state = XmlSqlBinaryReader.ScanState.Init;
			this._nodetype = XmlNodeType.None;
			this._token = BinXmlToken.Error;
			this._elementStack = new XmlSqlBinaryReader.ElemInfo[16];
			this._attributes = new XmlSqlBinaryReader.AttrInfo[8];
			this._attrHashTbl = new int[8];
			this._symbolTables.Init();
			this._qnameOther.Clear();
			this._qnameElement.Clear();
			this._xmlspacePreserve = false;
			this._namespaces = new Dictionary<string, XmlSqlBinaryReader.NamespaceDecl>();
			this.AddInitNamespace(string.Empty, string.Empty);
			this.AddInitNamespace(this._xml, this._xnt.Add("http://www.w3.org/XML/1998/namespace"));
			this.AddInitNamespace(this._xmlns, this._nsxmlns);
			this._valueType = XmlSqlBinaryReader.TypeOfString;
			this._inStrm = stream;
			if (data != null)
			{
				this._data = data;
				this._end = len;
				this._pos = 2;
				this._sniffed = true;
			}
			else
			{
				this._data = new byte[4096];
				this._end = stream.Read(this._data, 0, 4096);
				this._pos = 0;
				this._sniffed = false;
			}
			this._mark = -1;
			this._eof = (this._end == 0);
			this._closeInput = closeInput;
			switch (settings.ConformanceLevel)
			{
			case ConformanceLevel.Auto:
				this._docState = 0;
				break;
			case ConformanceLevel.Fragment:
				this._docState = 9;
				break;
			case ConformanceLevel.Document:
				this._docState = 1;
				break;
			}
			this._checkCharacters = settings.CheckCharacters;
			this._dtdProcessing = settings.DtdProcessing;
			this._ignoreWhitespace = settings.IgnoreWhitespace;
			this._ignorePIs = settings.IgnoreProcessingInstructions;
			this._ignoreComments = settings.IgnoreComments;
			XmlSqlBinaryReader.s_tokenTypeMap = (XmlSqlBinaryReader.s_tokenTypeMap ?? this.GenerateTokenTypeMap());
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x0600079B RID: 1947 RVA: 0x0007EC34 File Offset: 0x0007D834
		public override XmlReaderSettings Settings
		{
			get
			{
				XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
				if (this._xntFromSettings)
				{
					xmlReaderSettings.NameTable = this._xnt;
				}
				XmlReaderSettings xmlReaderSettings2 = xmlReaderSettings;
				int docState = this._docState;
				ConformanceLevel conformanceLevel;
				if (docState != 0)
				{
					if (docState != 9)
					{
						conformanceLevel = ConformanceLevel.Document;
					}
					else
					{
						conformanceLevel = ConformanceLevel.Fragment;
					}
				}
				else
				{
					conformanceLevel = ConformanceLevel.Auto;
				}
				xmlReaderSettings2.ConformanceLevel = conformanceLevel;
				xmlReaderSettings.CheckCharacters = this._checkCharacters;
				xmlReaderSettings.IgnoreWhitespace = this._ignoreWhitespace;
				xmlReaderSettings.IgnoreProcessingInstructions = this._ignorePIs;
				xmlReaderSettings.IgnoreComments = this._ignoreComments;
				xmlReaderSettings.DtdProcessing = this._dtdProcessing;
				xmlReaderSettings.CloseInput = this._closeInput;
				xmlReaderSettings.ReadOnly = true;
				return xmlReaderSettings;
			}
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x0600079C RID: 1948 RVA: 0x0007ECCF File Offset: 0x0007D8CF
		public override XmlNodeType NodeType
		{
			get
			{
				return this._nodetype;
			}
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x0600079D RID: 1949 RVA: 0x0007ECD7 File Offset: 0x0007D8D7
		public override string LocalName
		{
			get
			{
				return this._qnameOther.localname;
			}
		}

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x0600079E RID: 1950 RVA: 0x0007ECE4 File Offset: 0x0007D8E4
		public override string NamespaceURI
		{
			get
			{
				return this._qnameOther.namespaceUri;
			}
		}

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x0600079F RID: 1951 RVA: 0x0007ECF1 File Offset: 0x0007D8F1
		public override string Prefix
		{
			get
			{
				return this._qnameOther.prefix;
			}
		}

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x060007A0 RID: 1952 RVA: 0x0007ECFE File Offset: 0x0007D8FE
		public override bool HasValue
		{
			get
			{
				if (XmlSqlBinaryReader.ScanState.XmlText == this._state)
				{
					return this._textXmlReader.HasValue;
				}
				return XmlReader.HasValueInternal(this._nodetype);
			}
		}

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x060007A1 RID: 1953 RVA: 0x0007ED20 File Offset: 0x0007D920
		public override string Value
		{
			get
			{
				if (this._stringValue != null)
				{
					return this._stringValue;
				}
				switch (this._state)
				{
				case XmlSqlBinaryReader.ScanState.Doc:
					switch (this._nodetype)
					{
					case XmlNodeType.Text:
					case XmlNodeType.Whitespace:
					case XmlNodeType.SignificantWhitespace:
						return this._stringValue = this.ValueAsString(this._token);
					case XmlNodeType.CDATA:
						return this._stringValue = this.CDATAValue();
					case XmlNodeType.ProcessingInstruction:
					case XmlNodeType.Comment:
					case XmlNodeType.DocumentType:
						return this._stringValue = this.GetString(this._tokDataPos, this._tokLen);
					case XmlNodeType.XmlDeclaration:
						return this._stringValue = this.XmlDeclValue();
					}
					break;
				case XmlSqlBinaryReader.ScanState.XmlText:
					return this._textXmlReader.Value;
				case XmlSqlBinaryReader.ScanState.Attr:
				case XmlSqlBinaryReader.ScanState.AttrValPseudoValue:
					return this._stringValue = this.GetAttributeText(this._attrIndex - 1);
				case XmlSqlBinaryReader.ScanState.AttrVal:
					return this._stringValue = this.ValueAsString(this._token);
				}
				return string.Empty;
			}
		}

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x060007A2 RID: 1954 RVA: 0x0007EE44 File Offset: 0x0007DA44
		public override int Depth
		{
			get
			{
				int num = 0;
				switch (this._state)
				{
				case XmlSqlBinaryReader.ScanState.Doc:
					if (this._nodetype == XmlNodeType.Element || this._nodetype == XmlNodeType.EndElement)
					{
						num = -1;
					}
					break;
				case XmlSqlBinaryReader.ScanState.XmlText:
					num = this._textXmlReader.Depth;
					break;
				case XmlSqlBinaryReader.ScanState.Attr:
					if (this._parentNodeType != XmlNodeType.Element)
					{
						num = 1;
					}
					break;
				case XmlSqlBinaryReader.ScanState.AttrVal:
				case XmlSqlBinaryReader.ScanState.AttrValPseudoValue:
					if (this._parentNodeType != XmlNodeType.Element)
					{
						num = 1;
					}
					num++;
					break;
				default:
					return 0;
				}
				return this._elemDepth + num;
			}
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x060007A3 RID: 1955 RVA: 0x0007EEC3 File Offset: 0x0007DAC3
		public override string BaseURI
		{
			get
			{
				return this._baseUri;
			}
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x060007A4 RID: 1956 RVA: 0x0007EECC File Offset: 0x0007DACC
		public override bool IsEmptyElement
		{
			get
			{
				XmlSqlBinaryReader.ScanState state = this._state;
				return state <= XmlSqlBinaryReader.ScanState.XmlText && this._isEmpty;
			}
		}

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x060007A5 RID: 1957 RVA: 0x0007EEEC File Offset: 0x0007DAEC
		public override XmlSpace XmlSpace
		{
			get
			{
				if (XmlSqlBinaryReader.ScanState.XmlText != this._state)
				{
					for (int i = this._elemDepth; i >= 0; i--)
					{
						XmlSpace xmlSpace = this._elementStack[i].xmlSpace;
						if (xmlSpace != XmlSpace.None)
						{
							return xmlSpace;
						}
					}
					return XmlSpace.None;
				}
				return this._textXmlReader.XmlSpace;
			}
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x060007A6 RID: 1958 RVA: 0x0007EF38 File Offset: 0x0007DB38
		public override string XmlLang
		{
			get
			{
				if (XmlSqlBinaryReader.ScanState.XmlText != this._state)
				{
					for (int i = this._elemDepth; i >= 0; i--)
					{
						string xmlLang = this._elementStack[i].xmlLang;
						if (xmlLang != null)
						{
							return xmlLang;
						}
					}
					return string.Empty;
				}
				return this._textXmlReader.XmlLang;
			}
		}

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x060007A7 RID: 1959 RVA: 0x0007EF87 File Offset: 0x0007DB87
		public override Type ValueType
		{
			get
			{
				return this._valueType;
			}
		}

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x060007A8 RID: 1960 RVA: 0x0007EF90 File Offset: 0x0007DB90
		public override int AttributeCount
		{
			get
			{
				switch (this._state)
				{
				case XmlSqlBinaryReader.ScanState.Doc:
				case XmlSqlBinaryReader.ScanState.Attr:
				case XmlSqlBinaryReader.ScanState.AttrVal:
				case XmlSqlBinaryReader.ScanState.AttrValPseudoValue:
					return this._attrCount;
				case XmlSqlBinaryReader.ScanState.XmlText:
					return this._textXmlReader.AttributeCount;
				default:
					return 0;
				}
			}
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x0007EFD4 File Offset: 0x0007DBD4
		public override string GetAttribute(string name, string ns)
		{
			if (XmlSqlBinaryReader.ScanState.XmlText == this._state)
			{
				return this._textXmlReader.GetAttribute(name, ns);
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (ns == null)
			{
				ns = string.Empty;
			}
			int num = this.LocateAttribute(name, ns);
			if (-1 == num)
			{
				return null;
			}
			return this.GetAttribute(num);
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x0007F028 File Offset: 0x0007DC28
		public override string GetAttribute(string name)
		{
			if (XmlSqlBinaryReader.ScanState.XmlText == this._state)
			{
				return this._textXmlReader.GetAttribute(name);
			}
			int num = this.LocateAttribute(name);
			if (-1 == num)
			{
				return null;
			}
			return this.GetAttribute(num);
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x0007F060 File Offset: 0x0007DC60
		public override string GetAttribute(int i)
		{
			if (XmlSqlBinaryReader.ScanState.XmlText == this._state)
			{
				return this._textXmlReader.GetAttribute(i);
			}
			if (i < 0 || i >= this._attrCount)
			{
				throw new ArgumentOutOfRangeException("i");
			}
			return this.GetAttributeText(i);
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x0007F098 File Offset: 0x0007DC98
		public override bool MoveToAttribute(string name, string ns)
		{
			if (XmlSqlBinaryReader.ScanState.XmlText == this._state)
			{
				return this.UpdateFromTextReader(this._textXmlReader.MoveToAttribute(name, ns));
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (ns == null)
			{
				ns = string.Empty;
			}
			int num = this.LocateAttribute(name, ns);
			if (-1 != num && this._state < XmlSqlBinaryReader.ScanState.Init)
			{
				this.PositionOnAttribute(num + 1);
				return true;
			}
			return false;
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x0007F0FC File Offset: 0x0007DCFC
		public override bool MoveToAttribute(string name)
		{
			if (XmlSqlBinaryReader.ScanState.XmlText == this._state)
			{
				return this.UpdateFromTextReader(this._textXmlReader.MoveToAttribute(name));
			}
			int num = this.LocateAttribute(name);
			if (-1 != num && this._state < XmlSqlBinaryReader.ScanState.Init)
			{
				this.PositionOnAttribute(num + 1);
				return true;
			}
			return false;
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x0007F148 File Offset: 0x0007DD48
		public override void MoveToAttribute(int i)
		{
			if (XmlSqlBinaryReader.ScanState.XmlText == this._state)
			{
				this._textXmlReader.MoveToAttribute(i);
				this.UpdateFromTextReader(true);
				return;
			}
			if (i < 0 || i >= this._attrCount)
			{
				throw new ArgumentOutOfRangeException("i");
			}
			this.PositionOnAttribute(i + 1);
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x0007F194 File Offset: 0x0007DD94
		public override bool MoveToFirstAttribute()
		{
			if (XmlSqlBinaryReader.ScanState.XmlText == this._state)
			{
				return this.UpdateFromTextReader(this._textXmlReader.MoveToFirstAttribute());
			}
			if (this._attrCount == 0)
			{
				return false;
			}
			this.PositionOnAttribute(1);
			return true;
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x0007F1C4 File Offset: 0x0007DDC4
		public override bool MoveToNextAttribute()
		{
			switch (this._state)
			{
			case XmlSqlBinaryReader.ScanState.Doc:
			case XmlSqlBinaryReader.ScanState.Attr:
			case XmlSqlBinaryReader.ScanState.AttrVal:
			case XmlSqlBinaryReader.ScanState.AttrValPseudoValue:
			{
				if (this._attrIndex >= this._attrCount)
				{
					return false;
				}
				int num = this._attrIndex + 1;
				this._attrIndex = num;
				this.PositionOnAttribute(num);
				return true;
			}
			case XmlSqlBinaryReader.ScanState.XmlText:
				return this.UpdateFromTextReader(this._textXmlReader.MoveToNextAttribute());
			default:
				return false;
			}
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x0007F230 File Offset: 0x0007DE30
		public override bool MoveToElement()
		{
			XmlSqlBinaryReader.ScanState state = this._state;
			if (state == XmlSqlBinaryReader.ScanState.XmlText)
			{
				return this.UpdateFromTextReader(this._textXmlReader.MoveToElement());
			}
			if (state - XmlSqlBinaryReader.ScanState.Attr <= 2)
			{
				this._attrIndex = 0;
				this._qnameOther = this._qnameElement;
				if (XmlNodeType.Element == this._parentNodeType)
				{
					this._token = BinXmlToken.Element;
				}
				else if (XmlNodeType.XmlDeclaration == this._parentNodeType)
				{
					this._token = BinXmlToken.XmlDecl;
				}
				else if (XmlNodeType.DocumentType == this._parentNodeType)
				{
					this._token = BinXmlToken.DocType;
				}
				this._nodetype = this._parentNodeType;
				this._state = XmlSqlBinaryReader.ScanState.Doc;
				this._pos = this._posAfterAttrs;
				this._stringValue = null;
				return true;
			}
			return false;
		}

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x060007B2 RID: 1970 RVA: 0x0007F2E4 File Offset: 0x0007DEE4
		public override bool EOF
		{
			get
			{
				return this._state == XmlSqlBinaryReader.ScanState.EOF;
			}
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x0007F2F0 File Offset: 0x0007DEF0
		public override bool ReadAttributeValue()
		{
			this._stringValue = null;
			switch (this._state)
			{
			case XmlSqlBinaryReader.ScanState.XmlText:
				return this.UpdateFromTextReader(this._textXmlReader.ReadAttributeValue());
			case XmlSqlBinaryReader.ScanState.Attr:
				if (this._attributes[this._attrIndex - 1].val == null)
				{
					this._pos = this._attributes[this._attrIndex - 1].contentPos;
					BinXmlToken binXmlToken = this.RescanNextToken();
					if (BinXmlToken.Attr == binXmlToken || BinXmlToken.EndAttrs == binXmlToken)
					{
						return false;
					}
					this._token = binXmlToken;
					this.ReScanOverValue(binXmlToken);
					this._valueType = this.GetValueType(binXmlToken);
					this._state = XmlSqlBinaryReader.ScanState.AttrVal;
				}
				else
				{
					this._token = BinXmlToken.Error;
					this._valueType = XmlSqlBinaryReader.TypeOfString;
					this._state = XmlSqlBinaryReader.ScanState.AttrValPseudoValue;
				}
				this._qnameOther.Clear();
				this._nodetype = XmlNodeType.Text;
				return true;
			case XmlSqlBinaryReader.ScanState.AttrVal:
				return false;
			default:
				return false;
			}
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x0007F3DC File Offset: 0x0007DFDC
		public override void Close()
		{
			this._state = XmlSqlBinaryReader.ScanState.Closed;
			this._nodetype = XmlNodeType.None;
			this._token = BinXmlToken.Error;
			this._stringValue = null;
			if (this._textXmlReader != null)
			{
				this._textXmlReader.Close();
				this._textXmlReader = null;
			}
			if (this._inStrm != null && this._closeInput)
			{
				this._inStrm.Dispose();
			}
			this._inStrm = null;
			this._pos = (this._end = 0);
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x060007B5 RID: 1973 RVA: 0x0007F451 File Offset: 0x0007E051
		public override XmlNameTable NameTable
		{
			get
			{
				return this._xnt;
			}
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x0007F45C File Offset: 0x0007E05C
		public override string LookupNamespace(string prefix)
		{
			if (XmlSqlBinaryReader.ScanState.XmlText == this._state)
			{
				return this._textXmlReader.LookupNamespace(prefix);
			}
			XmlSqlBinaryReader.NamespaceDecl namespaceDecl;
			if (prefix != null && this._namespaces.TryGetValue(prefix, out namespaceDecl))
			{
				return namespaceDecl.uri;
			}
			return null;
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x0007F49A File Offset: 0x0007E09A
		public override void ResolveEntity()
		{
			throw new NotSupportedException();
		}

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x060007B8 RID: 1976 RVA: 0x0007F4A1 File Offset: 0x0007E0A1
		public override ReadState ReadState
		{
			get
			{
				return XmlSqlBinaryReader.s_scanState2ReadState[(int)this._state];
			}
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x0007F4B0 File Offset: 0x0007E0B0
		public override bool Read()
		{
			bool result;
			try
			{
				switch (this._state)
				{
				case XmlSqlBinaryReader.ScanState.Doc:
					break;
				case XmlSqlBinaryReader.ScanState.XmlText:
					if (this._textXmlReader.Read())
					{
						return this.UpdateFromTextReader(true);
					}
					this._state = XmlSqlBinaryReader.ScanState.Doc;
					this._nodetype = XmlNodeType.None;
					this._isEmpty = false;
					break;
				case XmlSqlBinaryReader.ScanState.Attr:
				case XmlSqlBinaryReader.ScanState.AttrVal:
				case XmlSqlBinaryReader.ScanState.AttrValPseudoValue:
					this.MoveToElement();
					break;
				case XmlSqlBinaryReader.ScanState.Init:
					return this.ReadInit(false);
				default:
					return false;
				}
				result = this.ReadDoc();
			}
			catch (OverflowException ex)
			{
				this._state = XmlSqlBinaryReader.ScanState.Error;
				throw new XmlException(ex.Message, ex);
			}
			catch
			{
				this._state = XmlSqlBinaryReader.ScanState.Error;
				throw;
			}
			return result;
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x0007F570 File Offset: 0x0007E170
		private bool SetupContentAsXXX(string name)
		{
			if (!XmlReader.CanReadContentAs(this.NodeType))
			{
				throw base.CreateReadContentAsException(name);
			}
			switch (this._state)
			{
			case XmlSqlBinaryReader.ScanState.Doc:
				if (this.NodeType == XmlNodeType.EndElement)
				{
					return true;
				}
				if (this.NodeType == XmlNodeType.ProcessingInstruction || this.NodeType == XmlNodeType.Comment)
				{
					while (this.Read() && (this.NodeType == XmlNodeType.ProcessingInstruction || this.NodeType == XmlNodeType.Comment))
					{
					}
					if (this.NodeType == XmlNodeType.EndElement)
					{
						return true;
					}
				}
				if (this._hasTypedValue)
				{
					return true;
				}
				break;
			case XmlSqlBinaryReader.ScanState.Attr:
			{
				this._pos = this._attributes[this._attrIndex - 1].contentPos;
				BinXmlToken binXmlToken = this.RescanNextToken();
				if (BinXmlToken.Attr != binXmlToken && BinXmlToken.EndAttrs != binXmlToken)
				{
					this._token = binXmlToken;
					this.ReScanOverValue(binXmlToken);
					return true;
				}
				break;
			}
			case XmlSqlBinaryReader.ScanState.AttrVal:
				return true;
			}
			return false;
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x0007F64C File Offset: 0x0007E24C
		private int FinishContentAsXXX(int origPos)
		{
			if (this._state == XmlSqlBinaryReader.ScanState.Doc)
			{
				if (this.NodeType != XmlNodeType.Element && this.NodeType != XmlNodeType.EndElement)
				{
					while (this.Read())
					{
						XmlNodeType nodeType = this.NodeType;
						if (nodeType == XmlNodeType.Element)
						{
							break;
						}
						if (nodeType - XmlNodeType.ProcessingInstruction > 1)
						{
							if (nodeType != XmlNodeType.EndElement)
							{
								throw this.ThrowNotSupported(SR.XmlBinary_ListsOfValuesNotSupported);
							}
							break;
						}
					}
				}
				return this._pos;
			}
			return origPos;
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x0007F6A8 File Offset: 0x0007E2A8
		public override bool ReadContentAsBoolean()
		{
			int num = this._pos;
			bool result = false;
			try
			{
				if (this.SetupContentAsXXX("ReadContentAsBoolean"))
				{
					try
					{
						BinXmlToken token = this._token;
						switch (token)
						{
						case BinXmlToken.SQL_SMALLINT:
						case BinXmlToken.SQL_INT:
						case BinXmlToken.SQL_REAL:
						case BinXmlToken.SQL_FLOAT:
						case BinXmlToken.SQL_MONEY:
						case BinXmlToken.SQL_BIT:
						case BinXmlToken.SQL_TINYINT:
						case BinXmlToken.SQL_BIGINT:
						case BinXmlToken.SQL_UUID:
						case BinXmlToken.SQL_DECIMAL:
						case BinXmlToken.SQL_NUMERIC:
						case BinXmlToken.SQL_BINARY:
						case BinXmlToken.SQL_VARBINARY:
						case BinXmlToken.SQL_DATETIME:
						case BinXmlToken.SQL_SMALLDATETIME:
						case BinXmlToken.SQL_SMALLMONEY:
						case BinXmlToken.SQL_IMAGE:
						case BinXmlToken.SQL_UDT:
							break;
						case BinXmlToken.SQL_CHAR:
						case BinXmlToken.SQL_NCHAR:
						case BinXmlToken.SQL_VARCHAR:
						case BinXmlToken.SQL_NVARCHAR:
						case BinXmlToken.SQL_TEXT:
						case BinXmlToken.SQL_NTEXT:
							goto IL_17B;
						case (BinXmlToken)21:
						case (BinXmlToken)25:
						case (BinXmlToken)26:
							goto IL_137;
						default:
							switch (token)
							{
							case BinXmlToken.XSD_KATMAI_TIMEOFFSET:
							case BinXmlToken.XSD_KATMAI_DATETIMEOFFSET:
							case BinXmlToken.XSD_KATMAI_DATEOFFSET:
							case BinXmlToken.XSD_KATMAI_TIME:
							case BinXmlToken.XSD_KATMAI_DATETIME:
							case BinXmlToken.XSD_KATMAI_DATE:
							case BinXmlToken.XSD_TIME:
							case BinXmlToken.XSD_DATETIME:
							case BinXmlToken.XSD_DATE:
							case BinXmlToken.XSD_BINHEX:
							case BinXmlToken.XSD_BASE64:
							case BinXmlToken.XSD_DECIMAL:
							case BinXmlToken.XSD_BYTE:
							case BinXmlToken.XSD_UNSIGNEDSHORT:
							case BinXmlToken.XSD_UNSIGNEDINT:
							case BinXmlToken.XSD_UNSIGNEDLONG:
							case BinXmlToken.XSD_QNAME:
								break;
							case (BinXmlToken)128:
								goto IL_137;
							case BinXmlToken.XSD_BOOLEAN:
								result = (this._data[this._tokDataPos] > 0);
								goto IL_165;
							default:
								if (token - BinXmlToken.EndElem > 1)
								{
									goto IL_137;
								}
								return XmlConvert.ToBoolean(string.Empty);
							}
							break;
						}
						throw new InvalidCastException(SR.Format(SR.XmlBinary_CastNotSupported, this._token, "Boolean"));
						IL_137:
						goto IL_17B;
					}
					catch (InvalidCastException innerException)
					{
						throw new XmlException(SR.Xml_ReadContentAsFormatException, "Boolean", innerException, null);
					}
					catch (FormatException innerException2)
					{
						throw new XmlException(SR.Xml_ReadContentAsFormatException, "Boolean", innerException2, null);
					}
					IL_165:
					num = this.FinishContentAsXXX(num);
					return result;
				}
			}
			finally
			{
				this._pos = num;
			}
			IL_17B:
			return base.ReadContentAsBoolean();
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x0007F884 File Offset: 0x0007E484
		public override DateTime ReadContentAsDateTime()
		{
			int num = this._pos;
			try
			{
				if (this.SetupContentAsXXX("ReadContentAsDateTime"))
				{
					DateTime result;
					try
					{
						BinXmlToken token = this._token;
						switch (token)
						{
						case BinXmlToken.SQL_SMALLINT:
						case BinXmlToken.SQL_INT:
						case BinXmlToken.SQL_REAL:
						case BinXmlToken.SQL_FLOAT:
						case BinXmlToken.SQL_MONEY:
						case BinXmlToken.SQL_BIT:
						case BinXmlToken.SQL_TINYINT:
						case BinXmlToken.SQL_BIGINT:
						case BinXmlToken.SQL_UUID:
						case BinXmlToken.SQL_DECIMAL:
						case BinXmlToken.SQL_NUMERIC:
						case BinXmlToken.SQL_BINARY:
						case BinXmlToken.SQL_VARBINARY:
						case BinXmlToken.SQL_SMALLMONEY:
						case BinXmlToken.SQL_IMAGE:
						case BinXmlToken.SQL_UDT:
							goto IL_FC;
						case BinXmlToken.SQL_CHAR:
						case BinXmlToken.SQL_NCHAR:
						case BinXmlToken.SQL_VARCHAR:
						case BinXmlToken.SQL_NVARCHAR:
						case BinXmlToken.SQL_TEXT:
						case BinXmlToken.SQL_NTEXT:
							goto IL_185;
						case BinXmlToken.SQL_DATETIME:
						case BinXmlToken.SQL_SMALLDATETIME:
							break;
						case (BinXmlToken)21:
						case (BinXmlToken)25:
						case (BinXmlToken)26:
							goto IL_12C;
						default:
							switch (token)
							{
							case BinXmlToken.XSD_KATMAI_TIMEOFFSET:
							case BinXmlToken.XSD_KATMAI_DATETIMEOFFSET:
							case BinXmlToken.XSD_KATMAI_DATEOFFSET:
							case BinXmlToken.XSD_KATMAI_TIME:
							case BinXmlToken.XSD_KATMAI_DATETIME:
							case BinXmlToken.XSD_KATMAI_DATE:
							case BinXmlToken.XSD_TIME:
							case BinXmlToken.XSD_DATETIME:
							case BinXmlToken.XSD_DATE:
								break;
							case (BinXmlToken)128:
								goto IL_12C;
							case BinXmlToken.XSD_BINHEX:
							case BinXmlToken.XSD_BASE64:
							case BinXmlToken.XSD_BOOLEAN:
							case BinXmlToken.XSD_DECIMAL:
							case BinXmlToken.XSD_BYTE:
							case BinXmlToken.XSD_UNSIGNEDSHORT:
							case BinXmlToken.XSD_UNSIGNEDINT:
							case BinXmlToken.XSD_UNSIGNEDLONG:
							case BinXmlToken.XSD_QNAME:
								goto IL_FC;
							default:
								if (token - BinXmlToken.EndElem > 1)
								{
									goto IL_12C;
								}
								return XmlConvert.ToDateTime(string.Empty, XmlDateTimeSerializationMode.RoundtripKind);
							}
							break;
						}
						result = this.ValueAsDateTime();
						goto IL_16F;
						IL_FC:
						throw new InvalidCastException(SR.Format(SR.XmlBinary_CastNotSupported, this._token, "DateTime"));
						IL_12C:
						goto IL_185;
					}
					catch (InvalidCastException innerException)
					{
						throw new XmlException(SR.Xml_ReadContentAsFormatException, "DateTime", innerException, null);
					}
					catch (FormatException innerException2)
					{
						throw new XmlException(SR.Xml_ReadContentAsFormatException, "DateTime", innerException2, null);
					}
					catch (OverflowException innerException3)
					{
						throw new XmlException(SR.Xml_ReadContentAsFormatException, "DateTime", innerException3, null);
					}
					IL_16F:
					num = this.FinishContentAsXXX(num);
					return result;
				}
			}
			finally
			{
				this._pos = num;
			}
			IL_185:
			return base.ReadContentAsDateTime();
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x0007FA84 File Offset: 0x0007E684
		public override double ReadContentAsDouble()
		{
			int num = this._pos;
			try
			{
				if (this.SetupContentAsXXX("ReadContentAsDouble"))
				{
					double result;
					try
					{
						BinXmlToken token = this._token;
						if (token <= BinXmlToken.XSD_KATMAI_DATE)
						{
							switch (token)
							{
							case BinXmlToken.SQL_SMALLINT:
							case BinXmlToken.SQL_INT:
							case BinXmlToken.SQL_MONEY:
							case BinXmlToken.SQL_BIT:
							case BinXmlToken.SQL_TINYINT:
							case BinXmlToken.SQL_BIGINT:
							case BinXmlToken.SQL_UUID:
							case BinXmlToken.SQL_DECIMAL:
							case BinXmlToken.SQL_NUMERIC:
							case BinXmlToken.SQL_BINARY:
							case BinXmlToken.SQL_VARBINARY:
							case BinXmlToken.SQL_DATETIME:
							case BinXmlToken.SQL_SMALLDATETIME:
							case BinXmlToken.SQL_SMALLMONEY:
							case BinXmlToken.SQL_IMAGE:
							case BinXmlToken.SQL_UDT:
								break;
							case BinXmlToken.SQL_REAL:
							case BinXmlToken.SQL_FLOAT:
								result = this.ValueAsDouble();
								goto IL_132;
							case BinXmlToken.SQL_CHAR:
							case BinXmlToken.SQL_NCHAR:
							case BinXmlToken.SQL_VARCHAR:
							case BinXmlToken.SQL_NVARCHAR:
							case BinXmlToken.SQL_TEXT:
							case BinXmlToken.SQL_NTEXT:
								goto IL_148;
							case (BinXmlToken)21:
							case (BinXmlToken)25:
							case (BinXmlToken)26:
								goto IL_EF;
							default:
								if (token - BinXmlToken.XSD_KATMAI_TIMEOFFSET > 5)
								{
									goto IL_EF;
								}
								break;
							}
						}
						else if (token - BinXmlToken.XSD_TIME > 11)
						{
							if (token - BinXmlToken.EndElem > 1)
							{
								goto IL_EF;
							}
							return XmlConvert.ToDouble(string.Empty);
						}
						throw new InvalidCastException(SR.Format(SR.XmlBinary_CastNotSupported, this._token, "Double"));
						IL_EF:
						goto IL_148;
					}
					catch (InvalidCastException innerException)
					{
						throw new XmlException(SR.Xml_ReadContentAsFormatException, "Double", innerException, null);
					}
					catch (FormatException innerException2)
					{
						throw new XmlException(SR.Xml_ReadContentAsFormatException, "Double", innerException2, null);
					}
					catch (OverflowException innerException3)
					{
						throw new XmlException(SR.Xml_ReadContentAsFormatException, "Double", innerException3, null);
					}
					IL_132:
					num = this.FinishContentAsXXX(num);
					return result;
				}
			}
			finally
			{
				this._pos = num;
			}
			IL_148:
			return base.ReadContentAsDouble();
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x0007FC48 File Offset: 0x0007E848
		public override float ReadContentAsFloat()
		{
			int num = this._pos;
			try
			{
				if (this.SetupContentAsXXX("ReadContentAsFloat"))
				{
					float result;
					try
					{
						BinXmlToken token = this._token;
						if (token <= BinXmlToken.XSD_KATMAI_DATE)
						{
							switch (token)
							{
							case BinXmlToken.SQL_SMALLINT:
							case BinXmlToken.SQL_INT:
							case BinXmlToken.SQL_MONEY:
							case BinXmlToken.SQL_BIT:
							case BinXmlToken.SQL_TINYINT:
							case BinXmlToken.SQL_BIGINT:
							case BinXmlToken.SQL_UUID:
							case BinXmlToken.SQL_DECIMAL:
							case BinXmlToken.SQL_NUMERIC:
							case BinXmlToken.SQL_BINARY:
							case BinXmlToken.SQL_VARBINARY:
							case BinXmlToken.SQL_DATETIME:
							case BinXmlToken.SQL_SMALLDATETIME:
							case BinXmlToken.SQL_SMALLMONEY:
							case BinXmlToken.SQL_IMAGE:
							case BinXmlToken.SQL_UDT:
								break;
							case BinXmlToken.SQL_REAL:
							case BinXmlToken.SQL_FLOAT:
								result = (float)this.ValueAsDouble();
								goto IL_133;
							case BinXmlToken.SQL_CHAR:
							case BinXmlToken.SQL_NCHAR:
							case BinXmlToken.SQL_VARCHAR:
							case BinXmlToken.SQL_NVARCHAR:
							case BinXmlToken.SQL_TEXT:
							case BinXmlToken.SQL_NTEXT:
								goto IL_149;
							case (BinXmlToken)21:
							case (BinXmlToken)25:
							case (BinXmlToken)26:
								goto IL_F0;
							default:
								if (token - BinXmlToken.XSD_KATMAI_TIMEOFFSET > 5)
								{
									goto IL_F0;
								}
								break;
							}
						}
						else if (token - BinXmlToken.XSD_TIME > 11)
						{
							if (token - BinXmlToken.EndElem > 1)
							{
								goto IL_F0;
							}
							return XmlConvert.ToSingle(string.Empty);
						}
						throw new InvalidCastException(SR.Format(SR.XmlBinary_CastNotSupported, this._token, "Float"));
						IL_F0:
						goto IL_149;
					}
					catch (InvalidCastException innerException)
					{
						throw new XmlException(SR.Xml_ReadContentAsFormatException, "Float", innerException, null);
					}
					catch (FormatException innerException2)
					{
						throw new XmlException(SR.Xml_ReadContentAsFormatException, "Float", innerException2, null);
					}
					catch (OverflowException innerException3)
					{
						throw new XmlException(SR.Xml_ReadContentAsFormatException, "Float", innerException3, null);
					}
					IL_133:
					num = this.FinishContentAsXXX(num);
					return result;
				}
			}
			finally
			{
				this._pos = num;
			}
			IL_149:
			return base.ReadContentAsFloat();
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x0007FE0C File Offset: 0x0007EA0C
		public override decimal ReadContentAsDecimal()
		{
			int num = this._pos;
			try
			{
				if (this.SetupContentAsXXX("ReadContentAsDecimal"))
				{
					decimal result;
					try
					{
						BinXmlToken token = this._token;
						switch (token)
						{
						case BinXmlToken.SQL_SMALLINT:
						case BinXmlToken.SQL_INT:
						case BinXmlToken.SQL_MONEY:
						case BinXmlToken.SQL_BIT:
						case BinXmlToken.SQL_TINYINT:
						case BinXmlToken.SQL_BIGINT:
						case BinXmlToken.SQL_DECIMAL:
						case BinXmlToken.SQL_NUMERIC:
						case BinXmlToken.SQL_SMALLMONEY:
							break;
						case BinXmlToken.SQL_REAL:
						case BinXmlToken.SQL_FLOAT:
						case BinXmlToken.SQL_UUID:
						case BinXmlToken.SQL_BINARY:
						case BinXmlToken.SQL_VARBINARY:
						case BinXmlToken.SQL_DATETIME:
						case BinXmlToken.SQL_SMALLDATETIME:
						case BinXmlToken.SQL_IMAGE:
						case BinXmlToken.SQL_UDT:
							goto IL_FC;
						case BinXmlToken.SQL_CHAR:
						case BinXmlToken.SQL_NCHAR:
						case BinXmlToken.SQL_VARCHAR:
						case BinXmlToken.SQL_NVARCHAR:
						case BinXmlToken.SQL_TEXT:
						case BinXmlToken.SQL_NTEXT:
							goto IL_184;
						case (BinXmlToken)21:
						case (BinXmlToken)25:
						case (BinXmlToken)26:
							goto IL_12B;
						default:
							switch (token)
							{
							case BinXmlToken.XSD_KATMAI_TIMEOFFSET:
							case BinXmlToken.XSD_KATMAI_DATETIMEOFFSET:
							case BinXmlToken.XSD_KATMAI_DATEOFFSET:
							case BinXmlToken.XSD_KATMAI_TIME:
							case BinXmlToken.XSD_KATMAI_DATETIME:
							case BinXmlToken.XSD_KATMAI_DATE:
							case BinXmlToken.XSD_TIME:
							case BinXmlToken.XSD_DATETIME:
							case BinXmlToken.XSD_DATE:
							case BinXmlToken.XSD_BINHEX:
							case BinXmlToken.XSD_BASE64:
							case BinXmlToken.XSD_BOOLEAN:
							case BinXmlToken.XSD_QNAME:
								goto IL_FC;
							case (BinXmlToken)128:
								goto IL_12B;
							case BinXmlToken.XSD_DECIMAL:
							case BinXmlToken.XSD_BYTE:
							case BinXmlToken.XSD_UNSIGNEDSHORT:
							case BinXmlToken.XSD_UNSIGNEDINT:
							case BinXmlToken.XSD_UNSIGNEDLONG:
								break;
							default:
								if (token - BinXmlToken.EndElem > 1)
								{
									goto IL_12B;
								}
								return XmlConvert.ToDecimal(string.Empty);
							}
							break;
						}
						result = this.ValueAsDecimal();
						goto IL_16E;
						IL_FC:
						throw new InvalidCastException(SR.Format(SR.XmlBinary_CastNotSupported, this._token, "Decimal"));
						IL_12B:
						goto IL_184;
					}
					catch (InvalidCastException innerException)
					{
						throw new XmlException(SR.Xml_ReadContentAsFormatException, "Decimal", innerException, null);
					}
					catch (FormatException innerException2)
					{
						throw new XmlException(SR.Xml_ReadContentAsFormatException, "Decimal", innerException2, null);
					}
					catch (OverflowException innerException3)
					{
						throw new XmlException(SR.Xml_ReadContentAsFormatException, "Decimal", innerException3, null);
					}
					IL_16E:
					num = this.FinishContentAsXXX(num);
					return result;
				}
			}
			finally
			{
				this._pos = num;
			}
			IL_184:
			return base.ReadContentAsDecimal();
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x0008000C File Offset: 0x0007EC0C
		public override int ReadContentAsInt()
		{
			int num = this._pos;
			try
			{
				if (this.SetupContentAsXXX("ReadContentAsInt"))
				{
					int result;
					try
					{
						BinXmlToken token = this._token;
						switch (token)
						{
						case BinXmlToken.SQL_SMALLINT:
						case BinXmlToken.SQL_INT:
						case BinXmlToken.SQL_MONEY:
						case BinXmlToken.SQL_BIT:
						case BinXmlToken.SQL_TINYINT:
						case BinXmlToken.SQL_BIGINT:
						case BinXmlToken.SQL_DECIMAL:
						case BinXmlToken.SQL_NUMERIC:
						case BinXmlToken.SQL_SMALLMONEY:
							break;
						case BinXmlToken.SQL_REAL:
						case BinXmlToken.SQL_FLOAT:
						case BinXmlToken.SQL_UUID:
						case BinXmlToken.SQL_BINARY:
						case BinXmlToken.SQL_VARBINARY:
						case BinXmlToken.SQL_DATETIME:
						case BinXmlToken.SQL_SMALLDATETIME:
						case BinXmlToken.SQL_IMAGE:
						case BinXmlToken.SQL_UDT:
							goto IL_FD;
						case BinXmlToken.SQL_CHAR:
						case BinXmlToken.SQL_NCHAR:
						case BinXmlToken.SQL_VARCHAR:
						case BinXmlToken.SQL_NVARCHAR:
						case BinXmlToken.SQL_TEXT:
						case BinXmlToken.SQL_NTEXT:
							goto IL_185;
						case (BinXmlToken)21:
						case (BinXmlToken)25:
						case (BinXmlToken)26:
							goto IL_12C;
						default:
							switch (token)
							{
							case BinXmlToken.XSD_KATMAI_TIMEOFFSET:
							case BinXmlToken.XSD_KATMAI_DATETIMEOFFSET:
							case BinXmlToken.XSD_KATMAI_DATEOFFSET:
							case BinXmlToken.XSD_KATMAI_TIME:
							case BinXmlToken.XSD_KATMAI_DATETIME:
							case BinXmlToken.XSD_KATMAI_DATE:
							case BinXmlToken.XSD_TIME:
							case BinXmlToken.XSD_DATETIME:
							case BinXmlToken.XSD_DATE:
							case BinXmlToken.XSD_BINHEX:
							case BinXmlToken.XSD_BASE64:
							case BinXmlToken.XSD_BOOLEAN:
							case BinXmlToken.XSD_QNAME:
								goto IL_FD;
							case (BinXmlToken)128:
								goto IL_12C;
							case BinXmlToken.XSD_DECIMAL:
							case BinXmlToken.XSD_BYTE:
							case BinXmlToken.XSD_UNSIGNEDSHORT:
							case BinXmlToken.XSD_UNSIGNEDINT:
							case BinXmlToken.XSD_UNSIGNEDLONG:
								break;
							default:
								if (token - BinXmlToken.EndElem > 1)
								{
									goto IL_12C;
								}
								return XmlConvert.ToInt32(string.Empty);
							}
							break;
						}
						result = checked((int)this.ValueAsLong());
						goto IL_16F;
						IL_FD:
						throw new InvalidCastException(SR.Format(SR.XmlBinary_CastNotSupported, this._token, "Int32"));
						IL_12C:
						goto IL_185;
					}
					catch (InvalidCastException innerException)
					{
						throw new XmlException(SR.Xml_ReadContentAsFormatException, "Int32", innerException, null);
					}
					catch (FormatException innerException2)
					{
						throw new XmlException(SR.Xml_ReadContentAsFormatException, "Int32", innerException2, null);
					}
					catch (OverflowException innerException3)
					{
						throw new XmlException(SR.Xml_ReadContentAsFormatException, "Int32", innerException3, null);
					}
					IL_16F:
					num = this.FinishContentAsXXX(num);
					return result;
				}
			}
			finally
			{
				this._pos = num;
			}
			IL_185:
			return base.ReadContentAsInt();
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x0008020C File Offset: 0x0007EE0C
		public override long ReadContentAsLong()
		{
			int num = this._pos;
			try
			{
				if (this.SetupContentAsXXX("ReadContentAsLong"))
				{
					long result;
					try
					{
						BinXmlToken token = this._token;
						switch (token)
						{
						case BinXmlToken.SQL_SMALLINT:
						case BinXmlToken.SQL_INT:
						case BinXmlToken.SQL_MONEY:
						case BinXmlToken.SQL_BIT:
						case BinXmlToken.SQL_TINYINT:
						case BinXmlToken.SQL_BIGINT:
						case BinXmlToken.SQL_DECIMAL:
						case BinXmlToken.SQL_NUMERIC:
						case BinXmlToken.SQL_SMALLMONEY:
							break;
						case BinXmlToken.SQL_REAL:
						case BinXmlToken.SQL_FLOAT:
						case BinXmlToken.SQL_UUID:
						case BinXmlToken.SQL_BINARY:
						case BinXmlToken.SQL_VARBINARY:
						case BinXmlToken.SQL_DATETIME:
						case BinXmlToken.SQL_SMALLDATETIME:
						case BinXmlToken.SQL_IMAGE:
						case BinXmlToken.SQL_UDT:
							goto IL_FC;
						case BinXmlToken.SQL_CHAR:
						case BinXmlToken.SQL_NCHAR:
						case BinXmlToken.SQL_VARCHAR:
						case BinXmlToken.SQL_NVARCHAR:
						case BinXmlToken.SQL_TEXT:
						case BinXmlToken.SQL_NTEXT:
							goto IL_184;
						case (BinXmlToken)21:
						case (BinXmlToken)25:
						case (BinXmlToken)26:
							goto IL_12B;
						default:
							switch (token)
							{
							case BinXmlToken.XSD_KATMAI_TIMEOFFSET:
							case BinXmlToken.XSD_KATMAI_DATETIMEOFFSET:
							case BinXmlToken.XSD_KATMAI_DATEOFFSET:
							case BinXmlToken.XSD_KATMAI_TIME:
							case BinXmlToken.XSD_KATMAI_DATETIME:
							case BinXmlToken.XSD_KATMAI_DATE:
							case BinXmlToken.XSD_TIME:
							case BinXmlToken.XSD_DATETIME:
							case BinXmlToken.XSD_DATE:
							case BinXmlToken.XSD_BINHEX:
							case BinXmlToken.XSD_BASE64:
							case BinXmlToken.XSD_BOOLEAN:
							case BinXmlToken.XSD_QNAME:
								goto IL_FC;
							case (BinXmlToken)128:
								goto IL_12B;
							case BinXmlToken.XSD_DECIMAL:
							case BinXmlToken.XSD_BYTE:
							case BinXmlToken.XSD_UNSIGNEDSHORT:
							case BinXmlToken.XSD_UNSIGNEDINT:
							case BinXmlToken.XSD_UNSIGNEDLONG:
								break;
							default:
								if (token - BinXmlToken.EndElem > 1)
								{
									goto IL_12B;
								}
								return XmlConvert.ToInt64(string.Empty);
							}
							break;
						}
						result = this.ValueAsLong();
						goto IL_16E;
						IL_FC:
						throw new InvalidCastException(SR.Format(SR.XmlBinary_CastNotSupported, this._token, "Int64"));
						IL_12B:
						goto IL_184;
					}
					catch (InvalidCastException innerException)
					{
						throw new XmlException(SR.Xml_ReadContentAsFormatException, "Int64", innerException, null);
					}
					catch (FormatException innerException2)
					{
						throw new XmlException(SR.Xml_ReadContentAsFormatException, "Int64", innerException2, null);
					}
					catch (OverflowException innerException3)
					{
						throw new XmlException(SR.Xml_ReadContentAsFormatException, "Int64", innerException3, null);
					}
					IL_16E:
					num = this.FinishContentAsXXX(num);
					return result;
				}
			}
			finally
			{
				this._pos = num;
			}
			IL_184:
			return base.ReadContentAsLong();
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x0008040C File Offset: 0x0007F00C
		public override object ReadContentAsObject()
		{
			int num = this._pos;
			try
			{
				if (this.SetupContentAsXXX("ReadContentAsObject"))
				{
					object result;
					try
					{
						if (this.NodeType == XmlNodeType.Element || this.NodeType == XmlNodeType.EndElement)
						{
							result = string.Empty;
						}
						else
						{
							result = this.ValueAsObject(this._token, false);
						}
					}
					catch (InvalidCastException innerException)
					{
						throw new XmlException(SR.Xml_ReadContentAsFormatException, "Object", innerException, null);
					}
					catch (FormatException innerException2)
					{
						throw new XmlException(SR.Xml_ReadContentAsFormatException, "Object", innerException2, null);
					}
					catch (OverflowException innerException3)
					{
						throw new XmlException(SR.Xml_ReadContentAsFormatException, "Object", innerException3, null);
					}
					num = this.FinishContentAsXXX(num);
					return result;
				}
			}
			finally
			{
				this._pos = num;
			}
			return base.ReadContentAsObject();
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x000804E8 File Offset: 0x0007F0E8
		public override object ReadContentAs(Type returnType, IXmlNamespaceResolver namespaceResolver)
		{
			int num = this._pos;
			try
			{
				if (this.SetupContentAsXXX("ReadContentAs"))
				{
					object result;
					try
					{
						if (this.NodeType == XmlNodeType.Element || this.NodeType == XmlNodeType.EndElement)
						{
							result = string.Empty;
						}
						else if (returnType == this.ValueType || returnType == typeof(object))
						{
							result = this.ValueAsObject(this._token, false);
						}
						else
						{
							result = this.ValueAs(this._token, returnType, namespaceResolver);
						}
					}
					catch (InvalidCastException innerException)
					{
						throw new XmlException(SR.Xml_ReadContentAsFormatException, returnType.ToString(), innerException, null);
					}
					catch (FormatException innerException2)
					{
						throw new XmlException(SR.Xml_ReadContentAsFormatException, returnType.ToString(), innerException2, null);
					}
					catch (OverflowException innerException3)
					{
						throw new XmlException(SR.Xml_ReadContentAsFormatException, returnType.ToString(), innerException3, null);
					}
					num = this.FinishContentAsXXX(num);
					return result;
				}
			}
			finally
			{
				this._pos = num;
			}
			return base.ReadContentAs(returnType, namespaceResolver);
		}

		// Token: 0x060007C5 RID: 1989 RVA: 0x000805FC File Offset: 0x0007F1FC
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			if (XmlSqlBinaryReader.ScanState.XmlText == this._state)
			{
				IXmlNamespaceResolver xmlNamespaceResolver = (IXmlNamespaceResolver)this._textXmlReader;
				return xmlNamespaceResolver.GetNamespacesInScope(scope);
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			if (XmlNamespaceScope.Local == scope)
			{
				if (this._elemDepth > 0)
				{
					for (XmlSqlBinaryReader.NamespaceDecl namespaceDecl = this._elementStack[this._elemDepth].nsdecls; namespaceDecl != null; namespaceDecl = namespaceDecl.scopeLink)
					{
						dictionary.Add(namespaceDecl.prefix, namespaceDecl.uri);
					}
				}
			}
			else
			{
				foreach (XmlSqlBinaryReader.NamespaceDecl namespaceDecl2 in this._namespaces.Values)
				{
					if ((namespaceDecl2.scope != -1 || (scope == XmlNamespaceScope.All && "xml" == namespaceDecl2.prefix)) && (namespaceDecl2.prefix.Length > 0 || namespaceDecl2.uri.Length > 0))
					{
						dictionary.Add(namespaceDecl2.prefix, namespaceDecl2.uri);
					}
				}
			}
			return dictionary;
		}

		// Token: 0x060007C6 RID: 1990 RVA: 0x00080710 File Offset: 0x0007F310
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			if (XmlSqlBinaryReader.ScanState.XmlText == this._state)
			{
				IXmlNamespaceResolver xmlNamespaceResolver = (IXmlNamespaceResolver)this._textXmlReader;
				return xmlNamespaceResolver.LookupPrefix(namespaceName);
			}
			if (namespaceName == null)
			{
				return null;
			}
			string text = this._xnt.Get(namespaceName);
			if (text == null)
			{
				return null;
			}
			for (int i = this._elemDepth; i >= 0; i--)
			{
				for (XmlSqlBinaryReader.NamespaceDecl namespaceDecl = this._elementStack[i].nsdecls; namespaceDecl != null; namespaceDecl = namespaceDecl.scopeLink)
				{
					if (namespaceDecl.uri == text)
					{
						return namespaceDecl.prefix;
					}
				}
			}
			return null;
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x00080791 File Offset: 0x0007F391
		private void VerifyVersion(int requiredVersion, BinXmlToken token)
		{
			if ((int)this._version < requiredVersion)
			{
				throw this.ThrowUnexpectedToken(token);
			}
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x000807A4 File Offset: 0x0007F3A4
		private void AddInitNamespace(string prefix, string uri)
		{
			XmlSqlBinaryReader.NamespaceDecl namespaceDecl = new XmlSqlBinaryReader.NamespaceDecl(prefix, uri, this._elementStack[0].nsdecls, null, -1, true);
			this._elementStack[0].nsdecls = namespaceDecl;
			this._namespaces.Add(prefix, namespaceDecl);
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x000807EC File Offset: 0x0007F3EC
		private void AddName()
		{
			string array = this.ParseText();
			int symCount = this._symbolTables.symCount;
			this._symbolTables.symCount = symCount + 1;
			int num = symCount;
			string[] array2 = this._symbolTables.symtable;
			if (num == array2.Length)
			{
				string[] array3 = new string[checked(num * 2)];
				Array.Copy(array2, array3, num);
				array2 = (this._symbolTables.symtable = array3);
			}
			array2[num] = this._xnt.Add(array);
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x00080858 File Offset: 0x0007F458
		private void AddQName()
		{
			int num = this.ReadNameRef();
			int num2 = this.ReadNameRef();
			int num3 = this.ReadNameRef();
			int qnameCount = this._symbolTables.qnameCount;
			this._symbolTables.qnameCount = qnameCount + 1;
			int num4 = qnameCount;
			XmlSqlBinaryReader.QName[] array = this._symbolTables.qnametable;
			if (num4 == array.Length)
			{
				XmlSqlBinaryReader.QName[] array2 = new XmlSqlBinaryReader.QName[checked(num4 * 2)];
				Array.Copy(array, array2, num4);
				array = (this._symbolTables.qnametable = array2);
			}
			string[] symtable = this._symbolTables.symtable;
			string text = symtable[num2];
			string lname;
			string nsUri;
			if (num3 == 0)
			{
				if (num2 == 0 && num == 0)
				{
					return;
				}
				if (text.StartsWith("xmlns", StringComparison.Ordinal))
				{
					if (5 < text.Length)
					{
						if (6 == text.Length || ':' != text[5])
						{
							goto IL_104;
						}
						lname = this._xnt.Add(text.Substring(6));
						text = this._xmlns;
					}
					else
					{
						lname = text;
						text = string.Empty;
					}
					nsUri = this._nsxmlns;
					goto IL_F0;
				}
				IL_104:
				throw new XmlException(SR.Xml_BadNamespaceDecl, null);
			}
			else
			{
				lname = symtable[num3];
				nsUri = symtable[num];
			}
			IL_F0:
			array[num4].Set(text, lname, nsUri);
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x00080974 File Offset: 0x0007F574
		private void NameFlush()
		{
			this._symbolTables.symCount = (this._symbolTables.qnameCount = 1);
			Array.Clear(this._symbolTables.symtable, 1, this._symbolTables.symtable.Length - 1);
			Array.Clear(this._symbolTables.qnametable, 0, this._symbolTables.qnametable.Length);
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x000809DC File Offset: 0x0007F5DC
		private void SkipExtn()
		{
			int num = this.ParseMB32();
			checked
			{
				this._pos += num;
				this.Fill(-1);
			}
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x00080A08 File Offset: 0x0007F608
		private int ReadQNameRef()
		{
			int num = this.ParseMB32();
			if (num < 0 || num >= this._symbolTables.qnameCount)
			{
				throw new XmlException(SR.XmlBin_InvalidQNameID, string.Empty);
			}
			return num;
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x00080A40 File Offset: 0x0007F640
		private int ReadNameRef()
		{
			int num = this.ParseMB32();
			if (num < 0 || num >= this._symbolTables.symCount)
			{
				throw new XmlException(SR.XmlBin_InvalidQNameID, string.Empty);
			}
			return num;
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x00080A78 File Offset: 0x0007F678
		private bool FillAllowEOF()
		{
			if (this._eof)
			{
				return false;
			}
			byte[] array = this._data;
			int num = this._pos;
			int num2 = this._mark;
			int num3 = this._end;
			if (num2 == -1)
			{
				num2 = num;
			}
			if (num2 >= 0 && num2 < num3)
			{
				int num4 = num3 - num2;
				if (num4 > 7 * (array.Length / 8))
				{
					byte[] array2 = new byte[checked(array.Length * 2)];
					Array.Copy(array, num2, array2, 0, num4);
					array = (this._data = array2);
				}
				else
				{
					Array.Copy(array, num2, array, 0, num4);
				}
				num -= num2;
				num3 -= num2;
				this._tokDataPos -= num2;
				for (int i = 0; i < this._attrCount; i++)
				{
					this._attributes[i].AdjustPosition(-num2);
				}
				this._pos = num;
				this._mark = 0;
			}
			else
			{
				this._pos -= num3;
				this._mark -= num3;
				this._tokDataPos -= num3;
				num3 = 0;
			}
			int count = array.Length - num3;
			int num5 = this._inStrm.Read(array, num3, count);
			this._end = num3 + num5;
			this._eof = (num5 <= 0);
			return num5 > 0;
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x00080BAE File Offset: 0x0007F7AE
		private void Fill_(int require)
		{
			while (this.FillAllowEOF() && this._pos + require >= this._end)
			{
			}
			if (this._pos + require >= this._end)
			{
				throw this.ThrowXmlException(SR.Xml_UnexpectedEOF1);
			}
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x00080BE4 File Offset: 0x0007F7E4
		private void Fill(int require)
		{
			if (this._pos + require >= this._end)
			{
				this.Fill_(require);
			}
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x00080C00 File Offset: 0x0007F800
		private byte ReadByte()
		{
			this.Fill(0);
			byte[] data = this._data;
			int pos = this._pos;
			this._pos = pos + 1;
			return data[pos];
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x00080C2C File Offset: 0x0007F82C
		private ushort ReadUShort()
		{
			this.Fill(1);
			int pos = this._pos;
			byte[] data = this._data;
			ushort result = (ushort)((int)data[pos] + ((int)data[pos + 1] << 8));
			this._pos += 2;
			return result;
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x00080C6C File Offset: 0x0007F86C
		private int ParseMB32()
		{
			byte b = this.ReadByte();
			if (b > 127)
			{
				return this.ParseMB32_(b);
			}
			return (int)b;
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x00080C90 File Offset: 0x0007F890
		private int ParseMB32_(byte b)
		{
			uint num = (uint)(b & 127);
			b = this.ReadByte();
			uint num2 = (uint)(b & 127);
			num += num2 << 7;
			if (b > 127)
			{
				b = this.ReadByte();
				num2 = (uint)(b & 127);
				num += num2 << 14;
				if (b > 127)
				{
					b = this.ReadByte();
					num2 = (uint)(b & 127);
					num += num2 << 21;
					if (b > 127)
					{
						b = this.ReadByte();
						num2 = (uint)(b & 7);
						if (b > 7)
						{
							throw this.ThrowXmlException(SR.XmlBinary_ValueTooBig);
						}
						num += num2 << 28;
					}
				}
			}
			return (int)num;
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x00080D10 File Offset: 0x0007F910
		private int ParseMB32(int pos)
		{
			byte[] data = this._data;
			byte b = data[pos++];
			uint num = (uint)(b & 127);
			if (b > 127)
			{
				b = data[pos++];
				uint num2 = (uint)(b & 127);
				num += num2 << 7;
				if (b > 127)
				{
					b = data[pos++];
					num2 = (uint)(b & 127);
					num += num2 << 14;
					if (b > 127)
					{
						b = data[pos++];
						num2 = (uint)(b & 127);
						num += num2 << 21;
						if (b > 127)
						{
							b = data[pos++];
							num2 = (uint)(b & 7);
							if (b > 7)
							{
								throw this.ThrowXmlException(SR.XmlBinary_ValueTooBig);
							}
							num += num2 << 28;
						}
					}
				}
			}
			return (int)num;
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x00080C6C File Offset: 0x0007F86C
		private int ParseMB64()
		{
			byte b = this.ReadByte();
			if (b > 127)
			{
				return this.ParseMB32_(b);
			}
			return (int)b;
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x00080DA9 File Offset: 0x0007F9A9
		private BinXmlToken PeekToken()
		{
			while (this._pos >= this._end && this.FillAllowEOF())
			{
			}
			if (this._pos >= this._end)
			{
				return BinXmlToken.EOF;
			}
			return (BinXmlToken)this._data[this._pos];
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x00080DE0 File Offset: 0x0007F9E0
		private BinXmlToken ReadToken()
		{
			while (this._pos >= this._end && this.FillAllowEOF())
			{
			}
			if (this._pos >= this._end)
			{
				return BinXmlToken.EOF;
			}
			byte[] data = this._data;
			int pos = this._pos;
			this._pos = pos + 1;
			return data[pos];
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x00080E2C File Offset: 0x0007FA2C
		private BinXmlToken NextToken2(BinXmlToken token)
		{
			for (;;)
			{
				if (token <= BinXmlToken.Extn)
				{
					if (token != BinXmlToken.NmFlush)
					{
						if (token != BinXmlToken.Extn)
						{
							break;
						}
						this.SkipExtn();
					}
					else
					{
						this.NameFlush();
					}
				}
				else if (token != BinXmlToken.QName)
				{
					if (token != BinXmlToken.Name)
					{
						break;
					}
					this.AddName();
				}
				else
				{
					this.AddQName();
				}
				token = this.ReadToken();
			}
			return token;
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x00080E90 File Offset: 0x0007FA90
		private BinXmlToken NextToken1()
		{
			int pos = this._pos;
			BinXmlToken binXmlToken;
			if (pos >= this._end)
			{
				binXmlToken = this.ReadToken();
			}
			else
			{
				binXmlToken = (BinXmlToken)this._data[pos];
				this._pos = pos + 1;
			}
			if (binXmlToken >= BinXmlToken.NmFlush && binXmlToken <= BinXmlToken.Name)
			{
				return this.NextToken2(binXmlToken);
			}
			return binXmlToken;
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x00080EE4 File Offset: 0x0007FAE4
		private BinXmlToken NextToken()
		{
			int pos = this._pos;
			if (pos < this._end)
			{
				BinXmlToken binXmlToken = (BinXmlToken)this._data[pos];
				if (binXmlToken < BinXmlToken.NmFlush || binXmlToken > BinXmlToken.Name)
				{
					this._pos = pos + 1;
					return binXmlToken;
				}
			}
			return this.NextToken1();
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x00080F2C File Offset: 0x0007FB2C
		private BinXmlToken PeekNextToken()
		{
			BinXmlToken binXmlToken = this.NextToken();
			if (BinXmlToken.EOF != binXmlToken)
			{
				this._pos--;
			}
			return binXmlToken;
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x00080F54 File Offset: 0x0007FB54
		private BinXmlToken RescanNextToken()
		{
			checked
			{
				BinXmlToken binXmlToken;
				for (;;)
				{
					binXmlToken = this.ReadToken();
					if (binXmlToken <= BinXmlToken.Extn)
					{
						if (binXmlToken != BinXmlToken.NmFlush)
						{
							if (binXmlToken != BinXmlToken.Extn)
							{
								break;
							}
							int num = this.ParseMB32();
							this._pos += num;
						}
					}
					else if (binXmlToken != BinXmlToken.QName)
					{
						if (binXmlToken != BinXmlToken.Name)
						{
							break;
						}
						int num2 = this.ParseMB32();
						this._pos += 2 * num2;
					}
					else
					{
						this.ParseMB32();
						this.ParseMB32();
						this.ParseMB32();
					}
				}
				return binXmlToken;
			}
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x00080FDC File Offset: 0x0007FBDC
		private string ParseText()
		{
			int mark = this._mark;
			string @string;
			try
			{
				if (mark < 0)
				{
					this._mark = this._pos;
				}
				int pos;
				int cch = this.ScanText(out pos);
				@string = this.GetString(pos, cch);
			}
			finally
			{
				if (mark < 0)
				{
					this._mark = -1;
				}
			}
			return @string;
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x00081034 File Offset: 0x0007FC34
		private int ScanText(out int start)
		{
			int num = this.ParseMB32();
			int mark = this._mark;
			int pos = this._pos;
			checked
			{
				this._pos += num * 2;
				if (this._pos > this._end)
				{
					this.Fill(-1);
				}
			}
			start = pos - (mark - this._mark);
			return num;
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x00081088 File Offset: 0x0007FC88
		private string GetString(int pos, int cch)
		{
			checked
			{
				if (pos + cch * 2 > this._end)
				{
					throw new XmlException(SR.Xml_UnexpectedEOF1, null);
				}
				if (cch == 0)
				{
					return string.Empty;
				}
				if ((pos & 1) == 0)
				{
					return this.GetStringAligned(this._data, pos, cch);
				}
				return this._unicode.GetString(this._data, pos, cch * 2);
			}
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x000810E0 File Offset: 0x0007FCE0
		private unsafe string GetStringAligned(byte[] data, int offset, int cch)
		{
			byte* ptr;
			if (data == null || data.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &data[0];
			}
			char* value = (char*)(ptr + offset);
			return new string(value, 0, cch);
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x00081114 File Offset: 0x0007FD14
		private string GetAttributeText(int i)
		{
			string val = this._attributes[i].val;
			if (val != null)
			{
				return val;
			}
			int pos = this._pos;
			string result;
			try
			{
				this._pos = this._attributes[i].contentPos;
				BinXmlToken binXmlToken = this.RescanNextToken();
				if (BinXmlToken.Attr == binXmlToken || BinXmlToken.EndAttrs == binXmlToken)
				{
					result = "";
				}
				else
				{
					this._token = binXmlToken;
					this.ReScanOverValue(binXmlToken);
					result = this.ValueAsString(binXmlToken);
				}
			}
			finally
			{
				this._pos = pos;
			}
			return result;
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x000811A8 File Offset: 0x0007FDA8
		private int LocateAttribute(string name, string ns)
		{
			for (int i = 0; i < this._attrCount; i++)
			{
				if (this._attributes[i].name.MatchNs(name, ns))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x000811E4 File Offset: 0x0007FDE4
		private int LocateAttribute(string name)
		{
			string prefix;
			string lname;
			ValidateNames.SplitQName(name, out prefix, out lname);
			for (int i = 0; i < this._attrCount; i++)
			{
				if (this._attributes[i].name.MatchPrefix(prefix, lname))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x0008122C File Offset: 0x0007FE2C
		private void PositionOnAttribute(int i)
		{
			this._attrIndex = i;
			this._qnameOther = this._attributes[i - 1].name;
			if (this._state == XmlSqlBinaryReader.ScanState.Doc)
			{
				this._parentNodeType = this._nodetype;
			}
			this._token = BinXmlToken.Attr;
			this._nodetype = XmlNodeType.Attribute;
			this._state = XmlSqlBinaryReader.ScanState.Attr;
			this._valueType = XmlSqlBinaryReader.TypeOfObject;
			this._stringValue = null;
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x00081298 File Offset: 0x0007FE98
		private void GrowElements()
		{
			int num = this._elementStack.Length * 2;
			XmlSqlBinaryReader.ElemInfo[] array = new XmlSqlBinaryReader.ElemInfo[num];
			Array.Copy(this._elementStack, array, this._elementStack.Length);
			this._elementStack = array;
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x000812D4 File Offset: 0x0007FED4
		private void GrowAttributes()
		{
			int num = this._attributes.Length * 2;
			XmlSqlBinaryReader.AttrInfo[] array = new XmlSqlBinaryReader.AttrInfo[num];
			Array.Copy(this._attributes, array, this._attrCount);
			this._attributes = array;
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x0008130C File Offset: 0x0007FF0C
		private void ClearAttributes()
		{
			if (this._attrCount != 0)
			{
				this._attrCount = 0;
			}
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x00081320 File Offset: 0x0007FF20
		private void PushNamespace(string prefix, string ns, bool implied)
		{
			if (prefix == "xml")
			{
				return;
			}
			int elemDepth = this._elemDepth;
			XmlSqlBinaryReader.NamespaceDecl namespaceDecl;
			this._namespaces.TryGetValue(prefix, out namespaceDecl);
			if (namespaceDecl != null)
			{
				if (namespaceDecl.uri == ns)
				{
					if (!implied && namespaceDecl.implied && namespaceDecl.scope == elemDepth)
					{
						namespaceDecl.implied = false;
					}
					return;
				}
				this._qnameElement.CheckPrefixNS(prefix, ns);
				if (prefix.Length != 0)
				{
					for (int i = 0; i < this._attrCount; i++)
					{
						if (this._attributes[i].name.prefix.Length != 0)
						{
							this._attributes[i].name.CheckPrefixNS(prefix, ns);
						}
					}
				}
			}
			XmlSqlBinaryReader.NamespaceDecl namespaceDecl2 = new XmlSqlBinaryReader.NamespaceDecl(prefix, ns, this._elementStack[elemDepth].nsdecls, namespaceDecl, elemDepth, implied);
			this._elementStack[elemDepth].nsdecls = namespaceDecl2;
			this._namespaces[prefix] = namespaceDecl2;
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x00081418 File Offset: 0x00080018
		private void PopNamespaces(XmlSqlBinaryReader.NamespaceDecl firstInScopeChain)
		{
			XmlSqlBinaryReader.NamespaceDecl scopeLink;
			for (XmlSqlBinaryReader.NamespaceDecl namespaceDecl = firstInScopeChain; namespaceDecl != null; namespaceDecl = scopeLink)
			{
				if (namespaceDecl.prevLink == null)
				{
					this._namespaces.Remove(namespaceDecl.prefix);
				}
				else
				{
					this._namespaces[namespaceDecl.prefix] = namespaceDecl.prevLink;
				}
				scopeLink = namespaceDecl.scopeLink;
				namespaceDecl.prevLink = null;
				namespaceDecl.scopeLink = null;
			}
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x00081478 File Offset: 0x00080078
		private void GenerateImpliedXmlnsAttrs()
		{
			for (XmlSqlBinaryReader.NamespaceDecl namespaceDecl = this._elementStack[this._elemDepth].nsdecls; namespaceDecl != null; namespaceDecl = namespaceDecl.scopeLink)
			{
				if (namespaceDecl.implied)
				{
					if (this._attrCount == this._attributes.Length)
					{
						this.GrowAttributes();
					}
					XmlSqlBinaryReader.QName n;
					if (namespaceDecl.prefix.Length == 0)
					{
						n = new XmlSqlBinaryReader.QName(string.Empty, this._xmlns, this._nsxmlns);
					}
					else
					{
						n = new XmlSqlBinaryReader.QName(this._xmlns, this._xnt.Add(namespaceDecl.prefix), this._nsxmlns);
					}
					this._attributes[this._attrCount].Set(n, namespaceDecl.uri);
					this._attrCount++;
				}
			}
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x00081548 File Offset: 0x00080148
		private bool ReadInit(bool skipXmlDecl)
		{
			string res;
			if (!this._sniffed)
			{
				ushort num = this.ReadUShort();
				if (num != 65503)
				{
					res = SR.XmlBinary_InvalidSignature;
					goto IL_1E6;
				}
			}
			this._version = this.ReadByte();
			if (this._version != 1 && this._version != 2)
			{
				res = SR.XmlBinary_InvalidProtocolVersion;
			}
			else
			{
				if (1200 == this.ReadUShort())
				{
					this._state = XmlSqlBinaryReader.ScanState.Doc;
					if (BinXmlToken.XmlDecl == this.PeekToken())
					{
						this._pos++;
						this._attributes[0].Set(new XmlSqlBinaryReader.QName(string.Empty, this._xnt.Add("version"), string.Empty), this.ParseText());
						this._attrCount = 1;
						if (BinXmlToken.Encoding == this.PeekToken())
						{
							this._pos++;
							this._attributes[1].Set(new XmlSqlBinaryReader.QName(string.Empty, this._xnt.Add("encoding"), string.Empty), this.ParseText());
							this._attrCount++;
						}
						byte b = this.ReadByte();
						if (b != 0)
						{
							if (b - 1 > 1)
							{
								res = SR.XmlBinary_InvalidStandalone;
								goto IL_1E6;
							}
							this._attributes[this._attrCount].Set(new XmlSqlBinaryReader.QName(string.Empty, this._xnt.Add("standalone"), string.Empty), (b == 1) ? "yes" : "no");
							this._attrCount++;
						}
						if (!skipXmlDecl)
						{
							XmlSqlBinaryReader.QName qnameElement = new XmlSqlBinaryReader.QName(string.Empty, this._xnt.Add("xml"), string.Empty);
							this._qnameOther = (this._qnameElement = qnameElement);
							this._nodetype = XmlNodeType.XmlDeclaration;
							this._posAfterAttrs = this._pos;
							return true;
						}
					}
					return this.ReadDoc();
				}
				res = SR.XmlBinary_UnsupportedCodePage;
			}
			IL_1E6:
			this._state = XmlSqlBinaryReader.ScanState.Error;
			throw new XmlException(res, null);
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x0008174C File Offset: 0x0008034C
		private void ScanAttributes()
		{
			int num = -1;
			int num2 = -1;
			this._mark = this._pos;
			string text = null;
			bool flag = false;
			BinXmlToken binXmlToken;
			while (BinXmlToken.EndAttrs != (binXmlToken = this.NextToken()))
			{
				if (BinXmlToken.Attr == binXmlToken)
				{
					if (text != null)
					{
						this.PushNamespace(text, string.Empty, false);
						text = null;
					}
					if (this._attrCount == this._attributes.Length)
					{
						this.GrowAttributes();
					}
					XmlSqlBinaryReader.QName qname = this._symbolTables.qnametable[this.ReadQNameRef()];
					this._attributes[this._attrCount].Set(qname, this._pos);
					if (qname.prefix == "xml")
					{
						if (qname.localname == "lang")
						{
							num2 = this._attrCount;
						}
						else if (qname.localname == "space")
						{
							num = this._attrCount;
						}
					}
					else if (Ref.Equal(qname.namespaceUri, this._nsxmlns))
					{
						text = qname.localname;
						if (text == "xmlns")
						{
							text = string.Empty;
						}
					}
					else if (qname.prefix.Length != 0)
					{
						if (qname.namespaceUri.Length == 0)
						{
							throw new XmlException(SR.Xml_PrefixForEmptyNs, string.Empty);
						}
						this.PushNamespace(qname.prefix, qname.namespaceUri, true);
					}
					else if (qname.namespaceUri.Length != 0)
					{
						throw this.ThrowXmlException(SR.XmlBinary_AttrWithNsNoPrefix, qname.localname, qname.namespaceUri);
					}
					this._attrCount++;
					flag = false;
				}
				else
				{
					this.ScanOverValue(binXmlToken, true, true);
					if (flag)
					{
						throw this.ThrowNotSupported(SR.XmlBinary_ListsOfValuesNotSupported);
					}
					string stringValue = this._stringValue;
					if (stringValue != null)
					{
						this._attributes[this._attrCount - 1].val = stringValue;
						this._stringValue = null;
					}
					if (text != null)
					{
						string ns = this._xnt.Add(this.ValueAsString(binXmlToken));
						this.PushNamespace(text, ns, false);
						text = null;
					}
					flag = true;
				}
			}
			if (num != -1)
			{
				string attributeText = this.GetAttributeText(num);
				XmlSpace xmlSpace = XmlSpace.None;
				if (attributeText == "preserve")
				{
					xmlSpace = XmlSpace.Preserve;
				}
				else if (attributeText == "default")
				{
					xmlSpace = XmlSpace.Default;
				}
				this._elementStack[this._elemDepth].xmlSpace = xmlSpace;
				this._xmlspacePreserve = (XmlSpace.Preserve == xmlSpace);
			}
			if (num2 != -1)
			{
				this._elementStack[this._elemDepth].xmlLang = this.GetAttributeText(num2);
			}
			if (this._attrCount < 200)
			{
				this.SimpleCheckForDuplicateAttributes();
				return;
			}
			this.HashCheckForDuplicateAttributes();
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x000819F0 File Offset: 0x000805F0
		private void SimpleCheckForDuplicateAttributes()
		{
			for (int i = 0; i < this._attrCount; i++)
			{
				string localname;
				string namespaceUri;
				this._attributes[i].GetLocalnameAndNamespaceUri(out localname, out namespaceUri);
				for (int j = i + 1; j < this._attrCount; j++)
				{
					if (this._attributes[j].MatchNS(localname, namespaceUri))
					{
						throw new XmlException(SR.Xml_DupAttributeName, this._attributes[i].name.ToString());
					}
				}
			}
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x00081A74 File Offset: 0x00080674
		private void HashCheckForDuplicateAttributes()
		{
			int i;
			checked
			{
				for (i = 256; i < this._attrCount; i *= 2)
				{
				}
				if (this._attrHashTbl.Length < i)
				{
					this._attrHashTbl = new int[i];
				}
			}
			for (int j = 0; j < this._attrCount; j++)
			{
				string localname;
				string namespaceUri;
				int localnameAndNamespaceUriAndHash = this._attributes[j].GetLocalnameAndNamespaceUriAndHash(out localname, out namespaceUri);
				int num = localnameAndNamespaceUriAndHash & i - 1;
				int num2 = this._attrHashTbl[num];
				this._attrHashTbl[num] = j + 1;
				this._attributes[j].prevHash = num2;
				while (num2 != 0)
				{
					num2--;
					if (this._attributes[num2].MatchHashNS(localnameAndNamespaceUriAndHash, localname, namespaceUri))
					{
						throw new XmlException(SR.Xml_DupAttributeName, this._attributes[j].name.ToString());
					}
					num2 = this._attributes[num2].prevHash;
				}
			}
			Array.Clear(this._attrHashTbl, 0, i);
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x00081B7C File Offset: 0x0008077C
		private string XmlDeclValue()
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < this._attrCount; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append(' ');
				}
				stringBuilder.Append(this._attributes[i].name.localname);
				stringBuilder.Append("=\"");
				stringBuilder.Append(this._attributes[i].val);
				stringBuilder.Append('"');
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x00081C00 File Offset: 0x00080800
		private string CDATAValue()
		{
			string text = this.GetString(this._tokDataPos, this._tokLen);
			StringBuilder stringBuilder = null;
			while (this.PeekToken() == BinXmlToken.CData)
			{
				this._pos++;
				if (stringBuilder == null)
				{
					stringBuilder = new StringBuilder(text.Length + text.Length / 2);
					stringBuilder.Append(text);
				}
				stringBuilder.Append(this.ParseText());
			}
			if (stringBuilder != null)
			{
				text = stringBuilder.ToString();
			}
			this._stringValue = text;
			return text;
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x00081C80 File Offset: 0x00080880
		private void FinishCDATA()
		{
			for (;;)
			{
				BinXmlToken binXmlToken = this.PeekToken();
				if (binXmlToken == BinXmlToken.EndCData)
				{
					break;
				}
				if (binXmlToken != BinXmlToken.CData)
				{
					goto IL_3F;
				}
				this._pos++;
				int num;
				this.ScanText(out num);
			}
			this._pos++;
			return;
			IL_3F:
			throw new XmlException(SR.XmlBin_MissingEndCDATA);
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x00081CD8 File Offset: 0x000808D8
		private void FinishEndElement()
		{
			XmlSqlBinaryReader.NamespaceDecl firstInScopeChain = this._elementStack[this._elemDepth].Clear();
			this.PopNamespaces(firstInScopeChain);
			this._elemDepth--;
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x00081D14 File Offset: 0x00080914
		private bool ReadDoc()
		{
			XmlNodeType nodetype = this._nodetype;
			if (nodetype != XmlNodeType.Element)
			{
				if (nodetype != XmlNodeType.CDATA)
				{
					if (nodetype == XmlNodeType.EndElement)
					{
						this.FinishEndElement();
					}
				}
				else
				{
					this.FinishCDATA();
				}
			}
			else if (this._isEmpty)
			{
				this.FinishEndElement();
				this._isEmpty = false;
			}
			for (;;)
			{
				this._nodetype = XmlNodeType.None;
				this._mark = -1;
				if (this._qnameOther.localname.Length != 0)
				{
					this._qnameOther.Clear();
				}
				this.ClearAttributes();
				this._attrCount = 0;
				this._valueType = XmlSqlBinaryReader.TypeOfString;
				this._stringValue = null;
				this._hasTypedValue = false;
				this._token = this.NextToken();
				BinXmlToken token = this._token;
				if (token <= BinXmlToken.XSD_KATMAI_DATE)
				{
					switch (token)
					{
					case BinXmlToken.EOF:
						goto IL_191;
					case BinXmlToken.Error:
					case (BinXmlToken)21:
					case (BinXmlToken)25:
					case (BinXmlToken)26:
						goto IL_27C;
					case BinXmlToken.SQL_SMALLINT:
					case BinXmlToken.SQL_INT:
					case BinXmlToken.SQL_REAL:
					case BinXmlToken.SQL_FLOAT:
					case BinXmlToken.SQL_MONEY:
					case BinXmlToken.SQL_BIT:
					case BinXmlToken.SQL_TINYINT:
					case BinXmlToken.SQL_BIGINT:
					case BinXmlToken.SQL_UUID:
					case BinXmlToken.SQL_DECIMAL:
					case BinXmlToken.SQL_NUMERIC:
					case BinXmlToken.SQL_BINARY:
					case BinXmlToken.SQL_CHAR:
					case BinXmlToken.SQL_NCHAR:
					case BinXmlToken.SQL_VARBINARY:
					case BinXmlToken.SQL_VARCHAR:
					case BinXmlToken.SQL_NVARCHAR:
					case BinXmlToken.SQL_DATETIME:
					case BinXmlToken.SQL_SMALLDATETIME:
					case BinXmlToken.SQL_SMALLMONEY:
					case BinXmlToken.SQL_TEXT:
					case BinXmlToken.SQL_IMAGE:
					case BinXmlToken.SQL_NTEXT:
					case BinXmlToken.SQL_UDT:
						break;
					default:
						if (token - BinXmlToken.XSD_KATMAI_TIMEOFFSET > 5)
						{
							goto Block_8;
						}
						break;
					}
				}
				else if (token - BinXmlToken.XSD_TIME > 11)
				{
					switch (token)
					{
					case BinXmlToken.EndNest:
						goto IL_22D;
					case BinXmlToken.Nest:
						goto IL_218;
					case BinXmlToken.XmlText:
						goto IL_242;
					case (BinXmlToken)238:
					case BinXmlToken.QName:
					case BinXmlToken.Name:
					case BinXmlToken.EndCData:
					case BinXmlToken.EndAttrs:
					case BinXmlToken.Attr:
						goto IL_27C;
					case BinXmlToken.CData:
						goto IL_210;
					case BinXmlToken.Comment:
						this.ImplReadComment();
						if (this._ignoreComments)
						{
							continue;
						}
						return true;
					case BinXmlToken.PI:
						this.ImplReadPI();
						if (this._ignorePIs)
						{
							continue;
						}
						return true;
					case BinXmlToken.EndElem:
						goto IL_1BA;
					case BinXmlToken.Element:
						goto IL_1AF;
					default:
						if (token != BinXmlToken.DocType)
						{
							goto Block_11;
						}
						this.ImplReadDoctype();
						if (this._dtdProcessing == DtdProcessing.Ignore)
						{
							continue;
						}
						if (this._prevNameInfo != null)
						{
							continue;
						}
						return true;
					}
				}
				this.ImplReadData(this._token);
				if (XmlNodeType.Text == this._nodetype)
				{
					goto Block_18;
				}
				if (!this._ignoreWhitespace || this._xmlspacePreserve)
				{
					return true;
				}
			}
			Block_8:
			Block_11:
			goto IL_27C;
			IL_191:
			if (this._elemDepth > 0)
			{
				throw new XmlException(SR.Xml_UnexpectedEOF1, null);
			}
			this._state = XmlSqlBinaryReader.ScanState.EOF;
			return false;
			IL_1AF:
			this.ImplReadElement();
			return true;
			IL_1BA:
			this.ImplReadEndElement();
			return true;
			IL_210:
			this.ImplReadCDATA();
			return true;
			IL_218:
			this.ImplReadNest();
			this._sniffed = false;
			return this.ReadInit(true);
			IL_22D:
			if (this._prevNameInfo != null)
			{
				this.ImplReadEndNest();
				return this.ReadDoc();
			}
			goto IL_27C;
			IL_242:
			this.ImplReadXmlText();
			return true;
			Block_18:
			this.CheckAllowContent();
			return true;
			IL_27C:
			throw this.ThrowUnexpectedToken(this._token);
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x00081FAC File Offset: 0x00080BAC
		private void ImplReadData(BinXmlToken tokenType)
		{
			this._mark = this._pos;
			if (tokenType <= BinXmlToken.SQL_NVARCHAR)
			{
				if (tokenType - BinXmlToken.SQL_CHAR > 1 && tokenType - BinXmlToken.SQL_VARCHAR > 1)
				{
					goto IL_3F;
				}
			}
			else if (tokenType != BinXmlToken.SQL_TEXT && tokenType != BinXmlToken.SQL_NTEXT)
			{
				goto IL_3F;
			}
			this._valueType = XmlSqlBinaryReader.TypeOfString;
			this._hasTypedValue = false;
			goto IL_58;
			IL_3F:
			this._valueType = this.GetValueType(this._token);
			this._hasTypedValue = true;
			IL_58:
			this._nodetype = this.ScanOverValue(this._token, false, true);
			BinXmlToken binXmlToken = this.PeekNextToken();
			switch (binXmlToken)
			{
			case BinXmlToken.SQL_SMALLINT:
			case BinXmlToken.SQL_INT:
			case BinXmlToken.SQL_REAL:
			case BinXmlToken.SQL_FLOAT:
			case BinXmlToken.SQL_MONEY:
			case BinXmlToken.SQL_BIT:
			case BinXmlToken.SQL_TINYINT:
			case BinXmlToken.SQL_BIGINT:
			case BinXmlToken.SQL_UUID:
			case BinXmlToken.SQL_DECIMAL:
			case BinXmlToken.SQL_NUMERIC:
			case BinXmlToken.SQL_BINARY:
			case BinXmlToken.SQL_CHAR:
			case BinXmlToken.SQL_NCHAR:
			case BinXmlToken.SQL_VARBINARY:
			case BinXmlToken.SQL_VARCHAR:
			case BinXmlToken.SQL_NVARCHAR:
			case BinXmlToken.SQL_DATETIME:
			case BinXmlToken.SQL_SMALLDATETIME:
			case BinXmlToken.SQL_SMALLMONEY:
			case BinXmlToken.SQL_TEXT:
			case BinXmlToken.SQL_IMAGE:
			case BinXmlToken.SQL_NTEXT:
			case BinXmlToken.SQL_UDT:
				break;
			case (BinXmlToken)21:
			case (BinXmlToken)25:
			case (BinXmlToken)26:
				return;
			default:
				if (binXmlToken - BinXmlToken.XSD_KATMAI_TIMEOFFSET > 5 && binXmlToken - BinXmlToken.XSD_TIME > 11)
				{
					return;
				}
				break;
			}
			throw this.ThrowNotSupported(SR.XmlBinary_ListsOfValuesNotSupported);
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x000820C0 File Offset: 0x00080CC0
		private void ImplReadElement()
		{
			if (3 != this._docState || 9 != this._docState)
			{
				switch (this._docState)
				{
				case -1:
					throw this.ThrowUnexpectedToken(this._token);
				case 0:
					this._docState = 9;
					break;
				case 1:
				case 2:
					this._docState = 3;
					break;
				}
			}
			this._elemDepth++;
			if (this._elemDepth == this._elementStack.Length)
			{
				this.GrowElements();
			}
			XmlSqlBinaryReader.QName qname = this._symbolTables.qnametable[this.ReadQNameRef()];
			this._qnameOther = (this._qnameElement = qname);
			this._elementStack[this._elemDepth].Set(qname, this._xmlspacePreserve);
			this.PushNamespace(qname.prefix, qname.namespaceUri, true);
			BinXmlToken binXmlToken = this.PeekNextToken();
			if (BinXmlToken.Attr == binXmlToken)
			{
				this.ScanAttributes();
				binXmlToken = this.PeekNextToken();
			}
			this.GenerateImpliedXmlnsAttrs();
			if (BinXmlToken.EndElem == binXmlToken)
			{
				this.NextToken();
				this._isEmpty = true;
			}
			else if (BinXmlToken.SQL_NVARCHAR == binXmlToken)
			{
				if (this._mark < 0)
				{
					this._mark = this._pos;
				}
				this._pos++;
				if (this.ReadByte() == 0)
				{
					if (247 != this.ReadByte())
					{
						this._pos -= 3;
					}
					else
					{
						this._pos--;
					}
				}
				else
				{
					this._pos -= 2;
				}
			}
			this._nodetype = XmlNodeType.Element;
			this._valueType = XmlSqlBinaryReader.TypeOfObject;
			this._posAfterAttrs = this._pos;
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x00082260 File Offset: 0x00080E60
		private void ImplReadEndElement()
		{
			if (this._elemDepth == 0)
			{
				throw this.ThrowXmlException(SR.Xml_UnexpectedEndTag);
			}
			int elemDepth = this._elemDepth;
			if (1 == elemDepth && 3 == this._docState)
			{
				this._docState = -1;
			}
			this._qnameOther = this._elementStack[elemDepth].name;
			this._xmlspacePreserve = this._elementStack[elemDepth].xmlspacePreserve;
			this._nodetype = XmlNodeType.EndElement;
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x000822D4 File Offset: 0x00080ED4
		private void ImplReadDoctype()
		{
			if (this._dtdProcessing == DtdProcessing.Prohibit)
			{
				throw this.ThrowXmlException(SR.Xml_DtdIsProhibited);
			}
			int docState = this._docState;
			if (docState <= 1)
			{
				this._docState = 2;
				this._qnameOther.localname = this.ParseText();
				if (BinXmlToken.System == this.PeekToken())
				{
					this._pos++;
					XmlSqlBinaryReader.AttrInfo[] attributes = this._attributes;
					int attrCount = this._attrCount;
					this._attrCount = attrCount + 1;
					attributes[attrCount].Set(new XmlSqlBinaryReader.QName(string.Empty, this._xnt.Add("SYSTEM"), string.Empty), this.ParseText());
				}
				if (BinXmlToken.Public == this.PeekToken())
				{
					this._pos++;
					XmlSqlBinaryReader.AttrInfo[] attributes2 = this._attributes;
					int attrCount = this._attrCount;
					this._attrCount = attrCount + 1;
					attributes2[attrCount].Set(new XmlSqlBinaryReader.QName(string.Empty, this._xnt.Add("PUBLIC"), string.Empty), this.ParseText());
				}
				if (BinXmlToken.Subset == this.PeekToken())
				{
					this._pos++;
					this._mark = this._pos;
					this._tokLen = this.ScanText(out this._tokDataPos);
				}
				else
				{
					this._tokLen = (this._tokDataPos = 0);
				}
				this._nodetype = XmlNodeType.DocumentType;
				this._posAfterAttrs = this._pos;
				return;
			}
			if (docState == 9)
			{
				throw this.ThrowXmlException(SR.Xml_DtdNotAllowedInFragment);
			}
			throw this.ThrowXmlException(SR.Xml_BadDTDLocation);
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x00082458 File Offset: 0x00081058
		private void ImplReadPI()
		{
			this._qnameOther.localname = this._symbolTables.symtable[this.ReadNameRef()];
			this._mark = this._pos;
			this._tokLen = this.ScanText(out this._tokDataPos);
			this._nodetype = XmlNodeType.ProcessingInstruction;
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x000824A7 File Offset: 0x000810A7
		private void ImplReadComment()
		{
			this._nodetype = XmlNodeType.Comment;
			this._mark = this._pos;
			this._tokLen = this.ScanText(out this._tokDataPos);
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x000824CE File Offset: 0x000810CE
		private void ImplReadCDATA()
		{
			this.CheckAllowContent();
			this._nodetype = XmlNodeType.CDATA;
			this._mark = this._pos;
			this._tokLen = this.ScanText(out this._tokDataPos);
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x000824FB File Offset: 0x000810FB
		private void ImplReadNest()
		{
			this.CheckAllowContent();
			this._prevNameInfo = new XmlSqlBinaryReader.NestedBinXml(this._symbolTables, this._docState, this._prevNameInfo);
			this._symbolTables.Init();
			this._docState = 0;
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x00082534 File Offset: 0x00081134
		private void ImplReadEndNest()
		{
			XmlSqlBinaryReader.NestedBinXml prevNameInfo = this._prevNameInfo;
			this._symbolTables = prevNameInfo.symbolTables;
			this._docState = prevNameInfo.docState;
			this._prevNameInfo = prevNameInfo.next;
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x0008256C File Offset: 0x0008116C
		private void ImplReadXmlText()
		{
			this.CheckAllowContent();
			string xmlFragment = this.ParseText();
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(this._xnt);
			foreach (XmlSqlBinaryReader.NamespaceDecl namespaceDecl in this._namespaces.Values)
			{
				if (namespaceDecl.scope > 0)
				{
					xmlNamespaceManager.AddNamespace(namespaceDecl.prefix, namespaceDecl.uri);
				}
			}
			XmlReaderSettings settings = this.Settings;
			settings.ReadOnly = false;
			settings.NameTable = this._xnt;
			settings.DtdProcessing = DtdProcessing.Prohibit;
			if (this._elemDepth != 0)
			{
				settings.ConformanceLevel = ConformanceLevel.Fragment;
			}
			settings.ReadOnly = true;
			XmlParserContext context = new XmlParserContext(this._xnt, xmlNamespaceManager, this.XmlLang, this.XmlSpace);
			this._textXmlReader = new XmlTextReaderImpl(xmlFragment, context, settings);
			if (!this._textXmlReader.Read() || (this._textXmlReader.NodeType == XmlNodeType.XmlDeclaration && !this._textXmlReader.Read()))
			{
				this._state = XmlSqlBinaryReader.ScanState.Doc;
				this.ReadDoc();
				return;
			}
			this._state = XmlSqlBinaryReader.ScanState.XmlText;
			this.UpdateFromTextReader();
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x0008269C File Offset: 0x0008129C
		private void UpdateFromTextReader()
		{
			XmlReader textXmlReader = this._textXmlReader;
			this._nodetype = textXmlReader.NodeType;
			this._qnameOther.prefix = textXmlReader.Prefix;
			this._qnameOther.localname = textXmlReader.LocalName;
			this._qnameOther.namespaceUri = textXmlReader.NamespaceURI;
			this._valueType = textXmlReader.ValueType;
			this._isEmpty = textXmlReader.IsEmptyElement;
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x00082707 File Offset: 0x00081307
		private bool UpdateFromTextReader(bool needUpdate)
		{
			if (needUpdate)
			{
				this.UpdateFromTextReader();
			}
			return needUpdate;
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x00082714 File Offset: 0x00081314
		private void CheckAllowContent()
		{
			int docState = this._docState;
			if (docState == 0)
			{
				this._docState = 9;
				return;
			}
			if (docState != 3 && docState != 9)
			{
				throw this.ThrowXmlException(SR.Xml_InvalidRootData);
			}
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x0008274C File Offset: 0x0008134C
		private Type[] GenerateTokenTypeMap()
		{
			Type[] array = new Type[256];
			array[134] = typeof(bool);
			array[7] = typeof(byte);
			array[136] = typeof(sbyte);
			array[1] = typeof(short);
			array[137] = typeof(ushort);
			array[138] = typeof(uint);
			array[3] = typeof(float);
			array[4] = typeof(double);
			array[8] = typeof(long);
			array[139] = typeof(ulong);
			array[140] = typeof(XmlQualifiedName);
			Type typeFromHandle = typeof(int);
			array[6] = typeFromHandle;
			array[2] = typeFromHandle;
			Type typeFromHandle2 = typeof(decimal);
			array[20] = typeFromHandle2;
			array[5] = typeFromHandle2;
			array[10] = typeFromHandle2;
			array[11] = typeFromHandle2;
			array[135] = typeFromHandle2;
			Type typeFromHandle3 = typeof(DateTime);
			array[19] = typeFromHandle3;
			array[18] = typeFromHandle3;
			array[129] = typeFromHandle3;
			array[130] = typeFromHandle3;
			array[131] = typeFromHandle3;
			array[127] = typeFromHandle3;
			array[126] = typeFromHandle3;
			array[125] = typeFromHandle3;
			Type typeFromHandle4 = typeof(DateTimeOffset);
			array[124] = typeFromHandle4;
			array[123] = typeFromHandle4;
			array[122] = typeFromHandle4;
			Type typeFromHandle5 = typeof(byte[]);
			array[15] = typeFromHandle5;
			array[12] = typeFromHandle5;
			array[23] = typeFromHandle5;
			array[27] = typeFromHandle5;
			array[132] = typeFromHandle5;
			array[133] = typeFromHandle5;
			array[13] = XmlSqlBinaryReader.TypeOfString;
			array[16] = XmlSqlBinaryReader.TypeOfString;
			array[22] = XmlSqlBinaryReader.TypeOfString;
			array[14] = XmlSqlBinaryReader.TypeOfString;
			array[17] = XmlSqlBinaryReader.TypeOfString;
			array[24] = XmlSqlBinaryReader.TypeOfString;
			array[9] = XmlSqlBinaryReader.TypeOfString;
			return array;
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x00082914 File Offset: 0x00081514
		private Type GetValueType(BinXmlToken token)
		{
			Type type = XmlSqlBinaryReader.s_tokenTypeMap[(int)token];
			if (type == null)
			{
				throw this.ThrowUnexpectedToken(token);
			}
			return type;
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x0008293D File Offset: 0x0008153D
		private void ReScanOverValue(BinXmlToken token)
		{
			this.ScanOverValue(token, true, false);
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x0008294C File Offset: 0x0008154C
		private XmlNodeType ScanOverValue(BinXmlToken token, bool attr, bool checkChars)
		{
			if (token != BinXmlToken.SQL_NVARCHAR)
			{
				return this.ScanOverAnyValue(token, attr, checkChars);
			}
			if (this._mark < 0)
			{
				this._mark = this._pos;
			}
			this._tokLen = this.ParseMB32();
			this._tokDataPos = this._pos;
			checked
			{
				this._pos += this._tokLen * 2;
				this.Fill(-1);
				if (checkChars && this._checkCharacters)
				{
					return this.CheckText(attr);
				}
				if (!attr)
				{
					return this.CheckTextIsWS();
				}
				return XmlNodeType.Text;
			}
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x000829D0 File Offset: 0x000815D0
		private XmlNodeType ScanOverAnyValue(BinXmlToken token, bool attr, bool checkChars)
		{
			if (this._mark < 0)
			{
				this._mark = this._pos;
			}
			checked
			{
				switch (token)
				{
				case BinXmlToken.SQL_SMALLINT:
					goto IL_109;
				case BinXmlToken.SQL_INT:
				case BinXmlToken.SQL_REAL:
				case BinXmlToken.SQL_SMALLDATETIME:
				case BinXmlToken.SQL_SMALLMONEY:
					goto IL_12F;
				case BinXmlToken.SQL_FLOAT:
				case BinXmlToken.SQL_MONEY:
				case BinXmlToken.SQL_BIGINT:
				case BinXmlToken.SQL_DATETIME:
					goto IL_155;
				case BinXmlToken.SQL_BIT:
				case BinXmlToken.SQL_TINYINT:
					break;
				case BinXmlToken.SQL_UUID:
					this._tokDataPos = this._pos;
					this._tokLen = 16;
					this._pos += 16;
					goto IL_2BA;
				case BinXmlToken.SQL_DECIMAL:
				case BinXmlToken.SQL_NUMERIC:
					goto IL_1A3;
				case BinXmlToken.SQL_BINARY:
				case BinXmlToken.SQL_VARBINARY:
				case BinXmlToken.SQL_IMAGE:
				case BinXmlToken.SQL_UDT:
					goto IL_1D3;
				case BinXmlToken.SQL_CHAR:
				case BinXmlToken.SQL_VARCHAR:
				case BinXmlToken.SQL_TEXT:
					this._tokLen = this.ParseMB64();
					this._tokDataPos = this._pos;
					this._pos += this._tokLen;
					if (checkChars && this._checkCharacters)
					{
						this.Fill(-1);
						string text = this.ValueAsString(token);
						XmlConvert.VerifyCharData(text, ExceptionType.ArgumentException, ExceptionType.XmlException);
						this._stringValue = text;
						goto IL_2BA;
					}
					goto IL_2BA;
				case BinXmlToken.SQL_NCHAR:
				case BinXmlToken.SQL_NVARCHAR:
				case BinXmlToken.SQL_NTEXT:
					return this.ScanOverValue(BinXmlToken.SQL_NVARCHAR, attr, checkChars);
				case (BinXmlToken)21:
				case (BinXmlToken)25:
				case (BinXmlToken)26:
					goto IL_2B2;
				default:
					switch (token)
					{
					case BinXmlToken.XSD_KATMAI_TIMEOFFSET:
					case BinXmlToken.XSD_KATMAI_DATETIMEOFFSET:
					case BinXmlToken.XSD_KATMAI_DATEOFFSET:
					case BinXmlToken.XSD_KATMAI_TIME:
					case BinXmlToken.XSD_KATMAI_DATETIME:
					case BinXmlToken.XSD_KATMAI_DATE:
						this.VerifyVersion(2, token);
						this._tokDataPos = this._pos;
						this._tokLen = this.GetXsdKatmaiTokenLength(token);
						this._pos += this._tokLen;
						goto IL_2BA;
					case (BinXmlToken)128:
						goto IL_2B2;
					case BinXmlToken.XSD_TIME:
					case BinXmlToken.XSD_DATETIME:
					case BinXmlToken.XSD_DATE:
					case BinXmlToken.XSD_UNSIGNEDLONG:
						goto IL_155;
					case BinXmlToken.XSD_BINHEX:
					case BinXmlToken.XSD_BASE64:
						goto IL_1D3;
					case BinXmlToken.XSD_BOOLEAN:
					case BinXmlToken.XSD_BYTE:
						break;
					case BinXmlToken.XSD_DECIMAL:
						goto IL_1A3;
					case BinXmlToken.XSD_UNSIGNEDSHORT:
						goto IL_109;
					case BinXmlToken.XSD_UNSIGNEDINT:
						goto IL_12F;
					case BinXmlToken.XSD_QNAME:
						this._tokDataPos = this._pos;
						this.ParseMB32();
						goto IL_2BA;
					default:
						goto IL_2B2;
					}
					break;
				}
				this._tokDataPos = this._pos;
				this._tokLen = 1;
				this._pos++;
				goto IL_2BA;
				IL_109:
				this._tokDataPos = this._pos;
				this._tokLen = 2;
				this._pos += 2;
				goto IL_2BA;
				IL_12F:
				this._tokDataPos = this._pos;
				this._tokLen = 4;
				this._pos += 4;
				goto IL_2BA;
				IL_155:
				this._tokDataPos = this._pos;
				this._tokLen = 8;
				this._pos += 8;
				goto IL_2BA;
				IL_1A3:
				this._tokDataPos = this._pos;
				this._tokLen = this.ParseMB64();
				this._pos += this._tokLen;
				goto IL_2BA;
				IL_1D3:
				this._tokLen = this.ParseMB64();
				this._tokDataPos = this._pos;
				this._pos += this._tokLen;
				goto IL_2BA;
				IL_2B2:
				throw this.ThrowUnexpectedToken(token);
				IL_2BA:
				this.Fill(-1);
				return XmlNodeType.Text;
			}
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x00082CA0 File Offset: 0x000818A0
		private unsafe XmlNodeType CheckText(bool attr)
		{
			XmlCharType xmlCharType = this._xmlCharType;
			byte[] data;
			byte* ptr;
			if ((data = this._data) == null || data.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &data[0];
			}
			int pos = this._pos;
			int num = this._tokDataPos;
			if (!attr)
			{
				for (;;)
				{
					int num2 = num + 2;
					if (num2 > pos)
					{
						break;
					}
					if (ptr[num + 1] != 0 || !xmlCharType.IsWhiteSpace((char)ptr[num]))
					{
						goto IL_6C;
					}
					num = num2;
				}
				if (!this._xmlspacePreserve)
				{
					return XmlNodeType.Whitespace;
				}
				return XmlNodeType.SignificantWhitespace;
			}
			char c;
			char c2;
			for (;;)
			{
				IL_6C:
				int num3 = num + 2;
				if (num3 > pos)
				{
					break;
				}
				c = (char)((int)ptr[num] | (int)ptr[num + 1] << 8);
				if (this._xmlCharType.IsCharData(c))
				{
					num = num3;
				}
				else
				{
					if (!XmlCharType.IsHighSurrogate((int)c))
					{
						goto Block_8;
					}
					if (num + 4 > pos)
					{
						goto Block_9;
					}
					c2 = (char)((int)ptr[num + 2] | (int)ptr[num + 3] << 8);
					if (!XmlCharType.IsLowSurrogate((int)c2))
					{
						goto Block_10;
					}
					num += 4;
				}
			}
			return XmlNodeType.Text;
			Block_8:
			throw XmlConvert.CreateInvalidCharException(c, '\0', ExceptionType.XmlException);
			Block_9:
			throw this.ThrowXmlException(SR.Xml_InvalidSurrogateMissingLowChar);
			Block_10:
			throw XmlConvert.CreateInvalidSurrogatePairException(c, c2);
		}

		// Token: 0x06000809 RID: 2057 RVA: 0x00082DA4 File Offset: 0x000819A4
		private XmlNodeType CheckTextIsWS()
		{
			byte[] data = this._data;
			int i = this._tokDataPos;
			while (i < this._pos)
			{
				if (data[i + 1] == 0)
				{
					byte b = data[i];
					if (b - 9 <= 1 || b == 13 || b == 32)
					{
						i += 2;
						continue;
					}
				}
				return XmlNodeType.Text;
			}
			if (this._xmlspacePreserve)
			{
				return XmlNodeType.SignificantWhitespace;
			}
			return XmlNodeType.Whitespace;
		}

		// Token: 0x0600080A RID: 2058 RVA: 0x00082DF9 File Offset: 0x000819F9
		private void CheckValueTokenBounds()
		{
			if (this._end - this._tokDataPos < this._tokLen)
			{
				throw this.ThrowXmlException(SR.Xml_UnexpectedEOF1);
			}
		}

		// Token: 0x0600080B RID: 2059 RVA: 0x00082E1C File Offset: 0x00081A1C
		private int GetXsdKatmaiTokenLength(BinXmlToken token)
		{
			switch (token)
			{
			case BinXmlToken.XSD_KATMAI_TIMEOFFSET:
			case BinXmlToken.XSD_KATMAI_DATETIMEOFFSET:
			case BinXmlToken.XSD_KATMAI_DATEOFFSET:
			{
				this.Fill(0);
				byte scale = this._data[this._pos];
				return 6 + this.XsdKatmaiTimeScaleToValueLength(scale);
			}
			case BinXmlToken.XSD_KATMAI_TIME:
			case BinXmlToken.XSD_KATMAI_DATETIME:
			{
				this.Fill(0);
				byte scale = this._data[this._pos];
				return 4 + this.XsdKatmaiTimeScaleToValueLength(scale);
			}
			case BinXmlToken.XSD_KATMAI_DATE:
				return 3;
			default:
				throw this.ThrowUnexpectedToken(this._token);
			}
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x00082E98 File Offset: 0x00081A98
		private unsafe int XsdKatmaiTimeScaleToValueLength(byte scale)
		{
			if (scale > 7)
			{
				throw new XmlException(SR.SqlTypes_ArithOverflow, null);
			}
			return (int)(*XmlSqlBinaryReader.XsdKatmaiTimeScaleToValueLengthMap[(int)scale]);
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x00082EC4 File Offset: 0x00081AC4
		private long ValueAsLong()
		{
			this.CheckValueTokenBounds();
			BinXmlToken token = this._token;
			switch (token)
			{
			case BinXmlToken.SQL_SMALLINT:
				return (long)this.GetInt16(this._tokDataPos);
			case BinXmlToken.SQL_INT:
				return (long)this.GetInt32(this._tokDataPos);
			case BinXmlToken.SQL_REAL:
			case BinXmlToken.SQL_FLOAT:
			{
				double num = this.ValueAsDouble();
				return (long)num;
			}
			case BinXmlToken.SQL_MONEY:
			case BinXmlToken.SQL_DECIMAL:
			case BinXmlToken.SQL_NUMERIC:
			case BinXmlToken.SQL_SMALLMONEY:
				break;
			case BinXmlToken.SQL_BIT:
			case BinXmlToken.SQL_TINYINT:
			{
				byte b = this._data[this._tokDataPos];
				return (long)((ulong)b);
			}
			case BinXmlToken.SQL_BIGINT:
				return this.GetInt64(this._tokDataPos);
			case BinXmlToken.SQL_UUID:
			case BinXmlToken.SQL_BINARY:
			case BinXmlToken.SQL_CHAR:
			case BinXmlToken.SQL_NCHAR:
			case BinXmlToken.SQL_VARBINARY:
			case BinXmlToken.SQL_VARCHAR:
			case BinXmlToken.SQL_NVARCHAR:
			case BinXmlToken.SQL_DATETIME:
			case BinXmlToken.SQL_SMALLDATETIME:
				goto IL_11E;
			default:
				switch (token)
				{
				case BinXmlToken.XSD_DECIMAL:
					break;
				case BinXmlToken.XSD_BYTE:
				{
					sbyte b2 = (sbyte)this._data[this._tokDataPos];
					return (long)b2;
				}
				case BinXmlToken.XSD_UNSIGNEDSHORT:
					return (long)((ulong)this.GetUInt16(this._tokDataPos));
				case BinXmlToken.XSD_UNSIGNEDINT:
					return (long)((ulong)this.GetUInt32(this._tokDataPos));
				case BinXmlToken.XSD_UNSIGNEDLONG:
				{
					ulong @uint = this.GetUInt64(this._tokDataPos);
					return checked((long)@uint);
				}
				default:
					goto IL_11E;
				}
				break;
			}
			decimal value = this.ValueAsDecimal();
			return (long)value;
			IL_11E:
			throw this.ThrowUnexpectedToken(this._token);
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x00082FFB File Offset: 0x00081BFB
		private ulong ValueAsULong()
		{
			if (BinXmlToken.XSD_UNSIGNEDLONG == this._token)
			{
				this.CheckValueTokenBounds();
				return this.GetUInt64(this._tokDataPos);
			}
			throw this.ThrowUnexpectedToken(this._token);
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x0008302C File Offset: 0x00081C2C
		private decimal ValueAsDecimal()
		{
			this.CheckValueTokenBounds();
			BinXmlToken token = this._token;
			switch (token)
			{
			case BinXmlToken.SQL_SMALLINT:
			case BinXmlToken.SQL_INT:
			case BinXmlToken.SQL_BIT:
			case BinXmlToken.SQL_TINYINT:
			case BinXmlToken.SQL_BIGINT:
				break;
			case BinXmlToken.SQL_REAL:
				return new decimal(this.GetSingle(this._tokDataPos));
			case BinXmlToken.SQL_FLOAT:
				return new decimal(this.GetDouble(this._tokDataPos));
			case BinXmlToken.SQL_MONEY:
			{
				BinXmlSqlMoney binXmlSqlMoney = new BinXmlSqlMoney(this.GetInt64(this._tokDataPos));
				return binXmlSqlMoney.ToDecimal();
			}
			case BinXmlToken.SQL_UUID:
			case BinXmlToken.SQL_BINARY:
			case BinXmlToken.SQL_CHAR:
			case BinXmlToken.SQL_NCHAR:
			case BinXmlToken.SQL_VARBINARY:
			case BinXmlToken.SQL_VARCHAR:
			case BinXmlToken.SQL_NVARCHAR:
			case BinXmlToken.SQL_DATETIME:
			case BinXmlToken.SQL_SMALLDATETIME:
				goto IL_124;
			case BinXmlToken.SQL_DECIMAL:
			case BinXmlToken.SQL_NUMERIC:
				goto IL_FC;
			case BinXmlToken.SQL_SMALLMONEY:
			{
				BinXmlSqlMoney binXmlSqlMoney2 = new BinXmlSqlMoney(this.GetInt32(this._tokDataPos));
				return binXmlSqlMoney2.ToDecimal();
			}
			default:
				switch (token)
				{
				case BinXmlToken.XSD_DECIMAL:
					goto IL_FC;
				case BinXmlToken.XSD_BYTE:
				case BinXmlToken.XSD_UNSIGNEDSHORT:
				case BinXmlToken.XSD_UNSIGNEDINT:
					break;
				case BinXmlToken.XSD_UNSIGNEDLONG:
					return new decimal(this.ValueAsULong());
				default:
					goto IL_124;
				}
				break;
			}
			return new decimal(this.ValueAsLong());
			IL_FC:
			BinXmlSqlDecimal binXmlSqlDecimal = new BinXmlSqlDecimal(this._data, this._tokDataPos, this._token == BinXmlToken.XSD_DECIMAL);
			return binXmlSqlDecimal.ToDecimal();
			IL_124:
			throw this.ThrowUnexpectedToken(this._token);
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x0008316C File Offset: 0x00081D6C
		private double ValueAsDouble()
		{
			this.CheckValueTokenBounds();
			BinXmlToken token = this._token;
			switch (token)
			{
			case BinXmlToken.SQL_SMALLINT:
			case BinXmlToken.SQL_INT:
			case BinXmlToken.SQL_BIT:
			case BinXmlToken.SQL_TINYINT:
			case BinXmlToken.SQL_BIGINT:
				break;
			case BinXmlToken.SQL_REAL:
				return (double)this.GetSingle(this._tokDataPos);
			case BinXmlToken.SQL_FLOAT:
				return this.GetDouble(this._tokDataPos);
			case BinXmlToken.SQL_MONEY:
			case BinXmlToken.SQL_DECIMAL:
			case BinXmlToken.SQL_NUMERIC:
			case BinXmlToken.SQL_SMALLMONEY:
				goto IL_B3;
			case BinXmlToken.SQL_UUID:
			case BinXmlToken.SQL_BINARY:
			case BinXmlToken.SQL_CHAR:
			case BinXmlToken.SQL_NCHAR:
			case BinXmlToken.SQL_VARBINARY:
			case BinXmlToken.SQL_VARCHAR:
			case BinXmlToken.SQL_NVARCHAR:
			case BinXmlToken.SQL_DATETIME:
			case BinXmlToken.SQL_SMALLDATETIME:
				goto IL_C0;
			default:
				switch (token)
				{
				case BinXmlToken.XSD_DECIMAL:
					goto IL_B3;
				case BinXmlToken.XSD_BYTE:
				case BinXmlToken.XSD_UNSIGNEDSHORT:
				case BinXmlToken.XSD_UNSIGNEDINT:
					break;
				case BinXmlToken.XSD_UNSIGNEDLONG:
					return this.ValueAsULong();
				default:
					goto IL_C0;
				}
				break;
			}
			return (double)this.ValueAsLong();
			IL_B3:
			return (double)this.ValueAsDecimal();
			IL_C0:
			throw this.ThrowUnexpectedToken(this._token);
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x00083248 File Offset: 0x00081E48
		private DateTime ValueAsDateTime()
		{
			this.CheckValueTokenBounds();
			BinXmlToken token = this._token;
			if (token == BinXmlToken.SQL_DATETIME)
			{
				int tokDataPos = this._tokDataPos;
				int @int = this.GetInt32(tokDataPos);
				uint @uint = this.GetUInt32(tokDataPos + 4);
				return BinXmlDateTime.SqlDateTimeToDateTime(@int, @uint);
			}
			if (token != BinXmlToken.SQL_SMALLDATETIME)
			{
				switch (token)
				{
				case BinXmlToken.XSD_KATMAI_TIMEOFFSET:
					return BinXmlDateTime.XsdKatmaiTimeOffsetToDateTime(this._data, this._tokDataPos);
				case BinXmlToken.XSD_KATMAI_DATETIMEOFFSET:
					return BinXmlDateTime.XsdKatmaiDateTimeOffsetToDateTime(this._data, this._tokDataPos);
				case BinXmlToken.XSD_KATMAI_DATEOFFSET:
					return BinXmlDateTime.XsdKatmaiDateOffsetToDateTime(this._data, this._tokDataPos);
				case BinXmlToken.XSD_KATMAI_TIME:
					return BinXmlDateTime.XsdKatmaiTimeToDateTime(this._data, this._tokDataPos);
				case BinXmlToken.XSD_KATMAI_DATETIME:
					return BinXmlDateTime.XsdKatmaiDateTimeToDateTime(this._data, this._tokDataPos);
				case BinXmlToken.XSD_KATMAI_DATE:
					return BinXmlDateTime.XsdKatmaiDateToDateTime(this._data, this._tokDataPos);
				case BinXmlToken.XSD_TIME:
				{
					long int2 = this.GetInt64(this._tokDataPos);
					return BinXmlDateTime.XsdTimeToDateTime(int2);
				}
				case BinXmlToken.XSD_DATETIME:
				{
					long int3 = this.GetInt64(this._tokDataPos);
					return BinXmlDateTime.XsdDateTimeToDateTime(int3);
				}
				case BinXmlToken.XSD_DATE:
				{
					long int4 = this.GetInt64(this._tokDataPos);
					return BinXmlDateTime.XsdDateToDateTime(int4);
				}
				}
				throw this.ThrowUnexpectedToken(this._token);
			}
			int tokDataPos2 = this._tokDataPos;
			short int5 = this.GetInt16(tokDataPos2);
			ushort uint2 = this.GetUInt16(tokDataPos2 + 2);
			return BinXmlDateTime.SqlSmallDateTimeToDateTime(int5, uint2);
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x000833A8 File Offset: 0x00081FA8
		private DateTimeOffset ValueAsDateTimeOffset()
		{
			this.CheckValueTokenBounds();
			DateTimeOffset result;
			switch (this._token)
			{
			case BinXmlToken.XSD_KATMAI_TIMEOFFSET:
				result = BinXmlDateTime.XsdKatmaiTimeOffsetToDateTimeOffset(this._data, this._tokDataPos);
				break;
			case BinXmlToken.XSD_KATMAI_DATETIMEOFFSET:
				result = BinXmlDateTime.XsdKatmaiDateTimeOffsetToDateTimeOffset(this._data, this._tokDataPos);
				break;
			case BinXmlToken.XSD_KATMAI_DATEOFFSET:
				result = BinXmlDateTime.XsdKatmaiDateOffsetToDateTimeOffset(this._data, this._tokDataPos);
				break;
			default:
				throw this.ThrowUnexpectedToken(this._token);
			}
			return result;
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x00083424 File Offset: 0x00082024
		private string ValueAsDateTimeString()
		{
			this.CheckValueTokenBounds();
			BinXmlToken token = this._token;
			if (token == BinXmlToken.SQL_DATETIME)
			{
				int tokDataPos = this._tokDataPos;
				int @int = this.GetInt32(tokDataPos);
				uint @uint = this.GetUInt32(tokDataPos + 4);
				return BinXmlDateTime.SqlDateTimeToString(@int, @uint);
			}
			if (token != BinXmlToken.SQL_SMALLDATETIME)
			{
				switch (token)
				{
				case BinXmlToken.XSD_KATMAI_TIMEOFFSET:
					return BinXmlDateTime.XsdKatmaiTimeOffsetToString(this._data, this._tokDataPos);
				case BinXmlToken.XSD_KATMAI_DATETIMEOFFSET:
					return BinXmlDateTime.XsdKatmaiDateTimeOffsetToString(this._data, this._tokDataPos);
				case BinXmlToken.XSD_KATMAI_DATEOFFSET:
					return BinXmlDateTime.XsdKatmaiDateOffsetToString(this._data, this._tokDataPos);
				case BinXmlToken.XSD_KATMAI_TIME:
					return BinXmlDateTime.XsdKatmaiTimeToString(this._data, this._tokDataPos);
				case BinXmlToken.XSD_KATMAI_DATETIME:
					return BinXmlDateTime.XsdKatmaiDateTimeToString(this._data, this._tokDataPos);
				case BinXmlToken.XSD_KATMAI_DATE:
					return BinXmlDateTime.XsdKatmaiDateToString(this._data, this._tokDataPos);
				case BinXmlToken.XSD_TIME:
				{
					long int2 = this.GetInt64(this._tokDataPos);
					return BinXmlDateTime.XsdTimeToString(int2);
				}
				case BinXmlToken.XSD_DATETIME:
				{
					long int3 = this.GetInt64(this._tokDataPos);
					return BinXmlDateTime.XsdDateTimeToString(int3);
				}
				case BinXmlToken.XSD_DATE:
				{
					long int4 = this.GetInt64(this._tokDataPos);
					return BinXmlDateTime.XsdDateToString(int4);
				}
				}
				throw this.ThrowUnexpectedToken(this._token);
			}
			int tokDataPos2 = this._tokDataPos;
			short int5 = this.GetInt16(tokDataPos2);
			ushort uint2 = this.GetUInt16(tokDataPos2 + 2);
			return BinXmlDateTime.SqlSmallDateTimeToString(int5, uint2);
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x00083584 File Offset: 0x00082184
		private string ValueAsString(BinXmlToken token)
		{
			try
			{
				this.CheckValueTokenBounds();
				switch (token)
				{
				case BinXmlToken.SQL_SMALLINT:
				case BinXmlToken.SQL_INT:
				case BinXmlToken.SQL_BIT:
				case BinXmlToken.SQL_TINYINT:
				case BinXmlToken.SQL_BIGINT:
					break;
				case BinXmlToken.SQL_REAL:
					return XmlConvert.ToString(this.GetSingle(this._tokDataPos));
				case BinXmlToken.SQL_FLOAT:
					return XmlConvert.ToString(this.GetDouble(this._tokDataPos));
				case BinXmlToken.SQL_MONEY:
				{
					BinXmlSqlMoney binXmlSqlMoney = new BinXmlSqlMoney(this.GetInt64(this._tokDataPos));
					return binXmlSqlMoney.ToString();
				}
				case BinXmlToken.SQL_UUID:
				{
					int tokDataPos = this._tokDataPos;
					int @int = this.GetInt32(tokDataPos);
					short int2 = this.GetInt16(tokDataPos + 4);
					short int3 = this.GetInt16(tokDataPos + 6);
					Guid guid = new Guid(@int, int2, int3, this._data[tokDataPos + 8], this._data[tokDataPos + 9], this._data[tokDataPos + 10], this._data[tokDataPos + 11], this._data[tokDataPos + 12], this._data[tokDataPos + 13], this._data[tokDataPos + 14], this._data[tokDataPos + 15]);
					return guid.ToString();
				}
				case BinXmlToken.SQL_DECIMAL:
				case BinXmlToken.SQL_NUMERIC:
					goto IL_264;
				case BinXmlToken.SQL_BINARY:
				case BinXmlToken.SQL_VARBINARY:
				case BinXmlToken.SQL_IMAGE:
				case BinXmlToken.SQL_UDT:
					goto IL_2CC;
				case BinXmlToken.SQL_CHAR:
				case BinXmlToken.SQL_VARCHAR:
				case BinXmlToken.SQL_TEXT:
				{
					int tokDataPos2 = this._tokDataPos;
					int int4 = this.GetInt32(tokDataPos2);
					Encoding encoding = Encoding.GetEncoding(int4);
					return encoding.GetString(this._data, tokDataPos2 + 4, this._tokLen - 4);
				}
				case BinXmlToken.SQL_NCHAR:
				case BinXmlToken.SQL_NVARCHAR:
				case BinXmlToken.SQL_NTEXT:
					return this.GetString(this._tokDataPos, this._tokLen);
				case BinXmlToken.SQL_DATETIME:
				case BinXmlToken.SQL_SMALLDATETIME:
					goto IL_306;
				case BinXmlToken.SQL_SMALLMONEY:
				{
					BinXmlSqlMoney binXmlSqlMoney2 = new BinXmlSqlMoney(this.GetInt32(this._tokDataPos));
					return binXmlSqlMoney2.ToString();
				}
				case (BinXmlToken)21:
				case (BinXmlToken)25:
				case (BinXmlToken)26:
					goto IL_38B;
				default:
					switch (token)
					{
					case BinXmlToken.XSD_KATMAI_TIMEOFFSET:
					case BinXmlToken.XSD_KATMAI_DATETIMEOFFSET:
					case BinXmlToken.XSD_KATMAI_DATEOFFSET:
					case BinXmlToken.XSD_KATMAI_TIME:
					case BinXmlToken.XSD_KATMAI_DATETIME:
					case BinXmlToken.XSD_KATMAI_DATE:
					case BinXmlToken.XSD_TIME:
					case BinXmlToken.XSD_DATETIME:
					case BinXmlToken.XSD_DATE:
						goto IL_306;
					case (BinXmlToken)128:
						goto IL_38B;
					case BinXmlToken.XSD_BINHEX:
						return BinHexEncoder.Encode(this._data, this._tokDataPos, this._tokLen);
					case BinXmlToken.XSD_BASE64:
						goto IL_2CC;
					case BinXmlToken.XSD_BOOLEAN:
						if (this._data[this._tokDataPos] == 0)
						{
							return "false";
						}
						return "true";
					case BinXmlToken.XSD_DECIMAL:
						goto IL_264;
					case BinXmlToken.XSD_BYTE:
					case BinXmlToken.XSD_UNSIGNEDSHORT:
					case BinXmlToken.XSD_UNSIGNEDINT:
						break;
					case BinXmlToken.XSD_UNSIGNEDLONG:
						return this.ValueAsULong().ToString(CultureInfo.InvariantCulture);
					case BinXmlToken.XSD_QNAME:
					{
						int num = this.ParseMB32(this._tokDataPos);
						if (num < 0 || num >= this._symbolTables.qnameCount)
						{
							throw new XmlException(SR.XmlBin_InvalidQNameID, string.Empty);
						}
						XmlSqlBinaryReader.QName qname = this._symbolTables.qnametable[num];
						if (qname.prefix.Length == 0)
						{
							return qname.localname;
						}
						return qname.prefix + ":" + qname.localname;
					}
					default:
						goto IL_38B;
					}
					break;
				}
				return this.ValueAsLong().ToString(CultureInfo.InvariantCulture);
				IL_264:
				BinXmlSqlDecimal binXmlSqlDecimal = new BinXmlSqlDecimal(this._data, this._tokDataPos, token == BinXmlToken.XSD_DECIMAL);
				return binXmlSqlDecimal.ToString();
				IL_2CC:
				return Convert.ToBase64String(this._data, this._tokDataPos, this._tokLen);
				IL_306:
				return this.ValueAsDateTimeString();
				IL_38B:
				throw this.ThrowUnexpectedToken(this._token);
			}
			catch
			{
				this._state = XmlSqlBinaryReader.ScanState.Error;
				throw;
			}
			string result;
			return result;
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x00083950 File Offset: 0x00082550
		private object ValueAsObject(BinXmlToken token, bool returnInternalTypes)
		{
			this.CheckValueTokenBounds();
			switch (token)
			{
			case BinXmlToken.SQL_SMALLINT:
				return this.GetInt16(this._tokDataPos);
			case BinXmlToken.SQL_INT:
				return this.GetInt32(this._tokDataPos);
			case BinXmlToken.SQL_REAL:
				return this.GetSingle(this._tokDataPos);
			case BinXmlToken.SQL_FLOAT:
				return this.GetDouble(this._tokDataPos);
			case BinXmlToken.SQL_MONEY:
			{
				BinXmlSqlMoney binXmlSqlMoney = new BinXmlSqlMoney(this.GetInt64(this._tokDataPos));
				if (returnInternalTypes)
				{
					return binXmlSqlMoney;
				}
				return binXmlSqlMoney.ToDecimal();
			}
			case BinXmlToken.SQL_BIT:
				return (int)this._data[this._tokDataPos];
			case BinXmlToken.SQL_TINYINT:
				return this._data[this._tokDataPos];
			case BinXmlToken.SQL_BIGINT:
				return this.GetInt64(this._tokDataPos);
			case BinXmlToken.SQL_UUID:
			{
				int tokDataPos = this._tokDataPos;
				int @int = this.GetInt32(tokDataPos);
				short int2 = this.GetInt16(tokDataPos + 4);
				short int3 = this.GetInt16(tokDataPos + 6);
				Guid guid = new Guid(@int, int2, int3, this._data[tokDataPos + 8], this._data[tokDataPos + 9], this._data[tokDataPos + 10], this._data[tokDataPos + 11], this._data[tokDataPos + 12], this._data[tokDataPos + 13], this._data[tokDataPos + 14], this._data[tokDataPos + 15]);
				return guid.ToString();
			}
			case BinXmlToken.SQL_DECIMAL:
			case BinXmlToken.SQL_NUMERIC:
				break;
			case BinXmlToken.SQL_BINARY:
			case BinXmlToken.SQL_VARBINARY:
			case BinXmlToken.SQL_IMAGE:
			case BinXmlToken.SQL_UDT:
				goto IL_325;
			case BinXmlToken.SQL_CHAR:
			case BinXmlToken.SQL_VARCHAR:
			case BinXmlToken.SQL_TEXT:
			{
				int tokDataPos2 = this._tokDataPos;
				int int4 = this.GetInt32(tokDataPos2);
				Encoding encoding = Encoding.GetEncoding(int4);
				return encoding.GetString(this._data, tokDataPos2 + 4, this._tokLen - 4);
			}
			case BinXmlToken.SQL_NCHAR:
			case BinXmlToken.SQL_NVARCHAR:
			case BinXmlToken.SQL_NTEXT:
				return this.GetString(this._tokDataPos, this._tokLen);
			case BinXmlToken.SQL_DATETIME:
			case BinXmlToken.SQL_SMALLDATETIME:
				goto IL_34F;
			case BinXmlToken.SQL_SMALLMONEY:
			{
				BinXmlSqlMoney binXmlSqlMoney2 = new BinXmlSqlMoney(this.GetInt32(this._tokDataPos));
				if (returnInternalTypes)
				{
					return binXmlSqlMoney2;
				}
				return binXmlSqlMoney2.ToDecimal();
			}
			case (BinXmlToken)21:
			case (BinXmlToken)25:
			case (BinXmlToken)26:
				goto IL_3C1;
			default:
				switch (token)
				{
				case BinXmlToken.XSD_KATMAI_TIMEOFFSET:
				case BinXmlToken.XSD_KATMAI_DATETIMEOFFSET:
				case BinXmlToken.XSD_KATMAI_DATEOFFSET:
					return this.ValueAsDateTimeOffset();
				case BinXmlToken.XSD_KATMAI_TIME:
				case BinXmlToken.XSD_KATMAI_DATETIME:
				case BinXmlToken.XSD_KATMAI_DATE:
				case BinXmlToken.XSD_TIME:
				case BinXmlToken.XSD_DATETIME:
				case BinXmlToken.XSD_DATE:
					goto IL_34F;
				case (BinXmlToken)128:
					goto IL_3C1;
				case BinXmlToken.XSD_BINHEX:
				case BinXmlToken.XSD_BASE64:
					goto IL_325;
				case BinXmlToken.XSD_BOOLEAN:
					return this._data[this._tokDataPos] > 0;
				case BinXmlToken.XSD_DECIMAL:
					break;
				case BinXmlToken.XSD_BYTE:
				{
					sbyte b = (sbyte)this._data[this._tokDataPos];
					return b;
				}
				case BinXmlToken.XSD_UNSIGNEDSHORT:
					return this.GetUInt16(this._tokDataPos);
				case BinXmlToken.XSD_UNSIGNEDINT:
					return this.GetUInt32(this._tokDataPos);
				case BinXmlToken.XSD_UNSIGNEDLONG:
					return this.GetUInt64(this._tokDataPos);
				case BinXmlToken.XSD_QNAME:
				{
					int num = this.ParseMB32(this._tokDataPos);
					if (num < 0 || num >= this._symbolTables.qnameCount)
					{
						throw new XmlException(SR.XmlBin_InvalidQNameID, string.Empty);
					}
					XmlSqlBinaryReader.QName qname = this._symbolTables.qnametable[num];
					return new XmlQualifiedName(qname.localname, qname.namespaceUri);
				}
				default:
					goto IL_3C1;
				}
				break;
			}
			BinXmlSqlDecimal binXmlSqlDecimal = new BinXmlSqlDecimal(this._data, this._tokDataPos, token == BinXmlToken.XSD_DECIMAL);
			if (returnInternalTypes)
			{
				return binXmlSqlDecimal;
			}
			return binXmlSqlDecimal.ToDecimal();
			IL_325:
			byte[] array = new byte[this._tokLen];
			Array.Copy(this._data, this._tokDataPos, array, 0, this._tokLen);
			return array;
			IL_34F:
			return this.ValueAsDateTime();
			IL_3C1:
			throw this.ThrowUnexpectedToken(this._token);
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x00083D2C File Offset: 0x0008292C
		private XmlValueConverter GetValueConverter(XmlTypeCode typeCode)
		{
			XmlSchemaSimpleType simpleTypeFromTypeCode = DatatypeImplementation.GetSimpleTypeFromTypeCode(typeCode);
			return simpleTypeFromTypeCode.ValueConverter;
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x00083D48 File Offset: 0x00082948
		private object ValueAs(BinXmlToken token, Type returnType, IXmlNamespaceResolver namespaceResolver)
		{
			this.CheckValueTokenBounds();
			switch (token)
			{
			case BinXmlToken.SQL_SMALLINT:
			{
				int @int = (int)this.GetInt16(this._tokDataPos);
				return this.GetValueConverter(XmlTypeCode.Short).ChangeType(@int, returnType, namespaceResolver);
			}
			case BinXmlToken.SQL_INT:
			{
				int int2 = this.GetInt32(this._tokDataPos);
				return this.GetValueConverter(XmlTypeCode.Int).ChangeType(int2, returnType, namespaceResolver);
			}
			case BinXmlToken.SQL_REAL:
			{
				float single = this.GetSingle(this._tokDataPos);
				return this.GetValueConverter(XmlTypeCode.Float).ChangeType(single, returnType, namespaceResolver);
			}
			case BinXmlToken.SQL_FLOAT:
			{
				double @double = this.GetDouble(this._tokDataPos);
				return this.GetValueConverter(XmlTypeCode.Double).ChangeType(@double, returnType, namespaceResolver);
			}
			case BinXmlToken.SQL_MONEY:
				return this.GetValueConverter(XmlTypeCode.Decimal).ChangeType(new BinXmlSqlMoney(this.GetInt64(this._tokDataPos)).ToDecimal(), returnType, namespaceResolver);
			case BinXmlToken.SQL_BIT:
				return this.GetValueConverter(XmlTypeCode.NonNegativeInteger).ChangeType((int)this._data[this._tokDataPos], returnType, namespaceResolver);
			case BinXmlToken.SQL_TINYINT:
				return this.GetValueConverter(XmlTypeCode.UnsignedByte).ChangeType(this._data[this._tokDataPos], returnType, namespaceResolver);
			case BinXmlToken.SQL_BIGINT:
			{
				long int3 = this.GetInt64(this._tokDataPos);
				return this.GetValueConverter(XmlTypeCode.Long).ChangeType(int3, returnType, namespaceResolver);
			}
			case BinXmlToken.SQL_UUID:
				return this.GetValueConverter(XmlTypeCode.String).ChangeType(this.ValueAsString(token), returnType, namespaceResolver);
			case BinXmlToken.SQL_DECIMAL:
			case BinXmlToken.SQL_NUMERIC:
				break;
			case BinXmlToken.SQL_BINARY:
			case BinXmlToken.SQL_VARBINARY:
			case BinXmlToken.SQL_IMAGE:
			case BinXmlToken.SQL_UDT:
				goto IL_3F4;
			case BinXmlToken.SQL_CHAR:
			case BinXmlToken.SQL_VARCHAR:
			case BinXmlToken.SQL_TEXT:
			{
				int tokDataPos = this._tokDataPos;
				int int4 = this.GetInt32(tokDataPos);
				Encoding encoding = Encoding.GetEncoding(int4);
				return this.GetValueConverter(XmlTypeCode.UntypedAtomic).ChangeType(encoding.GetString(this._data, tokDataPos + 4, this._tokLen - 4), returnType, namespaceResolver);
			}
			case BinXmlToken.SQL_NCHAR:
			case BinXmlToken.SQL_NVARCHAR:
			case BinXmlToken.SQL_NTEXT:
				return this.GetValueConverter(XmlTypeCode.UntypedAtomic).ChangeType(this.GetString(this._tokDataPos, this._tokLen), returnType, namespaceResolver);
			case BinXmlToken.SQL_DATETIME:
			case BinXmlToken.SQL_SMALLDATETIME:
				goto IL_43E;
			case BinXmlToken.SQL_SMALLMONEY:
				return this.GetValueConverter(XmlTypeCode.Decimal).ChangeType(new BinXmlSqlMoney(this.GetInt32(this._tokDataPos)).ToDecimal(), returnType, namespaceResolver);
			case (BinXmlToken)21:
			case (BinXmlToken)25:
			case (BinXmlToken)26:
				goto IL_526;
			default:
				switch (token)
				{
				case BinXmlToken.XSD_KATMAI_TIMEOFFSET:
				case BinXmlToken.XSD_KATMAI_DATETIMEOFFSET:
				case BinXmlToken.XSD_KATMAI_DATEOFFSET:
					return this.GetValueConverter(XmlTypeCode.DateTime).ChangeType(this.ValueAsDateTimeOffset(), returnType, namespaceResolver);
				case BinXmlToken.XSD_KATMAI_TIME:
				case BinXmlToken.XSD_KATMAI_DATETIME:
				case BinXmlToken.XSD_KATMAI_DATE:
				case BinXmlToken.XSD_DATETIME:
					goto IL_43E;
				case (BinXmlToken)128:
					goto IL_526;
				case BinXmlToken.XSD_TIME:
					return this.GetValueConverter(XmlTypeCode.Time).ChangeType(this.ValueAsDateTime(), returnType, namespaceResolver);
				case BinXmlToken.XSD_DATE:
					return this.GetValueConverter(XmlTypeCode.Date).ChangeType(this.ValueAsDateTime(), returnType, namespaceResolver);
				case BinXmlToken.XSD_BINHEX:
				case BinXmlToken.XSD_BASE64:
					goto IL_3F4;
				case BinXmlToken.XSD_BOOLEAN:
					return this.GetValueConverter(XmlTypeCode.Boolean).ChangeType(this._data[this._tokDataPos] > 0, returnType, namespaceResolver);
				case BinXmlToken.XSD_DECIMAL:
					break;
				case BinXmlToken.XSD_BYTE:
					return this.GetValueConverter(XmlTypeCode.Byte).ChangeType((int)((sbyte)this._data[this._tokDataPos]), returnType, namespaceResolver);
				case BinXmlToken.XSD_UNSIGNEDSHORT:
				{
					int @uint = (int)this.GetUInt16(this._tokDataPos);
					return this.GetValueConverter(XmlTypeCode.UnsignedShort).ChangeType(@uint, returnType, namespaceResolver);
				}
				case BinXmlToken.XSD_UNSIGNEDINT:
				{
					long num = (long)((ulong)this.GetUInt32(this._tokDataPos));
					return this.GetValueConverter(XmlTypeCode.UnsignedInt).ChangeType(num, returnType, namespaceResolver);
				}
				case BinXmlToken.XSD_UNSIGNEDLONG:
				{
					decimal num2 = this.GetUInt64(this._tokDataPos);
					return this.GetValueConverter(XmlTypeCode.UnsignedLong).ChangeType(num2, returnType, namespaceResolver);
				}
				case BinXmlToken.XSD_QNAME:
				{
					int num3 = this.ParseMB32(this._tokDataPos);
					if (num3 < 0 || num3 >= this._symbolTables.qnameCount)
					{
						throw new XmlException(SR.XmlBin_InvalidQNameID, string.Empty);
					}
					XmlSqlBinaryReader.QName qname = this._symbolTables.qnametable[num3];
					return this.GetValueConverter(XmlTypeCode.QName).ChangeType(new XmlQualifiedName(qname.localname, qname.namespaceUri), returnType, namespaceResolver);
				}
				default:
					goto IL_526;
				}
				break;
			}
			return this.GetValueConverter(XmlTypeCode.Decimal).ChangeType(new BinXmlSqlDecimal(this._data, this._tokDataPos, token == BinXmlToken.XSD_DECIMAL).ToDecimal(), returnType, namespaceResolver);
			IL_3F4:
			byte[] array = new byte[this._tokLen];
			Array.Copy(this._data, this._tokDataPos, array, 0, this._tokLen);
			return this.GetValueConverter((token == BinXmlToken.XSD_BINHEX) ? XmlTypeCode.HexBinary : XmlTypeCode.Base64Binary).ChangeType(array, returnType, namespaceResolver);
			IL_43E:
			return this.GetValueConverter(XmlTypeCode.DateTime).ChangeType(this.ValueAsDateTime(), returnType, namespaceResolver);
			IL_526:
			throw this.ThrowUnexpectedToken(this._token);
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x0008428C File Offset: 0x00082E8C
		private short GetInt16(int pos)
		{
			byte[] data = this._data;
			return (short)((int)data[pos] | (int)data[pos + 1] << 8);
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x000842AC File Offset: 0x00082EAC
		private ushort GetUInt16(int pos)
		{
			byte[] data = this._data;
			return (ushort)((int)data[pos] | (int)data[pos + 1] << 8);
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x000842CC File Offset: 0x00082ECC
		private int GetInt32(int pos)
		{
			byte[] data = this._data;
			return (int)data[pos] | (int)data[pos + 1] << 8 | (int)data[pos + 2] << 16 | (int)data[pos + 3] << 24;
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x000842CC File Offset: 0x00082ECC
		private uint GetUInt32(int pos)
		{
			byte[] data = this._data;
			return (uint)((int)data[pos] | (int)data[pos + 1] << 8 | (int)data[pos + 2] << 16 | (int)data[pos + 3] << 24);
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x00084300 File Offset: 0x00082F00
		private long GetInt64(int pos)
		{
			byte[] data = this._data;
			uint num = (uint)((int)data[pos] | (int)data[pos + 1] << 8 | (int)data[pos + 2] << 16 | (int)data[pos + 3] << 24);
			uint num2 = (uint)((int)data[pos + 4] | (int)data[pos + 5] << 8 | (int)data[pos + 6] << 16 | (int)data[pos + 7] << 24);
			return (long)((ulong)num2 << 32 | (ulong)num);
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x00084300 File Offset: 0x00082F00
		private ulong GetUInt64(int pos)
		{
			byte[] data = this._data;
			uint num = (uint)((int)data[pos] | (int)data[pos + 1] << 8 | (int)data[pos + 2] << 16 | (int)data[pos + 3] << 24);
			uint num2 = (uint)((int)data[pos + 4] | (int)data[pos + 5] << 8 | (int)data[pos + 6] << 16 | (int)data[pos + 7] << 24);
			return (ulong)num2 << 32 | (ulong)num;
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x0008435C File Offset: 0x00082F5C
		private unsafe float GetSingle(int offset)
		{
			byte[] data = this._data;
			uint num = (uint)((int)data[offset] | (int)data[offset + 1] << 8 | (int)data[offset + 2] << 16 | (int)data[offset + 3] << 24);
			return *(float*)(&num);
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x00084394 File Offset: 0x00082F94
		private unsafe double GetDouble(int offset)
		{
			uint num = (uint)((int)this._data[offset] | (int)this._data[offset + 1] << 8 | (int)this._data[offset + 2] << 16 | (int)this._data[offset + 3] << 24);
			uint num2 = (uint)((int)this._data[offset + 4] | (int)this._data[offset + 5] << 8 | (int)this._data[offset + 6] << 16 | (int)this._data[offset + 7] << 24);
			ulong num3 = (ulong)num2 << 32 | (ulong)num;
			return *(double*)(&num3);
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x00084414 File Offset: 0x00083014
		private Exception ThrowUnexpectedToken(BinXmlToken token)
		{
			return this.ThrowXmlException(SR.XmlBinary_UnexpectedToken);
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x00084421 File Offset: 0x00083021
		private Exception ThrowXmlException(string res)
		{
			this._state = XmlSqlBinaryReader.ScanState.Error;
			return new XmlException(res, null);
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x00084431 File Offset: 0x00083031
		private Exception ThrowXmlException(string res, string arg1, string arg2)
		{
			this._state = XmlSqlBinaryReader.ScanState.Error;
			return new XmlException(res, new string[]
			{
				arg1,
				arg2
			});
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x0008444E File Offset: 0x0008304E
		private Exception ThrowNotSupported(string res)
		{
			this._state = XmlSqlBinaryReader.ScanState.Error;
			return new NotSupportedException(res);
		}

		// Token: 0x04000180 RID: 384
		internal static readonly Type TypeOfObject = typeof(object);

		// Token: 0x04000181 RID: 385
		internal static readonly Type TypeOfString = typeof(string);

		// Token: 0x04000182 RID: 386
		private static volatile Type[] s_tokenTypeMap = null;

		// Token: 0x04000183 RID: 387
		private static readonly ReadState[] s_scanState2ReadState = new ReadState[]
		{
			ReadState.Interactive,
			ReadState.Interactive,
			ReadState.Interactive,
			ReadState.Interactive,
			ReadState.Interactive,
			ReadState.Initial,
			ReadState.Error,
			ReadState.EndOfFile,
			ReadState.Closed
		};

		// Token: 0x04000184 RID: 388
		private Stream _inStrm;

		// Token: 0x04000185 RID: 389
		private byte[] _data;

		// Token: 0x04000186 RID: 390
		private int _pos;

		// Token: 0x04000187 RID: 391
		private int _mark;

		// Token: 0x04000188 RID: 392
		private int _end;

		// Token: 0x04000189 RID: 393
		private bool _eof;

		// Token: 0x0400018A RID: 394
		private bool _sniffed;

		// Token: 0x0400018B RID: 395
		private bool _isEmpty;

		// Token: 0x0400018C RID: 396
		private int _docState;

		// Token: 0x0400018D RID: 397
		private XmlSqlBinaryReader.SymbolTables _symbolTables;

		// Token: 0x0400018E RID: 398
		private readonly XmlNameTable _xnt;

		// Token: 0x0400018F RID: 399
		private readonly bool _xntFromSettings;

		// Token: 0x04000190 RID: 400
		private readonly string _xml;

		// Token: 0x04000191 RID: 401
		private readonly string _xmlns;

		// Token: 0x04000192 RID: 402
		private readonly string _nsxmlns;

		// Token: 0x04000193 RID: 403
		private readonly string _baseUri;

		// Token: 0x04000194 RID: 404
		private XmlSqlBinaryReader.ScanState _state;

		// Token: 0x04000195 RID: 405
		private XmlNodeType _nodetype;

		// Token: 0x04000196 RID: 406
		private BinXmlToken _token;

		// Token: 0x04000197 RID: 407
		private int _attrIndex;

		// Token: 0x04000198 RID: 408
		private XmlSqlBinaryReader.QName _qnameOther;

		// Token: 0x04000199 RID: 409
		private XmlSqlBinaryReader.QName _qnameElement;

		// Token: 0x0400019A RID: 410
		private XmlNodeType _parentNodeType;

		// Token: 0x0400019B RID: 411
		private XmlSqlBinaryReader.ElemInfo[] _elementStack;

		// Token: 0x0400019C RID: 412
		private int _elemDepth;

		// Token: 0x0400019D RID: 413
		private XmlSqlBinaryReader.AttrInfo[] _attributes;

		// Token: 0x0400019E RID: 414
		private int[] _attrHashTbl;

		// Token: 0x0400019F RID: 415
		private int _attrCount;

		// Token: 0x040001A0 RID: 416
		private int _posAfterAttrs;

		// Token: 0x040001A1 RID: 417
		private bool _xmlspacePreserve;

		// Token: 0x040001A2 RID: 418
		private int _tokLen;

		// Token: 0x040001A3 RID: 419
		private int _tokDataPos;

		// Token: 0x040001A4 RID: 420
		private bool _hasTypedValue;

		// Token: 0x040001A5 RID: 421
		private Type _valueType;

		// Token: 0x040001A6 RID: 422
		private string _stringValue;

		// Token: 0x040001A7 RID: 423
		private readonly Dictionary<string, XmlSqlBinaryReader.NamespaceDecl> _namespaces;

		// Token: 0x040001A8 RID: 424
		private XmlSqlBinaryReader.NestedBinXml _prevNameInfo;

		// Token: 0x040001A9 RID: 425
		private XmlReader _textXmlReader;

		// Token: 0x040001AA RID: 426
		private readonly bool _closeInput;

		// Token: 0x040001AB RID: 427
		private readonly bool _checkCharacters;

		// Token: 0x040001AC RID: 428
		private readonly bool _ignoreWhitespace;

		// Token: 0x040001AD RID: 429
		private readonly bool _ignorePIs;

		// Token: 0x040001AE RID: 430
		private readonly bool _ignoreComments;

		// Token: 0x040001AF RID: 431
		private readonly DtdProcessing _dtdProcessing;

		// Token: 0x040001B0 RID: 432
		private XmlCharType _xmlCharType;

		// Token: 0x040001B1 RID: 433
		private readonly Encoding _unicode;

		// Token: 0x040001B2 RID: 434
		private byte _version;

		// Token: 0x02000070 RID: 112
		private enum ScanState
		{
			// Token: 0x040001B4 RID: 436
			Doc,
			// Token: 0x040001B5 RID: 437
			XmlText,
			// Token: 0x040001B6 RID: 438
			Attr,
			// Token: 0x040001B7 RID: 439
			AttrVal,
			// Token: 0x040001B8 RID: 440
			AttrValPseudoValue,
			// Token: 0x040001B9 RID: 441
			Init,
			// Token: 0x040001BA RID: 442
			Error,
			// Token: 0x040001BB RID: 443
			EOF,
			// Token: 0x040001BC RID: 444
			Closed
		}

		// Token: 0x02000071 RID: 113
		internal struct QName
		{
			// Token: 0x06000825 RID: 2085 RVA: 0x0008449C File Offset: 0x0008309C
			public QName(string prefix, string lname, string nsUri)
			{
				this.prefix = prefix;
				this.localname = lname;
				this.namespaceUri = nsUri;
			}

			// Token: 0x06000826 RID: 2086 RVA: 0x0008449C File Offset: 0x0008309C
			public void Set(string prefix, string lname, string nsUri)
			{
				this.prefix = prefix;
				this.localname = lname;
				this.namespaceUri = nsUri;
			}

			// Token: 0x06000827 RID: 2087 RVA: 0x000844B4 File Offset: 0x000830B4
			public void Clear()
			{
				this.prefix = (this.localname = (this.namespaceUri = string.Empty));
			}

			// Token: 0x06000828 RID: 2088 RVA: 0x000844DE File Offset: 0x000830DE
			public bool MatchNs(string lname, string nsUri)
			{
				return lname == this.localname && nsUri == this.namespaceUri;
			}

			// Token: 0x06000829 RID: 2089 RVA: 0x000844FC File Offset: 0x000830FC
			public bool MatchPrefix(string prefix, string lname)
			{
				return lname == this.localname && prefix == this.prefix;
			}

			// Token: 0x0600082A RID: 2090 RVA: 0x0008451A File Offset: 0x0008311A
			public void CheckPrefixNS(string prefix, string namespaceUri)
			{
				if (this.prefix == prefix && this.namespaceUri != namespaceUri)
				{
					throw new XmlException(SR.XmlBinary_NoRemapPrefix, new string[]
					{
						prefix,
						this.namespaceUri,
						namespaceUri
					});
				}
			}

			// Token: 0x0600082B RID: 2091 RVA: 0x0008455A File Offset: 0x0008315A
			public override int GetHashCode()
			{
				return this.prefix.GetHashCode() ^ this.localname.GetHashCode();
			}

			// Token: 0x0600082C RID: 2092 RVA: 0x00084573 File Offset: 0x00083173
			public int GetNSHashCode()
			{
				return HashCode.Combine<string, string>(this.namespaceUri, this.localname);
			}

			// Token: 0x0600082D RID: 2093 RVA: 0x00084588 File Offset: 0x00083188
			public override bool Equals(object other)
			{
				if (other is XmlSqlBinaryReader.QName)
				{
					XmlSqlBinaryReader.QName b = (XmlSqlBinaryReader.QName)other;
					return this == b;
				}
				return false;
			}

			// Token: 0x0600082E RID: 2094 RVA: 0x000845B2 File Offset: 0x000831B2
			public override string ToString()
			{
				if (this.prefix.Length == 0)
				{
					return this.localname;
				}
				return this.prefix + ":" + this.localname;
			}

			// Token: 0x0600082F RID: 2095 RVA: 0x000845DE File Offset: 0x000831DE
			public static bool operator ==(XmlSqlBinaryReader.QName a, XmlSqlBinaryReader.QName b)
			{
				return a.prefix == b.prefix && a.localname == b.localname && a.namespaceUri == b.namespaceUri;
			}

			// Token: 0x040001BD RID: 445
			public string prefix;

			// Token: 0x040001BE RID: 446
			public string localname;

			// Token: 0x040001BF RID: 447
			public string namespaceUri;
		}

		// Token: 0x02000072 RID: 114
		private struct ElemInfo
		{
			// Token: 0x06000830 RID: 2096 RVA: 0x00084619 File Offset: 0x00083219
			public void Set(XmlSqlBinaryReader.QName name, bool xmlspacePreserve)
			{
				this.name = name;
				this.xmlLang = null;
				this.xmlSpace = XmlSpace.None;
				this.xmlspacePreserve = xmlspacePreserve;
			}

			// Token: 0x06000831 RID: 2097 RVA: 0x00084638 File Offset: 0x00083238
			public XmlSqlBinaryReader.NamespaceDecl Clear()
			{
				XmlSqlBinaryReader.NamespaceDecl result = this.nsdecls;
				this.nsdecls = null;
				return result;
			}

			// Token: 0x040001C0 RID: 448
			public XmlSqlBinaryReader.QName name;

			// Token: 0x040001C1 RID: 449
			public string xmlLang;

			// Token: 0x040001C2 RID: 450
			public XmlSpace xmlSpace;

			// Token: 0x040001C3 RID: 451
			public bool xmlspacePreserve;

			// Token: 0x040001C4 RID: 452
			public XmlSqlBinaryReader.NamespaceDecl nsdecls;
		}

		// Token: 0x02000073 RID: 115
		private struct AttrInfo
		{
			// Token: 0x06000832 RID: 2098 RVA: 0x00084654 File Offset: 0x00083254
			public void Set(XmlSqlBinaryReader.QName n, string v)
			{
				this.name = n;
				this.val = v;
				this.contentPos = 0;
				this.hashCode = 0;
				this.prevHash = 0;
			}

			// Token: 0x06000833 RID: 2099 RVA: 0x00084679 File Offset: 0x00083279
			public void Set(XmlSqlBinaryReader.QName n, int pos)
			{
				this.name = n;
				this.val = null;
				this.contentPos = pos;
				this.hashCode = 0;
				this.prevHash = 0;
			}

			// Token: 0x06000834 RID: 2100 RVA: 0x0008469E File Offset: 0x0008329E
			public void GetLocalnameAndNamespaceUri(out string localname, out string namespaceUri)
			{
				localname = this.name.localname;
				namespaceUri = this.name.namespaceUri;
			}

			// Token: 0x06000835 RID: 2101 RVA: 0x000846BC File Offset: 0x000832BC
			public int GetLocalnameAndNamespaceUriAndHash(out string localname, out string namespaceUri)
			{
				localname = this.name.localname;
				namespaceUri = this.name.namespaceUri;
				return this.hashCode = this.name.GetNSHashCode();
			}

			// Token: 0x06000836 RID: 2102 RVA: 0x000846F7 File Offset: 0x000832F7
			public bool MatchNS(string localname, string namespaceUri)
			{
				return this.name.MatchNs(localname, namespaceUri);
			}

			// Token: 0x06000837 RID: 2103 RVA: 0x00084706 File Offset: 0x00083306
			public bool MatchHashNS(int hash, string localname, string namespaceUri)
			{
				return this.hashCode == hash && this.name.MatchNs(localname, namespaceUri);
			}

			// Token: 0x06000838 RID: 2104 RVA: 0x00084720 File Offset: 0x00083320
			public void AdjustPosition(int adj)
			{
				if (this.contentPos != 0)
				{
					this.contentPos += adj;
				}
			}

			// Token: 0x040001C5 RID: 453
			public XmlSqlBinaryReader.QName name;

			// Token: 0x040001C6 RID: 454
			public string val;

			// Token: 0x040001C7 RID: 455
			public int contentPos;

			// Token: 0x040001C8 RID: 456
			public int hashCode;

			// Token: 0x040001C9 RID: 457
			public int prevHash;
		}

		// Token: 0x02000074 RID: 116
		private class NamespaceDecl
		{
			// Token: 0x06000839 RID: 2105 RVA: 0x00084738 File Offset: 0x00083338
			public NamespaceDecl(string prefix, string nsuri, XmlSqlBinaryReader.NamespaceDecl nextInScope, XmlSqlBinaryReader.NamespaceDecl prevDecl, int scope, bool implied)
			{
				this.prefix = prefix;
				this.uri = nsuri;
				this.scopeLink = nextInScope;
				this.prevLink = prevDecl;
				this.scope = scope;
				this.implied = implied;
			}

			// Token: 0x040001CA RID: 458
			public string prefix;

			// Token: 0x040001CB RID: 459
			public string uri;

			// Token: 0x040001CC RID: 460
			public XmlSqlBinaryReader.NamespaceDecl scopeLink;

			// Token: 0x040001CD RID: 461
			public XmlSqlBinaryReader.NamespaceDecl prevLink;

			// Token: 0x040001CE RID: 462
			public int scope;

			// Token: 0x040001CF RID: 463
			public bool implied;
		}

		// Token: 0x02000075 RID: 117
		private struct SymbolTables
		{
			// Token: 0x0600083A RID: 2106 RVA: 0x0008476D File Offset: 0x0008336D
			public void Init()
			{
				this.symtable = new string[64];
				this.qnametable = new XmlSqlBinaryReader.QName[16];
				this.symtable[0] = string.Empty;
				this.symCount = 1;
				this.qnameCount = 1;
			}

			// Token: 0x040001D0 RID: 464
			public string[] symtable;

			// Token: 0x040001D1 RID: 465
			public int symCount;

			// Token: 0x040001D2 RID: 466
			public XmlSqlBinaryReader.QName[] qnametable;

			// Token: 0x040001D3 RID: 467
			public int qnameCount;
		}

		// Token: 0x02000076 RID: 118
		private class NestedBinXml
		{
			// Token: 0x0600083B RID: 2107 RVA: 0x000847A4 File Offset: 0x000833A4
			public NestedBinXml(XmlSqlBinaryReader.SymbolTables symbolTables, int docState, XmlSqlBinaryReader.NestedBinXml next)
			{
				this.symbolTables = symbolTables;
				this.docState = docState;
				this.next = next;
			}

			// Token: 0x040001D4 RID: 468
			public XmlSqlBinaryReader.SymbolTables symbolTables;

			// Token: 0x040001D5 RID: 469
			public int docState;

			// Token: 0x040001D6 RID: 470
			public XmlSqlBinaryReader.NestedBinXml next;
		}
	}
}
