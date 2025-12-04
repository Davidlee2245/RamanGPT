using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x020001D7 RID: 471
	internal sealed class XmlValidatingReaderImpl : XmlReader, IXmlLineInfo, IXmlNamespaceResolver
	{
		// Token: 0x0600148C RID: 5260 RVA: 0x000CF210 File Offset: 0x000CDE10
		internal XmlValidatingReaderImpl(XmlReader reader)
		{
			XmlAsyncCheckReader xmlAsyncCheckReader = reader as XmlAsyncCheckReader;
			if (xmlAsyncCheckReader != null)
			{
				reader = xmlAsyncCheckReader.CoreReader;
			}
			this._outerReader = this;
			this._coreReader = reader;
			this._coreReaderNSResolver = (reader as IXmlNamespaceResolver);
			this._coreReaderImpl = (reader as XmlTextReaderImpl);
			if (this._coreReaderImpl == null)
			{
				XmlTextReader xmlTextReader = reader as XmlTextReader;
				if (xmlTextReader != null)
				{
					this._coreReaderImpl = xmlTextReader.Impl;
				}
			}
			if (this._coreReaderImpl == null)
			{
				throw new ArgumentException(SR.Arg_ExpectingXmlTextReader, "reader");
			}
			this._coreReaderImpl.EntityHandling = EntityHandling.ExpandEntities;
			this._coreReaderImpl.XmlValidatingReaderCompatibilityMode = true;
			this._processIdentityConstraints = true;
			this._schemaCollection = new XmlSchemaCollection(this._coreReader.NameTable);
			this._schemaCollection.XmlResolver = this.GetResolver();
			this._eventHandling = new XmlValidatingReaderImpl.ValidationEventHandling(this);
			this._coreReaderImpl.ValidationEventHandling = this._eventHandling;
			this._coreReaderImpl.OnDefaultAttributeUse = new XmlTextReaderImpl.OnDefaultAttributeUseDelegate(this.ValidateDefaultAttributeOnUse);
			this._validationType = ValidationType.Auto;
			this.SetupValidation(ValidationType.Auto);
		}

		// Token: 0x0600148D RID: 5261 RVA: 0x000CF320 File Offset: 0x000CDF20
		internal XmlValidatingReaderImpl(string xmlFragment, XmlNodeType fragType, XmlParserContext context) : this(new XmlTextReader(xmlFragment, fragType, context))
		{
			if (this._coreReader.BaseURI.Length > 0)
			{
				this._validator.BaseUri = this.GetResolver().ResolveUri(null, this._coreReader.BaseURI);
			}
			if (context != null)
			{
				this._parsingFunction = XmlValidatingReaderImpl.ParsingFunction.ParseDtdFromContext;
				this._parserContext = context;
			}
		}

		// Token: 0x0600148E RID: 5262 RVA: 0x000CF384 File Offset: 0x000CDF84
		internal XmlValidatingReaderImpl(Stream xmlFragment, XmlNodeType fragType, XmlParserContext context) : this(new XmlTextReader(xmlFragment, fragType, context))
		{
			if (this._coreReader.BaseURI.Length > 0)
			{
				this._validator.BaseUri = this.GetResolver().ResolveUri(null, this._coreReader.BaseURI);
			}
			if (context != null)
			{
				this._parsingFunction = XmlValidatingReaderImpl.ParsingFunction.ParseDtdFromContext;
				this._parserContext = context;
			}
		}

		// Token: 0x0600148F RID: 5263 RVA: 0x000CF3E8 File Offset: 0x000CDFE8
		internal XmlValidatingReaderImpl(XmlReader reader, ValidationEventHandler settingsEventHandler, bool processIdentityConstraints)
		{
			XmlAsyncCheckReader xmlAsyncCheckReader = reader as XmlAsyncCheckReader;
			if (xmlAsyncCheckReader != null)
			{
				reader = xmlAsyncCheckReader.CoreReader;
			}
			this._outerReader = this;
			this._coreReader = reader;
			this._coreReaderImpl = (reader as XmlTextReaderImpl);
			if (this._coreReaderImpl == null)
			{
				XmlTextReader xmlTextReader = reader as XmlTextReader;
				if (xmlTextReader != null)
				{
					this._coreReaderImpl = xmlTextReader.Impl;
				}
			}
			if (this._coreReaderImpl == null)
			{
				throw new ArgumentException(SR.Arg_ExpectingXmlTextReader, "reader");
			}
			this._coreReaderImpl.XmlValidatingReaderCompatibilityMode = true;
			this._coreReaderNSResolver = (reader as IXmlNamespaceResolver);
			this._processIdentityConstraints = processIdentityConstraints;
			this._schemaCollection = new XmlSchemaCollection(this._coreReader.NameTable);
			this._schemaCollection.XmlResolver = this.GetResolver();
			this._eventHandling = new XmlValidatingReaderImpl.ValidationEventHandling(this);
			if (settingsEventHandler != null)
			{
				this._eventHandling.AddHandler(settingsEventHandler);
			}
			this._coreReaderImpl.ValidationEventHandling = this._eventHandling;
			this._coreReaderImpl.OnDefaultAttributeUse = new XmlTextReaderImpl.OnDefaultAttributeUseDelegate(this.ValidateDefaultAttributeOnUse);
			this._validationType = ValidationType.DTD;
			this.SetupValidation(ValidationType.DTD);
		}

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x06001490 RID: 5264 RVA: 0x000CF4FC File Offset: 0x000CE0FC
		public override XmlReaderSettings Settings
		{
			get
			{
				XmlReaderSettings xmlReaderSettings;
				if (this._coreReaderImpl.V1Compat)
				{
					xmlReaderSettings = null;
				}
				else
				{
					xmlReaderSettings = this._coreReader.Settings;
				}
				if (xmlReaderSettings != null)
				{
					xmlReaderSettings = xmlReaderSettings.Clone();
				}
				else
				{
					xmlReaderSettings = new XmlReaderSettings();
				}
				xmlReaderSettings.ValidationType = ValidationType.DTD;
				if (!this._processIdentityConstraints)
				{
					xmlReaderSettings.ValidationFlags &= ~XmlSchemaValidationFlags.ProcessIdentityConstraints;
				}
				xmlReaderSettings.ReadOnly = true;
				return xmlReaderSettings;
			}
		}

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x06001491 RID: 5265 RVA: 0x000CF55E File Offset: 0x000CE15E
		public override XmlNodeType NodeType
		{
			get
			{
				return this._coreReader.NodeType;
			}
		}

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x06001492 RID: 5266 RVA: 0x000CF56B File Offset: 0x000CE16B
		public override string Name
		{
			get
			{
				return this._coreReader.Name;
			}
		}

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x06001493 RID: 5267 RVA: 0x000CF578 File Offset: 0x000CE178
		public override string LocalName
		{
			get
			{
				return this._coreReader.LocalName;
			}
		}

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x06001494 RID: 5268 RVA: 0x000CF585 File Offset: 0x000CE185
		public override string NamespaceURI
		{
			get
			{
				return this._coreReader.NamespaceURI;
			}
		}

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x06001495 RID: 5269 RVA: 0x000CF592 File Offset: 0x000CE192
		public override string Prefix
		{
			get
			{
				return this._coreReader.Prefix;
			}
		}

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x06001496 RID: 5270 RVA: 0x000CF59F File Offset: 0x000CE19F
		public override bool HasValue
		{
			get
			{
				return this._coreReader.HasValue;
			}
		}

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x06001497 RID: 5271 RVA: 0x000CF5AC File Offset: 0x000CE1AC
		public override string Value
		{
			get
			{
				return this._coreReader.Value;
			}
		}

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x06001498 RID: 5272 RVA: 0x000CF5B9 File Offset: 0x000CE1B9
		public override int Depth
		{
			get
			{
				return this._coreReader.Depth;
			}
		}

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x06001499 RID: 5273 RVA: 0x000CF5C6 File Offset: 0x000CE1C6
		public override string BaseURI
		{
			get
			{
				return this._coreReader.BaseURI;
			}
		}

		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x0600149A RID: 5274 RVA: 0x000CF5D3 File Offset: 0x000CE1D3
		public override bool IsEmptyElement
		{
			get
			{
				return this._coreReader.IsEmptyElement;
			}
		}

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x0600149B RID: 5275 RVA: 0x000CF5E0 File Offset: 0x000CE1E0
		public override bool IsDefault
		{
			get
			{
				return this._coreReader.IsDefault;
			}
		}

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x0600149C RID: 5276 RVA: 0x000CF5ED File Offset: 0x000CE1ED
		public override char QuoteChar
		{
			get
			{
				return this._coreReader.QuoteChar;
			}
		}

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x0600149D RID: 5277 RVA: 0x000CF5FA File Offset: 0x000CE1FA
		public override XmlSpace XmlSpace
		{
			get
			{
				return this._coreReader.XmlSpace;
			}
		}

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x0600149E RID: 5278 RVA: 0x000CF607 File Offset: 0x000CE207
		public override string XmlLang
		{
			get
			{
				return this._coreReader.XmlLang;
			}
		}

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x0600149F RID: 5279 RVA: 0x000CF614 File Offset: 0x000CE214
		public override ReadState ReadState
		{
			get
			{
				if (this._parsingFunction != XmlValidatingReaderImpl.ParsingFunction.Init)
				{
					return this._coreReader.ReadState;
				}
				return ReadState.Initial;
			}
		}

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x060014A0 RID: 5280 RVA: 0x000CF62C File Offset: 0x000CE22C
		public override bool EOF
		{
			get
			{
				return this._coreReader.EOF;
			}
		}

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x060014A1 RID: 5281 RVA: 0x000CF639 File Offset: 0x000CE239
		public override XmlNameTable NameTable
		{
			get
			{
				return this._coreReader.NameTable;
			}
		}

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x060014A2 RID: 5282 RVA: 0x000CF646 File Offset: 0x000CE246
		internal Encoding Encoding
		{
			get
			{
				return this._coreReaderImpl.Encoding;
			}
		}

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x060014A3 RID: 5283 RVA: 0x000CF653 File Offset: 0x000CE253
		public override int AttributeCount
		{
			get
			{
				return this._coreReader.AttributeCount;
			}
		}

		// Token: 0x060014A4 RID: 5284 RVA: 0x000CF660 File Offset: 0x000CE260
		public override string GetAttribute(string name)
		{
			return this._coreReader.GetAttribute(name);
		}

		// Token: 0x060014A5 RID: 5285 RVA: 0x000CF66E File Offset: 0x000CE26E
		public override string GetAttribute(string localName, string namespaceURI)
		{
			return this._coreReader.GetAttribute(localName, namespaceURI);
		}

		// Token: 0x060014A6 RID: 5286 RVA: 0x000CF67D File Offset: 0x000CE27D
		public override string GetAttribute(int i)
		{
			return this._coreReader.GetAttribute(i);
		}

		// Token: 0x060014A7 RID: 5287 RVA: 0x000CF68B File Offset: 0x000CE28B
		public override bool MoveToAttribute(string name)
		{
			if (!this._coreReader.MoveToAttribute(name))
			{
				return false;
			}
			this._parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			return true;
		}

		// Token: 0x060014A8 RID: 5288 RVA: 0x000CF6A5 File Offset: 0x000CE2A5
		public override bool MoveToAttribute(string localName, string namespaceURI)
		{
			if (!this._coreReader.MoveToAttribute(localName, namespaceURI))
			{
				return false;
			}
			this._parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			return true;
		}

		// Token: 0x060014A9 RID: 5289 RVA: 0x000CF6C0 File Offset: 0x000CE2C0
		public override void MoveToAttribute(int i)
		{
			this._coreReader.MoveToAttribute(i);
			this._parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
		}

		// Token: 0x060014AA RID: 5290 RVA: 0x000CF6D5 File Offset: 0x000CE2D5
		public override bool MoveToFirstAttribute()
		{
			if (!this._coreReader.MoveToFirstAttribute())
			{
				return false;
			}
			this._parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			return true;
		}

		// Token: 0x060014AB RID: 5291 RVA: 0x000CF6EE File Offset: 0x000CE2EE
		public override bool MoveToNextAttribute()
		{
			if (!this._coreReader.MoveToNextAttribute())
			{
				return false;
			}
			this._parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			return true;
		}

		// Token: 0x060014AC RID: 5292 RVA: 0x000CF707 File Offset: 0x000CE307
		public override bool MoveToElement()
		{
			if (!this._coreReader.MoveToElement())
			{
				return false;
			}
			this._parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			return true;
		}

		// Token: 0x060014AD RID: 5293 RVA: 0x000CF720 File Offset: 0x000CE320
		public override bool Read()
		{
			switch (this._parsingFunction)
			{
			case XmlValidatingReaderImpl.ParsingFunction.Read:
				break;
			case XmlValidatingReaderImpl.ParsingFunction.Init:
				this._parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				if (this._coreReader.ReadState == ReadState.Interactive)
				{
					this.ProcessCoreReaderEvent();
					return true;
				}
				break;
			case XmlValidatingReaderImpl.ParsingFunction.ParseDtdFromContext:
				this._parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				this.ParseDtdFromParserContext();
				break;
			case XmlValidatingReaderImpl.ParsingFunction.ResolveEntityInternally:
				this._parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				this.ResolveEntityInternally();
				break;
			case XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent:
				this._parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				this._readBinaryHelper.Finish();
				break;
			case XmlValidatingReaderImpl.ParsingFunction.ReaderClosed:
			case XmlValidatingReaderImpl.ParsingFunction.Error:
				return false;
			default:
				return false;
			}
			if (this._coreReader.Read())
			{
				this.ProcessCoreReaderEvent();
				return true;
			}
			this._validator.CompleteValidation();
			return false;
		}

		// Token: 0x060014AE RID: 5294 RVA: 0x000CF7CC File Offset: 0x000CE3CC
		public override void Close()
		{
			this._coreReader.Close();
			this._parsingFunction = XmlValidatingReaderImpl.ParsingFunction.ReaderClosed;
		}

		// Token: 0x060014AF RID: 5295 RVA: 0x000CF7E0 File Offset: 0x000CE3E0
		public override string LookupNamespace(string prefix)
		{
			return this._coreReaderImpl.LookupNamespace(prefix);
		}

		// Token: 0x060014B0 RID: 5296 RVA: 0x000CF7EE File Offset: 0x000CE3EE
		public override bool ReadAttributeValue()
		{
			if (this._parsingFunction == XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent)
			{
				this._parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				this._readBinaryHelper.Finish();
			}
			if (!this._coreReader.ReadAttributeValue())
			{
				return false;
			}
			this._parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			return true;
		}

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x060014B1 RID: 5297 RVA: 0x0007108E File Offset: 0x0006FC8E
		public override bool CanReadBinaryContent
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060014B2 RID: 5298 RVA: 0x000CF824 File Offset: 0x000CE424
		public override int ReadContentAsBase64(byte[] buffer, int index, int count)
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this._parsingFunction != XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent)
			{
				this._readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this._readBinaryHelper, this._outerReader);
			}
			this._parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			int result = this._readBinaryHelper.ReadContentAsBase64(buffer, index, count);
			this._parsingFunction = XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent;
			return result;
		}

		// Token: 0x060014B3 RID: 5299 RVA: 0x000CF87C File Offset: 0x000CE47C
		public override int ReadContentAsBinHex(byte[] buffer, int index, int count)
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this._parsingFunction != XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent)
			{
				this._readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this._readBinaryHelper, this._outerReader);
			}
			this._parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			int result = this._readBinaryHelper.ReadContentAsBinHex(buffer, index, count);
			this._parsingFunction = XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent;
			return result;
		}

		// Token: 0x060014B4 RID: 5300 RVA: 0x000CF8D4 File Offset: 0x000CE4D4
		public override int ReadElementContentAsBase64(byte[] buffer, int index, int count)
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this._parsingFunction != XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent)
			{
				this._readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this._readBinaryHelper, this._outerReader);
			}
			this._parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			int result = this._readBinaryHelper.ReadElementContentAsBase64(buffer, index, count);
			this._parsingFunction = XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent;
			return result;
		}

		// Token: 0x060014B5 RID: 5301 RVA: 0x000CF92C File Offset: 0x000CE52C
		public override int ReadElementContentAsBinHex(byte[] buffer, int index, int count)
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this._parsingFunction != XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent)
			{
				this._readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this._readBinaryHelper, this._outerReader);
			}
			this._parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			int result = this._readBinaryHelper.ReadElementContentAsBinHex(buffer, index, count);
			this._parsingFunction = XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent;
			return result;
		}

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x060014B6 RID: 5302 RVA: 0x0007108E File Offset: 0x0006FC8E
		public override bool CanResolveEntity
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060014B7 RID: 5303 RVA: 0x000CF982 File Offset: 0x000CE582
		public override void ResolveEntity()
		{
			if (this._parsingFunction == XmlValidatingReaderImpl.ParsingFunction.ResolveEntityInternally)
			{
				this._parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			}
			this._coreReader.ResolveEntity();
		}

		// Token: 0x170006F6 RID: 1782
		// (set) Token: 0x060014B8 RID: 5304 RVA: 0x000CF99F File Offset: 0x000CE59F
		internal XmlReader OuterReader
		{
			set
			{
				this._outerReader = value;
			}
		}

		// Token: 0x060014B9 RID: 5305 RVA: 0x000CF9A8 File Offset: 0x000CE5A8
		internal void MoveOffEntityReference()
		{
			if (this._outerReader.NodeType == XmlNodeType.EntityReference && this._parsingFunction != XmlValidatingReaderImpl.ParsingFunction.ResolveEntityInternally && !this._outerReader.Read())
			{
				throw new InvalidOperationException(SR.Xml_InvalidOperation);
			}
		}

		// Token: 0x060014BA RID: 5306 RVA: 0x000CF9D9 File Offset: 0x000CE5D9
		public override string ReadString()
		{
			this.MoveOffEntityReference();
			return base.ReadString();
		}

		// Token: 0x060014BB RID: 5307 RVA: 0x0007108E File Offset: 0x0006FC8E
		public bool HasLineInfo()
		{
			return true;
		}

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x060014BC RID: 5308 RVA: 0x000CF9E7 File Offset: 0x000CE5E7
		public int LineNumber
		{
			get
			{
				return ((IXmlLineInfo)this._coreReader).LineNumber;
			}
		}

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x060014BD RID: 5309 RVA: 0x000CF9F9 File Offset: 0x000CE5F9
		public int LinePosition
		{
			get
			{
				return ((IXmlLineInfo)this._coreReader).LinePosition;
			}
		}

		// Token: 0x060014BE RID: 5310 RVA: 0x000CFA0B File Offset: 0x000CE60B
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return this.GetNamespacesInScope(scope);
		}

		// Token: 0x060014BF RID: 5311 RVA: 0x000B2AF2 File Offset: 0x000B16F2
		string IXmlNamespaceResolver.LookupNamespace(string prefix)
		{
			return this.LookupNamespace(prefix);
		}

		// Token: 0x060014C0 RID: 5312 RVA: 0x000CFA14 File Offset: 0x000CE614
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			return this.LookupPrefix(namespaceName);
		}

		// Token: 0x060014C1 RID: 5313 RVA: 0x000CFA1D File Offset: 0x000CE61D
		internal IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return this._coreReaderNSResolver.GetNamespacesInScope(scope);
		}

		// Token: 0x060014C2 RID: 5314 RVA: 0x000CFA2B File Offset: 0x000CE62B
		internal string LookupPrefix(string namespaceName)
		{
			return this._coreReaderNSResolver.LookupPrefix(namespaceName);
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060014C3 RID: 5315 RVA: 0x000CFA39 File Offset: 0x000CE639
		// (remove) Token: 0x060014C4 RID: 5316 RVA: 0x000CFA47 File Offset: 0x000CE647
		internal event ValidationEventHandler ValidationEventHandler
		{
			add
			{
				this._eventHandling.AddHandler(value);
			}
			remove
			{
				this._eventHandling.RemoveHandler(value);
			}
		}

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x060014C5 RID: 5317 RVA: 0x000CFA58 File Offset: 0x000CE658
		internal object SchemaType
		{
			get
			{
				if (this._validationType == ValidationType.None)
				{
					return null;
				}
				XmlSchemaType xmlSchemaType = this._coreReaderImpl.InternalSchemaType as XmlSchemaType;
				if (xmlSchemaType != null && xmlSchemaType.QualifiedName.Namespace == "http://www.w3.org/2001/XMLSchema")
				{
					return xmlSchemaType.Datatype;
				}
				return this._coreReaderImpl.InternalSchemaType;
			}
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x060014C6 RID: 5318 RVA: 0x000CFAAC File Offset: 0x000CE6AC
		internal XmlReader Reader
		{
			get
			{
				return this._coreReader;
			}
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x060014C7 RID: 5319 RVA: 0x000CFAB4 File Offset: 0x000CE6B4
		internal XmlTextReaderImpl ReaderImpl
		{
			get
			{
				return this._coreReaderImpl;
			}
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x060014C8 RID: 5320 RVA: 0x000CFABC File Offset: 0x000CE6BC
		// (set) Token: 0x060014C9 RID: 5321 RVA: 0x000CFAC4 File Offset: 0x000CE6C4
		internal ValidationType ValidationType
		{
			get
			{
				return this._validationType;
			}
			set
			{
				if (this.ReadState != ReadState.Initial)
				{
					throw new InvalidOperationException(SR.Xml_InvalidOperation);
				}
				this._validationType = value;
				this.SetupValidation(value);
			}
		}

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x060014CA RID: 5322 RVA: 0x000CFAE7 File Offset: 0x000CE6E7
		internal XmlSchemaCollection Schemas
		{
			get
			{
				return this._schemaCollection;
			}
		}

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x060014CB RID: 5323 RVA: 0x000CFAEF File Offset: 0x000CE6EF
		// (set) Token: 0x060014CC RID: 5324 RVA: 0x000CFAFC File Offset: 0x000CE6FC
		internal EntityHandling EntityHandling
		{
			get
			{
				return this._coreReaderImpl.EntityHandling;
			}
			set
			{
				this._coreReaderImpl.EntityHandling = value;
			}
		}

		// Token: 0x170006FF RID: 1791
		// (set) Token: 0x060014CD RID: 5325 RVA: 0x000CFB0A File Offset: 0x000CE70A
		internal XmlResolver XmlResolver
		{
			set
			{
				this._coreReaderImpl.XmlResolver = value;
				this._validator.XmlResolver = value;
				this._schemaCollection.XmlResolver = value;
			}
		}

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x060014CE RID: 5326 RVA: 0x000CFB30 File Offset: 0x000CE730
		// (set) Token: 0x060014CF RID: 5327 RVA: 0x000CFB3D File Offset: 0x000CE73D
		internal bool Namespaces
		{
			get
			{
				return this._coreReaderImpl.Namespaces;
			}
			set
			{
				this._coreReaderImpl.Namespaces = value;
			}
		}

		// Token: 0x060014D0 RID: 5328 RVA: 0x000CFB4C File Offset: 0x000CE74C
		public object ReadTypedValue()
		{
			if (this._validationType == ValidationType.None)
			{
				return null;
			}
			XmlNodeType nodeType = this._outerReader.NodeType;
			if (nodeType != XmlNodeType.Element)
			{
				if (nodeType == XmlNodeType.Attribute)
				{
					return this._coreReaderImpl.InternalTypedValue;
				}
				if (nodeType == XmlNodeType.EndElement)
				{
					return null;
				}
				if (this._coreReaderImpl.V1Compat)
				{
					return null;
				}
				return this.Value;
			}
			else
			{
				if (this.SchemaType == null)
				{
					return null;
				}
				XmlSchemaDatatype xmlSchemaDatatype = (this.SchemaType is XmlSchemaDatatype) ? ((XmlSchemaDatatype)this.SchemaType) : ((XmlSchemaType)this.SchemaType).Datatype;
				if (xmlSchemaDatatype != null)
				{
					if (!this._outerReader.IsEmptyElement)
					{
						while (this._outerReader.Read())
						{
							XmlNodeType nodeType2 = this._outerReader.NodeType;
							if (nodeType2 != XmlNodeType.CDATA && nodeType2 != XmlNodeType.Text && nodeType2 != XmlNodeType.Whitespace && nodeType2 != XmlNodeType.SignificantWhitespace && nodeType2 != XmlNodeType.Comment && nodeType2 != XmlNodeType.ProcessingInstruction)
							{
								if (this._outerReader.NodeType != XmlNodeType.EndElement)
								{
									throw new XmlException(SR.Xml_InvalidNodeType, this._outerReader.NodeType.ToString());
								}
								goto IL_F0;
							}
						}
						throw new InvalidOperationException(SR.Xml_InvalidOperation);
					}
					IL_F0:
					return this._coreReaderImpl.InternalTypedValue;
				}
				return null;
			}
		}

		// Token: 0x060014D1 RID: 5329 RVA: 0x000CFC70 File Offset: 0x000CE870
		private void ParseDtdFromParserContext()
		{
			if (this._parserContext.DocTypeName == null || this._parserContext.DocTypeName.Length == 0)
			{
				return;
			}
			IDtdParser dtdParser = DtdParser.Create();
			XmlTextReaderImpl.DtdParserProxy adapter = new XmlTextReaderImpl.DtdParserProxy(this._coreReaderImpl);
			IDtdInfo dtdInfo = dtdParser.ParseFreeFloatingDtd(this._parserContext.BaseURI, this._parserContext.DocTypeName, this._parserContext.PublicId, this._parserContext.SystemId, this._parserContext.InternalSubset, adapter);
			this._coreReaderImpl.SetDtdInfo(dtdInfo);
			this.ValidateDtd();
		}

		// Token: 0x060014D2 RID: 5330 RVA: 0x000CFD00 File Offset: 0x000CE900
		private void ValidateDtd()
		{
			IDtdInfo dtdInfo = this._coreReaderImpl.DtdInfo;
			if (dtdInfo != null)
			{
				switch (this._validationType)
				{
				case ValidationType.None:
				case ValidationType.DTD:
					break;
				case ValidationType.Auto:
					this.SetupValidation(ValidationType.DTD);
					break;
				default:
					return;
				}
				this._validator.DtdInfo = dtdInfo;
			}
		}

		// Token: 0x060014D3 RID: 5331 RVA: 0x000CFD4C File Offset: 0x000CE94C
		private void ResolveEntityInternally()
		{
			int depth = this._coreReader.Depth;
			this._outerReader.ResolveEntity();
			while (this._outerReader.Read() && this._coreReader.Depth > depth)
			{
			}
		}

		// Token: 0x060014D4 RID: 5332 RVA: 0x000CFD8C File Offset: 0x000CE98C
		[MemberNotNull("_validator")]
		private void SetupValidation(ValidationType valType)
		{
			this._validator = BaseValidator.CreateInstance(valType, this, this._schemaCollection, this._eventHandling, this._processIdentityConstraints);
			XmlResolver resolver = this.GetResolver();
			this._validator.XmlResolver = resolver;
			if (this._outerReader.BaseURI.Length > 0)
			{
				this._validator.BaseUri = ((resolver == null) ? new Uri(this._outerReader.BaseURI, UriKind.RelativeOrAbsolute) : resolver.ResolveUri(null, this._outerReader.BaseURI));
			}
			this._coreReaderImpl.ValidationEventHandling = ((this._validationType == ValidationType.None) ? null : this._eventHandling);
		}

		// Token: 0x060014D5 RID: 5333 RVA: 0x000CFE30 File Offset: 0x000CEA30
		private XmlResolver GetResolver()
		{
			XmlResolver resolver = this._coreReaderImpl.GetResolver();
			if (resolver == null && !this._coreReaderImpl.IsResolverSet)
			{
				if (XmlValidatingReaderImpl.s_tempResolver == null)
				{
					XmlValidatingReaderImpl.s_tempResolver = new XmlUrlResolver();
				}
				return XmlValidatingReaderImpl.s_tempResolver;
			}
			return resolver;
		}

		// Token: 0x060014D6 RID: 5334 RVA: 0x000CFE74 File Offset: 0x000CEA74
		private void ProcessCoreReaderEvent()
		{
			XmlNodeType nodeType = this._coreReader.NodeType;
			if (nodeType != XmlNodeType.EntityReference)
			{
				if (nodeType == XmlNodeType.DocumentType)
				{
					this.ValidateDtd();
					return;
				}
				if (nodeType == XmlNodeType.Whitespace && (this._coreReader.Depth > 0 || this._coreReaderImpl.FragmentType != XmlNodeType.Document) && this._validator.PreserveWhitespace)
				{
					this._coreReaderImpl.ChangeCurrentNodeType(XmlNodeType.SignificantWhitespace);
				}
			}
			else
			{
				this._parsingFunction = XmlValidatingReaderImpl.ParsingFunction.ResolveEntityInternally;
			}
			this._coreReaderImpl.InternalSchemaType = null;
			this._coreReaderImpl.InternalTypedValue = null;
			this._validator.Validate();
		}

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x060014D7 RID: 5335 RVA: 0x000CFF05 File Offset: 0x000CEB05
		// (set) Token: 0x060014D8 RID: 5336 RVA: 0x000CFF0D File Offset: 0x000CEB0D
		internal BaseValidator Validator
		{
			get
			{
				return this._validator;
			}
			set
			{
				this._validator = value;
			}
		}

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x060014D9 RID: 5337 RVA: 0x000CFF16 File Offset: 0x000CEB16
		internal override XmlNamespaceManager NamespaceManager
		{
			get
			{
				return this._coreReaderImpl.NamespaceManager;
			}
		}

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x060014DA RID: 5338 RVA: 0x000CFF23 File Offset: 0x000CEB23
		internal bool StandAlone
		{
			get
			{
				return this._coreReaderImpl.StandAlone;
			}
		}

		// Token: 0x17000704 RID: 1796
		// (set) Token: 0x060014DB RID: 5339 RVA: 0x000CFF30 File Offset: 0x000CEB30
		internal object SchemaTypeObject
		{
			set
			{
				this._coreReaderImpl.InternalSchemaType = value;
			}
		}

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x060014DC RID: 5340 RVA: 0x000CFF3E File Offset: 0x000CEB3E
		// (set) Token: 0x060014DD RID: 5341 RVA: 0x000CFF4B File Offset: 0x000CEB4B
		internal object TypedValueObject
		{
			get
			{
				return this._coreReaderImpl.InternalTypedValue;
			}
			set
			{
				this._coreReaderImpl.InternalTypedValue = value;
			}
		}

		// Token: 0x060014DE RID: 5342 RVA: 0x000CFF59 File Offset: 0x000CEB59
		internal bool AddDefaultAttribute(SchemaAttDef attdef)
		{
			return this._coreReaderImpl.AddDefaultAttributeNonDtd(attdef);
		}

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x060014DF RID: 5343 RVA: 0x000CFF67 File Offset: 0x000CEB67
		internal override IDtdInfo DtdInfo
		{
			get
			{
				return this._coreReaderImpl.DtdInfo;
			}
		}

		// Token: 0x060014E0 RID: 5344 RVA: 0x000CFF74 File Offset: 0x000CEB74
		internal void ValidateDefaultAttributeOnUse(IDtdDefaultAttributeInfo defaultAttribute, XmlTextReaderImpl coreReader)
		{
			SchemaAttDef schemaAttDef = defaultAttribute as SchemaAttDef;
			if (schemaAttDef == null)
			{
				return;
			}
			SchemaInfo schemaInfo = coreReader.DtdInfo as SchemaInfo;
			if (schemaInfo == null)
			{
				return;
			}
			DtdValidator.CheckDefaultValue(schemaAttDef, schemaInfo, this._eventHandling, coreReader.BaseURI);
		}

		// Token: 0x060014E1 RID: 5345 RVA: 0x000CFFAF File Offset: 0x000CEBAF
		public override Task<string> GetValueAsync()
		{
			return this._coreReader.GetValueAsync();
		}

		// Token: 0x060014E2 RID: 5346 RVA: 0x000CFFBC File Offset: 0x000CEBBC
		public override Task<bool> ReadAsync()
		{
			XmlValidatingReaderImpl.<ReadAsync>d__142 <ReadAsync>d__;
			<ReadAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<ReadAsync>d__.<>4__this = this;
			<ReadAsync>d__.<>1__state = -1;
			<ReadAsync>d__.<>t__builder.Start<XmlValidatingReaderImpl.<ReadAsync>d__142>(ref <ReadAsync>d__);
			return <ReadAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060014E3 RID: 5347 RVA: 0x000D0000 File Offset: 0x000CEC00
		public override Task<int> ReadContentAsBase64Async(byte[] buffer, int index, int count)
		{
			XmlValidatingReaderImpl.<ReadContentAsBase64Async>d__143 <ReadContentAsBase64Async>d__;
			<ReadContentAsBase64Async>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ReadContentAsBase64Async>d__.<>4__this = this;
			<ReadContentAsBase64Async>d__.buffer = buffer;
			<ReadContentAsBase64Async>d__.index = index;
			<ReadContentAsBase64Async>d__.count = count;
			<ReadContentAsBase64Async>d__.<>1__state = -1;
			<ReadContentAsBase64Async>d__.<>t__builder.Start<XmlValidatingReaderImpl.<ReadContentAsBase64Async>d__143>(ref <ReadContentAsBase64Async>d__);
			return <ReadContentAsBase64Async>d__.<>t__builder.Task;
		}

		// Token: 0x060014E4 RID: 5348 RVA: 0x000D005C File Offset: 0x000CEC5C
		public override Task<int> ReadContentAsBinHexAsync(byte[] buffer, int index, int count)
		{
			XmlValidatingReaderImpl.<ReadContentAsBinHexAsync>d__144 <ReadContentAsBinHexAsync>d__;
			<ReadContentAsBinHexAsync>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ReadContentAsBinHexAsync>d__.<>4__this = this;
			<ReadContentAsBinHexAsync>d__.buffer = buffer;
			<ReadContentAsBinHexAsync>d__.index = index;
			<ReadContentAsBinHexAsync>d__.count = count;
			<ReadContentAsBinHexAsync>d__.<>1__state = -1;
			<ReadContentAsBinHexAsync>d__.<>t__builder.Start<XmlValidatingReaderImpl.<ReadContentAsBinHexAsync>d__144>(ref <ReadContentAsBinHexAsync>d__);
			return <ReadContentAsBinHexAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060014E5 RID: 5349 RVA: 0x000D00B8 File Offset: 0x000CECB8
		public override Task<int> ReadElementContentAsBase64Async(byte[] buffer, int index, int count)
		{
			XmlValidatingReaderImpl.<ReadElementContentAsBase64Async>d__145 <ReadElementContentAsBase64Async>d__;
			<ReadElementContentAsBase64Async>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ReadElementContentAsBase64Async>d__.<>4__this = this;
			<ReadElementContentAsBase64Async>d__.buffer = buffer;
			<ReadElementContentAsBase64Async>d__.index = index;
			<ReadElementContentAsBase64Async>d__.count = count;
			<ReadElementContentAsBase64Async>d__.<>1__state = -1;
			<ReadElementContentAsBase64Async>d__.<>t__builder.Start<XmlValidatingReaderImpl.<ReadElementContentAsBase64Async>d__145>(ref <ReadElementContentAsBase64Async>d__);
			return <ReadElementContentAsBase64Async>d__.<>t__builder.Task;
		}

		// Token: 0x060014E6 RID: 5350 RVA: 0x000D0114 File Offset: 0x000CED14
		public override Task<int> ReadElementContentAsBinHexAsync(byte[] buffer, int index, int count)
		{
			XmlValidatingReaderImpl.<ReadElementContentAsBinHexAsync>d__146 <ReadElementContentAsBinHexAsync>d__;
			<ReadElementContentAsBinHexAsync>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ReadElementContentAsBinHexAsync>d__.<>4__this = this;
			<ReadElementContentAsBinHexAsync>d__.buffer = buffer;
			<ReadElementContentAsBinHexAsync>d__.index = index;
			<ReadElementContentAsBinHexAsync>d__.count = count;
			<ReadElementContentAsBinHexAsync>d__.<>1__state = -1;
			<ReadElementContentAsBinHexAsync>d__.<>t__builder.Start<XmlValidatingReaderImpl.<ReadElementContentAsBinHexAsync>d__146>(ref <ReadElementContentAsBinHexAsync>d__);
			return <ReadElementContentAsBinHexAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060014E7 RID: 5351 RVA: 0x000D0170 File Offset: 0x000CED70
		private Task ParseDtdFromParserContextAsync()
		{
			XmlValidatingReaderImpl.<ParseDtdFromParserContextAsync>d__147 <ParseDtdFromParserContextAsync>d__;
			<ParseDtdFromParserContextAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ParseDtdFromParserContextAsync>d__.<>4__this = this;
			<ParseDtdFromParserContextAsync>d__.<>1__state = -1;
			<ParseDtdFromParserContextAsync>d__.<>t__builder.Start<XmlValidatingReaderImpl.<ParseDtdFromParserContextAsync>d__147>(ref <ParseDtdFromParserContextAsync>d__);
			return <ParseDtdFromParserContextAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060014E8 RID: 5352 RVA: 0x000D01B4 File Offset: 0x000CEDB4
		private Task ResolveEntityInternallyAsync()
		{
			XmlValidatingReaderImpl.<ResolveEntityInternallyAsync>d__148 <ResolveEntityInternallyAsync>d__;
			<ResolveEntityInternallyAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ResolveEntityInternallyAsync>d__.<>4__this = this;
			<ResolveEntityInternallyAsync>d__.<>1__state = -1;
			<ResolveEntityInternallyAsync>d__.<>t__builder.Start<XmlValidatingReaderImpl.<ResolveEntityInternallyAsync>d__148>(ref <ResolveEntityInternallyAsync>d__);
			return <ResolveEntityInternallyAsync>d__.<>t__builder.Task;
		}

		// Token: 0x04000A44 RID: 2628
		private readonly XmlReader _coreReader;

		// Token: 0x04000A45 RID: 2629
		private readonly XmlTextReaderImpl _coreReaderImpl;

		// Token: 0x04000A46 RID: 2630
		private readonly IXmlNamespaceResolver _coreReaderNSResolver;

		// Token: 0x04000A47 RID: 2631
		private ValidationType _validationType;

		// Token: 0x04000A48 RID: 2632
		private BaseValidator _validator;

		// Token: 0x04000A49 RID: 2633
		private readonly XmlSchemaCollection _schemaCollection;

		// Token: 0x04000A4A RID: 2634
		private readonly bool _processIdentityConstraints;

		// Token: 0x04000A4B RID: 2635
		private XmlValidatingReaderImpl.ParsingFunction _parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Init;

		// Token: 0x04000A4C RID: 2636
		private readonly XmlValidatingReaderImpl.ValidationEventHandling _eventHandling;

		// Token: 0x04000A4D RID: 2637
		private readonly XmlParserContext _parserContext;

		// Token: 0x04000A4E RID: 2638
		private ReadContentAsBinaryHelper _readBinaryHelper;

		// Token: 0x04000A4F RID: 2639
		private XmlReader _outerReader;

		// Token: 0x04000A50 RID: 2640
		private static XmlResolver s_tempResolver;

		// Token: 0x020001D8 RID: 472
		private enum ParsingFunction
		{
			// Token: 0x04000A52 RID: 2642
			Read,
			// Token: 0x04000A53 RID: 2643
			Init,
			// Token: 0x04000A54 RID: 2644
			ParseDtdFromContext,
			// Token: 0x04000A55 RID: 2645
			ResolveEntityInternally,
			// Token: 0x04000A56 RID: 2646
			InReadBinaryContent,
			// Token: 0x04000A57 RID: 2647
			ReaderClosed,
			// Token: 0x04000A58 RID: 2648
			Error,
			// Token: 0x04000A59 RID: 2649
			None
		}

		// Token: 0x020001D9 RID: 473
		internal class ValidationEventHandling : IValidationEventHandling
		{
			// Token: 0x060014E9 RID: 5353 RVA: 0x000D01F7 File Offset: 0x000CEDF7
			internal ValidationEventHandling(XmlValidatingReaderImpl reader)
			{
				this._reader = reader;
			}

			// Token: 0x17000707 RID: 1799
			// (get) Token: 0x060014EA RID: 5354 RVA: 0x000D0206 File Offset: 0x000CEE06
			object IValidationEventHandling.EventHandler
			{
				get
				{
					return this._eventHandler;
				}
			}

			// Token: 0x060014EB RID: 5355 RVA: 0x000D020E File Offset: 0x000CEE0E
			void IValidationEventHandling.SendEvent(Exception exception, XmlSeverityType severity)
			{
				if (this._eventHandler != null)
				{
					this._eventHandler(this._reader, new ValidationEventArgs((XmlSchemaException)exception, severity));
					return;
				}
				if (this._reader._validationType != ValidationType.None && severity == XmlSeverityType.Error)
				{
					throw exception;
				}
			}

			// Token: 0x060014EC RID: 5356 RVA: 0x000D0248 File Offset: 0x000CEE48
			internal void AddHandler(ValidationEventHandler handler)
			{
				this._eventHandler = (ValidationEventHandler)Delegate.Combine(this._eventHandler, handler);
			}

			// Token: 0x060014ED RID: 5357 RVA: 0x000D0261 File Offset: 0x000CEE61
			internal void RemoveHandler(ValidationEventHandler handler)
			{
				this._eventHandler = (ValidationEventHandler)Delegate.Remove(this._eventHandler, handler);
			}

			// Token: 0x04000A5A RID: 2650
			private readonly XmlValidatingReaderImpl _reader;

			// Token: 0x04000A5B RID: 2651
			private ValidationEventHandler _eventHandler;
		}
	}
}
