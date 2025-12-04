using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Runtime.CompilerServices;
using MS.Internal.Xml.Cache;

namespace System.Xml.XPath
{
	// Token: 0x02000573 RID: 1395
	[NullableContext(1)]
	[Nullable(0)]
	public class XPathDocument : IXPathNavigable
	{
		// Token: 0x06003987 RID: 14727 RVA: 0x0018ECD7 File Offset: 0x0018D8D7
		internal XPathDocument()
		{
			this._nameTable = new NameTable();
		}

		// Token: 0x06003988 RID: 14728 RVA: 0x0018ECEA File Offset: 0x0018D8EA
		internal XPathDocument(XmlNameTable nameTable)
		{
			if (nameTable == null)
			{
				throw new ArgumentNullException("nameTable");
			}
			this._nameTable = nameTable;
		}

		// Token: 0x06003989 RID: 14729 RVA: 0x0018ED07 File Offset: 0x0018D907
		public XPathDocument(XmlReader reader) : this(reader, XmlSpace.Default)
		{
		}

		// Token: 0x0600398A RID: 14730 RVA: 0x0018ED11 File Offset: 0x0018D911
		public XPathDocument(XmlReader reader, XmlSpace space)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			this.LoadFromReader(reader, space);
		}

		// Token: 0x0600398B RID: 14731 RVA: 0x0018ED30 File Offset: 0x0018D930
		public XPathDocument(TextReader textReader)
		{
			XmlTextReaderImpl xmlTextReaderImpl = this.SetupReader(new XmlTextReaderImpl(string.Empty, textReader));
			try
			{
				this.LoadFromReader(xmlTextReaderImpl, XmlSpace.Default);
			}
			finally
			{
				xmlTextReaderImpl.Close();
			}
		}

		// Token: 0x0600398C RID: 14732 RVA: 0x0018ED78 File Offset: 0x0018D978
		public XPathDocument(Stream stream)
		{
			XmlTextReaderImpl xmlTextReaderImpl = this.SetupReader(new XmlTextReaderImpl(string.Empty, stream));
			try
			{
				this.LoadFromReader(xmlTextReaderImpl, XmlSpace.Default);
			}
			finally
			{
				xmlTextReaderImpl.Close();
			}
		}

		// Token: 0x0600398D RID: 14733 RVA: 0x0018EDC0 File Offset: 0x0018D9C0
		public XPathDocument(string uri) : this(uri, XmlSpace.Default)
		{
		}

		// Token: 0x0600398E RID: 14734 RVA: 0x0018EDCC File Offset: 0x0018D9CC
		public XPathDocument(string uri, XmlSpace space)
		{
			XmlTextReaderImpl xmlTextReaderImpl = this.SetupReader(new XmlTextReaderImpl(uri));
			try
			{
				this.LoadFromReader(xmlTextReaderImpl, space);
			}
			finally
			{
				xmlTextReaderImpl.Close();
			}
		}

		// Token: 0x0600398F RID: 14735 RVA: 0x0018EE10 File Offset: 0x0018DA10
		internal XmlRawWriter LoadFromWriter(XPathDocument.LoadFlags flags, string baseUri)
		{
			return new XPathDocumentBuilder(this, null, baseUri, flags);
		}

