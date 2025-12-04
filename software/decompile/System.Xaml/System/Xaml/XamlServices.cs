using System;
using System.Globalization;
using System.IO;
using System.Xml;

namespace System.Xaml
{
	// Token: 0x0200004C RID: 76
	public static class XamlServices
	{
		// Token: 0x0600033F RID: 831 RVA: 0x00024C88 File Offset: 0x00023A88
		public static object Parse(string xaml)
		{
			if (xaml == null)
			{
				throw new ArgumentNullException("xaml");
			}
			object result;
			using (XmlReader xmlReader = XmlReader.Create(new StringReader(xaml)))
			{
				result = XamlServices.Load(new XamlXmlReader(xmlReader));
			}
			return result;
		}

		// Token: 0x06000340 RID: 832 RVA: 0x00024CD8 File Offset: 0x00023AD8
		public static object Load(string fileName)
		{
			if (fileName == null)
			{
				throw new ArgumentNullException("fileName");
			}
			object result;
			using (XmlReader xmlReader = XmlReader.Create(fileName))
			{
				result = XamlServices.Load(new XamlXmlReader(xmlReader));
			}
			return result;
		}

		// Token: 0x06000341 RID: 833 RVA: 0x00024D24 File Offset: 0x00023B24
		public static object Load(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			object result;
			using (XmlReader xmlReader = XmlReader.Create(stream))
			{
				result = XamlServices.Load(new XamlXmlReader(xmlReader));
			}
			return result;
		}

		// Token: 0x06000342 RID: 834 RVA: 0x00024D70 File Offset: 0x00023B70
		public static object Load(TextReader textReader)
		{
			if (textReader == null)
			{
				throw new ArgumentNullException("textReader");
			}
			object result;
			using (XmlReader xmlReader = XmlReader.Create(textReader))
			{
				result = XamlServices.Load(new XamlXmlReader(xmlReader));
			}
			return result;
		}

		// Token: 0x06000343 RID: 835 RVA: 0x00024DBC File Offset: 0x00023BBC
		public static object Load(XmlReader xmlReader)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			object result;
			using (XamlXmlReader xamlXmlReader = new XamlXmlReader(xmlReader))
			{
				result = XamlServices.Load(xamlXmlReader);
			}
			return result;
		}

		// Token: 0x06000344 RID: 836 RVA: 0x00024E04 File Offset: 0x00023C04
		public static object Load(XamlReader xamlReader)
		{
			if (xamlReader == null)
			{
				throw new ArgumentNullException("xamlReader");
			}
			XamlObjectWriter xamlObjectWriter = new XamlObjectWriter(xamlReader.SchemaContext);
			XamlServices.Transform(xamlReader, xamlObjectWriter);
			return xamlObjectWriter.Result;
		}

		// Token: 0x06000345 RID: 837 RVA: 0x00024E38 File Offset: 0x00023C38
		public static void Transform(XamlReader xamlReader, XamlWriter xamlWriter)
		{
			XamlServices.Transform(xamlReader, xamlWriter, true);
		}

		// Token: 0x06000346 RID: 838 RVA: 0x00024E44 File Offset: 0x00023C44
		public static void Transform(XamlReader xamlReader, XamlWriter xamlWriter, bool closeWriter)
		{
			if (xamlReader == null)
			{
				throw new ArgumentNullException("xamlReader");
			}
			if (xamlWriter == null)
			{
				throw new ArgumentNullException("xamlWriter");
			}
			IXamlLineInfo xamlLineInfo = xamlReader as IXamlLineInfo;
			IXamlLineInfoConsumer xamlLineInfoConsumer = xamlWriter as IXamlLineInfoConsumer;
			bool flag = false;
			if (xamlLineInfo != null && xamlLineInfo.HasLineInfo && xamlLineInfoConsumer != null && xamlLineInfoConsumer.ShouldProvideLineInfo)
			{
				flag = true;
			}
			while (xamlReader.Read())
			{
				if (flag && xamlLineInfo.LineNumber != 0)
				{
					xamlLineInfoConsumer.SetLineInfo(xamlLineInfo.LineNumber, xamlLineInfo.LinePosition);
				}
				xamlWriter.WriteNode(xamlReader);
			}
			if (closeWriter)
			{
				xamlWriter.Close();
			}
		}

		// Token: 0x06000347 RID: 839 RVA: 0x00024ECC File Offset: 0x00023CCC
		public static string Save(object instance)
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
			using (XmlWriter xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings
			{
				Indent = true,
				OmitXmlDeclaration = true
			}))
			{
				XamlServices.Save(xmlWriter, instance);
			}
			return stringWriter.ToString();
		}

		// Token: 0x06000348 RID: 840 RVA: 0x00024F28 File Offset: 0x00023D28
		public static void Save(string fileName, object instance)
		{
			if (fileName == null)
			{
				throw new ArgumentNullException("fileName");
			}
			if (string.IsNullOrEmpty(fileName))
			{
				throw new ArgumentException(SR.Get("StringIsNullOrEmpty"), "fileName");
			}
			using (XmlWriter xmlWriter = XmlWriter.Create(fileName, new XmlWriterSettings
			{
				Indent = true,
				OmitXmlDeclaration = true
			}))
			{
				XamlServices.Save(xmlWriter, instance);
				xmlWriter.Flush();
			}
		}

		// Token: 0x06000349 RID: 841 RVA: 0x00024FA4 File Offset: 0x00023DA4
		public static void Save(Stream stream, object instance)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			using (XmlWriter xmlWriter = XmlWriter.Create(stream, new XmlWriterSettings
			{
				Indent = true,
				OmitXmlDeclaration = true
			}))
			{
				XamlServices.Save(xmlWriter, instance);
				xmlWriter.Flush();
			}
		}

		// Token: 0x0600034A RID: 842 RVA: 0x00025004 File Offset: 0x00023E04
		public static void Save(TextWriter writer, object instance)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			using (XmlWriter xmlWriter = XmlWriter.Create(writer, new XmlWriterSettings
			{
				Indent = true,
				OmitXmlDeclaration = true
			}))
			{
				XamlServices.Save(xmlWriter, instance);
				xmlWriter.Flush();
			}
		}

		// Token: 0x0600034B RID: 843 RVA: 0x00025064 File Offset: 0x00023E64
		public static void Save(XmlWriter writer, object instance)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			using (XamlXmlWriter xamlXmlWriter = new XamlXmlWriter(writer, new XamlSchemaContext()))
			{
				XamlServices.Save(xamlXmlWriter, instance);
			}
		}

		// Token: 0x0600034C RID: 844 RVA: 0x000250B0 File Offset: 0x00023EB0
		public static void Save(XamlWriter writer, object instance)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			XamlServices.Transform(new XamlObjectReader(instance, writer.SchemaContext), writer);
		}
	}
}
