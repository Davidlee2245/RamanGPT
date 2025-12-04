using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x02000173 RID: 371
	internal class XmlTextReaderImpl : XmlReader, IXmlLineInfo, IXmlNamespaceResolver
	{
		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x06001164 RID: 4452 RVA: 0x000B0B48 File Offset: 0x000AF748
		private static UTF8Encoding UTF8BomThrowing
		{
			get
			{
				UTF8Encoding result;
				if ((result = XmlTextReaderImpl.s_utf8BomThrowing) == null)
				{
					result = (XmlTextReaderImpl.s_utf8BomThrowing = new UTF8Encoding(true, true));
				}
				return result;
			}
		}

		// Token: 0x06001165 RID: 4453 RVA: 0x000B0B60 File Offset: 0x000AF760
		internal XmlTextReaderImpl()
		{
			this._parsingFunction = XmlTextReaderImpl.ParsingFunction.NoData;
			this._outerReader = this;
			this._xmlContext = new XmlTextReaderImpl.XmlContext();
			this._nameTable = new NameTable();
			this._nodes = new XmlTextReaderImpl.NodeData[8];
			this._nodes[0] = new XmlTextReaderImpl.NodeData();
			this._curNode = this._nodes[0];
			this._stringBuilder = new StringBuilder();
			this._xml = this._nameTable.Add("xml");
			this._xmlNs = this._nameTable.Add("xmlns");
		}

		// Token: 0x06001166 RID: 4454 RVA: 0x000B0C58 File Offset: 0x000AF858
		internal XmlTextReaderImpl(XmlNameTable nt)
		{
			this._v1Compat = true;
			this._outerReader = this;
			this._nameTable = nt;
			nt.Add(string.Empty);
			this._xmlResolver = null;
			this._xml = nt.Add("xml");
			this._xmlNs = nt.Add("xmlns");
			this._nodes = new XmlTextReaderImpl.NodeData[8];
			this._nodes[0] = new XmlTextReaderImpl.NodeData();
			this._curNode = this._nodes[0];
			this._stringBuilder = new StringBuilder();
			this._xmlContext = new XmlTextReaderImpl.XmlContext();
			this._parsingFunction = XmlTextReaderImpl.ParsingFunction.SwitchToInteractiveXmlDecl;
			this._nextParsingFunction = XmlTextReaderImpl.ParsingFunction.DocumentContent;
			this._entityHandling = EntityHandling.ExpandCharEntities;
			this._whitespaceHandling = WhitespaceHandling.All;
			this._closeInput = true;
			this._maxCharactersInDocument = 0L;
			this._maxCharactersFromEntities = 10000000L;
			this._charactersInDocument = 0L;
			this._charactersFromEntities = 0L;
			this._ps.lineNo = 1;
			this._ps.lineStartPos = -1;
		}

		// Token: 0x06001167 RID: 4455 RVA: 0x000B0DB4 File Offset: 0x000AF9B4
		private XmlTextReaderImpl(XmlResolver resolver, XmlReaderSettings settings, XmlParserContext context)
		{
			this._useAsync = settings.Async;
			this._v1Compat = false;
			this._outerReader = this;
			this._xmlContext = new XmlTextReaderImpl.XmlContext();
			XmlNameTable xmlNameTable = settings.NameTable;
			if (context == null)
			{
				if (xmlNameTable == null)
				{
					xmlNameTable = new NameTable();
				}
				else
				{
					this._nameTableFromSettings = true;
				}
				this._nameTable = xmlNameTable;
				this._namespaceManager = new XmlNamespaceManager(xmlNameTable);
			}
			else
			{
				this.SetupFromParserContext(context, settings);
				xmlNameTable = this._nameTable;
			}
			xmlNameTable.Add(string.Empty);
			this._xml = xmlNameTable.Add("xml");
			this._xmlNs = xmlNameTable.Add("xmlns");
			this._xmlResolver = resolver;
			this._nodes = new XmlTextReaderImpl.NodeData[8];
			this._nodes[0] = new XmlTextReaderImpl.NodeData();
			this._curNode = this._nodes[0];
			this._stringBuilder = new StringBuilder();
			this._entityHandling = EntityHandling.ExpandEntities;
			this._xmlResolverIsSet = settings.IsXmlResolverSet;
			this._whitespaceHandling = (settings.IgnoreWhitespace ? WhitespaceHandling.Significant : WhitespaceHandling.All);
			this._normalize = true;
			this._ignorePIs = settings.IgnoreProcessingInstructions;
			this._ignoreComments = settings.IgnoreComments;
			this._checkCharacters = settings.CheckCharacters;
			this._lineNumberOffset = settings.LineNumberOffset;
			this._linePositionOffset = settings.LinePositionOffset;
			this._ps.lineNo = this._lineNumberOffset + 1;
			this._ps.lineStartPos = -this._linePositionOffset - 1;
			this._curNode.SetLineInfo(this._ps.LineNo - 1, this._ps.LinePos - 1);
			this._dtdProcessing = settings.DtdProcessing;
			this._maxCharactersInDocument = settings.MaxCharactersInDocument;
			this._maxCharactersFromEntities = settings.MaxCharactersFromEntities;
			this._charactersInDocument = 0L;
			this._charactersFromEntities = 0L;
			this._fragmentParserContext = context;
			this._parsingFunction = XmlTextReaderImpl.ParsingFunction.SwitchToInteractiveXmlDecl;
			this._nextParsingFunction = XmlTextReaderImpl.ParsingFunction.DocumentContent;
			switch (settings.ConformanceLevel)
			{
			case ConformanceLevel.Auto:
				this._fragmentType = XmlNodeType.None;
				this._fragment = true;
				return;
			case ConformanceLevel.Fragment:
				this._fragmentType = XmlNodeType.Element;
				this._fragment = true;
				return;
			}
			this._fragmentType = XmlNodeType.Document;
		}

		// Token: 0x06001168 RID: 4456 RVA: 0x000B1031 File Offset: 0x000AFC31
		internal XmlTextReaderImpl(Stream input) : this(string.Empty, input, new NameTable())
		{
		}

		// Token: 0x06001169 RID: 4457 RVA: 0x000B1044 File Offset: 0x000AFC44
		internal XmlTextReaderImpl(Stream input, XmlNameTable nt) : this(string.Empty, input, nt)
		{
		}

		// Token: 0x0600116A RID: 4458 RVA: 0x000B1053 File Offset: 0x000AFC53
		internal XmlTextReaderImpl(string url, Stream input) : this(url, input, new NameTable())
		{
		}

		// Token: 0x0600116B RID: 4459 RVA: 0x000B1064 File Offset: 0x000AFC64
		internal XmlTextReaderImpl(string url, Stream input, XmlNameTable nt) : this(nt)
		{
			this._namespaceManager = new XmlNamespaceManager(nt);
			if (url == null || url.Length == 0)
			{
				this.InitStreamInput(input, null);
			}
			else
			{
				this.InitStreamInput(url, input, null);
			}
			this._reportedBaseUri = this._ps.baseUriStr;
			this._reportedEncoding = this._ps.encoding;
		}

		// Token: 0x0600116C RID: 4460 RVA: 0x000B10C4 File Offset: 0x000AFCC4
		internal XmlTextReaderImpl(TextReader input) : this(string.Empty, input, new NameTable())
		{
		}

		// Token: 0x0600116D RID: 4461 RVA: 0x000B10D7 File Offset: 0x000AFCD7
		internal XmlTextReaderImpl(TextReader input, XmlNameTable nt) : this(string.Empty, input, nt)
		{
		}

		// Token: 0x0600116E RID: 4462 RVA: 0x000B10E6 File Offset: 0x000AFCE6
		internal XmlTextReaderImpl(string url, TextReader input) : this(url, input, new NameTable())
		{
		}

		// Token: 0x0600116F RID: 4463 RVA: 0x000B10F8 File Offset: 0x000AFCF8
		internal XmlTextReaderImpl(string url, TextReader input, XmlNameTable nt) : this(nt)
		{
			this._namespaceManager = new XmlNamespaceManager(nt);
			this._reportedBaseUri = ((url != null) ? url : string.Empty);
			this.InitTextReaderInput(this._reportedBaseUri, input);
			this._reportedEncoding = this._ps.encoding;
		}

		// Token: 0x06001170 RID: 4464 RVA: 0x000B1148 File Offset: 0x000AFD48
		internal XmlTextReaderImpl(Stream xmlFragment, XmlNodeType fragType, XmlParserContext context) : this((context != null && context.NameTable != null) ? context.NameTable : new NameTable())
		{
			Encoding encoding = (context != null) ? context.Encoding : null;
			if (context == null || context.BaseURI == null || context.BaseURI.Length == 0)
			{
				this.InitStreamInput(xmlFragment, encoding);
			}
			else
			{
				this.InitStreamInput(this.GetTempResolver().ResolveUri(null, context.BaseURI), xmlFragment, encoding);
			}
			this.InitFragmentReader(fragType, context, false);
			this._reportedBaseUri = this._ps.baseUriStr;
			this._reportedEncoding = this._ps.encoding;
		}

		// Token: 0x06001171 RID: 4465 RVA: 0x000B11E8 File Offset: 0x000AFDE8
		internal XmlTextReaderImpl(string xmlFragment, XmlNodeType fragType, XmlParserContext context) : this((context == null || context.NameTable == null) ? new NameTable() : context.NameTable)
		{
			if (xmlFragment == null)
			{
				xmlFragment = string.Empty;
			}
			if (context == null)
			{
				this.InitStringInput(string.Empty, Encoding.Unicode, xmlFragment);
			}
			else
			{
				this._reportedBaseUri = context.BaseURI;
				this.InitStringInput(context.BaseURI, Encoding.Unicode, xmlFragment);
			}
			this.InitFragmentReader(fragType, context, false);
			this._reportedEncoding = this._ps.encoding;
		}

		// Token: 0x06001172 RID: 4466 RVA: 0x000B126C File Offset: 0x000AFE6C
		internal XmlTextReaderImpl(string xmlFragment, XmlParserContext context) : this((context == null || context.NameTable == null) ? new NameTable() : context.NameTable)
		{
			this.InitStringInput((context == null) ? string.Empty : context.BaseURI, Encoding.Unicode, "<?xml " + xmlFragment + "?>");
			this.InitFragmentReader(XmlNodeType.XmlDeclaration, context, true);
		}

		// Token: 0x06001173 RID: 4467 RVA: 0x000B12CC File Offset: 0x000AFECC
		public XmlTextReaderImpl(string url) : this(url, new NameTable())
		{
		}

		// Token: 0x06001174 RID: 4468 RVA: 0x000B12DC File Offset: 0x000AFEDC
		public XmlTextReaderImpl(string url, XmlNameTable nt) : this(nt)
		{
			if (url == null)
			{
				throw new ArgumentNullException("url");
			}
			if (url.Length == 0)
			{
				throw new ArgumentException(SR.Xml_EmptyUrl, "url");
			}
			this._namespaceManager = new XmlNamespaceManager(nt);
			this._url = url;
			this._ps.baseUri = this.GetTempResolver().ResolveUri(null, url);
			this._ps.baseUriStr = this._ps.baseUri.ToString();
			this._reportedBaseUri = this._ps.baseUriStr;
			this._parsingFunction = XmlTextReaderImpl.ParsingFunction.OpenUrl;
		}

		// Token: 0x06001175 RID: 4469 RVA: 0x000B1374 File Offset: 0x000AFF74
		internal XmlTextReaderImpl(string uriStr, XmlReaderSettings settings, XmlParserContext context, XmlResolver uriResolver) : this(settings.GetXmlResolver(), settings, context)
		{
			Uri uri = uriResolver.ResolveUri(null, uriStr);
			string text = uri.ToString();
			if (context != null && context.BaseURI != null && context.BaseURI.Length > 0 && !this.UriEqual(uri, text, context.BaseURI, settings.GetXmlResolver()))
			{
				if (text.Length > 0)
				{
					this.Throw(SR.Xml_DoubleBaseUri);
				}
				text = context.BaseURI;
			}
			this._reportedBaseUri = text;
			this._closeInput = true;
			this._laterInitParam = new XmlTextReaderImpl.LaterInitParam();
			this._laterInitParam.inputUriStr = uriStr;
			this._laterInitParam.inputbaseUri = uri;
			this._laterInitParam.inputContext = context;
			this._laterInitParam.inputUriResolver = uriResolver;
			this._laterInitParam.initType = XmlTextReaderImpl.InitInputType.UriString;
			if (!settings.Async)
			{
				this.FinishInitUriString();
				return;
			}
			this._laterInitParam.useAsync = true;
		}

		// Token: 0x06001176 RID: 4470 RVA: 0x000B145C File Offset: 0x000B005C
		private void FinishInitUriString()
		{
			Stream stream = null;
			if (this._laterInitParam.useAsync)
			{
				Task<object> entityAsync = this._laterInitParam.inputUriResolver.GetEntityAsync(this._laterInitParam.inputbaseUri, string.Empty, typeof(Stream));
				stream = (Stream)entityAsync.GetAwaiter().GetResult();
			}
			else
			{
				stream = (Stream)this._laterInitParam.inputUriResolver.GetEntity(this._laterInitParam.inputbaseUri, string.Empty, typeof(Stream));
			}
			if (stream == null)
			{
				throw new XmlException(SR.Xml_CannotResolveUrl, this._laterInitParam.inputUriStr);
			}
			Encoding encoding = null;
			if (this._laterInitParam.inputContext != null)
			{
				encoding = this._laterInitParam.inputContext.Encoding;
			}
			try
			{
				this.InitStreamInput(this._laterInitParam.inputbaseUri, this._reportedBaseUri, stream, null, 0, encoding);
				this._reportedEncoding = this._ps.encoding;
				if (this._laterInitParam.inputContext != null && this._laterInitParam.inputContext.HasDtdInfo)
				{
					this.ProcessDtdFromParserContext(this._laterInitParam.inputContext);
				}
			}
			catch
			{
				stream.Dispose();
				throw;
			}
			this._laterInitParam = null;
		}

		// Token: 0x06001177 RID: 4471 RVA: 0x000B15A4 File Offset: 0x000B01A4
		internal XmlTextReaderImpl(Stream stream, byte[] bytes, int byteCount, XmlReaderSettings settings, Uri baseUri, string baseUriStr, XmlParserContext context, bool closeInput) : this(settings.GetXmlResolver(), settings, context)
		{
			if (context != null && context.BaseURI != null && context.BaseURI.Length > 0 && !this.UriEqual(baseUri, baseUriStr, context.BaseURI, settings.GetXmlResolver()))
			{
				if (baseUriStr.Length > 0)
				{
					this.Throw(SR.Xml_DoubleBaseUri);
				}
				baseUriStr = context.BaseURI;
			}
			this._reportedBaseUri = baseUriStr;
			this._closeInput = closeInput;
			this._laterInitParam = new XmlTextReaderImpl.LaterInitParam();
			this._laterInitParam.inputStream = stream;
			this._laterInitParam.inputBytes = bytes;
			this._laterInitParam.inputByteCount = byteCount;
			this._laterInitParam.inputbaseUri = baseUri;
			this._laterInitParam.inputContext = context;
			this._laterInitParam.initType = XmlTextReaderImpl.InitInputType.Stream;
			if (!settings.Async)
			{
				this.FinishInitStream();
				return;
			}
			this._laterInitParam.useAsync = true;
		}

		// Token: 0x06001178 RID: 4472 RVA: 0x000B1698 File Offset: 0x000B0298
		private void FinishInitStream()
		{
			Encoding encoding = null;
			if (this._laterInitParam.inputContext != null)
			{
				encoding = this._laterInitParam.inputContext.Encoding;
			}
			this.InitStreamInput(this._laterInitParam.inputbaseUri, this._reportedBaseUri, this._laterInitParam.inputStream, this._laterInitParam.inputBytes, this._laterInitParam.inputByteCount, encoding);
			this._reportedEncoding = this._ps.encoding;
			if (this._laterInitParam.inputContext != null && this._laterInitParam.inputContext.HasDtdInfo)
			{
				this.ProcessDtdFromParserContext(this._laterInitParam.inputContext);
			}
			this._laterInitParam = null;
		}

		// Token: 0x06001179 RID: 4473 RVA: 0x000B1748 File Offset: 0x000B0348
		internal XmlTextReaderImpl(TextReader input, XmlReaderSettings settings, string baseUriStr, XmlParserContext context) : this(settings.GetXmlResolver(), settings, context)
		{
			if (context != null && context.BaseURI != null)
			{
				baseUriStr = context.BaseURI;
			}
			this._reportedBaseUri = baseUriStr;
			this._closeInput = settings.CloseInput;
			this._laterInitParam = new XmlTextReaderImpl.LaterInitParam();
			this._laterInitParam.inputTextReader = input;
			this._laterInitParam.inputContext = context;
			this._laterInitParam.initType = XmlTextReaderImpl.InitInputType.TextReader;
			if (!settings.Async)
			{
				this.FinishInitTextReader();
				return;
			}
			this._laterInitParam.useAsync = true;
		}

		// Token: 0x0600117A RID: 4474 RVA: 0x000B17D8 File Offset: 0x000B03D8
		private void FinishInitTextReader()
		{
			this.InitTextReaderInput(this._reportedBaseUri, this._laterInitParam.inputTextReader);
			this._reportedEncoding = this._ps.encoding;
			if (this._laterInitParam.inputContext != null && this._laterInitParam.inputContext.HasDtdInfo)
			{
				this.ProcessDtdFromParserContext(this._laterInitParam.inputContext);
			}
			this._laterInitParam = null;
		}

		// Token: 0x0600117B RID: 4475 RVA: 0x000B1844 File Offset: 0x000B0444
		internal XmlTextReaderImpl(string xmlFragment, XmlParserContext context, XmlReaderSettings settings) : this(null, settings, context)
		{
			this.InitStringInput(string.Empty, Encoding.Unicode, xmlFragment);
			this._reportedBaseUri = this._ps.baseUriStr;
			this._reportedEncoding = this._ps.encoding;
		}

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x0600117C RID: 4476 RVA: 0x000B1884 File Offset: 0x000B0484
		public override XmlReaderSettings Settings
		{
			get
			{
				XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
				if (this._nameTableFromSettings)
				{
					xmlReaderSettings.NameTable = this._nameTable;
				}
				XmlNodeType fragmentType = this._fragmentType;
				if (fragmentType != XmlNodeType.None)
				{
					if (fragmentType == XmlNodeType.Element)
					{
						xmlReaderSettings.ConformanceLevel = ConformanceLevel.Fragment;
						goto IL_46;
					}
					if (fragmentType == XmlNodeType.Document)
					{
						xmlReaderSettings.ConformanceLevel = ConformanceLevel.Document;
						goto IL_46;
					}
				}
				xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
				IL_46:
				xmlReaderSettings.CheckCharacters = this._checkCharacters;
				xmlReaderSettings.LineNumberOffset = this._lineNumberOffset;
				xmlReaderSettings.LinePositionOffset = this._linePositionOffset;
				xmlReaderSettings.IgnoreWhitespace = (this._whitespaceHandling == WhitespaceHandling.Significant);
				xmlReaderSettings.IgnoreProcessingInstructions = this._ignorePIs;
				xmlReaderSettings.IgnoreComments = this._ignoreComments;
				xmlReaderSettings.DtdProcessing = this._dtdProcessing;
				xmlReaderSettings.MaxCharactersInDocument = this._maxCharactersInDocument;
				xmlReaderSettings.MaxCharactersFromEntities = this._maxCharactersFromEntities;
				xmlReaderSettings.XmlResolver = this._xmlResolver;
				xmlReaderSettings.ReadOnly = true;
				return xmlReaderSettings;
			}
		}

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x0600117D RID: 4477 RVA: 0x000B195A File Offset: 0x000B055A
		public override XmlNodeType NodeType
		{
			get
			{
				return this._curNode.type;
			}
		}

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x0600117E RID: 4478 RVA: 0x000B1967 File Offset: 0x000B0567
		public override string Name
		{
			get
			{
				return this._curNode.GetNameWPrefix(this._nameTable);
			}
		}

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x0600117F RID: 4479 RVA: 0x000B197A File Offset: 0x000B057A
		public override string LocalName
		{
			get
			{
				return this._curNode.localName;
			}
		}

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x06001180 RID: 4480 RVA: 0x000B1987 File Offset: 0x000B0587
		public override string NamespaceURI
		{
			get
			{
				return this._curNode.ns ?? string.Empty;
			}
		}

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x06001181 RID: 4481 RVA: 0x000B199D File Offset: 0x000B059D
		public override string Prefix
		{
			get
			{
				return this._curNode.prefix;
			}
		}

		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x06001182 RID: 4482 RVA: 0x000B19AA File Offset: 0x000B05AA
		public override string Value
		{
			get
			{
				if (this._parsingFunction >= XmlTextReaderImpl.ParsingFunction.PartialTextValue)
				{
					if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.PartialTextValue)
					{
						this.FinishPartialValue();
						this._parsingFunction = this._nextParsingFunction;
					}
					else
					{
						this.FinishOtherValueIterator();
					}
				}
				return this._curNode.StringValue;
			}
		}

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x06001183 RID: 4483 RVA: 0x000B19E5 File Offset: 0x000B05E5
		public override int Depth
		{
			get
			{
				return this._curNode.depth;
			}
		}

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x06001184 RID: 4484 RVA: 0x000B19F2 File Offset: 0x000B05F2
		public override string BaseURI
		{
			get
			{
				return this._reportedBaseUri;
			}
		}

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x06001185 RID: 4485 RVA: 0x000B19FA File Offset: 0x000B05FA
		public override bool IsEmptyElement
		{
			get
			{
				return this._curNode.IsEmptyElement;
			}
		}

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x06001186 RID: 4486 RVA: 0x000B1A07 File Offset: 0x000B0607
		public override bool IsDefault
		{
			get
			{
				return this._curNode.IsDefaultAttribute;
			}
		}

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x06001187 RID: 4487 RVA: 0x000B1A14 File Offset: 0x000B0614
		public override char QuoteChar
		{
			get
			{
				if (this._curNode.type != XmlNodeType.Attribute)
				{
					return '"';
				}
				return this._curNode.quoteChar;
			}
		}

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x06001188 RID: 4488 RVA: 0x000B1A32 File Offset: 0x000B0632
		public override XmlSpace XmlSpace
		{
			get
			{
				return this._xmlContext.xmlSpace;
			}
		}

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x06001189 RID: 4489 RVA: 0x000B1A3F File Offset: 0x000B063F
		public override string XmlLang
		{
			get
			{
				return this._xmlContext.xmlLang;
			}
		}

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x0600118A RID: 4490 RVA: 0x000B1A4C File Offset: 0x000B064C
		public override ReadState ReadState
		{
			get
			{
				return this._readState;
			}
		}

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x0600118B RID: 4491 RVA: 0x000B1A54 File Offset: 0x000B0654
		public override bool EOF
		{
			get
			{
				return this._parsingFunction == XmlTextReaderImpl.ParsingFunction.Eof;
			}
		}

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x0600118C RID: 4492 RVA: 0x000B1A60 File Offset: 0x000B0660
		public override XmlNameTable NameTable
		{
			get
			{
				return this._nameTable;
			}
		}

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x0600118D RID: 4493 RVA: 0x0007108E File Offset: 0x0006FC8E
		public override bool CanResolveEntity
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x0600118E RID: 4494 RVA: 0x000B1A68 File Offset: 0x000B0668
		public override int AttributeCount
		{
			get
			{
				return this._attrCount;
			}
		}

		// Token: 0x0600118F RID: 4495 RVA: 0x000B1A70 File Offset: 0x000B0670
		public override string GetAttribute(string name)
		{
			int num;
			if (!name.Contains(':'))
			{
				num = this.GetIndexOfAttributeWithoutPrefix(name);
			}
			else
			{
				num = this.GetIndexOfAttributeWithPrefix(name);
			}
			if (num < 0)
			{
				return null;
			}
			return this._nodes[num].StringValue;
		}

		// Token: 0x06001190 RID: 4496 RVA: 0x000B1AAC File Offset: 0x000B06AC
		public override string GetAttribute(string localName, string namespaceURI)
		{
			namespaceURI = ((namespaceURI == null) ? string.Empty : this._nameTable.Get(namespaceURI));
			string strB = this._nameTable.Get(localName);
			for (int i = this._index + 1; i < this._index + this._attrCount + 1; i++)
			{
				if (Ref.Equal(this._nodes[i].localName, strB) && Ref.Equal(this._nodes[i].ns, namespaceURI))
				{
					return this._nodes[i].StringValue;
				}
			}
			return null;
		}

		// Token: 0x06001191 RID: 4497 RVA: 0x000B1B38 File Offset: 0x000B0738
		public override string GetAttribute(int i)
		{
			if (i < 0 || i >= this._attrCount)
			{
				throw new ArgumentOutOfRangeException("i");
			}
			return this._nodes[this._index + i + 1].StringValue;
		}

		// Token: 0x06001192 RID: 4498 RVA: 0x000B1B68 File Offset: 0x000B0768
		public override bool MoveToAttribute(string name)
		{
			int num;
			if (!name.Contains(':'))
			{
				num = this.GetIndexOfAttributeWithoutPrefix(name);
			}
			else
			{
				num = this.GetIndexOfAttributeWithPrefix(name);
			}
			if (num >= 0)
			{
				if (this.InAttributeValueIterator)
				{
					this.FinishAttributeValueIterator();
				}
				this._curAttrIndex = num - this._index - 1;
				this._curNode = this._nodes[num];
				return true;
			}
			return false;
		}

		// Token: 0x06001193 RID: 4499 RVA: 0x000B1BC4 File Offset: 0x000B07C4
		public override bool MoveToAttribute(string localName, string namespaceURI)
		{
			string strB = (namespaceURI == null) ? string.Empty : this._nameTable.Get(namespaceURI);
			string strB2 = this._nameTable.Get(localName);
			for (int i = this._index + 1; i < this._index + this._attrCount + 1; i++)
			{
				if (Ref.Equal(this._nodes[i].localName, strB2) && Ref.Equal(this._nodes[i].ns, strB))
				{
					this._curAttrIndex = i - this._index - 1;
					this._curNode = this._nodes[i];
					if (this.InAttributeValueIterator)
					{
						this.FinishAttributeValueIterator();
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001194 RID: 4500 RVA: 0x000B1C70 File Offset: 0x000B0870
		public override void MoveToAttribute(int i)
		{
			if (i < 0 || i >= this._attrCount)
			{
				throw new ArgumentOutOfRangeException("i");
			}
			if (this.InAttributeValueIterator)
			{
				this.FinishAttributeValueIterator();
			}
			this._curAttrIndex = i;
			this._curNode = this._nodes[this._index + 1 + this._curAttrIndex];
		}

		// Token: 0x06001195 RID: 4501 RVA: 0x000B1CC6 File Offset: 0x000B08C6
		public override bool MoveToFirstAttribute()
		{
			if (this._attrCount == 0)
			{
				return false;
			}
			if (this.InAttributeValueIterator)
			{
				this.FinishAttributeValueIterator();
			}
			this._curAttrIndex = 0;
			this._curNode = this._nodes[this._index + 1];
			return true;
		}

		// Token: 0x06001196 RID: 4502 RVA: 0x000B1D00 File Offset: 0x000B0900
		public override bool MoveToNextAttribute()
		{
			if (this._curAttrIndex + 1 < this._attrCount)
			{
				if (this.InAttributeValueIterator)
				{
					this.FinishAttributeValueIterator();
				}
				XmlTextReaderImpl.NodeData[] nodes = this._nodes;
				int num = this._index + 1;
				int num2 = this._curAttrIndex + 1;
				this._curAttrIndex = num2;
				this._curNode = nodes[num + num2];
				return true;
			}
			return false;
		}

		// Token: 0x06001197 RID: 4503 RVA: 0x000B1D55 File Offset: 0x000B0955
		public override bool MoveToElement()
		{
			if (this.InAttributeValueIterator)
			{
				this.FinishAttributeValueIterator();
			}
			else if (this._curNode.type != XmlNodeType.Attribute)
			{
				return false;
			}
			this._curAttrIndex = -1;
			this._curNode = this._nodes[this._index];
			return true;
		}

		// Token: 0x06001198 RID: 4504 RVA: 0x000B1D94 File Offset: 0x000B0994
		private void FinishInit()
		{
			switch (this._laterInitParam.initType)
			{
			case XmlTextReaderImpl.InitInputType.UriString:
				this.FinishInitUriString();
				return;
			case XmlTextReaderImpl.InitInputType.Stream:
				this.FinishInitStream();
				return;
			case XmlTextReaderImpl.InitInputType.TextReader:
				this.FinishInitTextReader();
				return;
			default:
				return;
			}
		}

		// Token: 0x06001199 RID: 4505 RVA: 0x000B1DD4 File Offset: 0x000B09D4
		public override bool Read()
		{
			if (this._laterInitParam != null)
			{
				this.FinishInit();
			}
			for (;;)
			{
				switch (this._parsingFunction)
				{
				case XmlTextReaderImpl.ParsingFunction.ElementContent:
					goto IL_85;
				case XmlTextReaderImpl.ParsingFunction.NoData:
					goto IL_2E7;
				case XmlTextReaderImpl.ParsingFunction.OpenUrl:
					this.OpenUrl();
					break;
				case XmlTextReaderImpl.ParsingFunction.SwitchToInteractive:
					this._readState = ReadState.Interactive;
					this._parsingFunction = this._nextParsingFunction;
					continue;
				case XmlTextReaderImpl.ParsingFunction.SwitchToInteractiveXmlDecl:
					break;
				case XmlTextReaderImpl.ParsingFunction.DocumentContent:
					goto IL_8C;
				case XmlTextReaderImpl.ParsingFunction.MoveToElementContent:
					this.ResetAttributes();
					this._index++;
					this._curNode = this.AddNode(this._index, this._index);
					this._parsingFunction = XmlTextReaderImpl.ParsingFunction.ElementContent;
					continue;
				case XmlTextReaderImpl.ParsingFunction.PopElementContext:
					this.PopElementContext();
					this._parsingFunction = this._nextParsingFunction;
					continue;
				case XmlTextReaderImpl.ParsingFunction.PopEmptyElementContext:
					this._curNode = this._nodes[this._index];
					this._curNode.IsEmptyElement = false;
					this.ResetAttributes();
					this.PopElementContext();
					this._parsingFunction = this._nextParsingFunction;
					continue;
				case XmlTextReaderImpl.ParsingFunction.ResetAttributesRootLevel:
					this.ResetAttributes();
					this._curNode = this._nodes[this._index];
					this._parsingFunction = ((this._index == 0) ? XmlTextReaderImpl.ParsingFunction.DocumentContent : XmlTextReaderImpl.ParsingFunction.ElementContent);
					continue;
				case XmlTextReaderImpl.ParsingFunction.Error:
				case XmlTextReaderImpl.ParsingFunction.Eof:
				case XmlTextReaderImpl.ParsingFunction.ReaderClosed:
					return false;
				case XmlTextReaderImpl.ParsingFunction.EntityReference:
					goto IL_1B3;
				case XmlTextReaderImpl.ParsingFunction.InIncrementalRead:
					goto IL_2BE;
				case XmlTextReaderImpl.ParsingFunction.FragmentAttribute:
					goto IL_2C6;
				case XmlTextReaderImpl.ParsingFunction.ReportEndEntity:
					goto IL_1C7;
				case XmlTextReaderImpl.ParsingFunction.AfterResolveEntityInContent:
					this._curNode = this.AddNode(this._index, this._index);
					this._reportedEncoding = this._ps.encoding;
					this._reportedBaseUri = this._ps.baseUriStr;
					this._parsingFunction = this._nextParsingFunction;
					continue;
				case XmlTextReaderImpl.ParsingFunction.AfterResolveEmptyEntityInContent:
					goto IL_226;
				case XmlTextReaderImpl.ParsingFunction.XmlDeclarationFragment:
					goto IL_2CD;
				case XmlTextReaderImpl.ParsingFunction.GoToEof:
					goto IL_2DD;
				case XmlTextReaderImpl.ParsingFunction.PartialTextValue:
					this.SkipPartialTextValue();
					continue;
				case XmlTextReaderImpl.ParsingFunction.InReadAttributeValue:
					this.FinishAttributeValueIterator();
					this._curNode = this._nodes[this._index];
					continue;
				case XmlTextReaderImpl.ParsingFunction.InReadValueChunk:
					this.FinishReadValueChunk();
					continue;
				case XmlTextReaderImpl.ParsingFunction.InReadContentAsBinary:
					this.FinishReadContentAsBinary();
					continue;
				case XmlTextReaderImpl.ParsingFunction.InReadElementContentAsBinary:
					this.FinishReadElementContentAsBinary();
					continue;
				default:
					continue;
				}
				this._readState = ReadState.Interactive;
				this._parsingFunction = this._nextParsingFunction;
				if (this.ParseXmlDeclaration(false))
				{
					goto Block_3;
				}
				this._reportedEncoding = this._ps.encoding;
			}
			IL_85:
			return this.ParseElementContent();
			IL_8C:
			return this.ParseDocumentContent();
			Block_3:
			this._reportedEncoding = this._ps.encoding;
			return true;
			IL_1B3:
			this._parsingFunction = this._nextParsingFunction;
			this.ParseEntityReference();
			return true;
			IL_1C7:
			this.SetupEndEntityNodeInContent();
			this._parsingFunction = this._nextParsingFunction;
			return true;
			IL_226:
			this._curNode = this.AddNode(this._index, this._index);
			this._curNode.SetValueNode(XmlNodeType.Text, string.Empty);
			this._curNode.SetLineInfo(this._ps.lineNo, this._ps.LinePos);
			this._reportedEncoding = this._ps.encoding;
			this._reportedBaseUri = this._ps.baseUriStr;
			this._parsingFunction = this._nextParsingFunction;
			return true;
			IL_2BE:
			this.FinishIncrementalRead();
			return true;
			IL_2C6:
			return this.ParseFragmentAttribute();
			IL_2CD:
			this.ParseXmlDeclarationFragment();
			this._parsingFunction = XmlTextReaderImpl.ParsingFunction.GoToEof;
			return true;
			IL_2DD:
			this.OnEof();
			return false;
			IL_2E7:
			this.ThrowWithoutLineInfo(SR.Xml_MissingRoot);
			return false;
		}

		// Token: 0x0600119A RID: 4506 RVA: 0x000B2100 File Offset: 0x000B0D00
		public override void Close()
		{
			this.Close(this._closeInput);
		}

		// Token: 0x0600119B RID: 4507 RVA: 0x000B2110 File Offset: 0x000B0D10
		public override void Skip()
		{
			if (this._readState != ReadState.Interactive)
			{
				return;
			}
			if (this.InAttributeValueIterator)
			{
				this.FinishAttributeValueIterator();
				this._curNode = this._nodes[this._index];
			}
			else
			{
				XmlTextReaderImpl.ParsingFunction parsingFunction = this._parsingFunction;
				if (parsingFunction != XmlTextReaderImpl.ParsingFunction.InIncrementalRead)
				{
					switch (parsingFunction)
					{
					case XmlTextReaderImpl.ParsingFunction.PartialTextValue:
						this.SkipPartialTextValue();
						break;
					case XmlTextReaderImpl.ParsingFunction.InReadValueChunk:
						this.FinishReadValueChunk();
						break;
					case XmlTextReaderImpl.ParsingFunction.InReadContentAsBinary:
						this.FinishReadContentAsBinary();
						break;
					case XmlTextReaderImpl.ParsingFunction.InReadElementContentAsBinary:
						this.FinishReadElementContentAsBinary();
						break;
					}
				}
				else
				{
					this.FinishIncrementalRead();
				}
			}
			XmlNodeType type = this._curNode.type;
			if (type != XmlNodeType.Element)
			{
				if (type != XmlNodeType.Attribute)
				{
					goto IL_DC;
				}
				this._outerReader.MoveToElement();
			}
			if (!this._curNode.IsEmptyElement)
			{
				int index = this._index;
				this._parsingMode = XmlTextReaderImpl.ParsingMode.SkipContent;
				while (this._outerReader.Read() && this._index > index)
				{
				}
				this._parsingMode = XmlTextReaderImpl.ParsingMode.Full;
			}
			IL_DC:
			this._outerReader.Read();
		}

		// Token: 0x0600119C RID: 4508 RVA: 0x000B2205 File Offset: 0x000B0E05
		public override string LookupNamespace(string prefix)
		{
			if (!this._supportNamespaces)
			{
				return null;
			}
			return this._namespaceManager.LookupNamespace(prefix);
		}

		// Token: 0x0600119D RID: 4509 RVA: 0x000B2220 File Offset: 0x000B0E20
		public override bool ReadAttributeValue()
		{
			if (this._parsingFunction != XmlTextReaderImpl.ParsingFunction.InReadAttributeValue)
			{
				if (this._curNode.type != XmlNodeType.Attribute)
				{
					return false;
				}
				if (this._readState != ReadState.Interactive || this._curAttrIndex < 0)
				{
					return false;
				}
				if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.InReadValueChunk)
				{
					this.FinishReadValueChunk();
				}
				if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.InReadContentAsBinary)
				{
					this.FinishReadContentAsBinary();
				}
				if (this._curNode.nextAttrValueChunk == null || this._entityHandling == EntityHandling.ExpandEntities)
				{
					XmlTextReaderImpl.NodeData nodeData = this.AddNode(this._index + this._attrCount + 1, this._curNode.depth + 1);
					nodeData.SetValueNode(XmlNodeType.Text, this._curNode.StringValue);
					nodeData.lineInfo = this._curNode.lineInfo2;
					nodeData.depth = this._curNode.depth + 1;
					this._curNode = nodeData;
					nodeData.nextAttrValueChunk = null;
				}
				else
				{
					this._curNode = this._curNode.nextAttrValueChunk;
					this.AddNode(this._index + this._attrCount + 1, this._index + 2);
					this._nodes[this._index + this._attrCount + 1] = this._curNode;
					this._fullAttrCleanup = true;
				}
				this._nextParsingFunction = this._parsingFunction;
				this._parsingFunction = XmlTextReaderImpl.ParsingFunction.InReadAttributeValue;
				this._attributeValueBaseEntityId = this._ps.entityId;
				return true;
			}
			else
			{
				if (this._ps.entityId != this._attributeValueBaseEntityId)
				{
					return this.ParseAttributeValueChunk();
				}
				if (this._curNode.nextAttrValueChunk != null)
				{
					this._curNode = this._curNode.nextAttrValueChunk;
					this._nodes[this._index + this._attrCount + 1] = this._curNode;
					return true;
				}
				return false;
			}
		}

		// Token: 0x0600119E RID: 4510 RVA: 0x000B23D0 File Offset: 0x000B0FD0
		public override void ResolveEntity()
		{
			if (this._curNode.type != XmlNodeType.EntityReference)
			{
				throw new InvalidOperationException(SR.Xml_InvalidOperation);
			}
			if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.InReadAttributeValue || this._parsingFunction == XmlTextReaderImpl.ParsingFunction.FragmentAttribute)
			{
				switch (this.HandleGeneralEntityReference(this._curNode.localName, true, true, this._curNode.LinePos))
				{
				case XmlTextReaderImpl.EntityType.Expanded:
				case XmlTextReaderImpl.EntityType.ExpandedInAttribute:
					if (this._ps.charsUsed - this._ps.charPos == 0)
					{
						this._emptyEntityInAttributeResolved = true;
						goto IL_15F;
					}
					goto IL_15F;
				case XmlTextReaderImpl.EntityType.FakeExpanded:
					this._emptyEntityInAttributeResolved = true;
					goto IL_15F;
				}
				throw new XmlException(SR.Xml_InternalError, string.Empty);
			}
			switch (this.HandleGeneralEntityReference(this._curNode.localName, false, true, this._curNode.LinePos))
			{
			case XmlTextReaderImpl.EntityType.Expanded:
			case XmlTextReaderImpl.EntityType.ExpandedInAttribute:
				this._nextParsingFunction = this._parsingFunction;
				if (this._ps.charsUsed - this._ps.charPos == 0 && !this._ps.entity.IsExternal)
				{
					this._parsingFunction = XmlTextReaderImpl.ParsingFunction.AfterResolveEmptyEntityInContent;
					goto IL_15F;
				}
				this._parsingFunction = XmlTextReaderImpl.ParsingFunction.AfterResolveEntityInContent;
				goto IL_15F;
			case XmlTextReaderImpl.EntityType.FakeExpanded:
				this._nextParsingFunction = this._parsingFunction;
				this._parsingFunction = XmlTextReaderImpl.ParsingFunction.AfterResolveEmptyEntityInContent;
				goto IL_15F;
			}
			throw new XmlException(SR.Xml_InternalError, string.Empty);
			IL_15F:
			this._ps.entityResolvedManually = true;
			this._index++;
		}

		// Token: 0x1700066F RID: 1647
		// (set) Token: 0x0600119F RID: 4511 RVA: 0x000B2556 File Offset: 0x000B1156
		internal XmlReader OuterReader
		{
			set
			{
				this._outerReader = value;
			}
		}

		// Token: 0x060011A0 RID: 4512 RVA: 0x000B255F File Offset: 0x000B115F
		internal void MoveOffEntityReference()
		{
			if (this._outerReader.NodeType == XmlNodeType.EntityReference && this._parsingFunction == XmlTextReaderImpl.ParsingFunction.AfterResolveEntityInContent && !this._outerReader.Read())
			{
				throw new InvalidOperationException(SR.Xml_InvalidOperation);
			}
		}

		// Token: 0x060011A1 RID: 4513 RVA: 0x000B2591 File Offset: 0x000B1191
		public override string ReadString()
		{
			this.MoveOffEntityReference();
			return base.ReadString();
		}

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x060011A2 RID: 4514 RVA: 0x0007108E File Offset: 0x0006FC8E
		public override bool CanReadBinaryContent
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060011A3 RID: 4515 RVA: 0x000B25A0 File Offset: 0x000B11A0
		public override int ReadContentAsBase64(byte[] buffer, int index, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (buffer.Length - index < count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.InReadContentAsBinary)
			{
				if (this._incReadDecoder == this._base64Decoder)
				{
					return this.ReadContentAsBinary(buffer, index, count);
				}
			}
			else
			{
				if (this._readState != ReadState.Interactive)
				{
					return 0;
				}
				if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.InReadElementContentAsBinary)
				{
					throw new InvalidOperationException(SR.Xml_MixingBinaryContentMethods);
				}
				if (!XmlReader.CanReadContentAs(this._curNode.type))
				{
					throw base.CreateReadContentAsException("ReadContentAsBase64");
				}
				if (!this.InitReadContentAsBinary())
				{
					return 0;
				}
			}
			this.InitBase64Decoder();
			return this.ReadContentAsBinary(buffer, index, count);
		}

		// Token: 0x060011A4 RID: 4516 RVA: 0x000B2668 File Offset: 0x000B1268
		public override int ReadContentAsBinHex(byte[] buffer, int index, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (buffer.Length - index < count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.InReadContentAsBinary)
			{
				if (this._incReadDecoder == this._binHexDecoder)
				{
					return this.ReadContentAsBinary(buffer, index, count);
				}
			}
			else
			{
				if (this._readState != ReadState.Interactive)
				{
					return 0;
				}
				if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.InReadElementContentAsBinary)
				{
					throw new InvalidOperationException(SR.Xml_MixingBinaryContentMethods);
				}
				if (!XmlReader.CanReadContentAs(this._curNode.type))
				{
					throw base.CreateReadContentAsException("ReadContentAsBinHex");
				}
				if (!this.InitReadContentAsBinary())
				{
					return 0;
				}
			}
			this.InitBinHexDecoder();
			return this.ReadContentAsBinary(buffer, index, count);
		}

		// Token: 0x060011A5 RID: 4517 RVA: 0x000B2730 File Offset: 0x000B1330
		public override int ReadElementContentAsBase64(byte[] buffer, int index, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (buffer.Length - index < count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.InReadElementContentAsBinary)
			{
				if (this._incReadDecoder == this._base64Decoder)
				{
					return this.ReadElementContentAsBinary(buffer, index, count);
				}
			}
			else
			{
				if (this._readState != ReadState.Interactive)
				{
					return 0;
				}
				if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.InReadContentAsBinary)
				{
					throw new InvalidOperationException(SR.Xml_MixingBinaryContentMethods);
				}
				if (this._curNode.type != XmlNodeType.Element)
				{
					throw base.CreateReadElementContentAsException("ReadElementContentAsBinHex");
				}
				if (!this.InitReadElementContentAsBinary())
				{
					return 0;
				}
			}
			this.InitBase64Decoder();
			return this.ReadElementContentAsBinary(buffer, index, count);
		}

		// Token: 0x060011A6 RID: 4518 RVA: 0x000B27F4 File Offset: 0x000B13F4
		public override int ReadElementContentAsBinHex(byte[] buffer, int index, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (buffer.Length - index < count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.InReadElementContentAsBinary)
			{
				if (this._incReadDecoder == this._binHexDecoder)
				{
					return this.ReadElementContentAsBinary(buffer, index, count);
				}
			}
			else
			{
				if (this._readState != ReadState.Interactive)
				{
					return 0;
				}
				if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.InReadContentAsBinary)
				{
					throw new InvalidOperationException(SR.Xml_MixingBinaryContentMethods);
				}
				if (this._curNode.type != XmlNodeType.Element)
				{
					throw base.CreateReadElementContentAsException("ReadElementContentAsBinHex");
				}
				if (!this.InitReadElementContentAsBinary())
				{
					return 0;
				}
			}
			this.InitBinHexDecoder();
			return this.ReadElementContentAsBinary(buffer, index, count);
		}

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x060011A7 RID: 4519 RVA: 0x0007108E File Offset: 0x0006FC8E
		public override bool CanReadValueChunk
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060011A8 RID: 4520 RVA: 0x000B28B8 File Offset: 0x000B14B8
		public override int ReadValueChunk(char[] buffer, int index, int count)
		{
			if (!XmlReader.HasValueInternal(this._curNode.type))
			{
				throw new InvalidOperationException(SR.Format(SR.Xml_InvalidReadValueChunk, this._curNode.type));
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (buffer.Length - index < count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this._parsingFunction != XmlTextReaderImpl.ParsingFunction.InReadValueChunk)
			{
				if (this._readState != ReadState.Interactive)
				{
					return 0;
				}
				if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.PartialTextValue)
				{
					this._incReadState = XmlTextReaderImpl.IncrementalReadState.ReadValueChunk_OnPartialValue;
				}
				else
				{
					this._incReadState = XmlTextReaderImpl.IncrementalReadState.ReadValueChunk_OnCachedValue;
					this._nextNextParsingFunction = this._nextParsingFunction;
					this._nextParsingFunction = this._parsingFunction;
				}
				this._parsingFunction = XmlTextReaderImpl.ParsingFunction.InReadValueChunk;
				this._readValueOffset = 0;
			}
			if (count == 0)
			{
				return 0;
			}
			int num = 0;
			int num2 = this._curNode.CopyTo(this._readValueOffset, buffer, index + num, count - num);
			num += num2;
			this._readValueOffset += num2;
			if (num == count)
			{
				char ch = buffer[index + count - 1];
				if (XmlCharType.IsHighSurrogate((int)ch))
				{
					num--;
					this._readValueOffset--;
					if (num == 0)
					{
						this.Throw(SR.Xml_NotEnoughSpaceForSurrogatePair);
					}
				}
				return num;
			}
			if (this._incReadState == XmlTextReaderImpl.IncrementalReadState.ReadValueChunk_OnPartialValue)
			{
				this._curNode.SetValue(string.Empty);
				bool flag = false;
				int num3 = 0;
				int num4 = 0;
				while (num < count && !flag)
				{
					int num5 = 0;
					flag = this.ParseText(out num3, out num4, ref num5);
					int num6 = count - num;
					if (num6 > num4 - num3)
					{
						num6 = num4 - num3;
					}
					XmlTextReaderImpl.BlockCopyChars(this._ps.chars, num3, buffer, index + num, num6);
					num += num6;
					num3 += num6;
				}
				this._incReadState = (flag ? XmlTextReaderImpl.IncrementalReadState.ReadValueChunk_OnCachedValue : XmlTextReaderImpl.IncrementalReadState.ReadValueChunk_OnPartialValue);
				if (num == count)
				{
					char ch2 = buffer[index + count - 1];
					if (XmlCharType.IsHighSurrogate((int)ch2))
					{
						num--;
						num3--;
						if (num == 0)
						{
							this.Throw(SR.Xml_NotEnoughSpaceForSurrogatePair);
						}
					}
				}
				this._readValueOffset = 0;
				this._curNode.SetValue(this._ps.chars, num3, num4 - num3);
			}
			return num;
		}

		// Token: 0x060011A9 RID: 4521 RVA: 0x0007108E File Offset: 0x0006FC8E
		public bool HasLineInfo()
		{
			return true;
		}

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x060011AA RID: 4522 RVA: 0x000B2ACF File Offset: 0x000B16CF
		public int LineNumber
		{
			get
			{
				return this._curNode.LineNo;
			}
		}

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x060011AB RID: 4523 RVA: 0x000B2ADC File Offset: 0x000B16DC
		public int LinePosition
		{
			get
			{
				return this._curNode.LinePos;
			}
		}

		// Token: 0x060011AC RID: 4524 RVA: 0x000B2AE9 File Offset: 0x000B16E9
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return this.GetNamespacesInScope(scope);
		}

		// Token: 0x060011AD RID: 4525 RVA: 0x000B2AF2 File Offset: 0x000B16F2
		string IXmlNamespaceResolver.LookupNamespace(string prefix)
		{
			return this.LookupNamespace(prefix);
		}

		// Token: 0x060011AE RID: 4526 RVA: 0x000B2AFB File Offset: 0x000B16FB
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			return this.LookupPrefix(namespaceName);
		}

		// Token: 0x060011AF RID: 4527 RVA: 0x000B2B04 File Offset: 0x000B1704
		internal IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return this._namespaceManager.GetNamespacesInScope(scope);
		}

		// Token: 0x060011B0 RID: 4528 RVA: 0x000B2B12 File Offset: 0x000B1712
		internal string LookupPrefix(string namespaceName)
		{
			return this._namespaceManager.LookupPrefix(namespaceName);
		}

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x060011B1 RID: 4529 RVA: 0x000B2B20 File Offset: 0x000B1720
		// (set) Token: 0x060011B2 RID: 4530 RVA: 0x000B2B28 File Offset: 0x000B1728
		internal bool Namespaces
		{
			get
			{
				return this._supportNamespaces;
			}
			set
			{
				if (this._readState != ReadState.Initial)
				{
					throw new InvalidOperationException(SR.Xml_InvalidOperation);
				}
				this._supportNamespaces = value;
				if (value)
				{
					if (this._namespaceManager is XmlTextReaderImpl.NoNamespaceManager)
					{
						if (this._fragment && this._fragmentParserContext != null && this._fragmentParserContext.NamespaceManager != null)
						{
							this._namespaceManager = this._fragmentParserContext.NamespaceManager;
						}
						else
						{
							this._namespaceManager = new XmlNamespaceManager(this._nameTable);
						}
					}
					this._xmlContext.defaultNamespace = this._namespaceManager.LookupNamespace(string.Empty);
					return;
				}
				if (!(this._namespaceManager is XmlTextReaderImpl.NoNamespaceManager))
				{
					this._namespaceManager = new XmlTextReaderImpl.NoNamespaceManager();
				}
				this._xmlContext.defaultNamespace = string.Empty;
			}
		}

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x060011B3 RID: 4531 RVA: 0x000B2BE4 File Offset: 0x000B17E4
		// (set) Token: 0x060011B4 RID: 4532 RVA: 0x000B2BEC File Offset: 0x000B17EC
		internal bool Normalization
		{
			get
			{
				return this._normalize;
			}
			set
			{
				if (this._readState == ReadState.Closed)
				{
					throw new InvalidOperationException(SR.Xml_InvalidOperation);
				}
				this._normalize = value;
				if (this._ps.entity == null || this._ps.entity.IsExternal)
				{
					this._ps.eolNormalized = !value;
				}
			}
		}

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x060011B5 RID: 4533 RVA: 0x000B2C42 File Offset: 0x000B1842
		internal Encoding Encoding
		{
			get
			{
				if (this._readState != ReadState.Interactive)
				{
					return null;
				}
				return this._reportedEncoding;
			}
		}

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x060011B6 RID: 4534 RVA: 0x000B2C55 File Offset: 0x000B1855
		// (set) Token: 0x060011B7 RID: 4535 RVA: 0x000B2C5D File Offset: 0x000B185D
		internal WhitespaceHandling WhitespaceHandling
		{
			get
			{
				return this._whitespaceHandling;
			}
			set
			{
				if (this._readState == ReadState.Closed)
				{
					throw new InvalidOperationException(SR.Xml_InvalidOperation);
				}
				if (value > WhitespaceHandling.None)
				{
					throw new XmlException(SR.Xml_WhitespaceHandling, string.Empty);
				}
				this._whitespaceHandling = value;
			}
		}

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x060011B8 RID: 4536 RVA: 0x000B2C8E File Offset: 0x000B188E
		// (set) Token: 0x060011B9 RID: 4537 RVA: 0x000B2C96 File Offset: 0x000B1896
		internal DtdProcessing DtdProcessing
		{
			get
			{
				return this._dtdProcessing;
			}
			set
			{
				if (value > DtdProcessing.Parse)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._dtdProcessing = value;
			}
		}

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x060011BA RID: 4538 RVA: 0x000B2CAE File Offset: 0x000B18AE
		// (set) Token: 0x060011BB RID: 4539 RVA: 0x000B2CB6 File Offset: 0x000B18B6
		internal EntityHandling EntityHandling
		{
			get
			{
				return this._entityHandling;
			}
			set
			{
				if (value != EntityHandling.ExpandEntities && value != EntityHandling.ExpandCharEntities)
				{
					throw new XmlException(SR.Xml_EntityHandling, string.Empty);
				}
				this._entityHandling = value;
			}
		}

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x060011BC RID: 4540 RVA: 0x000B2CD7 File Offset: 0x000B18D7
		internal bool IsResolverSet
		{
			get
			{
				return this._xmlResolverIsSet;
			}
		}

		// Token: 0x1700067B RID: 1659
		// (set) Token: 0x060011BD RID: 4541 RVA: 0x000B2CE0 File Offset: 0x000B18E0
		internal XmlResolver XmlResolver
		{
			set
			{
				this._xmlResolver = value;
				this._xmlResolverIsSet = true;
				this._ps.baseUri = null;
				for (int i = 0; i <= this._parsingStatesStackTop; i++)
				{
					this._parsingStatesStack[i].baseUri = null;
				}
			}
		}

		// Token: 0x060011BE RID: 4542 RVA: 0x000B2D2C File Offset: 0x000B192C
		internal void ResetState()
		{
			if (this._fragment)
			{
				this.Throw(new InvalidOperationException(SR.Xml_InvalidResetStateCall));
			}
			if (this._readState == ReadState.Initial)
			{
				return;
			}
			this.ResetAttributes();
			while (this._namespaceManager.PopScope())
			{
			}
			while (this.InEntity)
			{
				this.HandleEntityEnd(true);
			}
			this._readState = ReadState.Initial;
			this._parsingFunction = XmlTextReaderImpl.ParsingFunction.SwitchToInteractiveXmlDecl;
			this._nextParsingFunction = XmlTextReaderImpl.ParsingFunction.DocumentContent;
			this._curNode = this._nodes[0];
			this._curNode.Clear(XmlNodeType.None);
			this._curNode.SetLineInfo(0, 0);
			this._index = 0;
			this._rootElementParsed = false;
			this._charactersInDocument = 0L;
			this._charactersFromEntities = 0L;
			this._afterResetState = true;
		}

		// Token: 0x060011BF RID: 4543 RVA: 0x000B2DE0 File Offset: 0x000B19E0
		internal TextReader GetRemainder()
		{
			XmlTextReaderImpl.ParsingFunction parsingFunction = this._parsingFunction;
			if (parsingFunction != XmlTextReaderImpl.ParsingFunction.OpenUrl)
			{
				if (parsingFunction - XmlTextReaderImpl.ParsingFunction.Eof <= 1)
				{
					return new StringReader(string.Empty);
				}
				if (parsingFunction == XmlTextReaderImpl.ParsingFunction.InIncrementalRead)
				{
					if (!this.InEntity)
					{
						this._stringBuilder.Append(this._ps.chars, this._incReadLeftStartPos, this._incReadLeftEndPos - this._incReadLeftStartPos);
					}
				}
			}
			else
			{
				this.OpenUrl();
			}
			while (this.InEntity)
			{
				this.HandleEntityEnd(true);
			}
			this._ps.appendMode = false;
			do
			{
				this._stringBuilder.Append(this._ps.chars, this._ps.charPos, this._ps.charsUsed - this._ps.charPos);
				this._ps.charPos = this._ps.charsUsed;
			}
			while (this.ReadData() != 0);
			this.OnEof();
			string s = this._stringBuilder.ToString();
			this._stringBuilder.Length = 0;
			return new StringReader(s);
		}

		// Token: 0x060011C0 RID: 4544 RVA: 0x000B2EE4 File Offset: 0x000B1AE4
		internal int ReadChars(char[] buffer, int index, int count)
		{
			if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.InIncrementalRead)
			{
				if (this._incReadDecoder != this._readCharsDecoder)
				{
					if (this._readCharsDecoder == null)
					{
						this._readCharsDecoder = new IncrementalReadCharsDecoder();
					}
					this._readCharsDecoder.Reset();
					this._incReadDecoder = this._readCharsDecoder;
				}
				return this.IncrementalRead(buffer, index, count);
			}
			if (this._curNode.type != XmlNodeType.Element)
			{
				return 0;
			}
			if (this._curNode.IsEmptyElement)
			{
				this._outerReader.Read();
				return 0;
			}
			if (this._readCharsDecoder == null)
			{
				this._readCharsDecoder = new IncrementalReadCharsDecoder();
			}
			this.InitIncrementalRead(this._readCharsDecoder);
			return this.IncrementalRead(buffer, index, count);
		}

		// Token: 0x060011C1 RID: 4545 RVA: 0x000B2F90 File Offset: 0x000B1B90
		internal int ReadBase64(byte[] array, int offset, int len)
		{
			if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.InIncrementalRead)
			{
				if (this._incReadDecoder != this._base64Decoder)
				{
					this.InitBase64Decoder();
				}
				return this.IncrementalRead(array, offset, len);
			}
			if (this._curNode.type != XmlNodeType.Element)
			{
				return 0;
			}
			if (this._curNode.IsEmptyElement)
			{
				this._outerReader.Read();
				return 0;
			}
			if (this._base64Decoder == null)
			{
				this._base64Decoder = new Base64Decoder();
			}
			this.InitIncrementalRead(this._base64Decoder);
			return this.IncrementalRead(array, offset, len);
		}

		// Token: 0x060011C2 RID: 4546 RVA: 0x000B3018 File Offset: 0x000B1C18
		internal int ReadBinHex(byte[] array, int offset, int len)
		{
			if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.InIncrementalRead)
			{
				if (this._incReadDecoder != this._binHexDecoder)
				{
					this.InitBinHexDecoder();
				}
				return this.IncrementalRead(array, offset, len);
			}
			if (this._curNode.type != XmlNodeType.Element)
			{
				return 0;
			}
			if (this._curNode.IsEmptyElement)
			{
				this._outerReader.Read();
				return 0;
			}
			if (this._binHexDecoder == null)
			{
				this._binHexDecoder = new BinHexDecoder();
			}
			this.InitIncrementalRead(this._binHexDecoder);
			return this.IncrementalRead(array, offset, len);
		}

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x060011C3 RID: 4547 RVA: 0x000B1A60 File Offset: 0x000B0660
		internal XmlNameTable DtdParserProxy_NameTable
		{
			get
			{
				return this._nameTable;
			}
		}

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x060011C4 RID: 4548 RVA: 0x000B30A0 File Offset: 0x000B1CA0
		internal IXmlNamespaceResolver DtdParserProxy_NamespaceResolver
		{
			get
			{
				return this._namespaceManager;
			}
		}

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x060011C5 RID: 4549 RVA: 0x000B30A8 File Offset: 0x000B1CA8
		internal bool DtdParserProxy_DtdValidation
		{
			get
			{
				return this.DtdValidation;
			}
		}

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x060011C6 RID: 4550 RVA: 0x000B2BE4 File Offset: 0x000B17E4
		internal bool DtdParserProxy_Normalization
		{
			get
			{
				return this._normalize;
			}
		}

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x060011C7 RID: 4551 RVA: 0x000B2B20 File Offset: 0x000B1720
		internal bool DtdParserProxy_Namespaces
		{
			get
			{
				return this._supportNamespaces;
			}
		}

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x060011C8 RID: 4552 RVA: 0x000B30B0 File Offset: 0x000B1CB0
		internal bool DtdParserProxy_V1CompatibilityMode
		{
			get
			{
				return this._v1Compat;
			}
		}

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x060011C9 RID: 4553 RVA: 0x000B30B8 File Offset: 0x000B1CB8
		internal Uri DtdParserProxy_BaseUri
		{
			get
			{
				if (this._ps.baseUriStr.Length > 0 && this._ps.baseUri == null && this._xmlResolver != null)
				{
					this._ps.baseUri = this._xmlResolver.ResolveUri(null, this._ps.baseUriStr);
				}
				return this._ps.baseUri;
			}
		}

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x060011CA RID: 4554 RVA: 0x000B3120 File Offset: 0x000B1D20
		internal bool DtdParserProxy_IsEof
		{
			get
			{
				return this._ps.isEof;
			}
		}

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x060011CB RID: 4555 RVA: 0x000B312D File Offset: 0x000B1D2D
		internal char[] DtdParserProxy_ParsingBuffer
		{
			get
			{
				return this._ps.chars;
			}
		}

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x060011CC RID: 4556 RVA: 0x000B313A File Offset: 0x000B1D3A
		internal int DtdParserProxy_ParsingBufferLength
		{
			get
			{
				return this._ps.charsUsed;
			}
		}

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x060011CD RID: 4557 RVA: 0x000B3147 File Offset: 0x000B1D47
		// (set) Token: 0x060011CE RID: 4558 RVA: 0x000B3154 File Offset: 0x000B1D54
		internal int DtdParserProxy_CurrentPosition
		{
			get
			{
				return this._ps.charPos;
			}
			set
			{
				this._ps.charPos = value;
			}
		}

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x060011CF RID: 4559 RVA: 0x000B3162 File Offset: 0x000B1D62
		internal int DtdParserProxy_EntityStackLength
		{
			get
			{
				return this._parsingStatesStackTop + 1;
			}
		}

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x060011D0 RID: 4560 RVA: 0x000B316C File Offset: 0x000B1D6C
		internal bool DtdParserProxy_IsEntityEolNormalized
		{
			get
			{
				return this._ps.eolNormalized;
			}
		}

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x060011D1 RID: 4561 RVA: 0x000B3179 File Offset: 0x000B1D79
		internal IValidationEventHandling DtdParserProxy_ValidationEventHandling
		{
			get
			{
				return this._validationEventHandling;
			}
		}

		// Token: 0x060011D2 RID: 4562 RVA: 0x000B3181 File Offset: 0x000B1D81
		internal void DtdParserProxy_OnNewLine(int pos)
		{
			this.OnNewLine(pos);
		}

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x060011D3 RID: 4563 RVA: 0x000B318A File Offset: 0x000B1D8A
		internal int DtdParserProxy_LineNo
		{
			get
			{
				return this._ps.LineNo;
			}
		}

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x060011D4 RID: 4564 RVA: 0x000B3197 File Offset: 0x000B1D97
		internal int DtdParserProxy_LineStartPosition
		{
			get
			{
				return this._ps.lineStartPos;
			}
		}

		// Token: 0x060011D5 RID: 4565 RVA: 0x000B31A4 File Offset: 0x000B1DA4
		internal int DtdParserProxy_ReadData()
		{
			return this.ReadData();
		}

		// Token: 0x060011D6 RID: 4566 RVA: 0x000B31AC File Offset: 0x000B1DAC
		internal int DtdParserProxy_ParseNumericCharRef(StringBuilder internalSubsetBuilder)
		{
			XmlTextReaderImpl.EntityType entityType;
			return this.ParseNumericCharRef(true, internalSubsetBuilder, out entityType);
		}

		// Token: 0x060011D7 RID: 4567 RVA: 0x000B31C3 File Offset: 0x000B1DC3
		internal int DtdParserProxy_ParseNamedCharRef(bool expand, StringBuilder internalSubsetBuilder)
		{
			return this.ParseNamedCharRef(expand, internalSubsetBuilder);
		}

		// Token: 0x060011D8 RID: 4568 RVA: 0x000B31D0 File Offset: 0x000B1DD0
		internal void DtdParserProxy_ParsePI(StringBuilder sb)
		{
			if (sb == null)
			{
				XmlTextReaderImpl.ParsingMode parsingMode = this._parsingMode;
				this._parsingMode = XmlTextReaderImpl.ParsingMode.SkipNode;
				this.ParsePI(null);
				this._parsingMode = parsingMode;
				return;
			}
			this.ParsePI(sb);
		}

		// Token: 0x060011D9 RID: 4569 RVA: 0x000B3208 File Offset: 0x000B1E08
		internal void DtdParserProxy_ParseComment(StringBuilder sb)
		{
			try
			{
				if (sb == null)
				{
					XmlTextReaderImpl.ParsingMode parsingMode = this._parsingMode;
					this._parsingMode = XmlTextReaderImpl.ParsingMode.SkipNode;
					this.ParseCDataOrComment(XmlNodeType.Comment);
					this._parsingMode = parsingMode;
				}
				else
				{
					XmlTextReaderImpl.NodeData curNode = this._curNode;
					this._curNode = this.AddNode(this._index + this._attrCount + 1, this._index);
					this.ParseCDataOrComment(XmlNodeType.Comment);
					this._curNode.CopyTo(0, sb);
					this._curNode = curNode;
				}
			}
			catch (XmlException ex)
			{
				if (!(ex.ResString == SR.Xml_UnexpectedEOF) || this._ps.entity == null)
				{
					throw;
				}
				this.SendValidationEvent(XmlSeverityType.Error, SR.Sch_ParEntityRefNesting, null, this._ps.LineNo, this._ps.LinePos);
			}
		}

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x060011DA RID: 4570 RVA: 0x000B32D4 File Offset: 0x000B1ED4
		private bool IsResolverNull
		{
			get
			{
				return this._xmlResolver == null || !this._xmlResolverIsSet;
			}
		}

		// Token: 0x060011DB RID: 4571 RVA: 0x000B32E9 File Offset: 0x000B1EE9
		private XmlResolver GetTempResolver()
		{
			if (this._xmlResolver != null)
			{
				return this._xmlResolver;
			}
			return new XmlUrlResolver();
		}

		// Token: 0x060011DC RID: 4572 RVA: 0x000B3300 File Offset: 0x000B1F00
		internal bool DtdParserProxy_PushEntity(IDtdEntityInfo entity, out int entityId)
		{
			bool result;
			if (entity.IsExternal)
			{
				if (this.IsResolverNull)
				{
					entityId = -1;
					return false;
				}
				result = this.PushExternalEntity(entity);
			}
			else
			{
				this.PushInternalEntity(entity);
				result = true;
			}
			entityId = this._ps.entityId;
			return result;
		}

		// Token: 0x060011DD RID: 4573 RVA: 0x000B3343 File Offset: 0x000B1F43
		internal bool DtdParserProxy_PopEntity(out IDtdEntityInfo oldEntity, out int newEntityId)
		{
			if (this._parsingStatesStackTop == -1)
			{
				oldEntity = null;
				newEntityId = -1;
				return false;
			}
			oldEntity = this._ps.entity;
			this.PopEntity();
			newEntityId = this._ps.entityId;
			return true;
		}

		// Token: 0x060011DE RID: 4574 RVA: 0x000B3378 File Offset: 0x000B1F78
		internal bool DtdParserProxy_PushExternalSubset(string systemId, string publicId)
		{
			if (this.IsResolverNull)
			{
				return false;
			}
			if (this._ps.baseUri == null && !string.IsNullOrEmpty(this._ps.baseUriStr))
			{
				this._ps.baseUri = this._xmlResolver.ResolveUri(null, this._ps.baseUriStr);
			}
			this.PushExternalEntityOrSubset(publicId, systemId, this._ps.baseUri, null);
			this._ps.entity = null;
			this._ps.entityId = 0;
			int charPos = this._ps.charPos;
			if (this._v1Compat)
			{
				this.EatWhitespaces(null);
			}
			if (!this.ParseXmlDeclaration(true))
			{
				this._ps.charPos = charPos;
			}
			return true;
		}

		// Token: 0x060011DF RID: 4575 RVA: 0x000B3434 File Offset: 0x000B2034
		internal void DtdParserProxy_PushInternalDtd(string baseUri, string internalDtd)
		{
			this.PushParsingState();
			this.RegisterConsumedCharacters((long)internalDtd.Length, false);
			this.InitStringInput(baseUri, Encoding.Unicode, internalDtd);
			this._ps.entity = null;
			this._ps.entityId = 0;
			this._ps.eolNormalized = false;
		}

		// Token: 0x060011E0 RID: 4576 RVA: 0x000B3486 File Offset: 0x000B2086
		[DoesNotReturn]
		internal void DtdParserProxy_Throw(Exception e)
		{
			this.Throw(e);
		}

		// Token: 0x060011E1 RID: 4577 RVA: 0x000B3490 File Offset: 0x000B2090
		internal void DtdParserProxy_OnSystemId(string systemId, LineInfo keywordLineInfo, LineInfo systemLiteralLineInfo)
		{
			XmlTextReaderImpl.NodeData nodeData = this.AddAttributeNoChecks("SYSTEM", this._index + 1);
			nodeData.SetValue(systemId);
			nodeData.lineInfo = keywordLineInfo;
			nodeData.lineInfo2 = systemLiteralLineInfo;
		}

		// Token: 0x060011E2 RID: 4578 RVA: 0x000B34C8 File Offset: 0x000B20C8
		internal void DtdParserProxy_OnPublicId(string publicId, LineInfo keywordLineInfo, LineInfo publicLiteralLineInfo)
		{
			XmlTextReaderImpl.NodeData nodeData = this.AddAttributeNoChecks("PUBLIC", this._index + 1);
			nodeData.SetValue(publicId);
			nodeData.lineInfo = keywordLineInfo;
			nodeData.lineInfo2 = publicLiteralLineInfo;
		}

		// Token: 0x060011E3 RID: 4579 RVA: 0x000B34FE File Offset: 0x000B20FE
		[DoesNotReturn]
		private void Throw(int pos, string res, string arg)
		{
			this._ps.charPos = pos;
			this.Throw(res, arg);
		}

		// Token: 0x060011E4 RID: 4580 RVA: 0x000B3514 File Offset: 0x000B2114
		[DoesNotReturn]
		private void Throw(int pos, string res, string[] args)
		{
			this._ps.charPos = pos;
			this.Throw(res, args);
		}

		// Token: 0x060011E5 RID: 4581 RVA: 0x000B352A File Offset: 0x000B212A
		[DoesNotReturn]
		private void Throw(int pos, string res)
		{
			this._ps.charPos = pos;
			this.Throw(res, string.Empty);
		}

		// Token: 0x060011E6 RID: 4582 RVA: 0x000B3544 File Offset: 0x000B2144
		[DoesNotReturn]
		private void Throw(string res)
		{
			this.Throw(res, string.Empty);
		}

		// Token: 0x060011E7 RID: 4583 RVA: 0x000B3552 File Offset: 0x000B2152
		[DoesNotReturn]
		private void Throw(string res, int lineNo, int linePos)
		{
			this.Throw(new XmlException(res, string.Empty, lineNo, linePos, this._ps.baseUriStr));
		}

		// Token: 0x060011E8 RID: 4584 RVA: 0x000B3572 File Offset: 0x000B2172
		[DoesNotReturn]
		private void Throw(string res, string arg)
		{
			this.Throw(new XmlException(res, arg, this._ps.LineNo, this._ps.LinePos, this._ps.baseUriStr));
		}

		// Token: 0x060011E9 RID: 4585 RVA: 0x000B35A2 File Offset: 0x000B21A2
		[DoesNotReturn]
		private void Throw(string res, string arg, int lineNo, int linePos)
		{
			this.Throw(new XmlException(res, arg, lineNo, linePos, this._ps.baseUriStr));
		}

		// Token: 0x060011EA RID: 4586 RVA: 0x000B35BF File Offset: 0x000B21BF
		[DoesNotReturn]
		private void Throw(string res, string[] args)
		{
			this.Throw(new XmlException(res, args, this._ps.LineNo, this._ps.LinePos, this._ps.baseUriStr));
		}

		// Token: 0x060011EB RID: 4587 RVA: 0x000B35EF File Offset: 0x000B21EF
		[DoesNotReturn]
		private void Throw(string res, string arg, Exception innerException)
		{
			this.Throw(res, new string[]
			{
				arg
			}, innerException);
		}

		// Token: 0x060011EC RID: 4588 RVA: 0x000B3603 File Offset: 0x000B2203
		[DoesNotReturn]
		private void Throw(string res, string[] args, Exception innerException)
		{
			this.Throw(new XmlException(res, args, innerException, this._ps.LineNo, this._ps.LinePos, this._ps.baseUriStr));
		}

		// Token: 0x060011ED RID: 4589 RVA: 0x000B3634 File Offset: 0x000B2234
		[DoesNotReturn]
		private void Throw(Exception e)
		{
			this.SetErrorState();
			XmlException ex = e as XmlException;
			if (ex != null)
			{
				this._curNode.SetLineInfo(ex.LineNumber, ex.LinePosition);
			}
			throw e;
		}

		// Token: 0x060011EE RID: 4590 RVA: 0x000B3669 File Offset: 0x000B2269
		[DoesNotReturn]
		private void ReThrow(Exception e, int lineNo, int linePos)
		{
			this.Throw(new XmlException(e.Message, null, lineNo, linePos, this._ps.baseUriStr));
		}

		// Token: 0x060011EF RID: 4591 RVA: 0x000B368A File Offset: 0x000B228A
		[DoesNotReturn]
		private void ThrowWithoutLineInfo(string res)
		{
			this.Throw(new XmlException(res, string.Empty, this._ps.baseUriStr));
		}

		// Token: 0x060011F0 RID: 4592 RVA: 0x000B36A8 File Offset: 0x000B22A8
		[DoesNotReturn]
		private void ThrowWithoutLineInfo(string res, string arg)
		{
			this.Throw(new XmlException(res, arg, this._ps.baseUriStr));
		}

		// Token: 0x060011F1 RID: 4593 RVA: 0x000B36C2 File Offset: 0x000B22C2
		[DoesNotReturn]
		private void ThrowWithoutLineInfo(string res, string[] args, Exception innerException)
		{
			this.Throw(new XmlException(res, args, innerException, 0, 0, this._ps.baseUriStr));
		}

		// Token: 0x060011F2 RID: 4594 RVA: 0x000B36DF File Offset: 0x000B22DF
		[DoesNotReturn]
		private void ThrowInvalidChar(char[] data, int length, int invCharPos)
		{
			this.Throw(invCharPos, SR.Xml_InvalidCharacter, XmlException.BuildCharExceptionArgs(data, length, invCharPos));
		}

		// Token: 0x060011F3 RID: 4595 RVA: 0x000B36F5 File Offset: 0x000B22F5
		private void SetErrorState()
		{
			this._parsingFunction = XmlTextReaderImpl.ParsingFunction.Error;
			this._readState = ReadState.Error;
		}

		// Token: 0x060011F4 RID: 4596 RVA: 0x000B3706 File Offset: 0x000B2306
		private void SendValidationEvent(XmlSeverityType severity, string code, string arg, int lineNo, int linePos)
		{
			this.SendValidationEvent(severity, new XmlSchemaException(code, arg, this._ps.baseUriStr, lineNo, linePos));
		}

		// Token: 0x060011F5 RID: 4597 RVA: 0x000B3725 File Offset: 0x000B2325
		private void SendValidationEvent(XmlSeverityType severity, XmlSchemaException exception)
		{
			if (this._validationEventHandling != null)
			{
				this._validationEventHandling.SendEvent(exception, severity);
			}
		}

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x060011F6 RID: 4598 RVA: 0x000B373C File Offset: 0x000B233C
		private bool InAttributeValueIterator
		{
			get
			{
				return this._attrCount > 0 && this._parsingFunction >= XmlTextReaderImpl.ParsingFunction.InReadAttributeValue;
			}
		}

		// Token: 0x060011F7 RID: 4599 RVA: 0x000B3758 File Offset: 0x000B2358
		private void FinishAttributeValueIterator()
		{
			if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.InReadValueChunk)
			{
				this.FinishReadValueChunk();
			}
			else if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.InReadContentAsBinary)
			{
				this.FinishReadContentAsBinary();
			}
			if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.InReadAttributeValue)
			{
				while (this._ps.entityId != this._attributeValueBaseEntityId)
				{
					this.HandleEntityEnd(false);
				}
				this._emptyEntityInAttributeResolved = false;
				this._parsingFunction = this._nextParsingFunction;
				this._nextParsingFunction = ((this._index > 0) ? XmlTextReaderImpl.ParsingFunction.ElementContent : XmlTextReaderImpl.ParsingFunction.DocumentContent);
			}
		}

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x060011F8 RID: 4600 RVA: 0x000B37D4 File Offset: 0x000B23D4
		private bool DtdValidation
		{
			get
			{
				return this._validationEventHandling != null;
			}
		}

		// Token: 0x060011F9 RID: 4601 RVA: 0x000B37DF File Offset: 0x000B23DF
		private void InitStreamInput(Stream stream, Encoding encoding)
		{
			this.InitStreamInput(null, string.Empty, stream, null, 0, encoding);
		}

		// Token: 0x060011FA RID: 4602 RVA: 0x000B37F1 File Offset: 0x000B23F1
		private void InitStreamInput(string baseUriStr, Stream stream, Encoding encoding)
		{
			this.InitStreamInput(null, baseUriStr, stream, null, 0, encoding);
		}

		// Token: 0x060011FB RID: 4603 RVA: 0x000B37FF File Offset: 0x000B23FF
		private void InitStreamInput(Uri baseUri, Stream stream, Encoding encoding)
		{
			this.InitStreamInput(baseUri, baseUri.ToString(), stream, null, 0, encoding);
		}

		// Token: 0x060011FC RID: 4604 RVA: 0x000B3812 File Offset: 0x000B2412
		private void InitStreamInput(Uri baseUri, string baseUriStr, Stream stream, Encoding encoding)
		{
			this.InitStreamInput(baseUri, baseUriStr, stream, null, 0, encoding);
		}

		// Token: 0x060011FD RID: 4605 RVA: 0x000B3824 File Offset: 0x000B2424
		private void InitStreamInput(Uri baseUri, string baseUriStr, Stream stream, byte[] bytes, int byteCount, Encoding encoding)
		{
			this._ps.stream = stream;
			this._ps.baseUri = baseUri;
			this._ps.baseUriStr = baseUriStr;
			int num;
			if (bytes != null)
			{
				this._ps.bytes = bytes;
				this._ps.bytesUsed = byteCount;
				num = this._ps.bytes.Length;
			}
			else
			{
				if (this._laterInitParam != null && this._laterInitParam.useAsync)
				{
					num = 65536;
				}
				else
				{
					num = XmlReader.CalcBufferSize(stream);
				}
				if (this._ps.bytes == null || this._ps.bytes.Length < num)
				{
					this._ps.bytes = new byte[num];
				}
			}
			if (this._ps.chars == null || this._ps.chars.Length < num + 1)
			{
				this._ps.chars = new char[num + 1];
			}
			this._ps.bytePos = 0;
			while (this._ps.bytesUsed < 4 && this._ps.bytes.Length - this._ps.bytesUsed > 0)
			{
				int num2 = stream.Read(this._ps.bytes, this._ps.bytesUsed, this._ps.bytes.Length - this._ps.bytesUsed);
				if (num2 == 0)
				{
					this._ps.isStreamEof = true;
					break;
				}
				this._ps.bytesUsed = this._ps.bytesUsed + num2;
			}
			if (encoding == null)
			{
				encoding = this.DetectEncoding();
			}
			this.SetupEncoding(encoding);
			this.EatPreamble();
			this._documentStartBytePos = this._ps.bytePos;
			this._ps.eolNormalized = !this._normalize;
			this._ps.appendMode = true;
			this.ReadData();
		}

		// Token: 0x060011FE RID: 4606 RVA: 0x000B39EB File Offset: 0x000B25EB
		private void InitTextReaderInput(string baseUriStr, TextReader input)
		{
			this.InitTextReaderInput(baseUriStr, null, input);
		}

		// Token: 0x060011FF RID: 4607 RVA: 0x000B39F8 File Offset: 0x000B25F8
		private void InitTextReaderInput(string baseUriStr, Uri baseUri, TextReader input)
		{
			this._ps.textReader = input;
			this._ps.baseUriStr = baseUriStr;
			this._ps.baseUri = baseUri;
			if (this._ps.chars == null)
			{
				if (this._laterInitParam != null && this._laterInitParam.useAsync)
				{
					this._ps.chars = new char[65537];
				}
				else
				{
					this._ps.chars = new char[4097];
				}
			}
			this._ps.encoding = Encoding.Unicode;
			this._ps.eolNormalized = !this._normalize;
			this._ps.appendMode = true;
			this.ReadData();
		}

		// Token: 0x06001200 RID: 4608 RVA: 0x000B3AB0 File Offset: 0x000B26B0
		private void InitStringInput(string baseUriStr, Encoding originalEncoding, string str)
		{
			this._ps.baseUriStr = baseUriStr;
			this._ps.baseUri = null;
			int length = str.Length;
			this._ps.chars = new char[length + 1];
			str.CopyTo(0, this._ps.chars, 0, str.Length);
			this._ps.charsUsed = length;
			this._ps.chars[length] = '\0';
			this._ps.encoding = originalEncoding;
			this._ps.eolNormalized = !this._normalize;
			this._ps.isEof = true;
		}

		// Token: 0x06001201 RID: 4609 RVA: 0x000B3B50 File Offset: 0x000B2750
		private void InitFragmentReader(XmlNodeType fragmentType, XmlParserContext parserContext, bool allowXmlDeclFragment)
		{
			this._fragmentParserContext = parserContext;
			if (parserContext != null)
			{
				if (parserContext.NamespaceManager != null)
				{
					this._namespaceManager = parserContext.NamespaceManager;
					this._xmlContext.defaultNamespace = this._namespaceManager.LookupNamespace(string.Empty);
				}
				else
				{
					this._namespaceManager = new XmlNamespaceManager(this._nameTable);
				}
				this._ps.baseUriStr = parserContext.BaseURI;
				this._ps.baseUri = null;
				this._xmlContext.xmlLang = parserContext.XmlLang;
				this._xmlContext.xmlSpace = parserContext.XmlSpace;
			}
			else
			{
				this._namespaceManager = new XmlNamespaceManager(this._nameTable);
				this._ps.baseUriStr = string.Empty;
				this._ps.baseUri = null;
			}
			this._reportedBaseUri = this._ps.baseUriStr;
			if (fragmentType <= XmlNodeType.Attribute)
			{
				if (fragmentType == XmlNodeType.Element)
				{
					this._nextParsingFunction = XmlTextReaderImpl.ParsingFunction.DocumentContent;
					goto IL_147;
				}
				if (fragmentType == XmlNodeType.Attribute)
				{
					this._ps.appendMode = false;
					this._parsingFunction = XmlTextReaderImpl.ParsingFunction.SwitchToInteractive;
					this._nextParsingFunction = XmlTextReaderImpl.ParsingFunction.FragmentAttribute;
					goto IL_147;
				}
			}
			else
			{
				if (fragmentType == XmlNodeType.Document)
				{
					goto IL_147;
				}
				if (fragmentType == XmlNodeType.XmlDeclaration)
				{
					if (allowXmlDeclFragment)
					{
						this._ps.appendMode = false;
						this._parsingFunction = XmlTextReaderImpl.ParsingFunction.SwitchToInteractive;
						this._nextParsingFunction = XmlTextReaderImpl.ParsingFunction.XmlDeclarationFragment;
						goto IL_147;
					}
				}
			}
			this.Throw(SR.Xml_PartialContentNodeTypeNotSupportedEx, fragmentType.ToString());
			return;
			IL_147:
			this._fragmentType = fragmentType;
			this._fragment = true;
		}

		// Token: 0x06001202 RID: 4610 RVA: 0x000B3CB4 File Offset: 0x000B28B4
		private void ProcessDtdFromParserContext(XmlParserContext context)
		{
			switch (this._dtdProcessing)
			{
			case DtdProcessing.Prohibit:
				this.ThrowWithoutLineInfo(SR.Xml_DtdIsProhibitedEx);
				return;
			case DtdProcessing.Ignore:
				break;
			case DtdProcessing.Parse:
				this.ParseDtdFromParserContext();
				break;
			default:
				return;
			}
		}

		// Token: 0x06001203 RID: 4611 RVA: 0x000B3CF0 File Offset: 0x000B28F0
		private void OpenUrl()
		{
			XmlResolver tempResolver = this.GetTempResolver();
			if (this._ps.baseUri == null)
			{
				this._ps.baseUri = tempResolver.ResolveUri(null, this._url);
				this._ps.baseUriStr = this._ps.baseUri.ToString();
			}
			try
			{
				this._ps.stream = (Stream)tempResolver.GetEntity(this._ps.baseUri, null, typeof(Stream));
			}
			catch
			{
				this.SetErrorState();
				throw;
			}
			if (this._ps.stream == null)
			{
				this.ThrowWithoutLineInfo(SR.Xml_CannotResolveUrl, this._ps.baseUriStr);
			}
			this.InitStreamInput(this._ps.baseUri, this._ps.baseUriStr, this._ps.stream, null);
			this._reportedEncoding = this._ps.encoding;
		}

		// Token: 0x06001204 RID: 4612 RVA: 0x000B3DF0 File Offset: 0x000B29F0
		private Encoding DetectEncoding()
		{
			if (this._ps.bytesUsed < 2)
			{
				return null;
			}
			int num = (int)this._ps.bytes[0] << 8 | (int)this._ps.bytes[1];
			int num2 = (this._ps.bytesUsed >= 4) ? ((int)this._ps.bytes[2] << 8 | (int)this._ps.bytes[3]) : 0;
			if (num <= 15360)
			{
				if (num != 0)
				{
					if (num != 60)
					{
						if (num == 15360)
						{
							if (num2 == 0)
							{
								return Ucs4Encoding.UCS4_Littleendian;
							}
							return Encoding.Unicode;
						}
					}
					else
					{
						if (num2 == 0)
						{
							return Ucs4Encoding.UCS4_3412;
						}
						return Encoding.BigEndianUnicode;
					}
				}
				else if (num2 <= 15360)
				{
					if (num2 == 60)
					{
						return Ucs4Encoding.UCS4_Bigendian;
					}
					if (num2 == 15360)
					{
						return Ucs4Encoding.UCS4_2143;
					}
				}
				else
				{
					if (num2 == 65279)
					{
						return Ucs4Encoding.UCS4_Bigendian;
					}
					if (num2 == 65534)
					{
						return Ucs4Encoding.UCS4_2143;
					}
				}
			}
			else if (num <= 61371)
			{
				if (num != 19567)
				{
					if (num == 61371)
					{
						if ((num2 & 65280) == 48896)
						{
							return new UTF8Encoding(true, true);
						}
					}
				}
				else if (num2 == 42900)
				{
					this.Throw(SR.Xml_UnknownEncoding, "ebcdic");
				}
			}
			else if (num != 65279)
			{
				if (num == 65534)
				{
					if (num2 == 0)
					{
						return Ucs4Encoding.UCS4_Littleendian;
					}
					return Encoding.Unicode;
				}
			}
			else
			{
				if (num2 == 0)
				{
					return Ucs4Encoding.UCS4_3412;
				}
				return Encoding.BigEndianUnicode;
			}
			return null;
		}

		// Token: 0x06001205 RID: 4613 RVA: 0x000B3F6C File Offset: 0x000B2B6C
		private void SetupEncoding(Encoding encoding)
		{
			if (encoding == null)
			{
				this._ps.encoding = Encoding.UTF8;
				this._ps.decoder = new SafeAsciiDecoder();
				return;
			}
			this._ps.encoding = encoding;
			XmlTextReaderImpl.ParsingState ps = this._ps;
			string webName = this._ps.encoding.WebName;
			Decoder decoder;
			if (!(webName == "utf-16"))
			{
				if (!(webName == "utf-16BE"))
				{
					decoder = encoding.GetDecoder();
				}
				else
				{
					decoder = new UTF16Decoder(true);
				}
			}
			else
			{
				decoder = new UTF16Decoder(false);
			}
			this._ps.decoder = decoder;
		}

		// Token: 0x06001206 RID: 4614 RVA: 0x000B4004 File Offset: 0x000B2C04
		private unsafe void EatPreamble()
		{
			ReadOnlySpan<byte> preamble = this._ps.encoding.Preamble;
			int length = preamble.Length;
			int num = 0;
			while (num < length && num < this._ps.bytesUsed && this._ps.bytes[num] == *preamble[num])
			{
				num++;
			}
			if (num == length)
			{
				this._ps.bytePos = length;
			}
		}

		// Token: 0x06001207 RID: 4615 RVA: 0x000B406C File Offset: 0x000B2C6C
		private void SwitchEncoding(Encoding newEncoding)
		{
			if ((newEncoding.WebName != this._ps.encoding.WebName || this._ps.decoder is SafeAsciiDecoder) && !this._afterResetState)
			{
				this.UnDecodeChars();
				this._ps.appendMode = false;
				this.SetupEncoding(newEncoding);
				this.ReadData();
			}
		}

		// Token: 0x06001208 RID: 4616 RVA: 0x000B40D0 File Offset: 0x000B2CD0
		private Encoding CheckEncoding(string newEncodingName)
		{
			if (this._ps.stream == null)
			{
				return this._ps.encoding;
			}
			if (string.Equals(newEncodingName, "ucs-2", StringComparison.OrdinalIgnoreCase) || string.Equals(newEncodingName, "utf-16", StringComparison.OrdinalIgnoreCase) || string.Equals(newEncodingName, "iso-10646-ucs-2", StringComparison.OrdinalIgnoreCase) || string.Equals(newEncodingName, "ucs-4", StringComparison.OrdinalIgnoreCase))
			{
				if (this._ps.encoding.WebName != "utf-16BE" && this._ps.encoding.WebName != "utf-16" && !string.Equals(newEncodingName, "ucs-4", StringComparison.OrdinalIgnoreCase))
				{
					if (this._afterResetState)
					{
						this.Throw(SR.Xml_EncodingSwitchAfterResetState, newEncodingName);
					}
					else
					{
						this.ThrowWithoutLineInfo(SR.Xml_MissingByteOrderMark);
					}
				}
				return this._ps.encoding;
			}
			Encoding encoding = null;
			if (string.Equals(newEncodingName, "utf-8", StringComparison.OrdinalIgnoreCase))
			{
				encoding = XmlTextReaderImpl.UTF8BomThrowing;
			}
			else
			{
				try
				{
					encoding = Encoding.GetEncoding(newEncodingName);
				}
				catch (NotSupportedException innerException)
				{
					this.Throw(SR.Xml_UnknownEncoding, newEncodingName, innerException);
				}
				catch (ArgumentException innerException2)
				{
					this.Throw(SR.Xml_UnknownEncoding, newEncodingName, innerException2);
				}
			}
			if (this._afterResetState && this._ps.encoding.WebName != encoding.WebName)
			{
				this.Throw(SR.Xml_EncodingSwitchAfterResetState, newEncodingName);
			}
			return encoding;
		}

		// Token: 0x06001209 RID: 4617 RVA: 0x000B4234 File Offset: 0x000B2E34
		private void UnDecodeChars()
		{
			if (this._maxCharactersInDocument > 0L)
			{
				this._charactersInDocument -= (long)(this._ps.charsUsed - this._ps.charPos);
			}
			if (this._maxCharactersFromEntities > 0L && this.InEntity)
			{
				this._charactersFromEntities -= (long)(this._ps.charsUsed - this._ps.charPos);
			}
			this._ps.bytePos = this._documentStartBytePos;
			if (this._ps.charPos > 0)
			{
				this._ps.bytePos = this._ps.bytePos + this._ps.encoding.GetByteCount(this._ps.chars, 0, this._ps.charPos);
			}
			this._ps.charsUsed = this._ps.charPos;
			this._ps.isEof = false;
		}

		// Token: 0x0600120A RID: 4618 RVA: 0x000B431E File Offset: 0x000B2F1E
		private void SwitchEncodingToUTF8()
		{
			this.SwitchEncoding(XmlTextReaderImpl.UTF8BomThrowing);
		}

		// Token: 0x0600120B RID: 4619 RVA: 0x000B432C File Offset: 0x000B2F2C
		private int ReadData()
		{
			if (this._ps.isEof)
			{
				return 0;
			}
			int num;
			if (this._ps.appendMode)
			{
				if (this._ps.charsUsed == this._ps.chars.Length - 1)
				{
					for (int i = 0; i < this._attrCount; i++)
					{
						this._nodes[this._index + i + 1].OnBufferInvalidated();
					}
					char[] array = new char[this._ps.chars.Length * 2];
					XmlTextReaderImpl.BlockCopyChars(this._ps.chars, 0, array, 0, this._ps.chars.Length);
					this._ps.chars = array;
				}
				if (this._ps.stream != null && this._ps.bytesUsed - this._ps.bytePos < 6 && this._ps.bytes.Length - this._ps.bytesUsed < 6)
				{
					byte[] array2 = new byte[this._ps.bytes.Length * 2];
					XmlTextReaderImpl.BlockCopy(this._ps.bytes, 0, array2, 0, this._ps.bytesUsed);
					this._ps.bytes = array2;
				}
				num = this._ps.chars.Length - this._ps.charsUsed - 1;
				if (num > 80)
				{
					num = 80;
				}
			}
			else
			{
				int num2 = this._ps.chars.Length;
				if (num2 - this._ps.charsUsed <= num2 / 2)
				{
					for (int j = 0; j < this._attrCount; j++)
					{
						this._nodes[this._index + j + 1].OnBufferInvalidated();
					}
					int num3 = this._ps.charsUsed - this._ps.charPos;
					if (num3 < num2 - 1)
					{
						this._ps.lineStartPos = this._ps.lineStartPos - this._ps.charPos;
						if (num3 > 0)
						{
							XmlTextReaderImpl.BlockCopyChars(this._ps.chars, this._ps.charPos, this._ps.chars, 0, num3);
						}
						this._ps.charPos = 0;
						this._ps.charsUsed = num3;
					}
					else
					{
						char[] array3 = new char[this._ps.chars.Length * 2];
						XmlTextReaderImpl.BlockCopyChars(this._ps.chars, 0, array3, 0, this._ps.chars.Length);
						this._ps.chars = array3;
					}
				}
				if (this._ps.stream != null)
				{
					int num4 = this._ps.bytesUsed - this._ps.bytePos;
					if (num4 <= 128)
					{
						if (num4 == 0)
						{
							this._ps.bytesUsed = 0;
						}
						else
						{
							XmlTextReaderImpl.BlockCopy(this._ps.bytes, this._ps.bytePos, this._ps.bytes, 0, num4);
							this._ps.bytesUsed = num4;
						}
						this._ps.bytePos = 0;
					}
				}
				num = this._ps.chars.Length - this._ps.charsUsed - 1;
			}
			if (this._ps.stream != null)
			{
				if (!this._ps.isStreamEof && this._ps.bytePos == this._ps.bytesUsed && this._ps.bytes.Length - this._ps.bytesUsed > 0)
				{
					int num5 = this._ps.stream.Read(this._ps.bytes, this._ps.bytesUsed, this._ps.bytes.Length - this._ps.bytesUsed);
					if (num5 == 0)
					{
						this._ps.isStreamEof = true;
					}
					this._ps.bytesUsed = this._ps.bytesUsed + num5;
				}
				int bytePos = this._ps.bytePos;
				num = this.GetChars(num);
				if (num == 0 && this._ps.bytePos != bytePos)
				{
					return this.ReadData();
				}
			}
			else if (this._ps.textReader != null)
			{
				num = this._ps.textReader.Read(this._ps.chars, this._ps.charsUsed, this._ps.chars.Length - this._ps.charsUsed - 1);
				this._ps.charsUsed = this._ps.charsUsed + num;
			}
			else
			{
				num = 0;
			}
			this.RegisterConsumedCharacters((long)num, this.InEntity);
			if (num == 0)
			{
				this._ps.isEof = true;
			}
			this._ps.chars[this._ps.charsUsed] = '\0';
			return num;
		}

		// Token: 0x0600120C RID: 4620 RVA: 0x000B47C8 File Offset: 0x000B33C8
		private int GetChars(int maxCharsCount)
		{
			int num = this._ps.bytesUsed - this._ps.bytePos;
			if (num == 0)
			{
				return 0;
			}
			int num2;
			try
			{
				bool flag;
				this._ps.decoder.Convert(this._ps.bytes, this._ps.bytePos, num, this._ps.chars, this._ps.charsUsed, maxCharsCount, false, out num, out num2, out flag);
			}
			catch (ArgumentException)
			{
				this.InvalidCharRecovery(ref num, out num2);
			}
			this._ps.bytePos = this._ps.bytePos + num;
			this._ps.charsUsed = this._ps.charsUsed + num2;
			return num2;
		}

		// Token: 0x0600120D RID: 4621 RVA: 0x000B4878 File Offset: 0x000B3478
		private void InvalidCharRecovery(ref int bytesCount, out int charsCount)
		{
			int num = 0;
			int i = 0;
			try
			{
				while (i < bytesCount)
				{
					int num2;
					int num3;
					bool flag;
					this._ps.decoder.Convert(this._ps.bytes, this._ps.bytePos + i, 1, this._ps.chars, this._ps.charsUsed + num, 2, false, out num2, out num3, out flag);
					num += num3;
					i += num2;
				}
			}
			catch (ArgumentException)
			{
			}
			if (num == 0)
			{
				this.Throw(this._ps.charsUsed, SR.Xml_InvalidCharInThisEncoding);
			}
			charsCount = num;
			bytesCount = i;
		}

		// Token: 0x0600120E RID: 4622 RVA: 0x000B4918 File Offset: 0x000B3518
		internal void Close(bool closeInput)
		{
			if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.ReaderClosed)
			{
				return;
			}
			while (this.InEntity)
			{
				this.PopParsingState();
			}
			this._ps.Close(closeInput);
			this._curNode = XmlTextReaderImpl.NodeData.None;
			this._parsingFunction = XmlTextReaderImpl.ParsingFunction.ReaderClosed;
			this._reportedEncoding = null;
			this._reportedBaseUri = string.Empty;
			this._readState = ReadState.Closed;
			this._fullAttrCleanup = false;
			this.ResetAttributes();
			this._laterInitParam = null;
		}

		// Token: 0x0600120F RID: 4623 RVA: 0x000B498A File Offset: 0x000B358A
		private void ShiftBuffer(int sourcePos, int destPos, int count)
		{
			XmlTextReaderImpl.BlockCopyChars(this._ps.chars, sourcePos, this._ps.chars, destPos, count);
		}

		// Token: 0x06001210 RID: 4624 RVA: 0x000B49AC File Offset: 0x000B35AC
		private bool ParseXmlDeclaration(bool isTextDecl)
		{
			while (this._ps.charsUsed - this._ps.charPos < 6)
			{
				if (this.ReadData() == 0)
				{
					IL_7D9:
					if (!isTextDecl)
					{
						this._parsingFunction = this._nextParsingFunction;
					}
					if (this._afterResetState)
					{
						string webName = this._ps.encoding.WebName;
						if (webName != "utf-8" && webName != "utf-16" && webName != "utf-16BE" && !(this._ps.encoding is Ucs4Encoding))
						{
							this.Throw(SR.Xml_EncodingSwitchAfterResetState, (this._ps.encoding.GetByteCount("A") == 1) ? "UTF-8" : "UTF-16");
						}
					}
					if (this._ps.decoder is SafeAsciiDecoder)
					{
						this.SwitchEncodingToUTF8();
					}
					this._ps.appendMode = false;
					return false;
				}
			}
			if (XmlConvert.StrEqual(this._ps.chars, this._ps.charPos, 5, "<?xml") && !this._xmlCharType.IsNameSingleChar(this._ps.chars[this._ps.charPos + 5]))
			{
				if (!isTextDecl)
				{
					this._curNode.SetLineInfo(this._ps.LineNo, this._ps.LinePos + 2);
					this._curNode.SetNamedNode(XmlNodeType.XmlDeclaration, this._xml);
				}
				this._ps.charPos = this._ps.charPos + 5;
				StringBuilder stringBuilder = isTextDecl ? new StringBuilder() : this._stringBuilder;
				int num = 0;
				Encoding encoding = null;
				for (;;)
				{
					int length = stringBuilder.Length;
					int num2 = this.EatWhitespaces((num == 0) ? null : stringBuilder);
					if (this._ps.chars[this._ps.charPos] == '?')
					{
						stringBuilder.Length = length;
						if (this._ps.chars[this._ps.charPos + 1] == '>')
						{
							break;
						}
						if (this._ps.charPos + 1 == this._ps.charsUsed)
						{
							goto IL_7B1;
						}
						this.ThrowUnexpectedToken("'>'");
					}
					if (num2 == 0 && num != 0)
					{
						this.ThrowUnexpectedToken("?>");
					}
					int num3 = this.ParseName();
					XmlTextReaderImpl.NodeData nodeData = null;
					char c = this._ps.chars[this._ps.charPos];
					if (c != 'e')
					{
						if (c != 's')
						{
							if (c != 'v' || !XmlConvert.StrEqual(this._ps.chars, this._ps.charPos, num3 - this._ps.charPos, "version") || num != 0)
							{
								goto IL_3B5;
							}
							if (!isTextDecl)
							{
								nodeData = this.AddAttributeNoChecks("version", 1);
							}
						}
						else
						{
							if (!XmlConvert.StrEqual(this._ps.chars, this._ps.charPos, num3 - this._ps.charPos, "standalone") || (num != 1 && num != 2) || isTextDecl)
							{
								goto IL_3B5;
							}
							if (!isTextDecl)
							{
								nodeData = this.AddAttributeNoChecks("standalone", 1);
							}
							num = 2;
						}
					}
					else
					{
						if (!XmlConvert.StrEqual(this._ps.chars, this._ps.charPos, num3 - this._ps.charPos, "encoding") || (num != 1 && (!isTextDecl || num != 0)))
						{
							goto IL_3B5;
						}
						if (!isTextDecl)
						{
							nodeData = this.AddAttributeNoChecks("encoding", 1);
						}
						num = 1;
					}
					IL_3CA:
					if (!isTextDecl)
					{
						nodeData.SetLineInfo(this._ps.LineNo, this._ps.LinePos);
					}
					stringBuilder.Append(this._ps.chars, this._ps.charPos, num3 - this._ps.charPos);
					this._ps.charPos = num3;
					if (this._ps.chars[this._ps.charPos] != '=')
					{
						this.EatWhitespaces(stringBuilder);
						if (this._ps.chars[this._ps.charPos] != '=')
						{
							this.ThrowUnexpectedToken("=");
						}
					}
					stringBuilder.Append('=');
					this._ps.charPos = this._ps.charPos + 1;
					char c2 = this._ps.chars[this._ps.charPos];
					if (c2 != '"' && c2 != '\'')
					{
						this.EatWhitespaces(stringBuilder);
						c2 = this._ps.chars[this._ps.charPos];
						if (c2 != '"' && c2 != '\'')
						{
							this.ThrowUnexpectedToken("\"", "'");
						}
					}
					stringBuilder.Append(c2);
					this._ps.charPos = this._ps.charPos + 1;
					if (!isTextDecl)
					{
						nodeData.quoteChar = c2;
						nodeData.SetLineInfo2(this._ps.LineNo, this._ps.LinePos);
					}
					int num4 = this._ps.charPos;
					char[] chars;
					for (;;)
					{
						chars = this._ps.chars;
						while (this._xmlCharType.IsAttributeValueChar(chars[num4]))
						{
							num4++;
						}
						if (this._ps.chars[num4] == c2)
						{
							break;
						}
						if (num4 != this._ps.charsUsed)
						{
							goto IL_79C;
						}
						if (this.ReadData() == 0)
						{
							goto Block_57;
						}
					}
					switch (num)
					{
					case 0:
						if (XmlConvert.StrEqual(this._ps.chars, this._ps.charPos, num4 - this._ps.charPos, "1.0"))
						{
							if (!isTextDecl)
							{
								nodeData.SetValue(this._ps.chars, this._ps.charPos, num4 - this._ps.charPos);
							}
							num = 1;
						}
						else
						{
							string arg = new string(this._ps.chars, this._ps.charPos, num4 - this._ps.charPos);
							this.Throw(SR.Xml_InvalidVersionNumber, arg);
						}
						break;
					case 1:
					{
						string text = new string(this._ps.chars, this._ps.charPos, num4 - this._ps.charPos);
						encoding = this.CheckEncoding(text);
						if (!isTextDecl)
						{
							nodeData.SetValue(text);
						}
						num = 2;
						break;
					}
					case 2:
						if (XmlConvert.StrEqual(this._ps.chars, this._ps.charPos, num4 - this._ps.charPos, "yes"))
						{
							this._standalone = true;
						}
						else if (XmlConvert.StrEqual(this._ps.chars, this._ps.charPos, num4 - this._ps.charPos, "no"))
						{
							this._standalone = false;
						}
						else
						{
							this.Throw(SR.Xml_InvalidXmlDecl, this._ps.LineNo, this._ps.LinePos - 1);
						}
						if (!isTextDecl)
						{
							nodeData.SetValue(this._ps.chars, this._ps.charPos, num4 - this._ps.charPos);
						}
						num = 3;
						break;
					}
					stringBuilder.Append(chars, this._ps.charPos, num4 - this._ps.charPos);
					stringBuilder.Append(c2);
					this._ps.charPos = num4 + 1;
					continue;
					Block_57:
					this.Throw(SR.Xml_UnclosedQuote);
					goto IL_7B1;
					IL_79C:
					this.Throw(isTextDecl ? SR.Xml_InvalidTextDecl : SR.Xml_InvalidXmlDecl);
					goto IL_7B1;
					IL_3B5:
					this.Throw(isTextDecl ? SR.Xml_InvalidTextDecl : SR.Xml_InvalidXmlDecl);
					goto IL_3CA;
					IL_7B1:
					if (this._ps.isEof || this.ReadData() == 0)
					{
						this.Throw(SR.Xml_UnexpectedEOF1);
					}
				}
				if (num == 0)
				{
					this.Throw(isTextDecl ? SR.Xml_InvalidTextDecl : SR.Xml_InvalidXmlDecl);
				}
				this._ps.charPos = this._ps.charPos + 2;
				if (!isTextDecl)
				{
					this._curNode.SetValue(stringBuilder.ToString());
					stringBuilder.Length = 0;
					this._nextParsingFunction = this._parsingFunction;
					this._parsingFunction = XmlTextReaderImpl.ParsingFunction.ResetAttributesRootLevel;
				}
				if (encoding == null)
				{
					if (isTextDecl)
					{
						this.Throw(SR.Xml_InvalidTextDecl);
					}
					if (this._afterResetState)
					{
						string webName2 = this._ps.encoding.WebName;
						if (webName2 != "utf-8" && webName2 != "utf-16" && webName2 != "utf-16BE" && !(this._ps.encoding is Ucs4Encoding))
						{
							this.Throw(SR.Xml_EncodingSwitchAfterResetState, (this._ps.encoding.GetByteCount("A") == 1) ? "UTF-8" : "UTF-16");
						}
					}
					if (this._ps.decoder is SafeAsciiDecoder)
					{
						this.SwitchEncodingToUTF8();
					}
				}
				else
				{
					this.SwitchEncoding(encoding);
				}
				this._ps.appendMode = false;
				return true;
			}
			goto IL_7D9;
		}

		// Token: 0x06001211 RID: 4625 RVA: 0x000B524C File Offset: 0x000B3E4C
		private bool ParseDocumentContent()
		{
			bool flag = false;
			int num;
			for (;;)
			{
				bool flag2 = false;
				num = this._ps.charPos;
				char[] chars = this._ps.chars;
				if (chars[num] == '<')
				{
					flag2 = true;
					if (this._ps.charsUsed - num >= 4)
					{
						num++;
						char c = chars[num];
						if (c != '!')
						{
							if (c != '/')
							{
								if (c != '?')
								{
									goto IL_1D3;
								}
								this._ps.charPos = num + 1;
								if (this.ParsePI())
								{
									break;
								}
								continue;
							}
							else
							{
								this.Throw(num + 1, SR.Xml_UnexpectedEndTag);
							}
						}
						else
						{
							num++;
							if (this._ps.charsUsed - num >= 2)
							{
								if (chars[num] == '-')
								{
									if (chars[num + 1] == '-')
									{
										this._ps.charPos = num + 2;
										if (this.ParseComment())
										{
											return true;
										}
										continue;
									}
									else
									{
										this.ThrowUnexpectedToken(num + 1, "-");
									}
								}
								else if (chars[num] == '[')
								{
									if (this._fragmentType != XmlNodeType.Document)
									{
										num++;
										if (this._ps.charsUsed - num >= 6)
										{
											if (XmlConvert.StrEqual(chars, num, 6, "CDATA["))
											{
												goto Block_14;
											}
											this.ThrowUnexpectedToken(num, "CDATA[");
										}
									}
									else
									{
										this.Throw(this._ps.charPos, SR.Xml_InvalidRootData);
									}
								}
								else if (this._fragmentType == XmlNodeType.Document || this._fragmentType == XmlNodeType.None)
								{
									this._fragmentType = XmlNodeType.Document;
									this._ps.charPos = num;
									if (this.ParseDoctypeDecl())
									{
										return true;
									}
									continue;
								}
								else if (this.ParseUnexpectedToken(num) == "DOCTYPE")
								{
									this.Throw(SR.Xml_BadDTDLocation);
								}
								else
								{
									this.ThrowUnexpectedToken(num, "<!--", "<[CDATA[");
								}
							}
						}
					}
				}
				else if (chars[num] == '&')
				{
					if (this._fragmentType == XmlNodeType.Document)
					{
						this.Throw(num, SR.Xml_InvalidRootData);
					}
					else
					{
						if (this._fragmentType == XmlNodeType.None)
						{
							this._fragmentType = XmlNodeType.Element;
						}
						int num2;
						XmlTextReaderImpl.EntityType entityType = this.HandleEntityReference(false, XmlTextReaderImpl.EntityExpandType.OnlyGeneral, out num2);
						if (entityType > XmlTextReaderImpl.EntityType.CharacterNamed)
						{
							if (entityType == XmlTextReaderImpl.EntityType.Unexpanded)
							{
								goto Block_26;
							}
							chars = this._ps.chars;
							num = this._ps.charPos;
							continue;
						}
						else
						{
							if (this.ParseText())
							{
								return true;
							}
							continue;
						}
					}
				}
				else if (num != this._ps.charsUsed && ((!this._v1Compat && !flag) || chars[num] != '\0'))
				{
					if (this._fragmentType == XmlNodeType.Document)
					{
						if (this.ParseRootLevelWhitespace())
						{
							return true;
						}
						continue;
					}
					else
					{
						if (this.ParseText())
						{
							goto Block_33;
						}
						continue;
					}
				}
				if (this.ReadData() != 0)
				{
					num = this._ps.charPos;
					num = this._ps.charPos;
					chars = this._ps.chars;
				}
				else
				{
					if (flag2)
					{
						this.Throw(SR.Xml_InvalidRootData);
					}
					if (!this.InEntity)
					{
						goto IL_34B;
					}
					if (this.HandleEntityEnd(true))
					{
						goto Block_39;
					}
				}
			}
			return true;
			Block_14:
			this._ps.charPos = num + 6;
			this.ParseCData();
			if (this._fragmentType == XmlNodeType.None)
			{
				this._fragmentType = XmlNodeType.Element;
			}
			return true;
			IL_1D3:
			if (this._rootElementParsed)
			{
				if (this._fragmentType == XmlNodeType.Document)
				{
					this.Throw(num, SR.Xml_MultipleRoots);
				}
				if (this._fragmentType == XmlNodeType.None)
				{
					this._fragmentType = XmlNodeType.Element;
				}
			}
			this._ps.charPos = num;
			this._rootElementParsed = true;
			this.ParseElement();
			return true;
			Block_26:
			if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.EntityReference)
			{
				this._parsingFunction = this._nextParsingFunction;
			}
			this.ParseEntityReference();
			return true;
			Block_33:
			if (this._fragmentType == XmlNodeType.None && this._curNode.type == XmlNodeType.Text)
			{
				this._fragmentType = XmlNodeType.Element;
			}
			return true;
			Block_39:
			this.SetupEndEntityNodeInContent();
			return true;
			IL_34B:
			if (!this._rootElementParsed && this._fragmentType == XmlNodeType.Document)
			{
				this.ThrowWithoutLineInfo(SR.Xml_MissingRoot);
			}
			if (this._fragmentType == XmlNodeType.None)
			{
				this._fragmentType = (this._rootElementParsed ? XmlNodeType.Document : XmlNodeType.Element);
			}
			this.OnEof();
			return false;
		}

		// Token: 0x06001212 RID: 4626 RVA: 0x000B5600 File Offset: 0x000B4200
		private bool ParseElementContent()
		{
			int num;
			for (;;)
			{
				num = this._ps.charPos;
				char[] chars = this._ps.chars;
				char c = chars[num];
				if (c != '&')
				{
					if (c == '<')
					{
						char c2 = chars[num + 1];
						if (c2 != '!')
						{
							if (c2 == '/')
							{
								goto IL_13B;
							}
							if (c2 == '?')
							{
								this._ps.charPos = num + 2;
								if (this.ParsePI())
								{
									break;
								}
								continue;
							}
							else if (num + 1 != this._ps.charsUsed)
							{
								goto Block_14;
							}
						}
						else
						{
							num += 2;
							if (this._ps.charsUsed - num >= 2)
							{
								if (chars[num] == '-')
								{
									if (chars[num + 1] == '-')
									{
										this._ps.charPos = num + 2;
										if (this.ParseComment())
										{
											return true;
										}
										continue;
									}
									else
									{
										this.ThrowUnexpectedToken(num + 1, "-");
									}
								}
								else if (chars[num] == '[')
								{
									num++;
									if (this._ps.charsUsed - num >= 6)
									{
										if (XmlConvert.StrEqual(chars, num, 6, "CDATA["))
										{
											goto Block_12;
										}
										this.ThrowUnexpectedToken(num, "CDATA[");
									}
								}
								else if (this.ParseUnexpectedToken(num) == "DOCTYPE")
								{
									this.Throw(SR.Xml_BadDTDLocation);
								}
								else
								{
									this.ThrowUnexpectedToken(num, "<!--", "<[CDATA[");
								}
							}
						}
					}
					else if (num != this._ps.charsUsed)
					{
						if (this.ParseText())
						{
							return true;
						}
						continue;
					}
					if (this.ReadData() == 0)
					{
						if (this._ps.charsUsed - this._ps.charPos != 0)
						{
							this.ThrowUnclosedElements();
						}
						if (!this.InEntity)
						{
							if (this._index == 0 && this._fragmentType != XmlNodeType.Document)
							{
								goto Block_22;
							}
							this.ThrowUnclosedElements();
						}
						if (this.HandleEntityEnd(true))
						{
							goto Block_23;
						}
					}
				}
				else if (this.ParseText())
				{
					return true;
				}
			}
			return true;
			Block_12:
			this._ps.charPos = num + 6;
			this.ParseCData();
			return true;
			IL_13B:
			this._ps.charPos = num + 2;
			this.ParseEndElement();
			return true;
			Block_14:
			this._ps.charPos = num + 1;
			this.ParseElement();
			return true;
			Block_22:
			this.OnEof();
			return false;
			Block_23:
			this.SetupEndEntityNodeInContent();
			return true;
		}

		// Token: 0x06001213 RID: 4627 RVA: 0x000B5814 File Offset: 0x000B4414
		private void ThrowUnclosedElements()
		{
			if (this._index == 0 && this._curNode.type != XmlNodeType.Element)
			{
				this.Throw(this._ps.charsUsed, SR.Xml_UnexpectedEOF1);
				return;
			}
			int i = (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.InIncrementalRead) ? this._index : (this._index - 1);
			this._stringBuilder.Length = 0;
			while (i >= 0)
			{
				XmlTextReaderImpl.NodeData nodeData = this._nodes[i];
				if (nodeData.type == XmlNodeType.Element)
				{
					this._stringBuilder.Append(nodeData.GetNameWPrefix(this._nameTable));
					if (i > 0)
					{
						this._stringBuilder.Append(", ");
					}
					else
					{
						this._stringBuilder.Append('.');
					}
				}
				i--;
			}
			this.Throw(this._ps.charsUsed, SR.Xml_UnexpectedEOFInElementContent, this._stringBuilder.ToString());
		}

		// Token: 0x06001214 RID: 4628 RVA: 0x000B58F0 File Offset: 0x000B44F0
		private void ParseElement()
		{
			int num = this._ps.charPos;
			char[] chars = this._ps.chars;
			int num2 = -1;
			this._curNode.SetLineInfo(this._ps.LineNo, this._ps.LinePos);
			while (this._xmlCharType.IsStartNCNameSingleChar(chars[num]))
			{
				num++;
				for (;;)
				{
					if (this._xmlCharType.IsNCNameSingleChar(chars[num]))
					{
						num++;
					}
					else
					{
						if (chars[num] != ':')
						{
							goto IL_9C;
						}
						if (num2 == -1)
						{
							break;
						}
						if (this._supportNamespaces)
						{
							goto Block_5;
						}
						num++;
					}
				}
				num2 = num;
				num++;
				continue;
				Block_5:
				this.Throw(num, SR.Xml_BadNameChar, XmlException.BuildCharExceptionArgs(':', '\0'));
				break;
				IL_9C:
				if (num + 1 >= this._ps.charsUsed)
				{
					break;
				}
				IL_C1:
				this._namespaceManager.PushScope();
				if (num2 == -1 || !this._supportNamespaces)
				{
					this._curNode.SetNamedNode(XmlNodeType.Element, this._nameTable.Add(chars, this._ps.charPos, num - this._ps.charPos));
				}
				else
				{
					int charPos = this._ps.charPos;
					int num3 = num2 - charPos;
					if (num3 == this._lastPrefix.Length && XmlConvert.StrEqual(chars, charPos, num3, this._lastPrefix))
					{
						this._curNode.SetNamedNode(XmlNodeType.Element, this._nameTable.Add(chars, num2 + 1, num - num2 - 1), this._lastPrefix, null);
					}
					else
					{
						this._curNode.SetNamedNode(XmlNodeType.Element, this._nameTable.Add(chars, num2 + 1, num - num2 - 1), this._nameTable.Add(chars, this._ps.charPos, num3), null);
						this._lastPrefix = this._curNode.prefix;
					}
				}
				char c = chars[num];
				bool flag = this._xmlCharType.IsWhiteSpace(c);
				if (flag)
				{
					this._ps.charPos = num;
					this.ParseAttributes();
					return;
				}
				if (c == '>')
				{
					this._ps.charPos = num + 1;
					this._parsingFunction = XmlTextReaderImpl.ParsingFunction.MoveToElementContent;
				}
				else if (c == '/')
				{
					if (num + 1 == this._ps.charsUsed)
					{
						this._ps.charPos = num;
						if (this.ReadData() == 0)
						{
							this.Throw(num, SR.Xml_UnexpectedEOF, ">");
						}
						num = this._ps.charPos;
						chars = this._ps.chars;
					}
					if (chars[num + 1] == '>')
					{
						this._curNode.IsEmptyElement = true;
						this._nextParsingFunction = this._parsingFunction;
						this._parsingFunction = XmlTextReaderImpl.ParsingFunction.PopEmptyElementContext;
						this._ps.charPos = num + 2;
					}
					else
					{
						this.ThrowUnexpectedToken(num, ">");
					}
				}
				else
				{
					this.Throw(num, SR.Xml_BadNameChar, XmlException.BuildCharExceptionArgs(chars, this._ps.charsUsed, num));
				}
				if (this._addDefaultAttributesAndNormalize)
				{
					this.AddDefaultAttributesAndNormalize();
				}
				this.ElementNamespaceLookup();
				return;
			}
			num = this.ParseQName(out num2);
			chars = this._ps.chars;
			goto IL_C1;
		}

		// Token: 0x06001215 RID: 4629 RVA: 0x000B5BC8 File Offset: 0x000B47C8
		private void AddDefaultAttributesAndNormalize()
		{
			IDtdAttributeListInfo dtdAttributeListInfo = this._dtdInfo.LookupAttributeList(this._curNode.localName, this._curNode.prefix);
			if (dtdAttributeListInfo == null)
			{
				return;
			}
			if (this._normalize && dtdAttributeListInfo.HasNonCDataAttributes)
			{
				for (int i = this._index + 1; i < this._index + 1 + this._attrCount; i++)
				{
					XmlTextReaderImpl.NodeData nodeData = this._nodes[i];
					IDtdAttributeInfo dtdAttributeInfo = dtdAttributeListInfo.LookupAttribute(nodeData.prefix, nodeData.localName);
					if (dtdAttributeInfo != null && dtdAttributeInfo.IsNonCDataType)
					{
						if (this.DtdValidation && this._standalone && dtdAttributeInfo.IsDeclaredInExternal)
						{
							string stringValue = nodeData.StringValue;
							nodeData.TrimSpacesInValue();
							if (stringValue != nodeData.StringValue)
							{
								this.SendValidationEvent(XmlSeverityType.Error, SR.Sch_StandAloneNormalization, nodeData.GetNameWPrefix(this._nameTable), nodeData.LineNo, nodeData.LinePos);
							}
						}
						else
						{
							nodeData.TrimSpacesInValue();
						}
					}
				}
			}
			IEnumerable<IDtdDefaultAttributeInfo> enumerable = dtdAttributeListInfo.LookupDefaultAttributes();
			if (enumerable != null)
			{
				int attrCount = this._attrCount;
				XmlTextReaderImpl.NodeData[] array = null;
				if (this._attrCount >= 250)
				{
					array = new XmlTextReaderImpl.NodeData[this._attrCount];
					Array.Copy(this._nodes, this._index + 1, array, 0, this._attrCount);
					object[] array2 = array;
					Array.Sort<object>(array2, XmlTextReaderImpl.DtdDefaultAttributeInfoToNodeDataComparer.Instance);
				}
				foreach (IDtdDefaultAttributeInfo dtdDefaultAttributeInfo in enumerable)
				{
					if (this.AddDefaultAttributeDtd(dtdDefaultAttributeInfo, true, array) && this.DtdValidation && this._standalone && dtdDefaultAttributeInfo.IsDeclaredInExternal)
					{
						string prefix = dtdDefaultAttributeInfo.Prefix;
						string arg = (prefix.Length == 0) ? dtdDefaultAttributeInfo.LocalName : (prefix + ":" + dtdDefaultAttributeInfo.LocalName);
						this.SendValidationEvent(XmlSeverityType.Error, SR.Sch_UnSpecifiedDefaultAttributeInExternalStandalone, arg, this._curNode.LineNo, this._curNode.LinePos);
					}
				}
				if (attrCount == 0 && this._attrNeedNamespaceLookup)
				{
					this.AttributeNamespaceLookup();
					this._attrNeedNamespaceLookup = false;
				}
			}
		}

		// Token: 0x06001216 RID: 4630 RVA: 0x000B5DF8 File Offset: 0x000B49F8
		private void ParseEndElement()
		{
			XmlTextReaderImpl.NodeData nodeData = this._nodes[this._index - 1];
			int length = nodeData.prefix.Length;
			int length2 = nodeData.localName.Length;
			while (this._ps.charsUsed - this._ps.charPos < length + length2 + 1 && this.ReadData() != 0)
			{
			}
			char[] chars = this._ps.chars;
			int num;
			if (nodeData.prefix.Length == 0)
			{
				if (!XmlConvert.StrEqual(chars, this._ps.charPos, length2, nodeData.localName))
				{
					this.ThrowTagMismatch(nodeData);
				}
				num = length2;
			}
			else
			{
				int num2 = this._ps.charPos + length;
				if (!XmlConvert.StrEqual(chars, this._ps.charPos, length, nodeData.prefix) || chars[num2] != ':' || !XmlConvert.StrEqual(chars, num2 + 1, length2, nodeData.localName))
				{
					this.ThrowTagMismatch(nodeData);
				}
				num = length2 + length + 1;
			}
			LineInfo lineInfo = new LineInfo(this._ps.lineNo, this._ps.LinePos);
			int num3;
			for (;;)
			{
				num3 = this._ps.charPos + num;
				chars = this._ps.chars;
				if (num3 != this._ps.charsUsed)
				{
					if (this._xmlCharType.IsNCNameSingleChar(chars[num3]) || chars[num3] == ':')
					{
						this.ThrowTagMismatch(nodeData);
					}
					if (chars[num3] != '>')
					{
						char c;
						while (this._xmlCharType.IsWhiteSpace(c = chars[num3]))
						{
							num3++;
							if (c != '\n')
							{
								if (c == '\r')
								{
									if (chars[num3] == '\n')
									{
										num3++;
									}
									else if (num3 == this._ps.charsUsed && !this._ps.isEof)
									{
										continue;
									}
									this.OnNewLine(num3);
								}
							}
							else
							{
								this.OnNewLine(num3);
							}
						}
					}
					if (chars[num3] == '>')
					{
						break;
					}
					if (num3 != this._ps.charsUsed)
					{
						this.ThrowUnexpectedToken(num3, ">");
					}
				}
				if (this.ReadData() == 0)
				{
					this.ThrowUnclosedElements();
				}
			}
			this._index--;
			this._curNode = this._nodes[this._index];
			nodeData.lineInfo = lineInfo;
			nodeData.type = XmlNodeType.EndElement;
			this._ps.charPos = num3 + 1;
			this._nextParsingFunction = ((this._index > 0) ? this._parsingFunction : XmlTextReaderImpl.ParsingFunction.DocumentContent);
			this._parsingFunction = XmlTextReaderImpl.ParsingFunction.PopElementContext;
		}

		// Token: 0x06001217 RID: 4631 RVA: 0x000B6064 File Offset: 0x000B4C64
		private void ThrowTagMismatch(XmlTextReaderImpl.NodeData startTag)
		{
			if (startTag.type == XmlNodeType.Element)
			{
				int num2;
				int num = this.ParseQName(out num2);
				string[] args = new string[]
				{
					startTag.GetNameWPrefix(this._nameTable),
					startTag.lineInfo.lineNo.ToString(CultureInfo.InvariantCulture),
					startTag.lineInfo.linePos.ToString(CultureInfo.InvariantCulture),
					new string(this._ps.chars, this._ps.charPos, num - this._ps.charPos)
				};
				this.Throw(SR.Xml_TagMismatchEx, args);
				return;
			}
			this.Throw(SR.Xml_UnexpectedEndTag);
		}

		// Token: 0x06001218 RID: 4632 RVA: 0x000B6110 File Offset: 0x000B4D10
		private void ParseAttributes()
		{
			int num = this._ps.charPos;
			char[] chars = this._ps.chars;
			for (;;)
			{
				IL_1A:
				int num2 = 0;
				char c;
				while (this._xmlCharType.IsWhiteSpace(c = chars[num]))
				{
					if (c == '\n')
					{
						this.OnNewLine(num + 1);
						num2++;
					}
					else if (c == '\r')
					{
						if (chars[num + 1] == '\n')
						{
							this.OnNewLine(num + 2);
							num2++;
							num++;
						}
						else if (num + 1 != this._ps.charsUsed)
						{
							this.OnNewLine(num + 1);
							num2++;
						}
						else
						{
							this._ps.charPos = num;
							IL_416:
							this._ps.lineNo = this._ps.lineNo - num2;
							if (this.ReadData() != 0)
							{
								num = this._ps.charPos;
								chars = this._ps.chars;
								goto IL_1A;
							}
							this.ThrowUnclosedElements();
							goto IL_1A;
						}
					}
					num++;
				}
				int num3 = 0;
				char c2;
				if (this._xmlCharType.IsStartNCNameSingleChar(c2 = chars[num]))
				{
					num3 = 1;
				}
				if (num3 == 0)
				{
					if (c2 == '>')
					{
						break;
					}
					if (c2 == '/')
					{
						if (num + 1 == this._ps.charsUsed)
						{
							goto IL_416;
						}
						if (chars[num + 1] == '>')
						{
							goto Block_11;
						}
						this.ThrowUnexpectedToken(num + 1, ">");
					}
					else
					{
						if (num == this._ps.charsUsed)
						{
							goto IL_416;
						}
						if (c2 != ':' || this._supportNamespaces)
						{
							this.Throw(num, SR.Xml_BadStartNameChar, XmlException.BuildCharExceptionArgs(chars, this._ps.charsUsed, num));
						}
					}
				}
				if (num == this._ps.charPos)
				{
					this.ThrowExpectingWhitespace(num);
				}
				this._ps.charPos = num;
				int linePos = this._ps.LinePos;
				int num4 = -1;
				num += num3;
				for (;;)
				{
					char c3;
					if (this._xmlCharType.IsNCNameSingleChar(c3 = chars[num]))
					{
						num++;
					}
					else
					{
						if (c3 != ':')
						{
							goto IL_22F;
						}
						if (num4 != -1)
						{
							if (this._supportNamespaces)
							{
								goto Block_18;
							}
							num++;
						}
						else
						{
							num4 = num;
							num++;
							if (!this._xmlCharType.IsStartNCNameSingleChar(chars[num]))
							{
								goto IL_218;
							}
							num++;
						}
					}
				}
				IL_254:
				XmlTextReaderImpl.NodeData nodeData = this.AddAttribute(num, num4);
				nodeData.SetLineInfo(this._ps.LineNo, linePos);
				if (chars[num] != '=')
				{
					this._ps.charPos = num;
					this.EatWhitespaces(null);
					num = this._ps.charPos;
					if (chars[num] != '=')
					{
						this.ThrowUnexpectedToken("=");
					}
				}
				num++;
				char c4 = chars[num];
				if (c4 != '"' && c4 != '\'')
				{
					this._ps.charPos = num;
					this.EatWhitespaces(null);
					num = this._ps.charPos;
					c4 = chars[num];
					if (c4 != '"' && c4 != '\'')
					{
						this.ThrowUnexpectedToken("\"", "'");
					}
				}
				num++;
				this._ps.charPos = num;
				nodeData.quoteChar = c4;
				nodeData.SetLineInfo2(this._ps.LineNo, this._ps.LinePos);
				char c5;
				while (this._xmlCharType.IsAttributeValueChar(c5 = chars[num]))
				{
					num++;
				}
				if (c5 == c4)
				{
					nodeData.SetValue(chars, this._ps.charPos, num - this._ps.charPos);
					num++;
					this._ps.charPos = num;
				}
				else
				{
					this.ParseAttributeValueSlow(num, c4, nodeData);
					num = this._ps.charPos;
					chars = this._ps.chars;
				}
				if (nodeData.prefix.Length == 0)
				{
					if (Ref.Equal(nodeData.localName, this._xmlNs))
					{
						this.OnDefaultNamespaceDecl(nodeData);
						continue;
					}
					continue;
				}
				else
				{
					if (Ref.Equal(nodeData.prefix, this._xmlNs))
					{
						this.OnNamespaceDecl(nodeData);
						continue;
					}
					if (Ref.Equal(nodeData.prefix, this._xml))
					{
						this.OnXmlReservedAttribute(nodeData);
						continue;
					}
					continue;
				}
				Block_18:
				this.Throw(num, SR.Xml_BadNameChar, XmlException.BuildCharExceptionArgs(':', '\0'));
				goto IL_254;
				IL_218:
				num = this.ParseQName(out num4);
				chars = this._ps.chars;
				goto IL_254;
				IL_22F:
				if (num + 1 >= this._ps.charsUsed)
				{
					num = this.ParseQName(out num4);
					chars = this._ps.chars;
					goto IL_254;
				}
				goto IL_254;
			}
			this._ps.charPos = num + 1;
			this._parsingFunction = XmlTextReaderImpl.ParsingFunction.MoveToElementContent;
			goto IL_456;
			Block_11:
			this._ps.charPos = num + 2;
			this._curNode.IsEmptyElement = true;
			this._nextParsingFunction = this._parsingFunction;
			this._parsingFunction = XmlTextReaderImpl.ParsingFunction.PopEmptyElementContext;
			IL_456:
			if (this._addDefaultAttributesAndNormalize)
			{
				this.AddDefaultAttributesAndNormalize();
			}
			this.ElementNamespaceLookup();
			if (this._attrNeedNamespaceLookup)
			{
				this.AttributeNamespaceLookup();
				this._attrNeedNamespaceLookup = false;
			}
			if (this._attrDuplWalkCount >= 250)
			{
				this.AttributeDuplCheck();
			}
		}

		// Token: 0x06001219 RID: 4633 RVA: 0x000B65B0 File Offset: 0x000B51B0
		private void ElementNamespaceLookup()
		{
			if (this._curNode.prefix.Length == 0)
			{
				this._curNode.ns = this._xmlContext.defaultNamespace;
				return;
			}
			this._curNode.ns = this.LookupNamespace(this._curNode);
		}

		// Token: 0x0600121A RID: 4634 RVA: 0x000B6600 File Offset: 0x000B5200
		private void AttributeNamespaceLookup()
		{
			for (int i = this._index + 1; i < this._index + this._attrCount + 1; i++)
			{
				XmlTextReaderImpl.NodeData nodeData = this._nodes[i];
				if (nodeData.type == XmlNodeType.Attribute && nodeData.prefix.Length > 0)
				{
					nodeData.ns = this.LookupNamespace(nodeData);
				}
			}
		}

		// Token: 0x0600121B RID: 4635 RVA: 0x000B665C File Offset: 0x000B525C
		private void AttributeDuplCheck()
		{
			if (this._attrCount < 250)
			{
				for (int i = this._index + 1; i < this._index + 1 + this._attrCount; i++)
				{
					XmlTextReaderImpl.NodeData nodeData = this._nodes[i];
					for (int j = i + 1; j < this._index + 1 + this._attrCount; j++)
					{
						if (Ref.Equal(nodeData.localName, this._nodes[j].localName) && Ref.Equal(nodeData.ns, this._nodes[j].ns))
						{
							this.Throw(SR.Xml_DupAttributeName, this._nodes[j].GetNameWPrefix(this._nameTable), this._nodes[j].LineNo, this._nodes[j].LinePos);
						}
					}
				}
				return;
			}
			if (this._attrDuplSortingArray == null || this._attrDuplSortingArray.Length < this._attrCount)
			{
				this._attrDuplSortingArray = new XmlTextReaderImpl.NodeData[this._attrCount];
			}
			Array.Copy(this._nodes, this._index + 1, this._attrDuplSortingArray, 0, this._attrCount);
			Array.Sort<XmlTextReaderImpl.NodeData>(this._attrDuplSortingArray, 0, this._attrCount);
			XmlTextReaderImpl.NodeData nodeData2 = this._attrDuplSortingArray[0];
			for (int k = 1; k < this._attrCount; k++)
			{
				XmlTextReaderImpl.NodeData nodeData3 = this._attrDuplSortingArray[k];
				if (Ref.Equal(nodeData2.localName, nodeData3.localName) && Ref.Equal(nodeData2.ns, nodeData3.ns))
				{
					this.Throw(SR.Xml_DupAttributeName, nodeData3.GetNameWPrefix(this._nameTable), nodeData3.LineNo, nodeData3.LinePos);
				}
				nodeData2 = nodeData3;
			}
		}

		// Token: 0x0600121C RID: 4636 RVA: 0x000B680C File Offset: 0x000B540C
		private void OnDefaultNamespaceDecl(XmlTextReaderImpl.NodeData attr)
		{
			if (!this._supportNamespaces)
			{
				return;
			}
			string text = this._nameTable.Add(attr.StringValue);
			attr.ns = this._nameTable.Add("http://www.w3.org/2000/xmlns/");
			if (!this._curNode.xmlContextPushed)
			{
				this.PushXmlContext();
			}
			this._xmlContext.defaultNamespace = text;
			this.AddNamespace(string.Empty, text, attr);
		}

		// Token: 0x0600121D RID: 4637 RVA: 0x000B6878 File Offset: 0x000B5478
		private void OnNamespaceDecl(XmlTextReaderImpl.NodeData attr)
		{
			if (!this._supportNamespaces)
			{
				return;
			}
			string text = this._nameTable.Add(attr.StringValue);
			if (text.Length == 0)
			{
				this.Throw(SR.Xml_BadNamespaceDecl, attr.lineInfo2.lineNo, attr.lineInfo2.linePos - 1);
			}
			this.AddNamespace(attr.localName, text, attr);
		}

		// Token: 0x0600121E RID: 4638 RVA: 0x000B68DC File Offset: 0x000B54DC
		private void OnXmlReservedAttribute(XmlTextReaderImpl.NodeData attr)
		{
			string localName = attr.localName;
			if (!(localName == "space"))
			{
				if (!(localName == "lang"))
				{
					return;
				}
				if (!this._curNode.xmlContextPushed)
				{
					this.PushXmlContext();
				}
				this._xmlContext.xmlLang = attr.StringValue;
				return;
			}
			else
			{
				if (!this._curNode.xmlContextPushed)
				{
					this.PushXmlContext();
				}
				string a = XmlConvert.TrimString(attr.StringValue);
				if (a == "preserve")
				{
					this._xmlContext.xmlSpace = XmlSpace.Preserve;
					return;
				}
				if (!(a == "default"))
				{
					this.Throw(SR.Xml_InvalidXmlSpace, attr.StringValue, attr.lineInfo.lineNo, attr.lineInfo.linePos);
					return;
				}
				this._xmlContext.xmlSpace = XmlSpace.Default;
				return;
			}
		}

		// Token: 0x0600121F RID: 4639 RVA: 0x000B69AC File Offset: 0x000B55AC
		private void ParseAttributeValueSlow(int curPos, char quoteChar, XmlTextReaderImpl.NodeData attr)
		{
			int num = curPos;
			char[] chars = this._ps.chars;
			int entityId = this._ps.entityId;
			int num2 = 0;
			LineInfo lineInfo = new LineInfo(this._ps.lineNo, this._ps.LinePos);
			XmlTextReaderImpl.NodeData nodeData = null;
			for (;;)
			{
				if (!this._xmlCharType.IsAttributeValueChar(chars[num]))
				{
					if (num - this._ps.charPos > 0)
					{
						this._stringBuilder.Append(chars, this._ps.charPos, num - this._ps.charPos);
						this._ps.charPos = num;
					}
					if (chars[num] == quoteChar && entityId == this._ps.entityId)
					{
						goto IL_63C;
					}
					char c = chars[num];
					if (c <= '&')
					{
						switch (c)
						{
						case '\t':
							num++;
							if (this._normalize)
							{
								this._stringBuilder.Append(' ');
								this._ps.charPos = this._ps.charPos + 1;
								continue;
							}
							continue;
						case '\n':
							num++;
							this.OnNewLine(num);
							if (this._normalize)
							{
								this._stringBuilder.Append(' ');
								this._ps.charPos = this._ps.charPos + 1;
								continue;
							}
							continue;
						case '\v':
						case '\f':
							goto IL_4F1;
						case '\r':
							if (chars[num + 1] == '\n')
							{
								num += 2;
								if (this._normalize)
								{
									this._stringBuilder.Append(this._ps.eolNormalized ? "  " : " ");
									this._ps.charPos = num;
								}
							}
							else
							{
								if (num + 1 >= this._ps.charsUsed && !this._ps.isEof)
								{
									goto IL_547;
								}
								num++;
								if (this._normalize)
								{
									this._stringBuilder.Append(' ');
									this._ps.charPos = num;
								}
							}
							this.OnNewLine(num);
							continue;
						default:
							if (c != '"')
							{
								if (c != '&')
								{
									goto IL_4F1;
								}
								if (num - this._ps.charPos > 0)
								{
									this._stringBuilder.Append(chars, this._ps.charPos, num - this._ps.charPos);
								}
								this._ps.charPos = num;
								int entityId2 = this._ps.entityId;
								LineInfo lineInfo2 = new LineInfo(this._ps.lineNo, this._ps.LinePos + 1);
								switch (this.HandleEntityReference(true, XmlTextReaderImpl.EntityExpandType.All, out num))
								{
								case XmlTextReaderImpl.EntityType.CharacterDec:
								case XmlTextReaderImpl.EntityType.CharacterHex:
								case XmlTextReaderImpl.EntityType.CharacterNamed:
									break;
								case XmlTextReaderImpl.EntityType.Expanded:
								case XmlTextReaderImpl.EntityType.Skipped:
								case XmlTextReaderImpl.EntityType.FakeExpanded:
									goto IL_4D4;
								case XmlTextReaderImpl.EntityType.Unexpanded:
									if (this._parsingMode == XmlTextReaderImpl.ParsingMode.Full && this._ps.entityId == entityId)
									{
										int num3 = this._stringBuilder.Length - num2;
										if (num3 > 0)
										{
											XmlTextReaderImpl.NodeData nodeData2 = new XmlTextReaderImpl.NodeData();
											nodeData2.lineInfo = lineInfo;
											nodeData2.depth = attr.depth + 1;
											nodeData2.SetValueNode(XmlNodeType.Text, this._stringBuilder.ToString(num2, num3));
											this.AddAttributeChunkToList(attr, nodeData2, ref nodeData);
										}
										this._ps.charPos = this._ps.charPos + 1;
										string text = this.ParseEntityName();
										XmlTextReaderImpl.NodeData nodeData3 = new XmlTextReaderImpl.NodeData();
										nodeData3.lineInfo = lineInfo2;
										nodeData3.depth = attr.depth + 1;
										nodeData3.SetNamedNode(XmlNodeType.EntityReference, text);
										this.AddAttributeChunkToList(attr, nodeData3, ref nodeData);
										this._stringBuilder.Append('&');
										this._stringBuilder.Append(text);
										this._stringBuilder.Append(';');
										num2 = this._stringBuilder.Length;
										lineInfo.Set(this._ps.LineNo, this._ps.LinePos);
										this._fullAttrCleanup = true;
									}
									else
									{
										this._ps.charPos = this._ps.charPos + 1;
										this.ParseEntityName();
									}
									num = this._ps.charPos;
									break;
								case XmlTextReaderImpl.EntityType.ExpandedInAttribute:
									if (this._parsingMode == XmlTextReaderImpl.ParsingMode.Full && entityId2 == entityId)
									{
										int num4 = this._stringBuilder.Length - num2;
										if (num4 > 0)
										{
											XmlTextReaderImpl.NodeData nodeData4 = new XmlTextReaderImpl.NodeData();
											nodeData4.lineInfo = lineInfo;
											nodeData4.depth = attr.depth + 1;
											nodeData4.SetValueNode(XmlNodeType.Text, this._stringBuilder.ToString(num2, num4));
											this.AddAttributeChunkToList(attr, nodeData4, ref nodeData);
										}
										XmlTextReaderImpl.NodeData nodeData5 = new XmlTextReaderImpl.NodeData();
										nodeData5.lineInfo = lineInfo2;
										nodeData5.depth = attr.depth + 1;
										nodeData5.SetNamedNode(XmlNodeType.EntityReference, this._ps.entity.Name);
										this.AddAttributeChunkToList(attr, nodeData5, ref nodeData);
										this._fullAttrCleanup = true;
									}
									num = this._ps.charPos;
									break;
								default:
									goto IL_4D4;
								}
								IL_4E0:
								chars = this._ps.chars;
								continue;
								IL_4D4:
								num = this._ps.charPos;
								goto IL_4E0;
							}
							break;
						}
					}
					else if (c != '\'')
					{
						if (c == '<')
						{
							this.Throw(num, SR.Xml_BadAttributeChar, XmlException.BuildCharExceptionArgs('<', '\0'));
							goto IL_547;
						}
						if (c != '>')
						{
							goto IL_4F1;
						}
					}
					num++;
					continue;
					IL_4F1:
					if (num != this._ps.charsUsed)
					{
						char ch = chars[num];
						if (XmlCharType.IsHighSurrogate((int)ch))
						{
							if (num + 1 == this._ps.charsUsed)
							{
								goto IL_547;
							}
							num++;
							if (XmlCharType.IsLowSurrogate((int)chars[num]))
							{
								num++;
								continue;
							}
						}
						this.ThrowInvalidChar(chars, this._ps.charsUsed, num);
					}
					IL_547:
					if (this.ReadData() == 0)
					{
						if (this._ps.charsUsed - this._ps.charPos > 0)
						{
							if (this._ps.chars[this._ps.charPos] != '\r')
							{
								this.Throw(SR.Xml_UnexpectedEOF1);
							}
						}
						else
						{
							if (!this.InEntity)
							{
								if (this._fragmentType == XmlNodeType.Attribute)
								{
									break;
								}
								this.Throw(SR.Xml_UnclosedQuote);
							}
							if (this.HandleEntityEnd(true))
							{
								this.Throw(SR.Xml_InternalError);
							}
							if (entityId == this._ps.entityId)
							{
								num2 = this._stringBuilder.Length;
								lineInfo.Set(this._ps.LineNo, this._ps.LinePos);
							}
						}
					}
					num = this._ps.charPos;
					chars = this._ps.chars;
				}
				else
				{
					num++;
				}
			}
			if (entityId != this._ps.entityId)
			{
				this.Throw(SR.Xml_EntityRefNesting);
			}
			IL_63C:
			if (attr.nextAttrValueChunk != null)
			{
				int num5 = this._stringBuilder.Length - num2;
				if (num5 > 0)
				{
					XmlTextReaderImpl.NodeData nodeData6 = new XmlTextReaderImpl.NodeData();
					nodeData6.lineInfo = lineInfo;
					nodeData6.depth = attr.depth + 1;
					nodeData6.SetValueNode(XmlNodeType.Text, this._stringBuilder.ToString(num2, num5));
					this.AddAttributeChunkToList(attr, nodeData6, ref nodeData);
				}
			}
			this._ps.charPos = num + 1;
			attr.SetValue(this._stringBuilder.ToString());
			this._stringBuilder.Length = 0;
		}

		// Token: 0x06001220 RID: 4640 RVA: 0x000B707C File Offset: 0x000B5C7C
		private void AddAttributeChunkToList(XmlTextReaderImpl.NodeData attr, XmlTextReaderImpl.NodeData chunk, ref XmlTextReaderImpl.NodeData lastChunk)
		{
			if (lastChunk == null)
			{
				lastChunk = chunk;
				attr.nextAttrValueChunk = chunk;
				return;
			}
			lastChunk.nextAttrValueChunk = chunk;
			lastChunk = chunk;
		}

		// Token: 0x06001221 RID: 4641 RVA: 0x000B7098 File Offset: 0x000B5C98
		private bool ParseText()
		{
			int num = 0;
			if (this._parsingMode != XmlTextReaderImpl.ParsingMode.Full)
			{
				int num2;
				int num3;
				while (!this.ParseText(out num2, out num3, ref num))
				{
				}
			}
			else
			{
				this._curNode.SetLineInfo(this._ps.LineNo, this._ps.LinePos);
				int num2;
				int num3;
				if (this.ParseText(out num2, out num3, ref num))
				{
					if (num3 - num2 != 0)
					{
						XmlNodeType textNodeType = this.GetTextNodeType(num);
						if (textNodeType != XmlNodeType.None)
						{
							this._curNode.SetValueNode(textNodeType, this._ps.chars, num2, num3 - num2);
							return true;
						}
					}
				}
				else if (this._v1Compat)
				{
					do
					{
						if (num3 - num2 > 0)
						{
							this._stringBuilder.Append(this._ps.chars, num2, num3 - num2);
						}
					}
					while (!this.ParseText(out num2, out num3, ref num));
					if (num3 - num2 > 0)
					{
						this._stringBuilder.Append(this._ps.chars, num2, num3 - num2);
					}
					XmlNodeType textNodeType2 = this.GetTextNodeType(num);
					if (textNodeType2 != XmlNodeType.None)
					{
						this._curNode.SetValueNode(textNodeType2, this._stringBuilder.ToString());
						this._stringBuilder.Length = 0;
						return true;
					}
					this._stringBuilder.Length = 0;
				}
				else
				{
					if (num > 32)
					{
						this._curNode.SetValueNode(XmlNodeType.Text, this._ps.chars, num2, num3 - num2);
						this._nextParsingFunction = this._parsingFunction;
						this._parsingFunction = XmlTextReaderImpl.ParsingFunction.PartialTextValue;
						return true;
					}
					if (num3 - num2 > 0)
					{
						this._stringBuilder.Append(this._ps.chars, num2, num3 - num2);
					}
					bool flag;
					do
					{
						flag = this.ParseText(out num2, out num3, ref num);
						if (num3 - num2 > 0)
						{
							this._stringBuilder.Append(this._ps.chars, num2, num3 - num2);
						}
					}
					while (!flag && num <= 32 && this._stringBuilder.Length < 4096);
					XmlNodeType xmlNodeType = (this._stringBuilder.Length < 4096) ? this.GetTextNodeType(num) : XmlNodeType.Text;
					if (xmlNodeType != XmlNodeType.None)
					{
						this._curNode.SetValueNode(xmlNodeType, this._stringBuilder.ToString());
						this._stringBuilder.Length = 0;
						if (!flag)
						{
							this._nextParsingFunction = this._parsingFunction;
							this._parsingFunction = XmlTextReaderImpl.ParsingFunction.PartialTextValue;
						}
						return true;
					}
					this._stringBuilder.Length = 0;
					if (!flag)
					{
						while (!this.ParseText(out num2, out num3, ref num))
						{
						}
					}
				}
			}
			if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.ReportEndEntity)
			{
				this.SetupEndEntityNodeInContent();
				this._parsingFunction = this._nextParsingFunction;
				return true;
			}
			if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.EntityReference)
			{
				this._parsingFunction = this._nextNextParsingFunction;
				this.ParseEntityReference();
				return true;
			}
			return false;
		}

		// Token: 0x06001222 RID: 4642 RVA: 0x000B7324 File Offset: 0x000B5F24
		private bool ParseText(out int startPos, out int endPos, ref int outOrChars)
		{
			char[] chars = this._ps.chars;
			int num = this._ps.charPos;
			int num2 = 0;
			int num3 = -1;
			int num4 = outOrChars;
			char c;
			int num7;
			for (;;)
			{
				if (!this._xmlCharType.IsTextChar(c = chars[num]))
				{
					if (c <= '&')
					{
						switch (c)
						{
						case '\t':
							num++;
							continue;
						case '\n':
							num++;
							this.OnNewLine(num);
							continue;
						case '\v':
						case '\f':
							break;
						case '\r':
							if (chars[num + 1] == '\n')
							{
								if (!this._ps.eolNormalized && this._parsingMode == XmlTextReaderImpl.ParsingMode.Full)
								{
									if (num - this._ps.charPos > 0)
									{
										if (num2 == 0)
										{
											num2 = 1;
											num3 = num;
										}
										else
										{
											this.ShiftBuffer(num3 + num2, num3, num - num3 - num2);
											num3 = num - num2;
											num2++;
										}
									}
									else
									{
										this._ps.charPos = this._ps.charPos + 1;
									}
								}
								num += 2;
							}
							else
							{
								if (num + 1 >= this._ps.charsUsed && !this._ps.isEof)
								{
									goto IL_362;
								}
								if (!this._ps.eolNormalized)
								{
									chars[num] = '\n';
								}
								num++;
							}
							this.OnNewLine(num);
							continue;
						default:
							if (c == '&')
							{
								int num6;
								XmlTextReaderImpl.EntityType entityType;
								int num5;
								if ((num5 = this.ParseCharRefInline(num, out num6, out entityType)) > 0)
								{
									if (num2 > 0)
									{
										this.ShiftBuffer(num3 + num2, num3, num - num3 - num2);
									}
									num3 = num - num2;
									num2 += num5 - num - num6;
									num = num5;
									if (!this._xmlCharType.IsWhiteSpace(chars[num5 - num6]) || (this._v1Compat && entityType == XmlTextReaderImpl.EntityType.CharacterDec))
									{
										num4 |= 255;
										continue;
									}
									continue;
								}
								else
								{
									if (num > this._ps.charPos)
									{
										goto IL_42B;
									}
									switch (this.HandleEntityReference(false, XmlTextReaderImpl.EntityExpandType.All, out num))
									{
									case XmlTextReaderImpl.EntityType.CharacterDec:
										if (!this._v1Compat)
										{
											goto IL_21D;
										}
										num4 |= 255;
										break;
									case XmlTextReaderImpl.EntityType.CharacterHex:
									case XmlTextReaderImpl.EntityType.CharacterNamed:
										goto IL_21D;
									case XmlTextReaderImpl.EntityType.Expanded:
									case XmlTextReaderImpl.EntityType.Skipped:
									case XmlTextReaderImpl.EntityType.FakeExpanded:
										goto IL_245;
									case XmlTextReaderImpl.EntityType.Unexpanded:
										goto IL_1F0;
									default:
										goto IL_245;
									}
									IL_251:
									chars = this._ps.chars;
									continue;
									IL_245:
									num = this._ps.charPos;
									goto IL_251;
									IL_21D:
									if (!this._xmlCharType.IsWhiteSpace(this._ps.chars[num - 1]))
									{
										num4 |= 255;
										goto IL_251;
									}
									goto IL_251;
								}
							}
							break;
						}
					}
					else
					{
						if (c == '<')
						{
							goto IL_42B;
						}
						if (c == ']')
						{
							if (this._ps.charsUsed - num >= 3 || this._ps.isEof)
							{
								if (chars[num + 1] == ']' && chars[num + 2] == '>')
								{
									this.Throw(num, SR.Xml_CDATAEndInText);
								}
								num4 |= 93;
								num++;
								continue;
							}
							goto IL_362;
						}
					}
					if (num != this._ps.charsUsed)
					{
						char c2 = chars[num];
						if (XmlCharType.IsHighSurrogate((int)c2))
						{
							if (num + 1 == this._ps.charsUsed)
							{
								goto IL_362;
							}
							num++;
							if (XmlCharType.IsLowSurrogate((int)chars[num]))
							{
								num++;
								num4 |= (int)c2;
								continue;
							}
						}
						num7 = num - this._ps.charPos;
						if (this.ZeroEndingStream(num))
						{
							goto Block_29;
						}
						this.ThrowInvalidChar(this._ps.chars, this._ps.charsUsed, this._ps.charPos + num7);
					}
					IL_362:
					if (num > this._ps.charPos)
					{
						goto IL_42B;
					}
					if (this.ReadData() == 0)
					{
						if (this._ps.charsUsed - this._ps.charPos > 0)
						{
							if (this._ps.chars[this._ps.charPos] != '\r' && this._ps.chars[this._ps.charPos] != ']')
							{
								this.Throw(SR.Xml_UnexpectedEOF1);
							}
						}
						else
						{
							if (!this.InEntity)
							{
								goto IL_41F;
							}
							if (this.HandleEntityEnd(true))
							{
								goto Block_36;
							}
						}
					}
					num = this._ps.charPos;
					chars = this._ps.chars;
				}
				else
				{
					num4 |= (int)c;
					num++;
				}
			}
			IL_1F0:
			this._nextParsingFunction = this._parsingFunction;
			this._parsingFunction = XmlTextReaderImpl.ParsingFunction.EntityReference;
			goto IL_41F;
			Block_29:
			chars = this._ps.chars;
			num = this._ps.charPos + num7;
			goto IL_42B;
			Block_36:
			this._nextParsingFunction = this._parsingFunction;
			this._parsingFunction = XmlTextReaderImpl.ParsingFunction.ReportEndEntity;
			IL_41F:
			startPos = (endPos = num);
			return true;
			IL_42B:
			if (this._parsingMode == XmlTextReaderImpl.ParsingMode.Full && num2 > 0)
			{
				this.ShiftBuffer(num3 + num2, num3, num - num3 - num2);
			}
			startPos = this._ps.charPos;
			endPos = num - num2;
			this._ps.charPos = num;
			outOrChars = num4;
			return c == '<';
		}

		// Token: 0x06001223 RID: 4643 RVA: 0x000B77A0 File Offset: 0x000B63A0
		private void FinishPartialValue()
		{
			this._curNode.CopyTo(this._readValueOffset, this._stringBuilder);
			int num = 0;
			int num2;
			int num3;
			while (!this.ParseText(out num2, out num3, ref num))
			{
				this._stringBuilder.Append(this._ps.chars, num2, num3 - num2);
			}
			this._stringBuilder.Append(this._ps.chars, num2, num3 - num2);
			this._curNode.SetValue(this._stringBuilder.ToString());
			this._stringBuilder.Length = 0;
		}

		// Token: 0x06001224 RID: 4644 RVA: 0x000B7830 File Offset: 0x000B6430
		private void FinishOtherValueIterator()
		{
			switch (this._parsingFunction)
			{
			case XmlTextReaderImpl.ParsingFunction.InReadAttributeValue:
				break;
			case XmlTextReaderImpl.ParsingFunction.InReadValueChunk:
				if (this._incReadState == XmlTextReaderImpl.IncrementalReadState.ReadValueChunk_OnPartialValue)
				{
					this.FinishPartialValue();
					this._incReadState = XmlTextReaderImpl.IncrementalReadState.ReadValueChunk_OnCachedValue;
					return;
				}
				if (this._readValueOffset > 0)
				{
					this._curNode.SetValue(this._curNode.StringValue.Substring(this._readValueOffset));
					this._readValueOffset = 0;
					return;
				}
				break;
			case XmlTextReaderImpl.ParsingFunction.InReadContentAsBinary:
			case XmlTextReaderImpl.ParsingFunction.InReadElementContentAsBinary:
				switch (this._incReadState)
				{
				case XmlTextReaderImpl.IncrementalReadState.ReadContentAsBinary_OnCachedValue:
					if (this._readValueOffset > 0)
					{
						this._curNode.SetValue(this._curNode.StringValue.Substring(this._readValueOffset));
						this._readValueOffset = 0;
						return;
					}
					break;
				case XmlTextReaderImpl.IncrementalReadState.ReadContentAsBinary_OnPartialValue:
					this.FinishPartialValue();
					this._incReadState = XmlTextReaderImpl.IncrementalReadState.ReadContentAsBinary_OnCachedValue;
					return;
				case XmlTextReaderImpl.IncrementalReadState.ReadContentAsBinary_End:
					this._curNode.SetValue(string.Empty);
					break;
				default:
					return;
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x06001225 RID: 4645 RVA: 0x000B791C File Offset: 0x000B651C
		[MethodImpl(MethodImplOptions.NoInlining)]
		private void SkipPartialTextValue()
		{
			int num = 0;
			this._parsingFunction = this._nextParsingFunction;
			int num2;
			int num3;
			while (!this.ParseText(out num2, out num3, ref num))
			{
			}
		}

		// Token: 0x06001226 RID: 4646 RVA: 0x000B7945 File Offset: 0x000B6545
		private void FinishReadValueChunk()
		{
			this._readValueOffset = 0;
			if (this._incReadState == XmlTextReaderImpl.IncrementalReadState.ReadValueChunk_OnPartialValue)
			{
				this.SkipPartialTextValue();
				return;
			}
			this._parsingFunction = this._nextParsingFunction;
			this._nextParsingFunction = this._nextNextParsingFunction;
		}

		// Token: 0x06001227 RID: 4647 RVA: 0x000B7978 File Offset: 0x000B6578
		private void FinishReadContentAsBinary()
		{
			this._readValueOffset = 0;
			if (this._incReadState == XmlTextReaderImpl.IncrementalReadState.ReadContentAsBinary_OnPartialValue)
			{
				this.SkipPartialTextValue();
			}
			else
			{
				this._parsingFunction = this._nextParsingFunction;
				this._nextParsingFunction = this._nextNextParsingFunction;
			}
			if (this._incReadState != XmlTextReaderImpl.IncrementalReadState.ReadContentAsBinary_End)
			{
				while (this.MoveToNextContentNode(true))
				{
				}
			}
		}

		// Token: 0x06001228 RID: 4648 RVA: 0x000B79CC File Offset: 0x000B65CC
		private void FinishReadElementContentAsBinary()
		{
			this.FinishReadContentAsBinary();
			if (this._curNode.type != XmlNodeType.EndElement)
			{
				this.Throw(SR.Xml_InvalidNodeType, this._curNode.type.ToString());
			}
			this._outerReader.Read();
		}

		// Token: 0x06001229 RID: 4649 RVA: 0x000B7A1C File Offset: 0x000B661C
		private bool ParseRootLevelWhitespace()
		{
			XmlNodeType whitespaceType = this.GetWhitespaceType();
			if (whitespaceType == XmlNodeType.None)
			{
				this.EatWhitespaces(null);
				if (this._ps.chars[this._ps.charPos] == '<' || this._ps.charsUsed - this._ps.charPos == 0 || this.ZeroEndingStream(this._ps.charPos))
				{
					return false;
				}
			}
			else
			{
				this._curNode.SetLineInfo(this._ps.LineNo, this._ps.LinePos);
				this.EatWhitespaces(this._stringBuilder);
				if (this._ps.chars[this._ps.charPos] == '<' || this._ps.charsUsed - this._ps.charPos == 0 || this.ZeroEndingStream(this._ps.charPos))
				{
					if (this._stringBuilder.Length > 0)
					{
						this._curNode.SetValueNode(whitespaceType, this._stringBuilder.ToString());
						this._stringBuilder.Length = 0;
						return true;
					}
					return false;
				}
			}
			if (this._xmlCharType.IsCharData(this._ps.chars[this._ps.charPos]))
			{
				this.Throw(SR.Xml_InvalidRootData);
			}
			else
			{
				this.ThrowInvalidChar(this._ps.chars, this._ps.charsUsed, this._ps.charPos);
			}
			return false;
		}

		// Token: 0x0600122A RID: 4650 RVA: 0x000B7B8C File Offset: 0x000B678C
		private void ParseEntityReference()
		{
			this._ps.charPos = this._ps.charPos + 1;
			this._curNode.SetLineInfo(this._ps.LineNo, this._ps.LinePos);
			this._curNode.SetNamedNode(XmlNodeType.EntityReference, this.ParseEntityName());
		}

		// Token: 0x0600122B RID: 4651 RVA: 0x000B7BDC File Offset: 0x000B67DC
		private XmlTextReaderImpl.EntityType HandleEntityReference(bool isInAttributeValue, XmlTextReaderImpl.EntityExpandType expandType, out int charRefEndPos)
		{
			if (this._ps.charPos + 1 == this._ps.charsUsed && this.ReadData() == 0)
			{
				this.Throw(SR.Xml_UnexpectedEOF1);
			}
			if (this._ps.chars[this._ps.charPos + 1] == '#')
			{
				XmlTextReaderImpl.EntityType result;
				charRefEndPos = this.ParseNumericCharRef(expandType != XmlTextReaderImpl.EntityExpandType.OnlyGeneral, null, out result);
				return result;
			}
			charRefEndPos = this.ParseNamedCharRef(expandType != XmlTextReaderImpl.EntityExpandType.OnlyGeneral, null);
			if (charRefEndPos >= 0)
			{
				return XmlTextReaderImpl.EntityType.CharacterNamed;
			}
			if (expandType == XmlTextReaderImpl.EntityExpandType.OnlyCharacter || (this._entityHandling != EntityHandling.ExpandEntities && (!isInAttributeValue || !this._validatingReaderCompatFlag)))
			{
				return XmlTextReaderImpl.EntityType.Unexpanded;
			}
			this._ps.charPos = this._ps.charPos + 1;
			int linePos = this._ps.LinePos;
			int num;
			try
			{
				num = this.ParseName();
			}
			catch (XmlException)
			{
				this.Throw(SR.Xml_ErrorParsingEntityName, this._ps.LineNo, linePos);
				return XmlTextReaderImpl.EntityType.Skipped;
			}
			if (this._ps.chars[num] != ';')
			{
				this.ThrowUnexpectedToken(num, ";");
			}
			int linePos2 = this._ps.LinePos;
			string name = this._nameTable.Add(this._ps.chars, this._ps.charPos, num - this._ps.charPos);
			this._ps.charPos = num + 1;
			charRefEndPos = -1;
			XmlTextReaderImpl.EntityType result2 = this.HandleGeneralEntityReference(name, isInAttributeValue, false, linePos2);
			this._reportedBaseUri = this._ps.baseUriStr;
			this._reportedEncoding = this._ps.encoding;
			return result2;
		}

		// Token: 0x0600122C RID: 4652 RVA: 0x000B7D6C File Offset: 0x000B696C
		private XmlTextReaderImpl.EntityType HandleGeneralEntityReference(string name, bool isInAttributeValue, bool pushFakeEntityIfNullResolver, int entityStartLinePos)
		{
			IDtdEntityInfo dtdEntityInfo = null;
			if (this._dtdInfo == null && this._fragmentParserContext != null && this._fragmentParserContext.HasDtdInfo && this._dtdProcessing == DtdProcessing.Parse)
			{
				this.ParseDtdFromParserContext();
			}
			if (this._dtdInfo == null || (dtdEntityInfo = this._dtdInfo.LookupEntity(name)) == null)
			{
				if (this._disableUndeclaredEntityCheck)
				{
					dtdEntityInfo = new SchemaEntity(new XmlQualifiedName(name), false)
					{
						Text = string.Empty
					};
				}
				else
				{
					this.Throw(SR.Xml_UndeclaredEntity, name, this._ps.LineNo, entityStartLinePos);
				}
			}
			if (dtdEntityInfo.IsUnparsedEntity)
			{
				if (this._disableUndeclaredEntityCheck)
				{
					dtdEntityInfo = new SchemaEntity(new XmlQualifiedName(name), false)
					{
						Text = string.Empty
					};
				}
				else
				{
					this.Throw(SR.Xml_UnparsedEntityRef, name, this._ps.LineNo, entityStartLinePos);
				}
			}
			if (this._standalone && dtdEntityInfo.IsDeclaredInExternal)
			{
				this.Throw(SR.Xml_ExternalEntityInStandAloneDocument, dtdEntityInfo.Name, this._ps.LineNo, entityStartLinePos);
			}
			if (dtdEntityInfo.IsExternal)
			{
				if (isInAttributeValue)
				{
					this.Throw(SR.Xml_ExternalEntityInAttValue, name, this._ps.LineNo, entityStartLinePos);
					return XmlTextReaderImpl.EntityType.Skipped;
				}
				if (this._parsingMode == XmlTextReaderImpl.ParsingMode.SkipContent)
				{
					return XmlTextReaderImpl.EntityType.Skipped;
				}
				if (this.IsResolverNull)
				{
					if (pushFakeEntityIfNullResolver)
					{
						this.PushExternalEntity(dtdEntityInfo);
						this._curNode.entityId = this._ps.entityId;
						return XmlTextReaderImpl.EntityType.FakeExpanded;
					}
					return XmlTextReaderImpl.EntityType.Skipped;
				}
				else
				{
					this.PushExternalEntity(dtdEntityInfo);
					this._curNode.entityId = this._ps.entityId;
					if (!isInAttributeValue || !this._validatingReaderCompatFlag)
					{
						return XmlTextReaderImpl.EntityType.Expanded;
					}
					return XmlTextReaderImpl.EntityType.ExpandedInAttribute;
				}
			}
			else
			{
				if (this._parsingMode == XmlTextReaderImpl.ParsingMode.SkipContent)
				{
					return XmlTextReaderImpl.EntityType.Skipped;
				}
				this.PushInternalEntity(dtdEntityInfo);
				this._curNode.entityId = this._ps.entityId;
				if (!isInAttributeValue || !this._validatingReaderCompatFlag)
				{
					return XmlTextReaderImpl.EntityType.Expanded;
				}
				return XmlTextReaderImpl.EntityType.ExpandedInAttribute;
			}
		}

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x0600122D RID: 4653 RVA: 0x000B7F33 File Offset: 0x000B6B33
		private bool InEntity
		{
			get
			{
				return this._parsingStatesStackTop >= 0;
			}
		}

		// Token: 0x0600122E RID: 4654 RVA: 0x000B7F44 File Offset: 0x000B6B44
		private bool HandleEntityEnd(bool checkEntityNesting)
		{
			if (this._parsingStatesStackTop == -1)
			{
				this.Throw(SR.Xml_InternalError);
			}
			if (this._ps.entityResolvedManually)
			{
				this._index--;
				if (checkEntityNesting && this._ps.entityId != this._nodes[this._index].entityId)
				{
					this.Throw(SR.Xml_IncompleteEntity);
				}
				this._lastEntity = this._ps.entity;
				this.PopEntity();
				return true;
			}
			if (checkEntityNesting && this._ps.entityId != this._nodes[this._index].entityId)
			{
				this.Throw(SR.Xml_IncompleteEntity);
			}
			this.PopEntity();
			this._reportedEncoding = this._ps.encoding;
			this._reportedBaseUri = this._ps.baseUriStr;
			return false;
		}

		// Token: 0x0600122F RID: 4655 RVA: 0x000B801C File Offset: 0x000B6C1C
		private void SetupEndEntityNodeInContent()
		{
			this._reportedEncoding = this._ps.encoding;
			this._reportedBaseUri = this._ps.baseUriStr;
			this._curNode = this._nodes[this._index];
			this._curNode.SetNamedNode(XmlNodeType.EndEntity, this._lastEntity.Name);
			this._curNode.lineInfo.Set(this._ps.lineNo, this._ps.LinePos - 1);
			if (this._index == 0 && this._parsingFunction == XmlTextReaderImpl.ParsingFunction.ElementContent)
			{
				this._parsingFunction = XmlTextReaderImpl.ParsingFunction.DocumentContent;
			}
		}

		// Token: 0x06001230 RID: 4656 RVA: 0x000B80B8 File Offset: 0x000B6CB8
		private void SetupEndEntityNodeInAttribute()
		{
			this._curNode = this._nodes[this._index + this._attrCount + 1];
			XmlTextReaderImpl.NodeData curNode = this._curNode;
			curNode.lineInfo.linePos = curNode.lineInfo.linePos + this._curNode.localName.Length;
			this._curNode.type = XmlNodeType.EndEntity;
		}

		// Token: 0x06001231 RID: 4657 RVA: 0x000B8112 File Offset: 0x000B6D12
		private bool ParsePI()
		{
			return this.ParsePI(null);
		}

		// Token: 0x06001232 RID: 4658 RVA: 0x000B811C File Offset: 0x000B6D1C
		private bool ParsePI(StringBuilder piInDtdStringBuilder)
		{
			if (this._parsingMode == XmlTextReaderImpl.ParsingMode.Full)
			{
				this._curNode.SetLineInfo(this._ps.LineNo, this._ps.LinePos);
			}
			int num = this.ParseName();
			string text = this._nameTable.Add(this._ps.chars, this._ps.charPos, num - this._ps.charPos);
			if (string.Equals(text, "xml", StringComparison.OrdinalIgnoreCase))
			{
				this.Throw(text.Equals("xml") ? SR.Xml_XmlDeclNotFirst : SR.Xml_InvalidPIName, text);
			}
			this._ps.charPos = num;
			if (piInDtdStringBuilder == null)
			{
				if (!this._ignorePIs && this._parsingMode == XmlTextReaderImpl.ParsingMode.Full)
				{
					this._curNode.SetNamedNode(XmlNodeType.ProcessingInstruction, text);
				}
			}
			else
			{
				piInDtdStringBuilder.Append(text);
			}
			char c = this._ps.chars[this._ps.charPos];
			if (this.EatWhitespaces(piInDtdStringBuilder) == 0)
			{
				if (this._ps.charsUsed - this._ps.charPos < 2)
				{
					this.ReadData();
				}
				if (c != '?' || this._ps.chars[this._ps.charPos + 1] != '>')
				{
					this.Throw(SR.Xml_BadNameChar, XmlException.BuildCharExceptionArgs(this._ps.chars, this._ps.charsUsed, this._ps.charPos));
				}
			}
			int num2;
			int num3;
			if (this.ParsePIValue(out num2, out num3))
			{
				if (piInDtdStringBuilder == null)
				{
					if (this._ignorePIs)
					{
						return false;
					}
					if (this._parsingMode == XmlTextReaderImpl.ParsingMode.Full)
					{
						this._curNode.SetValue(this._ps.chars, num2, num3 - num2);
					}
				}
				else
				{
					piInDtdStringBuilder.Append(this._ps.chars, num2, num3 - num2);
				}
			}
			else
			{
				StringBuilder stringBuilder;
				if (piInDtdStringBuilder == null)
				{
					if (this._ignorePIs || this._parsingMode != XmlTextReaderImpl.ParsingMode.Full)
					{
						while (!this.ParsePIValue(out num2, out num3))
						{
						}
						return false;
					}
					stringBuilder = this._stringBuilder;
				}
				else
				{
					stringBuilder = piInDtdStringBuilder;
				}
				do
				{
					stringBuilder.Append(this._ps.chars, num2, num3 - num2);
				}
				while (!this.ParsePIValue(out num2, out num3));
				stringBuilder.Append(this._ps.chars, num2, num3 - num2);
				if (piInDtdStringBuilder == null)
				{
					this._curNode.SetValue(this._stringBuilder.ToString());
					this._stringBuilder.Length = 0;
				}
			}
			return true;
		}

		// Token: 0x06001233 RID: 4659 RVA: 0x000B8374 File Offset: 0x000B6F74
		private bool ParsePIValue(out int outStartPos, out int outEndPos)
		{
			if (this._ps.charsUsed - this._ps.charPos < 2 && this.ReadData() == 0)
			{
				this.Throw(this._ps.charsUsed, SR.Xml_UnexpectedEOF, "PI");
			}
			int num = this._ps.charPos;
			char[] chars = this._ps.chars;
			int num2 = 0;
			int num3 = -1;
			for (;;)
			{
				char c;
				if (!this._xmlCharType.IsTextChar(c = chars[num]) || c == '?')
				{
					char c2 = chars[num];
					if (c2 <= '&')
					{
						switch (c2)
						{
						case '\t':
							break;
						case '\n':
							num++;
							this.OnNewLine(num);
							continue;
						case '\v':
						case '\f':
							goto IL_1EC;
						case '\r':
							if (chars[num + 1] == '\n')
							{
								if (!this._ps.eolNormalized && this._parsingMode == XmlTextReaderImpl.ParsingMode.Full)
								{
									if (num - this._ps.charPos > 0)
									{
										if (num2 == 0)
										{
											num2 = 1;
											num3 = num;
										}
										else
										{
											this.ShiftBuffer(num3 + num2, num3, num - num3 - num2);
											num3 = num - num2;
											num2++;
										}
									}
									else
									{
										this._ps.charPos = this._ps.charPos + 1;
									}
								}
								num += 2;
							}
							else
							{
								if (num + 1 >= this._ps.charsUsed && !this._ps.isEof)
								{
									goto IL_247;
								}
								if (!this._ps.eolNormalized)
								{
									chars[num] = '\n';
								}
								num++;
							}
							this.OnNewLine(num);
							continue;
						default:
							if (c2 != '&')
							{
								goto IL_1EC;
							}
							break;
						}
					}
					else if (c2 != '<')
					{
						if (c2 != '?')
						{
							if (c2 != ']')
							{
								goto IL_1EC;
							}
						}
						else
						{
							if (chars[num + 1] == '>')
							{
								break;
							}
							if (num + 1 != this._ps.charsUsed)
							{
								num++;
								continue;
							}
							goto IL_247;
						}
					}
					num++;
					continue;
					IL_1EC:
					if (num == this._ps.charsUsed)
					{
						goto IL_247;
					}
					char ch = chars[num];
					if (XmlCharType.IsHighSurrogate((int)ch))
					{
						if (num + 1 == this._ps.charsUsed)
						{
							goto IL_247;
						}
						num++;
						if (XmlCharType.IsLowSurrogate((int)chars[num]))
						{
							num++;
							continue;
						}
					}
					this.ThrowInvalidChar(chars, this._ps.charsUsed, num);
				}
				else
				{
					num++;
				}
			}
			if (num2 > 0)
			{
				this.ShiftBuffer(num3 + num2, num3, num - num3 - num2);
				outEndPos = num - num2;
			}
			else
			{
				outEndPos = num;
			}
			outStartPos = this._ps.charPos;
			this._ps.charPos = num + 2;
			return true;
			IL_247:
			if (num2 > 0)
			{
				this.ShiftBuffer(num3 + num2, num3, num - num3 - num2);
				outEndPos = num - num2;
			}
			else
			{
				outEndPos = num;
			}
			outStartPos = this._ps.charPos;
			this._ps.charPos = num;
			return false;
		}

		// Token: 0x06001234 RID: 4660 RVA: 0x000B8600 File Offset: 0x000B7200
		private bool ParseComment()
		{
			if (this._ignoreComments)
			{
				XmlTextReaderImpl.ParsingMode parsingMode = this._parsingMode;
				this._parsingMode = XmlTextReaderImpl.ParsingMode.SkipNode;
				this.ParseCDataOrComment(XmlNodeType.Comment);
				this._parsingMode = parsingMode;
				return false;
			}
			this.ParseCDataOrComment(XmlNodeType.Comment);
			return true;
		}

		// Token: 0x06001235 RID: 4661 RVA: 0x000B863B File Offset: 0x000B723B
		private void ParseCData()
		{
			this.ParseCDataOrComment(XmlNodeType.CDATA);
		}

		// Token: 0x06001236 RID: 4662 RVA: 0x000B8644 File Offset: 0x000B7244
		private void ParseCDataOrComment(XmlNodeType type)
		{
			int num;
			int num2;
			if (this._parsingMode != XmlTextReaderImpl.ParsingMode.Full)
			{
				while (!this.ParseCDataOrComment(type, out num, out num2))
				{
				}
				return;
			}
			this._curNode.SetLineInfo(this._ps.LineNo, this._ps.LinePos);
			if (this.ParseCDataOrComment(type, out num, out num2))
			{
				this._curNode.SetValueNode(type, this._ps.chars, num, num2 - num);
				return;
			}
			do
			{
				this._stringBuilder.Append(this._ps.chars, num, num2 - num);
			}
			while (!this.ParseCDataOrComment(type, out num, out num2));
			this._stringBuilder.Append(this._ps.chars, num, num2 - num);
			this._curNode.SetValueNode(type, this._stringBuilder.ToString());
			this._stringBuilder.Length = 0;
		}

		// Token: 0x06001237 RID: 4663 RVA: 0x000B871C File Offset: 0x000B731C
		private bool ParseCDataOrComment(XmlNodeType type, out int outStartPos, out int outEndPos)
		{
			if (this._ps.charsUsed - this._ps.charPos < 3 && this.ReadData() == 0)
			{
				this.Throw(SR.Xml_UnexpectedEOF, (type == XmlNodeType.Comment) ? "Comment" : "CDATA");
			}
			int num = this._ps.charPos;
			char[] chars = this._ps.chars;
			int num2 = 0;
			int num3 = -1;
			char c = (type == XmlNodeType.Comment) ? '-' : ']';
			for (;;)
			{
				char c2;
				if (!this._xmlCharType.IsTextChar(c2 = chars[num]) || c2 == c)
				{
					if (chars[num] == c)
					{
						if (chars[num + 1] == c)
						{
							if (chars[num + 2] == '>')
							{
								break;
							}
							if (num + 2 == this._ps.charsUsed)
							{
								goto IL_280;
							}
							if (type == XmlNodeType.Comment)
							{
								this.Throw(num, SR.Xml_InvalidCommentChars);
							}
						}
						else if (num + 1 == this._ps.charsUsed)
						{
							goto IL_280;
						}
						num++;
					}
					else
					{
						char c3 = chars[num];
						if (c3 <= '&')
						{
							switch (c3)
							{
							case '\t':
								break;
							case '\n':
								num++;
								this.OnNewLine(num);
								continue;
							case '\v':
							case '\f':
								goto IL_22A;
							case '\r':
								if (chars[num + 1] == '\n')
								{
									if (!this._ps.eolNormalized && this._parsingMode == XmlTextReaderImpl.ParsingMode.Full)
									{
										if (num - this._ps.charPos > 0)
										{
											if (num2 == 0)
											{
												num2 = 1;
												num3 = num;
											}
											else
											{
												this.ShiftBuffer(num3 + num2, num3, num - num3 - num2);
												num3 = num - num2;
												num2++;
											}
										}
										else
										{
											this._ps.charPos = this._ps.charPos + 1;
										}
									}
									num += 2;
								}
								else
								{
									if (num + 1 >= this._ps.charsUsed && !this._ps.isEof)
									{
										goto IL_280;
									}
									if (!this._ps.eolNormalized)
									{
										chars[num] = '\n';
									}
									num++;
								}
								this.OnNewLine(num);
								continue;
							default:
								if (c3 != '&')
								{
									goto IL_22A;
								}
								break;
							}
						}
						else if (c3 != '<' && c3 != ']')
						{
							goto IL_22A;
						}
						num++;
						continue;
						IL_22A:
						if (num == this._ps.charsUsed)
						{
							goto IL_280;
						}
						char ch = chars[num];
						if (!XmlCharType.IsHighSurrogate((int)ch))
						{
							goto IL_26D;
						}
						if (num + 1 == this._ps.charsUsed)
						{
							goto IL_280;
						}
						num++;
						if (!XmlCharType.IsLowSurrogate((int)chars[num]))
						{
							goto IL_26D;
						}
						num++;
					}
				}
				else
				{
					num++;
				}
			}
			if (num2 > 0)
			{
				this.ShiftBuffer(num3 + num2, num3, num - num3 - num2);
				outEndPos = num - num2;
			}
			else
			{
				outEndPos = num;
			}
			outStartPos = this._ps.charPos;
			this._ps.charPos = num + 3;
			return true;
			IL_26D:
			this.ThrowInvalidChar(chars, this._ps.charsUsed, num);
			IL_280:
			if (num2 > 0)
			{
				this.ShiftBuffer(num3 + num2, num3, num - num3 - num2);
				outEndPos = num - num2;
			}
			else
			{
				outEndPos = num;
			}
			outStartPos = this._ps.charPos;
			this._ps.charPos = num;
			return false;
		}

		// Token: 0x06001238 RID: 4664 RVA: 0x000B89E0 File Offset: 0x000B75E0
		private bool ParseDoctypeDecl()
		{
			if (this._dtdProcessing == DtdProcessing.Prohibit)
			{
				this.ThrowWithoutLineInfo(this._v1Compat ? SR.Xml_DtdIsProhibited : SR.Xml_DtdIsProhibitedEx);
			}
			while (this._ps.charsUsed - this._ps.charPos < 8)
			{
				if (this.ReadData() == 0)
				{
					this.Throw(SR.Xml_UnexpectedEOF, "DOCTYPE");
				}
			}
			if (!XmlConvert.StrEqual(this._ps.chars, this._ps.charPos, 7, "DOCTYPE"))
			{
				this.ThrowUnexpectedToken((!this._rootElementParsed && this._dtdInfo == null) ? "DOCTYPE" : "<!--");
			}
			if (!this._xmlCharType.IsWhiteSpace(this._ps.chars[this._ps.charPos + 7]))
			{
				this.ThrowExpectingWhitespace(this._ps.charPos + 7);
			}
			if (this._dtdInfo != null)
			{
				this.Throw(this._ps.charPos - 2, SR.Xml_MultipleDTDsProvided);
			}
			if (this._rootElementParsed)
			{
				this.Throw(this._ps.charPos - 2, SR.Xml_DtdAfterRootElement);
			}
			this._ps.charPos = this._ps.charPos + 8;
			this.EatWhitespaces(null);
			if (this._dtdProcessing == DtdProcessing.Parse)
			{
				this._curNode.SetLineInfo(this._ps.LineNo, this._ps.LinePos);
				this.ParseDtd();
				this._nextParsingFunction = this._parsingFunction;
				this._parsingFunction = XmlTextReaderImpl.ParsingFunction.ResetAttributesRootLevel;
				return true;
			}
			this.SkipDtd();
			return false;
		}

		// Token: 0x06001239 RID: 4665 RVA: 0x000B8B68 File Offset: 0x000B7768
		private void ParseDtd()
		{
			IDtdParser dtdParser = DtdParser.Create();
			this._dtdInfo = dtdParser.ParseInternalDtd(new XmlTextReaderImpl.DtdParserProxy(this), true);
			if ((this._validatingReaderCompatFlag || !this._v1Compat) && (this._dtdInfo.HasDefaultAttributes || this._dtdInfo.HasNonCDataAttributes))
			{
				this._addDefaultAttributesAndNormalize = true;
			}
			this._curNode.SetNamedNode(XmlNodeType.DocumentType, this._dtdInfo.Name.ToString(), string.Empty, null);
			this._curNode.SetValue(this._dtdInfo.InternalDtdSubset);
		}

		// Token: 0x0600123A RID: 4666 RVA: 0x000B8BF8 File Offset: 0x000B77F8
		private void SkipDtd()
		{
			int num;
			int charPos = this.ParseQName(out num);
			this._ps.charPos = charPos;
			this.EatWhitespaces(null);
			if (this._ps.chars[this._ps.charPos] == 'P')
			{
				while (this._ps.charsUsed - this._ps.charPos < 6)
				{
					if (this.ReadData() == 0)
					{
						this.Throw(SR.Xml_UnexpectedEOF1);
					}
				}
				if (!XmlConvert.StrEqual(this._ps.chars, this._ps.charPos, 6, "PUBLIC"))
				{
					this.ThrowUnexpectedToken("PUBLIC");
				}
				this._ps.charPos = this._ps.charPos + 6;
				if (this.EatWhitespaces(null) == 0)
				{
					this.ThrowExpectingWhitespace(this._ps.charPos);
				}
				this.SkipPublicOrSystemIdLiteral();
				if (this.EatWhitespaces(null) == 0)
				{
					this.ThrowExpectingWhitespace(this._ps.charPos);
				}
				this.SkipPublicOrSystemIdLiteral();
				this.EatWhitespaces(null);
			}
			else if (this._ps.chars[this._ps.charPos] == 'S')
			{
				while (this._ps.charsUsed - this._ps.charPos < 6)
				{
					if (this.ReadData() == 0)
					{
						this.Throw(SR.Xml_UnexpectedEOF1);
					}
				}
				if (!XmlConvert.StrEqual(this._ps.chars, this._ps.charPos, 6, "SYSTEM"))
				{
					this.ThrowUnexpectedToken("SYSTEM");
				}
				this._ps.charPos = this._ps.charPos + 6;
				if (this.EatWhitespaces(null) == 0)
				{
					this.ThrowExpectingWhitespace(this._ps.charPos);
				}
				this.SkipPublicOrSystemIdLiteral();
				this.EatWhitespaces(null);
			}
			else if (this._ps.chars[this._ps.charPos] != '[' && this._ps.chars[this._ps.charPos] != '>')
			{
				this.Throw(SR.Xml_ExpectExternalOrClose);
			}
			if (this._ps.chars[this._ps.charPos] == '[')
			{
				this._ps.charPos = this._ps.charPos + 1;
				this.SkipUntil(']', true);
				this.EatWhitespaces(null);
				if (this._ps.chars[this._ps.charPos] != '>')
				{
					this.ThrowUnexpectedToken(">");
				}
			}
			else if (this._ps.chars[this._ps.charPos] == '>')
			{
				this._curNode.SetValue(string.Empty);
			}
			else
			{
				this.Throw(SR.Xml_ExpectSubOrClose);
			}
			this._ps.charPos = this._ps.charPos + 1;
		}

		// Token: 0x0600123B RID: 4667 RVA: 0x000B8E9C File Offset: 0x000B7A9C
		private void SkipPublicOrSystemIdLiteral()
		{
			char c = this._ps.chars[this._ps.charPos];
			if (c != '"' && c != '\'')
			{
				this.ThrowUnexpectedToken("\"", "'");
			}
			this._ps.charPos = this._ps.charPos + 1;
			this.SkipUntil(c, false);
		}

		// Token: 0x0600123C RID: 4668 RVA: 0x000B8EF4 File Offset: 0x000B7AF4
		private void SkipUntil(char stopChar, bool recognizeLiterals)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			char c = '"';
			char[] chars = this._ps.chars;
			int num = this._ps.charPos;
			for (;;)
			{
				char c2;
				if (!this._xmlCharType.IsAttributeValueChar(c2 = chars[num]) || chars[num] == stopChar || c2 == '-' || c2 == '?')
				{
					if (c2 == stopChar && !flag)
					{
						break;
					}
					this._ps.charPos = num;
					if (c2 <= '&')
					{
						switch (c2)
						{
						case '\t':
							break;
						case '\n':
							num++;
							this.OnNewLine(num);
							continue;
						case '\v':
						case '\f':
							goto IL_2CA;
						case '\r':
							if (chars[num + 1] == '\n')
							{
								num += 2;
							}
							else
							{
								if (num + 1 >= this._ps.charsUsed && !this._ps.isEof)
								{
									goto IL_32C;
								}
								num++;
							}
							this.OnNewLine(num);
							continue;
						default:
							if (c2 == '"')
							{
								goto IL_2A5;
							}
							if (c2 != '&')
							{
								goto IL_2CA;
							}
							break;
						}
					}
					else if (c2 <= '-')
					{
						if (c2 == '\'')
						{
							goto IL_2A5;
						}
						if (c2 != '-')
						{
							goto IL_2CA;
						}
						if (flag2)
						{
							if (num + 2 >= this._ps.charsUsed && !this._ps.isEof)
							{
								goto IL_32C;
							}
							if (chars[num + 1] == '-' && chars[num + 2] == '>')
							{
								flag2 = false;
								num += 2;
								continue;
							}
						}
						num++;
						continue;
					}
					else
					{
						switch (c2)
						{
						case '<':
							if (chars[num + 1] == '?')
							{
								if (recognizeLiterals && !flag && !flag2)
								{
									flag3 = true;
									num += 2;
									continue;
								}
							}
							else if (chars[num + 1] == '!')
							{
								if (num + 3 >= this._ps.charsUsed && !this._ps.isEof)
								{
									goto IL_32C;
								}
								if (chars[num + 2] == '-' && chars[num + 3] == '-' && recognizeLiterals && !flag && !flag3)
								{
									flag2 = true;
									num += 4;
									continue;
								}
							}
							else if (num + 1 >= this._ps.charsUsed && !this._ps.isEof)
							{
								goto IL_32C;
							}
							num++;
							continue;
						case '=':
							goto IL_2CA;
						case '>':
							break;
						case '?':
							if (flag3)
							{
								if (num + 1 >= this._ps.charsUsed && !this._ps.isEof)
								{
									goto IL_32C;
								}
								if (chars[num + 1] == '>')
								{
									flag3 = false;
									num++;
									continue;
								}
							}
							num++;
							continue;
						default:
							if (c2 != ']')
							{
								goto IL_2CA;
							}
							break;
						}
					}
					num++;
					continue;
					IL_2A5:
					if (flag)
					{
						if (c == c2)
						{
							flag = false;
						}
					}
					else if (recognizeLiterals && !flag2 && !flag3)
					{
						flag = true;
						c = c2;
					}
					num++;
					continue;
					IL_2CA:
					if (num != this._ps.charsUsed)
					{
						char ch = chars[num];
						if (XmlCharType.IsHighSurrogate((int)ch))
						{
							if (num + 1 == this._ps.charsUsed)
							{
								goto IL_32C;
							}
							num++;
							if (XmlCharType.IsLowSurrogate((int)chars[num]))
							{
								num++;
								continue;
							}
						}
						this.ThrowInvalidChar(chars, this._ps.charsUsed, num);
					}
					IL_32C:
					if (this.ReadData() == 0)
					{
						if (this._ps.charsUsed - this._ps.charPos > 0)
						{
							if (this._ps.chars[this._ps.charPos] != '\r')
							{
								this.Throw(SR.Xml_UnexpectedEOF1);
							}
						}
						else
						{
							this.Throw(SR.Xml_UnexpectedEOF1);
						}
					}
					chars = this._ps.chars;
					num = this._ps.charPos;
				}
				else
				{
					num++;
				}
			}
			this._ps.charPos = num + 1;
		}

		// Token: 0x0600123D RID: 4669 RVA: 0x000B92A0 File Offset: 0x000B7EA0
		private int EatWhitespaces(StringBuilder sb)
		{
			int num = this._ps.charPos;
			int num2 = 0;
			char[] chars = this._ps.chars;
			for (;;)
			{
				char c = chars[num];
				switch (c)
				{
				case '\t':
					break;
				case '\n':
					num++;
					this.OnNewLine(num);
					continue;
				case '\v':
				case '\f':
					goto IL_FE;
				case '\r':
					if (chars[num + 1] == '\n')
					{
						int num3 = num - this._ps.charPos;
						if (sb != null && !this._ps.eolNormalized)
						{
							if (num3 > 0)
							{
								sb.Append(chars, this._ps.charPos, num3);
								num2 += num3;
							}
							this._ps.charPos = num + 1;
						}
						num += 2;
					}
					else
					{
						if (num + 1 >= this._ps.charsUsed && !this._ps.isEof)
						{
							goto IL_155;
						}
						if (!this._ps.eolNormalized)
						{
							chars[num] = '\n';
						}
						num++;
					}
					this.OnNewLine(num);
					continue;
				default:
					if (c != ' ')
					{
						goto IL_FE;
					}
					break;
				}
				num++;
				continue;
				IL_155:
				int num4 = num - this._ps.charPos;
				if (num4 > 0)
				{
					if (sb != null)
					{
						sb.Append(this._ps.chars, this._ps.charPos, num4);
					}
					this._ps.charPos = num;
					num2 += num4;
				}
				if (this.ReadData() == 0)
				{
					if (this._ps.charsUsed - this._ps.charPos == 0)
					{
						return num2;
					}
					if (this._ps.chars[this._ps.charPos] != '\r')
					{
						this.Throw(SR.Xml_UnexpectedEOF1);
					}
				}
				num = this._ps.charPos;
				chars = this._ps.chars;
				continue;
				IL_FE:
				if (num != this._ps.charsUsed)
				{
					break;
				}
				goto IL_155;
			}
			int num5 = num - this._ps.charPos;
			if (num5 > 0)
			{
				if (sb != null)
				{
					sb.Append(this._ps.chars, this._ps.charPos, num5);
				}
				this._ps.charPos = num;
				num2 += num5;
			}
			return num2;
		}

		// Token: 0x0600123E RID: 4670 RVA: 0x000B94AA File Offset: 0x000B80AA
		private int ParseCharRefInline(int startPos, out int charCount, out XmlTextReaderImpl.EntityType entityType)
		{
			if (this._ps.chars[startPos + 1] == '#')
			{
				return this.ParseNumericCharRefInline(startPos, true, null, out charCount, out entityType);
			}
			charCount = 1;
			entityType = XmlTextReaderImpl.EntityType.CharacterNamed;
			return this.ParseNamedCharRefInline(startPos, true, null);
		}

		// Token: 0x0600123F RID: 4671 RVA: 0x000B94DC File Offset: 0x000B80DC
		private int ParseNumericCharRef(bool expand, StringBuilder internalSubsetBuilder, out XmlTextReaderImpl.EntityType entityType)
		{
			int num3;
			int num;
			for (;;)
			{
				int num2;
				num = (num2 = this.ParseNumericCharRefInline(this._ps.charPos, expand, internalSubsetBuilder, out num3, out entityType));
				if (num2 != -2)
				{
					break;
				}
				if (this.ReadData() == 0)
				{
					this.Throw(SR.Xml_UnexpectedEOF);
				}
			}
			if (expand)
			{
				this._ps.charPos = num - num3;
			}
			return num;
		}

		// Token: 0x06001240 RID: 4672 RVA: 0x000B9530 File Offset: 0x000B8130
		private int ParseNumericCharRefInline(int startPos, bool expand, StringBuilder internalSubsetBuilder, out int charCount, out XmlTextReaderImpl.EntityType entityType)
		{
			int num = 0;
			string res = null;
			char[] chars = this._ps.chars;
			int num2 = startPos + 2;
			charCount = 0;
			int num3 = 0;
			try
			{
				if (chars[num2] == 'x')
				{
					num2++;
					num3 = num2;
					res = SR.Xml_BadHexEntity;
					for (;;)
					{
						int num4 = HexConverter.FromChar((int)chars[num2]);
						if (num4 == 255)
						{
							break;
						}
						num = checked(num * 16 + num4);
						num2++;
					}
					entityType = XmlTextReaderImpl.EntityType.CharacterHex;
				}
				else
				{
					if (num2 >= this._ps.charsUsed)
					{
						entityType = XmlTextReaderImpl.EntityType.Skipped;
						return -2;
					}
					num3 = num2;
					res = SR.Xml_BadDecimalEntity;
					while (chars[num2] >= '0' && chars[num2] <= '9')
					{
						num = checked(num * 10 + (int)chars[num2] - 48);
						num2++;
					}
					entityType = XmlTextReaderImpl.EntityType.CharacterDec;
				}
			}
			catch (OverflowException innerException)
			{
				this._ps.charPos = num2;
				entityType = XmlTextReaderImpl.EntityType.Skipped;
				this.Throw(SR.Xml_CharEntityOverflow, null, innerException);
			}
			if (chars[num2] != ';' || num3 == num2)
			{
				if (num2 == this._ps.charsUsed)
				{
					return -2;
				}
				this.Throw(num2, res);
			}
			if (num <= 65535)
			{
				char c = (char)num;
				if (!this._xmlCharType.IsCharData(c) && ((this._v1Compat && this._normalize) || (!this._v1Compat && this._checkCharacters)))
				{
					this.Throw((this._ps.chars[startPos + 2] == 'x') ? (startPos + 3) : (startPos + 2), SR.Xml_InvalidCharacter, XmlException.BuildCharExceptionArgs(c, '\0'));
				}
				if (expand)
				{
					if (internalSubsetBuilder != null)
					{
						internalSubsetBuilder.Append(this._ps.chars, this._ps.charPos, num2 - this._ps.charPos + 1);
					}
					chars[num2] = c;
				}
				charCount = 1;
				return num2 + 1;
			}
			char c2;
			char c3;
			XmlCharType.SplitSurrogateChar(num, out c2, out c3);
			if (this._normalize && (!XmlCharType.IsHighSurrogate((int)c3) || !XmlCharType.IsLowSurrogate((int)c2)))
			{
				this.Throw((this._ps.chars[startPos + 2] == 'x') ? (startPos + 3) : (startPos + 2), SR.Xml_InvalidCharacter, XmlException.BuildCharExceptionArgs(c3, c2));
			}
			if (expand)
			{
				if (internalSubsetBuilder != null)
				{
					internalSubsetBuilder.Append(this._ps.chars, this._ps.charPos, num2 - this._ps.charPos + 1);
				}
				chars[num2 - 1] = c3;
				chars[num2] = c2;
			}
			charCount = 2;
			return num2 + 1;
		}

		// Token: 0x06001241 RID: 4673 RVA: 0x000B977C File Offset: 0x000B837C
		private int ParseNamedCharRef(bool expand, StringBuilder internalSubsetBuilder)
		{
			int num2;
			int num;
			for (;;)
			{
				num = (num2 = this.ParseNamedCharRefInline(this._ps.charPos, expand, internalSubsetBuilder));
				if (num2 != -2)
				{
					break;
				}
				if (this.ReadData() == 0)
				{
					return -1;
				}
			}
			if (num2 == -1)
			{
				return -1;
			}
			if (expand)
			{
				this._ps.charPos = num - 1;
			}
			return num;
		}

		// Token: 0x06001242 RID: 4674 RVA: 0x000B97C8 File Offset: 0x000B83C8
		private int ParseNamedCharRefInline(int startPos, bool expand, StringBuilder internalSubsetBuilder)
		{
			int num = startPos + 1;
			char[] chars = this._ps.chars;
			char c = chars[num];
			if (c <= 'g')
			{
				if (c != 'a')
				{
					if (c == 'g')
					{
						if (this._ps.charsUsed - num < 3)
						{
							return -2;
						}
						if (chars[num + 1] == 't' && chars[num + 2] == ';')
						{
							num += 3;
							char c2 = '>';
							goto IL_175;
						}
						return -1;
					}
				}
				else
				{
					num++;
					if (chars[num] == 'm')
					{
						if (this._ps.charsUsed - num < 3)
						{
							return -2;
						}
						if (chars[num + 1] == 'p' && chars[num + 2] == ';')
						{
							num += 3;
							char c2 = '&';
							goto IL_175;
						}
						return -1;
					}
					else if (chars[num] == 'p')
					{
						if (this._ps.charsUsed - num < 4)
						{
							return -2;
						}
						if (chars[num + 1] == 'o' && chars[num + 2] == 's' && chars[num + 3] == ';')
						{
							num += 4;
							char c2 = '\'';
							goto IL_175;
						}
						return -1;
					}
					else
					{
						if (num < this._ps.charsUsed)
						{
							return -1;
						}
						return -2;
					}
				}
			}
			else if (c != 'l')
			{
				if (c == 'q')
				{
					if (this._ps.charsUsed - num < 5)
					{
						return -2;
					}
					if (chars[num + 1] == 'u' && chars[num + 2] == 'o' && chars[num + 3] == 't' && chars[num + 4] == ';')
					{
						num += 5;
						char c2 = '"';
						goto IL_175;
					}
					return -1;
				}
			}
			else
			{
				if (this._ps.charsUsed - num < 3)
				{
					return -2;
				}
				if (chars[num + 1] == 't' && chars[num + 2] == ';')
				{
					num += 3;
					char c2 = '<';
					goto IL_175;
				}
				return -1;
			}
			return -1;
			IL_175:
			if (expand)
			{
				if (internalSubsetBuilder != null)
				{
					internalSubsetBuilder.Append(this._ps.chars, this._ps.charPos, num - this._ps.charPos);
				}
				char c2;
				this._ps.chars[num - 1] = c2;
			}
			return num;
		}

		// Token: 0x06001243 RID: 4675 RVA: 0x000B998C File Offset: 0x000B858C
		private int ParseName()
		{
			int num;
			return this.ParseQName(false, 0, out num);
		}

		// Token: 0x06001244 RID: 4676 RVA: 0x000B99A3 File Offset: 0x000B85A3
		private int ParseQName(out int colonPos)
		{
			return this.ParseQName(true, 0, out colonPos);
		}

		// Token: 0x06001245 RID: 4677 RVA: 0x000B99B0 File Offset: 0x000B85B0
		private int ParseQName(bool isQName, int startOffset, out int colonPos)
		{
			int num = -1;
			int num2 = this._ps.charPos + startOffset;
			for (;;)
			{
				char[] chars = this._ps.chars;
				if (this._xmlCharType.IsStartNCNameSingleChar(chars[num2]))
				{
					num2++;
				}
				else
				{
					if (num2 + 1 >= this._ps.charsUsed)
					{
						if (this.ReadDataInName(ref num2))
						{
							continue;
						}
						this.Throw(num2, SR.Xml_UnexpectedEOF, "Name");
					}
					if (chars[num2] != ':' || this._supportNamespaces)
					{
						this.Throw(num2, SR.Xml_BadStartNameChar, XmlException.BuildCharExceptionArgs(chars, this._ps.charsUsed, num2));
					}
				}
				for (;;)
				{
					if (this._xmlCharType.IsNCNameSingleChar(chars[num2]))
					{
						num2++;
					}
					else if (chars[num2] == ':')
					{
						if (this._supportNamespaces)
						{
							break;
						}
						num = num2 - this._ps.charPos;
						num2++;
					}
					else
					{
						if (num2 != this._ps.charsUsed)
						{
							goto IL_12F;
						}
						if (!this.ReadDataInName(ref num2))
						{
							goto IL_11E;
						}
						chars = this._ps.chars;
					}
				}
				if (num != -1 || !isQName)
				{
					this.Throw(num2, SR.Xml_BadNameChar, XmlException.BuildCharExceptionArgs(':', '\0'));
				}
				num = num2 - this._ps.charPos;
				num2++;
			}
			IL_11E:
			this.Throw(num2, SR.Xml_UnexpectedEOF, "Name");
			IL_12F:
			colonPos = ((num == -1) ? -1 : (this._ps.charPos + num));
			return num2;
		}

		// Token: 0x06001246 RID: 4678 RVA: 0x000B9B04 File Offset: 0x000B8704
		private bool ReadDataInName(ref int pos)
		{
			int num = pos - this._ps.charPos;
			bool result = this.ReadData() != 0;
			pos = this._ps.charPos + num;
			return result;
		}

		// Token: 0x06001247 RID: 4679 RVA: 0x000B9B3C File Offset: 0x000B873C
		private string ParseEntityName()
		{
			int num;
			try
			{
				num = this.ParseName();
			}
			catch (XmlException)
			{
				this.Throw(SR.Xml_ErrorParsingEntityName);
				return null;
			}
			if (this._ps.chars[num] != ';')
			{
				this.Throw(SR.Xml_ErrorParsingEntityName);
			}
			string result = this._nameTable.Add(this._ps.chars, this._ps.charPos, num - this._ps.charPos);
			this._ps.charPos = num + 1;
			return result;
		}

		// Token: 0x06001248 RID: 4680 RVA: 0x000B9BD0 File Offset: 0x000B87D0
		private XmlTextReaderImpl.NodeData AddNode(int nodeIndex, int nodeDepth)
		{
			XmlTextReaderImpl.NodeData nodeData = this._nodes[nodeIndex];
			if (nodeData != null)
			{
				nodeData.depth = nodeDepth;
				return nodeData;
			}
			return this.AllocNode(nodeIndex, nodeDepth);
		}

		// Token: 0x06001249 RID: 4681 RVA: 0x000B9BFC File Offset: 0x000B87FC
		private XmlTextReaderImpl.NodeData AllocNode(int nodeIndex, int nodeDepth)
		{
			if (nodeIndex >= this._nodes.Length - 1)
			{
				XmlTextReaderImpl.NodeData[] array = new XmlTextReaderImpl.NodeData[this._nodes.Length * 2];
				Array.Copy(this._nodes, array, this._nodes.Length);
				this._nodes = array;
			}
			XmlTextReaderImpl.NodeData nodeData = this._nodes[nodeIndex];
			if (nodeData == null)
			{
				nodeData = new XmlTextReaderImpl.NodeData();
				this._nodes[nodeIndex] = nodeData;
			}
			nodeData.depth = nodeDepth;
			return nodeData;
		}

		// Token: 0x0600124A RID: 4682 RVA: 0x000B9C64 File Offset: 0x000B8864
		private XmlTextReaderImpl.NodeData AddAttributeNoChecks(string name, int attrDepth)
		{
			XmlTextReaderImpl.NodeData nodeData = this.AddNode(this._index + this._attrCount + 1, attrDepth);
			nodeData.SetNamedNode(XmlNodeType.Attribute, this._nameTable.Add(name));
			this._attrCount++;
			return nodeData;
		}

		// Token: 0x0600124B RID: 4683 RVA: 0x000B9CAC File Offset: 0x000B88AC
		private XmlTextReaderImpl.NodeData AddAttribute(int endNamePos, int colonPos)
		{
			if (colonPos == -1 || !this._supportNamespaces)
			{
				string text = this._nameTable.Add(this._ps.chars, this._ps.charPos, endNamePos - this._ps.charPos);
				return this.AddAttribute(text, string.Empty, text);
			}
			this._attrNeedNamespaceLookup = true;
			int charPos = this._ps.charPos;
			int num = colonPos - charPos;
			if (num == this._lastPrefix.Length && XmlConvert.StrEqual(this._ps.chars, charPos, num, this._lastPrefix))
			{
				return this.AddAttribute(this._nameTable.Add(this._ps.chars, colonPos + 1, endNamePos - colonPos - 1), this._lastPrefix, null);
			}
			string text2 = this._nameTable.Add(this._ps.chars, charPos, num);
			this._lastPrefix = text2;
			return this.AddAttribute(this._nameTable.Add(this._ps.chars, colonPos + 1, endNamePos - colonPos - 1), text2, null);
		}

		// Token: 0x0600124C RID: 4684 RVA: 0x000B9DB4 File Offset: 0x000B89B4
		private XmlTextReaderImpl.NodeData AddAttribute(string localName, string prefix, string nameWPrefix)
		{
			XmlTextReaderImpl.NodeData nodeData = this.AddNode(this._index + this._attrCount + 1, this._index + 1);
			nodeData.SetNamedNode(XmlNodeType.Attribute, localName, prefix, nameWPrefix);
			int num = 1 << (int)localName[0];
			if ((this._attrHashtable & num) == 0)
			{
				this._attrHashtable |= num;
			}
			else if (this._attrDuplWalkCount < 250)
			{
				this._attrDuplWalkCount++;
				for (int i = this._index + 1; i < this._index + this._attrCount + 1; i++)
				{
					XmlTextReaderImpl.NodeData nodeData2 = this._nodes[i];
					if (Ref.Equal(nodeData2.localName, nodeData.localName))
					{
						this._attrDuplWalkCount = 250;
						break;
					}
				}
			}
			this._attrCount++;
			return nodeData;
		}

		// Token: 0x0600124D RID: 4685 RVA: 0x000B9E87 File Offset: 0x000B8A87
		private void PopElementContext()
		{
			this._namespaceManager.PopScope();
			if (this._curNode.xmlContextPushed)
			{
				this.PopXmlContext();
			}
		}

		// Token: 0x0600124E RID: 4686 RVA: 0x000B9EA8 File Offset: 0x000B8AA8
		private void OnNewLine(int pos)
		{
			this._ps.lineNo = this._ps.lineNo + 1;
			this._ps.lineStartPos = pos - 1;
		}

		// Token: 0x0600124F RID: 4687 RVA: 0x000B9EC8 File Offset: 0x000B8AC8
		private void OnEof()
		{
			this._curNode = this._nodes[0];
			this._curNode.Clear(XmlNodeType.None);
			this._curNode.SetLineInfo(this._ps.LineNo, this._ps.LinePos);
			this._parsingFunction = XmlTextReaderImpl.ParsingFunction.Eof;
			this._readState = ReadState.EndOfFile;
			this._reportedEncoding = null;
		}

		// Token: 0x06001250 RID: 4688 RVA: 0x000B9F28 File Offset: 0x000B8B28
		private string LookupNamespace(XmlTextReaderImpl.NodeData node)
		{
			string text = this._namespaceManager.LookupNamespace(node.prefix);
			if (text != null)
			{
				return text;
			}
			this.Throw(SR.Xml_UnknownNs, node.prefix, node.LineNo, node.LinePos);
			return null;
		}

		// Token: 0x06001251 RID: 4689 RVA: 0x000B9F6C File Offset: 0x000B8B6C
		private void AddNamespace(string prefix, string uri, XmlTextReaderImpl.NodeData attr)
		{
			if (uri == "http://www.w3.org/2000/xmlns/")
			{
				if (Ref.Equal(prefix, this._xmlNs))
				{
					this.Throw(SR.Xml_XmlnsPrefix, attr.lineInfo2.lineNo, attr.lineInfo2.linePos);
				}
				else
				{
					this.Throw(SR.Xml_NamespaceDeclXmlXmlns, prefix, attr.lineInfo2.lineNo, attr.lineInfo2.linePos);
				}
			}
			else if (uri == "http://www.w3.org/XML/1998/namespace" && !Ref.Equal(prefix, this._xml) && !this._v1Compat)
			{
				this.Throw(SR.Xml_NamespaceDeclXmlXmlns, prefix, attr.lineInfo2.lineNo, attr.lineInfo2.linePos);
			}
			if (uri.Length == 0 && prefix.Length > 0)
			{
				this.Throw(SR.Xml_BadNamespaceDecl, attr.lineInfo.lineNo, attr.lineInfo.linePos);
			}
			try
			{
				this._namespaceManager.AddNamespace(prefix, uri);
			}
			catch (ArgumentException e)
			{
				this.ReThrow(e, attr.lineInfo.lineNo, attr.lineInfo.linePos);
			}
		}

		// Token: 0x06001252 RID: 4690 RVA: 0x000BA094 File Offset: 0x000B8C94
		private void ResetAttributes()
		{
			if (this._fullAttrCleanup)
			{
				this.FullAttributeCleanup();
			}
			this._curAttrIndex = -1;
			this._attrCount = 0;
			this._attrHashtable = 0;
			this._attrDuplWalkCount = 0;
		}

		// Token: 0x06001253 RID: 4691 RVA: 0x000BA0C0 File Offset: 0x000B8CC0
		private void FullAttributeCleanup()
		{
			for (int i = this._index + 1; i < this._index + this._attrCount + 1; i++)
			{
				XmlTextReaderImpl.NodeData nodeData = this._nodes[i];
				nodeData.nextAttrValueChunk = null;
				nodeData.IsDefaultAttribute = false;
			}
			this._fullAttrCleanup = false;
		}

		// Token: 0x06001254 RID: 4692 RVA: 0x000BA10C File Offset: 0x000B8D0C
		private void PushXmlContext()
		{
			this._xmlContext = new XmlTextReaderImpl.XmlContext(this._xmlContext);
			this._curNode.xmlContextPushed = true;
		}

		// Token: 0x06001255 RID: 4693 RVA: 0x000BA12B File Offset: 0x000B8D2B
		private void PopXmlContext()
		{
			this._xmlContext = this._xmlContext.previousContext;
			this._curNode.xmlContextPushed = false;
		}

		// Token: 0x06001256 RID: 4694 RVA: 0x000BA14A File Offset: 0x000B8D4A
		private XmlNodeType GetWhitespaceType()
		{
			if (this._whitespaceHandling != WhitespaceHandling.None)
			{
				if (this._xmlContext.xmlSpace == XmlSpace.Preserve)
				{
					return XmlNodeType.SignificantWhitespace;
				}
				if (this._whitespaceHandling == WhitespaceHandling.All)
				{
					return XmlNodeType.Whitespace;
				}
			}
			return XmlNodeType.None;
		}

		// Token: 0x06001257 RID: 4695 RVA: 0x000BA172 File Offset: 0x000B8D72
		private XmlNodeType GetTextNodeType(int orChars)
		{
			if (orChars > 32)
			{
				return XmlNodeType.Text;
			}
			return this.GetWhitespaceType();
		}

		// Token: 0x06001258 RID: 4696 RVA: 0x000BA184 File Offset: 0x000B8D84
		private void PushExternalEntityOrSubset(string publicId, string systemId, Uri baseUri, string entityName)
		{
			Uri uri;
			if (!string.IsNullOrEmpty(publicId))
			{
				try
				{
					uri = this._xmlResolver.ResolveUri(baseUri, publicId);
					if (this.OpenAndPush(uri))
					{
						return;
					}
				}
				catch (Exception)
				{
				}
			}
			uri = this._xmlResolver.ResolveUri(baseUri, systemId);
			try
			{
				if (this.OpenAndPush(uri))
				{
					return;
				}
			}
			catch (Exception ex)
			{
				if (this._v1Compat)
				{
					throw;
				}
				string message = ex.Message;
				this.Throw(new XmlException((entityName == null) ? SR.Xml_ErrorOpeningExternalDtd : SR.Xml_ErrorOpeningExternalEntity, new string[]
				{
					uri.ToString(),
					message
				}, ex, 0, 0));
			}
			if (entityName == null)
			{
				this.ThrowWithoutLineInfo(SR.Xml_CannotResolveExternalSubset, new string[]
				{
					(publicId != null) ? publicId : string.Empty,
					systemId
				}, null);
				return;
			}
			this.Throw((this._dtdProcessing == DtdProcessing.Ignore) ? SR.Xml_CannotResolveEntityDtdIgnored : SR.Xml_CannotResolveEntity, entityName);
		}

		// Token: 0x06001259 RID: 4697 RVA: 0x000BA280 File Offset: 0x000B8E80
		private bool OpenAndPush(Uri uri)
		{
			if (this._xmlResolver.SupportsType(uri, typeof(TextReader)))
			{
				TextReader textReader = (TextReader)this._xmlResolver.GetEntity(uri, null, typeof(TextReader));
				if (textReader == null)
				{
					return false;
				}
				this.PushParsingState();
				this.InitTextReaderInput(uri.ToString(), uri, textReader);
			}
			else
			{
				Stream stream = (Stream)this._xmlResolver.GetEntity(uri, null, typeof(Stream));
				if (stream == null)
				{
					return false;
				}
				this.PushParsingState();
				this.InitStreamInput(uri, stream, null);
			}
			return true;
		}

		// Token: 0x0600125A RID: 4698 RVA: 0x000BA310 File Offset: 0x000B8F10
		private bool PushExternalEntity(IDtdEntityInfo entity)
		{
			if (!this.IsResolverNull)
			{
				Uri baseUri = null;
				if (!string.IsNullOrEmpty(entity.BaseUriString))
				{
					baseUri = this._xmlResolver.ResolveUri(null, entity.BaseUriString);
				}
				this.PushExternalEntityOrSubset(entity.PublicId, entity.SystemId, baseUri, entity.Name);
				this.RegisterEntity(entity);
				int charPos = this._ps.charPos;
				if (this._v1Compat)
				{
					this.EatWhitespaces(null);
				}
				if (!this.ParseXmlDeclaration(true))
				{
					this._ps.charPos = charPos;
				}
				return true;
			}
			Encoding encoding = this._ps.encoding;
			this.PushParsingState();
			this.InitStringInput(entity.SystemId, encoding, string.Empty);
			this.RegisterEntity(entity);
			this.RegisterConsumedCharacters(0L, true);
			return false;
		}

		// Token: 0x0600125B RID: 4699 RVA: 0x000BA3D0 File Offset: 0x000B8FD0
		private void PushInternalEntity(IDtdEntityInfo entity)
		{
			Encoding encoding = this._ps.encoding;
			this.PushParsingState();
			this.InitStringInput(entity.DeclaredUriString ?? string.Empty, encoding, entity.Text);
			this.RegisterEntity(entity);
			this._ps.lineNo = entity.LineNumber;
			this._ps.lineStartPos = -entity.LinePosition - 1;
			this._ps.eolNormalized = true;
			this.RegisterConsumedCharacters((long)entity.Text.Length, true);
		}

		// Token: 0x0600125C RID: 4700 RVA: 0x000BA458 File Offset: 0x000B9058
		private void PopEntity()
		{
			if (this._ps.stream != null)
			{
				this._ps.stream.Dispose();
			}
			this.UnregisterEntity();
			this.PopParsingState();
			this._curNode.entityId = this._ps.entityId;
		}

		// Token: 0x0600125D RID: 4701 RVA: 0x000BA4A4 File Offset: 0x000B90A4
		private void RegisterEntity(IDtdEntityInfo entity)
		{
			if (this._currentEntities != null && this._currentEntities.ContainsKey(entity))
			{
				this.Throw(entity.IsParameterEntity ? SR.Xml_RecursiveParEntity : SR.Xml_RecursiveGenEntity, entity.Name, this._parsingStatesStack[this._parsingStatesStackTop].LineNo, this._parsingStatesStack[this._parsingStatesStackTop].LinePos);
			}
			this._ps.entity = entity;
			int nextEntityId = this._nextEntityId;
			this._nextEntityId = nextEntityId + 1;
			this._ps.entityId = nextEntityId;
			if (entity != null)
			{
				if (this._currentEntities == null)
				{
					this._currentEntities = new Dictionary<IDtdEntityInfo, IDtdEntityInfo>();
				}
				this._currentEntities.Add(entity, entity);
			}
		}

		// Token: 0x0600125E RID: 4702 RVA: 0x000BA55E File Offset: 0x000B915E
		private void UnregisterEntity()
		{
			if (this._ps.entity != null)
			{
				this._currentEntities.Remove(this._ps.entity);
			}
		}

		// Token: 0x0600125F RID: 4703 RVA: 0x000BA584 File Offset: 0x000B9184
		private void PushParsingState()
		{
			if (this._parsingStatesStack == null)
			{
				this._parsingStatesStack = new XmlTextReaderImpl.ParsingState[2];
			}
			else if (this._parsingStatesStackTop + 1 == this._parsingStatesStack.Length)
			{
				XmlTextReaderImpl.ParsingState[] array = new XmlTextReaderImpl.ParsingState[this._parsingStatesStack.Length * 2];
				Array.Copy(this._parsingStatesStack, array, this._parsingStatesStack.Length);
				this._parsingStatesStack = array;
			}
			this._parsingStatesStackTop++;
			this._parsingStatesStack[this._parsingStatesStackTop] = this._ps;
			this._ps.Clear();
		}

		// Token: 0x06001260 RID: 4704 RVA: 0x000BA614 File Offset: 0x000B9214
		private void PopParsingState()
		{
			this._ps.Close(true);
			XmlTextReaderImpl.ParsingState[] parsingStatesStack = this._parsingStatesStack;
			int parsingStatesStackTop = this._parsingStatesStackTop;
			this._parsingStatesStackTop = parsingStatesStackTop - 1;
			this._ps = parsingStatesStack[parsingStatesStackTop];
		}

		// Token: 0x06001261 RID: 4705 RVA: 0x000BA650 File Offset: 0x000B9250
		private void InitIncrementalRead(IncrementalReadDecoder decoder)
		{
			this.ResetAttributes();
			decoder.Reset();
			this._incReadDecoder = decoder;
			this._incReadState = XmlTextReaderImpl.IncrementalReadState.Text;
			this._incReadDepth = 1;
			this._incReadLeftStartPos = this._ps.charPos;
			this._incReadLeftEndPos = this._ps.charPos;
			this._incReadLineInfo.Set(this._ps.LineNo, this._ps.LinePos);
			this._parsingFunction = XmlTextReaderImpl.ParsingFunction.InIncrementalRead;
		}

		// Token: 0x06001262 RID: 4706 RVA: 0x000BA6CC File Offset: 0x000B92CC
		private int IncrementalRead(Array array, int index, int count)
		{
			if (array == null)
			{
				throw new ArgumentNullException((this._incReadDecoder is IncrementalReadCharsDecoder) ? "buffer" : "array");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException((this._incReadDecoder is IncrementalReadCharsDecoder) ? "count" : "len");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException((this._incReadDecoder is IncrementalReadCharsDecoder) ? "index" : "offset");
			}
			if (array.Length - index < count)
			{
				throw new ArgumentException((this._incReadDecoder is IncrementalReadCharsDecoder) ? "count" : "len");
			}
			if (count == 0)
			{
				return 0;
			}
			this._curNode.lineInfo = this._incReadLineInfo;
			this._incReadDecoder.SetNextOutputBuffer(array, index, count);
			this.IncrementalRead();
			return this._incReadDecoder.DecodedCount;
		}

		// Token: 0x06001263 RID: 4707 RVA: 0x000BA7A4 File Offset: 0x000B93A4
		private int IncrementalRead()
		{
			int num = 0;
			int num3;
			int num4;
			int num5;
			int num7;
			for (;;)
			{
				int num2 = this._incReadLeftEndPos - this._incReadLeftStartPos;
				if (num2 > 0)
				{
					try
					{
						num3 = this._incReadDecoder.Decode(this._ps.chars, this._incReadLeftStartPos, num2);
					}
					catch (XmlException e)
					{
						this.ReThrow(e, this._incReadLineInfo.lineNo, this._incReadLineInfo.linePos);
						return 0;
					}
					if (num3 < num2)
					{
						break;
					}
					this._incReadLeftStartPos = 0;
					this._incReadLeftEndPos = 0;
					this._incReadLineInfo.linePos = this._incReadLineInfo.linePos + num3;
					if (this._incReadDecoder.IsFull)
					{
						return num3;
					}
				}
				num4 = 0;
				num5 = 0;
				int num10;
				for (;;)
				{
					switch (this._incReadState)
					{
					case XmlTextReaderImpl.IncrementalReadState.Text:
					case XmlTextReaderImpl.IncrementalReadState.StartTag:
					case XmlTextReaderImpl.IncrementalReadState.Attributes:
					case XmlTextReaderImpl.IncrementalReadState.AttributeValue:
						goto IL_1D7;
					case XmlTextReaderImpl.IncrementalReadState.PI:
						if (this.ParsePIValue(out num4, out num5))
						{
							this._ps.charPos = this._ps.charPos - 2;
							this._incReadState = XmlTextReaderImpl.IncrementalReadState.Text;
						}
						break;
					case XmlTextReaderImpl.IncrementalReadState.CDATA:
						if (this.ParseCDataOrComment(XmlNodeType.CDATA, out num4, out num5))
						{
							this._ps.charPos = this._ps.charPos - 3;
							this._incReadState = XmlTextReaderImpl.IncrementalReadState.Text;
						}
						break;
					case XmlTextReaderImpl.IncrementalReadState.Comment:
						if (this.ParseCDataOrComment(XmlNodeType.Comment, out num4, out num5))
						{
							this._ps.charPos = this._ps.charPos - 3;
							this._incReadState = XmlTextReaderImpl.IncrementalReadState.Text;
						}
						break;
					case XmlTextReaderImpl.IncrementalReadState.ReadData:
						if (this.ReadData() == 0)
						{
							this.ThrowUnclosedElements();
						}
						this._incReadState = XmlTextReaderImpl.IncrementalReadState.Text;
						num4 = this._ps.charPos;
						num5 = num4;
						goto IL_1D7;
					case XmlTextReaderImpl.IncrementalReadState.EndElement:
						goto IL_17A;
					case XmlTextReaderImpl.IncrementalReadState.End:
						return num;
					default:
						goto IL_1D7;
					}
					IL_693:
					int num6 = num5 - num4;
					if (num6 <= 0)
					{
						continue;
					}
					try
					{
						num7 = this._incReadDecoder.Decode(this._ps.chars, num4, num6);
					}
					catch (XmlException e2)
					{
						this.ReThrow(e2, this._incReadLineInfo.lineNo, this._incReadLineInfo.linePos);
						return 0;
					}
					num += num7;
					if (this._incReadDecoder.IsFull)
					{
						goto Block_54;
					}
					continue;
					IL_1D7:
					char[] chars = this._ps.chars;
					num4 = this._ps.charPos;
					num5 = num4;
					int num8;
					for (;;)
					{
						this._incReadLineInfo.Set(this._ps.LineNo, this._ps.LinePos);
						if (this._incReadState == XmlTextReaderImpl.IncrementalReadState.Attributes)
						{
							char c;
							while (this._xmlCharType.IsAttributeValueChar(c = chars[num5]))
							{
								if (c == '/')
								{
									break;
								}
								num5++;
							}
						}
						else
						{
							while (this._xmlCharType.IsAttributeValueChar(chars[num5]))
							{
								num5++;
							}
						}
						if (chars[num5] == '&' || chars[num5] == '\t')
						{
							num5++;
						}
						else
						{
							if (num5 - num4 > 0)
							{
								break;
							}
							char c2 = chars[num5];
							if (c2 <= '"')
							{
								if (c2 == '\n')
								{
									num5++;
									this.OnNewLine(num5);
									continue;
								}
								if (c2 == '\r')
								{
									if (chars[num5 + 1] == '\n')
									{
										num5 += 2;
									}
									else
									{
										if (num5 + 1 >= this._ps.charsUsed)
										{
											goto IL_680;
										}
										num5++;
									}
									this.OnNewLine(num5);
									continue;
								}
								if (c2 != '"')
								{
									goto IL_669;
								}
							}
							else if (c2 <= '/')
							{
								if (c2 != '\'')
								{
									if (c2 != '/')
									{
										goto IL_669;
									}
									if (this._incReadState == XmlTextReaderImpl.IncrementalReadState.Attributes)
									{
										if (this._ps.charsUsed - num5 < 2)
										{
											goto IL_680;
										}
										if (chars[num5 + 1] == '>')
										{
											this._incReadState = XmlTextReaderImpl.IncrementalReadState.Text;
											this._incReadDepth--;
										}
									}
									num5++;
									continue;
								}
							}
							else if (c2 != '<')
							{
								if (c2 != '>')
								{
									goto IL_669;
								}
								if (this._incReadState == XmlTextReaderImpl.IncrementalReadState.Attributes)
								{
									this._incReadState = XmlTextReaderImpl.IncrementalReadState.Text;
								}
								num5++;
								continue;
							}
							else
							{
								if (this._incReadState != XmlTextReaderImpl.IncrementalReadState.Text)
								{
									num5++;
									continue;
								}
								if (this._ps.charsUsed - num5 < 2)
								{
									goto IL_680;
								}
								char c3 = chars[num5 + 1];
								if (c3 != '!')
								{
									if (c3 != '/')
									{
										if (c3 == '?')
										{
											goto Block_31;
										}
										int num9;
										num8 = this.ParseQName(true, 1, out num9);
										if (XmlConvert.StrEqual(this._ps.chars, this._ps.charPos + 1, num8 - this._ps.charPos - 1, this._curNode.localName) && (this._ps.chars[num8] == '>' || this._ps.chars[num8] == '/' || this._xmlCharType.IsWhiteSpace(this._ps.chars[num8])))
										{
											goto IL_583;
										}
										num5 = num8;
										num4 = this._ps.charPos;
										chars = this._ps.chars;
										continue;
									}
									else
									{
										int num11;
										num10 = this.ParseQName(true, 2, out num11);
										if (!XmlConvert.StrEqual(chars, this._ps.charPos + 2, num10 - this._ps.charPos - 2, this._curNode.GetNameWPrefix(this._nameTable)) || (this._ps.chars[num10] != '>' && !this._xmlCharType.IsWhiteSpace(this._ps.chars[num10])))
										{
											num5 = num10;
											num4 = this._ps.charPos;
											chars = this._ps.chars;
											continue;
										}
										int num12 = this._incReadDepth - 1;
										this._incReadDepth = num12;
										if (num12 > 0)
										{
											num5 = num10 + 1;
											continue;
										}
										goto IL_46B;
									}
								}
								else
								{
									if (this._ps.charsUsed - num5 < 4)
									{
										goto IL_680;
									}
									if (chars[num5 + 2] == '-' && chars[num5 + 3] == '-')
									{
										goto Block_34;
									}
									if (this._ps.charsUsed - num5 < 9)
									{
										goto IL_680;
									}
									if (XmlConvert.StrEqual(chars, num5 + 2, 7, "[CDATA["))
									{
										goto Block_36;
									}
									continue;
								}
							}
							XmlTextReaderImpl.IncrementalReadState incReadState = this._incReadState;
							if (incReadState != XmlTextReaderImpl.IncrementalReadState.Attributes)
							{
								if (incReadState == XmlTextReaderImpl.IncrementalReadState.AttributeValue && chars[num5] == this._curNode.quoteChar)
								{
									this._incReadState = XmlTextReaderImpl.IncrementalReadState.Attributes;
								}
							}
							else
							{
								this._curNode.quoteChar = chars[num5];
								this._incReadState = XmlTextReaderImpl.IncrementalReadState.AttributeValue;
							}
							num5++;
							continue;
							IL_669:
							if (num5 == this._ps.charsUsed)
							{
								goto IL_680;
							}
							num5++;
						}
					}
					IL_687:
					this._ps.charPos = num5;
					goto IL_693;
					IL_680:
					this._incReadState = XmlTextReaderImpl.IncrementalReadState.ReadData;
					goto IL_687;
					IL_583:
					this._incReadDepth++;
					this._incReadState = XmlTextReaderImpl.IncrementalReadState.Attributes;
					num5 = num8;
					goto IL_687;
					Block_36:
					num5 += 9;
					this._incReadState = XmlTextReaderImpl.IncrementalReadState.CDATA;
					goto IL_687;
					Block_34:
					num5 += 4;
					this._incReadState = XmlTextReaderImpl.IncrementalReadState.Comment;
					goto IL_687;
					Block_31:
					num5 += 2;
					this._incReadState = XmlTextReaderImpl.IncrementalReadState.PI;
					goto IL_687;
				}
				IL_46B:
				this._ps.charPos = num10;
				if (this._xmlCharType.IsWhiteSpace(this._ps.chars[num10]))
				{
					this.EatWhitespaces(null);
				}
				if (this._ps.chars[this._ps.charPos] != '>')
				{
					this.ThrowUnexpectedToken(">");
				}
				this._ps.charPos = this._ps.charPos + 1;
				this._incReadState = XmlTextReaderImpl.IncrementalReadState.EndElement;
			}
			this._incReadLeftStartPos += num3;
			this._incReadLineInfo.linePos = this._incReadLineInfo.linePos + num3;
			return num3;
			IL_17A:
			this._parsingFunction = XmlTextReaderImpl.ParsingFunction.PopElementContext;
			this._nextParsingFunction = ((this._index > 0 || this._fragmentType != XmlNodeType.Document) ? XmlTextReaderImpl.ParsingFunction.ElementContent : XmlTextReaderImpl.ParsingFunction.DocumentContent);
			this._outerReader.Read();
			this._incReadState = XmlTextReaderImpl.IncrementalReadState.End;
			return num;
			Block_54:
			this._incReadLeftStartPos = num4 + num7;
			this._incReadLeftEndPos = num5;
			this._incReadLineInfo.linePos = this._incReadLineInfo.linePos + num7;
			return num;
		}

		// Token: 0x06001264 RID: 4708 RVA: 0x000BAEEC File Offset: 0x000B9AEC
		private void FinishIncrementalRead()
		{
			this._incReadDecoder = new IncrementalReadDummyDecoder();
			this.IncrementalRead();
			this._incReadDecoder = null;
		}

		// Token: 0x06001265 RID: 4709 RVA: 0x000BAF08 File Offset: 0x000B9B08
		private bool ParseFragmentAttribute()
		{
			if (this._curNode.type == XmlNodeType.None)
			{
				this._curNode.type = XmlNodeType.Attribute;
				this._curAttrIndex = 0;
				this.ParseAttributeValueSlow(this._ps.charPos, ' ', this._curNode);
			}
			else
			{
				this._parsingFunction = XmlTextReaderImpl.ParsingFunction.InReadAttributeValue;
			}
			if (this.ReadAttributeValue())
			{
				this._parsingFunction = XmlTextReaderImpl.ParsingFunction.FragmentAttribute;
				return true;
			}
			this.OnEof();
			return false;
		}

		// Token: 0x06001266 RID: 4710 RVA: 0x000BAF74 File Offset: 0x000B9B74
		private bool ParseAttributeValueChunk()
		{
			char[] chars = this._ps.chars;
			int num = this._ps.charPos;
			this._curNode = this.AddNode(this._index + this._attrCount + 1, this._index + 2);
			this._curNode.SetLineInfo(this._ps.LineNo, this._ps.LinePos);
			if (this._emptyEntityInAttributeResolved)
			{
				this._curNode.SetValueNode(XmlNodeType.Text, string.Empty);
				this._emptyEntityInAttributeResolved = false;
				return true;
			}
			for (;;)
			{
				if (!this._xmlCharType.IsAttributeValueChar(chars[num]))
				{
					char c = chars[num];
					if (c <= '&')
					{
						switch (c)
						{
						case '\t':
						case '\n':
							if (this._normalize)
							{
								chars[num] = ' ';
							}
							num++;
							continue;
						case '\v':
						case '\f':
							goto IL_218;
						case '\r':
							num++;
							continue;
						default:
							if (c != '"')
							{
								if (c != '&')
								{
									goto IL_218;
								}
								if (num - this._ps.charPos > 0)
								{
									this._stringBuilder.Append(chars, this._ps.charPos, num - this._ps.charPos);
								}
								this._ps.charPos = num;
								XmlTextReaderImpl.EntityType entityType = this.HandleEntityReference(true, XmlTextReaderImpl.EntityExpandType.OnlyCharacter, out num);
								if (entityType > XmlTextReaderImpl.EntityType.CharacterNamed)
								{
									if (entityType == XmlTextReaderImpl.EntityType.Unexpanded)
									{
										goto IL_1BE;
									}
								}
								else
								{
									chars = this._ps.chars;
									if (this._normalize && this._xmlCharType.IsWhiteSpace(chars[this._ps.charPos]) && num - this._ps.charPos == 1)
									{
										chars[this._ps.charPos] = ' ';
									}
								}
								chars = this._ps.chars;
								continue;
							}
							break;
						}
					}
					else if (c != '\'')
					{
						if (c == '<')
						{
							this.Throw(num, SR.Xml_BadAttributeChar, XmlException.BuildCharExceptionArgs('<', '\0'));
							goto IL_26E;
						}
						if (c != '>')
						{
							goto IL_218;
						}
					}
					num++;
					continue;
					IL_218:
					if (num != this._ps.charsUsed)
					{
						char ch = chars[num];
						if (XmlCharType.IsHighSurrogate((int)ch))
						{
							if (num + 1 == this._ps.charsUsed)
							{
								goto IL_26E;
							}
							num++;
							if (XmlCharType.IsLowSurrogate((int)chars[num]))
							{
								num++;
								continue;
							}
						}
						this.ThrowInvalidChar(chars, this._ps.charsUsed, num);
					}
					IL_26E:
					if (num - this._ps.charPos > 0)
					{
						this._stringBuilder.Append(chars, this._ps.charPos, num - this._ps.charPos);
						this._ps.charPos = num;
					}
					if (this.ReadData() == 0)
					{
						if (this._stringBuilder.Length > 0)
						{
							goto IL_2F3;
						}
						if (this.HandleEntityEnd(false))
						{
							goto Block_25;
						}
					}
					num = this._ps.charPos;
					chars = this._ps.chars;
				}
				else
				{
					num++;
				}
			}
			IL_1BE:
			if (this._stringBuilder.Length == 0)
			{
				XmlTextReaderImpl.NodeData curNode = this._curNode;
				curNode.lineInfo.linePos = curNode.lineInfo.linePos + 1;
				this._ps.charPos = this._ps.charPos + 1;
				this._curNode.SetNamedNode(XmlNodeType.EntityReference, this.ParseEntityName());
				return true;
			}
			goto IL_2F3;
			Block_25:
			this.SetupEndEntityNodeInAttribute();
			return true;
			IL_2F3:
			if (num - this._ps.charPos > 0)
			{
				this._stringBuilder.Append(chars, this._ps.charPos, num - this._ps.charPos);
				this._ps.charPos = num;
			}
			this._curNode.SetValueNode(XmlNodeType.Text, this._stringBuilder.ToString());
			this._stringBuilder.Length = 0;
			return true;
		}

		// Token: 0x06001267 RID: 4711 RVA: 0x000BB2DC File Offset: 0x000B9EDC
		private void ParseXmlDeclarationFragment()
		{
			try
			{
				this.ParseXmlDeclaration(false);
			}
			catch (XmlException ex)
			{
				this.ReThrow(ex, ex.LineNumber, ex.LinePosition - 6);
			}
		}

		// Token: 0x06001268 RID: 4712 RVA: 0x000BB31C File Offset: 0x000B9F1C
		private void ThrowUnexpectedToken(int pos, string expectedToken)
		{
			this.ThrowUnexpectedToken(pos, expectedToken, null);
		}

		// Token: 0x06001269 RID: 4713 RVA: 0x000BB327 File Offset: 0x000B9F27
		private void ThrowUnexpectedToken(string expectedToken1)
		{
			this.ThrowUnexpectedToken(expectedToken1, null);
		}

		// Token: 0x0600126A RID: 4714 RVA: 0x000BB331 File Offset: 0x000B9F31
		private void ThrowUnexpectedToken(int pos, string expectedToken1, string expectedToken2)
		{
			this._ps.charPos = pos;
			this.ThrowUnexpectedToken(expectedToken1, expectedToken2);
		}

		// Token: 0x0600126B RID: 4715 RVA: 0x000BB348 File Offset: 0x000B9F48
		private void ThrowUnexpectedToken(string expectedToken1, string expectedToken2)
		{
			string text = this.ParseUnexpectedToken();
			if (text == null)
			{
				this.Throw(SR.Xml_UnexpectedEOF1);
			}
			if (expectedToken2 != null)
			{
				this.Throw(SR.Xml_UnexpectedTokens2, new string[]
				{
					text,
					expectedToken1,
					expectedToken2
				});
				return;
			}
			this.Throw(SR.Xml_UnexpectedTokenEx, new string[]
			{
				text,
				expectedToken1
			});
		}

		// Token: 0x0600126C RID: 4716 RVA: 0x000BB3A4 File Offset: 0x000B9FA4
		private string ParseUnexpectedToken(int pos)
		{
			this._ps.charPos = pos;
			return this.ParseUnexpectedToken();
		}

		// Token: 0x0600126D RID: 4717 RVA: 0x000BB3B8 File Offset: 0x000B9FB8
		private string ParseUnexpectedToken()
		{
			if (this._ps.charPos == this._ps.charsUsed)
			{
				return null;
			}
			if (this._xmlCharType.IsNCNameSingleChar(this._ps.chars[this._ps.charPos]))
			{
				int num = this._ps.charPos + 1;
				while (this._xmlCharType.IsNCNameSingleChar(this._ps.chars[num]))
				{
					num++;
				}
				return new string(this._ps.chars, this._ps.charPos, num - this._ps.charPos);
			}
			return new string(this._ps.chars, this._ps.charPos, 1);
		}

		// Token: 0x0600126E RID: 4718 RVA: 0x000BB478 File Offset: 0x000BA078
		private void ThrowExpectingWhitespace(int pos)
		{
			string text = this.ParseUnexpectedToken(pos);
			if (text == null)
			{
				this.Throw(pos, SR.Xml_UnexpectedEOF1);
				return;
			}
			this.Throw(pos, SR.Xml_ExpectingWhiteSpace, text);
		}

		// Token: 0x0600126F RID: 4719 RVA: 0x000BB4AC File Offset: 0x000BA0AC
		private int GetIndexOfAttributeWithoutPrefix(string name)
		{
			string text = this._nameTable.Get(name);
			if (text == null)
			{
				return -1;
			}
			for (int i = this._index + 1; i < this._index + this._attrCount + 1; i++)
			{
				if (Ref.Equal(this._nodes[i].localName, text) && this._nodes[i].prefix.Length == 0)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001270 RID: 4720 RVA: 0x000BB518 File Offset: 0x000BA118
		private int GetIndexOfAttributeWithPrefix(string name)
		{
			name = this._nameTable.Add(name);
			if (name == null)
			{
				return -1;
			}
			for (int i = this._index + 1; i < this._index + this._attrCount + 1; i++)
			{
				if (Ref.Equal(this._nodes[i].GetNameWPrefix(this._nameTable), name))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001271 RID: 4721 RVA: 0x000BB578 File Offset: 0x000BA178
		private bool ZeroEndingStream(int pos)
		{
			if (this._v1Compat && pos == this._ps.charsUsed - 1 && this._ps.chars[pos] == '\0' && this.ReadData() == 0 && this._ps.isStreamEof)
			{
				this._ps.charsUsed = this._ps.charsUsed - 1;
				return true;
			}
			return false;
		}

		// Token: 0x06001272 RID: 4722 RVA: 0x000BB5D4 File Offset: 0x000BA1D4
		private void ParseDtdFromParserContext()
		{
			IDtdParser dtdParser = DtdParser.Create();
			this._dtdInfo = dtdParser.ParseFreeFloatingDtd(this._fragmentParserContext.BaseURI, this._fragmentParserContext.DocTypeName, this._fragmentParserContext.PublicId, this._fragmentParserContext.SystemId, this._fragmentParserContext.InternalSubset, new XmlTextReaderImpl.DtdParserProxy(this));
			if ((this._validatingReaderCompatFlag || !this._v1Compat) && (this._dtdInfo.HasDefaultAttributes || this._dtdInfo.HasNonCDataAttributes))
			{
				this._addDefaultAttributesAndNormalize = true;
			}
		}

		// Token: 0x06001273 RID: 4723 RVA: 0x000BB664 File Offset: 0x000BA264
		private bool InitReadContentAsBinary()
		{
			if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.InReadValueChunk)
			{
				throw new InvalidOperationException(SR.Xml_MixingReadValueChunkWithBinary);
			}
			if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.InIncrementalRead)
			{
				throw new InvalidOperationException(SR.Xml_MixingV1StreamingWithV2Binary);
			}
			if (!XmlReader.IsTextualNode(this._curNode.type) && !this.MoveToNextContentNode(false))
			{
				return false;
			}
			this.SetupReadContentAsBinaryState(XmlTextReaderImpl.ParsingFunction.InReadContentAsBinary);
			this._incReadLineInfo.Set(this._curNode.LineNo, this._curNode.LinePos);
			return true;
		}

		// Token: 0x06001274 RID: 4724 RVA: 0x000BB6E4 File Offset: 0x000BA2E4
		private bool InitReadElementContentAsBinary()
		{
			bool isEmptyElement = this._curNode.IsEmptyElement;
			this._outerReader.Read();
			if (isEmptyElement)
			{
				return false;
			}
			if (!this.MoveToNextContentNode(false))
			{
				if (this._curNode.type != XmlNodeType.EndElement)
				{
					this.Throw(SR.Xml_InvalidNodeType, this._curNode.type.ToString());
				}
				this._outerReader.Read();
				return false;
			}
			this.SetupReadContentAsBinaryState(XmlTextReaderImpl.ParsingFunction.InReadElementContentAsBinary);
			this._incReadLineInfo.Set(this._curNode.LineNo, this._curNode.LinePos);
			return true;
		}

		// Token: 0x06001275 RID: 4725 RVA: 0x000BB780 File Offset: 0x000BA380
		private bool MoveToNextContentNode(bool moveIfOnContentNode)
		{
			for (;;)
			{
				switch (this._curNode.type)
				{
				case XmlNodeType.Attribute:
					goto IL_52;
				case XmlNodeType.Text:
				case XmlNodeType.CDATA:
				case XmlNodeType.Whitespace:
				case XmlNodeType.SignificantWhitespace:
					if (!moveIfOnContentNode)
					{
						return true;
					}
					goto IL_6B;
				case XmlNodeType.EntityReference:
					this._outerReader.ResolveEntity();
					goto IL_6B;
				case XmlNodeType.ProcessingInstruction:
				case XmlNodeType.Comment:
				case XmlNodeType.EndEntity:
					goto IL_6B;
				}
				break;
				IL_6B:
				moveIfOnContentNode = false;
				if (!this._outerReader.Read())
				{
					return false;
				}
			}
			return false;
			IL_52:
			return !moveIfOnContentNode;
		}

		// Token: 0x06001276 RID: 4726 RVA: 0x000BB80C File Offset: 0x000BA40C
		private void SetupReadContentAsBinaryState(XmlTextReaderImpl.ParsingFunction inReadBinaryFunction)
		{
			if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.PartialTextValue)
			{
				this._incReadState = XmlTextReaderImpl.IncrementalReadState.ReadContentAsBinary_OnPartialValue;
			}
			else
			{
				this._incReadState = XmlTextReaderImpl.IncrementalReadState.ReadContentAsBinary_OnCachedValue;
				this._nextNextParsingFunction = this._nextParsingFunction;
				this._nextParsingFunction = this._parsingFunction;
			}
			this._readValueOffset = 0;
			this._parsingFunction = inReadBinaryFunction;
		}

		// Token: 0x06001277 RID: 4727 RVA: 0x000BB85C File Offset: 0x000BA45C
		[MemberNotNull("_nameTable")]
		private void SetupFromParserContext(XmlParserContext context, XmlReaderSettings settings)
		{
			XmlNameTable xmlNameTable = settings.NameTable;
			this._nameTableFromSettings = (xmlNameTable != null);
			if (context.NamespaceManager != null)
			{
				if (xmlNameTable != null && xmlNameTable != context.NamespaceManager.NameTable)
				{
					throw new XmlException(SR.Xml_NametableMismatch);
				}
				this._namespaceManager = context.NamespaceManager;
				this._xmlContext.defaultNamespace = this._namespaceManager.LookupNamespace(string.Empty);
				xmlNameTable = this._namespaceManager.NameTable;
			}
			else if (context.NameTable != null)
			{
				if (xmlNameTable != null && xmlNameTable != context.NameTable)
				{
					throw new XmlException(SR.Xml_NametableMismatch, string.Empty);
				}
				xmlNameTable = context.NameTable;
			}
			else if (xmlNameTable == null)
			{
				xmlNameTable = new NameTable();
			}
			this._nameTable = xmlNameTable;
			if (this._namespaceManager == null)
			{
				this._namespaceManager = new XmlNamespaceManager(xmlNameTable);
			}
			this._xmlContext.xmlSpace = context.XmlSpace;
			this._xmlContext.xmlLang = context.XmlLang;
		}

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06001278 RID: 4728 RVA: 0x000BB946 File Offset: 0x000BA546
		internal override IDtdInfo DtdInfo
		{
			get
			{
				return this._dtdInfo;
			}
		}

		// Token: 0x06001279 RID: 4729 RVA: 0x000BB950 File Offset: 0x000BA550
		internal void SetDtdInfo(IDtdInfo newDtdInfo)
		{
			this._dtdInfo = newDtdInfo;
			if (this._dtdInfo != null && (this._validatingReaderCompatFlag || !this._v1Compat) && (this._dtdInfo.HasDefaultAttributes || this._dtdInfo.HasNonCDataAttributes))
			{
				this._addDefaultAttributesAndNormalize = true;
			}
		}

		// Token: 0x17000691 RID: 1681
		// (set) Token: 0x0600127A RID: 4730 RVA: 0x000BB99D File Offset: 0x000BA59D
		internal IValidationEventHandling ValidationEventHandling
		{
			set
			{
				this._validationEventHandling = value;
			}
		}

		// Token: 0x17000692 RID: 1682
		// (set) Token: 0x0600127B RID: 4731 RVA: 0x000BB9A6 File Offset: 0x000BA5A6
		internal XmlTextReaderImpl.OnDefaultAttributeUseDelegate OnDefaultAttributeUse
		{
			set
			{
				this._onDefaultAttributeUse = value;
			}
		}

		// Token: 0x17000693 RID: 1683
		// (set) Token: 0x0600127C RID: 4732 RVA: 0x000BB9AF File Offset: 0x000BA5AF
		internal bool XmlValidatingReaderCompatibilityMode
		{
			set
			{
				this._validatingReaderCompatFlag = value;
				if (value)
				{
					this._nameTable.Add("http://www.w3.org/2001/XMLSchema");
					this._nameTable.Add("http://www.w3.org/2001/XMLSchema-instance");
					this._nameTable.Add("urn:schemas-microsoft-com:datatypes");
				}
			}
		}

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x0600127D RID: 4733 RVA: 0x000BB9EE File Offset: 0x000BA5EE
		internal XmlNodeType FragmentType
		{
			get
			{
				return this._fragmentType;
			}
		}

		// Token: 0x0600127E RID: 4734 RVA: 0x000BB9F6 File Offset: 0x000BA5F6
		internal void ChangeCurrentNodeType(XmlNodeType newNodeType)
		{
			this._curNode.type = newNodeType;
		}

		// Token: 0x0600127F RID: 4735 RVA: 0x000BBA04 File Offset: 0x000BA604
		internal XmlResolver GetResolver()
		{
			if (this.IsResolverNull)
			{
				return null;
			}
			return this._xmlResolver;
		}

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x06001280 RID: 4736 RVA: 0x000BBA16 File Offset: 0x000BA616
		// (set) Token: 0x06001281 RID: 4737 RVA: 0x000BBA23 File Offset: 0x000BA623
		internal object InternalSchemaType
		{
			get
			{
				return this._curNode.schemaType;
			}
			set
			{
				this._curNode.schemaType = value;
			}
		}

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x06001282 RID: 4738 RVA: 0x000BBA31 File Offset: 0x000BA631
		// (set) Token: 0x06001283 RID: 4739 RVA: 0x000BBA3E File Offset: 0x000BA63E
		internal object InternalTypedValue
		{
			get
			{
				return this._curNode.typedValue;
			}
			set
			{
				this._curNode.typedValue = value;
			}
		}

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06001284 RID: 4740 RVA: 0x000BBA4C File Offset: 0x000BA64C
		internal bool StandAlone
		{
			get
			{
				return this._standalone;
			}
		}

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06001285 RID: 4741 RVA: 0x000B30A0 File Offset: 0x000B1CA0
		internal override XmlNamespaceManager NamespaceManager
		{
			get
			{
				return this._namespaceManager;
			}
		}

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06001286 RID: 4742 RVA: 0x000B30B0 File Offset: 0x000B1CB0
		internal bool V1Compat
		{
			get
			{
				return this._v1Compat;
			}
		}

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06001287 RID: 4743 RVA: 0x000BBA54 File Offset: 0x000BA654
		internal ConformanceLevel V1ComformanceLevel
		{
			get
			{
				if (this._fragmentType != XmlNodeType.Element)
				{
					return ConformanceLevel.Document;
				}
				return ConformanceLevel.Fragment;
			}
		}

		// Token: 0x06001288 RID: 4744 RVA: 0x000BBA64 File Offset: 0x000BA664
		private bool AddDefaultAttributeDtd(IDtdDefaultAttributeInfo defAttrInfo, bool definedInDtd, XmlTextReaderImpl.NodeData[] nameSortedNodeData)
		{
			if (defAttrInfo.Prefix.Length > 0)
			{
				this._attrNeedNamespaceLookup = true;
			}
			string localName = defAttrInfo.LocalName;
			string prefix = defAttrInfo.Prefix;
			if (nameSortedNodeData != null)
			{
				if (Array.BinarySearch<object>(nameSortedNodeData, defAttrInfo, XmlTextReaderImpl.DtdDefaultAttributeInfoToNodeDataComparer.Instance) >= 0)
				{
					return false;
				}
			}
			else
			{
				for (int i = this._index + 1; i < this._index + 1 + this._attrCount; i++)
				{
					if (this._nodes[i].localName == localName && this._nodes[i].prefix == prefix)
					{
						return false;
					}
				}
			}
			XmlTextReaderImpl.NodeData nodeData = this.AddDefaultAttributeInternal(defAttrInfo.LocalName, null, defAttrInfo.Prefix, defAttrInfo.DefaultValueExpanded, defAttrInfo.LineNumber, defAttrInfo.LinePosition, defAttrInfo.ValueLineNumber, defAttrInfo.ValueLinePosition, defAttrInfo.IsXmlAttribute);
			if (this.DtdValidation)
			{
				if (this._onDefaultAttributeUse != null)
				{
					this._onDefaultAttributeUse(defAttrInfo, this);
				}
				nodeData.typedValue = defAttrInfo.DefaultValueTyped;
			}
			return nodeData != null;
		}

		// Token: 0x06001289 RID: 4745 RVA: 0x000BBB58 File Offset: 0x000BA758
		internal bool AddDefaultAttributeNonDtd(SchemaAttDef attrDef)
		{
			string text = this._nameTable.Add(attrDef.Name.Name);
			string text2 = this._nameTable.Add(attrDef.Prefix);
			string text3 = this._nameTable.Add(attrDef.Name.Namespace);
			if (text2.Length == 0 && text3.Length > 0)
			{
				text2 = this._namespaceManager.LookupPrefix(text3);
				if (text2 == null)
				{
					text2 = string.Empty;
				}
			}
			for (int i = this._index + 1; i < this._index + 1 + this._attrCount; i++)
			{
				if (this._nodes[i].localName == text && (this._nodes[i].prefix == text2 || (this._nodes[i].ns == text3 && text3 != null)))
				{
					return false;
				}
			}
			XmlTextReaderImpl.NodeData nodeData = this.AddDefaultAttributeInternal(text, text3, text2, attrDef.DefaultValueExpanded, attrDef.LineNumber, attrDef.LinePosition, attrDef.ValueLineNumber, attrDef.ValueLinePosition, attrDef.Reserved > SchemaAttDef.Reserve.None);
			nodeData.schemaType = ((attrDef.SchemaType == null) ? attrDef.Datatype : attrDef.SchemaType);
			nodeData.typedValue = attrDef.DefaultValueTyped;
			return true;
		}

		// Token: 0x0600128A RID: 4746 RVA: 0x000BBC84 File Offset: 0x000BA884
		private XmlTextReaderImpl.NodeData AddDefaultAttributeInternal(string localName, string ns, string prefix, string value, int lineNo, int linePos, int valueLineNo, int valueLinePos, bool isXmlAttribute)
		{
			XmlTextReaderImpl.NodeData nodeData = this.AddAttribute(localName, prefix, (prefix.Length > 0) ? null : localName);
			if (ns != null)
			{
				nodeData.ns = ns;
			}
			nodeData.SetValue(value);
			nodeData.IsDefaultAttribute = true;
			nodeData.lineInfo.Set(lineNo, linePos);
			nodeData.lineInfo2.Set(valueLineNo, valueLinePos);
			if (nodeData.prefix.Length == 0)
			{
				if (Ref.Equal(nodeData.localName, this._xmlNs))
				{
					this.OnDefaultNamespaceDecl(nodeData);
					if (!this._attrNeedNamespaceLookup && this._nodes[this._index].prefix.Length == 0)
					{
						this._nodes[this._index].ns = this._xmlContext.defaultNamespace;
					}
				}
			}
			else if (Ref.Equal(nodeData.prefix, this._xmlNs))
			{
				this.OnNamespaceDecl(nodeData);
				if (!this._attrNeedNamespaceLookup)
				{
					string localName2 = nodeData.localName;
					for (int i = this._index; i < this._index + this._attrCount + 1; i++)
					{
						if (this._nodes[i].prefix.Equals(localName2))
						{
							this._nodes[i].ns = this._namespaceManager.LookupNamespace(localName2);
						}
					}
				}
			}
			else if (isXmlAttribute)
			{
				this.OnXmlReservedAttribute(nodeData);
			}
			this._fullAttrCleanup = true;
			return nodeData;
		}

		// Token: 0x1700069B RID: 1691
		// (set) Token: 0x0600128B RID: 4747 RVA: 0x000BBDDC File Offset: 0x000BA9DC
		internal bool DisableUndeclaredEntityCheck
		{
			set
			{
				this._disableUndeclaredEntityCheck = value;
			}
		}

		// Token: 0x0600128C RID: 4748 RVA: 0x000BBDE8 File Offset: 0x000BA9E8
		private int ReadContentAsBinary(byte[] buffer, int index, int count)
		{
			if (this._incReadState == XmlTextReaderImpl.IncrementalReadState.ReadContentAsBinary_End)
			{
				return 0;
			}
			this._incReadDecoder.SetNextOutputBuffer(buffer, index, count);
			int num;
			int num2;
			int num3;
			XmlTextReaderImpl.ParsingFunction parsingFunction;
			for (;;)
			{
				num = 0;
				try
				{
					num = this._curNode.CopyToBinary(this._incReadDecoder, this._readValueOffset);
				}
				catch (XmlException e)
				{
					this._curNode.AdjustLineInfo(this._readValueOffset, this._ps.eolNormalized, ref this._incReadLineInfo);
					this.ReThrow(e, this._incReadLineInfo.lineNo, this._incReadLineInfo.linePos);
				}
				this._readValueOffset += num;
				if (this._incReadDecoder.IsFull)
				{
					break;
				}
				if (this._incReadState == XmlTextReaderImpl.IncrementalReadState.ReadContentAsBinary_OnPartialValue)
				{
					this._curNode.SetValue(string.Empty);
					bool flag = false;
					num2 = 0;
					num3 = 0;
					while (!this._incReadDecoder.IsFull && !flag)
					{
						int num4 = 0;
						this._incReadLineInfo.Set(this._ps.LineNo, this._ps.LinePos);
						flag = this.ParseText(out num2, out num3, ref num4);
						try
						{
							num = this._incReadDecoder.Decode(this._ps.chars, num2, num3 - num2);
						}
						catch (XmlException e2)
						{
							this.ReThrow(e2, this._incReadLineInfo.lineNo, this._incReadLineInfo.linePos);
						}
						num2 += num;
					}
					this._incReadState = (flag ? XmlTextReaderImpl.IncrementalReadState.ReadContentAsBinary_OnCachedValue : XmlTextReaderImpl.IncrementalReadState.ReadContentAsBinary_OnPartialValue);
					this._readValueOffset = 0;
					if (this._incReadDecoder.IsFull)
					{
						goto Block_8;
					}
				}
				parsingFunction = this._parsingFunction;
				this._parsingFunction = this._nextParsingFunction;
				this._nextParsingFunction = this._nextNextParsingFunction;
				if (!this.MoveToNextContentNode(true))
				{
					goto Block_9;
				}
				this.SetupReadContentAsBinaryState(parsingFunction);
				this._incReadLineInfo.Set(this._curNode.LineNo, this._curNode.LinePos);
			}
			return this._incReadDecoder.DecodedCount;
			Block_8:
			this._curNode.SetValue(this._ps.chars, num2, num3 - num2);
			XmlTextReaderImpl.AdjustLineInfo(this._ps.chars, num2 - num, num2, this._ps.eolNormalized, ref this._incReadLineInfo);
			this._curNode.SetLineInfo(this._incReadLineInfo.lineNo, this._incReadLineInfo.linePos);
			return this._incReadDecoder.DecodedCount;
			Block_9:
			this.SetupReadContentAsBinaryState(parsingFunction);
			this._incReadState = XmlTextReaderImpl.IncrementalReadState.ReadContentAsBinary_End;
			return this._incReadDecoder.DecodedCount;
		}

		// Token: 0x0600128D RID: 4749 RVA: 0x000BC068 File Offset: 0x000BAC68
		private int ReadElementContentAsBinary(byte[] buffer, int index, int count)
		{
			if (count == 0)
			{
				return 0;
			}
			int num = this.ReadContentAsBinary(buffer, index, count);
			if (num > 0)
			{
				return num;
			}
			if (this._curNode.type != XmlNodeType.EndElement)
			{
				throw new XmlException(SR.Xml_InvalidNodeType, this._curNode.type.ToString(), this);
			}
			this._parsingFunction = this._nextParsingFunction;
			this._nextParsingFunction = this._nextNextParsingFunction;
			this._outerReader.Read();
			return 0;
		}

		// Token: 0x0600128E RID: 4750 RVA: 0x000BC0E0 File Offset: 0x000BACE0
		private void InitBase64Decoder()
		{
			if (this._base64Decoder == null)
			{
				this._base64Decoder = new Base64Decoder();
			}
			else
			{
				this._base64Decoder.Reset();
			}
			this._incReadDecoder = this._base64Decoder;
		}

		// Token: 0x0600128F RID: 4751 RVA: 0x000BC10E File Offset: 0x000BAD0E
		private void InitBinHexDecoder()
		{
			if (this._binHexDecoder == null)
			{
				this._binHexDecoder = new BinHexDecoder();
			}
			else
			{
				this._binHexDecoder.Reset();
			}
			this._incReadDecoder = this._binHexDecoder;
		}

		// Token: 0x06001290 RID: 4752 RVA: 0x000BC13C File Offset: 0x000BAD3C
		private bool UriEqual(Uri uri1, string uri1Str, string uri2Str, XmlResolver resolver)
		{
			if (resolver == null)
			{
				return uri1Str == uri2Str;
			}
			if (uri1 == null)
			{
				uri1 = resolver.ResolveUri(null, uri1Str);
			}
			Uri obj = resolver.ResolveUri(null, uri2Str);
			return uri1.Equals(obj);
		}

		// Token: 0x06001291 RID: 4753 RVA: 0x000BC17C File Offset: 0x000BAD7C
		private void RegisterConsumedCharacters(long characters, bool inEntityReference)
		{
			if (this._maxCharactersInDocument > 0L)
			{
				long num = this._charactersInDocument + characters;
				if (num < this._charactersInDocument)
				{
					this.ThrowWithoutLineInfo(SR.Xml_LimitExceeded, "MaxCharactersInDocument");
				}
				else
				{
					this._charactersInDocument = num;
				}
				if (this._charactersInDocument > this._maxCharactersInDocument)
				{
					this.ThrowWithoutLineInfo(SR.Xml_LimitExceeded, "MaxCharactersInDocument");
				}
			}
			if (this._maxCharactersFromEntities > 0L && inEntityReference)
			{
				long num2 = this._charactersFromEntities + characters;
				if (num2 < this._charactersFromEntities)
				{
					this.ThrowWithoutLineInfo(SR.Xml_LimitExceeded, "MaxCharactersFromEntities");
				}
				else
				{
					this._charactersFromEntities = num2;
				}
				if (this._charactersFromEntities > this._maxCharactersFromEntities)
				{
					this.ThrowWithoutLineInfo(SR.Xml_LimitExceeded, "MaxCharactersFromEntities");
				}
			}
		}

		// Token: 0x06001292 RID: 4754 RVA: 0x000BC234 File Offset: 0x000BAE34
		internal unsafe static void AdjustLineInfo(char[] chars, int startPos, int endPos, bool isNormalized, ref LineInfo lineInfo)
		{
			fixed (char* ptr = &chars[startPos])
			{
				char* pChars = ptr;
				XmlTextReaderImpl.AdjustLineInfo(pChars, endPos - startPos, isNormalized, ref lineInfo);
			}
		}

		// Token: 0x06001293 RID: 4755 RVA: 0x000BC25C File Offset: 0x000BAE5C
		internal unsafe static void AdjustLineInfo(string str, int startPos, int endPos, bool isNormalized, ref LineInfo lineInfo)
		{
			char* ptr;
			if (str == null)
			{
				ptr = null;
			}
			else
			{
				fixed (char* ptr2 = str.GetPinnableReference())
				{
					ptr = ptr2;
				}
			}
			char* ptr3 = ptr;
			XmlTextReaderImpl.AdjustLineInfo(ptr3 + startPos, endPos - startPos, isNormalized, ref lineInfo);
			char* ptr2 = null;
		}

		// Token: 0x06001294 RID: 4756 RVA: 0x000BC290 File Offset: 0x000BAE90
		internal unsafe static void AdjustLineInfo(char* pChars, int length, bool isNormalized, ref LineInfo lineInfo)
		{
			int num = -1;
			for (int i = 0; i < length; i++)
			{
				char c = pChars[i];
				if (c != '\n')
				{
					if (c == '\r')
					{
						if (!isNormalized)
						{
							lineInfo.lineNo++;
							num = i;
							if (i + 1 < length && pChars[i + 1] == '\n')
							{
								i++;
								num++;
							}
						}
					}
				}
				else
				{
					lineInfo.lineNo++;
					num = i;
				}
			}
			if (num >= 0)
			{
				lineInfo.linePos = length - num;
			}
		}

		// Token: 0x06001295 RID: 4757 RVA: 0x000BC308 File Offset: 0x000BAF08
		internal static string StripSpaces(string value)
		{
			int length = value.Length;
			if (length <= 0)
			{
				return string.Empty;
			}
			int num = 0;
			StringBuilder stringBuilder = null;
			while (value[num] == ' ')
			{
				num++;
				if (num == length)
				{
					return " ";
				}
			}
			int i;
			for (i = num; i < length; i++)
			{
				if (value[i] == ' ')
				{
					int num2 = i + 1;
					while (num2 < length && value[num2] == ' ')
					{
						num2++;
					}
					if (num2 == length)
					{
						if (stringBuilder == null)
						{
							return value.Substring(num, i - num);
						}
						stringBuilder.Append(value, num, i - num);
						return stringBuilder.ToString();
					}
					else if (num2 > i + 1)
					{
						if (stringBuilder == null)
						{
							stringBuilder = new StringBuilder(length);
						}
						stringBuilder.Append(value, num, i - num + 1);
						num = num2;
						i = num2 - 1;
					}
				}
			}
			if (stringBuilder != null)
			{
				if (i > num)
				{
					stringBuilder.Append(value, num, i - num);
				}
				return stringBuilder.ToString();
			}
			if (num != 0)
			{
				return value.Substring(num, length - num);
			}
			return value;
		}

		// Token: 0x06001296 RID: 4758 RVA: 0x000BC3F0 File Offset: 0x000BAFF0
		internal static void StripSpaces(char[] value, int index, ref int len)
		{
			if (len <= 0)
			{
				return;
			}
			int num = index;
			int num2 = index + len;
			while (value[num] == ' ')
			{
				num++;
				if (num == num2)
				{
					len = 1;
					return;
				}
			}
			int num3 = num - index;
			for (int i = num; i < num2; i++)
			{
				char c;
				if ((c = value[i]) == ' ')
				{
					int num4 = i + 1;
					while (num4 < num2 && value[num4] == ' ')
					{
						num4++;
					}
					if (num4 == num2)
					{
						num3 += num4 - i;
						break;
					}
					if (num4 > i + 1)
					{
						num3 += num4 - i - 1;
						i = num4 - 1;
					}
				}
				value[i - num3] = c;
			}
			len -= num3;
		}

		// Token: 0x06001297 RID: 4759 RVA: 0x000BC483 File Offset: 0x000BB083
		internal static void BlockCopyChars(char[] src, int srcOffset, char[] dst, int dstOffset, int count)
		{
			Buffer.BlockCopy(src, srcOffset * 2, dst, dstOffset * 2, count * 2);
		}

		// Token: 0x06001298 RID: 4760 RVA: 0x000BC496 File Offset: 0x000BB096
		internal static void BlockCopy(byte[] src, int srcOffset, byte[] dst, int dstOffset, int count)
		{
			Buffer.BlockCopy(src, srcOffset, dst, dstOffset, count);
		}

		// Token: 0x06001299 RID: 4761 RVA: 0x000BC4A3 File Offset: 0x000BB0A3
		private void CheckAsyncCall()
		{
			if (!this._useAsync)
			{
				throw new InvalidOperationException(SR.Xml_ReaderAsyncNotSetException);
			}
		}

		// Token: 0x0600129A RID: 4762 RVA: 0x000BC4B8 File Offset: 0x000BB0B8
		public override Task<string> GetValueAsync()
		{
			this.CheckAsyncCall();
			if (this._parsingFunction >= XmlTextReaderImpl.ParsingFunction.PartialTextValue)
			{
				return this._GetValueAsync();
			}
			return Task.FromResult<string>(this._curNode.StringValue);
		}

		// Token: 0x0600129B RID: 4763 RVA: 0x000BC4E4 File Offset: 0x000BB0E4
		private Task<string> _GetValueAsync()
		{
			XmlTextReaderImpl.<_GetValueAsync>d__474 <_GetValueAsync>d__;
			<_GetValueAsync>d__.<>t__builder = AsyncTaskMethodBuilder<string>.Create();
			<_GetValueAsync>d__.<>4__this = this;
			<_GetValueAsync>d__.<>1__state = -1;
			<_GetValueAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<_GetValueAsync>d__474>(ref <_GetValueAsync>d__);
			return <_GetValueAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600129C RID: 4764 RVA: 0x000BC528 File Offset: 0x000BB128
		private Task FinishInitAsync()
		{
			switch (this._laterInitParam.initType)
			{
			case XmlTextReaderImpl.InitInputType.UriString:
				return this.FinishInitUriStringAsync();
			case XmlTextReaderImpl.InitInputType.Stream:
				return this.FinishInitStreamAsync();
			case XmlTextReaderImpl.InitInputType.TextReader:
				return this.FinishInitTextReaderAsync();
			default:
				return Task.CompletedTask;
			}
		}

		// Token: 0x0600129D RID: 4765 RVA: 0x000BC570 File Offset: 0x000BB170
		private Task FinishInitUriStringAsync()
		{
			XmlTextReaderImpl.<FinishInitUriStringAsync>d__476 <FinishInitUriStringAsync>d__;
			<FinishInitUriStringAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<FinishInitUriStringAsync>d__.<>4__this = this;
			<FinishInitUriStringAsync>d__.<>1__state = -1;
			<FinishInitUriStringAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<FinishInitUriStringAsync>d__476>(ref <FinishInitUriStringAsync>d__);
			return <FinishInitUriStringAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600129E RID: 4766 RVA: 0x000BC5B4 File Offset: 0x000BB1B4
		private Task FinishInitStreamAsync()
		{
			XmlTextReaderImpl.<FinishInitStreamAsync>d__477 <FinishInitStreamAsync>d__;
			<FinishInitStreamAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<FinishInitStreamAsync>d__.<>4__this = this;
			<FinishInitStreamAsync>d__.<>1__state = -1;
			<FinishInitStreamAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<FinishInitStreamAsync>d__477>(ref <FinishInitStreamAsync>d__);
			return <FinishInitStreamAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600129F RID: 4767 RVA: 0x000BC5F8 File Offset: 0x000BB1F8
		private Task FinishInitTextReaderAsync()
		{
			XmlTextReaderImpl.<FinishInitTextReaderAsync>d__478 <FinishInitTextReaderAsync>d__;
			<FinishInitTextReaderAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<FinishInitTextReaderAsync>d__.<>4__this = this;
			<FinishInitTextReaderAsync>d__.<>1__state = -1;
			<FinishInitTextReaderAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<FinishInitTextReaderAsync>d__478>(ref <FinishInitTextReaderAsync>d__);
			return <FinishInitTextReaderAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012A0 RID: 4768 RVA: 0x000BC63C File Offset: 0x000BB23C
		public override Task<bool> ReadAsync()
		{
			this.CheckAsyncCall();
			if (this._laterInitParam != null)
			{
				return this.FinishInitAsync().CallBoolTaskFuncWhenFinishAsync((XmlTextReaderImpl thisRef) => thisRef.ReadAsync(), this);
			}
			for (;;)
			{
				switch (this._parsingFunction)
				{
				case XmlTextReaderImpl.ParsingFunction.ElementContent:
					goto IL_B1;
				case XmlTextReaderImpl.ParsingFunction.NoData:
					goto IL_2EE;
				case XmlTextReaderImpl.ParsingFunction.SwitchToInteractive:
					this._readState = ReadState.Interactive;
					this._parsingFunction = this._nextParsingFunction;
					break;
				case XmlTextReaderImpl.ParsingFunction.SwitchToInteractiveXmlDecl:
					goto IL_D7;
				case XmlTextReaderImpl.ParsingFunction.DocumentContent:
					goto IL_B8;
				case XmlTextReaderImpl.ParsingFunction.MoveToElementContent:
					this.ResetAttributes();
					this._index++;
					this._curNode = this.AddNode(this._index, this._index);
					this._parsingFunction = XmlTextReaderImpl.ParsingFunction.ElementContent;
					break;
				case XmlTextReaderImpl.ParsingFunction.PopElementContext:
					this.PopElementContext();
					this._parsingFunction = this._nextParsingFunction;
					break;
				case XmlTextReaderImpl.ParsingFunction.PopEmptyElementContext:
					this._curNode = this._nodes[this._index];
					this._curNode.IsEmptyElement = false;
					this.ResetAttributes();
					this.PopElementContext();
					this._parsingFunction = this._nextParsingFunction;
					break;
				case XmlTextReaderImpl.ParsingFunction.ResetAttributesRootLevel:
					this.ResetAttributes();
					this._curNode = this._nodes[this._index];
					this._parsingFunction = ((this._index == 0) ? XmlTextReaderImpl.ParsingFunction.DocumentContent : XmlTextReaderImpl.ParsingFunction.ElementContent);
					break;
				case XmlTextReaderImpl.ParsingFunction.Error:
				case XmlTextReaderImpl.ParsingFunction.Eof:
				case XmlTextReaderImpl.ParsingFunction.ReaderClosed:
					goto IL_2E8;
				case XmlTextReaderImpl.ParsingFunction.EntityReference:
					goto IL_199;
				case XmlTextReaderImpl.ParsingFunction.InIncrementalRead:
					goto IL_2B0;
				case XmlTextReaderImpl.ParsingFunction.FragmentAttribute:
					goto IL_2BC;
				case XmlTextReaderImpl.ParsingFunction.ReportEndEntity:
					goto IL_1B1;
				case XmlTextReaderImpl.ParsingFunction.AfterResolveEntityInContent:
					this._curNode = this.AddNode(this._index, this._index);
					this._reportedEncoding = this._ps.encoding;
					this._reportedBaseUri = this._ps.baseUriStr;
					this._parsingFunction = this._nextParsingFunction;
					break;
				case XmlTextReaderImpl.ParsingFunction.AfterResolveEmptyEntityInContent:
					goto IL_214;
				case XmlTextReaderImpl.ParsingFunction.XmlDeclarationFragment:
					goto IL_2C8;
				case XmlTextReaderImpl.ParsingFunction.GoToEof:
					goto IL_2DC;
				case XmlTextReaderImpl.ParsingFunction.PartialTextValue:
					goto IL_2FF;
				case XmlTextReaderImpl.ParsingFunction.InReadAttributeValue:
					this.FinishAttributeValueIterator();
					this._curNode = this._nodes[this._index];
					break;
				case XmlTextReaderImpl.ParsingFunction.InReadValueChunk:
					goto IL_32B;
				case XmlTextReaderImpl.ParsingFunction.InReadContentAsBinary:
					goto IL_357;
				case XmlTextReaderImpl.ParsingFunction.InReadElementContentAsBinary:
					goto IL_383;
				}
			}
			IL_B1:
			return this.ParseElementContentAsync();
			IL_B8:
			return this.ParseDocumentContentAsync();
			IL_D7:
			return this.ReadAsync_SwitchToInteractiveXmlDecl();
			IL_199:
			this._parsingFunction = this._nextParsingFunction;
			return this.ParseEntityReferenceAsync().ReturnTrueTaskWhenFinishAsync();
			IL_1B1:
			this.SetupEndEntityNodeInContent();
			this._parsingFunction = this._nextParsingFunction;
			return AsyncHelper.DoneTaskTrue;
			IL_214:
			this._curNode = this.AddNode(this._index, this._index);
			this._curNode.SetValueNode(XmlNodeType.Text, string.Empty);
			this._curNode.SetLineInfo(this._ps.lineNo, this._ps.LinePos);
			this._reportedEncoding = this._ps.encoding;
			this._reportedBaseUri = this._ps.baseUriStr;
			this._parsingFunction = this._nextParsingFunction;
			return AsyncHelper.DoneTaskTrue;
			IL_2B0:
			this.FinishIncrementalRead();
			return AsyncHelper.DoneTaskTrue;
			IL_2BC:
			return Task.FromResult<bool>(this.ParseFragmentAttribute());
			IL_2C8:
			this.ParseXmlDeclarationFragment();
			this._parsingFunction = XmlTextReaderImpl.ParsingFunction.GoToEof;
			return AsyncHelper.DoneTaskTrue;
			IL_2DC:
			this.OnEof();
			return AsyncHelper.DoneTaskFalse;
			IL_2E8:
			return AsyncHelper.DoneTaskFalse;
			IL_2EE:
			this.ThrowWithoutLineInfo(SR.Xml_MissingRoot);
			return AsyncHelper.DoneTaskFalse;
			IL_2FF:
			return this.SkipPartialTextValueAsync().CallBoolTaskFuncWhenFinishAsync((XmlTextReaderImpl thisRef) => thisRef.ReadAsync(), this);
			IL_32B:
			return this.FinishReadValueChunkAsync().CallBoolTaskFuncWhenFinishAsync((XmlTextReaderImpl thisRef) => thisRef.ReadAsync(), this);
			IL_357:
			return this.FinishReadContentAsBinaryAsync().CallBoolTaskFuncWhenFinishAsync((XmlTextReaderImpl thisRef) => thisRef.ReadAsync(), this);
			IL_383:
			return this.FinishReadElementContentAsBinaryAsync().CallBoolTaskFuncWhenFinishAsync((XmlTextReaderImpl thisRef) => thisRef.ReadAsync(), this);
		}

		// Token: 0x060012A1 RID: 4769 RVA: 0x000BC9F8 File Offset: 0x000BB5F8
		private Task<bool> ReadAsync_SwitchToInteractiveXmlDecl()
		{
			this._readState = ReadState.Interactive;
			this._parsingFunction = this._nextParsingFunction;
			Task<bool> task = this.ParseXmlDeclarationAsync(false);
			if (task.IsSuccess())
			{
				return this.ReadAsync_SwitchToInteractiveXmlDecl_Helper(task.Result);
			}
			return this._ReadAsync_SwitchToInteractiveXmlDecl(task);
		}

		// Token: 0x060012A2 RID: 4770 RVA: 0x000BCA3C File Offset: 0x000BB63C
		private Task<bool> _ReadAsync_SwitchToInteractiveXmlDecl(Task<bool> task)
		{
			XmlTextReaderImpl.<_ReadAsync_SwitchToInteractiveXmlDecl>d__481 <_ReadAsync_SwitchToInteractiveXmlDecl>d__;
			<_ReadAsync_SwitchToInteractiveXmlDecl>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<_ReadAsync_SwitchToInteractiveXmlDecl>d__.<>4__this = this;
			<_ReadAsync_SwitchToInteractiveXmlDecl>d__.task = task;
			<_ReadAsync_SwitchToInteractiveXmlDecl>d__.<>1__state = -1;
			<_ReadAsync_SwitchToInteractiveXmlDecl>d__.<>t__builder.Start<XmlTextReaderImpl.<_ReadAsync_SwitchToInteractiveXmlDecl>d__481>(ref <_ReadAsync_SwitchToInteractiveXmlDecl>d__);
			return <_ReadAsync_SwitchToInteractiveXmlDecl>d__.<>t__builder.Task;
		}

		// Token: 0x060012A3 RID: 4771 RVA: 0x000BCA87 File Offset: 0x000BB687
		private Task<bool> ReadAsync_SwitchToInteractiveXmlDecl_Helper(bool finish)
		{
			if (finish)
			{
				this._reportedEncoding = this._ps.encoding;
				return AsyncHelper.DoneTaskTrue;
			}
			this._reportedEncoding = this._ps.encoding;
			return this.ReadAsync();
		}

		// Token: 0x060012A4 RID: 4772 RVA: 0x000BCABC File Offset: 0x000BB6BC
		public override Task SkipAsync()
		{
			XmlTextReaderImpl.<SkipAsync>d__483 <SkipAsync>d__;
			<SkipAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<SkipAsync>d__.<>4__this = this;
			<SkipAsync>d__.<>1__state = -1;
			<SkipAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<SkipAsync>d__483>(ref <SkipAsync>d__);
			return <SkipAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012A5 RID: 4773 RVA: 0x000BCB00 File Offset: 0x000BB700
		private Task<int> ReadContentAsBase64_AsyncHelper(Task<bool> task, byte[] buffer, int index, int count)
		{
			XmlTextReaderImpl.<ReadContentAsBase64_AsyncHelper>d__484 <ReadContentAsBase64_AsyncHelper>d__;
			<ReadContentAsBase64_AsyncHelper>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ReadContentAsBase64_AsyncHelper>d__.<>4__this = this;
			<ReadContentAsBase64_AsyncHelper>d__.task = task;
			<ReadContentAsBase64_AsyncHelper>d__.buffer = buffer;
			<ReadContentAsBase64_AsyncHelper>d__.index = index;
			<ReadContentAsBase64_AsyncHelper>d__.count = count;
			<ReadContentAsBase64_AsyncHelper>d__.<>1__state = -1;
			<ReadContentAsBase64_AsyncHelper>d__.<>t__builder.Start<XmlTextReaderImpl.<ReadContentAsBase64_AsyncHelper>d__484>(ref <ReadContentAsBase64_AsyncHelper>d__);
			return <ReadContentAsBase64_AsyncHelper>d__.<>t__builder.Task;
		}

		// Token: 0x060012A6 RID: 4774 RVA: 0x000BCB64 File Offset: 0x000BB764
		public override Task<int> ReadContentAsBase64Async(byte[] buffer, int index, int count)
		{
			this.CheckAsyncCall();
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (buffer.Length - index < count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.InReadContentAsBinary)
			{
				if (this._incReadDecoder == this._base64Decoder)
				{
					return this.ReadContentAsBinaryAsync(buffer, index, count);
				}
			}
			else
			{
				if (this._readState != ReadState.Interactive)
				{
					return AsyncHelper.DoneTaskZero;
				}
				if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.InReadElementContentAsBinary)
				{
					throw new InvalidOperationException(SR.Xml_MixingBinaryContentMethods);
				}
				if (!XmlReader.CanReadContentAs(this._curNode.type))
				{
					throw base.CreateReadContentAsException("ReadContentAsBase64");
				}
				Task<bool> task = this.InitReadContentAsBinaryAsync();
				if (!task.IsSuccess())
				{
					return this.ReadContentAsBase64_AsyncHelper(task, buffer, index, count);
				}
				if (!task.Result)
				{
					return AsyncHelper.DoneTaskZero;
				}
			}
			this.InitBase64Decoder();
			return this.ReadContentAsBinaryAsync(buffer, index, count);
		}

		// Token: 0x060012A7 RID: 4775 RVA: 0x000BCC54 File Offset: 0x000BB854
		public override Task<int> ReadContentAsBinHexAsync(byte[] buffer, int index, int count)
		{
			XmlTextReaderImpl.<ReadContentAsBinHexAsync>d__486 <ReadContentAsBinHexAsync>d__;
			<ReadContentAsBinHexAsync>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ReadContentAsBinHexAsync>d__.<>4__this = this;
			<ReadContentAsBinHexAsync>d__.buffer = buffer;
			<ReadContentAsBinHexAsync>d__.index = index;
			<ReadContentAsBinHexAsync>d__.count = count;
			<ReadContentAsBinHexAsync>d__.<>1__state = -1;
			<ReadContentAsBinHexAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<ReadContentAsBinHexAsync>d__486>(ref <ReadContentAsBinHexAsync>d__);
			return <ReadContentAsBinHexAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012A8 RID: 4776 RVA: 0x000BCCB0 File Offset: 0x000BB8B0
		private Task<int> ReadElementContentAsBase64Async_Helper(Task<bool> task, byte[] buffer, int index, int count)
		{
			XmlTextReaderImpl.<ReadElementContentAsBase64Async_Helper>d__487 <ReadElementContentAsBase64Async_Helper>d__;
			<ReadElementContentAsBase64Async_Helper>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ReadElementContentAsBase64Async_Helper>d__.<>4__this = this;
			<ReadElementContentAsBase64Async_Helper>d__.task = task;
			<ReadElementContentAsBase64Async_Helper>d__.buffer = buffer;
			<ReadElementContentAsBase64Async_Helper>d__.index = index;
			<ReadElementContentAsBase64Async_Helper>d__.count = count;
			<ReadElementContentAsBase64Async_Helper>d__.<>1__state = -1;
			<ReadElementContentAsBase64Async_Helper>d__.<>t__builder.Start<XmlTextReaderImpl.<ReadElementContentAsBase64Async_Helper>d__487>(ref <ReadElementContentAsBase64Async_Helper>d__);
			return <ReadElementContentAsBase64Async_Helper>d__.<>t__builder.Task;
		}

		// Token: 0x060012A9 RID: 4777 RVA: 0x000BCD14 File Offset: 0x000BB914
		public override Task<int> ReadElementContentAsBase64Async(byte[] buffer, int index, int count)
		{
			this.CheckAsyncCall();
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (buffer.Length - index < count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.InReadElementContentAsBinary)
			{
				if (this._incReadDecoder == this._base64Decoder)
				{
					return this.ReadElementContentAsBinaryAsync(buffer, index, count);
				}
			}
			else
			{
				if (this._readState != ReadState.Interactive)
				{
					return AsyncHelper.DoneTaskZero;
				}
				if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.InReadContentAsBinary)
				{
					throw new InvalidOperationException(SR.Xml_MixingBinaryContentMethods);
				}
				if (this._curNode.type != XmlNodeType.Element)
				{
					throw base.CreateReadElementContentAsException("ReadElementContentAsBinHex");
				}
				Task<bool> task = this.InitReadElementContentAsBinaryAsync();
				if (!task.IsSuccess())
				{
					return this.ReadElementContentAsBase64Async_Helper(task, buffer, index, count);
				}
				if (!task.Result)
				{
					return AsyncHelper.DoneTaskZero;
				}
			}
			this.InitBase64Decoder();
			return this.ReadElementContentAsBinaryAsync(buffer, index, count);
		}

		// Token: 0x060012AA RID: 4778 RVA: 0x000BCE00 File Offset: 0x000BBA00
		public override Task<int> ReadElementContentAsBinHexAsync(byte[] buffer, int index, int count)
		{
			XmlTextReaderImpl.<ReadElementContentAsBinHexAsync>d__489 <ReadElementContentAsBinHexAsync>d__;
			<ReadElementContentAsBinHexAsync>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ReadElementContentAsBinHexAsync>d__.<>4__this = this;
			<ReadElementContentAsBinHexAsync>d__.buffer = buffer;
			<ReadElementContentAsBinHexAsync>d__.index = index;
			<ReadElementContentAsBinHexAsync>d__.count = count;
			<ReadElementContentAsBinHexAsync>d__.<>1__state = -1;
			<ReadElementContentAsBinHexAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<ReadElementContentAsBinHexAsync>d__489>(ref <ReadElementContentAsBinHexAsync>d__);
			return <ReadElementContentAsBinHexAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012AB RID: 4779 RVA: 0x000BCE5C File Offset: 0x000BBA5C
		public override Task<int> ReadValueChunkAsync(char[] buffer, int index, int count)
		{
			XmlTextReaderImpl.<ReadValueChunkAsync>d__490 <ReadValueChunkAsync>d__;
			<ReadValueChunkAsync>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ReadValueChunkAsync>d__.<>4__this = this;
			<ReadValueChunkAsync>d__.buffer = buffer;
			<ReadValueChunkAsync>d__.index = index;
			<ReadValueChunkAsync>d__.count = count;
			<ReadValueChunkAsync>d__.<>1__state = -1;
			<ReadValueChunkAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<ReadValueChunkAsync>d__490>(ref <ReadValueChunkAsync>d__);
			return <ReadValueChunkAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012AC RID: 4780 RVA: 0x000BCEB7 File Offset: 0x000BBAB7
		internal Task<int> DtdParserProxy_ReadDataAsync()
		{
			this.CheckAsyncCall();
			return this.ReadDataAsync();
		}

		// Token: 0x060012AD RID: 4781 RVA: 0x000BCEC8 File Offset: 0x000BBAC8
		internal Task<int> DtdParserProxy_ParseNumericCharRefAsync(StringBuilder internalSubsetBuilder)
		{
			XmlTextReaderImpl.<DtdParserProxy_ParseNumericCharRefAsync>d__492 <DtdParserProxy_ParseNumericCharRefAsync>d__;
			<DtdParserProxy_ParseNumericCharRefAsync>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<DtdParserProxy_ParseNumericCharRefAsync>d__.<>4__this = this;
			<DtdParserProxy_ParseNumericCharRefAsync>d__.internalSubsetBuilder = internalSubsetBuilder;
			<DtdParserProxy_ParseNumericCharRefAsync>d__.<>1__state = -1;
			<DtdParserProxy_ParseNumericCharRefAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<DtdParserProxy_ParseNumericCharRefAsync>d__492>(ref <DtdParserProxy_ParseNumericCharRefAsync>d__);
			return <DtdParserProxy_ParseNumericCharRefAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012AE RID: 4782 RVA: 0x000BCF13 File Offset: 0x000BBB13
		internal Task<int> DtdParserProxy_ParseNamedCharRefAsync(bool expand, StringBuilder internalSubsetBuilder)
		{
			this.CheckAsyncCall();
			return this.ParseNamedCharRefAsync(expand, internalSubsetBuilder);
		}

		// Token: 0x060012AF RID: 4783 RVA: 0x000BCF24 File Offset: 0x000BBB24
		internal Task DtdParserProxy_ParsePIAsync(StringBuilder sb)
		{
			XmlTextReaderImpl.<DtdParserProxy_ParsePIAsync>d__494 <DtdParserProxy_ParsePIAsync>d__;
			<DtdParserProxy_ParsePIAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<DtdParserProxy_ParsePIAsync>d__.<>4__this = this;
			<DtdParserProxy_ParsePIAsync>d__.sb = sb;
			<DtdParserProxy_ParsePIAsync>d__.<>1__state = -1;
			<DtdParserProxy_ParsePIAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<DtdParserProxy_ParsePIAsync>d__494>(ref <DtdParserProxy_ParsePIAsync>d__);
			return <DtdParserProxy_ParsePIAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012B0 RID: 4784 RVA: 0x000BCF70 File Offset: 0x000BBB70
		internal Task DtdParserProxy_ParseCommentAsync(StringBuilder sb)
		{
			XmlTextReaderImpl.<DtdParserProxy_ParseCommentAsync>d__495 <DtdParserProxy_ParseCommentAsync>d__;
			<DtdParserProxy_ParseCommentAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<DtdParserProxy_ParseCommentAsync>d__.<>4__this = this;
			<DtdParserProxy_ParseCommentAsync>d__.sb = sb;
			<DtdParserProxy_ParseCommentAsync>d__.<>1__state = -1;
			<DtdParserProxy_ParseCommentAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<DtdParserProxy_ParseCommentAsync>d__495>(ref <DtdParserProxy_ParseCommentAsync>d__);
			return <DtdParserProxy_ParseCommentAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012B1 RID: 4785 RVA: 0x000BCFBC File Offset: 0x000BBBBC
		internal Task<Tuple<int, bool>> DtdParserProxy_PushEntityAsync(IDtdEntityInfo entity)
		{
			XmlTextReaderImpl.<DtdParserProxy_PushEntityAsync>d__496 <DtdParserProxy_PushEntityAsync>d__;
			<DtdParserProxy_PushEntityAsync>d__.<>t__builder = AsyncTaskMethodBuilder<Tuple<int, bool>>.Create();
			<DtdParserProxy_PushEntityAsync>d__.<>4__this = this;
			<DtdParserProxy_PushEntityAsync>d__.entity = entity;
			<DtdParserProxy_PushEntityAsync>d__.<>1__state = -1;
			<DtdParserProxy_PushEntityAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<DtdParserProxy_PushEntityAsync>d__496>(ref <DtdParserProxy_PushEntityAsync>d__);
			return <DtdParserProxy_PushEntityAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012B2 RID: 4786 RVA: 0x000BD008 File Offset: 0x000BBC08
		internal Task<bool> DtdParserProxy_PushExternalSubsetAsync(string systemId, string publicId)
		{
			XmlTextReaderImpl.<DtdParserProxy_PushExternalSubsetAsync>d__497 <DtdParserProxy_PushExternalSubsetAsync>d__;
			<DtdParserProxy_PushExternalSubsetAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<DtdParserProxy_PushExternalSubsetAsync>d__.<>4__this = this;
			<DtdParserProxy_PushExternalSubsetAsync>d__.systemId = systemId;
			<DtdParserProxy_PushExternalSubsetAsync>d__.publicId = publicId;
			<DtdParserProxy_PushExternalSubsetAsync>d__.<>1__state = -1;
			<DtdParserProxy_PushExternalSubsetAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<DtdParserProxy_PushExternalSubsetAsync>d__497>(ref <DtdParserProxy_PushExternalSubsetAsync>d__);
			return <DtdParserProxy_PushExternalSubsetAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012B3 RID: 4787 RVA: 0x000BD05B File Offset: 0x000BBC5B
		private Task InitStreamInputAsync(Uri baseUri, Stream stream, Encoding encoding)
		{
			return this.InitStreamInputAsync(baseUri, baseUri.ToString(), stream, null, 0, encoding);
		}

		// Token: 0x060012B4 RID: 4788 RVA: 0x000BD070 File Offset: 0x000BBC70
		private Task InitStreamInputAsync(Uri baseUri, string baseUriStr, Stream stream, byte[] bytes, int byteCount, Encoding encoding)
		{
			XmlTextReaderImpl.<InitStreamInputAsync>d__499 <InitStreamInputAsync>d__;
			<InitStreamInputAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<InitStreamInputAsync>d__.<>4__this = this;
			<InitStreamInputAsync>d__.baseUri = baseUri;
			<InitStreamInputAsync>d__.baseUriStr = baseUriStr;
			<InitStreamInputAsync>d__.stream = stream;
			<InitStreamInputAsync>d__.bytes = bytes;
			<InitStreamInputAsync>d__.byteCount = byteCount;
			<InitStreamInputAsync>d__.encoding = encoding;
			<InitStreamInputAsync>d__.<>1__state = -1;
			<InitStreamInputAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<InitStreamInputAsync>d__499>(ref <InitStreamInputAsync>d__);
			return <InitStreamInputAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012B5 RID: 4789 RVA: 0x000BD0E6 File Offset: 0x000BBCE6
		private Task InitTextReaderInputAsync(string baseUriStr, TextReader input)
		{
			return this.InitTextReaderInputAsync(baseUriStr, null, input);
		}

		// Token: 0x060012B6 RID: 4790 RVA: 0x000BD0F4 File Offset: 0x000BBCF4
		private Task InitTextReaderInputAsync(string baseUriStr, Uri baseUri, TextReader input)
		{
			this._ps.textReader = input;
			this._ps.baseUriStr = baseUriStr;
			this._ps.baseUri = baseUri;
			if (this._ps.chars == null)
			{
				int num;
				if (this._laterInitParam != null && this._laterInitParam.useAsync)
				{
					num = 65536;
				}
				else
				{
					num = 4096;
				}
				this._ps.chars = new char[num + 1];
			}
			this._ps.encoding = Encoding.Unicode;
			this._ps.eolNormalized = !this._normalize;
			this._ps.appendMode = true;
			return this.ReadDataAsync();
		}

		// Token: 0x060012B7 RID: 4791 RVA: 0x000BD1A0 File Offset: 0x000BBDA0
		private Task ProcessDtdFromParserContextAsync(XmlParserContext context)
		{
			switch (this._dtdProcessing)
			{
			case DtdProcessing.Prohibit:
				this.ThrowWithoutLineInfo(SR.Xml_DtdIsProhibitedEx);
				break;
			case DtdProcessing.Parse:
				return this.ParseDtdFromParserContextAsync();
			}
			return Task.CompletedTask;
		}

		// Token: 0x060012B8 RID: 4792 RVA: 0x000BD1E4 File Offset: 0x000BBDE4
		private Task SwitchEncodingAsync(Encoding newEncoding)
		{
			if ((newEncoding.WebName != this._ps.encoding.WebName || this._ps.decoder is SafeAsciiDecoder) && !this._afterResetState)
			{
				this.UnDecodeChars();
				this._ps.appendMode = false;
				this.SetupEncoding(newEncoding);
				return this.ReadDataAsync();
			}
			return Task.CompletedTask;
		}

		// Token: 0x060012B9 RID: 4793 RVA: 0x000BD24D File Offset: 0x000BBE4D
		private Task SwitchEncodingToUTF8Async()
		{
			return this.SwitchEncodingAsync(new UTF8Encoding(true, true));
		}

		// Token: 0x060012BA RID: 4794 RVA: 0x000BD25C File Offset: 0x000BBE5C
		private Task<int> ReadDataAsync()
		{
			XmlTextReaderImpl.<ReadDataAsync>d__505 <ReadDataAsync>d__;
			<ReadDataAsync>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ReadDataAsync>d__.<>4__this = this;
			<ReadDataAsync>d__.<>1__state = -1;
			<ReadDataAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<ReadDataAsync>d__505>(ref <ReadDataAsync>d__);
			return <ReadDataAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012BB RID: 4795 RVA: 0x000BD2A0 File Offset: 0x000BBEA0
		private Task<bool> ParseXmlDeclarationAsync(bool isTextDecl)
		{
			XmlTextReaderImpl.<ParseXmlDeclarationAsync>d__506 <ParseXmlDeclarationAsync>d__;
			<ParseXmlDeclarationAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<ParseXmlDeclarationAsync>d__.<>4__this = this;
			<ParseXmlDeclarationAsync>d__.isTextDecl = isTextDecl;
			<ParseXmlDeclarationAsync>d__.<>1__state = -1;
			<ParseXmlDeclarationAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<ParseXmlDeclarationAsync>d__506>(ref <ParseXmlDeclarationAsync>d__);
			return <ParseXmlDeclarationAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012BC RID: 4796 RVA: 0x000BD2EC File Offset: 0x000BBEEC
		private Task<bool> ParseDocumentContentAsync()
		{
			bool needMoreChars;
			int num;
			char[] chars;
			char c;
			for (;;)
			{
				needMoreChars = false;
				num = this._ps.charPos;
				chars = this._ps.chars;
				if (chars[num] != '<')
				{
					goto IL_29D;
				}
				needMoreChars = true;
				if (this._ps.charsUsed - num < 4)
				{
					break;
				}
				num++;
				c = chars[num];
				if (c != '!')
				{
					if (c != '/')
					{
						goto Block_3;
					}
					this.Throw(num + 1, SR.Xml_UnexpectedEndTag);
				}
				else
				{
					num++;
					if (this._ps.charsUsed - num < 2)
					{
						goto Block_6;
					}
					if (chars[num] == '-')
					{
						if (chars[num + 1] == '-')
						{
							goto Block_8;
						}
						this.ThrowUnexpectedToken(num + 1, "-");
					}
					else if (chars[num] == '[')
					{
						if (this._fragmentType != XmlNodeType.Document)
						{
							num++;
							if (this._ps.charsUsed - num < 6)
							{
								goto Block_12;
							}
							if (XmlConvert.StrEqual(chars, num, 6, "CDATA["))
							{
								goto Block_13;
							}
							this.ThrowUnexpectedToken(num, "CDATA[");
						}
						else
						{
							this.Throw(this._ps.charPos, SR.Xml_InvalidRootData);
						}
					}
					else
					{
						if (this._fragmentType == XmlNodeType.Document || this._fragmentType == XmlNodeType.None)
						{
							goto IL_1C5;
						}
						if (this.ParseUnexpectedToken(num) == "DOCTYPE")
						{
							this.Throw(SR.Xml_BadDTDLocation);
						}
						else
						{
							this.ThrowUnexpectedToken(num, "<!--", "<[CDATA[");
						}
					}
				}
			}
			return this.ParseDocumentContentAsync_ReadData(needMoreChars);
			Block_3:
			if (c == '?')
			{
				this._ps.charPos = num + 1;
				return this.ParsePIAsync().ContinueBoolTaskFuncWhenFalseAsync((XmlTextReaderImpl thisRef) => thisRef.ParseDocumentContentAsync(), this);
			}
			if (this._rootElementParsed)
			{
				if (this._fragmentType == XmlNodeType.Document)
				{
					this.Throw(num, SR.Xml_MultipleRoots);
				}
				if (this._fragmentType == XmlNodeType.None)
				{
					this._fragmentType = XmlNodeType.Element;
				}
			}
			this._ps.charPos = num;
			this._rootElementParsed = true;
			return this.ParseElementAsync().ReturnTrueTaskWhenFinishAsync();
			Block_6:
			return this.ParseDocumentContentAsync_ReadData(needMoreChars);
			Block_8:
			this._ps.charPos = num + 2;
			return this.ParseCommentAsync().ContinueBoolTaskFuncWhenFalseAsync((XmlTextReaderImpl thisRef) => thisRef.ParseDocumentContentAsync(), this);
			Block_12:
			return this.ParseDocumentContentAsync_ReadData(needMoreChars);
			Block_13:
			this._ps.charPos = num + 6;
			return this.ParseCDataAsync().CallBoolTaskFuncWhenFinishAsync((XmlTextReaderImpl thisRef) => thisRef.ParseDocumentContentAsync_CData(), this);
			IL_1C5:
			this._fragmentType = XmlNodeType.Document;
			this._ps.charPos = num;
			return this.ParseDoctypeDeclAsync().ContinueBoolTaskFuncWhenFalseAsync((XmlTextReaderImpl thisRef) => thisRef.ParseDocumentContentAsync(), this);
			IL_29D:
			if (chars[num] == '&')
			{
				return this.ParseDocumentContentAsync_ParseEntity();
			}
			if (num == this._ps.charsUsed || (this._v1Compat && chars[num] == '\0'))
			{
				return this.ParseDocumentContentAsync_ReadData(needMoreChars);
			}
			if (this._fragmentType == XmlNodeType.Document)
			{
				return this.ParseRootLevelWhitespaceAsync().ContinueBoolTaskFuncWhenFalseAsync((XmlTextReaderImpl thisRef) => thisRef.ParseDocumentContentAsync(), this);
			}
			return this.ParseDocumentContentAsync_WhiteSpace();
		}

		// Token: 0x060012BD RID: 4797 RVA: 0x000BD603 File Offset: 0x000BC203
		private Task<bool> ParseDocumentContentAsync_CData()
		{
			if (this._fragmentType == XmlNodeType.None)
			{
				this._fragmentType = XmlNodeType.Element;
			}
			return AsyncHelper.DoneTaskTrue;
		}

		// Token: 0x060012BE RID: 4798 RVA: 0x000BD61C File Offset: 0x000BC21C
		private Task<bool> ParseDocumentContentAsync_ParseEntity()
		{
			XmlTextReaderImpl.<ParseDocumentContentAsync_ParseEntity>d__509 <ParseDocumentContentAsync_ParseEntity>d__;
			<ParseDocumentContentAsync_ParseEntity>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<ParseDocumentContentAsync_ParseEntity>d__.<>4__this = this;
			<ParseDocumentContentAsync_ParseEntity>d__.<>1__state = -1;
			<ParseDocumentContentAsync_ParseEntity>d__.<>t__builder.Start<XmlTextReaderImpl.<ParseDocumentContentAsync_ParseEntity>d__509>(ref <ParseDocumentContentAsync_ParseEntity>d__);
			return <ParseDocumentContentAsync_ParseEntity>d__.<>t__builder.Task;
		}

		// Token: 0x060012BF RID: 4799 RVA: 0x000BD660 File Offset: 0x000BC260
		private Task<bool> ParseDocumentContentAsync_WhiteSpace()
		{
			Task<bool> task = this.ParseTextAsync();
			if (!task.IsSuccess())
			{
				return this._ParseDocumentContentAsync_WhiteSpace(task);
			}
			if (task.Result)
			{
				if (this._fragmentType == XmlNodeType.None && this._curNode.type == XmlNodeType.Text)
				{
					this._fragmentType = XmlNodeType.Element;
				}
				return AsyncHelper.DoneTaskTrue;
			}
			return this.ParseDocumentContentAsync();
		}

		// Token: 0x060012C0 RID: 4800 RVA: 0x000BD6B8 File Offset: 0x000BC2B8
		private Task<bool> _ParseDocumentContentAsync_WhiteSpace(Task<bool> task)
		{
			XmlTextReaderImpl.<_ParseDocumentContentAsync_WhiteSpace>d__511 <_ParseDocumentContentAsync_WhiteSpace>d__;
			<_ParseDocumentContentAsync_WhiteSpace>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<_ParseDocumentContentAsync_WhiteSpace>d__.<>4__this = this;
			<_ParseDocumentContentAsync_WhiteSpace>d__.task = task;
			<_ParseDocumentContentAsync_WhiteSpace>d__.<>1__state = -1;
			<_ParseDocumentContentAsync_WhiteSpace>d__.<>t__builder.Start<XmlTextReaderImpl.<_ParseDocumentContentAsync_WhiteSpace>d__511>(ref <_ParseDocumentContentAsync_WhiteSpace>d__);
			return <_ParseDocumentContentAsync_WhiteSpace>d__.<>t__builder.Task;
		}

		// Token: 0x060012C1 RID: 4801 RVA: 0x000BD704 File Offset: 0x000BC304
		private Task<bool> ParseDocumentContentAsync_ReadData(bool needMoreChars)
		{
			XmlTextReaderImpl.<ParseDocumentContentAsync_ReadData>d__512 <ParseDocumentContentAsync_ReadData>d__;
			<ParseDocumentContentAsync_ReadData>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<ParseDocumentContentAsync_ReadData>d__.<>4__this = this;
			<ParseDocumentContentAsync_ReadData>d__.needMoreChars = needMoreChars;
			<ParseDocumentContentAsync_ReadData>d__.<>1__state = -1;
			<ParseDocumentContentAsync_ReadData>d__.<>t__builder.Start<XmlTextReaderImpl.<ParseDocumentContentAsync_ReadData>d__512>(ref <ParseDocumentContentAsync_ReadData>d__);
			return <ParseDocumentContentAsync_ReadData>d__.<>t__builder.Task;
		}

		// Token: 0x060012C2 RID: 4802 RVA: 0x000BD750 File Offset: 0x000BC350
		private Task<bool> ParseElementContentAsync()
		{
			int num;
			char c2;
			for (;;)
			{
				num = this._ps.charPos;
				char[] chars = this._ps.chars;
				char c = chars[num];
				if (c == '&')
				{
					goto IL_1D9;
				}
				if (c != '<')
				{
					goto IL_205;
				}
				c2 = chars[num + 1];
				if (c2 != '!')
				{
					break;
				}
				num += 2;
				if (this._ps.charsUsed - num < 2)
				{
					goto Block_6;
				}
				if (chars[num] == '-')
				{
					if (chars[num + 1] == '-')
					{
						goto Block_8;
					}
					this.ThrowUnexpectedToken(num + 1, "-");
				}
				else if (chars[num] == '[')
				{
					num++;
					if (this._ps.charsUsed - num < 6)
					{
						goto Block_11;
					}
					if (XmlConvert.StrEqual(chars, num, 6, "CDATA["))
					{
						goto Block_12;
					}
					this.ThrowUnexpectedToken(num, "CDATA[");
				}
				else if (this.ParseUnexpectedToken(num) == "DOCTYPE")
				{
					this.Throw(SR.Xml_BadDTDLocation);
				}
				else
				{
					this.ThrowUnexpectedToken(num, "<!--", "<[CDATA[");
				}
			}
			if (c2 == '/')
			{
				this._ps.charPos = num + 2;
				return this.ParseEndElementAsync().ReturnTrueTaskWhenFinishAsync();
			}
			if (c2 == '?')
			{
				this._ps.charPos = num + 2;
				return this.ParsePIAsync().ContinueBoolTaskFuncWhenFalseAsync((XmlTextReaderImpl thisRef) => thisRef.ParseElementContentAsync(), this);
			}
			if (num + 1 == this._ps.charsUsed)
			{
				return this.ParseElementContent_ReadData();
			}
			this._ps.charPos = num + 1;
			return this.ParseElementAsync().ReturnTrueTaskWhenFinishAsync();
			Block_6:
			return this.ParseElementContent_ReadData();
			Block_8:
			this._ps.charPos = num + 2;
			return this.ParseCommentAsync().ContinueBoolTaskFuncWhenFalseAsync((XmlTextReaderImpl thisRef) => thisRef.ParseElementContentAsync(), this);
			Block_11:
			return this.ParseElementContent_ReadData();
			Block_12:
			this._ps.charPos = num + 6;
			return this.ParseCDataAsync().ReturnTrueTaskWhenFinishAsync();
			IL_1D9:
			return this.ParseTextAsync().ContinueBoolTaskFuncWhenFalseAsync((XmlTextReaderImpl thisRef) => thisRef.ParseElementContentAsync(), this);
			IL_205:
			if (num == this._ps.charsUsed)
			{
				return this.ParseElementContent_ReadData();
			}
			return this.ParseTextAsync().ContinueBoolTaskFuncWhenFalseAsync((XmlTextReaderImpl thisRef) => thisRef.ParseElementContentAsync(), this);
		}

		// Token: 0x060012C3 RID: 4803 RVA: 0x000BD9A4 File Offset: 0x000BC5A4
		private Task<bool> ParseElementContent_ReadData()
		{
			XmlTextReaderImpl.<ParseElementContent_ReadData>d__514 <ParseElementContent_ReadData>d__;
			<ParseElementContent_ReadData>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<ParseElementContent_ReadData>d__.<>4__this = this;
			<ParseElementContent_ReadData>d__.<>1__state = -1;
			<ParseElementContent_ReadData>d__.<>t__builder.Start<XmlTextReaderImpl.<ParseElementContent_ReadData>d__514>(ref <ParseElementContent_ReadData>d__);
			return <ParseElementContent_ReadData>d__.<>t__builder.Task;
		}

		// Token: 0x060012C4 RID: 4804 RVA: 0x000BD9E8 File Offset: 0x000BC5E8
		private Task ParseElementAsync()
		{
			int num = this._ps.charPos;
			char[] chars = this._ps.chars;
			int num2 = -1;
			this._curNode.SetLineInfo(this._ps.LineNo, this._ps.LinePos);
			while (this._xmlCharType.IsStartNCNameSingleChar(chars[num]))
			{
				num++;
				for (;;)
				{
					if (this._xmlCharType.IsNCNameSingleChar(chars[num]))
					{
						num++;
					}
					else
					{
						if (chars[num] != ':')
						{
							goto IL_9C;
						}
						if (num2 == -1)
						{
							break;
						}
						if (this._supportNamespaces)
						{
							goto Block_5;
						}
						num++;
					}
				}
				num2 = num;
				num++;
				continue;
				Block_5:
				this.Throw(num, SR.Xml_BadNameChar, XmlException.BuildCharExceptionArgs(':', '\0'));
				break;
				IL_9C:
				if (num + 1 >= this._ps.charsUsed)
				{
					break;
				}
				return this.ParseElementAsync_SetElement(num2, num);
			}
			Task<ValueTuple<int, int>> task = this.ParseQNameAsync();
			return this.ParseElementAsync_ContinueWithSetElement(task);
		}

		// Token: 0x060012C5 RID: 4805 RVA: 0x000BDAB8 File Offset: 0x000BC6B8
		private Task ParseElementAsync_ContinueWithSetElement(Task<ValueTuple<int, int>> task)
		{
			if (task.IsSuccess())
			{
				ValueTuple<int, int> result = task.Result;
				int item = result.Item1;
				int item2 = result.Item2;
				return this.ParseElementAsync_SetElement(item, item2);
			}
			return this._ParseElementAsync_ContinueWithSetElement(task);
		}

		// Token: 0x060012C6 RID: 4806 RVA: 0x000BDAF4 File Offset: 0x000BC6F4
		private Task _ParseElementAsync_ContinueWithSetElement(Task<ValueTuple<int, int>> task)
		{
			XmlTextReaderImpl.<_ParseElementAsync_ContinueWithSetElement>d__517 <_ParseElementAsync_ContinueWithSetElement>d__;
			<_ParseElementAsync_ContinueWithSetElement>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<_ParseElementAsync_ContinueWithSetElement>d__.<>4__this = this;
			<_ParseElementAsync_ContinueWithSetElement>d__.task = task;
			<_ParseElementAsync_ContinueWithSetElement>d__.<>1__state = -1;
			<_ParseElementAsync_ContinueWithSetElement>d__.<>t__builder.Start<XmlTextReaderImpl.<_ParseElementAsync_ContinueWithSetElement>d__517>(ref <_ParseElementAsync_ContinueWithSetElement>d__);
			return <_ParseElementAsync_ContinueWithSetElement>d__.<>t__builder.Task;
		}

		// Token: 0x060012C7 RID: 4807 RVA: 0x000BDB40 File Offset: 0x000BC740
		private Task ParseElementAsync_SetElement(int colonPos, int pos)
		{
			char[] chars = this._ps.chars;
			this._namespaceManager.PushScope();
			if (colonPos == -1 || !this._supportNamespaces)
			{
				this._curNode.SetNamedNode(XmlNodeType.Element, this._nameTable.Add(chars, this._ps.charPos, pos - this._ps.charPos));
			}
			else
			{
				int charPos = this._ps.charPos;
				int num = colonPos - charPos;
				if (num == this._lastPrefix.Length && XmlConvert.StrEqual(chars, charPos, num, this._lastPrefix))
				{
					this._curNode.SetNamedNode(XmlNodeType.Element, this._nameTable.Add(chars, colonPos + 1, pos - colonPos - 1), this._lastPrefix, null);
				}
				else
				{
					this._curNode.SetNamedNode(XmlNodeType.Element, this._nameTable.Add(chars, colonPos + 1, pos - colonPos - 1), this._nameTable.Add(chars, this._ps.charPos, num), null);
					this._lastPrefix = this._curNode.prefix;
				}
			}
			char ch = chars[pos];
			bool flag = this._xmlCharType.IsWhiteSpace(ch);
			this._ps.charPos = pos;
			if (flag)
			{
				return this.ParseAttributesAsync();
			}
			return this.ParseElementAsync_NoAttributes();
		}

		// Token: 0x060012C8 RID: 4808 RVA: 0x000BDC78 File Offset: 0x000BC878
		private Task ParseElementAsync_NoAttributes()
		{
			int charPos = this._ps.charPos;
			char[] chars = this._ps.chars;
			char c = chars[charPos];
			if (c == '>')
			{
				this._ps.charPos = charPos + 1;
				this._parsingFunction = XmlTextReaderImpl.ParsingFunction.MoveToElementContent;
			}
			else if (c == '/')
			{
				if (charPos + 1 == this._ps.charsUsed)
				{
					this._ps.charPos = charPos;
					return this.ParseElementAsync_ReadData(charPos);
				}
				if (chars[charPos + 1] == '>')
				{
					this._curNode.IsEmptyElement = true;
					this._nextParsingFunction = this._parsingFunction;
					this._parsingFunction = XmlTextReaderImpl.ParsingFunction.PopEmptyElementContext;
					this._ps.charPos = charPos + 2;
				}
				else
				{
					this.ThrowUnexpectedToken(charPos, ">");
				}
			}
			else
			{
				this.Throw(charPos, SR.Xml_BadNameChar, XmlException.BuildCharExceptionArgs(chars, this._ps.charsUsed, charPos));
			}
			if (this._addDefaultAttributesAndNormalize)
			{
				this.AddDefaultAttributesAndNormalize();
			}
			this.ElementNamespaceLookup();
			return Task.CompletedTask;
		}

		// Token: 0x060012C9 RID: 4809 RVA: 0x000BDD68 File Offset: 0x000BC968
		private Task ParseElementAsync_ReadData(int pos)
		{
			XmlTextReaderImpl.<ParseElementAsync_ReadData>d__520 <ParseElementAsync_ReadData>d__;
			<ParseElementAsync_ReadData>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ParseElementAsync_ReadData>d__.<>4__this = this;
			<ParseElementAsync_ReadData>d__.pos = pos;
			<ParseElementAsync_ReadData>d__.<>1__state = -1;
			<ParseElementAsync_ReadData>d__.<>t__builder.Start<XmlTextReaderImpl.<ParseElementAsync_ReadData>d__520>(ref <ParseElementAsync_ReadData>d__);
			return <ParseElementAsync_ReadData>d__.<>t__builder.Task;
		}

		// Token: 0x060012CA RID: 4810 RVA: 0x000BDDB4 File Offset: 0x000BC9B4
		private Task ParseEndElementAsync()
		{
			XmlTextReaderImpl.NodeData nodeData = this._nodes[this._index - 1];
			int length = nodeData.prefix.Length;
			int length2 = nodeData.localName.Length;
			if (this._ps.charsUsed - this._ps.charPos < length + length2 + 1)
			{
				return this._ParseEndElmentAsync();
			}
			return this.ParseEndElementAsync_CheckNameAndParse();
		}

		// Token: 0x060012CB RID: 4811 RVA: 0x000BDE14 File Offset: 0x000BCA14
		private Task _ParseEndElmentAsync()
		{
			XmlTextReaderImpl.<_ParseEndElmentAsync>d__522 <_ParseEndElmentAsync>d__;
			<_ParseEndElmentAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<_ParseEndElmentAsync>d__.<>4__this = this;
			<_ParseEndElmentAsync>d__.<>1__state = -1;
			<_ParseEndElmentAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<_ParseEndElmentAsync>d__522>(ref <_ParseEndElmentAsync>d__);
			return <_ParseEndElmentAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012CC RID: 4812 RVA: 0x000BDE58 File Offset: 0x000BCA58
		private Task ParseEndElmentAsync_PrepareData()
		{
			XmlTextReaderImpl.<ParseEndElmentAsync_PrepareData>d__523 <ParseEndElmentAsync_PrepareData>d__;
			<ParseEndElmentAsync_PrepareData>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ParseEndElmentAsync_PrepareData>d__.<>4__this = this;
			<ParseEndElmentAsync_PrepareData>d__.<>1__state = -1;
			<ParseEndElmentAsync_PrepareData>d__.<>t__builder.Start<XmlTextReaderImpl.<ParseEndElmentAsync_PrepareData>d__523>(ref <ParseEndElmentAsync_PrepareData>d__);
			return <ParseEndElmentAsync_PrepareData>d__.<>t__builder.Task;
		}

		// Token: 0x060012CD RID: 4813 RVA: 0x000BDE9C File Offset: 0x000BCA9C
		private Task ParseEndElementAsync_CheckNameAndParse()
		{
			XmlTextReaderImpl.NodeData nodeData = this._nodes[this._index - 1];
			int length = nodeData.prefix.Length;
			int length2 = nodeData.localName.Length;
			char[] chars = this._ps.chars;
			int nameLen;
			if (nodeData.prefix.Length == 0)
			{
				if (!XmlConvert.StrEqual(chars, this._ps.charPos, length2, nodeData.localName))
				{
					return this.ThrowTagMismatchAsync(nodeData);
				}
				nameLen = length2;
			}
			else
			{
				int num = this._ps.charPos + length;
				if (!XmlConvert.StrEqual(chars, this._ps.charPos, length, nodeData.prefix) || chars[num] != ':' || !XmlConvert.StrEqual(chars, num + 1, length2, nodeData.localName))
				{
					return this.ThrowTagMismatchAsync(nodeData);
				}
				nameLen = length2 + length + 1;
			}
			LineInfo endTagLineInfo = new LineInfo(this._ps.lineNo, this._ps.LinePos);
			return this.ParseEndElementAsync_Finish(nameLen, nodeData, endTagLineInfo);
		}

		// Token: 0x060012CE RID: 4814 RVA: 0x000BDF90 File Offset: 0x000BCB90
		private Task ParseEndElementAsync_Finish(int nameLen, XmlTextReaderImpl.NodeData startTagNode, LineInfo endTagLineInfo)
		{
			Task task = this.ParseEndElementAsync_CheckEndTag(nameLen, startTagNode, endTagLineInfo);
			while (task.IsSuccess())
			{
				switch (this._parseEndElement_NextFunc)
				{
				case XmlTextReaderImpl.ParseEndElementParseFunction.CheckEndTag:
					task = this.ParseEndElementAsync_CheckEndTag(nameLen, startTagNode, endTagLineInfo);
					break;
				case XmlTextReaderImpl.ParseEndElementParseFunction.ReadData:
					task = this.ParseEndElementAsync_ReadData();
					break;
				case XmlTextReaderImpl.ParseEndElementParseFunction.Done:
					return task;
				}
			}
			return this.ParseEndElementAsync_Finish(task, nameLen, startTagNode, endTagLineInfo);
		}

		// Token: 0x060012CF RID: 4815 RVA: 0x000BDFEC File Offset: 0x000BCBEC
		private Task ParseEndElementAsync_Finish(Task task, int nameLen, XmlTextReaderImpl.NodeData startTagNode, LineInfo endTagLineInfo)
		{
			XmlTextReaderImpl.<ParseEndElementAsync_Finish>d__528 <ParseEndElementAsync_Finish>d__;
			<ParseEndElementAsync_Finish>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ParseEndElementAsync_Finish>d__.<>4__this = this;
			<ParseEndElementAsync_Finish>d__.task = task;
			<ParseEndElementAsync_Finish>d__.nameLen = nameLen;
			<ParseEndElementAsync_Finish>d__.startTagNode = startTagNode;
			<ParseEndElementAsync_Finish>d__.endTagLineInfo = endTagLineInfo;
			<ParseEndElementAsync_Finish>d__.<>1__state = -1;
			<ParseEndElementAsync_Finish>d__.<>t__builder.Start<XmlTextReaderImpl.<ParseEndElementAsync_Finish>d__528>(ref <ParseEndElementAsync_Finish>d__);
			return <ParseEndElementAsync_Finish>d__.<>t__builder.Task;
		}

		// Token: 0x060012D0 RID: 4816 RVA: 0x000BE050 File Offset: 0x000BCC50
		private Task ParseEndElementAsync_CheckEndTag(int nameLen, XmlTextReaderImpl.NodeData startTagNode, LineInfo endTagLineInfo)
		{
			int num;
			for (;;)
			{
				num = this._ps.charPos + nameLen;
				char[] chars = this._ps.chars;
				if (num == this._ps.charsUsed)
				{
					break;
				}
				bool flag = false;
				if (this._xmlCharType.IsNCNameSingleChar(chars[num]) || chars[num] == ':')
				{
					flag = true;
				}
				if (flag)
				{
					goto Block_2;
				}
				if (chars[num] != '>')
				{
					char c;
					while (this._xmlCharType.IsWhiteSpace(c = chars[num]))
					{
						num++;
						if (c != '\n')
						{
							if (c == '\r')
							{
								if (chars[num] == '\n')
								{
									num++;
								}
								else if (num == this._ps.charsUsed && !this._ps.isEof)
								{
									continue;
								}
								this.OnNewLine(num);
							}
						}
						else
						{
							this.OnNewLine(num);
						}
					}
				}
				if (chars[num] == '>')
				{
					goto IL_F1;
				}
				if (num == this._ps.charsUsed)
				{
					goto Block_9;
				}
				this.ThrowUnexpectedToken(num, ">");
			}
			this._parseEndElement_NextFunc = XmlTextReaderImpl.ParseEndElementParseFunction.ReadData;
			return Task.CompletedTask;
			Block_2:
			return this.ThrowTagMismatchAsync(startTagNode);
			Block_9:
			this._parseEndElement_NextFunc = XmlTextReaderImpl.ParseEndElementParseFunction.ReadData;
			return Task.CompletedTask;
			IL_F1:
			this._index--;
			this._curNode = this._nodes[this._index];
			startTagNode.lineInfo = endTagLineInfo;
			startTagNode.type = XmlNodeType.EndElement;
			this._ps.charPos = num + 1;
			this._nextParsingFunction = ((this._index > 0) ? this._parsingFunction : XmlTextReaderImpl.ParsingFunction.DocumentContent);
			this._parsingFunction = XmlTextReaderImpl.ParsingFunction.PopElementContext;
			this._parseEndElement_NextFunc = XmlTextReaderImpl.ParseEndElementParseFunction.Done;
			return Task.CompletedTask;
		}

		// Token: 0x060012D1 RID: 4817 RVA: 0x000BE1B8 File Offset: 0x000BCDB8
		private Task ParseEndElementAsync_ReadData()
		{
			XmlTextReaderImpl.<ParseEndElementAsync_ReadData>d__530 <ParseEndElementAsync_ReadData>d__;
			<ParseEndElementAsync_ReadData>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ParseEndElementAsync_ReadData>d__.<>4__this = this;
			<ParseEndElementAsync_ReadData>d__.<>1__state = -1;
			<ParseEndElementAsync_ReadData>d__.<>t__builder.Start<XmlTextReaderImpl.<ParseEndElementAsync_ReadData>d__530>(ref <ParseEndElementAsync_ReadData>d__);
			return <ParseEndElementAsync_ReadData>d__.<>t__builder.Task;
		}

		// Token: 0x060012D2 RID: 4818 RVA: 0x000BE1FC File Offset: 0x000BCDFC
		private Task ThrowTagMismatchAsync(XmlTextReaderImpl.NodeData startTag)
		{
			XmlTextReaderImpl.<ThrowTagMismatchAsync>d__531 <ThrowTagMismatchAsync>d__;
			<ThrowTagMismatchAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ThrowTagMismatchAsync>d__.<>4__this = this;
			<ThrowTagMismatchAsync>d__.startTag = startTag;
			<ThrowTagMismatchAsync>d__.<>1__state = -1;
			<ThrowTagMismatchAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<ThrowTagMismatchAsync>d__531>(ref <ThrowTagMismatchAsync>d__);
			return <ThrowTagMismatchAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012D3 RID: 4819 RVA: 0x000BE248 File Offset: 0x000BCE48
		private Task ParseAttributesAsync()
		{
			XmlTextReaderImpl.<ParseAttributesAsync>d__532 <ParseAttributesAsync>d__;
			<ParseAttributesAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ParseAttributesAsync>d__.<>4__this = this;
			<ParseAttributesAsync>d__.<>1__state = -1;
			<ParseAttributesAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<ParseAttributesAsync>d__532>(ref <ParseAttributesAsync>d__);
			return <ParseAttributesAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012D4 RID: 4820 RVA: 0x000BE28C File Offset: 0x000BCE8C
		private Task ParseAttributeValueSlowAsync(int curPos, char quoteChar, XmlTextReaderImpl.NodeData attr)
		{
			XmlTextReaderImpl.<ParseAttributeValueSlowAsync>d__533 <ParseAttributeValueSlowAsync>d__;
			<ParseAttributeValueSlowAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ParseAttributeValueSlowAsync>d__.<>4__this = this;
			<ParseAttributeValueSlowAsync>d__.curPos = curPos;
			<ParseAttributeValueSlowAsync>d__.quoteChar = quoteChar;
			<ParseAttributeValueSlowAsync>d__.attr = attr;
			<ParseAttributeValueSlowAsync>d__.<>1__state = -1;
			<ParseAttributeValueSlowAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<ParseAttributeValueSlowAsync>d__533>(ref <ParseAttributeValueSlowAsync>d__);
			return <ParseAttributeValueSlowAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012D5 RID: 4821 RVA: 0x000BE2E8 File Offset: 0x000BCEE8
		private Task<bool> ParseTextAsync()
		{
			int num = 0;
			if (this._parsingMode != XmlTextReaderImpl.ParsingMode.Full)
			{
				return this._ParseTextAsync(null);
			}
			this._curNode.SetLineInfo(this._ps.LineNo, this._ps.LinePos);
			ValueTask<ValueTuple<int, int, int, bool>> valueTask = this.ParseTextAsync(num).Preserve();
			if (!valueTask.IsCompletedSuccessfully)
			{
				return this._ParseTextAsync(valueTask.AsTask());
			}
			ValueTuple<int, int, int, bool> result = valueTask.Result;
			int item = result.Item1;
			int item2 = result.Item2;
			num = result.Item3;
			bool item3 = result.Item4;
			if (!item3)
			{
				return this._ParseTextAsync(valueTask.AsTask());
			}
			if (item2 - item == 0)
			{
				return this.ParseTextAsync_IgnoreNode();
			}
			XmlNodeType textNodeType = this.GetTextNodeType(num);
			if (textNodeType == XmlNodeType.None)
			{
				return this.ParseTextAsync_IgnoreNode();
			}
			this._curNode.SetValueNode(textNodeType, this._ps.chars, item, item2 - item);
			return AsyncHelper.DoneTaskTrue;
		}

		// Token: 0x060012D6 RID: 4822 RVA: 0x000BE3D0 File Offset: 0x000BCFD0
		private Task<bool> _ParseTextAsync(Task<ValueTuple<int, int, int, bool>> parseTask)
		{
			XmlTextReaderImpl.<_ParseTextAsync>d__535 <_ParseTextAsync>d__;
			<_ParseTextAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<_ParseTextAsync>d__.<>4__this = this;
			<_ParseTextAsync>d__.parseTask = parseTask;
			<_ParseTextAsync>d__.<>1__state = -1;
			<_ParseTextAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<_ParseTextAsync>d__535>(ref <_ParseTextAsync>d__);
			return <_ParseTextAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012D7 RID: 4823 RVA: 0x000BE41C File Offset: 0x000BD01C
		private Task<bool> ParseTextAsync_IgnoreNode()
		{
			if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.ReportEndEntity)
			{
				this.SetupEndEntityNodeInContent();
				this._parsingFunction = this._nextParsingFunction;
				return AsyncHelper.DoneTaskTrue;
			}
			if (this._parsingFunction == XmlTextReaderImpl.ParsingFunction.EntityReference)
			{
				this._parsingFunction = this._nextNextParsingFunction;
				return this.ParseEntityReferenceAsync().ReturnTrueTaskWhenFinishAsync();
			}
			return AsyncHelper.DoneTaskFalse;
		}

		// Token: 0x060012D8 RID: 4824 RVA: 0x000BE474 File Offset: 0x000BD074
		private ValueTask<ValueTuple<int, int, int, bool>> ParseTextAsync(int outOrChars)
		{
			Task<ValueTuple<int, int, int, bool>> task = this.ParseTextAsync(outOrChars, this._ps.chars, this._ps.charPos, 0, -1, outOrChars, '\0');
			while (task.IsSuccess())
			{
				outOrChars = this._lastParseTextState.outOrChars;
				char[] chars = this._lastParseTextState.chars;
				int pos = this._lastParseTextState.pos;
				int rcount = this._lastParseTextState.rcount;
				int rpos = this._lastParseTextState.rpos;
				int orChars = this._lastParseTextState.orChars;
				char c = this._lastParseTextState.c;
				switch (this._parseText_NextFunction)
				{
				case XmlTextReaderImpl.ParseTextFunction.ParseText:
					task = this.ParseTextAsync(outOrChars, chars, pos, rcount, rpos, orChars, c);
					break;
				case XmlTextReaderImpl.ParseTextFunction.Entity:
					task = this.ParseTextAsync_ParseEntity(outOrChars, chars, pos, rcount, rpos, orChars, c);
					break;
				case XmlTextReaderImpl.ParseTextFunction.Surrogate:
					task = this.ParseTextAsync_Surrogate(outOrChars, chars, pos, rcount, rpos, orChars, c);
					break;
				case XmlTextReaderImpl.ParseTextFunction.ReadData:
					task = this.ParseTextAsync_ReadData(outOrChars, chars, pos, rcount, rpos, orChars, c);
					break;
				case XmlTextReaderImpl.ParseTextFunction.NoValue:
					return new ValueTask<ValueTuple<int, int, int, bool>>(this.ParseText_NoValue(outOrChars, pos));
				case XmlTextReaderImpl.ParseTextFunction.PartialValue:
					return new ValueTask<ValueTuple<int, int, int, bool>>(this.ParseText_PartialValue(pos, rcount, rpos, orChars, c));
				}
			}
			return new ValueTask<ValueTuple<int, int, int, bool>>(this.ParseTextAsync_AsyncFunc(task));
		}

		// Token: 0x060012D9 RID: 4825 RVA: 0x000BE5B8 File Offset: 0x000BD1B8
		private Task<ValueTuple<int, int, int, bool>> ParseTextAsync_AsyncFunc(Task<ValueTuple<int, int, int, bool>> task)
		{
			XmlTextReaderImpl.<ParseTextAsync_AsyncFunc>d__543 <ParseTextAsync_AsyncFunc>d__;
			<ParseTextAsync_AsyncFunc>d__.<>t__builder = AsyncTaskMethodBuilder<ValueTuple<int, int, int, bool>>.Create();
			<ParseTextAsync_AsyncFunc>d__.<>4__this = this;
			<ParseTextAsync_AsyncFunc>d__.task = task;
			<ParseTextAsync_AsyncFunc>d__.<>1__state = -1;
			<ParseTextAsync_AsyncFunc>d__.<>t__builder.Start<XmlTextReaderImpl.<ParseTextAsync_AsyncFunc>d__543>(ref <ParseTextAsync_AsyncFunc>d__);
			return <ParseTextAsync_AsyncFunc>d__.<>t__builder.Task;
		}

		// Token: 0x060012DA RID: 4826 RVA: 0x000BE604 File Offset: 0x000BD204
		private Task<ValueTuple<int, int, int, bool>> ParseTextAsync(int outOrChars, char[] chars, int pos, int rcount, int rpos, int orChars, char c)
		{
			for (;;)
			{
				if (!this._xmlCharType.IsTextChar(c = chars[pos]))
				{
					if (c <= '&')
					{
						switch (c)
						{
						case '\t':
							pos++;
							continue;
						case '\n':
							pos++;
							this.OnNewLine(pos);
							continue;
						case '\v':
						case '\f':
							goto IL_210;
						case '\r':
							if (chars[pos + 1] == '\n')
							{
								if (!this._ps.eolNormalized && this._parsingMode == XmlTextReaderImpl.ParsingMode.Full)
								{
									if (pos - this._ps.charPos > 0)
									{
										if (rcount == 0)
										{
											rcount = 1;
											rpos = pos;
										}
										else
										{
											this.ShiftBuffer(rpos + rcount, rpos, pos - rpos - rcount);
											rpos = pos - rcount;
											rcount++;
										}
									}
									else
									{
										this._ps.charPos = this._ps.charPos + 1;
									}
								}
								pos += 2;
							}
							else
							{
								if (pos + 1 >= this._ps.charsUsed && !this._ps.isEof)
								{
									goto IL_128;
								}
								if (!this._ps.eolNormalized)
								{
									chars[pos] = '\n';
								}
								pos++;
							}
							this.OnNewLine(pos);
							continue;
						}
						break;
					}
					if (c == '<')
					{
						goto IL_158;
					}
					if (c != ']')
					{
						goto Block_6;
					}
					if (this._ps.charsUsed - pos < 3 && !this._ps.isEof)
					{
						goto Block_15;
					}
					if (chars[pos + 1] == ']' && chars[pos + 2] == '>')
					{
						this.Throw(pos, SR.Xml_CDATAEndInText);
					}
					orChars |= 93;
					pos++;
				}
				else
				{
					orChars |= (int)c;
					pos++;
				}
			}
			if (c == '&')
			{
				this._lastParseTextState = new XmlTextReaderImpl.ParseTextState(outOrChars, chars, pos, rcount, rpos, orChars, c);
				this._parseText_NextFunction = XmlTextReaderImpl.ParseTextFunction.Entity;
				return this._parseText_dummyTask;
			}
			Block_6:
			goto IL_210;
			IL_128:
			this._lastParseTextState = new XmlTextReaderImpl.ParseTextState(outOrChars, chars, pos, rcount, rpos, orChars, c);
			this._parseText_NextFunction = XmlTextReaderImpl.ParseTextFunction.ReadData;
			return this._parseText_dummyTask;
			IL_158:
			this._lastParseTextState = new XmlTextReaderImpl.ParseTextState(outOrChars, chars, pos, rcount, rpos, orChars, c);
			this._parseText_NextFunction = XmlTextReaderImpl.ParseTextFunction.PartialValue;
			return this._parseText_dummyTask;
			Block_15:
			this._lastParseTextState = new XmlTextReaderImpl.ParseTextState(outOrChars, chars, pos, rcount, rpos, orChars, c);
			this._parseText_NextFunction = XmlTextReaderImpl.ParseTextFunction.ReadData;
			return this._parseText_dummyTask;
			IL_210:
			if (pos == this._ps.charsUsed)
			{
				this._lastParseTextState = new XmlTextReaderImpl.ParseTextState(outOrChars, chars, pos, rcount, rpos, orChars, c);
				this._parseText_NextFunction = XmlTextReaderImpl.ParseTextFunction.ReadData;
				return this._parseText_dummyTask;
			}
			this._lastParseTextState = new XmlTextReaderImpl.ParseTextState(outOrChars, chars, pos, rcount, rpos, orChars, c);
			this._parseText_NextFunction = XmlTextReaderImpl.ParseTextFunction.Surrogate;
			return this._parseText_dummyTask;
		}

		// Token: 0x060012DB RID: 4827 RVA: 0x000BE878 File Offset: 0x000BD478
		private Task<ValueTuple<int, int, int, bool>> ParseTextAsync_ParseEntity(int outOrChars, char[] chars, int pos, int rcount, int rpos, int orChars, char c)
		{
			XmlTextReaderImpl.<ParseTextAsync_ParseEntity>d__545 <ParseTextAsync_ParseEntity>d__;
			<ParseTextAsync_ParseEntity>d__.<>t__builder = AsyncTaskMethodBuilder<ValueTuple<int, int, int, bool>>.Create();
			<ParseTextAsync_ParseEntity>d__.<>4__this = this;
			<ParseTextAsync_ParseEntity>d__.outOrChars = outOrChars;
			<ParseTextAsync_ParseEntity>d__.chars = chars;
			<ParseTextAsync_ParseEntity>d__.pos = pos;
			<ParseTextAsync_ParseEntity>d__.rcount = rcount;
			<ParseTextAsync_ParseEntity>d__.rpos = rpos;
			<ParseTextAsync_ParseEntity>d__.orChars = orChars;
			<ParseTextAsync_ParseEntity>d__.c = c;
			<ParseTextAsync_ParseEntity>d__.<>1__state = -1;
			<ParseTextAsync_ParseEntity>d__.<>t__builder.Start<XmlTextReaderImpl.<ParseTextAsync_ParseEntity>d__545>(ref <ParseTextAsync_ParseEntity>d__);
			return <ParseTextAsync_ParseEntity>d__.<>t__builder.Task;
		}

		// Token: 0x060012DC RID: 4828 RVA: 0x000BE8F8 File Offset: 0x000BD4F8
		private Task<ValueTuple<int, int, int, bool>> ParseTextAsync_Surrogate(int outOrChars, char[] chars, int pos, int rcount, int rpos, int orChars, char c)
		{
			XmlTextReaderImpl.<ParseTextAsync_Surrogate>d__546 <ParseTextAsync_Surrogate>d__;
			<ParseTextAsync_Surrogate>d__.<>t__builder = AsyncTaskMethodBuilder<ValueTuple<int, int, int, bool>>.Create();
			<ParseTextAsync_Surrogate>d__.<>4__this = this;
			<ParseTextAsync_Surrogate>d__.outOrChars = outOrChars;
			<ParseTextAsync_Surrogate>d__.chars = chars;
			<ParseTextAsync_Surrogate>d__.pos = pos;
			<ParseTextAsync_Surrogate>d__.rcount = rcount;
			<ParseTextAsync_Surrogate>d__.rpos = rpos;
			<ParseTextAsync_Surrogate>d__.orChars = orChars;
			<ParseTextAsync_Surrogate>d__.c = c;
			<ParseTextAsync_Surrogate>d__.<>1__state = -1;
			<ParseTextAsync_Surrogate>d__.<>t__builder.Start<XmlTextReaderImpl.<ParseTextAsync_Surrogate>d__546>(ref <ParseTextAsync_Surrogate>d__);
			return <ParseTextAsync_Surrogate>d__.<>t__builder.Task;
		}

		// Token: 0x060012DD RID: 4829 RVA: 0x000BE978 File Offset: 0x000BD578
		private Task<ValueTuple<int, int, int, bool>> ParseTextAsync_ReadData(int outOrChars, char[] chars, int pos, int rcount, int rpos, int orChars, char c)
		{
			XmlTextReaderImpl.<ParseTextAsync_ReadData>d__547 <ParseTextAsync_ReadData>d__;
			<ParseTextAsync_ReadData>d__.<>t__builder = AsyncTaskMethodBuilder<ValueTuple<int, int, int, bool>>.Create();
			<ParseTextAsync_ReadData>d__.<>4__this = this;
			<ParseTextAsync_ReadData>d__.outOrChars = outOrChars;
			<ParseTextAsync_ReadData>d__.chars = chars;
			<ParseTextAsync_ReadData>d__.pos = pos;
			<ParseTextAsync_ReadData>d__.rcount = rcount;
			<ParseTextAsync_ReadData>d__.rpos = rpos;
			<ParseTextAsync_ReadData>d__.orChars = orChars;
			<ParseTextAsync_ReadData>d__.c = c;
			<ParseTextAsync_ReadData>d__.<>1__state = -1;
			<ParseTextAsync_ReadData>d__.<>t__builder.Start<XmlTextReaderImpl.<ParseTextAsync_ReadData>d__547>(ref <ParseTextAsync_ReadData>d__);
			return <ParseTextAsync_ReadData>d__.<>t__builder.Task;
		}

		// Token: 0x060012DE RID: 4830 RVA: 0x000BE9F7 File Offset: 0x000BD5F7
		private ValueTuple<int, int, int, bool> ParseText_NoValue(int outOrChars, int pos)
		{
			return new ValueTuple<int, int, int, bool>(pos, pos, outOrChars, true);
		}

		// Token: 0x060012DF RID: 4831 RVA: 0x000BEA04 File Offset: 0x000BD604
		private ValueTuple<int, int, int, bool> ParseText_PartialValue(int pos, int rcount, int rpos, int orChars, char c)
		{
			if (this._parsingMode == XmlTextReaderImpl.ParsingMode.Full && rcount > 0)
			{
				this.ShiftBuffer(rpos + rcount, rpos, pos - rpos - rcount);
			}
			int charPos = this._ps.charPos;
			int item = pos - rcount;
			this._ps.charPos = pos;
			return new ValueTuple<int, int, int, bool>(charPos, item, orChars, c == '<');
		}

		// Token: 0x060012E0 RID: 4832 RVA: 0x000BEA5C File Offset: 0x000BD65C
		private Task FinishPartialValueAsync()
		{
			XmlTextReaderImpl.<FinishPartialValueAsync>d__550 <FinishPartialValueAsync>d__;
			<FinishPartialValueAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<FinishPartialValueAsync>d__.<>4__this = this;
			<FinishPartialValueAsync>d__.<>1__state = -1;
			<FinishPartialValueAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<FinishPartialValueAsync>d__550>(ref <FinishPartialValueAsync>d__);
			return <FinishPartialValueAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012E1 RID: 4833 RVA: 0x000BEAA0 File Offset: 0x000BD6A0
		private Task FinishOtherValueIteratorAsync()
		{
			XmlTextReaderImpl.<FinishOtherValueIteratorAsync>d__551 <FinishOtherValueIteratorAsync>d__;
			<FinishOtherValueIteratorAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<FinishOtherValueIteratorAsync>d__.<>4__this = this;
			<FinishOtherValueIteratorAsync>d__.<>1__state = -1;
			<FinishOtherValueIteratorAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<FinishOtherValueIteratorAsync>d__551>(ref <FinishOtherValueIteratorAsync>d__);
			return <FinishOtherValueIteratorAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012E2 RID: 4834 RVA: 0x000BEAE4 File Offset: 0x000BD6E4
		[MethodImpl(MethodImplOptions.NoInlining)]
		private Task SkipPartialTextValueAsync()
		{
			XmlTextReaderImpl.<SkipPartialTextValueAsync>d__552 <SkipPartialTextValueAsync>d__;
			<SkipPartialTextValueAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<SkipPartialTextValueAsync>d__.<>4__this = this;
			<SkipPartialTextValueAsync>d__.<>1__state = -1;
			<SkipPartialTextValueAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<SkipPartialTextValueAsync>d__552>(ref <SkipPartialTextValueAsync>d__);
			return <SkipPartialTextValueAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012E3 RID: 4835 RVA: 0x000BEB27 File Offset: 0x000BD727
		private Task FinishReadValueChunkAsync()
		{
			this._readValueOffset = 0;
			if (this._incReadState == XmlTextReaderImpl.IncrementalReadState.ReadValueChunk_OnPartialValue)
			{
				return this.SkipPartialTextValueAsync();
			}
			this._parsingFunction = this._nextParsingFunction;
			this._nextParsingFunction = this._nextNextParsingFunction;
			return Task.CompletedTask;
		}

		// Token: 0x060012E4 RID: 4836 RVA: 0x000BEB60 File Offset: 0x000BD760
		private Task FinishReadContentAsBinaryAsync()
		{
			XmlTextReaderImpl.<FinishReadContentAsBinaryAsync>d__554 <FinishReadContentAsBinaryAsync>d__;
			<FinishReadContentAsBinaryAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<FinishReadContentAsBinaryAsync>d__.<>4__this = this;
			<FinishReadContentAsBinaryAsync>d__.<>1__state = -1;
			<FinishReadContentAsBinaryAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<FinishReadContentAsBinaryAsync>d__554>(ref <FinishReadContentAsBinaryAsync>d__);
			return <FinishReadContentAsBinaryAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012E5 RID: 4837 RVA: 0x000BEBA4 File Offset: 0x000BD7A4
		private Task FinishReadElementContentAsBinaryAsync()
		{
			XmlTextReaderImpl.<FinishReadElementContentAsBinaryAsync>d__555 <FinishReadElementContentAsBinaryAsync>d__;
			<FinishReadElementContentAsBinaryAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<FinishReadElementContentAsBinaryAsync>d__.<>4__this = this;
			<FinishReadElementContentAsBinaryAsync>d__.<>1__state = -1;
			<FinishReadElementContentAsBinaryAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<FinishReadElementContentAsBinaryAsync>d__555>(ref <FinishReadElementContentAsBinaryAsync>d__);
			return <FinishReadElementContentAsBinaryAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012E6 RID: 4838 RVA: 0x000BEBE8 File Offset: 0x000BD7E8
		private Task<bool> ParseRootLevelWhitespaceAsync()
		{
			XmlTextReaderImpl.<ParseRootLevelWhitespaceAsync>d__556 <ParseRootLevelWhitespaceAsync>d__;
			<ParseRootLevelWhitespaceAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<ParseRootLevelWhitespaceAsync>d__.<>4__this = this;
			<ParseRootLevelWhitespaceAsync>d__.<>1__state = -1;
			<ParseRootLevelWhitespaceAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<ParseRootLevelWhitespaceAsync>d__556>(ref <ParseRootLevelWhitespaceAsync>d__);
			return <ParseRootLevelWhitespaceAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012E7 RID: 4839 RVA: 0x000BEC2C File Offset: 0x000BD82C
		private Task ParseEntityReferenceAsync()
		{
			XmlTextReaderImpl.<ParseEntityReferenceAsync>d__557 <ParseEntityReferenceAsync>d__;
			<ParseEntityReferenceAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ParseEntityReferenceAsync>d__.<>4__this = this;
			<ParseEntityReferenceAsync>d__.<>1__state = -1;
			<ParseEntityReferenceAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<ParseEntityReferenceAsync>d__557>(ref <ParseEntityReferenceAsync>d__);
			return <ParseEntityReferenceAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012E8 RID: 4840 RVA: 0x000BEC70 File Offset: 0x000BD870
		private Task<ValueTuple<int, XmlTextReaderImpl.EntityType>> HandleEntityReferenceAsync(bool isInAttributeValue, XmlTextReaderImpl.EntityExpandType expandType)
		{
			XmlTextReaderImpl.<HandleEntityReferenceAsync>d__558 <HandleEntityReferenceAsync>d__;
			<HandleEntityReferenceAsync>d__.<>t__builder = AsyncTaskMethodBuilder<ValueTuple<int, XmlTextReaderImpl.EntityType>>.Create();
			<HandleEntityReferenceAsync>d__.<>4__this = this;
			<HandleEntityReferenceAsync>d__.isInAttributeValue = isInAttributeValue;
			<HandleEntityReferenceAsync>d__.expandType = expandType;
			<HandleEntityReferenceAsync>d__.<>1__state = -1;
			<HandleEntityReferenceAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<HandleEntityReferenceAsync>d__558>(ref <HandleEntityReferenceAsync>d__);
			return <HandleEntityReferenceAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012E9 RID: 4841 RVA: 0x000BECC4 File Offset: 0x000BD8C4
		private Task<XmlTextReaderImpl.EntityType> HandleGeneralEntityReferenceAsync(string name, bool isInAttributeValue, bool pushFakeEntityIfNullResolver, int entityStartLinePos)
		{
			XmlTextReaderImpl.<HandleGeneralEntityReferenceAsync>d__559 <HandleGeneralEntityReferenceAsync>d__;
			<HandleGeneralEntityReferenceAsync>d__.<>t__builder = AsyncTaskMethodBuilder<XmlTextReaderImpl.EntityType>.Create();
			<HandleGeneralEntityReferenceAsync>d__.<>4__this = this;
			<HandleGeneralEntityReferenceAsync>d__.name = name;
			<HandleGeneralEntityReferenceAsync>d__.isInAttributeValue = isInAttributeValue;
			<HandleGeneralEntityReferenceAsync>d__.pushFakeEntityIfNullResolver = pushFakeEntityIfNullResolver;
			<HandleGeneralEntityReferenceAsync>d__.entityStartLinePos = entityStartLinePos;
			<HandleGeneralEntityReferenceAsync>d__.<>1__state = -1;
			<HandleGeneralEntityReferenceAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<HandleGeneralEntityReferenceAsync>d__559>(ref <HandleGeneralEntityReferenceAsync>d__);
			return <HandleGeneralEntityReferenceAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012EA RID: 4842 RVA: 0x000BED28 File Offset: 0x000BD928
		private Task<bool> ParsePIAsync()
		{
			return this.ParsePIAsync(null);
		}

		// Token: 0x060012EB RID: 4843 RVA: 0x000BED34 File Offset: 0x000BD934
		private Task<bool> ParsePIAsync(StringBuilder piInDtdStringBuilder)
		{
			XmlTextReaderImpl.<ParsePIAsync>d__561 <ParsePIAsync>d__;
			<ParsePIAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<ParsePIAsync>d__.<>4__this = this;
			<ParsePIAsync>d__.piInDtdStringBuilder = piInDtdStringBuilder;
			<ParsePIAsync>d__.<>1__state = -1;
			<ParsePIAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<ParsePIAsync>d__561>(ref <ParsePIAsync>d__);
			return <ParsePIAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012EC RID: 4844 RVA: 0x000BED80 File Offset: 0x000BD980
		private Task<ValueTuple<int, int, bool>> ParsePIValueAsync()
		{
			XmlTextReaderImpl.<ParsePIValueAsync>d__562 <ParsePIValueAsync>d__;
			<ParsePIValueAsync>d__.<>t__builder = AsyncTaskMethodBuilder<ValueTuple<int, int, bool>>.Create();
			<ParsePIValueAsync>d__.<>4__this = this;
			<ParsePIValueAsync>d__.<>1__state = -1;
			<ParsePIValueAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<ParsePIValueAsync>d__562>(ref <ParsePIValueAsync>d__);
			return <ParsePIValueAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012ED RID: 4845 RVA: 0x000BEDC4 File Offset: 0x000BD9C4
		private Task<bool> ParseCommentAsync()
		{
			XmlTextReaderImpl.<ParseCommentAsync>d__563 <ParseCommentAsync>d__;
			<ParseCommentAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<ParseCommentAsync>d__.<>4__this = this;
			<ParseCommentAsync>d__.<>1__state = -1;
			<ParseCommentAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<ParseCommentAsync>d__563>(ref <ParseCommentAsync>d__);
			return <ParseCommentAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012EE RID: 4846 RVA: 0x000BEE07 File Offset: 0x000BDA07
		private Task ParseCDataAsync()
		{
			return this.ParseCDataOrCommentAsync(XmlNodeType.CDATA);
		}

		// Token: 0x060012EF RID: 4847 RVA: 0x000BEE10 File Offset: 0x000BDA10
		private Task ParseCDataOrCommentAsync(XmlNodeType type)
		{
			XmlTextReaderImpl.<ParseCDataOrCommentAsync>d__565 <ParseCDataOrCommentAsync>d__;
			<ParseCDataOrCommentAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ParseCDataOrCommentAsync>d__.<>4__this = this;
			<ParseCDataOrCommentAsync>d__.type = type;
			<ParseCDataOrCommentAsync>d__.<>1__state = -1;
			<ParseCDataOrCommentAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<ParseCDataOrCommentAsync>d__565>(ref <ParseCDataOrCommentAsync>d__);
			return <ParseCDataOrCommentAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012F0 RID: 4848 RVA: 0x000BEE5C File Offset: 0x000BDA5C
		private Task<ValueTuple<int, int, bool>> ParseCDataOrCommentTupleAsync(XmlNodeType type)
		{
			XmlTextReaderImpl.<ParseCDataOrCommentTupleAsync>d__566 <ParseCDataOrCommentTupleAsync>d__;
			<ParseCDataOrCommentTupleAsync>d__.<>t__builder = AsyncTaskMethodBuilder<ValueTuple<int, int, bool>>.Create();
			<ParseCDataOrCommentTupleAsync>d__.<>4__this = this;
			<ParseCDataOrCommentTupleAsync>d__.type = type;
			<ParseCDataOrCommentTupleAsync>d__.<>1__state = -1;
			<ParseCDataOrCommentTupleAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<ParseCDataOrCommentTupleAsync>d__566>(ref <ParseCDataOrCommentTupleAsync>d__);
			return <ParseCDataOrCommentTupleAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012F1 RID: 4849 RVA: 0x000BEEA8 File Offset: 0x000BDAA8
		private Task<bool> ParseDoctypeDeclAsync()
		{
			XmlTextReaderImpl.<ParseDoctypeDeclAsync>d__567 <ParseDoctypeDeclAsync>d__;
			<ParseDoctypeDeclAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<ParseDoctypeDeclAsync>d__.<>4__this = this;
			<ParseDoctypeDeclAsync>d__.<>1__state = -1;
			<ParseDoctypeDeclAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<ParseDoctypeDeclAsync>d__567>(ref <ParseDoctypeDeclAsync>d__);
			return <ParseDoctypeDeclAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012F2 RID: 4850 RVA: 0x000BEEEC File Offset: 0x000BDAEC
		private Task ParseDtdAsync()
		{
			XmlTextReaderImpl.<ParseDtdAsync>d__568 <ParseDtdAsync>d__;
			<ParseDtdAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ParseDtdAsync>d__.<>4__this = this;
			<ParseDtdAsync>d__.<>1__state = -1;
			<ParseDtdAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<ParseDtdAsync>d__568>(ref <ParseDtdAsync>d__);
			return <ParseDtdAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012F3 RID: 4851 RVA: 0x000BEF30 File Offset: 0x000BDB30
		private Task SkipDtdAsync()
		{
			XmlTextReaderImpl.<SkipDtdAsync>d__569 <SkipDtdAsync>d__;
			<SkipDtdAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<SkipDtdAsync>d__.<>4__this = this;
			<SkipDtdAsync>d__.<>1__state = -1;
			<SkipDtdAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<SkipDtdAsync>d__569>(ref <SkipDtdAsync>d__);
			return <SkipDtdAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012F4 RID: 4852 RVA: 0x000BEF74 File Offset: 0x000BDB74
		private Task SkipPublicOrSystemIdLiteralAsync()
		{
			char c = this._ps.chars[this._ps.charPos];
			if (c != '"' && c != '\'')
			{
				this.ThrowUnexpectedToken("\"", "'");
			}
			this._ps.charPos = this._ps.charPos + 1;
			return this.SkipUntilAsync(c, false);
		}

		// Token: 0x060012F5 RID: 4853 RVA: 0x000BEFCC File Offset: 0x000BDBCC
		private Task SkipUntilAsync(char stopChar, bool recognizeLiterals)
		{
			XmlTextReaderImpl.<SkipUntilAsync>d__571 <SkipUntilAsync>d__;
			<SkipUntilAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<SkipUntilAsync>d__.<>4__this = this;
			<SkipUntilAsync>d__.stopChar = stopChar;
			<SkipUntilAsync>d__.recognizeLiterals = recognizeLiterals;
			<SkipUntilAsync>d__.<>1__state = -1;
			<SkipUntilAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<SkipUntilAsync>d__571>(ref <SkipUntilAsync>d__);
			return <SkipUntilAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012F6 RID: 4854 RVA: 0x000BF020 File Offset: 0x000BDC20
		private Task<int> EatWhitespacesAsync(StringBuilder sb)
		{
			XmlTextReaderImpl.<EatWhitespacesAsync>d__572 <EatWhitespacesAsync>d__;
			<EatWhitespacesAsync>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<EatWhitespacesAsync>d__.<>4__this = this;
			<EatWhitespacesAsync>d__.sb = sb;
			<EatWhitespacesAsync>d__.<>1__state = -1;
			<EatWhitespacesAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<EatWhitespacesAsync>d__572>(ref <EatWhitespacesAsync>d__);
			return <EatWhitespacesAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012F7 RID: 4855 RVA: 0x000BF06C File Offset: 0x000BDC6C
		private Task<ValueTuple<XmlTextReaderImpl.EntityType, int>> ParseNumericCharRefAsync(bool expand, StringBuilder internalSubsetBuilder)
		{
			XmlTextReaderImpl.<ParseNumericCharRefAsync>d__573 <ParseNumericCharRefAsync>d__;
			<ParseNumericCharRefAsync>d__.<>t__builder = AsyncTaskMethodBuilder<ValueTuple<XmlTextReaderImpl.EntityType, int>>.Create();
			<ParseNumericCharRefAsync>d__.<>4__this = this;
			<ParseNumericCharRefAsync>d__.expand = expand;
			<ParseNumericCharRefAsync>d__.internalSubsetBuilder = internalSubsetBuilder;
			<ParseNumericCharRefAsync>d__.<>1__state = -1;
			<ParseNumericCharRefAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<ParseNumericCharRefAsync>d__573>(ref <ParseNumericCharRefAsync>d__);
			return <ParseNumericCharRefAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012F8 RID: 4856 RVA: 0x000BF0C0 File Offset: 0x000BDCC0
		private Task<int> ParseNamedCharRefAsync(bool expand, StringBuilder internalSubsetBuilder)
		{
			XmlTextReaderImpl.<ParseNamedCharRefAsync>d__574 <ParseNamedCharRefAsync>d__;
			<ParseNamedCharRefAsync>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ParseNamedCharRefAsync>d__.<>4__this = this;
			<ParseNamedCharRefAsync>d__.expand = expand;
			<ParseNamedCharRefAsync>d__.internalSubsetBuilder = internalSubsetBuilder;
			<ParseNamedCharRefAsync>d__.<>1__state = -1;
			<ParseNamedCharRefAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<ParseNamedCharRefAsync>d__574>(ref <ParseNamedCharRefAsync>d__);
			return <ParseNamedCharRefAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012F9 RID: 4857 RVA: 0x000BF114 File Offset: 0x000BDD14
		private Task<int> ParseNameAsync()
		{
			XmlTextReaderImpl.<ParseNameAsync>d__575 <ParseNameAsync>d__;
			<ParseNameAsync>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ParseNameAsync>d__.<>4__this = this;
			<ParseNameAsync>d__.<>1__state = -1;
			<ParseNameAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<ParseNameAsync>d__575>(ref <ParseNameAsync>d__);
			return <ParseNameAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012FA RID: 4858 RVA: 0x000BF157 File Offset: 0x000BDD57
		private Task<ValueTuple<int, int>> ParseQNameAsync()
		{
			return this.ParseQNameAsync(true, 0);
		}

		// Token: 0x060012FB RID: 4859 RVA: 0x000BF164 File Offset: 0x000BDD64
		private Task<ValueTuple<int, int>> ParseQNameAsync(bool isQName, int startOffset)
		{
			XmlTextReaderImpl.<ParseQNameAsync>d__577 <ParseQNameAsync>d__;
			<ParseQNameAsync>d__.<>t__builder = AsyncTaskMethodBuilder<ValueTuple<int, int>>.Create();
			<ParseQNameAsync>d__.<>4__this = this;
			<ParseQNameAsync>d__.isQName = isQName;
			<ParseQNameAsync>d__.startOffset = startOffset;
			<ParseQNameAsync>d__.<>1__state = -1;
			<ParseQNameAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<ParseQNameAsync>d__577>(ref <ParseQNameAsync>d__);
			return <ParseQNameAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012FC RID: 4860 RVA: 0x000BF1B8 File Offset: 0x000BDDB8
		private Task<ValueTuple<int, bool>> ReadDataInNameAsync(int pos)
		{
			XmlTextReaderImpl.<ReadDataInNameAsync>d__578 <ReadDataInNameAsync>d__;
			<ReadDataInNameAsync>d__.<>t__builder = AsyncTaskMethodBuilder<ValueTuple<int, bool>>.Create();
			<ReadDataInNameAsync>d__.<>4__this = this;
			<ReadDataInNameAsync>d__.pos = pos;
			<ReadDataInNameAsync>d__.<>1__state = -1;
			<ReadDataInNameAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<ReadDataInNameAsync>d__578>(ref <ReadDataInNameAsync>d__);
			return <ReadDataInNameAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012FD RID: 4861 RVA: 0x000BF204 File Offset: 0x000BDE04
		private Task<string> ParseEntityNameAsync()
		{
			XmlTextReaderImpl.<ParseEntityNameAsync>d__579 <ParseEntityNameAsync>d__;
			<ParseEntityNameAsync>d__.<>t__builder = AsyncTaskMethodBuilder<string>.Create();
			<ParseEntityNameAsync>d__.<>4__this = this;
			<ParseEntityNameAsync>d__.<>1__state = -1;
			<ParseEntityNameAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<ParseEntityNameAsync>d__579>(ref <ParseEntityNameAsync>d__);
			return <ParseEntityNameAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012FE RID: 4862 RVA: 0x000BF248 File Offset: 0x000BDE48
		private Task PushExternalEntityOrSubsetAsync(string publicId, string systemId, Uri baseUri, string entityName)
		{
			XmlTextReaderImpl.<PushExternalEntityOrSubsetAsync>d__580 <PushExternalEntityOrSubsetAsync>d__;
			<PushExternalEntityOrSubsetAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<PushExternalEntityOrSubsetAsync>d__.<>4__this = this;
			<PushExternalEntityOrSubsetAsync>d__.publicId = publicId;
			<PushExternalEntityOrSubsetAsync>d__.systemId = systemId;
			<PushExternalEntityOrSubsetAsync>d__.baseUri = baseUri;
			<PushExternalEntityOrSubsetAsync>d__.entityName = entityName;
			<PushExternalEntityOrSubsetAsync>d__.<>1__state = -1;
			<PushExternalEntityOrSubsetAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<PushExternalEntityOrSubsetAsync>d__580>(ref <PushExternalEntityOrSubsetAsync>d__);
			return <PushExternalEntityOrSubsetAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060012FF RID: 4863 RVA: 0x000BF2AC File Offset: 0x000BDEAC
		private Task<bool> OpenAndPushAsync(Uri uri)
		{
			XmlTextReaderImpl.<OpenAndPushAsync>d__581 <OpenAndPushAsync>d__;
			<OpenAndPushAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<OpenAndPushAsync>d__.<>4__this = this;
			<OpenAndPushAsync>d__.uri = uri;
			<OpenAndPushAsync>d__.<>1__state = -1;
			<OpenAndPushAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<OpenAndPushAsync>d__581>(ref <OpenAndPushAsync>d__);
			return <OpenAndPushAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001300 RID: 4864 RVA: 0x000BF2F8 File Offset: 0x000BDEF8
		private Task<bool> PushExternalEntityAsync(IDtdEntityInfo entity)
		{
			XmlTextReaderImpl.<PushExternalEntityAsync>d__582 <PushExternalEntityAsync>d__;
			<PushExternalEntityAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<PushExternalEntityAsync>d__.<>4__this = this;
			<PushExternalEntityAsync>d__.entity = entity;
			<PushExternalEntityAsync>d__.<>1__state = -1;
			<PushExternalEntityAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<PushExternalEntityAsync>d__582>(ref <PushExternalEntityAsync>d__);
			return <PushExternalEntityAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001301 RID: 4865 RVA: 0x000BF344 File Offset: 0x000BDF44
		private Task<bool> ZeroEndingStreamAsync(int pos)
		{
			XmlTextReaderImpl.<ZeroEndingStreamAsync>d__583 <ZeroEndingStreamAsync>d__;
			<ZeroEndingStreamAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<ZeroEndingStreamAsync>d__.<>4__this = this;
			<ZeroEndingStreamAsync>d__.pos = pos;
			<ZeroEndingStreamAsync>d__.<>1__state = -1;
			<ZeroEndingStreamAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<ZeroEndingStreamAsync>d__583>(ref <ZeroEndingStreamAsync>d__);
			return <ZeroEndingStreamAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001302 RID: 4866 RVA: 0x000BF390 File Offset: 0x000BDF90
		private Task ParseDtdFromParserContextAsync()
		{
			XmlTextReaderImpl.<ParseDtdFromParserContextAsync>d__584 <ParseDtdFromParserContextAsync>d__;
			<ParseDtdFromParserContextAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ParseDtdFromParserContextAsync>d__.<>4__this = this;
			<ParseDtdFromParserContextAsync>d__.<>1__state = -1;
			<ParseDtdFromParserContextAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<ParseDtdFromParserContextAsync>d__584>(ref <ParseDtdFromParserContextAsync>d__);
			return <ParseDtdFromParserContextAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001303 RID: 4867 RVA: 0x000BF3D4 File Offset: 0x000BDFD4
		private Task<bool> InitReadContentAsBinaryAsync()
		{
			XmlTextReaderImpl.<InitReadContentAsBinaryAsync>d__585 <InitReadContentAsBinaryAsync>d__;
			<InitReadContentAsBinaryAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<InitReadContentAsBinaryAsync>d__.<>4__this = this;
			<InitReadContentAsBinaryAsync>d__.<>1__state = -1;
			<InitReadContentAsBinaryAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<InitReadContentAsBinaryAsync>d__585>(ref <InitReadContentAsBinaryAsync>d__);
			return <InitReadContentAsBinaryAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001304 RID: 4868 RVA: 0x000BF418 File Offset: 0x000BE018
		private Task<bool> InitReadElementContentAsBinaryAsync()
		{
			XmlTextReaderImpl.<InitReadElementContentAsBinaryAsync>d__586 <InitReadElementContentAsBinaryAsync>d__;
			<InitReadElementContentAsBinaryAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<InitReadElementContentAsBinaryAsync>d__.<>4__this = this;
			<InitReadElementContentAsBinaryAsync>d__.<>1__state = -1;
			<InitReadElementContentAsBinaryAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<InitReadElementContentAsBinaryAsync>d__586>(ref <InitReadElementContentAsBinaryAsync>d__);
			return <InitReadElementContentAsBinaryAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001305 RID: 4869 RVA: 0x000BF45C File Offset: 0x000BE05C
		private Task<bool> MoveToNextContentNodeAsync(bool moveIfOnContentNode)
		{
			XmlTextReaderImpl.<MoveToNextContentNodeAsync>d__587 <MoveToNextContentNodeAsync>d__;
			<MoveToNextContentNodeAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<MoveToNextContentNodeAsync>d__.<>4__this = this;
			<MoveToNextContentNodeAsync>d__.moveIfOnContentNode = moveIfOnContentNode;
			<MoveToNextContentNodeAsync>d__.<>1__state = -1;
			<MoveToNextContentNodeAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<MoveToNextContentNodeAsync>d__587>(ref <MoveToNextContentNodeAsync>d__);
			return <MoveToNextContentNodeAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001306 RID: 4870 RVA: 0x000BF4A8 File Offset: 0x000BE0A8
		private Task<int> ReadContentAsBinaryAsync(byte[] buffer, int index, int count)
		{
			XmlTextReaderImpl.<ReadContentAsBinaryAsync>d__588 <ReadContentAsBinaryAsync>d__;
			<ReadContentAsBinaryAsync>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ReadContentAsBinaryAsync>d__.<>4__this = this;
			<ReadContentAsBinaryAsync>d__.buffer = buffer;
			<ReadContentAsBinaryAsync>d__.index = index;
			<ReadContentAsBinaryAsync>d__.count = count;
			<ReadContentAsBinaryAsync>d__.<>1__state = -1;
			<ReadContentAsBinaryAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<ReadContentAsBinaryAsync>d__588>(ref <ReadContentAsBinaryAsync>d__);
			return <ReadContentAsBinaryAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001307 RID: 4871 RVA: 0x000BF504 File Offset: 0x000BE104
		private Task<int> ReadElementContentAsBinaryAsync(byte[] buffer, int index, int count)
		{
			XmlTextReaderImpl.<ReadElementContentAsBinaryAsync>d__589 <ReadElementContentAsBinaryAsync>d__;
			<ReadElementContentAsBinaryAsync>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ReadElementContentAsBinaryAsync>d__.<>4__this = this;
			<ReadElementContentAsBinaryAsync>d__.buffer = buffer;
			<ReadElementContentAsBinaryAsync>d__.index = index;
			<ReadElementContentAsBinaryAsync>d__.count = count;
			<ReadElementContentAsBinaryAsync>d__.<>1__state = -1;
			<ReadElementContentAsBinaryAsync>d__.<>t__builder.Start<XmlTextReaderImpl.<ReadElementContentAsBinaryAsync>d__589>(ref <ReadElementContentAsBinaryAsync>d__);
			return <ReadElementContentAsBinaryAsync>d__.<>t__builder.Task;
		}

		// Token: 0x04000726 RID: 1830
		private static UTF8Encoding s_utf8BomThrowing;

		// Token: 0x04000727 RID: 1831
		private readonly bool _useAsync;

		// Token: 0x04000728 RID: 1832
		private XmlTextReaderImpl.LaterInitParam _laterInitParam;

		// Token: 0x04000729 RID: 1833
		private XmlCharType _xmlCharType = XmlCharType.Instance;

		// Token: 0x0400072A RID: 1834
		private XmlTextReaderImpl.ParsingState _ps;

		// Token: 0x0400072B RID: 1835
		private XmlTextReaderImpl.ParsingFunction _parsingFunction;

		// Token: 0x0400072C RID: 1836
		private XmlTextReaderImpl.ParsingFunction _nextParsingFunction;

		// Token: 0x0400072D RID: 1837
		private XmlTextReaderImpl.ParsingFunction _nextNextParsingFunction;

		// Token: 0x0400072E RID: 1838
		private XmlTextReaderImpl.NodeData[] _nodes;

		// Token: 0x0400072F RID: 1839
		private XmlTextReaderImpl.NodeData _curNode;

		// Token: 0x04000730 RID: 1840
		private int _index;

		// Token: 0x04000731 RID: 1841
		private int _curAttrIndex = -1;

		// Token: 0x04000732 RID: 1842
		private int _attrCount;

		// Token: 0x04000733 RID: 1843
		private int _attrHashtable;

		// Token: 0x04000734 RID: 1844
		private int _attrDuplWalkCount;

		// Token: 0x04000735 RID: 1845
		private bool _attrNeedNamespaceLookup;

		// Token: 0x04000736 RID: 1846
		private bool _fullAttrCleanup;

		// Token: 0x04000737 RID: 1847
		private XmlTextReaderImpl.NodeData[] _attrDuplSortingArray;

		// Token: 0x04000738 RID: 1848
		private XmlNameTable _nameTable;

		// Token: 0x04000739 RID: 1849
		private bool _nameTableFromSettings;

		// Token: 0x0400073A RID: 1850
		private XmlResolver _xmlResolver;

		// Token: 0x0400073B RID: 1851
		private readonly string _url = string.Empty;

		// Token: 0x0400073C RID: 1852
		private bool _normalize;

		// Token: 0x0400073D RID: 1853
		private bool _supportNamespaces = true;

		// Token: 0x0400073E RID: 1854
		private WhitespaceHandling _whitespaceHandling;

		// Token: 0x0400073F RID: 1855
		private DtdProcessing _dtdProcessing = DtdProcessing.Parse;

		// Token: 0x04000740 RID: 1856
		private EntityHandling _entityHandling;

		// Token: 0x04000741 RID: 1857
		private readonly bool _ignorePIs;

		// Token: 0x04000742 RID: 1858
		private readonly bool _ignoreComments;

		// Token: 0x04000743 RID: 1859
		private readonly bool _checkCharacters;

		// Token: 0x04000744 RID: 1860
		private readonly int _lineNumberOffset;

		// Token: 0x04000745 RID: 1861
		private readonly int _linePositionOffset;

		// Token: 0x04000746 RID: 1862
		private readonly bool _closeInput;

		// Token: 0x04000747 RID: 1863
		private readonly long _maxCharactersInDocument;

		// Token: 0x04000748 RID: 1864
		private readonly long _maxCharactersFromEntities;

		// Token: 0x04000749 RID: 1865
		private readonly bool _v1Compat;

		// Token: 0x0400074A RID: 1866
		private XmlNamespaceManager _namespaceManager;

		// Token: 0x0400074B RID: 1867
		private string _lastPrefix = string.Empty;

		// Token: 0x0400074C RID: 1868
		private XmlTextReaderImpl.XmlContext _xmlContext;

		// Token: 0x0400074D RID: 1869
		private XmlTextReaderImpl.ParsingState[] _parsingStatesStack;

		// Token: 0x0400074E RID: 1870
		private int _parsingStatesStackTop = -1;

		// Token: 0x0400074F RID: 1871
		private string _reportedBaseUri;

		// Token: 0x04000750 RID: 1872
		private Encoding _reportedEncoding;

		// Token: 0x04000751 RID: 1873
		private IDtdInfo _dtdInfo;

		// Token: 0x04000752 RID: 1874
		private XmlNodeType _fragmentType = XmlNodeType.Document;

		// Token: 0x04000753 RID: 1875
		private XmlParserContext _fragmentParserContext;

		// Token: 0x04000754 RID: 1876
		private bool _fragment;

		// Token: 0x04000755 RID: 1877
		private IncrementalReadDecoder _incReadDecoder;

		// Token: 0x04000756 RID: 1878
		private XmlTextReaderImpl.IncrementalReadState _incReadState;

		// Token: 0x04000757 RID: 1879
		private LineInfo _incReadLineInfo;

		// Token: 0x04000758 RID: 1880
		private BinHexDecoder _binHexDecoder;

		// Token: 0x04000759 RID: 1881
		private Base64Decoder _base64Decoder;

		// Token: 0x0400075A RID: 1882
		private int _incReadDepth;

		// Token: 0x0400075B RID: 1883
		private int _incReadLeftStartPos;

		// Token: 0x0400075C RID: 1884
		private int _incReadLeftEndPos;

		// Token: 0x0400075D RID: 1885
		private IncrementalReadCharsDecoder _readCharsDecoder;

		// Token: 0x0400075E RID: 1886
		private int _attributeValueBaseEntityId;

		// Token: 0x0400075F RID: 1887
		private bool _emptyEntityInAttributeResolved;

		// Token: 0x04000760 RID: 1888
		private IValidationEventHandling _validationEventHandling;

		// Token: 0x04000761 RID: 1889
		private XmlTextReaderImpl.OnDefaultAttributeUseDelegate _onDefaultAttributeUse;

		// Token: 0x04000762 RID: 1890
		private bool _validatingReaderCompatFlag;

		// Token: 0x04000763 RID: 1891
		private bool _addDefaultAttributesAndNormalize;

		// Token: 0x04000764 RID: 1892
		private readonly StringBuilder _stringBuilder;

		// Token: 0x04000765 RID: 1893
		private bool _rootElementParsed;

		// Token: 0x04000766 RID: 1894
		private bool _standalone;

		// Token: 0x04000767 RID: 1895
		private int _nextEntityId = 1;

		// Token: 0x04000768 RID: 1896
		private XmlTextReaderImpl.ParsingMode _parsingMode;

		// Token: 0x04000769 RID: 1897
		private ReadState _readState;

		// Token: 0x0400076A RID: 1898
		private IDtdEntityInfo _lastEntity;

		// Token: 0x0400076B RID: 1899
		private bool _afterResetState;

		// Token: 0x0400076C RID: 1900
		private int _documentStartBytePos;

		// Token: 0x0400076D RID: 1901
		private int _readValueOffset;

		// Token: 0x0400076E RID: 1902
		private long _charactersInDocument;

		// Token: 0x0400076F RID: 1903
		private long _charactersFromEntities;

		// Token: 0x04000770 RID: 1904
		private Dictionary<IDtdEntityInfo, IDtdEntityInfo> _currentEntities;

		// Token: 0x04000771 RID: 1905
		private bool _disableUndeclaredEntityCheck;

		// Token: 0x04000772 RID: 1906
		private XmlReader _outerReader;

		// Token: 0x04000773 RID: 1907
		private bool _xmlResolverIsSet;

		// Token: 0x04000774 RID: 1908
		private readonly string _xml;

		// Token: 0x04000775 RID: 1909
		private readonly string _xmlNs;

		// Token: 0x04000776 RID: 1910
		private XmlTextReaderImpl.ParseEndElementParseFunction _parseEndElement_NextFunc;

		// Token: 0x04000777 RID: 1911
		private XmlTextReaderImpl.ParseTextFunction _parseText_NextFunction;

		// Token: 0x04000778 RID: 1912
		private XmlTextReaderImpl.ParseTextState _lastParseTextState;

		// Token: 0x04000779 RID: 1913
		private readonly Task<ValueTuple<int, int, int, bool>> _parseText_dummyTask = Task.FromResult<ValueTuple<int, int, int, bool>>(new ValueTuple<int, int, int, bool>(0, 0, 0, false));

		// Token: 0x02000174 RID: 372
		private enum ParsingFunction
		{
			// Token: 0x0400077B RID: 1915
			ElementContent,
			// Token: 0x0400077C RID: 1916
			NoData,
			// Token: 0x0400077D RID: 1917
			OpenUrl,
			// Token: 0x0400077E RID: 1918
			SwitchToInteractive,
			// Token: 0x0400077F RID: 1919
			SwitchToInteractiveXmlDecl,
			// Token: 0x04000780 RID: 1920
			DocumentContent,
			// Token: 0x04000781 RID: 1921
			MoveToElementContent,
			// Token: 0x04000782 RID: 1922
			PopElementContext,
			// Token: 0x04000783 RID: 1923
			PopEmptyElementContext,
			// Token: 0x04000784 RID: 1924
			ResetAttributesRootLevel,
			// Token: 0x04000785 RID: 1925
			Error,
			// Token: 0x04000786 RID: 1926
			Eof,
			// Token: 0x04000787 RID: 1927
			ReaderClosed,
			// Token: 0x04000788 RID: 1928
			EntityReference,
			// Token: 0x04000789 RID: 1929
			InIncrementalRead,
			// Token: 0x0400078A RID: 1930
			FragmentAttribute,
			// Token: 0x0400078B RID: 1931
			ReportEndEntity,
			// Token: 0x0400078C RID: 1932
			AfterResolveEntityInContent,
			// Token: 0x0400078D RID: 1933
			AfterResolveEmptyEntityInContent,
			// Token: 0x0400078E RID: 1934
			XmlDeclarationFragment,
			// Token: 0x0400078F RID: 1935
			GoToEof,
			// Token: 0x04000790 RID: 1936
			PartialTextValue,
			// Token: 0x04000791 RID: 1937
			InReadAttributeValue,
			// Token: 0x04000792 RID: 1938
			InReadValueChunk,
			// Token: 0x04000793 RID: 1939
			InReadContentAsBinary,
			// Token: 0x04000794 RID: 1940
			InReadElementContentAsBinary
		}

		// Token: 0x02000175 RID: 373
		private enum ParsingMode
		{
			// Token: 0x04000796 RID: 1942
			Full,
			// Token: 0x04000797 RID: 1943
			SkipNode,
			// Token: 0x04000798 RID: 1944
			SkipContent
		}

		// Token: 0x02000176 RID: 374
		private enum EntityType
		{
			// Token: 0x0400079A RID: 1946
			CharacterDec,
			// Token: 0x0400079B RID: 1947
			CharacterHex,
			// Token: 0x0400079C RID: 1948
			CharacterNamed,
			// Token: 0x0400079D RID: 1949
			Expanded,
			// Token: 0x0400079E RID: 1950
			Skipped,
			// Token: 0x0400079F RID: 1951
			FakeExpanded,
			// Token: 0x040007A0 RID: 1952
			Unexpanded,
			// Token: 0x040007A1 RID: 1953
			ExpandedInAttribute
		}

		// Token: 0x02000177 RID: 375
		private enum EntityExpandType
		{
			// Token: 0x040007A3 RID: 1955
			All,
			// Token: 0x040007A4 RID: 1956
			OnlyGeneral,
			// Token: 0x040007A5 RID: 1957
			OnlyCharacter
		}

		// Token: 0x02000178 RID: 376
		private enum IncrementalReadState
		{
			// Token: 0x040007A7 RID: 1959
			Text,
			// Token: 0x040007A8 RID: 1960
			StartTag,
			// Token: 0x040007A9 RID: 1961
			PI,
			// Token: 0x040007AA RID: 1962
			CDATA,
			// Token: 0x040007AB RID: 1963
			Comment,
			// Token: 0x040007AC RID: 1964
			Attributes,
			// Token: 0x040007AD RID: 1965
			AttributeValue,
			// Token: 0x040007AE RID: 1966
			ReadData,
			// Token: 0x040007AF RID: 1967
			EndElement,
			// Token: 0x040007B0 RID: 1968
			End,
			// Token: 0x040007B1 RID: 1969
			ReadValueChunk_OnCachedValue,
			// Token: 0x040007B2 RID: 1970
			ReadValueChunk_OnPartialValue,
			// Token: 0x040007B3 RID: 1971
			ReadContentAsBinary_OnCachedValue,
			// Token: 0x040007B4 RID: 1972
			ReadContentAsBinary_OnPartialValue,
			// Token: 0x040007B5 RID: 1973
			ReadContentAsBinary_End
		}

		// Token: 0x02000179 RID: 377
		private class LaterInitParam
		{
			// Token: 0x040007B6 RID: 1974
			public bool useAsync;

			// Token: 0x040007B7 RID: 1975
			public Stream inputStream;

			// Token: 0x040007B8 RID: 1976
			public byte[] inputBytes;

			// Token: 0x040007B9 RID: 1977
			public int inputByteCount;

			// Token: 0x040007BA RID: 1978
			public Uri inputbaseUri;

			// Token: 0x040007BB RID: 1979
			public string inputUriStr;

			// Token: 0x040007BC RID: 1980
			public XmlResolver inputUriResolver;

			// Token: 0x040007BD RID: 1981
			public XmlParserContext inputContext;

			// Token: 0x040007BE RID: 1982
			public TextReader inputTextReader;

			// Token: 0x040007BF RID: 1983
			public XmlTextReaderImpl.InitInputType initType = XmlTextReaderImpl.InitInputType.Invalid;
		}

		// Token: 0x0200017A RID: 378
		private enum InitInputType
		{
			// Token: 0x040007C1 RID: 1985
			UriString,
			// Token: 0x040007C2 RID: 1986
			Stream,
			// Token: 0x040007C3 RID: 1987
			TextReader,
			// Token: 0x040007C4 RID: 1988
			Invalid
		}

		// Token: 0x0200017B RID: 379
		private enum ParseEndElementParseFunction
		{
			// Token: 0x040007C6 RID: 1990
			CheckEndTag,
			// Token: 0x040007C7 RID: 1991
			ReadData,
			// Token: 0x040007C8 RID: 1992
			Done
		}

		// Token: 0x0200017C RID: 380
		private readonly struct ParseTextState
		{
			// Token: 0x06001309 RID: 4873 RVA: 0x000BF56E File Offset: 0x000BE16E
			public ParseTextState(int outOrChars, char[] chars, int pos, int rcount, int rpos, int orChars, char c)
			{
				this.outOrChars = outOrChars;
				this.chars = chars;
				this.pos = pos;
				this.rcount = rcount;
				this.rpos = rpos;
				this.orChars = orChars;
				this.c = c;
			}

			// Token: 0x040007C9 RID: 1993
			public readonly int outOrChars;

			// Token: 0x040007CA RID: 1994
			public readonly char[] chars;

			// Token: 0x040007CB RID: 1995
			public readonly int pos;

			// Token: 0x040007CC RID: 1996
			public readonly int rcount;

			// Token: 0x040007CD RID: 1997
			public readonly int rpos;

			// Token: 0x040007CE RID: 1998
			public readonly int orChars;

			// Token: 0x040007CF RID: 1999
			public readonly char c;
		}

		// Token: 0x0200017D RID: 381
		private enum ParseTextFunction
		{
			// Token: 0x040007D1 RID: 2001
			ParseText,
			// Token: 0x040007D2 RID: 2002
			Entity,
			// Token: 0x040007D3 RID: 2003
			Surrogate,
			// Token: 0x040007D4 RID: 2004
			ReadData,
			// Token: 0x040007D5 RID: 2005
			NoValue,
			// Token: 0x040007D6 RID: 2006
			PartialValue
		}

		// Token: 0x0200017E RID: 382
		private struct ParsingState
		{
			// Token: 0x0600130A RID: 4874 RVA: 0x000BF5A8 File Offset: 0x000BE1A8
			internal void Clear()
			{
				this.chars = null;
				this.charPos = 0;
				this.charsUsed = 0;
				this.encoding = null;
				this.stream = null;
				this.decoder = null;
				this.bytes = null;
				this.bytePos = 0;
				this.bytesUsed = 0;
				this.textReader = null;
				this.lineNo = 1;
				this.lineStartPos = -1;
				this.baseUriStr = string.Empty;
				this.baseUri = null;
				this.isEof = false;
				this.isStreamEof = false;
				this.eolNormalized = true;
				this.entityResolvedManually = false;
			}

			// Token: 0x0600130B RID: 4875 RVA: 0x000BF637 File Offset: 0x000BE237
			internal void Close(bool closeInput)
			{
				if (closeInput)
				{
					if (this.stream != null)
					{
						this.stream.Dispose();
						return;
					}
					if (this.textReader != null)
					{
						this.textReader.Dispose();
					}
				}
			}

			// Token: 0x1700069C RID: 1692
			// (get) Token: 0x0600130C RID: 4876 RVA: 0x000BF663 File Offset: 0x000BE263
			internal int LineNo
			{
				get
				{
					return this.lineNo;
				}
			}

			// Token: 0x1700069D RID: 1693
			// (get) Token: 0x0600130D RID: 4877 RVA: 0x000BF66B File Offset: 0x000BE26B
			internal int LinePos
			{
				get
				{
					return this.charPos - this.lineStartPos;
				}
			}

			// Token: 0x040007D7 RID: 2007
			internal char[] chars;

			// Token: 0x040007D8 RID: 2008
			internal int charPos;

			// Token: 0x040007D9 RID: 2009
			internal int charsUsed;

			// Token: 0x040007DA RID: 2010
			internal Encoding encoding;

			// Token: 0x040007DB RID: 2011
			internal bool appendMode;

			// Token: 0x040007DC RID: 2012
			internal Stream stream;

			// Token: 0x040007DD RID: 2013
			internal Decoder decoder;

			// Token: 0x040007DE RID: 2014
			internal byte[] bytes;

			// Token: 0x040007DF RID: 2015
			internal int bytePos;

			// Token: 0x040007E0 RID: 2016
			internal int bytesUsed;

			// Token: 0x040007E1 RID: 2017
			internal TextReader textReader;

			// Token: 0x040007E2 RID: 2018
			internal int lineNo;

			// Token: 0x040007E3 RID: 2019
			internal int lineStartPos;

			// Token: 0x040007E4 RID: 2020
			internal string baseUriStr;

			// Token: 0x040007E5 RID: 2021
			internal Uri baseUri;

			// Token: 0x040007E6 RID: 2022
			internal bool isEof;

			// Token: 0x040007E7 RID: 2023
			internal bool isStreamEof;

			// Token: 0x040007E8 RID: 2024
			internal IDtdEntityInfo entity;

			// Token: 0x040007E9 RID: 2025
			internal int entityId;

			// Token: 0x040007EA RID: 2026
			internal bool eolNormalized;

			// Token: 0x040007EB RID: 2027
			internal bool entityResolvedManually;
		}

		// Token: 0x0200017F RID: 383
		private class XmlContext
		{
			// Token: 0x0600130E RID: 4878 RVA: 0x000BF67A File Offset: 0x000BE27A
			internal XmlContext()
			{
				this.xmlSpace = XmlSpace.None;
				this.xmlLang = string.Empty;
				this.defaultNamespace = string.Empty;
				this.previousContext = null;
			}

			// Token: 0x0600130F RID: 4879 RVA: 0x000BF6A6 File Offset: 0x000BE2A6
			internal XmlContext(XmlTextReaderImpl.XmlContext previousContext)
			{
				this.xmlSpace = previousContext.xmlSpace;
				this.xmlLang = previousContext.xmlLang;
				this.defaultNamespace = previousContext.defaultNamespace;
				this.previousContext = previousContext;
			}

			// Token: 0x040007EC RID: 2028
			internal XmlSpace xmlSpace;

			// Token: 0x040007ED RID: 2029
			internal string xmlLang;

			// Token: 0x040007EE RID: 2030
			internal string defaultNamespace;

			// Token: 0x040007EF RID: 2031
			internal XmlTextReaderImpl.XmlContext previousContext;
		}

		// Token: 0x02000180 RID: 384
		private class NoNamespaceManager : XmlNamespaceManager
		{
			// Token: 0x1700069E RID: 1694
			// (get) Token: 0x06001311 RID: 4881 RVA: 0x00070E99 File Offset: 0x0006FA99
			public override string DefaultNamespace
			{
				get
				{
					return string.Empty;
				}
			}

			// Token: 0x06001312 RID: 4882 RVA: 0x00070D8A File Offset: 0x0006F98A
			public override void PushScope()
			{
			}

			// Token: 0x06001313 RID: 4883 RVA: 0x00070238 File Offset: 0x0006EE38
			public override bool PopScope()
			{
				return false;
			}

			// Token: 0x06001314 RID: 4884 RVA: 0x00070D8A File Offset: 0x0006F98A
			public override void AddNamespace(string prefix, string uri)
			{
			}

			// Token: 0x06001315 RID: 4885 RVA: 0x00070D8A File Offset: 0x0006F98A
			public override void RemoveNamespace(string prefix, string uri)
			{
			}

			// Token: 0x06001316 RID: 4886 RVA: 0x0007140A File Offset: 0x0007000A
			public override IEnumerator GetEnumerator()
			{
				return null;
			}

			// Token: 0x06001317 RID: 4887 RVA: 0x0007140A File Offset: 0x0007000A
			public override IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope)
			{
				return null;
			}

			// Token: 0x06001318 RID: 4888 RVA: 0x00070E99 File Offset: 0x0006FA99
			public override string LookupNamespace(string prefix)
			{
				return string.Empty;
			}

			// Token: 0x06001319 RID: 4889 RVA: 0x0007140A File Offset: 0x0007000A
			public override string LookupPrefix(string uri)
			{
				return null;
			}

			// Token: 0x0600131A RID: 4890 RVA: 0x00070238 File Offset: 0x0006EE38
			public override bool HasNamespace(string prefix)
			{
				return false;
			}
		}

		// Token: 0x02000181 RID: 385
		internal class DtdParserProxy : IDtdParserAdapterV1, IDtdParserAdapterWithValidation, IDtdParserAdapter
		{
			// Token: 0x0600131B RID: 4891 RVA: 0x000BF6E1 File Offset: 0x000BE2E1
			internal DtdParserProxy(XmlTextReaderImpl reader)
			{
				this._reader = reader;
			}

			// Token: 0x1700069F RID: 1695
			// (get) Token: 0x0600131C RID: 4892 RVA: 0x000BF6F0 File Offset: 0x000BE2F0
			XmlNameTable IDtdParserAdapter.NameTable
			{
				get
				{
					return this._reader.DtdParserProxy_NameTable;
				}
			}

			// Token: 0x170006A0 RID: 1696
			// (get) Token: 0x0600131D RID: 4893 RVA: 0x000BF6FD File Offset: 0x000BE2FD
			IXmlNamespaceResolver IDtdParserAdapter.NamespaceResolver
			{
				get
				{
					return this._reader.DtdParserProxy_NamespaceResolver;
				}
			}

			// Token: 0x170006A1 RID: 1697
			// (get) Token: 0x0600131E RID: 4894 RVA: 0x000BF70A File Offset: 0x000BE30A
			Uri IDtdParserAdapter.BaseUri
			{
				get
				{
					return this._reader.DtdParserProxy_BaseUri;
				}
			}

			// Token: 0x170006A2 RID: 1698
			// (get) Token: 0x0600131F RID: 4895 RVA: 0x000BF717 File Offset: 0x000BE317
			bool IDtdParserAdapter.IsEof
			{
				get
				{
					return this._reader.DtdParserProxy_IsEof;
				}
			}

			// Token: 0x170006A3 RID: 1699
			// (get) Token: 0x06001320 RID: 4896 RVA: 0x000BF724 File Offset: 0x000BE324
			char[] IDtdParserAdapter.ParsingBuffer
			{
				get
				{
					return this._reader.DtdParserProxy_ParsingBuffer;
				}
			}

			// Token: 0x170006A4 RID: 1700
			// (get) Token: 0x06001321 RID: 4897 RVA: 0x000BF731 File Offset: 0x000BE331
			int IDtdParserAdapter.ParsingBufferLength
			{
				get
				{
					return this._reader.DtdParserProxy_ParsingBufferLength;
				}
			}

			// Token: 0x170006A5 RID: 1701
			// (get) Token: 0x06001322 RID: 4898 RVA: 0x000BF73E File Offset: 0x000BE33E
			// (set) Token: 0x06001323 RID: 4899 RVA: 0x000BF74B File Offset: 0x000BE34B
			int IDtdParserAdapter.CurrentPosition
			{
				get
				{
					return this._reader.DtdParserProxy_CurrentPosition;
				}
				set
				{
					this._reader.DtdParserProxy_CurrentPosition = value;
				}
			}

			// Token: 0x170006A6 RID: 1702
			// (get) Token: 0x06001324 RID: 4900 RVA: 0x000BF759 File Offset: 0x000BE359
			int IDtdParserAdapter.EntityStackLength
			{
				get
				{
					return this._reader.DtdParserProxy_EntityStackLength;
				}
			}

			// Token: 0x170006A7 RID: 1703
			// (get) Token: 0x06001325 RID: 4901 RVA: 0x000BF766 File Offset: 0x000BE366
			bool IDtdParserAdapter.IsEntityEolNormalized
			{
				get
				{
					return this._reader.DtdParserProxy_IsEntityEolNormalized;
				}
			}

			// Token: 0x06001326 RID: 4902 RVA: 0x000BF773 File Offset: 0x000BE373
			void IDtdParserAdapter.OnNewLine(int pos)
			{
				this._reader.DtdParserProxy_OnNewLine(pos);
			}

			// Token: 0x170006A8 RID: 1704
			// (get) Token: 0x06001327 RID: 4903 RVA: 0x000BF781 File Offset: 0x000BE381
			int IDtdParserAdapter.LineNo
			{
				get
				{
					return this._reader.DtdParserProxy_LineNo;
				}
			}

			// Token: 0x170006A9 RID: 1705
			// (get) Token: 0x06001328 RID: 4904 RVA: 0x000BF78E File Offset: 0x000BE38E
			int IDtdParserAdapter.LineStartPosition
			{
				get
				{
					return this._reader.DtdParserProxy_LineStartPosition;
				}
			}

			// Token: 0x06001329 RID: 4905 RVA: 0x000BF79B File Offset: 0x000BE39B
			int IDtdParserAdapter.ReadData()
			{
				return this._reader.DtdParserProxy_ReadData();
			}

			// Token: 0x0600132A RID: 4906 RVA: 0x000BF7A8 File Offset: 0x000BE3A8
			int IDtdParserAdapter.ParseNumericCharRef(StringBuilder internalSubsetBuilder)
			{
				return this._reader.DtdParserProxy_ParseNumericCharRef(internalSubsetBuilder);
			}

			// Token: 0x0600132B RID: 4907 RVA: 0x000BF7B6 File Offset: 0x000BE3B6
			int IDtdParserAdapter.ParseNamedCharRef(bool expand, StringBuilder internalSubsetBuilder)
			{
				return this._reader.DtdParserProxy_ParseNamedCharRef(expand, internalSubsetBuilder);
			}

			// Token: 0x0600132C RID: 4908 RVA: 0x000BF7C5 File Offset: 0x000BE3C5
			void IDtdParserAdapter.ParsePI(StringBuilder sb)
			{
				this._reader.DtdParserProxy_ParsePI(sb);
			}

			// Token: 0x0600132D RID: 4909 RVA: 0x000BF7D3 File Offset: 0x000BE3D3
			void IDtdParserAdapter.ParseComment(StringBuilder sb)
			{
				this._reader.DtdParserProxy_ParseComment(sb);
			}

			// Token: 0x0600132E RID: 4910 RVA: 0x000BF7E1 File Offset: 0x000BE3E1
			bool IDtdParserAdapter.PushEntity(IDtdEntityInfo entity, out int entityId)
			{
				return this._reader.DtdParserProxy_PushEntity(entity, out entityId);
			}

			// Token: 0x0600132F RID: 4911 RVA: 0x000BF7F0 File Offset: 0x000BE3F0
			bool IDtdParserAdapter.PopEntity(out IDtdEntityInfo oldEntity, out int newEntityId)
			{
				return this._reader.DtdParserProxy_PopEntity(out oldEntity, out newEntityId);
			}

			// Token: 0x06001330 RID: 4912 RVA: 0x000BF7FF File Offset: 0x000BE3FF
			bool IDtdParserAdapter.PushExternalSubset(string systemId, string publicId)
			{
				return this._reader.DtdParserProxy_PushExternalSubset(systemId, publicId);
			}

			// Token: 0x06001331 RID: 4913 RVA: 0x000BF80E File Offset: 0x000BE40E
			void IDtdParserAdapter.PushInternalDtd(string baseUri, string internalDtd)
			{
				this._reader.DtdParserProxy_PushInternalDtd(baseUri, internalDtd);
			}

			// Token: 0x06001332 RID: 4914 RVA: 0x000BF81D File Offset: 0x000BE41D
			[DoesNotReturn]
			void IDtdParserAdapter.Throw(Exception e)
			{
				this._reader.DtdParserProxy_Throw(e);
			}

			// Token: 0x06001333 RID: 4915 RVA: 0x000BF82B File Offset: 0x000BE42B
			void IDtdParserAdapter.OnSystemId(string systemId, LineInfo keywordLineInfo, LineInfo systemLiteralLineInfo)
			{
				this._reader.DtdParserProxy_OnSystemId(systemId, keywordLineInfo, systemLiteralLineInfo);
			}

			// Token: 0x06001334 RID: 4916 RVA: 0x000BF83B File Offset: 0x000BE43B
			void IDtdParserAdapter.OnPublicId(string publicId, LineInfo keywordLineInfo, LineInfo publicLiteralLineInfo)
			{
				this._reader.DtdParserProxy_OnPublicId(publicId, keywordLineInfo, publicLiteralLineInfo);
			}

			// Token: 0x170006AA RID: 1706
			// (get) Token: 0x06001335 RID: 4917 RVA: 0x000BF84B File Offset: 0x000BE44B
			bool IDtdParserAdapterWithValidation.DtdValidation
			{
				get
				{
					return this._reader.DtdParserProxy_DtdValidation;
				}
			}

			// Token: 0x170006AB RID: 1707
			// (get) Token: 0x06001336 RID: 4918 RVA: 0x000BF858 File Offset: 0x000BE458
			IValidationEventHandling IDtdParserAdapterWithValidation.ValidationEventHandling
			{
				get
				{
					return this._reader.DtdParserProxy_ValidationEventHandling;
				}
			}

			// Token: 0x170006AC RID: 1708
			// (get) Token: 0x06001337 RID: 4919 RVA: 0x000BF865 File Offset: 0x000BE465
			bool IDtdParserAdapterV1.Normalization
			{
				get
				{
					return this._reader.DtdParserProxy_Normalization;
				}
			}

			// Token: 0x170006AD RID: 1709
			// (get) Token: 0x06001338 RID: 4920 RVA: 0x000BF872 File Offset: 0x000BE472
			bool IDtdParserAdapterV1.Namespaces
			{
				get
				{
					return this._reader.DtdParserProxy_Namespaces;
				}
			}

			// Token: 0x170006AE RID: 1710
			// (get) Token: 0x06001339 RID: 4921 RVA: 0x000BF87F File Offset: 0x000BE47F
			bool IDtdParserAdapterV1.V1CompatibilityMode
			{
				get
				{
					return this._reader.DtdParserProxy_V1CompatibilityMode;
				}
			}

			// Token: 0x0600133A RID: 4922 RVA: 0x000BF88C File Offset: 0x000BE48C
			Task<int> IDtdParserAdapter.ReadDataAsync()
			{
				return this._reader.DtdParserProxy_ReadDataAsync();
			}

			// Token: 0x0600133B RID: 4923 RVA: 0x000BF899 File Offset: 0x000BE499
			Task<int> IDtdParserAdapter.ParseNumericCharRefAsync(StringBuilder internalSubsetBuilder)
			{
				return this._reader.DtdParserProxy_ParseNumericCharRefAsync(internalSubsetBuilder);
			}

			// Token: 0x0600133C RID: 4924 RVA: 0x000BF8A7 File Offset: 0x000BE4A7
			Task<int> IDtdParserAdapter.ParseNamedCharRefAsync(bool expand, StringBuilder internalSubsetBuilder)
			{
				return this._reader.DtdParserProxy_ParseNamedCharRefAsync(expand, internalSubsetBuilder);
			}

			// Token: 0x0600133D RID: 4925 RVA: 0x000BF8B6 File Offset: 0x000BE4B6
			Task IDtdParserAdapter.ParsePIAsync(StringBuilder sb)
			{
				return this._reader.DtdParserProxy_ParsePIAsync(sb);
			}

			// Token: 0x0600133E RID: 4926 RVA: 0x000BF8C4 File Offset: 0x000BE4C4
			Task IDtdParserAdapter.ParseCommentAsync(StringBuilder sb)
			{
				return this._reader.DtdParserProxy_ParseCommentAsync(sb);
			}

			// Token: 0x0600133F RID: 4927 RVA: 0x000BF8D2 File Offset: 0x000BE4D2
			Task<Tuple<int, bool>> IDtdParserAdapter.PushEntityAsync(IDtdEntityInfo entity)
			{
				return this._reader.DtdParserProxy_PushEntityAsync(entity);
			}

			// Token: 0x06001340 RID: 4928 RVA: 0x000BF8E0 File Offset: 0x000BE4E0
			Task<bool> IDtdParserAdapter.PushExternalSubsetAsync(string systemId, string publicId)
			{
				return this._reader.DtdParserProxy_PushExternalSubsetAsync(systemId, publicId);
			}

			// Token: 0x040007F0 RID: 2032
			private readonly XmlTextReaderImpl _reader;
		}

		// Token: 0x02000182 RID: 386
		private class NodeData : IComparable
		{
			// Token: 0x170006AF RID: 1711
			// (get) Token: 0x06001341 RID: 4929 RVA: 0x000BF8EF File Offset: 0x000BE4EF
			internal static XmlTextReaderImpl.NodeData None
			{
				get
				{
					if (XmlTextReaderImpl.NodeData.s_None == null)
					{
						XmlTextReaderImpl.NodeData.s_None = new XmlTextReaderImpl.NodeData();
					}
					return XmlTextReaderImpl.NodeData.s_None;
				}
			}

			// Token: 0x06001342 RID: 4930 RVA: 0x000BF90D File Offset: 0x000BE50D
			internal NodeData()
			{
				this.Clear(XmlNodeType.None);
				this.xmlContextPushed = false;
			}

			// Token: 0x170006B0 RID: 1712
			// (get) Token: 0x06001343 RID: 4931 RVA: 0x000BF923 File Offset: 0x000BE523
			internal int LineNo
			{
				get
				{
					return this.lineInfo.lineNo;
				}
			}

			// Token: 0x170006B1 RID: 1713
			// (get) Token: 0x06001344 RID: 4932 RVA: 0x000BF930 File Offset: 0x000BE530
			internal int LinePos
			{
				get
				{
					return this.lineInfo.linePos;
				}
			}

			// Token: 0x170006B2 RID: 1714
			// (get) Token: 0x06001345 RID: 4933 RVA: 0x000BF93D File Offset: 0x000BE53D
			// (set) Token: 0x06001346 RID: 4934 RVA: 0x000BF950 File Offset: 0x000BE550
			internal bool IsEmptyElement
			{
				get
				{
					return this.type == XmlNodeType.Element && this._isEmptyOrDefault;
				}
				set
				{
					this._isEmptyOrDefault = value;
				}
			}

			// Token: 0x170006B3 RID: 1715
			// (get) Token: 0x06001347 RID: 4935 RVA: 0x000BF959 File Offset: 0x000BE559
			// (set) Token: 0x06001348 RID: 4936 RVA: 0x000BF950 File Offset: 0x000BE550
			internal bool IsDefaultAttribute
			{
				get
				{
					return this.type == XmlNodeType.Attribute && this._isEmptyOrDefault;
				}
				set
				{
					this._isEmptyOrDefault = value;
				}
			}

			// Token: 0x170006B4 RID: 1716
			// (get) Token: 0x06001349 RID: 4937 RVA: 0x000BF96C File Offset: 0x000BE56C
			internal bool ValueBuffered
			{
				get
				{
					return this._value == null;
				}
			}

			// Token: 0x170006B5 RID: 1717
			// (get) Token: 0x0600134A RID: 4938 RVA: 0x000BF977 File Offset: 0x000BE577
			internal string StringValue
			{
				get
				{
					if (this._value == null)
					{
						this._value = new string(this._chars, this._valueStartPos, this._valueLength);
					}
					return this._value;
				}
			}

			// Token: 0x0600134B RID: 4939 RVA: 0x000BF9A4 File Offset: 0x000BE5A4
			internal void TrimSpacesInValue()
			{
				if (this.ValueBuffered)
				{
					XmlTextReaderImpl.StripSpaces(this._chars, this._valueStartPos, ref this._valueLength);
					return;
				}
				this._value = XmlTextReaderImpl.StripSpaces(this._value);
			}

			// Token: 0x0600134C RID: 4940 RVA: 0x000BF9D7 File Offset: 0x000BE5D7
			[MemberNotNull("localName")]
			[MemberNotNull("nameWPrefix")]
			[MemberNotNull("_value")]
			[MemberNotNull("prefix")]
			[MemberNotNull("ns")]
			internal void Clear(XmlNodeType type)
			{
				this.type = type;
				this.ClearName();
				this._value = string.Empty;
				this._valueStartPos = -1;
				this.schemaType = null;
				this.typedValue = null;
			}

			// Token: 0x0600134D RID: 4941 RVA: 0x000BFA06 File Offset: 0x000BE606
			[MemberNotNull("ns")]
			[MemberNotNull("prefix")]
			[MemberNotNull("localName")]
			[MemberNotNull("nameWPrefix")]
			internal void ClearName()
			{
				this.localName = string.Empty;
				this.prefix = string.Empty;
				this.ns = string.Empty;
				this.nameWPrefix = string.Empty;
			}

			// Token: 0x0600134E RID: 4942 RVA: 0x000BFA34 File Offset: 0x000BE634
			internal void SetLineInfo(int lineNo, int linePos)
			{
				this.lineInfo.Set(lineNo, linePos);
			}

			// Token: 0x0600134F RID: 4943 RVA: 0x000BFA43 File Offset: 0x000BE643
			internal void SetLineInfo2(int lineNo, int linePos)
			{
				this.lineInfo2.Set(lineNo, linePos);
			}

			// Token: 0x06001350 RID: 4944 RVA: 0x000BFA52 File Offset: 0x000BE652
			internal void SetValueNode(XmlNodeType type, string value)
			{
				this.type = type;
				this.ClearName();
				this._value = value;
				this._valueStartPos = -1;
			}

			// Token: 0x06001351 RID: 4945 RVA: 0x000BFA6F File Offset: 0x000BE66F
			internal void SetValueNode(XmlNodeType type, char[] chars, int startPos, int len)
			{
				this.type = type;
				this.ClearName();
				this._value = null;
				this._chars = chars;
				this._valueStartPos = startPos;
				this._valueLength = len;
			}

			// Token: 0x06001352 RID: 4946 RVA: 0x000BFA9B File Offset: 0x000BE69B
			internal void SetNamedNode(XmlNodeType type, string localName)
			{
				this.SetNamedNode(type, localName, string.Empty, localName);
			}

			// Token: 0x06001353 RID: 4947 RVA: 0x000BFAAB File Offset: 0x000BE6AB
			internal void SetNamedNode(XmlNodeType type, string localName, string prefix, string nameWPrefix)
			{
				this.type = type;
				this.localName = localName;
				this.prefix = prefix;
				this.nameWPrefix = nameWPrefix;
				this.ns = string.Empty;
				this._value = string.Empty;
				this._valueStartPos = -1;
			}

			// Token: 0x06001354 RID: 4948 RVA: 0x000BFAE7 File Offset: 0x000BE6E7
			internal void SetValue(string value)
			{
				this._valueStartPos = -1;
				this._value = value;
			}

			// Token: 0x06001355 RID: 4949 RVA: 0x000BFAF7 File Offset: 0x000BE6F7
			internal void SetValue(char[] chars, int startPos, int len)
			{
				this._value = null;
				this._chars = chars;
				this._valueStartPos = startPos;
				this._valueLength = len;
			}

			// Token: 0x06001356 RID: 4950 RVA: 0x000BFB15 File Offset: 0x000BE715
			internal void OnBufferInvalidated()
			{
				if (this._value == null)
				{
					this._value = new string(this._chars, this._valueStartPos, this._valueLength);
				}
				this._valueStartPos = -1;
			}

			// Token: 0x06001357 RID: 4951 RVA: 0x000BFB44 File Offset: 0x000BE744
			internal void CopyTo(int valueOffset, StringBuilder sb)
			{
				if (this._value == null)
				{
					sb.Append(this._chars, this._valueStartPos + valueOffset, this._valueLength - valueOffset);
					return;
				}
				if (valueOffset <= 0)
				{
					sb.Append(this._value);
					return;
				}
				sb.Append(this._value, valueOffset, this._value.Length - valueOffset);
			}

			// Token: 0x06001358 RID: 4952 RVA: 0x000BFBA4 File Offset: 0x000BE7A4
			internal int CopyTo(int valueOffset, char[] buffer, int offset, int length)
			{
				if (this._value == null)
				{
					int num = this._valueLength - valueOffset;
					if (num > length)
					{
						num = length;
					}
					XmlTextReaderImpl.BlockCopyChars(this._chars, this._valueStartPos + valueOffset, buffer, offset, num);
					return num;
				}
				int num2 = this._value.Length - valueOffset;
				if (num2 > length)
				{
					num2 = length;
				}
				this._value.CopyTo(valueOffset, buffer, offset, num2);
				return num2;
			}

			// Token: 0x06001359 RID: 4953 RVA: 0x000BFC08 File Offset: 0x000BE808
			internal int CopyToBinary(IncrementalReadDecoder decoder, int valueOffset)
			{
				if (this._value == null)
				{
					return decoder.Decode(this._chars, this._valueStartPos + valueOffset, this._valueLength - valueOffset);
				}
				return decoder.Decode(this._value, valueOffset, this._value.Length - valueOffset);
			}

			// Token: 0x0600135A RID: 4954 RVA: 0x000BFC54 File Offset: 0x000BE854
			internal void AdjustLineInfo(int valueOffset, bool isNormalized, ref LineInfo lineInfo)
			{
				if (valueOffset == 0)
				{
					return;
				}
				if (this._valueStartPos != -1)
				{
					XmlTextReaderImpl.AdjustLineInfo(this._chars, this._valueStartPos, this._valueStartPos + valueOffset, isNormalized, ref lineInfo);
					return;
				}
				XmlTextReaderImpl.AdjustLineInfo(this._value, 0, valueOffset, isNormalized, ref lineInfo);
			}

			// Token: 0x0600135B RID: 4955 RVA: 0x000BFC8E File Offset: 0x000BE88E
			internal string GetNameWPrefix(XmlNameTable nt)
			{
				if (this.nameWPrefix != null)
				{
					return this.nameWPrefix;
				}
				return this.CreateNameWPrefix(nt);
			}

			// Token: 0x0600135C RID: 4956 RVA: 0x000BFCA8 File Offset: 0x000BE8A8
			internal string CreateNameWPrefix(XmlNameTable nt)
			{
				if (this.prefix.Length == 0)
				{
					this.nameWPrefix = this.localName;
				}
				else
				{
					this.nameWPrefix = nt.Add(this.prefix + ":" + this.localName);
				}
				return this.nameWPrefix;
			}

			// Token: 0x0600135D RID: 4957 RVA: 0x000BFCF8 File Offset: 0x000BE8F8
			int IComparable.CompareTo(object obj)
			{
				XmlTextReaderImpl.NodeData nodeData = obj as XmlTextReaderImpl.NodeData;
				if (nodeData == null)
				{
					return 1;
				}
				if (!Ref.Equal(this.localName, nodeData.localName))
				{
					return string.CompareOrdinal(this.localName, nodeData.localName);
				}
				if (Ref.Equal(this.ns, nodeData.ns))
				{
					return 0;
				}
				return string.CompareOrdinal(this.ns, nodeData.ns);
			}

			// Token: 0x040007F1 RID: 2033
			private static volatile XmlTextReaderImpl.NodeData s_None;

			// Token: 0x040007F2 RID: 2034
			internal XmlNodeType type;

			// Token: 0x040007F3 RID: 2035
			internal string localName;

			// Token: 0x040007F4 RID: 2036
			internal string prefix;

			// Token: 0x040007F5 RID: 2037
			internal string ns;

			// Token: 0x040007F6 RID: 2038
			internal string nameWPrefix;

			// Token: 0x040007F7 RID: 2039
			private string _value;

			// Token: 0x040007F8 RID: 2040
			private char[] _chars;

			// Token: 0x040007F9 RID: 2041
			private int _valueStartPos;

			// Token: 0x040007FA RID: 2042
			private int _valueLength;

			// Token: 0x040007FB RID: 2043
			internal LineInfo lineInfo;

			// Token: 0x040007FC RID: 2044
			internal LineInfo lineInfo2;

			// Token: 0x040007FD RID: 2045
			internal char quoteChar;

			// Token: 0x040007FE RID: 2046
			internal int depth;

			// Token: 0x040007FF RID: 2047
			private bool _isEmptyOrDefault;

			// Token: 0x04000800 RID: 2048
			internal int entityId;

			// Token: 0x04000801 RID: 2049
			internal bool xmlContextPushed;

			// Token: 0x04000802 RID: 2050
			internal XmlTextReaderImpl.NodeData nextAttrValueChunk;

			// Token: 0x04000803 RID: 2051
			internal object schemaType;

			// Token: 0x04000804 RID: 2052
			internal object typedValue;
		}

		// Token: 0x02000183 RID: 387
		private class DtdDefaultAttributeInfoToNodeDataComparer : IComparer<object>
		{
			// Token: 0x170006B6 RID: 1718
			// (get) Token: 0x0600135E RID: 4958 RVA: 0x000BFD5C File Offset: 0x000BE95C
			internal static IComparer<object> Instance
			{
				get
				{
					return XmlTextReaderImpl.DtdDefaultAttributeInfoToNodeDataComparer.s_instance;
				}
			}

			// Token: 0x0600135F RID: 4959 RVA: 0x000BFD64 File Offset: 0x000BE964
			public int Compare(object x, object y)
			{
				if (x == null)
				{
					if (y != null)
					{
						return -1;
					}
					return 0;
				}
				else
				{
					if (y == null)
					{
						return 1;
					}
					XmlTextReaderImpl.NodeData nodeData = x as XmlTextReaderImpl.NodeData;
					string localName;
					string prefix;
					if (nodeData != null)
					{
						localName = nodeData.localName;
						prefix = nodeData.prefix;
					}
					else
					{
						IDtdDefaultAttributeInfo dtdDefaultAttributeInfo = x as IDtdDefaultAttributeInfo;
						if (dtdDefaultAttributeInfo == null)
						{
							throw new XmlException(SR.Xml_DefaultException, string.Empty);
						}
						localName = dtdDefaultAttributeInfo.LocalName;
						prefix = dtdDefaultAttributeInfo.Prefix;
					}
					nodeData = (y as XmlTextReaderImpl.NodeData);
					string localName2;
					string prefix2;
					if (nodeData != null)
					{
						localName2 = nodeData.localName;
						prefix2 = nodeData.prefix;
					}
					else
					{
						IDtdDefaultAttributeInfo dtdDefaultAttributeInfo2 = y as IDtdDefaultAttributeInfo;
						if (dtdDefaultAttributeInfo2 == null)
						{
							throw new XmlException(SR.Xml_DefaultException, string.Empty);
						}
						localName2 = dtdDefaultAttributeInfo2.LocalName;
						prefix2 = dtdDefaultAttributeInfo2.Prefix;
					}
					int num = string.Compare(localName, localName2, StringComparison.Ordinal);
					if (num != 0)
					{
						return num;
					}
					return string.Compare(prefix, prefix2, StringComparison.Ordinal);
				}
			}

			// Token: 0x04000805 RID: 2053
			private static readonly IComparer<object> s_instance = new XmlTextReaderImpl.DtdDefaultAttributeInfoToNodeDataComparer();
		}

		// Token: 0x02000184 RID: 388
		// (Invoke) Token: 0x06001363 RID: 4963
		internal delegate void OnDefaultAttributeUseDelegate(IDtdDefaultAttributeInfo defaultAttribute, XmlTextReaderImpl coreReader);
	}
}
