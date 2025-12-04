using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml.Xsl.Runtime;

namespace System.Xml
{
	// Token: 0x0200021E RID: 542
	[NullableContext(1)]
	[Nullable(0)]
	public sealed class XmlWriterSettings
	{
		// Token: 0x060016C6 RID: 5830 RVA: 0x000DD086 File Offset: 0x000DBC86
		public XmlWriterSettings()
		{
			this.Initialize();
		}

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x060016C7 RID: 5831 RVA: 0x000DD09F File Offset: 0x000DBC9F
		// (set) Token: 0x060016C8 RID: 5832 RVA: 0x000DD0A7 File Offset: 0x000DBCA7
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

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x060016C9 RID: 5833 RVA: 0x000DD0BB File Offset: 0x000DBCBB
		// (set) Token: 0x060016CA RID: 5834 RVA: 0x000DD0C3 File Offset: 0x000DBCC3
		public Encoding Encoding
		{
			get
			{
				return this._encoding;
			}
			[MemberNotNull("_encoding")]
			set
			{
				this.CheckReadOnly("Encoding");
				this._encoding = value;
			}
		}

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x060016CB RID: 5835 RVA: 0x000DD0D7 File Offset: 0x000DBCD7
		// (set) Token: 0x060016CC RID: 5836 RVA: 0x000DD0DF File Offset: 0x000DBCDF
		public bool OmitXmlDeclaration
		{
			get
			{
				return this._omitXmlDecl;
			}
			set
			{
				this.CheckReadOnly("OmitXmlDeclaration");
				this._omitXmlDecl = value;
			}
		}

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x060016CD RID: 5837 RVA: 0x000DD0F3 File Offset: 0x000DBCF3
		// (set) Token: 0x060016CE RID: 5838 RVA: 0x000DD0FB File Offset: 0x000DBCFB
		public NewLineHandling NewLineHandling
		{
			get
			{
				return this._newLineHandling;
			}
			set
			{
				this.CheckReadOnly("NewLineHandling");
				if (value > NewLineHandling.None)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._newLineHandling = value;
			}
		}

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x060016CF RID: 5839 RVA: 0x000DD11E File Offset: 0x000DBD1E
		// (set) Token: 0x060016D0 RID: 5840 RVA: 0x000DD126 File Offset: 0x000DBD26
		public string NewLineChars
		{
			get
			{
				return this._newLineChars;
			}
			[MemberNotNull("_newLineChars")]
			set
			{
				this.CheckReadOnly("NewLineChars");
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._newLineChars = value;
			}
		}

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x060016D1 RID: 5841 RVA: 0x000DD148 File Offset: 0x000DBD48
		// (set) Token: 0x060016D2 RID: 5842 RVA: 0x000DD153 File Offset: 0x000DBD53
		public bool Indent
		{
			get
			{
				return this._indent == TriState.True;
			}
			set
			{
				this.CheckReadOnly("Indent");
				this._indent = (value ? TriState.True : TriState.False);
			}
		}

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x060016D3 RID: 5843 RVA: 0x000DD16D File Offset: 0x000DBD6D
		// (set) Token: 0x060016D4 RID: 5844 RVA: 0x000DD175 File Offset: 0x000DBD75
		public string IndentChars
		{
			get
			{
				return this._indentChars;
			}
			[MemberNotNull("_indentChars")]
			set
			{
				this.CheckReadOnly("IndentChars");
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._indentChars = value;
			}
		}

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x060016D5 RID: 5845 RVA: 0x000DD197 File Offset: 0x000DBD97
		// (set) Token: 0x060016D6 RID: 5846 RVA: 0x000DD19F File Offset: 0x000DBD9F
		public bool NewLineOnAttributes
		{
			get
			{
				return this._newLineOnAttributes;
			}
			set
			{
				this.CheckReadOnly("NewLineOnAttributes");
				this._newLineOnAttributes = value;
			}
		}

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x060016D7 RID: 5847 RVA: 0x000DD1B3 File Offset: 0x000DBDB3
		// (set) Token: 0x060016D8 RID: 5848 RVA: 0x000DD1BB File Offset: 0x000DBDBB
		public bool CloseOutput
		{
			get
			{
				return this._closeOutput;
			}
			set
			{
				this.CheckReadOnly("CloseOutput");
				this._closeOutput = value;
			}
		}

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x060016D9 RID: 5849 RVA: 0x000DD1CF File Offset: 0x000DBDCF
		// (set) Token: 0x060016DA RID: 5850 RVA: 0x000DD1D7 File Offset: 0x000DBDD7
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

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x060016DB RID: 5851 RVA: 0x000DD1FA File Offset: 0x000DBDFA
		// (set) Token: 0x060016DC RID: 5852 RVA: 0x000DD202 File Offset: 0x000DBE02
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

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x060016DD RID: 5853 RVA: 0x000DD216 File Offset: 0x000DBE16
		// (set) Token: 0x060016DE RID: 5854 RVA: 0x000DD21E File Offset: 0x000DBE1E
		public NamespaceHandling NamespaceHandling
		{
			get
			{
				return this._namespaceHandling;
			}
			set
			{
				this.CheckReadOnly("NamespaceHandling");
				if (value > NamespaceHandling.OmitDuplicates)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._namespaceHandling = value;
			}
		}

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x060016DF RID: 5855 RVA: 0x000DD241 File Offset: 0x000DBE41
		// (set) Token: 0x060016E0 RID: 5856 RVA: 0x000DD249 File Offset: 0x000DBE49
		public bool WriteEndDocumentOnClose
		{
			get
			{
				return this._writeEndDocumentOnClose;
			}
			set
			{
				this.CheckReadOnly("WriteEndDocumentOnClose");
				this._writeEndDocumentOnClose = value;
			}
		}

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x060016E1 RID: 5857 RVA: 0x000DD25D File Offset: 0x000DBE5D
		// (set) Token: 0x060016E2 RID: 5858 RVA: 0x000DD265 File Offset: 0x000DBE65
		public XmlOutputMethod OutputMethod
		{
			get
			{
				return this._outputMethod;
			}
			internal set
			{
				this._outputMethod = value;
			}
		}

