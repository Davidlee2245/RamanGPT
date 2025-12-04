using System;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace System.Xml.Schema
{
	// Token: 0x020002B5 RID: 693
	internal class BaseValidator
	{
		// Token: 0x06001D28 RID: 7464 RVA: 0x00102A30 File Offset: 0x00101630
		public BaseValidator(BaseValidator other)
		{
			this.reader = other.reader;
			this._schemaCollection = other._schemaCollection;
			this._eventHandling = other._eventHandling;
			this._nameTable = other._nameTable;
			this._schemaNames = other._schemaNames;
			this._positionInfo = other._positionInfo;
			this._xmlResolver = other._xmlResolver;
			this._baseUri = other._baseUri;
			this.elementName = other.elementName;
		}

		// Token: 0x06001D29 RID: 7465 RVA: 0x00102AAF File Offset: 0x001016AF
		public BaseValidator(XmlValidatingReaderImpl reader, XmlSchemaCollection schemaCollection, IValidationEventHandling eventHandling)
		{
			this.reader = reader;
			this._schemaCollection = schemaCollection;
			this._eventHandling = eventHandling;
			this._nameTable = reader.NameTable;
			this._positionInfo = PositionInfo.GetPositionInfo(reader);
			this.elementName = new XmlQualifiedName();
		}

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x06001D2A RID: 7466 RVA: 0x00102AEF File Offset: 0x001016EF
		public XmlValidatingReaderImpl Reader
		{
			get
			{
				return this.reader;
			}
		}

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x06001D2B RID: 7467 RVA: 0x00102AF7 File Offset: 0x001016F7
		public XmlSchemaCollection SchemaCollection
		{
			get
			{
				return this._schemaCollection;
			}
		}

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x06001D2C RID: 7468 RVA: 0x00102AFF File Offset: 0x001016FF
		public XmlNameTable NameTable
		{
			get
			{
				return this._nameTable;
			}
		}

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x06001D2D RID: 7469 RVA: 0x00102B08 File Offset: 0x00101708
		public SchemaNames SchemaNames
		{
			get
			{
				if (this._schemaNames != null)
				{
					return this._schemaNames;
				}
				if (this._schemaCollection != null)
				{
					this._schemaNames = this._schemaCollection.GetSchemaNames(this._nameTable);
				}
				else
				{
					this._schemaNames = new SchemaNames(this._nameTable);
				}
				return this._schemaNames;
			}
		}

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x06001D2E RID: 7470 RVA: 0x00102B5C File Offset: 0x0010175C
		public PositionInfo PositionInfo
		{
			get
			{
				return this._positionInfo;
			}
		}

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x06001D2F RID: 7471 RVA: 0x00102B64 File Offset: 0x00101764
		// (set) Token: 0x06001D30 RID: 7472 RVA: 0x00102B6C File Offset: 0x0010176C
		public XmlResolver XmlResolver
		{
			get
			{
				return this._xmlResolver;
			}
			set
			{
				this._xmlResolver = value;
			}
		}

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x06001D31 RID: 7473 RVA: 0x00102B75 File Offset: 0x00101775
		// (set) Token: 0x06001D32 RID: 7474 RVA: 0x00102B7D File Offset: 0x0010177D
		public Uri BaseUri
		{
			get
			{
				return this._baseUri;
			}
			set
			{
				this._baseUri = value;
			}
		}

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x06001D33 RID: 7475 RVA: 0x00102B86 File Offset: 0x00101786
		public ValidationEventHandler EventHandler
		{
			get
			{
				return (ValidationEventHandler)this._eventHandling.EventHandler;
			}
		}

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x06001D34 RID: 7476 RVA: 0x00102B98 File Offset: 0x00101798
		public SchemaInfo SchemaInfo
		{
			get
			{
				return this.schemaInfo;
			}
		}

		// Token: 0x170008F3 RID: 2291
		// (set) Token: 0x06001D35 RID: 7477 RVA: 0x00102BA0 File Offset: 0x001017A0
		public IDtdInfo DtdInfo
		{
			[param: DisallowNull]
			set
			{
				SchemaInfo schemaInfo = value as SchemaInfo;
				if (schemaInfo == null)
				{
					throw new XmlException(SR.Xml_InternalError, string.Empty);
				}
				this.schemaInfo = schemaInfo;
			}
		}

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x06001D36 RID: 7478 RVA: 0x00070238 File Offset: 0x0006EE38
		public virtual bool PreserveWhitespace
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001D37 RID: 7479 RVA: 0x00070D8A File Offset: 0x0006F98A
		public virtual void Validate()
		{
		}

		// Token: 0x06001D38 RID: 7480 RVA: 0x00070D8A File Offset: 0x0006F98A
		public virtual void CompleteValidation()
		{
		}

		// Token: 0x06001D39 RID: 7481 RVA: 0x0007140A File Offset: 0x0007000A
		public virtual object FindId(string name)
		{
			return null;
		}

		// Token: 0x06001D3A RID: 7482 RVA: 0x00102BD0 File Offset: 0x001017D0
		public void ValidateText()
		{
			if (this.context.NeedValidateChildren)
			{
				if (this.context.IsNill)
				{
					this.SendValidationEvent(SR.Sch_ContentInNill, XmlSchemaValidator.QNameString(this.context.LocalName, this.context.Namespace));
					return;
				}
				ContentValidator contentValidator = this.context.ElementDecl.ContentValidator;
				XmlSchemaContentType contentType = contentValidator.ContentType;
				if (contentType == XmlSchemaContentType.ElementOnly)
				{
					ArrayList arrayList = contentValidator.ExpectedElements(this.context, false);
					if (arrayList == null)
					{
						this.SendValidationEvent(SR.Sch_InvalidTextInElement, XmlSchemaValidator.BuildElementName(this.context.LocalName, this.context.Namespace));
					}
					else
					{
						this.SendValidationEvent(SR.Sch_InvalidTextInElementExpecting, new string[]
						{
							XmlSchemaValidator.BuildElementName(this.context.LocalName, this.context.Namespace),
							XmlSchemaValidator.PrintExpectedElements(arrayList, false)
						});
					}
				}
				else if (contentType == XmlSchemaContentType.Empty)
				{
					this.SendValidationEvent(SR.Sch_InvalidTextInEmpty, string.Empty);
				}
				if (this.checkDatatype)
				{
					this.SaveTextValue(this.reader.Value);
				}
			}
		}

		// Token: 0x06001D3B RID: 7483 RVA: 0x00102CE0 File Offset: 0x001018E0
		public void ValidateWhitespace()
		{
			if (this.context.NeedValidateChildren)
			{
				XmlSchemaContentType contentType = this.context.ElementDecl.ContentValidator.ContentType;
				if (this.context.IsNill)
				{
					this.SendValidationEvent(SR.Sch_ContentInNill, XmlSchemaValidator.QNameString(this.context.LocalName, this.context.Namespace));
				}
				if (contentType == XmlSchemaContentType.Empty)
				{
					this.SendValidationEvent(SR.Sch_InvalidWhitespaceInEmpty, string.Empty);
				}
				if (this.checkDatatype)
				{
					this.SaveTextValue(this.reader.Value);
				}
			}
		}

		// Token: 0x06001D3C RID: 7484 RVA: 0x00102D70 File Offset: 0x00101970
		private void SaveTextValue(string value)
		{
			if (this.textString.Length == 0)
			{
				this.textString = value;
				return;
			}
			if (!this.hasSibling)
			{
				this.textValue.Append(this.textString);
				this.hasSibling = true;
			}
			this.textValue.Append(value);
		}

		// Token: 0x06001D3D RID: 7485 RVA: 0x00102DC0 File Offset: 0x001019C0
		protected void SendValidationEvent(string code)
		{
			this.SendValidationEvent(code, string.Empty);
		}

		// Token: 0x06001D3E RID: 7486 RVA: 0x00102DCE File Offset: 0x001019CE
		protected void SendValidationEvent(string code, string[] args)
		{
			this.SendValidationEvent(new XmlSchemaException(code, args, this.reader.BaseURI, this._positionInfo.LineNumber, this._positionInfo.LinePosition));
		}

		// Token: 0x06001D3F RID: 7487 RVA: 0x00102DFE File Offset: 0x001019FE
		protected void SendValidationEvent(string code, string arg)
		{
			this.SendValidationEvent(new XmlSchemaException(code, arg, this.reader.BaseURI, this._positionInfo.LineNumber, this._positionInfo.LinePosition));
		}

		// Token: 0x06001D40 RID: 7488 RVA: 0x00102E2E File Offset: 0x00101A2E
		protected void SendValidationEvent(XmlSchemaException e)
		{
			this.SendValidationEvent(e, XmlSeverityType.Error);
		}

		// Token: 0x06001D41 RID: 7489 RVA: 0x00102E38 File Offset: 0x00101A38
		protected void SendValidationEvent(string code, string msg, XmlSeverityType severity)
		{
			this.SendValidationEvent(new XmlSchemaException(code, msg, this.reader.BaseURI, this._positionInfo.LineNumber, this._positionInfo.LinePosition), severity);
		}

		// Token: 0x06001D42 RID: 7490 RVA: 0x00102E69 File Offset: 0x00101A69
		protected void SendValidationEvent(string code, string[] args, XmlSeverityType severity)
		{
			this.SendValidationEvent(new XmlSchemaException(code, args, this.reader.BaseURI, this._positionInfo.LineNumber, this._positionInfo.LinePosition), severity);
		}

		// Token: 0x06001D43 RID: 7491 RVA: 0x00102E9A File Offset: 0x00101A9A
		protected void SendValidationEvent(XmlSchemaException e, XmlSeverityType severity)
		{
			if (this._eventHandling != null)
			{
				this._eventHandling.SendEvent(e, severity);
				return;
			}
			if (severity == XmlSeverityType.Error)
			{
				throw e;
			}
		}

		// Token: 0x06001D44 RID: 7492 RVA: 0x00102EB8 File Offset: 0x00101AB8
		protected static void ProcessEntity(SchemaInfo sinfo, string name, object sender, ValidationEventHandler eventhandler, string baseUri, int lineNumber, int linePosition)
		{
			XmlSchemaException ex = null;
			SchemaEntity schemaEntity;
			if (!sinfo.GeneralEntities.TryGetValue(new XmlQualifiedName(name), out schemaEntity))
			{
				ex = new XmlSchemaException(SR.Sch_UndeclaredEntity, name, baseUri, lineNumber, linePosition);
			}
			else if (schemaEntity.NData.IsEmpty)
			{
				ex = new XmlSchemaException(SR.Sch_UnparsedEntityRef, name, baseUri, lineNumber, linePosition);
			}
			if (ex == null)
			{
				return;
			}
			if (eventhandler != null)
			{
				eventhandler(sender, new ValidationEventArgs(ex));
				return;
			}
			throw ex;
		}

		// Token: 0x06001D45 RID: 7493 RVA: 0x00102F28 File Offset: 0x00101B28
		protected static void ProcessEntity(SchemaInfo sinfo, string name, IValidationEventHandling eventHandling, string baseUriStr, int lineNumber, int linePosition)
		{
			string text = null;
			SchemaEntity schemaEntity;
			if (!sinfo.GeneralEntities.TryGetValue(new XmlQualifiedName(name), out schemaEntity))
			{
				text = SR.Sch_UndeclaredEntity;
			}
			else if (schemaEntity.NData.IsEmpty)
			{
				text = SR.Sch_UnparsedEntityRef;
			}
			if (text == null)
			{
				return;
			}
			XmlSchemaException ex = new XmlSchemaException(text, name, baseUriStr, lineNumber, linePosition);
			if (eventHandling != null)
			{
				eventHandling.SendEvent(ex, XmlSeverityType.Error);
				return;
			}
			throw ex;
		}

		// Token: 0x06001D46 RID: 7494 RVA: 0x00102F88 File Offset: 0x00101B88
		public static BaseValidator CreateInstance(ValidationType valType, XmlValidatingReaderImpl reader, XmlSchemaCollection schemaCollection, IValidationEventHandling eventHandling, bool processIdentityConstraints)
		{
			switch (valType)
			{
			case ValidationType.None:
				return new BaseValidator(reader, schemaCollection, eventHandling);
			case ValidationType.Auto:
				return new AutoValidator(reader, schemaCollection, eventHandling);
			case ValidationType.DTD:
				return new DtdValidator(reader, eventHandling, processIdentityConstraints);
			case ValidationType.XDR:
				return new XdrValidator(reader, schemaCollection, eventHandling);
			case ValidationType.Schema:
				return new XsdValidator(reader, schemaCollection, eventHandling);
			default:
				return null;
			}
		}

		// Token: 0x04000FA4 RID: 4004
		private readonly XmlSchemaCollection _schemaCollection;

		// Token: 0x04000FA5 RID: 4005
		private readonly IValidationEventHandling _eventHandling;

		// Token: 0x04000FA6 RID: 4006
		private readonly XmlNameTable _nameTable;

		// Token: 0x04000FA7 RID: 4007
		private SchemaNames _schemaNames;

		// Token: 0x04000FA8 RID: 4008
		private readonly PositionInfo _positionInfo;

		// Token: 0x04000FA9 RID: 4009
		private XmlResolver _xmlResolver;

		// Token: 0x04000FAA RID: 4010
		private Uri _baseUri;

		// Token: 0x04000FAB RID: 4011
		protected SchemaInfo schemaInfo;

		// Token: 0x04000FAC RID: 4012
		protected XmlValidatingReaderImpl reader;

		// Token: 0x04000FAD RID: 4013
		protected XmlQualifiedName elementName;

		// Token: 0x04000FAE RID: 4014
		protected ValidationState context;

		// Token: 0x04000FAF RID: 4015
		protected StringBuilder textValue;

		// Token: 0x04000FB0 RID: 4016
		protected string textString;

		// Token: 0x04000FB1 RID: 4017
		protected bool hasSibling;

		// Token: 0x04000FB2 RID: 4018
		protected bool checkDatatype;
	}
}
