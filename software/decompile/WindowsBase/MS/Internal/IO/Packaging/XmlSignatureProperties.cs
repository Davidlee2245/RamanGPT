using System;
using System.Globalization;
using System.Xml;
using MS.Internal.WindowsBase;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x020000CE RID: 206
	internal static class XmlSignatureProperties
	{
		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000681 RID: 1665 RVA: 0x0003BD64 File Offset: 0x0003A364
		internal static string DefaultDateTimeFormat
		{
			get
			{
				return XmlSignatureProperties._dateTimePatternMap[0].Format;
			}
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x0003BD76 File Offset: 0x0003A376
		internal static bool LegalFormat(string candidateFormat)
		{
			if (candidateFormat == null)
			{
				throw new ArgumentNullException("candidateFormat");
			}
			return XmlSignatureProperties.GetIndex(candidateFormat) != -1;
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x0003BD94 File Offset: 0x0003A394
		internal static XmlElement AssembleSignatureProperties(XmlDocument xDoc, DateTime dateTime, string xmlDateTimeFormat, string signatureId)
		{
			Invariant.Assert(xDoc != null);
			Invariant.Assert(signatureId != null);
			if (xmlDateTimeFormat == null)
			{
				xmlDateTimeFormat = XmlSignatureProperties.DefaultDateTimeFormat;
			}
			string[] array = XmlSignatureProperties.ConvertXmlFormatStringToDateTimeFormatString(xmlDateTimeFormat);
			XmlElement xmlElement = xDoc.CreateElement(XTable.Get(XTable.ID.SignaturePropertiesTagName), "http://www.w3.org/2000/09/xmldsig#");
			XmlElement xmlElement2 = xDoc.CreateElement(XTable.Get(XTable.ID.SignaturePropertyTagName), "http://www.w3.org/2000/09/xmldsig#");
			xmlElement.AppendChild(xmlElement2);
			XmlAttribute xmlAttribute = xDoc.CreateAttribute(XTable.Get(XTable.ID.SignaturePropertyIdAttrName));
			xmlAttribute.Value = XTable.Get(XTable.ID.SignaturePropertyIdAttrValue);
			xmlElement2.Attributes.Append(xmlAttribute);
			XmlAttribute xmlAttribute2 = xDoc.CreateAttribute(XTable.Get(XTable.ID.TargetAttrName));
			xmlAttribute2.Value = "#" + signatureId;
			xmlElement2.Attributes.Append(xmlAttribute2);
			XmlElement xmlElement3 = xDoc.CreateElement(XTable.Get(XTable.ID.SignatureTimeTagName), XTable.Get(XTable.ID.OpcSignatureNamespace));
			XmlElement xmlElement4 = xDoc.CreateElement(XTable.Get(XTable.ID.SignatureTimeFormatTagName), XTable.Get(XTable.ID.OpcSignatureNamespace));
			XmlElement xmlElement5 = xDoc.CreateElement(XTable.Get(XTable.ID.SignatureTimeValueTagName), XTable.Get(XTable.ID.OpcSignatureNamespace));
			xmlElement4.AppendChild(xDoc.CreateTextNode(xmlDateTimeFormat));
			xmlElement5.AppendChild(xDoc.CreateTextNode(XmlSignatureProperties.DateTimeToXmlFormattedTime(dateTime, array[0])));
			xmlElement3.AppendChild(xmlElement4);
			xmlElement3.AppendChild(xmlElement5);
			xmlElement2.AppendChild(xmlElement3);
			return xmlElement;
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x0003BEC8 File Offset: 0x0003A4C8
		internal static DateTime ParseSigningTime(XmlReader reader, string signatureId, out string timeFormat)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			bool flag = false;
			bool flag2 = false;
			string strB = "http://www.w3.org/2000/09/xmldsig#";
			string text = XTable.Get(XTable.ID.SignaturePropertyTagName);
			string strA = XTable.Get(XTable.ID.SignaturePropertiesTagName);
			DateTime result = DateTime.Now;
			timeFormat = null;
			while (reader.Read())
			{
				if (reader.MoveToContent() == XmlNodeType.Element && string.CompareOrdinal(reader.NamespaceURI, strB) == 0 && string.CompareOrdinal(reader.LocalName, text) == 0 && reader.Depth == 2)
				{
					if (XmlSignatureProperties.VerifyIdAttribute(reader))
					{
						if (flag2)
						{
							throw new XmlException(SR.Get("PackageSignatureCorruption"));
						}
						flag2 = true;
						if (XmlSignatureProperties.VerifyTargetAttribute(reader, signatureId))
						{
							result = XmlSignatureProperties.ParseSignatureTimeTag(reader, out timeFormat);
							flag = true;
						}
					}
				}
				else if ((string.CompareOrdinal(text, reader.LocalName) != 0 || reader.NodeType != XmlNodeType.EndElement) && reader.Depth <= 2)
				{
					if (string.CompareOrdinal(strA, reader.LocalName) != 0 || reader.NodeType != XmlNodeType.EndElement)
					{
						throw new XmlException(SR.Get("RequiredTagNotFound", new object[]
						{
							text
						}));
					}
					break;
				}
			}
			if (!flag)
			{
				throw new XmlException(SR.Get("PackageSignatureCorruption"));
			}
			return result;
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x0003BFE4 File Offset: 0x0003A5E4
		private static DateTime ParseSignatureTimeTag(XmlReader reader, out string timeFormat)
		{
			int num = 0;
			string strB = XTable.Get(XTable.ID.OpcSignatureNamespace);
			string strA = XTable.Get(XTable.ID.SignaturePropertyTagName);
			string text = XTable.Get(XTable.ID.SignatureTimeTagName);
			string strB2 = XTable.Get(XTable.ID.SignatureTimeValueTagName);
			string strB3 = XTable.Get(XTable.ID.SignatureTimeFormatTagName);
			timeFormat = null;
			string text2 = null;
			if (reader.Read() && reader.MoveToContent() == XmlNodeType.Element && string.CompareOrdinal(reader.NamespaceURI, strB) == 0 && string.CompareOrdinal(reader.LocalName, text) == 0 && reader.Depth == 3 && PackagingUtilities.GetNonXmlnsAttributeCount(reader) == num)
			{
				while (reader.Read())
				{
					if (string.CompareOrdinal(reader.NamespaceURI, strB) == 0 && reader.MoveToContent() == XmlNodeType.Element && reader.Depth == 4)
					{
						if (string.CompareOrdinal(reader.LocalName, strB2) == 0 && PackagingUtilities.GetNonXmlnsAttributeCount(reader) == num)
						{
							if (text2 != null || !reader.Read() || reader.MoveToContent() != XmlNodeType.Text || reader.Depth != 5)
							{
								throw new XmlException(SR.Get("PackageSignatureCorruption"));
							}
							text2 = reader.ReadContentAsString();
						}
						else
						{
							if (string.CompareOrdinal(reader.LocalName, strB3) != 0 || PackagingUtilities.GetNonXmlnsAttributeCount(reader) != num)
							{
								throw new XmlException(SR.Get("PackageSignatureCorruption"));
							}
							if (timeFormat != null || !reader.Read() || reader.MoveToContent() != XmlNodeType.Text || reader.Depth != 5)
							{
								throw new XmlException(SR.Get("PackageSignatureCorruption"));
							}
							timeFormat = reader.ReadContentAsString();
						}
					}
					else
					{
						if (string.CompareOrdinal(text, reader.LocalName) != 0 || reader.NodeType != XmlNodeType.EndElement)
						{
							throw new XmlException(SR.Get("PackageSignatureCorruption"));
						}
						if (!reader.Read() || reader.MoveToContent() != XmlNodeType.EndElement || string.CompareOrdinal(strA, reader.LocalName) != 0)
						{
							throw new XmlException(SR.Get("PackageSignatureCorruption"));
						}
						IL_1E2:
						if (text2 != null && timeFormat != null)
						{
							return XmlSignatureProperties.XmlFormattedTimeToDateTime(text2, timeFormat);
						}
						throw new XmlException(SR.Get("PackageSignatureCorruption"));
					}
				}
				goto IL_1E2;
			}
			throw new XmlException(SR.Get("RequiredTagNotFound", new object[]
			{
				text
			}));
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x0003C1F4 File Offset: 0x0003A7F4
		private static string DateTimeToXmlFormattedTime(DateTime dt, string format)
		{
			return dt.ToString(format, new DateTimeFormatInfo
			{
				FullDateTimePattern = format
			});
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x0003C218 File Offset: 0x0003A818
		private static DateTime XmlFormattedTimeToDateTime(string s, string format)
		{
			string[] formats = XmlSignatureProperties.ConvertXmlFormatStringToDateTimeFormatString(format);
			return DateTime.ParseExact(s, formats, new DateTimeFormatInfo
			{
				FullDateTimePattern = format
			}, DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite | DateTimeStyles.NoCurrentDateDefault);
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x0003C244 File Offset: 0x0003A844
		private static int GetIndex(string format)
		{
			for (int i = 0; i < XmlSignatureProperties._dateTimePatternMap.GetLength(0); i++)
			{
				if (string.CompareOrdinal(XmlSignatureProperties._dateTimePatternMap[i].Format, format) == 0)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x0003C282 File Offset: 0x0003A882
		private static string[] ConvertXmlFormatStringToDateTimeFormatString(string format)
		{
			return XmlSignatureProperties._dateTimePatternMap[XmlSignatureProperties.GetIndex(format)].Patterns;
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x0003C29C File Offset: 0x0003A89C
		private static bool VerifyIdAttribute(XmlReader reader)
		{
			string attribute = reader.GetAttribute(XTable.Get(XTable.ID.SignaturePropertyIdAttrName));
			return attribute != null && string.CompareOrdinal(attribute, XTable.Get(XTable.ID.SignaturePropertyIdAttrValue)) == 0;
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x0003C2CC File Offset: 0x0003A8CC
		private static bool VerifyTargetAttribute(XmlReader reader, string signatureId)
		{
			string attribute = reader.GetAttribute(XTable.Get(XTable.ID.TargetAttrName));
			return attribute != null && (string.CompareOrdinal(attribute, string.Empty) == 0 || (signatureId != null && string.CompareOrdinal(attribute, "#" + signatureId) == 0));
		}

		// Token: 0x04000CC1 RID: 3265
		private static readonly XmlSignatureProperties.TimeFormatMapEntry[] _dateTimePatternMap = new XmlSignatureProperties.TimeFormatMapEntry[]
		{
			new XmlSignatureProperties.TimeFormatMapEntry("YYYY-MM-DDThh:mm:ss.sTZD", new string[]
			{
				"yyyy-MM-ddTHH:mm:ss.fzzz",
				"yyyy-MM-ddTHH:mm:ss.fZ"
			}),
			new XmlSignatureProperties.TimeFormatMapEntry("YYYY-MM-DDThh:mm:ssTZD", new string[]
			{
				"yyyy-MM-ddTHH:mm:sszzz",
				"yyyy-MM-ddTHH:mm:ssZ"
			}),
			new XmlSignatureProperties.TimeFormatMapEntry("YYYY-MM-DDThh:mmTZD", new string[]
			{
				"yyyy-MM-ddTHH:mmzzz",
				"yyyy-MM-ddTHH:mmZ"
			}),
			new XmlSignatureProperties.TimeFormatMapEntry("YYYY-MM-DD", new string[]
			{
				"yyyy-MM-dd"
			}),
			new XmlSignatureProperties.TimeFormatMapEntry("YYYY-MM", new string[]
			{
				"yyyy-MM"
			}),
			new XmlSignatureProperties.TimeFormatMapEntry("YYYY", new string[]
			{
				"yyyy"
			})
		};

		// Token: 0x020002E8 RID: 744
		private struct TimeFormatMapEntry
		{
			// Token: 0x060015BF RID: 5567 RVA: 0x00060717 File Offset: 0x0005ED17
			public TimeFormatMapEntry(string xmlFormatString, string[] dateTimePatterns)
			{
				this._xmlFormatString = xmlFormatString;
				this._dateTimePatterns = dateTimePatterns;
			}

			// Token: 0x17000380 RID: 896
			// (get) Token: 0x060015C0 RID: 5568 RVA: 0x00060727 File Offset: 0x0005ED27
			public string Format
			{
				get
				{
					return this._xmlFormatString;
				}
			}

			// Token: 0x17000381 RID: 897
			// (get) Token: 0x060015C1 RID: 5569 RVA: 0x0006072F File Offset: 0x0005ED2F
			public string[] Patterns
			{
				get
				{
					return this._dateTimePatterns;
				}
			}

			// Token: 0x04001994 RID: 6548
			private string _xmlFormatString;

			// Token: 0x04001995 RID: 6549
			private string[] _dateTimePatterns;
		}
	}
}
