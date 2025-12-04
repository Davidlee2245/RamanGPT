using System;

namespace System.Xml.Schema
{
	// Token: 0x02000342 RID: 834
	internal sealed class SchemaNames
	{
		// Token: 0x060021DF RID: 8671 RVA: 0x0011E918 File Offset: 0x0011D518
		public SchemaNames(XmlNameTable nameTable)
		{
			this._nameTable = nameTable;
			this.NsDataType = nameTable.Add("urn:schemas-microsoft-com:datatypes");
			this.NsDataTypeAlias = nameTable.Add("uuid:C2F41010-65B3-11D1-A29F-00AA00C14882");
			this.NsDataTypeOld = nameTable.Add("urn:uuid:C2F41010-65B3-11D1-A29F-00AA00C14882/");
			this.NsXml = nameTable.Add("http://www.w3.org/XML/1998/namespace");
			this.NsXmlNs = nameTable.Add("http://www.w3.org/2000/xmlns/");
			this.NsXdr = nameTable.Add("urn:schemas-microsoft-com:xml-data");
			this.NsXdrAlias = nameTable.Add("uuid:BDC6E3F0-6DA3-11D1-A2A3-00AA00C14882");
			this.NsXs = nameTable.Add("http://www.w3.org/2001/XMLSchema");
			this.NsXsi = nameTable.Add("http://www.w3.org/2001/XMLSchema-instance");
			this.XsiType = nameTable.Add("type");
			this.XsiNil = nameTable.Add("nil");
			this.XsiSchemaLocation = nameTable.Add("schemaLocation");
			this.XsiNoNamespaceSchemaLocation = nameTable.Add("noNamespaceSchemaLocation");
			this.XsdSchema = nameTable.Add("schema");
			this.XdrSchema = nameTable.Add("Schema");
			this.QnPCData = new XmlQualifiedName(nameTable.Add("#PCDATA"));
			this.QnXml = new XmlQualifiedName(nameTable.Add("xml"));
			this.QnXmlNs = new XmlQualifiedName(nameTable.Add("xmlns"), this.NsXmlNs);
			this.QnDtDt = new XmlQualifiedName(nameTable.Add("dt"), this.NsDataType);
			this.QnXmlLang = new XmlQualifiedName(nameTable.Add("lang"), this.NsXml);
			this.QnName = new XmlQualifiedName(nameTable.Add("name"));
			this.QnType = new XmlQualifiedName(nameTable.Add("type"));
			this.QnMaxOccurs = new XmlQualifiedName(nameTable.Add("maxOccurs"));
			this.QnMinOccurs = new XmlQualifiedName(nameTable.Add("minOccurs"));
			this.QnInfinite = new XmlQualifiedName(nameTable.Add("*"));
			this.QnModel = new XmlQualifiedName(nameTable.Add("model"));
			this.QnOpen = new XmlQualifiedName(nameTable.Add("open"));
			this.QnClosed = new XmlQualifiedName(nameTable.Add("closed"));
			this.QnContent = new XmlQualifiedName(nameTable.Add("content"));
			this.QnMixed = new XmlQualifiedName(nameTable.Add("mixed"));
			this.QnEmpty = new XmlQualifiedName(nameTable.Add("empty"));
			this.QnEltOnly = new XmlQualifiedName(nameTable.Add("eltOnly"));
			this.QnTextOnly = new XmlQualifiedName(nameTable.Add("textOnly"));
			this.QnOrder = new XmlQualifiedName(nameTable.Add("order"));
			this.QnSeq = new XmlQualifiedName(nameTable.Add("seq"));
			this.QnOne = new XmlQualifiedName(nameTable.Add("one"));
			this.QnMany = new XmlQualifiedName(nameTable.Add("many"));
			this.QnRequired = new XmlQualifiedName(nameTable.Add("required"));
			this.QnYes = new XmlQualifiedName(nameTable.Add("yes"));
			this.QnNo = new XmlQualifiedName(nameTable.Add("no"));
			this.QnString = new XmlQualifiedName(nameTable.Add("string"));
			this.QnID = new XmlQualifiedName(nameTable.Add("id"));
			this.QnIDRef = new XmlQualifiedName(nameTable.Add("idref"));
			this.QnIDRefs = new XmlQualifiedName(nameTable.Add("idrefs"));
			this.QnEntity = new XmlQualifiedName(nameTable.Add("entity"));
			this.QnEntities = new XmlQualifiedName(nameTable.Add("entities"));
			this.QnNmToken = new XmlQualifiedName(nameTable.Add("nmtoken"));
			this.QnNmTokens = new XmlQualifiedName(nameTable.Add("nmtokens"));
			this.QnEnumeration = new XmlQualifiedName(nameTable.Add("enumeration"));
			this.QnDefault = new XmlQualifiedName(nameTable.Add("default"));
			this.QnTargetNamespace = new XmlQualifiedName(nameTable.Add("targetNamespace"));
			this.QnVersion = new XmlQualifiedName(nameTable.Add("version"));
			this.QnFinalDefault = new XmlQualifiedName(nameTable.Add("finalDefault"));
			this.QnBlockDefault = new XmlQualifiedName(nameTable.Add("blockDefault"));
			this.QnFixed = new XmlQualifiedName(nameTable.Add("fixed"));
			this.QnAbstract = new XmlQualifiedName(nameTable.Add("abstract"));
			this.QnBlock = new XmlQualifiedName(nameTable.Add("block"));
			this.QnSubstitutionGroup = new XmlQualifiedName(nameTable.Add("substitutionGroup"));
			this.QnFinal = new XmlQualifiedName(nameTable.Add("final"));
			this.QnNillable = new XmlQualifiedName(nameTable.Add("nillable"));
			this.QnRef = new XmlQualifiedName(nameTable.Add("ref"));
			this.QnBase = new XmlQualifiedName(nameTable.Add("base"));
			this.QnDerivedBy = new XmlQualifiedName(nameTable.Add("derivedBy"));
			this.QnNamespace = new XmlQualifiedName(nameTable.Add("namespace"));
			this.QnProcessContents = new XmlQualifiedName(nameTable.Add("processContents"));
			this.QnRefer = new XmlQualifiedName(nameTable.Add("refer"));
			this.QnPublic = new XmlQualifiedName(nameTable.Add("public"));
			this.QnSystem = new XmlQualifiedName(nameTable.Add("system"));
			this.QnSchemaLocation = new XmlQualifiedName(nameTable.Add("schemaLocation"));
			this.QnValue = new XmlQualifiedName(nameTable.Add("value"));
			this.QnUse = new XmlQualifiedName(nameTable.Add("use"));
			this.QnForm = new XmlQualifiedName(nameTable.Add("form"));
			this.QnAttributeFormDefault = new XmlQualifiedName(nameTable.Add("attributeFormDefault"));
			this.QnElementFormDefault = new XmlQualifiedName(nameTable.Add("elementFormDefault"));
			this.QnSource = new XmlQualifiedName(nameTable.Add("source"));
			this.QnMemberTypes = new XmlQualifiedName(nameTable.Add("memberTypes"));
			this.QnItemType = new XmlQualifiedName(nameTable.Add("itemType"));
			this.QnXPath = new XmlQualifiedName(nameTable.Add("xpath"));
			this.QnXdrSchema = new XmlQualifiedName(this.XdrSchema, this.NsXdr);
			this.QnXdrElementType = new XmlQualifiedName(nameTable.Add("ElementType"), this.NsXdr);
			this.QnXdrElement = new XmlQualifiedName(nameTable.Add("element"), this.NsXdr);
			this.QnXdrGroup = new XmlQualifiedName(nameTable.Add("group"), this.NsXdr);
			this.QnXdrAttributeType = new XmlQualifiedName(nameTable.Add("AttributeType"), this.NsXdr);
			this.QnXdrAttribute = new XmlQualifiedName(nameTable.Add("attribute"), this.NsXdr);
			this.QnXdrDataType = new XmlQualifiedName(nameTable.Add("datatype"), this.NsXdr);
			this.QnXdrDescription = new XmlQualifiedName(nameTable.Add("description"), this.NsXdr);
			this.QnXdrExtends = new XmlQualifiedName(nameTable.Add("extends"), this.NsXdr);
			this.QnXdrAliasSchema = new XmlQualifiedName(nameTable.Add("Schema"), this.NsDataTypeAlias);
			this.QnDtType = new XmlQualifiedName(nameTable.Add("type"), this.NsDataType);
			this.QnDtValues = new XmlQualifiedName(nameTable.Add("values"), this.NsDataType);
			this.QnDtMaxLength = new XmlQualifiedName(nameTable.Add("maxLength"), this.NsDataType);
			this.QnDtMinLength = new XmlQualifiedName(nameTable.Add("minLength"), this.NsDataType);
			this.QnDtMax = new XmlQualifiedName(nameTable.Add("max"), this.NsDataType);
			this.QnDtMin = new XmlQualifiedName(nameTable.Add("min"), this.NsDataType);
			this.QnDtMinExclusive = new XmlQualifiedName(nameTable.Add("minExclusive"), this.NsDataType);
			this.QnDtMaxExclusive = new XmlQualifiedName(nameTable.Add("maxExclusive"), this.NsDataType);
			this.QnXsdSchema = new XmlQualifiedName(this.XsdSchema, this.NsXs);
			this.QnXsdAnnotation = new XmlQualifiedName(nameTable.Add("annotation"), this.NsXs);
			this.QnXsdInclude = new XmlQualifiedName(nameTable.Add("include"), this.NsXs);
			this.QnXsdImport = new XmlQualifiedName(nameTable.Add("import"), this.NsXs);
			this.QnXsdElement = new XmlQualifiedName(nameTable.Add("element"), this.NsXs);
			this.QnXsdAttribute = new XmlQualifiedName(nameTable.Add("attribute"), this.NsXs);
			this.QnXsdAttributeGroup = new XmlQualifiedName(nameTable.Add("attributeGroup"), this.NsXs);
			this.QnXsdAnyAttribute = new XmlQualifiedName(nameTable.Add("anyAttribute"), this.NsXs);
			this.QnXsdGroup = new XmlQualifiedName(nameTable.Add("group"), this.NsXs);
			this.QnXsdAll = new XmlQualifiedName(nameTable.Add("all"), this.NsXs);
			this.QnXsdChoice = new XmlQualifiedName(nameTable.Add("choice"), this.NsXs);
			this.QnXsdSequence = new XmlQualifiedName(nameTable.Add("sequence"), this.NsXs);
			this.QnXsdAny = new XmlQualifiedName(nameTable.Add("any"), this.NsXs);
			this.QnXsdNotation = new XmlQualifiedName(nameTable.Add("notation"), this.NsXs);
			this.QnXsdSimpleType = new XmlQualifiedName(nameTable.Add("simpleType"), this.NsXs);
			this.QnXsdComplexType = new XmlQualifiedName(nameTable.Add("complexType"), this.NsXs);
			this.QnXsdUnique = new XmlQualifiedName(nameTable.Add("unique"), this.NsXs);
			this.QnXsdKey = new XmlQualifiedName(nameTable.Add("key"), this.NsXs);
			this.QnXsdKeyRef = new XmlQualifiedName(nameTable.Add("keyref"), this.NsXs);
			this.QnXsdSelector = new XmlQualifiedName(nameTable.Add("selector"), this.NsXs);
			this.QnXsdField = new XmlQualifiedName(nameTable.Add("field"), this.NsXs);
			this.QnXsdMinExclusive = new XmlQualifiedName(nameTable.Add("minExclusive"), this.NsXs);
			this.QnXsdMinInclusive = new XmlQualifiedName(nameTable.Add("minInclusive"), this.NsXs);
			this.QnXsdMaxInclusive = new XmlQualifiedName(nameTable.Add("maxInclusive"), this.NsXs);
			this.QnXsdMaxExclusive = new XmlQualifiedName(nameTable.Add("maxExclusive"), this.NsXs);
			this.QnXsdTotalDigits = new XmlQualifiedName(nameTable.Add("totalDigits"), this.NsXs);
			this.QnXsdFractionDigits = new XmlQualifiedName(nameTable.Add("fractionDigits"), this.NsXs);
			this.QnXsdLength = new XmlQualifiedName(nameTable.Add("length"), this.NsXs);
			this.QnXsdMinLength = new XmlQualifiedName(nameTable.Add("minLength"), this.NsXs);
			this.QnXsdMaxLength = new XmlQualifiedName(nameTable.Add("maxLength"), this.NsXs);
			this.QnXsdEnumeration = new XmlQualifiedName(nameTable.Add("enumeration"), this.NsXs);
			this.QnXsdPattern = new XmlQualifiedName(nameTable.Add("pattern"), this.NsXs);
			this.QnXsdDocumentation = new XmlQualifiedName(nameTable.Add("documentation"), this.NsXs);
			this.QnXsdAppinfo = new XmlQualifiedName(nameTable.Add("appinfo"), this.NsXs);
			this.QnXsdComplexContent = new XmlQualifiedName(nameTable.Add("complexContent"), this.NsXs);
			this.QnXsdSimpleContent = new XmlQualifiedName(nameTable.Add("simpleContent"), this.NsXs);
			this.QnXsdRestriction = new XmlQualifiedName(nameTable.Add("restriction"), this.NsXs);
			this.QnXsdExtension = new XmlQualifiedName(nameTable.Add("extension"), this.NsXs);
			this.QnXsdUnion = new XmlQualifiedName(nameTable.Add("union"), this.NsXs);
			this.QnXsdList = new XmlQualifiedName(nameTable.Add("list"), this.NsXs);
			this.QnXsdWhiteSpace = new XmlQualifiedName(nameTable.Add("whiteSpace"), this.NsXs);
			this.QnXsdRedefine = new XmlQualifiedName(nameTable.Add("redefine"), this.NsXs);
			this.QnXsdAnyType = new XmlQualifiedName(nameTable.Add("anyType"), this.NsXs);
			this.CreateTokenToQNameTable();
		}

