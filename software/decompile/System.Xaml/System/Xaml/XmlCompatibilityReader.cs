using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml;

namespace System.Xaml
{
	// Token: 0x0200005C RID: 92
	internal sealed class XmlCompatibilityReader : XmlWrappingReader
	{
		// Token: 0x0600043C RID: 1084 RVA: 0x0002904C File Offset: 0x00027E4C
		public XmlCompatibilityReader(XmlReader baseReader) : base(baseReader)
		{
			this._compatibilityScope = new XmlCompatibilityReader.CompatibilityScope(null, -1, this);
			foreach (string text in XmlCompatibilityReader._predefinedNamespaces)
			{
				this.AddKnownNamespace(text);
				this._namespaceMap[text] = text;
				base.Reader.NameTable.Add(text);
			}
			this._elementHandler.Add(this.AlternateContent, new HandleElementCallback(this.HandleAlternateContent));
			this._elementHandler.Add(this.Choice, new HandleElementCallback(this.HandleChoice));
			this._elementHandler.Add(this.Fallback, new HandleElementCallback(this.HandleFallback));
			this._attributeHandler.Add(this.Ignorable, new HandleAttributeCallback(this.HandleIgnorable));
			this._attributeHandler.Add(this.MustUnderstand, new HandleAttributeCallback(this.HandleMustUnderstand));
			this._attributeHandler.Add(this.ProcessContent, new HandleAttributeCallback(this.HandleProcessContent));
			this._attributeHandler.Add(this.PreserveElements, new HandleAttributeCallback(this.HandlePreserveElements));
			this._attributeHandler.Add(this.PreserveAttributes, new HandleAttributeCallback(this.HandlePreserveAttributes));
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x000291B5 File Offset: 0x00027FB5
		public XmlCompatibilityReader(XmlReader baseReader, IsXmlNamespaceSupportedCallback isXmlNamespaceSupported) : this(baseReader)
		{
			this._namespaceCallback = isXmlNamespaceSupported;
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x000291C8 File Offset: 0x00027FC8
		public XmlCompatibilityReader(XmlReader baseReader, IsXmlNamespaceSupportedCallback isXmlNamespaceSupported, IEnumerable<string> supportedNamespaces) : this(baseReader, isXmlNamespaceSupported)
		{
			foreach (string text in supportedNamespaces)
			{
				this.AddKnownNamespace(text);
				this._namespaceMap[text] = text;
			}
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x00029228 File Offset: 0x00028028
		public XmlCompatibilityReader(XmlReader baseReader, IEnumerable<string> supportedNamespaces) : this(baseReader, null, supportedNamespaces)
		{
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x00029234 File Offset: 0x00028034
		public void DeclareNamespaceCompatibility(string newNamespace, string oldNamespace)
		{
			if (newNamespace != oldNamespace)
			{
				this.AddSubsumingNamespace(newNamespace);
				string text;
				if (this._namespaceMap.TryGetValue(newNamespace, out text))
				{
					newNamespace = text;
				}
				if (this.IsSubsumingNamespace(oldNamespace))
				{
					List<string> list = new List<string>();
					foreach (KeyValuePair<string, string> keyValuePair in this._namespaceMap)
					{
						if (keyValuePair.Value == oldNamespace)
						{
							list.Add(keyValuePair.Key);
						}
					}
					foreach (string key in list)
					{
						this._namespaceMap[key] = newNamespace;
					}
				}
			}
			this._namespaceMap[oldNamespace] = newNamespace;
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x00029328 File Offset: 0x00028128
		public override bool Read()
		{
			if (this.isPreviousElementEmpty)
			{
				this.isPreviousElementEmpty = false;
				this.ScanForEndCompatibility(this.previousElementDepth);
			}
			bool flag = base.Reader.Read();
			bool result = false;
			while (flag)
			{
				XmlNodeType nodeType = base.Reader.NodeType;
				if (nodeType != XmlNodeType.Element)
				{
					if (nodeType == XmlNodeType.EndElement)
					{
						if (!this.ReadEndElement(ref flag))
						{
							continue;
						}
					}
				}
				else if (!this.ReadStartElement(ref flag))
				{
					continue;
				}
				result = true;
				break;
			}
			return result;
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x00029398 File Offset: 0x00028198
		private bool ReadStartElement(ref bool more)
		{
			int depth = base.Reader.Depth;
			int depthOffset = this._depthOffset;
			bool isEmptyElement = base.Reader.IsEmptyElement;
			string namespaceURI = this.NamespaceURI;
			bool result = false;
			if (namespaceURI == this.CompatibilityUri)
			{
				string localName = base.Reader.LocalName;
				HandleElementCallback handleElementCallback;
				if (!this._elementHandler.TryGetValue(localName, out handleElementCallback))
				{
					this.Error(SR.Get("XCRUnknownCompatElement"), new object[]
					{
						localName
					});
				}
				handleElementCallback(depth, ref more);
			}
			else
			{
				this.ScanForCompatibility(depth);
				if (this.ShouldIgnoreNamespace(namespaceURI))
				{
					if (this.Scope.ShouldProcessContent(namespaceURI, base.Reader.LocalName))
					{
						if (this.Scope.Depth == depth)
						{
							this.Scope.InProcessContent = true;
						}
						this._depthOffset++;
						more = base.Reader.Read();
					}
					else
					{
						this.ScanForEndCompatibility(depth);
						base.Reader.Skip();
					}
				}
				else
				{
					if (this.Scope.InAlternateContent)
					{
						this.Error(SR.Get("XCRInvalidACChild"), new object[]
						{
							base.Reader.Name
						});
					}
					result = true;
				}
			}
			if (isEmptyElement)
			{
				this.isPreviousElementEmpty = true;
				this.previousElementDepth = depth;
				this._depthOffset = depthOffset;
			}
			return result;
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x000294E0 File Offset: 0x000282E0
		private bool ReadEndElement(ref bool more)
		{
			int depth = base.Reader.Depth;
			string namespaceURI = this.NamespaceURI;
			bool result = false;
			if (namespaceURI == this.CompatibilityUri)
			{
				if (base.Reader.LocalName == this.AlternateContent && !this.Scope.ChoiceSeen)
				{
					this.Error(SR.Get("XCRChoiceNotFound"), Array.Empty<object>());
				}
				this._depthOffset--;
				this.PopScope();
				more = base.Reader.Read();
			}
			else if (this.ShouldIgnoreNamespace(namespaceURI))
			{
				this.ScanForEndCompatibility(depth);
				this._depthOffset--;
				more = base.Reader.Read();
			}
			else
			{
				this.ScanForEndCompatibility(depth);
				result = true;
			}
			return result;
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x0002959C File Offset: 0x0002839C
		public override string GetAttribute(int i)
		{
			string result;
			if (this._ignoredAttributeCount == 0)
			{
				result = base.Reader.GetAttribute(i);
			}
			else
			{
				this.SaveReaderPosition();
				this.MoveToAttribute(i);
				result = base.Reader.Value;
				this.RestoreReaderPosition();
			}
			return result;
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x000295E4 File Offset: 0x000283E4
		public override string GetAttribute(string name)
		{
			string result = null;
			if (this._ignoredAttributeCount == 0)
			{
				result = base.Reader.GetAttribute(name);
			}
			else
			{
				this.SaveReaderPosition();
				if (this.MoveToAttribute(name))
				{
					result = base.Reader.Value;
					this.RestoreReaderPosition();
				}
			}
			return result;
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x0002962C File Offset: 0x0002842C
		public override string GetAttribute(string localName, string namespaceURI)
		{
			string result = null;
			if (this._ignoredAttributeCount == 0 || !this.ShouldIgnoreNamespace(namespaceURI))
			{
				result = base.Reader.GetAttribute(localName, namespaceURI);
			}
			return result;
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x0002965C File Offset: 0x0002845C
		public override void MoveToAttribute(int i)
		{
			if (this._ignoredAttributeCount == 0)
			{
				base.Reader.MoveToAttribute(i);
				return;
			}
			if (i < 0 || i >= this.AttributeCount)
			{
				throw new ArgumentOutOfRangeException("i");
			}
			base.Reader.MoveToFirstAttribute();
			while (this.ShouldIgnoreNamespace(this.NamespaceURI) || i-- != 0)
			{
				base.Reader.MoveToNextAttribute();
			}
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x000296C8 File Offset: 0x000284C8
		public override bool MoveToAttribute(string name)
		{
			bool flag;
			if (this._ignoredAttributeCount == 0)
			{
				flag = base.Reader.MoveToAttribute(name);
			}
			else
			{
				this.SaveReaderPosition();
				flag = base.Reader.MoveToAttribute(name);
				if (flag && this.ShouldIgnoreNamespace(this.NamespaceURI))
				{
					flag = false;
					this.RestoreReaderPosition();
				}
			}
			return flag;
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x0002971C File Offset: 0x0002851C
		public override bool MoveToAttribute(string localName, string namespaceURI)
		{
			bool flag;
			if (this._ignoredAttributeCount == 0)
			{
				flag = base.Reader.MoveToAttribute(localName, namespaceURI);
			}
			else
			{
				this.SaveReaderPosition();
				flag = base.Reader.MoveToAttribute(localName, namespaceURI);
				if (flag && this.ShouldIgnoreNamespace(namespaceURI))
				{
					flag = false;
					this.RestoreReaderPosition();
				}
			}
			return flag;
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x0002976A File Offset: 0x0002856A
		public override bool MoveToFirstAttribute()
		{
			bool hasAttributes = this.HasAttributes;
			if (hasAttributes)
			{
				this.MoveToAttribute(0);
			}
			return hasAttributes;
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x0002977C File Offset: 0x0002857C
		public override bool MoveToNextAttribute()
		{
			bool flag;
			if (this._ignoredAttributeCount == 0)
			{
				flag = base.Reader.MoveToNextAttribute();
			}
			else
			{
				this.SaveReaderPosition();
				flag = base.Reader.MoveToNextAttribute();
				if (flag)
				{
					flag = this.SkipToKnownAttribute();
					if (!flag)
					{
						this.RestoreReaderPosition();
					}
				}
			}
			return flag;
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x000297C8 File Offset: 0x000285C8
		public override string LookupNamespace(string prefix)
		{
			string text = base.Reader.LookupNamespace(prefix);
			if (text != null)
			{
				text = this.GetMappedNamespace(text);
			}
			return text;
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x000297F0 File Offset: 0x000285F0
		public override string Value
		{
			get
			{
				if (string.Equals("xmlns", base.Reader.LocalName, StringComparison.Ordinal))
				{
					return this.LookupNamespace(string.Empty);
				}
				if (string.Equals("xmlns", base.Reader.Prefix, StringComparison.Ordinal))
				{
					return this.LookupNamespace(base.Reader.LocalName);
				}
				return base.Reader.Value;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x00029856 File Offset: 0x00028656
		public override string NamespaceURI
		{
			get
			{
				return this.GetMappedNamespace(base.Reader.NamespaceURI);
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x00029869 File Offset: 0x00028669
		public override int Depth
		{
			get
			{
				return base.Reader.Depth - this._depthOffset;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x0002987D File Offset: 0x0002867D
		public override bool HasAttributes
		{
			get
			{
				return this.AttributeCount != 0;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000451 RID: 1105 RVA: 0x00029888 File Offset: 0x00028688
		public override int AttributeCount
		{
			get
			{
				return base.Reader.AttributeCount - this._ignoredAttributeCount;
			}
		}

		// Token: 0x17000145 RID: 325
		// (set) Token: 0x06000452 RID: 1106 RVA: 0x0002989C File Offset: 0x0002869C
		public bool Normalization
		{
			set
			{
				XmlTextReader xmlTextReader = base.Reader as XmlTextReader;
				if (xmlTextReader != null)
				{
					xmlTextReader.Normalization = value;
				}
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000453 RID: 1107 RVA: 0x000298C0 File Offset: 0x000286C0
		internal Encoding Encoding
		{
			get
			{
				XmlTextReader xmlTextReader = base.Reader as XmlTextReader;
				if (xmlTextReader == null)
				{
					return new UTF8Encoding(true, true);
				}
				return xmlTextReader.Encoding;
			}
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x000298EA File Offset: 0x000286EA
		private void SaveReaderPosition()
		{
			this._inAttribute = (base.Reader.NodeType == XmlNodeType.Attribute);
			this._currentName = base.Reader.Name;
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x00029911 File Offset: 0x00028711
		private void RestoreReaderPosition()
		{
			if (this._inAttribute)
			{
				base.Reader.MoveToAttribute(this._currentName);
				return;
			}
			base.Reader.MoveToElement();
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x0002993C File Offset: 0x0002873C
		private string GetMappedNamespace(string namespaceName)
		{
			string text;
			if (!this._namespaceMap.TryGetValue(namespaceName, out text))
			{
				text = this.MapNewNamespace(namespaceName);
			}
			else if (text == null)
			{
				text = namespaceName;
			}
			return text;
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x0002996C File Offset: 0x0002876C
		private string MapNewNamespace(string namespaceName)
		{
			if (this._namespaceCallback != null)
			{
				string text;
				if (this._namespaceCallback(namespaceName, out text))
				{
					this.AddKnownNamespace(namespaceName);
					if (string.IsNullOrEmpty(text) || namespaceName == text)
					{
						this._namespaceMap[namespaceName] = namespaceName;
					}
					else
					{
						string text2;
						if (!this._namespaceMap.TryGetValue(text, out text2))
						{
							if (this.IsNamespaceKnown(text))
							{
								this.Error(SR.Get("XCRCompatCycle"), new object[]
								{
									text
								});
							}
							text2 = this.MapNewNamespace(text);
						}
						this.DeclareNamespaceCompatibility(text2, namespaceName);
						namespaceName = text2;
					}
				}
				else
				{
					this._namespaceMap[namespaceName] = null;
				}
			}
			return namespaceName;
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x00029A11 File Offset: 0x00028811
		private bool IsSubsumingNamespace(string namespaceName)
		{
			return this._subsumingNamespaces != null && this._subsumingNamespaces.ContainsKey(namespaceName);
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x00029A29 File Offset: 0x00028829
		private void AddSubsumingNamespace(string namespaceName)
		{
			if (this._subsumingNamespaces == null)
			{
				this._subsumingNamespaces = new Dictionary<string, object>();
			}
			this._subsumingNamespaces[namespaceName] = null;
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x00029A4B File Offset: 0x0002884B
		private bool IsNamespaceKnown(string namespaceName)
		{
			return this._knownNamespaces != null && this._knownNamespaces.ContainsKey(namespaceName);
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x00029A63 File Offset: 0x00028863
		private void AddKnownNamespace(string namespaceName)
		{
			if (this._knownNamespaces == null)
			{
				this._knownNamespaces = new Dictionary<string, object>();
			}
			this._knownNamespaces[namespaceName] = null;
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00029A88 File Offset: 0x00028888
		private bool ShouldIgnoreNamespace(string namespaceName)
		{
			bool result;
			if (this.IsNamespaceKnown(namespaceName))
			{
				result = (namespaceName == this.CompatibilityUri);
			}
			else
			{
				result = this.Scope.CanIgnore(namespaceName);
			}
			return result;
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x00029AB8 File Offset: 0x000288B8
		private IEnumerable<XmlCompatibilityReader.NamespaceElementPair> ParseContentToNamespaceElementPair(string content, string callerContext)
		{
			foreach (string text in content.Trim().Split(' ', StringSplitOptions.None))
			{
				if (!string.IsNullOrEmpty(text))
				{
					int num = text.IndexOf(':');
					int length = text.Length;
					if (num <= 0 || num >= length - 1 || num != text.LastIndexOf(':'))
					{
						this.Error(SR.Get("XCRInvalidFormat"), new object[]
						{
							callerContext
						});
					}
					string text2 = text.Substring(0, num);
					string text3 = text.Substring(num + 1, length - 1 - num);
					string text4 = this.LookupNamespace(text2);
					if (text4 == null)
					{
						this.Error(SR.Get("XCRUndefinedPrefix"), new object[]
						{
							text2
						});
					}
					else if (text3 != "*" && !XmlReader.IsName(text3))
					{
						this.Error(SR.Get("XCRInvalidXMLName"), new object[]
						{
							text
						});
					}
					else
					{
						yield return new XmlCompatibilityReader.NamespaceElementPair(text4, text3);
					}
				}
			}
			string[] array = null;
			yield break;
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x00029AD6 File Offset: 0x000288D6
		private IEnumerable<string> PrefixesToNamespaces(string prefixes)
		{
			foreach (string text in prefixes.Trim().Split(' ', StringSplitOptions.None))
			{
				if (!string.IsNullOrEmpty(text))
				{
					string text2 = this.LookupNamespace(text);
					if (text2 == null)
					{
						this.Error(SR.Get("XCRUndefinedPrefix"), new object[]
						{
							text
						});
					}
					else
					{
						yield return text2;
					}
				}
			}
			string[] array = null;
			yield break;
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x00029AF0 File Offset: 0x000288F0
		private bool SkipToKnownAttribute()
		{
			bool flag;
			for (flag = true; flag && this.ShouldIgnoreNamespace(this.NamespaceURI); flag = base.Reader.MoveToNextAttribute())
			{
			}
			return flag;
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x00029B20 File Offset: 0x00028920
		private void ScanForCompatibility(int elementDepth)
		{
			bool flag = base.Reader.MoveToFirstAttribute();
			this._ignoredAttributeCount = 0;
			if (flag)
			{
				this._attributePosition = 0;
				do
				{
					string namespaceURI = this.NamespaceURI;
					if (this.ShouldIgnoreNamespace(namespaceURI))
					{
						if (namespaceURI == this.CompatibilityUri)
						{
							string localName = base.Reader.LocalName;
							HandleAttributeCallback handleAttributeCallback;
							if (!this._attributeHandler.TryGetValue(localName, out handleAttributeCallback))
							{
								this.Error(SR.Get("XCRUnknownCompatAttrib"), new object[]
								{
									localName
								});
							}
							handleAttributeCallback(elementDepth);
						}
						this._ignoredAttributeCount++;
					}
					flag = base.Reader.MoveToNextAttribute();
					this._attributePosition++;
				}
				while (flag);
				if (this.Scope.Depth == elementDepth)
				{
					this.Scope.Verify();
				}
				base.Reader.MoveToElement();
			}
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00029BF6 File Offset: 0x000289F6
		private void ScanForEndCompatibility(int elementDepth)
		{
			if (elementDepth == this.Scope.Depth)
			{
				this.PopScope();
			}
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00029C0C File Offset: 0x00028A0C
		private void PushScope(int elementDepth)
		{
			if (this._compatibilityScope.Depth < elementDepth)
			{
				this._compatibilityScope = new XmlCompatibilityReader.CompatibilityScope(this._compatibilityScope, elementDepth, this);
			}
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x00029C2F File Offset: 0x00028A2F
		private void PopScope()
		{
			this._compatibilityScope = this._compatibilityScope.Previous;
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00029C44 File Offset: 0x00028A44
		private void HandleAlternateContent(int elementDepth, ref bool more)
		{
			if (this.Scope.InAlternateContent)
			{
				this.Error(SR.Get("XCRInvalidACChild", new object[]
				{
					base.Reader.Name
				}), Array.Empty<object>());
			}
			if (base.Reader.IsEmptyElement)
			{
				this.Error(SR.Get("XCRChoiceNotFound"), Array.Empty<object>());
			}
			this.ScanForCompatibility(elementDepth);
			this.PushScope(elementDepth);
			this.Scope.InAlternateContent = true;
			this._depthOffset++;
			more = base.Reader.Read();
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00029CE0 File Offset: 0x00028AE0
		private void HandleChoice(int elementDepth, ref bool more)
		{
			if (!this.Scope.InAlternateContent)
			{
				this.Error(SR.Get("XCRChoiceOnlyInAC"), Array.Empty<object>());
			}
			if (this.Scope.FallbackSeen)
			{
				this.Error(SR.Get("XCRChoiceAfterFallback"), Array.Empty<object>());
			}
			string attribute = base.Reader.GetAttribute(this.Requires);
			if (attribute == null)
			{
				this.Error(SR.Get("XCRRequiresAttribNotFound"), Array.Empty<object>());
			}
			if (string.IsNullOrEmpty(attribute))
			{
				this.Error(SR.Get("XCRInvalidRequiresAttribute"), Array.Empty<object>());
			}
			XmlCompatibilityReader.CompatibilityScope scope = this.Scope;
			this.ScanForCompatibility(elementDepth);
			if (this.AttributeCount != 1)
			{
				this.MoveToFirstAttribute();
				if (base.Reader.LocalName == this.Requires)
				{
					this.MoveToNextAttribute();
				}
				string localName = base.Reader.LocalName;
				this.MoveToElement();
				this.Error(SR.Get("XCRInvalidAttribInElement"), new object[]
				{
					localName,
					this.Choice
				});
			}
			if (scope.ChoiceTaken)
			{
				this.ScanForEndCompatibility(elementDepth);
				base.Reader.Skip();
				return;
			}
			scope.ChoiceSeen = true;
			bool flag = true;
			bool flag2 = false;
			foreach (string namespaceName in this.PrefixesToNamespaces(attribute))
			{
				flag2 = true;
				if (!this.IsNamespaceKnown(namespaceName))
				{
					flag = false;
					break;
				}
			}
			if (!flag2)
			{
				this.Error(SR.Get("XCRInvalidRequiresAttribute"), Array.Empty<object>());
			}
			if (flag)
			{
				scope.ChoiceTaken = true;
				this.PushScope(elementDepth);
				this._depthOffset++;
				more = base.Reader.Read();
				return;
			}
			this.ScanForEndCompatibility(elementDepth);
			base.Reader.Skip();
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00029EBC File Offset: 0x00028CBC
		private void HandleFallback(int elementDepth, ref bool more)
		{
			if (!this.Scope.InAlternateContent)
			{
				this.Error(SR.Get("XCRFallbackOnlyInAC"), Array.Empty<object>());
			}
			if (!this.Scope.ChoiceSeen)
			{
				this.Error(SR.Get("XCRChoiceNotFound"), Array.Empty<object>());
			}
			if (this.Scope.FallbackSeen)
			{
				this.Error(SR.Get("XCRMultipleFallbackFound"), Array.Empty<object>());
			}
			this.Scope.FallbackSeen = true;
			bool choiceTaken = this.Scope.ChoiceTaken;
			this.ScanForCompatibility(elementDepth);
			if (this.AttributeCount != 0)
			{
				this.MoveToFirstAttribute();
				string localName = base.Reader.LocalName;
				this.MoveToElement();
				this.Error(SR.Get("XCRInvalidAttribInElement"), new object[]
				{
					localName,
					this.Fallback
				});
			}
			if (choiceTaken)
			{
				this.ScanForEndCompatibility(elementDepth);
				base.Reader.Skip();
				return;
			}
			if (!base.Reader.IsEmptyElement)
			{
				this.PushScope(elementDepth);
				this._depthOffset++;
			}
			more = base.Reader.Read();
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x00029FD8 File Offset: 0x00028DD8
		private void HandleIgnorable(int elementDepth)
		{
			this.PushScope(elementDepth);
			foreach (string namespaceName in this.PrefixesToNamespaces(base.Reader.Value))
			{
				this.Scope.Ignorable(namespaceName);
			}
			if (this._ignoredAttributeCount < this._attributePosition)
			{
				this._ignoredAttributeCount = 0;
				base.Reader.MoveToFirstAttribute();
				for (int i = 0; i < this._attributePosition; i++)
				{
					if (this.ShouldIgnoreNamespace(base.Reader.NamespaceURI))
					{
						this._ignoredAttributeCount++;
					}
					base.Reader.MoveToNextAttribute();
				}
			}
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x0002A09C File Offset: 0x00028E9C
		private void HandleMustUnderstand(int elementDepth)
		{
			foreach (string text in this.PrefixesToNamespaces(base.Reader.Value))
			{
				if (!this.IsNamespaceKnown(text))
				{
					this.Error(SR.Get("XCRMustUnderstandFailed"), new object[]
					{
						text
					});
				}
			}
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x0002A110 File Offset: 0x00028F10
		private void HandleProcessContent(int elementDepth)
		{
			this.PushScope(elementDepth);
			foreach (XmlCompatibilityReader.NamespaceElementPair namespaceElementPair in this.ParseContentToNamespaceElementPair(base.Reader.Value, this._processContent))
			{
				this.Scope.ProcessContent(namespaceElementPair.namespaceName, namespaceElementPair.itemName);
			}
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x0002A188 File Offset: 0x00028F88
		private void HandlePreserveElements(int elementDepth)
		{
			this.PushScope(elementDepth);
			foreach (XmlCompatibilityReader.NamespaceElementPair namespaceElementPair in this.ParseContentToNamespaceElementPair(base.Reader.Value, this._preserveElements))
			{
				this.Scope.PreserveElement(namespaceElementPair.namespaceName, namespaceElementPair.itemName);
			}
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x0002A200 File Offset: 0x00029000
		private void HandlePreserveAttributes(int elementDepth)
		{
			this.PushScope(elementDepth);
			foreach (XmlCompatibilityReader.NamespaceElementPair namespaceElementPair in this.ParseContentToNamespaceElementPair(base.Reader.Value, this._preserveAttributes))
			{
				this.Scope.PreserveAttribute(namespaceElementPair.namespaceName, namespaceElementPair.itemName);
			}
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x0002A278 File Offset: 0x00029078
		private void Error(string message, params object[] args)
		{
			IXmlLineInfo xmlLineInfo = base.Reader as IXmlLineInfo;
			throw new XmlException(string.Format(CultureInfo.InvariantCulture, message, args), null, (xmlLineInfo == null) ? 1 : xmlLineInfo.LineNumber, (xmlLineInfo == null) ? 1 : xmlLineInfo.LinePosition);
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x0600046D RID: 1133 RVA: 0x0002A2BB File Offset: 0x000290BB
		private XmlCompatibilityReader.CompatibilityScope Scope
		{
			get
			{
				return this._compatibilityScope;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x0002A2C3 File Offset: 0x000290C3
		private string AlternateContent
		{
			get
			{
				if (this._alternateContent == null)
				{
					this._alternateContent = base.Reader.NameTable.Add("AlternateContent");
				}
				return this._alternateContent;
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x0002A2EE File Offset: 0x000290EE
		private string Choice
		{
			get
			{
				if (this._choice == null)
				{
					this._choice = base.Reader.NameTable.Add("Choice");
				}
				return this._choice;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x0002A319 File Offset: 0x00029119
		private string Fallback
		{
			get
			{
				if (this._fallback == null)
				{
					this._fallback = base.Reader.NameTable.Add("Fallback");
				}
				return this._fallback;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000471 RID: 1137 RVA: 0x0002A344 File Offset: 0x00029144
		private string Requires
		{
			get
			{
				if (this._requires == null)
				{
					this._requires = base.Reader.NameTable.Add("Requires");
				}
				return this._requires;
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x0002A36F File Offset: 0x0002916F
		private string Ignorable
		{
			get
			{
				if (this._ignorable == null)
				{
					this._ignorable = base.Reader.NameTable.Add("Ignorable");
				}
				return this._ignorable;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x0002A39A File Offset: 0x0002919A
		private string MustUnderstand
		{
			get
			{
				if (this._mustUnderstand == null)
				{
					this._mustUnderstand = base.Reader.NameTable.Add("MustUnderstand");
				}
				return this._mustUnderstand;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x0002A3C5 File Offset: 0x000291C5
		private string ProcessContent
		{
			get
			{
				if (this._processContent == null)
				{
					this._processContent = base.Reader.NameTable.Add("ProcessContent");
				}
				return this._processContent;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000475 RID: 1141 RVA: 0x0002A3F0 File Offset: 0x000291F0
		private string PreserveElements
		{
			get
			{
				if (this._preserveElements == null)
				{
					this._preserveElements = base.Reader.NameTable.Add("PreserveElements");
				}
				return this._preserveElements;
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x0002A41B File Offset: 0x0002921B
		private string PreserveAttributes
		{
			get
			{
				if (this._preserveAttributes == null)
				{
					this._preserveAttributes = base.Reader.NameTable.Add("PreserveAttributes");
				}
				return this._preserveAttributes;
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000477 RID: 1143 RVA: 0x0002A446 File Offset: 0x00029246
		private string CompatibilityUri
		{
			get
			{
				if (this._compatibilityUri == null)
				{
					this._compatibilityUri = base.Reader.NameTable.Add("http://schemas.openxmlformats.org/markup-compatibility/2006");
				}
				return this._compatibilityUri;
			}
		}

		// Token: 0x040002AB RID: 683
		private bool _inAttribute;

		// Token: 0x040002AC RID: 684
		private string _currentName;

		// Token: 0x040002AD RID: 685
		private IsXmlNamespaceSupportedCallback _namespaceCallback;

		// Token: 0x040002AE RID: 686
		private Dictionary<string, object> _knownNamespaces;

		// Token: 0x040002AF RID: 687
		private Dictionary<string, string> _namespaceMap = new Dictionary<string, string>();

		// Token: 0x040002B0 RID: 688
		private Dictionary<string, object> _subsumingNamespaces;

		// Token: 0x040002B1 RID: 689
		private Dictionary<string, HandleElementCallback> _elementHandler = new Dictionary<string, HandleElementCallback>();

		// Token: 0x040002B2 RID: 690
		private Dictionary<string, HandleAttributeCallback> _attributeHandler = new Dictionary<string, HandleAttributeCallback>();

		// Token: 0x040002B3 RID: 691
		private int _depthOffset;

		// Token: 0x040002B4 RID: 692
		private int _ignoredAttributeCount;

		// Token: 0x040002B5 RID: 693
		private int _attributePosition;

		// Token: 0x040002B6 RID: 694
		private string _compatibilityUri;

		// Token: 0x040002B7 RID: 695
		private string _alternateContent;

		// Token: 0x040002B8 RID: 696
		private string _choice;

		// Token: 0x040002B9 RID: 697
		private string _fallback;

		// Token: 0x040002BA RID: 698
		private string _requires;

		// Token: 0x040002BB RID: 699
		private string _ignorable;

		// Token: 0x040002BC RID: 700
		private string _mustUnderstand;

		// Token: 0x040002BD RID: 701
		private string _processContent;

		// Token: 0x040002BE RID: 702
		private string _preserveElements;

		// Token: 0x040002BF RID: 703
		private string _preserveAttributes;

		// Token: 0x040002C0 RID: 704
		private XmlCompatibilityReader.CompatibilityScope _compatibilityScope;

		// Token: 0x040002C1 RID: 705
		private bool isPreviousElementEmpty;

		// Token: 0x040002C2 RID: 706
		private int previousElementDepth;

		// Token: 0x040002C3 RID: 707
		private const string XmlnsDeclaration = "xmlns";

		// Token: 0x040002C4 RID: 708
		private const string MarkupCompatibilityURI = "http://schemas.openxmlformats.org/markup-compatibility/2006";

		// Token: 0x040002C5 RID: 709
		private static string[] _predefinedNamespaces = new string[]
		{
			"http://www.w3.org/2000/xmlns/",
			"http://www.w3.org/XML/1998/namespace",
			"http://www.w3.org/2001/XMLSchema-instance",
			"http://schemas.openxmlformats.org/markup-compatibility/2006"
		};

		// Token: 0x02000126 RID: 294
		private struct NamespaceElementPair
		{
			// Token: 0x06000CE5 RID: 3301 RVA: 0x00043DED File Offset: 0x00042BED
			public NamespaceElementPair(string namespaceName, string itemName)
			{
				this.namespaceName = namespaceName;
				this.itemName = itemName;
			}

			// Token: 0x0400056B RID: 1387
			public string namespaceName;

			// Token: 0x0400056C RID: 1388
			public string itemName;
		}

		// Token: 0x02000127 RID: 295
		private class CompatibilityScope
		{
			// Token: 0x06000CE6 RID: 3302 RVA: 0x00043DFD File Offset: 0x00042BFD
			public CompatibilityScope(XmlCompatibilityReader.CompatibilityScope previous, int depth, XmlCompatibilityReader reader)
			{
				this._previous = previous;
				this._depth = depth;
				this._reader = reader;
			}

			// Token: 0x1700038A RID: 906
			// (get) Token: 0x06000CE7 RID: 3303 RVA: 0x00043E1A File Offset: 0x00042C1A
			public XmlCompatibilityReader.CompatibilityScope Previous
			{
				get
				{
					return this._previous;
				}
			}

			// Token: 0x1700038B RID: 907
			// (get) Token: 0x06000CE8 RID: 3304 RVA: 0x00043E22 File Offset: 0x00042C22
			public int Depth
			{
				get
				{
					return this._depth;
				}
			}

			// Token: 0x1700038C RID: 908
			// (get) Token: 0x06000CE9 RID: 3305 RVA: 0x00043E2C File Offset: 0x00042C2C
			// (set) Token: 0x06000CEA RID: 3306 RVA: 0x00043E5F File Offset: 0x00042C5F
			public bool FallbackSeen
			{
				get
				{
					bool fallbackSeen;
					if (this._inProcessContent && this._previous != null)
					{
						fallbackSeen = this._previous.FallbackSeen;
					}
					else
					{
						fallbackSeen = this._fallbackSeen;
					}
					return fallbackSeen;
				}
				set
				{
					if (this._inProcessContent && this._previous != null)
					{
						this._previous.FallbackSeen = value;
						return;
					}
					this._fallbackSeen = value;
				}
			}

			// Token: 0x1700038D RID: 909
			// (get) Token: 0x06000CEB RID: 3307 RVA: 0x00043E88 File Offset: 0x00042C88
			// (set) Token: 0x06000CEC RID: 3308 RVA: 0x00043EBB File Offset: 0x00042CBB
			public bool InAlternateContent
			{
				get
				{
					bool inAlternateContent;
					if (this._inProcessContent && this._previous != null)
					{
						inAlternateContent = this._previous.InAlternateContent;
					}
					else
					{
						inAlternateContent = this._inAlternateContent;
					}
					return inAlternateContent;
				}
				set
				{
					this._inAlternateContent = value;
				}
			}

			// Token: 0x1700038E RID: 910
			// (set) Token: 0x06000CED RID: 3309 RVA: 0x00043EC4 File Offset: 0x00042CC4
			public bool InProcessContent
			{
				set
				{
					this._inProcessContent = value;
				}
			}

			// Token: 0x1700038F RID: 911
			// (get) Token: 0x06000CEE RID: 3310 RVA: 0x00043ED0 File Offset: 0x00042CD0
			// (set) Token: 0x06000CEF RID: 3311 RVA: 0x00043F03 File Offset: 0x00042D03
			public bool ChoiceTaken
			{
				get
				{
					bool choiceTaken;
					if (this._inProcessContent && this._previous != null)
					{
						choiceTaken = this._previous.ChoiceTaken;
					}
					else
					{
						choiceTaken = this._choiceTaken;
					}
					return choiceTaken;
				}
				set
				{
					if (this._inProcessContent && this._previous != null)
					{
						this._previous.ChoiceTaken = value;
						return;
					}
					this._choiceTaken = value;
				}
			}

			// Token: 0x17000390 RID: 912
			// (get) Token: 0x06000CF0 RID: 3312 RVA: 0x00043F2C File Offset: 0x00042D2C
			// (set) Token: 0x06000CF1 RID: 3313 RVA: 0x00043F5F File Offset: 0x00042D5F
			public bool ChoiceSeen
			{
				get
				{
					bool choiceSeen;
					if (this._inProcessContent && this._previous != null)
					{
						choiceSeen = this._previous.ChoiceSeen;
					}
					else
					{
						choiceSeen = this._choiceSeen;
					}
					return choiceSeen;
				}
				set
				{
					if (this._inProcessContent && this._previous != null)
					{
						this._previous.ChoiceSeen = value;
						return;
					}
					this._choiceSeen = value;
				}
			}

			// Token: 0x06000CF2 RID: 3314 RVA: 0x00043F88 File Offset: 0x00042D88
			public bool CanIgnore(string namespaceName)
			{
				bool flag = this.IsIgnorableAtCurrentScope(namespaceName);
				if (!flag && this._previous != null)
				{
					flag = this._previous.CanIgnore(namespaceName);
				}
				return flag;
			}

			// Token: 0x06000CF3 RID: 3315 RVA: 0x00043FB6 File Offset: 0x00042DB6
			public bool IsIgnorableAtCurrentScope(string namespaceName)
			{
				return this._ignorables != null && this._ignorables.ContainsKey(namespaceName);
			}

			// Token: 0x06000CF4 RID: 3316 RVA: 0x00043FD0 File Offset: 0x00042DD0
			public bool ShouldProcessContent(string namespaceName, string elementName)
			{
				bool result = false;
				XmlCompatibilityReader.ProcessContentSet processContentSet;
				if (this._processContents != null && this._processContents.TryGetValue(namespaceName, out processContentSet))
				{
					result = processContentSet.ShouldProcessContent(elementName);
				}
				else if (this._previous != null)
				{
					result = this._previous.ShouldProcessContent(namespaceName, elementName);
				}
				return result;
			}

			// Token: 0x06000CF5 RID: 3317 RVA: 0x00044018 File Offset: 0x00042E18
			public void Ignorable(string namespaceName)
			{
				if (this._ignorables == null)
				{
					this._ignorables = new Dictionary<string, object>();
				}
				this._ignorables[namespaceName] = null;
			}

			// Token: 0x06000CF6 RID: 3318 RVA: 0x0004403C File Offset: 0x00042E3C
			public void ProcessContent(string namespaceName, string elementName)
			{
				if (this._processContents == null)
				{
					this._processContents = new Dictionary<string, XmlCompatibilityReader.ProcessContentSet>();
				}
				XmlCompatibilityReader.ProcessContentSet processContentSet;
				if (!this._processContents.TryGetValue(namespaceName, out processContentSet))
				{
					processContentSet = new XmlCompatibilityReader.ProcessContentSet(namespaceName, this._reader);
					this._processContents.Add(namespaceName, processContentSet);
				}
				processContentSet.Add(elementName);
			}

			// Token: 0x06000CF7 RID: 3319 RVA: 0x00044090 File Offset: 0x00042E90
			public void PreserveElement(string namespaceName, string elementName)
			{
				if (this._preserveElements == null)
				{
					this._preserveElements = new Dictionary<string, XmlCompatibilityReader.PreserveItemSet>();
				}
				XmlCompatibilityReader.PreserveItemSet preserveItemSet;
				if (!this._preserveElements.TryGetValue(namespaceName, out preserveItemSet))
				{
					preserveItemSet = new XmlCompatibilityReader.PreserveItemSet(namespaceName, this._reader);
					this._preserveElements.Add(namespaceName, preserveItemSet);
				}
				preserveItemSet.Add(elementName);
			}

			// Token: 0x06000CF8 RID: 3320 RVA: 0x000440E4 File Offset: 0x00042EE4
			public void PreserveAttribute(string namespaceName, string attributeName)
			{
				if (this._preserveAttributes == null)
				{
					this._preserveAttributes = new Dictionary<string, XmlCompatibilityReader.PreserveItemSet>();
				}
				XmlCompatibilityReader.PreserveItemSet preserveItemSet;
				if (!this._preserveAttributes.TryGetValue(namespaceName, out preserveItemSet))
				{
					preserveItemSet = new XmlCompatibilityReader.PreserveItemSet(namespaceName, this._reader);
					this._preserveAttributes.Add(namespaceName, preserveItemSet);
				}
				preserveItemSet.Add(attributeName);
			}

			// Token: 0x06000CF9 RID: 3321 RVA: 0x00044138 File Offset: 0x00042F38
			public void Verify()
			{
				if (this._processContents != null)
				{
					foreach (string text in this._processContents.Keys)
					{
						if (!this.IsIgnorableAtCurrentScope(text))
						{
							this._reader.Error(SR.Get("XCRNSProcessContentNotIgnorable"), new object[]
							{
								text
							});
						}
					}
				}
				if (this._preserveElements != null)
				{
					foreach (string text2 in this._preserveElements.Keys)
					{
						if (!this.IsIgnorableAtCurrentScope(text2))
						{
							this._reader.Error(SR.Get("XCRNSPreserveNotIgnorable"), new object[]
							{
								text2
							});
						}
					}
				}
				if (this._preserveAttributes != null)
				{
					foreach (string text3 in this._preserveAttributes.Keys)
					{
						if (!this.IsIgnorableAtCurrentScope(text3))
						{
							this._reader.Error(SR.Get("XCRNSPreserveNotIgnorable"), new object[]
							{
								text3
							});
						}
					}
				}
			}

			// Token: 0x0400056D RID: 1389
			private XmlCompatibilityReader.CompatibilityScope _previous;

			// Token: 0x0400056E RID: 1390
			private int _depth;

			// Token: 0x0400056F RID: 1391
			private bool _fallbackSeen;

			// Token: 0x04000570 RID: 1392
			private bool _inAlternateContent;

			// Token: 0x04000571 RID: 1393
			private bool _inProcessContent;

			// Token: 0x04000572 RID: 1394
			private bool _choiceTaken;

			// Token: 0x04000573 RID: 1395
			private bool _choiceSeen;

			// Token: 0x04000574 RID: 1396
			private XmlCompatibilityReader _reader;

			// Token: 0x04000575 RID: 1397
			private Dictionary<string, object> _ignorables;

			// Token: 0x04000576 RID: 1398
			private Dictionary<string, XmlCompatibilityReader.ProcessContentSet> _processContents;

			// Token: 0x04000577 RID: 1399
			private Dictionary<string, XmlCompatibilityReader.PreserveItemSet> _preserveElements;

			// Token: 0x04000578 RID: 1400
			private Dictionary<string, XmlCompatibilityReader.PreserveItemSet> _preserveAttributes;
		}

		// Token: 0x02000128 RID: 296
		private class ProcessContentSet
		{
			// Token: 0x06000CFA RID: 3322 RVA: 0x0004429C File Offset: 0x0004309C
			public ProcessContentSet(string namespaceName, XmlCompatibilityReader reader)
			{
				this._namespaceName = namespaceName;
				this._reader = reader;
			}

			// Token: 0x06000CFB RID: 3323 RVA: 0x000442B2 File Offset: 0x000430B2
			public bool ShouldProcessContent(string elementName)
			{
				return this._all || (this._names != null && this._names.ContainsKey(elementName));
			}

			// Token: 0x06000CFC RID: 3324 RVA: 0x000442D4 File Offset: 0x000430D4
			public void Add(string elementName)
			{
				if (this.ShouldProcessContent(elementName))
				{
					if (elementName == "*")
					{
						this._reader.Error(SR.Get("XCRDuplicateWildcardProcessContent"), new object[]
						{
							this._namespaceName
						});
					}
					else
					{
						this._reader.Error(SR.Get("XCRDuplicateProcessContent"), new object[]
						{
							this._namespaceName,
							elementName
						});
					}
				}
				if (!(elementName == "*"))
				{
					if (this._names == null)
					{
						this._names = new Dictionary<string, object>();
					}
					this._names[elementName] = null;
					return;
				}
				if (this._names != null)
				{
					this._reader.Error(SR.Get("XCRInvalidProcessContent"), new object[]
					{
						this._namespaceName
					});
					return;
				}
				this._all = true;
			}

			// Token: 0x04000579 RID: 1401
			private bool _all;

			// Token: 0x0400057A RID: 1402
			private string _namespaceName;

			// Token: 0x0400057B RID: 1403
			private XmlCompatibilityReader _reader;

			// Token: 0x0400057C RID: 1404
			private Dictionary<string, object> _names;
		}

		// Token: 0x02000129 RID: 297
		private class PreserveItemSet
		{
			// Token: 0x06000CFD RID: 3325 RVA: 0x000443A7 File Offset: 0x000431A7
			public PreserveItemSet(string namespaceName, XmlCompatibilityReader reader)
			{
				this._namespaceName = namespaceName;
				this._reader = reader;
			}

			// Token: 0x06000CFE RID: 3326 RVA: 0x000443BD File Offset: 0x000431BD
			public bool ShouldPreserveItem(string itemName)
			{
				return this._all || (this._names != null && this._names.ContainsKey(itemName));
			}

			// Token: 0x06000CFF RID: 3327 RVA: 0x000443E0 File Offset: 0x000431E0
			public void Add(string itemName)
			{
				if (this.ShouldPreserveItem(itemName))
				{
					if (itemName == "*")
					{
						this._reader.Error(SR.Get("XCRDuplicateWildcardPreserve"), new object[]
						{
							this._namespaceName
						});
					}
					else
					{
						this._reader.Error(SR.Get("XCRDuplicatePreserve"), new object[]
						{
							itemName,
							this._namespaceName
						});
					}
				}
				if (!(itemName == "*"))
				{
					if (this._names == null)
					{
						this._names = new Dictionary<string, string>();
					}
					this._names.Add(itemName, itemName);
					return;
				}
				if (this._names != null)
				{
					this._reader.Error(SR.Get("XCRInvalidPreserve"), new object[]
					{
						this._namespaceName
					});
					return;
				}
				this._all = true;
			}

			// Token: 0x0400057D RID: 1405
			private bool _all;

			// Token: 0x0400057E RID: 1406
			private string _namespaceName;

			// Token: 0x0400057F RID: 1407
			private XmlCompatibilityReader _reader;

			// Token: 0x04000580 RID: 1408
			private Dictionary<string, string> _names;
		}
	}
}
