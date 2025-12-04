using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x02000274 RID: 628
	internal class DtdParser : IDtdParser
	{
		// Token: 0x06001BE3 RID: 7139 RVA: 0x000F2A44 File Offset: 0x000F1644
		private DtdParser()
		{
		}

		// Token: 0x06001BE4 RID: 7140 RVA: 0x000F2AB1 File Offset: 0x000F16B1
		internal static IDtdParser Create()
		{
			return new DtdParser();
		}

		// Token: 0x06001BE5 RID: 7141 RVA: 0x000F2AB8 File Offset: 0x000F16B8
		private void Initialize(IDtdParserAdapter readerAdapter)
		{
			this._readerAdapter = readerAdapter;
			this._readerAdapterWithValidation = (readerAdapter as IDtdParserAdapterWithValidation);
			this._nameTable = readerAdapter.NameTable;
			IDtdParserAdapterWithValidation dtdParserAdapterWithValidation = readerAdapter as IDtdParserAdapterWithValidation;
			if (dtdParserAdapterWithValidation != null)
			{
				this._validate = dtdParserAdapterWithValidation.DtdValidation;
			}
			IDtdParserAdapterV1 dtdParserAdapterV = readerAdapter as IDtdParserAdapterV1;
			if (dtdParserAdapterV != null)
			{
				this._v1Compat = dtdParserAdapterV.V1CompatibilityMode;
				this._normalize = dtdParserAdapterV.Normalization;
				this._supportNamespaces = dtdParserAdapterV.Namespaces;
			}
			this._schemaInfo = new SchemaInfo();
			this._schemaInfo.SchemaType = SchemaType.DTD;
			this._stringBuilder = new StringBuilder();
			Uri baseUri = readerAdapter.BaseUri;
			if (baseUri != null)
			{
				this._documentBaseUri = baseUri.ToString();
			}
			this._freeFloatingDtd = false;
		}

		// Token: 0x06001BE6 RID: 7142 RVA: 0x000F2B70 File Offset: 0x000F1770
		private void InitializeFreeFloatingDtd(string baseUri, string docTypeName, string publicId, string systemId, string internalSubset, IDtdParserAdapter adapter)
		{
			this.Initialize(adapter);
			if (docTypeName == null || docTypeName.Length == 0)
			{
				throw XmlConvert.CreateInvalidNameArgumentException(docTypeName, "docTypeName");
			}
			XmlConvert.VerifyName(docTypeName);
			int num = docTypeName.IndexOf(':');
			if (num == -1)
			{
				this._schemaInfo.DocTypeName = new XmlQualifiedName(this._nameTable.Add(docTypeName));
			}
			else
			{
				this._schemaInfo.DocTypeName = new XmlQualifiedName(this._nameTable.Add(docTypeName.Substring(0, num)), this._nameTable.Add(docTypeName.Substring(num + 1)));
			}
			if (systemId != null && systemId.Length > 0)
			{
				int invCharPos;
				if ((invCharPos = this._xmlCharType.IsOnlyCharData(systemId)) >= 0)
				{
					this.ThrowInvalidChar(this._curPos, systemId, invCharPos);
				}
				this._systemId = systemId;
			}
			if (publicId != null && publicId.Length > 0)
			{
				int invCharPos;
				if ((invCharPos = this._xmlCharType.IsPublicId(publicId)) >= 0)
				{
					this.ThrowInvalidChar(this._curPos, publicId, invCharPos);
				}
				this._publicId = publicId;
			}
			if (internalSubset != null && internalSubset.Length > 0)
			{
				this._readerAdapter.PushInternalDtd(baseUri, internalSubset);
				this._hasFreeFloatingInternalSubset = true;
			}
			Uri baseUri2 = this._readerAdapter.BaseUri;
			if (baseUri2 != null)
			{
				this._documentBaseUri = baseUri2.ToString();
			}
			this._freeFloatingDtd = true;
		}

		// Token: 0x06001BE7 RID: 7143 RVA: 0x000F2CB9 File Offset: 0x000F18B9
		IDtdInfo IDtdParser.ParseInternalDtd(IDtdParserAdapter adapter, bool saveInternalSubset)
		{
			this.Initialize(adapter);
			this.Parse(saveInternalSubset);
			return this._schemaInfo;
		}

		// Token: 0x06001BE8 RID: 7144 RVA: 0x000F2CCF File Offset: 0x000F18CF
		IDtdInfo IDtdParser.ParseFreeFloatingDtd(string baseUri, string docTypeName, string publicId, string systemId, string internalSubset, IDtdParserAdapter adapter)
		{
			this.InitializeFreeFloatingDtd(baseUri, docTypeName, publicId, systemId, internalSubset, adapter);
			this.Parse(false);
			return this._schemaInfo;
		}

		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x06001BE9 RID: 7145 RVA: 0x000F2CED File Offset: 0x000F18ED
		private bool ParsingInternalSubset
		{
			get
			{
				return this._externalEntitiesDepth == 0;
			}
		}

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x06001BEA RID: 7146 RVA: 0x000F2CF8 File Offset: 0x000F18F8
		private bool IgnoreEntityReferences
		{
			get
			{
				return this._scanningFunction == DtdParser.ScanningFunction.CondSection3;
			}
		}

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x06001BEB RID: 7147 RVA: 0x000F2D04 File Offset: 0x000F1904
		private bool SaveInternalSubsetValue
		{
			get
			{
				return this._readerAdapter.EntityStackLength == 0 && this._internalSubsetValueSb != null;
			}
		}

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x06001BEC RID: 7148 RVA: 0x000F2D1E File Offset: 0x000F191E
		private bool ParsingTopLevelMarkup
		{
			get
			{
				return this._scanningFunction == DtdParser.ScanningFunction.SubsetContent || (this._scanningFunction == DtdParser.ScanningFunction.ParamEntitySpace && this._savedScanningFunction == DtdParser.ScanningFunction.SubsetContent);
			}
		}

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x06001BED RID: 7149 RVA: 0x000F2D3F File Offset: 0x000F193F
		private bool SupportNamespaces
		{
			get
			{
				return this._supportNamespaces;
			}
		}

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x06001BEE RID: 7150 RVA: 0x000F2D47 File Offset: 0x000F1947
		private bool Normalize
		{
			get
			{
				return this._normalize;
			}
		}

		// Token: 0x06001BEF RID: 7151 RVA: 0x000F2D50 File Offset: 0x000F1950
		private void Parse(bool saveInternalSubset)
		{
			if (this._freeFloatingDtd)
			{
				this.ParseFreeFloatingDtd();
			}
			else
			{
				this.ParseInDocumentDtd(saveInternalSubset);
			}
			this._schemaInfo.Finish();
			if (this._validate && this._undeclaredNotations != null)
			{
				foreach (DtdParser.UndeclaredNotation undeclaredNotation in this._undeclaredNotations.Values)
				{
					for (DtdParser.UndeclaredNotation undeclaredNotation2 = undeclaredNotation; undeclaredNotation2 != null; undeclaredNotation2 = undeclaredNotation2.next)
					{
						this.SendValidationEvent(XmlSeverityType.Error, new XmlSchemaException(SR.Sch_UndeclaredNotation, undeclaredNotation.name, this.BaseUriStr, undeclaredNotation.lineNo, undeclaredNotation.linePos));
					}
				}
			}
		}

		// Token: 0x06001BF0 RID: 7152 RVA: 0x000F2E0C File Offset: 0x000F1A0C
		private void ParseInDocumentDtd(bool saveInternalSubset)
		{
			this.LoadParsingBuffer();
			this._scanningFunction = DtdParser.ScanningFunction.QName;
			this._nextScaningFunction = DtdParser.ScanningFunction.Doctype1;
			if (this.GetToken(false) != DtdParser.Token.QName)
			{
				this.OnUnexpectedError();
			}
			this._schemaInfo.DocTypeName = this.GetNameQualified(true);
			DtdParser.Token token = this.GetToken(false);
			if (token == DtdParser.Token.SYSTEM || token == DtdParser.Token.PUBLIC)
			{
				this.ParseExternalId(token, DtdParser.Token.DOCTYPE, out this._publicId, out this._systemId);
				token = this.GetToken(false);
			}
			if (token != DtdParser.Token.GreaterThan)
			{
				if (token == DtdParser.Token.LeftBracket)
				{
					if (saveInternalSubset)
					{
						this.SaveParsingBuffer();
						this._internalSubsetValueSb = new StringBuilder();
					}
					this.ParseInternalSubset();
				}
				else
				{
					this.OnUnexpectedError();
				}
			}
			this.SaveParsingBuffer();
			if (this._systemId != null && this._systemId.Length > 0)
			{
				this.ParseExternalSubset();
			}
		}

		// Token: 0x06001BF1 RID: 7153 RVA: 0x000F2ECD File Offset: 0x000F1ACD
		private void ParseFreeFloatingDtd()
		{
			if (this._hasFreeFloatingInternalSubset)
			{
				this.LoadParsingBuffer();
				this.ParseInternalSubset();
				this.SaveParsingBuffer();
			}
			if (this._systemId != null && this._systemId.Length > 0)
			{
				this.ParseExternalSubset();
			}
		}

		// Token: 0x06001BF2 RID: 7154 RVA: 0x000F2F05 File Offset: 0x000F1B05
		private void ParseInternalSubset()
		{
			this.ParseSubset();
		}

		// Token: 0x06001BF3 RID: 7155 RVA: 0x000F2F10 File Offset: 0x000F1B10
		private void ParseExternalSubset()
		{
			if (!this._readerAdapter.PushExternalSubset(this._systemId, this._publicId))
			{
				return;
			}
			Uri baseUri = this._readerAdapter.BaseUri;
			if (baseUri != null)
			{
				this._externalDtdBaseUri = baseUri.ToString();
			}
			this._externalEntitiesDepth++;
			this.LoadParsingBuffer();
			this.ParseSubset();
		}

		// Token: 0x06001BF4 RID: 7156 RVA: 0x000F2F74 File Offset: 0x000F1B74
		private void ParseSubset()
		{
			for (;;)
			{
				DtdParser.Token token = this.GetToken(false);
				int currentEntityId = this._currentEntityId;
				switch (token)
				{
				case DtdParser.Token.AttlistDecl:
					this.ParseAttlistDecl();
					break;
				case DtdParser.Token.ElementDecl:
					this.ParseElementDecl();
					break;
				case DtdParser.Token.EntityDecl:
					this.ParseEntityDecl();
					break;
				case DtdParser.Token.NotationDecl:
					this.ParseNotationDecl();
					break;
				case DtdParser.Token.Comment:
					this.ParseComment();
					break;
				case DtdParser.Token.PI:
					this.ParsePI();
					break;
				case DtdParser.Token.CondSectionStart:
					if (this.ParsingInternalSubset)
					{
						this.Throw(this._curPos - 3, SR.Xml_InvalidConditionalSection);
					}
					this.ParseCondSection();
					currentEntityId = this._currentEntityId;
					break;
				case DtdParser.Token.CondSectionEnd:
					if (this._condSectionDepth > 0)
					{
						this._condSectionDepth--;
						if (this._validate && this._currentEntityId != this._condSectionEntityIds[this._condSectionDepth])
						{
							this.SendValidationEvent(this._curPos, XmlSeverityType.Error, SR.Sch_ParEntityRefNesting, string.Empty);
						}
					}
					else
					{
						this.Throw(this._curPos - 3, SR.Xml_UnexpectedCDataEnd);
					}
					break;
				case DtdParser.Token.Eof:
					goto IL_1A9;
				default:
					if (token == DtdParser.Token.RightBracket)
					{
						goto IL_126;
					}
					break;
				}
				if (this._currentEntityId != currentEntityId)
				{
					if (this._validate)
					{
						this.SendValidationEvent(this._curPos, XmlSeverityType.Error, SR.Sch_ParEntityRefNesting, string.Empty);
					}
					else if (!this._v1Compat)
					{
						this.Throw(this._curPos, SR.Sch_ParEntityRefNesting);
					}
				}
			}
			IL_126:
			if (this.ParsingInternalSubset)
			{
				if (this._condSectionDepth != 0)
				{
					this.Throw(this._curPos, SR.Xml_UnclosedConditionalSection);
				}
				if (this._internalSubsetValueSb != null)
				{
					this.SaveParsingBuffer(this._curPos - 1);
					this._schemaInfo.InternalDtdSubset = this._internalSubsetValueSb.ToString();
					this._internalSubsetValueSb = null;
				}
				if (this.GetToken(false) != DtdParser.Token.GreaterThan)
				{
					this.ThrowUnexpectedToken(this._curPos, ">");
					return;
				}
			}
			else
			{
				this.Throw(this._curPos, SR.Xml_ExpectDtdMarkup);
			}
			return;
			IL_1A9:
			if (this.ParsingInternalSubset && !this._freeFloatingDtd)
			{
				this.Throw(this._curPos, SR.Xml_IncompleteDtdContent);
			}
			if (this._condSectionDepth != 0)
			{
				this.Throw(this._curPos, SR.Xml_UnclosedConditionalSection);
			}
		}

		// Token: 0x06001BF5 RID: 7157 RVA: 0x000F31B8 File Offset: 0x000F1DB8
		private void ParseAttlistDecl()
		{
			if (this.GetToken(true) == DtdParser.Token.QName)
			{
				XmlQualifiedName nameQualified = this.GetNameQualified(true);
				SchemaElementDecl schemaElementDecl;
				if (!this._schemaInfo.ElementDecls.TryGetValue(nameQualified, out schemaElementDecl) && !this._schemaInfo.UndeclaredElementDecls.TryGetValue(nameQualified, out schemaElementDecl))
				{
					schemaElementDecl = new SchemaElementDecl(nameQualified, nameQualified.Namespace);
					this._schemaInfo.UndeclaredElementDecls.Add(nameQualified, schemaElementDecl);
				}
				SchemaAttDef schemaAttDef = null;
				DtdParser.Token token;
				for (;;)
				{
					token = this.GetToken(false);
					if (token != DtdParser.Token.QName)
					{
						break;
					}
					XmlQualifiedName nameQualified2 = this.GetNameQualified(true);
					schemaAttDef = new SchemaAttDef(nameQualified2, nameQualified2.Namespace);
					schemaAttDef.IsDeclaredInExternal = !this.ParsingInternalSubset;
					schemaAttDef.LineNumber = this.LineNo;
					schemaAttDef.LinePosition = this.LinePos - (this._curPos - this._tokenStartPos);
					bool flag = schemaElementDecl.GetAttDef(schemaAttDef.Name) != null;
					this.ParseAttlistType(schemaAttDef, schemaElementDecl, flag);
					this.ParseAttlistDefault(schemaAttDef, flag);
					if (schemaAttDef.Prefix.Length > 0 && schemaAttDef.Prefix.Equals("xml"))
					{
						if (schemaAttDef.Name.Name == "space")
						{
							if (this._v1Compat)
							{
								string text = schemaAttDef.DefaultValueExpanded.Trim();
								if (text.Equals("preserve") || text.Equals("default"))
								{
									schemaAttDef.Reserved = SchemaAttDef.Reserve.XmlSpace;
								}
							}
							else
							{
								schemaAttDef.Reserved = SchemaAttDef.Reserve.XmlSpace;
								if (schemaAttDef.TokenizedType != XmlTokenizedType.ENUMERATION)
								{
									this.Throw(SR.Xml_EnumerationRequired, string.Empty, schemaAttDef.LineNumber, schemaAttDef.LinePosition);
								}
								if (this._validate)
								{
									schemaAttDef.CheckXmlSpace(this._readerAdapterWithValidation.ValidationEventHandling);
								}
							}
						}
						else if (schemaAttDef.Name.Name == "lang")
						{
							schemaAttDef.Reserved = SchemaAttDef.Reserve.XmlLang;
						}
					}
					if (!flag)
					{
						schemaElementDecl.AddAttDef(schemaAttDef);
					}
				}
				if (token == DtdParser.Token.GreaterThan)
				{
					if (this._v1Compat && schemaAttDef != null && schemaAttDef.Prefix.Length > 0 && schemaAttDef.Prefix.Equals("xml") && schemaAttDef.Name.Name == "space")
					{
						schemaAttDef.Reserved = SchemaAttDef.Reserve.XmlSpace;
						if (schemaAttDef.Datatype.TokenizedType != XmlTokenizedType.ENUMERATION)
						{
							this.Throw(SR.Xml_EnumerationRequired, string.Empty, schemaAttDef.LineNumber, schemaAttDef.LinePosition);
						}
						if (this._validate)
						{
							schemaAttDef.CheckXmlSpace(this._readerAdapterWithValidation.ValidationEventHandling);
						}
					}
					return;
				}
			}
			this.OnUnexpectedError();
		}

		// Token: 0x06001BF6 RID: 7158 RVA: 0x000F3440 File Offset: 0x000F2040
		private void ParseAttlistType(SchemaAttDef attrDef, SchemaElementDecl elementDecl, bool ignoreErrors)
		{
			DtdParser.Token token = this.GetToken(true);
			if (token != DtdParser.Token.CDATA)
			{
				elementDecl.HasNonCDataAttribute = true;
			}
			if (this.IsAttributeValueType(token))
			{
				attrDef.TokenizedType = (XmlTokenizedType)token;
				attrDef.SchemaType = XmlSchemaType.GetBuiltInSimpleType(attrDef.Datatype.TypeCode);
				if (token == DtdParser.Token.ID)
				{
					if (this._validate && elementDecl.IsIdDeclared)
					{
						SchemaAttDef attDef = elementDecl.GetAttDef(attrDef.Name);
						if ((attDef == null || attDef.Datatype.TokenizedType != XmlTokenizedType.ID) && !ignoreErrors)
						{
							this.SendValidationEvent(XmlSeverityType.Error, SR.Sch_IdAttrDeclared, elementDecl.Name.ToString());
						}
					}
					elementDecl.IsIdDeclared = true;
					return;
				}
				if (token != DtdParser.Token.NOTATION)
				{
					return;
				}
				if (this._validate)
				{
					if (elementDecl.IsNotationDeclared && !ignoreErrors)
					{
						this.SendValidationEvent(this._curPos - 8, XmlSeverityType.Error, SR.Sch_DupNotationAttribute, elementDecl.Name.ToString());
					}
					else
					{
						if (elementDecl.ContentValidator != null && elementDecl.ContentValidator.ContentType == XmlSchemaContentType.Empty && !ignoreErrors)
						{
							this.SendValidationEvent(this._curPos - 8, XmlSeverityType.Error, SR.Sch_NotationAttributeOnEmptyElement, elementDecl.Name.ToString());
						}
						elementDecl.IsNotationDeclared = true;
					}
				}
				if (this.GetToken(true) == DtdParser.Token.LeftParen && this.GetToken(false) == DtdParser.Token.Name)
				{
					do
					{
						string nameString = this.GetNameString();
						if (!this._schemaInfo.Notations.ContainsKey(nameString))
						{
							this.AddUndeclaredNotation(nameString);
						}
						if (this._validate && !this._v1Compat && attrDef.Values != null && attrDef.Values.Contains(nameString) && !ignoreErrors)
						{
							this.SendValidationEvent(XmlSeverityType.Error, new XmlSchemaException(SR.Xml_AttlistDuplNotationValue, nameString, this.BaseUriStr, this.LineNo, this.LinePos));
						}
						attrDef.AddValue(nameString);
						DtdParser.Token token2 = this.GetToken(false);
						if (token2 == DtdParser.Token.RightParen)
						{
							return;
						}
						if (token2 != DtdParser.Token.Or)
						{
							break;
						}
					}
					while (this.GetToken(false) == DtdParser.Token.Name);
				}
			}
			else if (token == DtdParser.Token.LeftParen)
			{
				attrDef.TokenizedType = XmlTokenizedType.ENUMERATION;
				attrDef.SchemaType = XmlSchemaType.GetBuiltInSimpleType(attrDef.Datatype.TypeCode);
				if (this.GetToken(false) == DtdParser.Token.Nmtoken)
				{
					attrDef.AddValue(this.GetNameString());
					for (;;)
					{
						DtdParser.Token token3 = this.GetToken(false);
						if (token3 == DtdParser.Token.RightParen)
						{
							break;
						}
						if (token3 != DtdParser.Token.Or || this.GetToken(false) != DtdParser.Token.Nmtoken)
						{
							goto IL_286;
						}
						string nmtokenString = this.GetNmtokenString();
						if (this._validate && !this._v1Compat && attrDef.Values != null && attrDef.Values.Contains(nmtokenString) && !ignoreErrors)
						{
							this.SendValidationEvent(XmlSeverityType.Error, new XmlSchemaException(SR.Xml_AttlistDuplEnumValue, nmtokenString, this.BaseUriStr, this.LineNo, this.LinePos));
						}
						attrDef.AddValue(nmtokenString);
					}
					return;
				}
			}
			IL_286:
			this.OnUnexpectedError();
		}

		// Token: 0x06001BF7 RID: 7159 RVA: 0x000F36DC File Offset: 0x000F22DC
		private void ParseAttlistDefault(SchemaAttDef attrDef, bool ignoreErrors)
		{
			DtdParser.Token token = this.GetToken(true);
			switch (token)
			{
			case DtdParser.Token.REQUIRED:
				attrDef.Presence = SchemaDeclBase.Use.Required;
				return;
			case DtdParser.Token.IMPLIED:
				attrDef.Presence = SchemaDeclBase.Use.Implied;
				return;
			case DtdParser.Token.FIXED:
				attrDef.Presence = SchemaDeclBase.Use.Fixed;
				if (this.GetToken(true) != DtdParser.Token.Literal)
				{
					goto IL_CF;
				}
				break;
			default:
				if (token != DtdParser.Token.Literal)
				{
					goto IL_CF;
				}
				break;
			}
			if (this._validate && attrDef.Datatype.TokenizedType == XmlTokenizedType.ID && !ignoreErrors)
			{
				this.SendValidationEvent(this._curPos, XmlSeverityType.Error, SR.Sch_AttListPresence, string.Empty);
			}
			if (attrDef.TokenizedType != XmlTokenizedType.CDATA)
			{
				attrDef.DefaultValueExpanded = this.GetValueWithStrippedSpaces();
			}
			else
			{
				attrDef.DefaultValueExpanded = this.GetValue();
			}
			attrDef.ValueLineNumber = this._literalLineInfo.lineNo;
			attrDef.ValueLinePosition = this._literalLineInfo.linePos + 1;
			DtdValidator.SetDefaultTypedValue(attrDef, this._readerAdapter);
			return;
			IL_CF:
			this.OnUnexpectedError();
		}

		// Token: 0x06001BF8 RID: 7160 RVA: 0x000F37C0 File Offset: 0x000F23C0
		private void ParseElementDecl()
		{
			if (this.GetToken(true) == DtdParser.Token.QName)
			{
				SchemaElementDecl schemaElementDecl = null;
				XmlQualifiedName nameQualified = this.GetNameQualified(true);
				if (this._schemaInfo.ElementDecls.TryGetValue(nameQualified, out schemaElementDecl))
				{
					if (this._validate)
					{
						this.SendValidationEvent(this._curPos - nameQualified.Name.Length, XmlSeverityType.Error, SR.Sch_DupElementDecl, this.GetNameString());
					}
				}
				else
				{
					if (this._schemaInfo.UndeclaredElementDecls.TryGetValue(nameQualified, out schemaElementDecl))
					{
						this._schemaInfo.UndeclaredElementDecls.Remove(nameQualified);
					}
					else
					{
						schemaElementDecl = new SchemaElementDecl(nameQualified, nameQualified.Namespace);
					}
					this._schemaInfo.ElementDecls.Add(nameQualified, schemaElementDecl);
				}
				schemaElementDecl.IsDeclaredInExternal = !this.ParsingInternalSubset;
				DtdParser.Token token = this.GetToken(true);
				if (token != DtdParser.Token.LeftParen)
				{
					if (token != DtdParser.Token.ANY)
					{
						if (token != DtdParser.Token.EMPTY)
						{
							goto IL_181;
						}
						schemaElementDecl.ContentValidator = ContentValidator.Empty;
					}
					else
					{
						schemaElementDecl.ContentValidator = ContentValidator.Any;
					}
				}
				else
				{
					int currentEntityId = this._currentEntityId;
					DtdParser.Token token2 = this.GetToken(false);
					if (token2 != DtdParser.Token.None)
					{
						if (token2 != DtdParser.Token.PCDATA)
						{
							goto IL_181;
						}
						ParticleContentValidator particleContentValidator = new ParticleContentValidator(XmlSchemaContentType.Mixed);
						particleContentValidator.Start();
						particleContentValidator.OpenGroup();
						this.ParseElementMixedContent(particleContentValidator, currentEntityId);
						schemaElementDecl.ContentValidator = particleContentValidator.Finish(true);
					}
					else
					{
						ParticleContentValidator particleContentValidator2 = new ParticleContentValidator(XmlSchemaContentType.ElementOnly);
						particleContentValidator2.Start();
						particleContentValidator2.OpenGroup();
						this.ParseElementOnlyContent(particleContentValidator2, currentEntityId);
						schemaElementDecl.ContentValidator = particleContentValidator2.Finish(true);
					}
				}
				if (this.GetToken(false) != DtdParser.Token.GreaterThan)
				{
					this.ThrowUnexpectedToken(this._curPos, ">");
				}
				return;
			}
			IL_181:
			this.OnUnexpectedError();
		}

		// Token: 0x06001BF9 RID: 7161 RVA: 0x000F3954 File Offset: 0x000F2554
		private void ParseElementOnlyContent(ParticleContentValidator pcv, int startParenEntityId)
		{
			Stack<DtdParser.ParseElementOnlyContent_LocalFrame> stack = new Stack<DtdParser.ParseElementOnlyContent_LocalFrame>();
			DtdParser.ParseElementOnlyContent_LocalFrame parseElementOnlyContent_LocalFrame = new DtdParser.ParseElementOnlyContent_LocalFrame(startParenEntityId);
			stack.Push(parseElementOnlyContent_LocalFrame);
			for (;;)
			{
				DtdParser.Token token = this.GetToken(false);
				if (token != DtdParser.Token.QName)
				{
					if (token == DtdParser.Token.LeftParen)
					{
						pcv.OpenGroup();
						parseElementOnlyContent_LocalFrame = new DtdParser.ParseElementOnlyContent_LocalFrame(this._currentEntityId);
						stack.Push(parseElementOnlyContent_LocalFrame);
						continue;
					}
					if (token != DtdParser.Token.GreaterThan)
					{
						goto IL_148;
					}
					this.Throw(this._curPos, SR.Xml_InvalidContentModel);
					goto IL_14E;
				}
				else
				{
					pcv.AddName(this.GetNameQualified(true), null);
					this.ParseHowMany(pcv);
				}
				IL_78:
				DtdParser.Token token2 = this.GetToken(false);
				switch (token2)
				{
				case DtdParser.Token.RightParen:
					pcv.CloseGroup();
					if (this._validate && this._currentEntityId != parseElementOnlyContent_LocalFrame.startParenEntityId)
					{
						this.SendValidationEvent(this._curPos, XmlSeverityType.Error, SR.Sch_ParEntityRefNesting, string.Empty);
					}
					this.ParseHowMany(pcv);
					break;
				case DtdParser.Token.GreaterThan:
					this.Throw(this._curPos, SR.Xml_InvalidContentModel);
					break;
				case DtdParser.Token.Or:
					if (parseElementOnlyContent_LocalFrame.parsingSchema == DtdParser.Token.Comma)
					{
						this.Throw(this._curPos, SR.Xml_InvalidContentModel);
					}
					pcv.AddChoice();
					parseElementOnlyContent_LocalFrame.parsingSchema = DtdParser.Token.Or;
					continue;
				default:
					if (token2 == DtdParser.Token.Comma)
					{
						if (parseElementOnlyContent_LocalFrame.parsingSchema == DtdParser.Token.Or)
						{
							this.Throw(this._curPos, SR.Xml_InvalidContentModel);
						}
						pcv.AddSequence();
						parseElementOnlyContent_LocalFrame.parsingSchema = DtdParser.Token.Comma;
						continue;
					}
					goto IL_148;
				}
				IL_14E:
				stack.Pop();
				if (stack.Count > 0)
				{
					parseElementOnlyContent_LocalFrame = stack.Peek();
					goto IL_78;
				}
				break;
				IL_148:
				this.OnUnexpectedError();
				goto IL_14E;
			}
		}

		// Token: 0x06001BFA RID: 7162 RVA: 0x000F3ACC File Offset: 0x000F26CC
		private void ParseHowMany(ParticleContentValidator pcv)
		{
			switch (this.GetToken(false))
			{
			case DtdParser.Token.Star:
				pcv.AddStar();
				return;
			case DtdParser.Token.QMark:
				pcv.AddQMark();
				return;
			case DtdParser.Token.Plus:
				pcv.AddPlus();
				return;
			default:
				return;
			}
		}

		// Token: 0x06001BFB RID: 7163 RVA: 0x000F3B0C File Offset: 0x000F270C
		private void ParseElementMixedContent(ParticleContentValidator pcv, int startParenEntityId)
		{
			bool flag = false;
			int num = -1;
			int currentEntityId = this._currentEntityId;
			for (;;)
			{
				DtdParser.Token token = this.GetToken(false);
				if (token == DtdParser.Token.RightParen)
				{
					break;
				}
				if (token == DtdParser.Token.Or)
				{
					if (!flag)
					{
						flag = true;
					}
					else
					{
						pcv.AddChoice();
					}
					if (this._validate)
					{
						num = this._currentEntityId;
						if (currentEntityId < num)
						{
							this.SendValidationEvent(this._curPos, XmlSeverityType.Error, SR.Sch_ParEntityRefNesting, string.Empty);
						}
					}
					if (this.GetToken(false) == DtdParser.Token.QName)
					{
						XmlQualifiedName nameQualified = this.GetNameQualified(true);
						if (pcv.Exists(nameQualified) && this._validate)
						{
							this.SendValidationEvent(XmlSeverityType.Error, SR.Sch_DupElement, nameQualified.ToString());
						}
						pcv.AddName(nameQualified, null);
						if (!this._validate)
						{
							continue;
						}
						currentEntityId = this._currentEntityId;
						if (currentEntityId < num)
						{
							this.SendValidationEvent(this._curPos, XmlSeverityType.Error, SR.Sch_ParEntityRefNesting, string.Empty);
							continue;
						}
						continue;
					}
				}
				this.OnUnexpectedError();
			}
			pcv.CloseGroup();
			if (this._validate && this._currentEntityId != startParenEntityId)
			{
				this.SendValidationEvent(this._curPos, XmlSeverityType.Error, SR.Sch_ParEntityRefNesting, string.Empty);
			}
			if (this.GetToken(false) == DtdParser.Token.Star && flag)
			{
				pcv.AddStar();
				return;
			}
			if (flag)
			{
				this.ThrowUnexpectedToken(this._curPos, "*");
			}
		}

		// Token: 0x06001BFC RID: 7164 RVA: 0x000F3C4C File Offset: 0x000F284C
		private void ParseEntityDecl()
		{
			bool flag = false;
			DtdParser.Token token = this.GetToken(true);
			if (token != DtdParser.Token.Name)
			{
				if (token != DtdParser.Token.Percent)
				{
					goto IL_1D6;
				}
				flag = true;
				if (this.GetToken(true) != DtdParser.Token.Name)
				{
					goto IL_1D6;
				}
			}
			XmlQualifiedName nameQualified = this.GetNameQualified(false);
			SchemaEntity schemaEntity = new SchemaEntity(nameQualified, flag);
			schemaEntity.BaseURI = this.BaseUriStr;
			schemaEntity.DeclaredURI = ((this._externalDtdBaseUri.Length == 0) ? this._documentBaseUri : this._externalDtdBaseUri);
			if (flag)
			{
				if (!this._schemaInfo.ParameterEntities.ContainsKey(nameQualified))
				{
					this._schemaInfo.ParameterEntities.Add(nameQualified, schemaEntity);
				}
			}
			else if (!this._schemaInfo.GeneralEntities.ContainsKey(nameQualified))
			{
				this._schemaInfo.GeneralEntities.Add(nameQualified, schemaEntity);
			}
			schemaEntity.DeclaredInExternal = !this.ParsingInternalSubset;
			schemaEntity.ParsingInProgress = true;
			DtdParser.Token token2 = this.GetToken(true);
			if (token2 - DtdParser.Token.PUBLIC > 1)
			{
				if (token2 != DtdParser.Token.Literal)
				{
					goto IL_1D6;
				}
				schemaEntity.Text = this.GetValue();
				schemaEntity.Line = this._literalLineInfo.lineNo;
				schemaEntity.Pos = this._literalLineInfo.linePos;
			}
			else
			{
				string pubid;
				string url;
				this.ParseExternalId(token2, DtdParser.Token.EntityDecl, out pubid, out url);
				schemaEntity.IsExternal = true;
				schemaEntity.Url = url;
				schemaEntity.Pubid = pubid;
				if (this.GetToken(false) == DtdParser.Token.NData)
				{
					if (flag)
					{
						this.ThrowUnexpectedToken(this._curPos - 5, ">");
					}
					if (!this._whitespaceSeen)
					{
						this.Throw(this._curPos - 5, SR.Xml_ExpectingWhiteSpace, "NDATA");
					}
					if (this.GetToken(true) != DtdParser.Token.Name)
					{
						goto IL_1D6;
					}
					schemaEntity.NData = this.GetNameQualified(false);
					string name = schemaEntity.NData.Name;
					if (!this._schemaInfo.Notations.ContainsKey(name))
					{
						this.AddUndeclaredNotation(name);
					}
				}
			}
			if (this.GetToken(false) == DtdParser.Token.GreaterThan)
			{
				schemaEntity.ParsingInProgress = false;
				return;
			}
			IL_1D6:
			this.OnUnexpectedError();
		}

		// Token: 0x06001BFD RID: 7165 RVA: 0x000F3E38 File Offset: 0x000F2A38
		private void ParseNotationDecl()
		{
			if (this.GetToken(true) != DtdParser.Token.Name)
			{
				this.OnUnexpectedError();
			}
			XmlQualifiedName nameQualified = this.GetNameQualified(false);
			SchemaNotation schemaNotation = null;
			if (!this._schemaInfo.Notations.ContainsKey(nameQualified.Name))
			{
				if (this._undeclaredNotations != null)
				{
					this._undeclaredNotations.Remove(nameQualified.Name);
				}
				schemaNotation = new SchemaNotation(nameQualified);
				this._schemaInfo.Notations.Add(schemaNotation.Name.Name, schemaNotation);
			}
			else if (this._validate)
			{
				this.SendValidationEvent(this._curPos - nameQualified.Name.Length, XmlSeverityType.Error, SR.Sch_DupNotation, nameQualified.Name);
			}
			DtdParser.Token token = this.GetToken(true);
			if (token == DtdParser.Token.SYSTEM || token == DtdParser.Token.PUBLIC)
			{
				string pubid;
				string systemLiteral;
				this.ParseExternalId(token, DtdParser.Token.NOTATION, out pubid, out systemLiteral);
				if (schemaNotation != null)
				{
					schemaNotation.SystemLiteral = systemLiteral;
					schemaNotation.Pubid = pubid;
				}
			}
			else
			{
				this.OnUnexpectedError();
			}
			if (this.GetToken(false) != DtdParser.Token.GreaterThan)
			{
				this.OnUnexpectedError();
			}
		}

		// Token: 0x06001BFE RID: 7166 RVA: 0x000F3F2C File Offset: 0x000F2B2C
		private void AddUndeclaredNotation(string notationName)
		{
			if (this._undeclaredNotations == null)
			{
				this._undeclaredNotations = new Dictionary<string, DtdParser.UndeclaredNotation>();
			}
			DtdParser.UndeclaredNotation undeclaredNotation = new DtdParser.UndeclaredNotation(notationName, this.LineNo, this.LinePos - notationName.Length);
			DtdParser.UndeclaredNotation undeclaredNotation2;
			if (this._undeclaredNotations.TryGetValue(notationName, out undeclaredNotation2))
			{
				undeclaredNotation.next = undeclaredNotation2.next;
				undeclaredNotation2.next = undeclaredNotation;
				return;
			}
			this._undeclaredNotations.Add(notationName, undeclaredNotation);
		}

		// Token: 0x06001BFF RID: 7167 RVA: 0x000F3F98 File Offset: 0x000F2B98
		private void ParseComment()
		{
			this.SaveParsingBuffer();
			try
			{
				if (this.SaveInternalSubsetValue)
				{
					this._readerAdapter.ParseComment(this._internalSubsetValueSb);
					this._internalSubsetValueSb.Append("-->");
				}
				else
				{
					this._readerAdapter.ParseComment(null);
				}
			}
			catch (XmlException ex)
			{
				if (!(ex.ResString == SR.Xml_UnexpectedEOF) || this._currentEntityId == 0)
				{
					throw;
				}
				this.SendValidationEvent(XmlSeverityType.Error, SR.Sch_ParEntityRefNesting, null);
			}
			this.LoadParsingBuffer();
		}

		// Token: 0x06001C00 RID: 7168 RVA: 0x000F402C File Offset: 0x000F2C2C
		private void ParsePI()
		{
			this.SaveParsingBuffer();
			if (this.SaveInternalSubsetValue)
			{
				this._readerAdapter.ParsePI(this._internalSubsetValueSb);
				this._internalSubsetValueSb.Append("?>");
			}
			else
			{
				this._readerAdapter.ParsePI(null);
			}
			this.LoadParsingBuffer();
		}

		// Token: 0x06001C01 RID: 7169 RVA: 0x000F4080 File Offset: 0x000F2C80
		private void ParseCondSection()
		{
			int currentEntityId = this._currentEntityId;
			DtdParser.Token token = this.GetToken(false);
			if (token != DtdParser.Token.IGNORE)
			{
				if (token == DtdParser.Token.INCLUDE && this.GetToken(false) == DtdParser.Token.LeftBracket)
				{
					if (this._validate && currentEntityId != this._currentEntityId)
					{
						this.SendValidationEvent(this._curPos, XmlSeverityType.Error, SR.Sch_ParEntityRefNesting, string.Empty);
					}
					if (this._validate)
					{
						if (this._condSectionEntityIds == null)
						{
							this._condSectionEntityIds = new int[2];
						}
						else if (this._condSectionEntityIds.Length == this._condSectionDepth)
						{
							int[] array = new int[this._condSectionEntityIds.Length * 2];
							Array.Copy(this._condSectionEntityIds, array, this._condSectionEntityIds.Length);
							this._condSectionEntityIds = array;
						}
						this._condSectionEntityIds[this._condSectionDepth] = currentEntityId;
					}
					this._condSectionDepth++;
					return;
				}
			}
			else if (this.GetToken(false) == DtdParser.Token.LeftBracket)
			{
				if (this._validate && currentEntityId != this._currentEntityId)
				{
					this.SendValidationEvent(this._curPos, XmlSeverityType.Error, SR.Sch_ParEntityRefNesting, string.Empty);
				}
				if (this.GetToken(false) == DtdParser.Token.CondSectionEnd)
				{
					if (this._validate && currentEntityId != this._currentEntityId)
					{
						this.SendValidationEvent(this._curPos, XmlSeverityType.Error, SR.Sch_ParEntityRefNesting, string.Empty);
						return;
					}
					return;
				}
			}
			this.OnUnexpectedError();
		}

		// Token: 0x06001C02 RID: 7170 RVA: 0x000F41C8 File Offset: 0x000F2DC8
		private void ParseExternalId(DtdParser.Token idTokenType, DtdParser.Token declType, out string publicId, out string systemId)
		{
			LineInfo keywordLineInfo = new LineInfo(this.LineNo, this.LinePos - 6);
			publicId = null;
			systemId = null;
			if (this.GetToken(true) != DtdParser.Token.Literal)
			{
				this.ThrowUnexpectedToken(this._curPos, "\"", "'");
			}
			if (idTokenType == DtdParser.Token.SYSTEM)
			{
				systemId = this.GetValue();
				if (systemId.Contains('#'))
				{
					this.Throw(this._curPos - systemId.Length - 1, SR.Xml_FragmentId, new string[]
					{
						systemId.Substring(systemId.IndexOf('#')),
						systemId
					});
				}
				if (declType == DtdParser.Token.DOCTYPE && !this._freeFloatingDtd)
				{
					this._literalLineInfo.linePos = this._literalLineInfo.linePos + 1;
					this._readerAdapter.OnSystemId(systemId, keywordLineInfo, this._literalLineInfo);
					return;
				}
			}
			else
			{
				publicId = this.GetValue();
				int num;
				if ((num = this._xmlCharType.IsPublicId(publicId)) >= 0)
				{
					this.ThrowInvalidChar(this._curPos - 1 - publicId.Length + num, publicId, num);
				}
				if (declType == DtdParser.Token.DOCTYPE && !this._freeFloatingDtd)
				{
					this._literalLineInfo.linePos = this._literalLineInfo.linePos + 1;
					this._readerAdapter.OnPublicId(publicId, keywordLineInfo, this._literalLineInfo);
					if (this.GetToken(false) == DtdParser.Token.Literal)
					{
						if (!this._whitespaceSeen)
						{
							this.Throw(SR.Xml_ExpectingWhiteSpace, char.ToString(this._literalQuoteChar), this._literalLineInfo.lineNo, this._literalLineInfo.linePos);
						}
						systemId = this.GetValue();
						this._literalLineInfo.linePos = this._literalLineInfo.linePos + 1;
						this._readerAdapter.OnSystemId(systemId, keywordLineInfo, this._literalLineInfo);
						return;
					}
					this.ThrowUnexpectedToken(this._curPos, "\"", "'");
					return;
				}
				else
				{
					if (this.GetToken(false) == DtdParser.Token.Literal)
					{
						if (!this._whitespaceSeen)
						{
							this.Throw(SR.Xml_ExpectingWhiteSpace, char.ToString(this._literalQuoteChar), this._literalLineInfo.lineNo, this._literalLineInfo.linePos);
						}
						systemId = this.GetValue();
						return;
					}
					if (declType != DtdParser.Token.NOTATION)
					{
						this.ThrowUnexpectedToken(this._curPos, "\"", "'");
					}
				}
			}
		}

		// Token: 0x06001C03 RID: 7171 RVA: 0x000F43FC File Offset: 0x000F2FFC
		private DtdParser.Token GetToken(bool needWhiteSpace)
		{
			this._whitespaceSeen = false;
			for (;;)
			{
				char c = this._chars[this._curPos];
				if (c <= '\r')
				{
					if (c != '\0')
					{
						switch (c)
						{
						case '\t':
							goto IL_14D;
						case '\n':
							this._whitespaceSeen = true;
							this._curPos++;
							this._readerAdapter.OnNewLine(this._curPos);
							continue;
						case '\r':
							this._whitespaceSeen = true;
							if (this._chars[this._curPos + 1] == '\n')
							{
								if (this.Normalize)
								{
									this.SaveParsingBuffer();
									IDtdParserAdapter readerAdapter = this._readerAdapter;
									int currentPosition = readerAdapter.CurrentPosition;
									readerAdapter.CurrentPosition = currentPosition + 1;
								}
								this._curPos += 2;
							}
							else
							{
								if (this._curPos + 1 >= this._charsUsed && !this._readerAdapter.IsEof)
								{
									goto IL_388;
								}
								this._chars[this._curPos] = '\n';
								this._curPos++;
							}
							this._readerAdapter.OnNewLine(this._curPos);
							continue;
						}
						break;
					}
					if (this._curPos != this._charsUsed)
					{
						this.ThrowInvalidChar(this._chars, this._charsUsed, this._curPos);
						goto IL_388;
					}
					goto IL_388;
				}
				else if (c != ' ')
				{
					if (c != '%')
					{
						break;
					}
					if (this._charsUsed - this._curPos < 2)
					{
						goto IL_388;
					}
					if (this._xmlCharType.IsWhiteSpace(this._chars[this._curPos + 1]))
					{
						break;
					}
					if (this.IgnoreEntityReferences)
					{
						this._curPos++;
						continue;
					}
					this.HandleEntityReference(true, false, false);
					continue;
				}
				IL_14D:
				this._whitespaceSeen = true;
				this._curPos++;
				continue;
				IL_388:
				if ((this._readerAdapter.IsEof || this.ReadData() == 0) && !this.HandleEntityEnd(false))
				{
					if (this._scanningFunction == DtdParser.ScanningFunction.SubsetContent)
					{
						return DtdParser.Token.Eof;
					}
					this.Throw(this._curPos, SR.Xml_IncompleteDtdContent);
				}
			}
			if (needWhiteSpace && !this._whitespaceSeen && this._scanningFunction != DtdParser.ScanningFunction.ParamEntitySpace)
			{
				this.Throw(this._curPos, SR.Xml_ExpectingWhiteSpace, this.ParseUnexpectedToken(this._curPos));
			}
			this._tokenStartPos = this._curPos;
			for (;;)
			{
				switch (this._scanningFunction)
				{
				case DtdParser.ScanningFunction.SubsetContent:
					goto IL_2A9;
				case DtdParser.ScanningFunction.Name:
					goto IL_294;
				case DtdParser.ScanningFunction.QName:
					goto IL_29B;
				case DtdParser.ScanningFunction.Nmtoken:
					goto IL_2A2;
				case DtdParser.ScanningFunction.Doctype1:
					goto IL_2B0;
				case DtdParser.ScanningFunction.Doctype2:
					goto IL_2B7;
				case DtdParser.ScanningFunction.Element1:
					goto IL_2BE;
				case DtdParser.ScanningFunction.Element2:
					goto IL_2C5;
				case DtdParser.ScanningFunction.Element3:
					goto IL_2CC;
				case DtdParser.ScanningFunction.Element4:
					goto IL_2D3;
				case DtdParser.ScanningFunction.Element5:
					goto IL_2DA;
				case DtdParser.ScanningFunction.Element6:
					goto IL_2E1;
				case DtdParser.ScanningFunction.Element7:
					goto IL_2E8;
				case DtdParser.ScanningFunction.Attlist1:
					goto IL_2EF;
				case DtdParser.ScanningFunction.Attlist2:
					goto IL_2F6;
				case DtdParser.ScanningFunction.Attlist3:
					goto IL_2FD;
				case DtdParser.ScanningFunction.Attlist4:
					goto IL_304;
				case DtdParser.ScanningFunction.Attlist5:
					goto IL_30B;
				case DtdParser.ScanningFunction.Attlist6:
					goto IL_312;
				case DtdParser.ScanningFunction.Attlist7:
					goto IL_319;
				case DtdParser.ScanningFunction.Entity1:
					goto IL_33C;
				case DtdParser.ScanningFunction.Entity2:
					goto IL_343;
				case DtdParser.ScanningFunction.Entity3:
					goto IL_34A;
				case DtdParser.ScanningFunction.Notation1:
					goto IL_320;
				case DtdParser.ScanningFunction.CondSection1:
					goto IL_351;
				case DtdParser.ScanningFunction.CondSection2:
					goto IL_358;
				case DtdParser.ScanningFunction.CondSection3:
					goto IL_35F;
				case DtdParser.ScanningFunction.SystemId:
					goto IL_327;
				case DtdParser.ScanningFunction.PublicId1:
					goto IL_32E;
				case DtdParser.ScanningFunction.PublicId2:
					goto IL_335;
				case DtdParser.ScanningFunction.ClosingTag:
					goto IL_366;
				case DtdParser.ScanningFunction.ParamEntitySpace:
					this._whitespaceSeen = true;
					this._scanningFunction = this._savedScanningFunction;
					continue;
				}
				break;
			}
			return DtdParser.Token.None;
			IL_294:
			return this.ScanNameExpected();
			IL_29B:
			return this.ScanQNameExpected();
			IL_2A2:
			return this.ScanNmtokenExpected();
			IL_2A9:
			return this.ScanSubsetContent();
			IL_2B0:
			return this.ScanDoctype1();
			IL_2B7:
			return this.ScanDoctype2();
			IL_2BE:
			return this.ScanElement1();
			IL_2C5:
			return this.ScanElement2();
			IL_2CC:
			return this.ScanElement3();
			IL_2D3:
			return this.ScanElement4();
			IL_2DA:
			return this.ScanElement5();
			IL_2E1:
			return this.ScanElement6();
			IL_2E8:
			return this.ScanElement7();
			IL_2EF:
			return this.ScanAttlist1();
			IL_2F6:
			return this.ScanAttlist2();
			IL_2FD:
			return this.ScanAttlist3();
			IL_304:
			return this.ScanAttlist4();
			IL_30B:
			return this.ScanAttlist5();
			IL_312:
			return this.ScanAttlist6();
			IL_319:
			return this.ScanAttlist7();
			IL_320:
			return this.ScanNotation1();
			IL_327:
			return this.ScanSystemId();
			IL_32E:
			return this.ScanPublicId1();
			IL_335:
			return this.ScanPublicId2();
			IL_33C:
			return this.ScanEntity1();
			IL_343:
			return this.ScanEntity2();
			IL_34A:
			return this.ScanEntity3();
			IL_351:
			return this.ScanCondSection1();
			IL_358:
			return this.ScanCondSection2();
			IL_35F:
			return this.ScanCondSection3();
			IL_366:
			return this.ScanClosingTag();
		}

		// Token: 0x06001C04 RID: 7172 RVA: 0x000F47D8 File Offset: 0x000F33D8
		private DtdParser.Token ScanSubsetContent()
		{
			for (;;)
			{
				char c = this._chars[this._curPos];
				if (c != '<')
				{
					if (c == ']')
					{
						if (this._charsUsed - this._curPos < 2 && !this._readerAdapter.IsEof)
						{
							goto IL_513;
						}
						if (this._chars[this._curPos + 1] != ']')
						{
							goto Block_40;
						}
						if (this._charsUsed - this._curPos < 3 && !this._readerAdapter.IsEof)
						{
							goto IL_513;
						}
						if (this._chars[this._curPos + 1] == ']' && this._chars[this._curPos + 2] == '>')
						{
							goto Block_43;
						}
					}
					if (this._charsUsed - this._curPos != 0)
					{
						this.Throw(this._curPos, SR.Xml_ExpectDtdMarkup);
					}
				}
				else
				{
					char c2 = this._chars[this._curPos + 1];
					if (c2 != '!')
					{
						if (c2 == '?')
						{
							goto IL_41B;
						}
						if (this._charsUsed - this._curPos >= 2)
						{
							goto Block_38;
						}
					}
					else
					{
						char c3 = this._chars[this._curPos + 2];
						if (c3 <= 'A')
						{
							if (c3 != '-')
							{
								if (c3 == 'A')
								{
									if (this._charsUsed - this._curPos >= 9)
									{
										goto Block_22;
									}
									goto IL_513;
								}
							}
							else
							{
								if (this._chars[this._curPos + 3] == '-')
								{
									goto Block_35;
								}
								if (this._charsUsed - this._curPos >= 4)
								{
									this.Throw(this._curPos, SR.Xml_ExpectDtdMarkup);
									goto IL_513;
								}
								goto IL_513;
							}
						}
						else if (c3 != 'E')
						{
							if (c3 != 'N')
							{
								if (c3 == '[')
								{
									goto IL_38A;
								}
							}
							else
							{
								if (this._charsUsed - this._curPos >= 10)
								{
									goto Block_28;
								}
								goto IL_513;
							}
						}
						else if (this._chars[this._curPos + 3] == 'L')
						{
							if (this._charsUsed - this._curPos >= 9)
							{
								break;
							}
							goto IL_513;
						}
						else if (this._chars[this._curPos + 3] == 'N')
						{
							if (this._charsUsed - this._curPos >= 8)
							{
								goto Block_17;
							}
							goto IL_513;
						}
						else
						{
							if (this._charsUsed - this._curPos >= 4)
							{
								goto Block_21;
							}
							goto IL_513;
						}
						if (this._charsUsed - this._curPos >= 3)
						{
							this.Throw(this._curPos + 2, SR.Xml_ExpectDtdMarkup);
						}
					}
				}
				IL_513:
				if (this.ReadData() == 0)
				{
					this.Throw(this._charsUsed, SR.Xml_IncompleteDtdContent);
				}
			}
			if (this._chars[this._curPos + 4] != 'E' || this._chars[this._curPos + 5] != 'M' || this._chars[this._curPos + 6] != 'E' || this._chars[this._curPos + 7] != 'N' || this._chars[this._curPos + 8] != 'T')
			{
				this.Throw(this._curPos, SR.Xml_ExpectDtdMarkup);
			}
			this._curPos += 9;
			this._scanningFunction = DtdParser.ScanningFunction.QName;
			this._nextScaningFunction = DtdParser.ScanningFunction.Element1;
			return DtdParser.Token.ElementDecl;
			Block_17:
			if (this._chars[this._curPos + 4] != 'T' || this._chars[this._curPos + 5] != 'I' || this._chars[this._curPos + 6] != 'T' || this._chars[this._curPos + 7] != 'Y')
			{
				this.Throw(this._curPos, SR.Xml_ExpectDtdMarkup);
			}
			this._curPos += 8;
			this._scanningFunction = DtdParser.ScanningFunction.Entity1;
			return DtdParser.Token.EntityDecl;
			Block_21:
			this.Throw(this._curPos, SR.Xml_ExpectDtdMarkup);
			return DtdParser.Token.None;
			Block_22:
			if (this._chars[this._curPos + 3] != 'T' || this._chars[this._curPos + 4] != 'T' || this._chars[this._curPos + 5] != 'L' || this._chars[this._curPos + 6] != 'I' || this._chars[this._curPos + 7] != 'S' || this._chars[this._curPos + 8] != 'T')
			{
				this.Throw(this._curPos, SR.Xml_ExpectDtdMarkup);
			}
			this._curPos += 9;
			this._scanningFunction = DtdParser.ScanningFunction.QName;
			this._nextScaningFunction = DtdParser.ScanningFunction.Attlist1;
			return DtdParser.Token.AttlistDecl;
			Block_28:
			if (this._chars[this._curPos + 3] != 'O' || this._chars[this._curPos + 4] != 'T' || this._chars[this._curPos + 5] != 'A' || this._chars[this._curPos + 6] != 'T' || this._chars[this._curPos + 7] != 'I' || this._chars[this._curPos + 8] != 'O' || this._chars[this._curPos + 9] != 'N')
			{
				this.Throw(this._curPos, SR.Xml_ExpectDtdMarkup);
			}
			this._curPos += 10;
			this._scanningFunction = DtdParser.ScanningFunction.Name;
			this._nextScaningFunction = DtdParser.ScanningFunction.Notation1;
			return DtdParser.Token.NotationDecl;
			IL_38A:
			this._curPos += 3;
			this._scanningFunction = DtdParser.ScanningFunction.CondSection1;
			return DtdParser.Token.CondSectionStart;
			Block_35:
			this._curPos += 4;
			return DtdParser.Token.Comment;
			IL_41B:
			this._curPos += 2;
			return DtdParser.Token.PI;
			Block_38:
			this.Throw(this._curPos, SR.Xml_ExpectDtdMarkup);
			return DtdParser.Token.None;
			Block_40:
			this._curPos++;
			this._scanningFunction = DtdParser.ScanningFunction.ClosingTag;
			return DtdParser.Token.RightBracket;
			Block_43:
			this._curPos += 3;
			return DtdParser.Token.CondSectionEnd;
		}

		// Token: 0x06001C05 RID: 7173 RVA: 0x000F4D18 File Offset: 0x000F3918
		private DtdParser.Token ScanNameExpected()
		{
			this.ScanName();
			this._scanningFunction = this._nextScaningFunction;
			return DtdParser.Token.Name;
		}

		// Token: 0x06001C06 RID: 7174 RVA: 0x000F4D2E File Offset: 0x000F392E
		private DtdParser.Token ScanQNameExpected()
		{
			this.ScanQName();
			this._scanningFunction = this._nextScaningFunction;
			return DtdParser.Token.QName;
		}

		// Token: 0x06001C07 RID: 7175 RVA: 0x000F4D44 File Offset: 0x000F3944
		private DtdParser.Token ScanNmtokenExpected()
		{
			this.ScanNmtoken();
			this._scanningFunction = this._nextScaningFunction;
			return DtdParser.Token.Nmtoken;
		}

		// Token: 0x06001C08 RID: 7176 RVA: 0x000F4D5C File Offset: 0x000F395C
		private DtdParser.Token ScanDoctype1()
		{
			char c = this._chars[this._curPos];
			if (c <= 'P')
			{
				if (c == '>')
				{
					this._curPos++;
					this._scanningFunction = DtdParser.ScanningFunction.SubsetContent;
					return DtdParser.Token.GreaterThan;
				}
				if (c == 'P')
				{
					if (!this.EatPublicKeyword())
					{
						this.Throw(this._curPos, SR.Xml_ExpectExternalOrClose);
					}
					this._nextScaningFunction = DtdParser.ScanningFunction.Doctype2;
					this._scanningFunction = DtdParser.ScanningFunction.PublicId1;
					return DtdParser.Token.PUBLIC;
				}
			}
			else
			{
				if (c == 'S')
				{
					if (!this.EatSystemKeyword())
					{
						this.Throw(this._curPos, SR.Xml_ExpectExternalOrClose);
					}
					this._nextScaningFunction = DtdParser.ScanningFunction.Doctype2;
					this._scanningFunction = DtdParser.ScanningFunction.SystemId;
					return DtdParser.Token.SYSTEM;
				}
				if (c == '[')
				{
					this._curPos++;
					this._scanningFunction = DtdParser.ScanningFunction.SubsetContent;
					return DtdParser.Token.LeftBracket;
				}
			}
			this.Throw(this._curPos, SR.Xml_ExpectExternalOrClose);
			return DtdParser.Token.None;
		}

		// Token: 0x06001C09 RID: 7177 RVA: 0x000F4E38 File Offset: 0x000F3A38
		private DtdParser.Token ScanDoctype2()
		{
			char c = this._chars[this._curPos];
			if (c == '>')
			{
				this._curPos++;
				this._scanningFunction = DtdParser.ScanningFunction.SubsetContent;
				return DtdParser.Token.GreaterThan;
			}
			if (c == '[')
			{
				this._curPos++;
				this._scanningFunction = DtdParser.ScanningFunction.SubsetContent;
				return DtdParser.Token.LeftBracket;
			}
			this.Throw(this._curPos, SR.Xml_ExpectSubOrClose);
			return DtdParser.Token.None;
		}

		// Token: 0x06001C0A RID: 7178 RVA: 0x000F4EA0 File Offset: 0x000F3AA0
		private DtdParser.Token ScanClosingTag()
		{
			if (this._chars[this._curPos] != '>')
			{
				this.ThrowUnexpectedToken(this._curPos, ">");
			}
			this._curPos++;
			this._scanningFunction = DtdParser.ScanningFunction.SubsetContent;
			return DtdParser.Token.GreaterThan;
		}

		// Token: 0x06001C0B RID: 7179 RVA: 0x000F4EDC File Offset: 0x000F3ADC
		private DtdParser.Token ScanElement1()
		{
			for (;;)
			{
				char c = this._chars[this._curPos];
				if (c != '(')
				{
					if (c != 'A')
					{
						if (c != 'E')
						{
							goto IL_10A;
						}
						if (this._charsUsed - this._curPos >= 5)
						{
							if (this._chars[this._curPos + 1] == 'M' && this._chars[this._curPos + 2] == 'P' && this._chars[this._curPos + 3] == 'T' && this._chars[this._curPos + 4] == 'Y')
							{
								goto Block_7;
							}
							goto IL_10A;
						}
					}
					else if (this._charsUsed - this._curPos >= 3)
					{
						if (this._chars[this._curPos + 1] == 'N' && this._chars[this._curPos + 2] == 'Y')
						{
							goto Block_10;
						}
						goto IL_10A;
					}
					IL_11B:
					if (this.ReadData() == 0)
					{
						this.Throw(this._curPos, SR.Xml_IncompleteDtdContent);
						continue;
					}
					continue;
					IL_10A:
					this.Throw(this._curPos, SR.Xml_InvalidContentModel);
					goto IL_11B;
				}
				break;
			}
			this._scanningFunction = DtdParser.ScanningFunction.Element2;
			this._curPos++;
			return DtdParser.Token.LeftParen;
			Block_7:
			this._curPos += 5;
			this._scanningFunction = DtdParser.ScanningFunction.ClosingTag;
			return DtdParser.Token.EMPTY;
			Block_10:
			this._curPos += 3;
			this._scanningFunction = DtdParser.ScanningFunction.ClosingTag;
			return DtdParser.Token.ANY;
		}

		// Token: 0x06001C0C RID: 7180 RVA: 0x000F5024 File Offset: 0x000F3C24
		private DtdParser.Token ScanElement2()
		{
			if (this._chars[this._curPos] == '#')
			{
				while (this._charsUsed - this._curPos < 7)
				{
					if (this.ReadData() == 0)
					{
						this.Throw(this._curPos, SR.Xml_IncompleteDtdContent);
					}
				}
				if (this._chars[this._curPos + 1] == 'P' && this._chars[this._curPos + 2] == 'C' && this._chars[this._curPos + 3] == 'D' && this._chars[this._curPos + 4] == 'A' && this._chars[this._curPos + 5] == 'T' && this._chars[this._curPos + 6] == 'A')
				{
					this._curPos += 7;
					this._scanningFunction = DtdParser.ScanningFunction.Element6;
					return DtdParser.Token.PCDATA;
				}
				this.Throw(this._curPos + 1, SR.Xml_ExpectPcData);
			}
			this._scanningFunction = DtdParser.ScanningFunction.Element3;
			return DtdParser.Token.None;
		}

		// Token: 0x06001C0D RID: 7181 RVA: 0x000F5118 File Offset: 0x000F3D18
		private DtdParser.Token ScanElement3()
		{
			char c = this._chars[this._curPos];
			if (c == '(')
			{
				this._curPos++;
				return DtdParser.Token.LeftParen;
			}
			if (c != '>')
			{
				this.ScanQName();
				this._scanningFunction = DtdParser.ScanningFunction.Element4;
				return DtdParser.Token.QName;
			}
			this._curPos++;
			this._scanningFunction = DtdParser.ScanningFunction.SubsetContent;
			return DtdParser.Token.GreaterThan;
		}

		// Token: 0x06001C0E RID: 7182 RVA: 0x000F5178 File Offset: 0x000F3D78
		private DtdParser.Token ScanElement4()
		{
			this._scanningFunction = DtdParser.ScanningFunction.Element5;
			char c = this._chars[this._curPos];
			DtdParser.Token result;
			if (c != '*')
			{
				if (c != '+')
				{
					if (c != '?')
					{
						return DtdParser.Token.None;
					}
					result = DtdParser.Token.QMark;
				}
				else
				{
					result = DtdParser.Token.Plus;
				}
			}
			else
			{
				result = DtdParser.Token.Star;
			}
			if (this._whitespaceSeen)
			{
				this.Throw(this._curPos, SR.Xml_ExpectNoWhitespace);
			}
			this._curPos++;
			return result;
		}

		// Token: 0x06001C0F RID: 7183 RVA: 0x000F51E8 File Offset: 0x000F3DE8
		private DtdParser.Token ScanElement5()
		{
			char c = this._chars[this._curPos];
			if (c <= ',')
			{
				if (c == ')')
				{
					this._curPos++;
					this._scanningFunction = DtdParser.ScanningFunction.Element4;
					return DtdParser.Token.RightParen;
				}
				if (c == ',')
				{
					this._curPos++;
					this._scanningFunction = DtdParser.ScanningFunction.Element3;
					return DtdParser.Token.Comma;
				}
			}
			else
			{
				if (c == '>')
				{
					this._curPos++;
					this._scanningFunction = DtdParser.ScanningFunction.SubsetContent;
					return DtdParser.Token.GreaterThan;
				}
				if (c == '|')
				{
					this._curPos++;
					this._scanningFunction = DtdParser.ScanningFunction.Element3;
					return DtdParser.Token.Or;
				}
			}
			this.Throw(this._curPos, SR.Xml_ExpectOp);
			return DtdParser.Token.None;
		}

		// Token: 0x06001C10 RID: 7184 RVA: 0x000F5294 File Offset: 0x000F3E94
		private DtdParser.Token ScanElement6()
		{
			char c = this._chars[this._curPos];
			if (c == ')')
			{
				this._curPos++;
				this._scanningFunction = DtdParser.ScanningFunction.Element7;
				return DtdParser.Token.RightParen;
			}
			if (c != '|')
			{
				this.ThrowUnexpectedToken(this._curPos, ")", "|");
				return DtdParser.Token.None;
			}
			this._curPos++;
			this._nextScaningFunction = DtdParser.ScanningFunction.Element6;
			this._scanningFunction = DtdParser.ScanningFunction.QName;
			return DtdParser.Token.Or;
		}

		// Token: 0x06001C11 RID: 7185 RVA: 0x000F530C File Offset: 0x000F3F0C
		private DtdParser.Token ScanElement7()
		{
			this._scanningFunction = DtdParser.ScanningFunction.ClosingTag;
			if (this._chars[this._curPos] == '*' && !this._whitespaceSeen)
			{
				this._curPos++;
				return DtdParser.Token.Star;
			}
			return DtdParser.Token.None;
		}

		// Token: 0x06001C12 RID: 7186 RVA: 0x000F5344 File Offset: 0x000F3F44
		private DtdParser.Token ScanAttlist1()
		{
			char c = this._chars[this._curPos];
			if (c == '>')
			{
				this._curPos++;
				this._scanningFunction = DtdParser.ScanningFunction.SubsetContent;
				return DtdParser.Token.GreaterThan;
			}
			if (!this._whitespaceSeen)
			{
				this.Throw(this._curPos, SR.Xml_ExpectingWhiteSpace, this.ParseUnexpectedToken(this._curPos));
			}
			this.ScanQName();
			this._scanningFunction = DtdParser.ScanningFunction.Attlist2;
			return DtdParser.Token.QName;
		}

		// Token: 0x06001C13 RID: 7187 RVA: 0x000F53B4 File Offset: 0x000F3FB4
		private DtdParser.Token ScanAttlist2()
		{
			for (;;)
			{
				char c = this._chars[this._curPos];
				if (c <= 'C')
				{
					if (c == '(')
					{
						break;
					}
					if (c != 'C')
					{
						goto IL_44E;
					}
					if (this._charsUsed - this._curPos >= 5)
					{
						goto Block_6;
					}
				}
				else if (c != 'E')
				{
					if (c != 'I')
					{
						if (c != 'N')
						{
							goto IL_44E;
						}
						if (this._charsUsed - this._curPos >= 8 || this._readerAdapter.IsEof)
						{
							char c2 = this._chars[this._curPos + 1];
							if (c2 == 'M')
							{
								goto IL_390;
							}
							if (c2 == 'O')
							{
								goto Block_24;
							}
							this.Throw(this._curPos, SR.Xml_InvalidAttributeType);
						}
					}
					else if (this._charsUsed - this._curPos >= 6)
					{
						goto Block_17;
					}
				}
				else if (this._charsUsed - this._curPos >= 9)
				{
					this._scanningFunction = DtdParser.ScanningFunction.Attlist6;
					if (this._chars[this._curPos + 1] != 'N' || this._chars[this._curPos + 2] != 'T' || this._chars[this._curPos + 3] != 'I' || this._chars[this._curPos + 4] != 'T')
					{
						this.Throw(this._curPos, SR.Xml_InvalidAttributeType);
					}
					char c3 = this._chars[this._curPos + 5];
					if (c3 == 'I')
					{
						goto IL_17C;
					}
					if (c3 == 'Y')
					{
						goto IL_1C3;
					}
					this.Throw(this._curPos, SR.Xml_InvalidAttributeType);
				}
				IL_45F:
				if (this.ReadData() == 0)
				{
					this.Throw(this._curPos, SR.Xml_IncompleteDtdContent);
					continue;
				}
				continue;
				IL_44E:
				this.Throw(this._curPos, SR.Xml_InvalidAttributeType);
				goto IL_45F;
			}
			this._curPos++;
			this._scanningFunction = DtdParser.ScanningFunction.Nmtoken;
			this._nextScaningFunction = DtdParser.ScanningFunction.Attlist5;
			return DtdParser.Token.LeftParen;
			Block_6:
			if (this._chars[this._curPos + 1] != 'D' || this._chars[this._curPos + 2] != 'A' || this._chars[this._curPos + 3] != 'T' || this._chars[this._curPos + 4] != 'A')
			{
				this.Throw(this._curPos, SR.Xml_InvalidAttributeType1);
			}
			this._curPos += 5;
			this._scanningFunction = DtdParser.ScanningFunction.Attlist6;
			return DtdParser.Token.CDATA;
			IL_17C:
			if (this._chars[this._curPos + 6] != 'E' || this._chars[this._curPos + 7] != 'S')
			{
				this.Throw(this._curPos, SR.Xml_InvalidAttributeType);
			}
			this._curPos += 8;
			return DtdParser.Token.ENTITIES;
			IL_1C3:
			this._curPos += 6;
			return DtdParser.Token.ENTITY;
			Block_17:
			this._scanningFunction = DtdParser.ScanningFunction.Attlist6;
			if (this._chars[this._curPos + 1] != 'D')
			{
				this.Throw(this._curPos, SR.Xml_InvalidAttributeType);
			}
			if (this._chars[this._curPos + 2] != 'R')
			{
				this._curPos += 2;
				return DtdParser.Token.ID;
			}
			if (this._chars[this._curPos + 3] != 'E' || this._chars[this._curPos + 4] != 'F')
			{
				this.Throw(this._curPos, SR.Xml_InvalidAttributeType);
			}
			if (this._chars[this._curPos + 5] != 'S')
			{
				this._curPos += 5;
				return DtdParser.Token.IDREF;
			}
			this._curPos += 6;
			return DtdParser.Token.IDREFS;
			Block_24:
			if (this._chars[this._curPos + 2] != 'T' || this._chars[this._curPos + 3] != 'A' || this._chars[this._curPos + 4] != 'T' || this._chars[this._curPos + 5] != 'I' || this._chars[this._curPos + 6] != 'O' || this._chars[this._curPos + 7] != 'N')
			{
				this.Throw(this._curPos, SR.Xml_InvalidAttributeType);
			}
			this._curPos += 8;
			this._scanningFunction = DtdParser.ScanningFunction.Attlist3;
			return DtdParser.Token.NOTATION;
			IL_390:
			if (this._chars[this._curPos + 2] != 'T' || this._chars[this._curPos + 3] != 'O' || this._chars[this._curPos + 4] != 'K' || this._chars[this._curPos + 5] != 'E' || this._chars[this._curPos + 6] != 'N')
			{
				this.Throw(this._curPos, SR.Xml_InvalidAttributeType);
			}
			this._scanningFunction = DtdParser.ScanningFunction.Attlist6;
			if (this._chars[this._curPos + 7] == 'S')
			{
				this._curPos += 8;
				return DtdParser.Token.NMTOKENS;
			}
			this._curPos += 7;
			return DtdParser.Token.NMTOKEN;
		}

		// Token: 0x06001C14 RID: 7188 RVA: 0x000F5840 File Offset: 0x000F4440
		private DtdParser.Token ScanAttlist3()
		{
			if (this._chars[this._curPos] == '(')
			{
				this._curPos++;
				this._scanningFunction = DtdParser.ScanningFunction.Name;
				this._nextScaningFunction = DtdParser.ScanningFunction.Attlist4;
				return DtdParser.Token.LeftParen;
			}
			this.ThrowUnexpectedToken(this._curPos, "(");
			return DtdParser.Token.None;
		}

		// Token: 0x06001C15 RID: 7189 RVA: 0x000F5894 File Offset: 0x000F4494
		private DtdParser.Token ScanAttlist4()
		{
			char c = this._chars[this._curPos];
			if (c == ')')
			{
				this._curPos++;
				this._scanningFunction = DtdParser.ScanningFunction.Attlist6;
				return DtdParser.Token.RightParen;
			}
			if (c != '|')
			{
				this.ThrowUnexpectedToken(this._curPos, ")", "|");
				return DtdParser.Token.None;
			}
			this._curPos++;
			this._scanningFunction = DtdParser.ScanningFunction.Name;
			this._nextScaningFunction = DtdParser.ScanningFunction.Attlist4;
			return DtdParser.Token.Or;
		}

		// Token: 0x06001C16 RID: 7190 RVA: 0x000F590C File Offset: 0x000F450C
		private DtdParser.Token ScanAttlist5()
		{
			char c = this._chars[this._curPos];
			if (c == ')')
			{
				this._curPos++;
				this._scanningFunction = DtdParser.ScanningFunction.Attlist6;
				return DtdParser.Token.RightParen;
			}
			if (c != '|')
			{
				this.ThrowUnexpectedToken(this._curPos, ")", "|");
				return DtdParser.Token.None;
			}
			this._curPos++;
			this._scanningFunction = DtdParser.ScanningFunction.Nmtoken;
			this._nextScaningFunction = DtdParser.ScanningFunction.Attlist5;
			return DtdParser.Token.Or;
		}

		// Token: 0x06001C17 RID: 7191 RVA: 0x000F5984 File Offset: 0x000F4584
		private DtdParser.Token ScanAttlist6()
		{
			for (;;)
			{
				char c = this._chars[this._curPos];
				if (c == '"')
				{
					break;
				}
				if (c != '#')
				{
					if (c == '\'')
					{
						break;
					}
					this.Throw(this._curPos, SR.Xml_ExpectAttType);
				}
				else if (this._charsUsed - this._curPos >= 6)
				{
					char c2 = this._chars[this._curPos + 1];
					if (c2 == 'F')
					{
						goto IL_1E1;
					}
					if (c2 != 'I')
					{
						if (c2 == 'R')
						{
							if (this._charsUsed - this._curPos >= 9)
							{
								goto Block_6;
							}
						}
						else
						{
							this.Throw(this._curPos, SR.Xml_ExpectAttType);
						}
					}
					else if (this._charsUsed - this._curPos >= 8)
					{
						goto Block_13;
					}
				}
				if (this.ReadData() == 0)
				{
					this.Throw(this._curPos, SR.Xml_IncompleteDtdContent);
				}
			}
			this.ScanLiteral(DtdParser.LiteralType.AttributeValue);
			this._scanningFunction = DtdParser.ScanningFunction.Attlist1;
			return DtdParser.Token.Literal;
			Block_6:
			if (this._chars[this._curPos + 2] != 'E' || this._chars[this._curPos + 3] != 'Q' || this._chars[this._curPos + 4] != 'U' || this._chars[this._curPos + 5] != 'I' || this._chars[this._curPos + 6] != 'R' || this._chars[this._curPos + 7] != 'E' || this._chars[this._curPos + 8] != 'D')
			{
				this.Throw(this._curPos, SR.Xml_ExpectAttType);
			}
			this._curPos += 9;
			this._scanningFunction = DtdParser.ScanningFunction.Attlist1;
			return DtdParser.Token.REQUIRED;
			Block_13:
			if (this._chars[this._curPos + 2] != 'M' || this._chars[this._curPos + 3] != 'P' || this._chars[this._curPos + 4] != 'L' || this._chars[this._curPos + 5] != 'I' || this._chars[this._curPos + 6] != 'E' || this._chars[this._curPos + 7] != 'D')
			{
				this.Throw(this._curPos, SR.Xml_ExpectAttType);
			}
			this._curPos += 8;
			this._scanningFunction = DtdParser.ScanningFunction.Attlist1;
			return DtdParser.Token.IMPLIED;
			IL_1E1:
			if (this._chars[this._curPos + 2] != 'I' || this._chars[this._curPos + 3] != 'X' || this._chars[this._curPos + 4] != 'E' || this._chars[this._curPos + 5] != 'D')
			{
				this.Throw(this._curPos, SR.Xml_ExpectAttType);
			}
			this._curPos += 6;
			this._scanningFunction = DtdParser.ScanningFunction.Attlist7;
			return DtdParser.Token.FIXED;
		}

		// Token: 0x06001C18 RID: 7192 RVA: 0x000F5C2C File Offset: 0x000F482C
		private DtdParser.Token ScanAttlist7()
		{
			char c = this._chars[this._curPos];
			if (c == '"' || c == '\'')
			{
				this.ScanLiteral(DtdParser.LiteralType.AttributeValue);
				this._scanningFunction = DtdParser.ScanningFunction.Attlist1;
				return DtdParser.Token.Literal;
			}
			this.ThrowUnexpectedToken(this._curPos, "\"", "'");
			return DtdParser.Token.None;
		}

		// Token: 0x06001C19 RID: 7193 RVA: 0x000F5C7C File Offset: 0x000F487C
		private DtdParser.Token ScanLiteral(DtdParser.LiteralType literalType)
		{
			char c = this._chars[this._curPos];
			char value = (literalType == DtdParser.LiteralType.AttributeValue) ? ' ' : '\n';
			int currentEntityId = this._currentEntityId;
			this._literalLineInfo.Set(this.LineNo, this.LinePos);
			this._curPos++;
			this._tokenStartPos = this._curPos;
			this._stringBuilder.Length = 0;
			for (;;)
			{
				if (!this._xmlCharType.IsAttributeValueChar(this._chars[this._curPos]) || this._chars[this._curPos] == '%')
				{
					if (this._chars[this._curPos] == c && this._currentEntityId == currentEntityId)
					{
						break;
					}
					int num = this._curPos - this._tokenStartPos;
					if (num > 0)
					{
						this._stringBuilder.Append(this._chars, this._tokenStartPos, num);
						this._tokenStartPos = this._curPos;
					}
					char c2 = this._chars[this._curPos];
					if (c2 <= '\'')
					{
						switch (c2)
						{
						case '\t':
							if (literalType == DtdParser.LiteralType.AttributeValue && this.Normalize)
							{
								this._stringBuilder.Append(' ');
								this._tokenStartPos++;
							}
							this._curPos++;
							continue;
						case '\n':
							this._curPos++;
							if (this.Normalize)
							{
								this._stringBuilder.Append(value);
								this._tokenStartPos = this._curPos;
							}
							this._readerAdapter.OnNewLine(this._curPos);
							continue;
						case '\v':
						case '\f':
							goto IL_546;
						case '\r':
							if (this._chars[this._curPos + 1] == '\n')
							{
								if (this.Normalize)
								{
									if (literalType == DtdParser.LiteralType.AttributeValue)
									{
										this._stringBuilder.Append(this._readerAdapter.IsEntityEolNormalized ? "  " : " ");
									}
									else
									{
										this._stringBuilder.Append(this._readerAdapter.IsEntityEolNormalized ? "\r\n" : "\n");
									}
									this._tokenStartPos = this._curPos + 2;
									this.SaveParsingBuffer();
									IDtdParserAdapter readerAdapter = this._readerAdapter;
									int currentPosition = readerAdapter.CurrentPosition;
									readerAdapter.CurrentPosition = currentPosition + 1;
								}
								this._curPos += 2;
							}
							else
							{
								if (this._curPos + 1 == this._charsUsed)
								{
									goto IL_5CC;
								}
								this._curPos++;
								if (this.Normalize)
								{
									this._stringBuilder.Append(value);
									this._tokenStartPos = this._curPos;
								}
							}
							this._readerAdapter.OnNewLine(this._curPos);
							continue;
						default:
							switch (c2)
							{
							case '"':
							case '\'':
								break;
							case '#':
							case '$':
								goto IL_546;
							case '%':
								if (literalType != DtdParser.LiteralType.EntityReplText)
								{
									this._curPos++;
									continue;
								}
								this.HandleEntityReference(true, true, literalType == DtdParser.LiteralType.AttributeValue);
								this._tokenStartPos = this._curPos;
								continue;
							case '&':
								if (literalType == DtdParser.LiteralType.SystemOrPublicID)
								{
									this._curPos++;
									continue;
								}
								if (this._curPos + 1 == this._charsUsed)
								{
									goto IL_5CC;
								}
								if (this._chars[this._curPos + 1] == '#')
								{
									this.SaveParsingBuffer();
									int num2 = this._readerAdapter.ParseNumericCharRef(this.SaveInternalSubsetValue ? this._internalSubsetValueSb : null);
									this.LoadParsingBuffer();
									this._stringBuilder.Append(this._chars, this._curPos, num2 - this._curPos);
									this._readerAdapter.CurrentPosition = num2;
									this._tokenStartPos = num2;
									this._curPos = num2;
									continue;
								}
								this.SaveParsingBuffer();
								if (literalType == DtdParser.LiteralType.AttributeValue)
								{
									int num3 = this._readerAdapter.ParseNamedCharRef(true, this.SaveInternalSubsetValue ? this._internalSubsetValueSb : null);
									this.LoadParsingBuffer();
									if (num3 >= 0)
									{
										this._stringBuilder.Append(this._chars, this._curPos, num3 - this._curPos);
										this._readerAdapter.CurrentPosition = num3;
										this._tokenStartPos = num3;
										this._curPos = num3;
										continue;
									}
									this.HandleEntityReference(false, true, true);
									this._tokenStartPos = this._curPos;
									continue;
								}
								else
								{
									int num4 = this._readerAdapter.ParseNamedCharRef(false, null);
									this.LoadParsingBuffer();
									if (num4 >= 0)
									{
										this._tokenStartPos = this._curPos;
										this._curPos = num4;
										continue;
									}
									this._stringBuilder.Append('&');
									this._curPos++;
									this._tokenStartPos = this._curPos;
									XmlQualifiedName entityName = this.ScanEntityName();
									this.VerifyEntityReference(entityName, false, false, false);
									continue;
								}
								break;
							default:
								goto IL_546;
							}
							break;
						}
					}
					else
					{
						if (c2 == '<')
						{
							if (literalType == DtdParser.LiteralType.AttributeValue)
							{
								this.Throw(this._curPos, SR.Xml_BadAttributeChar, XmlException.BuildCharExceptionArgs('<', '\0'));
							}
							this._curPos++;
							continue;
						}
						if (c2 != '>')
						{
							goto IL_546;
						}
					}
					this._curPos++;
					continue;
					IL_546:
					if (this._curPos != this._charsUsed)
					{
						char ch = this._chars[this._curPos];
						if (!XmlCharType.IsHighSurrogate((int)ch))
						{
							goto IL_5B1;
						}
						if (this._curPos + 1 != this._charsUsed)
						{
							this._curPos++;
							if (XmlCharType.IsLowSurrogate((int)this._chars[this._curPos]))
							{
								this._curPos++;
								continue;
							}
							goto IL_5B1;
						}
					}
					IL_5CC:
					if ((this._readerAdapter.IsEof || this.ReadData() == 0) && (literalType == DtdParser.LiteralType.SystemOrPublicID || !this.HandleEntityEnd(true)))
					{
						this.Throw(this._curPos, SR.Xml_UnclosedQuote);
					}
					this._tokenStartPos = this._curPos;
				}
				else
				{
					this._curPos++;
				}
			}
			if (this._stringBuilder.Length > 0)
			{
				this._stringBuilder.Append(this._chars, this._tokenStartPos, this._curPos - this._tokenStartPos);
			}
			this._curPos++;
			this._literalQuoteChar = c;
			return DtdParser.Token.Literal;
			IL_5B1:
			this.ThrowInvalidChar(this._chars, this._charsUsed, this._curPos);
			return DtdParser.Token.None;
		}

		// Token: 0x06001C1A RID: 7194 RVA: 0x000F6298 File Offset: 0x000F4E98
		private XmlQualifiedName ScanEntityName()
		{
			try
			{
				this.ScanName();
			}
			catch (XmlException ex)
			{
				this.Throw(SR.Xml_ErrorParsingEntityName, string.Empty, ex.LineNumber, ex.LinePosition);
			}
			if (this._chars[this._curPos] != ';')
			{
				this.ThrowUnexpectedToken(this._curPos, ";");
			}
			XmlQualifiedName nameQualified = this.GetNameQualified(false);
			this._curPos++;
			return nameQualified;
		}

		// Token: 0x06001C1B RID: 7195 RVA: 0x000F6318 File Offset: 0x000F4F18
		private DtdParser.Token ScanNotation1()
		{
			char c = this._chars[this._curPos];
			if (c == 'P')
			{
				if (!this.EatPublicKeyword())
				{
					this.Throw(this._curPos, SR.Xml_ExpectExternalOrClose);
				}
				this._nextScaningFunction = DtdParser.ScanningFunction.ClosingTag;
				this._scanningFunction = DtdParser.ScanningFunction.PublicId1;
				return DtdParser.Token.PUBLIC;
			}
			if (c != 'S')
			{
				this.Throw(this._curPos, SR.Xml_ExpectExternalOrPublicId);
				return DtdParser.Token.None;
			}
			if (!this.EatSystemKeyword())
			{
				this.Throw(this._curPos, SR.Xml_ExpectExternalOrClose);
			}
			this._nextScaningFunction = DtdParser.ScanningFunction.ClosingTag;
			this._scanningFunction = DtdParser.ScanningFunction.SystemId;
			return DtdParser.Token.SYSTEM;
		}

		// Token: 0x06001C1C RID: 7196 RVA: 0x000F63AC File Offset: 0x000F4FAC
		private DtdParser.Token ScanSystemId()
		{
			if (this._chars[this._curPos] != '"' && this._chars[this._curPos] != '\'')
			{
				this.ThrowUnexpectedToken(this._curPos, "\"", "'");
			}
			this.ScanLiteral(DtdParser.LiteralType.SystemOrPublicID);
			this._scanningFunction = this._nextScaningFunction;
			return DtdParser.Token.Literal;
		}

		// Token: 0x06001C1D RID: 7197 RVA: 0x000F6408 File Offset: 0x000F5008
		private DtdParser.Token ScanEntity1()
		{
			if (this._chars[this._curPos] == '%')
			{
				this._curPos++;
				this._nextScaningFunction = DtdParser.ScanningFunction.Entity2;
				this._scanningFunction = DtdParser.ScanningFunction.Name;
				return DtdParser.Token.Percent;
			}
			this.ScanName();
			this._scanningFunction = DtdParser.ScanningFunction.Entity2;
			return DtdParser.Token.Name;
		}

		// Token: 0x06001C1E RID: 7198 RVA: 0x000F6458 File Offset: 0x000F5058
		private DtdParser.Token ScanEntity2()
		{
			char c = this._chars[this._curPos];
			if (c <= '\'')
			{
				if (c == '"' || c == '\'')
				{
					this.ScanLiteral(DtdParser.LiteralType.EntityReplText);
					this._scanningFunction = DtdParser.ScanningFunction.ClosingTag;
					return DtdParser.Token.Literal;
				}
			}
			else
			{
				if (c == 'P')
				{
					if (!this.EatPublicKeyword())
					{
						this.Throw(this._curPos, SR.Xml_ExpectExternalOrClose);
					}
					this._nextScaningFunction = DtdParser.ScanningFunction.Entity3;
					this._scanningFunction = DtdParser.ScanningFunction.PublicId1;
					return DtdParser.Token.PUBLIC;
				}
				if (c == 'S')
				{
					if (!this.EatSystemKeyword())
					{
						this.Throw(this._curPos, SR.Xml_ExpectExternalOrClose);
					}
					this._nextScaningFunction = DtdParser.ScanningFunction.Entity3;
					this._scanningFunction = DtdParser.ScanningFunction.SystemId;
					return DtdParser.Token.SYSTEM;
				}
			}
			this.Throw(this._curPos, SR.Xml_ExpectExternalIdOrEntityValue);
			return DtdParser.Token.None;
		}

		// Token: 0x06001C1F RID: 7199 RVA: 0x000F6510 File Offset: 0x000F5110
		private DtdParser.Token ScanEntity3()
		{
			if (this._chars[this._curPos] == 'N')
			{
				while (this._charsUsed - this._curPos < 5)
				{
					if (this.ReadData() == 0)
					{
						goto IL_9A;
					}
				}
				if (this._chars[this._curPos + 1] == 'D' && this._chars[this._curPos + 2] == 'A' && this._chars[this._curPos + 3] == 'T' && this._chars[this._curPos + 4] == 'A')
				{
					this._curPos += 5;
					this._scanningFunction = DtdParser.ScanningFunction.Name;
					this._nextScaningFunction = DtdParser.ScanningFunction.ClosingTag;
					return DtdParser.Token.NData;
				}
			}
			IL_9A:
			this._scanningFunction = DtdParser.ScanningFunction.ClosingTag;
			return DtdParser.Token.None;
		}

		// Token: 0x06001C20 RID: 7200 RVA: 0x000F65C4 File Offset: 0x000F51C4
		private DtdParser.Token ScanPublicId1()
		{
			if (this._chars[this._curPos] != '"' && this._chars[this._curPos] != '\'')
			{
				this.ThrowUnexpectedToken(this._curPos, "\"", "'");
			}
			this.ScanLiteral(DtdParser.LiteralType.SystemOrPublicID);
			this._scanningFunction = DtdParser.ScanningFunction.PublicId2;
			return DtdParser.Token.Literal;
		}

		// Token: 0x06001C21 RID: 7201 RVA: 0x000F661C File Offset: 0x000F521C
		private DtdParser.Token ScanPublicId2()
		{
			if (this._chars[this._curPos] != '"' && this._chars[this._curPos] != '\'')
			{
				this._scanningFunction = this._nextScaningFunction;
				return DtdParser.Token.None;
			}
			this.ScanLiteral(DtdParser.LiteralType.SystemOrPublicID);
			this._scanningFunction = this._nextScaningFunction;
			return DtdParser.Token.Literal;
		}

		// Token: 0x06001C22 RID: 7202 RVA: 0x000F6670 File Offset: 0x000F5270
		private DtdParser.Token ScanCondSection1()
		{
			if (this._chars[this._curPos] != 'I')
			{
				this.Throw(this._curPos, SR.Xml_ExpectIgnoreOrInclude);
			}
			this._curPos++;
			for (;;)
			{
				if (this._charsUsed - this._curPos >= 5)
				{
					char c = this._chars[this._curPos];
					if (c == 'G')
					{
						goto IL_121;
					}
					if (c != 'N')
					{
						goto IL_1AA;
					}
					if (this._charsUsed - this._curPos >= 6)
					{
						break;
					}
				}
				if (this.ReadData() == 0)
				{
					this.Throw(this._curPos, SR.Xml_IncompleteDtdContent);
				}
			}
			if (this._chars[this._curPos + 1] == 'C' && this._chars[this._curPos + 2] == 'L' && this._chars[this._curPos + 3] == 'U' && this._chars[this._curPos + 4] == 'D' && this._chars[this._curPos + 5] == 'E' && !this._xmlCharType.IsNameSingleChar(this._chars[this._curPos + 6]))
			{
				this._nextScaningFunction = DtdParser.ScanningFunction.SubsetContent;
				this._scanningFunction = DtdParser.ScanningFunction.CondSection2;
				this._curPos += 6;
				return DtdParser.Token.INCLUDE;
			}
			goto IL_1AA;
			IL_121:
			if (this._chars[this._curPos + 1] == 'N' && this._chars[this._curPos + 2] == 'O' && this._chars[this._curPos + 3] == 'R' && this._chars[this._curPos + 4] == 'E' && !this._xmlCharType.IsNameSingleChar(this._chars[this._curPos + 5]))
			{
				this._nextScaningFunction = DtdParser.ScanningFunction.CondSection3;
				this._scanningFunction = DtdParser.ScanningFunction.CondSection2;
				this._curPos += 5;
				return DtdParser.Token.IGNORE;
			}
			IL_1AA:
			this.Throw(this._curPos - 1, SR.Xml_ExpectIgnoreOrInclude);
			return DtdParser.Token.None;
		}

		// Token: 0x06001C23 RID: 7203 RVA: 0x000F685D File Offset: 0x000F545D
		private DtdParser.Token ScanCondSection2()
		{
			if (this._chars[this._curPos] != '[')
			{
				this.ThrowUnexpectedToken(this._curPos, "[");
			}
			this._curPos++;
			this._scanningFunction = this._nextScaningFunction;
			return DtdParser.Token.LeftBracket;
		}

		// Token: 0x06001C24 RID: 7204 RVA: 0x000F68A0 File Offset: 0x000F54A0
		private DtdParser.Token ScanCondSection3()
		{
			int num = 0;
			for (;;)
			{
				if (!this._xmlCharType.IsTextChar(this._chars[this._curPos]) || this._chars[this._curPos] == ']')
				{
					char c = this._chars[this._curPos];
					if (c <= '&')
					{
						switch (c)
						{
						case '\t':
							break;
						case '\n':
							this._curPos++;
							this._readerAdapter.OnNewLine(this._curPos);
							continue;
						case '\v':
						case '\f':
							goto IL_216;
						case '\r':
							if (this._chars[this._curPos + 1] == '\n')
							{
								this._curPos += 2;
							}
							else
							{
								if (this._curPos + 1 >= this._charsUsed && !this._readerAdapter.IsEof)
								{
									goto IL_29A;
								}
								this._curPos++;
							}
							this._readerAdapter.OnNewLine(this._curPos);
							continue;
						default:
							if (c != '"' && c != '&')
							{
								goto IL_216;
							}
							break;
						}
					}
					else if (c != '\'')
					{
						if (c != '<')
						{
							if (c != ']')
							{
								goto IL_216;
							}
							if (this._charsUsed - this._curPos < 3)
							{
								goto IL_29A;
							}
							if (this._chars[this._curPos + 1] != ']' || this._chars[this._curPos + 2] != '>')
							{
								this._curPos++;
								continue;
							}
							if (num > 0)
							{
								num--;
								this._curPos += 3;
								continue;
							}
							break;
						}
						else
						{
							if (this._charsUsed - this._curPos < 3)
							{
								goto IL_29A;
							}
							if (this._chars[this._curPos + 1] != '!' || this._chars[this._curPos + 2] != '[')
							{
								this._curPos++;
								continue;
							}
							num++;
							this._curPos += 3;
							continue;
						}
					}
					this._curPos++;
					continue;
					IL_216:
					if (this._curPos != this._charsUsed)
					{
						char ch = this._chars[this._curPos];
						if (!XmlCharType.IsHighSurrogate((int)ch))
						{
							goto IL_27F;
						}
						if (this._curPos + 1 != this._charsUsed)
						{
							this._curPos++;
							if (XmlCharType.IsLowSurrogate((int)this._chars[this._curPos]))
							{
								this._curPos++;
								continue;
							}
							goto IL_27F;
						}
					}
					IL_29A:
					if (this._readerAdapter.IsEof || this.ReadData() == 0)
					{
						if (this.HandleEntityEnd(false))
						{
							continue;
						}
						this.Throw(this._curPos, SR.Xml_UnclosedConditionalSection);
					}
					this._tokenStartPos = this._curPos;
				}
				else
				{
					this._curPos++;
				}
			}
			this._curPos += 3;
			this._scanningFunction = DtdParser.ScanningFunction.SubsetContent;
			return DtdParser.Token.CondSectionEnd;
			IL_27F:
			this.ThrowInvalidChar(this._chars, this._charsUsed, this._curPos);
			return DtdParser.Token.None;
		}

		// Token: 0x06001C25 RID: 7205 RVA: 0x000F6B89 File Offset: 0x000F5789
		private void ScanName()
		{
			this.ScanQName(false);
		}

		// Token: 0x06001C26 RID: 7206 RVA: 0x000F6B92 File Offset: 0x000F5792
		private void ScanQName()
		{
			this.ScanQName(this.SupportNamespaces);
		}

		// Token: 0x06001C27 RID: 7207 RVA: 0x000F6BA0 File Offset: 0x000F57A0
		private void ScanQName(bool isQName)
		{
			this._tokenStartPos = this._curPos;
			int num = -1;
			for (;;)
			{
				if (this._xmlCharType.IsStartNCNameSingleChar(this._chars[this._curPos]) || this._chars[this._curPos] == ':')
				{
					this._curPos++;
				}
				else if (this._curPos + 1 >= this._charsUsed)
				{
					if (this.ReadDataInName())
					{
						continue;
					}
					this.Throw(this._curPos, SR.Xml_UnexpectedEOF, "Name");
				}
				else
				{
					this.Throw(this._curPos, SR.Xml_BadStartNameChar, XmlException.BuildCharExceptionArgs(this._chars, this._charsUsed, this._curPos));
				}
				for (;;)
				{
					if (this._xmlCharType.IsNCNameSingleChar(this._chars[this._curPos]))
					{
						this._curPos++;
					}
					else if (this._chars[this._curPos] == ':')
					{
						if (isQName)
						{
							break;
						}
						this._curPos++;
					}
					else
					{
						if (this._curPos != this._charsUsed)
						{
							goto IL_16D;
						}
						if (!this.ReadDataInName())
						{
							goto Block_9;
						}
					}
				}
				if (num != -1)
				{
					this.Throw(this._curPos, SR.Xml_BadNameChar, XmlException.BuildCharExceptionArgs(':', '\0'));
				}
				num = this._curPos - this._tokenStartPos;
				this._curPos++;
			}
			Block_9:
			if (this._tokenStartPos == this._curPos)
			{
				this.Throw(this._curPos, SR.Xml_UnexpectedEOF, "Name");
			}
			IL_16D:
			this._colonPos = ((num == -1) ? -1 : (this._tokenStartPos + num));
		}

		// Token: 0x06001C28 RID: 7208 RVA: 0x000F6D30 File Offset: 0x000F5930
		private bool ReadDataInName()
		{
			int num = this._curPos - this._tokenStartPos;
			this._curPos = this._tokenStartPos;
			bool result = this.ReadData() != 0;
			this._tokenStartPos = this._curPos;
			this._curPos += num;
			return result;
		}

		// Token: 0x06001C29 RID: 7209 RVA: 0x000F6D7C File Offset: 0x000F597C
		private void ScanNmtoken()
		{
			this._tokenStartPos = this._curPos;
			int num;
			for (;;)
			{
				if (this._xmlCharType.IsNCNameSingleChar(this._chars[this._curPos]) || this._chars[this._curPos] == ':')
				{
					this._curPos++;
				}
				else
				{
					if (this._curPos < this._charsUsed)
					{
						break;
					}
					num = this._curPos - this._tokenStartPos;
					this._curPos = this._tokenStartPos;
					if (this.ReadData() == 0)
					{
						if (num > 0)
						{
							goto Block_5;
						}
						this.Throw(this._curPos, SR.Xml_UnexpectedEOF, "NmToken");
					}
					this._tokenStartPos = this._curPos;
					this._curPos += num;
				}
			}
			if (this._curPos - this._tokenStartPos == 0)
			{
				this.Throw(this._curPos, SR.Xml_BadNameChar, XmlException.BuildCharExceptionArgs(this._chars, this._charsUsed, this._curPos));
			}
			return;
			Block_5:
			this._tokenStartPos = this._curPos;
			this._curPos += num;
		}

		// Token: 0x06001C2A RID: 7210 RVA: 0x000F6E8C File Offset: 0x000F5A8C
		private bool EatPublicKeyword()
		{
			while (this._charsUsed - this._curPos < 6)
			{
				if (this.ReadData() == 0)
				{
					return false;
				}
			}
			if (this._chars[this._curPos + 1] != 'U' || this._chars[this._curPos + 2] != 'B' || this._chars[this._curPos + 3] != 'L' || this._chars[this._curPos + 4] != 'I' || this._chars[this._curPos + 5] != 'C')
			{
				return false;
			}
			this._curPos += 6;
			return true;
		}

		// Token: 0x06001C2B RID: 7211 RVA: 0x000F6F28 File Offset: 0x000F5B28
		private bool EatSystemKeyword()
		{
			while (this._charsUsed - this._curPos < 6)
			{
				if (this.ReadData() == 0)
				{
					return false;
				}
			}
			if (this._chars[this._curPos + 1] != 'Y' || this._chars[this._curPos + 2] != 'S' || this._chars[this._curPos + 3] != 'T' || this._chars[this._curPos + 4] != 'E' || this._chars[this._curPos + 5] != 'M')
			{
				return false;
			}
			this._curPos += 6;
			return true;
		}

		// Token: 0x06001C2C RID: 7212 RVA: 0x000F6FC4 File Offset: 0x000F5BC4
		private XmlQualifiedName GetNameQualified(bool canHavePrefix)
		{
			if (this._colonPos == -1)
			{
				return new XmlQualifiedName(this._nameTable.Add(this._chars, this._tokenStartPos, this._curPos - this._tokenStartPos));
			}
			if (canHavePrefix)
			{
				return new XmlQualifiedName(this._nameTable.Add(this._chars, this._colonPos + 1, this._curPos - this._colonPos - 1), this._nameTable.Add(this._chars, this._tokenStartPos, this._colonPos - this._tokenStartPos));
			}
			this.Throw(this._tokenStartPos, SR.Xml_ColonInLocalName, this.GetNameString());
			return null;
		}

		// Token: 0x06001C2D RID: 7213 RVA: 0x000F7071 File Offset: 0x000F5C71
		private string GetNameString()
		{
			return new string(this._chars, this._tokenStartPos, this._curPos - this._tokenStartPos);
		}

		// Token: 0x06001C2E RID: 7214 RVA: 0x000F7091 File Offset: 0x000F5C91
		private string GetNmtokenString()
		{
			return this.GetNameString();
		}

		// Token: 0x06001C2F RID: 7215 RVA: 0x000F7099 File Offset: 0x000F5C99
		private string GetValue()
		{
			if (this._stringBuilder.Length == 0)
			{
				return new string(this._chars, this._tokenStartPos, this._curPos - this._tokenStartPos - 1);
			}
			return this._stringBuilder.ToString();
		}

		// Token: 0x06001C30 RID: 7216 RVA: 0x000F70D4 File Offset: 0x000F5CD4
		private string GetValueWithStrippedSpaces()
		{
			string value = (this._stringBuilder.Length == 0) ? new string(this._chars, this._tokenStartPos, this._curPos - this._tokenStartPos - 1) : this._stringBuilder.ToString();
			return DtdParser.StripSpaces(value);
		}

		// Token: 0x06001C31 RID: 7217 RVA: 0x000F7124 File Offset: 0x000F5D24
		private int ReadData()
		{
			this.SaveParsingBuffer();
			int result = this._readerAdapter.ReadData();
			this.LoadParsingBuffer();
			return result;
		}

		// Token: 0x06001C32 RID: 7218 RVA: 0x000F714A File Offset: 0x000F5D4A
		private void LoadParsingBuffer()
		{
			this._chars = this._readerAdapter.ParsingBuffer;
			this._charsUsed = this._readerAdapter.ParsingBufferLength;
			this._curPos = this._readerAdapter.CurrentPosition;
		}

		// Token: 0x06001C33 RID: 7219 RVA: 0x000F717F File Offset: 0x000F5D7F
		private void SaveParsingBuffer()
		{
			this.SaveParsingBuffer(this._curPos);
		}

		// Token: 0x06001C34 RID: 7220 RVA: 0x000F7190 File Offset: 0x000F5D90
		private void SaveParsingBuffer(int internalSubsetValueEndPos)
		{
			if (this.SaveInternalSubsetValue)
			{
				int currentPosition = this._readerAdapter.CurrentPosition;
				if (internalSubsetValueEndPos - currentPosition > 0)
				{
					this._internalSubsetValueSb.Append(this._chars, currentPosition, internalSubsetValueEndPos - currentPosition);
				}
			}
			this._readerAdapter.CurrentPosition = this._curPos;
		}

		// Token: 0x06001C35 RID: 7221 RVA: 0x000F71DE File Offset: 0x000F5DDE
		private bool HandleEntityReference(bool paramEntity, bool inLiteral, bool inAttribute)
		{
			this._curPos++;
			return this.HandleEntityReference(this.ScanEntityName(), paramEntity, inLiteral, inAttribute);
		}

		// Token: 0x06001C36 RID: 7222 RVA: 0x000F7200 File Offset: 0x000F5E00
		private bool HandleEntityReference(XmlQualifiedName entityName, bool paramEntity, bool inLiteral, bool inAttribute)
		{
			this.SaveParsingBuffer();
			if (paramEntity && this.ParsingInternalSubset && !this.ParsingTopLevelMarkup)
			{
				this.Throw(this._curPos - entityName.Name.Length - 1, SR.Xml_InvalidParEntityRef);
			}
			SchemaEntity schemaEntity = this.VerifyEntityReference(entityName, paramEntity, true, inAttribute);
			if (schemaEntity == null)
			{
				return false;
			}
			if (schemaEntity.ParsingInProgress)
			{
				this.Throw(this._curPos - entityName.Name.Length - 1, paramEntity ? SR.Xml_RecursiveParEntity : SR.Xml_RecursiveGenEntity, entityName.Name);
			}
			int currentEntityId;
			if (schemaEntity.IsExternal)
			{
				if (!this._readerAdapter.PushEntity(schemaEntity, out currentEntityId))
				{
					return false;
				}
				this._externalEntitiesDepth++;
			}
			else
			{
				if (schemaEntity.Text.Length == 0)
				{
					return false;
				}
				if (!this._readerAdapter.PushEntity(schemaEntity, out currentEntityId))
				{
					return false;
				}
			}
			this._currentEntityId = currentEntityId;
			if (paramEntity && !inLiteral && this._scanningFunction != DtdParser.ScanningFunction.ParamEntitySpace)
			{
				this._savedScanningFunction = this._scanningFunction;
				this._scanningFunction = DtdParser.ScanningFunction.ParamEntitySpace;
			}
			this.LoadParsingBuffer();
			return true;
		}

		// Token: 0x06001C37 RID: 7223 RVA: 0x000F730C File Offset: 0x000F5F0C
		private bool HandleEntityEnd(bool inLiteral)
		{
			this.SaveParsingBuffer();
			IDtdEntityInfo dtdEntityInfo;
			if (!this._readerAdapter.PopEntity(out dtdEntityInfo, out this._currentEntityId))
			{
				return false;
			}
			this.LoadParsingBuffer();
			if (dtdEntityInfo == null)
			{
				if (this._scanningFunction == DtdParser.ScanningFunction.ParamEntitySpace)
				{
					this._scanningFunction = this._savedScanningFunction;
				}
				return false;
			}
			if (dtdEntityInfo.IsExternal)
			{
				this._externalEntitiesDepth--;
			}
			if (!inLiteral && this._scanningFunction != DtdParser.ScanningFunction.ParamEntitySpace)
			{
				this._savedScanningFunction = this._scanningFunction;
				this._scanningFunction = DtdParser.ScanningFunction.ParamEntitySpace;
			}
			return true;
		}

		// Token: 0x06001C38 RID: 7224 RVA: 0x000F7390 File Offset: 0x000F5F90
		private SchemaEntity VerifyEntityReference(XmlQualifiedName entityName, bool paramEntity, bool mustBeDeclared, bool inAttribute)
		{
			SchemaEntity schemaEntity;
			if (paramEntity)
			{
				this._schemaInfo.ParameterEntities.TryGetValue(entityName, out schemaEntity);
			}
			else
			{
				this._schemaInfo.GeneralEntities.TryGetValue(entityName, out schemaEntity);
			}
			if (schemaEntity == null)
			{
				if (paramEntity)
				{
					if (this._validate)
					{
						this.SendValidationEvent(this._curPos - entityName.Name.Length - 1, XmlSeverityType.Error, SR.Xml_UndeclaredParEntity, entityName.Name);
					}
				}
				else if (mustBeDeclared)
				{
					if (!this.ParsingInternalSubset)
					{
						if (this._validate)
						{
							this.SendValidationEvent(this._curPos - entityName.Name.Length - 1, XmlSeverityType.Error, SR.Xml_UndeclaredEntity, entityName.Name);
						}
					}
					else
					{
						this.Throw(this._curPos - entityName.Name.Length - 1, SR.Xml_UndeclaredEntity, entityName.Name);
					}
				}
				return null;
			}
			if (!schemaEntity.NData.IsEmpty)
			{
				this.Throw(this._curPos - entityName.Name.Length - 1, SR.Xml_UnparsedEntityRef, entityName.Name);
			}
			if (inAttribute && schemaEntity.IsExternal)
			{
				this.Throw(this._curPos - entityName.Name.Length - 1, SR.Xml_ExternalEntityInAttValue, entityName.Name);
			}
			return schemaEntity;
		}

		// Token: 0x06001C39 RID: 7225 RVA: 0x000F74CC File Offset: 0x000F60CC
		private void SendValidationEvent(int pos, XmlSeverityType severity, string code, string arg)
		{
			this.SendValidationEvent(severity, new XmlSchemaException(code, arg, this.BaseUriStr, this.LineNo, this.LinePos + (pos - this._curPos)));
		}

		// Token: 0x06001C3A RID: 7226 RVA: 0x000F7503 File Offset: 0x000F6103
		private void SendValidationEvent(XmlSeverityType severity, string code, string arg)
		{
			this.SendValidationEvent(severity, new XmlSchemaException(code, arg, this.BaseUriStr, this.LineNo, this.LinePos));
		}

		// Token: 0x06001C3B RID: 7227 RVA: 0x000F7528 File Offset: 0x000F6128
		private void SendValidationEvent(XmlSeverityType severity, XmlSchemaException e)
		{
			IValidationEventHandling validationEventHandling = this._readerAdapterWithValidation.ValidationEventHandling;
			if (validationEventHandling != null)
			{
				validationEventHandling.SendEvent(e, severity);
			}
		}

		// Token: 0x06001C3C RID: 7228 RVA: 0x000F754C File Offset: 0x000F614C
		private bool IsAttributeValueType(DtdParser.Token token)
		{
			return token >= DtdParser.Token.CDATA && token <= DtdParser.Token.NOTATION;
		}

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x06001C3D RID: 7229 RVA: 0x000F755B File Offset: 0x000F615B
		private int LineNo
		{
			get
			{
				return this._readerAdapter.LineNo;
			}
		}

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x06001C3E RID: 7230 RVA: 0x000F7568 File Offset: 0x000F6168
		private int LinePos
		{
			get
			{
				return this._curPos - this._readerAdapter.LineStartPosition;
			}
		}

		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x06001C3F RID: 7231 RVA: 0x000F757C File Offset: 0x000F617C
		private string BaseUriStr
		{
			get
			{
				Uri baseUri = this._readerAdapter.BaseUri;
				if (!(baseUri != null))
				{
					return string.Empty;
				}
				return baseUri.ToString();
			}
		}

		// Token: 0x06001C40 RID: 7232 RVA: 0x000F75AA File Offset: 0x000F61AA
		private void OnUnexpectedError()
		{
			this.Throw(this._curPos, SR.Xml_InternalError);
		}

		// Token: 0x06001C41 RID: 7233 RVA: 0x000F75BD File Offset: 0x000F61BD
		private void Throw(int curPos, string res)
		{
			this.Throw(curPos, res, string.Empty);
		}

		// Token: 0x06001C42 RID: 7234 RVA: 0x000F75CC File Offset: 0x000F61CC
		[DoesNotReturn]
		private void Throw(int curPos, string res, string arg)
		{
			this._curPos = curPos;
			Uri baseUri = this._readerAdapter.BaseUri;
			this._readerAdapter.Throw(new XmlException(res, arg, this.LineNo, this.LinePos, (baseUri == null) ? null : baseUri.ToString()));
		}

		// Token: 0x06001C43 RID: 7235 RVA: 0x000F761C File Offset: 0x000F621C
		[DoesNotReturn]
		private void Throw(int curPos, string res, string[] args)
		{
			this._curPos = curPos;
			Uri baseUri = this._readerAdapter.BaseUri;
			this._readerAdapter.Throw(new XmlException(res, args, this.LineNo, this.LinePos, (baseUri == null) ? null : baseUri.ToString()));
		}

		// Token: 0x06001C44 RID: 7236 RVA: 0x000F766C File Offset: 0x000F626C
		[DoesNotReturn]
		private void Throw(string res, string arg, int lineNo, int linePos)
		{
			Uri baseUri = this._readerAdapter.BaseUri;
			this._readerAdapter.Throw(new XmlException(res, arg, lineNo, linePos, (baseUri == null) ? null : baseUri.ToString()));
		}

		// Token: 0x06001C45 RID: 7237 RVA: 0x000F76AC File Offset: 0x000F62AC
		private void ThrowInvalidChar(int pos, string data, int invCharPos)
		{
			this.Throw(pos, SR.Xml_InvalidCharacter, XmlException.BuildCharExceptionArgs(data, invCharPos));
		}

		// Token: 0x06001C46 RID: 7238 RVA: 0x000F76C1 File Offset: 0x000F62C1
		private void ThrowInvalidChar(char[] data, int length, int invCharPos)
		{
			this.Throw(invCharPos, SR.Xml_InvalidCharacter, XmlException.BuildCharExceptionArgs(data, length, invCharPos));
		}

		// Token: 0x06001C47 RID: 7239 RVA: 0x000F76D7 File Offset: 0x000F62D7
		private void ThrowUnexpectedToken(int pos, string expectedToken)
		{
			this.ThrowUnexpectedToken(pos, expectedToken, null);
		}

		// Token: 0x06001C48 RID: 7240 RVA: 0x000F76E4 File Offset: 0x000F62E4
		private void ThrowUnexpectedToken(int pos, string expectedToken1, string expectedToken2)
		{
			string text = this.ParseUnexpectedToken(pos);
			if (expectedToken2 != null)
			{
				this.Throw(this._curPos, SR.Xml_UnexpectedTokens2, new string[]
				{
					text,
					expectedToken1,
					expectedToken2
				});
				return;
			}
			this.Throw(this._curPos, SR.Xml_UnexpectedTokenEx, new string[]
			{
				text,
				expectedToken1
			});
		}

		// Token: 0x06001C49 RID: 7241 RVA: 0x000F7740 File Offset: 0x000F6340
		private string ParseUnexpectedToken(int startPos)
		{
			if (this._xmlCharType.IsNCNameSingleChar(this._chars[startPos]))
			{
				int num = startPos;
				while (this._xmlCharType.IsNCNameSingleChar(this._chars[num]))
				{
					num++;
				}
				int num2 = num - startPos;
				return new string(this._chars, startPos, (num2 > 0) ? num2 : 1);
			}
			return new string(this._chars, startPos, 1);
		}

		// Token: 0x06001C4A RID: 7242 RVA: 0x000BC308 File Offset: 0x000BAF08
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

		// Token: 0x06001C4B RID: 7243 RVA: 0x000F77A8 File Offset: 0x000F63A8
		Task<IDtdInfo> IDtdParser.ParseInternalDtdAsync(IDtdParserAdapter adapter, bool saveInternalSubset)
		{
			DtdParser.<System-Xml-IDtdParser-ParseInternalDtdAsync>d__153 <System-Xml-IDtdParser-ParseInternalDtdAsync>d__;
			<System-Xml-IDtdParser-ParseInternalDtdAsync>d__.<>t__builder = AsyncTaskMethodBuilder<IDtdInfo>.Create();
			<System-Xml-IDtdParser-ParseInternalDtdAsync>d__.<>4__this = this;
			<System-Xml-IDtdParser-ParseInternalDtdAsync>d__.adapter = adapter;
			<System-Xml-IDtdParser-ParseInternalDtdAsync>d__.saveInternalSubset = saveInternalSubset;
			<System-Xml-IDtdParser-ParseInternalDtdAsync>d__.<>1__state = -1;
			<System-Xml-IDtdParser-ParseInternalDtdAsync>d__.<>t__builder.Start<DtdParser.<System-Xml-IDtdParser-ParseInternalDtdAsync>d__153>(ref <System-Xml-IDtdParser-ParseInternalDtdAsync>d__);
			return <System-Xml-IDtdParser-ParseInternalDtdAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C4C RID: 7244 RVA: 0x000F77FC File Offset: 0x000F63FC
		Task<IDtdInfo> IDtdParser.ParseFreeFloatingDtdAsync(string baseUri, string docTypeName, string publicId, string systemId, string internalSubset, IDtdParserAdapter adapter)
		{
			DtdParser.<System-Xml-IDtdParser-ParseFreeFloatingDtdAsync>d__154 <System-Xml-IDtdParser-ParseFreeFloatingDtdAsync>d__;
			<System-Xml-IDtdParser-ParseFreeFloatingDtdAsync>d__.<>t__builder = AsyncTaskMethodBuilder<IDtdInfo>.Create();
			<System-Xml-IDtdParser-ParseFreeFloatingDtdAsync>d__.<>4__this = this;
			<System-Xml-IDtdParser-ParseFreeFloatingDtdAsync>d__.baseUri = baseUri;
			<System-Xml-IDtdParser-ParseFreeFloatingDtdAsync>d__.docTypeName = docTypeName;
			<System-Xml-IDtdParser-ParseFreeFloatingDtdAsync>d__.publicId = publicId;
			<System-Xml-IDtdParser-ParseFreeFloatingDtdAsync>d__.systemId = systemId;
			<System-Xml-IDtdParser-ParseFreeFloatingDtdAsync>d__.internalSubset = internalSubset;
			<System-Xml-IDtdParser-ParseFreeFloatingDtdAsync>d__.adapter = adapter;
			<System-Xml-IDtdParser-ParseFreeFloatingDtdAsync>d__.<>1__state = -1;
			<System-Xml-IDtdParser-ParseFreeFloatingDtdAsync>d__.<>t__builder.Start<DtdParser.<System-Xml-IDtdParser-ParseFreeFloatingDtdAsync>d__154>(ref <System-Xml-IDtdParser-ParseFreeFloatingDtdAsync>d__);
			return <System-Xml-IDtdParser-ParseFreeFloatingDtdAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C4D RID: 7245 RVA: 0x000F7874 File Offset: 0x000F6474
		private Task ParseAsync(bool saveInternalSubset)
		{
			DtdParser.<ParseAsync>d__155 <ParseAsync>d__;
			<ParseAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ParseAsync>d__.<>4__this = this;
			<ParseAsync>d__.saveInternalSubset = saveInternalSubset;
			<ParseAsync>d__.<>1__state = -1;
			<ParseAsync>d__.<>t__builder.Start<DtdParser.<ParseAsync>d__155>(ref <ParseAsync>d__);
			return <ParseAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C4E RID: 7246 RVA: 0x000F78C0 File Offset: 0x000F64C0
		private Task ParseInDocumentDtdAsync(bool saveInternalSubset)
		{
			DtdParser.<ParseInDocumentDtdAsync>d__156 <ParseInDocumentDtdAsync>d__;
			<ParseInDocumentDtdAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ParseInDocumentDtdAsync>d__.<>4__this = this;
			<ParseInDocumentDtdAsync>d__.saveInternalSubset = saveInternalSubset;
			<ParseInDocumentDtdAsync>d__.<>1__state = -1;
			<ParseInDocumentDtdAsync>d__.<>t__builder.Start<DtdParser.<ParseInDocumentDtdAsync>d__156>(ref <ParseInDocumentDtdAsync>d__);
			return <ParseInDocumentDtdAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C4F RID: 7247 RVA: 0x000F790C File Offset: 0x000F650C
		private Task ParseFreeFloatingDtdAsync()
		{
			DtdParser.<ParseFreeFloatingDtdAsync>d__157 <ParseFreeFloatingDtdAsync>d__;
			<ParseFreeFloatingDtdAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ParseFreeFloatingDtdAsync>d__.<>4__this = this;
			<ParseFreeFloatingDtdAsync>d__.<>1__state = -1;
			<ParseFreeFloatingDtdAsync>d__.<>t__builder.Start<DtdParser.<ParseFreeFloatingDtdAsync>d__157>(ref <ParseFreeFloatingDtdAsync>d__);
			return <ParseFreeFloatingDtdAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C50 RID: 7248 RVA: 0x000F794F File Offset: 0x000F654F
		private Task ParseInternalSubsetAsync()
		{
			return this.ParseSubsetAsync();
		}

		// Token: 0x06001C51 RID: 7249 RVA: 0x000F7958 File Offset: 0x000F6558
		private Task ParseExternalSubsetAsync()
		{
			DtdParser.<ParseExternalSubsetAsync>d__159 <ParseExternalSubsetAsync>d__;
			<ParseExternalSubsetAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ParseExternalSubsetAsync>d__.<>4__this = this;
			<ParseExternalSubsetAsync>d__.<>1__state = -1;
			<ParseExternalSubsetAsync>d__.<>t__builder.Start<DtdParser.<ParseExternalSubsetAsync>d__159>(ref <ParseExternalSubsetAsync>d__);
			return <ParseExternalSubsetAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C52 RID: 7250 RVA: 0x000F799C File Offset: 0x000F659C
		private Task ParseSubsetAsync()
		{
			DtdParser.<ParseSubsetAsync>d__160 <ParseSubsetAsync>d__;
			<ParseSubsetAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ParseSubsetAsync>d__.<>4__this = this;
			<ParseSubsetAsync>d__.<>1__state = -1;
			<ParseSubsetAsync>d__.<>t__builder.Start<DtdParser.<ParseSubsetAsync>d__160>(ref <ParseSubsetAsync>d__);
			return <ParseSubsetAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C53 RID: 7251 RVA: 0x000F79E0 File Offset: 0x000F65E0
		private Task ParseAttlistDeclAsync()
		{
			DtdParser.<ParseAttlistDeclAsync>d__161 <ParseAttlistDeclAsync>d__;
			<ParseAttlistDeclAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ParseAttlistDeclAsync>d__.<>4__this = this;
			<ParseAttlistDeclAsync>d__.<>1__state = -1;
			<ParseAttlistDeclAsync>d__.<>t__builder.Start<DtdParser.<ParseAttlistDeclAsync>d__161>(ref <ParseAttlistDeclAsync>d__);
			return <ParseAttlistDeclAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C54 RID: 7252 RVA: 0x000F7A24 File Offset: 0x000F6624
		private Task ParseAttlistTypeAsync(SchemaAttDef attrDef, SchemaElementDecl elementDecl, bool ignoreErrors)
		{
			DtdParser.<ParseAttlistTypeAsync>d__162 <ParseAttlistTypeAsync>d__;
			<ParseAttlistTypeAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ParseAttlistTypeAsync>d__.<>4__this = this;
			<ParseAttlistTypeAsync>d__.attrDef = attrDef;
			<ParseAttlistTypeAsync>d__.elementDecl = elementDecl;
			<ParseAttlistTypeAsync>d__.ignoreErrors = ignoreErrors;
			<ParseAttlistTypeAsync>d__.<>1__state = -1;
			<ParseAttlistTypeAsync>d__.<>t__builder.Start<DtdParser.<ParseAttlistTypeAsync>d__162>(ref <ParseAttlistTypeAsync>d__);
			return <ParseAttlistTypeAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C55 RID: 7253 RVA: 0x000F7A80 File Offset: 0x000F6680
		private Task ParseAttlistDefaultAsync(SchemaAttDef attrDef, bool ignoreErrors)
		{
			DtdParser.<ParseAttlistDefaultAsync>d__163 <ParseAttlistDefaultAsync>d__;
			<ParseAttlistDefaultAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ParseAttlistDefaultAsync>d__.<>4__this = this;
			<ParseAttlistDefaultAsync>d__.attrDef = attrDef;
			<ParseAttlistDefaultAsync>d__.ignoreErrors = ignoreErrors;
			<ParseAttlistDefaultAsync>d__.<>1__state = -1;
			<ParseAttlistDefaultAsync>d__.<>t__builder.Start<DtdParser.<ParseAttlistDefaultAsync>d__163>(ref <ParseAttlistDefaultAsync>d__);
			return <ParseAttlistDefaultAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C56 RID: 7254 RVA: 0x000F7AD4 File Offset: 0x000F66D4
		private Task ParseElementDeclAsync()
		{
			DtdParser.<ParseElementDeclAsync>d__164 <ParseElementDeclAsync>d__;
			<ParseElementDeclAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ParseElementDeclAsync>d__.<>4__this = this;
			<ParseElementDeclAsync>d__.<>1__state = -1;
			<ParseElementDeclAsync>d__.<>t__builder.Start<DtdParser.<ParseElementDeclAsync>d__164>(ref <ParseElementDeclAsync>d__);
			return <ParseElementDeclAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C57 RID: 7255 RVA: 0x000F7B18 File Offset: 0x000F6718
		private Task ParseElementOnlyContentAsync(ParticleContentValidator pcv, int startParenEntityId)
		{
			DtdParser.<ParseElementOnlyContentAsync>d__165 <ParseElementOnlyContentAsync>d__;
			<ParseElementOnlyContentAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ParseElementOnlyContentAsync>d__.<>4__this = this;
			<ParseElementOnlyContentAsync>d__.pcv = pcv;
			<ParseElementOnlyContentAsync>d__.startParenEntityId = startParenEntityId;
			<ParseElementOnlyContentAsync>d__.<>1__state = -1;
			<ParseElementOnlyContentAsync>d__.<>t__builder.Start<DtdParser.<ParseElementOnlyContentAsync>d__165>(ref <ParseElementOnlyContentAsync>d__);
			return <ParseElementOnlyContentAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C58 RID: 7256 RVA: 0x000F7B6C File Offset: 0x000F676C
		private Task ParseHowManyAsync(ParticleContentValidator pcv)
		{
			DtdParser.<ParseHowManyAsync>d__166 <ParseHowManyAsync>d__;
			<ParseHowManyAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ParseHowManyAsync>d__.<>4__this = this;
			<ParseHowManyAsync>d__.pcv = pcv;
			<ParseHowManyAsync>d__.<>1__state = -1;
			<ParseHowManyAsync>d__.<>t__builder.Start<DtdParser.<ParseHowManyAsync>d__166>(ref <ParseHowManyAsync>d__);
			return <ParseHowManyAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C59 RID: 7257 RVA: 0x000F7BB8 File Offset: 0x000F67B8
		private Task ParseElementMixedContentAsync(ParticleContentValidator pcv, int startParenEntityId)
		{
			DtdParser.<ParseElementMixedContentAsync>d__167 <ParseElementMixedContentAsync>d__;
			<ParseElementMixedContentAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ParseElementMixedContentAsync>d__.<>4__this = this;
			<ParseElementMixedContentAsync>d__.pcv = pcv;
			<ParseElementMixedContentAsync>d__.startParenEntityId = startParenEntityId;
			<ParseElementMixedContentAsync>d__.<>1__state = -1;
			<ParseElementMixedContentAsync>d__.<>t__builder.Start<DtdParser.<ParseElementMixedContentAsync>d__167>(ref <ParseElementMixedContentAsync>d__);
			return <ParseElementMixedContentAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C5A RID: 7258 RVA: 0x000F7C0C File Offset: 0x000F680C
		private Task ParseEntityDeclAsync()
		{
			DtdParser.<ParseEntityDeclAsync>d__168 <ParseEntityDeclAsync>d__;
			<ParseEntityDeclAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ParseEntityDeclAsync>d__.<>4__this = this;
			<ParseEntityDeclAsync>d__.<>1__state = -1;
			<ParseEntityDeclAsync>d__.<>t__builder.Start<DtdParser.<ParseEntityDeclAsync>d__168>(ref <ParseEntityDeclAsync>d__);
			return <ParseEntityDeclAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C5B RID: 7259 RVA: 0x000F7C50 File Offset: 0x000F6850
		private Task ParseNotationDeclAsync()
		{
			DtdParser.<ParseNotationDeclAsync>d__169 <ParseNotationDeclAsync>d__;
			<ParseNotationDeclAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ParseNotationDeclAsync>d__.<>4__this = this;
			<ParseNotationDeclAsync>d__.<>1__state = -1;
			<ParseNotationDeclAsync>d__.<>t__builder.Start<DtdParser.<ParseNotationDeclAsync>d__169>(ref <ParseNotationDeclAsync>d__);
			return <ParseNotationDeclAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C5C RID: 7260 RVA: 0x000F7C94 File Offset: 0x000F6894
		private Task ParseCommentAsync()
		{
			DtdParser.<ParseCommentAsync>d__170 <ParseCommentAsync>d__;
			<ParseCommentAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ParseCommentAsync>d__.<>4__this = this;
			<ParseCommentAsync>d__.<>1__state = -1;
			<ParseCommentAsync>d__.<>t__builder.Start<DtdParser.<ParseCommentAsync>d__170>(ref <ParseCommentAsync>d__);
			return <ParseCommentAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C5D RID: 7261 RVA: 0x000F7CD8 File Offset: 0x000F68D8
		private Task ParsePIAsync()
		{
			DtdParser.<ParsePIAsync>d__171 <ParsePIAsync>d__;
			<ParsePIAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ParsePIAsync>d__.<>4__this = this;
			<ParsePIAsync>d__.<>1__state = -1;
			<ParsePIAsync>d__.<>t__builder.Start<DtdParser.<ParsePIAsync>d__171>(ref <ParsePIAsync>d__);
			return <ParsePIAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C5E RID: 7262 RVA: 0x000F7D1C File Offset: 0x000F691C
		private Task ParseCondSectionAsync()
		{
			DtdParser.<ParseCondSectionAsync>d__172 <ParseCondSectionAsync>d__;
			<ParseCondSectionAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ParseCondSectionAsync>d__.<>4__this = this;
			<ParseCondSectionAsync>d__.<>1__state = -1;
			<ParseCondSectionAsync>d__.<>t__builder.Start<DtdParser.<ParseCondSectionAsync>d__172>(ref <ParseCondSectionAsync>d__);
			return <ParseCondSectionAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C5F RID: 7263 RVA: 0x000F7D60 File Offset: 0x000F6960
		private Task<Tuple<string, string>> ParseExternalIdAsync(DtdParser.Token idTokenType, DtdParser.Token declType)
		{
			DtdParser.<ParseExternalIdAsync>d__173 <ParseExternalIdAsync>d__;
			<ParseExternalIdAsync>d__.<>t__builder = AsyncTaskMethodBuilder<Tuple<string, string>>.Create();
			<ParseExternalIdAsync>d__.<>4__this = this;
			<ParseExternalIdAsync>d__.idTokenType = idTokenType;
			<ParseExternalIdAsync>d__.declType = declType;
			<ParseExternalIdAsync>d__.<>1__state = -1;
			<ParseExternalIdAsync>d__.<>t__builder.Start<DtdParser.<ParseExternalIdAsync>d__173>(ref <ParseExternalIdAsync>d__);
			return <ParseExternalIdAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C60 RID: 7264 RVA: 0x000F7DB4 File Offset: 0x000F69B4
		private Task<DtdParser.Token> GetTokenAsync(bool needWhiteSpace)
		{
			DtdParser.<GetTokenAsync>d__174 <GetTokenAsync>d__;
			<GetTokenAsync>d__.<>t__builder = AsyncTaskMethodBuilder<DtdParser.Token>.Create();
			<GetTokenAsync>d__.<>4__this = this;
			<GetTokenAsync>d__.needWhiteSpace = needWhiteSpace;
			<GetTokenAsync>d__.<>1__state = -1;
			<GetTokenAsync>d__.<>t__builder.Start<DtdParser.<GetTokenAsync>d__174>(ref <GetTokenAsync>d__);
			return <GetTokenAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C61 RID: 7265 RVA: 0x000F7E00 File Offset: 0x000F6A00
		private Task<DtdParser.Token> ScanSubsetContentAsync()
		{
			DtdParser.<ScanSubsetContentAsync>d__175 <ScanSubsetContentAsync>d__;
			<ScanSubsetContentAsync>d__.<>t__builder = AsyncTaskMethodBuilder<DtdParser.Token>.Create();
			<ScanSubsetContentAsync>d__.<>4__this = this;
			<ScanSubsetContentAsync>d__.<>1__state = -1;
			<ScanSubsetContentAsync>d__.<>t__builder.Start<DtdParser.<ScanSubsetContentAsync>d__175>(ref <ScanSubsetContentAsync>d__);
			return <ScanSubsetContentAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C62 RID: 7266 RVA: 0x000F7E44 File Offset: 0x000F6A44
		private Task<DtdParser.Token> ScanNameExpectedAsync()
		{
			DtdParser.<ScanNameExpectedAsync>d__176 <ScanNameExpectedAsync>d__;
			<ScanNameExpectedAsync>d__.<>t__builder = AsyncTaskMethodBuilder<DtdParser.Token>.Create();
			<ScanNameExpectedAsync>d__.<>4__this = this;
			<ScanNameExpectedAsync>d__.<>1__state = -1;
			<ScanNameExpectedAsync>d__.<>t__builder.Start<DtdParser.<ScanNameExpectedAsync>d__176>(ref <ScanNameExpectedAsync>d__);
			return <ScanNameExpectedAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C63 RID: 7267 RVA: 0x000F7E88 File Offset: 0x000F6A88
		private Task<DtdParser.Token> ScanQNameExpectedAsync()
		{
			DtdParser.<ScanQNameExpectedAsync>d__177 <ScanQNameExpectedAsync>d__;
			<ScanQNameExpectedAsync>d__.<>t__builder = AsyncTaskMethodBuilder<DtdParser.Token>.Create();
			<ScanQNameExpectedAsync>d__.<>4__this = this;
			<ScanQNameExpectedAsync>d__.<>1__state = -1;
			<ScanQNameExpectedAsync>d__.<>t__builder.Start<DtdParser.<ScanQNameExpectedAsync>d__177>(ref <ScanQNameExpectedAsync>d__);
			return <ScanQNameExpectedAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C64 RID: 7268 RVA: 0x000F7ECC File Offset: 0x000F6ACC
		private Task<DtdParser.Token> ScanNmtokenExpectedAsync()
		{
			DtdParser.<ScanNmtokenExpectedAsync>d__178 <ScanNmtokenExpectedAsync>d__;
			<ScanNmtokenExpectedAsync>d__.<>t__builder = AsyncTaskMethodBuilder<DtdParser.Token>.Create();
			<ScanNmtokenExpectedAsync>d__.<>4__this = this;
			<ScanNmtokenExpectedAsync>d__.<>1__state = -1;
			<ScanNmtokenExpectedAsync>d__.<>t__builder.Start<DtdParser.<ScanNmtokenExpectedAsync>d__178>(ref <ScanNmtokenExpectedAsync>d__);
			return <ScanNmtokenExpectedAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C65 RID: 7269 RVA: 0x000F7F10 File Offset: 0x000F6B10
		private Task<DtdParser.Token> ScanDoctype1Async()
		{
			DtdParser.<ScanDoctype1Async>d__179 <ScanDoctype1Async>d__;
			<ScanDoctype1Async>d__.<>t__builder = AsyncTaskMethodBuilder<DtdParser.Token>.Create();
			<ScanDoctype1Async>d__.<>4__this = this;
			<ScanDoctype1Async>d__.<>1__state = -1;
			<ScanDoctype1Async>d__.<>t__builder.Start<DtdParser.<ScanDoctype1Async>d__179>(ref <ScanDoctype1Async>d__);
			return <ScanDoctype1Async>d__.<>t__builder.Task;
		}

		// Token: 0x06001C66 RID: 7270 RVA: 0x000F7F54 File Offset: 0x000F6B54
		private Task<DtdParser.Token> ScanElement1Async()
		{
			DtdParser.<ScanElement1Async>d__180 <ScanElement1Async>d__;
			<ScanElement1Async>d__.<>t__builder = AsyncTaskMethodBuilder<DtdParser.Token>.Create();
			<ScanElement1Async>d__.<>4__this = this;
			<ScanElement1Async>d__.<>1__state = -1;
			<ScanElement1Async>d__.<>t__builder.Start<DtdParser.<ScanElement1Async>d__180>(ref <ScanElement1Async>d__);
			return <ScanElement1Async>d__.<>t__builder.Task;
		}

		// Token: 0x06001C67 RID: 7271 RVA: 0x000F7F98 File Offset: 0x000F6B98
		private Task<DtdParser.Token> ScanElement2Async()
		{
			DtdParser.<ScanElement2Async>d__181 <ScanElement2Async>d__;
			<ScanElement2Async>d__.<>t__builder = AsyncTaskMethodBuilder<DtdParser.Token>.Create();
			<ScanElement2Async>d__.<>4__this = this;
			<ScanElement2Async>d__.<>1__state = -1;
			<ScanElement2Async>d__.<>t__builder.Start<DtdParser.<ScanElement2Async>d__181>(ref <ScanElement2Async>d__);
			return <ScanElement2Async>d__.<>t__builder.Task;
		}

		// Token: 0x06001C68 RID: 7272 RVA: 0x000F7FDC File Offset: 0x000F6BDC
		private Task<DtdParser.Token> ScanElement3Async()
		{
			DtdParser.<ScanElement3Async>d__182 <ScanElement3Async>d__;
			<ScanElement3Async>d__.<>t__builder = AsyncTaskMethodBuilder<DtdParser.Token>.Create();
			<ScanElement3Async>d__.<>4__this = this;
			<ScanElement3Async>d__.<>1__state = -1;
			<ScanElement3Async>d__.<>t__builder.Start<DtdParser.<ScanElement3Async>d__182>(ref <ScanElement3Async>d__);
			return <ScanElement3Async>d__.<>t__builder.Task;
		}

		// Token: 0x06001C69 RID: 7273 RVA: 0x000F8020 File Offset: 0x000F6C20
		private Task<DtdParser.Token> ScanAttlist1Async()
		{
			DtdParser.<ScanAttlist1Async>d__183 <ScanAttlist1Async>d__;
			<ScanAttlist1Async>d__.<>t__builder = AsyncTaskMethodBuilder<DtdParser.Token>.Create();
			<ScanAttlist1Async>d__.<>4__this = this;
			<ScanAttlist1Async>d__.<>1__state = -1;
			<ScanAttlist1Async>d__.<>t__builder.Start<DtdParser.<ScanAttlist1Async>d__183>(ref <ScanAttlist1Async>d__);
			return <ScanAttlist1Async>d__.<>t__builder.Task;
		}

		// Token: 0x06001C6A RID: 7274 RVA: 0x000F8064 File Offset: 0x000F6C64
		private Task<DtdParser.Token> ScanAttlist2Async()
		{
			DtdParser.<ScanAttlist2Async>d__184 <ScanAttlist2Async>d__;
			<ScanAttlist2Async>d__.<>t__builder = AsyncTaskMethodBuilder<DtdParser.Token>.Create();
			<ScanAttlist2Async>d__.<>4__this = this;
			<ScanAttlist2Async>d__.<>1__state = -1;
			<ScanAttlist2Async>d__.<>t__builder.Start<DtdParser.<ScanAttlist2Async>d__184>(ref <ScanAttlist2Async>d__);
			return <ScanAttlist2Async>d__.<>t__builder.Task;
		}

		// Token: 0x06001C6B RID: 7275 RVA: 0x000F80A8 File Offset: 0x000F6CA8
		private Task<DtdParser.Token> ScanAttlist6Async()
		{
			DtdParser.<ScanAttlist6Async>d__185 <ScanAttlist6Async>d__;
			<ScanAttlist6Async>d__.<>t__builder = AsyncTaskMethodBuilder<DtdParser.Token>.Create();
			<ScanAttlist6Async>d__.<>4__this = this;
			<ScanAttlist6Async>d__.<>1__state = -1;
			<ScanAttlist6Async>d__.<>t__builder.Start<DtdParser.<ScanAttlist6Async>d__185>(ref <ScanAttlist6Async>d__);
			return <ScanAttlist6Async>d__.<>t__builder.Task;
		}

		// Token: 0x06001C6C RID: 7276 RVA: 0x000F80EC File Offset: 0x000F6CEC
		private Task<DtdParser.Token> ScanLiteralAsync(DtdParser.LiteralType literalType)
		{
			DtdParser.<ScanLiteralAsync>d__186 <ScanLiteralAsync>d__;
			<ScanLiteralAsync>d__.<>t__builder = AsyncTaskMethodBuilder<DtdParser.Token>.Create();
			<ScanLiteralAsync>d__.<>4__this = this;
			<ScanLiteralAsync>d__.literalType = literalType;
			<ScanLiteralAsync>d__.<>1__state = -1;
			<ScanLiteralAsync>d__.<>t__builder.Start<DtdParser.<ScanLiteralAsync>d__186>(ref <ScanLiteralAsync>d__);
			return <ScanLiteralAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C6D RID: 7277 RVA: 0x000F8138 File Offset: 0x000F6D38
		private Task<DtdParser.Token> ScanNotation1Async()
		{
			DtdParser.<ScanNotation1Async>d__187 <ScanNotation1Async>d__;
			<ScanNotation1Async>d__.<>t__builder = AsyncTaskMethodBuilder<DtdParser.Token>.Create();
			<ScanNotation1Async>d__.<>4__this = this;
			<ScanNotation1Async>d__.<>1__state = -1;
			<ScanNotation1Async>d__.<>t__builder.Start<DtdParser.<ScanNotation1Async>d__187>(ref <ScanNotation1Async>d__);
			return <ScanNotation1Async>d__.<>t__builder.Task;
		}

		// Token: 0x06001C6E RID: 7278 RVA: 0x000F817C File Offset: 0x000F6D7C
		private Task<DtdParser.Token> ScanSystemIdAsync()
		{
			DtdParser.<ScanSystemIdAsync>d__188 <ScanSystemIdAsync>d__;
			<ScanSystemIdAsync>d__.<>t__builder = AsyncTaskMethodBuilder<DtdParser.Token>.Create();
			<ScanSystemIdAsync>d__.<>4__this = this;
			<ScanSystemIdAsync>d__.<>1__state = -1;
			<ScanSystemIdAsync>d__.<>t__builder.Start<DtdParser.<ScanSystemIdAsync>d__188>(ref <ScanSystemIdAsync>d__);
			return <ScanSystemIdAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C6F RID: 7279 RVA: 0x000F81C0 File Offset: 0x000F6DC0
		private Task<DtdParser.Token> ScanEntity1Async()
		{
			DtdParser.<ScanEntity1Async>d__189 <ScanEntity1Async>d__;
			<ScanEntity1Async>d__.<>t__builder = AsyncTaskMethodBuilder<DtdParser.Token>.Create();
			<ScanEntity1Async>d__.<>4__this = this;
			<ScanEntity1Async>d__.<>1__state = -1;
			<ScanEntity1Async>d__.<>t__builder.Start<DtdParser.<ScanEntity1Async>d__189>(ref <ScanEntity1Async>d__);
			return <ScanEntity1Async>d__.<>t__builder.Task;
		}

		// Token: 0x06001C70 RID: 7280 RVA: 0x000F8204 File Offset: 0x000F6E04
		private Task<DtdParser.Token> ScanEntity2Async()
		{
			DtdParser.<ScanEntity2Async>d__190 <ScanEntity2Async>d__;
			<ScanEntity2Async>d__.<>t__builder = AsyncTaskMethodBuilder<DtdParser.Token>.Create();
			<ScanEntity2Async>d__.<>4__this = this;
			<ScanEntity2Async>d__.<>1__state = -1;
			<ScanEntity2Async>d__.<>t__builder.Start<DtdParser.<ScanEntity2Async>d__190>(ref <ScanEntity2Async>d__);
			return <ScanEntity2Async>d__.<>t__builder.Task;
		}

		// Token: 0x06001C71 RID: 7281 RVA: 0x000F8248 File Offset: 0x000F6E48
		private Task<DtdParser.Token> ScanEntity3Async()
		{
			DtdParser.<ScanEntity3Async>d__191 <ScanEntity3Async>d__;
			<ScanEntity3Async>d__.<>t__builder = AsyncTaskMethodBuilder<DtdParser.Token>.Create();
			<ScanEntity3Async>d__.<>4__this = this;
			<ScanEntity3Async>d__.<>1__state = -1;
			<ScanEntity3Async>d__.<>t__builder.Start<DtdParser.<ScanEntity3Async>d__191>(ref <ScanEntity3Async>d__);
			return <ScanEntity3Async>d__.<>t__builder.Task;
		}

		// Token: 0x06001C72 RID: 7282 RVA: 0x000F828C File Offset: 0x000F6E8C
		private Task<DtdParser.Token> ScanPublicId1Async()
		{
			DtdParser.<ScanPublicId1Async>d__192 <ScanPublicId1Async>d__;
			<ScanPublicId1Async>d__.<>t__builder = AsyncTaskMethodBuilder<DtdParser.Token>.Create();
			<ScanPublicId1Async>d__.<>4__this = this;
			<ScanPublicId1Async>d__.<>1__state = -1;
			<ScanPublicId1Async>d__.<>t__builder.Start<DtdParser.<ScanPublicId1Async>d__192>(ref <ScanPublicId1Async>d__);
			return <ScanPublicId1Async>d__.<>t__builder.Task;
		}

		// Token: 0x06001C73 RID: 7283 RVA: 0x000F82D0 File Offset: 0x000F6ED0
		private Task<DtdParser.Token> ScanPublicId2Async()
		{
			DtdParser.<ScanPublicId2Async>d__193 <ScanPublicId2Async>d__;
			<ScanPublicId2Async>d__.<>t__builder = AsyncTaskMethodBuilder<DtdParser.Token>.Create();
			<ScanPublicId2Async>d__.<>4__this = this;
			<ScanPublicId2Async>d__.<>1__state = -1;
			<ScanPublicId2Async>d__.<>t__builder.Start<DtdParser.<ScanPublicId2Async>d__193>(ref <ScanPublicId2Async>d__);
			return <ScanPublicId2Async>d__.<>t__builder.Task;
		}

		// Token: 0x06001C74 RID: 7284 RVA: 0x000F8314 File Offset: 0x000F6F14
		private Task<DtdParser.Token> ScanCondSection1Async()
		{
			DtdParser.<ScanCondSection1Async>d__194 <ScanCondSection1Async>d__;
			<ScanCondSection1Async>d__.<>t__builder = AsyncTaskMethodBuilder<DtdParser.Token>.Create();
			<ScanCondSection1Async>d__.<>4__this = this;
			<ScanCondSection1Async>d__.<>1__state = -1;
			<ScanCondSection1Async>d__.<>t__builder.Start<DtdParser.<ScanCondSection1Async>d__194>(ref <ScanCondSection1Async>d__);
			return <ScanCondSection1Async>d__.<>t__builder.Task;
		}

		// Token: 0x06001C75 RID: 7285 RVA: 0x000F8358 File Offset: 0x000F6F58
		private Task<DtdParser.Token> ScanCondSection3Async()
		{
			DtdParser.<ScanCondSection3Async>d__195 <ScanCondSection3Async>d__;
			<ScanCondSection3Async>d__.<>t__builder = AsyncTaskMethodBuilder<DtdParser.Token>.Create();
			<ScanCondSection3Async>d__.<>4__this = this;
			<ScanCondSection3Async>d__.<>1__state = -1;
			<ScanCondSection3Async>d__.<>t__builder.Start<DtdParser.<ScanCondSection3Async>d__195>(ref <ScanCondSection3Async>d__);
			return <ScanCondSection3Async>d__.<>t__builder.Task;
		}

		// Token: 0x06001C76 RID: 7286 RVA: 0x000F839B File Offset: 0x000F6F9B
		private Task ScanNameAsync()
		{
			return this.ScanQNameAsync(false);
		}

		// Token: 0x06001C77 RID: 7287 RVA: 0x000F83A4 File Offset: 0x000F6FA4
		private Task ScanQNameAsync()
		{
			return this.ScanQNameAsync(this.SupportNamespaces);
		}

		// Token: 0x06001C78 RID: 7288 RVA: 0x000F83B4 File Offset: 0x000F6FB4
		private Task ScanQNameAsync(bool isQName)
		{
			DtdParser.<ScanQNameAsync>d__198 <ScanQNameAsync>d__;
			<ScanQNameAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ScanQNameAsync>d__.<>4__this = this;
			<ScanQNameAsync>d__.isQName = isQName;
			<ScanQNameAsync>d__.<>1__state = -1;
			<ScanQNameAsync>d__.<>t__builder.Start<DtdParser.<ScanQNameAsync>d__198>(ref <ScanQNameAsync>d__);
			return <ScanQNameAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C79 RID: 7289 RVA: 0x000F8400 File Offset: 0x000F7000
		private Task<bool> ReadDataInNameAsync()
		{
			DtdParser.<ReadDataInNameAsync>d__199 <ReadDataInNameAsync>d__;
			<ReadDataInNameAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<ReadDataInNameAsync>d__.<>4__this = this;
			<ReadDataInNameAsync>d__.<>1__state = -1;
			<ReadDataInNameAsync>d__.<>t__builder.Start<DtdParser.<ReadDataInNameAsync>d__199>(ref <ReadDataInNameAsync>d__);
			return <ReadDataInNameAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C7A RID: 7290 RVA: 0x000F8444 File Offset: 0x000F7044
		private Task ScanNmtokenAsync()
		{
			DtdParser.<ScanNmtokenAsync>d__200 <ScanNmtokenAsync>d__;
			<ScanNmtokenAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ScanNmtokenAsync>d__.<>4__this = this;
			<ScanNmtokenAsync>d__.<>1__state = -1;
			<ScanNmtokenAsync>d__.<>t__builder.Start<DtdParser.<ScanNmtokenAsync>d__200>(ref <ScanNmtokenAsync>d__);
			return <ScanNmtokenAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C7B RID: 7291 RVA: 0x000F8488 File Offset: 0x000F7088
		private Task<bool> EatPublicKeywordAsync()
		{
			DtdParser.<EatPublicKeywordAsync>d__201 <EatPublicKeywordAsync>d__;
			<EatPublicKeywordAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<EatPublicKeywordAsync>d__.<>4__this = this;
			<EatPublicKeywordAsync>d__.<>1__state = -1;
			<EatPublicKeywordAsync>d__.<>t__builder.Start<DtdParser.<EatPublicKeywordAsync>d__201>(ref <EatPublicKeywordAsync>d__);
			return <EatPublicKeywordAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C7C RID: 7292 RVA: 0x000F84CC File Offset: 0x000F70CC
		private Task<bool> EatSystemKeywordAsync()
		{
			DtdParser.<EatSystemKeywordAsync>d__202 <EatSystemKeywordAsync>d__;
			<EatSystemKeywordAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<EatSystemKeywordAsync>d__.<>4__this = this;
			<EatSystemKeywordAsync>d__.<>1__state = -1;
			<EatSystemKeywordAsync>d__.<>t__builder.Start<DtdParser.<EatSystemKeywordAsync>d__202>(ref <EatSystemKeywordAsync>d__);
			return <EatSystemKeywordAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C7D RID: 7293 RVA: 0x000F8510 File Offset: 0x000F7110
		private Task<int> ReadDataAsync()
		{
			DtdParser.<ReadDataAsync>d__203 <ReadDataAsync>d__;
			<ReadDataAsync>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ReadDataAsync>d__.<>4__this = this;
			<ReadDataAsync>d__.<>1__state = -1;
			<ReadDataAsync>d__.<>t__builder.Start<DtdParser.<ReadDataAsync>d__203>(ref <ReadDataAsync>d__);
			return <ReadDataAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06001C7E RID: 7294 RVA: 0x000F8553 File Offset: 0x000F7153
		private Task<bool> HandleEntityReferenceAsync(bool paramEntity, bool inLiteral, bool inAttribute)
		{
			this._curPos++;
			return this.HandleEntityReferenceAsync(this.ScanEntityName(), paramEntity, inLiteral, inAttribute);
		}

		// Token: 0x06001C7F RID: 7295 RVA: 0x000F8574 File Offset: 0x000F7174
		private Task<bool> HandleEntityReferenceAsync(XmlQualifiedName entityName, bool paramEntity, bool inLiteral, bool inAttribute)
		{
			DtdParser.<HandleEntityReferenceAsync>d__205 <HandleEntityReferenceAsync>d__;
			<HandleEntityReferenceAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<HandleEntityReferenceAsync>d__.<>4__this = this;
			<HandleEntityReferenceAsync>d__.entityName = entityName;
			<HandleEntityReferenceAsync>d__.paramEntity = paramEntity;
			<HandleEntityReferenceAsync>d__.inLiteral = inLiteral;
			<HandleEntityReferenceAsync>d__.inAttribute = inAttribute;
			<HandleEntityReferenceAsync>d__.<>1__state = -1;
			<HandleEntityReferenceAsync>d__.<>t__builder.Start<DtdParser.<HandleEntityReferenceAsync>d__205>(ref <HandleEntityReferenceAsync>d__);
			return <HandleEntityReferenceAsync>d__.<>t__builder.Task;
		}

		// Token: 0x04000DF3 RID: 3571
		private IDtdParserAdapter _readerAdapter;

		// Token: 0x04000DF4 RID: 3572
		private IDtdParserAdapterWithValidation _readerAdapterWithValidation;

		// Token: 0x04000DF5 RID: 3573
		private XmlNameTable _nameTable;

		// Token: 0x04000DF6 RID: 3574
		private SchemaInfo _schemaInfo;

		// Token: 0x04000DF7 RID: 3575
		private XmlCharType _xmlCharType = XmlCharType.Instance;

		// Token: 0x04000DF8 RID: 3576
		private string _systemId = string.Empty;

		// Token: 0x04000DF9 RID: 3577
		private string _publicId = string.Empty;

		// Token: 0x04000DFA RID: 3578
		private bool _normalize = true;

		// Token: 0x04000DFB RID: 3579
		private bool _validate;

		// Token: 0x04000DFC RID: 3580
		private bool _supportNamespaces = true;

		// Token: 0x04000DFD RID: 3581
		private bool _v1Compat;

		// Token: 0x04000DFE RID: 3582
		private char[] _chars;

		// Token: 0x04000DFF RID: 3583
		private int _charsUsed;

		// Token: 0x04000E00 RID: 3584
		private int _curPos;

		// Token: 0x04000E01 RID: 3585
		private DtdParser.ScanningFunction _scanningFunction;

		// Token: 0x04000E02 RID: 3586
		private DtdParser.ScanningFunction _nextScaningFunction;

		// Token: 0x04000E03 RID: 3587
		private DtdParser.ScanningFunction _savedScanningFunction;

		// Token: 0x04000E04 RID: 3588
		private bool _whitespaceSeen;

		// Token: 0x04000E05 RID: 3589
		private int _tokenStartPos;

		// Token: 0x04000E06 RID: 3590
		private int _colonPos;

		// Token: 0x04000E07 RID: 3591
		private StringBuilder _internalSubsetValueSb;

		// Token: 0x04000E08 RID: 3592
		private int _externalEntitiesDepth;

		// Token: 0x04000E09 RID: 3593
		private int _currentEntityId;

		// Token: 0x04000E0A RID: 3594
		private bool _freeFloatingDtd;

		// Token: 0x04000E0B RID: 3595
		private bool _hasFreeFloatingInternalSubset;

		// Token: 0x04000E0C RID: 3596
		private StringBuilder _stringBuilder;

		// Token: 0x04000E0D RID: 3597
		private int _condSectionDepth;

		// Token: 0x04000E0E RID: 3598
		private LineInfo _literalLineInfo = new LineInfo(0, 0);

		// Token: 0x04000E0F RID: 3599
		private char _literalQuoteChar = '"';

		// Token: 0x04000E10 RID: 3600
		private string _documentBaseUri = string.Empty;

		// Token: 0x04000E11 RID: 3601
		private string _externalDtdBaseUri = string.Empty;

		// Token: 0x04000E12 RID: 3602
		private Dictionary<string, DtdParser.UndeclaredNotation> _undeclaredNotations;

		// Token: 0x04000E13 RID: 3603
		private int[] _condSectionEntityIds;

		// Token: 0x02000275 RID: 629
		private enum Token
		{
			// Token: 0x04000E15 RID: 3605
			CDATA,
			// Token: 0x04000E16 RID: 3606
			ID,
			// Token: 0x04000E17 RID: 3607
			IDREF,
			// Token: 0x04000E18 RID: 3608
			IDREFS,
			// Token: 0x04000E19 RID: 3609
			ENTITY,
			// Token: 0x04000E1A RID: 3610
			ENTITIES,
			// Token: 0x04000E1B RID: 3611
			NMTOKEN,
			// Token: 0x04000E1C RID: 3612
			NMTOKENS,
			// Token: 0x04000E1D RID: 3613
			NOTATION,
			// Token: 0x04000E1E RID: 3614
			None,
			// Token: 0x04000E1F RID: 3615
			PERef,
			// Token: 0x04000E20 RID: 3616
			AttlistDecl,
			// Token: 0x04000E21 RID: 3617
			ElementDecl,
			// Token: 0x04000E22 RID: 3618
			EntityDecl,
			// Token: 0x04000E23 RID: 3619
			NotationDecl,
			// Token: 0x04000E24 RID: 3620
			Comment,
			// Token: 0x04000E25 RID: 3621
			PI,
			// Token: 0x04000E26 RID: 3622
			CondSectionStart,
			// Token: 0x04000E27 RID: 3623
			CondSectionEnd,
			// Token: 0x04000E28 RID: 3624
			Eof,
			// Token: 0x04000E29 RID: 3625
			REQUIRED,
			// Token: 0x04000E2A RID: 3626
			IMPLIED,
			// Token: 0x04000E2B RID: 3627
			FIXED,
			// Token: 0x04000E2C RID: 3628
			QName,
			// Token: 0x04000E2D RID: 3629
			Name,
			// Token: 0x04000E2E RID: 3630
			Nmtoken,
			// Token: 0x04000E2F RID: 3631
			Quote,
			// Token: 0x04000E30 RID: 3632
			LeftParen,
			// Token: 0x04000E31 RID: 3633
			RightParen,
			// Token: 0x04000E32 RID: 3634
			GreaterThan,
			// Token: 0x04000E33 RID: 3635
			Or,
			// Token: 0x04000E34 RID: 3636
			LeftBracket,
			// Token: 0x04000E35 RID: 3637
			RightBracket,
			// Token: 0x04000E36 RID: 3638
			PUBLIC,
			// Token: 0x04000E37 RID: 3639
			SYSTEM,
			// Token: 0x04000E38 RID: 3640
			Literal,
			// Token: 0x04000E39 RID: 3641
			DOCTYPE,
			// Token: 0x04000E3A RID: 3642
			NData,
			// Token: 0x04000E3B RID: 3643
			Percent,
			// Token: 0x04000E3C RID: 3644
			Star,
			// Token: 0x04000E3D RID: 3645
			QMark,
			// Token: 0x04000E3E RID: 3646
			Plus,
			// Token: 0x04000E3F RID: 3647
			PCDATA,
			// Token: 0x04000E40 RID: 3648
			Comma,
			// Token: 0x04000E41 RID: 3649
			ANY,
			// Token: 0x04000E42 RID: 3650
			EMPTY,
			// Token: 0x04000E43 RID: 3651
			IGNORE,
			// Token: 0x04000E44 RID: 3652
			INCLUDE
		}

		// Token: 0x02000276 RID: 630
		private enum ScanningFunction
		{
			// Token: 0x04000E46 RID: 3654
			SubsetContent,
			// Token: 0x04000E47 RID: 3655
			Name,
			// Token: 0x04000E48 RID: 3656
			QName,
			// Token: 0x04000E49 RID: 3657
			Nmtoken,
			// Token: 0x04000E4A RID: 3658
			Doctype1,
			// Token: 0x04000E4B RID: 3659
			Doctype2,
			// Token: 0x04000E4C RID: 3660
			Element1,
			// Token: 0x04000E4D RID: 3661
			Element2,
			// Token: 0x04000E4E RID: 3662
			Element3,
			// Token: 0x04000E4F RID: 3663
			Element4,
			// Token: 0x04000E50 RID: 3664
			Element5,
			// Token: 0x04000E51 RID: 3665
			Element6,
			// Token: 0x04000E52 RID: 3666
			Element7,
			// Token: 0x04000E53 RID: 3667
			Attlist1,
			// Token: 0x04000E54 RID: 3668
			Attlist2,
			// Token: 0x04000E55 RID: 3669
			Attlist3,
			// Token: 0x04000E56 RID: 3670
			Attlist4,
			// Token: 0x04000E57 RID: 3671
			Attlist5,
			// Token: 0x04000E58 RID: 3672
			Attlist6,
			// Token: 0x04000E59 RID: 3673
			Attlist7,
			// Token: 0x04000E5A RID: 3674
			Entity1,
			// Token: 0x04000E5B RID: 3675
			Entity2,
			// Token: 0x04000E5C RID: 3676
			Entity3,
			// Token: 0x04000E5D RID: 3677
			Notation1,
			// Token: 0x04000E5E RID: 3678
			CondSection1,
			// Token: 0x04000E5F RID: 3679
			CondSection2,
			// Token: 0x04000E60 RID: 3680
			CondSection3,
			// Token: 0x04000E61 RID: 3681
			Literal,
			// Token: 0x04000E62 RID: 3682
			SystemId,
			// Token: 0x04000E63 RID: 3683
			PublicId1,
			// Token: 0x04000E64 RID: 3684
			PublicId2,
			// Token: 0x04000E65 RID: 3685
			ClosingTag,
			// Token: 0x04000E66 RID: 3686
			ParamEntitySpace,
			// Token: 0x04000E67 RID: 3687
			None
		}

		// Token: 0x02000277 RID: 631
		private enum LiteralType
		{
			// Token: 0x04000E69 RID: 3689
			AttributeValue,
			// Token: 0x04000E6A RID: 3690
			EntityReplText,
			// Token: 0x04000E6B RID: 3691
			SystemOrPublicID
		}

		// Token: 0x02000278 RID: 632
		private class UndeclaredNotation
		{
			// Token: 0x06001C80 RID: 7296 RVA: 0x000F85D8 File Offset: 0x000F71D8
			internal UndeclaredNotation(string name, int lineNo, int linePos)
			{
				this.name = name;
				this.lineNo = lineNo;
				this.linePos = linePos;
				this.next = null;
			}

			// Token: 0x04000E6C RID: 3692
			internal string name;

			// Token: 0x04000E6D RID: 3693
			internal int lineNo;

			// Token: 0x04000E6E RID: 3694
			internal int linePos;

			// Token: 0x04000E6F RID: 3695
			internal DtdParser.UndeclaredNotation next;
		}

		// Token: 0x02000279 RID: 633
		private class ParseElementOnlyContent_LocalFrame
		{
			// Token: 0x06001C81 RID: 7297 RVA: 0x000F85FC File Offset: 0x000F71FC
			public ParseElementOnlyContent_LocalFrame(int startParentEntityIdParam)
			{
				this.startParenEntityId = startParentEntityIdParam;
				this.parsingSchema = DtdParser.Token.None;
			}

			// Token: 0x04000E70 RID: 3696
			public int startParenEntityId;

			// Token: 0x04000E71 RID: 3697
			public DtdParser.Token parsingSchema;
		}
	}
}