		// Token: 0x060021E0 RID: 8672 RVA: 0x0011F664 File Offset: 0x0011E264
		public void CreateTokenToQNameTable()
		{
			this.TokenToQName[1] = this.QnName;
			this.TokenToQName[2] = this.QnType;
			this.TokenToQName[3] = this.QnMaxOccurs;
			this.TokenToQName[4] = this.QnMinOccurs;
			this.TokenToQName[5] = this.QnInfinite;
			this.TokenToQName[6] = this.QnModel;
			this.TokenToQName[7] = this.QnOpen;
			this.TokenToQName[8] = this.QnClosed;
			this.TokenToQName[9] = this.QnContent;
			this.TokenToQName[10] = this.QnMixed;
			this.TokenToQName[11] = this.QnEmpty;
			this.TokenToQName[12] = this.QnEltOnly;
			this.TokenToQName[13] = this.QnTextOnly;
			this.TokenToQName[14] = this.QnOrder;
			this.TokenToQName[15] = this.QnSeq;
			this.TokenToQName[16] = this.QnOne;
			this.TokenToQName[17] = this.QnMany;
			this.TokenToQName[18] = this.QnRequired;
			this.TokenToQName[19] = this.QnYes;
			this.TokenToQName[20] = this.QnNo;
			this.TokenToQName[21] = this.QnString;
			this.TokenToQName[22] = this.QnID;
			this.TokenToQName[23] = this.QnIDRef;
			this.TokenToQName[24] = this.QnIDRefs;
			this.TokenToQName[25] = this.QnEntity;
			this.TokenToQName[26] = this.QnEntities;
			this.TokenToQName[27] = this.QnNmToken;
			this.TokenToQName[28] = this.QnNmTokens;
			this.TokenToQName[29] = this.QnEnumeration;
			this.TokenToQName[30] = this.QnDefault;
			this.TokenToQName[31] = this.QnXdrSchema;
			this.TokenToQName[32] = this.QnXdrElementType;
			this.TokenToQName[33] = this.QnXdrElement;
			this.TokenToQName[34] = this.QnXdrGroup;
			this.TokenToQName[35] = this.QnXdrAttributeType;
			this.TokenToQName[36] = this.QnXdrAttribute;
			this.TokenToQName[37] = this.QnXdrDataType;
			this.TokenToQName[38] = this.QnXdrDescription;
			this.TokenToQName[39] = this.QnXdrExtends;
			this.TokenToQName[40] = this.QnXdrAliasSchema;
			this.TokenToQName[41] = this.QnDtType;
			this.TokenToQName[42] = this.QnDtValues;
			this.TokenToQName[43] = this.QnDtMaxLength;
			this.TokenToQName[44] = this.QnDtMinLength;
			this.TokenToQName[45] = this.QnDtMax;
			this.TokenToQName[46] = this.QnDtMin;
			this.TokenToQName[47] = this.QnDtMinExclusive;
			this.TokenToQName[48] = this.QnDtMaxExclusive;
			this.TokenToQName[49] = this.QnTargetNamespace;
			this.TokenToQName[50] = this.QnVersion;
			this.TokenToQName[51] = this.QnFinalDefault;
			this.TokenToQName[52] = this.QnBlockDefault;
			this.TokenToQName[53] = this.QnFixed;
			this.TokenToQName[54] = this.QnAbstract;
			this.TokenToQName[55] = this.QnBlock;
			this.TokenToQName[56] = this.QnSubstitutionGroup;
			this.TokenToQName[57] = this.QnFinal;
			this.TokenToQName[58] = this.QnNillable;
			this.TokenToQName[59] = this.QnRef;
			this.TokenToQName[60] = this.QnBase;
			this.TokenToQName[61] = this.QnDerivedBy;
			this.TokenToQName[62] = this.QnNamespace;
			this.TokenToQName[63] = this.QnProcessContents;
			this.TokenToQName[64] = this.QnRefer;
			this.TokenToQName[65] = this.QnPublic;
			this.TokenToQName[66] = this.QnSystem;
			this.TokenToQName[67] = this.QnSchemaLocation;
			this.TokenToQName[68] = this.QnValue;
			this.TokenToQName[119] = this.QnItemType;
			this.TokenToQName[120] = this.QnMemberTypes;
			this.TokenToQName[121] = this.QnXPath;
			this.TokenToQName[74] = this.QnXsdSchema;
			this.TokenToQName[75] = this.QnXsdAnnotation;
			this.TokenToQName[76] = this.QnXsdInclude;
			this.TokenToQName[77] = this.QnXsdImport;
			this.TokenToQName[78] = this.QnXsdElement;
			this.TokenToQName[79] = this.QnXsdAttribute;
			this.TokenToQName[80] = this.QnXsdAttributeGroup;
			this.TokenToQName[81] = this.QnXsdAnyAttribute;
			this.TokenToQName[82] = this.QnXsdGroup;
			this.TokenToQName[83] = this.QnXsdAll;
			this.TokenToQName[84] = this.QnXsdChoice;
			this.TokenToQName[85] = this.QnXsdSequence;
			this.TokenToQName[86] = this.QnXsdAny;
			this.TokenToQName[87] = this.QnXsdNotation;
			this.TokenToQName[88] = this.QnXsdSimpleType;
			this.TokenToQName[89] = this.QnXsdComplexType;
			this.TokenToQName[90] = this.QnXsdUnique;
			this.TokenToQName[91] = this.QnXsdKey;
			this.TokenToQName[92] = this.QnXsdKeyRef;
			this.TokenToQName[93] = this.QnXsdSelector;
			this.TokenToQName[94] = this.QnXsdField;
			this.TokenToQName[95] = this.QnXsdMinExclusive;
			this.TokenToQName[96] = this.QnXsdMinInclusive;
			this.TokenToQName[97] = this.QnXsdMaxExclusive;
			this.TokenToQName[98] = this.QnXsdMaxInclusive;
			this.TokenToQName[99] = this.QnXsdTotalDigits;
			this.TokenToQName[100] = this.QnXsdFractionDigits;
			this.TokenToQName[101] = this.QnXsdLength;
			this.TokenToQName[102] = this.QnXsdMinLength;
			this.TokenToQName[103] = this.QnXsdMaxLength;
			this.TokenToQName[104] = this.QnXsdEnumeration;
			this.TokenToQName[105] = this.QnXsdPattern;
			this.TokenToQName[117] = this.QnXsdWhiteSpace;
			this.TokenToQName[106] = this.QnXsdDocumentation;
			this.TokenToQName[107] = this.QnXsdAppinfo;
			this.TokenToQName[108] = this.QnXsdComplexContent;
			this.TokenToQName[110] = this.QnXsdRestriction;
			this.TokenToQName[113] = this.QnXsdRestriction;
			this.TokenToQName[115] = this.QnXsdRestriction;
			this.TokenToQName[109] = this.QnXsdExtension;
			this.TokenToQName[112] = this.QnXsdExtension;
			this.TokenToQName[111] = this.QnXsdSimpleContent;
			this.TokenToQName[116] = this.QnXsdUnion;
			this.TokenToQName[114] = this.QnXsdList;
			this.TokenToQName[118] = this.QnXsdRedefine;
			this.TokenToQName[69] = this.QnSource;
			this.TokenToQName[72] = this.QnUse;
			this.TokenToQName[73] = this.QnForm;
			this.TokenToQName[71] = this.QnElementFormDefault;
			this.TokenToQName[70] = this.QnAttributeFormDefault;
			this.TokenToQName[122] = this.QnXmlLang;
			this.TokenToQName[0] = XmlQualifiedName.Empty;
		}

