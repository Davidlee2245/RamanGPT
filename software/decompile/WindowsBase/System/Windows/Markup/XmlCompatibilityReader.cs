using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml;
using MS.Internal.WindowsBase;

namespace System.Windows.Markup
{
	// Token: 0x020001B5 RID: 437
	[FriendAccessAllowed]
	internal sealed class XmlCompatibilityReader : XmlWrappingReader
	{
		// Token: 0x060010B0 RID: 4272 RVA: 0x0005C98C File Offset: 0x0005AF8C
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

		// Token: 0x060010B1 RID: 4273 RVA: 0x0005CAF5 File Offset: 0x0005B0F5
		public XmlCompatibilityReader(XmlReader baseReader, IsXmlNamespaceSupportedCallback isXmlNamespaceSupported) : this(baseReader)
		{
			this._namespaceCallback = isXmlNamespaceSupported;
		}

		// Token: 0x060010B2 RID: 4274 RVA: 0x0005CB08 File Offset: 0x0005B108
		public XmlCompatibilityReader(XmlReader baseReader, IsXmlNamespaceSupportedCallback isXmlNamespaceSupported, IEnumerable<string> supportedNamespaces) : this(baseReader, isXmlNamespaceSupported)
		{
			foreach (string text in supportedNamespaces)
			{
				this.AddKnownNamespace(text);
				this._namespaceMap[text] = text;
			}
		}

		// Token: 0x060010B3 RID: 4275 RVA: 0x0005CB68 File Offset: 0x0005B168
		public XmlCompatibilityReader(XmlReader baseReader, IEnumerable<string> supportedNamespaces) : this(baseReader, null, supportedNamespaces)
		{
		}

		// Token: 0x060010B4 RID: 4276 RVA: 0x0005CB74 File Offset: 0x0005B174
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

		// Token: 0x060010B5 RID: 4277 RVA: 0x0005CC68 File Offset: 0x0005B268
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

		// Token: 0x060010B6 RID: 4278 RVA: 0x0005CCD8 File Offset: 0x0005B2D8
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

		// Token: 0x060010B7 RID: 4279 RVA: 0x0005CE20 File Offset: 0x0005B420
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

		// Token: 0x060010B8 RID: 4280 RVA: 0x0005CEDC File Offset: 0x0005B4DC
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

		// Token: 0x060010B9 RID: 4281 RVA: 0x0005CF24 File Offset: 0x0005B524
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

		// Token: 0x060010BA RID: 4282 RVA: 0x0005CF6C File Offset: 0x0005B56C
		public override string GetAttribute(string localName, string namespaceURI)
		{
			string result = null;
			if (this._ignoredAttributeCount == 0 || !this.ShouldIgnoreNamespace(namespaceURI))
			{
				result = base.Reader.GetAttribute(localName, namespaceURI);
			}
			return result;
		}

		// Token: 0x060010BB RID: 4283 RVA: 0x0005CF9C File Offset: 0x0005B59C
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

		// Token: 0x060010BC RID: 4284 RVA: 0x0005D008 File Offset: 0x0005B608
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

		// Token: 0x060010BD RID: 4285 RVA: 0x0005D05C File Offset: 0x0005B65C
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

		// Token: 0x060010BE RID: 4286 RVA: 0x0005D0AA File Offset: 0x0005B6AA
		public override bool MoveToFirstAttribute()
		{
			bool hasAttributes = this.HasAttributes;
			if (hasAttributes)
			{
				this.MoveToAttribute(0);
			}
			return hasAttributes;
		}

		// Token: 0x060010BF RID: 4287 RVA: 0x0005D0BC File Offset: 0x0005B6BC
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

