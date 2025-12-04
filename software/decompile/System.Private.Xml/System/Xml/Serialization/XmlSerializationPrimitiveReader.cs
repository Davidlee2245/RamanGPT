using System;

namespace System.Xml.Serialization
{
	// Token: 0x0200065C RID: 1628
	internal class XmlSerializationPrimitiveReader : XmlSerializationReader
	{
		// Token: 0x060043F4 RID: 17396 RVA: 0x001D8CF0 File Offset: 0x001D78F0
		internal object Read_string()
		{
			object result = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this._id1_string || base.Reader.NamespaceURI != this._id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				if (base.ReadNull())
				{
					result = null;
				}
				else
				{
					result = base.Reader.ReadElementString();
				}
			}
			else
			{
				base.UnknownNode(null);
			}
			return result;
		}

		// Token: 0x060043F5 RID: 17397 RVA: 0x001D8D68 File Offset: 0x001D7968
		internal object Read_int()
		{
			object result = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this._id3_int || base.Reader.NamespaceURI != this._id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				result = XmlConvert.ToInt32(base.Reader.ReadElementString());
			}
			else
			{
				base.UnknownNode(null);
			}
			return result;
		}

		// Token: 0x060043F6 RID: 17398 RVA: 0x001D8DE0 File Offset: 0x001D79E0
		internal object Read_boolean()
		{
			object result = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this._id4_boolean || base.Reader.NamespaceURI != this._id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				result = XmlConvert.ToBoolean(base.Reader.ReadElementString());
			}
			else
			{
				base.UnknownNode(null);
			}
			return result;
		}

		// Token: 0x060043F7 RID: 17399 RVA: 0x001D8E58 File Offset: 0x001D7A58
		internal object Read_short()
		{
			object result = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this._id5_short || base.Reader.NamespaceURI != this._id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				result = XmlConvert.ToInt16(base.Reader.ReadElementString());
			}
			else
			{
				base.UnknownNode(null);
			}
			return result;
		}

		// Token: 0x060043F8 RID: 17400 RVA: 0x001D8ED0 File Offset: 0x001D7AD0
		internal object Read_long()
		{
			object result = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this._id6_long || base.Reader.NamespaceURI != this._id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				result = XmlConvert.ToInt64(base.Reader.ReadElementString());
			}
			else
			{
				base.UnknownNode(null);
			}
			return result;
		}

		// Token: 0x060043F9 RID: 17401 RVA: 0x001D8F48 File Offset: 0x001D7B48
		internal object Read_float()
		{
			object result = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this._id7_float || base.Reader.NamespaceURI != this._id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				result = XmlConvert.ToSingle(base.Reader.ReadElementString());
			}
			else
			{
				base.UnknownNode(null);
			}
			return result;
		}

		// Token: 0x060043FA RID: 17402 RVA: 0x001D8FC0 File Offset: 0x001D7BC0
		internal object Read_double()
		{
			object result = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this._id8_double || base.Reader.NamespaceURI != this._id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				result = XmlConvert.ToDouble(base.Reader.ReadElementString());
			}
			else
			{
				base.UnknownNode(null);
			}
			return result;
		}

		// Token: 0x060043FB RID: 17403 RVA: 0x001D9038 File Offset: 0x001D7C38
		internal object Read_decimal()
		{
			object result = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this._id9_decimal || base.Reader.NamespaceURI != this._id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				result = XmlConvert.ToDecimal(base.Reader.ReadElementString());
			}
			else
			{
				base.UnknownNode(null);
			}
			return result;
		}

		// Token: 0x060043FC RID: 17404 RVA: 0x001D90B0 File Offset: 0x001D7CB0
		internal object Read_dateTime()
		{
			object result = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this._id10_dateTime || base.Reader.NamespaceURI != this._id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				result = XmlSerializationReader.ToDateTime(base.Reader.ReadElementString());
			}
			else
			{
				base.UnknownNode(null);
			}
			return result;
		}

		// Token: 0x060043FD RID: 17405 RVA: 0x001D9128 File Offset: 0x001D7D28
		internal object Read_unsignedByte()
		{
			object result = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this._id11_unsignedByte || base.Reader.NamespaceURI != this._id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				result = XmlConvert.ToByte(base.Reader.ReadElementString());
			}
			else
			{
				base.UnknownNode(null);
			}
			return result;
		}

		// Token: 0x060043FE RID: 17406 RVA: 0x001D91A0 File Offset: 0x001D7DA0
		internal object Read_byte()
		{
			object result = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this._id12_byte || base.Reader.NamespaceURI != this._id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				result = XmlConvert.ToSByte(base.Reader.ReadElementString());
			}
			else
			{
				base.UnknownNode(null);
			}
			return result;
		}

		// Token: 0x060043FF RID: 17407 RVA: 0x001D9218 File Offset: 0x001D7E18
		internal object Read_unsignedShort()
		{
			object result = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this._id13_unsignedShort || base.Reader.NamespaceURI != this._id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				result = XmlConvert.ToUInt16(base.Reader.ReadElementString());
			}
			else
			{
				base.UnknownNode(null);
			}
			return result;
		}

		// Token: 0x06004400 RID: 17408 RVA: 0x001D9290 File Offset: 0x001D7E90
		internal object Read_unsignedInt()
		{
			object result = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this._id14_unsignedInt || base.Reader.NamespaceURI != this._id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				result = XmlConvert.ToUInt32(base.Reader.ReadElementString());
			}
			else
			{
				base.UnknownNode(null);
			}
			return result;
		}

		// Token: 0x06004401 RID: 17409 RVA: 0x001D9308 File Offset: 0x001D7F08
		internal object Read_unsignedLong()
		{
			object result = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this._id15_unsignedLong || base.Reader.NamespaceURI != this._id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				result = XmlConvert.ToUInt64(base.Reader.ReadElementString());
			}
			else
			{
				base.UnknownNode(null);
			}
			return result;
		}

		// Token: 0x06004402 RID: 17410 RVA: 0x001D9380 File Offset: 0x001D7F80
		internal object Read_base64Binary()
		{
			object result = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this._id16_base64Binary || base.Reader.NamespaceURI != this._id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				if (base.ReadNull())
				{
					result = null;
				}
				else
				{
					result = base.ToByteArrayBase64(false);
				}
			}
			else
			{
				base.UnknownNode(null);
			}
			return result;
		}

		// Token: 0x06004403 RID: 17411 RVA: 0x001D93F4 File Offset: 0x001D7FF4
		internal object Read_guid()
		{
			object result = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this._id17_guid || base.Reader.NamespaceURI != this._id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				result = XmlConvert.ToGuid(base.Reader.ReadElementString());
			}
			else
			{
				base.UnknownNode(null);
			}
			return result;
		}

		// Token: 0x06004404 RID: 17412 RVA: 0x001D946C File Offset: 0x001D806C
		internal object Read_TimeSpan()
		{
			object result = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this._id19_TimeSpan || base.Reader.NamespaceURI != this._id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					result = default(TimeSpan);
				}
				else
				{
					result = XmlConvert.ToTimeSpan(base.Reader.ReadElementString());
				}
			}
			else
			{
				base.UnknownNode(null);
			}
			return result;
		}

		// Token: 0x06004405 RID: 17413 RVA: 0x001D950C File Offset: 0x001D810C
		internal object Read_char()
		{
			object result = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this._id18_char || base.Reader.NamespaceURI != this._id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				result = XmlSerializationReader.ToChar(base.Reader.ReadElementString());
			}
			else
			{
				base.UnknownNode(null);
			}
			return result;
		}

		// Token: 0x06004406 RID: 17414 RVA: 0x001D9584 File Offset: 0x001D8184
		internal object Read_QName()
		{
			object result = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this._id1_QName || base.Reader.NamespaceURI != this._id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				if (base.ReadNull())
				{
					result = null;
				}
				else
				{
					result = base.ReadElementQualifiedName();
				}
			}
			else
			{
				base.UnknownNode(null);
			}
			return result;
		}

		// Token: 0x06004407 RID: 17415 RVA: 0x00070D8A File Offset: 0x0006F98A
		protected override void InitCallbacks()
		{
		}

		// Token: 0x06004408 RID: 17416 RVA: 0x001D95F8 File Offset: 0x001D81F8
		protected override void InitIDs()
		{
			this._id4_boolean = base.Reader.NameTable.Add("boolean");
			this._id14_unsignedInt = base.Reader.NameTable.Add("unsignedInt");
			this._id15_unsignedLong = base.Reader.NameTable.Add("unsignedLong");
			this._id7_float = base.Reader.NameTable.Add("float");
			this._id10_dateTime = base.Reader.NameTable.Add("dateTime");
			this._id6_long = base.Reader.NameTable.Add("long");
			this._id9_decimal = base.Reader.NameTable.Add("decimal");
			this._id8_double = base.Reader.NameTable.Add("double");
			this._id17_guid = base.Reader.NameTable.Add("guid");
			this._id19_TimeSpan = base.Reader.NameTable.Add("TimeSpan");
			this._id2_Item = base.Reader.NameTable.Add("");
			this._id13_unsignedShort = base.Reader.NameTable.Add("unsignedShort");
			this._id18_char = base.Reader.NameTable.Add("char");
			this._id3_int = base.Reader.NameTable.Add("int");
			this._id12_byte = base.Reader.NameTable.Add("byte");
			this._id16_base64Binary = base.Reader.NameTable.Add("base64Binary");
			this._id11_unsignedByte = base.Reader.NameTable.Add("unsignedByte");
			this._id5_short = base.Reader.NameTable.Add("short");
			this._id1_string = base.Reader.NameTable.Add("string");
			this._id1_QName = base.Reader.NameTable.Add("QName");
		}

		// Token: 0x040023B5 RID: 9141
		private string _id4_boolean;

		// Token: 0x040023B6 RID: 9142
		private string _id14_unsignedInt;

		// Token: 0x040023B7 RID: 9143
		private string _id15_unsignedLong;

		// Token: 0x040023B8 RID: 9144
		private string _id7_float;

		// Token: 0x040023B9 RID: 9145
		private string _id10_dateTime;

		// Token: 0x040023BA RID: 9146
		private string _id6_long;

		// Token: 0x040023BB RID: 9147
		private string _id9_decimal;

		// Token: 0x040023BC RID: 9148
		private string _id8_double;

		// Token: 0x040023BD RID: 9149
		private string _id17_guid;

		// Token: 0x040023BE RID: 9150
		private string _id19_TimeSpan;

		// Token: 0x040023BF RID: 9151
		private string _id2_Item;

		// Token: 0x040023C0 RID: 9152
		private string _id13_unsignedShort;

		// Token: 0x040023C1 RID: 9153
		private string _id18_char;

		// Token: 0x040023C2 RID: 9154
		private string _id3_int;

		// Token: 0x040023C3 RID: 9155
		private string _id12_byte;

		// Token: 0x040023C4 RID: 9156
		private string _id16_base64Binary;

		// Token: 0x040023C5 RID: 9157
		private string _id11_unsignedByte;

		// Token: 0x040023C6 RID: 9158
		private string _id5_short;

		// Token: 0x040023C7 RID: 9159
		private string _id1_string;

		// Token: 0x040023C8 RID: 9160
		private string _id1_QName;
	}
}