		// Token: 0x060016E3 RID: 5859 RVA: 0x000DD26E File Offset: 0x000DBE6E
		public void Reset()
		{
			this.CheckReadOnly("Reset");
			this.Initialize();
		}

		// Token: 0x060016E4 RID: 5860 RVA: 0x000DD284 File Offset: 0x000DBE84
		public XmlWriterSettings Clone()
		{
			XmlWriterSettings xmlWriterSettings = base.MemberwiseClone() as XmlWriterSettings;
			xmlWriterSettings._cdataSections = new List<XmlQualifiedName>(this._cdataSections);
			xmlWriterSettings._isReadOnly = false;
			return xmlWriterSettings;
		}

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x060016E5 RID: 5861 RVA: 0x000DD2B6 File Offset: 0x000DBEB6
		internal List<XmlQualifiedName> CDataSectionElements
		{
			get
			{
				return this._cdataSections;
			}
		}

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x060016E6 RID: 5862 RVA: 0x000DD2BE File Offset: 0x000DBEBE
		// (set) Token: 0x060016E7 RID: 5863 RVA: 0x000DD2C6 File Offset: 0x000DBEC6
		public bool DoNotEscapeUriAttributes
		{
			get
			{
				return this._doNotEscapeUriAttributes;
			}
			set
			{
				this.CheckReadOnly("DoNotEscapeUriAttributes");
				this._doNotEscapeUriAttributes = value;
			}
		}

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x060016E8 RID: 5864 RVA: 0x000DD2DA File Offset: 0x000DBEDA
		// (set) Token: 0x060016E9 RID: 5865 RVA: 0x000DD2E2 File Offset: 0x000DBEE2
		internal bool MergeCDataSections
		{
			get
			{
				return this._mergeCDataSections;
			}
			set
			{
				this.CheckReadOnly("MergeCDataSections");
				this._mergeCDataSections = value;
			}
		}

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x060016EA RID: 5866 RVA: 0x000DD2F6 File Offset: 0x000DBEF6
		// (set) Token: 0x060016EB RID: 5867 RVA: 0x000DD2FE File Offset: 0x000DBEFE
		[Nullable(2)]
		internal string MediaType
		{
			get
			{
				return this._mediaType;
			}
			set
			{
				this.CheckReadOnly("MediaType");
				this._mediaType = value;
			}
		}

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x060016EC RID: 5868 RVA: 0x000DD312 File Offset: 0x000DBF12
		// (set) Token: 0x060016ED RID: 5869 RVA: 0x000DD31A File Offset: 0x000DBF1A
		[Nullable(2)]
		internal string DocTypeSystem
		{
			get
			{
				return this._docTypeSystem;
			}
			set
			{
				this.CheckReadOnly("DocTypeSystem");
				this._docTypeSystem = value;
			}
		}

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x060016EE RID: 5870 RVA: 0x000DD32E File Offset: 0x000DBF2E
		// (set) Token: 0x060016EF RID: 5871 RVA: 0x000DD336 File Offset: 0x000DBF36
		[Nullable(2)]
		internal string DocTypePublic
		{
			get
			{
				return this._docTypePublic;
			}
			set
			{
				this.CheckReadOnly("DocTypePublic");
				this._docTypePublic = value;
			}
		}

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x060016F0 RID: 5872 RVA: 0x000DD34A File Offset: 0x000DBF4A
		// (set) Token: 0x060016F1 RID: 5873 RVA: 0x000DD352 File Offset: 0x000DBF52
		internal XmlStandalone Standalone
		{
			get
			{
				return this._standalone;
			}
			set
			{
				this.CheckReadOnly("Standalone");
				this._standalone = value;
			}
		}

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x060016F2 RID: 5874 RVA: 0x000DD366 File Offset: 0x000DBF66
		// (set) Token: 0x060016F3 RID: 5875 RVA: 0x000DD36E File Offset: 0x000DBF6E
		internal bool AutoXmlDeclaration
		{
			get
			{
				return this._autoXmlDecl;
			}
			set
			{
				this.CheckReadOnly("AutoXmlDeclaration");
				this._autoXmlDecl = value;
			}
		}

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x060016F4 RID: 5876 RVA: 0x000DD382 File Offset: 0x000DBF82
		// (set) Token: 0x060016F5 RID: 5877 RVA: 0x000DD38A File Offset: 0x000DBF8A
		internal TriState IndentInternal
		{
			get
			{
				return this._indent;
			}
			set
			{
				this._indent = value;
			}
		}

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x060016F6 RID: 5878 RVA: 0x000DD393 File Offset: 0x000DBF93
		internal bool IsQuerySpecific
		{
			get
			{
				return this._cdataSections.Count != 0 || this._docTypePublic != null || this._docTypeSystem != null || this._standalone == XmlStandalone.Yes;
			}
		}

