using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x0200015F RID: 351
	[NullableContext(1)]
	[Nullable(0)]
	public sealed class XmlReaderSettings
	{
		// Token: 0x06001056 RID: 4182 RVA: 0x000AB8AE File Offset: 0x000AA4AE
		public XmlReaderSettings()
		{
			this.Initialize();
		}

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06001057 RID: 4183 RVA: 0x000AB8BC File Offset: 0x000AA4BC
		// (set) Token: 0x06001058 RID: 4184 RVA: 0x000AB8C4 File Offset: 0x000AA4C4
		public bool Async
		{
			get
			{
				return this._useAsync;
			}
			set
			{
				this.CheckReadOnly("Async");
				this._useAsync = value;
			}
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06001059 RID: 4185 RVA: 0x000AB8D8 File Offset: 0x000AA4D8
		// (set) Token: 0x0600105A RID: 4186 RVA: 0x000AB8E0 File Offset: 0x000AA4E0
		[Nullable(2)]
		public XmlNameTable NameTable
		{
			[NullableContext(2)]
			get
			{
				return this._nameTable;
			}
			[NullableContext(2)]
			set
			{
				this.CheckReadOnly("NameTable");
				this._nameTable = value;
			}
		}

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x0600105B RID: 4187 RVA: 0x000AB8F4 File Offset: 0x000AA4F4
		// (set) Token: 0x0600105C RID: 4188 RVA: 0x000AB8FC File Offset: 0x000AA4FC
		internal bool IsXmlResolverSet { get; set; }

		// Token: 0x17000612 RID: 1554
		// (set) Token: 0x0600105D RID: 4189 RVA: 0x000AB905 File Offset: 0x000AA505
		[Nullable(2)]
		public XmlResolver XmlResolver
		{
			[NullableContext(2)]
			set
			{
				this.CheckReadOnly("XmlResolver");
				this._xmlResolver = value;
				this.IsXmlResolverSet = true;
			}
		}

		// Token: 0x0600105E RID: 4190 RVA: 0x000AB920 File Offset: 0x000AA520
		internal XmlResolver GetXmlResolver()
		{
			return this._xmlResolver;
		}

		// Token: 0x0600105F RID: 4191 RVA: 0x000AB928 File Offset: 0x000AA528
		internal XmlResolver GetXmlResolver_CheckConfig()
		{
			if (!LocalAppContextSwitches.AllowDefaultResolver && !this.IsXmlResolverSet)
			{
				return null;
			}
			return this._xmlResolver;
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06001060 RID: 4192 RVA: 0x000AB941 File Offset: 0x000AA541
		// (set) Token: 0x06001061 RID: 4193 RVA: 0x000AB949 File Offset: 0x000AA549
		public int LineNumberOffset
		{
			get
			{
				return this._lineNumberOffset;
			}
			set
			{
				this.CheckReadOnly("LineNumberOffset");
				this._lineNumberOffset = value;
			}
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06001062 RID: 4194 RVA: 0x000AB95D File Offset: 0x000AA55D
		// (set) Token: 0x06001063 RID: 4195 RVA: 0x000AB965 File Offset: 0x000AA565
		public int LinePositionOffset
		{
			get
			{
				return this._linePositionOffset;
			}
			set
			{
				this.CheckReadOnly("LinePositionOffset");
				this._linePositionOffset = value;
			}
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06001064 RID: 4196 RVA: 0x000AB979 File Offset: 0x000AA579
		// (set) Token: 0x06001065 RID: 4197 RVA: 0x000AB981 File Offset: 0x000AA581
		public ConformanceLevel ConformanceLevel
		{
			get
			{
				return this._conformanceLevel;
			}
			set
			{
				this.CheckReadOnly("ConformanceLevel");
				if (value > ConformanceLevel.Document)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._conformanceLevel = value;
			}
		}

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x06001066 RID: 4198 RVA: 0x000AB9A4 File Offset: 0x000AA5A4
		// (set) Token: 0x06001067 RID: 4199 RVA: 0x000AB9AC File Offset: 0x000AA5AC
		public bool CheckCharacters
		{
			get
			{
				return this._checkCharacters;
			}
			set
			{
				this.CheckReadOnly("CheckCharacters");
				this._checkCharacters = value;
			}
		}

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x06001068 RID: 4200 RVA: 0x000AB9C0 File Offset: 0x000AA5C0
		// (set) Token: 0x06001069 RID: 4201 RVA: 0x000AB9C8 File Offset: 0x000AA5C8
		public long MaxCharactersInDocument
		{
			get
			{
				return this._maxCharactersInDocument;
			}
			set
			{
				this.CheckReadOnly("MaxCharactersInDocument");
				if (value < 0L)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._maxCharactersInDocument = value;
			}
		}

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x0600106A RID: 4202 RVA: 0x000AB9EC File Offset: 0x000AA5EC
		// (set) Token: 0x0600106B RID: 4203 RVA: 0x000AB9F4 File Offset: 0x000AA5F4
		public long MaxCharactersFromEntities
		{
			get
			{
				return this._maxCharactersFromEntities;
			}
			set
			{
				this.CheckReadOnly("MaxCharactersFromEntities");
				if (value < 0L)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._maxCharactersFromEntities = value;
			}
		}

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x0600106C RID: 4204 RVA: 0x000ABA18 File Offset: 0x000AA618
		// (set) Token: 0x0600106D RID: 4205 RVA: 0x000ABA20 File Offset: 0x000AA620
		public bool IgnoreWhitespace
		{
			get
			{
				return this._ignoreWhitespace;
			}
			set
			{
				this.CheckReadOnly("IgnoreWhitespace");
				this._ignoreWhitespace = value;
			}
		}

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x0600106E RID: 4206 RVA: 0x000ABA34 File Offset: 0x000AA634
		// (set) Token: 0x0600106F RID: 4207 RVA: 0x000ABA3C File Offset: 0x000AA63C
		public bool IgnoreProcessingInstructions
		{
			get
			{
				return this._ignorePIs;
			}
			set
			{
				this.CheckReadOnly("IgnoreProcessingInstructions");
				this._ignorePIs = value;
			}
		}

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x06001070 RID: 4208 RVA: 0x000ABA50 File Offset: 0x000AA650
		// (set) Token: 0x06001071 RID: 4209 RVA: 0x000ABA58 File Offset: 0x000AA658
		public bool IgnoreComments
		{
			get
			{
				return this._ignoreComments;
			}
			set
			{
				this.CheckReadOnly("IgnoreComments");
				this._ignoreComments = value;
			}
		}

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x06001072 RID: 4210 RVA: 0x000ABA6C File Offset: 0x000AA66C
		// (set) Token: 0x06001073 RID: 4211 RVA: 0x000ABA77 File Offset: 0x000AA677
		[Obsolete("Use XmlReaderSettings.DtdProcessing property instead.")]
		public bool ProhibitDtd
		{
			get
			{
				return this._dtdProcessing == DtdProcessing.Prohibit;
			}
			set
			{
				this.CheckReadOnly("ProhibitDtd");
				this._dtdProcessing = (value ? DtdProcessing.Prohibit : DtdProcessing.Parse);
			}
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x06001074 RID: 4212 RVA: 0x000ABA91 File Offset: 0x000AA691
		// (set) Token: 0x06001075 RID: 4213 RVA: 0x000ABA99 File Offset: 0x000AA699
		public DtdProcessing DtdProcessing
		{
			get
			{
				return this._dtdProcessing;
			}
			set
			{
				this.CheckReadOnly("DtdProcessing");
				if (value > DtdProcessing.Parse)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._dtdProcessing = value;
			}
		}

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x06001076 RID: 4214 RVA: 0x000ABABC File Offset: 0x000AA6BC
		// (set) Token: 0x06001077 RID: 4215 RVA: 0x000ABAC4 File Offset: 0x000AA6C4
		public bool CloseInput
		{
			get
			{
				return this._closeInput;
			}
			set
			{
				this.CheckReadOnly("CloseInput");
				this._closeInput = value;
			}
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x06001078 RID: 4216 RVA: 0x000ABAD8 File Offset: 0x000AA6D8
		// (set) Token: 0x06001079 RID: 4217 RVA: 0x000ABAE0 File Offset: 0x000AA6E0
		public ValidationType ValidationType
		{
			get
			{
				return this._validationType;
			}
			set
			{
				this.CheckReadOnly("ValidationType");
				this._addValidationFunc = new XmlReaderSettings.AddValidationFunc(this.AddValidationInternal);
				if (value > ValidationType.Schema)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._validationType = value;
			}
		}

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x0600107A RID: 4218 RVA: 0x000ABB15 File Offset: 0x000AA715
		// (set) Token: 0x0600107B RID: 4219 RVA: 0x000ABB1D File Offset: 0x000AA71D
		public XmlSchemaValidationFlags ValidationFlags
		{
			get
			{
				return this._validationFlags;
			}
			set
			{
				this.CheckReadOnly("ValidationFlags");
				if (value > (XmlSchemaValidationFlags.ProcessInlineSchema | XmlSchemaValidationFlags.ProcessSchemaLocation | XmlSchemaValidationFlags.ReportValidationWarnings | XmlSchemaValidationFlags.ProcessIdentityConstraints | XmlSchemaValidationFlags.AllowXmlAttributes))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._validationFlags = value;
			}
		}

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x0600107C RID: 4220 RVA: 0x000ABB41 File Offset: 0x000AA741
		// (set) Token: 0x0600107D RID: 4221 RVA: 0x000ABB5C File Offset: 0x000AA75C
		public XmlSchemaSet Schemas
		{
			get
			{
				if (this._schemas == null)
				{
					this._schemas = new XmlSchemaSet();
				}
				return this._schemas;
			}
			set
			{
				this.CheckReadOnly("Schemas");
				this._schemas = value;
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600107E RID: 4222 RVA: 0x000ABB70 File Offset: 0x000AA770
		// (remove) Token: 0x0600107F RID: 4223 RVA: 0x000ABB94 File Offset: 0x000AA794
		public event ValidationEventHandler ValidationEventHandler
		{
			add
			{
				this.CheckReadOnly("ValidationEventHandler");
				this._valEventHandler = (ValidationEventHandler)Delegate.Combine(this._valEventHandler, value);
			}
			remove
			{
				this.CheckReadOnly("ValidationEventHandler");
				this._valEventHandler = (ValidationEventHandler)Delegate.Remove(this._valEventHandler, value);
			}
		}

		// Token: 0x06001080 RID: 4224 RVA: 0x000ABBB8 File Offset: 0x000AA7B8
		public void Reset()
		{
			this.CheckReadOnly("Reset");
			this.Initialize();
		}

		// Token: 0x06001081 RID: 4225 RVA: 0x000ABBCC File Offset: 0x000AA7CC
		public XmlReaderSettings Clone()
		{
			XmlReaderSettings xmlReaderSettings = base.MemberwiseClone() as XmlReaderSettings;
			xmlReaderSettings.ReadOnly = false;
			return xmlReaderSettings;
		}

		// Token: 0x06001082 RID: 4226 RVA: 0x000ABBED File Offset: 0x000AA7ED
		internal ValidationEventHandler GetEventHandler()
		{
			return this._valEventHandler;
		}

		// Token: 0x06001083 RID: 4227 RVA: 0x000ABBF8 File Offset: 0x000AA7F8
		internal XmlReader CreateReader(string inputUri, XmlParserContext inputContext)
		{
			if (inputUri == null)
			{
				throw new ArgumentNullException("inputUri");
			}
			if (inputUri.Length == 0)
			{
				throw new ArgumentException(SR.XmlConvert_BadUri, "inputUri");
			}
			XmlResolver uriResolver = this.GetXmlResolver() ?? new XmlUrlResolver();
			XmlReader xmlReader = new XmlTextReaderImpl(inputUri, this, inputContext, uriResolver);
			if (this.ValidationType != ValidationType.None)
			{
				xmlReader = this.AddValidation(xmlReader);
			}
			if (this._useAsync)
			{
				xmlReader = XmlAsyncCheckReader.CreateAsyncCheckWrapper(xmlReader);
			}
			return xmlReader;
		}

		// Token: 0x06001084 RID: 4228 RVA: 0x000ABC68 File Offset: 0x000AA868
		internal XmlReader CreateReader(Stream input, Uri baseUri, string baseUriString, XmlParserContext inputContext)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (baseUriString == null)
			{
				if (baseUri == null)
				{
					baseUriString = string.Empty;
				}
				else
				{
					baseUriString = baseUri.ToString();
				}
			}
			XmlReader xmlReader = new XmlTextReaderImpl(input, null, 0, this, baseUri, baseUriString, inputContext, this._closeInput);
			if (this.ValidationType != ValidationType.None)
			{
				xmlReader = this.AddValidation(xmlReader);
			}
			if (this._useAsync)
			{
				xmlReader = XmlAsyncCheckReader.CreateAsyncCheckWrapper(xmlReader);
			}
			return xmlReader;
		}

		// Token: 0x06001085 RID: 4229 RVA: 0x000ABCD4 File Offset: 0x000AA8D4
		internal XmlReader CreateReader(TextReader input, string baseUriString, XmlParserContext inputContext)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (baseUriString == null)
			{
				baseUriString = string.Empty;
			}
			XmlReader xmlReader = new XmlTextReaderImpl(input, this, baseUriString, inputContext);
			if (this.ValidationType != ValidationType.None)
			{
				xmlReader = this.AddValidation(xmlReader);
			}
			if (this._useAsync)
			{
				xmlReader = XmlAsyncCheckReader.CreateAsyncCheckWrapper(xmlReader);
			}
			return xmlReader;
		}

		// Token: 0x06001086 RID: 4230 RVA: 0x000ABD23 File Offset: 0x000AA923
		internal XmlReader CreateReader(XmlReader reader)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			return this.AddValidationAndConformanceWrapper(reader);
		}

		// Token: 0x17000622 RID: 1570
		// (set) Token: 0x06001087 RID: 4231 RVA: 0x000ABD3A File Offset: 0x000AA93A
		internal bool ReadOnly
		{
			set
			{
				this._isReadOnly = value;
			}
		}

		// Token: 0x06001088 RID: 4232 RVA: 0x000ABD43 File Offset: 0x000AA943
		private void CheckReadOnly(string propertyName)
		{
			if (this._isReadOnly)
			{
				throw new XmlException(SR.Xml_ReadOnlyProperty, base.GetType().Name + "." + propertyName);
			}
		}

		// Token: 0x06001089 RID: 4233 RVA: 0x000ABD6E File Offset: 0x000AA96E
		private void Initialize()
		{
			this.Initialize(null);
		}

		// Token: 0x0600108A RID: 4234 RVA: 0x000ABD78 File Offset: 0x000AA978
		private void Initialize(XmlResolver resolver)
		{
			this._nameTable = null;
			this._xmlResolver = resolver;
			this._maxCharactersFromEntities = 10000000L;
			this._lineNumberOffset = 0;
			this._linePositionOffset = 0;
			this._checkCharacters = true;
			this._conformanceLevel = ConformanceLevel.Document;
			this._ignoreWhitespace = false;
			this._ignorePIs = false;
			this._ignoreComments = false;
			this._dtdProcessing = DtdProcessing.Prohibit;
			this._closeInput = false;
			this._maxCharactersInDocument = 0L;
			this._schemas = null;
			this._validationType = ValidationType.None;
			this._validationFlags = XmlSchemaValidationFlags.ProcessIdentityConstraints;
			this._validationFlags |= XmlSchemaValidationFlags.AllowXmlAttributes;
			this._useAsync = false;
			this._isReadOnly = false;
			this.IsXmlResolverSet = false;
		}

		// Token: 0x0600108B RID: 4235 RVA: 0x000ABE20 File Offset: 0x000AAA20
		internal XmlReader AddValidation(XmlReader reader)
		{
			XmlResolver xmlResolver = null;
			if (this._validationType == ValidationType.Schema)
			{
				xmlResolver = this.GetXmlResolver_CheckConfig();
				if (xmlResolver == null && !this.IsXmlResolverSet)
				{
					xmlResolver = new XmlUrlResolver();
				}
			}
			return this.AddValidationAndConformanceInternal(reader, xmlResolver, false);
		}

		// Token: 0x0600108C RID: 4236 RVA: 0x000ABE5C File Offset: 0x000AAA5C
		private XmlReader AddValidationAndConformanceWrapper(XmlReader reader)
		{
			XmlResolver resolver = null;
			if (this._validationType == ValidationType.Schema)
			{
				resolver = this.GetXmlResolver_CheckConfig();
			}
			return this.AddValidationAndConformanceInternal(reader, resolver, true);
		}

		// Token: 0x0600108D RID: 4237 RVA: 0x000ABE84 File Offset: 0x000AAA84
		private XmlReader AddValidationAndConformanceInternal(XmlReader reader, XmlResolver resolver, bool addConformanceWrapper)
		{
			if (this._validationType == ValidationType.None)
			{
				if (addConformanceWrapper)
				{
					reader = this.AddConformanceWrapper(reader);
				}
			}
			else
			{
				reader = this._addValidationFunc(reader, resolver, addConformanceWrapper);
			}
			return reader;
		}

		// Token: 0x0600108E RID: 4238 RVA: 0x000ABEAD File Offset: 0x000AAAAD
		private XmlReader AddValidationInternal(XmlReader reader, XmlResolver resolver, bool addConformanceWrapper)
		{
			if (this._validationType == ValidationType.DTD)
			{
				reader = this.CreateDtdValidatingReader(reader);
			}
			if (addConformanceWrapper)
			{
				reader = this.AddConformanceWrapper(reader);
			}
			if (this._validationType == ValidationType.Schema)
			{
				reader = new XsdValidatingReader(reader, this.GetXmlResolver_CheckConfig(), this);
			}
			return reader;
		}

		// Token: 0x0600108F RID: 4239 RVA: 0x000ABEE6 File Offset: 0x000AAAE6
		private XmlValidatingReaderImpl CreateDtdValidatingReader(XmlReader baseReader)
		{
			return new XmlValidatingReaderImpl(baseReader, this.GetEventHandler(), (this.ValidationFlags & XmlSchemaValidationFlags.ProcessIdentityConstraints) > XmlSchemaValidationFlags.None);
		}

		// Token: 0x06001090 RID: 4240 RVA: 0x000ABF00 File Offset: 0x000AAB00
		internal XmlReader AddConformanceWrapper(XmlReader baseReader)
		{
			XmlReaderSettings settings = baseReader.Settings;
			bool checkCharacters = false;
			bool ignoreWhitespace = false;
			bool ignoreComments = false;
			bool ignorePis = false;
			DtdProcessing dtdProcessing = (DtdProcessing)(-1);
			bool flag = false;
			if (settings == null)
			{
				if (this._conformanceLevel != ConformanceLevel.Auto && this._conformanceLevel != XmlReader.GetV1ConformanceLevel(baseReader))
				{
					throw new InvalidOperationException(SR.Format(SR.Xml_IncompatibleConformanceLevel, this._conformanceLevel.ToString()));
				}
				XmlTextReader xmlTextReader = baseReader as XmlTextReader;
				if (xmlTextReader == null)
				{
					XmlValidatingReader xmlValidatingReader = baseReader as XmlValidatingReader;
					if (xmlValidatingReader != null)
					{
						xmlTextReader = (XmlTextReader)xmlValidatingReader.Reader;
					}
				}
				if (this._ignoreWhitespace)
				{
					WhitespaceHandling whitespaceHandling = WhitespaceHandling.All;
					if (xmlTextReader != null)
					{
						whitespaceHandling = xmlTextReader.WhitespaceHandling;
					}
					if (whitespaceHandling == WhitespaceHandling.All)
					{
						ignoreWhitespace = true;
						flag = true;
					}
				}
				if (this._ignoreComments)
				{
					ignoreComments = true;
					flag = true;
				}
				if (this._ignorePIs)
				{
					ignorePis = true;
					flag = true;
				}
				DtdProcessing dtdProcessing2 = DtdProcessing.Parse;
				if (xmlTextReader != null)
				{
					dtdProcessing2 = xmlTextReader.DtdProcessing;
				}
				if ((this._dtdProcessing == DtdProcessing.Prohibit && dtdProcessing2 != DtdProcessing.Prohibit) || (this._dtdProcessing == DtdProcessing.Ignore && dtdProcessing2 == DtdProcessing.Parse))
				{
					dtdProcessing = this._dtdProcessing;
					flag = true;
				}
			}
			else
			{
				if (this._conformanceLevel != settings.ConformanceLevel && this._conformanceLevel != ConformanceLevel.Auto)
				{
					throw new InvalidOperationException(SR.Format(SR.Xml_IncompatibleConformanceLevel, this._conformanceLevel.ToString()));
				}
				if (this._checkCharacters && !settings.CheckCharacters)
				{
					checkCharacters = true;
					flag = true;
				}
				if (this._ignoreWhitespace && !settings.IgnoreWhitespace)
				{
					ignoreWhitespace = true;
					flag = true;
				}
				if (this._ignoreComments && !settings.IgnoreComments)
				{
					ignoreComments = true;
					flag = true;
				}
				if (this._ignorePIs && !settings.IgnoreProcessingInstructions)
				{
					ignorePis = true;
					flag = true;
				}
				if ((this._dtdProcessing == DtdProcessing.Prohibit && settings.DtdProcessing != DtdProcessing.Prohibit) || (this._dtdProcessing == DtdProcessing.Ignore && settings.DtdProcessing == DtdProcessing.Parse))
				{
					dtdProcessing = this._dtdProcessing;
					flag = true;
				}
			}
			if (!flag)
			{
				return baseReader;
			}
			IXmlNamespaceResolver xmlNamespaceResolver = baseReader as IXmlNamespaceResolver;
			if (xmlNamespaceResolver != null)
			{
				return new XmlCharCheckingReaderWithNS(baseReader, xmlNamespaceResolver, checkCharacters, ignoreWhitespace, ignoreComments, ignorePis, dtdProcessing);
			}
			return new XmlCharCheckingReader(baseReader, checkCharacters, ignoreWhitespace, ignoreComments, ignorePis, dtdProcessing);
		}

		// Token: 0x0400069F RID: 1695
		internal static readonly XmlReaderSettings s_defaultReaderSettings = new XmlReaderSettings
		{
			ReadOnly = true
		};

		// Token: 0x040006A0 RID: 1696
		private bool _useAsync;

		// Token: 0x040006A1 RID: 1697
		private XmlNameTable _nameTable;

		// Token: 0x040006A2 RID: 1698
		private XmlResolver _xmlResolver;

		// Token: 0x040006A3 RID: 1699
		private int _lineNumberOffset;

		// Token: 0x040006A4 RID: 1700
		private int _linePositionOffset;

		// Token: 0x040006A5 RID: 1701
		private ConformanceLevel _conformanceLevel;

		// Token: 0x040006A6 RID: 1702
		private bool _checkCharacters;

		// Token: 0x040006A7 RID: 1703
		private long _maxCharactersInDocument;

		// Token: 0x040006A8 RID: 1704
		private long _maxCharactersFromEntities;

		// Token: 0x040006A9 RID: 1705
		private bool _ignoreWhitespace;

		// Token: 0x040006AA RID: 1706
		private bool _ignorePIs;

		// Token: 0x040006AB RID: 1707
		private bool _ignoreComments;

		// Token: 0x040006AC RID: 1708
		private DtdProcessing _dtdProcessing;

		// Token: 0x040006AD RID: 1709
		private ValidationType _validationType;

		// Token: 0x040006AE RID: 1710
		private XmlSchemaValidationFlags _validationFlags;

		// Token: 0x040006AF RID: 1711
		private XmlSchemaSet _schemas;

		// Token: 0x040006B0 RID: 1712
		private ValidationEventHandler _valEventHandler;

		// Token: 0x040006B1 RID: 1713
		private bool _closeInput;

		// Token: 0x040006B2 RID: 1714
		private bool _isReadOnly;

		// Token: 0x040006B3 RID: 1715
		private XmlReaderSettings.AddValidationFunc _addValidationFunc;

		// Token: 0x02000160 RID: 352
		// (Invoke) Token: 0x06001093 RID: 4243
		private delegate XmlReader AddValidationFunc(XmlReader reader, XmlResolver resolver, bool addConformanceWrapper);
	}
}
