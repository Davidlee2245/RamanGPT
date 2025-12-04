using System;

namespace System.Xml.Schema
{
	// Token: 0x020002B4 RID: 692
	internal class BaseProcessor
	{
		// Token: 0x06001D13 RID: 7443 RVA: 0x00102630 File Offset: 0x00101230
		public BaseProcessor(XmlNameTable nameTable, SchemaNames schemaNames, ValidationEventHandler eventHandler) : this(nameTable, schemaNames, eventHandler, new XmlSchemaCompilationSettings())
		{
		}

		// Token: 0x06001D14 RID: 7444 RVA: 0x00102640 File Offset: 0x00101240
		public BaseProcessor(XmlNameTable nameTable, SchemaNames schemaNames, ValidationEventHandler eventHandler, XmlSchemaCompilationSettings compilationSettings)
		{
			this._nameTable = nameTable;
			this._schemaNames = schemaNames;
			this._eventHandler = eventHandler;
			this._compilationSettings = compilationSettings;
			this._nsXml = nameTable.Add("http://www.w3.org/XML/1998/namespace");
		}

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x06001D15 RID: 7445 RVA: 0x00102676 File Offset: 0x00101276
		protected XmlNameTable NameTable
		{
			get
			{
				return this._nameTable;
			}
		}

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x06001D16 RID: 7446 RVA: 0x0010267E File Offset: 0x0010127E
		protected SchemaNames SchemaNames
		{
			get
			{
				if (this._schemaNames == null)
				{
					this._schemaNames = new SchemaNames(this._nameTable);
				}
				return this._schemaNames;
			}
		}

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x06001D17 RID: 7447 RVA: 0x0010269F File Offset: 0x0010129F
		protected ValidationEventHandler EventHandler
		{
			get
			{
				return this._eventHandler;
			}
		}

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x06001D18 RID: 7448 RVA: 0x001026A7 File Offset: 0x001012A7
		protected XmlSchemaCompilationSettings CompilationSettings
		{
			get
			{
				return this._compilationSettings;
			}
		}

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x06001D19 RID: 7449 RVA: 0x001026AF File Offset: 0x001012AF
		protected bool HasErrors
		{
			get
			{
				return this._errorCount != 0;
			}
		}

		// Token: 0x06001D1A RID: 7450 RVA: 0x001026BC File Offset: 0x001012BC
		protected void AddToTable(XmlSchemaObjectTable table, XmlQualifiedName qname, XmlSchemaObject item)
		{
			if (qname.Name.Length == 0)
			{
				return;
			}
			XmlSchemaObject xmlSchemaObject = table[qname];
			if (xmlSchemaObject == null)
			{
				table.Add(qname, item);
				return;
			}
			if (xmlSchemaObject == item)
			{
				return;
			}
			string code = SR.Sch_DupGlobalElement;
			if (item is XmlSchemaAttributeGroup)
			{
				string strA = this._nameTable.Add(qname.Namespace);
				if (Ref.Equal(strA, this._nsXml))
				{
					XmlSchema buildInSchema = Preprocessor.GetBuildInSchema();
					XmlSchemaObject xmlSchemaObject2 = buildInSchema.AttributeGroups[qname];
					if (xmlSchemaObject == xmlSchemaObject2)
					{
						table.Insert(qname, item);
						return;
					}
					if (item == xmlSchemaObject2)
					{
						return;
					}
				}
				else if (this.IsValidAttributeGroupRedefine(xmlSchemaObject, item, table))
				{
					return;
				}
				code = SR.Sch_DupAttributeGroup;
			}
			else if (item is XmlSchemaAttribute)
			{
				string strA2 = this._nameTable.Add(qname.Namespace);
				if (Ref.Equal(strA2, this._nsXml))
				{
					XmlSchema buildInSchema2 = Preprocessor.GetBuildInSchema();
					XmlSchemaObject xmlSchemaObject3 = buildInSchema2.Attributes[qname];
					if (xmlSchemaObject == xmlSchemaObject3)
					{
						table.Insert(qname, item);
						return;
					}
					if (item == xmlSchemaObject3)
					{
						return;
					}
				}
				code = SR.Sch_DupGlobalAttribute;
			}
			else if (item is XmlSchemaSimpleType)
			{
				if (this.IsValidTypeRedefine(xmlSchemaObject, item, table))
				{
					return;
				}
				code = SR.Sch_DupSimpleType;
			}
			else if (item is XmlSchemaComplexType)
			{
				if (this.IsValidTypeRedefine(xmlSchemaObject, item, table))
				{
					return;
				}
				code = SR.Sch_DupComplexType;
			}
			else if (item is XmlSchemaGroup)
			{
				if (this.IsValidGroupRedefine(xmlSchemaObject, item, table))
				{
					return;
				}
				code = SR.Sch_DupGroup;
			}
			else if (item is XmlSchemaNotation)
			{
				code = SR.Sch_DupNotation;
			}
			else if (item is XmlSchemaIdentityConstraint)
			{
				code = SR.Sch_DupIdentityConstraint;
			}
			this.SendValidationEvent(code, qname.ToString(), item);
		}

