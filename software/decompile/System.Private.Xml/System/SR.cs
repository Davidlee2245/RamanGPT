using System;
using System.Resources;
using FxResources.System.Private.Xml;

namespace System
{
	// Token: 0x0200006E RID: 110
	internal static class SR
	{
		// Token: 0x06000363 RID: 867 RVA: 0x0007B1F7 File Offset: 0x00079DF7
		private static bool UsingResourceKeys()
		{
			return System.SR.s_usingResourceKeys;
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0007B200 File Offset: 0x00079E00
		internal static string GetResourceString(string resourceKey, string defaultString = null)
		{
			if (System.SR.UsingResourceKeys())
			{
				return defaultString ?? resourceKey;
			}
			string text = null;
			try
			{
				text = System.SR.ResourceManager.GetString(resourceKey);
			}
			catch (MissingManifestResourceException)
			{
			}
			if (defaultString != null && resourceKey.Equals(text))
			{
				return defaultString;
			}
			return text;
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0007B250 File Offset: 0x00079E50
		internal static string Format(string resourceFormat, object p1)
		{
			if (System.SR.UsingResourceKeys())
			{
				return string.Join(", ", new object[]
				{
					resourceFormat,
					p1
				});
			}
			return string.Format(resourceFormat, p1);
		}

		// Token: 0x06000366 RID: 870 RVA: 0x0007B279 File Offset: 0x00079E79
		internal static string Format(string resourceFormat, object p1, object p2)
		{
			if (System.SR.UsingResourceKeys())
			{
				return string.Join(", ", new object[]
				{
					resourceFormat,
					p1,
					p2
				});
			}
			return string.Format(resourceFormat, p1, p2);
		}

		// Token: 0x06000367 RID: 871 RVA: 0x0007B2A7 File Offset: 0x00079EA7
		internal static string Format(string resourceFormat, object p1, object p2, object p3)
		{
			if (System.SR.UsingResourceKeys())
			{
				return string.Join(", ", new object[]
				{
					resourceFormat,
					p1,
					p2,
					p3
				});
			}
			return string.Format(resourceFormat, p1, p2, p3);
		}

		// Token: 0x06000368 RID: 872 RVA: 0x0007B2DA File Offset: 0x00079EDA
		internal static string Format(string resourceFormat, params object[] args)
		{
			if (args == null)
			{
				return resourceFormat;
			}
			if (System.SR.UsingResourceKeys())
			{
				return resourceFormat + ", " + string.Join(", ", args);
			}
			return string.Format(resourceFormat, args);
		}

		// Token: 0x06000369 RID: 873 RVA: 0x0007B306 File Offset: 0x00079F06
		internal static string Format(IFormatProvider provider, string resourceFormat, object p1)
		{
			if (System.SR.UsingResourceKeys())
			{
				return string.Join(", ", new object[]
				{
					resourceFormat,
					p1
				});
			}
			return string.Format(provider, resourceFormat, p1);
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600036A RID: 874 RVA: 0x0007B330 File Offset: 0x00079F30
		internal static ResourceManager ResourceManager
		{
			get
			{
				ResourceManager result;
				if ((result = System.SR.s_resourceManager) == null)
				{
					result = (System.SR.s_resourceManager = new ResourceManager(typeof(FxResources.System.Private.Xml.SR)));
				}
				return result;
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600036B RID: 875 RVA: 0x0007B350 File Offset: 0x00079F50
		internal static string Xml_UserException
		{
			get
			{
				return System.SR.GetResourceString("Xml_UserException", null);
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x0600036C RID: 876 RVA: 0x0007B35D File Offset: 0x00079F5D
		internal static string Xml_DefaultException
		{
			get
			{
				return System.SR.GetResourceString("Xml_DefaultException", null);
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x0600036D RID: 877 RVA: 0x0007B36A File Offset: 0x00079F6A
		internal static string Xml_InvalidOperation
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidOperation", null);
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x0600036E RID: 878 RVA: 0x0007B377 File Offset: 0x00079F77
		internal static string Xml_ErrorFilePosition
		{
			get
			{
				return System.SR.GetResourceString("Xml_ErrorFilePosition", null);
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x0600036F RID: 879 RVA: 0x0007B384 File Offset: 0x00079F84
		internal static string Xml_StackOverflow
		{
			get
			{
				return System.SR.GetResourceString("Xml_StackOverflow", null);
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000370 RID: 880 RVA: 0x0007B391 File Offset: 0x00079F91
		internal static string Xslt_NoStylesheetLoaded
		{
			get
			{
				return System.SR.GetResourceString("Xslt_NoStylesheetLoaded", null);
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000371 RID: 881 RVA: 0x0007B39E File Offset: 0x00079F9E
		internal static string Xslt_NotCompiledStylesheet
		{
			get
			{
				return System.SR.GetResourceString("Xslt_NotCompiledStylesheet", null);
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000372 RID: 882 RVA: 0x0007B3AB File Offset: 0x00079FAB
		internal static string Xslt_IncompatibleCompiledStylesheetVersion
		{
			get
			{
				return System.SR.GetResourceString("Xslt_IncompatibleCompiledStylesheetVersion", null);
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000373 RID: 883 RVA: 0x0007B3B8 File Offset: 0x00079FB8
		internal static string Xml_AsyncIsRunningException
		{
			get
			{
				return System.SR.GetResourceString("Xml_AsyncIsRunningException", null);
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000374 RID: 884 RVA: 0x0007B3C5 File Offset: 0x00079FC5
		internal static string Xml_ReaderAsyncNotSetException
		{
			get
			{
				return System.SR.GetResourceString("Xml_ReaderAsyncNotSetException", null);
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000375 RID: 885 RVA: 0x0007B3D2 File Offset: 0x00079FD2
		internal static string Xml_UnclosedQuote
		{
			get
			{
				return System.SR.GetResourceString("Xml_UnclosedQuote", null);
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000376 RID: 886 RVA: 0x0007B3DF File Offset: 0x00079FDF
		internal static string Xml_UnexpectedEOF
		{
			get
			{
				return System.SR.GetResourceString("Xml_UnexpectedEOF", null);
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000377 RID: 887 RVA: 0x0007B3EC File Offset: 0x00079FEC
		internal static string Xml_UnexpectedEOF1
		{
			get
			{
				return System.SR.GetResourceString("Xml_UnexpectedEOF1", null);
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000378 RID: 888 RVA: 0x0007B3F9 File Offset: 0x00079FF9
		internal static string Xml_UnexpectedEOFInElementContent
		{
			get
			{
				return System.SR.GetResourceString("Xml_UnexpectedEOFInElementContent", null);
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000379 RID: 889 RVA: 0x0007B406 File Offset: 0x0007A006
		internal static string Xml_BadStartNameChar
		{
			get
			{
				return System.SR.GetResourceString("Xml_BadStartNameChar", null);
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600037A RID: 890 RVA: 0x0007B413 File Offset: 0x0007A013
		internal static string Xml_BadNameChar
		{
			get
			{
				return System.SR.GetResourceString("Xml_BadNameChar", null);
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x0600037B RID: 891 RVA: 0x0007B420 File Offset: 0x0007A020
		internal static string Xml_BadDecimalEntity
		{
			get
			{
				return System.SR.GetResourceString("Xml_BadDecimalEntity", null);
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x0600037C RID: 892 RVA: 0x0007B42D File Offset: 0x0007A02D
		internal static string Xml_BadHexEntity
		{
			get
			{
				return System.SR.GetResourceString("Xml_BadHexEntity", null);
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x0600037D RID: 893 RVA: 0x0007B43A File Offset: 0x0007A03A
		internal static string Xml_MissingByteOrderMark
		{
			get
			{
				return System.SR.GetResourceString("Xml_MissingByteOrderMark", null);
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600037E RID: 894 RVA: 0x0007B447 File Offset: 0x0007A047
		internal static string Xml_UnknownEncoding
		{
			get
			{
				return System.SR.GetResourceString("Xml_UnknownEncoding", null);
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600037F RID: 895 RVA: 0x0007B454 File Offset: 0x0007A054
		internal static string Xml_InternalError
		{
			get
			{
				return System.SR.GetResourceString("Xml_InternalError", null);
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000380 RID: 896 RVA: 0x0007B461 File Offset: 0x0007A061
		internal static string Xml_InvalidCharInThisEncoding
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidCharInThisEncoding", null);
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000381 RID: 897 RVA: 0x0007B46E File Offset: 0x0007A06E
		internal static string Xml_ErrorPosition
		{
			get
			{
				return System.SR.GetResourceString("Xml_ErrorPosition", null);
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000382 RID: 898 RVA: 0x0007B47B File Offset: 0x0007A07B
		internal static string Xml_MessageWithErrorPosition
		{
			get
			{
				return System.SR.GetResourceString("Xml_MessageWithErrorPosition", null);
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000383 RID: 899 RVA: 0x0007B488 File Offset: 0x0007A088
		internal static string Xml_UnexpectedTokenEx
		{
			get
			{
				return System.SR.GetResourceString("Xml_UnexpectedTokenEx", null);
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000384 RID: 900 RVA: 0x0007B495 File Offset: 0x0007A095
		internal static string Xml_UnexpectedTokens2
		{
			get
			{
				return System.SR.GetResourceString("Xml_UnexpectedTokens2", null);
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000385 RID: 901 RVA: 0x0007B4A2 File Offset: 0x0007A0A2
		internal static string Xml_ExpectingWhiteSpace
		{
			get
			{
				return System.SR.GetResourceString("Xml_ExpectingWhiteSpace", null);
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000386 RID: 902 RVA: 0x0007B4AF File Offset: 0x0007A0AF
		internal static string Xml_TagMismatchEx
		{
			get
			{
				return System.SR.GetResourceString("Xml_TagMismatchEx", null);
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000387 RID: 903 RVA: 0x0007B4BC File Offset: 0x0007A0BC
		internal static string Xml_UnexpectedEndTag
		{
			get
			{
				return System.SR.GetResourceString("Xml_UnexpectedEndTag", null);
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000388 RID: 904 RVA: 0x0007B4C9 File Offset: 0x0007A0C9
		internal static string Xml_UnknownNs
		{
			get
			{
				return System.SR.GetResourceString("Xml_UnknownNs", null);
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000389 RID: 905 RVA: 0x0007B4D6 File Offset: 0x0007A0D6
		internal static string Xml_BadAttributeChar
		{
			get
			{
				return System.SR.GetResourceString("Xml_BadAttributeChar", null);
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x0600038A RID: 906 RVA: 0x0007B4E3 File Offset: 0x0007A0E3
		internal static string Xml_ExpectExternalOrClose
		{
			get
			{
				return System.SR.GetResourceString("Xml_ExpectExternalOrClose", null);
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x0600038B RID: 907 RVA: 0x0007B4F0 File Offset: 0x0007A0F0
		internal static string Xml_MissingRoot
		{
			get
			{
				return System.SR.GetResourceString("Xml_MissingRoot", null);
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600038C RID: 908 RVA: 0x0007B4FD File Offset: 0x0007A0FD
		internal static string Xml_MultipleRoots
		{
			get
			{
				return System.SR.GetResourceString("Xml_MultipleRoots", null);
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600038D RID: 909 RVA: 0x0007B50A File Offset: 0x0007A10A
		internal static string Xml_InvalidRootData
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidRootData", null);
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x0600038E RID: 910 RVA: 0x0007B517 File Offset: 0x0007A117
		internal static string Xml_XmlDeclNotFirst
		{
			get
			{
				return System.SR.GetResourceString("Xml_XmlDeclNotFirst", null);
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x0600038F RID: 911 RVA: 0x0007B524 File Offset: 0x0007A124
		internal static string Xml_InvalidXmlDecl
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidXmlDecl", null);
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000390 RID: 912 RVA: 0x0007B531 File Offset: 0x0007A131
		internal static string Xml_InvalidNodeType
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidNodeType", null);
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000391 RID: 913 RVA: 0x0007B53E File Offset: 0x0007A13E
		internal static string Xml_InvalidPIName
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidPIName", null);
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000392 RID: 914 RVA: 0x0007B54B File Offset: 0x0007A14B
		internal static string Xml_InvalidXmlSpace
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidXmlSpace", null);
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000393 RID: 915 RVA: 0x0007B558 File Offset: 0x0007A158
		internal static string Xml_InvalidVersionNumber
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidVersionNumber", null);
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000394 RID: 916 RVA: 0x0007B565 File Offset: 0x0007A165
		internal static string Xml_DupAttributeName
		{
			get
			{
				return System.SR.GetResourceString("Xml_DupAttributeName", null);
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000395 RID: 917 RVA: 0x0007B572 File Offset: 0x0007A172
		internal static string Xml_BadDTDLocation
		{
			get
			{
				return System.SR.GetResourceString("Xml_BadDTDLocation", null);
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000396 RID: 918 RVA: 0x0007B57F File Offset: 0x0007A17F
		internal static string Xml_ElementNotFound
		{
			get
			{
				return System.SR.GetResourceString("Xml_ElementNotFound", null);
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000397 RID: 919 RVA: 0x0007B58C File Offset: 0x0007A18C
		internal static string Xml_ElementNotFoundNs
		{
			get
			{
				return System.SR.GetResourceString("Xml_ElementNotFoundNs", null);
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000398 RID: 920 RVA: 0x0007B599 File Offset: 0x0007A199
		internal static string Xml_PartialContentNodeTypeNotSupportedEx
		{
			get
			{
				return System.SR.GetResourceString("Xml_PartialContentNodeTypeNotSupportedEx", null);
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000399 RID: 921 RVA: 0x0007B5A6 File Offset: 0x0007A1A6
		internal static string Xml_MultipleDTDsProvided
		{
			get
			{
				return System.SR.GetResourceString("Xml_MultipleDTDsProvided", null);
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x0600039A RID: 922 RVA: 0x0007B5B3 File Offset: 0x0007A1B3
		internal static string Xml_CanNotBindToReservedNamespace
		{
			get
			{
				return System.SR.GetResourceString("Xml_CanNotBindToReservedNamespace", null);
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x0600039B RID: 923 RVA: 0x0007B5C0 File Offset: 0x0007A1C0
		internal static string Xml_InvalidCharacter
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidCharacter", null);
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x0600039C RID: 924 RVA: 0x0007B5CD File Offset: 0x0007A1CD
		internal static string Xml_InvalidBinHexValue
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidBinHexValue", null);
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x0600039D RID: 925 RVA: 0x0007B5DA File Offset: 0x0007A1DA
		internal static string Xml_InvalidBinHexValueOddCount
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidBinHexValueOddCount", null);
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x0600039E RID: 926 RVA: 0x0007B5E7 File Offset: 0x0007A1E7
		internal static string Xml_InvalidTextDecl
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidTextDecl", null);
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x0600039F RID: 927 RVA: 0x0007B5F4 File Offset: 0x0007A1F4
		internal static string Xml_InvalidBase64Value
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidBase64Value", null);
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x0007B601 File Offset: 0x0007A201
		internal static string Xml_UndeclaredEntity
		{
			get
			{
				return System.SR.GetResourceString("Xml_UndeclaredEntity", null);
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x0007B60E File Offset: 0x0007A20E
		internal static string Xml_RecursiveParEntity
		{
			get
			{
				return System.SR.GetResourceString("Xml_RecursiveParEntity", null);
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x0007B61B File Offset: 0x0007A21B
		internal static string Xml_RecursiveGenEntity
		{
			get
			{
				return System.SR.GetResourceString("Xml_RecursiveGenEntity", null);
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x0007B628 File Offset: 0x0007A228
		internal static string Xml_ExternalEntityInAttValue
		{
			get
			{
				return System.SR.GetResourceString("Xml_ExternalEntityInAttValue", null);
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060003A4 RID: 932 RVA: 0x0007B635 File Offset: 0x0007A235
		internal static string Xml_UnparsedEntityRef
		{
			get
			{
				return System.SR.GetResourceString("Xml_UnparsedEntityRef", null);
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060003A5 RID: 933 RVA: 0x0007B642 File Offset: 0x0007A242
		internal static string Xml_NotSameNametable
		{
			get
			{
				return System.SR.GetResourceString("Xml_NotSameNametable", null);
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060003A6 RID: 934 RVA: 0x0007B64F File Offset: 0x0007A24F
		internal static string Xml_NametableMismatch
		{
			get
			{
				return System.SR.GetResourceString("Xml_NametableMismatch", null);
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060003A7 RID: 935 RVA: 0x0007B65C File Offset: 0x0007A25C
		internal static string Xml_BadNamespaceDecl
		{
			get
			{
				return System.SR.GetResourceString("Xml_BadNamespaceDecl", null);
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x0007B669 File Offset: 0x0007A269
		internal static string Xml_ErrorParsingEntityName
		{
			get
			{
				return System.SR.GetResourceString("Xml_ErrorParsingEntityName", null);
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x0007B676 File Offset: 0x0007A276
		internal static string Xml_InvalidNmToken
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidNmToken", null);
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060003AA RID: 938 RVA: 0x0007B683 File Offset: 0x0007A283
		internal static string Xml_EntityRefNesting
		{
			get
			{
				return System.SR.GetResourceString("Xml_EntityRefNesting", null);
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060003AB RID: 939 RVA: 0x0007B690 File Offset: 0x0007A290
		internal static string Xml_CannotResolveEntity
		{
			get
			{
				return System.SR.GetResourceString("Xml_CannotResolveEntity", null);
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060003AC RID: 940 RVA: 0x0007B69D File Offset: 0x0007A29D
		internal static string Xml_CannotResolveEntityDtdIgnored
		{
			get
			{
				return System.SR.GetResourceString("Xml_CannotResolveEntityDtdIgnored", null);
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060003AD RID: 941 RVA: 0x0007B6AA File Offset: 0x0007A2AA
		internal static string Xml_CannotResolveExternalSubset
		{
			get
			{
				return System.SR.GetResourceString("Xml_CannotResolveExternalSubset", null);
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x060003AE RID: 942 RVA: 0x0007B6B7 File Offset: 0x0007A2B7
		internal static string Xml_CannotResolveUrl
		{
			get
			{
				return System.SR.GetResourceString("Xml_CannotResolveUrl", null);
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x060003AF RID: 943 RVA: 0x0007B6C4 File Offset: 0x0007A2C4
		internal static string Xml_CDATAEndInText
		{
			get
			{
				return System.SR.GetResourceString("Xml_CDATAEndInText", null);
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x060003B0 RID: 944 RVA: 0x0007B6D1 File Offset: 0x0007A2D1
		internal static string Xml_ExternalEntityInStandAloneDocument
		{
			get
			{
				return System.SR.GetResourceString("Xml_ExternalEntityInStandAloneDocument", null);
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x0007B6DE File Offset: 0x0007A2DE
		internal static string Xml_DtdAfterRootElement
		{
			get
			{
				return System.SR.GetResourceString("Xml_DtdAfterRootElement", null);
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060003B2 RID: 946 RVA: 0x0007B6EB File Offset: 0x0007A2EB
		internal static string Xml_ReadOnlyProperty
		{
			get
			{
				return System.SR.GetResourceString("Xml_ReadOnlyProperty", null);
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060003B3 RID: 947 RVA: 0x0007B6F8 File Offset: 0x0007A2F8
		internal static string Xml_DtdIsProhibited
		{
			get
			{
				return System.SR.GetResourceString("Xml_DtdIsProhibited", null);
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060003B4 RID: 948 RVA: 0x0007B705 File Offset: 0x0007A305
		internal static string Xml_DtdIsProhibitedEx
		{
			get
			{
				return System.SR.GetResourceString("Xml_DtdIsProhibitedEx", null);
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x0007B712 File Offset: 0x0007A312
		internal static string Xml_ReadSubtreeNotOnElement
		{
			get
			{
				return System.SR.GetResourceString("Xml_ReadSubtreeNotOnElement", null);
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060003B6 RID: 950 RVA: 0x0007B71F File Offset: 0x0007A31F
		internal static string Xml_DtdNotAllowedInFragment
		{
			get
			{
				return System.SR.GetResourceString("Xml_DtdNotAllowedInFragment", null);
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x0007B72C File Offset: 0x0007A32C
		internal static string Xml_CannotStartDocumentOnFragment
		{
			get
			{
				return System.SR.GetResourceString("Xml_CannotStartDocumentOnFragment", null);
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x0007B739 File Offset: 0x0007A339
		internal static string Xml_ErrorOpeningExternalDtd
		{
			get
			{
				return System.SR.GetResourceString("Xml_ErrorOpeningExternalDtd", null);
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x0007B746 File Offset: 0x0007A346
		internal static string Xml_ErrorOpeningExternalEntity
		{
			get
			{
				return System.SR.GetResourceString("Xml_ErrorOpeningExternalEntity", null);
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060003BA RID: 954 RVA: 0x0007B753 File Offset: 0x0007A353
		internal static string Xml_ReadBinaryContentNotSupported
		{
			get
			{
				return System.SR.GetResourceString("Xml_ReadBinaryContentNotSupported", null);
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060003BB RID: 955 RVA: 0x0007B760 File Offset: 0x0007A360
		internal static string Xml_ReadValueChunkNotSupported
		{
			get
			{
				return System.SR.GetResourceString("Xml_ReadValueChunkNotSupported", null);
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060003BC RID: 956 RVA: 0x0007B76D File Offset: 0x0007A36D
		internal static string Xml_InvalidReadContentAs
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidReadContentAs", null);
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060003BD RID: 957 RVA: 0x0007B77A File Offset: 0x0007A37A
		internal static string Xml_InvalidReadElementContentAs
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidReadElementContentAs", null);
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060003BE RID: 958 RVA: 0x0007B787 File Offset: 0x0007A387
		internal static string Xml_MixedReadElementContentAs
		{
			get
			{
				return System.SR.GetResourceString("Xml_MixedReadElementContentAs", null);
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060003BF RID: 959 RVA: 0x0007B794 File Offset: 0x0007A394
		internal static string Xml_MixingReadValueChunkWithBinary
		{
			get
			{
				return System.SR.GetResourceString("Xml_MixingReadValueChunkWithBinary", null);
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x0007B7A1 File Offset: 0x0007A3A1
		internal static string Xml_MixingBinaryContentMethods
		{
			get
			{
				return System.SR.GetResourceString("Xml_MixingBinaryContentMethods", null);
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x0007B7AE File Offset: 0x0007A3AE
		internal static string Xml_MixingV1StreamingWithV2Binary
		{
			get
			{
				return System.SR.GetResourceString("Xml_MixingV1StreamingWithV2Binary", null);
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x0007B7BB File Offset: 0x0007A3BB
		internal static string Xml_InvalidReadValueChunk
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidReadValueChunk", null);
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x0007B7C8 File Offset: 0x0007A3C8
		internal static string Xml_ReadContentAsFormatException
		{
			get
			{
				return System.SR.GetResourceString("Xml_ReadContentAsFormatException", null);
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x0007B7D5 File Offset: 0x0007A3D5
		internal static string Xml_DoubleBaseUri
		{
			get
			{
				return System.SR.GetResourceString("Xml_DoubleBaseUri", null);
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060003C5 RID: 965 RVA: 0x0007B7E2 File Offset: 0x0007A3E2
		internal static string Xml_NotEnoughSpaceForSurrogatePair
		{
			get
			{
				return System.SR.GetResourceString("Xml_NotEnoughSpaceForSurrogatePair", null);
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x0007B7EF File Offset: 0x0007A3EF
		internal static string Xml_EmptyUrl
		{
			get
			{
				return System.SR.GetResourceString("Xml_EmptyUrl", null);
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x0007B7FC File Offset: 0x0007A3FC
		internal static string Xml_UnexpectedNodeInSimpleContent
		{
			get
			{
				return System.SR.GetResourceString("Xml_UnexpectedNodeInSimpleContent", null);
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x0007B809 File Offset: 0x0007A409
		internal static string Xml_InvalidWhitespaceCharacter
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidWhitespaceCharacter", null);
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x0007B816 File Offset: 0x0007A416
		internal static string Xml_IncompatibleConformanceLevel
		{
			get
			{
				return System.SR.GetResourceString("Xml_IncompatibleConformanceLevel", null);
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060003CA RID: 970 RVA: 0x0007B823 File Offset: 0x0007A423
		internal static string Xml_LimitExceeded
		{
			get
			{
				return System.SR.GetResourceString("Xml_LimitExceeded", null);
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060003CB RID: 971 RVA: 0x0007B830 File Offset: 0x0007A430
		internal static string Xml_ClosedOrErrorReader
		{
			get
			{
				return System.SR.GetResourceString("Xml_ClosedOrErrorReader", null);
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060003CC RID: 972 RVA: 0x0007B83D File Offset: 0x0007A43D
		internal static string Xml_CharEntityOverflow
		{
			get
			{
				return System.SR.GetResourceString("Xml_CharEntityOverflow", null);
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060003CD RID: 973 RVA: 0x0007B84A File Offset: 0x0007A44A
		internal static string Xml_BadNameCharWithPos
		{
			get
			{
				return System.SR.GetResourceString("Xml_BadNameCharWithPos", null);
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060003CE RID: 974 RVA: 0x0007B857 File Offset: 0x0007A457
		internal static string Xml_XmlnsBelongsToReservedNs
		{
			get
			{
				return System.SR.GetResourceString("Xml_XmlnsBelongsToReservedNs", null);
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060003CF RID: 975 RVA: 0x0007B864 File Offset: 0x0007A464
		internal static string Xml_UndeclaredParEntity
		{
			get
			{
				return System.SR.GetResourceString("Xml_UndeclaredParEntity", null);
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x0007B871 File Offset: 0x0007A471
		internal static string Xml_InvalidXmlDocument
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidXmlDocument", null);
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x0007B87E File Offset: 0x0007A47E
		internal static string Xml_NoDTDPresent
		{
			get
			{
				return System.SR.GetResourceString("Xml_NoDTDPresent", null);
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x0007B88B File Offset: 0x0007A48B
		internal static string Xml_MultipleValidaitonTypes
		{
			get
			{
				return System.SR.GetResourceString("Xml_MultipleValidaitonTypes", null);
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x0007B898 File Offset: 0x0007A498
		internal static string Xml_NoValidation
		{
			get
			{
				return System.SR.GetResourceString("Xml_NoValidation", null);
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x0007B8A5 File Offset: 0x0007A4A5
		internal static string Xml_WhitespaceHandling
		{
			get
			{
				return System.SR.GetResourceString("Xml_WhitespaceHandling", null);
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060003D5 RID: 981 RVA: 0x0007B8B2 File Offset: 0x0007A4B2
		internal static string Xml_InvalidResetStateCall
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidResetStateCall", null);
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x0007B8BF File Offset: 0x0007A4BF
		internal static string Xml_EntityHandling
		{
			get
			{
				return System.SR.GetResourceString("Xml_EntityHandling", null);
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060003D7 RID: 983 RVA: 0x0007B8CC File Offset: 0x0007A4CC
		internal static string Xml_AttlistDuplEnumValue
		{
			get
			{
				return System.SR.GetResourceString("Xml_AttlistDuplEnumValue", null);
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x0007B8D9 File Offset: 0x0007A4D9
		internal static string Xml_AttlistDuplNotationValue
		{
			get
			{
				return System.SR.GetResourceString("Xml_AttlistDuplNotationValue", null);
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060003D9 RID: 985 RVA: 0x0007B8E6 File Offset: 0x0007A4E6
		internal static string Xml_EncodingSwitchAfterResetState
		{
			get
			{
				return System.SR.GetResourceString("Xml_EncodingSwitchAfterResetState", null);
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060003DA RID: 986 RVA: 0x0007B8F3 File Offset: 0x0007A4F3
		internal static string Xml_UnexpectedNodeType
		{
			get
			{
				return System.SR.GetResourceString("Xml_UnexpectedNodeType", null);
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060003DB RID: 987 RVA: 0x0007B900 File Offset: 0x0007A500
		internal static string Xml_InvalidConditionalSection
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidConditionalSection", null);
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060003DC RID: 988 RVA: 0x0007B90D File Offset: 0x0007A50D
		internal static string Xml_UnexpectedCDataEnd
		{
			get
			{
				return System.SR.GetResourceString("Xml_UnexpectedCDataEnd", null);
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060003DD RID: 989 RVA: 0x0007B91A File Offset: 0x0007A51A
		internal static string Xml_UnclosedConditionalSection
		{
			get
			{
				return System.SR.GetResourceString("Xml_UnclosedConditionalSection", null);
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060003DE RID: 990 RVA: 0x0007B927 File Offset: 0x0007A527
		internal static string Xml_ExpectDtdMarkup
		{
			get
			{
				return System.SR.GetResourceString("Xml_ExpectDtdMarkup", null);
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060003DF RID: 991 RVA: 0x0007B934 File Offset: 0x0007A534
		internal static string Xml_IncompleteDtdContent
		{
			get
			{
				return System.SR.GetResourceString("Xml_IncompleteDtdContent", null);
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x0007B941 File Offset: 0x0007A541
		internal static string Xml_EnumerationRequired
		{
			get
			{
				return System.SR.GetResourceString("Xml_EnumerationRequired", null);
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060003E1 RID: 993 RVA: 0x0007B94E File Offset: 0x0007A54E
		internal static string Xml_InvalidContentModel
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidContentModel", null);
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x0007B95B File Offset: 0x0007A55B
		internal static string Xml_FragmentId
		{
			get
			{
				return System.SR.GetResourceString("Xml_FragmentId", null);
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060003E3 RID: 995 RVA: 0x0007B968 File Offset: 0x0007A568
		internal static string Xml_ExpectPcData
		{
			get
			{
				return System.SR.GetResourceString("Xml_ExpectPcData", null);
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060003E4 RID: 996 RVA: 0x0007B975 File Offset: 0x0007A575
		internal static string Xml_ExpectNoWhitespace
		{
			get
			{
				return System.SR.GetResourceString("Xml_ExpectNoWhitespace", null);
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x0007B982 File Offset: 0x0007A582
		internal static string Xml_ExpectOp
		{
			get
			{
				return System.SR.GetResourceString("Xml_ExpectOp", null);
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x0007B98F File Offset: 0x0007A58F
		internal static string Xml_InvalidAttributeType
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidAttributeType", null);
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060003E7 RID: 999 RVA: 0x0007B99C File Offset: 0x0007A59C
		internal static string Xml_InvalidAttributeType1
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidAttributeType1", null);
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x0007B9A9 File Offset: 0x0007A5A9
		internal static string Xml_ExpectAttType
		{
			get
			{
				return System.SR.GetResourceString("Xml_ExpectAttType", null);
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060003E9 RID: 1001 RVA: 0x0007B9B6 File Offset: 0x0007A5B6
		internal static string Xml_ColonInLocalName
		{
			get
			{
				return System.SR.GetResourceString("Xml_ColonInLocalName", null);
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x0007B9C3 File Offset: 0x0007A5C3
		internal static string Xml_InvalidParEntityRef
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidParEntityRef", null);
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060003EB RID: 1003 RVA: 0x0007B9D0 File Offset: 0x0007A5D0
		internal static string Xml_ExpectSubOrClose
		{
			get
			{
				return System.SR.GetResourceString("Xml_ExpectSubOrClose", null);
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x0007B9DD File Offset: 0x0007A5DD
		internal static string Xml_ExpectExternalOrPublicId
		{
			get
			{
				return System.SR.GetResourceString("Xml_ExpectExternalOrPublicId", null);
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060003ED RID: 1005 RVA: 0x0007B9EA File Offset: 0x0007A5EA
		internal static string Xml_ExpectExternalIdOrEntityValue
		{
			get
			{
				return System.SR.GetResourceString("Xml_ExpectExternalIdOrEntityValue", null);
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x0007B9F7 File Offset: 0x0007A5F7
		internal static string Xml_ExpectIgnoreOrInclude
		{
			get
			{
				return System.SR.GetResourceString("Xml_ExpectIgnoreOrInclude", null);
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060003EF RID: 1007 RVA: 0x0007BA04 File Offset: 0x0007A604
		internal static string Xml_UnsupportedClass
		{
			get
			{
				return System.SR.GetResourceString("Xml_UnsupportedClass", null);
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x0007BA11 File Offset: 0x0007A611
		internal static string Xml_NullResolver
		{
			get
			{
				return System.SR.GetResourceString("Xml_NullResolver", null);
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060003F1 RID: 1009 RVA: 0x0007BA1E File Offset: 0x0007A61E
		internal static string Xml_RelativeUriNotSupported
		{
			get
			{
				return System.SR.GetResourceString("Xml_RelativeUriNotSupported", null);
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x0007BA2B File Offset: 0x0007A62B
		internal static string Xml_WriterAsyncNotSetException
		{
			get
			{
				return System.SR.GetResourceString("Xml_WriterAsyncNotSetException", null);
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060003F3 RID: 1011 RVA: 0x0007BA38 File Offset: 0x0007A638
		internal static string Xml_PrefixForEmptyNs
		{
			get
			{
				return System.SR.GetResourceString("Xml_PrefixForEmptyNs", null);
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060003F4 RID: 1012 RVA: 0x0007BA45 File Offset: 0x0007A645
		internal static string Xml_InvalidCommentChars
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidCommentChars", null);
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x0007BA52 File Offset: 0x0007A652
		internal static string Xml_UndefNamespace
		{
			get
			{
				return System.SR.GetResourceString("Xml_UndefNamespace", null);
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060003F6 RID: 1014 RVA: 0x0007BA5F File Offset: 0x0007A65F
		internal static string Xml_EmptyName
		{
			get
			{
				return System.SR.GetResourceString("Xml_EmptyName", null);
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060003F7 RID: 1015 RVA: 0x0007BA6C File Offset: 0x0007A66C
		internal static string Xml_EmptyLocalName
		{
			get
			{
				return System.SR.GetResourceString("Xml_EmptyLocalName", null);
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x0007BA79 File Offset: 0x0007A679
		internal static string Xml_InvalidNameCharsDetail
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidNameCharsDetail", null);
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x0007BA86 File Offset: 0x0007A686
		internal static string Xml_NoStartTag
		{
			get
			{
				return System.SR.GetResourceString("Xml_NoStartTag", null);
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060003FA RID: 1018 RVA: 0x0007BA93 File Offset: 0x0007A693
		internal static string Xml_ClosedOrError
		{
			get
			{
				return System.SR.GetResourceString("Xml_ClosedOrError", null);
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x0007BAA0 File Offset: 0x0007A6A0
		internal static string Xml_WrongToken
		{
			get
			{
				return System.SR.GetResourceString("Xml_WrongToken", null);
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x0007BAAD File Offset: 0x0007A6AD
		internal static string Xml_XmlPrefix
		{
			get
			{
				return System.SR.GetResourceString("Xml_XmlPrefix", null);
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060003FD RID: 1021 RVA: 0x0007BABA File Offset: 0x0007A6BA
		internal static string Xml_XmlnsPrefix
		{
			get
			{
				return System.SR.GetResourceString("Xml_XmlnsPrefix", null);
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060003FE RID: 1022 RVA: 0x0007BAC7 File Offset: 0x0007A6C7
		internal static string Xml_NamespaceDeclXmlXmlns
		{
			get
			{
				return System.SR.GetResourceString("Xml_NamespaceDeclXmlXmlns", null);
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060003FF RID: 1023 RVA: 0x0007BAD4 File Offset: 0x0007A6D4
		internal static string Xml_NonWhitespace
		{
			get
			{
				return System.SR.GetResourceString("Xml_NonWhitespace", null);
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x0007BAE1 File Offset: 0x0007A6E1
		internal static string Xml_DupXmlDecl
		{
			get
			{
				return System.SR.GetResourceString("Xml_DupXmlDecl", null);
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000401 RID: 1025 RVA: 0x0007BAEE File Offset: 0x0007A6EE
		internal static string Xml_CannotWriteXmlDecl
		{
			get
			{
				return System.SR.GetResourceString("Xml_CannotWriteXmlDecl", null);
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x0007BAFB File Offset: 0x0007A6FB
		internal static string Xml_NoRoot
		{
			get
			{
				return System.SR.GetResourceString("Xml_NoRoot", null);
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x0007BB08 File Offset: 0x0007A708
		internal static string Xml_InvalidPosition
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidPosition", null);
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000404 RID: 1028 RVA: 0x0007BB15 File Offset: 0x0007A715
		internal static string Xml_IncompleteEntity
		{
			get
			{
				return System.SR.GetResourceString("Xml_IncompleteEntity", null);
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x0007BB22 File Offset: 0x0007A722
		internal static string Xml_InvalidSurrogateHighChar
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidSurrogateHighChar", null);
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x0007BB2F File Offset: 0x0007A72F
		internal static string Xml_InvalidSurrogateMissingLowChar
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidSurrogateMissingLowChar", null);
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x0007BB3C File Offset: 0x0007A73C
		internal static string Xml_InvalidSurrogatePairWithArgs
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidSurrogatePairWithArgs", null);
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x0007BB49 File Offset: 0x0007A749
		internal static string Xml_RedefinePrefix
		{
			get
			{
				return System.SR.GetResourceString("Xml_RedefinePrefix", null);
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x0007BB56 File Offset: 0x0007A756
		internal static string Xml_DtdAlreadyWritten
		{
			get
			{
				return System.SR.GetResourceString("Xml_DtdAlreadyWritten", null);
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x0007BB63 File Offset: 0x0007A763
		internal static string Xml_InvalidCharsInIndent
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidCharsInIndent", null);
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x0007BB70 File Offset: 0x0007A770
		internal static string Xml_IndentCharsNotWhitespace
		{
			get
			{
				return System.SR.GetResourceString("Xml_IndentCharsNotWhitespace", null);
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x0007BB7D File Offset: 0x0007A77D
		internal static string Xml_ConformanceLevelFragment
		{
			get
			{
				return System.SR.GetResourceString("Xml_ConformanceLevelFragment", null);
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x0007BB8A File Offset: 0x0007A78A
		internal static string Xml_InvalidQuote
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidQuote", null);
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x0600040E RID: 1038 RVA: 0x0007BB97 File Offset: 0x0007A797
		internal static string Xml_UndefPrefix
		{
			get
			{
				return System.SR.GetResourceString("Xml_UndefPrefix", null);
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x0007BBA4 File Offset: 0x0007A7A4
		internal static string Xml_NoNamespaces
		{
			get
			{
				return System.SR.GetResourceString("Xml_NoNamespaces", null);
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x0007BBB1 File Offset: 0x0007A7B1
		internal static string Xml_InvalidCDataChars
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidCDataChars", null);
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x0007BBBE File Offset: 0x0007A7BE
		internal static string Xml_NotTheFirst
		{
			get
			{
				return System.SR.GetResourceString("Xml_NotTheFirst", null);
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x0007BBCB File Offset: 0x0007A7CB
		internal static string Xml_InvalidPiChars
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidPiChars", null);
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x0007BBD8 File Offset: 0x0007A7D8
		internal static string Xml_InvalidNameChars
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidNameChars", null);
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x0007BBE5 File Offset: 0x0007A7E5
		internal static string Xml_Closed
		{
			get
			{
				return System.SR.GetResourceString("Xml_Closed", null);
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x0007BBF2 File Offset: 0x0007A7F2
		internal static string Xml_InvalidPrefix
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidPrefix", null);
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x0007BBFF File Offset: 0x0007A7FF
		internal static string Xml_InvalidIndentation
		{
			get
			{
				return System.SR.GetResourceString("Xml_InvalidIndentation", null);
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x0007BC0C File Offset: 0x0007A80C
		internal static string Xml_NotInWriteState
		{
			get
			{
				return System.SR.GetResourceString("Xml_NotInWriteState", null);
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x0007BC19 File Offset: 0x0007A819
		internal static string Xml_SurrogatePairSplit
		{
			get
			{
				return System.SR.GetResourceString("Xml_SurrogatePairSplit", null);
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x0007BC26 File Offset: 0x0007A826
		internal static string Xml_NoMultipleRoots
		{
			get
			{
				return System.SR.GetResourceString("Xml_NoMultipleRoots", null);
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x0007BC33 File Offset: 0x0007A833
		internal static string XmlBadName
		{
			get
			{
				return System.SR.GetResourceString("XmlBadName", null);
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x0007BC40 File Offset: 0x0007A840
		internal static string XmlNoNameAllowed
		{
			get
			{
				return System.SR.GetResourceString("XmlNoNameAllowed", null);
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x0007BC4D File Offset: 0x0007A84D
		internal static string XmlConvert_BadUri
		{
			get
			{
				return System.SR.GetResourceString("XmlConvert_BadUri", null);
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x0007BC5A File Offset: 0x0007A85A
		internal static string XmlConvert_BadFormat
		{
			get
			{
				return System.SR.GetResourceString("XmlConvert_BadFormat", null);
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x0600041E RID: 1054 RVA: 0x0007BC67 File Offset: 0x0007A867
		internal static string XmlConvert_Overflow
		{
			get
			{
				return System.SR.GetResourceString("XmlConvert_Overflow", null);
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x0600041F RID: 1055 RVA: 0x0007BC74 File Offset: 0x0007A874
		internal static string XmlConvert_TypeBadMapping
		{
			get
			{
				return System.SR.GetResourceString("XmlConvert_TypeBadMapping", null);
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000420 RID: 1056 RVA: 0x0007BC81 File Offset: 0x0007A881
		internal static string XmlConvert_TypeBadMapping2
		{
			get
			{
				return System.SR.GetResourceString("XmlConvert_TypeBadMapping2", null);
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x0007BC8E File Offset: 0x0007A88E
		internal static string XmlConvert_TypeListBadMapping
		{
			get
			{
				return System.SR.GetResourceString("XmlConvert_TypeListBadMapping", null);
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x0007BC9B File Offset: 0x0007A89B
		internal static string XmlConvert_TypeListBadMapping2
		{
			get
			{
				return System.SR.GetResourceString("XmlConvert_TypeListBadMapping2", null);
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x0007BCA8 File Offset: 0x0007A8A8
		internal static string XmlConvert_TypeToString
		{
			get
			{
				return System.SR.GetResourceString("XmlConvert_TypeToString", null);
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000424 RID: 1060 RVA: 0x0007BCB5 File Offset: 0x0007A8B5
		internal static string XmlConvert_TypeFromString
		{
			get
			{
				return System.SR.GetResourceString("XmlConvert_TypeFromString", null);
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x0007BCC2 File Offset: 0x0007A8C2
		internal static string XmlConvert_TypeNoPrefix
		{
			get
			{
				return System.SR.GetResourceString("XmlConvert_TypeNoPrefix", null);
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000426 RID: 1062 RVA: 0x0007BCCF File Offset: 0x0007A8CF
		internal static string XmlConvert_TypeNoNamespace
		{
			get
			{
				return System.SR.GetResourceString("XmlConvert_TypeNoNamespace", null);
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000427 RID: 1063 RVA: 0x0007BCDC File Offset: 0x0007A8DC
		internal static string XmlConvert_NotOneCharString
		{
			get
			{
				return System.SR.GetResourceString("XmlConvert_NotOneCharString", null);
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000428 RID: 1064 RVA: 0x0007BCE9 File Offset: 0x0007A8E9
		internal static string Sch_ParEntityRefNesting
		{
			get
			{
				return System.SR.GetResourceString("Sch_ParEntityRefNesting", null);
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x0007BCF6 File Offset: 0x0007A8F6
		internal static string Sch_NotTokenString
		{
			get
			{
				return System.SR.GetResourceString("Sch_NotTokenString", null);
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x0007BD03 File Offset: 0x0007A903
		internal static string Sch_InvalidDateTimeOption
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidDateTimeOption", null);
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x0600042B RID: 1067 RVA: 0x0007BD10 File Offset: 0x0007A910
		internal static string Sch_StandAloneNormalization
		{
			get
			{
				return System.SR.GetResourceString("Sch_StandAloneNormalization", null);
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x0007BD1D File Offset: 0x0007A91D
		internal static string Sch_UnSpecifiedDefaultAttributeInExternalStandalone
		{
			get
			{
				return System.SR.GetResourceString("Sch_UnSpecifiedDefaultAttributeInExternalStandalone", null);
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x0600042D RID: 1069 RVA: 0x0007BD2A File Offset: 0x0007A92A
		internal static string Sch_DefaultException
		{
			get
			{
				return System.SR.GetResourceString("Sch_DefaultException", null);
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x0600042E RID: 1070 RVA: 0x0007BD37 File Offset: 0x0007A937
		internal static string Sch_DupElementDecl
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupElementDecl", null);
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x0600042F RID: 1071 RVA: 0x0007BD44 File Offset: 0x0007A944
		internal static string Sch_IdAttrDeclared
		{
			get
			{
				return System.SR.GetResourceString("Sch_IdAttrDeclared", null);
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000430 RID: 1072 RVA: 0x0007BD51 File Offset: 0x0007A951
		internal static string Sch_RootMatchDocType
		{
			get
			{
				return System.SR.GetResourceString("Sch_RootMatchDocType", null);
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x0007BD5E File Offset: 0x0007A95E
		internal static string Sch_DupId
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupId", null);
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000432 RID: 1074 RVA: 0x0007BD6B File Offset: 0x0007A96B
		internal static string Sch_UndeclaredElement
		{
			get
			{
				return System.SR.GetResourceString("Sch_UndeclaredElement", null);
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x0007BD78 File Offset: 0x0007A978
		internal static string Sch_UndeclaredAttribute
		{
			get
			{
				return System.SR.GetResourceString("Sch_UndeclaredAttribute", null);
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000434 RID: 1076 RVA: 0x0007BD85 File Offset: 0x0007A985
		internal static string Sch_UndeclaredNotation
		{
			get
			{
				return System.SR.GetResourceString("Sch_UndeclaredNotation", null);
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x0007BD92 File Offset: 0x0007A992
		internal static string Sch_UndeclaredId
		{
			get
			{
				return System.SR.GetResourceString("Sch_UndeclaredId", null);
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000436 RID: 1078 RVA: 0x0007BD9F File Offset: 0x0007A99F
		internal static string Sch_SchemaRootExpected
		{
			get
			{
				return System.SR.GetResourceString("Sch_SchemaRootExpected", null);
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x0007BDAC File Offset: 0x0007A9AC
		internal static string Sch_XSDSchemaRootExpected
		{
			get
			{
				return System.SR.GetResourceString("Sch_XSDSchemaRootExpected", null);
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000438 RID: 1080 RVA: 0x0007BDB9 File Offset: 0x0007A9B9
		internal static string Sch_UnsupportedAttribute
		{
			get
			{
				return System.SR.GetResourceString("Sch_UnsupportedAttribute", null);
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x0007BDC6 File Offset: 0x0007A9C6
		internal static string Sch_UnsupportedElement
		{
			get
			{
				return System.SR.GetResourceString("Sch_UnsupportedElement", null);
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x0600043A RID: 1082 RVA: 0x0007BDD3 File Offset: 0x0007A9D3
		internal static string Sch_MissAttribute
		{
			get
			{
				return System.SR.GetResourceString("Sch_MissAttribute", null);
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x0007BDE0 File Offset: 0x0007A9E0
		internal static string Sch_AnnotationLocation
		{
			get
			{
				return System.SR.GetResourceString("Sch_AnnotationLocation", null);
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x0600043C RID: 1084 RVA: 0x0007BDED File Offset: 0x0007A9ED
		internal static string Sch_DataTypeTextOnly
		{
			get
			{
				return System.SR.GetResourceString("Sch_DataTypeTextOnly", null);
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x0007BDFA File Offset: 0x0007A9FA
		internal static string Sch_UnknownModel
		{
			get
			{
				return System.SR.GetResourceString("Sch_UnknownModel", null);
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x0600043E RID: 1086 RVA: 0x0007BE07 File Offset: 0x0007AA07
		internal static string Sch_UnknownOrder
		{
			get
			{
				return System.SR.GetResourceString("Sch_UnknownOrder", null);
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x0007BE14 File Offset: 0x0007AA14
		internal static string Sch_UnknownContent
		{
			get
			{
				return System.SR.GetResourceString("Sch_UnknownContent", null);
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x0007BE21 File Offset: 0x0007AA21
		internal static string Sch_UnknownRequired
		{
			get
			{
				return System.SR.GetResourceString("Sch_UnknownRequired", null);
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000441 RID: 1089 RVA: 0x0007BE2E File Offset: 0x0007AA2E
		internal static string Sch_UnknownDtType
		{
			get
			{
				return System.SR.GetResourceString("Sch_UnknownDtType", null);
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x0007BE3B File Offset: 0x0007AA3B
		internal static string Sch_MixedMany
		{
			get
			{
				return System.SR.GetResourceString("Sch_MixedMany", null);
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000443 RID: 1091 RVA: 0x0007BE48 File Offset: 0x0007AA48
		internal static string Sch_GroupDisabled
		{
			get
			{
				return System.SR.GetResourceString("Sch_GroupDisabled", null);
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x0007BE55 File Offset: 0x0007AA55
		internal static string Sch_MissDtvalue
		{
			get
			{
				return System.SR.GetResourceString("Sch_MissDtvalue", null);
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x0007BE62 File Offset: 0x0007AA62
		internal static string Sch_MissDtvaluesAttribute
		{
			get
			{
				return System.SR.GetResourceString("Sch_MissDtvaluesAttribute", null);
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x0007BE6F File Offset: 0x0007AA6F
		internal static string Sch_DupDtType
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupDtType", null);
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x0007BE7C File Offset: 0x0007AA7C
		internal static string Sch_DupAttribute
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupAttribute", null);
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000448 RID: 1096 RVA: 0x0007BE89 File Offset: 0x0007AA89
		internal static string Sch_RequireEnumeration
		{
			get
			{
				return System.SR.GetResourceString("Sch_RequireEnumeration", null);
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x0007BE96 File Offset: 0x0007AA96
		internal static string Sch_DefaultIdValue
		{
			get
			{
				return System.SR.GetResourceString("Sch_DefaultIdValue", null);
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x0600044A RID: 1098 RVA: 0x0007BEA3 File Offset: 0x0007AAA3
		internal static string Sch_ElementNotAllowed
		{
			get
			{
				return System.SR.GetResourceString("Sch_ElementNotAllowed", null);
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x0007BEB0 File Offset: 0x0007AAB0
		internal static string Sch_ElementMissing
		{
			get
			{
				return System.SR.GetResourceString("Sch_ElementMissing", null);
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x0007BEBD File Offset: 0x0007AABD
		internal static string Sch_ManyMaxOccurs
		{
			get
			{
				return System.SR.GetResourceString("Sch_ManyMaxOccurs", null);
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x0007BECA File Offset: 0x0007AACA
		internal static string Sch_MaxOccursInvalid
		{
			get
			{
				return System.SR.GetResourceString("Sch_MaxOccursInvalid", null);
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x0007BED7 File Offset: 0x0007AAD7
		internal static string Sch_MinOccursInvalid
		{
			get
			{
				return System.SR.GetResourceString("Sch_MinOccursInvalid", null);
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x0007BEE4 File Offset: 0x0007AAE4
		internal static string Sch_DtMaxLengthInvalid
		{
			get
			{
				return System.SR.GetResourceString("Sch_DtMaxLengthInvalid", null);
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x0007BEF1 File Offset: 0x0007AAF1
		internal static string Sch_DtMinLengthInvalid
		{
			get
			{
				return System.SR.GetResourceString("Sch_DtMinLengthInvalid", null);
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000451 RID: 1105 RVA: 0x0007BEFE File Offset: 0x0007AAFE
		internal static string Sch_DupDtMaxLength
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupDtMaxLength", null);
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x0007BF0B File Offset: 0x0007AB0B
		internal static string Sch_DupDtMinLength
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupDtMinLength", null);
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000453 RID: 1107 RVA: 0x0007BF18 File Offset: 0x0007AB18
		internal static string Sch_DtMinMaxLength
		{
			get
			{
				return System.SR.GetResourceString("Sch_DtMinMaxLength", null);
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000454 RID: 1108 RVA: 0x0007BF25 File Offset: 0x0007AB25
		internal static string Sch_DupElement
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupElement", null);
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x0007BF32 File Offset: 0x0007AB32
		internal static string Sch_DupGroupParticle
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupGroupParticle", null);
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x0007BF3F File Offset: 0x0007AB3F
		internal static string Sch_InvalidValue
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidValue", null);
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000457 RID: 1111 RVA: 0x0007BF4C File Offset: 0x0007AB4C
		internal static string Sch_InvalidValueDetailed
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidValueDetailed", null);
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x0007BF59 File Offset: 0x0007AB59
		internal static string Sch_InvalidValueDetailedAttribute
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidValueDetailedAttribute", null);
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000459 RID: 1113 RVA: 0x0007BF66 File Offset: 0x0007AB66
		internal static string Sch_MissRequiredAttribute
		{
			get
			{
				return System.SR.GetResourceString("Sch_MissRequiredAttribute", null);
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x0007BF73 File Offset: 0x0007AB73
		internal static string Sch_FixedAttributeValue
		{
			get
			{
				return System.SR.GetResourceString("Sch_FixedAttributeValue", null);
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x0600045B RID: 1115 RVA: 0x0007BF80 File Offset: 0x0007AB80
		internal static string Sch_FixedElementValue
		{
			get
			{
				return System.SR.GetResourceString("Sch_FixedElementValue", null);
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x0600045C RID: 1116 RVA: 0x0007BF8D File Offset: 0x0007AB8D
		internal static string Sch_AttributeValueDataTypeDetailed
		{
			get
			{
				return System.SR.GetResourceString("Sch_AttributeValueDataTypeDetailed", null);
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x0007BF9A File Offset: 0x0007AB9A
		internal static string Sch_AttributeDefaultDataType
		{
			get
			{
				return System.SR.GetResourceString("Sch_AttributeDefaultDataType", null);
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x0600045E RID: 1118 RVA: 0x0007BFA7 File Offset: 0x0007ABA7
		internal static string Sch_IncludeLocation
		{
			get
			{
				return System.SR.GetResourceString("Sch_IncludeLocation", null);
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x0007BFB4 File Offset: 0x0007ABB4
		internal static string Sch_ImportLocation
		{
			get
			{
				return System.SR.GetResourceString("Sch_ImportLocation", null);
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x0007BFC1 File Offset: 0x0007ABC1
		internal static string Sch_RedefineLocation
		{
			get
			{
				return System.SR.GetResourceString("Sch_RedefineLocation", null);
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x0007BFCE File Offset: 0x0007ABCE
		internal static string Sch_InvalidBlockDefaultValue
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidBlockDefaultValue", null);
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x0007BFDB File Offset: 0x0007ABDB
		internal static string Sch_InvalidFinalDefaultValue
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidFinalDefaultValue", null);
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x0007BFE8 File Offset: 0x0007ABE8
		internal static string Sch_InvalidElementBlockValue
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidElementBlockValue", null);
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x0007BFF5 File Offset: 0x0007ABF5
		internal static string Sch_InvalidElementFinalValue
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidElementFinalValue", null);
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000465 RID: 1125 RVA: 0x0007C002 File Offset: 0x0007AC02
		internal static string Sch_InvalidSimpleTypeFinalValue
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidSimpleTypeFinalValue", null);
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000466 RID: 1126 RVA: 0x0007C00F File Offset: 0x0007AC0F
		internal static string Sch_InvalidComplexTypeBlockValue
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidComplexTypeBlockValue", null);
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000467 RID: 1127 RVA: 0x0007C01C File Offset: 0x0007AC1C
		internal static string Sch_InvalidComplexTypeFinalValue
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidComplexTypeFinalValue", null);
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x0007C029 File Offset: 0x0007AC29
		internal static string Sch_DupIdentityConstraint
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupIdentityConstraint", null);
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x0007C036 File Offset: 0x0007AC36
		internal static string Sch_DupGlobalElement
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupGlobalElement", null);
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x0600046A RID: 1130 RVA: 0x0007C043 File Offset: 0x0007AC43
		internal static string Sch_DupGlobalAttribute
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupGlobalAttribute", null);
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x0600046B RID: 1131 RVA: 0x0007C050 File Offset: 0x0007AC50
		internal static string Sch_DupSimpleType
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupSimpleType", null);
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x0600046C RID: 1132 RVA: 0x0007C05D File Offset: 0x0007AC5D
		internal static string Sch_DupComplexType
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupComplexType", null);
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x0600046D RID: 1133 RVA: 0x0007C06A File Offset: 0x0007AC6A
		internal static string Sch_DupGroup
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupGroup", null);
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x0007C077 File Offset: 0x0007AC77
		internal static string Sch_DupAttributeGroup
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupAttributeGroup", null);
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x0007C084 File Offset: 0x0007AC84
		internal static string Sch_DupNotation
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupNotation", null);
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x0007C091 File Offset: 0x0007AC91
		internal static string Sch_DefaultFixedAttributes
		{
			get
			{
				return System.SR.GetResourceString("Sch_DefaultFixedAttributes", null);
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000471 RID: 1137 RVA: 0x0007C09E File Offset: 0x0007AC9E
		internal static string Sch_FixedInRef
		{
			get
			{
				return System.SR.GetResourceString("Sch_FixedInRef", null);
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x0007C0AB File Offset: 0x0007ACAB
		internal static string Sch_FixedDefaultInRef
		{
			get
			{
				return System.SR.GetResourceString("Sch_FixedDefaultInRef", null);
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x0007C0B8 File Offset: 0x0007ACB8
		internal static string Sch_DupXsdElement
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupXsdElement", null);
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x0007C0C5 File Offset: 0x0007ACC5
		internal static string Sch_ForbiddenAttribute
		{
			get
			{
				return System.SR.GetResourceString("Sch_ForbiddenAttribute", null);
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000475 RID: 1141 RVA: 0x0007C0D2 File Offset: 0x0007ACD2
		internal static string Sch_AttributeIgnored
		{
			get
			{
				return System.SR.GetResourceString("Sch_AttributeIgnored", null);
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x0007C0DF File Offset: 0x0007ACDF
		internal static string Sch_ElementRef
		{
			get
			{
				return System.SR.GetResourceString("Sch_ElementRef", null);
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000477 RID: 1143 RVA: 0x0007C0EC File Offset: 0x0007ACEC
		internal static string Sch_TypeMutualExclusive
		{
			get
			{
				return System.SR.GetResourceString("Sch_TypeMutualExclusive", null);
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000478 RID: 1144 RVA: 0x0007C0F9 File Offset: 0x0007ACF9
		internal static string Sch_ElementNameRef
		{
			get
			{
				return System.SR.GetResourceString("Sch_ElementNameRef", null);
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x0007C106 File Offset: 0x0007AD06
		internal static string Sch_AttributeNameRef
		{
			get
			{
				return System.SR.GetResourceString("Sch_AttributeNameRef", null);
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x0007C113 File Offset: 0x0007AD13
		internal static string Sch_TextNotAllowed
		{
			get
			{
				return System.SR.GetResourceString("Sch_TextNotAllowed", null);
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x0007C120 File Offset: 0x0007AD20
		internal static string Sch_UndeclaredType
		{
			get
			{
				return System.SR.GetResourceString("Sch_UndeclaredType", null);
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x0007C12D File Offset: 0x0007AD2D
		internal static string Sch_UndeclaredSimpleType
		{
			get
			{
				return System.SR.GetResourceString("Sch_UndeclaredSimpleType", null);
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x0007C13A File Offset: 0x0007AD3A
		internal static string Sch_UndeclaredEquivClass
		{
			get
			{
				return System.SR.GetResourceString("Sch_UndeclaredEquivClass", null);
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x0007C147 File Offset: 0x0007AD47
		internal static string Sch_AttListPresence
		{
			get
			{
				return System.SR.GetResourceString("Sch_AttListPresence", null);
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x0007C154 File Offset: 0x0007AD54
		internal static string Sch_NotationValue
		{
			get
			{
				return System.SR.GetResourceString("Sch_NotationValue", null);
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x0007C161 File Offset: 0x0007AD61
		internal static string Sch_EnumerationValue
		{
			get
			{
				return System.SR.GetResourceString("Sch_EnumerationValue", null);
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x0007C16E File Offset: 0x0007AD6E
		internal static string Sch_EmptyAttributeValue
		{
			get
			{
				return System.SR.GetResourceString("Sch_EmptyAttributeValue", null);
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000482 RID: 1154 RVA: 0x0007C17B File Offset: 0x0007AD7B
		internal static string Sch_InvalidLanguageId
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidLanguageId", null);
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x0007C188 File Offset: 0x0007AD88
		internal static string Sch_XmlSpace
		{
			get
			{
				return System.SR.GetResourceString("Sch_XmlSpace", null);
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000484 RID: 1156 RVA: 0x0007C195 File Offset: 0x0007AD95
		internal static string Sch_InvalidXsdAttributeValue
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidXsdAttributeValue", null);
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x0007C1A2 File Offset: 0x0007ADA2
		internal static string Sch_InvalidXsdAttributeDatatypeValue
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidXsdAttributeDatatypeValue", null);
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000486 RID: 1158 RVA: 0x0007C1AF File Offset: 0x0007ADAF
		internal static string Sch_ElementValueDataTypeDetailed
		{
			get
			{
				return System.SR.GetResourceString("Sch_ElementValueDataTypeDetailed", null);
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x0007C1BC File Offset: 0x0007ADBC
		internal static string Sch_InvalidElementDefaultValue
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidElementDefaultValue", null);
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x0007C1C9 File Offset: 0x0007ADC9
		internal static string Sch_NonDeterministic
		{
			get
			{
				return System.SR.GetResourceString("Sch_NonDeterministic", null);
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x0007C1D6 File Offset: 0x0007ADD6
		internal static string Sch_NonDeterministicAnyEx
		{
			get
			{
				return System.SR.GetResourceString("Sch_NonDeterministicAnyEx", null);
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x0007C1E3 File Offset: 0x0007ADE3
		internal static string Sch_NonDeterministicAnyAny
		{
			get
			{
				return System.SR.GetResourceString("Sch_NonDeterministicAnyAny", null);
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x0007C1F0 File Offset: 0x0007ADF0
		internal static string Sch_StandAlone
		{
			get
			{
				return System.SR.GetResourceString("Sch_StandAlone", null);
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x0600048C RID: 1164 RVA: 0x0007C1FD File Offset: 0x0007ADFD
		internal static string Sch_XmlNsAttribute
		{
			get
			{
				return System.SR.GetResourceString("Sch_XmlNsAttribute", null);
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x0007C20A File Offset: 0x0007AE0A
		internal static string Sch_AllElement
		{
			get
			{
				return System.SR.GetResourceString("Sch_AllElement", null);
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x0007C217 File Offset: 0x0007AE17
		internal static string Sch_MismatchTargetNamespaceInclude
		{
			get
			{
				return System.SR.GetResourceString("Sch_MismatchTargetNamespaceInclude", null);
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x0600048F RID: 1167 RVA: 0x0007C224 File Offset: 0x0007AE24
		internal static string Sch_MismatchTargetNamespaceImport
		{
			get
			{
				return System.SR.GetResourceString("Sch_MismatchTargetNamespaceImport", null);
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x0007C231 File Offset: 0x0007AE31
		internal static string Sch_MismatchTargetNamespaceEx
		{
			get
			{
				return System.SR.GetResourceString("Sch_MismatchTargetNamespaceEx", null);
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x0007C23E File Offset: 0x0007AE3E
		internal static string Sch_XsiTypeNotFound
		{
			get
			{
				return System.SR.GetResourceString("Sch_XsiTypeNotFound", null);
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000492 RID: 1170 RVA: 0x0007C24B File Offset: 0x0007AE4B
		internal static string Sch_XsiTypeAbstract
		{
			get
			{
				return System.SR.GetResourceString("Sch_XsiTypeAbstract", null);
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000493 RID: 1171 RVA: 0x0007C258 File Offset: 0x0007AE58
		internal static string Sch_ListFromNonatomic
		{
			get
			{
				return System.SR.GetResourceString("Sch_ListFromNonatomic", null);
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x0007C265 File Offset: 0x0007AE65
		internal static string Sch_UnionFromUnion
		{
			get
			{
				return System.SR.GetResourceString("Sch_UnionFromUnion", null);
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000495 RID: 1173 RVA: 0x0007C272 File Offset: 0x0007AE72
		internal static string Sch_DupLengthFacet
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupLengthFacet", null);
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x0007C27F File Offset: 0x0007AE7F
		internal static string Sch_DupMinLengthFacet
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupMinLengthFacet", null);
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000497 RID: 1175 RVA: 0x0007C28C File Offset: 0x0007AE8C
		internal static string Sch_DupMaxLengthFacet
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupMaxLengthFacet", null);
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x0007C299 File Offset: 0x0007AE99
		internal static string Sch_DupWhiteSpaceFacet
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupWhiteSpaceFacet", null);
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000499 RID: 1177 RVA: 0x0007C2A6 File Offset: 0x0007AEA6
		internal static string Sch_DupMaxInclusiveFacet
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupMaxInclusiveFacet", null);
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x0007C2B3 File Offset: 0x0007AEB3
		internal static string Sch_DupMaxExclusiveFacet
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupMaxExclusiveFacet", null);
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x0600049B RID: 1179 RVA: 0x0007C2C0 File Offset: 0x0007AEC0
		internal static string Sch_DupMinInclusiveFacet
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupMinInclusiveFacet", null);
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x0007C2CD File Offset: 0x0007AECD
		internal static string Sch_DupMinExclusiveFacet
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupMinExclusiveFacet", null);
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x0600049D RID: 1181 RVA: 0x0007C2DA File Offset: 0x0007AEDA
		internal static string Sch_DupTotalDigitsFacet
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupTotalDigitsFacet", null);
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x0007C2E7 File Offset: 0x0007AEE7
		internal static string Sch_DupFractionDigitsFacet
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupFractionDigitsFacet", null);
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x0600049F RID: 1183 RVA: 0x0007C2F4 File Offset: 0x0007AEF4
		internal static string Sch_LengthFacetProhibited
		{
			get
			{
				return System.SR.GetResourceString("Sch_LengthFacetProhibited", null);
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x060004A0 RID: 1184 RVA: 0x0007C301 File Offset: 0x0007AF01
		internal static string Sch_MinLengthFacetProhibited
		{
			get
			{
				return System.SR.GetResourceString("Sch_MinLengthFacetProhibited", null);
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x060004A1 RID: 1185 RVA: 0x0007C30E File Offset: 0x0007AF0E
		internal static string Sch_MaxLengthFacetProhibited
		{
			get
			{
				return System.SR.GetResourceString("Sch_MaxLengthFacetProhibited", null);
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x060004A2 RID: 1186 RVA: 0x0007C31B File Offset: 0x0007AF1B
		internal static string Sch_PatternFacetProhibited
		{
			get
			{
				return System.SR.GetResourceString("Sch_PatternFacetProhibited", null);
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x060004A3 RID: 1187 RVA: 0x0007C328 File Offset: 0x0007AF28
		internal static string Sch_EnumerationFacetProhibited
		{
			get
			{
				return System.SR.GetResourceString("Sch_EnumerationFacetProhibited", null);
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x060004A4 RID: 1188 RVA: 0x0007C335 File Offset: 0x0007AF35
		internal static string Sch_WhiteSpaceFacetProhibited
		{
			get
			{
				return System.SR.GetResourceString("Sch_WhiteSpaceFacetProhibited", null);
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x0007C342 File Offset: 0x0007AF42
		internal static string Sch_MaxInclusiveFacetProhibited
		{
			get
			{
				return System.SR.GetResourceString("Sch_MaxInclusiveFacetProhibited", null);
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x0007C34F File Offset: 0x0007AF4F
		internal static string Sch_MaxExclusiveFacetProhibited
		{
			get
			{
				return System.SR.GetResourceString("Sch_MaxExclusiveFacetProhibited", null);
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x0007C35C File Offset: 0x0007AF5C
		internal static string Sch_MinInclusiveFacetProhibited
		{
			get
			{
				return System.SR.GetResourceString("Sch_MinInclusiveFacetProhibited", null);
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x060004A8 RID: 1192 RVA: 0x0007C369 File Offset: 0x0007AF69
		internal static string Sch_MinExclusiveFacetProhibited
		{
			get
			{
				return System.SR.GetResourceString("Sch_MinExclusiveFacetProhibited", null);
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x060004A9 RID: 1193 RVA: 0x0007C376 File Offset: 0x0007AF76
		internal static string Sch_TotalDigitsFacetProhibited
		{
			get
			{
				return System.SR.GetResourceString("Sch_TotalDigitsFacetProhibited", null);
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x060004AA RID: 1194 RVA: 0x0007C383 File Offset: 0x0007AF83
		internal static string Sch_FractionDigitsFacetProhibited
		{
			get
			{
				return System.SR.GetResourceString("Sch_FractionDigitsFacetProhibited", null);
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x060004AB RID: 1195 RVA: 0x0007C390 File Offset: 0x0007AF90
		internal static string Sch_LengthFacetInvalid
		{
			get
			{
				return System.SR.GetResourceString("Sch_LengthFacetInvalid", null);
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x060004AC RID: 1196 RVA: 0x0007C39D File Offset: 0x0007AF9D
		internal static string Sch_MinLengthFacetInvalid
		{
			get
			{
				return System.SR.GetResourceString("Sch_MinLengthFacetInvalid", null);
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x060004AD RID: 1197 RVA: 0x0007C3AA File Offset: 0x0007AFAA
		internal static string Sch_MaxLengthFacetInvalid
		{
			get
			{
				return System.SR.GetResourceString("Sch_MaxLengthFacetInvalid", null);
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x060004AE RID: 1198 RVA: 0x0007C3B7 File Offset: 0x0007AFB7
		internal static string Sch_MaxInclusiveFacetInvalid
		{
			get
			{
				return System.SR.GetResourceString("Sch_MaxInclusiveFacetInvalid", null);
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x0007C3C4 File Offset: 0x0007AFC4
		internal static string Sch_MaxExclusiveFacetInvalid
		{
			get
			{
				return System.SR.GetResourceString("Sch_MaxExclusiveFacetInvalid", null);
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x060004B0 RID: 1200 RVA: 0x0007C3D1 File Offset: 0x0007AFD1
		internal static string Sch_MinInclusiveFacetInvalid
		{
			get
			{
				return System.SR.GetResourceString("Sch_MinInclusiveFacetInvalid", null);
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x060004B1 RID: 1201 RVA: 0x0007C3DE File Offset: 0x0007AFDE
		internal static string Sch_MinExclusiveFacetInvalid
		{
			get
			{
				return System.SR.GetResourceString("Sch_MinExclusiveFacetInvalid", null);
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x0007C3EB File Offset: 0x0007AFEB
		internal static string Sch_TotalDigitsFacetInvalid
		{
			get
			{
				return System.SR.GetResourceString("Sch_TotalDigitsFacetInvalid", null);
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x0007C3F8 File Offset: 0x0007AFF8
		internal static string Sch_FractionDigitsFacetInvalid
		{
			get
			{
				return System.SR.GetResourceString("Sch_FractionDigitsFacetInvalid", null);
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x0007C405 File Offset: 0x0007B005
		internal static string Sch_PatternFacetInvalid
		{
			get
			{
				return System.SR.GetResourceString("Sch_PatternFacetInvalid", null);
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x060004B5 RID: 1205 RVA: 0x0007C412 File Offset: 0x0007B012
		internal static string Sch_EnumerationFacetInvalid
		{
			get
			{
				return System.SR.GetResourceString("Sch_EnumerationFacetInvalid", null);
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x060004B6 RID: 1206 RVA: 0x0007C41F File Offset: 0x0007B01F
		internal static string Sch_InvalidWhiteSpace
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidWhiteSpace", null);
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x060004B7 RID: 1207 RVA: 0x0007C42C File Offset: 0x0007B02C
		internal static string Sch_UnknownFacet
		{
			get
			{
				return System.SR.GetResourceString("Sch_UnknownFacet", null);
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x060004B8 RID: 1208 RVA: 0x0007C439 File Offset: 0x0007B039
		internal static string Sch_LengthAndMinMax
		{
			get
			{
				return System.SR.GetResourceString("Sch_LengthAndMinMax", null);
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x0007C446 File Offset: 0x0007B046
		internal static string Sch_MinLengthGtMaxLength
		{
			get
			{
				return System.SR.GetResourceString("Sch_MinLengthGtMaxLength", null);
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x060004BA RID: 1210 RVA: 0x0007C453 File Offset: 0x0007B053
		internal static string Sch_FractionDigitsGtTotalDigits
		{
			get
			{
				return System.SR.GetResourceString("Sch_FractionDigitsGtTotalDigits", null);
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x060004BB RID: 1211 RVA: 0x0007C460 File Offset: 0x0007B060
		internal static string Sch_LengthConstraintFailed
		{
			get
			{
				return System.SR.GetResourceString("Sch_LengthConstraintFailed", null);
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x060004BC RID: 1212 RVA: 0x0007C46D File Offset: 0x0007B06D
		internal static string Sch_MinLengthConstraintFailed
		{
			get
			{
				return System.SR.GetResourceString("Sch_MinLengthConstraintFailed", null);
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x060004BD RID: 1213 RVA: 0x0007C47A File Offset: 0x0007B07A
		internal static string Sch_MaxLengthConstraintFailed
		{
			get
			{
				return System.SR.GetResourceString("Sch_MaxLengthConstraintFailed", null);
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x060004BE RID: 1214 RVA: 0x0007C487 File Offset: 0x0007B087
		internal static string Sch_PatternConstraintFailed
		{
			get
			{
				return System.SR.GetResourceString("Sch_PatternConstraintFailed", null);
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x060004BF RID: 1215 RVA: 0x0007C494 File Offset: 0x0007B094
		internal static string Sch_EnumerationConstraintFailed
		{
			get
			{
				return System.SR.GetResourceString("Sch_EnumerationConstraintFailed", null);
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x060004C0 RID: 1216 RVA: 0x0007C4A1 File Offset: 0x0007B0A1
		internal static string Sch_MaxInclusiveConstraintFailed
		{
			get
			{
				return System.SR.GetResourceString("Sch_MaxInclusiveConstraintFailed", null);
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x060004C1 RID: 1217 RVA: 0x0007C4AE File Offset: 0x0007B0AE
		internal static string Sch_MaxExclusiveConstraintFailed
		{
			get
			{
				return System.SR.GetResourceString("Sch_MaxExclusiveConstraintFailed", null);
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x060004C2 RID: 1218 RVA: 0x0007C4BB File Offset: 0x0007B0BB
		internal static string Sch_MinInclusiveConstraintFailed
		{
			get
			{
				return System.SR.GetResourceString("Sch_MinInclusiveConstraintFailed", null);
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x0007C4C8 File Offset: 0x0007B0C8
		internal static string Sch_MinExclusiveConstraintFailed
		{
			get
			{
				return System.SR.GetResourceString("Sch_MinExclusiveConstraintFailed", null);
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x060004C4 RID: 1220 RVA: 0x0007C4D5 File Offset: 0x0007B0D5
		internal static string Sch_TotalDigitsConstraintFailed
		{
			get
			{
				return System.SR.GetResourceString("Sch_TotalDigitsConstraintFailed", null);
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x0007C4E2 File Offset: 0x0007B0E2
		internal static string Sch_FractionDigitsConstraintFailed
		{
			get
			{
				return System.SR.GetResourceString("Sch_FractionDigitsConstraintFailed", null);
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x060004C6 RID: 1222 RVA: 0x0007C4EF File Offset: 0x0007B0EF
		internal static string Sch_UnionFailedEx
		{
			get
			{
				return System.SR.GetResourceString("Sch_UnionFailedEx", null);
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x0007C4FC File Offset: 0x0007B0FC
		internal static string Sch_NotationRequired
		{
			get
			{
				return System.SR.GetResourceString("Sch_NotationRequired", null);
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x060004C8 RID: 1224 RVA: 0x0007C509 File Offset: 0x0007B109
		internal static string Sch_DupNotationAttribute
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupNotationAttribute", null);
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x060004C9 RID: 1225 RVA: 0x0007C516 File Offset: 0x0007B116
		internal static string Sch_MissingPublicSystemAttribute
		{
			get
			{
				return System.SR.GetResourceString("Sch_MissingPublicSystemAttribute", null);
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x060004CA RID: 1226 RVA: 0x0007C523 File Offset: 0x0007B123
		internal static string Sch_NotationAttributeOnEmptyElement
		{
			get
			{
				return System.SR.GetResourceString("Sch_NotationAttributeOnEmptyElement", null);
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x060004CB RID: 1227 RVA: 0x0007C530 File Offset: 0x0007B130
		internal static string Sch_RefNotInScope
		{
			get
			{
				return System.SR.GetResourceString("Sch_RefNotInScope", null);
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x060004CC RID: 1228 RVA: 0x0007C53D File Offset: 0x0007B13D
		internal static string Sch_UndeclaredIdentityConstraint
		{
			get
			{
				return System.SR.GetResourceString("Sch_UndeclaredIdentityConstraint", null);
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x0007C54A File Offset: 0x0007B14A
		internal static string Sch_RefInvalidIdentityConstraint
		{
			get
			{
				return System.SR.GetResourceString("Sch_RefInvalidIdentityConstraint", null);
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x060004CE RID: 1230 RVA: 0x0007C557 File Offset: 0x0007B157
		internal static string Sch_RefInvalidCardin
		{
			get
			{
				return System.SR.GetResourceString("Sch_RefInvalidCardin", null);
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x0007C564 File Offset: 0x0007B164
		internal static string Sch_ReftoKeyref
		{
			get
			{
				return System.SR.GetResourceString("Sch_ReftoKeyref", null);
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x060004D0 RID: 1232 RVA: 0x0007C571 File Offset: 0x0007B171
		internal static string Sch_EmptyXPath
		{
			get
			{
				return System.SR.GetResourceString("Sch_EmptyXPath", null);
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x060004D1 RID: 1233 RVA: 0x0007C57E File Offset: 0x0007B17E
		internal static string Sch_UnresolvedPrefix
		{
			get
			{
				return System.SR.GetResourceString("Sch_UnresolvedPrefix", null);
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x060004D2 RID: 1234 RVA: 0x0007C58B File Offset: 0x0007B18B
		internal static string Sch_UnresolvedKeyref
		{
			get
			{
				return System.SR.GetResourceString("Sch_UnresolvedKeyref", null);
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x060004D3 RID: 1235 RVA: 0x0007C598 File Offset: 0x0007B198
		internal static string Sch_ICXpathError
		{
			get
			{
				return System.SR.GetResourceString("Sch_ICXpathError", null);
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x060004D4 RID: 1236 RVA: 0x0007C5A5 File Offset: 0x0007B1A5
		internal static string Sch_SelectorAttr
		{
			get
			{
				return System.SR.GetResourceString("Sch_SelectorAttr", null);
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x060004D5 RID: 1237 RVA: 0x0007C5B2 File Offset: 0x0007B1B2
		internal static string Sch_FieldSimpleTypeExpected
		{
			get
			{
				return System.SR.GetResourceString("Sch_FieldSimpleTypeExpected", null);
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x0007C5BF File Offset: 0x0007B1BF
		internal static string Sch_FieldSingleValueExpected
		{
			get
			{
				return System.SR.GetResourceString("Sch_FieldSingleValueExpected", null);
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x0007C5CC File Offset: 0x0007B1CC
		internal static string Sch_MissingKey
		{
			get
			{
				return System.SR.GetResourceString("Sch_MissingKey", null);
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x0007C5D9 File Offset: 0x0007B1D9
		internal static string Sch_DuplicateKey
		{
			get
			{
				return System.SR.GetResourceString("Sch_DuplicateKey", null);
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x060004D9 RID: 1241 RVA: 0x0007C5E6 File Offset: 0x0007B1E6
		internal static string Sch_TargetNamespaceXsi
		{
			get
			{
				return System.SR.GetResourceString("Sch_TargetNamespaceXsi", null);
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x060004DA RID: 1242 RVA: 0x0007C5F3 File Offset: 0x0007B1F3
		internal static string Sch_UndeclaredEntity
		{
			get
			{
				return System.SR.GetResourceString("Sch_UndeclaredEntity", null);
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x060004DB RID: 1243 RVA: 0x0007C600 File Offset: 0x0007B200
		internal static string Sch_UnparsedEntityRef
		{
			get
			{
				return System.SR.GetResourceString("Sch_UnparsedEntityRef", null);
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x060004DC RID: 1244 RVA: 0x0007C60D File Offset: 0x0007B20D
		internal static string Sch_MaxOccursInvalidXsd
		{
			get
			{
				return System.SR.GetResourceString("Sch_MaxOccursInvalidXsd", null);
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x060004DD RID: 1245 RVA: 0x0007C61A File Offset: 0x0007B21A
		internal static string Sch_MinOccursInvalidXsd
		{
			get
			{
				return System.SR.GetResourceString("Sch_MinOccursInvalidXsd", null);
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x060004DE RID: 1246 RVA: 0x0007C627 File Offset: 0x0007B227
		internal static string Sch_MaxInclusiveExclusive
		{
			get
			{
				return System.SR.GetResourceString("Sch_MaxInclusiveExclusive", null);
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060004DF RID: 1247 RVA: 0x0007C634 File Offset: 0x0007B234
		internal static string Sch_MinInclusiveExclusive
		{
			get
			{
				return System.SR.GetResourceString("Sch_MinInclusiveExclusive", null);
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060004E0 RID: 1248 RVA: 0x0007C641 File Offset: 0x0007B241
		internal static string Sch_MinInclusiveGtMaxInclusive
		{
			get
			{
				return System.SR.GetResourceString("Sch_MinInclusiveGtMaxInclusive", null);
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060004E1 RID: 1249 RVA: 0x0007C64E File Offset: 0x0007B24E
		internal static string Sch_MinExclusiveGtMaxExclusive
		{
			get
			{
				return System.SR.GetResourceString("Sch_MinExclusiveGtMaxExclusive", null);
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060004E2 RID: 1250 RVA: 0x0007C65B File Offset: 0x0007B25B
		internal static string Sch_MinInclusiveGtMaxExclusive
		{
			get
			{
				return System.SR.GetResourceString("Sch_MinInclusiveGtMaxExclusive", null);
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x0007C668 File Offset: 0x0007B268
		internal static string Sch_MinExclusiveGtMaxInclusive
		{
			get
			{
				return System.SR.GetResourceString("Sch_MinExclusiveGtMaxInclusive", null);
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060004E4 RID: 1252 RVA: 0x0007C675 File Offset: 0x0007B275
		internal static string Sch_SimpleTypeRestriction
		{
			get
			{
				return System.SR.GetResourceString("Sch_SimpleTypeRestriction", null);
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060004E5 RID: 1253 RVA: 0x0007C682 File Offset: 0x0007B282
		internal static string Sch_InvalidFacetPosition
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidFacetPosition", null);
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060004E6 RID: 1254 RVA: 0x0007C68F File Offset: 0x0007B28F
		internal static string Sch_AttributeMutuallyExclusive
		{
			get
			{
				return System.SR.GetResourceString("Sch_AttributeMutuallyExclusive", null);
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x060004E7 RID: 1255 RVA: 0x0007C69C File Offset: 0x0007B29C
		internal static string Sch_AnyAttributeLastChild
		{
			get
			{
				return System.SR.GetResourceString("Sch_AnyAttributeLastChild", null);
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x060004E8 RID: 1256 RVA: 0x0007C6A9 File Offset: 0x0007B2A9
		internal static string Sch_ComplexTypeContentModel
		{
			get
			{
				return System.SR.GetResourceString("Sch_ComplexTypeContentModel", null);
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x060004E9 RID: 1257 RVA: 0x0007C6B6 File Offset: 0x0007B2B6
		internal static string Sch_ComplexContentContentModel
		{
			get
			{
				return System.SR.GetResourceString("Sch_ComplexContentContentModel", null);
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x060004EA RID: 1258 RVA: 0x0007C6C3 File Offset: 0x0007B2C3
		internal static string Sch_NotNormalizedString
		{
			get
			{
				return System.SR.GetResourceString("Sch_NotNormalizedString", null);
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x060004EB RID: 1259 RVA: 0x0007C6D0 File Offset: 0x0007B2D0
		internal static string Sch_FractionDigitsNotOnDecimal
		{
			get
			{
				return System.SR.GetResourceString("Sch_FractionDigitsNotOnDecimal", null);
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x060004EC RID: 1260 RVA: 0x0007C6DD File Offset: 0x0007B2DD
		internal static string Sch_ContentInNill
		{
			get
			{
				return System.SR.GetResourceString("Sch_ContentInNill", null);
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x060004ED RID: 1261 RVA: 0x0007C6EA File Offset: 0x0007B2EA
		internal static string Sch_NoElementSchemaFound
		{
			get
			{
				return System.SR.GetResourceString("Sch_NoElementSchemaFound", null);
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x0007C6F7 File Offset: 0x0007B2F7
		internal static string Sch_NoAttributeSchemaFound
		{
			get
			{
				return System.SR.GetResourceString("Sch_NoAttributeSchemaFound", null);
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x060004EF RID: 1263 RVA: 0x0007C704 File Offset: 0x0007B304
		internal static string Sch_InvalidNamespace
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidNamespace", null);
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x0007C711 File Offset: 0x0007B311
		internal static string Sch_InvalidTargetNamespaceAttribute
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidTargetNamespaceAttribute", null);
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x060004F1 RID: 1265 RVA: 0x0007C71E File Offset: 0x0007B31E
		internal static string Sch_InvalidNamespaceAttribute
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidNamespaceAttribute", null);
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x0007C72B File Offset: 0x0007B32B
		internal static string Sch_InvalidSchemaLocation
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidSchemaLocation", null);
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x060004F3 RID: 1267 RVA: 0x0007C738 File Offset: 0x0007B338
		internal static string Sch_ImportTargetNamespace
		{
			get
			{
				return System.SR.GetResourceString("Sch_ImportTargetNamespace", null);
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x0007C745 File Offset: 0x0007B345
		internal static string Sch_ImportTargetNamespaceNull
		{
			get
			{
				return System.SR.GetResourceString("Sch_ImportTargetNamespaceNull", null);
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x0007C752 File Offset: 0x0007B352
		internal static string Sch_GroupDoubleRedefine
		{
			get
			{
				return System.SR.GetResourceString("Sch_GroupDoubleRedefine", null);
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x0007C75F File Offset: 0x0007B35F
		internal static string Sch_ComponentRedefineNotFound
		{
			get
			{
				return System.SR.GetResourceString("Sch_ComponentRedefineNotFound", null);
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x060004F7 RID: 1271 RVA: 0x0007C76C File Offset: 0x0007B36C
		internal static string Sch_GroupRedefineNotFound
		{
			get
			{
				return System.SR.GetResourceString("Sch_GroupRedefineNotFound", null);
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x060004F8 RID: 1272 RVA: 0x0007C779 File Offset: 0x0007B379
		internal static string Sch_AttrGroupDoubleRedefine
		{
			get
			{
				return System.SR.GetResourceString("Sch_AttrGroupDoubleRedefine", null);
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x060004F9 RID: 1273 RVA: 0x0007C786 File Offset: 0x0007B386
		internal static string Sch_AttrGroupRedefineNotFound
		{
			get
			{
				return System.SR.GetResourceString("Sch_AttrGroupRedefineNotFound", null);
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x060004FA RID: 1274 RVA: 0x0007C793 File Offset: 0x0007B393
		internal static string Sch_ComplexTypeDoubleRedefine
		{
			get
			{
				return System.SR.GetResourceString("Sch_ComplexTypeDoubleRedefine", null);
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x060004FB RID: 1275 RVA: 0x0007C7A0 File Offset: 0x0007B3A0
		internal static string Sch_ComplexTypeRedefineNotFound
		{
			get
			{
				return System.SR.GetResourceString("Sch_ComplexTypeRedefineNotFound", null);
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x060004FC RID: 1276 RVA: 0x0007C7AD File Offset: 0x0007B3AD
		internal static string Sch_SimpleToComplexTypeRedefine
		{
			get
			{
				return System.SR.GetResourceString("Sch_SimpleToComplexTypeRedefine", null);
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x060004FD RID: 1277 RVA: 0x0007C7BA File Offset: 0x0007B3BA
		internal static string Sch_SimpleTypeDoubleRedefine
		{
			get
			{
				return System.SR.GetResourceString("Sch_SimpleTypeDoubleRedefine", null);
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x060004FE RID: 1278 RVA: 0x0007C7C7 File Offset: 0x0007B3C7
		internal static string Sch_ComplexToSimpleTypeRedefine
		{
			get
			{
				return System.SR.GetResourceString("Sch_ComplexToSimpleTypeRedefine", null);
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x060004FF RID: 1279 RVA: 0x0007C7D4 File Offset: 0x0007B3D4
		internal static string Sch_SimpleTypeRedefineNotFound
		{
			get
			{
				return System.SR.GetResourceString("Sch_SimpleTypeRedefineNotFound", null);
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000500 RID: 1280 RVA: 0x0007C7E1 File Offset: 0x0007B3E1
		internal static string Sch_MinMaxGroupRedefine
		{
			get
			{
				return System.SR.GetResourceString("Sch_MinMaxGroupRedefine", null);
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000501 RID: 1281 RVA: 0x0007C7EE File Offset: 0x0007B3EE
		internal static string Sch_MultipleGroupSelfRef
		{
			get
			{
				return System.SR.GetResourceString("Sch_MultipleGroupSelfRef", null);
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000502 RID: 1282 RVA: 0x0007C7FB File Offset: 0x0007B3FB
		internal static string Sch_MultipleAttrGroupSelfRef
		{
			get
			{
				return System.SR.GetResourceString("Sch_MultipleAttrGroupSelfRef", null);
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000503 RID: 1283 RVA: 0x0007C808 File Offset: 0x0007B408
		internal static string Sch_InvalidTypeRedefine
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidTypeRedefine", null);
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000504 RID: 1284 RVA: 0x0007C815 File Offset: 0x0007B415
		internal static string Sch_InvalidElementRef
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidElementRef", null);
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000505 RID: 1285 RVA: 0x0007C822 File Offset: 0x0007B422
		internal static string Sch_MinGtMax
		{
			get
			{
				return System.SR.GetResourceString("Sch_MinGtMax", null);
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x0007C82F File Offset: 0x0007B42F
		internal static string Sch_DupSelector
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupSelector", null);
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000507 RID: 1287 RVA: 0x0007C83C File Offset: 0x0007B43C
		internal static string Sch_IdConstraintNoSelector
		{
			get
			{
				return System.SR.GetResourceString("Sch_IdConstraintNoSelector", null);
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000508 RID: 1288 RVA: 0x0007C849 File Offset: 0x0007B449
		internal static string Sch_IdConstraintNoFields
		{
			get
			{
				return System.SR.GetResourceString("Sch_IdConstraintNoFields", null);
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000509 RID: 1289 RVA: 0x0007C856 File Offset: 0x0007B456
		internal static string Sch_IdConstraintNoRefer
		{
			get
			{
				return System.SR.GetResourceString("Sch_IdConstraintNoRefer", null);
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x0600050A RID: 1290 RVA: 0x0007C863 File Offset: 0x0007B463
		internal static string Sch_SelectorBeforeFields
		{
			get
			{
				return System.SR.GetResourceString("Sch_SelectorBeforeFields", null);
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x0600050B RID: 1291 RVA: 0x0007C870 File Offset: 0x0007B470
		internal static string Sch_NoSimpleTypeContent
		{
			get
			{
				return System.SR.GetResourceString("Sch_NoSimpleTypeContent", null);
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x0600050C RID: 1292 RVA: 0x0007C87D File Offset: 0x0007B47D
		internal static string Sch_SimpleTypeRestRefBase
		{
			get
			{
				return System.SR.GetResourceString("Sch_SimpleTypeRestRefBase", null);
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x0600050D RID: 1293 RVA: 0x0007C88A File Offset: 0x0007B48A
		internal static string Sch_SimpleTypeRestRefBaseNone
		{
			get
			{
				return System.SR.GetResourceString("Sch_SimpleTypeRestRefBaseNone", null);
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x0600050E RID: 1294 RVA: 0x0007C897 File Offset: 0x0007B497
		internal static string Sch_SimpleTypeListRefBase
		{
			get
			{
				return System.SR.GetResourceString("Sch_SimpleTypeListRefBase", null);
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x0007C8A4 File Offset: 0x0007B4A4
		internal static string Sch_SimpleTypeListRefBaseNone
		{
			get
			{
				return System.SR.GetResourceString("Sch_SimpleTypeListRefBaseNone", null);
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000510 RID: 1296 RVA: 0x0007C8B1 File Offset: 0x0007B4B1
		internal static string Sch_SimpleTypeUnionNoBase
		{
			get
			{
				return System.SR.GetResourceString("Sch_SimpleTypeUnionNoBase", null);
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000511 RID: 1297 RVA: 0x0007C8BE File Offset: 0x0007B4BE
		internal static string Sch_NoRestOrExtQName
		{
			get
			{
				return System.SR.GetResourceString("Sch_NoRestOrExtQName", null);
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x0007C8CB File Offset: 0x0007B4CB
		internal static string Sch_NoRestOrExt
		{
			get
			{
				return System.SR.GetResourceString("Sch_NoRestOrExt", null);
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000513 RID: 1299 RVA: 0x0007C8D8 File Offset: 0x0007B4D8
		internal static string Sch_NoGroupParticle
		{
			get
			{
				return System.SR.GetResourceString("Sch_NoGroupParticle", null);
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000514 RID: 1300 RVA: 0x0007C8E5 File Offset: 0x0007B4E5
		internal static string Sch_InvalidAllMin
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidAllMin", null);
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000515 RID: 1301 RVA: 0x0007C8F2 File Offset: 0x0007B4F2
		internal static string Sch_InvalidAllMax
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidAllMax", null);
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000516 RID: 1302 RVA: 0x0007C8FF File Offset: 0x0007B4FF
		internal static string Sch_InvalidFacet
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidFacet", null);
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000517 RID: 1303 RVA: 0x0007C90C File Offset: 0x0007B50C
		internal static string Sch_AbstractElement
		{
			get
			{
				return System.SR.GetResourceString("Sch_AbstractElement", null);
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x0007C919 File Offset: 0x0007B519
		internal static string Sch_XsiTypeBlockedEx
		{
			get
			{
				return System.SR.GetResourceString("Sch_XsiTypeBlockedEx", null);
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000519 RID: 1305 RVA: 0x0007C926 File Offset: 0x0007B526
		internal static string Sch_InvalidXsiNill
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidXsiNill", null);
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x0600051A RID: 1306 RVA: 0x0007C933 File Offset: 0x0007B533
		internal static string Sch_SubstitutionNotAllowed
		{
			get
			{
				return System.SR.GetResourceString("Sch_SubstitutionNotAllowed", null);
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x0600051B RID: 1307 RVA: 0x0007C940 File Offset: 0x0007B540
		internal static string Sch_SubstitutionBlocked
		{
			get
			{
				return System.SR.GetResourceString("Sch_SubstitutionBlocked", null);
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x0600051C RID: 1308 RVA: 0x0007C94D File Offset: 0x0007B54D
		internal static string Sch_InvalidElementInEmptyEx
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidElementInEmptyEx", null);
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x0600051D RID: 1309 RVA: 0x0007C95A File Offset: 0x0007B55A
		internal static string Sch_InvalidElementInTextOnlyEx
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidElementInTextOnlyEx", null);
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x0600051E RID: 1310 RVA: 0x0007C967 File Offset: 0x0007B567
		internal static string Sch_InvalidTextInElement
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidTextInElement", null);
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x0600051F RID: 1311 RVA: 0x0007C974 File Offset: 0x0007B574
		internal static string Sch_InvalidElementContent
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidElementContent", null);
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000520 RID: 1312 RVA: 0x0007C981 File Offset: 0x0007B581
		internal static string Sch_InvalidElementContentComplex
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidElementContentComplex", null);
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x0007C98E File Offset: 0x0007B58E
		internal static string Sch_IncompleteContent
		{
			get
			{
				return System.SR.GetResourceString("Sch_IncompleteContent", null);
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000522 RID: 1314 RVA: 0x0007C99B File Offset: 0x0007B59B
		internal static string Sch_IncompleteContentComplex
		{
			get
			{
				return System.SR.GetResourceString("Sch_IncompleteContentComplex", null);
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000523 RID: 1315 RVA: 0x0007C9A8 File Offset: 0x0007B5A8
		internal static string Sch_InvalidTextInElementExpecting
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidTextInElementExpecting", null);
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000524 RID: 1316 RVA: 0x0007C9B5 File Offset: 0x0007B5B5
		internal static string Sch_InvalidElementContentExpecting
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidElementContentExpecting", null);
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000525 RID: 1317 RVA: 0x0007C9C2 File Offset: 0x0007B5C2
		internal static string Sch_InvalidElementContentExpectingComplex
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidElementContentExpectingComplex", null);
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000526 RID: 1318 RVA: 0x0007C9CF File Offset: 0x0007B5CF
		internal static string Sch_IncompleteContentExpecting
		{
			get
			{
				return System.SR.GetResourceString("Sch_IncompleteContentExpecting", null);
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000527 RID: 1319 RVA: 0x0007C9DC File Offset: 0x0007B5DC
		internal static string Sch_IncompleteContentExpectingComplex
		{
			get
			{
				return System.SR.GetResourceString("Sch_IncompleteContentExpectingComplex", null);
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000528 RID: 1320 RVA: 0x0007C9E9 File Offset: 0x0007B5E9
		internal static string Sch_InvalidElementSubstitution
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidElementSubstitution", null);
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000529 RID: 1321 RVA: 0x0007C9F6 File Offset: 0x0007B5F6
		internal static string Sch_ElementNameAndNamespace
		{
			get
			{
				return System.SR.GetResourceString("Sch_ElementNameAndNamespace", null);
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x0600052A RID: 1322 RVA: 0x0007CA03 File Offset: 0x0007B603
		internal static string Sch_ElementName
		{
			get
			{
				return System.SR.GetResourceString("Sch_ElementName", null);
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x0600052B RID: 1323 RVA: 0x0007CA10 File Offset: 0x0007B610
		internal static string Sch_ContinuationString
		{
			get
			{
				return System.SR.GetResourceString("Sch_ContinuationString", null);
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x0600052C RID: 1324 RVA: 0x0007CA1D File Offset: 0x0007B61D
		internal static string Sch_AnyElementNS
		{
			get
			{
				return System.SR.GetResourceString("Sch_AnyElementNS", null);
			}
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x0007CA2A File Offset: 0x0007B62A
		internal static string Sch_AnyElement
		{
			get
			{
				return System.SR.GetResourceString("Sch_AnyElement", null);
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x0600052E RID: 1326 RVA: 0x0007CA37 File Offset: 0x0007B637
		internal static string Sch_InvalidTextInEmpty
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidTextInEmpty", null);
			}
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x0007CA44 File Offset: 0x0007B644
		internal static string Sch_InvalidWhitespaceInEmpty
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidWhitespaceInEmpty", null);
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x0007CA51 File Offset: 0x0007B651
		internal static string Sch_InvalidPIComment
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidPIComment", null);
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x0007CA5E File Offset: 0x0007B65E
		internal static string Sch_InvalidAttributeRef
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidAttributeRef", null);
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000532 RID: 1330 RVA: 0x0007CA6B File Offset: 0x0007B66B
		internal static string Sch_OptionalDefaultAttribute
		{
			get
			{
				return System.SR.GetResourceString("Sch_OptionalDefaultAttribute", null);
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x0007CA78 File Offset: 0x0007B678
		internal static string Sch_AttributeCircularRef
		{
			get
			{
				return System.SR.GetResourceString("Sch_AttributeCircularRef", null);
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000534 RID: 1332 RVA: 0x0007CA85 File Offset: 0x0007B685
		internal static string Sch_IdentityConstraintCircularRef
		{
			get
			{
				return System.SR.GetResourceString("Sch_IdentityConstraintCircularRef", null);
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x0007CA92 File Offset: 0x0007B692
		internal static string Sch_SubstitutionCircularRef
		{
			get
			{
				return System.SR.GetResourceString("Sch_SubstitutionCircularRef", null);
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000536 RID: 1334 RVA: 0x0007CA9F File Offset: 0x0007B69F
		internal static string Sch_InvalidAnyAttribute
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidAnyAttribute", null);
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x0007CAAC File Offset: 0x0007B6AC
		internal static string Sch_DupIdAttribute
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupIdAttribute", null);
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000538 RID: 1336 RVA: 0x0007CAB9 File Offset: 0x0007B6B9
		internal static string Sch_InvalidAllElementMax
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidAllElementMax", null);
			}
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x0007CAC6 File Offset: 0x0007B6C6
		internal static string Sch_InvalidAny
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidAny", null);
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x0600053A RID: 1338 RVA: 0x0007CAD3 File Offset: 0x0007B6D3
		internal static string Sch_InvalidAnyDetailed
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidAnyDetailed", null);
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x0007CAE0 File Offset: 0x0007B6E0
		internal static string Sch_InvalidExamplar
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidExamplar", null);
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x0007CAED File Offset: 0x0007B6ED
		internal static string Sch_NoExamplar
		{
			get
			{
				return System.SR.GetResourceString("Sch_NoExamplar", null);
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x0007CAFA File Offset: 0x0007B6FA
		internal static string Sch_InvalidSubstitutionMember
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidSubstitutionMember", null);
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x0007CB07 File Offset: 0x0007B707
		internal static string Sch_RedefineNoSchema
		{
			get
			{
				return System.SR.GetResourceString("Sch_RedefineNoSchema", null);
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x0007CB14 File Offset: 0x0007B714
		internal static string Sch_ProhibitedAttribute
		{
			get
			{
				return System.SR.GetResourceString("Sch_ProhibitedAttribute", null);
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000540 RID: 1344 RVA: 0x0007CB21 File Offset: 0x0007B721
		internal static string Sch_TypeCircularRef
		{
			get
			{
				return System.SR.GetResourceString("Sch_TypeCircularRef", null);
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x0007CB2E File Offset: 0x0007B72E
		internal static string Sch_TwoIdAttrUses
		{
			get
			{
				return System.SR.GetResourceString("Sch_TwoIdAttrUses", null);
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000542 RID: 1346 RVA: 0x0007CB3B File Offset: 0x0007B73B
		internal static string Sch_AttrUseAndWildId
		{
			get
			{
				return System.SR.GetResourceString("Sch_AttrUseAndWildId", null);
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x0007CB48 File Offset: 0x0007B748
		internal static string Sch_MoreThanOneWildId
		{
			get
			{
				return System.SR.GetResourceString("Sch_MoreThanOneWildId", null);
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000544 RID: 1348 RVA: 0x0007CB55 File Offset: 0x0007B755
		internal static string Sch_BaseFinalExtension
		{
			get
			{
				return System.SR.GetResourceString("Sch_BaseFinalExtension", null);
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x0007CB62 File Offset: 0x0007B762
		internal static string Sch_NotSimpleContent
		{
			get
			{
				return System.SR.GetResourceString("Sch_NotSimpleContent", null);
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x0007CB6F File Offset: 0x0007B76F
		internal static string Sch_NotComplexContent
		{
			get
			{
				return System.SR.GetResourceString("Sch_NotComplexContent", null);
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x0007CB7C File Offset: 0x0007B77C
		internal static string Sch_BaseFinalRestriction
		{
			get
			{
				return System.SR.GetResourceString("Sch_BaseFinalRestriction", null);
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000548 RID: 1352 RVA: 0x0007CB89 File Offset: 0x0007B789
		internal static string Sch_BaseFinalList
		{
			get
			{
				return System.SR.GetResourceString("Sch_BaseFinalList", null);
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000549 RID: 1353 RVA: 0x0007CB96 File Offset: 0x0007B796
		internal static string Sch_BaseFinalUnion
		{
			get
			{
				return System.SR.GetResourceString("Sch_BaseFinalUnion", null);
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x0600054A RID: 1354 RVA: 0x0007CBA3 File Offset: 0x0007B7A3
		internal static string Sch_UndefBaseRestriction
		{
			get
			{
				return System.SR.GetResourceString("Sch_UndefBaseRestriction", null);
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x0007CBB0 File Offset: 0x0007B7B0
		internal static string Sch_UndefBaseExtension
		{
			get
			{
				return System.SR.GetResourceString("Sch_UndefBaseExtension", null);
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x0600054C RID: 1356 RVA: 0x0007CBBD File Offset: 0x0007B7BD
		internal static string Sch_DifContentType
		{
			get
			{
				return System.SR.GetResourceString("Sch_DifContentType", null);
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x0007CBCA File Offset: 0x0007B7CA
		internal static string Sch_InvalidContentRestriction
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidContentRestriction", null);
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x0600054E RID: 1358 RVA: 0x0007CBD7 File Offset: 0x0007B7D7
		internal static string Sch_InvalidContentRestrictionDetailed
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidContentRestrictionDetailed", null);
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x0007CBE4 File Offset: 0x0007B7E4
		internal static string Sch_InvalidBaseToEmpty
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidBaseToEmpty", null);
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000550 RID: 1360 RVA: 0x0007CBF1 File Offset: 0x0007B7F1
		internal static string Sch_InvalidBaseToMixed
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidBaseToMixed", null);
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x0007CBFE File Offset: 0x0007B7FE
		internal static string Sch_DupAttributeUse
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupAttributeUse", null);
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000552 RID: 1362 RVA: 0x0007CC0B File Offset: 0x0007B80B
		internal static string Sch_InvalidParticleRestriction
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidParticleRestriction", null);
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000553 RID: 1363 RVA: 0x0007CC18 File Offset: 0x0007B818
		internal static string Sch_InvalidParticleRestrictionDetailed
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidParticleRestrictionDetailed", null);
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000554 RID: 1364 RVA: 0x0007CC25 File Offset: 0x0007B825
		internal static string Sch_ForbiddenDerivedParticleForAll
		{
			get
			{
				return System.SR.GetResourceString("Sch_ForbiddenDerivedParticleForAll", null);
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000555 RID: 1365 RVA: 0x0007CC32 File Offset: 0x0007B832
		internal static string Sch_ForbiddenDerivedParticleForElem
		{
			get
			{
				return System.SR.GetResourceString("Sch_ForbiddenDerivedParticleForElem", null);
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000556 RID: 1366 RVA: 0x0007CC3F File Offset: 0x0007B83F
		internal static string Sch_ForbiddenDerivedParticleForChoice
		{
			get
			{
				return System.SR.GetResourceString("Sch_ForbiddenDerivedParticleForChoice", null);
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000557 RID: 1367 RVA: 0x0007CC4C File Offset: 0x0007B84C
		internal static string Sch_ForbiddenDerivedParticleForSeq
		{
			get
			{
				return System.SR.GetResourceString("Sch_ForbiddenDerivedParticleForSeq", null);
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000558 RID: 1368 RVA: 0x0007CC59 File Offset: 0x0007B859
		internal static string Sch_ElementFromElement
		{
			get
			{
				return System.SR.GetResourceString("Sch_ElementFromElement", null);
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000559 RID: 1369 RVA: 0x0007CC66 File Offset: 0x0007B866
		internal static string Sch_ElementFromAnyRule1
		{
			get
			{
				return System.SR.GetResourceString("Sch_ElementFromAnyRule1", null);
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x0600055A RID: 1370 RVA: 0x0007CC73 File Offset: 0x0007B873
		internal static string Sch_ElementFromAnyRule2
		{
			get
			{
				return System.SR.GetResourceString("Sch_ElementFromAnyRule2", null);
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x0600055B RID: 1371 RVA: 0x0007CC80 File Offset: 0x0007B880
		internal static string Sch_AnyFromAnyRule1
		{
			get
			{
				return System.SR.GetResourceString("Sch_AnyFromAnyRule1", null);
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x0600055C RID: 1372 RVA: 0x0007CC8D File Offset: 0x0007B88D
		internal static string Sch_AnyFromAnyRule2
		{
			get
			{
				return System.SR.GetResourceString("Sch_AnyFromAnyRule2", null);
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x0600055D RID: 1373 RVA: 0x0007CC9A File Offset: 0x0007B89A
		internal static string Sch_AnyFromAnyRule3
		{
			get
			{
				return System.SR.GetResourceString("Sch_AnyFromAnyRule3", null);
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x0600055E RID: 1374 RVA: 0x0007CCA7 File Offset: 0x0007B8A7
		internal static string Sch_GroupBaseFromAny1
		{
			get
			{
				return System.SR.GetResourceString("Sch_GroupBaseFromAny1", null);
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x0007CCB4 File Offset: 0x0007B8B4
		internal static string Sch_GroupBaseFromAny2
		{
			get
			{
				return System.SR.GetResourceString("Sch_GroupBaseFromAny2", null);
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000560 RID: 1376 RVA: 0x0007CCC1 File Offset: 0x0007B8C1
		internal static string Sch_ElementFromGroupBase1
		{
			get
			{
				return System.SR.GetResourceString("Sch_ElementFromGroupBase1", null);
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000561 RID: 1377 RVA: 0x0007CCCE File Offset: 0x0007B8CE
		internal static string Sch_ElementFromGroupBase2
		{
			get
			{
				return System.SR.GetResourceString("Sch_ElementFromGroupBase2", null);
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000562 RID: 1378 RVA: 0x0007CCDB File Offset: 0x0007B8DB
		internal static string Sch_ElementFromGroupBase3
		{
			get
			{
				return System.SR.GetResourceString("Sch_ElementFromGroupBase3", null);
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000563 RID: 1379 RVA: 0x0007CCE8 File Offset: 0x0007B8E8
		internal static string Sch_GroupBaseRestRangeInvalid
		{
			get
			{
				return System.SR.GetResourceString("Sch_GroupBaseRestRangeInvalid", null);
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x0007CCF5 File Offset: 0x0007B8F5
		internal static string Sch_GroupBaseRestNoMap
		{
			get
			{
				return System.SR.GetResourceString("Sch_GroupBaseRestNoMap", null);
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x0007CD02 File Offset: 0x0007B902
		internal static string Sch_GroupBaseRestNotEmptiable
		{
			get
			{
				return System.SR.GetResourceString("Sch_GroupBaseRestNotEmptiable", null);
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x0007CD0F File Offset: 0x0007B90F
		internal static string Sch_SeqFromAll
		{
			get
			{
				return System.SR.GetResourceString("Sch_SeqFromAll", null);
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000567 RID: 1383 RVA: 0x0007CD1C File Offset: 0x0007B91C
		internal static string Sch_SeqFromChoice
		{
			get
			{
				return System.SR.GetResourceString("Sch_SeqFromChoice", null);
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x0007CD29 File Offset: 0x0007B929
		internal static string Sch_UndefGroupRef
		{
			get
			{
				return System.SR.GetResourceString("Sch_UndefGroupRef", null);
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000569 RID: 1385 RVA: 0x0007CD36 File Offset: 0x0007B936
		internal static string Sch_GroupCircularRef
		{
			get
			{
				return System.SR.GetResourceString("Sch_GroupCircularRef", null);
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x0600056A RID: 1386 RVA: 0x0007CD43 File Offset: 0x0007B943
		internal static string Sch_AllRefNotRoot
		{
			get
			{
				return System.SR.GetResourceString("Sch_AllRefNotRoot", null);
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x0600056B RID: 1387 RVA: 0x0007CD50 File Offset: 0x0007B950
		internal static string Sch_AllRefMinMax
		{
			get
			{
				return System.SR.GetResourceString("Sch_AllRefMinMax", null);
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x0600056C RID: 1388 RVA: 0x0007CD5D File Offset: 0x0007B95D
		internal static string Sch_NotAllAlone
		{
			get
			{
				return System.SR.GetResourceString("Sch_NotAllAlone", null);
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x0600056D RID: 1389 RVA: 0x0007CD6A File Offset: 0x0007B96A
		internal static string Sch_AttributeGroupCircularRef
		{
			get
			{
				return System.SR.GetResourceString("Sch_AttributeGroupCircularRef", null);
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x0600056E RID: 1390 RVA: 0x0007CD77 File Offset: 0x0007B977
		internal static string Sch_UndefAttributeGroupRef
		{
			get
			{
				return System.SR.GetResourceString("Sch_UndefAttributeGroupRef", null);
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x0600056F RID: 1391 RVA: 0x0007CD84 File Offset: 0x0007B984
		internal static string Sch_InvalidAttributeExtension
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidAttributeExtension", null);
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000570 RID: 1392 RVA: 0x0007CD91 File Offset: 0x0007B991
		internal static string Sch_InvalidAnyAttributeRestriction
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidAnyAttributeRestriction", null);
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x0007CD9E File Offset: 0x0007B99E
		internal static string Sch_AttributeRestrictionProhibited
		{
			get
			{
				return System.SR.GetResourceString("Sch_AttributeRestrictionProhibited", null);
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000572 RID: 1394 RVA: 0x0007CDAB File Offset: 0x0007B9AB
		internal static string Sch_AttributeRestrictionInvalid
		{
			get
			{
				return System.SR.GetResourceString("Sch_AttributeRestrictionInvalid", null);
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000573 RID: 1395 RVA: 0x0007CDB8 File Offset: 0x0007B9B8
		internal static string Sch_AttributeFixedInvalid
		{
			get
			{
				return System.SR.GetResourceString("Sch_AttributeFixedInvalid", null);
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000574 RID: 1396 RVA: 0x0007CDC5 File Offset: 0x0007B9C5
		internal static string Sch_AttributeUseInvalid
		{
			get
			{
				return System.SR.GetResourceString("Sch_AttributeUseInvalid", null);
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000575 RID: 1397 RVA: 0x0007CDD2 File Offset: 0x0007B9D2
		internal static string Sch_AttributeRestrictionInvalidFromWildcard
		{
			get
			{
				return System.SR.GetResourceString("Sch_AttributeRestrictionInvalidFromWildcard", null);
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000576 RID: 1398 RVA: 0x0007CDDF File Offset: 0x0007B9DF
		internal static string Sch_NoDerivedAttribute
		{
			get
			{
				return System.SR.GetResourceString("Sch_NoDerivedAttribute", null);
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000577 RID: 1399 RVA: 0x0007CDEC File Offset: 0x0007B9EC
		internal static string Sch_UnexpressibleAnyAttribute
		{
			get
			{
				return System.SR.GetResourceString("Sch_UnexpressibleAnyAttribute", null);
			}
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000578 RID: 1400 RVA: 0x0007CDF9 File Offset: 0x0007B9F9
		internal static string Sch_RefInvalidAttribute
		{
			get
			{
				return System.SR.GetResourceString("Sch_RefInvalidAttribute", null);
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000579 RID: 1401 RVA: 0x0007CE06 File Offset: 0x0007BA06
		internal static string Sch_ElementCircularRef
		{
			get
			{
				return System.SR.GetResourceString("Sch_ElementCircularRef", null);
			}
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x0600057A RID: 1402 RVA: 0x0007CE13 File Offset: 0x0007BA13
		internal static string Sch_RefInvalidElement
		{
			get
			{
				return System.SR.GetResourceString("Sch_RefInvalidElement", null);
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x0007CE20 File Offset: 0x0007BA20
		internal static string Sch_ElementCannotHaveValue
		{
			get
			{
				return System.SR.GetResourceString("Sch_ElementCannotHaveValue", null);
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x0600057C RID: 1404 RVA: 0x0007CE2D File Offset: 0x0007BA2D
		internal static string Sch_ElementInMixedWithFixed
		{
			get
			{
				return System.SR.GetResourceString("Sch_ElementInMixedWithFixed", null);
			}
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x0007CE3A File Offset: 0x0007BA3A
		internal static string Sch_ElementTypeCollision
		{
			get
			{
				return System.SR.GetResourceString("Sch_ElementTypeCollision", null);
			}
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x0600057E RID: 1406 RVA: 0x0007CE47 File Offset: 0x0007BA47
		internal static string Sch_InvalidIncludeLocation
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidIncludeLocation", null);
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x0007CE54 File Offset: 0x0007BA54
		internal static string Sch_CannotLoadSchema
		{
			get
			{
				return System.SR.GetResourceString("Sch_CannotLoadSchema", null);
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000580 RID: 1408 RVA: 0x0007CE61 File Offset: 0x0007BA61
		internal static string Sch_CannotLoadSchemaLocation
		{
			get
			{
				return System.SR.GetResourceString("Sch_CannotLoadSchemaLocation", null);
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x0007CE6E File Offset: 0x0007BA6E
		internal static string Sch_LengthGtBaseLength
		{
			get
			{
				return System.SR.GetResourceString("Sch_LengthGtBaseLength", null);
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000582 RID: 1410 RVA: 0x0007CE7B File Offset: 0x0007BA7B
		internal static string Sch_MinLengthGtBaseMinLength
		{
			get
			{
				return System.SR.GetResourceString("Sch_MinLengthGtBaseMinLength", null);
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x0007CE88 File Offset: 0x0007BA88
		internal static string Sch_MaxLengthGtBaseMaxLength
		{
			get
			{
				return System.SR.GetResourceString("Sch_MaxLengthGtBaseMaxLength", null);
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000584 RID: 1412 RVA: 0x0007CE95 File Offset: 0x0007BA95
		internal static string Sch_MaxMinLengthBaseLength
		{
			get
			{
				return System.SR.GetResourceString("Sch_MaxMinLengthBaseLength", null);
			}
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x0007CEA2 File Offset: 0x0007BAA2
		internal static string Sch_MaxInclusiveMismatch
		{
			get
			{
				return System.SR.GetResourceString("Sch_MaxInclusiveMismatch", null);
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x0007CEAF File Offset: 0x0007BAAF
		internal static string Sch_MaxExclusiveMismatch
		{
			get
			{
				return System.SR.GetResourceString("Sch_MaxExclusiveMismatch", null);
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x0007CEBC File Offset: 0x0007BABC
		internal static string Sch_MinInclusiveMismatch
		{
			get
			{
				return System.SR.GetResourceString("Sch_MinInclusiveMismatch", null);
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000588 RID: 1416 RVA: 0x0007CEC9 File Offset: 0x0007BAC9
		internal static string Sch_MinExclusiveMismatch
		{
			get
			{
				return System.SR.GetResourceString("Sch_MinExclusiveMismatch", null);
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x0007CED6 File Offset: 0x0007BAD6
		internal static string Sch_MinExlIncMismatch
		{
			get
			{
				return System.SR.GetResourceString("Sch_MinExlIncMismatch", null);
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x0600058A RID: 1418 RVA: 0x0007CEE3 File Offset: 0x0007BAE3
		internal static string Sch_MinExlMaxExlMismatch
		{
			get
			{
				return System.SR.GetResourceString("Sch_MinExlMaxExlMismatch", null);
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x0007CEF0 File Offset: 0x0007BAF0
		internal static string Sch_MinIncMaxExlMismatch
		{
			get
			{
				return System.SR.GetResourceString("Sch_MinIncMaxExlMismatch", null);
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x0007CEFD File Offset: 0x0007BAFD
		internal static string Sch_MinIncExlMismatch
		{
			get
			{
				return System.SR.GetResourceString("Sch_MinIncExlMismatch", null);
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x0007CF0A File Offset: 0x0007BB0A
		internal static string Sch_MaxIncExlMismatch
		{
			get
			{
				return System.SR.GetResourceString("Sch_MaxIncExlMismatch", null);
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x0007CF17 File Offset: 0x0007BB17
		internal static string Sch_MaxExlIncMismatch
		{
			get
			{
				return System.SR.GetResourceString("Sch_MaxExlIncMismatch", null);
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x0600058F RID: 1423 RVA: 0x0007CF24 File Offset: 0x0007BB24
		internal static string Sch_TotalDigitsMismatch
		{
			get
			{
				return System.SR.GetResourceString("Sch_TotalDigitsMismatch", null);
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x0007CF31 File Offset: 0x0007BB31
		internal static string Sch_FractionDigitsMismatch
		{
			get
			{
				return System.SR.GetResourceString("Sch_FractionDigitsMismatch", null);
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x0007CF3E File Offset: 0x0007BB3E
		internal static string Sch_FacetBaseFixed
		{
			get
			{
				return System.SR.GetResourceString("Sch_FacetBaseFixed", null);
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000592 RID: 1426 RVA: 0x0007CF4B File Offset: 0x0007BB4B
		internal static string Sch_WhiteSpaceRestriction1
		{
			get
			{
				return System.SR.GetResourceString("Sch_WhiteSpaceRestriction1", null);
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x0007CF58 File Offset: 0x0007BB58
		internal static string Sch_WhiteSpaceRestriction2
		{
			get
			{
				return System.SR.GetResourceString("Sch_WhiteSpaceRestriction2", null);
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000594 RID: 1428 RVA: 0x0007CF65 File Offset: 0x0007BB65
		internal static string Sch_XsiNilAndFixed
		{
			get
			{
				return System.SR.GetResourceString("Sch_XsiNilAndFixed", null);
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000595 RID: 1429 RVA: 0x0007CF72 File Offset: 0x0007BB72
		internal static string Sch_MixSchemaTypes
		{
			get
			{
				return System.SR.GetResourceString("Sch_MixSchemaTypes", null);
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x0007CF7F File Offset: 0x0007BB7F
		internal static string Sch_XSDSchemaOnly
		{
			get
			{
				return System.SR.GetResourceString("Sch_XSDSchemaOnly", null);
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000597 RID: 1431 RVA: 0x0007CF8C File Offset: 0x0007BB8C
		internal static string Sch_InvalidPublicAttribute
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidPublicAttribute", null);
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000598 RID: 1432 RVA: 0x0007CF99 File Offset: 0x0007BB99
		internal static string Sch_InvalidSystemAttribute
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidSystemAttribute", null);
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000599 RID: 1433 RVA: 0x0007CFA6 File Offset: 0x0007BBA6
		internal static string Sch_TypeAfterConstraints
		{
			get
			{
				return System.SR.GetResourceString("Sch_TypeAfterConstraints", null);
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x0600059A RID: 1434 RVA: 0x0007CFB3 File Offset: 0x0007BBB3
		internal static string Sch_XsiNilAndType
		{
			get
			{
				return System.SR.GetResourceString("Sch_XsiNilAndType", null);
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x0600059B RID: 1435 RVA: 0x0007CFC0 File Offset: 0x0007BBC0
		internal static string Sch_DupSimpleTypeChild
		{
			get
			{
				return System.SR.GetResourceString("Sch_DupSimpleTypeChild", null);
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x0600059C RID: 1436 RVA: 0x0007CFCD File Offset: 0x0007BBCD
		internal static string Sch_InvalidIdAttribute
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidIdAttribute", null);
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x0007CFDA File Offset: 0x0007BBDA
		internal static string Sch_InvalidNameAttributeEx
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidNameAttributeEx", null);
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x0600059E RID: 1438 RVA: 0x0007CFE7 File Offset: 0x0007BBE7
		internal static string Sch_InvalidAttribute
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidAttribute", null);
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x0007CFF4 File Offset: 0x0007BBF4
		internal static string Sch_EmptyChoice
		{
			get
			{
				return System.SR.GetResourceString("Sch_EmptyChoice", null);
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x060005A0 RID: 1440 RVA: 0x0007D001 File Offset: 0x0007BC01
		internal static string Sch_DerivedNotFromBase
		{
			get
			{
				return System.SR.GetResourceString("Sch_DerivedNotFromBase", null);
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x0007D00E File Offset: 0x0007BC0E
		internal static string Sch_NeedSimpleTypeChild
		{
			get
			{
				return System.SR.GetResourceString("Sch_NeedSimpleTypeChild", null);
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x0007D01B File Offset: 0x0007BC1B
		internal static string Sch_InvalidCollection
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidCollection", null);
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x0007D028 File Offset: 0x0007BC28
		internal static string Sch_UnrefNS
		{
			get
			{
				return System.SR.GetResourceString("Sch_UnrefNS", null);
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x060005A4 RID: 1444 RVA: 0x0007D035 File Offset: 0x0007BC35
		internal static string Sch_InvalidSimpleTypeRestriction
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidSimpleTypeRestriction", null);
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x0007D042 File Offset: 0x0007BC42
		internal static string Sch_MultipleRedefine
		{
			get
			{
				return System.SR.GetResourceString("Sch_MultipleRedefine", null);
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x060005A6 RID: 1446 RVA: 0x0007D04F File Offset: 0x0007BC4F
		internal static string Sch_NullValue
		{
			get
			{
				return System.SR.GetResourceString("Sch_NullValue", null);
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x0007D05C File Offset: 0x0007BC5C
		internal static string Sch_ComplexContentModel
		{
			get
			{
				return System.SR.GetResourceString("Sch_ComplexContentModel", null);
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x060005A8 RID: 1448 RVA: 0x0007D069 File Offset: 0x0007BC69
		internal static string Sch_SchemaNotPreprocessed
		{
			get
			{
				return System.SR.GetResourceString("Sch_SchemaNotPreprocessed", null);
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x0007D076 File Offset: 0x0007BC76
		internal static string Sch_SchemaNotRemoved
		{
			get
			{
				return System.SR.GetResourceString("Sch_SchemaNotRemoved", null);
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x060005AA RID: 1450 RVA: 0x0007D083 File Offset: 0x0007BC83
		internal static string Sch_ComponentAlreadySeenForNS
		{
			get
			{
				return System.SR.GetResourceString("Sch_ComponentAlreadySeenForNS", null);
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x0007D090 File Offset: 0x0007BC90
		internal static string Sch_DefaultAttributeNotApplied
		{
			get
			{
				return System.SR.GetResourceString("Sch_DefaultAttributeNotApplied", null);
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x060005AC RID: 1452 RVA: 0x0007D09D File Offset: 0x0007BC9D
		internal static string Sch_NotXsiAttribute
		{
			get
			{
				return System.SR.GetResourceString("Sch_NotXsiAttribute", null);
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x0007D0AA File Offset: 0x0007BCAA
		internal static string Sch_SchemaDoesNotExist
		{
			get
			{
				return System.SR.GetResourceString("Sch_SchemaDoesNotExist", null);
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x060005AE RID: 1454 RVA: 0x0007D0B7 File Offset: 0x0007BCB7
		internal static string XmlDocument_ValidateInvalidNodeType
		{
			get
			{
				return System.SR.GetResourceString("XmlDocument_ValidateInvalidNodeType", null);
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x0007D0C4 File Offset: 0x0007BCC4
		internal static string XmlDocument_NodeNotFromDocument
		{
			get
			{
				return System.SR.GetResourceString("XmlDocument_NodeNotFromDocument", null);
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x060005B0 RID: 1456 RVA: 0x0007D0D1 File Offset: 0x0007BCD1
		internal static string XmlDocument_NoNodeSchemaInfo
		{
			get
			{
				return System.SR.GetResourceString("XmlDocument_NoNodeSchemaInfo", null);
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x0007D0DE File Offset: 0x0007BCDE
		internal static string XmlDocument_NoSchemaInfo
		{
			get
			{
				return System.SR.GetResourceString("XmlDocument_NoSchemaInfo", null);
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x060005B2 RID: 1458 RVA: 0x0007D0EB File Offset: 0x0007BCEB
		internal static string Sch_InvalidStartTransition
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidStartTransition", null);
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x060005B3 RID: 1459 RVA: 0x0007D0F8 File Offset: 0x0007BCF8
		internal static string Sch_InvalidStateTransition
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidStateTransition", null);
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x060005B4 RID: 1460 RVA: 0x0007D105 File Offset: 0x0007BD05
		internal static string Sch_InvalidEndValidation
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidEndValidation", null);
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x0007D112 File Offset: 0x0007BD12
		internal static string Sch_InvalidEndElementCall
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidEndElementCall", null);
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x060005B6 RID: 1462 RVA: 0x0007D11F File Offset: 0x0007BD1F
		internal static string Sch_InvalidEndElementCallTyped
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidEndElementCallTyped", null);
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x0007D12C File Offset: 0x0007BD2C
		internal static string Sch_InvalidEndElementMultiple
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidEndElementMultiple", null);
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x060005B8 RID: 1464 RVA: 0x0007D139 File Offset: 0x0007BD39
		internal static string Sch_DuplicateAttribute
		{
			get
			{
				return System.SR.GetResourceString("Sch_DuplicateAttribute", null);
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x0007D146 File Offset: 0x0007BD46
		internal static string Sch_InvalidPartialValidationType
		{
			get
			{
				return System.SR.GetResourceString("Sch_InvalidPartialValidationType", null);
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x060005BA RID: 1466 RVA: 0x0007D153 File Offset: 0x0007BD53
		internal static string Sch_SchemaElementNameMismatch
		{
			get
			{
				return System.SR.GetResourceString("Sch_SchemaElementNameMismatch", null);
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x0007D160 File Offset: 0x0007BD60
		internal static string Sch_SchemaAttributeNameMismatch
		{
			get
			{
				return System.SR.GetResourceString("Sch_SchemaAttributeNameMismatch", null);
			}
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x060005BC RID: 1468 RVA: 0x0007D16D File Offset: 0x0007BD6D
		internal static string Sch_ValidateAttributeInvalidCall
		{
			get
			{
				return System.SR.GetResourceString("Sch_ValidateAttributeInvalidCall", null);
			}
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x060005BD RID: 1469 RVA: 0x0007D17A File Offset: 0x0007BD7A
		internal static string Sch_ValidateElementInvalidCall
		{
			get
			{
				return System.SR.GetResourceString("Sch_ValidateElementInvalidCall", null);
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x060005BE RID: 1470 RVA: 0x0007D187 File Offset: 0x0007BD87
		internal static string Sch_EnumNotStarted
		{
			get
			{
				return System.SR.GetResourceString("Sch_EnumNotStarted", null);
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x060005BF RID: 1471 RVA: 0x0007D194 File Offset: 0x0007BD94
		internal static string Sch_EnumFinished
		{
			get
			{
				return System.SR.GetResourceString("Sch_EnumFinished", null);
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x060005C0 RID: 1472 RVA: 0x0007D1A1 File Offset: 0x0007BDA1
		internal static string SchInf_schema
		{
			get
			{
				return System.SR.GetResourceString("SchInf_schema", null);
			}
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x060005C1 RID: 1473 RVA: 0x0007D1AE File Offset: 0x0007BDAE
		internal static string SchInf_entity
		{
			get
			{
				return System.SR.GetResourceString("SchInf_entity", null);
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x060005C2 RID: 1474 RVA: 0x0007D1BB File Offset: 0x0007BDBB
		internal static string SchInf_simplecontent
		{
			get
			{
				return System.SR.GetResourceString("SchInf_simplecontent", null);
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x060005C3 RID: 1475 RVA: 0x0007D1C8 File Offset: 0x0007BDC8
		internal static string SchInf_extension
		{
			get
			{
				return System.SR.GetResourceString("SchInf_extension", null);
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x060005C4 RID: 1476 RVA: 0x0007D1D5 File Offset: 0x0007BDD5
		internal static string SchInf_particle
		{
			get
			{
				return System.SR.GetResourceString("SchInf_particle", null);
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x060005C5 RID: 1477 RVA: 0x0007D1E2 File Offset: 0x0007BDE2
		internal static string SchInf_ct
		{
			get
			{
				return System.SR.GetResourceString("SchInf_ct", null);
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x060005C6 RID: 1478 RVA: 0x0007D1EF File Offset: 0x0007BDEF
		internal static string SchInf_seq
		{
			get
			{
				return System.SR.GetResourceString("SchInf_seq", null);
			}
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x060005C7 RID: 1479 RVA: 0x0007D1FC File Offset: 0x0007BDFC
		internal static string SchInf_noseq
		{
			get
			{
				return System.SR.GetResourceString("SchInf_noseq", null);
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x0007D209 File Offset: 0x0007BE09
		internal static string SchInf_noct
		{
			get
			{
				return System.SR.GetResourceString("SchInf_noct", null);
			}
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x060005C9 RID: 1481 RVA: 0x0007D216 File Offset: 0x0007BE16
		internal static string SchInf_UnknownParticle
		{
			get
			{
				return System.SR.GetResourceString("SchInf_UnknownParticle", null);
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x0007D223 File Offset: 0x0007BE23
		internal static string SchInf_schematype
		{
			get
			{
				return System.SR.GetResourceString("SchInf_schematype", null);
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x060005CB RID: 1483 RVA: 0x0007D230 File Offset: 0x0007BE30
		internal static string SchInf_NoElement
		{
			get
			{
				return System.SR.GetResourceString("SchInf_NoElement", null);
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x0007D23D File Offset: 0x0007BE3D
		internal static string Xp_UnclosedString
		{
			get
			{
				return System.SR.GetResourceString("Xp_UnclosedString", null);
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x060005CD RID: 1485 RVA: 0x0007D24A File Offset: 0x0007BE4A
		internal static string Xp_ExprExpected
		{
			get
			{
				return System.SR.GetResourceString("Xp_ExprExpected", null);
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x0007D257 File Offset: 0x0007BE57
		internal static string Xp_InvalidArgumentType
		{
			get
			{
				return System.SR.GetResourceString("Xp_InvalidArgumentType", null);
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x060005CF RID: 1487 RVA: 0x0007D264 File Offset: 0x0007BE64
		internal static string Xp_InvalidNumArgs
		{
			get
			{
				return System.SR.GetResourceString("Xp_InvalidNumArgs", null);
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x0007D271 File Offset: 0x0007BE71
		internal static string Xp_InvalidName
		{
			get
			{
				return System.SR.GetResourceString("Xp_InvalidName", null);
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x060005D1 RID: 1489 RVA: 0x0007D27E File Offset: 0x0007BE7E
		internal static string Xp_InvalidToken
		{
			get
			{
				return System.SR.GetResourceString("Xp_InvalidToken", null);
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x060005D2 RID: 1490 RVA: 0x0007D28B File Offset: 0x0007BE8B
		internal static string Xp_NodeSetExpected
		{
			get
			{
				return System.SR.GetResourceString("Xp_NodeSetExpected", null);
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x060005D3 RID: 1491 RVA: 0x0007D298 File Offset: 0x0007BE98
		internal static string Xp_NotSupported
		{
			get
			{
				return System.SR.GetResourceString("Xp_NotSupported", null);
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x060005D4 RID: 1492 RVA: 0x0007D2A5 File Offset: 0x0007BEA5
		internal static string Xp_InvalidPattern
		{
			get
			{
				return System.SR.GetResourceString("Xp_InvalidPattern", null);
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x060005D5 RID: 1493 RVA: 0x0007D2B2 File Offset: 0x0007BEB2
		internal static string Xp_InvalidKeyPattern
		{
			get
			{
				return System.SR.GetResourceString("Xp_InvalidKeyPattern", null);
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x0007D2BF File Offset: 0x0007BEBF
		internal static string Xp_BadQueryObject
		{
			get
			{
				return System.SR.GetResourceString("Xp_BadQueryObject", null);
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x060005D7 RID: 1495 RVA: 0x0007D2CC File Offset: 0x0007BECC
		internal static string Xp_UndefinedXsltContext
		{
			get
			{
				return System.SR.GetResourceString("Xp_UndefinedXsltContext", null);
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x060005D8 RID: 1496 RVA: 0x0007D2D9 File Offset: 0x0007BED9
		internal static string Xp_NoContext
		{
			get
			{
				return System.SR.GetResourceString("Xp_NoContext", null);
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x060005D9 RID: 1497 RVA: 0x0007D2E6 File Offset: 0x0007BEE6
		internal static string Xp_UndefVar
		{
			get
			{
				return System.SR.GetResourceString("Xp_UndefVar", null);
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x060005DA RID: 1498 RVA: 0x0007D2F3 File Offset: 0x0007BEF3
		internal static string Xp_UndefFunc
		{
			get
			{
				return System.SR.GetResourceString("Xp_UndefFunc", null);
			}
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x060005DB RID: 1499 RVA: 0x0007D300 File Offset: 0x0007BF00
		internal static string Xp_FunctionFailed
		{
			get
			{
				return System.SR.GetResourceString("Xp_FunctionFailed", null);
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x0007D30D File Offset: 0x0007BF0D
		internal static string Xp_CurrentNotAllowed
		{
			get
			{
				return System.SR.GetResourceString("Xp_CurrentNotAllowed", null);
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x060005DD RID: 1501 RVA: 0x0007D31A File Offset: 0x0007BF1A
		internal static string Xp_QueryTooComplex
		{
			get
			{
				return System.SR.GetResourceString("Xp_QueryTooComplex", null);
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x060005DE RID: 1502 RVA: 0x0007D327 File Offset: 0x0007BF27
		internal static string Xdom_DualDocumentTypeNode
		{
			get
			{
				return System.SR.GetResourceString("Xdom_DualDocumentTypeNode", null);
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x060005DF RID: 1503 RVA: 0x0007D334 File Offset: 0x0007BF34
		internal static string Xdom_DualDocumentElementNode
		{
			get
			{
				return System.SR.GetResourceString("Xdom_DualDocumentElementNode", null);
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x060005E0 RID: 1504 RVA: 0x0007D341 File Offset: 0x0007BF41
		internal static string Xdom_DualDeclarationNode
		{
			get
			{
				return System.SR.GetResourceString("Xdom_DualDeclarationNode", null);
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x060005E1 RID: 1505 RVA: 0x0007D34E File Offset: 0x0007BF4E
		internal static string Xdom_Import
		{
			get
			{
				return System.SR.GetResourceString("Xdom_Import", null);
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x060005E2 RID: 1506 RVA: 0x0007D35B File Offset: 0x0007BF5B
		internal static string Xdom_Import_NullNode
		{
			get
			{
				return System.SR.GetResourceString("Xdom_Import_NullNode", null);
			}
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x060005E3 RID: 1507 RVA: 0x0007D368 File Offset: 0x0007BF68
		internal static string Xdom_NoRootEle
		{
			get
			{
				return System.SR.GetResourceString("Xdom_NoRootEle", null);
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x060005E4 RID: 1508 RVA: 0x0007D375 File Offset: 0x0007BF75
		internal static string Xdom_Attr_Name
		{
			get
			{
				return System.SR.GetResourceString("Xdom_Attr_Name", null);
			}
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x060005E5 RID: 1509 RVA: 0x0007D382 File Offset: 0x0007BF82
		internal static string Xdom_AttrCol_Object
		{
			get
			{
				return System.SR.GetResourceString("Xdom_AttrCol_Object", null);
			}
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x0007D38F File Offset: 0x0007BF8F
		internal static string Xdom_AttrCol_Insert
		{
			get
			{
				return System.SR.GetResourceString("Xdom_AttrCol_Insert", null);
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x060005E7 RID: 1511 RVA: 0x0007D39C File Offset: 0x0007BF9C
		internal static string Xdom_NamedNode_Context
		{
			get
			{
				return System.SR.GetResourceString("Xdom_NamedNode_Context", null);
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x0007D3A9 File Offset: 0x0007BFA9
		internal static string Xdom_Version
		{
			get
			{
				return System.SR.GetResourceString("Xdom_Version", null);
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x060005E9 RID: 1513 RVA: 0x0007D3B6 File Offset: 0x0007BFB6
		internal static string Xdom_standalone
		{
			get
			{
				return System.SR.GetResourceString("Xdom_standalone", null);
			}
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x060005EA RID: 1514 RVA: 0x0007D3C3 File Offset: 0x0007BFC3
		internal static string Xdom_Ent_Innertext
		{
			get
			{
				return System.SR.GetResourceString("Xdom_Ent_Innertext", null);
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x060005EB RID: 1515 RVA: 0x0007D3D0 File Offset: 0x0007BFD0
		internal static string Xdom_EntRef_SetVal
		{
			get
			{
				return System.SR.GetResourceString("Xdom_EntRef_SetVal", null);
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x060005EC RID: 1516 RVA: 0x0007D3DD File Offset: 0x0007BFDD
		internal static string Xdom_WS_Char
		{
			get
			{
				return System.SR.GetResourceString("Xdom_WS_Char", null);
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x0007D3EA File Offset: 0x0007BFEA
		internal static string Xdom_Node_SetVal
		{
			get
			{
				return System.SR.GetResourceString("Xdom_Node_SetVal", null);
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x0007D3F7 File Offset: 0x0007BFF7
		internal static string Xdom_Empty_LocalName
		{
			get
			{
				return System.SR.GetResourceString("Xdom_Empty_LocalName", null);
			}
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x060005EF RID: 1519 RVA: 0x0007D404 File Offset: 0x0007C004
		internal static string Xdom_Set_InnerXml
		{
			get
			{
				return System.SR.GetResourceString("Xdom_Set_InnerXml", null);
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x060005F0 RID: 1520 RVA: 0x0007D411 File Offset: 0x0007C011
		internal static string Xdom_Attr_InUse
		{
			get
			{
				return System.SR.GetResourceString("Xdom_Attr_InUse", null);
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x060005F1 RID: 1521 RVA: 0x0007D41E File Offset: 0x0007C01E
		internal static string Xdom_Enum_ElementList
		{
			get
			{
				return System.SR.GetResourceString("Xdom_Enum_ElementList", null);
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x060005F2 RID: 1522 RVA: 0x0007D42B File Offset: 0x0007C02B
		internal static string Xdom_Invalid_NT_String
		{
			get
			{
				return System.SR.GetResourceString("Xdom_Invalid_NT_String", null);
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x060005F3 RID: 1523 RVA: 0x0007D438 File Offset: 0x0007C038
		internal static string Xdom_InvalidCharacter_EntityReference
		{
			get
			{
				return System.SR.GetResourceString("Xdom_InvalidCharacter_EntityReference", null);
			}
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x060005F4 RID: 1524 RVA: 0x0007D445 File Offset: 0x0007C045
		internal static string Xdom_IndexOutOfRange
		{
			get
			{
				return System.SR.GetResourceString("Xdom_IndexOutOfRange", null);
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x060005F5 RID: 1525 RVA: 0x0007D452 File Offset: 0x0007C052
		internal static string Xdom_Document_Innertext
		{
			get
			{
				return System.SR.GetResourceString("Xdom_Document_Innertext", null);
			}
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x0007D45F File Offset: 0x0007C05F
		internal static string Xpn_BadPosition
		{
			get
			{
				return System.SR.GetResourceString("Xpn_BadPosition", null);
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x060005F7 RID: 1527 RVA: 0x0007D46C File Offset: 0x0007C06C
		internal static string Xpn_MissingParent
		{
			get
			{
				return System.SR.GetResourceString("Xpn_MissingParent", null);
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x0007D479 File Offset: 0x0007C079
		internal static string Xpn_NoContent
		{
			get
			{
				return System.SR.GetResourceString("Xpn_NoContent", null);
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x0007D486 File Offset: 0x0007C086
		internal static string Xdom_Load_NoDocument
		{
			get
			{
				return System.SR.GetResourceString("Xdom_Load_NoDocument", null);
			}
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x0007D493 File Offset: 0x0007C093
		internal static string Xdom_Load_NoReader
		{
			get
			{
				return System.SR.GetResourceString("Xdom_Load_NoReader", null);
			}
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x060005FB RID: 1531 RVA: 0x0007D4A0 File Offset: 0x0007C0A0
		internal static string Xdom_Node_Null_Doc
		{
			get
			{
				return System.SR.GetResourceString("Xdom_Node_Null_Doc", null);
			}
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x0007D4AD File Offset: 0x0007C0AD
		internal static string Xdom_Node_Insert_Child
		{
			get
			{
				return System.SR.GetResourceString("Xdom_Node_Insert_Child", null);
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x0007D4BA File Offset: 0x0007C0BA
		internal static string Xdom_Node_Insert_Contain
		{
			get
			{
				return System.SR.GetResourceString("Xdom_Node_Insert_Contain", null);
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x060005FE RID: 1534 RVA: 0x0007D4C7 File Offset: 0x0007C0C7
		internal static string Xdom_Node_Insert_Path
		{
			get
			{
				return System.SR.GetResourceString("Xdom_Node_Insert_Path", null);
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x060005FF RID: 1535 RVA: 0x0007D4D4 File Offset: 0x0007C0D4
		internal static string Xdom_Node_Insert_Context
		{
			get
			{
				return System.SR.GetResourceString("Xdom_Node_Insert_Context", null);
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06000600 RID: 1536 RVA: 0x0007D4E1 File Offset: 0x0007C0E1
		internal static string Xdom_Node_Insert_Location
		{
			get
			{
				return System.SR.GetResourceString("Xdom_Node_Insert_Location", null);
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x0007D4EE File Offset: 0x0007C0EE
		internal static string Xdom_Node_Insert_TypeConflict
		{
			get
			{
				return System.SR.GetResourceString("Xdom_Node_Insert_TypeConflict", null);
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000602 RID: 1538 RVA: 0x0007D4FB File Offset: 0x0007C0FB
		internal static string Xdom_Node_Remove_Contain
		{
			get
			{
				return System.SR.GetResourceString("Xdom_Node_Remove_Contain", null);
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06000603 RID: 1539 RVA: 0x0007D508 File Offset: 0x0007C108
		internal static string Xdom_Node_Remove_Child
		{
			get
			{
				return System.SR.GetResourceString("Xdom_Node_Remove_Child", null);
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000604 RID: 1540 RVA: 0x0007D515 File Offset: 0x0007C115
		internal static string Xdom_Node_Modify_ReadOnly
		{
			get
			{
				return System.SR.GetResourceString("Xdom_Node_Modify_ReadOnly", null);
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000605 RID: 1541 RVA: 0x0007D522 File Offset: 0x0007C122
		internal static string Xdom_TextNode_SplitText
		{
			get
			{
				return System.SR.GetResourceString("Xdom_TextNode_SplitText", null);
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000606 RID: 1542 RVA: 0x0007D52F File Offset: 0x0007C12F
		internal static string Xdom_Attr_Reserved_XmlNS
		{
			get
			{
				return System.SR.GetResourceString("Xdom_Attr_Reserved_XmlNS", null);
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06000607 RID: 1543 RVA: 0x0007D53C File Offset: 0x0007C13C
		internal static string Xdom_Node_Cloning
		{
			get
			{
				return System.SR.GetResourceString("Xdom_Node_Cloning", null);
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000608 RID: 1544 RVA: 0x0007D549 File Offset: 0x0007C149
		internal static string Xnr_ResolveEntity
		{
			get
			{
				return System.SR.GetResourceString("Xnr_ResolveEntity", null);
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000609 RID: 1545 RVA: 0x0007D556 File Offset: 0x0007C156
		internal static string XPathDocument_MissingSchemas
		{
			get
			{
				return System.SR.GetResourceString("XPathDocument_MissingSchemas", null);
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x0600060A RID: 1546 RVA: 0x0007D563 File Offset: 0x0007C163
		internal static string XPathDocument_NotEnoughSchemaInfo
		{
			get
			{
				return System.SR.GetResourceString("XPathDocument_NotEnoughSchemaInfo", null);
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x0007D570 File Offset: 0x0007C170
		internal static string XPathDocument_ValidateInvalidNodeType
		{
			get
			{
				return System.SR.GetResourceString("XPathDocument_ValidateInvalidNodeType", null);
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x0007D57D File Offset: 0x0007C17D
		internal static string XPathDocument_SchemaSetNotAllowed
		{
			get
			{
				return System.SR.GetResourceString("XPathDocument_SchemaSetNotAllowed", null);
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x0007D58A File Offset: 0x0007C18A
		internal static string XmlBin_MissingEndCDATA
		{
			get
			{
				return System.SR.GetResourceString("XmlBin_MissingEndCDATA", null);
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x0007D597 File Offset: 0x0007C197
		internal static string XmlBin_InvalidQNameID
		{
			get
			{
				return System.SR.GetResourceString("XmlBin_InvalidQNameID", null);
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x0007D5A4 File Offset: 0x0007C1A4
		internal static string XmlBinary_UnexpectedToken
		{
			get
			{
				return System.SR.GetResourceString("XmlBinary_UnexpectedToken", null);
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x0007D5B1 File Offset: 0x0007C1B1
		internal static string XmlBinary_InvalidSqlDecimal
		{
			get
			{
				return System.SR.GetResourceString("XmlBinary_InvalidSqlDecimal", null);
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x0007D5BE File Offset: 0x0007C1BE
		internal static string XmlBinary_InvalidSignature
		{
			get
			{
				return System.SR.GetResourceString("XmlBinary_InvalidSignature", null);
			}
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000612 RID: 1554 RVA: 0x0007D5CB File Offset: 0x0007C1CB
		internal static string XmlBinary_InvalidProtocolVersion
		{
			get
			{
				return System.SR.GetResourceString("XmlBinary_InvalidProtocolVersion", null);
			}
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x0007D5D8 File Offset: 0x0007C1D8
		internal static string XmlBinary_UnsupportedCodePage
		{
			get
			{
				return System.SR.GetResourceString("XmlBinary_UnsupportedCodePage", null);
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000614 RID: 1556 RVA: 0x0007D5E5 File Offset: 0x0007C1E5
		internal static string XmlBinary_InvalidStandalone
		{
			get
			{
				return System.SR.GetResourceString("XmlBinary_InvalidStandalone", null);
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x0007D5F2 File Offset: 0x0007C1F2
		internal static string XmlBinary_NoParserContext
		{
			get
			{
				return System.SR.GetResourceString("XmlBinary_NoParserContext", null);
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000616 RID: 1558 RVA: 0x0007D5FF File Offset: 0x0007C1FF
		internal static string XmlBinary_ListsOfValuesNotSupported
		{
			get
			{
				return System.SR.GetResourceString("XmlBinary_ListsOfValuesNotSupported", null);
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x0007D60C File Offset: 0x0007C20C
		internal static string XmlBinary_CastNotSupported
		{
			get
			{
				return System.SR.GetResourceString("XmlBinary_CastNotSupported", null);
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000618 RID: 1560 RVA: 0x0007D619 File Offset: 0x0007C219
		internal static string XmlBinary_NoRemapPrefix
		{
			get
			{
				return System.SR.GetResourceString("XmlBinary_NoRemapPrefix", null);
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x0007D626 File Offset: 0x0007C226
		internal static string XmlBinary_AttrWithNsNoPrefix
		{
			get
			{
				return System.SR.GetResourceString("XmlBinary_AttrWithNsNoPrefix", null);
			}
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x0600061A RID: 1562 RVA: 0x0007D633 File Offset: 0x0007C233
		internal static string XmlBinary_ValueTooBig
		{
			get
			{
				return System.SR.GetResourceString("XmlBinary_ValueTooBig", null);
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x0600061B RID: 1563 RVA: 0x0007D640 File Offset: 0x0007C240
		internal static string SqlTypes_ArithOverflow
		{
			get
			{
				return System.SR.GetResourceString("SqlTypes_ArithOverflow", null);
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x0600061C RID: 1564 RVA: 0x0007D64D File Offset: 0x0007C24D
		internal static string XmlMissingType
		{
			get
			{
				return System.SR.GetResourceString("XmlMissingType", null);
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x0600061D RID: 1565 RVA: 0x0007D65A File Offset: 0x0007C25A
		internal static string XmlSerializerUnsupportedType
		{
			get
			{
				return System.SR.GetResourceString("XmlSerializerUnsupportedType", null);
			}
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x0600061E RID: 1566 RVA: 0x0007D667 File Offset: 0x0007C267
		internal static string XmlSerializerUnsupportedMember
		{
			get
			{
				return System.SR.GetResourceString("XmlSerializerUnsupportedMember", null);
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x0600061F RID: 1567 RVA: 0x0007D674 File Offset: 0x0007C274
		internal static string XmlUnsupportedTypeKind
		{
			get
			{
				return System.SR.GetResourceString("XmlUnsupportedTypeKind", null);
			}
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000620 RID: 1568 RVA: 0x0007D681 File Offset: 0x0007C281
		internal static string XmlUnsupportedSoapTypeKind
		{
			get
			{
				return System.SR.GetResourceString("XmlUnsupportedSoapTypeKind", null);
			}
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000621 RID: 1569 RVA: 0x0007D68E File Offset: 0x0007C28E
		internal static string XmlUnsupportedIDictionary
		{
			get
			{
				return System.SR.GetResourceString("XmlUnsupportedIDictionary", null);
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000622 RID: 1570 RVA: 0x0007D69B File Offset: 0x0007C29B
		internal static string XmlUnsupportedIDictionaryDetails
		{
			get
			{
				return System.SR.GetResourceString("XmlUnsupportedIDictionaryDetails", null);
			}
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000623 RID: 1571 RVA: 0x0007D6A8 File Offset: 0x0007C2A8
		internal static string XmlDuplicateTypeName
		{
			get
			{
				return System.SR.GetResourceString("XmlDuplicateTypeName", null);
			}
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000624 RID: 1572 RVA: 0x0007D6B5 File Offset: 0x0007C2B5
		internal static string XmlSerializableNameMissing1
		{
			get
			{
				return System.SR.GetResourceString("XmlSerializableNameMissing1", null);
			}
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x0007D6C2 File Offset: 0x0007C2C2
		internal static string XmlConstructorInaccessible
		{
			get
			{
				return System.SR.GetResourceString("XmlConstructorInaccessible", null);
			}
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06000626 RID: 1574 RVA: 0x0007D6CF File Offset: 0x0007C2CF
		internal static string XmlTypeInaccessible
		{
			get
			{
				return System.SR.GetResourceString("XmlTypeInaccessible", null);
			}
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06000627 RID: 1575 RVA: 0x0007D6DC File Offset: 0x0007C2DC
		internal static string XmlTypeStatic
		{
			get
			{
				return System.SR.GetResourceString("XmlTypeStatic", null);
			}
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06000628 RID: 1576 RVA: 0x0007D6E9 File Offset: 0x0007C2E9
		internal static string XmlNoDefaultAccessors
		{
			get
			{
				return System.SR.GetResourceString("XmlNoDefaultAccessors", null);
			}
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06000629 RID: 1577 RVA: 0x0007D6F6 File Offset: 0x0007C2F6
		internal static string XmlNoAddMethod
		{
			get
			{
				return System.SR.GetResourceString("XmlNoAddMethod", null);
			}
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x0600062A RID: 1578 RVA: 0x0007D703 File Offset: 0x0007C303
		internal static string XmlReadOnlyPropertyError
		{
			get
			{
				return System.SR.GetResourceString("XmlReadOnlyPropertyError", null);
			}
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x0600062B RID: 1579 RVA: 0x0007D710 File Offset: 0x0007C310
		internal static string XmlAttributeSetAgain
		{
			get
			{
				return System.SR.GetResourceString("XmlAttributeSetAgain", null);
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x0600062C RID: 1580 RVA: 0x0007D71D File Offset: 0x0007C31D
		internal static string XmlIllegalWildcard
		{
			get
			{
				return System.SR.GetResourceString("XmlIllegalWildcard", null);
			}
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x0007D72A File Offset: 0x0007C32A
		internal static string XmlIllegalArrayElement
		{
			get
			{
				return System.SR.GetResourceString("XmlIllegalArrayElement", null);
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x0600062E RID: 1582 RVA: 0x0007D737 File Offset: 0x0007C337
		internal static string XmlIllegalForm
		{
			get
			{
				return System.SR.GetResourceString("XmlIllegalForm", null);
			}
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x0007D744 File Offset: 0x0007C344
		internal static string XmlBareTextMember
		{
			get
			{
				return System.SR.GetResourceString("XmlBareTextMember", null);
			}
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06000630 RID: 1584 RVA: 0x0007D751 File Offset: 0x0007C351
		internal static string XmlBareAttributeMember
		{
			get
			{
				return System.SR.GetResourceString("XmlBareAttributeMember", null);
			}
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x0007D75E File Offset: 0x0007C35E
		internal static string XmlReflectionError
		{
			get
			{
				return System.SR.GetResourceString("XmlReflectionError", null);
			}
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06000632 RID: 1586 RVA: 0x0007D76B File Offset: 0x0007C36B
		internal static string XmlTypeReflectionError
		{
			get
			{
				return System.SR.GetResourceString("XmlTypeReflectionError", null);
			}
		}

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x0007D778 File Offset: 0x0007C378
		internal static string XmlPropertyReflectionError
		{
			get
			{
				return System.SR.GetResourceString("XmlPropertyReflectionError", null);
			}
		}

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x0007D785 File Offset: 0x0007C385
		internal static string XmlFieldReflectionError
		{
			get
			{
				return System.SR.GetResourceString("XmlFieldReflectionError", null);
			}
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x0007D792 File Offset: 0x0007C392
		internal static string XmlInvalidDataTypeUsage
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidDataTypeUsage", null);
			}
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06000636 RID: 1590 RVA: 0x0007D79F File Offset: 0x0007C39F
		internal static string XmlInvalidXsdDataType
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidXsdDataType", null);
			}
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x0007D7AC File Offset: 0x0007C3AC
		internal static string XmlDataTypeMismatch
		{
			get
			{
				return System.SR.GetResourceString("XmlDataTypeMismatch", null);
			}
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06000638 RID: 1592 RVA: 0x0007D7B9 File Offset: 0x0007C3B9
		internal static string XmlIllegalTypeContext
		{
			get
			{
				return System.SR.GetResourceString("XmlIllegalTypeContext", null);
			}
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x0007D7C6 File Offset: 0x0007C3C6
		internal static string XmlUdeclaredXsdType
		{
			get
			{
				return System.SR.GetResourceString("XmlUdeclaredXsdType", null);
			}
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x0600063A RID: 1594 RVA: 0x0007D7D3 File Offset: 0x0007C3D3
		internal static string XmlInvalidConstantAttribute
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidConstantAttribute", null);
			}
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x0007D7E0 File Offset: 0x0007C3E0
		internal static string XmlIllegalAttributesArrayAttribute
		{
			get
			{
				return System.SR.GetResourceString("XmlIllegalAttributesArrayAttribute", null);
			}
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x0600063C RID: 1596 RVA: 0x0007D7ED File Offset: 0x0007C3ED
		internal static string XmlIllegalElementsArrayAttribute
		{
			get
			{
				return System.SR.GetResourceString("XmlIllegalElementsArrayAttribute", null);
			}
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x0007D7FA File Offset: 0x0007C3FA
		internal static string XmlIllegalArrayArrayAttribute
		{
			get
			{
				return System.SR.GetResourceString("XmlIllegalArrayArrayAttribute", null);
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x0600063E RID: 1598 RVA: 0x0007D807 File Offset: 0x0007C407
		internal static string XmlIllegalAttribute
		{
			get
			{
				return System.SR.GetResourceString("XmlIllegalAttribute", null);
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x0007D814 File Offset: 0x0007C414
		internal static string XmlIllegalType
		{
			get
			{
				return System.SR.GetResourceString("XmlIllegalType", null);
			}
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06000640 RID: 1600 RVA: 0x0007D821 File Offset: 0x0007C421
		internal static string XmlIllegalAttrOrText
		{
			get
			{
				return System.SR.GetResourceString("XmlIllegalAttrOrText", null);
			}
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06000641 RID: 1601 RVA: 0x0007D82E File Offset: 0x0007C42E
		internal static string XmlIllegalSoapAttribute
		{
			get
			{
				return System.SR.GetResourceString("XmlIllegalSoapAttribute", null);
			}
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06000642 RID: 1602 RVA: 0x0007D83B File Offset: 0x0007C43B
		internal static string XmlIllegalAttrOrTextInterface
		{
			get
			{
				return System.SR.GetResourceString("XmlIllegalAttrOrTextInterface", null);
			}
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x0007D848 File Offset: 0x0007C448
		internal static string XmlIllegalAttributeFlagsArray
		{
			get
			{
				return System.SR.GetResourceString("XmlIllegalAttributeFlagsArray", null);
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06000644 RID: 1604 RVA: 0x0007D855 File Offset: 0x0007C455
		internal static string XmlIllegalAnyElement
		{
			get
			{
				return System.SR.GetResourceString("XmlIllegalAnyElement", null);
			}
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000645 RID: 1605 RVA: 0x0007D862 File Offset: 0x0007C462
		internal static string XmlInvalidIsNullable
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidIsNullable", null);
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000646 RID: 1606 RVA: 0x0007D86F File Offset: 0x0007C46F
		internal static string XmlInvalidNotNullable
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidNotNullable", null);
			}
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x0007D87C File Offset: 0x0007C47C
		internal static string XmlInvalidFormUnqualified
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidFormUnqualified", null);
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000648 RID: 1608 RVA: 0x0007D889 File Offset: 0x0007C489
		internal static string XmlDuplicateNamespace
		{
			get
			{
				return System.SR.GetResourceString("XmlDuplicateNamespace", null);
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000649 RID: 1609 RVA: 0x0007D896 File Offset: 0x0007C496
		internal static string XmlElementHasNoName
		{
			get
			{
				return System.SR.GetResourceString("XmlElementHasNoName", null);
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x0600064A RID: 1610 RVA: 0x0007D8A3 File Offset: 0x0007C4A3
		internal static string XmlAttributeHasNoName
		{
			get
			{
				return System.SR.GetResourceString("XmlAttributeHasNoName", null);
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x0600064B RID: 1611 RVA: 0x0007D8B0 File Offset: 0x0007C4B0
		internal static string XmlElementImportedTwice
		{
			get
			{
				return System.SR.GetResourceString("XmlElementImportedTwice", null);
			}
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x0600064C RID: 1612 RVA: 0x0007D8BD File Offset: 0x0007C4BD
		internal static string XmlHiddenMember
		{
			get
			{
				return System.SR.GetResourceString("XmlHiddenMember", null);
			}
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x0600064D RID: 1613 RVA: 0x0007D8CA File Offset: 0x0007C4CA
		internal static string XmlInvalidXmlOverride
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidXmlOverride", null);
			}
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x0600064E RID: 1614 RVA: 0x0007D8D7 File Offset: 0x0007C4D7
		internal static string XmlMembersDeriveError
		{
			get
			{
				return System.SR.GetResourceString("XmlMembersDeriveError", null);
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x0600064F RID: 1615 RVA: 0x0007D8E4 File Offset: 0x0007C4E4
		internal static string XmlTypeUsedTwice
		{
			get
			{
				return System.SR.GetResourceString("XmlTypeUsedTwice", null);
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06000650 RID: 1616 RVA: 0x0007D8F1 File Offset: 0x0007C4F1
		internal static string XmlMissingGroup
		{
			get
			{
				return System.SR.GetResourceString("XmlMissingGroup", null);
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06000651 RID: 1617 RVA: 0x0007D8FE File Offset: 0x0007C4FE
		internal static string XmlMissingAttributeGroup
		{
			get
			{
				return System.SR.GetResourceString("XmlMissingAttributeGroup", null);
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000652 RID: 1618 RVA: 0x0007D90B File Offset: 0x0007C50B
		internal static string XmlMissingDataType
		{
			get
			{
				return System.SR.GetResourceString("XmlMissingDataType", null);
			}
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000653 RID: 1619 RVA: 0x0007D918 File Offset: 0x0007C518
		internal static string XmlInvalidEncoding
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidEncoding", null);
			}
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06000654 RID: 1620 RVA: 0x0007D925 File Offset: 0x0007C525
		internal static string XmlMissingElement
		{
			get
			{
				return System.SR.GetResourceString("XmlMissingElement", null);
			}
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06000655 RID: 1621 RVA: 0x0007D932 File Offset: 0x0007C532
		internal static string XmlMissingAttribute
		{
			get
			{
				return System.SR.GetResourceString("XmlMissingAttribute", null);
			}
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000656 RID: 1622 RVA: 0x0007D93F File Offset: 0x0007C53F
		internal static string XmlMissingMethodEnum
		{
			get
			{
				return System.SR.GetResourceString("XmlMissingMethodEnum", null);
			}
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x0007D94C File Offset: 0x0007C54C
		internal static string XmlNoAttributeHere
		{
			get
			{
				return System.SR.GetResourceString("XmlNoAttributeHere", null);
			}
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000658 RID: 1624 RVA: 0x0007D959 File Offset: 0x0007C559
		internal static string XmlNeedAttributeHere
		{
			get
			{
				return System.SR.GetResourceString("XmlNeedAttributeHere", null);
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x0007D966 File Offset: 0x0007C566
		internal static string XmlElementNameMismatch
		{
			get
			{
				return System.SR.GetResourceString("XmlElementNameMismatch", null);
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x0600065A RID: 1626 RVA: 0x0007D973 File Offset: 0x0007C573
		internal static string XmlUnsupportedDefaultType
		{
			get
			{
				return System.SR.GetResourceString("XmlUnsupportedDefaultType", null);
			}
		}

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x0600065B RID: 1627 RVA: 0x0007D980 File Offset: 0x0007C580
		internal static string XmlUnsupportedDefaultValue
		{
			get
			{
				return System.SR.GetResourceString("XmlUnsupportedDefaultValue", null);
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x0600065C RID: 1628 RVA: 0x0007D98D File Offset: 0x0007C58D
		internal static string XmlInvalidDefaultValue
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidDefaultValue", null);
			}
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x0007D99A File Offset: 0x0007C59A
		internal static string XmlInvalidDefaultEnumValue
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidDefaultEnumValue", null);
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x0600065E RID: 1630 RVA: 0x0007D9A7 File Offset: 0x0007C5A7
		internal static string XmlUnknownNode
		{
			get
			{
				return System.SR.GetResourceString("XmlUnknownNode", null);
			}
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x0600065F RID: 1631 RVA: 0x0007D9B4 File Offset: 0x0007C5B4
		internal static string XmlUnknownConstant
		{
			get
			{
				return System.SR.GetResourceString("XmlUnknownConstant", null);
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06000660 RID: 1632 RVA: 0x0007D9C1 File Offset: 0x0007C5C1
		internal static string XmlSerializeError
		{
			get
			{
				return System.SR.GetResourceString("XmlSerializeError", null);
			}
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06000661 RID: 1633 RVA: 0x0007D9CE File Offset: 0x0007C5CE
		internal static string XmlSerializeErrorDetails
		{
			get
			{
				return System.SR.GetResourceString("XmlSerializeErrorDetails", null);
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x0007D9DB File Offset: 0x0007C5DB
		internal static string XmlSchemaDuplicateNamespace
		{
			get
			{
				return System.SR.GetResourceString("XmlSchemaDuplicateNamespace", null);
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06000663 RID: 1635 RVA: 0x0007D9E8 File Offset: 0x0007C5E8
		internal static string XmlSchemaCompiled
		{
			get
			{
				return System.SR.GetResourceString("XmlSchemaCompiled", null);
			}
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x0007D9F5 File Offset: 0x0007C5F5
		internal static string XmlInvalidArrayDimentions
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidArrayDimentions", null);
			}
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06000665 RID: 1637 RVA: 0x0007DA02 File Offset: 0x0007C602
		internal static string XmlInvalidArrayTypeName
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidArrayTypeName", null);
			}
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x0007DA0F File Offset: 0x0007C60F
		internal static string XmlInvalidArrayTypeNamespace
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidArrayTypeNamespace", null);
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x0007DA1C File Offset: 0x0007C61C
		internal static string XmlMissingArrayType
		{
			get
			{
				return System.SR.GetResourceString("XmlMissingArrayType", null);
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06000668 RID: 1640 RVA: 0x0007DA29 File Offset: 0x0007C629
		internal static string XmlEmptyArrayType
		{
			get
			{
				return System.SR.GetResourceString("XmlEmptyArrayType", null);
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06000669 RID: 1641 RVA: 0x0007DA36 File Offset: 0x0007C636
		internal static string XmlInvalidArraySyntax
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidArraySyntax", null);
			}
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x0600066A RID: 1642 RVA: 0x0007DA43 File Offset: 0x0007C643
		internal static string XmlInvalidArrayTypeSyntax
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidArrayTypeSyntax", null);
			}
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x0007DA50 File Offset: 0x0007C650
		internal static string XmlMismatchedArrayBrackets
		{
			get
			{
				return System.SR.GetResourceString("XmlMismatchedArrayBrackets", null);
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x0600066C RID: 1644 RVA: 0x0007DA5D File Offset: 0x0007C65D
		internal static string XmlInvalidArrayLength
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidArrayLength", null);
			}
		}

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x0600066D RID: 1645 RVA: 0x0007DA6A File Offset: 0x0007C66A
		internal static string XmlMissingHref
		{
			get
			{
				return System.SR.GetResourceString("XmlMissingHref", null);
			}
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x0600066E RID: 1646 RVA: 0x0007DA77 File Offset: 0x0007C677
		internal static string XmlInvalidHref
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidHref", null);
			}
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x0600066F RID: 1647 RVA: 0x0007DA84 File Offset: 0x0007C684
		internal static string XmlUnknownType
		{
			get
			{
				return System.SR.GetResourceString("XmlUnknownType", null);
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000670 RID: 1648 RVA: 0x0007DA91 File Offset: 0x0007C691
		internal static string XmlAbstractType
		{
			get
			{
				return System.SR.GetResourceString("XmlAbstractType", null);
			}
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06000671 RID: 1649 RVA: 0x0007DA9E File Offset: 0x0007C69E
		internal static string XmlMappingsScopeMismatch
		{
			get
			{
				return System.SR.GetResourceString("XmlMappingsScopeMismatch", null);
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06000672 RID: 1650 RVA: 0x0007DAAB File Offset: 0x0007C6AB
		internal static string XmlMethodTypeNameConflict
		{
			get
			{
				return System.SR.GetResourceString("XmlMethodTypeNameConflict", null);
			}
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000673 RID: 1651 RVA: 0x0007DAB8 File Offset: 0x0007C6B8
		internal static string XmlCannotReconcileAccessor
		{
			get
			{
				return System.SR.GetResourceString("XmlCannotReconcileAccessor", null);
			}
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000674 RID: 1652 RVA: 0x0007DAC5 File Offset: 0x0007C6C5
		internal static string XmlCannotReconcileAttributeAccessor
		{
			get
			{
				return System.SR.GetResourceString("XmlCannotReconcileAttributeAccessor", null);
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000675 RID: 1653 RVA: 0x0007DAD2 File Offset: 0x0007C6D2
		internal static string XmlCannotReconcileAccessorDefault
		{
			get
			{
				return System.SR.GetResourceString("XmlCannotReconcileAccessorDefault", null);
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000676 RID: 1654 RVA: 0x0007DADF File Offset: 0x0007C6DF
		internal static string XmlInvalidTypeAttributes
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidTypeAttributes", null);
			}
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06000677 RID: 1655 RVA: 0x0007DAEC File Offset: 0x0007C6EC
		internal static string XmlInvalidAttributeUse
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidAttributeUse", null);
			}
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06000678 RID: 1656 RVA: 0x0007DAF9 File Offset: 0x0007C6F9
		internal static string XmlTypesDuplicate
		{
			get
			{
				return System.SR.GetResourceString("XmlTypesDuplicate", null);
			}
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06000679 RID: 1657 RVA: 0x0007DB06 File Offset: 0x0007C706
		internal static string XmlInvalidSoapArray
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidSoapArray", null);
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x0600067A RID: 1658 RVA: 0x0007DB13 File Offset: 0x0007C713
		internal static string XmlCannotIncludeInSchema
		{
			get
			{
				return System.SR.GetResourceString("XmlCannotIncludeInSchema", null);
			}
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x0600067B RID: 1659 RVA: 0x0007DB20 File Offset: 0x0007C720
		internal static string XmlInvalidSerializable
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidSerializable", null);
			}
		}

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x0600067C RID: 1660 RVA: 0x0007DB2D File Offset: 0x0007C72D
		internal static string XmlInvalidUseOfType
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidUseOfType", null);
			}
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x0007DB3A File Offset: 0x0007C73A
		internal static string XmlUnxpectedType
		{
			get
			{
				return System.SR.GetResourceString("XmlUnxpectedType", null);
			}
		}

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x0600067E RID: 1662 RVA: 0x0007DB47 File Offset: 0x0007C747
		internal static string XmlUnknownAnyElement
		{
			get
			{
				return System.SR.GetResourceString("XmlUnknownAnyElement", null);
			}
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x0007DB54 File Offset: 0x0007C754
		internal static string XmlMultipleAttributeOverrides
		{
			get
			{
				return System.SR.GetResourceString("XmlMultipleAttributeOverrides", null);
			}
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x0007DB61 File Offset: 0x0007C761
		internal static string XmlInvalidEnumAttribute
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidEnumAttribute", null);
			}
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06000681 RID: 1665 RVA: 0x0007DB6E File Offset: 0x0007C76E
		internal static string XmlInvalidReturnPosition
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidReturnPosition", null);
			}
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06000682 RID: 1666 RVA: 0x0007DB7B File Offset: 0x0007C77B
		internal static string XmlInvalidElementAttribute
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidElementAttribute", null);
			}
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06000683 RID: 1667 RVA: 0x0007DB88 File Offset: 0x0007C788
		internal static string XmlInvalidVoid
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidVoid", null);
			}
		}

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06000684 RID: 1668 RVA: 0x0007DB95 File Offset: 0x0007C795
		internal static string XmlInvalidContent
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidContent", null);
			}
		}

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x0007DBA2 File Offset: 0x0007C7A2
		internal static string XmlInvalidAttributeType
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidAttributeType", null);
			}
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x0007DBAF File Offset: 0x0007C7AF
		internal static string XmlInvalidBaseType
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidBaseType", null);
			}
		}

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06000687 RID: 1671 RVA: 0x0007DBBC File Offset: 0x0007C7BC
		internal static string XmlInvalidIdentifier
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidIdentifier", null);
			}
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x0007DBC9 File Offset: 0x0007C7C9
		internal static string XmlGenError
		{
			get
			{
				return System.SR.GetResourceString("XmlGenError", null);
			}
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06000689 RID: 1673 RVA: 0x0007DBD6 File Offset: 0x0007C7D6
		internal static string XmlInvalidXmlns
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidXmlns", null);
			}
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x0600068A RID: 1674 RVA: 0x0007DBE3 File Offset: 0x0007C7E3
		internal static string XmlCircularReference
		{
			get
			{
				return System.SR.GetResourceString("XmlCircularReference", null);
			}
		}

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x0600068B RID: 1675 RVA: 0x0007DBF0 File Offset: 0x0007C7F0
		internal static string XmlCircularReference2
		{
			get
			{
				return System.SR.GetResourceString("XmlCircularReference2", null);
			}
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x0600068C RID: 1676 RVA: 0x0007DBFD File Offset: 0x0007C7FD
		internal static string XmlAnonymousBaseType
		{
			get
			{
				return System.SR.GetResourceString("XmlAnonymousBaseType", null);
			}
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x0600068D RID: 1677 RVA: 0x0007DC0A File Offset: 0x0007C80A
		internal static string XmlMissingSchema
		{
			get
			{
				return System.SR.GetResourceString("XmlMissingSchema", null);
			}
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x0600068E RID: 1678 RVA: 0x0007DC17 File Offset: 0x0007C817
		internal static string XmlNoSerializableMembers
		{
			get
			{
				return System.SR.GetResourceString("XmlNoSerializableMembers", null);
			}
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x0600068F RID: 1679 RVA: 0x0007DC24 File Offset: 0x0007C824
		internal static string XmlIllegalOverride
		{
			get
			{
				return System.SR.GetResourceString("XmlIllegalOverride", null);
			}
		}

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06000690 RID: 1680 RVA: 0x0007DC31 File Offset: 0x0007C831
		internal static string XmlReadOnlyCollection
		{
			get
			{
				return System.SR.GetResourceString("XmlReadOnlyCollection", null);
			}
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06000691 RID: 1681 RVA: 0x0007DC3E File Offset: 0x0007C83E
		internal static string XmlRpcNestedValueType
		{
			get
			{
				return System.SR.GetResourceString("XmlRpcNestedValueType", null);
			}
		}

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06000692 RID: 1682 RVA: 0x0007DC4B File Offset: 0x0007C84B
		internal static string XmlRpcRefsInValueType
		{
			get
			{
				return System.SR.GetResourceString("XmlRpcRefsInValueType", null);
			}
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06000693 RID: 1683 RVA: 0x0007DC58 File Offset: 0x0007C858
		internal static string XmlRpcArrayOfValueTypes
		{
			get
			{
				return System.SR.GetResourceString("XmlRpcArrayOfValueTypes", null);
			}
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06000694 RID: 1684 RVA: 0x0007DC65 File Offset: 0x0007C865
		internal static string XmlDuplicateElementName
		{
			get
			{
				return System.SR.GetResourceString("XmlDuplicateElementName", null);
			}
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06000695 RID: 1685 RVA: 0x0007DC72 File Offset: 0x0007C872
		internal static string XmlDuplicateAttributeName
		{
			get
			{
				return System.SR.GetResourceString("XmlDuplicateAttributeName", null);
			}
		}

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x06000696 RID: 1686 RVA: 0x0007DC7F File Offset: 0x0007C87F
		internal static string XmlBadBaseElement
		{
			get
			{
				return System.SR.GetResourceString("XmlBadBaseElement", null);
			}
		}

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06000697 RID: 1687 RVA: 0x0007DC8C File Offset: 0x0007C88C
		internal static string XmlBadBaseType
		{
			get
			{
				return System.SR.GetResourceString("XmlBadBaseType", null);
			}
		}

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06000698 RID: 1688 RVA: 0x0007DC99 File Offset: 0x0007C899
		internal static string XmlUndefinedAlias
		{
			get
			{
				return System.SR.GetResourceString("XmlUndefinedAlias", null);
			}
		}

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06000699 RID: 1689 RVA: 0x0007DCA6 File Offset: 0x0007C8A6
		internal static string XmlChoiceIdentifierType
		{
			get
			{
				return System.SR.GetResourceString("XmlChoiceIdentifierType", null);
			}
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x0600069A RID: 1690 RVA: 0x0007DCB3 File Offset: 0x0007C8B3
		internal static string XmlChoiceIdentifierArrayType
		{
			get
			{
				return System.SR.GetResourceString("XmlChoiceIdentifierArrayType", null);
			}
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x0600069B RID: 1691 RVA: 0x0007DCC0 File Offset: 0x0007C8C0
		internal static string XmlChoiceIdentifierTypeEnum
		{
			get
			{
				return System.SR.GetResourceString("XmlChoiceIdentifierTypeEnum", null);
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x0600069C RID: 1692 RVA: 0x0007DCCD File Offset: 0x0007C8CD
		internal static string XmlChoiceIdentiferMemberMissing
		{
			get
			{
				return System.SR.GetResourceString("XmlChoiceIdentiferMemberMissing", null);
			}
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x0600069D RID: 1693 RVA: 0x0007DCDA File Offset: 0x0007C8DA
		internal static string XmlChoiceIdentiferAmbiguous
		{
			get
			{
				return System.SR.GetResourceString("XmlChoiceIdentiferAmbiguous", null);
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x0600069E RID: 1694 RVA: 0x0007DCE7 File Offset: 0x0007C8E7
		internal static string XmlChoiceIdentiferMissing
		{
			get
			{
				return System.SR.GetResourceString("XmlChoiceIdentiferMissing", null);
			}
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x0600069F RID: 1695 RVA: 0x0007DCF4 File Offset: 0x0007C8F4
		internal static string XmlChoiceMissingValue
		{
			get
			{
				return System.SR.GetResourceString("XmlChoiceMissingValue", null);
			}
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x060006A0 RID: 1696 RVA: 0x0007DD01 File Offset: 0x0007C901
		internal static string XmlChoiceMissingAnyValue
		{
			get
			{
				return System.SR.GetResourceString("XmlChoiceMissingAnyValue", null);
			}
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x060006A1 RID: 1697 RVA: 0x0007DD0E File Offset: 0x0007C90E
		internal static string XmlChoiceMismatchChoiceException
		{
			get
			{
				return System.SR.GetResourceString("XmlChoiceMismatchChoiceException", null);
			}
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x060006A2 RID: 1698 RVA: 0x0007DD1B File Offset: 0x0007C91B
		internal static string XmlArrayItemAmbiguousTypes
		{
			get
			{
				return System.SR.GetResourceString("XmlArrayItemAmbiguousTypes", null);
			}
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x060006A3 RID: 1699 RVA: 0x0007DD28 File Offset: 0x0007C928
		internal static string XmlUnsupportedInterface
		{
			get
			{
				return System.SR.GetResourceString("XmlUnsupportedInterface", null);
			}
		}

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x060006A4 RID: 1700 RVA: 0x0007DD35 File Offset: 0x0007C935
		internal static string XmlUnsupportedInterfaceDetails
		{
			get
			{
				return System.SR.GetResourceString("XmlUnsupportedInterfaceDetails", null);
			}
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x060006A5 RID: 1701 RVA: 0x0007DD42 File Offset: 0x0007C942
		internal static string XmlUnsupportedRank
		{
			get
			{
				return System.SR.GetResourceString("XmlUnsupportedRank", null);
			}
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x060006A6 RID: 1702 RVA: 0x0007DD4F File Offset: 0x0007C94F
		internal static string XmlUnsupportedInheritance
		{
			get
			{
				return System.SR.GetResourceString("XmlUnsupportedInheritance", null);
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x060006A7 RID: 1703 RVA: 0x0007DD5C File Offset: 0x0007C95C
		internal static string XmlIllegalMultipleText
		{
			get
			{
				return System.SR.GetResourceString("XmlIllegalMultipleText", null);
			}
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x060006A8 RID: 1704 RVA: 0x0007DD69 File Offset: 0x0007C969
		internal static string XmlIllegalMultipleTextMembers
		{
			get
			{
				return System.SR.GetResourceString("XmlIllegalMultipleTextMembers", null);
			}
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x060006A9 RID: 1705 RVA: 0x0007DD76 File Offset: 0x0007C976
		internal static string XmlIllegalArrayTextAttribute
		{
			get
			{
				return System.SR.GetResourceString("XmlIllegalArrayTextAttribute", null);
			}
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x060006AA RID: 1706 RVA: 0x0007DD83 File Offset: 0x0007C983
		internal static string XmlIllegalTypedTextAttribute
		{
			get
			{
				return System.SR.GetResourceString("XmlIllegalTypedTextAttribute", null);
			}
		}

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x060006AB RID: 1707 RVA: 0x0007DD90 File Offset: 0x0007C990
		internal static string XmlIllegalSimpleContentExtension
		{
			get
			{
				return System.SR.GetResourceString("XmlIllegalSimpleContentExtension", null);
			}
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x060006AC RID: 1708 RVA: 0x0007DD9D File Offset: 0x0007C99D
		internal static string XmlInvalidCast
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidCast", null);
			}
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x060006AD RID: 1709 RVA: 0x0007DDAA File Offset: 0x0007C9AA
		internal static string XmlInvalidCastWithId
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidCastWithId", null);
			}
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x060006AE RID: 1710 RVA: 0x0007DDB7 File Offset: 0x0007C9B7
		internal static string XmlInvalidArrayRef
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidArrayRef", null);
			}
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x060006AF RID: 1711 RVA: 0x0007DDC4 File Offset: 0x0007C9C4
		internal static string XmlInvalidNullCast
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidNullCast", null);
			}
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x060006B0 RID: 1712 RVA: 0x0007DDD1 File Offset: 0x0007C9D1
		internal static string XmlMultipleXmlns
		{
			get
			{
				return System.SR.GetResourceString("XmlMultipleXmlns", null);
			}
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x060006B1 RID: 1713 RVA: 0x0007DDDE File Offset: 0x0007C9DE
		internal static string XmlMultipleXmlnsMembers
		{
			get
			{
				return System.SR.GetResourceString("XmlMultipleXmlnsMembers", null);
			}
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x060006B2 RID: 1714 RVA: 0x0007DDEB File Offset: 0x0007C9EB
		internal static string XmlXmlnsInvalidType
		{
			get
			{
				return System.SR.GetResourceString("XmlXmlnsInvalidType", null);
			}
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x060006B3 RID: 1715 RVA: 0x0007DDF8 File Offset: 0x0007C9F8
		internal static string XmlSoleXmlnsAttribute
		{
			get
			{
				return System.SR.GetResourceString("XmlSoleXmlnsAttribute", null);
			}
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x060006B4 RID: 1716 RVA: 0x0007DE05 File Offset: 0x0007CA05
		internal static string XmlConstructorHasSecurityAttributes
		{
			get
			{
				return System.SR.GetResourceString("XmlConstructorHasSecurityAttributes", null);
			}
		}

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x060006B5 RID: 1717 RVA: 0x0007DE12 File Offset: 0x0007CA12
		internal static string XmlInvalidChoiceIdentifierValue
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidChoiceIdentifierValue", null);
			}
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x0007DE1F File Offset: 0x0007CA1F
		internal static string XmlAnyElementDuplicate
		{
			get
			{
				return System.SR.GetResourceString("XmlAnyElementDuplicate", null);
			}
		}

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x060006B7 RID: 1719 RVA: 0x0007DE2C File Offset: 0x0007CA2C
		internal static string XmlChoiceIdDuplicate
		{
			get
			{
				return System.SR.GetResourceString("XmlChoiceIdDuplicate", null);
			}
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x0007DE39 File Offset: 0x0007CA39
		internal static string XmlChoiceIdentifierMismatch
		{
			get
			{
				return System.SR.GetResourceString("XmlChoiceIdentifierMismatch", null);
			}
		}

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x060006B9 RID: 1721 RVA: 0x0007DE46 File Offset: 0x0007CA46
		internal static string XmlUnsupportedRedefine
		{
			get
			{
				return System.SR.GetResourceString("XmlUnsupportedRedefine", null);
			}
		}

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x060006BA RID: 1722 RVA: 0x0007DE53 File Offset: 0x0007CA53
		internal static string XmlDuplicateElementInScope
		{
			get
			{
				return System.SR.GetResourceString("XmlDuplicateElementInScope", null);
			}
		}

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x060006BB RID: 1723 RVA: 0x0007DE60 File Offset: 0x0007CA60
		internal static string XmlDuplicateElementInScope1
		{
			get
			{
				return System.SR.GetResourceString("XmlDuplicateElementInScope1", null);
			}
		}

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x060006BC RID: 1724 RVA: 0x0007DE6D File Offset: 0x0007CA6D
		internal static string XmlNoPartialTrust
		{
			get
			{
				return System.SR.GetResourceString("XmlNoPartialTrust", null);
			}
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x060006BD RID: 1725 RVA: 0x0007DE7A File Offset: 0x0007CA7A
		internal static string XmlInvalidEncodingNotEncoded1
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidEncodingNotEncoded1", null);
			}
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x060006BE RID: 1726 RVA: 0x0007DE87 File Offset: 0x0007CA87
		internal static string XmlInvalidEncoding3
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidEncoding3", null);
			}
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x060006BF RID: 1727 RVA: 0x0007DE94 File Offset: 0x0007CA94
		internal static string XmlInvalidSpecifiedType
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidSpecifiedType", null);
			}
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x060006C0 RID: 1728 RVA: 0x0007DEA1 File Offset: 0x0007CAA1
		internal static string XmlUnsupportedOpenGenericType
		{
			get
			{
				return System.SR.GetResourceString("XmlUnsupportedOpenGenericType", null);
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x060006C1 RID: 1729 RVA: 0x0007DEAE File Offset: 0x0007CAAE
		internal static string XmlMismatchSchemaObjects
		{
			get
			{
				return System.SR.GetResourceString("XmlMismatchSchemaObjects", null);
			}
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x060006C2 RID: 1730 RVA: 0x0007DEBB File Offset: 0x0007CABB
		internal static string XmlCircularTypeReference
		{
			get
			{
				return System.SR.GetResourceString("XmlCircularTypeReference", null);
			}
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x060006C3 RID: 1731 RVA: 0x0007DEC8 File Offset: 0x0007CAC8
		internal static string XmlCircularGroupReference
		{
			get
			{
				return System.SR.GetResourceString("XmlCircularGroupReference", null);
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x060006C4 RID: 1732 RVA: 0x0007DED5 File Offset: 0x0007CAD5
		internal static string XmlRpcLitElementNamespace
		{
			get
			{
				return System.SR.GetResourceString("XmlRpcLitElementNamespace", null);
			}
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x060006C5 RID: 1733 RVA: 0x0007DEE2 File Offset: 0x0007CAE2
		internal static string XmlRpcLitElementNullable
		{
			get
			{
				return System.SR.GetResourceString("XmlRpcLitElementNullable", null);
			}
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x0007DEEF File Offset: 0x0007CAEF
		internal static string XmlRpcLitElements
		{
			get
			{
				return System.SR.GetResourceString("XmlRpcLitElements", null);
			}
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x060006C7 RID: 1735 RVA: 0x0007DEFC File Offset: 0x0007CAFC
		internal static string XmlRpcLitArrayElement
		{
			get
			{
				return System.SR.GetResourceString("XmlRpcLitArrayElement", null);
			}
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x0007DF09 File Offset: 0x0007CB09
		internal static string XmlRpcLitAttributeAttributes
		{
			get
			{
				return System.SR.GetResourceString("XmlRpcLitAttributeAttributes", null);
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x060006C9 RID: 1737 RVA: 0x0007DF16 File Offset: 0x0007CB16
		internal static string XmlRpcLitAttributes
		{
			get
			{
				return System.SR.GetResourceString("XmlRpcLitAttributes", null);
			}
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x060006CA RID: 1738 RVA: 0x0007DF23 File Offset: 0x0007CB23
		internal static string XmlSequenceMembers
		{
			get
			{
				return System.SR.GetResourceString("XmlSequenceMembers", null);
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x060006CB RID: 1739 RVA: 0x0007DF30 File Offset: 0x0007CB30
		internal static string XmlRpcLitXmlns
		{
			get
			{
				return System.SR.GetResourceString("XmlRpcLitXmlns", null);
			}
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x060006CC RID: 1740 RVA: 0x0007DF3D File Offset: 0x0007CB3D
		internal static string XmlDuplicateNs
		{
			get
			{
				return System.SR.GetResourceString("XmlDuplicateNs", null);
			}
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x060006CD RID: 1741 RVA: 0x0007DF4A File Offset: 0x0007CB4A
		internal static string XmlAnonymousInclude
		{
			get
			{
				return System.SR.GetResourceString("XmlAnonymousInclude", null);
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x060006CE RID: 1742 RVA: 0x0007DF57 File Offset: 0x0007CB57
		internal static string XmlSchemaIncludeLocation
		{
			get
			{
				return System.SR.GetResourceString("XmlSchemaIncludeLocation", null);
			}
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x060006CF RID: 1743 RVA: 0x0007DF64 File Offset: 0x0007CB64
		internal static string XmlSerializableSchemaError
		{
			get
			{
				return System.SR.GetResourceString("XmlSerializableSchemaError", null);
			}
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x060006D0 RID: 1744 RVA: 0x0007DF71 File Offset: 0x0007CB71
		internal static string XmlGetSchemaMethodName
		{
			get
			{
				return System.SR.GetResourceString("XmlGetSchemaMethodName", null);
			}
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x060006D1 RID: 1745 RVA: 0x0007DF7E File Offset: 0x0007CB7E
		internal static string XmlGetSchemaMethodMissing
		{
			get
			{
				return System.SR.GetResourceString("XmlGetSchemaMethodMissing", null);
			}
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x060006D2 RID: 1746 RVA: 0x0007DF8B File Offset: 0x0007CB8B
		internal static string XmlGetSchemaMethodReturnType
		{
			get
			{
				return System.SR.GetResourceString("XmlGetSchemaMethodReturnType", null);
			}
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x060006D3 RID: 1747 RVA: 0x0007DF98 File Offset: 0x0007CB98
		internal static string XmlGetSchemaEmptyTypeName
		{
			get
			{
				return System.SR.GetResourceString("XmlGetSchemaEmptyTypeName", null);
			}
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x060006D4 RID: 1748 RVA: 0x0007DFA5 File Offset: 0x0007CBA5
		internal static string XmlGetSchemaTypeMissing
		{
			get
			{
				return System.SR.GetResourceString("XmlGetSchemaTypeMissing", null);
			}
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x060006D5 RID: 1749 RVA: 0x0007DFB2 File Offset: 0x0007CBB2
		internal static string XmlGetSchemaInclude
		{
			get
			{
				return System.SR.GetResourceString("XmlGetSchemaInclude", null);
			}
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x060006D6 RID: 1750 RVA: 0x0007DFBF File Offset: 0x0007CBBF
		internal static string XmlSerializableAttributes
		{
			get
			{
				return System.SR.GetResourceString("XmlSerializableAttributes", null);
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x060006D7 RID: 1751 RVA: 0x0007DFCC File Offset: 0x0007CBCC
		internal static string XmlSerializableMergeItem
		{
			get
			{
				return System.SR.GetResourceString("XmlSerializableMergeItem", null);
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x060006D8 RID: 1752 RVA: 0x0007DFD9 File Offset: 0x0007CBD9
		internal static string XmlSerializableBadDerivation
		{
			get
			{
				return System.SR.GetResourceString("XmlSerializableBadDerivation", null);
			}
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x060006D9 RID: 1753 RVA: 0x0007DFE6 File Offset: 0x0007CBE6
		internal static string XmlSerializableMissingClrType
		{
			get
			{
				return System.SR.GetResourceString("XmlSerializableMissingClrType", null);
			}
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x060006DA RID: 1754 RVA: 0x0007DFF3 File Offset: 0x0007CBF3
		internal static string XmlCircularDerivation
		{
			get
			{
				return System.SR.GetResourceString("XmlCircularDerivation", null);
			}
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x060006DB RID: 1755 RVA: 0x0007E000 File Offset: 0x0007CC00
		internal static string XmlMelformMapping
		{
			get
			{
				return System.SR.GetResourceString("XmlMelformMapping", null);
			}
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x060006DC RID: 1756 RVA: 0x0007E00D File Offset: 0x0007CC0D
		internal static string XmlSchemaSyntaxErrorDetails
		{
			get
			{
				return System.SR.GetResourceString("XmlSchemaSyntaxErrorDetails", null);
			}
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x060006DD RID: 1757 RVA: 0x0007E01A File Offset: 0x0007CC1A
		internal static string XmlSchemaElementReference
		{
			get
			{
				return System.SR.GetResourceString("XmlSchemaElementReference", null);
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x060006DE RID: 1758 RVA: 0x0007E027 File Offset: 0x0007CC27
		internal static string XmlSchemaAttributeReference
		{
			get
			{
				return System.SR.GetResourceString("XmlSchemaAttributeReference", null);
			}
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x060006DF RID: 1759 RVA: 0x0007E034 File Offset: 0x0007CC34
		internal static string XmlSchemaItem
		{
			get
			{
				return System.SR.GetResourceString("XmlSchemaItem", null);
			}
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x060006E0 RID: 1760 RVA: 0x0007E041 File Offset: 0x0007CC41
		internal static string XmlSchemaNamedItem
		{
			get
			{
				return System.SR.GetResourceString("XmlSchemaNamedItem", null);
			}
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x060006E1 RID: 1761 RVA: 0x0007E04E File Offset: 0x0007CC4E
		internal static string XmlSchemaContentDef
		{
			get
			{
				return System.SR.GetResourceString("XmlSchemaContentDef", null);
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x060006E2 RID: 1762 RVA: 0x0007E05B File Offset: 0x0007CC5B
		internal static string XmlSchema
		{
			get
			{
				return System.SR.GetResourceString("XmlSchema", null);
			}
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x060006E3 RID: 1763 RVA: 0x0007E068 File Offset: 0x0007CC68
		internal static string XmlSerializableRootDupName
		{
			get
			{
				return System.SR.GetResourceString("XmlSerializableRootDupName", null);
			}
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x060006E4 RID: 1764 RVA: 0x0007E075 File Offset: 0x0007CC75
		internal static string XmlNotSerializable
		{
			get
			{
				return System.SR.GetResourceString("XmlNotSerializable", null);
			}
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x060006E5 RID: 1765 RVA: 0x0007E082 File Offset: 0x0007CC82
		internal static string XmlPregenInvalidXmlSerializerAssemblyAttribute
		{
			get
			{
				return System.SR.GetResourceString("XmlPregenInvalidXmlSerializerAssemblyAttribute", null);
			}
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x060006E6 RID: 1766 RVA: 0x0007E08F File Offset: 0x0007CC8F
		internal static string XmlSequenceInconsistent
		{
			get
			{
				return System.SR.GetResourceString("XmlSequenceInconsistent", null);
			}
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x060006E7 RID: 1767 RVA: 0x0007E09C File Offset: 0x0007CC9C
		internal static string XmlSequenceUnique
		{
			get
			{
				return System.SR.GetResourceString("XmlSequenceUnique", null);
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x060006E8 RID: 1768 RVA: 0x0007E0A9 File Offset: 0x0007CCA9
		internal static string XmlSequenceHierarchy
		{
			get
			{
				return System.SR.GetResourceString("XmlSequenceHierarchy", null);
			}
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x060006E9 RID: 1769 RVA: 0x0007E0B6 File Offset: 0x0007CCB6
		internal static string XmlSequenceMatch
		{
			get
			{
				return System.SR.GetResourceString("XmlSequenceMatch", null);
			}
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x060006EA RID: 1770 RVA: 0x0007E0C3 File Offset: 0x0007CCC3
		internal static string XmlDisallowNegativeValues
		{
			get
			{
				return System.SR.GetResourceString("XmlDisallowNegativeValues", null);
			}
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x060006EB RID: 1771 RVA: 0x0007E0D0 File Offset: 0x0007CCD0
		internal static string Xml_UnexpectedToken
		{
			get
			{
				return System.SR.GetResourceString("Xml_UnexpectedToken", null);
			}
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x060006EC RID: 1772 RVA: 0x0007E0DD File Offset: 0x0007CCDD
		internal static string Sch_AttributeValueDataType
		{
			get
			{
				return System.SR.GetResourceString("Sch_AttributeValueDataType", null);
			}
		}

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x060006ED RID: 1773 RVA: 0x0007E0EA File Offset: 0x0007CCEA
		internal static string Sch_ElementValueDataType
		{
			get
			{
				return System.SR.GetResourceString("Sch_ElementValueDataType", null);
			}
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x060006EE RID: 1774 RVA: 0x0007E0F7 File Offset: 0x0007CCF7
		internal static string XmlInternalError
		{
			get
			{
				return System.SR.GetResourceString("XmlInternalError", null);
			}
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x060006EF RID: 1775 RVA: 0x0007E104 File Offset: 0x0007CD04
		internal static string XmlInternalErrorDetails
		{
			get
			{
				return System.SR.GetResourceString("XmlInternalErrorDetails", null);
			}
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x060006F0 RID: 1776 RVA: 0x0007E111 File Offset: 0x0007CD11
		internal static string Arg_NeverValueType
		{
			get
			{
				return System.SR.GetResourceString("Arg_NeverValueType", null);
			}
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x060006F1 RID: 1777 RVA: 0x0007E11E File Offset: 0x0007CD1E
		internal static string Enc_InvalidByteInEncoding
		{
			get
			{
				return System.SR.GetResourceString("Enc_InvalidByteInEncoding", null);
			}
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x060006F2 RID: 1778 RVA: 0x0007E12B File Offset: 0x0007CD2B
		internal static string Arg_ExpectingXmlTextReader
		{
			get
			{
				return System.SR.GetResourceString("Arg_ExpectingXmlTextReader", null);
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x060006F3 RID: 1779 RVA: 0x0007E138 File Offset: 0x0007CD38
		internal static string Arg_CannotCreateNode
		{
			get
			{
				return System.SR.GetResourceString("Arg_CannotCreateNode", null);
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x060006F4 RID: 1780 RVA: 0x0007E145 File Offset: 0x0007CD45
		internal static string Arg_IncompatibleParamType
		{
			get
			{
				return System.SR.GetResourceString("Arg_IncompatibleParamType", null);
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x060006F5 RID: 1781 RVA: 0x0007E152 File Offset: 0x0007CD52
		internal static string Xml_EndOfInnerExceptionStack
		{
			get
			{
				return System.SR.GetResourceString("Xml_EndOfInnerExceptionStack", null);
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x060006F6 RID: 1782 RVA: 0x0007E15F File Offset: 0x0007CD5F
		internal static string XPath_UnclosedString
		{
			get
			{
				return System.SR.GetResourceString("XPath_UnclosedString", null);
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x060006F7 RID: 1783 RVA: 0x0007E16C File Offset: 0x0007CD6C
		internal static string XPath_ScientificNotation
		{
			get
			{
				return System.SR.GetResourceString("XPath_ScientificNotation", null);
			}
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x060006F8 RID: 1784 RVA: 0x0007E179 File Offset: 0x0007CD79
		internal static string XPath_UnexpectedToken
		{
			get
			{
				return System.SR.GetResourceString("XPath_UnexpectedToken", null);
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x060006F9 RID: 1785 RVA: 0x0007E186 File Offset: 0x0007CD86
		internal static string XPath_NodeTestExpected
		{
			get
			{
				return System.SR.GetResourceString("XPath_NodeTestExpected", null);
			}
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x060006FA RID: 1786 RVA: 0x0007E193 File Offset: 0x0007CD93
		internal static string XPath_EofExpected
		{
			get
			{
				return System.SR.GetResourceString("XPath_EofExpected", null);
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x060006FB RID: 1787 RVA: 0x0007E1A0 File Offset: 0x0007CDA0
		internal static string XPath_TokenExpected
		{
			get
			{
				return System.SR.GetResourceString("XPath_TokenExpected", null);
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x060006FC RID: 1788 RVA: 0x0007E1AD File Offset: 0x0007CDAD
		internal static string XPath_InvalidAxisInPattern
		{
			get
			{
				return System.SR.GetResourceString("XPath_InvalidAxisInPattern", null);
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x060006FD RID: 1789 RVA: 0x0007E1BA File Offset: 0x0007CDBA
		internal static string XPath_PredicateAfterDot
		{
			get
			{
				return System.SR.GetResourceString("XPath_PredicateAfterDot", null);
			}
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x060006FE RID: 1790 RVA: 0x0007E1C7 File Offset: 0x0007CDC7
		internal static string XPath_PredicateAfterDotDot
		{
			get
			{
				return System.SR.GetResourceString("XPath_PredicateAfterDotDot", null);
			}
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x060006FF RID: 1791 RVA: 0x0007E1D4 File Offset: 0x0007CDD4
		internal static string XPath_NArgsExpected
		{
			get
			{
				return System.SR.GetResourceString("XPath_NArgsExpected", null);
			}
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06000700 RID: 1792 RVA: 0x0007E1E1 File Offset: 0x0007CDE1
		internal static string XPath_NOrMArgsExpected
		{
			get
			{
				return System.SR.GetResourceString("XPath_NOrMArgsExpected", null);
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06000701 RID: 1793 RVA: 0x0007E1EE File Offset: 0x0007CDEE
		internal static string XPath_AtLeastNArgsExpected
		{
			get
			{
				return System.SR.GetResourceString("XPath_AtLeastNArgsExpected", null);
			}
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06000702 RID: 1794 RVA: 0x0007E1FB File Offset: 0x0007CDFB
		internal static string XPath_AtMostMArgsExpected
		{
			get
			{
				return System.SR.GetResourceString("XPath_AtMostMArgsExpected", null);
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06000703 RID: 1795 RVA: 0x0007E208 File Offset: 0x0007CE08
		internal static string XPath_NodeSetArgumentExpected
		{
			get
			{
				return System.SR.GetResourceString("XPath_NodeSetArgumentExpected", null);
			}
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06000704 RID: 1796 RVA: 0x0007E215 File Offset: 0x0007CE15
		internal static string XPath_NodeSetExpected
		{
			get
			{
				return System.SR.GetResourceString("XPath_NodeSetExpected", null);
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06000705 RID: 1797 RVA: 0x0007E222 File Offset: 0x0007CE22
		internal static string XPath_RtfInPathExpr
		{
			get
			{
				return System.SR.GetResourceString("XPath_RtfInPathExpr", null);
			}
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06000706 RID: 1798 RVA: 0x0007E22F File Offset: 0x0007CE2F
		internal static string Xslt_WarningAsError
		{
			get
			{
				return System.SR.GetResourceString("Xslt_WarningAsError", null);
			}
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06000707 RID: 1799 RVA: 0x0007E23C File Offset: 0x0007CE3C
		internal static string Xslt_InputTooComplex
		{
			get
			{
				return System.SR.GetResourceString("Xslt_InputTooComplex", null);
			}
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06000708 RID: 1800 RVA: 0x0007E249 File Offset: 0x0007CE49
		internal static string Xslt_CannotLoadStylesheet
		{
			get
			{
				return System.SR.GetResourceString("Xslt_CannotLoadStylesheet", null);
			}
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06000709 RID: 1801 RVA: 0x0007E256 File Offset: 0x0007CE56
		internal static string Xslt_WrongStylesheetElement
		{
			get
			{
				return System.SR.GetResourceString("Xslt_WrongStylesheetElement", null);
			}
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x0600070A RID: 1802 RVA: 0x0007E263 File Offset: 0x0007CE63
		internal static string Xslt_WdXslNamespace
		{
			get
			{
				return System.SR.GetResourceString("Xslt_WdXslNamespace", null);
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x0600070B RID: 1803 RVA: 0x0007E270 File Offset: 0x0007CE70
		internal static string Xslt_NotAtTop
		{
			get
			{
				return System.SR.GetResourceString("Xslt_NotAtTop", null);
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x0600070C RID: 1804 RVA: 0x0007E27D File Offset: 0x0007CE7D
		internal static string Xslt_UnexpectedElement
		{
			get
			{
				return System.SR.GetResourceString("Xslt_UnexpectedElement", null);
			}
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x0600070D RID: 1805 RVA: 0x0007E28A File Offset: 0x0007CE8A
		internal static string Xslt_NullNsAtTopLevel
		{
			get
			{
				return System.SR.GetResourceString("Xslt_NullNsAtTopLevel", null);
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x0600070E RID: 1806 RVA: 0x0007E297 File Offset: 0x0007CE97
		internal static string Xslt_TextNodesNotAllowed
		{
			get
			{
				return System.SR.GetResourceString("Xslt_TextNodesNotAllowed", null);
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x0600070F RID: 1807 RVA: 0x0007E2A4 File Offset: 0x0007CEA4
		internal static string Xslt_NotEmptyContents
		{
			get
			{
				return System.SR.GetResourceString("Xslt_NotEmptyContents", null);
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06000710 RID: 1808 RVA: 0x0007E2B1 File Offset: 0x0007CEB1
		internal static string Xslt_InvalidAttribute
		{
			get
			{
				return System.SR.GetResourceString("Xslt_InvalidAttribute", null);
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06000711 RID: 1809 RVA: 0x0007E2BE File Offset: 0x0007CEBE
		internal static string Xslt_MissingAttribute
		{
			get
			{
				return System.SR.GetResourceString("Xslt_MissingAttribute", null);
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06000712 RID: 1810 RVA: 0x0007E2CB File Offset: 0x0007CECB
		internal static string Xslt_InvalidAttrValue
		{
			get
			{
				return System.SR.GetResourceString("Xslt_InvalidAttrValue", null);
			}
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06000713 RID: 1811 RVA: 0x0007E2D8 File Offset: 0x0007CED8
		internal static string Xslt_BistateAttribute
		{
			get
			{
				return System.SR.GetResourceString("Xslt_BistateAttribute", null);
			}
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06000714 RID: 1812 RVA: 0x0007E2E5 File Offset: 0x0007CEE5
		internal static string Xslt_CharAttribute
		{
			get
			{
				return System.SR.GetResourceString("Xslt_CharAttribute", null);
			}
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06000715 RID: 1813 RVA: 0x0007E2F2 File Offset: 0x0007CEF2
		internal static string Xslt_CircularInclude
		{
			get
			{
				return System.SR.GetResourceString("Xslt_CircularInclude", null);
			}
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06000716 RID: 1814 RVA: 0x0007E2FF File Offset: 0x0007CEFF
		internal static string Xslt_SingleRightBraceInAvt
		{
			get
			{
				return System.SR.GetResourceString("Xslt_SingleRightBraceInAvt", null);
			}
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06000717 RID: 1815 RVA: 0x0007E30C File Offset: 0x0007CF0C
		internal static string Xslt_VariableCntSel2
		{
			get
			{
				return System.SR.GetResourceString("Xslt_VariableCntSel2", null);
			}
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06000718 RID: 1816 RVA: 0x0007E319 File Offset: 0x0007CF19
		internal static string Xslt_KeyCntUse
		{
			get
			{
				return System.SR.GetResourceString("Xslt_KeyCntUse", null);
			}
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06000719 RID: 1817 RVA: 0x0007E326 File Offset: 0x0007CF26
		internal static string Xslt_DupTemplateName
		{
			get
			{
				return System.SR.GetResourceString("Xslt_DupTemplateName", null);
			}
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x0600071A RID: 1818 RVA: 0x0007E333 File Offset: 0x0007CF33
		internal static string Xslt_BothMatchNameAbsent
		{
			get
			{
				return System.SR.GetResourceString("Xslt_BothMatchNameAbsent", null);
			}
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x0600071B RID: 1819 RVA: 0x0007E340 File Offset: 0x0007CF40
		internal static string Xslt_InvalidVariable
		{
			get
			{
				return System.SR.GetResourceString("Xslt_InvalidVariable", null);
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x0600071C RID: 1820 RVA: 0x0007E34D File Offset: 0x0007CF4D
		internal static string Xslt_DupGlobalVariable
		{
			get
			{
				return System.SR.GetResourceString("Xslt_DupGlobalVariable", null);
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x0600071D RID: 1821 RVA: 0x0007E35A File Offset: 0x0007CF5A
		internal static string Xslt_DupLocalVariable
		{
			get
			{
				return System.SR.GetResourceString("Xslt_DupLocalVariable", null);
			}
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x0600071E RID: 1822 RVA: 0x0007E367 File Offset: 0x0007CF67
		internal static string Xslt_DupNsAlias
		{
			get
			{
				return System.SR.GetResourceString("Xslt_DupNsAlias", null);
			}
		}

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x0600071F RID: 1823 RVA: 0x0007E374 File Offset: 0x0007CF74
		internal static string Xslt_EmptyAttrValue
		{
			get
			{
				return System.SR.GetResourceString("Xslt_EmptyAttrValue", null);
			}
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06000720 RID: 1824 RVA: 0x0007E381 File Offset: 0x0007CF81
		internal static string Xslt_EmptyNsAlias
		{
			get
			{
				return System.SR.GetResourceString("Xslt_EmptyNsAlias", null);
			}
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06000721 RID: 1825 RVA: 0x0007E38E File Offset: 0x0007CF8E
		internal static string Xslt_UnknownXsltFunction
		{
			get
			{
				return System.SR.GetResourceString("Xslt_UnknownXsltFunction", null);
			}
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06000722 RID: 1826 RVA: 0x0007E39B File Offset: 0x0007CF9B
		internal static string Xslt_UnsupportedXsltFunction
		{
			get
			{
				return System.SR.GetResourceString("Xslt_UnsupportedXsltFunction", null);
			}
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06000723 RID: 1827 RVA: 0x0007E3A8 File Offset: 0x0007CFA8
		internal static string Xslt_NoAttributeSet
		{
			get
			{
				return System.SR.GetResourceString("Xslt_NoAttributeSet", null);
			}
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06000724 RID: 1828 RVA: 0x0007E3B5 File Offset: 0x0007CFB5
		internal static string Xslt_UndefinedKey
		{
			get
			{
				return System.SR.GetResourceString("Xslt_UndefinedKey", null);
			}
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06000725 RID: 1829 RVA: 0x0007E3C2 File Offset: 0x0007CFC2
		internal static string Xslt_CircularAttributeSet
		{
			get
			{
				return System.SR.GetResourceString("Xslt_CircularAttributeSet", null);
			}
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06000726 RID: 1830 RVA: 0x0007E3CF File Offset: 0x0007CFCF
		internal static string Xslt_InvalidCallTemplate
		{
			get
			{
				return System.SR.GetResourceString("Xslt_InvalidCallTemplate", null);
			}
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06000727 RID: 1831 RVA: 0x0007E3DC File Offset: 0x0007CFDC
		internal static string Xslt_InvalidPrefix
		{
			get
			{
				return System.SR.GetResourceString("Xslt_InvalidPrefix", null);
			}
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06000728 RID: 1832 RVA: 0x0007E3E9 File Offset: 0x0007CFE9
		internal static string Xslt_ScriptXsltNamespace
		{
			get
			{
				return System.SR.GetResourceString("Xslt_ScriptXsltNamespace", null);
			}
		}

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x06000729 RID: 1833 RVA: 0x0007E3F6 File Offset: 0x0007CFF6
		internal static string Xslt_ScriptInvalidLanguage
		{
			get
			{
				return System.SR.GetResourceString("Xslt_ScriptInvalidLanguage", null);
			}
		}

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x0600072A RID: 1834 RVA: 0x0007E403 File Offset: 0x0007D003
		internal static string Xslt_ScriptMixedLanguages
		{
			get
			{
				return System.SR.GetResourceString("Xslt_ScriptMixedLanguages", null);
			}
		}

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x0600072B RID: 1835 RVA: 0x0007E410 File Offset: 0x0007D010
		internal static string Xslt_ScriptAndExtensionClash
		{
			get
			{
				return System.SR.GetResourceString("Xslt_ScriptAndExtensionClash", null);
			}
		}

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x0600072C RID: 1836 RVA: 0x0007E41D File Offset: 0x0007D01D
		internal static string Xslt_NoDecimalFormat
		{
			get
			{
				return System.SR.GetResourceString("Xslt_NoDecimalFormat", null);
			}
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x0600072D RID: 1837 RVA: 0x0007E42A File Offset: 0x0007D02A
		internal static string Xslt_DecimalFormatSignsNotDistinct
		{
			get
			{
				return System.SR.GetResourceString("Xslt_DecimalFormatSignsNotDistinct", null);
			}
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x0600072E RID: 1838 RVA: 0x0007E437 File Offset: 0x0007D037
		internal static string Xslt_DecimalFormatRedefined
		{
			get
			{
				return System.SR.GetResourceString("Xslt_DecimalFormatRedefined", null);
			}
		}

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x0600072F RID: 1839 RVA: 0x0007E444 File Offset: 0x0007D044
		internal static string Xslt_UnknownExtensionElement
		{
			get
			{
				return System.SR.GetResourceString("Xslt_UnknownExtensionElement", null);
			}
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x06000730 RID: 1840 RVA: 0x0007E451 File Offset: 0x0007D051
		internal static string Xslt_ModeWithoutMatch
		{
			get
			{
				return System.SR.GetResourceString("Xslt_ModeWithoutMatch", null);
			}
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x06000731 RID: 1841 RVA: 0x0007E45E File Offset: 0x0007D05E
		internal static string Xslt_ModeListEmpty
		{
			get
			{
				return System.SR.GetResourceString("Xslt_ModeListEmpty", null);
			}
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06000732 RID: 1842 RVA: 0x0007E46B File Offset: 0x0007D06B
		internal static string Xslt_ModeListDup
		{
			get
			{
				return System.SR.GetResourceString("Xslt_ModeListDup", null);
			}
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06000733 RID: 1843 RVA: 0x0007E478 File Offset: 0x0007D078
		internal static string Xslt_ModeListAll
		{
			get
			{
				return System.SR.GetResourceString("Xslt_ModeListAll", null);
			}
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06000734 RID: 1844 RVA: 0x0007E485 File Offset: 0x0007D085
		internal static string Xslt_PriorityWithoutMatch
		{
			get
			{
				return System.SR.GetResourceString("Xslt_PriorityWithoutMatch", null);
			}
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x06000735 RID: 1845 RVA: 0x0007E492 File Offset: 0x0007D092
		internal static string Xslt_InvalidApplyImports
		{
			get
			{
				return System.SR.GetResourceString("Xslt_InvalidApplyImports", null);
			}
		}

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x06000736 RID: 1846 RVA: 0x0007E49F File Offset: 0x0007D09F
		internal static string Xslt_DuplicateWithParam
		{
			get
			{
				return System.SR.GetResourceString("Xslt_DuplicateWithParam", null);
			}
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x06000737 RID: 1847 RVA: 0x0007E4AC File Offset: 0x0007D0AC
		internal static string Xslt_ReservedNS
		{
			get
			{
				return System.SR.GetResourceString("Xslt_ReservedNS", null);
			}
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06000738 RID: 1848 RVA: 0x0007E4B9 File Offset: 0x0007D0B9
		internal static string Xslt_XmlnsAttr
		{
			get
			{
				return System.SR.GetResourceString("Xslt_XmlnsAttr", null);
			}
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06000739 RID: 1849 RVA: 0x0007E4C6 File Offset: 0x0007D0C6
		internal static string Xslt_NoWhen
		{
			get
			{
				return System.SR.GetResourceString("Xslt_NoWhen", null);
			}
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x0600073A RID: 1850 RVA: 0x0007E4D3 File Offset: 0x0007D0D3
		internal static string Xslt_WhenAfterOtherwise
		{
			get
			{
				return System.SR.GetResourceString("Xslt_WhenAfterOtherwise", null);
			}
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x0600073B RID: 1851 RVA: 0x0007E4E0 File Offset: 0x0007D0E0
		internal static string Xslt_DupOtherwise
		{
			get
			{
				return System.SR.GetResourceString("Xslt_DupOtherwise", null);
			}
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x0600073C RID: 1852 RVA: 0x0007E4ED File Offset: 0x0007D0ED
		internal static string Xslt_AttributeRedefinition
		{
			get
			{
				return System.SR.GetResourceString("Xslt_AttributeRedefinition", null);
			}
		}

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x0600073D RID: 1853 RVA: 0x0007E4FA File Offset: 0x0007D0FA
		internal static string Xslt_InvalidMethod
		{
			get
			{
				return System.SR.GetResourceString("Xslt_InvalidMethod", null);
			}
		}

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x0600073E RID: 1854 RVA: 0x0007E507 File Offset: 0x0007D107
		internal static string Xslt_InvalidEncoding
		{
			get
			{
				return System.SR.GetResourceString("Xslt_InvalidEncoding", null);
			}
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x0600073F RID: 1855 RVA: 0x0007E514 File Offset: 0x0007D114
		internal static string Xslt_InvalidLanguage
		{
			get
			{
				return System.SR.GetResourceString("Xslt_InvalidLanguage", null);
			}
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06000740 RID: 1856 RVA: 0x0007E521 File Offset: 0x0007D121
		internal static string Xslt_InvalidCompareOption
		{
			get
			{
				return System.SR.GetResourceString("Xslt_InvalidCompareOption", null);
			}
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06000741 RID: 1857 RVA: 0x0007E52E File Offset: 0x0007D12E
		internal static string Xslt_KeyNotAllowed
		{
			get
			{
				return System.SR.GetResourceString("Xslt_KeyNotAllowed", null);
			}
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06000742 RID: 1858 RVA: 0x0007E53B File Offset: 0x0007D13B
		internal static string Xslt_VariablesNotAllowed
		{
			get
			{
				return System.SR.GetResourceString("Xslt_VariablesNotAllowed", null);
			}
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06000743 RID: 1859 RVA: 0x0007E548 File Offset: 0x0007D148
		internal static string Xslt_CurrentNotAllowed
		{
			get
			{
				return System.SR.GetResourceString("Xslt_CurrentNotAllowed", null);
			}
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06000744 RID: 1860 RVA: 0x0007E555 File Offset: 0x0007D155
		internal static string Xslt_DocumentFuncProhibited
		{
			get
			{
				return System.SR.GetResourceString("Xslt_DocumentFuncProhibited", null);
			}
		}

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06000745 RID: 1861 RVA: 0x0007E562 File Offset: 0x0007D162
		internal static string Xslt_ScriptsProhibited
		{
			get
			{
				return System.SR.GetResourceString("Xslt_ScriptsProhibited", null);
			}
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06000746 RID: 1862 RVA: 0x0007E56F File Offset: 0x0007D16F
		internal static string Xslt_ItemNull
		{
			get
			{
				return System.SR.GetResourceString("Xslt_ItemNull", null);
			}
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06000747 RID: 1863 RVA: 0x0007E57C File Offset: 0x0007D17C
		internal static string Xslt_NodeSetNotNode
		{
			get
			{
				return System.SR.GetResourceString("Xslt_NodeSetNotNode", null);
			}
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06000748 RID: 1864 RVA: 0x0007E589 File Offset: 0x0007D189
		internal static string Xslt_UnsupportedClrType
		{
			get
			{
				return System.SR.GetResourceString("Xslt_UnsupportedClrType", null);
			}
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06000749 RID: 1865 RVA: 0x0007E596 File Offset: 0x0007D196
		internal static string Xslt_NotYetImplemented
		{
			get
			{
				return System.SR.GetResourceString("Xslt_NotYetImplemented", null);
			}
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x0600074A RID: 1866 RVA: 0x0007E5A3 File Offset: 0x0007D1A3
		internal static string Xslt_SchemaAttribute
		{
			get
			{
				return System.SR.GetResourceString("Xslt_SchemaAttribute", null);
			}
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x0600074B RID: 1867 RVA: 0x0007E5B0 File Offset: 0x0007D1B0
		internal static string Xslt_SchemaAttributeValue
		{
			get
			{
				return System.SR.GetResourceString("Xslt_SchemaAttributeValue", null);
			}
		}

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x0600074C RID: 1868 RVA: 0x0007E5BD File Offset: 0x0007D1BD
		internal static string Xslt_ElementCntSel
		{
			get
			{
				return System.SR.GetResourceString("Xslt_ElementCntSel", null);
			}
		}

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x0600074D RID: 1869 RVA: 0x0007E5CA File Offset: 0x0007D1CA
		internal static string Xslt_RequiredAndSelect
		{
			get
			{
				return System.SR.GetResourceString("Xslt_RequiredAndSelect", null);
			}
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x0600074E RID: 1870 RVA: 0x0007E5D7 File Offset: 0x0007D1D7
		internal static string Xslt_NoSelectNoContent
		{
			get
			{
				return System.SR.GetResourceString("Xslt_NoSelectNoContent", null);
			}
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x0600074F RID: 1871 RVA: 0x0007E5E4 File Offset: 0x0007D1E4
		internal static string Xslt_NonTemplateTunnel
		{
			get
			{
				return System.SR.GetResourceString("Xslt_NonTemplateTunnel", null);
			}
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06000750 RID: 1872 RVA: 0x0007E5F1 File Offset: 0x0007D1F1
		internal static string Xslt_ExcludeDefault
		{
			get
			{
				return System.SR.GetResourceString("Xslt_ExcludeDefault", null);
			}
		}

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06000751 RID: 1873 RVA: 0x0007E5FE File Offset: 0x0007D1FE
		internal static string Xslt_CollationSyntax
		{
			get
			{
				return System.SR.GetResourceString("Xslt_CollationSyntax", null);
			}
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06000752 RID: 1874 RVA: 0x0007E60B File Offset: 0x0007D20B
		internal static string Xslt_SortStable
		{
			get
			{
				return System.SR.GetResourceString("Xslt_SortStable", null);
			}
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06000753 RID: 1875 RVA: 0x0007E618 File Offset: 0x0007D218
		internal static string Xslt_InputTypeAnnotations
		{
			get
			{
				return System.SR.GetResourceString("Xslt_InputTypeAnnotations", null);
			}
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06000754 RID: 1876 RVA: 0x0007E625 File Offset: 0x0007D225
		internal static string Coll_BadOptFormat
		{
			get
			{
				return System.SR.GetResourceString("Coll_BadOptFormat", null);
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06000755 RID: 1877 RVA: 0x0007E632 File Offset: 0x0007D232
		internal static string Coll_Unsupported
		{
			get
			{
				return System.SR.GetResourceString("Coll_Unsupported", null);
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06000756 RID: 1878 RVA: 0x0007E63F File Offset: 0x0007D23F
		internal static string Coll_UnsupportedLanguage
		{
			get
			{
				return System.SR.GetResourceString("Coll_UnsupportedLanguage", null);
			}
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06000757 RID: 1879 RVA: 0x0007E64C File Offset: 0x0007D24C
		internal static string Coll_UnsupportedOpt
		{
			get
			{
				return System.SR.GetResourceString("Coll_UnsupportedOpt", null);
			}
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06000758 RID: 1880 RVA: 0x0007E659 File Offset: 0x0007D259
		internal static string Coll_UnsupportedOptVal
		{
			get
			{
				return System.SR.GetResourceString("Coll_UnsupportedOptVal", null);
			}
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06000759 RID: 1881 RVA: 0x0007E666 File Offset: 0x0007D266
		internal static string Coll_UnsupportedSortOpt
		{
			get
			{
				return System.SR.GetResourceString("Coll_UnsupportedSortOpt", null);
			}
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x0600075A RID: 1882 RVA: 0x0007E673 File Offset: 0x0007D273
		internal static string XmlIl_TooManyParameters
		{
			get
			{
				return System.SR.GetResourceString("XmlIl_TooManyParameters", null);
			}
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x0600075B RID: 1883 RVA: 0x0007E680 File Offset: 0x0007D280
		internal static string XmlIl_BadXmlState
		{
			get
			{
				return System.SR.GetResourceString("XmlIl_BadXmlState", null);
			}
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x0600075C RID: 1884 RVA: 0x0007E68D File Offset: 0x0007D28D
		internal static string XmlIl_BadXmlStateAttr
		{
			get
			{
				return System.SR.GetResourceString("XmlIl_BadXmlStateAttr", null);
			}
		}

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x0600075D RID: 1885 RVA: 0x0007E69A File Offset: 0x0007D29A
		internal static string XmlIl_NmspAfterAttr
		{
			get
			{
				return System.SR.GetResourceString("XmlIl_NmspAfterAttr", null);
			}
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x0600075E RID: 1886 RVA: 0x0007E6A7 File Offset: 0x0007D2A7
		internal static string XmlIl_NmspConflict
		{
			get
			{
				return System.SR.GetResourceString("XmlIl_NmspConflict", null);
			}
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x0600075F RID: 1887 RVA: 0x0007E6B4 File Offset: 0x0007D2B4
		internal static string XmlIl_CantResolveEntity
		{
			get
			{
				return System.SR.GetResourceString("XmlIl_CantResolveEntity", null);
			}
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06000760 RID: 1888 RVA: 0x0007E6C1 File Offset: 0x0007D2C1
		internal static string XmlIl_NoDefaultDocument
		{
			get
			{
				return System.SR.GetResourceString("XmlIl_NoDefaultDocument", null);
			}
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06000761 RID: 1889 RVA: 0x0007E6CE File Offset: 0x0007D2CE
		internal static string XmlIl_UnknownDocument
		{
			get
			{
				return System.SR.GetResourceString("XmlIl_UnknownDocument", null);
			}
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06000762 RID: 1890 RVA: 0x0007E6DB File Offset: 0x0007D2DB
		internal static string XmlIl_UnknownParam
		{
			get
			{
				return System.SR.GetResourceString("XmlIl_UnknownParam", null);
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06000763 RID: 1891 RVA: 0x0007E6E8 File Offset: 0x0007D2E8
		internal static string XmlIl_UnknownExtObj
		{
			get
			{
				return System.SR.GetResourceString("XmlIl_UnknownExtObj", null);
			}
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06000764 RID: 1892 RVA: 0x0007E6F5 File Offset: 0x0007D2F5
		internal static string XmlIl_CantStripNav
		{
			get
			{
				return System.SR.GetResourceString("XmlIl_CantStripNav", null);
			}
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06000765 RID: 1893 RVA: 0x0007E702 File Offset: 0x0007D302
		internal static string XmlIl_ExtensionError
		{
			get
			{
				return System.SR.GetResourceString("XmlIl_ExtensionError", null);
			}
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06000766 RID: 1894 RVA: 0x0007E70F File Offset: 0x0007D30F
		internal static string XmlIl_TopLevelAttrNmsp
		{
			get
			{
				return System.SR.GetResourceString("XmlIl_TopLevelAttrNmsp", null);
			}
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06000767 RID: 1895 RVA: 0x0007E71C File Offset: 0x0007D31C
		internal static string XmlIl_NoExtensionMethod
		{
			get
			{
				return System.SR.GetResourceString("XmlIl_NoExtensionMethod", null);
			}
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06000768 RID: 1896 RVA: 0x0007E729 File Offset: 0x0007D329
		internal static string XmlIl_AmbiguousExtensionMethod
		{
			get
			{
				return System.SR.GetResourceString("XmlIl_AmbiguousExtensionMethod", null);
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06000769 RID: 1897 RVA: 0x0007E736 File Offset: 0x0007D336
		internal static string XmlIl_NonPublicExtensionMethod
		{
			get
			{
				return System.SR.GetResourceString("XmlIl_NonPublicExtensionMethod", null);
			}
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x0600076A RID: 1898 RVA: 0x0007E743 File Offset: 0x0007D343
		internal static string XmlIl_GenericExtensionMethod
		{
			get
			{
				return System.SR.GetResourceString("XmlIl_GenericExtensionMethod", null);
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x0600076B RID: 1899 RVA: 0x0007E750 File Offset: 0x0007D350
		internal static string XmlIl_ByRefType
		{
			get
			{
				return System.SR.GetResourceString("XmlIl_ByRefType", null);
			}
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x0600076C RID: 1900 RVA: 0x0007E75D File Offset: 0x0007D35D
		internal static string XmlIl_DocumentLoadError
		{
			get
			{
				return System.SR.GetResourceString("XmlIl_DocumentLoadError", null);
			}
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x0600076D RID: 1901 RVA: 0x0007E76A File Offset: 0x0007D36A
		internal static string Xslt_CompileError
		{
			get
			{
				return System.SR.GetResourceString("Xslt_CompileError", null);
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x0600076E RID: 1902 RVA: 0x0007E777 File Offset: 0x0007D377
		internal static string Xslt_CompileError2
		{
			get
			{
				return System.SR.GetResourceString("Xslt_CompileError2", null);
			}
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x0600076F RID: 1903 RVA: 0x0007E784 File Offset: 0x0007D384
		internal static string Xslt_UnsuppFunction
		{
			get
			{
				return System.SR.GetResourceString("Xslt_UnsuppFunction", null);
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06000770 RID: 1904 RVA: 0x0007E791 File Offset: 0x0007D391
		internal static string Xslt_NotFirstImport
		{
			get
			{
				return System.SR.GetResourceString("Xslt_NotFirstImport", null);
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06000771 RID: 1905 RVA: 0x0007E79E File Offset: 0x0007D39E
		internal static string Xslt_UnexpectedKeyword
		{
			get
			{
				return System.SR.GetResourceString("Xslt_UnexpectedKeyword", null);
			}
		}

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06000772 RID: 1906 RVA: 0x0007E7AB File Offset: 0x0007D3AB
		internal static string Xslt_InvalidContents
		{
			get
			{
				return System.SR.GetResourceString("Xslt_InvalidContents", null);
			}
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06000773 RID: 1907 RVA: 0x0007E7B8 File Offset: 0x0007D3B8
		internal static string Xslt_CantResolve
		{
			get
			{
				return System.SR.GetResourceString("Xslt_CantResolve", null);
			}
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06000774 RID: 1908 RVA: 0x0007E7C5 File Offset: 0x0007D3C5
		internal static string Xslt_SingleRightAvt
		{
			get
			{
				return System.SR.GetResourceString("Xslt_SingleRightAvt", null);
			}
		}

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06000775 RID: 1909 RVA: 0x0007E7D2 File Offset: 0x0007D3D2
		internal static string Xslt_OpenBracesAvt
		{
			get
			{
				return System.SR.GetResourceString("Xslt_OpenBracesAvt", null);
			}
		}

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x06000776 RID: 1910 RVA: 0x0007E7DF File Offset: 0x0007D3DF
		internal static string Xslt_OpenLiteralAvt
		{
			get
			{
				return System.SR.GetResourceString("Xslt_OpenLiteralAvt", null);
			}
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06000777 RID: 1911 RVA: 0x0007E7EC File Offset: 0x0007D3EC
		internal static string Xslt_NestedAvt
		{
			get
			{
				return System.SR.GetResourceString("Xslt_NestedAvt", null);
			}
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06000778 RID: 1912 RVA: 0x0007E7F9 File Offset: 0x0007D3F9
		internal static string Xslt_EmptyAvtExpr
		{
			get
			{
				return System.SR.GetResourceString("Xslt_EmptyAvtExpr", null);
			}
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06000779 RID: 1913 RVA: 0x0007E806 File Offset: 0x0007D406
		internal static string Xslt_InvalidXPath
		{
			get
			{
				return System.SR.GetResourceString("Xslt_InvalidXPath", null);
			}
		}

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x0600077A RID: 1914 RVA: 0x0007E813 File Offset: 0x0007D413
		internal static string Xslt_InvalidQName
		{
			get
			{
				return System.SR.GetResourceString("Xslt_InvalidQName", null);
			}
		}

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x0600077B RID: 1915 RVA: 0x0007E820 File Offset: 0x0007D420
		internal static string Xslt_TemplateNoAttrib
		{
			get
			{
				return System.SR.GetResourceString("Xslt_TemplateNoAttrib", null);
			}
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x0600077C RID: 1916 RVA: 0x0007E82D File Offset: 0x0007D42D
		internal static string Xslt_DupVarName
		{
			get
			{
				return System.SR.GetResourceString("Xslt_DupVarName", null);
			}
		}

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x0600077D RID: 1917 RVA: 0x0007E83A File Offset: 0x0007D43A
		internal static string Xslt_WrongNumberArgs
		{
			get
			{
				return System.SR.GetResourceString("Xslt_WrongNumberArgs", null);
			}
		}

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x0600077E RID: 1918 RVA: 0x0007E847 File Offset: 0x0007D447
		internal static string Xslt_NoNodeSetConversion
		{
			get
			{
				return System.SR.GetResourceString("Xslt_NoNodeSetConversion", null);
			}
		}

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x0600077F RID: 1919 RVA: 0x0007E854 File Offset: 0x0007D454
		internal static string Xslt_NoNavigatorConversion
		{
			get
			{
				return System.SR.GetResourceString("Xslt_NoNavigatorConversion", null);
			}
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06000780 RID: 1920 RVA: 0x0007E861 File Offset: 0x0007D461
		internal static string Xslt_InvalidFormat
		{
			get
			{
				return System.SR.GetResourceString("Xslt_InvalidFormat", null);
			}
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06000781 RID: 1921 RVA: 0x0007E86E File Offset: 0x0007D46E
		internal static string Xslt_InvalidFormat1
		{
			get
			{
				return System.SR.GetResourceString("Xslt_InvalidFormat1", null);
			}
		}

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06000782 RID: 1922 RVA: 0x0007E87B File Offset: 0x0007D47B
		internal static string Xslt_InvalidFormat2
		{
			get
			{
				return System.SR.GetResourceString("Xslt_InvalidFormat2", null);
			}
		}

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06000783 RID: 1923 RVA: 0x0007E888 File Offset: 0x0007D488
		internal static string Xslt_InvalidFormat3
		{
			get
			{
				return System.SR.GetResourceString("Xslt_InvalidFormat3", null);
			}
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06000784 RID: 1924 RVA: 0x0007E895 File Offset: 0x0007D495
		internal static string Xslt_InvalidFormat5
		{
			get
			{
				return System.SR.GetResourceString("Xslt_InvalidFormat5", null);
			}
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06000785 RID: 1925 RVA: 0x0007E8A2 File Offset: 0x0007D4A2
		internal static string Xslt_InvalidFormat8
		{
			get
			{
				return System.SR.GetResourceString("Xslt_InvalidFormat8", null);
			}
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06000786 RID: 1926 RVA: 0x0007E8AF File Offset: 0x0007D4AF
		internal static string Xslt_ScriptInvalidPrefix
		{
			get
			{
				return System.SR.GetResourceString("Xslt_ScriptInvalidPrefix", null);
			}
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06000787 RID: 1927 RVA: 0x0007E8BC File Offset: 0x0007D4BC
		internal static string Xslt_ScriptDub
		{
			get
			{
				return System.SR.GetResourceString("Xslt_ScriptDub", null);
			}
		}

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x06000788 RID: 1928 RVA: 0x0007E8C9 File Offset: 0x0007D4C9
		internal static string Xslt_ScriptEmpty
		{
			get
			{
				return System.SR.GetResourceString("Xslt_ScriptEmpty", null);
			}
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06000789 RID: 1929 RVA: 0x0007E8D6 File Offset: 0x0007D4D6
		internal static string Xslt_DupDecimalFormat
		{
			get
			{
				return System.SR.GetResourceString("Xslt_DupDecimalFormat", null);
			}
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x0600078A RID: 1930 RVA: 0x0007E8E3 File Offset: 0x0007D4E3
		internal static string Xslt_CircularReference
		{
			get
			{
				return System.SR.GetResourceString("Xslt_CircularReference", null);
			}
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x0600078B RID: 1931 RVA: 0x0007E8F0 File Offset: 0x0007D4F0
		internal static string Xslt_InvalidExtensionNamespace
		{
			get
			{
				return System.SR.GetResourceString("Xslt_InvalidExtensionNamespace", null);
			}
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x0600078C RID: 1932 RVA: 0x0007E8FD File Offset: 0x0007D4FD
		internal static string Xslt_InvalidModeAttribute
		{
			get
			{
				return System.SR.GetResourceString("Xslt_InvalidModeAttribute", null);
			}
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x0600078D RID: 1933 RVA: 0x0007E90A File Offset: 0x0007D50A
		internal static string Xslt_MultipleRoots
		{
			get
			{
				return System.SR.GetResourceString("Xslt_MultipleRoots", null);
			}
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x0600078E RID: 1934 RVA: 0x0007E917 File Offset: 0x0007D517
		internal static string Xslt_ApplyImports
		{
			get
			{
				return System.SR.GetResourceString("Xslt_ApplyImports", null);
			}
		}

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x0600078F RID: 1935 RVA: 0x0007E924 File Offset: 0x0007D524
		internal static string Xslt_Terminate
		{
			get
			{
				return System.SR.GetResourceString("Xslt_Terminate", null);
			}
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06000790 RID: 1936 RVA: 0x0007E931 File Offset: 0x0007D531
		internal static string Xslt_InvalidPattern
		{
			get
			{
				return System.SR.GetResourceString("Xslt_InvalidPattern", null);
			}
		}

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06000791 RID: 1937 RVA: 0x0007E93E File Offset: 0x0007D53E
		internal static string XmlInvalidCharSchemaPrimitive
		{
			get
			{
				return System.SR.GetResourceString("XmlInvalidCharSchemaPrimitive", null);
			}
		}

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06000792 RID: 1938 RVA: 0x0007E94B File Offset: 0x0007D54B
		internal static string UnknownConstantType
		{
			get
			{
				return System.SR.GetResourceString("UnknownConstantType", null);
			}
		}

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06000793 RID: 1939 RVA: 0x0007E958 File Offset: 0x0007D558
		internal static string ArrayTypeIsNotSupported
		{
			get
			{
				return System.SR.GetResourceString("ArrayTypeIsNotSupported", null);
			}
		}

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06000794 RID: 1940 RVA: 0x0007E965 File Offset: 0x0007D565
		internal static string XmlPregenTypeDynamic
		{
			get
			{
				return System.SR.GetResourceString("XmlPregenTypeDynamic", null);
			}
		}

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06000795 RID: 1941 RVA: 0x0007E972 File Offset: 0x0007D572
		internal static string XmlPregenOrphanType
		{
			get
			{
				return System.SR.GetResourceString("XmlPregenOrphanType", null);
			}
		}

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06000796 RID: 1942 RVA: 0x0007E97F File Offset: 0x0007D57F
		internal static string FailLoadAssemblyUnderPregenMode
		{
			get
			{
				return System.SR.GetResourceString("FailLoadAssemblyUnderPregenMode", null);
			}
		}

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06000797 RID: 1943 RVA: 0x0007E98C File Offset: 0x0007D58C
		internal static string CompilingScriptsNotSupported
		{
			get
			{
				return System.SR.GetResourceString("CompilingScriptsNotSupported", null);
			}
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x0007E99C File Offset: 0x0007D59C
		// Note: this type is marked as 'beforefieldinit'.
		static SR()
		{
			bool flag;
			System.SR.s_usingResourceKeys = (AppContext.TryGetSwitch("System.Resources.UseSystemResourceKeys", out flag) && flag);
		}

		// Token: 0x0400017E RID: 382
		private static readonly bool s_usingResourceKeys;

		// Token: 0x0400017F RID: 383
		private static ResourceManager s_resourceManager;
	}
}
