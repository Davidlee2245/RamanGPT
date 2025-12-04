using System;
using System.Collections.Generic;

namespace System.Xml
{
	// Token: 0x0200023D RID: 573
	internal sealed class DocumentXmlWriter : XmlRawWriter, IXmlNamespaceResolver
	{
		// Token: 0x060017FB RID: 6139 RVA: 0x000E47FC File Offset: 0x000E33FC
		public DocumentXmlWriter(DocumentXmlWriterType type, XmlNode start, XmlDocument document)
		{
			this._type = type;
			this._start = start;
			this._document = document;
			this._state = this.StartState();
			this._fragment = new List<XmlNode>();
			this._settings = new XmlWriterSettings();
			this._settings.ReadOnly = false;
			this._settings.CheckCharacters = false;
			this._settings.CloseOutput = false;
			this._settings.ConformanceLevel = ((this._state == DocumentXmlWriter.State.Prolog) ? ConformanceLevel.Document : ConformanceLevel.Fragment);
			this._settings.ReadOnly = true;
		}

		// Token: 0x17000785 RID: 1925
		// (set) Token: 0x060017FC RID: 6140 RVA: 0x000E488E File Offset: 0x000E348E
		public XmlNamespaceManager NamespaceManager
		{
			set
			{
				this._namespaceManager = value;
			}
		}

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x060017FD RID: 6141 RVA: 0x000E4897 File Offset: 0x000E3497
		public override XmlWriterSettings Settings
		{
			get
			{
				return this._settings;
			}
		}

		// Token: 0x17000787 RID: 1927
		// (set) Token: 0x060017FE RID: 6142 RVA: 0x000E489F File Offset: 0x000E349F
		public DocumentXPathNavigator Navigator
		{
			set
			{
				this._navigator = value;
			}
		}

		// Token: 0x17000788 RID: 1928
		// (set) Token: 0x060017FF RID: 6143 RVA: 0x000E48A8 File Offset: 0x000E34A8
		public XmlNode EndNode
		{
			set
			{
				this._end = value;
			}
		}