		// Token: 0x060021E1 RID: 8673 RVA: 0x0011FD9C File Offset: 0x0011E99C
		public SchemaType SchemaTypeFromRoot(string localName, string ns)
		{
			if (this.IsXSDRoot(localName, ns))
			{
				return SchemaType.XSD;
			}
			if (this.IsXDRRoot(localName, XmlSchemaDatatype.XdrCanonizeUri(ns, this._nameTable, this)))
			{
				return SchemaType.XDR;
			}
			return SchemaType.None;
		}

		// Token: 0x060021E2 RID: 8674 RVA: 0x0011FDC3 File Offset: 0x0011E9C3
		public bool IsXSDRoot(string localName, string ns)
		{
			return Ref.Equal(ns, this.NsXs) && Ref.Equal(localName, this.XsdSchema);
		}

		// Token: 0x060021E3 RID: 8675 RVA: 0x0011FDE1 File Offset: 0x0011E9E1
		public bool IsXDRRoot(string localName, string ns)
		{
			return Ref.Equal(ns, this.NsXdr) && Ref.Equal(localName, this.XdrSchema);
		}

		// Token: 0x040011A6 RID: 4518
		private readonly XmlNameTable _nameTable;

		// Token: 0x040011A7 RID: 4519
		public string NsDataType;