		// Token: 0x060016F7 RID: 5879 RVA: 0x000DD3C0 File Offset: 0x000DBFC0
		internal XmlWriter CreateWriter(string outputFileName)
		{
			if (outputFileName == null)
			{
				throw new ArgumentNullException("outputFileName");
			}
			XmlWriterSettings xmlWriterSettings = this;
			if (!xmlWriterSettings.CloseOutput)
			{
				xmlWriterSettings = xmlWriterSettings.Clone();
				xmlWriterSettings.CloseOutput = true;
			}
			FileStream fileStream = null;
			XmlWriter result;
			try
			{
				fileStream = new FileStream(outputFileName, FileMode.Create, FileAccess.Write, FileShare.Read, 4096, this._useAsync);
				result = xmlWriterSettings.CreateWriter(fileStream);
			}
			catch
			{
				if (fileStream != null)
				{
					fileStream.Dispose();
				}
				throw;
			}
			return result;
		}

		// Token: 0x060016F8 RID: 5880 RVA: 0x000DD434 File Offset: 0x000DC034
		internal XmlWriter CreateWriter(Stream output)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			XmlWriter xmlWriter;
			if (this.Encoding.WebName == "utf-8")
			{
				switch (this.OutputMethod)
				{
				case XmlOutputMethod.Xml:
					if (this.Indent)
					{
						xmlWriter = new XmlUtf8RawTextWriterIndent(output, this);
					}
					else
					{
						xmlWriter = new XmlUtf8RawTextWriter(output, this);
					}
					break;
				case XmlOutputMethod.Html:
					if (this.Indent)
					{
						xmlWriter = new HtmlUtf8RawTextWriterIndent(output, this);
					}
					else
					{
						xmlWriter = new HtmlUtf8RawTextWriter(output, this);
					}
					break;
				case XmlOutputMethod.Text:
					xmlWriter = new TextUtf8RawTextWriter(output, this);
					break;
				case XmlOutputMethod.AutoDetect:
					xmlWriter = new XmlAutoDetectWriter(output, this);
					break;
				default:
					return null;
				}
			}
			else
			{
				switch (this.OutputMethod)
				{
				case XmlOutputMethod.Xml:
					if (this.Indent)
					{
						xmlWriter = new XmlEncodedRawTextWriterIndent(output, this);
					}
					else
					{
						xmlWriter = new XmlEncodedRawTextWriter(output, this);
					}
					break;
				case XmlOutputMethod.Html:
					if (this.Indent)
					{
						xmlWriter = new HtmlEncodedRawTextWriterIndent(output, this);
					}
					else
					{
						xmlWriter = new HtmlEncodedRawTextWriter(output, this);
					}
					break;
				case XmlOutputMethod.Text:
					xmlWriter = new TextEncodedRawTextWriter(output, this);
					break;
				case XmlOutputMethod.AutoDetect:
					xmlWriter = new XmlAutoDetectWriter(output, this);
					break;
				default:
					return null;
				}
			}
			if (this.OutputMethod != XmlOutputMethod.AutoDetect && this.IsQuerySpecific)
			{
				xmlWriter = new QueryOutputWriter((XmlRawWriter)xmlWriter, this);
			}
			xmlWriter = new XmlWellFormedWriter(xmlWriter, this);
			if (this._useAsync)
			{
				xmlWriter = new XmlAsyncCheckWriter(xmlWriter);
			}
			return xmlWriter;
		}

