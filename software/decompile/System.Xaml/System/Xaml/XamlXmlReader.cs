using System;
using System.Collections.Generic;
using System.IO;
using System.Xaml.Schema;
using System.Xml;
using MS.Internal.Xaml;
using MS.Internal.Xaml.Context;
using MS.Internal.Xaml.Parser;

namespace System.Xaml
{
	// Token: 0x0200001D RID: 29
	public class XamlXmlReader : XamlReader, IXamlLineInfo
	{
		// Token: 0x0600010A RID: 266 RVA: 0x0001E7D2 File Offset: 0x0001D5D2
		public XamlXmlReader(XmlReader xmlReader)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			this.Initialize(xmlReader, null, null);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0001E7F1 File Offset: 0x0001D5F1
		public XamlXmlReader(XmlReader xmlReader, XamlXmlReaderSettings settings)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			this.Initialize(xmlReader, null, settings);
		}

		// Token: 0x0600010C RID: 268 RVA: 0x0001E810 File Offset: 0x0001D610
		public XamlXmlReader(XmlReader xmlReader, XamlSchemaContext schemaContext)
		{
			if (schemaContext == null)
			{
				throw new ArgumentNullException("schemaContext");
			}
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			this.Initialize(xmlReader, schemaContext, null);
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0001E83D File Offset: 0x0001D63D
		public XamlXmlReader(XmlReader xmlReader, XamlSchemaContext schemaContext, XamlXmlReaderSettings settings)
		{
			if (schemaContext == null)
			{
				throw new ArgumentNullException("schemaContext");
			}
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			this.Initialize(xmlReader, schemaContext, settings);
		}

		// Token: 0x0600010E RID: 270 RVA: 0x0001E86A File Offset: 0x0001D66A
		public XamlXmlReader(string fileName)
		{
			if (fileName == null)
			{
				throw new ArgumentNullException("fileName");
			}
			this.Initialize(this.CreateXmlReader(fileName, null), null, null);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x0001E890 File Offset: 0x0001D690
		public XamlXmlReader(string fileName, XamlXmlReaderSettings settings)
		{
			if (fileName == null)
			{
				throw new ArgumentNullException("fileName");
			}
			this.Initialize(this.CreateXmlReader(fileName, settings), null, settings);
		}

		// Token: 0x06000110 RID: 272 RVA: 0x0001E8B6 File Offset: 0x0001D6B6
		public XamlXmlReader(string fileName, XamlSchemaContext schemaContext)
		{
			if (fileName == null)
			{
				throw new ArgumentNullException("fileName");
			}
			if (schemaContext == null)
			{
				throw new ArgumentNullException("schemaContext");
			}
			this.Initialize(this.CreateXmlReader(fileName, null), schemaContext, null);
		}

		// Token: 0x06000111 RID: 273 RVA: 0x0001E8EA File Offset: 0x0001D6EA
		public XamlXmlReader(string fileName, XamlSchemaContext schemaContext, XamlXmlReaderSettings settings)
		{
			if (fileName == null)
			{
				throw new ArgumentNullException("fileName");
			}
			if (schemaContext == null)
			{
				throw new ArgumentNullException("schemaContext");
			}
			this.Initialize(this.CreateXmlReader(fileName, settings), schemaContext, settings);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x0001E920 File Offset: 0x0001D720
		private XmlReader CreateXmlReader(string fileName, XamlXmlReaderSettings settings)
		{
			bool closeInput = settings == null || settings.CloseInput;
			return XmlReader.Create(fileName, new XmlReaderSettings
			{
				CloseInput = closeInput,
				DtdProcessing = DtdProcessing.Prohibit
			});
		}

		// Token: 0x06000113 RID: 275 RVA: 0x0001E953 File Offset: 0x0001D753
		public XamlXmlReader(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			this.Initialize(this.CreateXmlReader(stream, null), null, null);
		}

		// Token: 0x06000114 RID: 276 RVA: 0x0001E979 File Offset: 0x0001D779
		public XamlXmlReader(Stream stream, XamlXmlReaderSettings settings)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			this.Initialize(this.CreateXmlReader(stream, settings), null, settings);
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0001E99F File Offset: 0x0001D79F
		public XamlXmlReader(Stream stream, XamlSchemaContext schemaContext)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (schemaContext == null)
			{
				throw new ArgumentNullException("schemaContext");
			}
			this.Initialize(this.CreateXmlReader(stream, null), schemaContext, null);
		}

		// Token: 0x06000116 RID: 278 RVA: 0x0001E9D3 File Offset: 0x0001D7D3
		public XamlXmlReader(Stream stream, XamlSchemaContext schemaContext, XamlXmlReaderSettings settings)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (schemaContext == null)
			{
				throw new ArgumentNullException("schemaContext");
			}
			this.Initialize(this.CreateXmlReader(stream, settings), schemaContext, settings);
		}

		// Token: 0x06000117 RID: 279 RVA: 0x0001EA08 File Offset: 0x0001D808
		private XmlReader CreateXmlReader(Stream stream, XamlXmlReaderSettings settings)
		{
			bool closeInput = settings != null && settings.CloseInput;
			return XmlReader.Create(stream, new XmlReaderSettings
			{
				CloseInput = closeInput,
				DtdProcessing = DtdProcessing.Prohibit
			});
		}

		// Token: 0x06000118 RID: 280 RVA: 0x0001EA3B File Offset: 0x0001D83B
		public XamlXmlReader(TextReader textReader)
		{
			if (textReader == null)
			{
				throw new ArgumentNullException("textReader");
			}
			this.Initialize(this.CreateXmlReader(textReader, null), null, null);
		}

		// Token: 0x06000119 RID: 281 RVA: 0x0001EA61 File Offset: 0x0001D861
		public XamlXmlReader(TextReader textReader, XamlXmlReaderSettings settings)
		{
			if (textReader == null)
			{
				throw new ArgumentNullException("textReader");
			}
			this.Initialize(this.CreateXmlReader(textReader, settings), null, settings);
		}

		// Token: 0x0600011A RID: 282 RVA: 0x0001EA87 File Offset: 0x0001D887
		public XamlXmlReader(TextReader textReader, XamlSchemaContext schemaContext)
		{
			if (textReader == null)
			{
				throw new ArgumentNullException("textReader");
			}
			if (schemaContext == null)
			{
				throw new ArgumentNullException("schemaContext");
			}
			this.Initialize(this.CreateXmlReader(textReader, null), schemaContext, null);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x0001EABB File Offset: 0x0001D8BB
		public XamlXmlReader(TextReader textReader, XamlSchemaContext schemaContext, XamlXmlReaderSettings settings)
		{
			if (textReader == null)
			{
				throw new ArgumentNullException("textReader");
			}
			if (schemaContext == null)
			{
				throw new ArgumentNullException("schemaContext");
			}
			this.Initialize(this.CreateXmlReader(textReader, settings), schemaContext, settings);
		}

		// Token: 0x0600011C RID: 284 RVA: 0x0001EAF0 File Offset: 0x0001D8F0
		private XmlReader CreateXmlReader(TextReader textReader, XamlXmlReaderSettings settings)
		{
			bool closeInput = settings != null && settings.CloseInput;
			return XmlReader.Create(textReader, new XmlReaderSettings
			{
				CloseInput = closeInput,
				DtdProcessing = DtdProcessing.Prohibit
			});
		}

		// Token: 0x0600011D RID: 285 RVA: 0x0001EB24 File Offset: 0x0001D924
		private void Initialize(XmlReader givenXmlReader, XamlSchemaContext schemaContext, XamlXmlReaderSettings settings)
		{
			this._mergedSettings = ((settings == null) ? new XamlXmlReaderSettings() : new XamlXmlReaderSettings(settings));
			XmlReader xmlReader;
			if (!this._mergedSettings.SkipXmlCompatibilityProcessing)
			{
				xmlReader = new XmlCompatibilityReader(givenXmlReader, new IsXmlNamespaceSupportedCallback(this.IsXmlNamespaceSupported))
				{
					Normalization = true
				};
			}
			else
			{
				xmlReader = givenXmlReader;
			}
			if (!string.IsNullOrEmpty(xmlReader.BaseURI))
			{
				this._mergedSettings.BaseUri = new Uri(xmlReader.BaseURI);
			}
			if (xmlReader.XmlSpace == XmlSpace.Preserve)
			{
				this._mergedSettings.XmlSpacePreserve = true;
			}
			if (!string.IsNullOrEmpty(xmlReader.XmlLang))
			{
				this._mergedSettings.XmlLang = xmlReader.XmlLang;
			}
			IXmlNamespaceResolver xmlNamespaceResolver = xmlReader as IXmlNamespaceResolver;
			Dictionary<string, string> dictionary = null;
			if (xmlNamespaceResolver != null)
			{
				IDictionary<string, string> namespacesInScope = xmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope.Local);
				if (namespacesInScope != null)
				{
					foreach (KeyValuePair<string, string> keyValuePair in namespacesInScope)
					{
						if (dictionary == null)
						{
							dictionary = new Dictionary<string, string>();
						}
						dictionary[keyValuePair.Key] = keyValuePair.Value;
					}
				}
			}
			if (schemaContext == null)
			{
				schemaContext = new XamlSchemaContext();
			}
			this._endOfStreamNode = new XamlNode(XamlNode.InternalNodeType.EndOfStream);
			this._context = new XamlParserContext(schemaContext, this._mergedSettings.LocalAssembly);
			this._context.AllowProtectedMembersOnRoot = this._mergedSettings.AllowProtectedMembersOnRoot;
			this._context.AddNamespacePrefix("xml", "http://www.w3.org/XML/1998/namespace");
			Func<string, string> xmlNamespaceResolver2 = new Func<string, string>(xmlReader.LookupNamespace);
			this._context.XmlNamespaceResolver = xmlNamespaceResolver2;
			XamlScanner scanner = new XamlScanner(this._context, xmlReader, this._mergedSettings);
			XamlPullParser parser = new XamlPullParser(this._context, scanner, this._mergedSettings);
			this._nodeStream = new NodeStreamSorter(this._context, parser, this._mergedSettings, dictionary);
			this._current = new XamlNode(XamlNode.InternalNodeType.StartOfStream);
			this._currentLineInfo = new LineInfo(0, 0);
		}

		// Token: 0x0600011E RID: 286 RVA: 0x0001ED08 File Offset: 0x0001DB08
		public override bool Read()
		{
			this.ThrowIfDisposed();
			while (this._nodeStream.MoveNext())
			{
				this._current = this._nodeStream.Current;
				if (this._current.NodeType == XamlNodeType.None)
				{
					if (this._current.LineInfo != null)
					{
						this._currentLineInfo = this._current.LineInfo;
					}
					else if (this._current.IsEof)
					{
						goto IL_7B;
					}
				}
				if (this._current.NodeType == XamlNodeType.None)
				{
					continue;
				}
				IL_7B:
				return !this.IsEof;
			}
			this._current = this._endOfStreamNode;
			goto IL_7B;
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600011F RID: 287 RVA: 0x0001ED99 File Offset: 0x0001DB99
		public override XamlNodeType NodeType
		{
			get
			{
				return this._current.NodeType;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000120 RID: 288 RVA: 0x0001EDA6 File Offset: 0x0001DBA6
		public override bool IsEof
		{
			get
			{
				return this._current.IsEof;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000121 RID: 289 RVA: 0x0001EDB3 File Offset: 0x0001DBB3
		public override NamespaceDeclaration Namespace
		{
			get
			{
				return this._current.NamespaceDeclaration;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000122 RID: 290 RVA: 0x0001EDC0 File Offset: 0x0001DBC0
		public override XamlType Type
		{
			get
			{
				return this._current.XamlType;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000123 RID: 291 RVA: 0x0001EDCD File Offset: 0x0001DBCD
		public override object Value
		{
			get
			{
				return this._current.Value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000124 RID: 292 RVA: 0x0001EDDA File Offset: 0x0001DBDA
		public override XamlMember Member
		{
			get
			{
				return this._current.Member;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000125 RID: 293 RVA: 0x0001EDE7 File Offset: 0x0001DBE7
		public override XamlSchemaContext SchemaContext
		{
			get
			{
				return this._context.SchemaContext;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000126 RID: 294 RVA: 0x0001EDF4 File Offset: 0x0001DBF4
		public bool HasLineInfo
		{
			get
			{
				return this._mergedSettings.ProvideLineInfo;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000127 RID: 295 RVA: 0x0001EE01 File Offset: 0x0001DC01
		public int LineNumber
		{
			get
			{
				return this._currentLineInfo.LineNumber;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000128 RID: 296 RVA: 0x0001EE0E File Offset: 0x0001DC0E
		public int LinePosition
		{
			get
			{
				return this._currentLineInfo.LinePosition;
			}
		}

		// Token: 0x06000129 RID: 297 RVA: 0x0001EE1B File Offset: 0x0001DC1B
		private void ThrowIfDisposed()
		{
			if (base.IsDisposed)
			{
				throw new ObjectDisposedException("XamlXmlReader");
			}
		}

		// Token: 0x0600012A RID: 298 RVA: 0x0001EE30 File Offset: 0x0001DC30
		internal bool IsXmlNamespaceSupported(string xmlNamespace, out string newXmlNamespace)
		{
			string clrNs;
			string fullName;
			if (this._mergedSettings.LocalAssembly != null && ClrNamespaceUriParser.TryParseUri(xmlNamespace, out clrNs, out fullName) && string.IsNullOrEmpty(fullName))
			{
				fullName = this._mergedSettings.LocalAssembly.FullName;
				newXmlNamespace = ClrNamespaceUriParser.GetUri(clrNs, fullName);
				return true;
			}
			bool result = this._context.SchemaContext.TryGetCompatibleXamlNamespace(xmlNamespace, out newXmlNamespace);
			if (newXmlNamespace == null)
			{
				newXmlNamespace = string.Empty;
			}
			return result;
		}

		// Token: 0x0400019F RID: 415
		private XamlParserContext _context;

		// Token: 0x040001A0 RID: 416
		private IEnumerator<XamlNode> _nodeStream;

		// Token: 0x040001A1 RID: 417
		private XamlNode _current;

		// Token: 0x040001A2 RID: 418
		private LineInfo _currentLineInfo;

		// Token: 0x040001A3 RID: 419
		private XamlNode _endOfStreamNode;

		// Token: 0x040001A4 RID: 420
		private XamlXmlReaderSettings _mergedSettings;
	}
}