		// Token: 0x040011A8 RID: 4520
		public string NsDataTypeAlias;

		// Token: 0x040011A9 RID: 4521
		public string NsDataTypeOld;

		// Token: 0x040011AA RID: 4522
		public string NsXml;

		// Token: 0x040011AB RID: 4523
		public string NsXmlNs;

		// Token: 0x040011AC RID: 4524
		public string NsXdr;

		// Token: 0x040011AD RID: 4525
		public string NsXdrAlias;

		// Token: 0x040011AE RID: 4526
		public string NsXs;

		// Token: 0x040011AF RID: 4527
		public string NsXsi;

		// Token: 0x040011B0 RID: 4528
		public string XsiType;

		// Token: 0x040011B1 RID: 4529
		public string XsiNil;

		// Token: 0x040011B2 RID: 4530
		public string XsiSchemaLocation;

		// Token: 0x040011B3 RID: 4531
		public string XsiNoNamespaceSchemaLocation;

		// Token: 0x040011B4 RID: 4532
		public string XsdSchema;

		// Token: 0x040011B5 RID: 4533
		public string XdrSchema;

		// Token: 0x040011B6 RID: 4534
		public XmlQualifiedName QnPCData;

		// Token: 0x040011B7 RID: 4535
		public XmlQualifiedName QnXml;