		// Token: 0x060016F9 RID: 5881 RVA: 0x000DD584 File Offset: 0x000DC184
		internal XmlWriter CreateWriter(TextWriter output)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			XmlWriter xmlWriter;
			switch (this.OutputMethod)
			{
			case XmlOutputMethod.Xml:
				if (this.Indent)
				{
					xmlWriter = new XmlEncodedRawTextWriterIndent(output, this);
				}
				else
				{
					xmlWriter = new XmlEncodedRawTextWriter(output, this);
				}
				break;
			case XmlOutputMethod.Html:
				if (this.Indent)
				{
					xmlWriter = new HtmlEncodedRawTextWriterIndent(output, this);
				}
				else
				{
					xmlWriter = new HtmlEncodedRawTextWriter(output, this);
				}
				break;
			case XmlOutputMethod.Text:
				xmlWriter = new TextEncodedRawTextWriter(output, this);
				break;
			case XmlOutputMethod.AutoDetect:
				xmlWriter = new XmlAutoDetectWriter(output, this);
				break;
			default:
				return null;
			}
			if (this.OutputMethod != XmlOutputMethod.AutoDetect && this.IsQuerySpecific)
			{
				xmlWriter = new QueryOutputWriter((XmlRawWriter)xmlWriter, this);
			}
			xmlWriter = new XmlWellFormedWriter(xmlWriter, this);
			if (this._useAsync)
			{
				xmlWriter = new XmlAsyncCheckWriter(xmlWriter);
			}
			return xmlWriter;
		}

		// Token: 0x060016FA RID: 5882 RVA: 0x000DD642 File Offset: 0x000DC242
		internal XmlWriter CreateWriter(XmlWriter output)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			return this.AddConformanceWrapper(output);
		}

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x060016FB RID: 5883 RVA: 0x000DD659 File Offset: 0x000DC259
		// (set) Token: 0x060016FC RID: 5884 RVA: 0x000DD661 File Offset: 0x000DC261
		internal bool ReadOnly
		{
			get
			{
				return this._isReadOnly;
			}
			set
			{
				this._isReadOnly = value;
			}
		}

		// Token: 0x060016FD RID: 5885 RVA: 0x000DD66A File Offset: 0x000DC26A
		private void CheckReadOnly(string propertyName)
		{
			if (this._isReadOnly)
			{
				throw new XmlException(SR.Xml_ReadOnlyProperty, base.GetType().Name + "." + propertyName);
			}
		}

		// Token: 0x060016FE RID: 5886 RVA: 0x000DD698 File Offset: 0x000DC298
		[MemberNotNull("_encoding")]
		[MemberNotNull("_newLineChars")]
		[MemberNotNull("_indentChars")]
		private void Initialize()
		{
			this._encoding = Encoding.UTF8;
			this._omitXmlDecl = false;
			this._newLineHandling = NewLineHandling.Replace;
			this._newLineChars = Environment.NewLine;
			this._indent = TriState.Unknown;
			this._indentChars = "  ";
			this._newLineOnAttributes = false;
			this._closeOutput = false;
			this._namespaceHandling = NamespaceHandling.Default;
			this._conformanceLevel = ConformanceLevel.Document;
			this._checkCharacters = true;
			this._writeEndDocumentOnClose = true;
			this._outputMethod = XmlOutputMethod.Xml;
			this._cdataSections.Clear();
			this._mergeCDataSections = false;
			this._mediaType = null;
			this._docTypeSystem = null;
			this._docTypePublic = null;
			this._standalone = XmlStandalone.Omit;
			this._doNotEscapeUriAttributes = false;
			this._useAsync = false;
			this._isReadOnly = false;
		}

		// Token: 0x060016FF RID: 5887 RVA: 0x000DD750 File Offset: 0x000DC350
		private XmlWriter AddConformanceWrapper(XmlWriter baseWriter)
		{
			ConformanceLevel conformanceLevel = ConformanceLevel.Auto;
			XmlWriterSettings settings = baseWriter.Settings;
			bool flag = false;
			bool checkNames = false;
			bool flag2 = false;
			bool flag3 = false;
			if (settings == null)
			{
				if (this._newLineHandling == NewLineHandling.Replace)
				{
					flag2 = true;
					flag3 = true;
				}
				if (this._checkCharacters)
				{
					flag = true;
					flag3 = true;
				}
			}
			else
			{
				if (this._conformanceLevel != settings.ConformanceLevel)
				{
					conformanceLevel = this.ConformanceLevel;
					flag3 = true;
				}
				if (this._checkCharacters && !settings.CheckCharacters)
				{
					flag = true;
					checkNames = (conformanceLevel == ConformanceLevel.Auto);
					flag3 = true;
				}
				if (this._newLineHandling == NewLineHandling.Replace && settings.NewLineHandling == NewLineHandling.None)
				{
					flag2 = true;
					flag3 = true;
				}
			}
			XmlWriter xmlWriter = baseWriter;
			if (flag3)
			{
				if (conformanceLevel != ConformanceLevel.Auto)
				{
					xmlWriter = new XmlWellFormedWriter(xmlWriter, this);
				}
				if (flag || flag2)
				{
					xmlWriter = new XmlCharCheckingWriter(xmlWriter, flag, checkNames, flag2, this.NewLineChars);
				}
			}
			if (this.IsQuerySpecific && (settings == null || !settings.IsQuerySpecific))
			{
				xmlWriter = new QueryOutputWriterV1(xmlWriter, this);
			}
			return xmlWriter;
		}

		// Token: 0x06001700 RID: 5888 RVA: 0x000DD828 File Offset: 0x000DC428
		internal void GetObjectData(XmlQueryDataWriter writer)
		{
			writer.Write(this.Encoding.CodePage);
			writer.Write(this.OmitXmlDeclaration);
			writer.Write((sbyte)this.NewLineHandling);
			writer.WriteStringQ(this.NewLineChars);
			writer.Write((sbyte)this.IndentInternal);
			writer.WriteStringQ(this.IndentChars);
			writer.Write(this.NewLineOnAttributes);
			writer.Write(this.CloseOutput);
			writer.Write((sbyte)this.ConformanceLevel);
			writer.Write(this.CheckCharacters);
			writer.Write((sbyte)this._outputMethod);
			writer.Write(this._cdataSections.Count);
			foreach (XmlQualifiedName xmlQualifiedName in this._cdataSections)
			{
				writer.Write(xmlQualifiedName.Name);
				writer.Write(xmlQualifiedName.Namespace);
			}
			writer.Write(this._mergeCDataSections);
			writer.WriteStringQ(this._mediaType);
			writer.WriteStringQ(this._docTypeSystem);
			writer.WriteStringQ(this._docTypePublic);
			writer.Write((sbyte)this._standalone);
			writer.Write(this._autoXmlDecl);
			writer.Write(this.ReadOnly);
		}

		// Token: 0x06001701 RID: 5889 RVA: 0x000DD980 File Offset: 0x000DC580
		internal XmlWriterSettings(XmlQueryDataReader reader)
		{
			this.Encoding = Encoding.GetEncoding(reader.ReadInt32());
			this.OmitXmlDeclaration = reader.ReadBoolean();
			this.NewLineHandling = (NewLineHandling)reader.ReadSByte(0, 2);
			this.NewLineChars = reader.ReadStringQ();
			this.IndentInternal = (TriState)reader.ReadSByte(-1, 1);
			this.IndentChars = reader.ReadStringQ();
			this.NewLineOnAttributes = reader.ReadBoolean();
			this.CloseOutput = reader.ReadBoolean();
			this.ConformanceLevel = (ConformanceLevel)reader.ReadSByte(0, 2);
			this.CheckCharacters = reader.ReadBoolean();
			this._outputMethod = (XmlOutputMethod)reader.ReadSByte(0, 3);
			int num = reader.ReadInt32();
			this._cdataSections = new List<XmlQualifiedName>(num);
			for (int i = 0; i < num; i++)
			{
				this._cdataSections.Add(new XmlQualifiedName(reader.ReadString(), reader.ReadString()));
			}
			this._mergeCDataSections = reader.ReadBoolean();
			this._mediaType = reader.ReadStringQ();
			this._docTypeSystem = reader.ReadStringQ();
			this._docTypePublic = reader.ReadStringQ();
			this.Standalone = (XmlStandalone)reader.ReadSByte(0, 2);
			this._autoXmlDecl = reader.ReadBoolean();
			this.ReadOnly = reader.ReadBoolean();
		}

		// Token: 0x04000C1E RID: 3102
		internal static readonly XmlWriterSettings s_defaultWriterSettings = new XmlWriterSettings
		{
			ReadOnly = true
		};

		// Token: 0x04000C1F RID: 3103
		private bool _useAsync;

		// Token: 0x04000C20 RID: 3104
		private Encoding _encoding;

		// Token: 0x04000C21 RID: 3105
		private bool _omitXmlDecl;

		// Token: 0x04000C22 RID: 3106
		private NewLineHandling _newLineHandling;

		// Token: 0x04000C23 RID: 3107
		private string _newLineChars;

		// Token: 0x04000C24 RID: 3108
		private TriState _indent;

		// Token: 0x04000C25 RID: 3109
		private string _indentChars;

		// Token: 0x04000C26 RID: 3110
		private bool _newLineOnAttributes;

		// Token: 0x04000C27 RID: 3111
		private bool _closeOutput;

		// Token: 0x04000C28 RID: 3112
		private NamespaceHandling _namespaceHandling;

		// Token: 0x04000C29 RID: 3113
		private ConformanceLevel _conformanceLevel;

		// Token: 0x04000C2A RID: 3114
		private bool _checkCharacters;

		// Token: 0x04000C2B RID: 3115
		private bool _writeEndDocumentOnClose;

		// Token: 0x04000C2C RID: 3116
		private XmlOutputMethod _outputMethod;

		// Token: 0x04000C2D RID: 3117
		private List<XmlQualifiedName> _cdataSections = new List<XmlQualifiedName>();

		// Token: 0x04000C2E RID: 3118
		private bool _doNotEscapeUriAttributes;

		// Token: 0x04000C2F RID: 3119
		private bool _mergeCDataSections;

		// Token: 0x04000C30 RID: 3120
		private string _mediaType;

		// Token: 0x04000C31 RID: 3121
		private string _docTypeSystem;

		// Token: 0x04000C32 RID: 3122
		private string _docTypePublic;

		// Token: 0x04000C33 RID: 3123
		private XmlStandalone _standalone;

		// Token: 0x04000C34 RID: 3124
		private bool _autoXmlDecl;

		// Token: 0x04000C35 RID: 3125
		private bool _isReadOnly;
	}
}
