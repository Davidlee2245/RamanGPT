using System;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x020000EA RID: 234
	internal static class ValidateNames
	{
		// Token: 0x06000B44 RID: 2884 RVA: 0x0009AF1C File Offset: 0x00099B1C
		internal static int ParseNmtoken(string s, int offset)
		{
			int num = offset;
			while (num < s.Length && ValidateNames.s_xmlCharType.IsNCNameSingleChar(s[num]))
			{
				num++;
			}
			return num - offset;
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x0009AF50 File Offset: 0x00099B50
		internal static int ParseNmtokenNoNamespaces(string s, int offset)
		{
			int num = offset;
			while (num < s.Length && (ValidateNames.s_xmlCharType.IsNameSingleChar(s[num]) || s[num] == ':'))
			{
				num++;
			}
			return num - offset;
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x0009AF90 File Offset: 0x00099B90
		internal static bool IsNmtokenNoNamespaces(string s)
		{
			int num = ValidateNames.ParseNmtokenNoNamespaces(s, 0);
			return num > 0 && num == s.Length;
		}

		// Token: 0x06000B47 RID: 2887 RVA: 0x0009AFB4 File Offset: 0x00099BB4
		internal static int ParseNameNoNamespaces(string s, int offset)
		{
			int num = offset;
			if (num < s.Length)
			{
				if (!ValidateNames.s_xmlCharType.IsStartNCNameSingleChar(s[num]) && s[num] != ':')
				{
					return 0;
				}
				num++;
				while (num < s.Length && (ValidateNames.s_xmlCharType.IsNCNameSingleChar(s[num]) || s[num] == ':'))
				{
					num++;
				}
			}
			return num - offset;
		}

		// Token: 0x06000B48 RID: 2888 RVA: 0x0009B020 File Offset: 0x00099C20
		internal static bool IsNameNoNamespaces(string s)
		{
			int num = ValidateNames.ParseNameNoNamespaces(s, 0);
			return num > 0 && num == s.Length;
		}

		// Token: 0x06000B49 RID: 2889 RVA: 0x0009B044 File Offset: 0x00099C44
		internal static int ParseNCName(string s, int offset)
		{
			int num = offset;
			if (num < s.Length)
			{
				if (!ValidateNames.s_xmlCharType.IsStartNCNameSingleChar(s[num]))
				{
					return 0;
				}
				num++;
				while (num < s.Length && ValidateNames.s_xmlCharType.IsNCNameSingleChar(s[num]))
				{
					num++;
				}
			}
			return num - offset;
		}

		// Token: 0x06000B4A RID: 2890 RVA: 0x0009B09A File Offset: 0x00099C9A
		internal static int ParseNCName(string s)
		{
			return ValidateNames.ParseNCName(s, 0);
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x0009B0A3 File Offset: 0x00099CA3
		internal static string ParseNCNameThrow(string s)
		{
			ValidateNames.ParseNCNameInternal(s, true);
			return s;
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x0009B0B0 File Offset: 0x00099CB0
		private static bool ParseNCNameInternal(string s, bool throwOnError)
		{
			int num = ValidateNames.ParseNCName(s, 0);
			if (num == 0 || num != s.Length)
			{
				if (throwOnError)
				{
					ValidateNames.ThrowInvalidName(s, 0, num);
				}
				return false;
			}
			return true;
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x0009B0E0 File Offset: 0x00099CE0
		internal static int ParseQName(string s, int offset, out int colonOffset)
		{
			colonOffset = 0;
			int num = ValidateNames.ParseNCName(s, offset);
			if (num != 0)
			{
				offset += num;
				if (offset < s.Length && s[offset] == ':')
				{
					int num2 = ValidateNames.ParseNCName(s, offset + 1);
					if (num2 != 0)
					{
						colonOffset = offset;
						num += num2 + 1;
					}
				}
			}
			return num;
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x0009B12C File Offset: 0x00099D2C
		internal static void ParseQNameThrow(string s, out string prefix, out string localName)
		{
			int num2;
			int num = ValidateNames.ParseQName(s, 0, out num2);
			if (num == 0 || num != s.Length)
			{
				ValidateNames.ThrowInvalidName(s, 0, num);
			}
			if (num2 != 0)
			{
				prefix = s.Substring(0, num2);
				localName = s.Substring(num2 + 1);
				return;
			}
			prefix = "";
			localName = s;
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x0009B17C File Offset: 0x00099D7C
		internal static void ParseNameTestThrow(string s, out string prefix, out string localName)
		{
			int num;
			if (s.Length != 0 && s[0] == '*')
			{
				string text;
				localName = (text = null);
				prefix = text;
				num = 1;
			}
			else
			{
				num = ValidateNames.ParseNCName(s, 0);
				if (num != 0)
				{
					localName = s.Substring(0, num);
					if (num < s.Length && s[num] == ':')
					{
						prefix = localName;
						int num2 = num + 1;
						if (num2 < s.Length && s[num2] == '*')
						{
							localName = null;
							num += 2;
						}
						else
						{
							int num3 = ValidateNames.ParseNCName(s, num2);
							if (num3 != 0)
							{
								localName = s.Substring(num2, num3);
								num += num3 + 1;
							}
						}
					}
					else
					{
						prefix = string.Empty;
					}
				}
				else
				{
					string text;
					localName = (text = null);
					prefix = text;
				}
			}
			if (num == 0 || num != s.Length)
			{
				ValidateNames.ThrowInvalidName(s, 0, num);
			}
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x0009B238 File Offset: 0x00099E38
		internal static void ThrowInvalidName(string s, int offsetStartChar, int offsetBadChar)
		{
			if (offsetStartChar >= s.Length)
			{
				throw new XmlException(SR.Format(SR.Xml_EmptyName, string.Empty));
			}
			if (ValidateNames.s_xmlCharType.IsNCNameSingleChar(s[offsetBadChar]) && !XmlCharType.Instance.IsStartNCNameSingleChar(s[offsetBadChar]))
			{
				throw new XmlException(SR.Xml_BadStartNameChar, XmlException.BuildCharExceptionArgs(s, offsetBadChar));
			}
			throw new XmlException(SR.Xml_BadNameChar, XmlException.BuildCharExceptionArgs(s, offsetBadChar));
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x0009B2B0 File Offset: 0x00099EB0
		internal static Exception GetInvalidNameException(string s, int offsetStartChar, int offsetBadChar)
		{
			if (offsetStartChar >= s.Length)
			{
				return new XmlException(SR.Xml_EmptyName, string.Empty);
			}
			if (ValidateNames.s_xmlCharType.IsNCNameSingleChar(s[offsetBadChar]) && !ValidateNames.s_xmlCharType.IsStartNCNameSingleChar(s[offsetBadChar]))
			{
				return new XmlException(SR.Xml_BadStartNameChar, XmlException.BuildCharExceptionArgs(s, offsetBadChar));
			}
			return new XmlException(SR.Xml_BadNameChar, XmlException.BuildCharExceptionArgs(s, offsetBadChar));
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x0009B320 File Offset: 0x00099F20
		internal static bool StartsWithXml(string s)
		{
			return s.Length >= 3 && (s[0] == 'x' || s[0] == 'X') && (s[1] == 'm' || s[1] == 'M') && (s[2] == 'l' || s[2] == 'L');
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x0009B381 File Offset: 0x00099F81
		internal static bool IsReservedNamespace(string s)
		{
			return s.Equals("http://www.w3.org/XML/1998/namespace") || s.Equals("http://www.w3.org/2000/xmlns/");
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x0009B39D File Offset: 0x00099F9D
		internal static void ValidateNameThrow(string prefix, string localName, string ns, XPathNodeType nodeKind, ValidateNames.Flags flags)
		{
			ValidateNames.ValidateNameInternal(prefix, localName, ns, nodeKind, flags, true);
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x0009B3AC File Offset: 0x00099FAC
		internal static bool ValidateName(string prefix, string localName, string ns, XPathNodeType nodeKind, ValidateNames.Flags flags)
		{
			return ValidateNames.ValidateNameInternal(prefix, localName, ns, nodeKind, flags, false);
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x0009B3BC File Offset: 0x00099FBC
		private static bool ValidateNameInternal(string prefix, string localName, string ns, XPathNodeType nodeKind, ValidateNames.Flags flags, bool throwOnError)
		{
			if ((flags & ValidateNames.Flags.NCNames) != (ValidateNames.Flags)0)
			{
				if (prefix.Length != 0 && !ValidateNames.ParseNCNameInternal(prefix, throwOnError))
				{
					return false;
				}
				if (localName.Length != 0 && !ValidateNames.ParseNCNameInternal(localName, throwOnError))
				{
					return false;
				}
			}
			if ((flags & ValidateNames.Flags.CheckLocalName) != (ValidateNames.Flags)0)
			{
				if (nodeKind != XPathNodeType.Element)
				{
					if (nodeKind != XPathNodeType.Attribute)
					{
						if (nodeKind != XPathNodeType.ProcessingInstruction)
						{
							if (localName.Length == 0)
							{
								goto IL_FA;
							}
							if (throwOnError)
							{
								throw new XmlException(SR.XmlNoNameAllowed, nodeKind.ToString());
							}
							return false;
						}
						else
						{
							if (localName.Length != 0 && (localName.Length != 3 || !ValidateNames.StartsWithXml(localName)))
							{
								goto IL_FA;
							}
							if (throwOnError)
							{
								throw new XmlException(SR.Xml_InvalidPIName, localName);
							}
							return false;
						}
					}
					else if (ns.Length == 0 && localName.Equals("xmlns"))
					{
						if (throwOnError)
						{
							throw new XmlException(SR.XmlBadName, new string[]
							{
								nodeKind.ToString(),
								localName
							});
						}
						return false;
					}
				}
				if (localName.Length == 0)
				{
					if (throwOnError)
					{
						throw new XmlException(SR.Xdom_Empty_LocalName, string.Empty);
					}
					return false;
				}
			}
			IL_FA:
			if ((flags & ValidateNames.Flags.CheckPrefixMapping) != (ValidateNames.Flags)0)
			{
				if (nodeKind - XPathNodeType.Element > 2)
				{
					if (nodeKind != XPathNodeType.ProcessingInstruction)
					{
						if (prefix.Length != 0 || ns.Length != 0)
						{
							if (throwOnError)
							{
								throw new XmlException(SR.XmlNoNameAllowed, nodeKind.ToString());
							}
							return false;
						}
					}
					else if (prefix.Length != 0 || ns.Length != 0)
					{
						if (throwOnError)
						{
							throw new XmlException(SR.Xml_InvalidPIName, ValidateNames.CreateName(prefix, localName));
						}
						return false;
					}
				}
				else if (ns.Length == 0)
				{
					if (prefix.Length != 0)
					{
						if (throwOnError)
						{
							throw new XmlException(SR.Xml_PrefixForEmptyNs, string.Empty);
						}
						return false;
					}
				}
				else if (prefix.Length == 0 && nodeKind == XPathNodeType.Attribute)
				{
					if (throwOnError)
					{
						throw new XmlException(SR.XmlBadName, new string[]
						{
							nodeKind.ToString(),
							localName
						});
					}
					return false;
				}
				else if (prefix.Equals("xml"))
				{
					if (!ns.Equals("http://www.w3.org/XML/1998/namespace"))
					{
						if (throwOnError)
						{
							throw new XmlException(SR.Xml_XmlPrefix, string.Empty);
						}
						return false;
					}
				}
				else if (prefix.Equals("xmlns"))
				{
					if (throwOnError)
					{
						throw new XmlException(SR.Xml_XmlnsPrefix, string.Empty);
					}
					return false;
				}
				else if (ValidateNames.IsReservedNamespace(ns))
				{
					if (throwOnError)
					{
						throw new XmlException(SR.Xml_NamespaceDeclXmlXmlns, string.Empty);
					}
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x0009B609 File Offset: 0x0009A209
		private static string CreateName(string prefix, string localName)
		{
			if (prefix.Length == 0)
			{
				return localName;
			}
			return prefix + ":" + localName;
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x0009B624 File Offset: 0x0009A224
		internal static void SplitQName(string name, out string prefix, out string lname)
		{
			int num = name.IndexOf(':');
			if (-1 == num)
			{
				prefix = string.Empty;
				lname = name;
				return;
			}
			if (num == 0 || name.Length - 1 == num)
			{
				string xml_BadNameChar = SR.Xml_BadNameChar;
				object[] args = XmlException.BuildCharExceptionArgs(':', '\0');
				throw new ArgumentException(SR.Format(xml_BadNameChar, args), "name");
			}
			prefix = name.Substring(0, num);
			num++;
			lname = name.Substring(num, name.Length - num);
		}

		// Token: 0x040004B6 RID: 1206
		private static XmlCharType s_xmlCharType = XmlCharType.Instance;

		// Token: 0x020000EB RID: 235
		internal enum Flags
		{
			// Token: 0x040004B8 RID: 1208
			NCNames = 1,
			// Token: 0x040004B9 RID: 1209
			CheckLocalName,
			// Token: 0x040004BA RID: 1210
			CheckPrefixMapping = 4,
			// Token: 0x040004BB RID: 1211
			All = 7,
			// Token: 0x040004BC RID: 1212
			AllExceptNCNames = 6,
			// Token: 0x040004BD RID: 1213
			AllExceptPrefixMapping = 3
		}
	}
}