		// Token: 0x040011B8 RID: 4536
		public XmlQualifiedName QnXmlNs;

		// Token: 0x040011B9 RID: 4537
		public XmlQualifiedName QnDtDt;

		// Token: 0x040011BA RID: 4538
		public XmlQualifiedName QnXmlLang;

		// Token: 0x040011BB RID: 4539
		public XmlQualifiedName QnName;

		// Token: 0x040011BC RID: 4540
		public XmlQualifiedName QnType;

		// Token: 0x040011BD RID: 4541
		public XmlQualifiedName QnMaxOccurs;

		// Token: 0x040011BE RID: 4542
		public XmlQualifiedName QnMinOccurs;

		// Token: 0x040011BF RID: 4543
		public XmlQualifiedName QnInfinite;

		// Token: 0x040011C0 RID: 4544
		public XmlQualifiedName QnModel;

		// Token: 0x040011C1 RID: 4545
		public XmlQualifiedName QnOpen;

		// Token: 0x040011C2 RID: 4546
		public XmlQualifiedName QnClosed;

		// Token: 0x040011C3 RID: 4547
		public XmlQualifiedName QnContent;

		// Token: 0x040011C4 RID: 4548
		public XmlQualifiedName QnMixed;

		// Token: 0x040011C5 RID: 4549
		public XmlQualifiedName QnEmpty;

		// Token: 0x040011C6 RID: 4550
		public XmlQualifiedName QnEltOnly;

		// Token: 0x040011C7 RID: 4551
		public XmlQualifiedName QnTextOnly;

		// Token: 0x040011C8 RID: 4552
		public XmlQualifiedName QnOrder;

		// Token: 0x040011C9 RID: 4553
		public XmlQualifiedName QnSeq;

		// Token: 0x040011CA RID: 4554
		public XmlQualifiedName QnOne;

		// Token: 0x040011CB RID: 4555
		public XmlQualifiedName QnMany;

		// Token: 0x040011CC RID: 4556
		public XmlQualifiedName QnRequired;

		// Token: 0x040011CD RID: 4557
		public XmlQualifiedName QnYes;

		// Token: 0x040011CE RID: 4558
		public XmlQualifiedName QnNo;

		// Token: 0x040011CF RID: 4559
		public XmlQualifiedName QnString;

		// Token: 0x040011D0 RID: 4560
		public XmlQualifiedName QnID;

		// Token: 0x040011D1 RID: 4561
		public XmlQualifiedName QnIDRef;

		// Token: 0x040011D2 RID: 4562
		public XmlQualifiedName QnIDRefs;

		// Token: 0x040011D3 RID: 4563
		public XmlQualifiedName QnEntity;

		// Token: 0x040011D4 RID: 4564
		public XmlQualifiedName QnEntities;

		// Token: 0x040011D5 RID: 4565
		public XmlQualifiedName QnNmToken;

		// Token: 0x040011D6 RID: 4566
		public XmlQualifiedName QnNmTokens;

		// Token: 0x040011D7 RID: 4567
		public XmlQualifiedName QnEnumeration;

		// Token: 0x040011D8 RID: 4568
		public XmlQualifiedName QnDefault;

		// Token: 0x040011D9 RID: 4569
		public XmlQualifiedName QnXdrSchema;

		// Token: 0x040011DA RID: 4570
		public XmlQualifiedName QnXdrElementType;

		// Token: 0x040011DB RID: 4571
		public XmlQualifiedName QnXdrElement;

		// Token: 0x040011DC RID: 4572
		public XmlQualifiedName QnXdrGroup;

		// Token: 0x040011DD RID: 4573
		public XmlQualifiedName QnXdrAttributeType;

		// Token: 0x040011DE RID: 4574
		public XmlQualifiedName QnXdrAttribute;

		// Token: 0x040011DF RID: 4575
		public XmlQualifiedName QnXdrDataType;

		// Token: 0x040011E0 RID: 4576
		public XmlQualifiedName QnXdrDescription;

		// Token: 0x040011E1 RID: 4577
		public XmlQualifiedName QnXdrExtends;

		// Token: 0x040011E2 RID: 4578
		public XmlQualifiedName QnXdrAliasSchema;

		// Token: 0x040011E3 RID: 4579
		public XmlQualifiedName QnDtType;