		// Token: 0x06001D1B RID: 7451 RVA: 0x0010283C File Offset: 0x0010143C
		private bool IsValidAttributeGroupRedefine(XmlSchemaObject existingObject, XmlSchemaObject item, XmlSchemaObjectTable table)
		{
			XmlSchemaAttributeGroup xmlSchemaAttributeGroup = item as XmlSchemaAttributeGroup;
			XmlSchemaAttributeGroup xmlSchemaAttributeGroup2 = existingObject as XmlSchemaAttributeGroup;
			if (xmlSchemaAttributeGroup2 == xmlSchemaAttributeGroup.Redefined)
			{
				if (xmlSchemaAttributeGroup2.AttributeUses.Count == 0)
				{
					table.Insert(xmlSchemaAttributeGroup.QualifiedName, xmlSchemaAttributeGroup);
					return true;
				}
			}
			else if (xmlSchemaAttributeGroup2.Redefined == xmlSchemaAttributeGroup)
			{
				return true;
			}
			return false;
		}

		// Token: 0x06001D1C RID: 7452 RVA: 0x00102888 File Offset: 0x00101488
		private bool IsValidGroupRedefine(XmlSchemaObject existingObject, XmlSchemaObject item, XmlSchemaObjectTable table)
		{
			XmlSchemaGroup xmlSchemaGroup = item as XmlSchemaGroup;
			XmlSchemaGroup xmlSchemaGroup2 = existingObject as XmlSchemaGroup;
			if (xmlSchemaGroup2 == xmlSchemaGroup.Redefined)
			{
				if (xmlSchemaGroup2.CanonicalParticle == null)
				{
					table.Insert(xmlSchemaGroup.QualifiedName, xmlSchemaGroup);
					return true;
				}
			}
			else if (xmlSchemaGroup2.Redefined == xmlSchemaGroup)
			{
				return true;
			}
			return false;
		}

		// Token: 0x06001D1D RID: 7453 RVA: 0x001028D0 File Offset: 0x001014D0
		private bool IsValidTypeRedefine(XmlSchemaObject existingObject, XmlSchemaObject item, XmlSchemaObjectTable table)
		{
			XmlSchemaType xmlSchemaType = item as XmlSchemaType;
			XmlSchemaType xmlSchemaType2 = existingObject as XmlSchemaType;
			if (xmlSchemaType2 == xmlSchemaType.Redefined)
			{
				if (xmlSchemaType2.ElementDecl == null)
				{
					table.Insert(xmlSchemaType.QualifiedName, xmlSchemaType);
					return true;
				}
			}
			else if (xmlSchemaType2.Redefined == xmlSchemaType)
			{
				return true;
			}
			return false;
		}

		// Token: 0x06001D1E RID: 7454 RVA: 0x00102917 File Offset: 0x00101517
		protected void SendValidationEvent(string code, XmlSchemaObject source)
		{
			this.SendValidationEvent(new XmlSchemaException(code, source), XmlSeverityType.Error);
		}

