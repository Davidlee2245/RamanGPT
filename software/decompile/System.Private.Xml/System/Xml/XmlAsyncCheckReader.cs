using System;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x02000139 RID: 313
	internal class XmlAsyncCheckReader : XmlReader
	{
		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06000D96 RID: 3478 RVA: 0x000A2749 File Offset: 0x000A1349
		internal XmlReader CoreReader
		{
			get
			{
				return this._coreReader;
			}
		}

		// Token: 0x06000D97 RID: 3479 RVA: 0x000A2754 File Offset: 0x000A1354
		public static XmlAsyncCheckReader CreateAsyncCheckWrapper(XmlReader reader)
		{
			if (reader is IXmlLineInfo)
			{
				if (!(reader is IXmlNamespaceResolver))
				{
					return new XmlAsyncCheckReaderWithLineInfo(reader);
				}
				if (reader is IXmlSchemaInfo)
				{
					return new XmlAsyncCheckReaderWithLineInfoNSSchema(reader);
				}
				return new XmlAsyncCheckReaderWithLineInfoNS(reader);
			}
			else
			{
				if (reader is IXmlNamespaceResolver)
				{
					return new XmlAsyncCheckReaderWithNS(reader);
				}
				return new XmlAsyncCheckReader(reader);
			}
		}

		// Token: 0x06000D98 RID: 3480 RVA: 0x000A27A3 File Offset: 0x000A13A3
		public XmlAsyncCheckReader(XmlReader reader)
		{
			this._coreReader = reader;
		}

		// Token: 0x06000D99 RID: 3481 RVA: 0x000A27BD File Offset: 0x000A13BD
		private void CheckAsync()
		{
			if (!this._lastTask.IsCompleted)
			{
				throw new InvalidOperationException(SR.Xml_AsyncIsRunningException);
			}
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06000D9A RID: 3482 RVA: 0x000A27D8 File Offset: 0x000A13D8
		public override XmlReaderSettings Settings
		{
			get
			{
				XmlReaderSettings xmlReaderSettings = this._coreReader.Settings;
				if (xmlReaderSettings != null)
				{
					xmlReaderSettings = xmlReaderSettings.Clone();
				}
				else
				{
					xmlReaderSettings = new XmlReaderSettings();
				}
				xmlReaderSettings.Async = true;
				xmlReaderSettings.ReadOnly = true;
				return xmlReaderSettings;
			}
		}

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06000D9B RID: 3483 RVA: 0x000A2812 File Offset: 0x000A1412
		public override XmlNodeType NodeType
		{
			get
			{
				this.CheckAsync();
				return this._coreReader.NodeType;
			}
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x06000D9C RID: 3484 RVA: 0x000A2825 File Offset: 0x000A1425
		public override string Name
		{
			get
			{
				this.CheckAsync();
				return this._coreReader.Name;
			}
		}

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x06000D9D RID: 3485 RVA: 0x000A2838 File Offset: 0x000A1438
		public override string LocalName
		{
			get
			{
				this.CheckAsync();
				return this._coreReader.LocalName;
			}
		}

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x06000D9E RID: 3486 RVA: 0x000A284B File Offset: 0x000A144B
		public override string NamespaceURI
		{
			get
			{
				this.CheckAsync();
				return this._coreReader.NamespaceURI;
			}
		}

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06000D9F RID: 3487 RVA: 0x000A285E File Offset: 0x000A145E
		public override string Prefix
		{
			get
			{
				this.CheckAsync();
				return this._coreReader.Prefix;
			}
		}

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x06000DA0 RID: 3488 RVA: 0x000A2871 File Offset: 0x000A1471
		public override bool HasValue
		{
			get
			{
				this.CheckAsync();
				return this._coreReader.HasValue;
			}
		}

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x06000DA1 RID: 3489 RVA: 0x000A2884 File Offset: 0x000A1484
		public override string Value
		{
			get
			{
				this.CheckAsync();
				return this._coreReader.Value;
			}
		}

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x06000DA2 RID: 3490 RVA: 0x000A2897 File Offset: 0x000A1497
		public override int Depth
		{
			get
			{
				this.CheckAsync();
				return this._coreReader.Depth;
			}
		}

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x06000DA3 RID: 3491 RVA: 0x000A28AA File Offset: 0x000A14AA
		public override string BaseURI
		{
			get
			{
				this.CheckAsync();
				return this._coreReader.BaseURI;
			}
		}

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x06000DA4 RID: 3492 RVA: 0x000A28BD File Offset: 0x000A14BD
		public override bool IsEmptyElement
		{
			get
			{
				this.CheckAsync();
				return this._coreReader.IsEmptyElement;
			}
		}

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x06000DA5 RID: 3493 RVA: 0x000A28D0 File Offset: 0x000A14D0
		public override bool IsDefault
		{
			get
			{
				this.CheckAsync();
				return this._coreReader.IsDefault;
			}
		}

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x06000DA6 RID: 3494 RVA: 0x000A28E3 File Offset: 0x000A14E3
		public override char QuoteChar
		{
			get
			{
				this.CheckAsync();
				return this._coreReader.QuoteChar;
			}
		}

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x06000DA7 RID: 3495 RVA: 0x000A28F6 File Offset: 0x000A14F6
		public override XmlSpace XmlSpace
		{
			get
			{
				this.CheckAsync();
				return this._coreReader.XmlSpace;
			}
		}

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x06000DA8 RID: 3496 RVA: 0x000A2909 File Offset: 0x000A1509
		public override string XmlLang
		{
			get
			{
				this.CheckAsync();
				return this._coreReader.XmlLang;
			}
		}

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x06000DA9 RID: 3497 RVA: 0x000A291C File Offset: 0x000A151C
		public override IXmlSchemaInfo SchemaInfo
		{
			get
			{
				this.CheckAsync();
				return this._coreReader.SchemaInfo;
			}
		}

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x06000DAA RID: 3498 RVA: 0x000A292F File Offset: 0x000A152F
		public override Type ValueType
		{
			get
			{
				this.CheckAsync();
				return this._coreReader.ValueType;
			}
		}

		// Token: 0x06000DAB RID: 3499 RVA: 0x000A2942 File Offset: 0x000A1542
		public override object ReadContentAsObject()
		{
			this.CheckAsync();
			return this._coreReader.ReadContentAsObject();
		}

		// Token: 0x06000DAC RID: 3500 RVA: 0x000A2955 File Offset: 0x000A1555
		public override bool ReadContentAsBoolean()
		{
			this.CheckAsync();
			return this._coreReader.ReadContentAsBoolean();
		}

		// Token: 0x06000DAD RID: 3501 RVA: 0x000A2968 File Offset: 0x000A1568
		public override DateTime ReadContentAsDateTime()
		{
			this.CheckAsync();
			return this._coreReader.ReadContentAsDateTime();
		}

		// Token: 0x06000DAE RID: 3502 RVA: 0x000A297B File Offset: 0x000A157B
		public override double ReadContentAsDouble()
		{
			this.CheckAsync();
			return this._coreReader.ReadContentAsDouble();
		}

		// Token: 0x06000DAF RID: 3503 RVA: 0x000A298E File Offset: 0x000A158E
		public override float ReadContentAsFloat()
		{
			this.CheckAsync();
			return this._coreReader.ReadContentAsFloat();
		}

		// Token: 0x06000DB0 RID: 3504 RVA: 0x000A29A1 File Offset: 0x000A15A1
		public override decimal ReadContentAsDecimal()
		{
			this.CheckAsync();
			return this._coreReader.ReadContentAsDecimal();
		}

		// Token: 0x06000DB1 RID: 3505 RVA: 0x000A29B4 File Offset: 0x000A15B4
		public override int ReadContentAsInt()
		{
			this.CheckAsync();
			return this._coreReader.ReadContentAsInt();
		}

		// Token: 0x06000DB2 RID: 3506 RVA: 0x000A29C7 File Offset: 0x000A15C7
		public override long ReadContentAsLong()
		{
			this.CheckAsync();
			return this._coreReader.ReadContentAsLong();
		}

		// Token: 0x06000DB3 RID: 3507 RVA: 0x000A29DA File Offset: 0x000A15DA
		public override string ReadContentAsString()
		{
			this.CheckAsync();
			return this._coreReader.ReadContentAsString();
		}

		// Token: 0x06000DB4 RID: 3508 RVA: 0x000A29ED File Offset: 0x000A15ED
		public override object ReadContentAs(Type returnType, IXmlNamespaceResolver namespaceResolver)
		{
			this.CheckAsync();
			return this._coreReader.ReadContentAs(returnType, namespaceResolver);
		}

		// Token: 0x06000DB5 RID: 3509 RVA: 0x000A2A02 File Offset: 0x000A1602
		public override object ReadElementContentAsObject()
		{
			this.CheckAsync();
			return this._coreReader.ReadElementContentAsObject();
		}

		// Token: 0x06000DB6 RID: 3510 RVA: 0x000A2A15 File Offset: 0x000A1615
		public override object ReadElementContentAsObject(string localName, string namespaceURI)
		{
			this.CheckAsync();
			return this._coreReader.ReadElementContentAsObject(localName, namespaceURI);
		}

		// Token: 0x06000DB7 RID: 3511 RVA: 0x000A2A2A File Offset: 0x000A162A
		public override bool ReadElementContentAsBoolean()
		{
			this.CheckAsync();
			return this._coreReader.ReadElementContentAsBoolean();
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x000A2A3D File Offset: 0x000A163D
		public override bool ReadElementContentAsBoolean(string localName, string namespaceURI)
		{
			this.CheckAsync();
			return this._coreReader.ReadElementContentAsBoolean(localName, namespaceURI);
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x000A2A52 File Offset: 0x000A1652
		public override DateTime ReadElementContentAsDateTime()
		{
			this.CheckAsync();
			return this._coreReader.ReadElementContentAsDateTime();
		}

		// Token: 0x06000DBA RID: 3514 RVA: 0x000A2A65 File Offset: 0x000A1665
		public override DateTime ReadElementContentAsDateTime(string localName, string namespaceURI)
		{
			this.CheckAsync();
			return this._coreReader.ReadElementContentAsDateTime(localName, namespaceURI);
		}

		// Token: 0x06000DBB RID: 3515 RVA: 0x000A2A7A File Offset: 0x000A167A
		public override DateTimeOffset ReadContentAsDateTimeOffset()
		{
			this.CheckAsync();
			return this._coreReader.ReadContentAsDateTimeOffset();
		}

		// Token: 0x06000DBC RID: 3516 RVA: 0x000A2A8D File Offset: 0x000A168D
		public override double ReadElementContentAsDouble()
		{
			this.CheckAsync();
			return this._coreReader.ReadElementContentAsDouble();
		}

		// Token: 0x06000DBD RID: 3517 RVA: 0x000A2AA0 File Offset: 0x000A16A0
		public override double ReadElementContentAsDouble(string localName, string namespaceURI)
		{
			this.CheckAsync();
			return this._coreReader.ReadElementContentAsDouble(localName, namespaceURI);
		}

		// Token: 0x06000DBE RID: 3518 RVA: 0x000A2AB5 File Offset: 0x000A16B5
		public override float ReadElementContentAsFloat()
		{
			this.CheckAsync();
			return this._coreReader.ReadElementContentAsFloat();
		}

		// Token: 0x06000DBF RID: 3519 RVA: 0x000A2AC8 File Offset: 0x000A16C8
		public override float ReadElementContentAsFloat(string localName, string namespaceURI)
		{
			this.CheckAsync();
			return this._coreReader.ReadElementContentAsFloat(localName, namespaceURI);
		}

		// Token: 0x06000DC0 RID: 3520 RVA: 0x000A2ADD File Offset: 0x000A16DD
		public override decimal ReadElementContentAsDecimal()
		{
			this.CheckAsync();
			return this._coreReader.ReadElementContentAsDecimal();
		}

		// Token: 0x06000DC1 RID: 3521 RVA: 0x000A2AF0 File Offset: 0x000A16F0
		public override decimal ReadElementContentAsDecimal(string localName, string namespaceURI)
		{
			this.CheckAsync();
			return this._coreReader.ReadElementContentAsDecimal(localName, namespaceURI);
		}

		// Token: 0x06000DC2 RID: 3522 RVA: 0x000A2B05 File Offset: 0x000A1705
		public override int ReadElementContentAsInt()
		{
			this.CheckAsync();
			return this._coreReader.ReadElementContentAsInt();
		}

		// Token: 0x06000DC3 RID: 3523 RVA: 0x000A2B18 File Offset: 0x000A1718
		public override int ReadElementContentAsInt(string localName, string namespaceURI)
		{
			this.CheckAsync();
			return this._coreReader.ReadElementContentAsInt(localName, namespaceURI);
		}

		// Token: 0x06000DC4 RID: 3524 RVA: 0x000A2B2D File Offset: 0x000A172D
		public override long ReadElementContentAsLong()
		{
			this.CheckAsync();
			return this._coreReader.ReadElementContentAsLong();
		}

		// Token: 0x06000DC5 RID: 3525 RVA: 0x000A2B40 File Offset: 0x000A1740
		public override long ReadElementContentAsLong(string localName, string namespaceURI)
		{
			this.CheckAsync();
			return this._coreReader.ReadElementContentAsLong(localName, namespaceURI);
		}

		// Token: 0x06000DC6 RID: 3526 RVA: 0x000A2B55 File Offset: 0x000A1755
		public override string ReadElementContentAsString()
		{
			this.CheckAsync();
			return this._coreReader.ReadElementContentAsString();
		}

		// Token: 0x06000DC7 RID: 3527 RVA: 0x000A2B68 File Offset: 0x000A1768
		public override string ReadElementContentAsString(string localName, string namespaceURI)
		{
			this.CheckAsync();
			return this._coreReader.ReadElementContentAsString(localName, namespaceURI);
		}

		// Token: 0x06000DC8 RID: 3528 RVA: 0x000A2B7D File Offset: 0x000A177D
		public override object ReadElementContentAs(Type returnType, IXmlNamespaceResolver namespaceResolver)
		{
			this.CheckAsync();
			return this._coreReader.ReadElementContentAs(returnType, namespaceResolver);
		}

		// Token: 0x06000DC9 RID: 3529 RVA: 0x000A2B92 File Offset: 0x000A1792
		public override object ReadElementContentAs(Type returnType, IXmlNamespaceResolver namespaceResolver, string localName, string namespaceURI)
		{
			this.CheckAsync();
			return this._coreReader.ReadElementContentAs(returnType, namespaceResolver, localName, namespaceURI);
		}

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x06000DCA RID: 3530 RVA: 0x000A2BAA File Offset: 0x000A17AA
		public override int AttributeCount
		{
			get
			{
				this.CheckAsync();
				return this._coreReader.AttributeCount;
			}
		}

		// Token: 0x06000DCB RID: 3531 RVA: 0x000A2BBD File Offset: 0x000A17BD
		public override string GetAttribute(string name)
		{
			this.CheckAsync();
			return this._coreReader.GetAttribute(name);
		}

		// Token: 0x06000DCC RID: 3532 RVA: 0x000A2BD1 File Offset: 0x000A17D1
		public override string GetAttribute(string name, string namespaceURI)
		{
			this.CheckAsync();
			return this._coreReader.GetAttribute(name, namespaceURI);
		}

		// Token: 0x06000DCD RID: 3533 RVA: 0x000A2BE6 File Offset: 0x000A17E6
		public override string GetAttribute(int i)
		{
			this.CheckAsync();
			return this._coreReader.GetAttribute(i);
		}

		// Token: 0x170005B6 RID: 1462
		public override string this[int i]
		{
			get
			{
				this.CheckAsync();
				return this._coreReader[i];
			}
		}

		// Token: 0x170005B7 RID: 1463
		public override string this[string name]
		{
			get
			{
				this.CheckAsync();
				return this._coreReader[name];
			}
		}

		// Token: 0x06000DD0 RID: 3536 RVA: 0x000A2C22 File Offset: 0x000A1822
		public override bool MoveToAttribute(string name)
		{
			this.CheckAsync();
			return this._coreReader.MoveToAttribute(name);
		}

		// Token: 0x06000DD1 RID: 3537 RVA: 0x000A2C36 File Offset: 0x000A1836
		public override bool MoveToAttribute(string name, string ns)
		{
			this.CheckAsync();
			return this._coreReader.MoveToAttribute(name, ns);
		}

		// Token: 0x06000DD2 RID: 3538 RVA: 0x000A2C4B File Offset: 0x000A184B
		public override void MoveToAttribute(int i)
		{
			this.CheckAsync();
			this._coreReader.MoveToAttribute(i);
		}

		// Token: 0x06000DD3 RID: 3539 RVA: 0x000A2C5F File Offset: 0x000A185F
		public override bool MoveToFirstAttribute()
		{
			this.CheckAsync();
			return this._coreReader.MoveToFirstAttribute();
		}

		// Token: 0x06000DD4 RID: 3540 RVA: 0x000A2C72 File Offset: 0x000A1872
		public override bool MoveToNextAttribute()
		{
			this.CheckAsync();
			return this._coreReader.MoveToNextAttribute();
		}

		// Token: 0x06000DD5 RID: 3541 RVA: 0x000A2C85 File Offset: 0x000A1885
		public override bool MoveToElement()
		{
			this.CheckAsync();
			return this._coreReader.MoveToElement();
		}

		// Token: 0x06000DD6 RID: 3542 RVA: 0x000A2C98 File Offset: 0x000A1898
		public override bool ReadAttributeValue()
		{
			this.CheckAsync();
			return this._coreReader.ReadAttributeValue();
		}

		// Token: 0x06000DD7 RID: 3543 RVA: 0x000A2CAB File Offset: 0x000A18AB
		public override bool Read()
		{
			this.CheckAsync();
			return this._coreReader.Read();
		}

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x06000DD8 RID: 3544 RVA: 0x000A2CBE File Offset: 0x000A18BE
		public override bool EOF
		{
			get
			{
				this.CheckAsync();
				return this._coreReader.EOF;
			}
		}

		// Token: 0x06000DD9 RID: 3545 RVA: 0x000A2CD1 File Offset: 0x000A18D1
		public override void Close()
		{
			this.CheckAsync();
			this._coreReader.Close();
		}

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x06000DDA RID: 3546 RVA: 0x000A2CE4 File Offset: 0x000A18E4
		public override ReadState ReadState
		{
			get
			{
				this.CheckAsync();
				return this._coreReader.ReadState;
			}
		}

		// Token: 0x06000DDB RID: 3547 RVA: 0x000A2CF7 File Offset: 0x000A18F7
		public override void Skip()
		{
			this.CheckAsync();
			this._coreReader.Skip();
		}

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x06000DDC RID: 3548 RVA: 0x000A2D0A File Offset: 0x000A190A
		public override XmlNameTable NameTable
		{
			get
			{
				this.CheckAsync();
				return this._coreReader.NameTable;
			}
		}

		// Token: 0x06000DDD RID: 3549 RVA: 0x000A2D1D File Offset: 0x000A191D
		public override string LookupNamespace(string prefix)
		{
			this.CheckAsync();
			return this._coreReader.LookupNamespace(prefix);
		}

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06000DDE RID: 3550 RVA: 0x000A2D31 File Offset: 0x000A1931
		public override bool CanResolveEntity
		{
			get
			{
				this.CheckAsync();
				return this._coreReader.CanResolveEntity;
			}
		}

		// Token: 0x06000DDF RID: 3551 RVA: 0x000A2D44 File Offset: 0x000A1944
		public override void ResolveEntity()
		{
			this.CheckAsync();
			this._coreReader.ResolveEntity();
		}

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06000DE0 RID: 3552 RVA: 0x000A2D57 File Offset: 0x000A1957
		public override bool CanReadBinaryContent
		{
			get
			{
				this.CheckAsync();
				return this._coreReader.CanReadBinaryContent;
			}
		}

		// Token: 0x06000DE1 RID: 3553 RVA: 0x000A2D6A File Offset: 0x000A196A
		public override int ReadContentAsBase64(byte[] buffer, int index, int count)
		{
			this.CheckAsync();
			return this._coreReader.ReadContentAsBase64(buffer, index, count);
		}

		// Token: 0x06000DE2 RID: 3554 RVA: 0x000A2D80 File Offset: 0x000A1980
		public override int ReadElementContentAsBase64(byte[] buffer, int index, int count)
		{
			this.CheckAsync();
			return this._coreReader.ReadElementContentAsBase64(buffer, index, count);
		}

		// Token: 0x06000DE3 RID: 3555 RVA: 0x000A2D96 File Offset: 0x000A1996
		public override int ReadContentAsBinHex(byte[] buffer, int index, int count)
		{
			this.CheckAsync();
			return this._coreReader.ReadContentAsBinHex(buffer, index, count);
		}

		// Token: 0x06000DE4 RID: 3556 RVA: 0x000A2DAC File Offset: 0x000A19AC
		public override int ReadElementContentAsBinHex(byte[] buffer, int index, int count)
		{
			this.CheckAsync();
			return this._coreReader.ReadElementContentAsBinHex(buffer, index, count);
		}

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06000DE5 RID: 3557 RVA: 0x000A2DC2 File Offset: 0x000A19C2
		public override bool CanReadValueChunk
		{
			get
			{
				this.CheckAsync();
				return this._coreReader.CanReadValueChunk;
			}
		}

		// Token: 0x06000DE6 RID: 3558 RVA: 0x000A2DD5 File Offset: 0x000A19D5
		public override int ReadValueChunk(char[] buffer, int index, int count)
		{
			this.CheckAsync();
			return this._coreReader.ReadValueChunk(buffer, index, count);
		}

		// Token: 0x06000DE7 RID: 3559 RVA: 0x000A2DEB File Offset: 0x000A19EB
		public override string ReadString()
		{
			this.CheckAsync();
			return this._coreReader.ReadString();
		}

		// Token: 0x06000DE8 RID: 3560 RVA: 0x000A2DFE File Offset: 0x000A19FE
		public override XmlNodeType MoveToContent()
		{
			this.CheckAsync();
			return this._coreReader.MoveToContent();
		}

		// Token: 0x06000DE9 RID: 3561 RVA: 0x000A2E11 File Offset: 0x000A1A11
		public override void ReadStartElement()
		{
			this.CheckAsync();
			this._coreReader.ReadStartElement();
		}

		// Token: 0x06000DEA RID: 3562 RVA: 0x000A2E24 File Offset: 0x000A1A24
		public override void ReadStartElement(string name)
		{
			this.CheckAsync();
			this._coreReader.ReadStartElement(name);
		}

		// Token: 0x06000DEB RID: 3563 RVA: 0x000A2E38 File Offset: 0x000A1A38
		public override void ReadStartElement(string localname, string ns)
		{
			this.CheckAsync();
			this._coreReader.ReadStartElement(localname, ns);
		}

		// Token: 0x06000DEC RID: 3564 RVA: 0x000A2E4D File Offset: 0x000A1A4D
		public override string ReadElementString()
		{
			this.CheckAsync();
			return this._coreReader.ReadElementString();
		}

		// Token: 0x06000DED RID: 3565 RVA: 0x000A2E60 File Offset: 0x000A1A60
		public override string ReadElementString(string name)
		{
			this.CheckAsync();
			return this._coreReader.ReadElementString(name);
		}

		// Token: 0x06000DEE RID: 3566 RVA: 0x000A2E74 File Offset: 0x000A1A74
		public override string ReadElementString(string localname, string ns)
		{
			this.CheckAsync();
			return this._coreReader.ReadElementString(localname, ns);
		}

		// Token: 0x06000DEF RID: 3567 RVA: 0x000A2E89 File Offset: 0x000A1A89
		public override void ReadEndElement()
		{
			this.CheckAsync();
			this._coreReader.ReadEndElement();
		}

		// Token: 0x06000DF0 RID: 3568 RVA: 0x000A2E9C File Offset: 0x000A1A9C
		public override bool IsStartElement()
		{
			this.CheckAsync();
			return this._coreReader.IsStartElement();
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x000A2EAF File Offset: 0x000A1AAF
		public override bool IsStartElement(string name)
		{
			this.CheckAsync();
			return this._coreReader.IsStartElement(name);
		}

		// Token: 0x06000DF2 RID: 3570 RVA: 0x000A2EC3 File Offset: 0x000A1AC3
		public override bool IsStartElement(string localname, string ns)
		{
			this.CheckAsync();
			return this._coreReader.IsStartElement(localname, ns);
		}

		// Token: 0x06000DF3 RID: 3571 RVA: 0x000A2ED8 File Offset: 0x000A1AD8
		public override bool ReadToFollowing(string name)
		{
			this.CheckAsync();
			return this._coreReader.ReadToFollowing(name);
		}

		// Token: 0x06000DF4 RID: 3572 RVA: 0x000A2EEC File Offset: 0x000A1AEC
		public override bool ReadToFollowing(string localName, string namespaceURI)
		{
			this.CheckAsync();
			return this._coreReader.ReadToFollowing(localName, namespaceURI);
		}

		// Token: 0x06000DF5 RID: 3573 RVA: 0x000A2F01 File Offset: 0x000A1B01
		public override bool ReadToDescendant(string name)
		{
			this.CheckAsync();
			return this._coreReader.ReadToDescendant(name);
		}

		// Token: 0x06000DF6 RID: 3574 RVA: 0x000A2F15 File Offset: 0x000A1B15
		public override bool ReadToDescendant(string localName, string namespaceURI)
		{
			this.CheckAsync();
			return this._coreReader.ReadToDescendant(localName, namespaceURI);
		}

		// Token: 0x06000DF7 RID: 3575 RVA: 0x000A2F2A File Offset: 0x000A1B2A
		public override bool ReadToNextSibling(string name)
		{
			this.CheckAsync();
			return this._coreReader.ReadToNextSibling(name);
		}

		// Token: 0x06000DF8 RID: 3576 RVA: 0x000A2F3E File Offset: 0x000A1B3E
		public override bool ReadToNextSibling(string localName, string namespaceURI)
		{
			this.CheckAsync();
			return this._coreReader.ReadToNextSibling(localName, namespaceURI);
		}

		// Token: 0x06000DF9 RID: 3577 RVA: 0x000A2F53 File Offset: 0x000A1B53
		public override string ReadInnerXml()
		{
			this.CheckAsync();
			return this._coreReader.ReadInnerXml();
		}

		// Token: 0x06000DFA RID: 3578 RVA: 0x000A2F66 File Offset: 0x000A1B66
		public override string ReadOuterXml()
		{
			this.CheckAsync();
			return this._coreReader.ReadOuterXml();
		}

		// Token: 0x06000DFB RID: 3579 RVA: 0x000A2F7C File Offset: 0x000A1B7C
		public override XmlReader ReadSubtree()
		{
			this.CheckAsync();
			XmlReader reader = this._coreReader.ReadSubtree();
			return XmlAsyncCheckReader.CreateAsyncCheckWrapper(reader);
		}

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06000DFC RID: 3580 RVA: 0x000A2FA1 File Offset: 0x000A1BA1
		public override bool HasAttributes
		{
			get
			{
				this.CheckAsync();
				return this._coreReader.HasAttributes;
			}
		}

		// Token: 0x06000DFD RID: 3581 RVA: 0x000A2FB4 File Offset: 0x000A1BB4
		protected override void Dispose(bool disposing)
		{
			this.CheckAsync();
			this._coreReader.Dispose();
		}

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06000DFE RID: 3582 RVA: 0x000A2FC7 File Offset: 0x000A1BC7
		internal override XmlNamespaceManager NamespaceManager
		{
			get
			{
				this.CheckAsync();
				return this._coreReader.NamespaceManager;
			}
		}

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06000DFF RID: 3583 RVA: 0x000A2FDA File Offset: 0x000A1BDA
		internal override IDtdInfo DtdInfo
		{
			get
			{
				this.CheckAsync();
				return this._coreReader.DtdInfo;
			}
		}

		// Token: 0x06000E00 RID: 3584 RVA: 0x000A2FF0 File Offset: 0x000A1BF0
		public override Task<string> GetValueAsync()
		{
			this.CheckAsync();
			Task<string> valueAsync = this._coreReader.GetValueAsync();
			this._lastTask = valueAsync;
			return valueAsync;
		}

		// Token: 0x06000E01 RID: 3585 RVA: 0x000A3018 File Offset: 0x000A1C18
		public override Task<object> ReadContentAsObjectAsync()
		{
			this.CheckAsync();
			Task<object> task = this._coreReader.ReadContentAsObjectAsync();
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E02 RID: 3586 RVA: 0x000A3040 File Offset: 0x000A1C40
		public override Task<string> ReadContentAsStringAsync()
		{
			this.CheckAsync();
			Task<string> task = this._coreReader.ReadContentAsStringAsync();
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E03 RID: 3587 RVA: 0x000A3068 File Offset: 0x000A1C68
		public override Task<object> ReadContentAsAsync(Type returnType, IXmlNamespaceResolver namespaceResolver)
		{
			this.CheckAsync();
			Task<object> task = this._coreReader.ReadContentAsAsync(returnType, namespaceResolver);
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E04 RID: 3588 RVA: 0x000A3094 File Offset: 0x000A1C94
		public override Task<object> ReadElementContentAsObjectAsync()
		{
			this.CheckAsync();
			Task<object> task = this._coreReader.ReadElementContentAsObjectAsync();
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E05 RID: 3589 RVA: 0x000A30BC File Offset: 0x000A1CBC
		public override Task<string> ReadElementContentAsStringAsync()
		{
			this.CheckAsync();
			Task<string> task = this._coreReader.ReadElementContentAsStringAsync();
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E06 RID: 3590 RVA: 0x000A30E4 File Offset: 0x000A1CE4
		public override Task<object> ReadElementContentAsAsync(Type returnType, IXmlNamespaceResolver namespaceResolver)
		{
			this.CheckAsync();
			Task<object> task = this._coreReader.ReadElementContentAsAsync(returnType, namespaceResolver);
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E07 RID: 3591 RVA: 0x000A3110 File Offset: 0x000A1D10
		public override Task<bool> ReadAsync()
		{
			this.CheckAsync();
			Task<bool> task = this._coreReader.ReadAsync();
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E08 RID: 3592 RVA: 0x000A3138 File Offset: 0x000A1D38
		public override Task SkipAsync()
		{
			this.CheckAsync();
			Task task = this._coreReader.SkipAsync();
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E09 RID: 3593 RVA: 0x000A3160 File Offset: 0x000A1D60
		public override Task<int> ReadContentAsBase64Async(byte[] buffer, int index, int count)
		{
			this.CheckAsync();
			Task<int> task = this._coreReader.ReadContentAsBase64Async(buffer, index, count);
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x000A318C File Offset: 0x000A1D8C
		public override Task<int> ReadElementContentAsBase64Async(byte[] buffer, int index, int count)
		{
			this.CheckAsync();
			Task<int> task = this._coreReader.ReadElementContentAsBase64Async(buffer, index, count);
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x000A31B8 File Offset: 0x000A1DB8
		public override Task<int> ReadContentAsBinHexAsync(byte[] buffer, int index, int count)
		{
			this.CheckAsync();
			Task<int> task = this._coreReader.ReadContentAsBinHexAsync(buffer, index, count);
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E0C RID: 3596 RVA: 0x000A31E4 File Offset: 0x000A1DE4
		public override Task<int> ReadElementContentAsBinHexAsync(byte[] buffer, int index, int count)
		{
			this.CheckAsync();
			Task<int> task = this._coreReader.ReadElementContentAsBinHexAsync(buffer, index, count);
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E0D RID: 3597 RVA: 0x000A3210 File Offset: 0x000A1E10
		public override Task<int> ReadValueChunkAsync(char[] buffer, int index, int count)
		{
			this.CheckAsync();
			Task<int> task = this._coreReader.ReadValueChunkAsync(buffer, index, count);
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E0E RID: 3598 RVA: 0x000A323C File Offset: 0x000A1E3C
		public override Task<XmlNodeType> MoveToContentAsync()
		{
			this.CheckAsync();
			Task<XmlNodeType> task = this._coreReader.MoveToContentAsync();
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E0F RID: 3599 RVA: 0x000A3264 File Offset: 0x000A1E64
		public override Task<string> ReadInnerXmlAsync()
		{
			this.CheckAsync();
			Task<string> task = this._coreReader.ReadInnerXmlAsync();
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E10 RID: 3600 RVA: 0x000A328C File Offset: 0x000A1E8C
		public override Task<string> ReadOuterXmlAsync()
		{
			this.CheckAsync();
			Task<string> task = this._coreReader.ReadOuterXmlAsync();
			this._lastTask = task;
			return task;
		}

		// Token: 0x040005CB RID: 1483
		private readonly XmlReader _coreReader;

		// Token: 0x040005CC RID: 1484
		private Task _lastTask = Task.CompletedTask;
	}
}