		// Token: 0x06001800 RID: 6144 RVA: 0x000E48B4 File Offset: 0x000E34B4
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteXmlDeclaration);
			if (standalone != XmlStandalone.Omit)
			{
				XmlNode node = this._document.CreateXmlDeclaration("1.0", string.Empty, (standalone == XmlStandalone.Yes) ? "yes" : "no");
				this.AddChild(node, this._write);
			}
		}

		// Token: 0x06001801 RID: 6145 RVA: 0x000E4900 File Offset: 0x000E3500
		internal override void WriteXmlDeclaration(string xmldecl)
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteXmlDeclaration);
			string version;
			string encoding;
			string standalone;
			XmlLoader.ParseXmlDeclarationValue(xmldecl, out version, out encoding, out standalone);
			XmlNode node = this._document.CreateXmlDeclaration(version, encoding, standalone);
			this.AddChild(node, this._write);
		}

		// Token: 0x06001802 RID: 6146 RVA: 0x000E493C File Offset: 0x000E353C
		public override void WriteStartDocument()
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteStartDocument);
		}

		// Token: 0x06001803 RID: 6147 RVA: 0x000E493C File Offset: 0x000E353C
		public override void WriteStartDocument(bool standalone)
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteStartDocument);
		}

		// Token: 0x06001804 RID: 6148 RVA: 0x000E4945 File Offset: 0x000E3545
		public override void WriteEndDocument()
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteEndDocument);
		}

		// Token: 0x06001805 RID: 6149 RVA: 0x000E4950 File Offset: 0x000E3550
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteDocType);
			XmlNode node = this._document.CreateDocumentType(name, pubid, sysid, subset);
			this.AddChild(node, this._write);
		}

		// Token: 0x06001806 RID: 6150 RVA: 0x000E4984 File Offset: 0x000E3584
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteStartElement);
			XmlNode xmlNode = this._document.CreateElement(prefix, localName, ns);
			this.AddChild(xmlNode, this._write);
			this._write = xmlNode;
		}

		// Token: 0x06001807 RID: 6151 RVA: 0x000E49BB File Offset: 0x000E35BB
		public override void WriteEndElement()
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteEndElement);
			if (this._write == null)
			{
				throw new InvalidOperationException();
			}
			this._write = this._write.ParentNode;
		}

		// Token: 0x06001808 RID: 6152 RVA: 0x000E49E3 File Offset: 0x000E35E3
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
			this.WriteEndElement();
		}

		// Token: 0x06001809 RID: 6153 RVA: 0x000E49EC File Offset: 0x000E35EC
		public override void WriteFullEndElement()
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteFullEndElement);
			XmlElement xmlElement = this._write as XmlElement;
			if (xmlElement == null)
			{
				throw new InvalidOperationException();
			}
			xmlElement.IsEmpty = false;
			this._write = xmlElement.ParentNode;
		}

		// Token: 0x0600180A RID: 6154 RVA: 0x000E4A28 File Offset: 0x000E3628
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
			this.WriteFullEndElement();
		}

		// Token: 0x0600180B RID: 6155 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal override void StartElementContent()
		{
		}

		// Token: 0x0600180C RID: 6156 RVA: 0x000E4A30 File Offset: 0x000E3630
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteStartAttribute);
			XmlAttribute xmlAttribute = this._document.CreateAttribute(prefix, localName, ns);
			this.AddAttribute(xmlAttribute, this._write);
			this._write = xmlAttribute;
		}

		// Token: 0x0600180D RID: 6157 RVA: 0x000E4A68 File Offset: 0x000E3668
		public override void WriteEndAttribute()
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteEndAttribute);
			XmlAttribute xmlAttribute = this._write as XmlAttribute;
			if (xmlAttribute == null)
			{
				throw new InvalidOperationException();
			}
			if (!xmlAttribute.HasChildNodes)
			{
				XmlNode node = this._document.CreateTextNode(string.Empty);
				this.AddChild(node, xmlAttribute);
			}
			this._write = xmlAttribute.OwnerElement;
		}

		// Token: 0x0600180E RID: 6158 RVA: 0x000896D9 File Offset: 0x000882D9
		internal override void WriteNamespaceDeclaration(string prefix, string ns)
		{
			this.WriteStartNamespaceDeclaration(prefix);
			this.WriteString(ns);
			this.WriteEndNamespaceDeclaration();
		}

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x0600180F RID: 6159 RVA: 0x0007108E File Offset: 0x0006FC8E
		internal override bool SupportsNamespaceDeclarationInChunks
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001810 RID: 6160 RVA: 0x000E4AC0 File Offset: 0x000E36C0
		internal override void WriteStartNamespaceDeclaration(string prefix)
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteStartNamespaceDeclaration);
			XmlAttribute xmlAttribute;
			if (prefix.Length == 0)
			{
				xmlAttribute = this._document.CreateAttribute(prefix, this._document.strXmlns, this._document.strReservedXmlns);
			}
			else
			{
				xmlAttribute = this._document.CreateAttribute(this._document.strXmlns, prefix, this._document.strReservedXmlns);
			}
			this.AddAttribute(xmlAttribute, this._write);
			this._write = xmlAttribute;
		}

		// Token: 0x06001811 RID: 6161 RVA: 0x000E4B3C File Offset: 0x000E373C
		internal override void WriteEndNamespaceDeclaration()
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteEndNamespaceDeclaration);
			XmlAttribute xmlAttribute = this._write as XmlAttribute;
			if (xmlAttribute == null)
			{
				throw new InvalidOperationException();
			}
			if (!xmlAttribute.HasChildNodes)
			{
				XmlNode node = this._document.CreateTextNode(string.Empty);
				this.AddChild(node, xmlAttribute);
			}
			this._write = xmlAttribute.OwnerElement;
		}

		// Token: 0x06001812 RID: 6162 RVA: 0x000E4B94 File Offset: 0x000E3794
		public override void WriteCData(string text)
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteCData);
			XmlConvert.VerifyCharData(text, ExceptionType.ArgumentException);
			XmlNode node = this._document.CreateCDataSection(text);
			this.AddChild(node, this._write);
		}

		// Token: 0x06001813 RID: 6163 RVA: 0x000E4BCC File Offset: 0x000E37CC
		public override void WriteComment(string text)
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteComment);
			XmlConvert.VerifyCharData(text, ExceptionType.ArgumentException);
			XmlNode node = this._document.CreateComment(text);
			this.AddChild(node, this._write);
		}

		// Token: 0x06001814 RID: 6164 RVA: 0x000E4C04 File Offset: 0x000E3804
		public override void WriteProcessingInstruction(string name, string text)
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteProcessingInstruction);
			XmlConvert.VerifyCharData(text, ExceptionType.ArgumentException);
			XmlNode node = this._document.CreateProcessingInstruction(name, text);
			this.AddChild(node, this._write);
		}

		// Token: 0x06001815 RID: 6165 RVA: 0x000E4C3C File Offset: 0x000E383C
		public override void WriteEntityRef(string name)
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteEntityRef);
			XmlNode node = this._document.CreateEntityReference(name);
			this.AddChild(node, this._write);
		}

		// Token: 0x06001816 RID: 6166 RVA: 0x000A7DBF File Offset: 0x000A69BF
		public override void WriteCharEntity(char ch)
		{
			this.WriteString(char.ToString(ch));
		}

		// Token: 0x06001817 RID: 6167 RVA: 0x000E4C6C File Offset: 0x000E386C
		public override void WriteWhitespace(string text)
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteWhitespace);
			XmlConvert.VerifyCharData(text, ExceptionType.ArgumentException);
			if (this._document.PreserveWhitespace)
			{
				XmlNode node = this._document.CreateWhitespace(text);
				this.AddChild(node, this._write);
			}
		}

		// Token: 0x06001818 RID: 6168 RVA: 0x000E4CB0 File Offset: 0x000E38B0
		public override void WriteString(string text)
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteString);
			XmlConvert.VerifyCharData(text, ExceptionType.ArgumentException);
			XmlNode node = this._document.CreateTextNode(text);
			this.AddChild(node, this._write);
		}

		// Token: 0x06001819 RID: 6169 RVA: 0x000E4CE8 File Offset: 0x000E38E8
		public unsafe override void WriteSurrogateCharEntity(char lowCh, char highCh)
		{
			IntPtr intPtr = stackalloc byte[(UIntPtr)4];
			*intPtr = (short)highCh;
			*(intPtr + 2) = (short)lowCh;
			Span<char> span = new Span<char>(intPtr, 2);
			ReadOnlySpan<char> value = span;
			this.WriteString(new string(value));
		}

		// Token: 0x0600181A RID: 6170 RVA: 0x000A3E3E File Offset: 0x000A2A3E
		public override void WriteChars(char[] buffer, int index, int count)
		{
			this.WriteString(new string(buffer, index, count));
		}

		// Token: 0x0600181B RID: 6171 RVA: 0x000A3E3E File Offset: 0x000A2A3E
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			this.WriteString(new string(buffer, index, count));
		}

		// Token: 0x0600181C RID: 6172 RVA: 0x000A77B2 File Offset: 0x000A63B2
		public override void WriteRaw(string data)
		{
			this.WriteString(data);
		}

		// Token: 0x0600181D RID: 6173 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void Close()
		{
		}

		// Token: 0x0600181E RID: 6174 RVA: 0x000E4D1C File Offset: 0x000E391C
		internal override void Close(WriteState currentState)
		{
			if (currentState == WriteState.Error)
			{
				return;
			}
			try
			{
				switch (this._type)
				{
				case DocumentXmlWriterType.InsertSiblingAfter:
				{
					XmlNode parentNode = this._start.ParentNode;
					if (parentNode == null)
					{
						throw new InvalidOperationException(SR.Xpn_MissingParent);
					}
					for (int i = this._fragment.Count - 1; i >= 0; i--)
					{
						parentNode.InsertAfter(this._fragment[i], this._start);
					}
					break;
				}
				case DocumentXmlWriterType.InsertSiblingBefore:
				{
					XmlNode parentNode = this._start.ParentNode;
					if (parentNode == null)
					{
						throw new InvalidOperationException(SR.Xpn_MissingParent);
					}
					for (int j = 0; j < this._fragment.Count; j++)
					{
						parentNode.InsertBefore(this._fragment[j], this._start);
					}
					break;
				}
				case DocumentXmlWriterType.PrependChild:
					for (int k = this._fragment.Count - 1; k >= 0; k--)
					{
						this._start.PrependChild(this._fragment[k]);
					}
					break;
				case DocumentXmlWriterType.AppendChild:
					for (int l = 0; l < this._fragment.Count; l++)
					{
						this._start.AppendChild(this._fragment[l]);
					}
					break;
				case DocumentXmlWriterType.AppendAttribute:
					this.CloseWithAppendAttribute();
					break;
				case DocumentXmlWriterType.ReplaceToFollowingSibling:
					if (this._fragment.Count == 0)
					{
						throw new InvalidOperationException(SR.Xpn_NoContent);
					}
					this.CloseWithReplaceToFollowingSibling();
					break;
				}
			}
			finally
			{
				this._fragment.Clear();
			}
		}

		// Token: 0x0600181F RID: 6175 RVA: 0x000E4EB4 File Offset: 0x000E3AB4
		private void CloseWithAppendAttribute()
		{
			XmlElement xmlElement = this._start as XmlElement;
			XmlAttributeCollection attributes = xmlElement.Attributes;
			for (int i = 0; i < this._fragment.Count; i++)
			{
				XmlAttribute xmlAttribute = this._fragment[i] as XmlAttribute;
				int num = attributes.FindNodeOffsetNS(xmlAttribute);
				if (num != -1 && ((XmlAttribute)attributes.nodes[num]).Specified)
				{
					throw new XmlException(SR.Xml_DupAttributeName, (xmlAttribute.Prefix.Length == 0) ? xmlAttribute.LocalName : (xmlAttribute.Prefix + ":" + xmlAttribute.LocalName));
				}
			}
			for (int j = 0; j < this._fragment.Count; j++)
			{
				XmlAttribute node = this._fragment[j] as XmlAttribute;
				attributes.Append(node);
			}
		}

		// Token: 0x06001820 RID: 6176 RVA: 0x000E4F94 File Offset: 0x000E3B94
		private void CloseWithReplaceToFollowingSibling()
		{
			XmlNode parentNode = this._start.ParentNode;
			if (parentNode == null)
			{
				throw new InvalidOperationException(SR.Xpn_MissingParent);
			}
			if (this._start != this._end)
			{
				if (!DocumentXPathNavigator.IsFollowingSibling(this._start, this._end))
				{
					throw new InvalidOperationException(SR.Xpn_BadPosition);
				}
				if (this._start.IsReadOnly)
				{
					throw new InvalidOperationException(SR.Xdom_Node_Modify_ReadOnly);
				}
				DocumentXPathNavigator.DeleteToFollowingSibling(this._start.NextSibling, this._end);
			}
			XmlNode xmlNode = this._fragment[0];
			parentNode.ReplaceChild(xmlNode, this._start);
			for (int i = this._fragment.Count - 1; i >= 1; i--)
			{
				parentNode.InsertAfter(this._fragment[i], xmlNode);
			}
			this._navigator.ResetPosition(xmlNode);
		}

		// Token: 0x06001821 RID: 6177 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void Flush()
		{
		}

		// Token: 0x06001822 RID: 6178 RVA: 0x000E5068 File Offset: 0x000E3C68
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return this._namespaceManager.GetNamespacesInScope(scope);
		}

		// Token: 0x06001823 RID: 6179 RVA: 0x000E5076 File Offset: 0x000E3C76
		string IXmlNamespaceResolver.LookupNamespace(string prefix)
		{
			return this._namespaceManager.LookupNamespace(prefix);
		}

		// Token: 0x06001824 RID: 6180 RVA: 0x000E5084 File Offset: 0x000E3C84
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			return this._namespaceManager.LookupPrefix(namespaceName);
		}

		// Token: 0x06001825 RID: 6181 RVA: 0x000E5094 File Offset: 0x000E3C94
		private void AddAttribute(XmlAttribute attr, XmlNode parent)
		{
			if (parent == null)
			{
				this._fragment.Add(attr);
				return;
			}
			XmlElement xmlElement = parent as XmlElement;
			if (xmlElement == null)
			{
				throw new InvalidOperationException();
			}
			xmlElement.Attributes.Append(attr);
		}

		// Token: 0x06001826 RID: 6182 RVA: 0x000E50CE File Offset: 0x000E3CCE
		private void AddChild(XmlNode node, XmlNode parent)
		{
			if (parent == null)
			{
				this._fragment.Add(node);
				return;
			}
			parent.AppendChild(node);
		}

		// Token: 0x06001827 RID: 6183 RVA: 0x000E50E8 File Offset: 0x000E3CE8
		private DocumentXmlWriter.State StartState()
		{
			XmlNodeType xmlNodeType = XmlNodeType.None;
			switch (this._type)
			{
			case DocumentXmlWriterType.InsertSiblingAfter:
			case DocumentXmlWriterType.InsertSiblingBefore:
			{
				XmlNode parentNode = this._start.ParentNode;
				if (parentNode != null)
				{
					xmlNodeType = parentNode.NodeType;
				}
				if (xmlNodeType == XmlNodeType.Document)
				{
					return DocumentXmlWriter.State.Prolog;
				}
				if (xmlNodeType == XmlNodeType.DocumentFragment)
				{
					return DocumentXmlWriter.State.Fragment;
				}
				break;
			}
			case DocumentXmlWriterType.PrependChild:
			case DocumentXmlWriterType.AppendChild:
				xmlNodeType = this._start.NodeType;
				if (xmlNodeType == XmlNodeType.Document)
				{
					return DocumentXmlWriter.State.Prolog;
				}
				if (xmlNodeType == XmlNodeType.DocumentFragment)
				{
					return DocumentXmlWriter.State.Fragment;
				}
				break;
			case DocumentXmlWriterType.AppendAttribute:
				return DocumentXmlWriter.State.Attribute;
			}
			return DocumentXmlWriter.State.Content;
		}

		// Token: 0x06001828 RID: 6184 RVA: 0x000E515F File Offset: 0x000E3D5F
		private void VerifyState(DocumentXmlWriter.Method method)
		{
			this._state = DocumentXmlWriter.s_changeState[(int)(method * DocumentXmlWriter.Method.WriteEndElement + (int)this._state)];
			if (this._state == DocumentXmlWriter.State.Error)
			{
				throw new InvalidOperationException(SR.Xml_ClosedOrError);
			}
		}

		// Token: 0x04000D08 RID: 3336
		private readonly DocumentXmlWriterType _type;

		// Token: 0x04000D09 RID: 3337
		private readonly XmlNode _start;

		// Token: 0x04000D0A RID: 3338
		private readonly XmlDocument _document;

		// Token: 0x04000D0B RID: 3339
		private XmlNamespaceManager _namespaceManager;

		// Token: 0x04000D0C RID: 3340
		private DocumentXmlWriter.State _state;

		// Token: 0x04000D0D RID: 3341
		private XmlNode _write;

		// Token: 0x04000D0E RID: 3342
		private readonly List<XmlNode> _fragment;

		// Token: 0x04000D0F RID: 3343
		private readonly XmlWriterSettings _settings;

		// Token: 0x04000D10 RID: 3344
		private DocumentXPathNavigator _navigator;

		// Token: 0x04000D11 RID: 3345
		private XmlNode _end;

		// Token: 0x04000D12 RID: 3346
		private static readonly DocumentXmlWriter.State[] s_changeState = new DocumentXmlWriter.State[]
		{
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Prolog,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Prolog,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Prolog,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Prolog,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Prolog,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Content
		};

		// Token: 0x0200023E RID: 574
		private enum State
		{
			// Token: 0x04000D14 RID: 3348
			Error,
			// Token: 0x04000D15 RID: 3349
			Attribute,
			// Token: 0x04000D16 RID: 3350
			Prolog,
			// Token: 0x04000D17 RID: 3351
			Fragment,
			// Token: 0x04000D18 RID: 3352
			Content,
			// Token: 0x04000D19 RID: 3353
			Last
		}

		// Token: 0x0200023F RID: 575
		private enum Method
		{
			// Token: 0x04000D1B RID: 3355
			WriteXmlDeclaration,
			// Token: 0x04000D1C RID: 3356
			WriteStartDocument,
			// Token: 0x04000D1D RID: 3357
			WriteEndDocument,
			// Token: 0x04000D1E RID: 3358
			WriteDocType,
			// Token: 0x04000D1F RID: 3359
			WriteStartElement,
			// Token: 0x04000D20 RID: 3360
			WriteEndElement,
			// Token: 0x04000D21 RID: 3361
			WriteFullEndElement,
			// Token: 0x04000D22 RID: 3362
			WriteStartAttribute,
			// Token: 0x04000D23 RID: 3363
			WriteEndAttribute,
			// Token: 0x04000D24 RID: 3364
			WriteStartNamespaceDeclaration,
			// Token: 0x04000D25 RID: 3365
			WriteEndNamespaceDeclaration,
			// Token: 0x04000D26 RID: 3366
			WriteCData,
			// Token: 0x04000D27 RID: 3367
			WriteComment,
			// Token: 0x04000D28 RID: 3368
			WriteProcessingInstruction,
			// Token: 0x04000D29 RID: 3369
			WriteEntityRef,
			// Token: 0x04000D2A RID: 3370
			WriteWhitespace,
			// Token: 0x04000D2B RID: 3371
			WriteString
		}
	}
}