		// Token: 0x040011E4 RID: 4580
		public XmlQualifiedName QnDtValues;

		// Token: 0x040011E5 RID: 4581
		public XmlQualifiedName QnDtMaxLength;

		// Token: 0x040011E6 RID: 4582
		public XmlQualifiedName QnDtMinLength;

		// Token: 0x040011E7 RID: 4583
		public XmlQualifiedName QnDtMax;

		// Token: 0x040011E8 RID: 4584
		public XmlQualifiedName QnDtMin;

		// Token: 0x040011E9 RID: 4585
		public XmlQualifiedName QnDtMinExclusive;

		// Token: 0x040011EA RID: 4586
		public XmlQualifiedName QnDtMaxExclusive;

		// Token: 0x040011EB RID: 4587
		public XmlQualifiedName QnTargetNamespace;

		// Token: 0x040011EC RID: 4588
		public XmlQualifiedName QnVersion;

		// Token: 0x040011ED RID: 4589
		public XmlQualifiedName QnFinalDefault;

		// Token: 0x040011EE RID: 4590
		public XmlQualifiedName QnBlockDefault;

		// Token: 0x040011EF RID: 4591
		public XmlQualifiedName QnFixed;

		// Token: 0x040011F0 RID: 4592
		public XmlQualifiedName QnAbstract;

		// Token: 0x040011F1 RID: 4593
		public XmlQualifiedName QnBlock;

		// Token: 0x040011F2 RID: 4594
		public XmlQualifiedName QnSubstitutionGroup;

		// Token: 0x040011F3 RID: 4595
		public XmlQualifiedName QnFinal;

		// Token: 0x040011F4 RID: 4596
		public XmlQualifiedName QnNillable;

		// Token: 0x040011F5 RID: 4597
		public XmlQualifiedName QnRef;

		// Token: 0x040011F6 RID: 4598
		public XmlQualifiedName QnBase;

		// Token: 0x040011F7 RID: 4599
		public XmlQualifiedName QnDerivedBy;

		// Token: 0x040011F8 RID: 4600
		public XmlQualifiedName QnNamespace;

		// Token: 0x040011F9 RID: 4601
		public XmlQualifiedName QnProcessContents;

		// Token: 0x040011FA RID: 4602
		public XmlQualifiedName QnRefer;

		// Token: 0x040011FB RID: 4603
		public XmlQualifiedName QnPublic;

		// Token: 0x040011FC RID: 4604
		public XmlQualifiedName QnSystem;

		// Token: 0x040011FD RID: 4605
		public XmlQualifiedName QnSchemaLocation;

		// Token: 0x040011FE RID: 4606
		public XmlQualifiedName QnValue;

		// Token: 0x040011FF RID: 4607
		public XmlQualifiedName QnUse;

		// Token: 0x04001200 RID: 4608
		public XmlQualifiedName QnForm;

		// Token: 0x04001201 RID: 4609
		public XmlQualifiedName QnElementFormDefault;

		// Token: 0x04001202 RID: 4610
		public XmlQualifiedName QnAttributeFormDefault;

		// Token: 0x04001203 RID: 4611
		public XmlQualifiedName QnItemType;

		// Token: 0x04001204 RID: 4612
		public XmlQualifiedName QnMemberTypes;

		// Token: 0x04001205 RID: 4613
		public XmlQualifiedName QnXPath;

		// Token: 0x04001206 RID: 4614
		public XmlQualifiedName QnXsdSchema;

		// Token: 0x04001207 RID: 4615
		public XmlQualifiedName QnXsdAnnotation;

		// Token: 0x04001208 RID: 4616
		public XmlQualifiedName QnXsdInclude;

		// Token: 0x04001209 RID: 4617
		public XmlQualifiedName QnXsdImport;

		// Token: 0x0400120A RID: 4618
		public XmlQualifiedName QnXsdElement;

		// Token: 0x0400120B RID: 4619
		public XmlQualifiedName QnXsdAttribute;

		// Token: 0x0400120C RID: 4620
		public XmlQualifiedName QnXsdAttributeGroup;

		// Token: 0x0400120D RID: 4621
		public XmlQualifiedName QnXsdAnyAttribute;

		// Token: 0x0400120E RID: 4622
		public XmlQualifiedName QnXsdGroup;

		// Token: 0x0400120F RID: 4623
		public XmlQualifiedName QnXsdAll;

		// Token: 0x04001210 RID: 4624
		public XmlQualifiedName QnXsdChoice;

		// Token: 0x04001211 RID: 4625
		public XmlQualifiedName QnXsdSequence;

		// Token: 0x04001212 RID: 4626
		public XmlQualifiedName QnXsdAny;

		// Token: 0x04001213 RID: 4627
		public XmlQualifiedName QnXsdNotation;

		// Token: 0x04001214 RID: 4628
		public XmlQualifiedName QnXsdSimpleType;

		// Token: 0x04001215 RID: 4629
		public XmlQualifiedName QnXsdComplexType;

		// Token: 0x04001216 RID: 4630
		public XmlQualifiedName QnXsdUnique;

		// Token: 0x04001217 RID: 4631
		public XmlQualifiedName QnXsdKey;

		// Token: 0x04001218 RID: 4632
		public XmlQualifiedName QnXsdKeyRef;

		// Token: 0x04001219 RID: 4633
		public XmlQualifiedName QnXsdSelector;

		// Token: 0x0400121A RID: 4634
		public XmlQualifiedName QnXsdField;

		// Token: 0x0400121B RID: 4635
		public XmlQualifiedName QnXsdMinExclusive;

		// Token: 0x0400121C RID: 4636
		public XmlQualifiedName QnXsdMinInclusive;

		// Token: 0x0400121D RID: 4637
		public XmlQualifiedName QnXsdMaxInclusive;

