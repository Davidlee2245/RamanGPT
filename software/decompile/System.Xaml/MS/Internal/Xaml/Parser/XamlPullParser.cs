using System;
using System.Collections.Generic;
using System.Xaml;
using System.Xaml.Schema;
using MS.Internal.Xaml.Context;

namespace MS.Internal.Xaml.Parser
{
	// Token: 0x020000CF RID: 207
	internal class XamlPullParser
	{
		// Token: 0x060008F9 RID: 2297 RVA: 0x000389D7 File Offset: 0x000377D7
		public XamlPullParser(XamlParserContext context, XamlScanner scanner, XamlXmlReaderSettings settings)
		{
			this._context = context;
			this._xamlScanner = scanner;
			this._settings = settings;
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x00038A09 File Offset: 0x00037809
		public IEnumerable<XamlNode> Parse()
		{
			this._xamlScanner.Read();
			if (this.ProvideLineInfo)
			{
				yield return this.Logic_LineInfo();
			}
			for (ScannerNodeType nodeType = this._xamlScanner.NodeType; nodeType == ScannerNodeType.PREFIXDEFINITION; nodeType = this._xamlScanner.NodeType)
			{
				yield return this.Logic_PrefixDefinition();
				this._xamlScanner.Read();
				if (this.ProvideLineInfo)
				{
					yield return this.Logic_LineInfo();
				}
			}
			foreach (XamlNode xamlNode in this.P_Element())
			{
				yield return xamlNode;
			}
			IEnumerator<XamlNode> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x00038A19 File Offset: 0x00037819
		public IEnumerable<XamlNode> P_Element()
		{
			ScannerNodeType nodeType = this._xamlScanner.NodeType;
			if (nodeType != ScannerNodeType.ELEMENT)
			{
				if (nodeType != ScannerNodeType.EMPTYELEMENT)
				{
					throw new XamlUnexpectedParseException(this._xamlScanner, nodeType, "Element ::= . EmptyElement | ( StartElement ElementBody ).");
				}
				foreach (XamlNode xamlNode in this.P_EmptyElement())
				{
					yield return xamlNode;
				}
				IEnumerator<XamlNode> enumerator = null;
			}
			else
			{
				foreach (XamlNode xamlNode2 in this.P_StartElement())
				{
					yield return xamlNode2;
				}
				IEnumerator<XamlNode> enumerator = null;
				foreach (XamlNode xamlNode3 in this.P_ElementBody())
				{
					yield return xamlNode3;
				}
				enumerator = null;
			}
			yield break;
			yield break;
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x00038A29 File Offset: 0x00037829
		public IEnumerable<XamlNode> P_EmptyElement()
		{
			if (this._xamlScanner.NodeType != ScannerNodeType.EMPTYELEMENT)
			{
				throw new XamlUnexpectedParseException(this._xamlScanner, this._xamlScanner.NodeType, "EmptyElement ::= . EMPTYELEMENT DIRECTIVE* ATTRIBUTE*.");
			}
			yield return this.Logic_StartObject(this._xamlScanner.Type, this._xamlScanner.Namespace);
			this._xamlScanner.Read();
			if (this.ProvideLineInfo)
			{
				yield return this.Logic_LineInfo();
			}
			while (this._xamlScanner.NodeType == ScannerNodeType.DIRECTIVE)
			{
				foreach (XamlNode xamlNode in this.LogicStream_Attribute())
				{
					yield return xamlNode;
				}
				IEnumerator<XamlNode> enumerator = null;
				this._xamlScanner.Read();
				if (this.ProvideLineInfo)
				{
					yield return this.Logic_LineInfo();
				}
			}
			while (this._xamlScanner.NodeType == ScannerNodeType.ATTRIBUTE)
			{
				foreach (XamlNode xamlNode2 in this.LogicStream_Attribute())
				{
					yield return xamlNode2;
				}
				IEnumerator<XamlNode> enumerator = null;
				this._xamlScanner.Read();
				if (this.ProvideLineInfo)
				{
					yield return this.Logic_LineInfo();
				}
			}
			yield return this.Logic_EndOfAttributes();
			yield return this.Logic_EndObject();
			yield break;
			yield break;
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x00038A39 File Offset: 0x00037839
		public IEnumerable<XamlNode> P_StartElement()
		{
			if (this._xamlScanner.NodeType != ScannerNodeType.ELEMENT)
			{
				throw new XamlUnexpectedParseException(this._xamlScanner, this._xamlScanner.NodeType, "StartElement ::= . ELEMENT DIRECTIVE*.");
			}
			yield return this.Logic_StartObject(this._xamlScanner.Type, this._xamlScanner.Namespace);
			this._xamlScanner.Read();
			if (this.ProvideLineInfo)
			{
				yield return this.Logic_LineInfo();
			}
			while (this._xamlScanner.NodeType == ScannerNodeType.DIRECTIVE)
			{
				foreach (XamlNode xamlNode in this.LogicStream_Attribute())
				{
					yield return xamlNode;
				}
				IEnumerator<XamlNode> enumerator = null;
				this._xamlScanner.Read();
				if (this.ProvideLineInfo)
				{
					yield return this.Logic_LineInfo();
				}
			}
			yield break;
			yield break;
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x00038A49 File Offset: 0x00037849
		public IEnumerable<XamlNode> P_ElementBody()
		{
			while (this._xamlScanner.NodeType == ScannerNodeType.ATTRIBUTE)
			{
				foreach (XamlNode xamlNode in this.LogicStream_Attribute())
				{
					yield return xamlNode;
				}
				IEnumerator<XamlNode> enumerator = null;
				this._xamlScanner.Read();
				if (this.ProvideLineInfo)
				{
					yield return this.Logic_LineInfo();
				}
			}
			yield return this.Logic_EndOfAttributes();
			bool doneWithElementContent = false;
			bool hasContent = false;
			for (;;)
			{
				switch (this._xamlScanner.NodeType)
				{
				case ScannerNodeType.ELEMENT:
				case ScannerNodeType.EMPTYELEMENT:
				case ScannerNodeType.PREFIXDEFINITION:
				case ScannerNodeType.TEXT:
				{
					hasContent = true;
					ScannerNodeType nodeType;
					do
					{
						foreach (XamlNode xamlNode2 in this.P_ElementContent())
						{
							yield return xamlNode2;
						}
						IEnumerator<XamlNode> enumerator = null;
						nodeType = this._xamlScanner.NodeType;
					}
					while (nodeType == ScannerNodeType.PREFIXDEFINITION || nodeType == ScannerNodeType.ELEMENT || nodeType == ScannerNodeType.EMPTYELEMENT || nodeType == ScannerNodeType.TEXT);
					if (this._context.CurrentInItemsProperty || this._context.CurrentInInitProperty || this._context.CurrentInUnknownContent)
					{
						yield return this.Logic_EndMember();
						if (this._context.CurrentInCollectionFromMember)
						{
							yield return this.Logic_EndObject();
							yield return this.Logic_EndMember();
							this._context.CurrentInCollectionFromMember = false;
							if (this._context.CurrentInImplicitArray)
							{
								this._context.CurrentInImplicitArray = false;
								yield return this.Logic_EndObject();
								yield return this.Logic_EndMember();
							}
						}
					}
					break;
				}
				case ScannerNodeType.ATTRIBUTE:
				case ScannerNodeType.DIRECTIVE:
					goto IL_439;
				case ScannerNodeType.PROPERTYELEMENT:
				case ScannerNodeType.EMPTYPROPERTYELEMENT:
				{
					hasContent = true;
					foreach (XamlNode xamlNode3 in this.P_PropertyElement())
					{
						yield return xamlNode3;
					}
					IEnumerator<XamlNode> enumerator = null;
					break;
				}
				case ScannerNodeType.ENDTAG:
				{
					XamlType currentType = this._context.CurrentType;
					bool flag = currentType.TypeConverter != null;
					bool flag2 = currentType.IsConstructible && !currentType.ConstructionRequiresArguments;
					if (!hasContent && flag && !flag2)
					{
						yield return this.Logic_StartInitProperty(currentType);
						yield return new XamlNode(XamlNodeType.Value, string.Empty);
						yield return this.Logic_EndMember();
					}
					doneWithElementContent = true;
					break;
				}
				default:
					goto IL_439;
				}
				IL_440:
				if (doneWithElementContent)
				{
					break;
				}
				continue;
				IL_439:
				doneWithElementContent = true;
				goto IL_440;
			}
			if (this._xamlScanner.NodeType != ScannerNodeType.ENDTAG)
			{
				throw new XamlUnexpectedParseException(this._xamlScanner, this._xamlScanner.NodeType, "ElementBody ::= ATTRIBUTE* ( PropertyElement | Content )* . ENDTAG.");
			}
			yield return this.Logic_EndObject();
			this._xamlScanner.Read();
			if (this.ProvideLineInfo)
			{
				yield return this.Logic_LineInfo();
			}
			yield break;
			yield break;
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x00038A59 File Offset: 0x00037859
		public IEnumerable<XamlNode> P_PropertyElement()
		{
			ScannerNodeType nodeType = this._xamlScanner.NodeType;
			if (nodeType != ScannerNodeType.PROPERTYELEMENT)
			{
				if (nodeType != ScannerNodeType.EMPTYPROPERTYELEMENT)
				{
					throw new XamlUnexpectedParseException(this._xamlScanner, nodeType, "PropertyElement ::= EmptyPropertyElement | NonemptyPropertyElement");
				}
				foreach (XamlNode xamlNode in this.P_EmptyPropertyElement())
				{
					yield return xamlNode;
				}
				IEnumerator<XamlNode> enumerator = null;
			}
			else
			{
				foreach (XamlNode xamlNode2 in this.P_NonemptyPropertyElement())
				{
					yield return xamlNode2;
				}
				IEnumerator<XamlNode> enumerator = null;
			}
			yield break;
			yield break;
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x00038A69 File Offset: 0x00037869
		public IEnumerable<XamlNode> P_EmptyPropertyElement()
		{
			if (this._xamlScanner.NodeType != ScannerNodeType.EMPTYPROPERTYELEMENT)
			{
				throw new XamlUnexpectedParseException(this._xamlScanner, this._xamlScanner.NodeType, "EmptyPropertyElement ::= EMPTYPROPERTYELEMENT.");
			}
			yield return this.Logic_StartMember(this._xamlScanner.PropertyElement);
			yield return this.Logic_EndMember();
			this._xamlScanner.Read();
			if (this.ProvideLineInfo)
			{
				yield return this.Logic_LineInfo();
			}
			yield break;
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x00038A79 File Offset: 0x00037879
		public IEnumerable<XamlNode> P_NonemptyPropertyElement()
		{
			if (this._xamlScanner.NodeType != ScannerNodeType.PROPERTYELEMENT)
			{
				throw new XamlUnexpectedParseException(this._xamlScanner, this._xamlScanner.NodeType, "NonemptyPropertyElement ::= . PROPERTYELEMENT Content? ENDTAG.");
			}
			yield return this.Logic_StartMember(this._xamlScanner.PropertyElement);
			this._xamlScanner.Read();
			if (this.ProvideLineInfo)
			{
				yield return this.Logic_LineInfo();
			}
			bool doingPropertyContent = true;
			do
			{
				ScannerNodeType nodeType = this._xamlScanner.NodeType;
				if (nodeType - ScannerNodeType.ELEMENT <= 1 || nodeType == ScannerNodeType.PREFIXDEFINITION || nodeType == ScannerNodeType.TEXT)
				{
					do
					{
						foreach (XamlNode xamlNode in this.P_PropertyContent())
						{
							yield return xamlNode;
						}
						IEnumerator<XamlNode> enumerator = null;
						nodeType = this._xamlScanner.NodeType;
					}
					while (nodeType == ScannerNodeType.PREFIXDEFINITION || nodeType == ScannerNodeType.ELEMENT || nodeType == ScannerNodeType.EMPTYELEMENT || nodeType == ScannerNodeType.TEXT);
					if (this._context.CurrentInItemsProperty || this._context.CurrentInInitProperty)
					{
						yield return this.Logic_EndMember();
						if (this._context.CurrentInCollectionFromMember)
						{
							yield return this.Logic_EndObject();
							this._context.CurrentInCollectionFromMember = false;
							if (this._context.CurrentInImplicitArray)
							{
								this._context.CurrentInImplicitArray = false;
								yield return this.Logic_EndMember();
								yield return this.Logic_EndObject();
							}
						}
					}
				}
				else
				{
					doingPropertyContent = false;
				}
			}
			while (doingPropertyContent);
			if (this._xamlScanner.NodeType != ScannerNodeType.ENDTAG)
			{
				throw new XamlUnexpectedParseException(this._xamlScanner, this._xamlScanner.NodeType, "NonemptyPropertyElement ::= . PROPERTYELEMENT Content? ENDTAG.");
			}
			yield return this.Logic_EndMember();
			this._xamlScanner.Read();
			if (this.ProvideLineInfo)
			{
				yield return this.Logic_LineInfo();
			}
			yield break;
			yield break;
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x00038A89 File Offset: 0x00037889
		public IEnumerable<XamlNode> P_ElementContent()
		{
			XamlType currentType = this._context.CurrentType;
			List<XamlNode> savedPrefixDefinitions = null;
			ScannerNodeType nodeType = this._xamlScanner.NodeType;
			ScannerNodeType scannerNodeType = nodeType;
			if (scannerNodeType - ScannerNodeType.ELEMENT <= 1 || scannerNodeType == ScannerNodeType.PREFIXDEFINITION || scannerNodeType == ScannerNodeType.TEXT)
			{
				if (nodeType == ScannerNodeType.TEXT)
				{
					XamlText textContent = this._xamlScanner.TextContent;
					if (this.Logic_IsDiscardableWhitespace(textContent))
					{
						this._xamlScanner.Read();
						if (this.ProvideLineInfo)
						{
							yield return this.Logic_LineInfo();
							goto IL_66E;
						}
						goto IL_66E;
					}
				}
				while (nodeType == ScannerNodeType.PREFIXDEFINITION)
				{
					if (savedPrefixDefinitions == null)
					{
						savedPrefixDefinitions = new List<XamlNode>();
					}
					if (this.ProvideLineInfo)
					{
						savedPrefixDefinitions.Add(this.Logic_LineInfo());
					}
					savedPrefixDefinitions.Add(this.Logic_PrefixDefinition());
					this._xamlScanner.Read();
					if (this.ProvideLineInfo)
					{
						yield return this.Logic_LineInfo();
					}
					nodeType = this._xamlScanner.NodeType;
				}
				bool isTextInitialization = false;
				if (!this._context.CurrentInItemsProperty && !this._context.CurrentInUnknownContent)
				{
					bool isContentProperty = false;
					if (nodeType == ScannerNodeType.TEXT)
					{
						if (currentType.ContentProperty != null && XamlPullParser.CanAcceptString(currentType.ContentProperty))
						{
							isContentProperty = true;
						}
						else if (!this._context.CurrentForcedToUseConstructor && !this._xamlScanner.TextContent.IsEmpty && currentType.TypeConverter != null)
						{
							isTextInitialization = true;
						}
					}
					if (!isTextInitialization && !isContentProperty)
					{
						if (currentType.IsCollection || currentType.IsDictionary)
						{
							yield return this.Logic_StartItemsProperty(currentType);
						}
						else
						{
							isContentProperty = true;
						}
					}
					if (isContentProperty && !this._context.CurrentInUnknownContent)
					{
						XamlMember xamlMember = currentType.ContentProperty;
						if (xamlMember != null && !this._context.IsVisible(xamlMember, this._context.CurrentTypeIsRoot ? this._context.CurrentType : null))
						{
							xamlMember = new XamlMember(xamlMember.Name, currentType, false);
						}
						yield return this.Logic_StartContentProperty(xamlMember);
						foreach (XamlNode xamlNode in this.LogicStream_CheckForStartGetCollectionFromMember())
						{
							yield return xamlNode;
						}
						IEnumerator<XamlNode> enumerator = null;
					}
				}
				if (savedPrefixDefinitions != null)
				{
					int num;
					for (int i = 0; i < savedPrefixDefinitions.Count; i = num + 1)
					{
						yield return savedPrefixDefinitions[i];
						num = i;
					}
					if (this.ProvideLineInfo)
					{
						yield return this.Logic_LineInfo();
					}
				}
				if (nodeType == ScannerNodeType.TEXT)
				{
					XamlText textContent2 = this._xamlScanner.TextContent;
					string trimmed = this.Logic_ApplyFinalTextTrimming(textContent2);
					bool isContentProperty = this._xamlScanner.IsXDataText;
					this._xamlScanner.Read();
					if (this.ProvideLineInfo)
					{
						yield return this.Logic_LineInfo();
					}
					if (string.IsNullOrEmpty(trimmed))
					{
						goto IL_66E;
					}
					if (isTextInitialization)
					{
						yield return this.Logic_StartInitProperty(currentType);
					}
					if (isContentProperty)
					{
						yield return this.Logic_StartObject(XamlLanguage.XData, null);
						XamlMember xDataTextProperty = XamlLanguage.XData.GetMember("Text");
						yield return this.Logic_EndOfAttributes();
						yield return this.Logic_StartMember(xDataTextProperty);
						xDataTextProperty = null;
					}
					yield return new XamlNode(XamlNodeType.Value, trimmed);
					if (isContentProperty)
					{
						yield return this.Logic_EndMember();
						yield return this.Logic_EndObject();
					}
					trimmed = null;
				}
				else
				{
					foreach (XamlNode xamlNode2 in this.P_Element())
					{
						yield return xamlNode2;
					}
					IEnumerator<XamlNode> enumerator = null;
				}
				if (!this._context.CurrentInItemsProperty && !this._context.CurrentInUnknownContent)
				{
					yield return this.Logic_EndMember();
				}
			}
			IL_66E:
			yield break;
			yield break;
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x00038A99 File Offset: 0x00037899
		public IEnumerable<XamlNode> P_PropertyContent()
		{
			ScannerNodeType nodeType = this._xamlScanner.NodeType;
			List<XamlNode> _savedPrefixDefinitions = null;
			string trimmed = string.Empty;
			bool isTextXML = false;
			ScannerNodeType scannerNodeType = nodeType;
			if (scannerNodeType - ScannerNodeType.ELEMENT <= 1 || scannerNodeType == ScannerNodeType.PREFIXDEFINITION || scannerNodeType == ScannerNodeType.TEXT)
			{
				if (nodeType == ScannerNodeType.TEXT)
				{
					XamlText textContent = this._xamlScanner.TextContent;
					if (this.Logic_IsDiscardableWhitespace(textContent))
					{
						trimmed = string.Empty;
					}
					else
					{
						trimmed = this.Logic_ApplyFinalTextTrimming(textContent);
					}
					isTextXML = this._xamlScanner.IsXDataText;
					this._xamlScanner.Read();
					if (this.ProvideLineInfo)
					{
						yield return this.Logic_LineInfo();
					}
					if (string.IsNullOrEmpty(trimmed))
					{
						goto IL_456;
					}
				}
				while (nodeType == ScannerNodeType.PREFIXDEFINITION)
				{
					if (_savedPrefixDefinitions == null)
					{
						_savedPrefixDefinitions = new List<XamlNode>();
					}
					_savedPrefixDefinitions.Add(this.Logic_PrefixDefinition());
					if (this.ProvideLineInfo)
					{
						_savedPrefixDefinitions.Add(this.Logic_LineInfo());
					}
					this._xamlScanner.Read();
					if (this.ProvideLineInfo)
					{
						yield return this.Logic_LineInfo();
					}
					nodeType = this._xamlScanner.NodeType;
				}
				if (nodeType == ScannerNodeType.TEXT && this._context.CurrentMember.TypeConverter != null)
				{
					yield return new XamlNode(XamlNodeType.Value, trimmed);
				}
				else
				{
					if (!this._context.CurrentInCollectionFromMember)
					{
						foreach (XamlNode xamlNode in this.LogicStream_CheckForStartGetCollectionFromMember())
						{
							yield return xamlNode;
						}
						IEnumerator<XamlNode> enumerator = null;
					}
					if (nodeType == ScannerNodeType.TEXT)
					{
						if (isTextXML)
						{
							yield return this.Logic_StartObject(XamlLanguage.XData, null);
							XamlMember xDataTextProperty = XamlLanguage.XData.GetMember("Text");
							yield return this.Logic_EndOfAttributes();
							yield return this.Logic_StartMember(xDataTextProperty);
							xDataTextProperty = null;
						}
						yield return new XamlNode(XamlNodeType.Value, trimmed);
						if (isTextXML)
						{
							yield return this.Logic_EndMember();
							yield return this.Logic_EndObject();
						}
					}
					else
					{
						if (_savedPrefixDefinitions != null)
						{
							int num;
							for (int i = 0; i < _savedPrefixDefinitions.Count; i = num + 1)
							{
								yield return _savedPrefixDefinitions[i];
								num = i;
							}
						}
						foreach (XamlNode xamlNode2 in this.P_Element())
						{
							yield return xamlNode2;
						}
						IEnumerator<XamlNode> enumerator = null;
					}
				}
			}
			IL_456:
			yield break;
			yield break;
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000904 RID: 2308 RVA: 0x00038AA9 File Offset: 0x000378A9
		private int LineNumber
		{
			get
			{
				return this._xamlScanner.LineNumber;
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000905 RID: 2309 RVA: 0x00038AB6 File Offset: 0x000378B6
		private int LinePosition
		{
			get
			{
				return this._xamlScanner.LinePosition;
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000906 RID: 2310 RVA: 0x00038AC3 File Offset: 0x000378C3
		private bool ProvideLineInfo
		{
			get
			{
				return this._settings.ProvideLineInfo;
			}
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x00038AD0 File Offset: 0x000378D0
		private XamlNode Logic_LineInfo()
		{
			LineInfo lineInfo = new LineInfo(this.LineNumber, this.LinePosition);
			return new XamlNode(lineInfo);
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x00038AF8 File Offset: 0x000378F8
		private XamlNode Logic_PrefixDefinition()
		{
			string prefix = this._xamlScanner.Prefix;
			string @namespace = this._xamlScanner.Namespace;
			return new XamlNode(XamlNodeType.NamespaceDeclaration, new NamespaceDeclaration(@namespace, prefix));
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x00038B2A File Offset: 0x0003792A
		private XamlNode Logic_StartObject(XamlType xamlType, string xamlNamespace)
		{
			this._context.PushScope();
			this._context.CurrentType = xamlType;
			this._context.CurrentTypeNamespace = xamlNamespace;
			return new XamlNode(XamlNodeType.StartObject, xamlType);
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x00038B58 File Offset: 0x00037958
		private XamlNode Logic_EndObject()
		{
			XamlType currentType = this._context.CurrentType;
			this._context.PopScope();
			this._context.CurrentPreviousChildType = currentType;
			return new XamlNode(XamlNodeType.EndObject);
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x00038B8E File Offset: 0x0003798E
		private IEnumerable<XamlNode> LogicStream_Attribute()
		{
			XamlMember propertyAttribute = this._xamlScanner.PropertyAttribute;
			XamlText text = this._xamlScanner.PropertyAttributeText;
			if (this._xamlScanner.IsCtorForcingMember)
			{
				this._context.CurrentForcedToUseConstructor = true;
			}
			XamlNode xamlNode = new XamlNode(XamlNodeType.StartMember, propertyAttribute);
			yield return xamlNode;
			if (text.LooksLikeAMarkupExtension)
			{
				MePullParser mePullParser = new MePullParser(this._context);
				foreach (XamlNode xamlNode2 in mePullParser.Parse(text.Text, this.LineNumber, this.LinePosition))
				{
					yield return xamlNode2;
				}
				IEnumerator<XamlNode> enumerator = null;
			}
			else
			{
				XamlNode xamlNode3 = new XamlNode(XamlNodeType.Value, text.AttributeText);
				yield return xamlNode3;
			}
			yield return new XamlNode(XamlNodeType.EndMember);
			yield break;
			yield break;
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x00038B9E File Offset: 0x0003799E
		private XamlNode Logic_EndOfAttributes()
		{
			return new XamlNode(XamlNode.InternalNodeType.EndOfAttributes);
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x00038BA8 File Offset: 0x000379A8
		private XamlNode Logic_StartMember(XamlMember member)
		{
			this._context.CurrentMember = member;
			if (this._xamlScanner.IsCtorForcingMember)
			{
				this._context.CurrentForcedToUseConstructor = true;
			}
			XamlType type = member.Type;
			this._context.CurrentInContainerDirective = (member.IsDirective && type != null && (type.IsCollection || type.IsDictionary));
			return new XamlNode(XamlNodeType.StartMember, member);
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x00038C1B File Offset: 0x00037A1B
		private XamlNode Logic_EndMember()
		{
			this._context.CurrentMember = null;
			this._context.CurrentPreviousChildType = null;
			this._context.CurrentInContainerDirective = false;
			return new XamlNode(XamlNodeType.EndMember);
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x00038C47 File Offset: 0x00037A47
		private XamlNode Logic_StartContentProperty(XamlMember property)
		{
			if (property == null)
			{
				property = XamlLanguage.UnknownContent;
			}
			this._context.CurrentMember = property;
			return new XamlNode(XamlNodeType.StartMember, property);
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x00038C6C File Offset: 0x00037A6C
		private XamlNode Logic_StartInitProperty(XamlType ownerType)
		{
			XamlDirective initialization = XamlLanguage.Initialization;
			this._context.CurrentMember = initialization;
			return new XamlNode(XamlNodeType.StartMember, initialization);
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x00038C94 File Offset: 0x00037A94
		private string Logic_ApplyFinalTextTrimming(XamlText text)
		{
			ScannerNodeType peekNodeType = this._xamlScanner.PeekNodeType;
			string text2 = text.Text;
			if (!text.IsSpacePreserved)
			{
				if (peekNodeType == ScannerNodeType.ENDTAG || peekNodeType == ScannerNodeType.PROPERTYELEMENT || peekNodeType == ScannerNodeType.EMPTYPROPERTYELEMENT)
				{
					text2 = XamlText.TrimTrailingWhitespace(text2);
				}
				XamlType currentPreviousChildType = this._context.CurrentPreviousChildType;
				if (currentPreviousChildType == null || currentPreviousChildType.TrimSurroundingWhitespace)
				{
					text2 = XamlText.TrimLeadingWhitespace(text2);
				}
				if ((peekNodeType == ScannerNodeType.ELEMENT || peekNodeType == ScannerNodeType.EMPTYELEMENT) && this._xamlScanner.PeekType.TrimSurroundingWhitespace)
				{
					text2 = XamlText.TrimTrailingWhitespace(text2);
				}
			}
			return text2;
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x00038D16 File Offset: 0x00037B16
		private XamlNode Logic_StartGetObjectFromMember(XamlType realType)
		{
			this._context.PushScope();
			this._context.CurrentType = realType;
			this._context.CurrentInCollectionFromMember = true;
			return new XamlNode(XamlNodeType.GetObject);
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x00038D41 File Offset: 0x00037B41
		private XamlNode Logic_StartItemsProperty(XamlType collectionType)
		{
			this._context.CurrentMember = XamlLanguage.Items;
			this._context.CurrentInContainerDirective = true;
			return new XamlNode(XamlNodeType.StartMember, XamlLanguage.Items);
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000914 RID: 2324 RVA: 0x00038D6A File Offset: 0x00037B6A
		private XamlType ArrayExtensionType
		{
			get
			{
				if (this._arrayExtensionType == null)
				{
					this._arrayExtensionType = this._context.GetXamlType(this.arrayType);
				}
				return this._arrayExtensionType;
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000915 RID: 2325 RVA: 0x00038D97 File Offset: 0x00037B97
		private XamlMember ArrayTypeMember
		{
			get
			{
				if (this._arrayTypeMember == null)
				{
					this._arrayTypeMember = this._context.GetXamlProperty(this.ArrayExtensionType, "Type", null);
				}
				return this._arrayTypeMember;
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000916 RID: 2326 RVA: 0x00038DCA File Offset: 0x00037BCA
		private XamlMember ItemsTypeMember
		{
			get
			{
				if (this._itemsTypeMember == null)
				{
					this._itemsTypeMember = this._context.GetXamlProperty(this.ArrayExtensionType, "Items", null);
				}
				return this._itemsTypeMember;
			}
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x00038DFD File Offset: 0x00037BFD
		private IEnumerable<XamlNode> LogicStream_CheckForStartGetCollectionFromMember()
		{
			XamlType currentType = this._context.CurrentType;
			XamlMember currentMember = this._context.CurrentMember;
			XamlType propertyType = currentMember.Type;
			XamlType valueElementType = (this._xamlScanner.NodeType == ScannerNodeType.TEXT) ? XamlLanguage.String : this._xamlScanner.Type;
			if (propertyType.IsArray && this._xamlScanner.Type != this.ArrayExtensionType)
			{
				IEnumerable<NamespaceDeclaration> enumerable = null;
				XamlTypeName xamlTypeName = new XamlTypeName(propertyType.ItemType);
				INamespacePrefixLookup prefixLookup = new NamespacePrefixLookup(ref enumerable, new Func<string, string>(this._context.FindNamespaceByPrefix));
				string typeNameString = xamlTypeName.ToString(prefixLookup);
				foreach (NamespaceDeclaration data in enumerable)
				{
					yield return new XamlNode(XamlNodeType.NamespaceDeclaration, data);
				}
				IEnumerator<NamespaceDeclaration> enumerator = null;
				yield return this.Logic_StartObject(this.ArrayExtensionType, null);
				this._context.CurrentInImplicitArray = true;
				yield return this.Logic_StartMember(this.ArrayTypeMember);
				yield return new XamlNode(XamlNodeType.Value, typeNameString);
				yield return this.Logic_EndMember();
				yield return this.Logic_EndOfAttributes();
				yield return this.Logic_StartMember(this.ItemsTypeMember);
				XamlType currentType2 = this._context.CurrentType;
				currentMember = this._context.CurrentMember;
				propertyType = currentMember.Type;
				typeNameString = null;
			}
			if (!currentMember.IsDirective && (propertyType.IsCollection || propertyType.IsDictionary))
			{
				bool flag = false;
				if (currentMember.IsReadOnly || !this._context.CurrentMemberIsWriteVisible())
				{
					flag = true;
				}
				else if (propertyType.TypeConverter != null && !currentMember.IsReadOnly && this._xamlScanner.NodeType == ScannerNodeType.TEXT)
				{
					flag = false;
				}
				else if ((valueElementType == null || !valueElementType.CanAssignTo(propertyType)) && valueElementType != null)
				{
					if (!valueElementType.IsMarkupExtension || this._xamlScanner.HasKeyAttribute)
					{
						flag = true;
					}
					else if (valueElementType == XamlLanguage.Array)
					{
						flag = true;
					}
				}
				if (flag)
				{
					yield return this.Logic_StartGetObjectFromMember(propertyType);
					yield return this.Logic_StartItemsProperty(propertyType);
				}
			}
			yield break;
			yield break;
		}

		// Token: 0x06000918 RID: 2328 RVA: 0x00038E10 File Offset: 0x00037C10
		private bool Logic_IsDiscardableWhitespace(XamlText text)
		{
			if (!text.IsWhiteSpaceOnly)
			{
				return false;
			}
			if (this._context.CurrentMember != null && this._context.CurrentMember.IsUnknown)
			{
				return false;
			}
			if (this._context.CurrentInContainerDirective)
			{
				if (((this._context.CurrentMember == XamlLanguage.Items) ? this._context.CurrentType : this._context.CurrentMember.Type).IsWhitespaceSignificantCollection)
				{
					return false;
				}
			}
			else
			{
				XamlMember xamlMember = this._context.CurrentMember;
				if (this._xamlScanner.PeekNodeType == ScannerNodeType.ELEMENT)
				{
					if (xamlMember == null)
					{
						xamlMember = this._context.CurrentType.ContentProperty;
					}
					if (xamlMember != null && xamlMember.Type != null && xamlMember.Type.IsWhitespaceSignificantCollection)
					{
						return false;
					}
					if (xamlMember == null && this._context.CurrentType.IsWhitespaceSignificantCollection)
					{
						return false;
					}
				}
				else if (text.IsSpacePreserved && this._xamlScanner.PeekNodeType == ScannerNodeType.ENDTAG)
				{
					if (xamlMember != null)
					{
						if (this._context.CurrentPreviousChildType == null)
						{
							return false;
						}
					}
					else if (this._context.CurrentType.ContentProperty != null)
					{
						xamlMember = this._context.CurrentType.ContentProperty;
						if (xamlMember.Type == XamlLanguage.String)
						{
							return false;
						}
						if (xamlMember.Type.IsWhitespaceSignificantCollection)
						{
							return false;
						}
					}
					else if (this._context.CurrentType.TypeConverter != null && !this._context.CurrentForcedToUseConstructor)
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x00038FC8 File Offset: 0x00037DC8
		private static bool CanAcceptString(XamlMember property)
		{
			if (property == null)
			{
				return false;
			}
			if (property.TypeConverter == BuiltInValueConverter.String)
			{
				return true;
			}
			if (property.TypeConverter == BuiltInValueConverter.Object)
			{
				return true;
			}
			XamlType type = property.Type;
			if (type.IsCollection)
			{
				foreach (XamlType xamlType in type.AllowedContentTypes)
				{
					if (xamlType == XamlLanguage.String || xamlType == XamlLanguage.Object)
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x04000462 RID: 1122
		private XamlParserContext _context;

		// Token: 0x04000463 RID: 1123
		private XamlScanner _xamlScanner;

		// Token: 0x04000464 RID: 1124
		private XamlXmlReaderSettings _settings;

		// Token: 0x04000465 RID: 1125
		private const string ElementRuleException = "Element ::= . EmptyElement | ( StartElement ElementBody ).";

		// Token: 0x04000466 RID: 1126
		private const string EmptyElementRuleException = "EmptyElement ::= . EMPTYELEMENT DIRECTIVE* ATTRIBUTE*.";

		// Token: 0x04000467 RID: 1127
		private const string StartElementRuleException = "StartElement ::= . ELEMENT DIRECTIVE*.";

		// Token: 0x04000468 RID: 1128
		private const string ElementBodyRuleException = "ElementBody ::= ATTRIBUTE* ( PropertyElement | Content )* . ENDTAG.";

		// Token: 0x04000469 RID: 1129
		private const string PropertyElementRuleException = "PropertyElement ::= EmptyPropertyElement | NonemptyPropertyElement";

		// Token: 0x0400046A RID: 1130
		private const string EmptyPropertyElementRuleException = "EmptyPropertyElement ::= EMPTYPROPERTYELEMENT.";

		// Token: 0x0400046B RID: 1131
		private const string NonemptyPropertyElementRuleException = "NonemptyPropertyElement ::= . PROPERTYELEMENT Content? ENDTAG.";

		// Token: 0x0400046C RID: 1132
		private readonly XamlTypeName arrayType = new XamlTypeName("http://schemas.microsoft.com/winfx/2006/xaml", "Array");

		// Token: 0x0400046D RID: 1133
		private XamlType _arrayExtensionType;

		// Token: 0x0400046E RID: 1134
		private XamlMember _arrayTypeMember;

		// Token: 0x0400046F RID: 1135
		private XamlMember _itemsTypeMember;
	}
}
