using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x02000221 RID: 545
	internal class XsdValidatingReader : XmlReader, IXmlSchemaInfo, IXmlLineInfo, IXmlNamespaceResolver
	{
		// Token: 0x06001707 RID: 5895 RVA: 0x000DDB10 File Offset: 0x000DC710
		internal XsdValidatingReader(XmlReader reader, XmlResolver xmlResolver, XmlReaderSettings readerSettings, XmlSchemaObject partialValidationType)
		{
			this._coreReader = reader;
			this._coreReaderNSResolver = (reader as IXmlNamespaceResolver);
			this._lineInfo = (reader as IXmlLineInfo);
			this._coreReaderNameTable = this._coreReader.NameTable;
			if (this._coreReaderNSResolver == null)
			{
				this._nsManager = new XmlNamespaceManager(this._coreReaderNameTable);
				this._manageNamespaces = true;
			}
			this._thisNSResolver = this;
			this._xmlResolver = xmlResolver;
			this._processInlineSchema = ((readerSettings.ValidationFlags & XmlSchemaValidationFlags.ProcessInlineSchema) > XmlSchemaValidationFlags.None);
			this._validationState = XsdValidatingReader.ValidatingReaderState.Init;
			this._defaultAttributes = new ArrayList();
			this._currentAttrIndex = -1;
			this._attributePSVINodes = new AttributePSVIInfo[8];
			this._valueGetter = new XmlValueGetter(this.GetStringValue);
			XsdValidatingReader.s_typeOfString = typeof(string);
			this._xmlSchemaInfo = new XmlSchemaInfo();
			this._nsXmlNs = this._coreReaderNameTable.Add("http://www.w3.org/2000/xmlns/");
			this._nsXs = this._coreReaderNameTable.Add("http://www.w3.org/2001/XMLSchema");
			this._nsXsi = this._coreReaderNameTable.Add("http://www.w3.org/2001/XMLSchema-instance");
			this._xsiType = this._coreReaderNameTable.Add("type");
			this._xsiNil = this._coreReaderNameTable.Add("nil");
			this._xsiSchemaLocation = this._coreReaderNameTable.Add("schemaLocation");
			this._xsiNoNamespaceSchemaLocation = this._coreReaderNameTable.Add("noNamespaceSchemaLocation");
			this._xsdSchema = this._coreReaderNameTable.Add("schema");
			this.SetupValidator(readerSettings, reader, partialValidationType);
			this._validationEvent = readerSettings.GetEventHandler();
		}

		// Token: 0x06001708 RID: 5896 RVA: 0x000DDCAB File Offset: 0x000DC8AB
		internal XsdValidatingReader(XmlReader reader, XmlResolver xmlResolver, XmlReaderSettings readerSettings) : this(reader, xmlResolver, readerSettings, null)
		{
		}

		// Token: 0x06001709 RID: 5897 RVA: 0x000DDCB8 File Offset: 0x000DC8B8
		[MemberNotNull("_validator")]
		private void SetupValidator(XmlReaderSettings readerSettings, XmlReader reader, XmlSchemaObject partialValidationType)
		{
			this._validator = new XmlSchemaValidator(this._coreReaderNameTable, readerSettings.Schemas, this._thisNSResolver, readerSettings.ValidationFlags);
			this._validator.XmlResolver = this._xmlResolver;
			this._validator.SourceUri = XmlConvert.ToUri(reader.BaseURI);
			this._validator.ValidationEventSender = this;
			this._validator.ValidationEventHandler += readerSettings.GetEventHandler();
			this._validator.LineInfoProvider = this._lineInfo;
			if (this._validator.ProcessSchemaHints)
			{
				this._validator.SchemaSet.ReaderSettings.DtdProcessing = readerSettings.DtdProcessing;
			}
			this._validator.SetDtdSchemaInfo(reader.DtdInfo);
			if (partialValidationType != null)
			{
				this._validator.Initialize(partialValidationType);
				return;
			}
			this._validator.Initialize();
		}

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x0600170A RID: 5898 RVA: 0x000DDD94 File Offset: 0x000DC994
		public override XmlReaderSettings Settings
		{
			get
			{
				XmlReaderSettings xmlReaderSettings = this._coreReader.Settings;
				xmlReaderSettings = ((xmlReaderSettings != null) ? xmlReaderSettings.Clone() : new XmlReaderSettings());
				xmlReaderSettings.Schemas = this._validator.SchemaSet;
				xmlReaderSettings.ValidationType = ValidationType.Schema;
				xmlReaderSettings.ValidationFlags = this._validator.ValidationFlags;
				xmlReaderSettings.ReadOnly = true;
				return xmlReaderSettings;
			}
		}

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x0600170B RID: 5899 RVA: 0x000DDDF0 File Offset: 0x000DC9F0
		public override XmlNodeType NodeType
		{
			get
			{
				if (this._validationState < XsdValidatingReader.ValidatingReaderState.None)
				{
					return this._cachedNode.NodeType;
				}
				XmlNodeType nodeType = this._coreReader.NodeType;
				if (nodeType == XmlNodeType.Whitespace && (this._validator.CurrentContentType == XmlSchemaContentType.TextOnly || this._validator.CurrentContentType == XmlSchemaContentType.Mixed))
				{
					return XmlNodeType.SignificantWhitespace;
				}
				return nodeType;
			}
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x0600170C RID: 5900 RVA: 0x000DDE44 File Offset: 0x000DCA44
		public override string Name
		{
			get
			{
				if (this._validationState != XsdValidatingReader.ValidatingReaderState.OnDefaultAttribute)
				{
					return this._coreReader.Name;
				}
				string defaultAttributePrefix = this._validator.GetDefaultAttributePrefix(this._cachedNode.Namespace);
				if (defaultAttributePrefix != null && defaultAttributePrefix.Length != 0)
				{
					return defaultAttributePrefix + ":" + this._cachedNode.LocalName;
				}
				return this._cachedNode.LocalName;
			}
		}

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x0600170D RID: 5901 RVA: 0x000DDEAA File Offset: 0x000DCAAA
		public override string LocalName
		{
			get
			{
				if (this._validationState < XsdValidatingReader.ValidatingReaderState.None)
				{
					return this._cachedNode.LocalName;
				}
				return this._coreReader.LocalName;
			}
		}

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x0600170E RID: 5902 RVA: 0x000DDECC File Offset: 0x000DCACC
		public override string NamespaceURI
		{
			get
			{
				if (this._validationState < XsdValidatingReader.ValidatingReaderState.None)
				{
					return this._cachedNode.Namespace;
				}
				return this._coreReader.NamespaceURI;
			}
		}

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x0600170F RID: 5903 RVA: 0x000DDEEE File Offset: 0x000DCAEE
		public override string Prefix
		{
			get
			{
				if (this._validationState < XsdValidatingReader.ValidatingReaderState.None)
				{
					return this._cachedNode.Prefix;
				}
				return this._coreReader.Prefix;
			}
		}

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06001710 RID: 5904 RVA: 0x000DDF10 File Offset: 0x000DCB10
		public override bool HasValue
		{
			get
			{
				return this._validationState < XsdValidatingReader.ValidatingReaderState.None || this._coreReader.HasValue;
			}
		}

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06001711 RID: 5905 RVA: 0x000DDF28 File Offset: 0x000DCB28
		public override string Value
		{
			get
			{
				if (this._validationState < XsdValidatingReader.ValidatingReaderState.None)
				{
					return this._cachedNode.RawValue;
				}
				return this._coreReader.Value;
			}
		}

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06001712 RID: 5906 RVA: 0x000DDF4A File Offset: 0x000DCB4A
		public override int Depth
		{
			get
			{
				if (this._validationState < XsdValidatingReader.ValidatingReaderState.None)
				{
					return this._cachedNode.Depth;
				}
				return this._coreReader.Depth;
			}
		}

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x06001713 RID: 5907 RVA: 0x000DDF6C File Offset: 0x000DCB6C
		public override string BaseURI
		{
			get
			{
				return this._coreReader.BaseURI;
			}
		}

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x06001714 RID: 5908 RVA: 0x000DDF79 File Offset: 0x000DCB79
		public override bool IsEmptyElement
		{
			get
			{
				return this._coreReader.IsEmptyElement;
			}
		}

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x06001715 RID: 5909 RVA: 0x000DDF86 File Offset: 0x000DCB86
		public override bool IsDefault
		{
			get
			{
				return this._validationState == XsdValidatingReader.ValidatingReaderState.OnDefaultAttribute || this._coreReader.IsDefault;
			}
		}

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x06001716 RID: 5910 RVA: 0x000DDF9E File Offset: 0x000DCB9E
		public override char QuoteChar
		{
			get
			{
				return this._coreReader.QuoteChar;
			}
		}

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x06001717 RID: 5911 RVA: 0x000DDFAB File Offset: 0x000DCBAB
		public override XmlSpace XmlSpace
		{
			get
			{
				return this._coreReader.XmlSpace;
			}
		}

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x06001718 RID: 5912 RVA: 0x000DDFB8 File Offset: 0x000DCBB8
		public override string XmlLang
		{
			get
			{
				return this._coreReader.XmlLang;
			}
		}

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x06001719 RID: 5913 RVA: 0x0007140D File Offset: 0x0007000D
		public override IXmlSchemaInfo SchemaInfo
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x0600171A RID: 5914 RVA: 0x000DDFC8 File Offset: 0x000DCBC8
		public override Type ValueType
		{
			get
			{
				XmlNodeType nodeType = this.NodeType;
				if (nodeType != XmlNodeType.Element)
				{
					if (nodeType != XmlNodeType.Attribute)
					{
						if (nodeType != XmlNodeType.EndElement)
						{
							goto IL_62;
						}
					}
					else
					{
						if (this._attributePSVI != null && this.AttributeSchemaInfo.ContentType == XmlSchemaContentType.TextOnly)
						{
							return this.AttributeSchemaInfo.SchemaType.Datatype.ValueType;
						}
						goto IL_62;
					}
				}
				if (this._xmlSchemaInfo.ContentType == XmlSchemaContentType.TextOnly)
				{
					return this._xmlSchemaInfo.SchemaType.Datatype.ValueType;
				}
				IL_62:
				return XsdValidatingReader.s_typeOfString;
			}
		}

		// Token: 0x0600171B RID: 5915 RVA: 0x000DE03E File Offset: 0x000DCC3E
		public override object ReadContentAsObject()
		{
			if (!XmlReader.CanReadContentAs(this.NodeType))
			{
				throw base.CreateReadContentAsException("ReadContentAsObject");
			}
			return this.InternalReadContentAsObject(true);
		}

		// Token: 0x0600171C RID: 5916 RVA: 0x000DE060 File Offset: 0x000DCC60
		public override bool ReadContentAsBoolean()
		{
			if (!XmlReader.CanReadContentAs(this.NodeType))
			{
				throw base.CreateReadContentAsException("ReadContentAsBoolean");
			}
			object value = this.InternalReadContentAsObject();
			XmlSchemaType xmlSchemaType = (this.NodeType == XmlNodeType.Attribute) ? this.AttributeXmlType : this.ElementXmlType;
			bool result;
			try
			{
				if (xmlSchemaType != null)
				{
					result = xmlSchemaType.ValueConverter.ToBoolean(value);
				}
				else
				{
					result = XmlUntypedConverter.Untyped.ToBoolean(value);
				}
			}
			catch (InvalidCastException innerException)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Boolean", innerException, this);
			}
			catch (FormatException innerException2)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Boolean", innerException2, this);
			}
			catch (OverflowException innerException3)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Boolean", innerException3, this);
			}
			return result;
		}

		// Token: 0x0600171D RID: 5917 RVA: 0x000DE12C File Offset: 0x000DCD2C
		public override DateTime ReadContentAsDateTime()
		{
			if (!XmlReader.CanReadContentAs(this.NodeType))
			{
				throw base.CreateReadContentAsException("ReadContentAsDateTime");
			}
			object value = this.InternalReadContentAsObject();
			XmlSchemaType xmlSchemaType = (this.NodeType == XmlNodeType.Attribute) ? this.AttributeXmlType : this.ElementXmlType;
			DateTime result;
			try
			{
				if (xmlSchemaType != null)
				{
					result = xmlSchemaType.ValueConverter.ToDateTime(value);
				}
				else
				{
					result = XmlUntypedConverter.Untyped.ToDateTime(value);
				}
			}
			catch (InvalidCastException innerException)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "DateTime", innerException, this);
			}
			catch (FormatException innerException2)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "DateTime", innerException2, this);
			}
			catch (OverflowException innerException3)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "DateTime", innerException3, this);
			}
			return result;
		}

		// Token: 0x0600171E RID: 5918 RVA: 0x000DE1F8 File Offset: 0x000DCDF8
		public override double ReadContentAsDouble()
		{
			if (!XmlReader.CanReadContentAs(this.NodeType))
			{
				throw base.CreateReadContentAsException("ReadContentAsDouble");
			}
			object value = this.InternalReadContentAsObject();
			XmlSchemaType xmlSchemaType = (this.NodeType == XmlNodeType.Attribute) ? this.AttributeXmlType : this.ElementXmlType;
			double result;
			try
			{
				if (xmlSchemaType != null)
				{
					result = xmlSchemaType.ValueConverter.ToDouble(value);
				}
				else
				{
					result = XmlUntypedConverter.Untyped.ToDouble(value);
				}
			}
			catch (InvalidCastException innerException)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Double", innerException, this);
			}
			catch (FormatException innerException2)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Double", innerException2, this);
			}
			catch (OverflowException innerException3)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Double", innerException3, this);
			}
			return result;
		}

		// Token: 0x0600171F RID: 5919 RVA: 0x000DE2C4 File Offset: 0x000DCEC4
		public override float ReadContentAsFloat()
		{
			if (!XmlReader.CanReadContentAs(this.NodeType))
			{
				throw base.CreateReadContentAsException("ReadContentAsFloat");
			}
			object value = this.InternalReadContentAsObject();
			XmlSchemaType xmlSchemaType = (this.NodeType == XmlNodeType.Attribute) ? this.AttributeXmlType : this.ElementXmlType;
			float result;
			try
			{
				if (xmlSchemaType != null)
				{
					result = xmlSchemaType.ValueConverter.ToSingle(value);
				}
				else
				{
					result = XmlUntypedConverter.Untyped.ToSingle(value);
				}
			}
			catch (InvalidCastException innerException)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Float", innerException, this);
			}
			catch (FormatException innerException2)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Float", innerException2, this);
			}
			catch (OverflowException innerException3)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Float", innerException3, this);
			}
			return result;
		}

		// Token: 0x06001720 RID: 5920 RVA: 0x000DE390 File Offset: 0x000DCF90
		public override decimal ReadContentAsDecimal()
		{
			if (!XmlReader.CanReadContentAs(this.NodeType))
			{
				throw base.CreateReadContentAsException("ReadContentAsDecimal");
			}
			object value = this.InternalReadContentAsObject();
			XmlSchemaType xmlSchemaType = (this.NodeType == XmlNodeType.Attribute) ? this.AttributeXmlType : this.ElementXmlType;
			decimal result;
			try
			{
				if (xmlSchemaType != null)
				{
					result = xmlSchemaType.ValueConverter.ToDecimal(value);
				}
				else
				{
					result = XmlUntypedConverter.Untyped.ToDecimal(value);
				}
			}
			catch (InvalidCastException innerException)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Decimal", innerException, this);
			}
			catch (FormatException innerException2)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Decimal", innerException2, this);
			}
			catch (OverflowException innerException3)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Decimal", innerException3, this);
			}
			return result;
		}

		// Token: 0x06001721 RID: 5921 RVA: 0x000DE45C File Offset: 0x000DD05C
		public override int ReadContentAsInt()
		{
			if (!XmlReader.CanReadContentAs(this.NodeType))
			{
				throw base.CreateReadContentAsException("ReadContentAsInt");
			}
			object value = this.InternalReadContentAsObject();
			XmlSchemaType xmlSchemaType = (this.NodeType == XmlNodeType.Attribute) ? this.AttributeXmlType : this.ElementXmlType;
			int result;
			try
			{
				if (xmlSchemaType != null)
				{
					result = xmlSchemaType.ValueConverter.ToInt32(value);
				}
				else
				{
					result = XmlUntypedConverter.Untyped.ToInt32(value);
				}
			}
			catch (InvalidCastException innerException)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Int", innerException, this);
			}
			catch (FormatException innerException2)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Int", innerException2, this);
			}
			catch (OverflowException innerException3)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Int", innerException3, this);
			}
			return result;
		}

		// Token: 0x06001722 RID: 5922 RVA: 0x000DE528 File Offset: 0x000DD128
		public override long ReadContentAsLong()
		{
			if (!XmlReader.CanReadContentAs(this.NodeType))
			{
				throw base.CreateReadContentAsException("ReadContentAsLong");
			}
			object value = this.InternalReadContentAsObject();
			XmlSchemaType xmlSchemaType = (this.NodeType == XmlNodeType.Attribute) ? this.AttributeXmlType : this.ElementXmlType;
			long result;
			try
			{
				if (xmlSchemaType != null)
				{
					result = xmlSchemaType.ValueConverter.ToInt64(value);
				}
				else
				{
					result = XmlUntypedConverter.Untyped.ToInt64(value);
				}
			}
			catch (InvalidCastException innerException)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Long", innerException, this);
			}
			catch (FormatException innerException2)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Long", innerException2, this);
			}
			catch (OverflowException innerException3)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Long", innerException3, this);
			}
			return result;
		}

		// Token: 0x06001723 RID: 5923 RVA: 0x000DE5F4 File Offset: 0x000DD1F4
		public override string ReadContentAsString()
		{
			if (!XmlReader.CanReadContentAs(this.NodeType))
			{
				throw base.CreateReadContentAsException("ReadContentAsString");
			}
			object obj = this.InternalReadContentAsObject();
			XmlSchemaType xmlSchemaType = (this.NodeType == XmlNodeType.Attribute) ? this.AttributeXmlType : this.ElementXmlType;
			string result;
			try
			{
				if (xmlSchemaType != null)
				{
					result = xmlSchemaType.ValueConverter.ToString(obj);
				}
				else
				{
					result = (obj as string);
				}
			}
			catch (InvalidCastException innerException)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "String", innerException, this);
			}
			catch (FormatException innerException2)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "String", innerException2, this);
			}
			catch (OverflowException innerException3)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "String", innerException3, this);
			}
			return result;
		}

		// Token: 0x06001724 RID: 5924 RVA: 0x000DE6BC File Offset: 0x000DD2BC
		public override object ReadContentAs(Type returnType, IXmlNamespaceResolver namespaceResolver)
		{
			if (!XmlReader.CanReadContentAs(this.NodeType))
			{
				throw base.CreateReadContentAsException("ReadContentAs");
			}
			string text;
			object value = this.InternalReadContentAsObject(false, out text);
			XmlSchemaType xmlSchemaType = (this.NodeType == XmlNodeType.Attribute) ? this.AttributeXmlType : this.ElementXmlType;
			object result;
			try
			{
				if (xmlSchemaType != null)
				{
					if (returnType == typeof(DateTimeOffset) && xmlSchemaType.Datatype is Datatype_dateTimeBase)
					{
						value = text;
					}
					result = xmlSchemaType.ValueConverter.ChangeType(value, returnType);
				}
				else
				{
					result = XmlUntypedConverter.Untyped.ChangeType(value, returnType, namespaceResolver);
				}
			}
			catch (FormatException innerException)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, returnType.ToString(), innerException, this);
			}
			catch (InvalidCastException innerException2)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, returnType.ToString(), innerException2, this);
			}
			catch (OverflowException innerException3)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, returnType.ToString(), innerException3, this);
			}
			return result;
		}

		// Token: 0x06001725 RID: 5925 RVA: 0x000DE7B4 File Offset: 0x000DD3B4
		public override object ReadElementContentAsObject()
		{
			if (this.NodeType != XmlNodeType.Element)
			{
				throw base.CreateReadElementContentAsException("ReadElementContentAsObject");
			}
			XmlSchemaType xmlSchemaType;
			return this.InternalReadElementContentAsObject(out xmlSchemaType, true);
		}

		// Token: 0x06001726 RID: 5926 RVA: 0x000DE7E0 File Offset: 0x000DD3E0
		public override bool ReadElementContentAsBoolean()
		{
			if (this.NodeType != XmlNodeType.Element)
			{
				throw base.CreateReadElementContentAsException("ReadElementContentAsBoolean");
			}
			XmlSchemaType xmlSchemaType;
			object value = this.InternalReadElementContentAsObject(out xmlSchemaType);
			bool result;
			try
			{
				if (xmlSchemaType != null)
				{
					result = xmlSchemaType.ValueConverter.ToBoolean(value);
				}
				else
				{
					result = XmlUntypedConverter.Untyped.ToBoolean(value);
				}
			}
			catch (FormatException innerException)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Boolean", innerException, this);
			}
			catch (InvalidCastException innerException2)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Boolean", innerException2, this);
			}
			catch (OverflowException innerException3)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Boolean", innerException3, this);
			}
			return result;
		}

		// Token: 0x06001727 RID: 5927 RVA: 0x000DE894 File Offset: 0x000DD494
		public override DateTime ReadElementContentAsDateTime()
		{
			if (this.NodeType != XmlNodeType.Element)
			{
				throw base.CreateReadElementContentAsException("ReadElementContentAsDateTime");
			}
			XmlSchemaType xmlSchemaType;
			object value = this.InternalReadElementContentAsObject(out xmlSchemaType);
			DateTime result;
			try
			{
				if (xmlSchemaType != null)
				{
					result = xmlSchemaType.ValueConverter.ToDateTime(value);
				}
				else
				{
					result = XmlUntypedConverter.Untyped.ToDateTime(value);
				}
			}
			catch (FormatException innerException)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "DateTime", innerException, this);
			}
			catch (InvalidCastException innerException2)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "DateTime", innerException2, this);
			}
			catch (OverflowException innerException3)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "DateTime", innerException3, this);
			}
			return result;
		}

		// Token: 0x06001728 RID: 5928 RVA: 0x000DE948 File Offset: 0x000DD548
		public override double ReadElementContentAsDouble()
		{
			if (this.NodeType != XmlNodeType.Element)
			{
				throw base.CreateReadElementContentAsException("ReadElementContentAsDouble");
			}
			XmlSchemaType xmlSchemaType;
			object value = this.InternalReadElementContentAsObject(out xmlSchemaType);
			double result;
			try
			{
				if (xmlSchemaType != null)
				{
					result = xmlSchemaType.ValueConverter.ToDouble(value);
				}
				else
				{
					result = XmlUntypedConverter.Untyped.ToDouble(value);
				}
			}
			catch (FormatException innerException)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Double", innerException, this);
			}
			catch (InvalidCastException innerException2)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Double", innerException2, this);
			}
			catch (OverflowException innerException3)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Double", innerException3, this);
			}
			return result;
		}

		// Token: 0x06001729 RID: 5929 RVA: 0x000DE9FC File Offset: 0x000DD5FC
		public override float ReadElementContentAsFloat()
		{
			if (this.NodeType != XmlNodeType.Element)
			{
				throw base.CreateReadElementContentAsException("ReadElementContentAsFloat");
			}
			XmlSchemaType xmlSchemaType;
			object value = this.InternalReadElementContentAsObject(out xmlSchemaType);
			float result;
			try
			{
				if (xmlSchemaType != null)
				{
					result = xmlSchemaType.ValueConverter.ToSingle(value);
				}
				else
				{
					result = XmlUntypedConverter.Untyped.ToSingle(value);
				}
			}
			catch (FormatException innerException)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Float", innerException, this);
			}
			catch (InvalidCastException innerException2)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Float", innerException2, this);
			}
			catch (OverflowException innerException3)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Float", innerException3, this);
			}
			return result;
		}

		// Token: 0x0600172A RID: 5930 RVA: 0x000DEAB0 File Offset: 0x000DD6B0
		public override decimal ReadElementContentAsDecimal()
		{
			if (this.NodeType != XmlNodeType.Element)
			{
				throw base.CreateReadElementContentAsException("ReadElementContentAsDecimal");
			}
			XmlSchemaType xmlSchemaType;
			object value = this.InternalReadElementContentAsObject(out xmlSchemaType);
			decimal result;
			try
			{
				if (xmlSchemaType != null)
				{
					result = xmlSchemaType.ValueConverter.ToDecimal(value);
				}
				else
				{
					result = XmlUntypedConverter.Untyped.ToDecimal(value);
				}
			}
			catch (FormatException innerException)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Decimal", innerException, this);
			}
			catch (InvalidCastException innerException2)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Decimal", innerException2, this);
			}
			catch (OverflowException innerException3)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Decimal", innerException3, this);
			}
			return result;
		}

		// Token: 0x0600172B RID: 5931 RVA: 0x000DEB64 File Offset: 0x000DD764
		public override int ReadElementContentAsInt()
		{
			if (this.NodeType != XmlNodeType.Element)
			{
				throw base.CreateReadElementContentAsException("ReadElementContentAsInt");
			}
			XmlSchemaType xmlSchemaType;
			object value = this.InternalReadElementContentAsObject(out xmlSchemaType);
			int result;
			try
			{
				if (xmlSchemaType != null)
				{
					result = xmlSchemaType.ValueConverter.ToInt32(value);
				}
				else
				{
					result = XmlUntypedConverter.Untyped.ToInt32(value);
				}
			}
			catch (FormatException innerException)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Int", innerException, this);
			}
			catch (InvalidCastException innerException2)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Int", innerException2, this);
			}
			catch (OverflowException innerException3)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Int", innerException3, this);
			}
			return result;
		}

		// Token: 0x0600172C RID: 5932 RVA: 0x000DEC18 File Offset: 0x000DD818
		public override long ReadElementContentAsLong()
		{
			if (this.NodeType != XmlNodeType.Element)
			{
				throw base.CreateReadElementContentAsException("ReadElementContentAsLong");
			}
			XmlSchemaType xmlSchemaType;
			object value = this.InternalReadElementContentAsObject(out xmlSchemaType);
			long result;
			try
			{
				if (xmlSchemaType != null)
				{
					result = xmlSchemaType.ValueConverter.ToInt64(value);
				}
				else
				{
					result = XmlUntypedConverter.Untyped.ToInt64(value);
				}
			}
			catch (FormatException innerException)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Long", innerException, this);
			}
			catch (InvalidCastException innerException2)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Long", innerException2, this);
			}
			catch (OverflowException innerException3)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "Long", innerException3, this);
			}
			return result;
		}

		// Token: 0x0600172D RID: 5933 RVA: 0x000DECCC File Offset: 0x000DD8CC
		public override string ReadElementContentAsString()
		{
			if (this.NodeType != XmlNodeType.Element)
			{
				throw base.CreateReadElementContentAsException("ReadElementContentAsString");
			}
			XmlSchemaType xmlSchemaType;
			object obj = this.InternalReadElementContentAsObject(out xmlSchemaType);
			string result;
			try
			{
				if (xmlSchemaType != null && obj != null)
				{
					result = xmlSchemaType.ValueConverter.ToString(obj);
				}
				else
				{
					result = ((obj as string) ?? string.Empty);
				}
			}
			catch (InvalidCastException innerException)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "String", innerException, this);
			}
			catch (FormatException innerException2)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "String", innerException2, this);
			}
			catch (OverflowException innerException3)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, "String", innerException3, this);
			}
			return result;
		}

		// Token: 0x0600172E RID: 5934 RVA: 0x000DED84 File Offset: 0x000DD984
		public override object ReadElementContentAs(Type returnType, IXmlNamespaceResolver namespaceResolver)
		{
			if (this.NodeType != XmlNodeType.Element)
			{
				throw base.CreateReadElementContentAsException("ReadElementContentAs");
			}
			XmlSchemaType xmlSchemaType;
			string text;
			object value = this.InternalReadElementContentAsObject(out xmlSchemaType, false, out text);
			object result;
			try
			{
				if (xmlSchemaType != null)
				{
					if (returnType == typeof(DateTimeOffset) && xmlSchemaType.Datatype is Datatype_dateTimeBase)
					{
						value = text;
					}
					result = xmlSchemaType.ValueConverter.ChangeType(value, returnType, namespaceResolver);
				}
				else
				{
					result = XmlUntypedConverter.Untyped.ChangeType(value, returnType, namespaceResolver);
				}
			}
			catch (FormatException innerException)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, returnType.ToString(), innerException, this);
			}
			catch (InvalidCastException innerException2)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, returnType.ToString(), innerException2, this);
			}
			catch (OverflowException innerException3)
			{
				throw new XmlException(SR.Xml_ReadContentAsFormatException, returnType.ToString(), innerException3, this);
			}
			return result;
		}

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x0600172F RID: 5935 RVA: 0x000DEE64 File Offset: 0x000DDA64
		public override int AttributeCount
		{
			get
			{
				return this._attributeCount;
			}
		}

		// Token: 0x06001730 RID: 5936 RVA: 0x000DEE6C File Offset: 0x000DDA6C
		public override string GetAttribute(string name)
		{
			string text = this._coreReader.GetAttribute(name);
			if (text == null && this._attributeCount > 0)
			{
				ValidatingReaderNodeData defaultAttribute = this.GetDefaultAttribute(name, false);
				if (defaultAttribute != null)
				{
					text = defaultAttribute.RawValue;
				}
			}
			return text;
		}

		// Token: 0x06001731 RID: 5937 RVA: 0x000DEEA8 File Offset: 0x000DDAA8
		public override string GetAttribute(string name, string namespaceURI)
		{
			string attribute = this._coreReader.GetAttribute(name, namespaceURI);
			if (attribute == null && this._attributeCount > 0)
			{
				string text = (namespaceURI == null) ? string.Empty : this._coreReaderNameTable.Get(namespaceURI);
				string text2 = this._coreReaderNameTable.Get(name);
				if (text2 == null || text == null)
				{
					return null;
				}
				ValidatingReaderNodeData defaultAttribute = this.GetDefaultAttribute(text2, text, false);
				if (defaultAttribute != null)
				{
					return defaultAttribute.RawValue;
				}
			}
			return attribute;
		}

		// Token: 0x06001732 RID: 5938 RVA: 0x000DEF10 File Offset: 0x000DDB10
		public override string GetAttribute(int i)
		{
			if (i < 0 || i >= this._attributeCount)
			{
				throw new ArgumentOutOfRangeException("i");
			}
			if (i < this._coreReaderAttributeCount)
			{
				return this._coreReader.GetAttribute(i);
			}
			int index = i - this._coreReaderAttributeCount;
			ValidatingReaderNodeData validatingReaderNodeData = (ValidatingReaderNodeData)this._defaultAttributes[index];
			return validatingReaderNodeData.RawValue;
		}

		// Token: 0x06001733 RID: 5939 RVA: 0x000DEF6C File Offset: 0x000DDB6C
		public override bool MoveToAttribute(string name)
		{
			if (!this._coreReader.MoveToAttribute(name))
			{
				if (this._attributeCount > 0)
				{
					ValidatingReaderNodeData defaultAttribute = this.GetDefaultAttribute(name, true);
					if (defaultAttribute != null)
					{
						this._validationState = XsdValidatingReader.ValidatingReaderState.OnDefaultAttribute;
						this._attributePSVI = defaultAttribute.AttInfo;
						this._cachedNode = defaultAttribute;
						goto IL_57;
					}
				}
				return false;
			}
			this._validationState = XsdValidatingReader.ValidatingReaderState.OnAttribute;
			this._attributePSVI = this.GetAttributePSVI(name);
			IL_57:
			if (this._validationState == XsdValidatingReader.ValidatingReaderState.OnReadBinaryContent)
			{
				this._readBinaryHelper.Finish();
				this._validationState = this._savedState;
			}
			return true;
		}

		// Token: 0x06001734 RID: 5940 RVA: 0x000DEFF4 File Offset: 0x000DDBF4
		public override bool MoveToAttribute(string name, string ns)
		{
			string text = this._coreReaderNameTable.Get(name);
			ns = ((ns != null) ? this._coreReaderNameTable.Get(ns) : string.Empty);
			if (text == null || ns == null)
			{
				return false;
			}
			if (this._coreReader.MoveToAttribute(text, ns))
			{
				this._validationState = XsdValidatingReader.ValidatingReaderState.OnAttribute;
				if (this._inlineSchemaParser == null)
				{
					this._attributePSVI = this.GetAttributePSVI(text, ns);
				}
				else
				{
					this._attributePSVI = null;
				}
			}
			else
			{
				ValidatingReaderNodeData defaultAttribute = this.GetDefaultAttribute(text, ns, true);
				if (defaultAttribute == null)
				{
					return false;
				}
				this._attributePSVI = defaultAttribute.AttInfo;
				this._cachedNode = defaultAttribute;
				this._validationState = XsdValidatingReader.ValidatingReaderState.OnDefaultAttribute;
			}
			if (this._validationState == XsdValidatingReader.ValidatingReaderState.OnReadBinaryContent)
			{
				this._readBinaryHelper.Finish();
				this._validationState = this._savedState;
			}
			return true;
		}

		// Token: 0x06001735 RID: 5941 RVA: 0x000DF0B4 File Offset: 0x000DDCB4
		public override void MoveToAttribute(int i)
		{
			if (i < 0 || i >= this._attributeCount)
			{
				throw new ArgumentOutOfRangeException("i");
			}
			this._currentAttrIndex = i;
			if (i < this._coreReaderAttributeCount)
			{
				this._coreReader.MoveToAttribute(i);
				if (this._inlineSchemaParser == null)
				{
					this._attributePSVI = this._attributePSVINodes[i];
				}
				else
				{
					this._attributePSVI = null;
				}
				this._validationState = XsdValidatingReader.ValidatingReaderState.OnAttribute;
			}
			else
			{
				int index = i - this._coreReaderAttributeCount;
				this._cachedNode = (ValidatingReaderNodeData)this._defaultAttributes[index];
				this._attributePSVI = this._cachedNode.AttInfo;
				this._validationState = XsdValidatingReader.ValidatingReaderState.OnDefaultAttribute;
			}
			if (this._validationState == XsdValidatingReader.ValidatingReaderState.OnReadBinaryContent)
			{
				this._readBinaryHelper.Finish();
				this._validationState = this._savedState;
			}
		}

		// Token: 0x06001736 RID: 5942 RVA: 0x000DF178 File Offset: 0x000DDD78
		public override bool MoveToFirstAttribute()
		{
			if (this._coreReader.MoveToFirstAttribute())
			{
				this._currentAttrIndex = 0;
				if (this._inlineSchemaParser == null)
				{
					this._attributePSVI = this._attributePSVINodes[0];
				}
				else
				{
					this._attributePSVI = null;
				}
				this._validationState = XsdValidatingReader.ValidatingReaderState.OnAttribute;
			}
			else
			{
				if (this._defaultAttributes.Count <= 0)
				{
					return false;
				}
				this._cachedNode = (ValidatingReaderNodeData)this._defaultAttributes[0];
				this._attributePSVI = this._cachedNode.AttInfo;
				this._currentAttrIndex = 0;
				this._validationState = XsdValidatingReader.ValidatingReaderState.OnDefaultAttribute;
			}
			if (this._validationState == XsdValidatingReader.ValidatingReaderState.OnReadBinaryContent)
			{
				this._readBinaryHelper.Finish();
				this._validationState = this._savedState;
			}
			return true;
		}

		// Token: 0x06001737 RID: 5943 RVA: 0x000DF22C File Offset: 0x000DDE2C
		public override bool MoveToNextAttribute()
		{
			if (this._currentAttrIndex + 1 < this._coreReaderAttributeCount)
			{
				bool flag = this._coreReader.MoveToNextAttribute();
				this._currentAttrIndex++;
				if (this._inlineSchemaParser == null)
				{
					this._attributePSVI = this._attributePSVINodes[this._currentAttrIndex];
				}
				else
				{
					this._attributePSVI = null;
				}
				this._validationState = XsdValidatingReader.ValidatingReaderState.OnAttribute;
			}
			else
			{
				if (this._currentAttrIndex + 1 >= this._attributeCount)
				{
					return false;
				}
				int num = this._currentAttrIndex + 1;
				this._currentAttrIndex = num;
				int index = num - this._coreReaderAttributeCount;
				this._cachedNode = (ValidatingReaderNodeData)this._defaultAttributes[index];
				this._attributePSVI = this._cachedNode.AttInfo;
				this._validationState = XsdValidatingReader.ValidatingReaderState.OnDefaultAttribute;
			}
			if (this._validationState == XsdValidatingReader.ValidatingReaderState.OnReadBinaryContent)
			{
				this._readBinaryHelper.Finish();
				this._validationState = this._savedState;
			}
			return true;
		}

		// Token: 0x06001738 RID: 5944 RVA: 0x000DF30D File Offset: 0x000DDF0D
		public override bool MoveToElement()
		{
			if (this._coreReader.MoveToElement() || this._validationState < XsdValidatingReader.ValidatingReaderState.None)
			{
				this._currentAttrIndex = -1;
				this._validationState = XsdValidatingReader.ValidatingReaderState.ClearAttributes;
				return true;
			}
			return false;
		}

		// Token: 0x06001739 RID: 5945 RVA: 0x000DF338 File Offset: 0x000DDF38
		public override bool Read()
		{
			switch (this._validationState)
			{
			case XsdValidatingReader.ValidatingReaderState.OnReadAttributeValue:
			case XsdValidatingReader.ValidatingReaderState.OnDefaultAttribute:
			case XsdValidatingReader.ValidatingReaderState.OnAttribute:
			case XsdValidatingReader.ValidatingReaderState.ClearAttributes:
				this.ClearAttributesInfo();
				if (this._inlineSchemaParser != null)
				{
					this._validationState = XsdValidatingReader.ValidatingReaderState.ParseInlineSchema;
					goto IL_7C;
				}
				this._validationState = XsdValidatingReader.ValidatingReaderState.Read;
				break;
			case XsdValidatingReader.ValidatingReaderState.None:
				return false;
			case XsdValidatingReader.ValidatingReaderState.Init:
				this._validationState = XsdValidatingReader.ValidatingReaderState.Read;
				if (this._coreReader.ReadState == ReadState.Interactive)
				{
					this.ProcessReaderEvent();
					return true;
				}
				break;
			case XsdValidatingReader.ValidatingReaderState.Read:
				break;
			case XsdValidatingReader.ValidatingReaderState.ParseInlineSchema:
				goto IL_7C;
			case XsdValidatingReader.ValidatingReaderState.ReadAhead:
				this.ClearAttributesInfo();
				this.ProcessReaderEvent();
				this._validationState = XsdValidatingReader.ValidatingReaderState.Read;
				return true;
			case XsdValidatingReader.ValidatingReaderState.OnReadBinaryContent:
				this._validationState = this._savedState;
				this._readBinaryHelper.Finish();
				return this.Read();
			case XsdValidatingReader.ValidatingReaderState.ReaderClosed:
			case XsdValidatingReader.ValidatingReaderState.EOF:
				return false;
			default:
				return false;
			}
			if (this._coreReader.Read())
			{
				this.ProcessReaderEvent();
				return true;
			}
			this._validator.EndValidation();
			if (this._coreReader.EOF)
			{
				this._validationState = XsdValidatingReader.ValidatingReaderState.EOF;
			}
			return false;
			IL_7C:
			this.ProcessInlineSchema();
			return true;
		}

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x0600173A RID: 5946 RVA: 0x000DF43F File Offset: 0x000DE03F
		public override bool EOF
		{
			get
			{
				return this._coreReader.EOF;
			}
		}

		// Token: 0x0600173B RID: 5947 RVA: 0x000DF44C File Offset: 0x000DE04C
		public override void Close()
		{
			this._coreReader.Close();
			this._validationState = XsdValidatingReader.ValidatingReaderState.ReaderClosed;
		}

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x0600173C RID: 5948 RVA: 0x000DF460 File Offset: 0x000DE060
		public override ReadState ReadState
		{
			get
			{
				if (this._validationState != XsdValidatingReader.ValidatingReaderState.Init)
				{
					return this._coreReader.ReadState;
				}
				return ReadState.Initial;
			}
		}

		// Token: 0x0600173D RID: 5949 RVA: 0x000DF478 File Offset: 0x000DE078
		public override void Skip()
		{
			int depth = this.Depth;
			XmlNodeType nodeType = this.NodeType;
			if (nodeType != XmlNodeType.Element)
			{
				if (nodeType != XmlNodeType.Attribute)
				{
					goto IL_81;
				}
				this.MoveToElement();
			}
			if (!this._coreReader.IsEmptyElement)
			{
				bool flag = true;
				if ((this._xmlSchemaInfo.IsUnionType || this._xmlSchemaInfo.IsDefault) && this._coreReader is XsdCachingReader)
				{
					flag = false;
				}
				this._coreReader.Skip();
				this._validationState = XsdValidatingReader.ValidatingReaderState.ReadAhead;
				if (flag)
				{
					this._validator.SkipToEndElement(this._xmlSchemaInfo);
				}
			}
			IL_81:
			this.Read();
		}

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x0600173E RID: 5950 RVA: 0x000DF50D File Offset: 0x000DE10D
		public override XmlNameTable NameTable
		{
			get
			{
				return this._coreReaderNameTable;
			}
		}

		// Token: 0x0600173F RID: 5951 RVA: 0x000DF515 File Offset: 0x000DE115
		public override string LookupNamespace(string prefix)
		{
			return this._thisNSResolver.LookupNamespace(prefix);
		}

		// Token: 0x06001740 RID: 5952 RVA: 0x00074700 File Offset: 0x00073300
		public override void ResolveEntity()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06001741 RID: 5953 RVA: 0x000DF524 File Offset: 0x000DE124
		public override bool ReadAttributeValue()
		{
			if (this._validationState == XsdValidatingReader.ValidatingReaderState.OnReadBinaryContent)
			{
				this._readBinaryHelper.Finish();
				this._validationState = this._savedState;
			}
			if (this.NodeType != XmlNodeType.Attribute)
			{
				return false;
			}
			if (this._validationState == XsdValidatingReader.ValidatingReaderState.OnDefaultAttribute)
			{
				this._cachedNode = this.CreateDummyTextNode(this._cachedNode.RawValue, this._cachedNode.Depth + 1);
				this._validationState = XsdValidatingReader.ValidatingReaderState.OnReadAttributeValue;
				return true;
			}
			return this._coreReader.ReadAttributeValue();
		}

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x06001742 RID: 5954 RVA: 0x0007108E File Offset: 0x0006FC8E
		public override bool CanReadBinaryContent
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001743 RID: 5955 RVA: 0x000DF5A0 File Offset: 0x000DE1A0
		public override int ReadContentAsBase64(byte[] buffer, int index, int count)
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this._validationState != XsdValidatingReader.ValidatingReaderState.OnReadBinaryContent)
			{
				this._readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this._readBinaryHelper, this);
				this._savedState = this._validationState;
			}
			this._validationState = this._savedState;
			int result = this._readBinaryHelper.ReadContentAsBase64(buffer, index, count);
			this._savedState = this._validationState;
			this._validationState = XsdValidatingReader.ValidatingReaderState.OnReadBinaryContent;
			return result;
		}

		// Token: 0x06001744 RID: 5956 RVA: 0x000DF610 File Offset: 0x000DE210
		public override int ReadContentAsBinHex(byte[] buffer, int index, int count)
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this._validationState != XsdValidatingReader.ValidatingReaderState.OnReadBinaryContent)
			{
				this._readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this._readBinaryHelper, this);
				this._savedState = this._validationState;
			}
			this._validationState = this._savedState;
			int result = this._readBinaryHelper.ReadContentAsBinHex(buffer, index, count);
			this._savedState = this._validationState;
			this._validationState = XsdValidatingReader.ValidatingReaderState.OnReadBinaryContent;
			return result;
		}

		// Token: 0x06001745 RID: 5957 RVA: 0x000DF680 File Offset: 0x000DE280
		public override int ReadElementContentAsBase64(byte[] buffer, int index, int count)
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this._validationState != XsdValidatingReader.ValidatingReaderState.OnReadBinaryContent)
			{
				this._readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this._readBinaryHelper, this);
				this._savedState = this._validationState;
			}
			this._validationState = this._savedState;
			int result = this._readBinaryHelper.ReadElementContentAsBase64(buffer, index, count);
			this._savedState = this._validationState;
			this._validationState = XsdValidatingReader.ValidatingReaderState.OnReadBinaryContent;
			return result;
		}

		// Token: 0x06001746 RID: 5958 RVA: 0x000DF6F0 File Offset: 0x000DE2F0
		public override int ReadElementContentAsBinHex(byte[] buffer, int index, int count)
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this._validationState != XsdValidatingReader.ValidatingReaderState.OnReadBinaryContent)
			{
				this._readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this._readBinaryHelper, this);
				this._savedState = this._validationState;
			}
			this._validationState = this._savedState;
			int result = this._readBinaryHelper.ReadElementContentAsBinHex(buffer, index, count);
			this._savedState = this._validationState;
			this._validationState = XsdValidatingReader.ValidatingReaderState.OnReadBinaryContent;
			return result;
		}

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x06001747 RID: 5959 RVA: 0x000DF760 File Offset: 0x000DE360
		bool IXmlSchemaInfo.IsDefault
		{
			get
			{
				XmlNodeType nodeType = this.NodeType;
				if (nodeType != XmlNodeType.Element)
				{
					if (nodeType != XmlNodeType.Attribute)
					{
						if (nodeType == XmlNodeType.EndElement)
						{
							return this._xmlSchemaInfo.IsDefault;
						}
					}
					else if (this._attributePSVI != null)
					{
						return this.AttributeSchemaInfo.IsDefault;
					}
					return false;
				}
				if (!this._coreReader.IsEmptyElement)
				{
					this.GetIsDefault();
				}
				return this._xmlSchemaInfo.IsDefault;
			}
		}

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x06001748 RID: 5960 RVA: 0x000DF7C4 File Offset: 0x000DE3C4
		bool IXmlSchemaInfo.IsNil
		{
			get
			{
				XmlNodeType nodeType = this.NodeType;
				return (nodeType == XmlNodeType.Element || nodeType == XmlNodeType.EndElement) && this._xmlSchemaInfo.IsNil;
			}
		}

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x06001749 RID: 5961 RVA: 0x000DF7F0 File Offset: 0x000DE3F0
		XmlSchemaValidity IXmlSchemaInfo.Validity
		{
			get
			{
				XmlNodeType nodeType = this.NodeType;
				if (nodeType != XmlNodeType.Element)
				{
					if (nodeType != XmlNodeType.Attribute)
					{
						if (nodeType == XmlNodeType.EndElement)
						{
							return this._xmlSchemaInfo.Validity;
						}
					}
					else if (this._attributePSVI != null)
					{
						return this.AttributeSchemaInfo.Validity;
					}
					return XmlSchemaValidity.NotKnown;
				}
				if (this._coreReader.IsEmptyElement)
				{
					return this._xmlSchemaInfo.Validity;
				}
				if (this._xmlSchemaInfo.Validity == XmlSchemaValidity.Valid)
				{
					return XmlSchemaValidity.NotKnown;
				}
				return this._xmlSchemaInfo.Validity;
			}
		}

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x0600174A RID: 5962 RVA: 0x000DF86C File Offset: 0x000DE46C
		XmlSchemaSimpleType IXmlSchemaInfo.MemberType
		{
			get
			{
				XmlNodeType nodeType = this.NodeType;
				if (nodeType == XmlNodeType.Element)
				{
					if (!this._coreReader.IsEmptyElement)
					{
						this.GetMemberType();
					}
					return this._xmlSchemaInfo.MemberType;
				}
				if (nodeType != XmlNodeType.Attribute)
				{
					if (nodeType != XmlNodeType.EndElement)
					{
						return null;
					}
					return this._xmlSchemaInfo.MemberType;
				}
				else
				{
					if (this._attributePSVI != null)
					{
						return this.AttributeSchemaInfo.MemberType;
					}
					return null;
				}
			}
		}

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x0600174B RID: 5963 RVA: 0x000DF8D4 File Offset: 0x000DE4D4
		XmlSchemaType IXmlSchemaInfo.SchemaType
		{
			get
			{
				XmlNodeType nodeType = this.NodeType;
				if (nodeType != XmlNodeType.Element)
				{
					if (nodeType != XmlNodeType.Attribute)
					{
						if (nodeType != XmlNodeType.EndElement)
						{
							return null;
						}
					}
					else
					{
						if (this._attributePSVI != null)
						{
							return this.AttributeSchemaInfo.SchemaType;
						}
						return null;
					}
				}
				return this._xmlSchemaInfo.SchemaType;
			}
		}

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x0600174C RID: 5964 RVA: 0x000DF918 File Offset: 0x000DE518
		XmlSchemaElement IXmlSchemaInfo.SchemaElement
		{
			get
			{
				if (this.NodeType == XmlNodeType.Element || this.NodeType == XmlNodeType.EndElement)
				{
					return this._xmlSchemaInfo.SchemaElement;
				}
				return null;
			}
		}

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x0600174D RID: 5965 RVA: 0x000DF93A File Offset: 0x000DE53A
		XmlSchemaAttribute IXmlSchemaInfo.SchemaAttribute
		{
			get
			{
				if (this.NodeType == XmlNodeType.Attribute && this._attributePSVI != null)
				{
					return this.AttributeSchemaInfo.SchemaAttribute;
				}
				return null;
			}
		}

		// Token: 0x0600174E RID: 5966 RVA: 0x0007108E File Offset: 0x0006FC8E
		public bool HasLineInfo()
		{
			return true;
		}

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x0600174F RID: 5967 RVA: 0x000DF95A File Offset: 0x000DE55A
		public int LineNumber
		{
			get
			{
				if (this._lineInfo != null)
				{
					return this._lineInfo.LineNumber;
				}
				return 0;
			}
		}

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x06001750 RID: 5968 RVA: 0x000DF971 File Offset: 0x000DE571
		public int LinePosition
		{
			get
			{
				if (this._lineInfo != null)
				{
					return this._lineInfo.LinePosition;
				}
				return 0;
			}
		}

		// Token: 0x06001751 RID: 5969 RVA: 0x000DF988 File Offset: 0x000DE588
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			if (this._coreReaderNSResolver != null)
			{
				return this._coreReaderNSResolver.GetNamespacesInScope(scope);
			}
			return this._nsManager.GetNamespacesInScope(scope);
		}

		// Token: 0x06001752 RID: 5970 RVA: 0x000DF9AB File Offset: 0x000DE5AB
		string IXmlNamespaceResolver.LookupNamespace(string prefix)
		{
			if (this._coreReaderNSResolver != null)
			{
				return this._coreReaderNSResolver.LookupNamespace(prefix);
			}
			return this._nsManager.LookupNamespace(prefix);
		}

		// Token: 0x06001753 RID: 5971 RVA: 0x000DF9CE File Offset: 0x000DE5CE
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			if (this._coreReaderNSResolver != null)
			{
				return this._coreReaderNSResolver.LookupPrefix(namespaceName);
			}
			return this._nsManager.LookupPrefix(namespaceName);
		}

		// Token: 0x06001754 RID: 5972 RVA: 0x000DF9F1 File Offset: 0x000DE5F1
		private object GetStringValue()
		{
			return this._coreReader.Value;
		}

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x06001755 RID: 5973 RVA: 0x000DF9FE File Offset: 0x000DE5FE
		private XmlSchemaType ElementXmlType
		{
			get
			{
				return this._xmlSchemaInfo.XmlType;
			}
		}

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x06001756 RID: 5974 RVA: 0x000DFA0B File Offset: 0x000DE60B
		private XmlSchemaType AttributeXmlType
		{
			get
			{
				if (this._attributePSVI != null)
				{
					return this.AttributeSchemaInfo.XmlType;
				}
				return null;
			}
		}

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x06001757 RID: 5975 RVA: 0x000DFA22 File Offset: 0x000DE622
		private XmlSchemaInfo AttributeSchemaInfo
		{
			get
			{
				return this._attributePSVI.attributeSchemaInfo;
			}
		}

		// Token: 0x06001758 RID: 5976 RVA: 0x000DFA30 File Offset: 0x000DE630
		private void ProcessReaderEvent()
		{
			if (this._replayCache)
			{
				return;
			}
			switch (this._coreReader.NodeType)
			{
			case XmlNodeType.Element:
				this.ProcessElementEvent();
				return;
			case XmlNodeType.Attribute:
			case XmlNodeType.Entity:
			case XmlNodeType.ProcessingInstruction:
			case XmlNodeType.Comment:
			case XmlNodeType.Document:
			case XmlNodeType.DocumentFragment:
			case XmlNodeType.Notation:
				break;
			case XmlNodeType.Text:
			case XmlNodeType.CDATA:
				this._validator.ValidateText(new XmlValueGetter(this.GetStringValue));
				return;
			case XmlNodeType.EntityReference:
				throw new InvalidOperationException();
			case XmlNodeType.DocumentType:
				this._validator.SetDtdSchemaInfo(this._coreReader.DtdInfo);
				break;
			case XmlNodeType.Whitespace:
			case XmlNodeType.SignificantWhitespace:
				this._validator.ValidateWhitespace(new XmlValueGetter(this.GetStringValue));
				return;
			case XmlNodeType.EndElement:
				this.ProcessEndElementEvent();
				return;
			default:
				return;
			}
		}

		// Token: 0x06001759 RID: 5977 RVA: 0x000DFAF4 File Offset: 0x000DE6F4
		private void ProcessElementEvent()
		{
			if (!this._processInlineSchema || !this.IsXSDRoot(this._coreReader.LocalName, this._coreReader.NamespaceURI) || this._coreReader.Depth <= 0)
			{
				this._atomicValue = null;
				this._originalAtomicValueString = null;
				this._xmlSchemaInfo.Clear();
				if (this._manageNamespaces)
				{
					this._nsManager.PushScope();
				}
				string xsiSchemaLocation = null;
				string xsiNoNamespaceSchemaLocation = null;
				string xsiNil = null;
				string xsiType = null;
				if (this._coreReader.MoveToFirstAttribute())
				{
					do
					{
						string namespaceURI = this._coreReader.NamespaceURI;
						string localName = this._coreReader.LocalName;
						if (Ref.Equal(namespaceURI, this._nsXsi))
						{
							if (Ref.Equal(localName, this._xsiSchemaLocation))
							{
								xsiSchemaLocation = this._coreReader.Value;
							}
							else if (Ref.Equal(localName, this._xsiNoNamespaceSchemaLocation))
							{
								xsiNoNamespaceSchemaLocation = this._coreReader.Value;
							}
							else if (Ref.Equal(localName, this._xsiType))
							{
								xsiType = this._coreReader.Value;
							}
							else if (Ref.Equal(localName, this._xsiNil))
							{
								xsiNil = this._coreReader.Value;
							}
						}
						if (this._manageNamespaces && Ref.Equal(this._coreReader.NamespaceURI, this._nsXmlNs))
						{
							this._nsManager.AddNamespace((this._coreReader.Prefix.Length == 0) ? string.Empty : this._coreReader.LocalName, this._coreReader.Value);
						}
					}
					while (this._coreReader.MoveToNextAttribute());
					this._coreReader.MoveToElement();
				}
				this._validator.ValidateElement(this._coreReader.LocalName, this._coreReader.NamespaceURI, this._xmlSchemaInfo, xsiType, xsiNil, xsiSchemaLocation, xsiNoNamespaceSchemaLocation);
				this.ValidateAttributes();
				this._validator.ValidateEndOfAttributes(this._xmlSchemaInfo);
				if (this._coreReader.IsEmptyElement)
				{
					this.ProcessEndElementEvent();
				}
				this._validationState = XsdValidatingReader.ValidatingReaderState.ClearAttributes;
				return;
			}
			this._xmlSchemaInfo.Clear();
			this._attributeCount = (this._coreReaderAttributeCount = this._coreReader.AttributeCount);
			if (!this._coreReader.IsEmptyElement)
			{
				this._inlineSchemaParser = new Parser(SchemaType.XSD, this._coreReaderNameTable, this._validator.SchemaSet.GetSchemaNames(this._coreReaderNameTable), this._validationEvent);
				this._inlineSchemaParser.StartParsing(this._coreReader, null);
				this._inlineSchemaParser.ParseReaderNode();
				this._validationState = XsdValidatingReader.ValidatingReaderState.ParseInlineSchema;
				return;
			}
			this._validationState = XsdValidatingReader.ValidatingReaderState.ClearAttributes;
		}

		// Token: 0x0600175A RID: 5978 RVA: 0x000DFD80 File Offset: 0x000DE980
		private void ProcessEndElementEvent()
		{
			this._atomicValue = this._validator.ValidateEndElement(this._xmlSchemaInfo);
			this._originalAtomicValueString = this.GetOriginalAtomicValueStringOfElement();
			if (this._xmlSchemaInfo.IsDefault)
			{
				int depth = this._coreReader.Depth;
				this._coreReader = this.GetCachingReader();
				this._cachingReader.RecordTextNode(this._xmlSchemaInfo.XmlType.ValueConverter.ToString(this._atomicValue), this._originalAtomicValueString, depth + 1, 0, 0);
				this._cachingReader.RecordEndElementNode();
				this._cachingReader.SetToReplayMode();
				this._replayCache = true;
				return;
			}
			if (this._manageNamespaces)
			{
				this._nsManager.PopScope();
			}
		}

		// Token: 0x0600175B RID: 5979 RVA: 0x000DFE3C File Offset: 0x000DEA3C
		private void ValidateAttributes()
		{
			this._attributeCount = (this._coreReaderAttributeCount = this._coreReader.AttributeCount);
			int num = 0;
			bool flag = false;
			if (this._coreReader.MoveToFirstAttribute())
			{
				do
				{
					string localName = this._coreReader.LocalName;
					string namespaceURI = this._coreReader.NamespaceURI;
					AttributePSVIInfo attributePSVIInfo = this.AddAttributePSVI(num);
					attributePSVIInfo.localName = localName;
					attributePSVIInfo.namespaceUri = namespaceURI;
					if (namespaceURI == this._nsXmlNs)
					{
						num++;
					}
					else
					{
						attributePSVIInfo.typedAttributeValue = this._validator.ValidateAttribute(localName, namespaceURI, this._valueGetter, attributePSVIInfo.attributeSchemaInfo);
						if (!flag)
						{
							flag = (attributePSVIInfo.attributeSchemaInfo.Validity == XmlSchemaValidity.Invalid);
						}
						num++;
					}
				}
				while (this._coreReader.MoveToNextAttribute());
			}
			this._coreReader.MoveToElement();
			if (flag)
			{
				this._xmlSchemaInfo.Validity = XmlSchemaValidity.Invalid;
			}
			this._validator.GetUnspecifiedDefaultAttributes(this._defaultAttributes, true);
			this._attributeCount += this._defaultAttributes.Count;
		}

		// Token: 0x0600175C RID: 5980 RVA: 0x000DFF45 File Offset: 0x000DEB45
		private void ClearAttributesInfo()
		{
			this._attributeCount = 0;
			this._coreReaderAttributeCount = 0;
			this._currentAttrIndex = -1;
			this._defaultAttributes.Clear();
			this._attributePSVI = null;
		}

		// Token: 0x0600175D RID: 5981 RVA: 0x000DFF70 File Offset: 0x000DEB70
		private AttributePSVIInfo GetAttributePSVI(string name)
		{
			if (this._inlineSchemaParser != null)
			{
				return null;
			}
			string text;
			string text2;
			ValidateNames.SplitQName(name, out text, out text2);
			text = this._coreReaderNameTable.Add(text);
			text2 = this._coreReaderNameTable.Add(text2);
			string ns;
			if (text.Length == 0)
			{
				ns = string.Empty;
			}
			else
			{
				ns = this._thisNSResolver.LookupNamespace(text);
			}
			return this.GetAttributePSVI(text2, ns);
		}

		// Token: 0x0600175E RID: 5982 RVA: 0x000DFFD0 File Offset: 0x000DEBD0
		private AttributePSVIInfo GetAttributePSVI(string localName, string ns)
		{
			for (int i = 0; i < this._coreReaderAttributeCount; i++)
			{
				AttributePSVIInfo attributePSVIInfo = this._attributePSVINodes[i];
				if (attributePSVIInfo != null && Ref.Equal(localName, attributePSVIInfo.localName) && Ref.Equal(ns, attributePSVIInfo.namespaceUri))
				{
					this._currentAttrIndex = i;
					return attributePSVIInfo;
				}
			}
			return null;
		}

		// Token: 0x0600175F RID: 5983 RVA: 0x000E0024 File Offset: 0x000DEC24
		private ValidatingReaderNodeData GetDefaultAttribute(string name, bool updatePosition)
		{
			string text;
			string text2;
			ValidateNames.SplitQName(name, out text, out text2);
			text = this._coreReaderNameTable.Add(text);
			text2 = this._coreReaderNameTable.Add(text2);
			string ns;
			if (text.Length == 0)
			{
				ns = string.Empty;
			}
			else
			{
				ns = this._thisNSResolver.LookupNamespace(text);
			}
			return this.GetDefaultAttribute(text2, ns, updatePosition);
		}

		// Token: 0x06001760 RID: 5984 RVA: 0x000E007C File Offset: 0x000DEC7C
		private ValidatingReaderNodeData GetDefaultAttribute(string attrLocalName, string ns, bool updatePosition)
		{
			for (int i = 0; i < this._defaultAttributes.Count; i++)
			{
				ValidatingReaderNodeData validatingReaderNodeData = (ValidatingReaderNodeData)this._defaultAttributes[i];
				if (Ref.Equal(validatingReaderNodeData.LocalName, attrLocalName) && Ref.Equal(validatingReaderNodeData.Namespace, ns))
				{
					if (updatePosition)
					{
						this._currentAttrIndex = this._coreReader.AttributeCount + i;
					}
					return validatingReaderNodeData;
				}
			}
			return null;
		}

		// Token: 0x06001761 RID: 5985 RVA: 0x000E00E8 File Offset: 0x000DECE8
		private AttributePSVIInfo AddAttributePSVI(int attIndex)
		{
			AttributePSVIInfo attributePSVIInfo = this._attributePSVINodes[attIndex];
			if (attributePSVIInfo != null)
			{
				attributePSVIInfo.Reset();
				return attributePSVIInfo;
			}
			if (attIndex >= this._attributePSVINodes.Length - 1)
			{
				AttributePSVIInfo[] array = new AttributePSVIInfo[this._attributePSVINodes.Length * 2];
				Array.Copy(this._attributePSVINodes, array, this._attributePSVINodes.Length);
				this._attributePSVINodes = array;
			}
			attributePSVIInfo = this._attributePSVINodes[attIndex];
			if (attributePSVIInfo == null)
			{
				attributePSVIInfo = new AttributePSVIInfo();
				this._attributePSVINodes[attIndex] = attributePSVIInfo;
			}
			return attributePSVIInfo;
		}

		// Token: 0x06001762 RID: 5986 RVA: 0x000E015D File Offset: 0x000DED5D
		private bool IsXSDRoot(string localName, string ns)
		{
			return Ref.Equal(ns, this._nsXs) && Ref.Equal(localName, this._xsdSchema);
		}

		// Token: 0x06001763 RID: 5987 RVA: 0x000E017C File Offset: 0x000DED7C
		private void ProcessInlineSchema()
		{
			if (this._coreReader.Read())
			{
				if (this._coreReader.NodeType == XmlNodeType.Element)
				{
					this._attributeCount = (this._coreReaderAttributeCount = this._coreReader.AttributeCount);
				}
				else
				{
					this.ClearAttributesInfo();
				}
				if (!this._inlineSchemaParser.ParseReaderNode())
				{
					this._inlineSchemaParser.FinishParsing();
					XmlSchema xmlSchema = this._inlineSchemaParser.XmlSchema;
					this._validator.AddSchema(xmlSchema);
					this._inlineSchemaParser = null;
					this._validationState = XsdValidatingReader.ValidatingReaderState.Read;
				}
			}
		}

		// Token: 0x06001764 RID: 5988 RVA: 0x000E0205 File Offset: 0x000DEE05
		private object InternalReadContentAsObject()
		{
			return this.InternalReadContentAsObject(false);
		}

		// Token: 0x06001765 RID: 5989 RVA: 0x000E0210 File Offset: 0x000DEE10
		private object InternalReadContentAsObject(bool unwrapTypedValue)
		{
			string text;
			return this.InternalReadContentAsObject(unwrapTypedValue, out text);
		}

		// Token: 0x06001766 RID: 5990 RVA: 0x000E0228 File Offset: 0x000DEE28
		private object InternalReadContentAsObject(bool unwrapTypedValue, out string originalStringValue)
		{
			XmlNodeType nodeType = this.NodeType;
			if (nodeType == XmlNodeType.Attribute)
			{
				originalStringValue = this.Value;
				if (this._attributePSVI != null && this._attributePSVI.typedAttributeValue != null)
				{
					if (this._validationState == XsdValidatingReader.ValidatingReaderState.OnDefaultAttribute)
					{
						XmlSchemaAttribute schemaAttribute = this._attributePSVI.attributeSchemaInfo.SchemaAttribute;
						originalStringValue = ((schemaAttribute.DefaultValue != null) ? schemaAttribute.DefaultValue : schemaAttribute.FixedValue);
					}
					return this.ReturnBoxedValue(this._attributePSVI.typedAttributeValue, this.AttributeSchemaInfo.XmlType, unwrapTypedValue);
				}
				return this.Value;
			}
			else if (nodeType == XmlNodeType.EndElement)
			{
				if (this._atomicValue != null)
				{
					originalStringValue = this._originalAtomicValueString;
					return this._atomicValue;
				}
				originalStringValue = string.Empty;
				return string.Empty;
			}
			else
			{
				if (this._validator.CurrentContentType == XmlSchemaContentType.TextOnly)
				{
					object result = this.ReturnBoxedValue(this.ReadTillEndElement(), this._xmlSchemaInfo.XmlType, unwrapTypedValue);
					originalStringValue = this._originalAtomicValueString;
					return result;
				}
				XsdCachingReader xsdCachingReader = this._coreReader as XsdCachingReader;
				if (xsdCachingReader != null)
				{
					originalStringValue = xsdCachingReader.ReadOriginalContentAsString();
				}
				else
				{
					originalStringValue = base.InternalReadContentAsString();
				}
				return originalStringValue;
			}
		}

		// Token: 0x06001767 RID: 5991 RVA: 0x000E0330 File Offset: 0x000DEF30
		private object InternalReadElementContentAsObject(out XmlSchemaType xmlType)
		{
			return this.InternalReadElementContentAsObject(out xmlType, false);
		}

		// Token: 0x06001768 RID: 5992 RVA: 0x000E033C File Offset: 0x000DEF3C
		private object InternalReadElementContentAsObject(out XmlSchemaType xmlType, bool unwrapTypedValue)
		{
			string text;
			return this.InternalReadElementContentAsObject(out xmlType, unwrapTypedValue, out text);
		}

		// Token: 0x06001769 RID: 5993 RVA: 0x000E0354 File Offset: 0x000DEF54
		private object InternalReadElementContentAsObject(out XmlSchemaType xmlType, bool unwrapTypedValue, out string originalString)
		{
			xmlType = null;
			object result;
			if (this.IsEmptyElement)
			{
				if (this._xmlSchemaInfo.ContentType == XmlSchemaContentType.TextOnly)
				{
					result = this.ReturnBoxedValue(this._atomicValue, this._xmlSchemaInfo.XmlType, unwrapTypedValue);
				}
				else
				{
					result = this._atomicValue;
				}
				originalString = this._originalAtomicValueString;
				xmlType = this.ElementXmlType;
				this.Read();
				return result;
			}
			this.Read();
			if (this.NodeType == XmlNodeType.EndElement)
			{
				if (this._xmlSchemaInfo.IsDefault)
				{
					if (this._xmlSchemaInfo.ContentType == XmlSchemaContentType.TextOnly)
					{
						result = this.ReturnBoxedValue(this._atomicValue, this._xmlSchemaInfo.XmlType, unwrapTypedValue);
					}
					else
					{
						result = this._atomicValue;
					}
					originalString = this._originalAtomicValueString;
				}
				else
				{
					result = string.Empty;
					originalString = string.Empty;
				}
			}
			else
			{
				if (this.NodeType == XmlNodeType.Element)
				{
					throw new XmlException(SR.Xml_MixedReadElementContentAs, string.Empty, this);
				}
				result = this.InternalReadContentAsObject(unwrapTypedValue, out originalString);
				if (this.NodeType != XmlNodeType.EndElement)
				{
					throw new XmlException(SR.Xml_MixedReadElementContentAs, string.Empty, this);
				}
			}
			xmlType = this.ElementXmlType;
			this.Read();
			return result;
		}

		// Token: 0x0600176A RID: 5994 RVA: 0x000E046C File Offset: 0x000DF06C
		private object ReadTillEndElement()
		{
			if (this._atomicValue == null)
			{
				while (this._coreReader.Read())
				{
					if (!this._replayCache)
					{
						switch (this._coreReader.NodeType)
						{
						case XmlNodeType.Element:
							this.ProcessReaderEvent();
							goto IL_10B;
						case XmlNodeType.Text:
						case XmlNodeType.CDATA:
							this._validator.ValidateText(new XmlValueGetter(this.GetStringValue));
							break;
						case XmlNodeType.Whitespace:
						case XmlNodeType.SignificantWhitespace:
							this._validator.ValidateWhitespace(new XmlValueGetter(this.GetStringValue));
							break;
						case XmlNodeType.EndElement:
							this._atomicValue = this._validator.ValidateEndElement(this._xmlSchemaInfo);
							this._originalAtomicValueString = this.GetOriginalAtomicValueStringOfElement();
							if (this._manageNamespaces)
							{
								this._nsManager.PopScope();
								goto IL_10B;
							}
							goto IL_10B;
						}
					}
				}
			}
			else
			{
				if (this._atomicValue == this)
				{
					this._atomicValue = null;
				}
				this.SwitchReader();
			}
			IL_10B:
			return this._atomicValue;
		}

		// Token: 0x0600176B RID: 5995 RVA: 0x000E058C File Offset: 0x000DF18C
		private void SwitchReader()
		{
			XsdCachingReader xsdCachingReader = this._coreReader as XsdCachingReader;
			if (xsdCachingReader != null)
			{
				this._coreReader = xsdCachingReader.GetCoreReader();
			}
			this._replayCache = false;
		}

		// Token: 0x0600176C RID: 5996 RVA: 0x000E05BC File Offset: 0x000DF1BC
		private void ReadAheadForMemberType()
		{
			while (this._coreReader.Read())
			{
				switch (this._coreReader.NodeType)
				{
				case XmlNodeType.Text:
				case XmlNodeType.CDATA:
					this._validator.ValidateText(new XmlValueGetter(this.GetStringValue));
					break;
				case XmlNodeType.Whitespace:
				case XmlNodeType.SignificantWhitespace:
					this._validator.ValidateWhitespace(new XmlValueGetter(this.GetStringValue));
					break;
				case XmlNodeType.EndElement:
					this._atomicValue = this._validator.ValidateEndElement(this._xmlSchemaInfo);
					this._originalAtomicValueString = this.GetOriginalAtomicValueStringOfElement();
					if (this._atomicValue == null)
					{
						this._atomicValue = this;
						return;
					}
					if (this._xmlSchemaInfo.IsDefault)
					{
						this._cachingReader.SwitchTextNodeAndEndElement(this._xmlSchemaInfo.XmlType.ValueConverter.ToString(this._atomicValue), this._originalAtomicValueString);
						return;
					}
					return;
				}
			}
		}

		// Token: 0x0600176D RID: 5997 RVA: 0x000E06D8 File Offset: 0x000DF2D8
		private void GetIsDefault()
		{
			if (!(this._coreReader is XsdCachingReader) && this._xmlSchemaInfo.HasDefaultValue)
			{
				this._coreReader = this.GetCachingReader();
				if (this._xmlSchemaInfo.IsUnionType && !this._xmlSchemaInfo.IsNil)
				{
					this.ReadAheadForMemberType();
				}
				else if (this._coreReader.Read())
				{
					switch (this._coreReader.NodeType)
					{
					case XmlNodeType.Text:
					case XmlNodeType.CDATA:
						this._validator.ValidateText(new XmlValueGetter(this.GetStringValue));
						break;
					case XmlNodeType.Whitespace:
					case XmlNodeType.SignificantWhitespace:
						this._validator.ValidateWhitespace(new XmlValueGetter(this.GetStringValue));
						break;
					case XmlNodeType.EndElement:
						this._atomicValue = this._validator.ValidateEndElement(this._xmlSchemaInfo);
						this._originalAtomicValueString = this.GetOriginalAtomicValueStringOfElement();
						if (this._xmlSchemaInfo.IsDefault)
						{
							this._cachingReader.SwitchTextNodeAndEndElement(this._xmlSchemaInfo.XmlType.ValueConverter.ToString(this._atomicValue), this._originalAtomicValueString);
						}
						break;
					}
				}
				this._cachingReader.SetToReplayMode();
				this._replayCache = true;
			}
		}

		// Token: 0x0600176E RID: 5998 RVA: 0x000E0840 File Offset: 0x000DF440
		private void GetMemberType()
		{
			if (this._xmlSchemaInfo.MemberType != null || this._atomicValue == this)
			{
				return;
			}
			if (!(this._coreReader is XsdCachingReader) && this._xmlSchemaInfo.IsUnionType && !this._xmlSchemaInfo.IsNil)
			{
				this._coreReader = this.GetCachingReader();
				this.ReadAheadForMemberType();
				this._cachingReader.SetToReplayMode();
				this._replayCache = true;
			}
		}

		// Token: 0x0600176F RID: 5999 RVA: 0x000E08B4 File Offset: 0x000DF4B4
		private object ReturnBoxedValue(object typedValue, XmlSchemaType xmlType, bool unWrap)
		{
			if (typedValue != null)
			{
				if (unWrap && xmlType.Datatype.Variety == XmlSchemaDatatypeVariety.List)
				{
					Datatype_List datatype_List = xmlType.Datatype as Datatype_List;
					if (datatype_List.ItemType.Variety == XmlSchemaDatatypeVariety.Union)
					{
						typedValue = xmlType.ValueConverter.ChangeType(typedValue, xmlType.Datatype.ValueType, this._thisNSResolver);
					}
				}
				return typedValue;
			}
			typedValue = this._validator.GetConcatenatedValue();
			return typedValue;
		}

		// Token: 0x06001770 RID: 6000 RVA: 0x000E0920 File Offset: 0x000DF520
		private XsdCachingReader GetCachingReader()
		{
			if (this._cachingReader == null)
			{
				this._cachingReader = new XsdCachingReader(this._coreReader, this._lineInfo, new CachingEventHandler(this.CachingCallBack));
			}
			else
			{
				this._cachingReader.Reset(this._coreReader);
			}
			this._lineInfo = this._cachingReader;
			return this._cachingReader;
		}

		// Token: 0x06001771 RID: 6001 RVA: 0x000E097D File Offset: 0x000DF57D
		internal ValidatingReaderNodeData CreateDummyTextNode(string attributeValue, int depth)
		{
			if (this._textNode == null)
			{
				this._textNode = new ValidatingReaderNodeData(XmlNodeType.Text);
			}
			this._textNode.Depth = depth;
			this._textNode.RawValue = attributeValue;
			return this._textNode;
		}

		// Token: 0x06001772 RID: 6002 RVA: 0x000E09B1 File Offset: 0x000DF5B1
		internal void CachingCallBack(XsdCachingReader cachingReader)
		{
			this._coreReader = cachingReader.GetCoreReader();
			this._lineInfo = cachingReader.GetLineInfo();
			this._replayCache = false;
		}

		// Token: 0x06001773 RID: 6003 RVA: 0x000E09D4 File Offset: 0x000DF5D4
		private string GetOriginalAtomicValueStringOfElement()
		{
			if (!this._xmlSchemaInfo.IsDefault)
			{
				return this._validator.GetConcatenatedValue();
			}
			XmlSchemaElement schemaElement = this._xmlSchemaInfo.SchemaElement;
			if (schemaElement == null)
			{
				return string.Empty;
			}
			if (schemaElement.DefaultValue == null)
			{
				return schemaElement.FixedValue;
			}
			return schemaElement.DefaultValue;
		}

		// Token: 0x06001774 RID: 6004 RVA: 0x000E0A24 File Offset: 0x000DF624
		public override Task<string> GetValueAsync()
		{
			if (this._validationState < XsdValidatingReader.ValidatingReaderState.None)
			{
				return Task.FromResult<string>(this._cachedNode.RawValue);
			}
			return this._coreReader.GetValueAsync();
		}

		// Token: 0x06001775 RID: 6005 RVA: 0x000E0A4B File Offset: 0x000DF64B
		public override Task<object> ReadContentAsObjectAsync()
		{
			if (!XmlReader.CanReadContentAs(this.NodeType))
			{
				throw base.CreateReadContentAsException("ReadContentAsObject");
			}
			return this.InternalReadContentAsObjectAsync(true);
		}

		// Token: 0x06001776 RID: 6006 RVA: 0x000E0A70 File Offset: 0x000DF670
		public override Task<string> ReadContentAsStringAsync()
		{
			XsdValidatingReader.<ReadContentAsStringAsync>d__185 <ReadContentAsStringAsync>d__;
			<ReadContentAsStringAsync>d__.<>t__builder = AsyncTaskMethodBuilder<string>.Create();
			<ReadContentAsStringAsync>d__.<>4__this = this;
			<ReadContentAsStringAsync>d__.<>1__state = -1;
			<ReadContentAsStringAsync>d__.<>t__builder.Start<XsdValidatingReader.<ReadContentAsStringAsync>d__185>(ref <ReadContentAsStringAsync>d__);
			return <ReadContentAsStringAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001777 RID: 6007 RVA: 0x000E0AB4 File Offset: 0x000DF6B4
		public override Task<object> ReadContentAsAsync(Type returnType, IXmlNamespaceResolver namespaceResolver)
		{
			XsdValidatingReader.<ReadContentAsAsync>d__186 <ReadContentAsAsync>d__;
			<ReadContentAsAsync>d__.<>t__builder = AsyncTaskMethodBuilder<object>.Create();
			<ReadContentAsAsync>d__.<>4__this = this;
			<ReadContentAsAsync>d__.returnType = returnType;
			<ReadContentAsAsync>d__.namespaceResolver = namespaceResolver;
			<ReadContentAsAsync>d__.<>1__state = -1;
			<ReadContentAsAsync>d__.<>t__builder.Start<XsdValidatingReader.<ReadContentAsAsync>d__186>(ref <ReadContentAsAsync>d__);
			return <ReadContentAsAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001778 RID: 6008 RVA: 0x000E0B08 File Offset: 0x000DF708
		public override Task<object> ReadElementContentAsObjectAsync()
		{
			XsdValidatingReader.<ReadElementContentAsObjectAsync>d__187 <ReadElementContentAsObjectAsync>d__;
			<ReadElementContentAsObjectAsync>d__.<>t__builder = AsyncTaskMethodBuilder<object>.Create();
			<ReadElementContentAsObjectAsync>d__.<>4__this = this;
			<ReadElementContentAsObjectAsync>d__.<>1__state = -1;
			<ReadElementContentAsObjectAsync>d__.<>t__builder.Start<XsdValidatingReader.<ReadElementContentAsObjectAsync>d__187>(ref <ReadElementContentAsObjectAsync>d__);
			return <ReadElementContentAsObjectAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001779 RID: 6009 RVA: 0x000E0B4C File Offset: 0x000DF74C
		public override Task<string> ReadElementContentAsStringAsync()
		{
			XsdValidatingReader.<ReadElementContentAsStringAsync>d__188 <ReadElementContentAsStringAsync>d__;
			<ReadElementContentAsStringAsync>d__.<>t__builder = AsyncTaskMethodBuilder<string>.Create();
			<ReadElementContentAsStringAsync>d__.<>4__this = this;
			<ReadElementContentAsStringAsync>d__.<>1__state = -1;
			<ReadElementContentAsStringAsync>d__.<>t__builder.Start<XsdValidatingReader.<ReadElementContentAsStringAsync>d__188>(ref <ReadElementContentAsStringAsync>d__);
			return <ReadElementContentAsStringAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600177A RID: 6010 RVA: 0x000E0B90 File Offset: 0x000DF790
		public override Task<object> ReadElementContentAsAsync(Type returnType, IXmlNamespaceResolver namespaceResolver)
		{
			XsdValidatingReader.<ReadElementContentAsAsync>d__189 <ReadElementContentAsAsync>d__;
			<ReadElementContentAsAsync>d__.<>t__builder = AsyncTaskMethodBuilder<object>.Create();
			<ReadElementContentAsAsync>d__.<>4__this = this;
			<ReadElementContentAsAsync>d__.returnType = returnType;
			<ReadElementContentAsAsync>d__.namespaceResolver = namespaceResolver;
			<ReadElementContentAsAsync>d__.<>1__state = -1;
			<ReadElementContentAsAsync>d__.<>t__builder.Start<XsdValidatingReader.<ReadElementContentAsAsync>d__189>(ref <ReadElementContentAsAsync>d__);
			return <ReadElementContentAsAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600177B RID: 6011 RVA: 0x000E0BE4 File Offset: 0x000DF7E4
		private Task<bool> ReadAsync_Read(Task<bool> task)
		{
			if (!task.IsSuccess())
			{
				return this._ReadAsync_Read(task);
			}
			if (task.Result)
			{
				return this.ProcessReaderEventAsync().ReturnTrueTaskWhenFinishAsync();
			}
			this._validator.EndValidation();
			if (this._coreReader.EOF)
			{
				this._validationState = XsdValidatingReader.ValidatingReaderState.EOF;
			}
			return AsyncHelper.DoneTaskFalse;
		}

		// Token: 0x0600177C RID: 6012 RVA: 0x000E0C3C File Offset: 0x000DF83C
		private Task<bool> _ReadAsync_Read(Task<bool> task)
		{
			XsdValidatingReader.<_ReadAsync_Read>d__191 <_ReadAsync_Read>d__;
			<_ReadAsync_Read>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<_ReadAsync_Read>d__.<>4__this = this;
			<_ReadAsync_Read>d__.task = task;
			<_ReadAsync_Read>d__.<>1__state = -1;
			<_ReadAsync_Read>d__.<>t__builder.Start<XsdValidatingReader.<_ReadAsync_Read>d__191>(ref <_ReadAsync_Read>d__);
			return <_ReadAsync_Read>d__.<>t__builder.Task;
		}

		// Token: 0x0600177D RID: 6013 RVA: 0x000E0C87 File Offset: 0x000DF887
		private Task<bool> ReadAsync_ReadAhead(Task task)
		{
			if (task.IsSuccess())
			{
				this._validationState = XsdValidatingReader.ValidatingReaderState.Read;
				return AsyncHelper.DoneTaskTrue;
			}
			return this._ReadAsync_ReadAhead(task);
		}

		// Token: 0x0600177E RID: 6014 RVA: 0x000E0CA8 File Offset: 0x000DF8A8
		private Task<bool> _ReadAsync_ReadAhead(Task task)
		{
			XsdValidatingReader.<_ReadAsync_ReadAhead>d__193 <_ReadAsync_ReadAhead>d__;
			<_ReadAsync_ReadAhead>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<_ReadAsync_ReadAhead>d__.<>4__this = this;
			<_ReadAsync_ReadAhead>d__.task = task;
			<_ReadAsync_ReadAhead>d__.<>1__state = -1;
			<_ReadAsync_ReadAhead>d__.<>t__builder.Start<XsdValidatingReader.<_ReadAsync_ReadAhead>d__193>(ref <_ReadAsync_ReadAhead>d__);
			return <_ReadAsync_ReadAhead>d__.<>t__builder.Task;
		}

		// Token: 0x0600177F RID: 6015 RVA: 0x000E0CF4 File Offset: 0x000DF8F4
		public override Task<bool> ReadAsync()
		{
			switch (this._validationState)
			{
			case XsdValidatingReader.ValidatingReaderState.OnReadAttributeValue:
			case XsdValidatingReader.ValidatingReaderState.OnDefaultAttribute:
			case XsdValidatingReader.ValidatingReaderState.OnAttribute:
			case XsdValidatingReader.ValidatingReaderState.ClearAttributes:
				this.ClearAttributesInfo();
				if (this._inlineSchemaParser != null)
				{
					this._validationState = XsdValidatingReader.ValidatingReaderState.ParseInlineSchema;
					goto IL_59;
				}
				this._validationState = XsdValidatingReader.ValidatingReaderState.Read;
				break;
			case XsdValidatingReader.ValidatingReaderState.None:
				goto IL_101;
			case XsdValidatingReader.ValidatingReaderState.Init:
				this._validationState = XsdValidatingReader.ValidatingReaderState.Read;
				if (this._coreReader.ReadState == ReadState.Interactive)
				{
					return this.ProcessReaderEventAsync().ReturnTrueTaskWhenFinishAsync();
				}
				break;
			case XsdValidatingReader.ValidatingReaderState.Read:
				break;
			case XsdValidatingReader.ValidatingReaderState.ParseInlineSchema:
				goto IL_59;
			case XsdValidatingReader.ValidatingReaderState.ReadAhead:
			{
				this.ClearAttributesInfo();
				Task task = this.ProcessReaderEventAsync();
				return this.ReadAsync_ReadAhead(task);
			}
			case XsdValidatingReader.ValidatingReaderState.OnReadBinaryContent:
				this._validationState = this._savedState;
				return this._readBinaryHelper.FinishAsync().CallBoolTaskFuncWhenFinishAsync((XsdValidatingReader thisRef) => thisRef.ReadAsync(), this);
			case XsdValidatingReader.ValidatingReaderState.ReaderClosed:
			case XsdValidatingReader.ValidatingReaderState.EOF:
				return AsyncHelper.DoneTaskFalse;
			default:
				goto IL_101;
			}
			Task<bool> task2 = this._coreReader.ReadAsync();
			return this.ReadAsync_Read(task2);
			IL_59:
			return this.ProcessInlineSchemaAsync().ReturnTrueTaskWhenFinishAsync();
			IL_101:
			return AsyncHelper.DoneTaskFalse;
		}

		// Token: 0x06001780 RID: 6016 RVA: 0x000E0E08 File Offset: 0x000DFA08
		public override Task SkipAsync()
		{
			XsdValidatingReader.<SkipAsync>d__195 <SkipAsync>d__;
			<SkipAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<SkipAsync>d__.<>4__this = this;
			<SkipAsync>d__.<>1__state = -1;
			<SkipAsync>d__.<>t__builder.Start<XsdValidatingReader.<SkipAsync>d__195>(ref <SkipAsync>d__);
			return <SkipAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001781 RID: 6017 RVA: 0x000E0E4C File Offset: 0x000DFA4C
		public override Task<int> ReadContentAsBase64Async(byte[] buffer, int index, int count)
		{
			XsdValidatingReader.<ReadContentAsBase64Async>d__196 <ReadContentAsBase64Async>d__;
			<ReadContentAsBase64Async>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ReadContentAsBase64Async>d__.<>4__this = this;
			<ReadContentAsBase64Async>d__.buffer = buffer;
			<ReadContentAsBase64Async>d__.index = index;
			<ReadContentAsBase64Async>d__.count = count;
			<ReadContentAsBase64Async>d__.<>1__state = -1;
			<ReadContentAsBase64Async>d__.<>t__builder.Start<XsdValidatingReader.<ReadContentAsBase64Async>d__196>(ref <ReadContentAsBase64Async>d__);
			return <ReadContentAsBase64Async>d__.<>t__builder.Task;
		}

		// Token: 0x06001782 RID: 6018 RVA: 0x000E0EA8 File Offset: 0x000DFAA8
		public override Task<int> ReadContentAsBinHexAsync(byte[] buffer, int index, int count)
		{
			XsdValidatingReader.<ReadContentAsBinHexAsync>d__197 <ReadContentAsBinHexAsync>d__;
			<ReadContentAsBinHexAsync>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ReadContentAsBinHexAsync>d__.<>4__this = this;
			<ReadContentAsBinHexAsync>d__.buffer = buffer;
			<ReadContentAsBinHexAsync>d__.index = index;
			<ReadContentAsBinHexAsync>d__.count = count;
			<ReadContentAsBinHexAsync>d__.<>1__state = -1;
			<ReadContentAsBinHexAsync>d__.<>t__builder.Start<XsdValidatingReader.<ReadContentAsBinHexAsync>d__197>(ref <ReadContentAsBinHexAsync>d__);
			return <ReadContentAsBinHexAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001783 RID: 6019 RVA: 0x000E0F04 File Offset: 0x000DFB04
		public override Task<int> ReadElementContentAsBase64Async(byte[] buffer, int index, int count)
		{
			XsdValidatingReader.<ReadElementContentAsBase64Async>d__198 <ReadElementContentAsBase64Async>d__;
			<ReadElementContentAsBase64Async>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ReadElementContentAsBase64Async>d__.<>4__this = this;
			<ReadElementContentAsBase64Async>d__.buffer = buffer;
			<ReadElementContentAsBase64Async>d__.index = index;
			<ReadElementContentAsBase64Async>d__.count = count;
			<ReadElementContentAsBase64Async>d__.<>1__state = -1;
			<ReadElementContentAsBase64Async>d__.<>t__builder.Start<XsdValidatingReader.<ReadElementContentAsBase64Async>d__198>(ref <ReadElementContentAsBase64Async>d__);
			return <ReadElementContentAsBase64Async>d__.<>t__builder.Task;
		}

		// Token: 0x06001784 RID: 6020 RVA: 0x000E0F60 File Offset: 0x000DFB60
		public override Task<int> ReadElementContentAsBinHexAsync(byte[] buffer, int index, int count)
		{
			XsdValidatingReader.<ReadElementContentAsBinHexAsync>d__199 <ReadElementContentAsBinHexAsync>d__;
			<ReadElementContentAsBinHexAsync>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ReadElementContentAsBinHexAsync>d__.<>4__this = this;
			<ReadElementContentAsBinHexAsync>d__.buffer = buffer;
			<ReadElementContentAsBinHexAsync>d__.index = index;
			<ReadElementContentAsBinHexAsync>d__.count = count;
			<ReadElementContentAsBinHexAsync>d__.<>1__state = -1;
			<ReadElementContentAsBinHexAsync>d__.<>t__builder.Start<XsdValidatingReader.<ReadElementContentAsBinHexAsync>d__199>(ref <ReadElementContentAsBinHexAsync>d__);
			return <ReadElementContentAsBinHexAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001785 RID: 6021 RVA: 0x000E0FBC File Offset: 0x000DFBBC
		private Task ProcessReaderEventAsync()
		{
			if (this._replayCache)
			{
				return Task.CompletedTask;
			}
			switch (this._coreReader.NodeType)
			{
			case XmlNodeType.Element:
				return this.ProcessElementEventAsync();
			case XmlNodeType.Text:
			case XmlNodeType.CDATA:
				this._validator.ValidateText(new XmlValueGetter(this.GetStringValue));
				break;
			case XmlNodeType.EntityReference:
				throw new InvalidOperationException();
			case XmlNodeType.DocumentType:
				this._validator.SetDtdSchemaInfo(this._coreReader.DtdInfo);
				break;
			case XmlNodeType.Whitespace:
			case XmlNodeType.SignificantWhitespace:
				this._validator.ValidateWhitespace(new XmlValueGetter(this.GetStringValue));
				break;
			case XmlNodeType.EndElement:
				return this.ProcessEndElementEventAsync();
			}
			return Task.CompletedTask;
		}

		// Token: 0x06001786 RID: 6022 RVA: 0x000E108C File Offset: 0x000DFC8C
		private Task ProcessElementEventAsync()
		{
			XsdValidatingReader.<ProcessElementEventAsync>d__201 <ProcessElementEventAsync>d__;
			<ProcessElementEventAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ProcessElementEventAsync>d__.<>4__this = this;
			<ProcessElementEventAsync>d__.<>1__state = -1;
			<ProcessElementEventAsync>d__.<>t__builder.Start<XsdValidatingReader.<ProcessElementEventAsync>d__201>(ref <ProcessElementEventAsync>d__);
			return <ProcessElementEventAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001787 RID: 6023 RVA: 0x000E10D0 File Offset: 0x000DFCD0
		private Task ProcessEndElementEventAsync()
		{
			XsdValidatingReader.<ProcessEndElementEventAsync>d__202 <ProcessEndElementEventAsync>d__;
			<ProcessEndElementEventAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ProcessEndElementEventAsync>d__.<>4__this = this;
			<ProcessEndElementEventAsync>d__.<>1__state = -1;
			<ProcessEndElementEventAsync>d__.<>t__builder.Start<XsdValidatingReader.<ProcessEndElementEventAsync>d__202>(ref <ProcessEndElementEventAsync>d__);
			return <ProcessEndElementEventAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001788 RID: 6024 RVA: 0x000E1114 File Offset: 0x000DFD14
		private Task ProcessInlineSchemaAsync()
		{
			XsdValidatingReader.<ProcessInlineSchemaAsync>d__203 <ProcessInlineSchemaAsync>d__;
			<ProcessInlineSchemaAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ProcessInlineSchemaAsync>d__.<>4__this = this;
			<ProcessInlineSchemaAsync>d__.<>1__state = -1;
			<ProcessInlineSchemaAsync>d__.<>t__builder.Start<XsdValidatingReader.<ProcessInlineSchemaAsync>d__203>(ref <ProcessInlineSchemaAsync>d__);
			return <ProcessInlineSchemaAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001789 RID: 6025 RVA: 0x000E1157 File Offset: 0x000DFD57
		private Task<object> InternalReadContentAsObjectAsync()
		{
			return this.InternalReadContentAsObjectAsync(false);
		}

		// Token: 0x0600178A RID: 6026 RVA: 0x000E1160 File Offset: 0x000DFD60
		private Task<object> InternalReadContentAsObjectAsync(bool unwrapTypedValue)
		{
			XsdValidatingReader.<InternalReadContentAsObjectAsync>d__205 <InternalReadContentAsObjectAsync>d__;
			<InternalReadContentAsObjectAsync>d__.<>t__builder = AsyncTaskMethodBuilder<object>.Create();
			<InternalReadContentAsObjectAsync>d__.<>4__this = this;
			<InternalReadContentAsObjectAsync>d__.unwrapTypedValue = unwrapTypedValue;
			<InternalReadContentAsObjectAsync>d__.<>1__state = -1;
			<InternalReadContentAsObjectAsync>d__.<>t__builder.Start<XsdValidatingReader.<InternalReadContentAsObjectAsync>d__205>(ref <InternalReadContentAsObjectAsync>d__);
			return <InternalReadContentAsObjectAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600178B RID: 6027 RVA: 0x000E11AC File Offset: 0x000DFDAC
		private Task<Tuple<string, object>> InternalReadContentAsObjectTupleAsync(bool unwrapTypedValue)
		{
			XsdValidatingReader.<InternalReadContentAsObjectTupleAsync>d__206 <InternalReadContentAsObjectTupleAsync>d__;
			<InternalReadContentAsObjectTupleAsync>d__.<>t__builder = AsyncTaskMethodBuilder<Tuple<string, object>>.Create();
			<InternalReadContentAsObjectTupleAsync>d__.<>4__this = this;
			<InternalReadContentAsObjectTupleAsync>d__.unwrapTypedValue = unwrapTypedValue;
			<InternalReadContentAsObjectTupleAsync>d__.<>1__state = -1;
			<InternalReadContentAsObjectTupleAsync>d__.<>t__builder.Start<XsdValidatingReader.<InternalReadContentAsObjectTupleAsync>d__206>(ref <InternalReadContentAsObjectTupleAsync>d__);
			return <InternalReadContentAsObjectTupleAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600178C RID: 6028 RVA: 0x000E11F7 File Offset: 0x000DFDF7
		private Task<Tuple<XmlSchemaType, object>> InternalReadElementContentAsObjectAsync()
		{
			return this.InternalReadElementContentAsObjectAsync(false);
		}

		// Token: 0x0600178D RID: 6029 RVA: 0x000E1200 File Offset: 0x000DFE00
		private Task<Tuple<XmlSchemaType, object>> InternalReadElementContentAsObjectAsync(bool unwrapTypedValue)
		{
			XsdValidatingReader.<InternalReadElementContentAsObjectAsync>d__208 <InternalReadElementContentAsObjectAsync>d__;
			<InternalReadElementContentAsObjectAsync>d__.<>t__builder = AsyncTaskMethodBuilder<Tuple<XmlSchemaType, object>>.Create();
			<InternalReadElementContentAsObjectAsync>d__.<>4__this = this;
			<InternalReadElementContentAsObjectAsync>d__.unwrapTypedValue = unwrapTypedValue;
			<InternalReadElementContentAsObjectAsync>d__.<>1__state = -1;
			<InternalReadElementContentAsObjectAsync>d__.<>t__builder.Start<XsdValidatingReader.<InternalReadElementContentAsObjectAsync>d__208>(ref <InternalReadElementContentAsObjectAsync>d__);
			return <InternalReadElementContentAsObjectAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600178E RID: 6030 RVA: 0x000E124C File Offset: 0x000DFE4C
		private Task<Tuple<XmlSchemaType, string, object>> InternalReadElementContentAsObjectTupleAsync(bool unwrapTypedValue)
		{
			XsdValidatingReader.<InternalReadElementContentAsObjectTupleAsync>d__209 <InternalReadElementContentAsObjectTupleAsync>d__;
			<InternalReadElementContentAsObjectTupleAsync>d__.<>t__builder = AsyncTaskMethodBuilder<Tuple<XmlSchemaType, string, object>>.Create();
			<InternalReadElementContentAsObjectTupleAsync>d__.<>4__this = this;
			<InternalReadElementContentAsObjectTupleAsync>d__.unwrapTypedValue = unwrapTypedValue;
			<InternalReadElementContentAsObjectTupleAsync>d__.<>1__state = -1;
			<InternalReadElementContentAsObjectTupleAsync>d__.<>t__builder.Start<XsdValidatingReader.<InternalReadElementContentAsObjectTupleAsync>d__209>(ref <InternalReadElementContentAsObjectTupleAsync>d__);
			return <InternalReadElementContentAsObjectTupleAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600178F RID: 6031 RVA: 0x000E1298 File Offset: 0x000DFE98
		private Task<object> ReadTillEndElementAsync()
		{
			XsdValidatingReader.<ReadTillEndElementAsync>d__210 <ReadTillEndElementAsync>d__;
			<ReadTillEndElementAsync>d__.<>t__builder = AsyncTaskMethodBuilder<object>.Create();
			<ReadTillEndElementAsync>d__.<>4__this = this;
			<ReadTillEndElementAsync>d__.<>1__state = -1;
			<ReadTillEndElementAsync>d__.<>t__builder.Start<XsdValidatingReader.<ReadTillEndElementAsync>d__210>(ref <ReadTillEndElementAsync>d__);
			return <ReadTillEndElementAsync>d__.<>t__builder.Task;
		}

		// Token: 0x04000C3A RID: 3130
		private XmlReader _coreReader;

		// Token: 0x04000C3B RID: 3131
		private readonly IXmlNamespaceResolver _coreReaderNSResolver;

		// Token: 0x04000C3C RID: 3132
		private readonly IXmlNamespaceResolver _thisNSResolver;

		// Token: 0x04000C3D RID: 3133
		private XmlSchemaValidator _validator;

		// Token: 0x04000C3E RID: 3134
		private readonly XmlResolver _xmlResolver;

		// Token: 0x04000C3F RID: 3135
		private readonly ValidationEventHandler _validationEvent;

		// Token: 0x04000C40 RID: 3136
		private XsdValidatingReader.ValidatingReaderState _validationState;

		// Token: 0x04000C41 RID: 3137
		private XmlValueGetter _valueGetter;

		// Token: 0x04000C42 RID: 3138
		private readonly XmlNamespaceManager _nsManager;

		// Token: 0x04000C43 RID: 3139
		private readonly bool _manageNamespaces;

		// Token: 0x04000C44 RID: 3140
		private readonly bool _processInlineSchema;

		// Token: 0x04000C45 RID: 3141
		private bool _replayCache;

		// Token: 0x04000C46 RID: 3142
		private ValidatingReaderNodeData _cachedNode;

		// Token: 0x04000C47 RID: 3143
		private AttributePSVIInfo _attributePSVI;

		// Token: 0x04000C48 RID: 3144
		private int _attributeCount;

		// Token: 0x04000C49 RID: 3145
		private int _coreReaderAttributeCount;

		// Token: 0x04000C4A RID: 3146
		private int _currentAttrIndex;

		// Token: 0x04000C4B RID: 3147
		private AttributePSVIInfo[] _attributePSVINodes;

		// Token: 0x04000C4C RID: 3148
		private ArrayList _defaultAttributes;

		// Token: 0x04000C4D RID: 3149
		private Parser _inlineSchemaParser;

		// Token: 0x04000C4E RID: 3150
		private object _atomicValue;

		// Token: 0x04000C4F RID: 3151
		private XmlSchemaInfo _xmlSchemaInfo;

		// Token: 0x04000C50 RID: 3152
		private string _originalAtomicValueString;

		// Token: 0x04000C51 RID: 3153
		private readonly XmlNameTable _coreReaderNameTable;

		// Token: 0x04000C52 RID: 3154
		private XsdCachingReader _cachingReader;

		// Token: 0x04000C53 RID: 3155
		private ValidatingReaderNodeData _textNode;

		// Token: 0x04000C54 RID: 3156
		private string _nsXmlNs;

		// Token: 0x04000C55 RID: 3157
		private string _nsXs;

		// Token: 0x04000C56 RID: 3158
		private string _nsXsi;

		// Token: 0x04000C57 RID: 3159
		private string _xsiType;

		// Token: 0x04000C58 RID: 3160
		private string _xsiNil;

		// Token: 0x04000C59 RID: 3161
		private string _xsdSchema;

		// Token: 0x04000C5A RID: 3162
		private string _xsiSchemaLocation;

		// Token: 0x04000C5B RID: 3163
		private string _xsiNoNamespaceSchemaLocation;

		// Token: 0x04000C5C RID: 3164
		private IXmlLineInfo _lineInfo;

		// Token: 0x04000C5D RID: 3165
		private ReadContentAsBinaryHelper _readBinaryHelper;

		// Token: 0x04000C5E RID: 3166
		private XsdValidatingReader.ValidatingReaderState _savedState;

		// Token: 0x04000C5F RID: 3167
		private static volatile Type s_typeOfString;

		// Token: 0x02000222 RID: 546
		private enum ValidatingReaderState
		{
			// Token: 0x04000C61 RID: 3169
			None,
			// Token: 0x04000C62 RID: 3170
			Init,
			// Token: 0x04000C63 RID: 3171
			Read,
			// Token: 0x04000C64 RID: 3172
			OnDefaultAttribute = -1,
			// Token: 0x04000C65 RID: 3173
			OnReadAttributeValue = -2,
			// Token: 0x04000C66 RID: 3174
			OnAttribute = 3,
			// Token: 0x04000C67 RID: 3175
			ClearAttributes,
			// Token: 0x04000C68 RID: 3176
			ParseInlineSchema,
			// Token: 0x04000C69 RID: 3177
			ReadAhead,
			// Token: 0x04000C6A RID: 3178
			OnReadBinaryContent,
			// Token: 0x04000C6B RID: 3179
			ReaderClosed,
			// Token: 0x04000C6C RID: 3180
			EOF,
			// Token: 0x04000C6D RID: 3181
			Error
		}
	}
}