		// Token: 0x060010C0 RID: 4288 RVA: 0x0005D108 File Offset: 0x0005B708
		public override string LookupNamespace(string prefix)
		{
			string text = base.Reader.LookupNamespace(prefix);
			if (text != null)
			{
				text = this.GetMappedNamespace(text);
			}
			return text;
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x060010C1 RID: 4289 RVA: 0x0005D130 File Offset: 0x0005B730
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

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x060010C2 RID: 4290 RVA: 0x0005D196 File Offset: 0x0005B796
		public override string NamespaceURI
		{
			get
			{
				return this.GetMappedNamespace(base.Reader.NamespaceURI);
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x060010C3 RID: 4291 RVA: 0x0005D1A9 File Offset: 0x0005B7A9
		public override int Depth
		{
			get
			{
				return base.Reader.Depth - this._depthOffset;
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x060010C4 RID: 4292 RVA: 0x0005D1BD File Offset: 0x0005B7BD
		public override bool HasAttributes
		{
			get
			{
				return this.AttributeCount != 0;
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x060010C5 RID: 4293 RVA: 0x0005D1C8 File Offset: 0x0005B7C8
		public override int AttributeCount
		{
			get
			{
				return base.Reader.AttributeCount - this._ignoredAttributeCount;
			}
		}

		// Token: 0x17000305 RID: 773
		// (set) Token: 0x060010C6 RID: 4294 RVA: 0x0005D1DC File Offset: 0x0005B7DC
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

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x060010C7 RID: 4295 RVA: 0x0005D200 File Offset: 0x0005B800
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

		// Token: 0x060010C8 RID: 4296 RVA: 0x0005D22A File Offset: 0x0005B82A
		private void SaveReaderPosition()
		{
			this._inAttribute = (base.Reader.NodeType == XmlNodeType.Attribute);
			this._currentName = base.Reader.Name;
		}

		// Token: 0x060010C9 RID: 4297 RVA: 0x0005D251 File Offset: 0x0005B851
		private void RestoreReaderPosition()
		{
			if (this._inAttribute)
			{
				base.Reader.MoveToAttribute(this._currentName);
				return;
			}
			base.Reader.MoveToElement();
		}

		// Token: 0x060010CA RID: 4298 RVA: 0x0005D27C File Offset: 0x0005B87C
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

		// Token: 0x060010CB RID: 4299 RVA: 0x0005D2AC File Offset: 0x0005B8AC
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

		// Token: 0x060010CC RID: 4300 RVA: 0x0005D351 File Offset: 0x0005B951
		private bool IsSubsumingNamespace(string namespaceName)
		{
			return this._subsumingNamespaces != null && this._subsumingNamespaces.ContainsKey(namespaceName);
		}

		// Token: 0x060010CD RID: 4301 RVA: 0x0005D369 File Offset: 0x0005B969
		private void AddSubsumingNamespace(string namespaceName)
		{
			if (this._subsumingNamespaces == null)
			{
				this._subsumingNamespaces = new Dictionary<string, object>();
			}
			this._subsumingNamespaces[namespaceName] = null;
		}

		// Token: 0x060010CE RID: 4302 RVA: 0x0005D38B File Offset: 0x0005B98B
		private bool IsNamespaceKnown(string namespaceName)
		{
			return this._knownNamespaces != null && this._knownNamespaces.ContainsKey(namespaceName);
		}

		// Token: 0x060010CF RID: 4303 RVA: 0x0005D3A3 File Offset: 0x0005B9A3
		private void AddKnownNamespace(string namespaceName)
		{
			if (this._knownNamespaces == null)
			{
				this._knownNamespaces = new Dictionary<string, object>();
			}
			this._knownNamespaces[namespaceName] = null;
		}

		// Token: 0x060010D0 RID: 4304 RVA: 0x0005D3C8 File Offset: 0x0005B9C8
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

		// Token: 0x060010D1 RID: 4305 RVA: 0x0005D3F8 File Offset: 0x0005B9F8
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

		// Token: 0x060010D2 RID: 4306 RVA: 0x0005D416 File Offset: 0x0005BA16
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

		// Token: 0x060010D3 RID: 4307 RVA: 0x0005D430 File Offset: 0x0005BA30
		private bool SkipToKnownAttribute()
		{
			bool flag;
			for (flag = true; flag && this.ShouldIgnoreNamespace(this.NamespaceURI); flag = base.Reader.MoveToNextAttribute())
			{
			}
			return flag;
		}

		// Token: 0x060010D4 RID: 4308 RVA: 0x0005D460 File Offset: 0x0005BA60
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

		// Token: 0x060010D5 RID: 4309 RVA: 0x0005D536 File Offset: 0x0005BB36
		private void ScanForEndCompatibility(int elementDepth)
		{
			if (elementDepth == this.Scope.Depth)
			{
				this.PopScope();
			}
		}

		// Token: 0x060010D6 RID: 4310 RVA: 0x0005D54C File Offset: 0x0005BB4C
		private void PushScope(int elementDepth)
		{
			if (this._compatibilityScope.Depth < elementDepth)
			{
				this._compatibilityScope = new XmlCompatibilityReader.CompatibilityScope(this._compatibilityScope, elementDepth, this);
			}
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x0005D56F File Offset: 0x0005BB6F
		private void PopScope()
		{
			this._compatibilityScope = this._compatibilityScope.Previous;
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x0005D584 File Offset: 0x0005BB84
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

		// Token: 0x060010D9 RID: 4313 RVA: 0x0005D620 File Offset: 0x0005BC20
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

		// Token: 0x060010DA RID: 4314 RVA: 0x0005D7FC File Offset: 0x0005BDFC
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

		// Token: 0x060010DB RID: 4315 RVA: 0x0005D918 File Offset: 0x0005BF18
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

		// Token: 0x060010DC RID: 4316 RVA: 0x0005D9DC File Offset: 0x0005BFDC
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

		// Token: 0x060010DD RID: 4317 RVA: 0x0005DA50 File Offset: 0x0005C050
		private void HandleProcessContent(int elementDepth)
		{
			this.PushScope(elementDepth);
			foreach (XmlCompatibilityReader.NamespaceElementPair namespaceElementPair in this.ParseContentToNamespaceElementPair(base.Reader.Value, this._processContent))
			{
				this.Scope.ProcessContent(namespaceElementPair.namespaceName, namespaceElementPair.itemName);
			}
		}

		// Token: 0x060010DE RID: 4318 RVA: 0x0005DAC8 File Offset: 0x0005C0C8
		private void HandlePreserveElements(int elementDepth)
		{
			this.PushScope(elementDepth);
			foreach (XmlCompatibilityReader.NamespaceElementPair namespaceElementPair in this.ParseContentToNamespaceElementPair(base.Reader.Value, this._preserveElements))
			{
				this.Scope.PreserveElement(namespaceElementPair.namespaceName, namespaceElementPair.itemName);
			}
		}

		// Token: 0x060010DF RID: 4319 RVA: 0x0005DB40 File Offset: 0x0005C140
		private void HandlePreserveAttributes(int elementDepth)
		{
			this.PushScope(elementDepth);
			foreach (XmlCompatibilityReader.NamespaceElementPair namespaceElementPair in this.ParseContentToNamespaceElementPair(base.Reader.Value, this._preserveAttributes))
			{
				this.Scope.PreserveAttribute(namespaceElementPair.namespaceName, namespaceElementPair.itemName);
			}
		}

		// Token: 0x060010E0 RID: 4320 RVA: 0x0005DBB8 File Offset: 0x0005C1B8
		private void Error(string message, params object[] args)
		{
			IXmlLineInfo xmlLineInfo = base.Reader as IXmlLineInfo;
			throw new XmlException(string.Format(CultureInfo.InvariantCulture, message, args), null, (xmlLineInfo == null) ? 1 : xmlLineInfo.LineNumber, (xmlLineInfo == null) ? 1 : xmlLineInfo.LinePosition);
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x060010E1 RID: 4321 RVA: 0x0005DBFB File Offset: 0x0005C1FB
		private XmlCompatibilityReader.CompatibilityScope Scope
		{
			get
			{
				return this._compatibilityScope;
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x060010E2 RID: 4322 RVA: 0x0005DC03 File Offset: 0x0005C203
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

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x060010E3 RID: 4323 RVA: 0x0005DC2E File Offset: 0x0005C22E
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

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x060010E4 RID: 4324 RVA: 0x0005DC59 File Offset: 0x0005C259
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

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x060010E5 RID: 4325 RVA: 0x0005DC84 File Offset: 0x0005C284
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

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x060010E6 RID: 4326 RVA: 0x0005DCAF File Offset: 0x0005C2AF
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

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x060010E7 RID: 4327 RVA: 0x0005DCDA File Offset: 0x0005C2DA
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

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x060010E8 RID: 4328 RVA: 0x0005DD05 File Offset: 0x0005C305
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

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x060010E9 RID: 4329 RVA: 0x0005DD30 File Offset: 0x0005C330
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

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x060010EA RID: 4330 RVA: 0x0005DD5B File Offset: 0x0005C35B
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

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x060010EB RID: 4331 RVA: 0x0005DD86 File Offset: 0x0005C386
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

		// Token: 0x040013B6 RID: 5046
		private bool _inAttribute;

		// Token: 0x040013B7 RID: 5047
		private string _currentName;

		// Token: 0x040013B8 RID: 5048
		private IsXmlNamespaceSupportedCallback _namespaceCallback;

		// Token: 0x040013B9 RID: 5049
		private Dictionary<string, object> _knownNamespaces;

		// Token: 0x040013BA RID: 5050
		private Dictionary<string, string> _namespaceMap = new Dictionary<string, string>();

		// Token: 0x040013BB RID: 5051
		private Dictionary<string, object> _subsumingNamespaces;

		// Token: 0x040013BC RID: 5052
		private Dictionary<string, HandleElementCallback> _elementHandler = new Dictionary<string, HandleElementCallback>();

		// Token: 0x040013BD RID: 5053
		private Dictionary<string, HandleAttributeCallback> _attributeHandler = new Dictionary<string, HandleAttributeCallback>();

		// Token: 0x040013BE RID: 5054
		private int _depthOffset;

		// Token: 0x040013BF RID: 5055
		private int _ignoredAttributeCount;

		// Token: 0x040013C0 RID: 5056
		private int _attributePosition;

		// Token: 0x040013C1 RID: 5057
		private string _compatibilityUri;

		// Token: 0x040013C2 RID: 5058
		private string _alternateContent;

		// Token: 0x040013C3 RID: 5059
		private string _choice;

		// Token: 0x040013C4 RID: 5060
		private string _fallback;

		// Token: 0x040013C5 RID: 5061
		private string _requires;

		// Token: 0x040013C6 RID: 5062
		private string _ignorable;

		// Token: 0x040013C7 RID: 5063
		private string _mustUnderstand;

		// Token: 0x040013C8 RID: 5064
		private string _processContent;

		// Token: 0x040013C9 RID: 5065
		private string _preserveElements;

		// Token: 0x040013CA RID: 5066
		private string _preserveAttributes;

		// Token: 0x040013CB RID: 5067
		private XmlCompatibilityReader.CompatibilityScope _compatibilityScope;

		// Token: 0x040013CC RID: 5068
		private bool isPreviousElementEmpty;

		// Token: 0x040013CD RID: 5069
		private int previousElementDepth;

		// Token: 0x040013CE RID: 5070
		private const string XmlnsDeclaration = "xmlns";

		// Token: 0x040013CF RID: 5071
		private const string MarkupCompatibilityURI = "http://schemas.openxmlformats.org/markup-compatibility/2006";

		// Token: 0x040013D0 RID: 5072
		private static string[] _predefinedNamespaces = new string[]
		{
			"http://www.w3.org/2000/xmlns/",
			"http://www.w3.org/XML/1998/namespace",
			"http://www.w3.org/2001/XMLSchema-instance",
			"http://schemas.openxmlformats.org/markup-compatibility/2006"
		};

		// Token: 0x02000329 RID: 809
		private struct NamespaceElementPair
		{
			// Token: 0x0600170C RID: 5900 RVA: 0x000623D6 File Offset: 0x000609D6
			public NamespaceElementPair(string namespaceName, string itemName)
			{
				this.namespaceName = namespaceName;
				this.itemName = itemName;
			}

			// Token: 0x04001A54 RID: 6740
			public string namespaceName;

			// Token: 0x04001A55 RID: 6741
			public string itemName;
		}

		// Token: 0x0200032A RID: 810
		private class CompatibilityScope
		{
			// Token: 0x0600170D RID: 5901 RVA: 0x000623E6 File Offset: 0x000609E6
			public CompatibilityScope(XmlCompatibilityReader.CompatibilityScope previous, int depth, XmlCompatibilityReader reader)
			{
				this._previous = previous;
				this._depth = depth;
				this._reader = reader;
			}

			// Token: 0x170003AC RID: 940
			// (get) Token: 0x0600170E RID: 5902 RVA: 0x00062403 File Offset: 0x00060A03
			public XmlCompatibilityReader.CompatibilityScope Previous
			{
				get
				{
					return this._previous;
				}
			}

			// Token: 0x170003AD RID: 941
			// (get) Token: 0x0600170F RID: 5903 RVA: 0x0006240B File Offset: 0x00060A0B
			public int Depth
			{
				get
				{
					return this._depth;
				}
			}

			// Token: 0x170003AE RID: 942
			// (get) Token: 0x06001710 RID: 5904 RVA: 0x00062414 File Offset: 0x00060A14
			// (set) Token: 0x06001711 RID: 5905 RVA: 0x00062447 File Offset: 0x00060A47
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

			// Token: 0x170003AF RID: 943
			// (get) Token: 0x06001712 RID: 5906 RVA: 0x00062470 File Offset: 0x00060A70
			// (set) Token: 0x06001713 RID: 5907 RVA: 0x000624A3 File Offset: 0x00060AA3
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

			// Token: 0x170003B0 RID: 944
			// (set) Token: 0x06001714 RID: 5908 RVA: 0x000624AC File Offset: 0x00060AAC
			public bool InProcessContent
			{
				set
				{
					this._inProcessContent = value;
				}
			}

			// Token: 0x170003B1 RID: 945
			// (get) Token: 0x06001715 RID: 5909 RVA: 0x000624B8 File Offset: 0x00060AB8
			// (set) Token: 0x06001716 RID: 5910 RVA: 0x000624EB File Offset: 0x00060AEB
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

			// Token: 0x170003B2 RID: 946
			// (get) Token: 0x06001717 RID: 5911 RVA: 0x00062514 File Offset: 0x00060B14
			// (set) Token: 0x06001718 RID: 5912 RVA: 0x00062547 File Offset: 0x00060B47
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

			// Token: 0x06001719 RID: 5913 RVA: 0x00062570 File Offset: 0x00060B70
			public bool CanIgnore(string namespaceName)
			{
				bool flag = this.IsIgnorableAtCurrentScope(namespaceName);
				if (!flag && this._previous != null)
				{
					flag = this._previous.CanIgnore(namespaceName);
				}
				return flag;
			}

			// Token: 0x0600171A RID: 5914 RVA: 0x0006259E File Offset: 0x00060B9E
			public bool IsIgnorableAtCurrentScope(string namespaceName)
			{
				return this._ignorables != null && this._ignorables.ContainsKey(namespaceName);
			}

			// Token: 0x0600171B RID: 5915 RVA: 0x000625B8 File Offset: 0x00060BB8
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

			// Token: 0x0600171C RID: 5916 RVA: 0x00062600 File Offset: 0x00060C00
			public void Ignorable(string namespaceName)
			{
				if (this._ignorables == null)
				{
					this._ignorables = new Dictionary<string, object>();
				}
				this._ignorables[namespaceName] = null;
			}

			// Token: 0x0600171D RID: 5917 RVA: 0x00062624 File Offset: 0x00060C24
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

			// Token: 0x0600171E RID: 5918 RVA: 0x00062678 File Offset: 0x00060C78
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

			// Token: 0x0600171F RID: 5919 RVA: 0x000626CC File Offset: 0x00060CCC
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

			// Token: 0x06001720 RID: 5920 RVA: 0x00062720 File Offset: 0x00060D20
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

			// Token: 0x04001A56 RID: 6742
			private XmlCompatibilityReader.CompatibilityScope _previous;

			// Token: 0x04001A57 RID: 6743
			private int _depth;

			// Token: 0x04001A58 RID: 6744
			private bool _fallbackSeen;

			// Token: 0x04001A59 RID: 6745
			private bool _inAlternateContent;

			// Token: 0x04001A5A RID: 6746
			private bool _inProcessContent;

			// Token: 0x04001A5B RID: 6747
			private bool _choiceTaken;

			// Token: 0x04001A5C RID: 6748
			private bool _choiceSeen;

			// Token: 0x04001A5D RID: 6749
			private XmlCompatibilityReader _reader;

			// Token: 0x04001A5E RID: 6750
			private Dictionary<string, object> _ignorables;

			// Token: 0x04001A5F RID: 6751
			private Dictionary<string, XmlCompatibilityReader.ProcessContentSet> _processContents;

			// Token: 0x04001A60 RID: 6752
			private Dictionary<string, XmlCompatibilityReader.PreserveItemSet> _preserveElements;

			// Token: 0x04001A61 RID: 6753
			private Dictionary<string, XmlCompatibilityReader.PreserveItemSet> _preserveAttributes;
		}

		// Token: 0x0200032B RID: 811
		private class ProcessContentSet
		{
			// Token: 0x06001721 RID: 5921 RVA: 0x00062884 File Offset: 0x00060E84
			public ProcessContentSet(string namespaceName, XmlCompatibilityReader reader)
			{
				this._namespaceName = namespaceName;
				this._reader = reader;
			}

			// Token: 0x06001722 RID: 5922 RVA: 0x0006289A File Offset: 0x00060E9A
			public bool ShouldProcessContent(string elementName)
			{
				return this._all || (this._names != null && this._names.ContainsKey(elementName));
			}

			// Token: 0x06001723 RID: 5923 RVA: 0x000628BC File Offset: 0x00060EBC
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

			// Token: 0x04001A62 RID: 6754
			private bool _all;

			// Token: 0x04001A63 RID: 6755
			private string _namespaceName;

			// Token: 0x04001A64 RID: 6756
			private XmlCompatibilityReader _reader;

			// Token: 0x04001A65 RID: 6757
			private Dictionary<string, object> _names;
		}

		// Token: 0x0200032C RID: 812
		private class PreserveItemSet
		{
			// Token: 0x06001724 RID: 5924 RVA: 0x0006298F File Offset: 0x00060F8F
			public PreserveItemSet(string namespaceName, XmlCompatibilityReader reader)
			{
				this._namespaceName = namespaceName;
				this._reader = reader;
			}

			// Token: 0x06001725 RID: 5925 RVA: 0x000629A5 File Offset: 0x00060FA5
			public bool ShouldPreserveItem(string itemName)
			{
				return this._all || (this._names != null && this._names.ContainsKey(itemName));
			}

			// Token: 0x06001726 RID: 5926 RVA: 0x000629C8 File Offset: 0x00060FC8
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

			// Token: 0x04001A66 RID: 6758
			private bool _all;

			// Token: 0x04001A67 RID: 6759
			private string _namespaceName;

			// Token: 0x04001A68 RID: 6760
			private XmlCompatibilityReader _reader;

			// Token: 0x04001A69 RID: 6761
			private Dictionary<string, string> _names;
		}
	}
}
