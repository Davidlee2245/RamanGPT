using System;
using System.IO;

namespace System.Xml.Xsl
{
	// Token: 0x020003ED RID: 1005
	internal class QueryReaderSettings
	{
		// Token: 0x0600296A RID: 10602 RVA: 0x00141494 File Offset: 0x00140094
		public QueryReaderSettings(XmlNameTable xmlNameTable)
		{
			this._xmlReaderSettings = new XmlReaderSettings();
			this._xmlReaderSettings.NameTable = xmlNameTable;
			this._xmlReaderSettings.ConformanceLevel = ConformanceLevel.Document;
			this._xmlReaderSettings.XmlResolver = null;
			this._xmlReaderSettings.DtdProcessing = DtdProcessing.Prohibit;
			this._xmlReaderSettings.CloseInput = true;
		}

		// Token: 0x0600296B RID: 10603 RVA: 0x001414F0 File Offset: 0x001400F0
		public QueryReaderSettings(XmlReader reader)
		{
			XmlValidatingReader xmlValidatingReader = reader as XmlValidatingReader;
			if (xmlValidatingReader != null)
			{
				this._validatingReader = true;
				reader = xmlValidatingReader.Impl.Reader;
			}
			this._xmlReaderSettings = reader.Settings;
			if (this._xmlReaderSettings != null)
			{
				this._xmlReaderSettings = this._xmlReaderSettings.Clone();
				this._xmlReaderSettings.NameTable = reader.NameTable;
				this._xmlReaderSettings.CloseInput = true;
				this._xmlReaderSettings.LineNumberOffset = 0;
				this._xmlReaderSettings.LinePositionOffset = 0;
				XmlTextReaderImpl xmlTextReaderImpl = reader as XmlTextReaderImpl;
				if (xmlTextReaderImpl != null)
				{
					this._xmlReaderSettings.XmlResolver = xmlTextReaderImpl.GetResolver();
					return;
				}
			}
			else
			{
				this._xmlNameTable = reader.NameTable;
				XmlTextReader xmlTextReader = reader as XmlTextReader;
				if (xmlTextReader != null)
				{
					XmlTextReaderImpl impl = xmlTextReader.Impl;
					this._entityHandling = impl.EntityHandling;
					this._namespaces = impl.Namespaces;
					this._normalization = impl.Normalization;
					this._prohibitDtd = (impl.DtdProcessing == DtdProcessing.Prohibit);
					this._whitespaceHandling = impl.WhitespaceHandling;
					this._xmlResolver = impl.GetResolver();
					return;
				}
				this._entityHandling = EntityHandling.ExpandEntities;
				this._namespaces = true;
				this._normalization = true;
				this._prohibitDtd = true;
				this._whitespaceHandling = WhitespaceHandling.All;
				this._xmlResolver = null;
			}
		}

		// Token: 0x0600296C RID: 10604 RVA: 0x00141630 File Offset: 0x00140230
		public XmlReader CreateReader(Stream stream, string baseUri)
		{
			XmlReader xmlReader;
			if (this._xmlReaderSettings != null)
			{
				xmlReader = XmlReader.Create(stream, this._xmlReaderSettings, baseUri);
			}
			else
			{
				xmlReader = new XmlTextReaderImpl(baseUri, stream, this._xmlNameTable)
				{
					EntityHandling = this._entityHandling,
					Namespaces = this._namespaces,
					Normalization = this._normalization,
					DtdProcessing = (this._prohibitDtd ? DtdProcessing.Prohibit : DtdProcessing.Parse),
					WhitespaceHandling = this._whitespaceHandling,
					XmlResolver = this._xmlResolver
				};
			}
			if (this._validatingReader)
			{
				xmlReader = new XmlValidatingReader(xmlReader);
			}
			return xmlReader;
		}

		// Token: 0x17000C05 RID: 3077
		// (get) Token: 0x0600296D RID: 10605 RVA: 0x001416C3 File Offset: 0x001402C3
		public XmlNameTable NameTable
		{
			get
			{
				if (this._xmlReaderSettings == null)
				{
					return this._xmlNameTable;
				}
				return this._xmlReaderSettings.NameTable;
			}
		}

		// Token: 0x040016A2 RID: 5794
		private readonly bool _validatingReader;

		// Token: 0x040016A3 RID: 5795
		private readonly XmlReaderSettings _xmlReaderSettings;

		// Token: 0x040016A4 RID: 5796
		private readonly XmlNameTable _xmlNameTable;

		// Token: 0x040016A5 RID: 5797
		private readonly EntityHandling _entityHandling;

		// Token: 0x040016A6 RID: 5798
		private readonly bool _namespaces;

		// Token: 0x040016A7 RID: 5799
		private readonly bool _normalization;

		// Token: 0x040016A8 RID: 5800
		private readonly bool _prohibitDtd;

		// Token: 0x040016A9 RID: 5801
		private readonly WhitespaceHandling _whitespaceHandling;

		// Token: 0x040016AA RID: 5802
		private readonly XmlResolver _xmlResolver;
	}
}
