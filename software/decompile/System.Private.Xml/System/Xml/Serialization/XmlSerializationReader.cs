using System;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x02000632 RID: 1586
	[Nullable(0)]
	[NullableContext(1)]
	public abstract class XmlSerializationReader : XmlSerializationGeneratedCode
	{
		// Token: 0x060040EA RID: 16618
		protected abstract void InitIDs();

		// Token: 0x060040EB RID: 16619 RVA: 0x001B5618 File Offset: 0x001B4218
		internal void Init(XmlReader r, XmlDeserializationEvents events, string encodingStyle, TempAssembly tempAssembly)
		{
			this._events = events;
			this._r = r;
			this._d = null;
			this._soap12 = (encodingStyle == "http://www.w3.org/2003/05/soap-encoding");
			base.Init(tempAssembly);
			this._schemaNsID = r.NameTable.Add("http://www.w3.org/2001/XMLSchema");
			this._schemaNs2000ID = r.NameTable.Add("http://www.w3.org/2000/10/XMLSchema");
			this._schemaNs1999ID = r.NameTable.Add("http://www.w3.org/1999/XMLSchema");
			this._schemaNonXsdTypesNsID = r.NameTable.Add("http://microsoft.com/wsdl/types/");
			this._instanceNsID = r.NameTable.Add("http://www.w3.org/2001/XMLSchema-instance");
			this._instanceNs2000ID = r.NameTable.Add("http://www.w3.org/2000/10/XMLSchema-instance");
			this._instanceNs1999ID = r.NameTable.Add("http://www.w3.org/1999/XMLSchema-instance");
			this._soapNsID = r.NameTable.Add("http://schemas.xmlsoap.org/soap/encoding/");
			this._soap12NsID = r.NameTable.Add("http://www.w3.org/2003/05/soap-encoding");
			this._schemaID = r.NameTable.Add("schema");
			this._wsdlNsID = r.NameTable.Add("http://schemas.xmlsoap.org/wsdl/");
			this._wsdlArrayTypeID = r.NameTable.Add("arrayType");
			this._nullID = r.NameTable.Add("null");
			this._nilID = r.NameTable.Add("nil");
			this._typeID = r.NameTable.Add("type");
			this._arrayTypeID = r.NameTable.Add("arrayType");
			this._itemTypeID = r.NameTable.Add("itemType");
			this._arraySizeID = r.NameTable.Add("arraySize");
			this._arrayID = r.NameTable.Add("Array");
			this._urTypeID = r.NameTable.Add("anyType");
			this.InitIDs();
		}

		// Token: 0x1700101A RID: 4122
		// (get) Token: 0x060040EC RID: 16620 RVA: 0x001B5811 File Offset: 0x001B4411
		// (set) Token: 0x060040ED RID: 16621 RVA: 0x001B5819 File Offset: 0x001B4419
		protected bool DecodeName
		{
			get
			{
				return this._decodeName;
			}
			set
			{
				this._decodeName = value;
			}
		}

		// Token: 0x1700101B RID: 4123
		// (get) Token: 0x060040EE RID: 16622 RVA: 0x001B5822 File Offset: 0x001B4422
		protected XmlReader Reader
		{
			get
			{
				return this._r;
			}
		}

		// Token: 0x1700101C RID: 4124
		// (get) Token: 0x060040EF RID: 16623 RVA: 0x00070238 File Offset: 0x0006EE38
		protected int ReaderCount
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700101D RID: 4125
		// (get) Token: 0x060040F0 RID: 16624 RVA: 0x001B582A File Offset: 0x001B442A
		protected XmlDocument Document
		{
			get
			{
				if (this._d == null)
				{
					this._d = new XmlDocument(this._r.NameTable);
					this._d.SetBaseURI(this._r.BaseURI);
				}
				return this._d;
			}
		}

		// Token: 0x060040F1 RID: 16625 RVA: 0x001B5866 File Offset: 0x001B4466
		[return: Nullable(2)]
		protected static Assembly ResolveDynamicAssembly(string assemblyFullName)
		{
			return DynamicAssemblies.Get(assemblyFullName);
		}

		// Token: 0x060040F2 RID: 16626 RVA: 0x001B5870 File Offset: 0x001B4470
		private void InitPrimitiveIDs()
		{
			if (this._tokenID != null)
			{
				return;
			}
			object obj = this._r.NameTable.Add("http://www.w3.org/2001/XMLSchema");
			object obj2 = this._r.NameTable.Add("http://microsoft.com/wsdl/types/");
			this._stringID = this._r.NameTable.Add("string");
			this._intID = this._r.NameTable.Add("int");
			this._booleanID = this._r.NameTable.Add("boolean");
			this._shortID = this._r.NameTable.Add("short");
			this._longID = this._r.NameTable.Add("long");
			this._floatID = this._r.NameTable.Add("float");
			this._doubleID = this._r.NameTable.Add("double");
			this._decimalID = this._r.NameTable.Add("decimal");
			this._dateTimeID = this._r.NameTable.Add("dateTime");
			this._qnameID = this._r.NameTable.Add("QName");
			this._dateID = this._r.NameTable.Add("date");
			this._timeID = this._r.NameTable.Add("time");
			this._hexBinaryID = this._r.NameTable.Add("hexBinary");
			this._base64BinaryID = this._r.NameTable.Add("base64Binary");
			this._unsignedByteID = this._r.NameTable.Add("unsignedByte");
			this._byteID = this._r.NameTable.Add("byte");
			this._unsignedShortID = this._r.NameTable.Add("unsignedShort");
			this._unsignedIntID = this._r.NameTable.Add("unsignedInt");
			this._unsignedLongID = this._r.NameTable.Add("unsignedLong");
			this._oldDecimalID = this._r.NameTable.Add("decimal");
			this._oldTimeInstantID = this._r.NameTable.Add("timeInstant");
			this._charID = this._r.NameTable.Add("char");
			this._guidID = this._r.NameTable.Add("guid");
			this._timeSpanID = this._r.NameTable.Add("TimeSpan");
			this._base64ID = this._r.NameTable.Add("base64");
			this._anyURIID = this._r.NameTable.Add("anyURI");
			this._durationID = this._r.NameTable.Add("duration");
			this._ENTITYID = this._r.NameTable.Add("ENTITY");
			this._ENTITIESID = this._r.NameTable.Add("ENTITIES");
			this._gDayID = this._r.NameTable.Add("gDay");
			this._gMonthID = this._r.NameTable.Add("gMonth");
			this._gMonthDayID = this._r.NameTable.Add("gMonthDay");
			this._gYearID = this._r.NameTable.Add("gYear");
			this._gYearMonthID = this._r.NameTable.Add("gYearMonth");
			this._IDID = this._r.NameTable.Add("ID");
			this._IDREFID = this._r.NameTable.Add("IDREF");
			this._IDREFSID = this._r.NameTable.Add("IDREFS");
			this._integerID = this._r.NameTable.Add("integer");
			this._languageID = this._r.NameTable.Add("language");
			this._nameID = this._r.NameTable.Add("Name");
			this._NCNameID = this._r.NameTable.Add("NCName");
			this._NMTOKENID = this._r.NameTable.Add("NMTOKEN");
			this._NMTOKENSID = this._r.NameTable.Add("NMTOKENS");
			this._negativeIntegerID = this._r.NameTable.Add("negativeInteger");
			this._nonNegativeIntegerID = this._r.NameTable.Add("nonNegativeInteger");
			this._nonPositiveIntegerID = this._r.NameTable.Add("nonPositiveInteger");
			this._normalizedStringID = this._r.NameTable.Add("normalizedString");
			this._NOTATIONID = this._r.NameTable.Add("NOTATION");
			this._positiveIntegerID = this._r.NameTable.Add("positiveInteger");
			this._tokenID = this._r.NameTable.Add("token");
		}

		// Token: 0x060040F3 RID: 16627 RVA: 0x001B5DF8 File Offset: 0x001B49F8
		[NullableContext(2)]
		protected XmlQualifiedName GetXsiType()
		{
			string attribute = this._r.GetAttribute(this._typeID, this._instanceNsID);
			if (attribute == null)
			{
				attribute = this._r.GetAttribute(this._typeID, this._instanceNs2000ID);
				if (attribute == null)
				{
					attribute = this._r.GetAttribute(this._typeID, this._instanceNs1999ID);
					if (attribute == null)
					{
						return null;
					}
				}
			}
			return this.ToXmlQualifiedName(attribute, false);
		}

		// Token: 0x060040F4 RID: 16628 RVA: 0x001B5E60 File Offset: 0x001B4A60
		private Type GetPrimitiveType(XmlQualifiedName typeName, bool throwOnUnknown)
		{
			this.InitPrimitiveIDs();
			if (typeName.Namespace == this._schemaNsID || typeName.Namespace == this._soapNsID || typeName.Namespace == this._soap12NsID)
			{
				if (typeName.Name == this._stringID || typeName.Name == this._anyURIID || typeName.Name == this._durationID || typeName.Name == this._ENTITYID || typeName.Name == this._ENTITIESID || typeName.Name == this._gDayID || typeName.Name == this._gMonthID || typeName.Name == this._gMonthDayID || typeName.Name == this._gYearID || typeName.Name == this._gYearMonthID || typeName.Name == this._IDID || typeName.Name == this._IDREFID || typeName.Name == this._IDREFSID || typeName.Name == this._integerID || typeName.Name == this._languageID || typeName.Name == this._nameID || typeName.Name == this._NCNameID || typeName.Name == this._NMTOKENID || typeName.Name == this._NMTOKENSID || typeName.Name == this._negativeIntegerID || typeName.Name == this._nonPositiveIntegerID || typeName.Name == this._nonNegativeIntegerID || typeName.Name == this._normalizedStringID || typeName.Name == this._NOTATIONID || typeName.Name == this._positiveIntegerID || typeName.Name == this._tokenID)
				{
					return typeof(string);
				}
				if (typeName.Name == this._intID)
				{
					return typeof(int);
				}
				if (typeName.Name == this._booleanID)
				{
					return typeof(bool);
				}
				if (typeName.Name == this._shortID)
				{
					return typeof(short);
				}
				if (typeName.Name == this._longID)
				{
					return typeof(long);
				}
				if (typeName.Name == this._floatID)
				{
					return typeof(float);
				}
				if (typeName.Name == this._doubleID)
				{
					return typeof(double);
				}
				if (typeName.Name == this._decimalID)
				{
					return typeof(decimal);
				}
				if (typeName.Name == this._dateTimeID)
				{
					return typeof(DateTime);
				}
				if (typeName.Name == this._qnameID)
				{
					return typeof(XmlQualifiedName);
				}
				if (typeName.Name == this._dateID)
				{
					return typeof(DateTime);
				}
				if (typeName.Name == this._timeID)
				{
					return typeof(DateTime);
				}
				if (typeName.Name == this._hexBinaryID)
				{
					return typeof(byte[]);
				}
				if (typeName.Name == this._base64BinaryID)
				{
					return typeof(byte[]);
				}
				if (typeName.Name == this._unsignedByteID)
				{
					return typeof(byte);
				}
				if (typeName.Name == this._byteID)
				{
					return typeof(sbyte);
				}
				if (typeName.Name == this._unsignedShortID)
				{
					return typeof(ushort);
				}
				if (typeName.Name == this._unsignedIntID)
				{
					return typeof(uint);
				}
				if (typeName.Name == this._unsignedLongID)
				{
					return typeof(ulong);
				}
				throw this.CreateUnknownTypeException(typeName);
			}
			else if (typeName.Namespace == this._schemaNs2000ID || typeName.Namespace == this._schemaNs1999ID)
			{
				if (typeName.Name == this._stringID || typeName.Name == this._anyURIID || typeName.Name == this._durationID || typeName.Name == this._ENTITYID || typeName.Name == this._ENTITIESID || typeName.Name == this._gDayID || typeName.Name == this._gMonthID || typeName.Name == this._gMonthDayID || typeName.Name == this._gYearID || typeName.Name == this._gYearMonthID || typeName.Name == this._IDID || typeName.Name == this._IDREFID || typeName.Name == this._IDREFSID || typeName.Name == this._integerID || typeName.Name == this._languageID || typeName.Name == this._nameID || typeName.Name == this._NCNameID || typeName.Name == this._NMTOKENID || typeName.Name == this._NMTOKENSID || typeName.Name == this._negativeIntegerID || typeName.Name == this._nonPositiveIntegerID || typeName.Name == this._nonNegativeIntegerID || typeName.Name == this._normalizedStringID || typeName.Name == this._NOTATIONID || typeName.Name == this._positiveIntegerID || typeName.Name == this._tokenID)
				{
					return typeof(string);
				}
				if (typeName.Name == this._intID)
				{
					return typeof(int);
				}
				if (typeName.Name == this._booleanID)
				{
					return typeof(bool);
				}
				if (typeName.Name == this._shortID)
				{
					return typeof(short);
				}
				if (typeName.Name == this._longID)
				{
					return typeof(long);
				}
				if (typeName.Name == this._floatID)
				{
					return typeof(float);
				}
				if (typeName.Name == this._doubleID)
				{
					return typeof(double);
				}
				if (typeName.Name == this._oldDecimalID)
				{
					return typeof(decimal);
				}
				if (typeName.Name == this._oldTimeInstantID)
				{
					return typeof(DateTime);
				}
				if (typeName.Name == this._qnameID)
				{
					return typeof(XmlQualifiedName);
				}
				if (typeName.Name == this._dateID)
				{
					return typeof(DateTime);
				}
				if (typeName.Name == this._timeID)
				{
					return typeof(DateTime);
				}
				if (typeName.Name == this._hexBinaryID)
				{
					return typeof(byte[]);
				}
				if (typeName.Name == this._byteID)
				{
					return typeof(sbyte);
				}
				if (typeName.Name == this._unsignedShortID)
				{
					return typeof(ushort);
				}
				if (typeName.Name == this._unsignedIntID)
				{
					return typeof(uint);
				}
				if (typeName.Name == this._unsignedLongID)
				{
					return typeof(ulong);
				}
				throw this.CreateUnknownTypeException(typeName);
			}
			else if (typeName.Namespace == this._schemaNonXsdTypesNsID)
			{
				if (typeName.Name == this._charID)
				{
					return typeof(char);
				}
				if (typeName.Name == this._guidID)
				{
					return typeof(Guid);
				}
				throw this.CreateUnknownTypeException(typeName);
			}
			else
			{
				if (throwOnUnknown)
				{
					throw this.CreateUnknownTypeException(typeName);
				}
				return null;
			}
		}

		// Token: 0x060040F5 RID: 16629 RVA: 0x001B65C3 File Offset: 0x001B51C3
		private bool IsPrimitiveNamespace(string ns)
		{
			return ns == this._schemaNsID || ns == this._schemaNonXsdTypesNsID || ns == this._soapNsID || ns == this._soap12NsID || ns == this._schemaNs2000ID || ns == this._schemaNs1999ID;
		}

		// Token: 0x060040F6 RID: 16630 RVA: 0x001B6600 File Offset: 0x001B5200
		private string ReadStringValue()
		{
			if (this._r.IsEmptyElement)
			{
				this._r.Skip();
				return string.Empty;
			}
			this._r.ReadStartElement();
			string result = this._r.ReadString();
			this.ReadEndElement();
			return result;
		}

		// Token: 0x060040F7 RID: 16631 RVA: 0x001B664C File Offset: 0x001B524C
		private XmlQualifiedName ReadXmlQualifiedName()
		{
			bool flag = false;
			string value;
			if (this._r.IsEmptyElement)
			{
				value = string.Empty;
				flag = true;
			}
			else
			{
				this._r.ReadStartElement();
				value = this._r.ReadString();
			}
			XmlQualifiedName result = this.ToXmlQualifiedName(value);
			if (flag)
			{
				this._r.Skip();
			}
			else
			{
				this.ReadEndElement();
			}
			return result;
		}

		// Token: 0x060040F8 RID: 16632 RVA: 0x001B66A8 File Offset: 0x001B52A8
		private byte[] ReadByteArray(bool isBase64)
		{
			ArrayList arrayList = new ArrayList();
			int num = 1024;
			int num2 = -1;
			int num3 = 0;
			int num4 = 0;
			byte[] array = new byte[num];
			arrayList.Add(array);
			while (num2 != 0)
			{
				if (num3 == array.Length)
				{
					num = Math.Min(num * 2, 65536);
					array = new byte[num];
					num3 = 0;
					arrayList.Add(array);
				}
				if (isBase64)
				{
					num2 = this._r.ReadElementContentAsBase64(array, num3, array.Length - num3);
				}
				else
				{
					num2 = this._r.ReadElementContentAsBinHex(array, num3, array.Length - num3);
				}
				num3 += num2;
				num4 += num2;
			}
			byte[] array2 = new byte[num4];
			num3 = 0;
			foreach (object obj in arrayList)
			{
				byte[] array3 = (byte[])obj;
				num = Math.Min(array3.Length, num4);
				if (num > 0)
				{
					Buffer.BlockCopy(array3, 0, array2, num3, num);
					num3 += num;
					num4 -= num;
				}
			}
			arrayList.Clear();
			return array2;
		}

		// Token: 0x060040F9 RID: 16633 RVA: 0x001B67C4 File Offset: 0x001B53C4
		[return: Nullable(2)]
		protected object ReadTypedPrimitive(XmlQualifiedName type)
		{
			return this.ReadTypedPrimitive(type, false);
		}

		// Token: 0x060040FA RID: 16634 RVA: 0x001B67D0 File Offset: 0x001B53D0
		private object ReadTypedPrimitive(XmlQualifiedName type, bool elementCanBeType)
		{
			this.InitPrimitiveIDs();
			if (!this.IsPrimitiveNamespace(type.Namespace) || type.Name == this._urTypeID)
			{
				return this.ReadXmlNodes(elementCanBeType);
			}
			object result;
			if (type.Namespace == this._schemaNsID || type.Namespace == this._soapNsID || type.Namespace == this._soap12NsID)
			{
				if (type.Name == this._stringID || type.Name == this._normalizedStringID)
				{
					result = this.ReadStringValue();
				}
				else if (type.Name == this._anyURIID || type.Name == this._durationID || type.Name == this._ENTITYID || type.Name == this._ENTITIESID || type.Name == this._gDayID || type.Name == this._gMonthID || type.Name == this._gMonthDayID || type.Name == this._gYearID || type.Name == this._gYearMonthID || type.Name == this._IDID || type.Name == this._IDREFID || type.Name == this._IDREFSID || type.Name == this._integerID || type.Name == this._languageID || type.Name == this._nameID || type.Name == this._NCNameID || type.Name == this._NMTOKENID || type.Name == this._NMTOKENSID || type.Name == this._negativeIntegerID || type.Name == this._nonPositiveIntegerID || type.Name == this._nonNegativeIntegerID || type.Name == this._NOTATIONID || type.Name == this._positiveIntegerID || type.Name == this._tokenID)
				{
					result = this.CollapseWhitespace(this.ReadStringValue());
				}
				else if (type.Name == this._intID)
				{
					result = XmlConvert.ToInt32(this.ReadStringValue());
				}
				else if (type.Name == this._booleanID)
				{
					result = XmlConvert.ToBoolean(this.ReadStringValue());
				}
				else if (type.Name == this._shortID)
				{
					result = XmlConvert.ToInt16(this.ReadStringValue());
				}
				else if (type.Name == this._longID)
				{
					result = XmlConvert.ToInt64(this.ReadStringValue());
				}
				else if (type.Name == this._floatID)
				{
					result = XmlConvert.ToSingle(this.ReadStringValue());
				}
				else if (type.Name == this._doubleID)
				{
					result = XmlConvert.ToDouble(this.ReadStringValue());
				}
				else if (type.Name == this._decimalID)
				{
					result = XmlConvert.ToDecimal(this.ReadStringValue());
				}
				else if (type.Name == this._dateTimeID)
				{
					result = XmlSerializationReader.ToDateTime(this.ReadStringValue());
				}
				else if (type.Name == this._qnameID)
				{
					result = this.ReadXmlQualifiedName();
				}
				else if (type.Name == this._dateID)
				{
					result = XmlSerializationReader.ToDate(this.ReadStringValue());
				}
				else if (type.Name == this._timeID)
				{
					result = XmlSerializationReader.ToTime(this.ReadStringValue());
				}
				else if (type.Name == this._unsignedByteID)
				{
					result = XmlConvert.ToByte(this.ReadStringValue());
				}
				else if (type.Name == this._byteID)
				{
					result = XmlConvert.ToSByte(this.ReadStringValue());
				}
				else if (type.Name == this._unsignedShortID)
				{
					result = XmlConvert.ToUInt16(this.ReadStringValue());
				}
				else if (type.Name == this._unsignedIntID)
				{
					result = XmlConvert.ToUInt32(this.ReadStringValue());
				}
				else if (type.Name == this._unsignedLongID)
				{
					result = XmlConvert.ToUInt64(this.ReadStringValue());
				}
				else if (type.Name == this._hexBinaryID)
				{
					result = this.ToByteArrayHex(false);
				}
				else if (type.Name == this._base64BinaryID)
				{
					result = this.ToByteArrayBase64(false);
				}
				else if (type.Name == this._base64ID && (type.Namespace == this._soapNsID || type.Namespace == this._soap12NsID))
				{
					result = this.ToByteArrayBase64(false);
				}
				else
				{
					result = this.ReadXmlNodes(elementCanBeType);
				}
			}
			else if (type.Namespace == this._schemaNs2000ID || type.Namespace == this._schemaNs1999ID)
			{
				if (type.Name == this._stringID || type.Name == this._normalizedStringID)
				{
					result = this.ReadStringValue();
				}
				else if (type.Name == this._anyURIID || type.Name == this._anyURIID || type.Name == this._durationID || type.Name == this._ENTITYID || type.Name == this._ENTITIESID || type.Name == this._gDayID || type.Name == this._gMonthID || type.Name == this._gMonthDayID || type.Name == this._gYearID || type.Name == this._gYearMonthID || type.Name == this._IDID || type.Name == this._IDREFID || type.Name == this._IDREFSID || type.Name == this._integerID || type.Name == this._languageID || type.Name == this._nameID || type.Name == this._NCNameID || type.Name == this._NMTOKENID || type.Name == this._NMTOKENSID || type.Name == this._negativeIntegerID || type.Name == this._nonPositiveIntegerID || type.Name == this._nonNegativeIntegerID || type.Name == this._NOTATIONID || type.Name == this._positiveIntegerID || type.Name == this._tokenID)
				{
					result = this.CollapseWhitespace(this.ReadStringValue());
				}
				else if (type.Name == this._intID)
				{
					result = XmlConvert.ToInt32(this.ReadStringValue());
				}
				else if (type.Name == this._booleanID)
				{
					result = XmlConvert.ToBoolean(this.ReadStringValue());
				}
				else if (type.Name == this._shortID)
				{
					result = XmlConvert.ToInt16(this.ReadStringValue());
				}
				else if (type.Name == this._longID)
				{
					result = XmlConvert.ToInt64(this.ReadStringValue());
				}
				else if (type.Name == this._floatID)
				{
					result = XmlConvert.ToSingle(this.ReadStringValue());
				}
				else if (type.Name == this._doubleID)
				{
					result = XmlConvert.ToDouble(this.ReadStringValue());
				}
				else if (type.Name == this._oldDecimalID)
				{
					result = XmlConvert.ToDecimal(this.ReadStringValue());
				}
				else if (type.Name == this._oldTimeInstantID)
				{
					result = XmlSerializationReader.ToDateTime(this.ReadStringValue());
				}
				else if (type.Name == this._qnameID)
				{
					result = this.ReadXmlQualifiedName();
				}
				else if (type.Name == this._dateID)
				{
					result = XmlSerializationReader.ToDate(this.ReadStringValue());
				}
				else if (type.Name == this._timeID)
				{
					result = XmlSerializationReader.ToTime(this.ReadStringValue());
				}
				else if (type.Name == this._unsignedByteID)
				{
					result = XmlConvert.ToByte(this.ReadStringValue());
				}
				else if (type.Name == this._byteID)
				{
					result = XmlConvert.ToSByte(this.ReadStringValue());
				}
				else if (type.Name == this._unsignedShortID)
				{
					result = XmlConvert.ToUInt16(this.ReadStringValue());
				}
				else if (type.Name == this._unsignedIntID)
				{
					result = XmlConvert.ToUInt32(this.ReadStringValue());
				}
				else if (type.Name == this._unsignedLongID)
				{
					result = XmlConvert.ToUInt64(this.ReadStringValue());
				}
				else
				{
					result = this.ReadXmlNodes(elementCanBeType);
				}
			}
			else if (type.Namespace == this._schemaNonXsdTypesNsID)
			{
				if (type.Name == this._charID)
				{
					result = XmlSerializationReader.ToChar(this.ReadStringValue());
				}
				else if (type.Name == this._guidID)
				{
					result = new Guid(this.CollapseWhitespace(this.ReadStringValue()));
				}
				else if (type.Name == this._timeSpanID)
				{
					result = XmlConvert.ToTimeSpan(this.ReadStringValue());
				}
				else
				{
					result = this.ReadXmlNodes(elementCanBeType);
				}
			}
			else
			{
				result = this.ReadXmlNodes(elementCanBeType);
			}
			return result;
		}

		// Token: 0x060040FB RID: 16635 RVA: 0x001B714C File Offset: 0x001B5D4C
		[return: Nullable(2)]
		protected object ReadTypedNull(XmlQualifiedName type)
		{
			this.InitPrimitiveIDs();
			if (!this.IsPrimitiveNamespace(type.Namespace) || type.Name == this._urTypeID)
			{
				return null;
			}
			object result;
			if (type.Namespace == this._schemaNsID || type.Namespace == this._soapNsID || type.Namespace == this._soap12NsID)
			{
				if (type.Name == this._stringID || type.Name == this._anyURIID || type.Name == this._durationID || type.Name == this._ENTITYID || type.Name == this._ENTITIESID || type.Name == this._gDayID || type.Name == this._gMonthID || type.Name == this._gMonthDayID || type.Name == this._gYearID || type.Name == this._gYearMonthID || type.Name == this._IDID || type.Name == this._IDREFID || type.Name == this._IDREFSID || type.Name == this._integerID || type.Name == this._languageID || type.Name == this._nameID || type.Name == this._NCNameID || type.Name == this._NMTOKENID || type.Name == this._NMTOKENSID || type.Name == this._negativeIntegerID || type.Name == this._nonPositiveIntegerID || type.Name == this._nonNegativeIntegerID || type.Name == this._normalizedStringID || type.Name == this._NOTATIONID || type.Name == this._positiveIntegerID || type.Name == this._tokenID)
				{
					result = null;
				}
				else if (type.Name == this._intID)
				{
					result = null;
				}
				else if (type.Name == this._booleanID)
				{
					result = null;
				}
				else if (type.Name == this._shortID)
				{
					result = null;
				}
				else if (type.Name == this._longID)
				{
					result = null;
				}
				else if (type.Name == this._floatID)
				{
					result = null;
				}
				else if (type.Name == this._doubleID)
				{
					result = null;
				}
				else if (type.Name == this._decimalID)
				{
					result = null;
				}
				else if (type.Name == this._dateTimeID)
				{
					result = null;
				}
				else if (type.Name == this._qnameID)
				{
					result = null;
				}
				else if (type.Name == this._dateID)
				{
					result = null;
				}
				else if (type.Name == this._timeID)
				{
					result = null;
				}
				else if (type.Name == this._unsignedByteID)
				{
					result = null;
				}
				else if (type.Name == this._byteID)
				{
					result = null;
				}
				else if (type.Name == this._unsignedShortID)
				{
					result = null;
				}
				else if (type.Name == this._unsignedIntID)
				{
					result = null;
				}
				else if (type.Name == this._unsignedLongID)
				{
					result = null;
				}
				else if (type.Name == this._hexBinaryID)
				{
					result = null;
				}
				else if (type.Name == this._base64BinaryID)
				{
					result = null;
				}
				else if (type.Name == this._base64ID && (type.Namespace == this._soapNsID || type.Namespace == this._soap12NsID))
				{
					result = null;
				}
				else
				{
					result = null;
				}
			}
			else if (type.Namespace == this._schemaNonXsdTypesNsID)
			{
				if (type.Name == this._charID)
				{
					result = null;
				}
				else if (type.Name == this._guidID)
				{
					result = null;
				}
				else if (type.Name == this._timeSpanID)
				{
					result = null;
				}
				else
				{
					result = null;
				}
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060040FC RID: 16636 RVA: 0x001B7543 File Offset: 0x001B6143
		protected bool IsXmlnsAttribute(string name)
		{
			return name.StartsWith("xmlns", StringComparison.Ordinal) && (name.Length == 5 || name[5] == ':');
		}

		// Token: 0x060040FD RID: 16637 RVA: 0x001B756C File Offset: 0x001B616C
		protected void ParseWsdlArrayType(XmlAttribute attr)
		{
			if (attr.LocalName == this._wsdlArrayTypeID && attr.NamespaceURI == this._wsdlNsID)
			{
				int num = attr.Value.LastIndexOf(':');
				if (num < 0)
				{
					attr.Value = this._r.LookupNamespace("") + ":" + attr.Value;
					return;
				}
				attr.Value = this._r.LookupNamespace(attr.Value.Substring(0, num)) + ":" + attr.Value.AsSpan(num + 1);
			}
		}

		// Token: 0x1700101E RID: 4126
		// (get) Token: 0x060040FE RID: 16638 RVA: 0x001B7611 File Offset: 0x001B6211
		// (set) Token: 0x060040FF RID: 16639 RVA: 0x001B7626 File Offset: 0x001B6226
		protected bool IsReturnValue
		{
			get
			{
				return this._isReturnValue && !this._soap12;
			}
			set
			{
				this._isReturnValue = value;
			}
		}

		// Token: 0x06004100 RID: 16640 RVA: 0x001B7630 File Offset: 0x001B6230
		protected bool ReadNull()
		{
			if (!this.GetNullAttr())
			{
				return false;
			}
			if (this._r.IsEmptyElement)
			{
				this._r.Skip();
				return true;
			}
			this._r.ReadStartElement();
			while (this._r.NodeType != XmlNodeType.EndElement)
			{
				this.UnknownNode(null);
			}
			this.ReadEndElement();
			return true;
		}

		// Token: 0x06004101 RID: 16641 RVA: 0x001B768C File Offset: 0x001B628C
		protected bool GetNullAttr()
		{
			string attribute = this._r.GetAttribute(this._nilID, this._instanceNsID);
			if (attribute == null)
			{
				attribute = this._r.GetAttribute(this._nullID, this._instanceNsID);
			}
			if (attribute == null)
			{
				attribute = this._r.GetAttribute(this._nullID, this._instanceNs2000ID);
				if (attribute == null)
				{
					attribute = this._r.GetAttribute(this._nullID, this._instanceNs1999ID);
				}
			}
			return attribute != null && XmlConvert.ToBoolean(attribute);
		}

		// Token: 0x06004102 RID: 16642 RVA: 0x001B7710 File Offset: 0x001B6310
		[NullableContext(2)]
		protected string ReadNullableString()
		{
			if (this.ReadNull())
			{
				return null;
			}
			return this._r.ReadElementString();
		}

		// Token: 0x06004103 RID: 16643 RVA: 0x001B7727 File Offset: 0x001B6327
		[NullableContext(2)]
		protected XmlQualifiedName ReadNullableQualifiedName()
		{
			if (this.ReadNull())
			{
				return null;
			}
			return this.ReadElementQualifiedName();
		}

		// Token: 0x06004104 RID: 16644 RVA: 0x001B773C File Offset: 0x001B633C
		protected XmlQualifiedName ReadElementQualifiedName()
		{
			if (this._r.IsEmptyElement)
			{
				XmlQualifiedName result = new XmlQualifiedName(string.Empty, this._r.LookupNamespace(""));
				this._r.Skip();
				return result;
			}
			XmlQualifiedName result2 = this.ToXmlQualifiedName(this.CollapseWhitespace(this._r.ReadString()));
			this._r.ReadEndElement();
			return result2;
		}

		// Token: 0x06004105 RID: 16645 RVA: 0x001B77A4 File Offset: 0x001B63A4
		[NullableContext(2)]
		protected XmlDocument ReadXmlDocument(bool wrapped)
		{
			XmlNode xmlNode = this.ReadXmlNode(wrapped);
			if (xmlNode == null)
			{
				return null;
			}
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.AppendChild(xmlDocument.ImportNode(xmlNode, true));
			return xmlDocument;
		}

		// Token: 0x06004106 RID: 16646 RVA: 0x001B77D4 File Offset: 0x001B63D4
		[NullableContext(2)]
		[return: NotNullIfNotNull("value")]
		protected string CollapseWhitespace(string value)
		{
			if (value == null)
			{
				return null;
			}
			return value.Trim();
		}

		// Token: 0x06004107 RID: 16647 RVA: 0x001B77E4 File Offset: 0x001B63E4
		[NullableContext(2)]
		protected XmlNode ReadXmlNode(bool wrapped)
		{
			XmlNode result = null;
			if (wrapped)
			{
				if (this.ReadNull())
				{
					return null;
				}
				this._r.ReadStartElement();
				this._r.MoveToContent();
				if (this._r.NodeType != XmlNodeType.EndElement)
				{
					result = this.Document.ReadNode(this._r);
				}
				while (this._r.NodeType != XmlNodeType.EndElement)
				{
					this.UnknownNode(null);
				}
				this._r.ReadEndElement();
			}
			else
			{
				result = this.Document.ReadNode(this._r);
			}
			return result;
		}

		// Token: 0x06004108 RID: 16648 RVA: 0x001B7870 File Offset: 0x001B6470
		[NullableContext(2)]
		[return: NotNullIfNotNull("value")]
		protected static byte[] ToByteArrayBase64(string value)
		{
			return XmlCustomFormatter.ToByteArrayBase64(value);
		}

		// Token: 0x06004109 RID: 16649 RVA: 0x001B7878 File Offset: 0x001B6478
		[NullableContext(2)]
		protected byte[] ToByteArrayBase64(bool isNull)
		{
			if (isNull)
			{
				return null;
			}
			return this.ReadByteArray(true);
		}

		// Token: 0x0600410A RID: 16650 RVA: 0x001B7886 File Offset: 0x001B6486
		[NullableContext(2)]
		[return: NotNullIfNotNull("value")]
		protected static byte[] ToByteArrayHex(string value)
		{
			return XmlCustomFormatter.ToByteArrayHex(value);
		}

		// Token: 0x0600410B RID: 16651 RVA: 0x001B788E File Offset: 0x001B648E
		[NullableContext(2)]
		protected byte[] ToByteArrayHex(bool isNull)
		{
			if (isNull)
			{
				return null;
			}
			return this.ReadByteArray(false);
		}

		// Token: 0x0600410C RID: 16652 RVA: 0x001B789C File Offset: 0x001B649C
		protected int GetArrayLength(string name, string ns)
		{
			if (this.GetNullAttr())
			{
				return 0;
			}
			string attribute = this._r.GetAttribute(this._arrayTypeID, this._soapNsID);
			XmlSerializationReader.SoapArrayInfo soapArrayInfo = this.ParseArrayType(attribute);
			if (soapArrayInfo.dimensions != 1)
			{
				throw new InvalidOperationException(SR.Format(SR.XmlInvalidArrayDimentions, this.CurrentTag()));
			}
			XmlQualifiedName xmlQualifiedName = this.ToXmlQualifiedName(soapArrayInfo.qname, false);
			if (xmlQualifiedName.Name != name)
			{
				throw new InvalidOperationException(SR.Format(SR.XmlInvalidArrayTypeName, xmlQualifiedName.Name, name, this.CurrentTag()));
			}
			if (xmlQualifiedName.Namespace != ns)
			{
				throw new InvalidOperationException(SR.Format(SR.XmlInvalidArrayTypeNamespace, xmlQualifiedName.Namespace, ns, this.CurrentTag()));
			}
			return soapArrayInfo.length;
		}

		// Token: 0x0600410D RID: 16653 RVA: 0x001B795C File Offset: 0x001B655C
		private XmlSerializationReader.SoapArrayInfo ParseArrayType(string value)
		{
			if (value == null)
			{
				throw new ArgumentNullException(SR.Format(SR.XmlMissingArrayType, this.CurrentTag()));
			}
			if (value.Length == 0)
			{
				throw new ArgumentException(SR.Format(SR.XmlEmptyArrayType, this.CurrentTag()), "value");
			}
			char[] array = value.ToCharArray();
			int num = array.Length;
			XmlSerializationReader.SoapArrayInfo result = default(XmlSerializationReader.SoapArrayInfo);
			int num2 = num - 1;
			if (array[num2] != ']')
			{
				throw new ArgumentException(SR.XmlInvalidArraySyntax, "value");
			}
			num2--;
			while (num2 != -1 && array[num2] != '[')
			{
				if (array[num2] == ',')
				{
					throw new ArgumentException(SR.Format(SR.XmlInvalidArrayDimentions, this.CurrentTag()), "value");
				}
				num2--;
			}
			if (num2 == -1)
			{
				throw new ArgumentException(SR.XmlMismatchedArrayBrackets, "value");
			}
			int num3 = num - num2 - 2;
			if (num3 > 0)
			{
				string text = new string(array, num2 + 1, num3);
				try
				{
					result.length = int.Parse(text, CultureInfo.InvariantCulture);
					goto IL_10F;
				}
				catch (Exception ex)
				{
					if (ex is OutOfMemoryException)
					{
						throw;
					}
					throw new ArgumentException(SR.Format(SR.XmlInvalidArrayLength, text), "value");
				}
			}
			result.length = -1;
			IL_10F:
			num2--;
			result.jaggedDimensions = 0;
			while (num2 != -1 && array[num2] == ']')
			{
				num2--;
				if (num2 < 0)
				{
					throw new ArgumentException(SR.XmlMismatchedArrayBrackets, "value");
				}
				if (array[num2] == ',')
				{
					throw new ArgumentException(SR.Format(SR.XmlInvalidArrayDimentions, this.CurrentTag()), "value");
				}
				if (array[num2] != '[')
				{
					throw new ArgumentException(SR.XmlInvalidArraySyntax, "value");
				}
				num2--;
				result.jaggedDimensions++;
			}
			result.dimensions = 1;
			result.qname = new string(array, 0, num2 + 1);
			return result;
		}

		// Token: 0x0600410E RID: 16654 RVA: 0x001B7B1C File Offset: 0x001B671C
		private XmlSerializationReader.SoapArrayInfo ParseSoap12ArrayType(string itemType, string arraySize)
		{
			XmlSerializationReader.SoapArrayInfo soapArrayInfo = default(XmlSerializationReader.SoapArrayInfo);
			if (itemType != null && itemType.Length > 0)
			{
				soapArrayInfo.qname = itemType;
			}
			else
			{
				soapArrayInfo.qname = "";
			}
			string[] array;
			if (arraySize != null && arraySize.Length > 0)
			{
				array = arraySize.Split(null);
			}
			else
			{
				array = Array.Empty<string>();
			}
			soapArrayInfo.dimensions = 0;
			soapArrayInfo.length = -1;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].Length > 0)
				{
					if (array[i] == "*")
					{
						soapArrayInfo.dimensions++;
					}
					else
					{
						try
						{
							soapArrayInfo.length = int.Parse(array[i], CultureInfo.InvariantCulture);
							soapArrayInfo.dimensions++;
						}
						catch (Exception ex)
						{
							if (ex is OutOfMemoryException)
							{
								throw;
							}
							throw new ArgumentException(SR.Format(SR.XmlInvalidArrayLength, array[i]), "value");
						}
					}
				}
			}
			if (soapArrayInfo.dimensions == 0)
			{
				soapArrayInfo.dimensions = 1;
			}
			return soapArrayInfo;
		}

		// Token: 0x0600410F RID: 16655 RVA: 0x001B7C1C File Offset: 0x001B681C
		protected static DateTime ToDateTime(string value)
		{
			return XmlCustomFormatter.ToDateTime(value);
		}

		// Token: 0x06004110 RID: 16656 RVA: 0x001B7C24 File Offset: 0x001B6824
		protected static DateTime ToDate(string value)
		{
			return XmlCustomFormatter.ToDate(value);
		}

		// Token: 0x06004111 RID: 16657 RVA: 0x001B7C2C File Offset: 0x001B682C
		protected static DateTime ToTime(string value)
		{
			return XmlCustomFormatter.ToTime(value);
		}

		// Token: 0x06004112 RID: 16658 RVA: 0x001B7C34 File Offset: 0x001B6834
		protected static char ToChar(string value)
		{
			return XmlCustomFormatter.ToChar(value);
		}

		// Token: 0x06004113 RID: 16659 RVA: 0x001B7C3C File Offset: 0x001B683C
		protected static long ToEnum(string value, Hashtable h, string typeName)
		{
			return XmlCustomFormatter.ToEnum(value, h, typeName, true);
		}

		// Token: 0x06004114 RID: 16660 RVA: 0x001B7C47 File Offset: 0x001B6847
		[NullableContext(2)]
		[return: NotNullIfNotNull("value")]
		protected static string ToXmlName(string value)
		{
			return XmlCustomFormatter.ToXmlName(value);
		}

		// Token: 0x06004115 RID: 16661 RVA: 0x001B7C4F File Offset: 0x001B684F
		[NullableContext(2)]
		[return: NotNullIfNotNull("value")]
		protected static string ToXmlNCName(string value)
		{
			return XmlCustomFormatter.ToXmlNCName(value);
		}

		// Token: 0x06004116 RID: 16662 RVA: 0x001B7C57 File Offset: 0x001B6857
		[NullableContext(2)]
		[return: NotNullIfNotNull("value")]
		protected static string ToXmlNmToken(string value)
		{
			return XmlCustomFormatter.ToXmlNmToken(value);
		}

		// Token: 0x06004117 RID: 16663 RVA: 0x001B7C5F File Offset: 0x001B685F
		[NullableContext(2)]
		[return: NotNullIfNotNull("value")]
		protected static string ToXmlNmTokens(string value)
		{
			return XmlCustomFormatter.ToXmlNmTokens(value);
		}

		// Token: 0x06004118 RID: 16664 RVA: 0x001B7C67 File Offset: 0x001B6867
		protected XmlQualifiedName ToXmlQualifiedName([Nullable(2)] string value)
		{
			return this.ToXmlQualifiedName(value, this.DecodeName);
		}

		// Token: 0x06004119 RID: 16665 RVA: 0x001B7C78 File Offset: 0x001B6878
		internal XmlQualifiedName ToXmlQualifiedName(string value, bool decodeName)
		{
			int num = (value == null) ? -1 : value.LastIndexOf(':');
			string text = (num < 0) ? null : value.Substring(0, num);
			string text2 = value.Substring(num + 1);
			if (decodeName)
			{
				text = XmlConvert.DecodeName(text);
				text2 = XmlConvert.DecodeName(text2);
			}
			if (text == null || text.Length == 0)
			{
				return new XmlQualifiedName(this._r.NameTable.Add(value), this._r.LookupNamespace(string.Empty));
			}
			string text3 = this._r.LookupNamespace(text);
			if (text3 == null)
			{
				throw new InvalidOperationException(SR.Format(SR.XmlUndefinedAlias, text));
			}
			return new XmlQualifiedName(this._r.NameTable.Add(text2), text3);
		}

		// Token: 0x0600411A RID: 16666 RVA: 0x001B7D29 File Offset: 0x001B6929
		protected void UnknownAttribute([Nullable(2)] object o, XmlAttribute attr)
		{
			this.UnknownAttribute(o, attr, null);
		}

		// Token: 0x0600411B RID: 16667 RVA: 0x001B7D34 File Offset: 0x001B6934
		[NullableContext(2)]
		protected void UnknownAttribute(object o, [Nullable(1)] XmlAttribute attr, string qnames)
		{
			if (this._events.OnUnknownAttribute != null)
			{
				int lineNumber;
				int linePosition;
				this.GetCurrentPosition(out lineNumber, out linePosition);
				XmlAttributeEventArgs e = new XmlAttributeEventArgs(attr, lineNumber, linePosition, o, qnames);
				this._events.OnUnknownAttribute(this._events.sender, e);
			}
		}

		// Token: 0x0600411C RID: 16668 RVA: 0x001B7D7F File Offset: 0x001B697F
		protected void UnknownElement([Nullable(2)] object o, XmlElement elem)
		{
			this.UnknownElement(o, elem, null);
		}

		// Token: 0x0600411D RID: 16669 RVA: 0x001B7D8C File Offset: 0x001B698C
		[NullableContext(2)]
		protected void UnknownElement(object o, [Nullable(1)] XmlElement elem, string qnames)
		{
			if (this._events.OnUnknownElement != null)
			{
				int lineNumber;
				int linePosition;
				this.GetCurrentPosition(out lineNumber, out linePosition);
				XmlElementEventArgs e = new XmlElementEventArgs(elem, lineNumber, linePosition, o, qnames);
				this._events.OnUnknownElement(this._events.sender, e);
			}
		}

		// Token: 0x0600411E RID: 16670 RVA: 0x001B7DD7 File Offset: 0x001B69D7
		[NullableContext(2)]
		protected void UnknownNode(object o)
		{
			this.UnknownNode(o, null);
		}

		// Token: 0x0600411F RID: 16671 RVA: 0x001B7DE4 File Offset: 0x001B69E4
		[NullableContext(2)]
		protected void UnknownNode(object o, string qnames)
		{
			if (this._r.NodeType == XmlNodeType.None || this._r.NodeType == XmlNodeType.Whitespace)
			{
				this._r.Read();
				return;
			}
			if (this._r.NodeType == XmlNodeType.EndElement)
			{
				return;
			}
			if (this._events.OnUnknownNode != null)
			{
				this.UnknownNode(this.Document.ReadNode(this._r), o, qnames);
				return;
			}
			if (this._r.NodeType == XmlNodeType.Attribute && this._events.OnUnknownAttribute == null)
			{
				return;
			}
			if (this._r.NodeType == XmlNodeType.Element && this._events.OnUnknownElement == null)
			{
				this._r.Skip();
				return;
			}
			this.UnknownNode(this.Document.ReadNode(this._r), o, qnames);
		}

		// Token: 0x06004120 RID: 16672 RVA: 0x001B7EB0 File Offset: 0x001B6AB0
		private void UnknownNode(XmlNode unknownNode, object o, string qnames)
		{
			if (unknownNode == null)
			{
				return;
			}
			if (unknownNode.NodeType != XmlNodeType.None && unknownNode.NodeType != XmlNodeType.Whitespace && this._events.OnUnknownNode != null)
			{
				int lineNumber;
				int linePosition;
				this.GetCurrentPosition(out lineNumber, out linePosition);
				XmlNodeEventArgs e = new XmlNodeEventArgs(unknownNode, lineNumber, linePosition, o);
				this._events.OnUnknownNode(this._events.sender, e);
			}
			if (unknownNode.NodeType == XmlNodeType.Attribute)
			{
				this.UnknownAttribute(o, (XmlAttribute)unknownNode, qnames);
				return;
			}
			if (unknownNode.NodeType == XmlNodeType.Element)
			{
				this.UnknownElement(o, (XmlElement)unknownNode, qnames);
			}
		}

		// Token: 0x06004121 RID: 16673 RVA: 0x001B7F40 File Offset: 0x001B6B40
		private void GetCurrentPosition(out int lineNumber, out int linePosition)
		{
			if (this.Reader is IXmlLineInfo)
			{
				IXmlLineInfo xmlLineInfo = (IXmlLineInfo)this.Reader;
				lineNumber = xmlLineInfo.LineNumber;
				linePosition = xmlLineInfo.LinePosition;
				return;
			}
			lineNumber = (linePosition = -1);
		}

		// Token: 0x06004122 RID: 16674 RVA: 0x001B7F80 File Offset: 0x001B6B80
		[NullableContext(2)]
		protected void UnreferencedObject(string id, object o)
		{
			if (this._events.OnUnreferencedObject != null)
			{
				UnreferencedObjectEventArgs e = new UnreferencedObjectEventArgs(o, id);
				this._events.OnUnreferencedObject(this._events.sender, e);
			}
		}

		// Token: 0x06004123 RID: 16675 RVA: 0x001B7FC0 File Offset: 0x001B6BC0
		private string CurrentTag()
		{
			XmlNodeType nodeType = this._r.NodeType;
			switch (nodeType)
			{
			case XmlNodeType.Element:
				return string.Concat(new string[]
				{
					"<",
					this._r.LocalName,
					" xmlns='",
					this._r.NamespaceURI,
					"'>"
				});
			case XmlNodeType.Attribute:
			case XmlNodeType.EntityReference:
			case XmlNodeType.Entity:
				break;
			case XmlNodeType.Text:
				return this._r.Value;
			case XmlNodeType.CDATA:
				return "CDATA";
			case XmlNodeType.ProcessingInstruction:
				return "<?";
			case XmlNodeType.Comment:
				return "<--";
			default:
				if (nodeType == XmlNodeType.EndElement)
				{
					return ">";
				}
				break;
			}
			return "(unknown)";
		}

		// Token: 0x06004124 RID: 16676 RVA: 0x001B807F File Offset: 0x001B6C7F
		protected Exception CreateUnknownTypeException(XmlQualifiedName type)
		{
			return new InvalidOperationException(SR.Format(SR.XmlUnknownType, type.Name, type.Namespace, this.CurrentTag()));
		}

		// Token: 0x06004125 RID: 16677 RVA: 0x001B80A2 File Offset: 0x001B6CA2
		protected Exception CreateReadOnlyCollectionException(string name)
		{
			return new InvalidOperationException(SR.Format(SR.XmlReadOnlyCollection, name));
		}

		// Token: 0x06004126 RID: 16678 RVA: 0x001B80B4 File Offset: 0x001B6CB4
		protected Exception CreateAbstractTypeException(string name, [Nullable(2)] string ns)
		{
			return new InvalidOperationException(SR.Format(SR.XmlAbstractType, name, ns, this.CurrentTag()));
		}

		// Token: 0x06004127 RID: 16679 RVA: 0x001B80CD File Offset: 0x001B6CCD
		protected Exception CreateInaccessibleConstructorException(string typeName)
		{
			return new InvalidOperationException(SR.Format(SR.XmlConstructorInaccessible, typeName));
		}

		// Token: 0x06004128 RID: 16680 RVA: 0x001B80DF File Offset: 0x001B6CDF
		protected Exception CreateCtorHasSecurityException(string typeName)
		{
			return new InvalidOperationException(SR.Format(SR.XmlConstructorHasSecurityAttributes, typeName));
		}

		// Token: 0x06004129 RID: 16681 RVA: 0x001B80F1 File Offset: 0x001B6CF1
		protected Exception CreateUnknownNodeException()
		{
			return new InvalidOperationException(SR.Format(SR.XmlUnknownNode, this.CurrentTag()));
		}

		// Token: 0x0600412A RID: 16682 RVA: 0x001B8108 File Offset: 0x001B6D08
		protected Exception CreateUnknownConstantException([Nullable(2)] string value, Type enumType)
		{
			return new InvalidOperationException(SR.Format(SR.XmlUnknownConstant, value, enumType.Name));
		}

		// Token: 0x0600412B RID: 16683 RVA: 0x001B8120 File Offset: 0x001B6D20
		protected Exception CreateInvalidCastException(Type type, [Nullable(2)] object value)
		{
			return this.CreateInvalidCastException(type, value, null);
		}

		// Token: 0x0600412C RID: 16684 RVA: 0x001B812C File Offset: 0x001B6D2C
		protected Exception CreateInvalidCastException(Type type, [Nullable(2)] object value, [Nullable(2)] string id)
		{
			if (value == null)
			{
				return new InvalidCastException(SR.Format(SR.XmlInvalidNullCast, type.FullName));
			}
			if (id == null)
			{
				return new InvalidCastException(SR.Format(SR.XmlInvalidCast, value.GetType().FullName, type.FullName));
			}
			return new InvalidCastException(SR.Format(SR.XmlInvalidCastWithId, value.GetType().FullName, type.FullName, id));
		}

		// Token: 0x0600412D RID: 16685 RVA: 0x001B8197 File Offset: 0x001B6D97
		[NullableContext(2)]
		[return: Nullable(1)]
		protected Exception CreateBadDerivationException(string xsdDerived, string nsDerived, string xsdBase, string nsBase, string clrDerived, string clrBase)
		{
			return new InvalidOperationException(SR.Format(SR.XmlSerializableBadDerivation, new object[]
			{
				xsdDerived,
				nsDerived,
				xsdBase,
				nsBase,
				clrDerived,
				clrBase
			}));
		}

		// Token: 0x0600412E RID: 16686 RVA: 0x001B81C9 File Offset: 0x001B6DC9
		[NullableContext(2)]
		[return: Nullable(1)]
		protected Exception CreateMissingIXmlSerializableType(string name, string ns, string clrType)
		{
			return new InvalidOperationException(SR.Format(SR.XmlSerializableMissingClrType, new object[]
			{
				name,
				ns,
				typeof(XmlIncludeAttribute).Name,
				clrType
			}));
		}

		// Token: 0x0600412F RID: 16687 RVA: 0x001B8200 File Offset: 0x001B6E00
		protected Array EnsureArrayIndex([Nullable(2)] Array a, int index, Type elementType)
		{
			if (a == null)
			{
				return Array.CreateInstance(elementType, 32);
			}
			if (index < a.Length)
			{
				return a;
			}
			Array array = Array.CreateInstance(elementType, a.Length * 2);
			Array.Copy(a, array, index);
			return array;
		}

		// Token: 0x06004130 RID: 16688 RVA: 0x001B823C File Offset: 0x001B6E3C
		[NullableContext(2)]
		protected Array ShrinkArray(Array a, int length, [Nullable(1)] Type elementType, bool isNullable)
		{
			if (a == null)
			{
				if (isNullable)
				{
					return null;
				}
				return Array.CreateInstance(elementType, 0);
			}
			else
			{
				if (a.Length == length)
				{
					return a;
				}
				Array array = Array.CreateInstance(elementType, length);
				Array.Copy(a, array, length);
				return array;
			}
		}

		// Token: 0x06004131 RID: 16689 RVA: 0x001B8276 File Offset: 0x001B6E76
		[NullableContext(2)]
		[return: NotNullIfNotNull("value")]
		protected string ReadString(string value)
		{
			return this.ReadString(value, false);
		}

		// Token: 0x06004132 RID: 16690 RVA: 0x001B8280 File Offset: 0x001B6E80
		[NullableContext(2)]
		[return: NotNullIfNotNull("value")]
		protected string ReadString(string value, bool trim)
		{
			string text = this._r.ReadString();
			if (text != null && trim)
			{
				text = text.Trim();
			}
			if (value == null || value.Length == 0)
			{
				return text;
			}
			return value + text;
		}

		// Token: 0x06004133 RID: 16691 RVA: 0x001B82BC File Offset: 0x001B6EBC
		protected IXmlSerializable ReadSerializable(IXmlSerializable serializable)
		{
			return this.ReadSerializable(serializable, false);
		}

		// Token: 0x06004134 RID: 16692 RVA: 0x001B82C8 File Offset: 0x001B6EC8
		protected IXmlSerializable ReadSerializable(IXmlSerializable serializable, bool wrappedAny)
		{
			string b = null;
			string b2 = null;
			if (wrappedAny)
			{
				b = this._r.LocalName;
				b2 = this._r.NamespaceURI;
				this._r.Read();
				this._r.MoveToContent();
			}
			serializable.ReadXml(this._r);
			if (wrappedAny)
			{
				while (this._r.NodeType == XmlNodeType.Whitespace)
				{
					this._r.Skip();
				}
				if (this._r.NodeType == XmlNodeType.None)
				{
					this._r.Skip();
				}
				if (this._r.NodeType == XmlNodeType.EndElement && this._r.LocalName == b && this._r.NamespaceURI == b2)
				{
					this.Reader.Read();
				}
			}
			return serializable;
		}

		// Token: 0x06004135 RID: 16693 RVA: 0x001B8394 File Offset: 0x001B6F94
		[NullableContext(2)]
		protected bool ReadReference([NotNullWhen(true)] out string fixupReference)
		{
			string text = this._soap12 ? this._r.GetAttribute("ref", "http://www.w3.org/2003/05/soap-encoding") : this._r.GetAttribute("href");
			if (text == null)
			{
				fixupReference = null;
				return false;
			}
			if (!this._soap12)
			{
				if (!text.StartsWith('#'))
				{
					throw new InvalidOperationException(SR.Format(SR.XmlMissingHref, text));
				}
				fixupReference = text.Substring(1);
			}
			else
			{
				fixupReference = text;
			}
			if (this._r.IsEmptyElement)
			{
				this._r.Skip();
			}
			else
			{
				this._r.ReadStartElement();
				this.ReadEndElement();
			}
			return true;
		}

		// Token: 0x06004136 RID: 16694 RVA: 0x001B8438 File Offset: 0x001B7038
		[NullableContext(2)]
		protected void AddTarget(string id, object o)
		{
			if (id == null)
			{
				if (this._targetsWithoutIds == null)
				{
					this._targetsWithoutIds = new ArrayList();
				}
				if (o != null)
				{
					this._targetsWithoutIds.Add(o);
					return;
				}
			}
			else
			{
				if (this._targets == null)
				{
					this._targets = new Hashtable();
				}
				if (!this._targets.Contains(id))
				{
					this._targets.Add(id, o);
				}
			}
		}

		// Token: 0x06004137 RID: 16695 RVA: 0x001B849A File Offset: 0x001B709A
		[NullableContext(2)]
		protected void AddFixup(XmlSerializationReader.Fixup fixup)
		{
			if (this._fixups == null)
			{
				this._fixups = new ArrayList();
			}
			this._fixups.Add(fixup);
		}

		// Token: 0x06004138 RID: 16696 RVA: 0x001B84BC File Offset: 0x001B70BC
		[NullableContext(2)]
		protected void AddFixup(XmlSerializationReader.CollectionFixup fixup)
		{
			if (this._collectionFixups == null)
			{
				this._collectionFixups = new ArrayList();
			}
			this._collectionFixups.Add(fixup);
		}

		// Token: 0x06004139 RID: 16697 RVA: 0x001B84E0 File Offset: 0x001B70E0
		protected object GetTarget(string id)
		{
			object obj = (this._targets != null) ? this._targets[id] : null;
			if (obj == null)
			{
				throw new InvalidOperationException(SR.Format(SR.XmlInvalidHref, id));
			}
			this.Referenced(obj);
			return obj;
		}

		// Token: 0x0600413A RID: 16698 RVA: 0x001B8521 File Offset: 0x001B7121
		[NullableContext(2)]
		protected void Referenced(object o)
		{
			if (o == null)
			{
				return;
			}
			if (this._referencedTargets == null)
			{
				this._referencedTargets = new Hashtable();
			}
			this._referencedTargets[o] = o;
		}

		// Token: 0x0600413B RID: 16699 RVA: 0x001B8548 File Offset: 0x001B7148
		private void HandleUnreferencedObjects()
		{
			if (this._targets != null)
			{
				foreach (object obj in this._targets)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					if (this._referencedTargets == null || !this._referencedTargets.Contains(dictionaryEntry.Value))
					{
						this.UnreferencedObject((string)dictionaryEntry.Key, dictionaryEntry.Value);
					}
				}
			}
			if (this._targetsWithoutIds != null)
			{
				foreach (object obj2 in this._targetsWithoutIds)
				{
					if (this._referencedTargets == null || !this._referencedTargets.Contains(obj2))
					{
						this.UnreferencedObject(null, obj2);
					}
				}
			}
		}

		// Token: 0x0600413C RID: 16700 RVA: 0x001B863C File Offset: 0x001B723C
		private void DoFixups()
		{
			if (this._fixups == null)
			{
				return;
			}
			for (int i = 0; i < this._fixups.Count; i++)
			{
				XmlSerializationReader.Fixup fixup = (XmlSerializationReader.Fixup)this._fixups[i];
				fixup.Callback(fixup);
			}
			if (this._collectionFixups == null)
			{
				return;
			}
			for (int j = 0; j < this._collectionFixups.Count; j++)
			{
				XmlSerializationReader.CollectionFixup collectionFixup = (XmlSerializationReader.CollectionFixup)this._collectionFixups[j];
				collectionFixup.Callback(collectionFixup.Collection, collectionFixup.CollectionItems);
			}
		}

		// Token: 0x0600413D RID: 16701 RVA: 0x001B86D0 File Offset: 0x001B72D0
		protected void FixupArrayRefs(object fixup)
		{
			XmlSerializationReader.Fixup fixup2 = (XmlSerializationReader.Fixup)fixup;
			Array array = (Array)fixup2.Source;
			for (int i = 0; i < array.Length; i++)
			{
				string text = fixup2.Ids[i];
				if (text != null)
				{
					object target = this.GetTarget(text);
					try
					{
						array.SetValue(target, i);
					}
					catch (InvalidCastException)
					{
						throw new InvalidOperationException(SR.Format(SR.XmlInvalidArrayRef, text, target.GetType().FullName, i.ToString(CultureInfo.InvariantCulture)));
					}
				}
			}
		}

		// Token: 0x0600413E RID: 16702 RVA: 0x001B875C File Offset: 0x001B735C
		private object ReadArray(string typeName, string typeNs)
		{
			Type type = null;
			XmlSerializationReader.SoapArrayInfo soapArrayInfo;
			if (this._soap12)
			{
				string attribute = this._r.GetAttribute(this._itemTypeID, this._soap12NsID);
				string attribute2 = this._r.GetAttribute(this._arraySizeID, this._soap12NsID);
				Type type2 = (Type)this._types[new XmlQualifiedName(typeName, typeNs)];
				if (attribute == null && attribute2 == null && (type2 == null || !type2.IsArray))
				{
					return null;
				}
				soapArrayInfo = this.ParseSoap12ArrayType(attribute, attribute2);
				if (type2 != null)
				{
					type = TypeScope.GetArrayElementType(type2, null);
				}
			}
			else
			{
				string attribute3 = this._r.GetAttribute(this._arrayTypeID, this._soapNsID);
				if (attribute3 == null)
				{
					return null;
				}
				soapArrayInfo = this.ParseArrayType(attribute3);
			}
			if (soapArrayInfo.dimensions != 1)
			{
				throw new InvalidOperationException(SR.Format(SR.XmlInvalidArrayDimentions, this.CurrentTag()));
			}
			Type type3 = null;
			XmlQualifiedName xmlQualifiedName = new XmlQualifiedName(this._urTypeID, this._schemaNsID);
			XmlQualifiedName xmlQualifiedName2;
			if (soapArrayInfo.qname.Length > 0)
			{
				xmlQualifiedName2 = this.ToXmlQualifiedName(soapArrayInfo.qname, false);
				type3 = (Type)this._types[xmlQualifiedName2];
			}
			else
			{
				xmlQualifiedName2 = xmlQualifiedName;
			}
			if (this._soap12 && type3 == typeof(object))
			{
				type3 = null;
			}
			bool flag;
			if (type3 == null)
			{
				if (!this._soap12)
				{
					type3 = this.GetPrimitiveType(xmlQualifiedName2, true);
					flag = true;
				}
				else
				{
					if (xmlQualifiedName2 != xmlQualifiedName)
					{
						type3 = this.GetPrimitiveType(xmlQualifiedName2, false);
					}
					if (type3 != null)
					{
						flag = true;
					}
					else if (type == null)
					{
						type3 = typeof(object);
						flag = false;
					}
					else
					{
						type3 = type;
						XmlQualifiedName xmlQualifiedName3 = (XmlQualifiedName)this._typesReverse[type3];
						if (xmlQualifiedName3 == null)
						{
							xmlQualifiedName3 = XmlSerializationWriter.GetPrimitiveTypeNameInternal(type3);
							flag = true;
						}
						else
						{
							flag = type3.IsPrimitive;
						}
						if (xmlQualifiedName3 != null)
						{
							xmlQualifiedName2 = xmlQualifiedName3;
						}
					}
				}
			}
			else
			{
				flag = type3.IsPrimitive;
			}
			if (!this._soap12 && soapArrayInfo.jaggedDimensions > 0)
			{
				for (int i = 0; i < soapArrayInfo.jaggedDimensions; i++)
				{
					type3 = type3.MakeArrayType();
				}
			}
			if (this._r.IsEmptyElement)
			{
				this._r.Skip();
				return Array.CreateInstance(type3, 0);
			}
			this._r.ReadStartElement();
			this._r.MoveToContent();
			int num = 0;
			Array array = null;
			if (type3.IsValueType)
			{
				if (!flag && !type3.IsEnum)
				{
					throw new NotSupportedException(SR.Format(SR.XmlRpcArrayOfValueTypes, type3.FullName));
				}
				while (this._r.NodeType != XmlNodeType.EndElement)
				{
					array = this.EnsureArrayIndex(array, num, type3);
					array.SetValue(this.ReadReferencedElement(xmlQualifiedName2.Name, xmlQualifiedName2.Namespace), num);
					num++;
					this._r.MoveToContent();
				}
				array = this.ShrinkArray(array, num, type3, false);
			}
			else
			{
				string[] array2 = null;
				int num2 = 0;
				while (this._r.NodeType != XmlNodeType.EndElement)
				{
					array = this.EnsureArrayIndex(array, num, type3);
					array2 = (string[])this.EnsureArrayIndex(array2, num2, typeof(string));
					string name;
					string ns;
					if (this._r.NamespaceURI.Length != 0)
					{
						name = this._r.LocalName;
						if (this._r.NamespaceURI == this._soapNsID)
						{
							ns = "http://www.w3.org/2001/XMLSchema";
						}
						else
						{
							ns = this._r.NamespaceURI;
						}
					}
					else
					{
						name = xmlQualifiedName2.Name;
						ns = xmlQualifiedName2.Namespace;
					}
					array.SetValue(this.ReadReferencingElement(name, ns, out array2[num2]), num);
					num++;
					num2++;
					this._r.MoveToContent();
				}
				if (this._soap12 && type3 == typeof(object))
				{
					Type type4 = null;
					for (int j = 0; j < num; j++)
					{
						object value = array.GetValue(j);
						if (value != null)
						{
							Type type5 = value.GetType();
							if (type5.IsValueType)
							{
								type4 = null;
								break;
							}
							if (type4 == null || type5.IsAssignableFrom(type4))
							{
								type4 = type5;
							}
							else if (!type4.IsAssignableFrom(type5))
							{
								type4 = null;
								break;
							}
						}
					}
					if (type4 != null)
					{
						type3 = type4;
					}
				}
				array2 = (string[])this.ShrinkArray(array2, num2, typeof(string), false);
				array = this.ShrinkArray(array, num, type3, false);
				XmlSerializationReader.Fixup fixup = new XmlSerializationReader.Fixup(array, new XmlSerializationFixupCallback(this.FixupArrayRefs), array2);
				this.AddFixup(fixup);
			}
			this.ReadEndElement();
			return array;
		}

		// Token: 0x0600413F RID: 16703
		protected abstract void InitCallbacks();

		// Token: 0x06004140 RID: 16704 RVA: 0x001B8C0C File Offset: 0x001B780C
		protected void ReadReferencedElements()
		{
			this._r.MoveToContent();
			while (this._r.NodeType != XmlNodeType.EndElement && this._r.NodeType != XmlNodeType.None)
			{
				string text;
				this.ReadReferencingElement(null, null, true, out text);
				this._r.MoveToContent();
			}
			this.DoFixups();
			this.HandleUnreferencedObjects();
		}

		// Token: 0x06004141 RID: 16705 RVA: 0x001B8C67 File Offset: 0x001B7867
		[NullableContext(2)]
		protected object ReadReferencedElement()
		{
			return this.ReadReferencedElement(null, null);
		}

		// Token: 0x06004142 RID: 16706 RVA: 0x001B8C74 File Offset: 0x001B7874
		[NullableContext(2)]
		protected object ReadReferencedElement(string name, string ns)
		{
			string text;
			return this.ReadReferencingElement(name, ns, out text);
		}

		// Token: 0x06004143 RID: 16707 RVA: 0x001B8C8B File Offset: 0x001B788B
		[NullableContext(2)]
		protected object ReadReferencingElement(out string fixupReference)
		{
			return this.ReadReferencingElement(null, null, out fixupReference);
		}

		// Token: 0x06004144 RID: 16708 RVA: 0x001B8C96 File Offset: 0x001B7896
		[NullableContext(2)]
		protected object ReadReferencingElement(string name, string ns, out string fixupReference)
		{
			return this.ReadReferencingElement(name, ns, false, out fixupReference);
		}

		// Token: 0x06004145 RID: 16709 RVA: 0x001B8CA4 File Offset: 0x001B78A4
		[NullableContext(2)]
		[MemberNotNull("_callbacks")]
		protected object ReadReferencingElement(string name, string ns, bool elementCanBeType, out string fixupReference)
		{
			this.EnsureCallbackTables();
			this._r.MoveToContent();
			if (this.ReadReference(out fixupReference))
			{
				return null;
			}
			if (this.ReadNull())
			{
				return null;
			}
			string id = this._soap12 ? this._r.GetAttribute("id", "http://www.w3.org/2003/05/soap-encoding") : this._r.GetAttribute("id", null);
			object obj;
			if ((obj = this.ReadArray(name, ns)) == null)
			{
				XmlQualifiedName xmlQualifiedName = this.GetXsiType();
				if (xmlQualifiedName == null)
				{
					if (name == null)
					{
						xmlQualifiedName = new XmlQualifiedName(this._r.NameTable.Add(this._r.LocalName), this._r.NameTable.Add(this._r.NamespaceURI));
					}
					else
					{
						xmlQualifiedName = new XmlQualifiedName(this._r.NameTable.Add(name), this._r.NameTable.Add(ns));
					}
				}
				XmlSerializationReadCallback xmlSerializationReadCallback = (XmlSerializationReadCallback)this._callbacks[xmlQualifiedName];
				if (xmlSerializationReadCallback != null)
				{
					obj = xmlSerializationReadCallback();
				}
				else
				{
					obj = this.ReadTypedPrimitive(xmlQualifiedName, elementCanBeType);
				}
			}
			this.AddTarget(id, obj);
			return obj;
		}

		// Token: 0x06004146 RID: 16710 RVA: 0x001B8DC4 File Offset: 0x001B79C4
		[MemberNotNull("_callbacks")]
		internal void EnsureCallbackTables()
		{
			if (this._callbacks == null)
			{
				this._callbacks = new Hashtable();
				this._types = new Hashtable();
				XmlQualifiedName xmlQualifiedName = new XmlQualifiedName(this._urTypeID, this._r.NameTable.Add("http://www.w3.org/2001/XMLSchema"));
				this._types.Add(xmlQualifiedName, typeof(object));
				this._typesReverse = new Hashtable();
				this._typesReverse.Add(typeof(object), xmlQualifiedName);
				this.InitCallbacks();
			}
		}

		// Token: 0x06004147 RID: 16711 RVA: 0x001B8E50 File Offset: 0x001B7A50
		protected void AddReadCallback(string name, string ns, Type type, XmlSerializationReadCallback read)
		{
			XmlQualifiedName xmlQualifiedName = new XmlQualifiedName(this._r.NameTable.Add(name), this._r.NameTable.Add(ns));
			this._callbacks[xmlQualifiedName] = read;
			this._types[xmlQualifiedName] = type;
			this._typesReverse[type] = xmlQualifiedName;
		}

		// Token: 0x06004148 RID: 16712 RVA: 0x001B8EB0 File Offset: 0x001B7AB0
		protected void ReadEndElement()
		{
			while (this._r.NodeType == XmlNodeType.Whitespace)
			{
				this._r.Skip();
			}
			if (this._r.NodeType == XmlNodeType.None)
			{
				this._r.Skip();
				return;
			}
			this._r.ReadEndElement();
		}

		// Token: 0x06004149 RID: 16713 RVA: 0x001B8F00 File Offset: 0x001B7B00
		private object ReadXmlNodes(bool elementCanBeType)
		{
			ArrayList arrayList = new ArrayList();
			string localName = this.Reader.LocalName;
			string namespaceURI = this.Reader.NamespaceURI;
			string name = this.Reader.Name;
			string text = null;
			string text2 = null;
			int num = 0;
			int num2 = -1;
			int num3 = -1;
			XmlNode xmlNode;
			if (this.Reader.NodeType == XmlNodeType.Attribute)
			{
				XmlAttribute xmlAttribute = this.Document.CreateAttribute(name, namespaceURI);
				xmlAttribute.Value = this.Reader.Value;
				xmlNode = xmlAttribute;
			}
			else
			{
				xmlNode = this.Document.CreateElement(name, namespaceURI);
			}
			this.GetCurrentPosition(out num2, out num3);
			XmlElement xmlElement = xmlNode as XmlElement;
			while (this.Reader.MoveToNextAttribute())
			{
				if (this.IsXmlnsAttribute(this.Reader.Name) || (this.Reader.Name == "id" && (!this._soap12 || this.Reader.NamespaceURI == "http://www.w3.org/2003/05/soap-encoding")))
				{
					num++;
				}
				if (this.Reader.LocalName == this._typeID && (this.Reader.NamespaceURI == this._instanceNsID || this.Reader.NamespaceURI == this._instanceNs2000ID || this.Reader.NamespaceURI == this._instanceNs1999ID))
				{
					string value = this.Reader.Value;
					int num4 = value.LastIndexOf(':');
					text = ((num4 >= 0) ? value.Substring(num4 + 1) : value);
					text2 = this.Reader.LookupNamespace((num4 >= 0) ? value.Substring(0, num4) : "");
				}
				XmlAttribute xmlAttribute2 = (XmlAttribute)this.Document.ReadNode(this._r);
				arrayList.Add(xmlAttribute2);
				if (xmlElement != null)
				{
					xmlElement.SetAttributeNode(xmlAttribute2);
				}
			}
			if (elementCanBeType && text == null)
			{
				text = localName;
				text2 = namespaceURI;
				XmlAttribute xmlAttribute3 = this.Document.CreateAttribute(this._typeID, this._instanceNsID);
				xmlAttribute3.Value = name;
				arrayList.Add(xmlAttribute3);
			}
			if (text == "anyType" && (text2 == this._schemaNsID || text2 == this._schemaNs1999ID || text2 == this._schemaNs2000ID))
			{
				num++;
			}
			this.Reader.MoveToElement();
			if (this.Reader.IsEmptyElement)
			{
				this.Reader.Skip();
			}
			else
			{
				this.Reader.ReadStartElement();
				this.Reader.MoveToContent();
				while (this.Reader.NodeType != XmlNodeType.EndElement)
				{
					XmlNode xmlNode2 = this.Document.ReadNode(this._r);
					arrayList.Add(xmlNode2);
					if (xmlElement != null)
					{
						xmlElement.AppendChild(xmlNode2);
					}
					this.Reader.MoveToContent();
				}
				this.ReadEndElement();
			}
			if (arrayList.Count <= num)
			{
				return new object();
			}
			XmlNode[] result = (XmlNode[])arrayList.ToArray(typeof(XmlNode));
			this.UnknownNode(xmlNode, null, null);
			return result;
		}

		// Token: 0x0600414A RID: 16714 RVA: 0x00070D8A File Offset: 0x0006F98A
		protected void CheckReaderCount(ref int whileIterations, ref int readerCount)
		{
		}

		// Token: 0x040022E6 RID: 8934
		private XmlReader _r;

		// Token: 0x040022E7 RID: 8935
		private XmlDocument _d;

		// Token: 0x040022E8 RID: 8936
		private Hashtable _callbacks;

		// Token: 0x040022E9 RID: 8937
		private Hashtable _types;

		// Token: 0x040022EA RID: 8938
		private Hashtable _typesReverse;

		// Token: 0x040022EB RID: 8939
		private XmlDeserializationEvents _events;

		// Token: 0x040022EC RID: 8940
		private Hashtable _targets;

		// Token: 0x040022ED RID: 8941
		private Hashtable _referencedTargets;

		// Token: 0x040022EE RID: 8942
		private ArrayList _targetsWithoutIds;

		// Token: 0x040022EF RID: 8943
		private ArrayList _fixups;

		// Token: 0x040022F0 RID: 8944
		private ArrayList _collectionFixups;

		// Token: 0x040022F1 RID: 8945
		private bool _soap12;

		// Token: 0x040022F2 RID: 8946
		private bool _isReturnValue;

		// Token: 0x040022F3 RID: 8947
		private bool _decodeName = true;

		// Token: 0x040022F4 RID: 8948
		private string _schemaNsID;

		// Token: 0x040022F5 RID: 8949
		private string _schemaNs1999ID;

		// Token: 0x040022F6 RID: 8950
		private string _schemaNs2000ID;

		// Token: 0x040022F7 RID: 8951
		private string _schemaNonXsdTypesNsID;

		// Token: 0x040022F8 RID: 8952
		private string _instanceNsID;

		// Token: 0x040022F9 RID: 8953
		private string _instanceNs2000ID;

		// Token: 0x040022FA RID: 8954
		private string _instanceNs1999ID;

		// Token: 0x040022FB RID: 8955
		private string _soapNsID;

		// Token: 0x040022FC RID: 8956
		private string _soap12NsID;

		// Token: 0x040022FD RID: 8957
		private string _schemaID;

		// Token: 0x040022FE RID: 8958
		private string _wsdlNsID;

		// Token: 0x040022FF RID: 8959
		private string _wsdlArrayTypeID;

		// Token: 0x04002300 RID: 8960
		private string _nullID;

		// Token: 0x04002301 RID: 8961
		private string _nilID;

		// Token: 0x04002302 RID: 8962
		private string _typeID;

		// Token: 0x04002303 RID: 8963
		private string _arrayTypeID;

		// Token: 0x04002304 RID: 8964
		private string _itemTypeID;

		// Token: 0x04002305 RID: 8965
		private string _arraySizeID;

		// Token: 0x04002306 RID: 8966
		private string _arrayID;

		// Token: 0x04002307 RID: 8967
		private string _urTypeID;

		// Token: 0x04002308 RID: 8968
		private string _stringID;

		// Token: 0x04002309 RID: 8969
		private string _intID;

		// Token: 0x0400230A RID: 8970
		private string _booleanID;

		// Token: 0x0400230B RID: 8971
		private string _shortID;

		// Token: 0x0400230C RID: 8972
		private string _longID;

		// Token: 0x0400230D RID: 8973
		private string _floatID;

		// Token: 0x0400230E RID: 8974
		private string _doubleID;

		// Token: 0x0400230F RID: 8975
		private string _decimalID;

		// Token: 0x04002310 RID: 8976
		private string _dateTimeID;

		// Token: 0x04002311 RID: 8977
		private string _qnameID;

		// Token: 0x04002312 RID: 8978
		private string _dateID;

		// Token: 0x04002313 RID: 8979
		private string _timeID;

		// Token: 0x04002314 RID: 8980
		private string _hexBinaryID;

		// Token: 0x04002315 RID: 8981
		private string _base64BinaryID;

		// Token: 0x04002316 RID: 8982
		private string _base64ID;

		// Token: 0x04002317 RID: 8983
		private string _unsignedByteID;

		// Token: 0x04002318 RID: 8984
		private string _byteID;

		// Token: 0x04002319 RID: 8985
		private string _unsignedShortID;

		// Token: 0x0400231A RID: 8986
		private string _unsignedIntID;

		// Token: 0x0400231B RID: 8987
		private string _unsignedLongID;

		// Token: 0x0400231C RID: 8988
		private string _oldDecimalID;

		// Token: 0x0400231D RID: 8989
		private string _oldTimeInstantID;

		// Token: 0x0400231E RID: 8990
		private string _anyURIID;

		// Token: 0x0400231F RID: 8991
		private string _durationID;

		// Token: 0x04002320 RID: 8992
		private string _ENTITYID;

		// Token: 0x04002321 RID: 8993
		private string _ENTITIESID;

		// Token: 0x04002322 RID: 8994
		private string _gDayID;

		// Token: 0x04002323 RID: 8995
		private string _gMonthID;

		// Token: 0x04002324 RID: 8996
		private string _gMonthDayID;

		// Token: 0x04002325 RID: 8997
		private string _gYearID;

		// Token: 0x04002326 RID: 8998
		private string _gYearMonthID;

		// Token: 0x04002327 RID: 8999
		private string _IDID;

		// Token: 0x04002328 RID: 9000
		private string _IDREFID;

		// Token: 0x04002329 RID: 9001
		private string _IDREFSID;

		// Token: 0x0400232A RID: 9002
		private string _integerID;

		// Token: 0x0400232B RID: 9003
		private string _languageID;

		// Token: 0x0400232C RID: 9004
		private string _nameID;

		// Token: 0x0400232D RID: 9005
		private string _NCNameID;

		// Token: 0x0400232E RID: 9006
		private string _NMTOKENID;

		// Token: 0x0400232F RID: 9007
		private string _NMTOKENSID;

		// Token: 0x04002330 RID: 9008
		private string _negativeIntegerID;

		// Token: 0x04002331 RID: 9009
		private string _nonPositiveIntegerID;

		// Token: 0x04002332 RID: 9010
		private string _nonNegativeIntegerID;

		// Token: 0x04002333 RID: 9011
		private string _normalizedStringID;

		// Token: 0x04002334 RID: 9012
		private string _NOTATIONID;

		// Token: 0x04002335 RID: 9013
		private string _positiveIntegerID;

		// Token: 0x04002336 RID: 9014
		private string _tokenID;

		// Token: 0x04002337 RID: 9015
		private string _charID;

		// Token: 0x04002338 RID: 9016
		private string _guidID;

		// Token: 0x04002339 RID: 9017
		private string _timeSpanID;

		// Token: 0x02000633 RID: 1587
		private struct SoapArrayInfo
		{
			// Token: 0x0400233A RID: 9018
			public string qname;

			// Token: 0x0400233B RID: 9019
			public int dimensions;

			// Token: 0x0400233C RID: 9020
			public int length;

			// Token: 0x0400233D RID: 9021
			public int jaggedDimensions;
		}

		// Token: 0x02000634 RID: 1588
		[NullableContext(2)]
		[Nullable(0)]
		protected class Fixup
		{
			// Token: 0x0600414C RID: 16716 RVA: 0x001B9208 File Offset: 0x001B7E08
			[NullableContext(1)]
			public Fixup([Nullable(2)] object o, XmlSerializationFixupCallback callback, int count) : this(o, callback, new string[count])
			{
			}

			// Token: 0x0600414D RID: 16717 RVA: 0x001B9218 File Offset: 0x001B7E18
			public Fixup(object o, [Nullable(1)] XmlSerializationFixupCallback callback, string[] ids)
			{
				this._callback = callback;
				this.Source = o;
				this._ids = ids;
			}

			// Token: 0x1700101F RID: 4127
			// (get) Token: 0x0600414E RID: 16718 RVA: 0x001B9235 File Offset: 0x001B7E35
			[Nullable(1)]
			public XmlSerializationFixupCallback Callback
			{
				[NullableContext(1)]
				get
				{
					return this._callback;
				}
			}

			// Token: 0x17001020 RID: 4128
			// (get) Token: 0x0600414F RID: 16719 RVA: 0x001B923D File Offset: 0x001B7E3D
			// (set) Token: 0x06004150 RID: 16720 RVA: 0x001B9245 File Offset: 0x001B7E45
			public object Source
			{
				get
				{
					return this._source;
				}
				set
				{
					this._source = value;
				}
			}

			// Token: 0x17001021 RID: 4129
			// (get) Token: 0x06004151 RID: 16721 RVA: 0x001B924E File Offset: 0x001B7E4E
			public string[] Ids
			{
				get
				{
					return this._ids;
				}
			}

			// Token: 0x0400233E RID: 9022
			private readonly XmlSerializationFixupCallback _callback;

			// Token: 0x0400233F RID: 9023
			private object _source;

			// Token: 0x04002340 RID: 9024
			private readonly string[] _ids;
		}

		// Token: 0x02000635 RID: 1589
		[Nullable(0)]
		protected class CollectionFixup
		{
			// Token: 0x06004152 RID: 16722 RVA: 0x001B9256 File Offset: 0x001B7E56
			public CollectionFixup([Nullable(2)] object collection, XmlSerializationCollectionFixupCallback callback, object collectionItems)
			{
				this._callback = callback;
				this._collection = collection;
				this._collectionItems = collectionItems;
			}

			// Token: 0x17001022 RID: 4130
			// (get) Token: 0x06004153 RID: 16723 RVA: 0x001B9273 File Offset: 0x001B7E73
			public XmlSerializationCollectionFixupCallback Callback
			{
				get
				{
					return this._callback;
				}
			}

			// Token: 0x17001023 RID: 4131
			// (get) Token: 0x06004154 RID: 16724 RVA: 0x001B927B File Offset: 0x001B7E7B
			[Nullable(2)]
			public object Collection
			{
				[NullableContext(2)]
				get
				{
					return this._collection;
				}
			}

			// Token: 0x17001024 RID: 4132
			// (get) Token: 0x06004155 RID: 16725 RVA: 0x001B9283 File Offset: 0x001B7E83
			public object CollectionItems
			{
				get
				{
					return this._collectionItems;
				}
			}

			// Token: 0x04002341 RID: 9025
			private readonly XmlSerializationCollectionFixupCallback _callback;

			// Token: 0x04002342 RID: 9026
			private readonly object _collection;

			// Token: 0x04002343 RID: 9027
			private readonly object _collectionItems;
		}
	}
}