		// Token: 0x0400121E RID: 4638
		public XmlQualifiedName QnXsdMaxExclusive;

		// Token: 0x0400121F RID: 4639
		public XmlQualifiedName QnXsdTotalDigits;

		// Token: 0x04001220 RID: 4640
		public XmlQualifiedName QnXsdFractionDigits;

		// Token: 0x04001221 RID: 4641
		public XmlQualifiedName QnXsdLength;

		// Token: 0x04001222 RID: 4642
		public XmlQualifiedName QnXsdMinLength;

		// Token: 0x04001223 RID: 4643
		public XmlQualifiedName QnXsdMaxLength;

		// Token: 0x04001224 RID: 4644
		public XmlQualifiedName QnXsdEnumeration;

		// Token: 0x04001225 RID: 4645
		public XmlQualifiedName QnXsdPattern;

		// Token: 0x04001226 RID: 4646
		public XmlQualifiedName QnXsdDocumentation;

		// Token: 0x04001227 RID: 4647
		public XmlQualifiedName QnXsdAppinfo;

		// Token: 0x04001228 RID: 4648
		public XmlQualifiedName QnSource;

		// Token: 0x04001229 RID: 4649
		public XmlQualifiedName QnXsdComplexContent;

		// Token: 0x0400122A RID: 4650
		public XmlQualifiedName QnXsdSimpleContent;

		// Token: 0x0400122B RID: 4651
		public XmlQualifiedName QnXsdRestriction;

		// Token: 0x0400122C RID: 4652
		public XmlQualifiedName QnXsdExtension;

		// Token: 0x0400122D RID: 4653
		public XmlQualifiedName QnXsdUnion;

		// Token: 0x0400122E RID: 4654
		public XmlQualifiedName QnXsdList;

		// Token: 0x0400122F RID: 4655
		public XmlQualifiedName QnXsdWhiteSpace;

		// Token: 0x04001230 RID: 4656
		public XmlQualifiedName QnXsdRedefine;

		// Token: 0x04001231 RID: 4657
		public XmlQualifiedName QnXsdAnyType;

		// Token: 0x04001232 RID: 4658
		internal XmlQualifiedName[] TokenToQName = new XmlQualifiedName[123];

