using System;
using System.Globalization;
using System.Security.Cryptography.Xml;
using System.Threading;
using System.Xml;
using Microsoft.Win32;
using MS.Internal.WindowsBase;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x020000B8 RID: 184
	internal class CustomSignedXml : SignedXml
	{
		// Token: 0x060005F3 RID: 1523 RVA: 0x00038C00 File Offset: 0x00037200
		public override XmlElement GetIdElement(XmlDocument document, string idValue)
		{
			XmlElement xmlElement = base.GetIdElement(document, idValue);
			if (xmlElement == null)
			{
				if (CustomSignedXml.RequireNCNameIdentifier())
				{
					try
					{
						XmlConvert.VerifyNCName(idValue);
					}
					catch (XmlException)
					{
						return null;
					}
				}
				xmlElement = CustomSignedXml.SelectNodeByIdFromObjects(this.m_signature, idValue);
			}
			return xmlElement;
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x00038C50 File Offset: 0x00037250
		private static XmlElement SelectNodeByIdFromObjects(Signature signature, string idValue)
		{
			XmlElement xmlElement = null;
			foreach (object obj in signature.ObjectList)
			{
				DataObject dataObject = (DataObject)obj;
				if (string.CompareOrdinal(idValue, dataObject.Id) == 0)
				{
					if (xmlElement != null)
					{
						throw new XmlException(SR.Get("DuplicateObjectId"));
					}
					xmlElement = dataObject.GetXml();
				}
			}
			if (xmlElement == null)
			{
				xmlElement = CustomSignedXml.SelectSubObjectNodeForXAdES(signature, idValue);
			}
			return xmlElement;
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x00038CD8 File Offset: 0x000372D8
		private static XmlElement SelectSubObjectNodeForXAdES(Signature signature, string idValue)
		{
			XmlElement result = null;
			foreach (object obj in signature.SignedInfo.References)
			{
				Reference reference = (Reference)obj;
				if (string.CompareOrdinal(reference.Type, "http://uri.etsi.org/01903/v1.2.2#SignedProperties") == 0 && reference.Uri.Length > 0 && reference.Uri[0] == '#')
				{
					string strA = reference.Uri.Substring(1);
					if (string.CompareOrdinal(strA, idValue) == 0)
					{
						result = CustomSignedXml.SelectSubObjectNodeForXAdESInDataObjects(signature, idValue);
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x00038D88 File Offset: 0x00037388
		private static XmlElement SelectSubObjectNodeForXAdESInDataObjects(Signature signature, string idValue)
		{
			XmlElement result = null;
			bool flag = false;
			foreach (object obj in signature.ObjectList)
			{
				DataObject dataObject = (DataObject)obj;
				if (string.CompareOrdinal(dataObject.Id, XTable.Get(XTable.ID.OpcAttrValue)) != 0)
				{
					XmlNodeList xmlNodeList = dataObject.GetXml().SelectNodes(".//*[@Id='" + idValue + "']");
					if (xmlNodeList.Count > 0)
					{
						if (!CustomSignedXml.AllowAmbiguousReferenceTargets() && (xmlNodeList.Count > 1 || flag))
						{
							throw new XmlException(SR.Get("DuplicateObjectId"));
						}
						flag = true;
						XmlNode xmlNode = xmlNodeList[0] as XmlElement;
						if (xmlNode != null)
						{
							XmlNode xmlNode2 = xmlNode;
							while (xmlNode2 != null && xmlNode2.NamespaceURI.Length == 0)
							{
								xmlNode2 = xmlNode2.ParentNode;
							}
							if (xmlNode2 != null && string.CompareOrdinal(xmlNode2.NamespaceURI, "http://uri.etsi.org/01903/v1.2.2#") == 0)
							{
								result = (xmlNode as XmlElement);
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x00038EA0 File Offset: 0x000374A0
		private static long GetNetFxSecurityRegistryValue(string regValueName, long defaultValue)
		{
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\.NETFramework\\Security", false))
			{
				if (registryKey != null)
				{
					object value = registryKey.GetValue(regValueName);
					if (value != null)
					{
						RegistryValueKind valueKind = registryKey.GetValueKind(regValueName);
						if (valueKind == RegistryValueKind.DWord || valueKind == RegistryValueKind.QWord)
						{
							return Convert.ToInt64(value, CultureInfo.InvariantCulture);
						}
					}
				}
			}
			return defaultValue;
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x00038F0C File Offset: 0x0003750C
		private static bool RequireNCNameIdentifier()
		{
			if (CustomSignedXml.s_readRequireNCNameIdentifier)
			{
				return CustomSignedXml.s_requireNCNameIdentifier;
			}
			CustomSignedXml.s_requireNCNameIdentifier = (CustomSignedXml.GetNetFxSecurityRegistryValue("SignedXmlRequireNCNameIdentifier", 1L) != 0L);
			Thread.MemoryBarrier();
			CustomSignedXml.s_readRequireNCNameIdentifier = true;
			return CustomSignedXml.s_requireNCNameIdentifier;
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x00038F40 File Offset: 0x00037540
		private static bool AllowAmbiguousReferenceTargets()
		{
			if (CustomSignedXml.s_allowAmbiguousReferenceTarget != null)
			{
				return CustomSignedXml.s_allowAmbiguousReferenceTarget.Value;
			}
			bool value = CustomSignedXml.GetNetFxSecurityRegistryValue("SignedXmlAllowAmbiguousReferenceTargets", 0L) != 0L;
			CustomSignedXml.s_allowAmbiguousReferenceTarget = new bool?(value);
			return CustomSignedXml.s_allowAmbiguousReferenceTarget.Value;
		}

		// Token: 0x04000C2D RID: 3117
		private const string _NetFxSecurityFullKeyName = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\.NETFramework\\Security";

		// Token: 0x04000C2E RID: 3118
		private const string _NetFxSecurityKey = "SOFTWARE\\Microsoft\\.NETFramework\\Security";

		// Token: 0x04000C2F RID: 3119
		private static bool s_readRequireNCNameIdentifier = false;

		// Token: 0x04000C30 RID: 3120
		private static bool s_requireNCNameIdentifier = true;

		// Token: 0x04000C31 RID: 3121
		private static bool? s_allowAmbiguousReferenceTarget = null;

		// Token: 0x04000C32 RID: 3122
		private const string _XAdESNameSpace = "http://uri.etsi.org/01903/v1.2.2#";

		// Token: 0x04000C33 RID: 3123
		private const string _XAdESTargetType = "http://uri.etsi.org/01903/v1.2.2#SignedProperties";
	}
}
