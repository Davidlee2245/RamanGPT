using System;

namespace System.Xml.Serialization
{
	// Token: 0x0200065B RID: 1627
	internal class XmlSerializationPrimitiveWriter : XmlSerializationWriter
	{
		// Token: 0x060043DF RID: 17375 RVA: 0x001D88A2 File Offset: 0x001D74A2
		internal void Write_string(object o)
		{
			base.WriteStartDocument();
			if (o == null)
			{
				base.WriteNullTagLiteral("string", "");
				return;
			}
			base.TopLevelElement();
			base.WriteNullableStringLiteral("string", "", (string)o);
		}

		// Token: 0x060043E0 RID: 17376 RVA: 0x001D88DA File Offset: 0x001D74DA
		internal void Write_int(object o)
		{
			base.WriteStartDocument();
			if (o == null)
			{
				base.WriteEmptyTag("int", "");
				return;
			}
			base.WriteElementStringRaw("int", "", XmlConvert.ToString((int)o));
		}

		// Token: 0x060043E1 RID: 17377 RVA: 0x001D8911 File Offset: 0x001D7511
		internal void Write_boolean(object o)
		{
			base.WriteStartDocument();
			if (o == null)
			{
				base.WriteEmptyTag("boolean", "");
				return;
			}
			base.WriteElementStringRaw("boolean", "", XmlConvert.ToString((bool)o));
		}

		// Token: 0x060043E2 RID: 17378 RVA: 0x001D8948 File Offset: 0x001D7548
		internal void Write_short(object o)
		{
			base.WriteStartDocument();
			if (o == null)
			{
				base.WriteEmptyTag("short", "");
				return;
			}
			base.WriteElementStringRaw("short", "", XmlConvert.ToString((short)o));
		}

		// Token: 0x060043E3 RID: 17379 RVA: 0x001D897F File Offset: 0x001D757F
		internal void Write_long(object o)
		{
			base.WriteStartDocument();
			if (o == null)
			{
				base.WriteEmptyTag("long", "");
				return;
			}
			base.WriteElementStringRaw("long", "", XmlConvert.ToString((long)o));
		}

		// Token: 0x060043E4 RID: 17380 RVA: 0x001D89B6 File Offset: 0x001D75B6
		internal void Write_float(object o)
		{
			base.WriteStartDocument();
			if (o == null)
			{
				base.WriteEmptyTag("float", "");
				return;
			}
			base.WriteElementStringRaw("float", "", XmlConvert.ToString((float)o));
		}

		// Token: 0x060043E5 RID: 17381 RVA: 0x001D89ED File Offset: 0x001D75ED
		internal void Write_double(object o)
		{
			base.WriteStartDocument();
			if (o == null)
			{
				base.WriteEmptyTag("double", "");
				return;
			}
			base.WriteElementStringRaw("double", "", XmlConvert.ToString((double)o));
		}

		// Token: 0x060043E6 RID: 17382 RVA: 0x001D8A24 File Offset: 0x001D7624
		internal void Write_decimal(object o)
		{
			base.WriteStartDocument();
			if (o == null)
			{
				base.WriteEmptyTag("decimal", "");
				return;
			}
			decimal value = (decimal)o;
			base.WriteElementStringRaw("decimal", "", XmlConvert.ToString(value));
		}

		// Token: 0x060043E7 RID: 17383 RVA: 0x001D8A68 File Offset: 0x001D7668
		internal void Write_dateTime(object o)
		{
			base.WriteStartDocument();
			if (o == null)
			{
				base.WriteEmptyTag("dateTime", "");
				return;
			}
			base.WriteElementStringRaw("dateTime", "", XmlSerializationWriter.FromDateTime((DateTime)o));
		}

		// Token: 0x060043E8 RID: 17384 RVA: 0x001D8A9F File Offset: 0x001D769F
		internal void Write_unsignedByte(object o)
		{
			base.WriteStartDocument();
			if (o == null)
			{
				base.WriteEmptyTag("unsignedByte", "");
				return;
			}
			base.WriteElementStringRaw("unsignedByte", "", XmlConvert.ToString((byte)o));
		}