		// Token: 0x02000343 RID: 835
		public enum Token
		{
			// Token: 0x04001234 RID: 4660
			Empty,
			// Token: 0x04001235 RID: 4661
			SchemaName,
			// Token: 0x04001236 RID: 4662
			SchemaType,
			// Token: 0x04001237 RID: 4663
			SchemaMaxOccurs,
			// Token: 0x04001238 RID: 4664
			SchemaMinOccurs,
			// Token: 0x04001239 RID: 4665
			SchemaInfinite,
			// Token: 0x0400123A RID: 4666
			SchemaModel,
			// Token: 0x0400123B RID: 4667
			SchemaOpen,
			// Token: 0x0400123C RID: 4668
			SchemaClosed,
			// Token: 0x0400123D RID: 4669
			SchemaContent,
			// Token: 0x0400123E RID: 4670
			SchemaMixed,
			// Token: 0x0400123F RID: 4671
			SchemaEmpty,
			// Token: 0x04001240 RID: 4672
			SchemaElementOnly,
			// Token: 0x04001241 RID: 4673
			SchemaTextOnly,
			// Token: 0x04001242 RID: 4674
			SchemaOrder,
			// Token: 0x04001243 RID: 4675
			SchemaSeq,
			// Token: 0x04001244 RID: 4676
			SchemaOne,
			// Token: 0x04001245 RID: 4677
			SchemaMany,
			// Token: 0x04001246 RID: 4678
			SchemaRequired,
			// Token: 0x04001247 RID: 4679
			SchemaYes,
			// Token: 0x04001248 RID: 4680
			SchemaNo,
			// Token: 0x04001249 RID: 4681
			SchemaString,
			// Token: 0x0400124A RID: 4682
			SchemaId,
			// Token: 0x0400124B RID: 4683
			SchemaIdref,
			// Token: 0x0400124C RID: 4684
			SchemaIdrefs,
			// Token: 0x0400124D RID: 4685
			SchemaEntity,
			// Token: 0x0400124E RID: 4686
			SchemaEntities,
			// Token: 0x0400124F RID: 4687
			SchemaNmtoken,
			// Token: 0x04001250 RID: 4688
			SchemaNmtokens,
			// Token: 0x04001251 RID: 4689
			SchemaEnumeration,
			// Token: 0x04001252 RID: 4690
			SchemaDefault,
			// Token: 0x04001253 RID: 4691
			XdrRoot,
			// Token: 0x04001254 RID: 4692
			XdrElementType,
			// Token: 0x04001255 RID: 4693
			XdrElement,
			// Token: 0x04001256 RID: 4694
			XdrGroup,
			// Token: 0x04001257 RID: 4695
			XdrAttributeType,
			// Token: 0x04001258 RID: 4696
			XdrAttribute,
			// Token: 0x04001259 RID: 4697
			XdrDatatype,
			// Token: 0x0400125A RID: 4698
			XdrDescription,
			// Token: 0x0400125B RID: 4699
			XdrExtends,
			// Token: 0x0400125C RID: 4700
			SchemaXdrRootAlias,
			// Token: 0x0400125D RID: 4701
			SchemaDtType,
			// Token: 0x0400125E RID: 4702
			SchemaDtValues,
			// Token: 0x0400125F RID: 4703
			SchemaDtMaxLength,
			// Token: 0x04001260 RID: 4704
			SchemaDtMinLength,
			// Token: 0x04001261 RID: 4705
			SchemaDtMax,
			// Token: 0x04001262 RID: 4706
			SchemaDtMin,
			// Token: 0x04001263 RID: 4707
			SchemaDtMinExclusive,
			// Token: 0x04001264 RID: 4708
			SchemaDtMaxExclusive,
			// Token: 0x04001265 RID: 4709
			SchemaTargetNamespace,
			// Token: 0x04001266 RID: 4710
			SchemaVersion,
			// Token: 0x04001267 RID: 4711
			SchemaFinalDefault,
			// Token: 0x04001268 RID: 4712
			SchemaBlockDefault,
			// Token: 0x04001269 RID: 4713
			SchemaFixed,
			// Token: 0x0400126A RID: 4714
			SchemaAbstract,
			// Token: 0x0400126B RID: 4715
			SchemaBlock,
			// Token: 0x0400126C RID: 4716
			SchemaSubstitutionGroup,
			// Token: 0x0400126D RID: 4717
			SchemaFinal,
			// Token: 0x0400126E RID: 4718
			SchemaNillable,
			// Token: 0x0400126F RID: 4719
			SchemaRef,
			// Token: 0x04001270 RID: 4720
			SchemaBase,
			// Token: 0x04001271 RID: 4721
			SchemaDerivedBy,
			// Token: 0x04001272 RID: 4722
			SchemaNamespace,
			// Token: 0x04001273 RID: 4723
			SchemaProcessContents,
			// Token: 0x04001274 RID: 4724
			SchemaRefer,
			// Token: 0x04001275 RID: 4725
			SchemaPublic,
			// Token: 0x04001276 RID: 4726
			SchemaSystem,
			// Token: 0x04001277 RID: 4727
			SchemaSchemaLocation,
			// Token: 0x04001278 RID: 4728
			SchemaValue,
			// Token: 0x04001279 RID: 4729
			SchemaSource,
			// Token: 0x0400127A RID: 4730
			SchemaAttributeFormDefault,
			// Token: 0x0400127B RID: 4731
			SchemaElementFormDefault,
			// Token: 0x0400127C RID: 4732
			SchemaUse,
			// Token: 0x0400127D RID: 4733
			SchemaForm,
			// Token: 0x0400127E RID: 4734
			XsdSchema,
			// Token: 0x0400127F RID: 4735
			XsdAnnotation,
			// Token: 0x04001280 RID: 4736
			XsdInclude,
			// Token: 0x04001281 RID: 4737
			XsdImport,
			// Token: 0x04001282 RID: 4738
			XsdElement,
			// Token: 0x04001283 RID: 4739
			XsdAttribute,
			// Token: 0x04001284 RID: 4740
			xsdAttributeGroup,
			// Token: 0x04001285 RID: 4741
			XsdAnyAttribute,
			// Token: 0x04001286 RID: 4742
			XsdGroup,
			// Token: 0x04001287 RID: 4743
			XsdAll,
			// Token: 0x04001288 RID: 4744
			XsdChoice,
			// Token: 0x04001289 RID: 4745
			XsdSequence,
			// Token: 0x0400128A RID: 4746
			XsdAny,
			// Token: 0x0400128B RID: 4747
			XsdNotation,
			// Token: 0x0400128C RID: 4748
			XsdSimpleType,
			// Token: 0x0400128D RID: 4749
			XsdComplexType,
			// Token: 0x0400128E RID: 4750
			XsdUnique,
			// Token: 0x0400128F RID: 4751
			XsdKey,
			// Token: 0x04001290 RID: 4752
			XsdKeyref,
			// Token: 0x04001291 RID: 4753
			XsdSelector,
			// Token: 0x04001292 RID: 4754
			XsdField,
			// Token: 0x04001293 RID: 4755
			XsdMinExclusive,
			// Token: 0x04001294 RID: 4756
			XsdMinInclusive,
			// Token: 0x04001295 RID: 4757
			XsdMaxExclusive,
			// Token: 0x04001296 RID: 4758
			XsdMaxInclusive,
			// Token: 0x04001297 RID: 4759
			XsdTotalDigits,
			// Token: 0x04001298 RID: 4760
			XsdFractionDigits,
			// Token: 0x04001299 RID: 4761
			XsdLength,
			// Token: 0x0400129A RID: 4762
			XsdMinLength,
			// Token: 0x0400129B RID: 4763
			XsdMaxLength,
			// Token: 0x0400129C RID: 4764
			XsdEnumeration,
			// Token: 0x0400129D RID: 4765
			XsdPattern,
			// Token: 0x0400129E RID: 4766
			XsdDocumentation,
			// Token: 0x0400129F RID: 4767
			XsdAppInfo,
			// Token: 0x040012A0 RID: 4768
			XsdComplexContent,
			// Token: 0x040012A1 RID: 4769
			XsdComplexContentExtension,
			// Token: 0x040012A2 RID: 4770
			XsdComplexContentRestriction,
			// Token: 0x040012A3 RID: 4771
			XsdSimpleContent,
			// Token: 0x040012A4 RID: 4772
			XsdSimpleContentExtension,
			// Token: 0x040012A5 RID: 4773
			XsdSimpleContentRestriction,
			// Token: 0x040012A6 RID: 4774
			XsdSimpleTypeList,
			// Token: 0x040012A7 RID: 4775
			XsdSimpleTypeRestriction,
			// Token: 0x040012A8 RID: 4776
			XsdSimpleTypeUnion,
			// Token: 0x040012A9 RID: 4777
			XsdWhitespace,
			// Token: 0x040012AA RID: 4778
			XsdRedefine,
			// Token: 0x040012AB RID: 4779
			SchemaItemType,
			// Token: 0x040012AC RID: 4780
			SchemaMemberTypes,
			// Token: 0x040012AD RID: 4781
			SchemaXPath,
			// Token: 0x040012AE RID: 4782
			XmlLang
		}
	}
}