		// Token: 0x06001D1F RID: 7455 RVA: 0x00102927 File Offset: 0x00101527
		protected void SendValidationEvent(string code, string msg, XmlSchemaObject source)
		{
			this.SendValidationEvent(new XmlSchemaException(code, msg, source), XmlSeverityType.Error);
		}

		// Token: 0x06001D20 RID: 7456 RVA: 0x00102938 File Offset: 0x00101538
		protected void SendValidationEvent(string code, string msg1, string msg2, XmlSchemaObject source)
		{
			this.SendValidationEvent(new XmlSchemaException(code, new string[]
			{
				msg1,
				msg2
			}, source), XmlSeverityType.Error);
		}

		// Token: 0x06001D21 RID: 7457 RVA: 0x00102957 File Offset: 0x00101557
		protected void SendValidationEvent(string code, string[] args, Exception innerException, XmlSchemaObject source)
		{
			this.SendValidationEvent(new XmlSchemaException(code, args, innerException, source.SourceUri, source.LineNumber, source.LinePosition, source), XmlSeverityType.Error);
		}

		// Token: 0x06001D22 RID: 7458 RVA: 0x0010297F File Offset: 0x0010157F
		protected void SendValidationEvent(string code, string msg1, string msg2, string sourceUri, int lineNumber, int linePosition)
		{
			this.SendValidationEvent(new XmlSchemaException(code, new string[]
			{
				msg1,
				msg2
			}, sourceUri, lineNumber, linePosition), XmlSeverityType.Error);
		}

		// Token: 0x06001D23 RID: 7459 RVA: 0x001029A2 File Offset: 0x001015A2
		protected void SendValidationEvent(string code, XmlSchemaObject source, XmlSeverityType severity)
		{
			this.SendValidationEvent(new XmlSchemaException(code, source), severity);
		}

		// Token: 0x06001D24 RID: 7460 RVA: 0x001029B2 File Offset: 0x001015B2
		protected void SendValidationEvent(XmlSchemaException e)
		{
			this.SendValidationEvent(e, XmlSeverityType.Error);
		}

		// Token: 0x06001D25 RID: 7461 RVA: 0x001029BC File Offset: 0x001015BC
		protected void SendValidationEvent(string code, string msg, XmlSchemaObject source, XmlSeverityType severity)
		{
			this.SendValidationEvent(new XmlSchemaException(code, msg, source), severity);
		}

		// Token: 0x06001D26 RID: 7462 RVA: 0x001029CE File Offset: 0x001015CE
		protected void SendValidationEvent(XmlSchemaException e, XmlSeverityType severity)
		{
			if (severity == XmlSeverityType.Error)
			{
				this._errorCount++;
			}
			if (this._eventHandler != null)
			{
				this._eventHandler(null, new ValidationEventArgs(e, severity));
				return;
			}
			if (severity == XmlSeverityType.Error)
			{
				throw e;
			}
		}

		// Token: 0x06001D27 RID: 7463 RVA: 0x00102A02 File Offset: 0x00101602
		protected void SendValidationEventNoThrow(XmlSchemaException e, XmlSeverityType severity)
		{
			if (severity == XmlSeverityType.Error)
			{
				this._errorCount++;
			}
			if (this._eventHandler != null)
			{
				this._eventHandler(null, new ValidationEventArgs(e, severity));
			}
		}

		// Token: 0x04000F9E RID: 3998
		private readonly XmlNameTable _nameTable;

		// Token: 0x04000F9F RID: 3999
		private SchemaNames _schemaNames;

		// Token: 0x04000FA0 RID: 4000
		private readonly ValidationEventHandler _eventHandler;

		// Token: 0x04000FA1 RID: 4001
		private readonly XmlSchemaCompilationSettings _compilationSettings;

		// Token: 0x04000FA2 RID: 4002
		private int _errorCount;

		// Token: 0x04000FA3 RID: 4003
		private readonly string _nsXml;
	}
}
