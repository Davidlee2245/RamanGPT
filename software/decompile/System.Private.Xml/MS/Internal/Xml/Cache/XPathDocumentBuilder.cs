using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Xml;
using System.Xml.XPath;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x0200005A RID: 90
	internal sealed class XPathDocumentBuilder : XmlRawWriter
	{
		// Token: 0x06000271 RID: 625 RVA: 0x000776AE File Offset: 0x000762AE
		public XPathDocumentBuilder(XPathDocument doc, IXmlLineInfo lineInfo, string baseUri, XPathDocument.LoadFlags flags)
		{
			this._nodePageFact.Init(256);
			this._nmspPageFact.Init(16);
			this._stkNmsp = new Stack<XPathNodeRef>();
			this.Initialize(doc, lineInfo, baseUri, flags);
		}

		// Token: 0x06000272 RID: 626 RVA: 0x000776EC File Offset: 0x000762EC
		[MemberNotNull("_pageNmsp")]
		[MemberNotNull("_elemNameIndex")]
		[MemberNotNull("_infoTable")]
		[MemberNotNull("_nameTable")]
		[MemberNotNull("_doc")]
		public void Initialize(XPathDocument doc, IXmlLineInfo lineInfo, string baseUri, XPathDocument.LoadFlags flags)
		{
			this._doc = doc;
			this._nameTable = doc.NameTable;
			this._atomizeNames = ((flags & XPathDocument.LoadFlags.AtomizeNames) > XPathDocument.LoadFlags.None);
			this._idxParent = (this._idxSibling = 0);
			this._elemNameIndex = new XPathNodeRef[64];
			this._textBldr.Initialize(lineInfo);
			this._lineInfo = lineInfo;
			this._lineNumBase = 0;
			this._linePosBase = 0;
			this._infoTable = new XPathNodeInfoTable();
			XPathNode[] pageText;
			int idxText = this.NewNode(out pageText, XPathNodeType.Text, string.Empty, string.Empty, string.Empty, string.Empty);
			this._doc.SetCollapsedTextNode(pageText, idxText);
			this._idxNmsp = this.NewNamespaceNode(out this._pageNmsp, this._nameTable.Add("xml"), this._nameTable.Add("http://www.w3.org/XML/1998/namespace"), null, 0);
			this._doc.SetXmlNamespaceNode(this._pageNmsp, this._idxNmsp);
			if ((flags & XPathDocument.LoadFlags.Fragment) == XPathDocument.LoadFlags.None)
			{
				this._idxParent = this.NewNode(out this._pageParent, XPathNodeType.Root, string.Empty, string.Empty, string.Empty, baseUri);
				this._doc.SetRootNode(this._pageParent, this._idxParent);
				return;
			}
			this._doc.SetRootNode(this._nodePageFact.NextNodePage, this._nodePageFact.NextNodeIndex);
		}

		// Token: 0x06000273 RID: 627 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0007783A File Offset: 0x0007643A
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			this.WriteStartElement(prefix, localName, ns, string.Empty);
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0007784C File Offset: 0x0007644C
		public void WriteStartElement(string prefix, string localName, string ns, string baseUri)
		{
			if (this._atomizeNames)
			{
				prefix = this._nameTable.Add(prefix);
				localName = this._nameTable.Add(localName);
				ns = this._nameTable.Add(ns);
			}
			this.AddSibling(XPathNodeType.Element, localName, ns, prefix, baseUri);
			this._pageParent = this._pageSibling;
			this._idxParent = this._idxSibling;
			this._idxSibling = 0;
			int num = this._pageParent[this._idxParent].LocalNameHashCode & 63;
			this._elemNameIndex[num] = this.LinkSimilarElements(this._elemNameIndex[num].Page, this._elemNameIndex[num].Index, this._pageParent, this._idxParent);
			if (this._elemIdMap != null)
			{
				this._idAttrName = (XmlQualifiedName)this._elemIdMap[new XmlQualifiedName(localName, prefix)];
			}
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00077935 File Offset: 0x00076535
		public override void WriteEndElement()
		{
			this.WriteEndElement(true);
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0007793E File Offset: 0x0007653E
		public override void WriteFullEndElement()
		{
			this.WriteEndElement(false);
		}

		// Token: 0x06000278 RID: 632 RVA: 0x00077935 File Offset: 0x00076535
		internal override void WriteEndElement(string prefix, string localName, string namespaceName)
		{
			this.WriteEndElement(true);
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0007793E File Offset: 0x0007653E
		internal override void WriteFullEndElement(string prefix, string localName, string namespaceName)
		{
			this.WriteEndElement(false);
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00077948 File Offset: 0x00076548
		public void WriteEndElement(bool allowShortcutTag)
		{
			if (!this._pageParent[this._idxParent].HasContentChild)
			{
				TextBlockType textType = this._textBldr.TextType;
				if (textType == TextBlockType.Text)
				{
					if (this._lineInfo != null)
					{
						if (this._textBldr.LineNumber != this._pageParent[this._idxParent].LineNumber)
						{
							goto IL_CD;
						}
						int num = this._textBldr.LinePosition - this._pageParent[this._idxParent].LinePosition;
						if (num < 0 || num > 255)
						{
							goto IL_CD;
						}
						this._pageParent[this._idxParent].SetCollapsedLineInfoOffset(num);
					}
					this._pageParent[this._idxParent].SetCollapsedValue(this._textBldr.ReadText());
					goto IL_12D;
				}
				if (textType - TextBlockType.SignificantWhitespace > 1)
				{
					this._pageParent[this._idxParent].SetEmptyValue(allowShortcutTag);
					goto IL_12D;
				}
				IL_CD:
				this.CachedTextNode();
				this._pageParent[this._idxParent].SetValue(this._pageSibling[this._idxSibling].Value);
			}
			else if (this._textBldr.HasText)
			{
				this.CachedTextNode();
			}
			IL_12D:
			if (this._pageParent[this._idxParent].HasNamespaceDecls)
			{
				this._doc.AddNamespace(this._pageParent, this._idxParent, this._pageNmsp, this._idxNmsp);
				XPathNodeRef xpathNodeRef = this._stkNmsp.Pop();
				this._pageNmsp = xpathNodeRef.Page;
				this._idxNmsp = xpathNodeRef.Index;
			}
			this._pageSibling = this._pageParent;
			this._idxSibling = this._idxParent;
			this._idxParent = this._pageParent[this._idxParent].GetParent(out this._pageParent);
		}

		// Token: 0x0600027B RID: 635 RVA: 0x00077B20 File Offset: 0x00076720
		public override void WriteStartAttribute(string prefix, string localName, string namespaceName)
		{
			if (this._atomizeNames)
			{
				prefix = this._nameTable.Add(prefix);
				localName = this._nameTable.Add(localName);
				namespaceName = this._nameTable.Add(namespaceName);
			}
			this.AddSibling(XPathNodeType.Attribute, localName, namespaceName, prefix, string.Empty);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00077B70 File Offset: 0x00076770
		public override void WriteEndAttribute()
		{
			this._pageSibling[this._idxSibling].SetValue(this._textBldr.ReadText());
			if (this._idAttrName != null && this._pageSibling[this._idxSibling].LocalName == this._idAttrName.Name && this._pageSibling[this._idxSibling].Prefix == this._idAttrName.Namespace)
			{
				string value = this._pageSibling[this._idxSibling].Value;
				this._doc.AddIdElement(value, this._pageParent, this._idxParent);
			}
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00077C2B File Offset: 0x0007682B
		public override void WriteCData(string text)
		{
			this.WriteString(text, TextBlockType.Text);
		}

		// Token: 0x0600027E RID: 638 RVA: 0x00077C35 File Offset: 0x00076835
		public override void WriteComment(string text)
		{
			this.AddSibling(XPathNodeType.Comment, string.Empty, string.Empty, string.Empty, string.Empty);
			this._pageSibling[this._idxSibling].SetValue(text);
		}

		// Token: 0x0600027F RID: 639 RVA: 0x00077C69 File Offset: 0x00076869
		public override void WriteProcessingInstruction(string name, string text)
		{
			this.WriteProcessingInstruction(name, text, string.Empty);
		}

		// Token: 0x06000280 RID: 640 RVA: 0x00077C78 File Offset: 0x00076878
		public void WriteProcessingInstruction(string name, string text, string baseUri)
		{
			if (this._atomizeNames)
			{
				name = this._nameTable.Add(name);
			}
			this.AddSibling(XPathNodeType.ProcessingInstruction, name, string.Empty, string.Empty, baseUri);
			this._pageSibling[this._idxSibling].SetValue(text);
		}

		// Token: 0x06000281 RID: 641 RVA: 0x00077CC5 File Offset: 0x000768C5
		public override void WriteWhitespace(string ws)
		{
			this.WriteString(ws, TextBlockType.Whitespace);
		}

		// Token: 0x06000282 RID: 642 RVA: 0x00077C2B File Offset: 0x0007682B
		public override void WriteString(string text)
		{
			this.WriteString(text, TextBlockType.Text);
		}

		// Token: 0x06000283 RID: 643 RVA: 0x00077CCF File Offset: 0x000768CF
		public override void WriteChars(char[] buffer, int index, int count)
		{
			this.WriteString(new string(buffer, index, count), TextBlockType.Text);
		}

		// Token: 0x06000284 RID: 644 RVA: 0x00077C2B File Offset: 0x0007682B
		public override void WriteRaw(string data)
		{
			this.WriteString(data, TextBlockType.Text);
		}

		// Token: 0x06000285 RID: 645 RVA: 0x00077CCF File Offset: 0x000768CF
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			this.WriteString(new string(buffer, index, count), TextBlockType.Text);
		}

		// Token: 0x06000286 RID: 646 RVA: 0x00077CE0 File Offset: 0x000768E0
		public void WriteString(string text, TextBlockType textType)
		{
			this._textBldr.WriteTextBlock(text, textType);
		}

		// Token: 0x06000287 RID: 647 RVA: 0x00077CEF File Offset: 0x000768EF
		public override void WriteEntityRef(string name)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000288 RID: 648 RVA: 0x00077CF6 File Offset: 0x000768F6
		public override void WriteCharEntity(char ch)
		{
			this.WriteString(char.ToString(ch), TextBlockType.Text);
		}

		// Token: 0x06000289 RID: 649 RVA: 0x00077D08 File Offset: 0x00076908
		public unsafe override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			IntPtr intPtr = stackalloc byte[(UIntPtr)4];
			*intPtr = (short)highChar;
			*(intPtr + 2) = (short)lowChar;
			Span<char> span = new Span<char>(intPtr, 2);
			ReadOnlySpan<char> value = span;
			this.WriteString(new string(value), TextBlockType.Text);
		}

		// Token: 0x0600028A RID: 650 RVA: 0x00077D3C File Offset: 0x0007693C
		public override void Close()
		{
			if (this._textBldr.HasText)
			{
				this.CachedTextNode();
			}
			XPathNode[] array;
			int rootNode = this._doc.GetRootNode(out array);
			if (rootNode == this._nodePageFact.NextNodeIndex && array == this._nodePageFact.NextNodePage)
			{
				this.AddSibling(XPathNodeType.Text, string.Empty, string.Empty, string.Empty, string.Empty);
				this._pageSibling[this._idxSibling].SetValue(string.Empty);
			}
		}

		// Token: 0x0600028B RID: 651 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void Flush()
		{
		}

		// Token: 0x0600028C RID: 652 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
		}

		// Token: 0x0600028D RID: 653 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal override void WriteXmlDeclaration(string xmldecl)
		{
		}

		// Token: 0x0600028E RID: 654 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal override void StartElementContent()
		{
		}

		// Token: 0x0600028F RID: 655 RVA: 0x00077DBC File Offset: 0x000769BC
		internal override void WriteNamespaceDeclaration(string prefix, string namespaceName)
		{
			if (this._atomizeNames)
			{
				prefix = this._nameTable.Add(prefix);
			}
			namespaceName = this._nameTable.Add(namespaceName);
			XPathNode[] pageNmsp = this._pageNmsp;
			int num = this._idxNmsp;
			while (num != 0 && pageNmsp[num].LocalName != prefix)
			{
				num = pageNmsp[num].GetSibling(out pageNmsp);
			}
			XPathNode[] array;
			int num2 = this.NewNamespaceNode(out array, prefix, namespaceName, this._pageParent, this._idxParent);
			if (num != 0)
			{
				XPathNode[] pageNmsp2 = this._pageNmsp;
				int num3 = this._idxNmsp;
				XPathNode[] array2 = array;
				int num4 = num2;
				while (num3 != num || pageNmsp2 != pageNmsp)
				{
					XPathNode[] array3;
					int num5 = pageNmsp2[num3].GetParent(out array3);
					num5 = this.NewNamespaceNode(out array3, pageNmsp2[num3].LocalName, pageNmsp2[num3].Value, array3, num5);
					array2[num4].SetSibling(this._infoTable, array3, num5);
					array2 = array3;
					num4 = num5;
					num3 = pageNmsp2[num3].GetSibling(out pageNmsp2);
				}
				num = pageNmsp[num].GetSibling(out pageNmsp);
				if (num != 0)
				{
					array2[num4].SetSibling(this._infoTable, pageNmsp, num);
				}
			}
			else if (this._idxParent != 0)
			{
				array[num2].SetSibling(this._infoTable, this._pageNmsp, this._idxNmsp);
			}
			else
			{
				this._doc.SetRootNode(array, num2);
			}
			if (this._idxParent != 0)
			{
				if (!this._pageParent[this._idxParent].HasNamespaceDecls)
				{
					this._stkNmsp.Push(new XPathNodeRef(this._pageNmsp, this._idxNmsp));
					this._pageParent[this._idxParent].HasNamespaceDecls = true;
				}
				this._pageNmsp = array;
				this._idxNmsp = num2;
			}
		}

		// Token: 0x06000290 RID: 656 RVA: 0x00077F94 File Offset: 0x00076B94
		public void CreateIdTables(IDtdInfo dtdInfo)
		{
			foreach (IDtdAttributeListInfo dtdAttributeListInfo in dtdInfo.GetAttributeLists())
			{
				IDtdAttributeInfo dtdAttributeInfo = dtdAttributeListInfo.LookupIdAttribute();
				if (dtdAttributeInfo != null)
				{
					if (this._elemIdMap == null)
					{
						this._elemIdMap = new Hashtable();
					}
					this._elemIdMap.Add(new XmlQualifiedName(dtdAttributeListInfo.LocalName, dtdAttributeListInfo.Prefix), new XmlQualifiedName(dtdAttributeInfo.LocalName, dtdAttributeInfo.Prefix));
				}
			}
		}

		// Token: 0x06000291 RID: 657 RVA: 0x00078024 File Offset: 0x00076C24
		private XPathNodeRef LinkSimilarElements(XPathNode[] pagePrev, int idxPrev, XPathNode[] pageNext, int idxNext)
		{
			if (pagePrev != null)
			{
				pagePrev[idxPrev].SetSimilarElement(this._infoTable, pageNext, idxNext);
			}
			return new XPathNodeRef(pageNext, idxNext);
		}

		// Token: 0x06000292 RID: 658 RVA: 0x00078048 File Offset: 0x00076C48
		private int NewNamespaceNode(out XPathNode[] page, string prefix, string namespaceUri, XPathNode[] pageElem, int idxElem)
		{
			XPathNode[] array;
			int num;
			this._nmspPageFact.AllocateSlot(out array, out num);
			int lineNumOffset;
			int linePosOffset;
			this.ComputeLineInfo(false, out lineNumOffset, out linePosOffset);
			XPathNodeInfoAtom info = this._infoTable.Create(prefix, string.Empty, string.Empty, string.Empty, pageElem, array, null, this._doc, this._lineNumBase, this._linePosBase);
			array[num].Create(info, XPathNodeType.Namespace, idxElem);
			array[num].SetValue(namespaceUri);
			array[num].SetLineInfoOffsets(lineNumOffset, linePosOffset);
			page = array;
			return num;
		}

		// Token: 0x06000293 RID: 659 RVA: 0x000780D4 File Offset: 0x00076CD4
		private int NewNode(out XPathNode[] page, XPathNodeType xptyp, string localName, string namespaceUri, string prefix, string baseUri)
		{
			XPathNode[] array;
			int num;
			this._nodePageFact.AllocateSlot(out array, out num);
			int lineNumOffset;
			int linePosOffset;
			this.ComputeLineInfo(XPathNavigator.IsText(xptyp), out lineNumOffset, out linePosOffset);
			XPathNodeInfoAtom info = this._infoTable.Create(localName, namespaceUri, prefix, baseUri, this._pageParent, array, array, this._doc, this._lineNumBase, this._linePosBase);
			array[num].Create(info, xptyp, this._idxParent);
			array[num].SetLineInfoOffsets(lineNumOffset, linePosOffset);
			page = array;
			return num;
		}

		// Token: 0x06000294 RID: 660 RVA: 0x00078158 File Offset: 0x00076D58
		private void ComputeLineInfo(bool isTextNode, out int lineNumOffset, out int linePosOffset)
		{
			if (this._lineInfo == null)
			{
				lineNumOffset = 0;
				linePosOffset = 0;
				return;
			}
			int lineNumber;
			int linePosition;
			if (isTextNode)
			{
				lineNumber = this._textBldr.LineNumber;
				linePosition = this._textBldr.LinePosition;
			}
			else
			{
				lineNumber = this._lineInfo.LineNumber;
				linePosition = this._lineInfo.LinePosition;
			}
			lineNumOffset = lineNumber - this._lineNumBase;
			if (lineNumOffset < 0 || lineNumOffset > 16383)
			{
				this._lineNumBase = lineNumber;
				lineNumOffset = 0;
			}
			linePosOffset = linePosition - this._linePosBase;
			if (linePosOffset < 0 || linePosOffset > 65535)
			{
				this._linePosBase = linePosition;
				linePosOffset = 0;
			}
		}

		// Token: 0x06000295 RID: 661 RVA: 0x000781F0 File Offset: 0x00076DF0
		[MemberNotNull("_pageSibling")]
		private void AddSibling(XPathNodeType xptyp, string localName, string namespaceUri, string prefix, string baseUri)
		{
			if (this._textBldr.HasText)
			{
				this.CachedTextNode();
			}
			XPathNode[] pageSibling;
			int idxSibling = this.NewNode(out pageSibling, xptyp, localName, namespaceUri, prefix, baseUri);
			if (this._idxParent != 0)
			{
				this._pageParent[this._idxParent].SetParentProperties(xptyp);
				if (this._idxSibling != 0)
				{
					this._pageSibling[this._idxSibling].SetSibling(this._infoTable, pageSibling, idxSibling);
				}
			}
			this._pageSibling = pageSibling;
			this._idxSibling = idxSibling;
		}

		// Token: 0x06000296 RID: 662 RVA: 0x00078274 File Offset: 0x00076E74
		[MemberNotNull("_pageSibling")]
		private void CachedTextNode()
		{
			TextBlockType textType = this._textBldr.TextType;
			string value = this._textBldr.ReadText();
			this.AddSibling((XPathNodeType)textType, string.Empty, string.Empty, string.Empty, string.Empty);
			this._pageSibling[this._idxSibling].SetValue(value);
		}

		// Token: 0x04000129 RID: 297
		private XPathDocumentBuilder.NodePageFactory _nodePageFact;

		// Token: 0x0400012A RID: 298
		private XPathDocumentBuilder.NodePageFactory _nmspPageFact;

		// Token: 0x0400012B RID: 299
		private XPathDocumentBuilder.TextBlockBuilder _textBldr;

		// Token: 0x0400012C RID: 300
		private readonly Stack<XPathNodeRef> _stkNmsp;

		// Token: 0x0400012D RID: 301
		private XPathNodeInfoTable _infoTable;

		// Token: 0x0400012E RID: 302
		private XPathDocument _doc;

		// Token: 0x0400012F RID: 303
		private IXmlLineInfo _lineInfo;

		// Token: 0x04000130 RID: 304
		private XmlNameTable _nameTable;

		// Token: 0x04000131 RID: 305
		private bool _atomizeNames;

		// Token: 0x04000132 RID: 306
		private XPathNode[] _pageNmsp;

		// Token: 0x04000133 RID: 307
		private int _idxNmsp;

		// Token: 0x04000134 RID: 308
		private XPathNode[] _pageParent;

		// Token: 0x04000135 RID: 309
		private int _idxParent;

		// Token: 0x04000136 RID: 310
		private XPathNode[] _pageSibling;

		// Token: 0x04000137 RID: 311
		private int _idxSibling;

		// Token: 0x04000138 RID: 312
		private int _lineNumBase;

		// Token: 0x04000139 RID: 313
		private int _linePosBase;

		// Token: 0x0400013A RID: 314
		private XmlQualifiedName _idAttrName;

		// Token: 0x0400013B RID: 315
		private Hashtable _elemIdMap;

		// Token: 0x0400013C RID: 316
		private XPathNodeRef[] _elemNameIndex;

		// Token: 0x0200005B RID: 91
		private struct NodePageFactory
		{
			// Token: 0x06000297 RID: 663 RVA: 0x000782CB File Offset: 0x00076ECB
			public void Init(int initialPageSize)
			{
				this._pageSize = initialPageSize;
				this._page = new XPathNode[this._pageSize];
				this._pageInfo = new XPathNodePageInfo(null, 1);
				this._page[0].Create(this._pageInfo);
			}

			// Token: 0x17000097 RID: 151
			// (get) Token: 0x06000298 RID: 664 RVA: 0x00078309 File Offset: 0x00076F09
			public XPathNode[] NextNodePage
			{
				get
				{
					return this._page;
				}
			}

			// Token: 0x17000098 RID: 152
			// (get) Token: 0x06000299 RID: 665 RVA: 0x00078311 File Offset: 0x00076F11
			public int NextNodeIndex
			{
				get
				{
					return this._pageInfo.NodeCount;
				}
			}

			// Token: 0x0600029A RID: 666 RVA: 0x00078320 File Offset: 0x00076F20
			public void AllocateSlot(out XPathNode[] page, out int idx)
			{
				page = this._page;
				idx = this._pageInfo.NodeCount;
				XPathNodePageInfo pageInfo = this._pageInfo;
				int num = pageInfo.NodeCount + 1;
				pageInfo.NodeCount = num;
				if (num >= this._page.Length)
				{
					if (this._pageSize < 65536)
					{
						this._pageSize *= 2;
					}
					this._page = new XPathNode[this._pageSize];
					this._pageInfo.NextPage = this._page;
					this._pageInfo = new XPathNodePageInfo(page, this._pageInfo.PageNumber + 1);
					this._page[0].Create(this._pageInfo);
				}
			}

			// Token: 0x0400013D RID: 317
			private XPathNode[] _page;

			// Token: 0x0400013E RID: 318
			private XPathNodePageInfo _pageInfo;

			// Token: 0x0400013F RID: 319
			private int _pageSize;
		}

		// Token: 0x0200005C RID: 92
		private struct TextBlockBuilder
		{
			// Token: 0x0600029B RID: 667 RVA: 0x000783D0 File Offset: 0x00076FD0
			public void Initialize(IXmlLineInfo lineInfo)
			{
				this._lineInfo = lineInfo;
				this._textType = TextBlockType.None;
			}

			// Token: 0x17000099 RID: 153
			// (get) Token: 0x0600029C RID: 668 RVA: 0x000783E0 File Offset: 0x00076FE0
			public TextBlockType TextType
			{
				get
				{
					return this._textType;
				}
			}

			// Token: 0x1700009A RID: 154
			// (get) Token: 0x0600029D RID: 669 RVA: 0x000783E8 File Offset: 0x00076FE8
			public bool HasText
			{
				get
				{
					return this._textType > TextBlockType.None;
				}
			}

			// Token: 0x1700009B RID: 155
			// (get) Token: 0x0600029E RID: 670 RVA: 0x000783F3 File Offset: 0x00076FF3
			public int LineNumber
			{
				get
				{
					return this._lineNum;
				}
			}

			// Token: 0x1700009C RID: 156
			// (get) Token: 0x0600029F RID: 671 RVA: 0x000783FB File Offset: 0x00076FFB
			public int LinePosition
			{
				get
				{
					return this._linePos;
				}
			}

			// Token: 0x060002A0 RID: 672 RVA: 0x00078404 File Offset: 0x00077004
			public void WriteTextBlock(string text, TextBlockType textType)
			{
				if (!string.IsNullOrEmpty(text))
				{
					if (this._textType == TextBlockType.None)
					{
						this._text = text;
						this._textType = textType;
						if (this._lineInfo != null)
						{
							this._lineNum = this._lineInfo.LineNumber;
							this._linePos = this._lineInfo.LinePosition;
							return;
						}
					}
					else
					{
						this._text += text;
						if (textType < this._textType)
						{
							this._textType = textType;
						}
					}
				}
			}

			// Token: 0x060002A1 RID: 673 RVA: 0x0007847C File Offset: 0x0007707C
			public string ReadText()
			{
				if (this._textType == TextBlockType.None)
				{
					return string.Empty;
				}
				this._textType = TextBlockType.None;
				return this._text;
			}

			// Token: 0x04000140 RID: 320
			private IXmlLineInfo _lineInfo;

			// Token: 0x04000141 RID: 321
			private TextBlockType _textType;

			// Token: 0x04000142 RID: 322
			private string _text;

			// Token: 0x04000143 RID: 323
			private int _lineNum;

			// Token: 0x04000144 RID: 324
			private int _linePos;
		}
	}
}