		// Token: 0x060043E9 RID: 17385 RVA: 0x001D8AD6 File Offset: 0x001D76D6
		internal void Write_byte(object o)
		{
			base.WriteStartDocument();
			if (o == null)
			{
				base.WriteEmptyTag("byte", "");
				return;
			}
			base.WriteElementStringRaw("byte", "", XmlConvert.ToString((sbyte)o));
		}

		// Token: 0x060043EA RID: 17386 RVA: 0x001D8B0D File Offset: 0x001D770D
		internal void Write_unsignedShort(object o)
		{
			base.WriteStartDocument();
			if (o == null)
			{
				base.WriteEmptyTag("unsignedShort", "");
				return;
			}
			base.WriteElementStringRaw("unsignedShort", "", XmlConvert.ToString((ushort)o));
		}

		// Token: 0x060043EB RID: 17387 RVA: 0x001D8B44 File Offset: 0x001D7744
		internal void Write_unsignedInt(object o)
		{
			base.WriteStartDocument();
			if (o == null)
			{
				base.WriteEmptyTag("unsignedInt", "");
				return;
			}
			base.WriteElementStringRaw("unsignedInt", "", XmlConvert.ToString((uint)o));
		}

		// Token: 0x060043EC RID: 17388 RVA: 0x001D8B7B File Offset: 0x001D777B
		internal void Write_unsignedLong(object o)
		{
			base.WriteStartDocument();
			if (o == null)
			{
				base.WriteEmptyTag("unsignedLong", "");
				return;
			}
			base.WriteElementStringRaw("unsignedLong", "", XmlConvert.ToString((ulong)o));
		}

		// Token: 0x060043ED RID: 17389 RVA: 0x001D8BB2 File Offset: 0x001D77B2
		internal void Write_base64Binary(object o)
		{
			base.WriteStartDocument();
			if (o == null)
			{
				base.WriteNullTagLiteral("base64Binary", "");
				return;
			}
			base.TopLevelElement();
			base.WriteNullableStringLiteralRaw("base64Binary", "", XmlSerializationWriter.FromByteArrayBase64((byte[])o));
		}

		// Token: 0x060043EE RID: 17390 RVA: 0x001D8BF0 File Offset: 0x001D77F0
		internal void Write_guid(object o)
		{
			base.WriteStartDocument();
			if (o == null)
			{
				base.WriteEmptyTag("guid", "");
				return;
			}
			Guid value = (Guid)o;
			base.WriteElementStringRaw("guid", "", XmlConvert.ToString(value));
		}

		// Token: 0x060043EF RID: 17391 RVA: 0x001D8C34 File Offset: 0x001D7834
		internal void Write_TimeSpan(object o)
		{
			base.WriteStartDocument();
			if (o == null)
			{
				base.WriteEmptyTag("TimeSpan", "");
				return;
			}
			TimeSpan value = (TimeSpan)o;
			base.WriteElementStringRaw("TimeSpan", "", XmlConvert.ToString(value));
		}

		// Token: 0x060043F0 RID: 17392 RVA: 0x001D8C78 File Offset: 0x001D7878
		internal void Write_char(object o)
		{
			base.WriteStartDocument();
			if (o == null)
			{
				base.WriteEmptyTag("char", "");
				return;
			}
			base.WriteElementString("char", "", XmlSerializationWriter.FromChar((char)o));
		}

		// Token: 0x060043F1 RID: 17393 RVA: 0x001D8CAF File Offset: 0x001D78AF
		internal void Write_QName(object o)
		{
			base.WriteStartDocument();
			if (o == null)
			{
				base.WriteNullTagLiteral("QName", "");
				return;
			}
			base.TopLevelElement();
			base.WriteNullableQualifiedNameLiteral("QName", "", (XmlQualifiedName)o);
		}

		// Token: 0x060043F2 RID: 17394 RVA: 0x00070D8A File Offset: 0x0006F98A
		protected override void InitCallbacks()
		{
		}
	}
}