		// Token: 0x06003990 RID: 14736 RVA: 0x0018EE1C File Offset: 0x0018DA1C
		[MemberNotNull("_nameTable")]
		internal void LoadFromReader(XmlReader reader, XmlSpace space)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			IXmlLineInfo xmlLineInfo = reader as IXmlLineInfo;
			if (xmlLineInfo == null || !xmlLineInfo.HasLineInfo())
			{
				xmlLineInfo = null;
			}
			this._hasLineInfo = (xmlLineInfo != null);
			this._nameTable = reader.NameTable;
			XPathDocumentBuilder xpathDocumentBuilder = new XPathDocumentBuilder(this, xmlLineInfo, reader.BaseURI, XPathDocument.LoadFlags.None);
			try
			{
				bool flag = reader.ReadState == ReadState.Initial;
				int depth = reader.Depth;
				string text = this._nameTable.Get("http://www.w3.org/2000/xmlns/");
				if (!flag || reader.Read())
				{
					while (flag || reader.Depth >= depth)
					{
						switch (reader.NodeType)
						{
						case XmlNodeType.Element:
						{
							bool isEmptyElement = reader.IsEmptyElement;
							xpathDocumentBuilder.WriteStartElement(reader.Prefix, reader.LocalName, reader.NamespaceURI, reader.BaseURI);
							while (reader.MoveToNextAttribute())
							{
								string namespaceURI = reader.NamespaceURI;
								if (namespaceURI == text)
								{
									if (reader.Prefix.Length == 0)
									{
										xpathDocumentBuilder.WriteNamespaceDeclaration(string.Empty, reader.Value);
									}
									else
									{
										xpathDocumentBuilder.WriteNamespaceDeclaration(reader.LocalName, reader.Value);
									}
								}
								else
								{
									xpathDocumentBuilder.WriteStartAttribute(reader.Prefix, reader.LocalName, namespaceURI);
									xpathDocumentBuilder.WriteString(reader.Value, TextBlockType.Text);
									xpathDocumentBuilder.WriteEndAttribute();
								}
							}
							if (isEmptyElement)
							{
								xpathDocumentBuilder.WriteEndElement(true);
							}
							break;
						}
						case XmlNodeType.Text:
						case XmlNodeType.CDATA:
							xpathDocumentBuilder.WriteString(reader.Value, TextBlockType.Text);
							break;
						case XmlNodeType.EntityReference:
							reader.ResolveEntity();
							break;
						case XmlNodeType.ProcessingInstruction:
							xpathDocumentBuilder.WriteProcessingInstruction(reader.LocalName, reader.Value, reader.BaseURI);
							break;
						case XmlNodeType.Comment:
							xpathDocumentBuilder.WriteComment(reader.Value);
							break;
						case XmlNodeType.DocumentType:
						{
							IDtdInfo dtdInfo = reader.DtdInfo;
							if (dtdInfo != null)
							{
								xpathDocumentBuilder.CreateIdTables(dtdInfo);
							}
							break;
						}
						case XmlNodeType.Whitespace:
							goto IL_1C6;
						case XmlNodeType.SignificantWhitespace:
							if (reader.XmlSpace != XmlSpace.Preserve)
							{
								goto IL_1C6;
							}
							xpathDocumentBuilder.WriteString(reader.Value, TextBlockType.SignificantWhitespace);
							break;
						case XmlNodeType.EndElement:
							xpathDocumentBuilder.WriteEndElement(false);
							break;
						}
						IL_228:
						if (!reader.Read())
						{
							break;
						}
						continue;
						IL_1C6:
						if (space == XmlSpace.Preserve && (!flag || reader.Depth != 0))
						{
							xpathDocumentBuilder.WriteString(reader.Value, TextBlockType.Whitespace);
							goto IL_228;
						}
						goto IL_228;
					}
				}
			}
			finally
			{
				xpathDocumentBuilder.Close();
			}
		}

		// Token: 0x06003991 RID: 14737 RVA: 0x0018F084 File Offset: 0x0018DC84
		public XPathNavigator CreateNavigator()
		{
			return new XPathDocumentNavigator(this._pageRoot, this._idxRoot, null, 0);
		}

		// Token: 0x17000E4C RID: 3660
		// (get) Token: 0x06003992 RID: 14738 RVA: 0x0018F099 File Offset: 0x0018DC99
		internal XmlNameTable NameTable
		{
			get
			{
				return this._nameTable;
			}
		}

		// Token: 0x17000E4D RID: 3661
		// (get) Token: 0x06003993 RID: 14739 RVA: 0x0018F0A1 File Offset: 0x0018DCA1
		internal bool HasLineInfo
		{
			get
			{
				return this._hasLineInfo;
			}
		}

		// Token: 0x06003994 RID: 14740 RVA: 0x0018F0A9 File Offset: 0x0018DCA9
		internal int GetCollapsedTextNode(out XPathNode[] pageText)
		{
			pageText = this._pageText;
			return this._idxText;
		}

		// Token: 0x06003995 RID: 14741 RVA: 0x0018F0B9 File Offset: 0x0018DCB9
		internal void SetCollapsedTextNode(XPathNode[] pageText, int idxText)
		{
			this._pageText = pageText;
			this._idxText = idxText;
		}

		// Token: 0x06003996 RID: 14742 RVA: 0x0018F0C9 File Offset: 0x0018DCC9
		internal int GetRootNode(out XPathNode[] pageRoot)
		{
			pageRoot = this._pageRoot;
			return this._idxRoot;
		}

		// Token: 0x06003997 RID: 14743 RVA: 0x0018F0D9 File Offset: 0x0018DCD9
		internal void SetRootNode(XPathNode[] pageRoot, int idxRoot)
		{
			this._pageRoot = pageRoot;
			this._idxRoot = idxRoot;
		}

		// Token: 0x06003998 RID: 14744 RVA: 0x0018F0E9 File Offset: 0x0018DCE9
		internal int GetXmlNamespaceNode(out XPathNode[] pageXmlNmsp)
		{
			pageXmlNmsp = this._pageXmlNmsp;
			return this._idxXmlNmsp;
		}

		// Token: 0x06003999 RID: 14745 RVA: 0x0018F0F9 File Offset: 0x0018DCF9
		internal void SetXmlNamespaceNode(XPathNode[] pageXmlNmsp, int idxXmlNmsp)
		{
			this._pageXmlNmsp = pageXmlNmsp;
			this._idxXmlNmsp = idxXmlNmsp;
		}

		// Token: 0x0600399A RID: 14746 RVA: 0x0018F109 File Offset: 0x0018DD09
		internal void AddNamespace(XPathNode[] pageElem, int idxElem, XPathNode[] pageNmsp, int idxNmsp)
		{
			if (this._mapNmsp == null)
			{
				this._mapNmsp = new Dictionary<XPathNodeRef, XPathNodeRef>();
			}
			this._mapNmsp.Add(new XPathNodeRef(pageElem, idxElem), new XPathNodeRef(pageNmsp, idxNmsp));
		}

		// Token: 0x0600399B RID: 14747 RVA: 0x0018F138 File Offset: 0x0018DD38
		internal int LookupNamespaces(XPathNode[] pageElem, int idxElem, out XPathNode[] pageNmsp)
		{
			XPathNodeRef key = new XPathNodeRef(pageElem, idxElem);
			if (this._mapNmsp == null || !this._mapNmsp.ContainsKey(key))
			{
				pageNmsp = null;
				return 0;
			}
			key = this._mapNmsp[key];
			pageNmsp = key.Page;
			return key.Index;
		}

		// Token: 0x0600399C RID: 14748 RVA: 0x0018F186 File Offset: 0x0018DD86
		internal void AddIdElement(string id, XPathNode[] pageElem, int idxElem)
		{
			if (this._idValueMap == null)
			{
				this._idValueMap = new Dictionary<string, XPathNodeRef>();
			}
			if (!this._idValueMap.ContainsKey(id))
			{
				this._idValueMap.Add(id, new XPathNodeRef(pageElem, idxElem));
			}
		}

		// Token: 0x0600399D RID: 14749 RVA: 0x0018F1BC File Offset: 0x0018DDBC
		internal int LookupIdElement(string id, out XPathNode[] pageElem)
		{
			if (this._idValueMap == null || !this._idValueMap.ContainsKey(id))
			{
				pageElem = null;
				return 0;
			}
			XPathNodeRef xpathNodeRef = this._idValueMap[id];
			pageElem = xpathNodeRef.Page;
			return xpathNodeRef.Index;
		}

		// Token: 0x0600399E RID: 14750 RVA: 0x0018F201 File Offset: 0x0018DE01
		private XmlTextReaderImpl SetupReader(XmlTextReaderImpl reader)
		{
			reader.EntityHandling = EntityHandling.ExpandEntities;
			reader.XmlValidatingReaderCompatibilityMode = true;
			return reader;
		}

		// Token: 0x04002033 RID: 8243
		private XPathNode[] _pageText;

		// Token: 0x04002034 RID: 8244
		private XPathNode[] _pageRoot;

		// Token: 0x04002035 RID: 8245
		private XPathNode[] _pageXmlNmsp;

		// Token: 0x04002036 RID: 8246
		private int _idxText;

		// Token: 0x04002037 RID: 8247
		private int _idxRoot;

		// Token: 0x04002038 RID: 8248
		private int _idxXmlNmsp;

		// Token: 0x04002039 RID: 8249
		private XmlNameTable _nameTable;

		// Token: 0x0400203A RID: 8250
		private bool _hasLineInfo;

		// Token: 0x0400203B RID: 8251
		private Dictionary<XPathNodeRef, XPathNodeRef> _mapNmsp;

		// Token: 0x0400203C RID: 8252
		private Dictionary<string, XPathNodeRef> _idValueMap;

		// Token: 0x02000574 RID: 1396
		internal enum LoadFlags
		{
			// Token: 0x0400203E RID: 8254
			None,
			// Token: 0x0400203F RID: 8255
			AtomizeNames,
			// Token: 0x04002040 RID: 8256
			Fragment
		}
	}
}
