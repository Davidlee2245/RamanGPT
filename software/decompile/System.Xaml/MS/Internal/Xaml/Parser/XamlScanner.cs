using System;
using System.Collections.Generic;
using System.Xaml;
using System.Xaml.MS.Impl;
using System.Xaml.Schema;
using System.Xml;
using MS.Internal.Xaml.Context;

namespace MS.Internal.Xaml.Parser
{
	// Token: 0x020000D2 RID: 210
	internal class XamlScanner
	{
		// Token: 0x06000924 RID: 2340 RVA: 0x00039204 File Offset: 0x00038004
		internal XamlScanner(XamlParserContext context, XmlReader xmlReader, XamlXmlReaderSettings settings)
		{
			this._xmlReader = xmlReader;
			this._xmlLineInfo = (settings.ProvideLineInfo ? (xmlReader as IXmlLineInfo) : null);
			this._parserContext = context;
			this._scannerStack = new XamlScannerStack();
			this._readNodesQueue = new Queue<XamlScannerNode>();
			this._settings = settings;
			if (settings.XmlSpacePreserve)
			{
				this._scannerStack.CurrentXmlSpacePreserve = true;
			}
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x0003926D File Offset: 0x0003806D
		public void Read()
		{
			this.LoadQueue();
			this._currentNode = this._readNodesQueue.Dequeue();
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000926 RID: 2342 RVA: 0x00039286 File Offset: 0x00038086
		public ScannerNodeType PeekNodeType
		{
			get
			{
				this.LoadQueue();
				return this._readNodesQueue.Peek().NodeType;
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000927 RID: 2343 RVA: 0x0003929E File Offset: 0x0003809E
		public XamlType PeekType
		{
			get
			{
				this.LoadQueue();
				return this._readNodesQueue.Peek().Type;
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000928 RID: 2344 RVA: 0x000392B6 File Offset: 0x000380B6
		public ScannerNodeType NodeType
		{
			get
			{
				return this._currentNode.NodeType;
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000929 RID: 2345 RVA: 0x000392C3 File Offset: 0x000380C3
		public XamlType Type
		{
			get
			{
				return this._currentNode.Type;
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x0600092A RID: 2346 RVA: 0x000392D0 File Offset: 0x000380D0
		public XamlMember PropertyAttribute
		{
			get
			{
				return this._currentNode.PropertyAttribute;
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x0600092B RID: 2347 RVA: 0x000392DD File Offset: 0x000380DD
		public XamlText PropertyAttributeText
		{
			get
			{
				return this._currentNode.PropertyAttributeText;
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x0600092C RID: 2348 RVA: 0x000392EA File Offset: 0x000380EA
		public bool IsCtorForcingMember
		{
			get
			{
				return this._currentNode.IsCtorForcingMember;
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x0600092D RID: 2349 RVA: 0x000392F7 File Offset: 0x000380F7
		public XamlMember PropertyElement
		{
			get
			{
				return this._currentNode.PropertyElement;
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x0600092E RID: 2350 RVA: 0x00039304 File Offset: 0x00038104
		public XamlText TextContent
		{
			get
			{
				return this._currentNode.TextContent;
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x0600092F RID: 2351 RVA: 0x00039311 File Offset: 0x00038111
		public bool IsXDataText
		{
			get
			{
				return this._currentNode.IsXDataText;
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000930 RID: 2352 RVA: 0x0003931E File Offset: 0x0003811E
		public bool HasKeyAttribute
		{
			get
			{
				return this._hasKeyAttribute;
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000931 RID: 2353 RVA: 0x00039326 File Offset: 0x00038126
		public string Prefix
		{
			get
			{
				return this._currentNode.Prefix;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000932 RID: 2354 RVA: 0x00039333 File Offset: 0x00038133
		public string Namespace
		{
			get
			{
				return this._currentNode.TypeNamespace;
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000933 RID: 2355 RVA: 0x00039340 File Offset: 0x00038140
		public int LineNumber
		{
			get
			{
				return this._currentNode.LineNumber;
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000934 RID: 2356 RVA: 0x0003934D File Offset: 0x0003814D
		public int LinePosition
		{
			get
			{
				return this._currentNode.LinePosition;
			}
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x0003935A File Offset: 0x0003815A
		private void LoadQueue()
		{
			if (this._readNodesQueue.Count == 0)
			{
				this.DoXmlRead();
			}
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x0003936F File Offset: 0x0003816F
		private void DoXmlRead()
		{
			while (this._readNodesQueue.Count == 0)
			{
				if (this._xmlReader.Read())
				{
					this.ProcessCurrentXmlNode();
				}
				else
				{
					this.ReadNone();
				}
			}
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x0003939C File Offset: 0x0003819C
		private void ProcessCurrentXmlNode()
		{
			XmlNodeType nodeType = this._xmlReader.NodeType;
			switch (nodeType)
			{
			case XmlNodeType.None:
				this.ReadNone();
				break;
			case XmlNodeType.Element:
				this.ReadElement();
				return;
			case XmlNodeType.Attribute:
				break;
			case XmlNodeType.Text:
			case XmlNodeType.CDATA:
				this.ReadText();
				return;
			default:
				if (nodeType - XmlNodeType.Whitespace <= 1)
				{
					this.ReadWhitespace();
					return;
				}
				if (nodeType != XmlNodeType.EndElement)
				{
					return;
				}
				this.ReadEndElement();
				return;
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000938 RID: 2360 RVA: 0x000393FE File Offset: 0x000381FE
		private XamlText AccumulatedText
		{
			get
			{
				if (this._accumulatedText == null)
				{
					this._accumulatedText = new XamlText(this._scannerStack.CurrentXmlSpacePreserve);
				}
				return this._accumulatedText;
			}
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x00039424 File Offset: 0x00038224
		private void ClearAccumulatedText()
		{
			this._accumulatedText = null;
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x0600093A RID: 2362 RVA: 0x0003942D File Offset: 0x0003822D
		private bool HaveAccumulatedText
		{
			get
			{
				return this._accumulatedText != null && !this._accumulatedText.IsEmpty;
			}
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x00039448 File Offset: 0x00038248
		private void ReadElement()
		{
			this.EnqueueAnyText();
			this._hasKeyAttribute = false;
			bool isEmptyElement = this._xmlReader.IsEmptyElement;
			string prefix = this._xmlReader.Prefix;
			string localName = this._xmlReader.LocalName;
			if (!XamlName.ContainsDot(localName))
			{
				XamlName name = new XamlQualifiedName(prefix, localName);
				this.ReadObjectElement(name, isEmptyElement);
				return;
			}
			XamlPropertyName name2 = XamlPropertyName.Parse(this._xmlReader.Name, this._xmlReader.NamespaceURI);
			if (this._scannerStack.CurrentType == null)
			{
				throw this.LineInfo(new XamlParseException(SR.Get("ParentlessPropertyElement", new object[]
				{
					this._xmlReader.Name
				})));
			}
			this.ReadPropertyElement(name2, this._scannerStack.CurrentType, this._scannerStack.CurrentTypeNamespace, isEmptyElement);
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x00039518 File Offset: 0x00038318
		private void ReadObjectElement(XamlName name, bool isEmptyTag)
		{
			this._typeArgumentAttribute = null;
			XamlScannerNode xamlScannerNode = new XamlScannerNode(this._xmlLineInfo);
			this.PreprocessAttributes();
			xamlScannerNode.Prefix = name.Prefix;
			xamlScannerNode.IsEmptyTag = isEmptyTag;
			string namespaceURI = this._xmlReader.NamespaceURI;
			if (namespaceURI == null)
			{
				this.ReadObjectElement_NoNamespace(name, xamlScannerNode);
			}
			else
			{
				xamlScannerNode.TypeNamespace = namespaceURI;
				XamlMember xamlDirective = this._parserContext.SchemaContext.GetXamlDirective(namespaceURI, name.Name);
				if (xamlDirective != null)
				{
					this.ReadObjectElement_DirectiveProperty(xamlDirective, xamlScannerNode);
				}
				else if (this.ReadObjectElement_Object(namespaceURI, name.Name, xamlScannerNode))
				{
					return;
				}
			}
			this._readNodesQueue.Enqueue(xamlScannerNode);
			while (this.HaveUnprocessedAttributes)
			{
				this.EnqueueAnotherAttribute(isEmptyTag);
			}
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x000395CC File Offset: 0x000383CC
		private void ReadObjectElement_NoNamespace(XamlName name, XamlScannerNode node)
		{
			XamlType type = this.CreateErrorXamlType(name, string.Empty);
			node.Type = type;
			this.PostprocessAttributes(node);
			if (!node.IsEmptyTag)
			{
				node.NodeType = ScannerNodeType.ELEMENT;
				this._scannerStack.Push(node.Type, node.TypeNamespace);
				return;
			}
			node.NodeType = ScannerNodeType.EMPTYELEMENT;
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x00039624 File Offset: 0x00038424
		private void ReadObjectElement_DirectiveProperty(XamlMember dirProperty, XamlScannerNode node)
		{
			node.PropertyElement = dirProperty;
			this.PostprocessAttributes(node);
			if (this._scannerStack.Depth > 0)
			{
				this._scannerStack.CurrentlyInContent = false;
			}
			if (!node.IsEmptyTag)
			{
				this._scannerStack.CurrentProperty = node.PropertyElement;
			}
			node.NodeType = ScannerNodeType.PROPERTYELEMENT;
			node.IsCtorForcingMember = false;
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x00039680 File Offset: 0x00038480
		private bool ReadObjectElement_Object(string xmlns, string name, XamlScannerNode node)
		{
			if (this.IsXDataElement(xmlns, name))
			{
				this.ReadInnerXDataSection();
				return true;
			}
			IList<XamlTypeName> list = null;
			if (this._typeArgumentAttribute != null)
			{
				string message;
				list = XamlTypeName.ParseListInternal(this._typeArgumentAttribute.Value, new Func<string, string>(this._parserContext.FindNamespaceByPrefix), out message);
				if (list == null)
				{
					throw new XamlParseException(this._typeArgumentAttribute.LineNumber, this._typeArgumentAttribute.LinePosition, message);
				}
			}
			XamlTypeName typeName = new XamlTypeName(xmlns, name, list);
			node.Type = this._parserContext.GetXamlType(typeName, true);
			this.PostprocessAttributes(node);
			if (this._scannerStack.Depth > 0)
			{
				this._scannerStack.CurrentlyInContent = true;
			}
			if (!node.IsEmptyTag)
			{
				node.NodeType = ScannerNodeType.ELEMENT;
				this._scannerStack.Push(node.Type, node.TypeNamespace);
			}
			else
			{
				node.NodeType = ScannerNodeType.EMPTYELEMENT;
			}
			return false;
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x0003975C File Offset: 0x0003855C
		private void ReadPropertyElement(XamlPropertyName name, XamlType tagType, string tagNamespace, bool isEmptyTag)
		{
			XamlScannerNode xamlScannerNode = new XamlScannerNode(this._xmlLineInfo);
			this.PreprocessAttributes();
			string namespaceURI = this._xmlReader.NamespaceURI;
			bool tagIsRoot = this._scannerStack.Depth == 1;
			XamlMember dottedProperty = this._parserContext.GetDottedProperty(tagType, tagNamespace, name, tagIsRoot);
			xamlScannerNode.Prefix = name.Prefix;
			xamlScannerNode.TypeNamespace = namespaceURI;
			xamlScannerNode.IsEmptyTag = isEmptyTag;
			this.PostprocessAttributes(xamlScannerNode);
			if (this._scannerStack.Depth > 0)
			{
				this._scannerStack.CurrentlyInContent = false;
			}
			xamlScannerNode.PropertyElement = dottedProperty;
			xamlScannerNode.IsCtorForcingMember = !dottedProperty.IsAttachable;
			if (!xamlScannerNode.IsEmptyTag)
			{
				this._scannerStack.CurrentProperty = xamlScannerNode.PropertyElement;
				xamlScannerNode.NodeType = ScannerNodeType.PROPERTYELEMENT;
			}
			else
			{
				xamlScannerNode.NodeType = ScannerNodeType.EMPTYPROPERTYELEMENT;
			}
			this._readNodesQueue.Enqueue(xamlScannerNode);
			while (this.HaveUnprocessedAttributes)
			{
				this.EnqueueAnotherAttribute(isEmptyTag);
			}
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x00039844 File Offset: 0x00038644
		private void ReadEndElement()
		{
			this.EnqueueAnyText();
			if (this._scannerStack.CurrentProperty != null)
			{
				this._scannerStack.CurrentProperty = null;
				this._scannerStack.CurrentlyInContent = false;
			}
			else
			{
				this._scannerStack.Pop();
			}
			XamlScannerNode xamlScannerNode = new XamlScannerNode(this._xmlLineInfo);
			xamlScannerNode.NodeType = ScannerNodeType.ENDTAG;
			this._readNodesQueue.Enqueue(xamlScannerNode);
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x000398B0 File Offset: 0x000386B0
		private void ReadText()
		{
			bool trimLeadingWhitespace = !this._scannerStack.CurrentlyInContent;
			this.AccumulatedText.Paste(this._xmlReader.Value, trimLeadingWhitespace, true);
			this._scannerStack.CurrentlyInContent = true;
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x000398F0 File Offset: 0x000386F0
		private void ReadWhitespace()
		{
			bool trimLeadingWhitespace = !this._scannerStack.CurrentlyInContent;
			this.AccumulatedText.Paste(this._xmlReader.Value, trimLeadingWhitespace, true);
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x00039924 File Offset: 0x00038724
		private void ReadNone()
		{
			XamlScannerNode xamlScannerNode = new XamlScannerNode(this._xmlLineInfo);
			xamlScannerNode.NodeType = ScannerNodeType.NONE;
			this._readNodesQueue.Enqueue(xamlScannerNode);
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x00039950 File Offset: 0x00038750
		private void ReadInnerXDataSection()
		{
			XamlScannerNode xamlScannerNode = new XamlScannerNode(this._xmlLineInfo);
			this._xmlReader.MoveToContent();
			string text = this._xmlReader.ReadInnerXml();
			text = text.Trim();
			xamlScannerNode.NodeType = ScannerNodeType.TEXT;
			xamlScannerNode.IsXDataText = true;
			XamlText xamlText = new XamlText(true);
			xamlText.Paste(text, false, true);
			xamlScannerNode.TextContent = xamlText;
			this._readNodesQueue.Enqueue(xamlScannerNode);
			this.ProcessCurrentXmlNode();
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x000399BF File Offset: 0x000387BF
		private XamlType CreateErrorXamlType(XamlName name, string xmlns)
		{
			return new XamlType(xmlns, name.Name, null, this._parserContext.SchemaContext);
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x000399DC File Offset: 0x000387DC
		private void PreprocessAttributes()
		{
			if (!this._xmlReader.MoveToFirstAttribute())
			{
				return;
			}
			List<XamlAttribute> list = new List<XamlAttribute>();
			string name;
			for (;;)
			{
				name = this._xmlReader.Name;
				string value = this._xmlReader.Value;
				XamlPropertyName xamlPropertyName = XamlPropertyName.Parse(name);
				if (xamlPropertyName == null)
				{
					break;
				}
				XamlAttribute xamlAttribute = new XamlAttribute(xamlPropertyName, value, this._xmlLineInfo);
				if (xamlAttribute.Kind == ScannerAttributeKind.Namespace)
				{
					this.EnqueuePrefixDefinition(xamlAttribute);
				}
				else
				{
					list.Add(xamlAttribute);
				}
				if (!this._xmlReader.MoveToNextAttribute())
				{
					goto Block_4;
				}
			}
			throw new XamlParseException(SR.Get("InvalidXamlMemberName", new object[]
			{
				name
			}));
			Block_4:
			this.PreprocessForTypeArguments(list);
			if (list.Count > 0)
			{
				this._attributes = list;
			}
			this._xmlReader.MoveToElement();
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x00039A9C File Offset: 0x0003889C
		private void PreprocessForTypeArguments(List<XamlAttribute> attrList)
		{
			int num = -1;
			for (int i = 0; i < attrList.Count; i++)
			{
				XamlAttribute xamlAttribute = attrList[i];
				if (KS.Eq(xamlAttribute.Name.Name, XamlLanguage.TypeArguments.Name))
				{
					string xamlNS = this._parserContext.FindNamespaceByPrefix(xamlAttribute.Name.Prefix);
					if (this._parserContext.ResolveDirectiveProperty(xamlNS, xamlAttribute.Name.Name) != null)
					{
						num = i;
						this._typeArgumentAttribute = xamlAttribute;
						break;
					}
				}
			}
			if (num >= 0)
			{
				attrList.RemoveAt(num);
			}
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x00039B2C File Offset: 0x0003892C
		private void PostprocessAttributes(XamlScannerNode node)
		{
			if (this._attributes == null)
			{
				return;
			}
			this._nextAttribute = 0;
			if (node.Type == null)
			{
				if (this._settings.IgnoreUidsOnPropertyElements)
				{
					this.StripUidProperty();
				}
				return;
			}
			bool tagIsRoot = this._scannerStack.Depth == 0;
			foreach (XamlAttribute xamlAttribute in this._attributes)
			{
				xamlAttribute.Initialize(this._parserContext, node.Type, node.TypeNamespace, tagIsRoot);
			}
			List<XamlAttribute> list = null;
			List<XamlAttribute> list2 = null;
			List<XamlAttribute> list3 = null;
			XamlAttribute xamlAttribute2 = null;
			foreach (XamlAttribute xamlAttribute3 in this._attributes)
			{
				switch (xamlAttribute3.Kind)
				{
				case ScannerAttributeKind.CtorDirective:
					if (list == null)
					{
						list = new List<XamlAttribute>();
					}
					list.Add(xamlAttribute3);
					break;
				case ScannerAttributeKind.Name:
					xamlAttribute2 = xamlAttribute3;
					break;
				case ScannerAttributeKind.Directive:
				case ScannerAttributeKind.XmlSpace:
					if (xamlAttribute3.Property == XamlLanguage.Key)
					{
						this._hasKeyAttribute = true;
					}
					if (list2 == null)
					{
						list2 = new List<XamlAttribute>();
					}
					list2.Add(xamlAttribute3);
					break;
				default:
					if (list3 == null)
					{
						list3 = new List<XamlAttribute>();
					}
					list3.Add(xamlAttribute3);
					break;
				}
			}
			this._attributes = new List<XamlAttribute>();
			if (list != null)
			{
				this._attributes.AddRange(list);
			}
			if (list2 != null)
			{
				this._attributes.AddRange(list2);
			}
			if (xamlAttribute2 != null)
			{
				this._attributes.Add(xamlAttribute2);
			}
			if (list3 != null)
			{
				this._attributes.AddRange(list3);
			}
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x00039CE4 File Offset: 0x00038AE4
		private void StripUidProperty()
		{
			for (int i = this._attributes.Count - 1; i >= 0; i--)
			{
				if (KS.Eq(this._attributes[i].Name.ScopedName, XamlLanguage.Uid.Name))
				{
					this._attributes.RemoveAt(i);
				}
			}
			if (this._attributes.Count == 0)
			{
				this._attributes = null;
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x0600094B RID: 2379 RVA: 0x00039D50 File Offset: 0x00038B50
		private bool HaveUnprocessedAttributes
		{
			get
			{
				return this._attributes != null;
			}
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x00039D5C File Offset: 0x00038B5C
		private void EnqueueAnotherAttribute(bool isEmptyTag)
		{
			List<XamlAttribute> attributes = this._attributes;
			int nextAttribute = this._nextAttribute;
			this._nextAttribute = nextAttribute + 1;
			XamlAttribute xamlAttribute = attributes[nextAttribute];
			XamlScannerNode xamlScannerNode = new XamlScannerNode(xamlAttribute);
			switch (xamlAttribute.Kind)
			{
			case ScannerAttributeKind.CtorDirective:
			case ScannerAttributeKind.Name:
			case ScannerAttributeKind.Directive:
				xamlScannerNode.NodeType = ScannerNodeType.DIRECTIVE;
				break;
			case ScannerAttributeKind.XmlSpace:
				if (!isEmptyTag)
				{
					if (KS.Eq(xamlAttribute.Value, "preserve"))
					{
						this._scannerStack.CurrentXmlSpacePreserve = true;
					}
					else
					{
						this._scannerStack.CurrentXmlSpacePreserve = false;
					}
				}
				xamlScannerNode.NodeType = ScannerNodeType.DIRECTIVE;
				break;
			case ScannerAttributeKind.Event:
			case ScannerAttributeKind.Property:
				xamlScannerNode.IsCtorForcingMember = true;
				xamlScannerNode.NodeType = ScannerNodeType.ATTRIBUTE;
				break;
			case ScannerAttributeKind.AttachableProperty:
				xamlScannerNode.NodeType = ScannerNodeType.ATTRIBUTE;
				break;
			case ScannerAttributeKind.Unknown:
			{
				XamlMember property = xamlAttribute.Property;
				xamlScannerNode.IsCtorForcingMember = (!property.IsAttachable && !property.IsDirective);
				xamlScannerNode.NodeType = ScannerNodeType.ATTRIBUTE;
				break;
			}
			default:
				throw new XamlInternalException(SR.Get("AttributeUnhandledKind"));
			}
			XamlMember property2 = xamlAttribute.Property;
			bool convertCRLFtoLF = !(property2 != null) || !(property2.Name == "UnicodeString") || !(property2.DeclaringType.Name == "Glyphs");
			xamlScannerNode.PropertyAttribute = property2;
			XamlText xamlText = new XamlText(true);
			xamlText.Paste(xamlAttribute.Value, false, convertCRLFtoLF);
			xamlScannerNode.PropertyAttributeText = xamlText;
			xamlScannerNode.Prefix = xamlAttribute.Name.Prefix;
			this._readNodesQueue.Enqueue(xamlScannerNode);
			if (this._nextAttribute >= this._attributes.Count)
			{
				this._attributes = null;
				this._nextAttribute = -1;
			}
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x00039F02 File Offset: 0x00038D02
		private void EnqueueAnyText()
		{
			if (this.HaveAccumulatedText)
			{
				this.EnqueueTextNode();
			}
			this.ClearAccumulatedText();
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x00039F18 File Offset: 0x00038D18
		private void EnqueueTextNode()
		{
			if (this._scannerStack.Depth != 0 || !this.AccumulatedText.IsWhiteSpaceOnly)
			{
				XamlScannerNode xamlScannerNode = new XamlScannerNode(this._xmlLineInfo);
				xamlScannerNode.NodeType = ScannerNodeType.TEXT;
				xamlScannerNode.TextContent = this.AccumulatedText;
				this._readNodesQueue.Enqueue(xamlScannerNode);
			}
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x00039F6C File Offset: 0x00038D6C
		private void EnqueuePrefixDefinition(XamlAttribute attr)
		{
			string xmlNsPrefixDefined = attr.XmlNsPrefixDefined;
			string xmlNsUriDefined = attr.XmlNsUriDefined;
			this._parserContext.AddNamespacePrefix(xmlNsPrefixDefined, xmlNsUriDefined);
			XamlScannerNode xamlScannerNode = new XamlScannerNode(attr);
			xamlScannerNode.NodeType = ScannerNodeType.PREFIXDEFINITION;
			xamlScannerNode.Prefix = xmlNsPrefixDefined;
			xamlScannerNode.TypeNamespace = xmlNsUriDefined;
			this._readNodesQueue.Enqueue(xamlScannerNode);
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x00039FBC File Offset: 0x00038DBC
		private bool IsXDataElement(string xmlns, string name)
		{
			return XamlLanguage.XamlNamespaces.Contains(xmlns) && KS.Eq(XamlLanguage.XData.Name, name);
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x00039FDD File Offset: 0x00038DDD
		private XamlException LineInfo(XamlException e)
		{
			if (this._xmlLineInfo != null)
			{
				e.SetLineInfo(this._xmlLineInfo.LineNumber, this._xmlLineInfo.LinePosition);
			}
			return e;
		}

		// Token: 0x04000470 RID: 1136
		private XmlReader _xmlReader;

		// Token: 0x04000471 RID: 1137
		private IXmlLineInfo _xmlLineInfo;

		// Token: 0x04000472 RID: 1138
		private XamlScannerStack _scannerStack;

		// Token: 0x04000473 RID: 1139
		private XamlParserContext _parserContext;

		// Token: 0x04000474 RID: 1140
		private XamlText _accumulatedText;

		// Token: 0x04000475 RID: 1141
		private List<XamlAttribute> _attributes;

		// Token: 0x04000476 RID: 1142
		private int _nextAttribute;

		// Token: 0x04000477 RID: 1143
		private XamlScannerNode _currentNode;

		// Token: 0x04000478 RID: 1144
		private Queue<XamlScannerNode> _readNodesQueue;

		// Token: 0x04000479 RID: 1145
		private XamlXmlReaderSettings _settings;

		// Token: 0x0400047A RID: 1146
		private XamlAttribute _typeArgumentAttribute;

		// Token: 0x0400047B RID: 1147
		private bool _hasKeyAttribute;
	}
}
