using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x020002DD RID: 733
	internal abstract class DatatypeImplementation : XmlSchemaDatatype
	{
		// Token: 0x06001E5D RID: 7773 RVA: 0x0010B294 File Offset: 0x00109E94
		static DatatypeImplementation()
		{
			DatatypeImplementation[] array = new DatatypeImplementation[13];
			array[0] = DatatypeImplementation.s_string;
			array[1] = DatatypeImplementation.s_ID;
			array[2] = DatatypeImplementation.s_IDREF;
			array[3] = DatatypeImplementation.s_IDREFS;
			array[4] = DatatypeImplementation.s_ENTITY;
			array[5] = DatatypeImplementation.s_ENTITIES;
			array[6] = DatatypeImplementation.s_NMTOKEN;
			array[7] = DatatypeImplementation.s_NMTOKENS;
			array[8] = DatatypeImplementation.s_NOTATION;
			array[9] = DatatypeImplementation.s_ENUMERATION;
			array[10] = DatatypeImplementation.s_QNameXdr;
			array[11] = DatatypeImplementation.s_NCName;
			DatatypeImplementation.s_tokenizedTypes = array;
			DatatypeImplementation[] array2 = new DatatypeImplementation[13];
			array2[0] = DatatypeImplementation.s_string;
			array2[1] = DatatypeImplementation.s_ID;
			array2[2] = DatatypeImplementation.s_IDREF;
			array2[3] = DatatypeImplementation.s_IDREFS;
			array2[4] = DatatypeImplementation.s_ENTITY;
			array2[5] = DatatypeImplementation.s_ENTITIES;
			array2[6] = DatatypeImplementation.s_NMTOKEN;
			array2[7] = DatatypeImplementation.s_NMTOKENS;
			array2[8] = DatatypeImplementation.s_NOTATION;
			array2[9] = DatatypeImplementation.s_ENUMERATION;
			array2[10] = DatatypeImplementation.s_QName;
			array2[11] = DatatypeImplementation.s_NCName;
			DatatypeImplementation.s_tokenizedTypesXsd = array2;
			DatatypeImplementation.s_xdrTypes = new DatatypeImplementation.SchemaDatatypeMap[]
			{
				new DatatypeImplementation.SchemaDatatypeMap("bin.base64", DatatypeImplementation.s_base64Binary),
				new DatatypeImplementation.SchemaDatatypeMap("bin.hex", DatatypeImplementation.s_hexBinary),
				new DatatypeImplementation.SchemaDatatypeMap("boolean", DatatypeImplementation.s_boolean),
				new DatatypeImplementation.SchemaDatatypeMap("char", DatatypeImplementation.s_char),
				new DatatypeImplementation.SchemaDatatypeMap("date", DatatypeImplementation.s_date),
				new DatatypeImplementation.SchemaDatatypeMap("dateTime", DatatypeImplementation.s_dateTimeNoTz),
				new DatatypeImplementation.SchemaDatatypeMap("dateTime.tz", DatatypeImplementation.s_dateTimeTz),
				new DatatypeImplementation.SchemaDatatypeMap("decimal", DatatypeImplementation.s_decimal),
				new DatatypeImplementation.SchemaDatatypeMap("entities", DatatypeImplementation.s_ENTITIES),
				new DatatypeImplementation.SchemaDatatypeMap("entity", DatatypeImplementation.s_ENTITY),
				new DatatypeImplementation.SchemaDatatypeMap("enumeration", DatatypeImplementation.s_ENUMERATION),
				new DatatypeImplementation.SchemaDatatypeMap("fixed.14.4", DatatypeImplementation.s_fixed),
				new DatatypeImplementation.SchemaDatatypeMap("float", DatatypeImplementation.s_doubleXdr),
				new DatatypeImplementation.SchemaDatatypeMap("float.ieee.754.32", DatatypeImplementation.s_floatXdr),
				new DatatypeImplementation.SchemaDatatypeMap("float.ieee.754.64", DatatypeImplementation.s_doubleXdr),
				new DatatypeImplementation.SchemaDatatypeMap("i1", DatatypeImplementation.s_byte),
				new DatatypeImplementation.SchemaDatatypeMap("i2", DatatypeImplementation.s_short),
				new DatatypeImplementation.SchemaDatatypeMap("i4", DatatypeImplementation.s_int),
				new DatatypeImplementation.SchemaDatatypeMap("i8", DatatypeImplementation.s_long),
				new DatatypeImplementation.SchemaDatatypeMap("id", DatatypeImplementation.s_ID),
				new DatatypeImplementation.SchemaDatatypeMap("idref", DatatypeImplementation.s_IDREF),
				new DatatypeImplementation.SchemaDatatypeMap("idrefs", DatatypeImplementation.s_IDREFS),
				new DatatypeImplementation.SchemaDatatypeMap("int", DatatypeImplementation.s_int),
				new DatatypeImplementation.SchemaDatatypeMap("nmtoken", DatatypeImplementation.s_NMTOKEN),
				new DatatypeImplementation.SchemaDatatypeMap("nmtokens", DatatypeImplementation.s_NMTOKENS),
				new DatatypeImplementation.SchemaDatatypeMap("notation", DatatypeImplementation.s_NOTATION),
				new DatatypeImplementation.SchemaDatatypeMap("number", DatatypeImplementation.s_doubleXdr),
				new DatatypeImplementation.SchemaDatatypeMap("r4", DatatypeImplementation.s_floatXdr),
				new DatatypeImplementation.SchemaDatatypeMap("r8", DatatypeImplementation.s_doubleXdr),
				new DatatypeImplementation.SchemaDatatypeMap("string", DatatypeImplementation.s_string),
				new DatatypeImplementation.SchemaDatatypeMap("time", DatatypeImplementation.s_timeNoTz),
				new DatatypeImplementation.SchemaDatatypeMap("time.tz", DatatypeImplementation.s_timeTz),
				new DatatypeImplementation.SchemaDatatypeMap("ui1", DatatypeImplementation.s_unsignedByte),
				new DatatypeImplementation.SchemaDatatypeMap("ui2", DatatypeImplementation.s_unsignedShort),
				new DatatypeImplementation.SchemaDatatypeMap("ui4", DatatypeImplementation.s_unsignedInt),
				new DatatypeImplementation.SchemaDatatypeMap("ui8", DatatypeImplementation.s_unsignedLong),
				new DatatypeImplementation.SchemaDatatypeMap("uri", DatatypeImplementation.s_anyURI),
				new DatatypeImplementation.SchemaDatatypeMap("uuid", DatatypeImplementation.s_uuid)
			};
			DatatypeImplementation.s_xsdTypes = new DatatypeImplementation.SchemaDatatypeMap[]
			{
				new DatatypeImplementation.SchemaDatatypeMap("ENTITIES", DatatypeImplementation.s_ENTITIES, 11),
				new DatatypeImplementation.SchemaDatatypeMap("ENTITY", DatatypeImplementation.s_ENTITY, 11),
				new DatatypeImplementation.SchemaDatatypeMap("ID", DatatypeImplementation.s_ID, 5),
				new DatatypeImplementation.SchemaDatatypeMap("IDREF", DatatypeImplementation.s_IDREF, 5),
				new DatatypeImplementation.SchemaDatatypeMap("IDREFS", DatatypeImplementation.s_IDREFS, 11),
				new DatatypeImplementation.SchemaDatatypeMap("NCName", DatatypeImplementation.s_NCName, 9),
				new DatatypeImplementation.SchemaDatatypeMap("NMTOKEN", DatatypeImplementation.s_NMTOKEN, 40),
				new DatatypeImplementation.SchemaDatatypeMap("NMTOKENS", DatatypeImplementation.s_NMTOKENS, 11),
				new DatatypeImplementation.SchemaDatatypeMap("NOTATION", DatatypeImplementation.s_NOTATION, 11),
				new DatatypeImplementation.SchemaDatatypeMap("Name", DatatypeImplementation.s_name, 40),
				new DatatypeImplementation.SchemaDatatypeMap("QName", DatatypeImplementation.s_QName, 11),
				new DatatypeImplementation.SchemaDatatypeMap("anySimpleType", DatatypeImplementation.s_anySimpleType, -1),
				new DatatypeImplementation.SchemaDatatypeMap("anyURI", DatatypeImplementation.s_anyURI, 11),
				new DatatypeImplementation.SchemaDatatypeMap("base64Binary", DatatypeImplementation.s_base64Binary, 11),
				new DatatypeImplementation.SchemaDatatypeMap("boolean", DatatypeImplementation.s_boolean, 11),
				new DatatypeImplementation.SchemaDatatypeMap("byte", DatatypeImplementation.s_byte, 37),
				new DatatypeImplementation.SchemaDatatypeMap("date", DatatypeImplementation.s_date, 11),
				new DatatypeImplementation.SchemaDatatypeMap("dateTime", DatatypeImplementation.s_dateTime, 11),
				new DatatypeImplementation.SchemaDatatypeMap("decimal", DatatypeImplementation.s_decimal, 11),
				new DatatypeImplementation.SchemaDatatypeMap("double", DatatypeImplementation.s_double, 11),
				new DatatypeImplementation.SchemaDatatypeMap("duration", DatatypeImplementation.s_duration, 11),
				new DatatypeImplementation.SchemaDatatypeMap("float", DatatypeImplementation.s_float, 11),
				new DatatypeImplementation.SchemaDatatypeMap("gDay", DatatypeImplementation.s_day, 11),
				new DatatypeImplementation.SchemaDatatypeMap("gMonth", DatatypeImplementation.s_month, 11),
				new DatatypeImplementation.SchemaDatatypeMap("gMonthDay", DatatypeImplementation.s_monthDay, 11),
				new DatatypeImplementation.SchemaDatatypeMap("gYear", DatatypeImplementation.s_year, 11),
				new DatatypeImplementation.SchemaDatatypeMap("gYearMonth", DatatypeImplementation.s_yearMonth, 11),
				new DatatypeImplementation.SchemaDatatypeMap("hexBinary", DatatypeImplementation.s_hexBinary, 11),
				new DatatypeImplementation.SchemaDatatypeMap("int", DatatypeImplementation.s_int, 31),
				new DatatypeImplementation.SchemaDatatypeMap("integer", DatatypeImplementation.s_integer, 18),
				new DatatypeImplementation.SchemaDatatypeMap("language", DatatypeImplementation.s_language, 40),
				new DatatypeImplementation.SchemaDatatypeMap("long", DatatypeImplementation.s_long, 29),
				new DatatypeImplementation.SchemaDatatypeMap("negativeInteger", DatatypeImplementation.s_negativeInteger, 34),
				new DatatypeImplementation.SchemaDatatypeMap("nonNegativeInteger", DatatypeImplementation.s_nonNegativeInteger, 29),
				new DatatypeImplementation.SchemaDatatypeMap("nonPositiveInteger", DatatypeImplementation.s_nonPositiveInteger, 29),
				new DatatypeImplementation.SchemaDatatypeMap("normalizedString", DatatypeImplementation.s_normalizedString, 38),
				new DatatypeImplementation.SchemaDatatypeMap("positiveInteger", DatatypeImplementation.s_positiveInteger, 33),
				new DatatypeImplementation.SchemaDatatypeMap("short", DatatypeImplementation.s_short, 28),
				new DatatypeImplementation.SchemaDatatypeMap("string", DatatypeImplementation.s_string, 11),
				new DatatypeImplementation.SchemaDatatypeMap("time", DatatypeImplementation.s_time, 11),
				new DatatypeImplementation.SchemaDatatypeMap("token", DatatypeImplementation.s_token, 35),
				new DatatypeImplementation.SchemaDatatypeMap("unsignedByte", DatatypeImplementation.s_unsignedByte, 44),
				new DatatypeImplementation.SchemaDatatypeMap("unsignedInt", DatatypeImplementation.s_unsignedInt, 43),
				new DatatypeImplementation.SchemaDatatypeMap("unsignedLong", DatatypeImplementation.s_unsignedLong, 33),
				new DatatypeImplementation.SchemaDatatypeMap("unsignedShort", DatatypeImplementation.s_unsignedShort, 42)
			};
			DatatypeImplementation.CreateBuiltinTypes();
		}

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x06001E5E RID: 7774 RVA: 0x0010BD50 File Offset: 0x0010A950
		internal static XmlSchemaSimpleType AnySimpleType
		{
			get
			{
				return DatatypeImplementation.s__anySimpleType;
			}
		}

		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x06001E5F RID: 7775 RVA: 0x0010BD57 File Offset: 0x0010A957
		internal static XmlSchemaSimpleType AnyAtomicType
		{
			get
			{
				return DatatypeImplementation.s__anyAtomicType;
			}
		}

		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x06001E60 RID: 7776 RVA: 0x0010BD5E File Offset: 0x0010A95E
		internal static XmlSchemaSimpleType UntypedAtomicType
		{
			get
			{
				return DatatypeImplementation.s__untypedAtomicType;
			}
		}

		// Token: 0x06001E61 RID: 7777 RVA: 0x0010BD65 File Offset: 0x0010A965
		internal new static DatatypeImplementation FromXmlTokenizedType(XmlTokenizedType token)
		{
			return DatatypeImplementation.s_tokenizedTypes[(int)token];
		}

		// Token: 0x06001E62 RID: 7778 RVA: 0x0010BD6E File Offset: 0x0010A96E
		internal new static DatatypeImplementation FromXmlTokenizedTypeXsd(XmlTokenizedType token)
		{
			return DatatypeImplementation.s_tokenizedTypesXsd[(int)token];
		}

		// Token: 0x06001E63 RID: 7779 RVA: 0x0010BD78 File Offset: 0x0010A978
		internal new static DatatypeImplementation FromXdrName(string name)
		{
			int num = Array.BinarySearch(DatatypeImplementation.s_xdrTypes, name, null);
			if (num >= 0)
			{
				return (DatatypeImplementation)DatatypeImplementation.s_xdrTypes[num];
			}
			return null;
		}

		// Token: 0x06001E64 RID: 7780 RVA: 0x0010BDA4 File Offset: 0x0010A9A4
		private static DatatypeImplementation FromTypeName(string name)
		{
			int num = Array.BinarySearch(DatatypeImplementation.s_xsdTypes, name, null);
			if (num >= 0)
			{
				return (DatatypeImplementation)DatatypeImplementation.s_xsdTypes[num];
			}
			return null;
		}

		// Token: 0x06001E65 RID: 7781 RVA: 0x0010BDD0 File Offset: 0x0010A9D0
		internal static XmlSchemaSimpleType StartBuiltinType(XmlQualifiedName qname, XmlSchemaDatatype dataType)
		{
			XmlSchemaSimpleType xmlSchemaSimpleType = new XmlSchemaSimpleType();
			xmlSchemaSimpleType.SetQualifiedName(qname);
			xmlSchemaSimpleType.SetDatatype(dataType);
			xmlSchemaSimpleType.ElementDecl = new SchemaElementDecl(dataType);
			xmlSchemaSimpleType.ElementDecl.SchemaType = xmlSchemaSimpleType;
			return xmlSchemaSimpleType;
		}

		// Token: 0x06001E66 RID: 7782 RVA: 0x0010BE0C File Offset: 0x0010AA0C
		internal static void FinishBuiltinType(XmlSchemaSimpleType derivedType, XmlSchemaSimpleType baseType)
		{
			derivedType.SetBaseSchemaType(baseType);
			derivedType.SetDerivedBy(XmlSchemaDerivationMethod.Restriction);
			if (derivedType.Datatype.Variety == XmlSchemaDatatypeVariety.Atomic)
			{
				derivedType.Content = new XmlSchemaSimpleTypeRestriction
				{
					BaseTypeName = baseType.QualifiedName
				};
			}
			if (derivedType.Datatype.Variety == XmlSchemaDatatypeVariety.List)
			{
				XmlSchemaSimpleTypeList xmlSchemaSimpleTypeList = new XmlSchemaSimpleTypeList();
				derivedType.SetDerivedBy(XmlSchemaDerivationMethod.List);
				XmlTypeCode typeCode = derivedType.Datatype.TypeCode;
				if (typeCode != XmlTypeCode.NmToken)
				{
					if (typeCode != XmlTypeCode.Idref)
					{
						if (typeCode == XmlTypeCode.Entity)
						{
							xmlSchemaSimpleTypeList.ItemType = (xmlSchemaSimpleTypeList.BaseItemType = DatatypeImplementation.s_enumToTypeCode[39]);
						}
					}
					else
					{
						xmlSchemaSimpleTypeList.ItemType = (xmlSchemaSimpleTypeList.BaseItemType = DatatypeImplementation.s_enumToTypeCode[38]);
					}
				}
				else
				{
					xmlSchemaSimpleTypeList.ItemType = (xmlSchemaSimpleTypeList.BaseItemType = DatatypeImplementation.s_enumToTypeCode[34]);
				}
				derivedType.Content = xmlSchemaSimpleTypeList;
			}
		}

		// Token: 0x06001E67 RID: 7783 RVA: 0x0010BED8 File Offset: 0x0010AAD8
		internal static void CreateBuiltinTypes()
		{
			DatatypeImplementation.SchemaDatatypeMap schemaDatatypeMap = DatatypeImplementation.s_xsdTypes[11];
			XmlQualifiedName xmlQualifiedName = new XmlQualifiedName(schemaDatatypeMap.Name, "http://www.w3.org/2001/XMLSchema");
			DatatypeImplementation datatypeImplementation = DatatypeImplementation.FromTypeName(xmlQualifiedName.Name);
			DatatypeImplementation.s__anySimpleType = DatatypeImplementation.StartBuiltinType(xmlQualifiedName, datatypeImplementation);
			datatypeImplementation._parentSchemaType = DatatypeImplementation.s__anySimpleType;
			DatatypeImplementation.s_builtinTypes.Add(xmlQualifiedName, DatatypeImplementation.s__anySimpleType);
			for (int i = 0; i < DatatypeImplementation.s_xsdTypes.Length; i++)
			{
				if (i != 11)
				{
					schemaDatatypeMap = DatatypeImplementation.s_xsdTypes[i];
					xmlQualifiedName = new XmlQualifiedName(schemaDatatypeMap.Name, "http://www.w3.org/2001/XMLSchema");
					datatypeImplementation = DatatypeImplementation.FromTypeName(xmlQualifiedName.Name);
					XmlSchemaSimpleType xmlSchemaSimpleType = DatatypeImplementation.StartBuiltinType(xmlQualifiedName, datatypeImplementation);
					datatypeImplementation._parentSchemaType = xmlSchemaSimpleType;
					DatatypeImplementation.s_builtinTypes.Add(xmlQualifiedName, xmlSchemaSimpleType);
					if (datatypeImplementation._variety == XmlSchemaDatatypeVariety.Atomic)
					{
						DatatypeImplementation.s_enumToTypeCode[(int)datatypeImplementation.TypeCode] = xmlSchemaSimpleType;
					}
				}
			}
			for (int j = 0; j < DatatypeImplementation.s_xsdTypes.Length; j++)
			{
				if (j != 11)
				{
					schemaDatatypeMap = DatatypeImplementation.s_xsdTypes[j];
					XmlSchemaSimpleType derivedType = (XmlSchemaSimpleType)DatatypeImplementation.s_builtinTypes[new XmlQualifiedName(schemaDatatypeMap.Name, "http://www.w3.org/2001/XMLSchema")];
					if (schemaDatatypeMap.ParentIndex == 11)
					{
						DatatypeImplementation.FinishBuiltinType(derivedType, DatatypeImplementation.s__anySimpleType);
					}
					else
					{
						XmlSchemaSimpleType baseType = (XmlSchemaSimpleType)DatatypeImplementation.s_builtinTypes[new XmlQualifiedName(DatatypeImplementation.s_xsdTypes[schemaDatatypeMap.ParentIndex].Name, "http://www.w3.org/2001/XMLSchema")];
						DatatypeImplementation.FinishBuiltinType(derivedType, baseType);
					}
				}
			}
			xmlQualifiedName = new XmlQualifiedName("anyAtomicType", "http://www.w3.org/2003/11/xpath-datatypes");
			DatatypeImplementation.s__anyAtomicType = DatatypeImplementation.StartBuiltinType(xmlQualifiedName, DatatypeImplementation.s_anyAtomicType);
			DatatypeImplementation.s_anyAtomicType._parentSchemaType = DatatypeImplementation.s__anyAtomicType;
			DatatypeImplementation.FinishBuiltinType(DatatypeImplementation.s__anyAtomicType, DatatypeImplementation.s__anySimpleType);
			DatatypeImplementation.s_builtinTypes.Add(xmlQualifiedName, DatatypeImplementation.s__anyAtomicType);
			DatatypeImplementation.s_enumToTypeCode[10] = DatatypeImplementation.s__anyAtomicType;
			xmlQualifiedName = new XmlQualifiedName("untypedAtomic", "http://www.w3.org/2003/11/xpath-datatypes");
			DatatypeImplementation.s__untypedAtomicType = DatatypeImplementation.StartBuiltinType(xmlQualifiedName, DatatypeImplementation.s_untypedAtomicType);
			DatatypeImplementation.s_untypedAtomicType._parentSchemaType = DatatypeImplementation.s__untypedAtomicType;
			DatatypeImplementation.FinishBuiltinType(DatatypeImplementation.s__untypedAtomicType, DatatypeImplementation.s__anyAtomicType);
			DatatypeImplementation.s_builtinTypes.Add(xmlQualifiedName, DatatypeImplementation.s__untypedAtomicType);
			DatatypeImplementation.s_enumToTypeCode[11] = DatatypeImplementation.s__untypedAtomicType;
			xmlQualifiedName = new XmlQualifiedName("yearMonthDuration", "http://www.w3.org/2003/11/xpath-datatypes");
			DatatypeImplementation.s_yearMonthDurationType = DatatypeImplementation.StartBuiltinType(xmlQualifiedName, DatatypeImplementation.s_yearMonthDuration);
			DatatypeImplementation.s_yearMonthDuration._parentSchemaType = DatatypeImplementation.s_yearMonthDurationType;
			DatatypeImplementation.FinishBuiltinType(DatatypeImplementation.s_yearMonthDurationType, DatatypeImplementation.s_enumToTypeCode[17]);
			DatatypeImplementation.s_builtinTypes.Add(xmlQualifiedName, DatatypeImplementation.s_yearMonthDurationType);
			DatatypeImplementation.s_enumToTypeCode[53] = DatatypeImplementation.s_yearMonthDurationType;
			xmlQualifiedName = new XmlQualifiedName("dayTimeDuration", "http://www.w3.org/2003/11/xpath-datatypes");
			DatatypeImplementation.s_dayTimeDurationType = DatatypeImplementation.StartBuiltinType(xmlQualifiedName, DatatypeImplementation.s_dayTimeDuration);
			DatatypeImplementation.s_dayTimeDuration._parentSchemaType = DatatypeImplementation.s_dayTimeDurationType;
			DatatypeImplementation.FinishBuiltinType(DatatypeImplementation.s_dayTimeDurationType, DatatypeImplementation.s_enumToTypeCode[17]);
			DatatypeImplementation.s_builtinTypes.Add(xmlQualifiedName, DatatypeImplementation.s_dayTimeDurationType);
			DatatypeImplementation.s_enumToTypeCode[54] = DatatypeImplementation.s_dayTimeDurationType;
		}

		// Token: 0x06001E68 RID: 7784 RVA: 0x0010C1AF File Offset: 0x0010ADAF
		internal static XmlSchemaSimpleType GetSimpleTypeFromTypeCode(XmlTypeCode typeCode)
		{
			return DatatypeImplementation.s_enumToTypeCode[(int)typeCode];
		}

		// Token: 0x06001E69 RID: 7785 RVA: 0x0010C1B8 File Offset: 0x0010ADB8
		internal static XmlSchemaSimpleType GetSimpleTypeFromXsdType(XmlQualifiedName qname)
		{
			return (XmlSchemaSimpleType)DatatypeImplementation.s_builtinTypes[qname];
		}

		// Token: 0x06001E6A RID: 7786 RVA: 0x0010C1CC File Offset: 0x0010ADCC
		internal static XmlSchemaSimpleType GetNormalizedStringTypeV1Compat()
		{
			if (DatatypeImplementation.s_normalizedStringTypeV1Compat == null)
			{
				XmlSchemaSimpleType simpleTypeFromTypeCode = DatatypeImplementation.GetSimpleTypeFromTypeCode(XmlTypeCode.NormalizedString);
				XmlSchemaSimpleType xmlSchemaSimpleType = simpleTypeFromTypeCode.Clone() as XmlSchemaSimpleType;
				xmlSchemaSimpleType.SetDatatype(DatatypeImplementation.c_normalizedStringV1Compat);
				xmlSchemaSimpleType.ElementDecl = new SchemaElementDecl(DatatypeImplementation.c_normalizedStringV1Compat);
				xmlSchemaSimpleType.ElementDecl.SchemaType = xmlSchemaSimpleType;
				DatatypeImplementation.s_normalizedStringTypeV1Compat = xmlSchemaSimpleType;
			}
			return DatatypeImplementation.s_normalizedStringTypeV1Compat;
		}

		// Token: 0x06001E6B RID: 7787 RVA: 0x0010C22C File Offset: 0x0010AE2C
		internal static XmlSchemaSimpleType GetTokenTypeV1Compat()
		{
			if (DatatypeImplementation.s_tokenTypeV1Compat == null)
			{
				XmlSchemaSimpleType simpleTypeFromTypeCode = DatatypeImplementation.GetSimpleTypeFromTypeCode(XmlTypeCode.Token);
				XmlSchemaSimpleType xmlSchemaSimpleType = simpleTypeFromTypeCode.Clone() as XmlSchemaSimpleType;
				xmlSchemaSimpleType.SetDatatype(DatatypeImplementation.c_tokenV1Compat);
				xmlSchemaSimpleType.ElementDecl = new SchemaElementDecl(DatatypeImplementation.c_tokenV1Compat);
				xmlSchemaSimpleType.ElementDecl.SchemaType = xmlSchemaSimpleType;
				DatatypeImplementation.s_tokenTypeV1Compat = xmlSchemaSimpleType;
			}
			return DatatypeImplementation.s_tokenTypeV1Compat;
		}

		// Token: 0x06001E6C RID: 7788 RVA: 0x0010C28C File Offset: 0x0010AE8C
		internal static XmlSchemaSimpleType[] GetBuiltInTypes()
		{
			return DatatypeImplementation.s_enumToTypeCode;
		}

		// Token: 0x06001E6D RID: 7789 RVA: 0x0010C294 File Offset: 0x0010AE94
		internal static XmlTypeCode GetPrimitiveTypeCode(XmlTypeCode typeCode)
		{
			XmlSchemaSimpleType xmlSchemaSimpleType = DatatypeImplementation.s_enumToTypeCode[(int)typeCode];
			while (xmlSchemaSimpleType.BaseXmlSchemaType != DatatypeImplementation.AnySimpleType)
			{
				xmlSchemaSimpleType = (xmlSchemaSimpleType.BaseXmlSchemaType as XmlSchemaSimpleType);
			}
			return xmlSchemaSimpleType.TypeCode;
		}

		// Token: 0x06001E6E RID: 7790 RVA: 0x0010C2CC File Offset: 0x0010AECC
		internal override XmlSchemaDatatype DeriveByRestriction(XmlSchemaObjectCollection facets, XmlNameTable nameTable, XmlSchemaType schemaType)
		{
			DatatypeImplementation datatypeImplementation = (DatatypeImplementation)base.MemberwiseClone();
			datatypeImplementation._restriction = this.FacetsChecker.ConstructRestriction(this, facets, nameTable);
			datatypeImplementation._baseType = this;
			datatypeImplementation._parentSchemaType = schemaType;
			datatypeImplementation._valueConverter = null;
			return datatypeImplementation;
		}

		// Token: 0x06001E6F RID: 7791 RVA: 0x0010C30F File Offset: 0x0010AF0F
		internal override XmlSchemaDatatype DeriveByList(XmlSchemaType schemaType)
		{
			return this.DeriveByList(0, schemaType);
		}

		// Token: 0x06001E70 RID: 7792 RVA: 0x0010C31C File Offset: 0x0010AF1C
		internal XmlSchemaDatatype DeriveByList(int minSize, XmlSchemaType schemaType)
		{
			if (this._variety == XmlSchemaDatatypeVariety.List)
			{
				throw new XmlSchemaException(SR.Sch_ListFromNonatomic, string.Empty);
			}
			if (this._variety == XmlSchemaDatatypeVariety.Union && !((Datatype_union)this).HasAtomicMembers())
			{
				throw new XmlSchemaException(SR.Sch_ListFromNonatomic, string.Empty);
			}
			return new Datatype_List(this, minSize)
			{
				_variety = XmlSchemaDatatypeVariety.List,
				_restriction = null,
				_baseType = DatatypeImplementation.s_anySimpleType,
				_parentSchemaType = schemaType
			};
		}

		// Token: 0x06001E71 RID: 7793 RVA: 0x0010C394 File Offset: 0x0010AF94
		internal new static DatatypeImplementation DeriveByUnion(XmlSchemaSimpleType[] types, XmlSchemaType schemaType)
		{
			return new Datatype_union(types)
			{
				_baseType = DatatypeImplementation.s_anySimpleType,
				_variety = XmlSchemaDatatypeVariety.Union,
				_parentSchemaType = schemaType
			};
		}

		// Token: 0x06001E72 RID: 7794 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal override void VerifySchemaValid(XmlSchemaObjectTable notations, XmlSchemaObject caller)
		{
		}

		// Token: 0x06001E73 RID: 7795 RVA: 0x0010C3C4 File Offset: 0x0010AFC4
		public override bool IsDerivedFrom(XmlSchemaDatatype datatype)
		{
			if (datatype == null)
			{
				return false;
			}
			for (DatatypeImplementation datatypeImplementation = this; datatypeImplementation != null; datatypeImplementation = datatypeImplementation._baseType)
			{
				if (datatypeImplementation == datatype)
				{
					return true;
				}
			}
			if (((DatatypeImplementation)datatype)._baseType == null)
			{
				Type type = base.GetType();
				Type type2 = datatype.GetType();
				return type2 == type || type.IsSubclassOf(type2);
			}
			if (datatype.Variety == XmlSchemaDatatypeVariety.Union && !datatype.HasLexicalFacets && !datatype.HasValueFacets && this._variety != XmlSchemaDatatypeVariety.Union)
			{
				return ((Datatype_union)datatype).IsUnionBaseOf(this);
			}
			return (this._variety == XmlSchemaDatatypeVariety.Union || this._variety == XmlSchemaDatatypeVariety.List) && this._restriction == null && datatype == DatatypeImplementation.s__anySimpleType.Datatype;
		}

		// Token: 0x06001E74 RID: 7796 RVA: 0x0010C470 File Offset: 0x0010B070
		internal override bool IsEqual(object o1, object o2)
		{
			return this.Compare(o1, o2) == 0;
		}

		// Token: 0x06001E75 RID: 7797 RVA: 0x0010C480 File Offset: 0x0010B080
		internal override bool IsComparable(XmlSchemaDatatype dtype)
		{
			XmlTypeCode typeCode = this.TypeCode;
			XmlTypeCode typeCode2 = dtype.TypeCode;
			return typeCode == typeCode2 || DatatypeImplementation.GetPrimitiveTypeCode(typeCode) == DatatypeImplementation.GetPrimitiveTypeCode(typeCode2) || (this.IsDerivedFrom(dtype) || dtype.IsDerivedFrom(this));
		}

		// Token: 0x06001E76 RID: 7798
		internal abstract XmlValueConverter CreateValueConverter(XmlSchemaType schemaType);

		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x06001E77 RID: 7799 RVA: 0x0010C4C6 File Offset: 0x0010B0C6
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return DatatypeImplementation.miscFacetsChecker;
			}
		}

		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x06001E78 RID: 7800 RVA: 0x0010C4CD File Offset: 0x0010B0CD
		internal override XmlValueConverter ValueConverter
		{
			get
			{
				if (this._valueConverter == null)
				{
					this._valueConverter = this.CreateValueConverter(this._parentSchemaType);
				}
				return this._valueConverter;
			}
		}

		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x06001E79 RID: 7801 RVA: 0x0009F692 File Offset: 0x0009E292
		public override XmlTokenizedType TokenizedType
		{
			get
			{
				return XmlTokenizedType.None;
			}
		}

		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x06001E7A RID: 7802 RVA: 0x000A81AE File Offset: 0x000A6DAE
		public override Type ValueType
		{
			get
			{
				return typeof(string);
			}
		}

		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x06001E7B RID: 7803 RVA: 0x0010C4EF File Offset: 0x0010B0EF
		public override XmlSchemaDatatypeVariety Variety
		{
			get
			{
				return this._variety;
			}
		}

		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x06001E7C RID: 7804 RVA: 0x00070238 File Offset: 0x0006EE38
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x06001E7D RID: 7805 RVA: 0x0010C4F7 File Offset: 0x0010B0F7
		internal override RestrictionFacets Restriction
		{
			get
			{
				return this._restriction;
			}
		}

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x06001E7E RID: 7806 RVA: 0x0010C500 File Offset: 0x0010B100
		internal override bool HasLexicalFacets
		{
			get
			{
				RestrictionFlags restrictionFlags = (this._restriction != null) ? this._restriction.Flags : ((RestrictionFlags)0);
				return restrictionFlags != (RestrictionFlags)0 && (restrictionFlags & (RestrictionFlags.Pattern | RestrictionFlags.WhiteSpace | RestrictionFlags.TotalDigits | RestrictionFlags.FractionDigits)) != (RestrictionFlags)0;
			}
		}

		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x06001E7F RID: 7807 RVA: 0x0010C534 File Offset: 0x0010B134
		internal override bool HasValueFacets
		{
			get
			{
				RestrictionFlags restrictionFlags = (this._restriction != null) ? this._restriction.Flags : ((RestrictionFlags)0);
				return restrictionFlags != (RestrictionFlags)0 && (restrictionFlags & (RestrictionFlags.Length | RestrictionFlags.MinLength | RestrictionFlags.MaxLength | RestrictionFlags.Enumeration | RestrictionFlags.MaxInclusive | RestrictionFlags.MaxExclusive | RestrictionFlags.MinInclusive | RestrictionFlags.MinExclusive | RestrictionFlags.TotalDigits | RestrictionFlags.FractionDigits)) != (RestrictionFlags)0;
			}
		}

		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x06001E80 RID: 7808 RVA: 0x0010C567 File Offset: 0x0010B167
		protected DatatypeImplementation Base
		{
			get
			{
				return this._baseType;
			}
		}

		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x06001E81 RID: 7809
		internal abstract Type ListValueType { get; }

		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x06001E82 RID: 7810
		internal abstract RestrictionFlags ValidRestrictionFlags { get; }

		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x06001E83 RID: 7811 RVA: 0x00070238 File Offset: 0x0006EE38
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Preserve;
			}
		}

		// Token: 0x06001E84 RID: 7812 RVA: 0x0010C570 File Offset: 0x0010B170
		public override object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr)
		{
			object obj;
			Exception ex = this.TryParseValue(s, nameTable, nsmgr, out obj);
			if (ex != null)
			{
				throw new XmlSchemaException(SR.Sch_InvalidValueDetailed, new string[]
				{
					s,
					this.GetTypeName(),
					ex.Message
				}, ex, null, 0, 0, null);
			}
			if (this.Variety == XmlSchemaDatatypeVariety.Union)
			{
				XsdSimpleValue xsdSimpleValue = obj as XsdSimpleValue;
				return xsdSimpleValue.TypedValue;
			}
			return obj;
		}

		// Token: 0x06001E85 RID: 7813 RVA: 0x0010C5D0 File Offset: 0x0010B1D0
		internal override object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, bool createAtomicValue)
		{
			if (!createAtomicValue)
			{
				return this.ParseValue(s, nameTable, nsmgr);
			}
			object result;
			Exception ex = this.TryParseValue(s, nameTable, nsmgr, out result);
			if (ex != null)
			{
				throw new XmlSchemaException(SR.Sch_InvalidValueDetailed, new string[]
				{
					s,
					this.GetTypeName(),
					ex.Message
				}, ex, null, 0, 0, null);
			}
			return result;
		}

		// Token: 0x06001E86 RID: 7814 RVA: 0x0010C628 File Offset: 0x0010B228
		internal override Exception TryParseValue(object value, XmlNameTable nameTable, IXmlNamespaceResolver namespaceResolver, out object typedValue)
		{
			Exception ex = null;
			typedValue = null;
			if (value == null)
			{
				return new ArgumentNullException("value");
			}
			string text = value as string;
			if (text != null)
			{
				return this.TryParseValue(text, nameTable, namespaceResolver, out typedValue);
			}
			try
			{
				object obj = value;
				if (value.GetType() != this.ValueType)
				{
					obj = this.ValueConverter.ChangeType(value, this.ValueType, namespaceResolver);
				}
				if (this.HasLexicalFacets)
				{
					string text2 = (string)this.ValueConverter.ChangeType(value, typeof(string), namespaceResolver);
					ex = this.FacetsChecker.CheckLexicalFacets(ref text2, this);
					if (ex != null)
					{
						return ex;
					}
				}
				if (this.HasValueFacets)
				{
					ex = this.FacetsChecker.CheckValueFacets(obj, this);
					if (ex != null)
					{
						return ex;
					}
				}
				typedValue = obj;
				return null;
			}
			catch (FormatException ex2)
			{
				ex = ex2;
			}
			catch (InvalidCastException ex3)
			{
				ex = ex3;
			}
			catch (OverflowException ex4)
			{
				ex = ex4;
			}
			catch (ArgumentException ex5)
			{
				ex = ex5;
			}
			return ex;
		}

		// Token: 0x06001E87 RID: 7815 RVA: 0x0010C73C File Offset: 0x0010B33C
		internal string GetTypeName()
		{
			XmlSchemaType parentSchemaType = this._parentSchemaType;
			string result;
			if (parentSchemaType == null || parentSchemaType.QualifiedName.IsEmpty)
			{
				result = base.TypeCodeString;
			}
			else
			{
				result = parentSchemaType.QualifiedName.ToString();
			}
			return result;
		}

		// Token: 0x06001E88 RID: 7816 RVA: 0x0010C778 File Offset: 0x0010B378
		protected int Compare(byte[] value1, byte[] value2)
		{
			int num = value1.Length;
			if (num != value2.Length)
			{
				return -1;
			}
			for (int i = 0; i < num; i++)
			{
				if (value1[i] != value2[i])
				{
					return -1;
				}
			}
			return 0;
		}

		// Token: 0x0400104A RID: 4170
		private XmlSchemaDatatypeVariety _variety;

		// Token: 0x0400104B RID: 4171
		private RestrictionFacets _restriction;

		// Token: 0x0400104C RID: 4172
		private DatatypeImplementation _baseType;

		// Token: 0x0400104D RID: 4173
		private XmlValueConverter _valueConverter;

		// Token: 0x0400104E RID: 4174
		private XmlSchemaType _parentSchemaType;

		// Token: 0x0400104F RID: 4175
		private static readonly Hashtable s_builtinTypes = new Hashtable();

		// Token: 0x04001050 RID: 4176
		private static readonly XmlSchemaSimpleType[] s_enumToTypeCode = new XmlSchemaSimpleType[55];

		// Token: 0x04001051 RID: 4177
		private static XmlSchemaSimpleType s__anySimpleType = null;

		// Token: 0x04001052 RID: 4178
		private static XmlSchemaSimpleType s__anyAtomicType = null;

		// Token: 0x04001053 RID: 4179
		private static XmlSchemaSimpleType s__untypedAtomicType = null;

		// Token: 0x04001054 RID: 4180
		private static XmlSchemaSimpleType s_yearMonthDurationType = null;

		// Token: 0x04001055 RID: 4181
		private static XmlSchemaSimpleType s_dayTimeDurationType = null;

		// Token: 0x04001056 RID: 4182
		private static volatile XmlSchemaSimpleType s_normalizedStringTypeV1Compat;

		// Token: 0x04001057 RID: 4183
		private static volatile XmlSchemaSimpleType s_tokenTypeV1Compat;

		// Token: 0x04001058 RID: 4184
		internal static XmlQualifiedName QnAnySimpleType = new XmlQualifiedName("anySimpleType", "http://www.w3.org/2001/XMLSchema");

		// Token: 0x04001059 RID: 4185
		internal static XmlQualifiedName QnAnyType = new XmlQualifiedName("anyType", "http://www.w3.org/2001/XMLSchema");

		// Token: 0x0400105A RID: 4186
		internal static FacetsChecker stringFacetsChecker = new StringFacetsChecker();

		// Token: 0x0400105B RID: 4187
		internal static FacetsChecker miscFacetsChecker = new MiscFacetsChecker();

		// Token: 0x0400105C RID: 4188
		internal static FacetsChecker numeric2FacetsChecker = new Numeric2FacetsChecker();

		// Token: 0x0400105D RID: 4189
		internal static FacetsChecker binaryFacetsChecker = new BinaryFacetsChecker();

		// Token: 0x0400105E RID: 4190
		internal static FacetsChecker dateTimeFacetsChecker = new DateTimeFacetsChecker();

		// Token: 0x0400105F RID: 4191
		internal static FacetsChecker durationFacetsChecker = new DurationFacetsChecker();

		// Token: 0x04001060 RID: 4192
		internal static FacetsChecker listFacetsChecker = new ListFacetsChecker();

		// Token: 0x04001061 RID: 4193
		internal static FacetsChecker qnameFacetsChecker = new QNameFacetsChecker();

		// Token: 0x04001062 RID: 4194
		internal static FacetsChecker unionFacetsChecker = new UnionFacetsChecker();

		// Token: 0x04001063 RID: 4195
		private static readonly DatatypeImplementation s_anySimpleType = new Datatype_anySimpleType();

		// Token: 0x04001064 RID: 4196
		private static readonly DatatypeImplementation s_anyURI = new Datatype_anyURI();

		// Token: 0x04001065 RID: 4197
		private static readonly DatatypeImplementation s_base64Binary = new Datatype_base64Binary();

		// Token: 0x04001066 RID: 4198
		private static readonly DatatypeImplementation s_boolean = new Datatype_boolean();

		// Token: 0x04001067 RID: 4199
		private static readonly DatatypeImplementation s_byte = new Datatype_byte();

		// Token: 0x04001068 RID: 4200
		private static readonly DatatypeImplementation s_char = new Datatype_char();

		// Token: 0x04001069 RID: 4201
		private static readonly DatatypeImplementation s_date = new Datatype_date();

		// Token: 0x0400106A RID: 4202
		private static readonly DatatypeImplementation s_dateTime = new Datatype_dateTime();

		// Token: 0x0400106B RID: 4203
		private static readonly DatatypeImplementation s_dateTimeNoTz = new Datatype_dateTimeNoTimeZone();

		// Token: 0x0400106C RID: 4204
		private static readonly DatatypeImplementation s_dateTimeTz = new Datatype_dateTimeTimeZone();

		// Token: 0x0400106D RID: 4205
		private static readonly DatatypeImplementation s_day = new Datatype_day();

		// Token: 0x0400106E RID: 4206
		private static readonly DatatypeImplementation s_decimal = new Datatype_decimal();

		// Token: 0x0400106F RID: 4207
		private static readonly DatatypeImplementation s_double = new Datatype_double();

		// Token: 0x04001070 RID: 4208
		private static readonly DatatypeImplementation s_doubleXdr = new Datatype_doubleXdr();

		// Token: 0x04001071 RID: 4209
		private static readonly DatatypeImplementation s_duration = new Datatype_duration();

		// Token: 0x04001072 RID: 4210
		private static readonly DatatypeImplementation s_ENTITY = new Datatype_ENTITY();

		// Token: 0x04001073 RID: 4211
		private static readonly DatatypeImplementation s_ENTITIES = (DatatypeImplementation)DatatypeImplementation.s_ENTITY.DeriveByList(1, null);

		// Token: 0x04001074 RID: 4212
		private static readonly DatatypeImplementation s_ENUMERATION = new Datatype_ENUMERATION();

		// Token: 0x04001075 RID: 4213
		private static readonly DatatypeImplementation s_fixed = new Datatype_fixed();

		// Token: 0x04001076 RID: 4214
		private static readonly DatatypeImplementation s_float = new Datatype_float();

		// Token: 0x04001077 RID: 4215
		private static readonly DatatypeImplementation s_floatXdr = new Datatype_floatXdr();

		// Token: 0x04001078 RID: 4216
		private static readonly DatatypeImplementation s_hexBinary = new Datatype_hexBinary();

		// Token: 0x04001079 RID: 4217
		private static readonly DatatypeImplementation s_ID = new Datatype_ID();

		// Token: 0x0400107A RID: 4218
		private static readonly DatatypeImplementation s_IDREF = new Datatype_IDREF();

		// Token: 0x0400107B RID: 4219
		private static readonly DatatypeImplementation s_IDREFS = (DatatypeImplementation)DatatypeImplementation.s_IDREF.DeriveByList(1, null);

		// Token: 0x0400107C RID: 4220
		private static readonly DatatypeImplementation s_int = new Datatype_int();

		// Token: 0x0400107D RID: 4221
		private static readonly DatatypeImplementation s_integer = new Datatype_integer();

		// Token: 0x0400107E RID: 4222
		private static readonly DatatypeImplementation s_language = new Datatype_language();

		// Token: 0x0400107F RID: 4223
		private static readonly DatatypeImplementation s_long = new Datatype_long();

		// Token: 0x04001080 RID: 4224
		private static readonly DatatypeImplementation s_month = new Datatype_month();

		// Token: 0x04001081 RID: 4225
		private static readonly DatatypeImplementation s_monthDay = new Datatype_monthDay();

		// Token: 0x04001082 RID: 4226
		private static readonly DatatypeImplementation s_name = new Datatype_Name();

		// Token: 0x04001083 RID: 4227
		private static readonly DatatypeImplementation s_NCName = new Datatype_NCName();

		// Token: 0x04001084 RID: 4228
		private static readonly DatatypeImplementation s_negativeInteger = new Datatype_negativeInteger();

		// Token: 0x04001085 RID: 4229
		private static readonly DatatypeImplementation s_NMTOKEN = new Datatype_NMTOKEN();

		// Token: 0x04001086 RID: 4230
		private static readonly DatatypeImplementation s_NMTOKENS = (DatatypeImplementation)DatatypeImplementation.s_NMTOKEN.DeriveByList(1, null);

		// Token: 0x04001087 RID: 4231
		private static readonly DatatypeImplementation s_nonNegativeInteger = new Datatype_nonNegativeInteger();

		// Token: 0x04001088 RID: 4232
		private static readonly DatatypeImplementation s_nonPositiveInteger = new Datatype_nonPositiveInteger();

		// Token: 0x04001089 RID: 4233
		private static readonly DatatypeImplementation s_normalizedString = new Datatype_normalizedString();

		// Token: 0x0400108A RID: 4234
		private static readonly DatatypeImplementation s_NOTATION = new Datatype_NOTATION();

		// Token: 0x0400108B RID: 4235
		private static readonly DatatypeImplementation s_positiveInteger = new Datatype_positiveInteger();

		// Token: 0x0400108C RID: 4236
		private static readonly DatatypeImplementation s_QName = new Datatype_QName();

		// Token: 0x0400108D RID: 4237
		private static readonly DatatypeImplementation s_QNameXdr = new Datatype_QNameXdr();

		// Token: 0x0400108E RID: 4238
		private static readonly DatatypeImplementation s_short = new Datatype_short();

		// Token: 0x0400108F RID: 4239
		private static readonly DatatypeImplementation s_string = new Datatype_string();

		// Token: 0x04001090 RID: 4240
		private static readonly DatatypeImplementation s_time = new Datatype_time();

		// Token: 0x04001091 RID: 4241
		private static readonly DatatypeImplementation s_timeNoTz = new Datatype_timeNoTimeZone();

		// Token: 0x04001092 RID: 4242
		private static readonly DatatypeImplementation s_timeTz = new Datatype_timeTimeZone();

		// Token: 0x04001093 RID: 4243
		private static readonly DatatypeImplementation s_token = new Datatype_token();

		// Token: 0x04001094 RID: 4244
		private static readonly DatatypeImplementation s_unsignedByte = new Datatype_unsignedByte();

		// Token: 0x04001095 RID: 4245
		private static readonly DatatypeImplementation s_unsignedInt = new Datatype_unsignedInt();

		// Token: 0x04001096 RID: 4246
		private static readonly DatatypeImplementation s_unsignedLong = new Datatype_unsignedLong();

		// Token: 0x04001097 RID: 4247
		private static readonly DatatypeImplementation s_unsignedShort = new Datatype_unsignedShort();

		// Token: 0x04001098 RID: 4248
		private static readonly DatatypeImplementation s_uuid = new Datatype_uuid();

		// Token: 0x04001099 RID: 4249
		private static readonly DatatypeImplementation s_year = new Datatype_year();

		// Token: 0x0400109A RID: 4250
		private static readonly DatatypeImplementation s_yearMonth = new Datatype_yearMonth();

		// Token: 0x0400109B RID: 4251
		internal static readonly DatatypeImplementation c_normalizedStringV1Compat = new Datatype_normalizedStringV1Compat();

		// Token: 0x0400109C RID: 4252
		internal static readonly DatatypeImplementation c_tokenV1Compat = new Datatype_tokenV1Compat();

		// Token: 0x0400109D RID: 4253
		private static readonly DatatypeImplementation s_anyAtomicType = new Datatype_anyAtomicType();

		// Token: 0x0400109E RID: 4254
		private static readonly DatatypeImplementation s_dayTimeDuration = new Datatype_dayTimeDuration();

		// Token: 0x0400109F RID: 4255
		private static readonly DatatypeImplementation s_untypedAtomicType = new Datatype_untypedAtomicType();

		// Token: 0x040010A0 RID: 4256
		private static readonly DatatypeImplementation s_yearMonthDuration = new Datatype_yearMonthDuration();

		// Token: 0x040010A1 RID: 4257
		private static readonly DatatypeImplementation[] s_tokenizedTypes;

		// Token: 0x040010A2 RID: 4258
		private static readonly DatatypeImplementation[] s_tokenizedTypesXsd;

		// Token: 0x040010A3 RID: 4259
		private static readonly DatatypeImplementation.SchemaDatatypeMap[] s_xdrTypes;

		// Token: 0x040010A4 RID: 4260
		private static readonly DatatypeImplementation.SchemaDatatypeMap[] s_xsdTypes;

		// Token: 0x020002DE RID: 734
		private class SchemaDatatypeMap : IComparable
		{
			// Token: 0x06001E8A RID: 7818 RVA: 0x0010C7B0 File Offset: 0x0010B3B0
			internal SchemaDatatypeMap(string name, DatatypeImplementation type)
			{
				this._name = name;
				this._type = type;
			}

			// Token: 0x06001E8B RID: 7819 RVA: 0x0010C7C6 File Offset: 0x0010B3C6
			internal SchemaDatatypeMap(string name, DatatypeImplementation type, int parentIndex)
			{
				this._name = name;
				this._type = type;
				this._parentIndex = parentIndex;
			}

			// Token: 0x06001E8C RID: 7820 RVA: 0x0010C7E3 File Offset: 0x0010B3E3
			public static explicit operator DatatypeImplementation(DatatypeImplementation.SchemaDatatypeMap sdm)
			{
				return sdm._type;
			}

			// Token: 0x17000937 RID: 2359
			// (get) Token: 0x06001E8D RID: 7821 RVA: 0x0010C7EB File Offset: 0x0010B3EB
			public string Name
			{
				get
				{
					return this._name;
				}
			}

			// Token: 0x17000938 RID: 2360
			// (get) Token: 0x06001E8E RID: 7822 RVA: 0x0010C7F3 File Offset: 0x0010B3F3
			public int ParentIndex
			{
				get
				{
					return this._parentIndex;
				}
			}

			// Token: 0x06001E8F RID: 7823 RVA: 0x0010C7FB File Offset: 0x0010B3FB
			public int CompareTo(object obj)
			{
				return string.Compare(this._name, (string)obj, StringComparison.Ordinal);
			}

			// Token: 0x040010A5 RID: 4261
			private readonly string _name;

			// Token: 0x040010A6 RID: 4262
			private readonly DatatypeImplementation _type;

			// Token: 0x040010A7 RID: 4263
			private readonly int _parentIndex;
		}
	}
}
