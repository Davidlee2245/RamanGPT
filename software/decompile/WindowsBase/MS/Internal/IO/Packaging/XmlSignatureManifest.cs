using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Packaging;
using System.Security.Cryptography;
using System.Xml;
using MS.Internal.IO.Packaging.Extensions;
using MS.Internal.WindowsBase;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x020000CD RID: 205
	internal static class XmlSignatureManifest
	{
		// Token: 0x06000672 RID: 1650 RVA: 0x0003AFFC File Offset: 0x000395FC
		internal static void ParseManifest(PackageDigitalSignatureManager manager, XmlReader reader, out List<Uri> partManifest, out List<PartManifestEntry> partEntryManifest, out List<PackageRelationshipSelector> relationshipManifest)
		{
			Invariant.Assert(manager != null);
			Invariant.Assert(reader != null);
			partManifest = new List<Uri>();
			partEntryManifest = new List<PartManifestEntry>();
			relationshipManifest = new List<PackageRelationshipSelector>();
			string strB = XTable.Get(XTable.ID.ReferenceTagName);
			int num = 0;
			while (reader.Read() && reader.MoveToContent() == XmlNodeType.Element)
			{
				if (string.CompareOrdinal(reader.NamespaceURI, "http://www.w3.org/2000/09/xmldsig#") == 0 && string.CompareOrdinal(reader.LocalName, strB) == 0 && reader.Depth == 2)
				{
					PartManifestEntry item = XmlSignatureManifest.ParseReference(reader);
					if (item.IsRelationshipEntry)
					{
						using (List<PackageRelationshipSelector>.Enumerator enumerator = item.RelationshipSelectors.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								PackageRelationshipSelector item2 = enumerator.Current;
								relationshipManifest.Add(item2);
							}
							goto IL_B8;
						}
						goto IL_AA;
					}
					goto IL_AA;
					IL_B8:
					partEntryManifest.Add(item);
					num++;
					continue;
					IL_AA:
					partManifest.Add(item.Uri);
					goto IL_B8;
				}
				throw new XmlException(SR.Get("UnexpectedXmlTag", new object[]
				{
					reader.Name
				}));
			}
			if (num == 0)
			{
				throw new XmlException(SR.Get("PackageSignatureCorruption"));
			}
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x0003B128 File Offset: 0x00039728
		private static string ParseDigestAlgorithmTag(XmlReader reader)
		{
			if (PackagingUtilities.GetNonXmlnsAttributeCount(reader) > 1 || string.CompareOrdinal(reader.NamespaceURI, "http://www.w3.org/2000/09/xmldsig#") != 0 || reader.Depth != 3)
			{
				throw new XmlException(SR.Get("XmlSignatureParseError"));
			}
			string text = null;
			if (reader.HasAttributes)
			{
				text = reader.GetAttribute(XTable.Get(XTable.ID.AlgorithmAttrName));
			}
			if (text == null || text.Length == 0)
			{
				throw new XmlException(SR.Get("UnsupportedHashAlgorithm"));
			}
			return text;
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x0003B1A0 File Offset: 0x000397A0
		private static string ParseDigestValueTag(XmlReader reader)
		{
			if (PackagingUtilities.GetNonXmlnsAttributeCount(reader) > 0 || string.CompareOrdinal(reader.NamespaceURI, "http://www.w3.org/2000/09/xmldsig#") != 0 || reader.Depth != 3)
			{
				throw new XmlException(SR.Get("XmlSignatureParseError"));
			}
			if (reader.HasAttributes || (reader.Read() && reader.MoveToContent() != XmlNodeType.Text))
			{
				throw new XmlException(SR.Get("XmlSignatureParseError"));
			}
			return reader.ReadString();
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x0003B210 File Offset: 0x00039810
		private static Uri ParsePartUri(XmlReader reader, out ContentType contentType)
		{
			contentType = ContentType.Empty;
			Uri uri = null;
			if (PackagingUtilities.GetNonXmlnsAttributeCount(reader) == 1)
			{
				string attribute = reader.GetAttribute(XTable.Get(XTable.ID.UriAttrName));
				if (attribute != null)
				{
					uri = XmlSignatureManifest.ParsePartUriAttribute(attribute, out contentType);
				}
			}
			if (uri == null)
			{
				throw new XmlException(SR.Get("RequiredXmlAttributeMissing", new object[]
				{
					XTable.Get(XTable.ID.UriAttrName)
				}));
			}
			return uri;
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x0003B274 File Offset: 0x00039874
		private static PartManifestEntry ParseReference(XmlReader reader)
		{
			ContentType contentType = null;
			Uri uri = XmlSignatureManifest.ParsePartUri(reader, out contentType);
			List<PackageRelationshipSelector> relationshipSelectors = null;
			string text = null;
			string text2 = null;
			List<string> transforms = null;
			bool flag = false;
			while (reader.Read() && reader.MoveToContent() == XmlNodeType.Element)
			{
				if (string.CompareOrdinal(reader.NamespaceURI, "http://www.w3.org/2000/09/xmldsig#") != 0 || reader.Depth != 3)
				{
					throw new XmlException(SR.Get("PackageSignatureCorruption"));
				}
				if (text == null && string.CompareOrdinal(reader.LocalName, XTable.Get(XTable.ID.DigestMethodTagName)) == 0)
				{
					text = XmlSignatureManifest.ParseDigestAlgorithmTag(reader);
				}
				else if (text2 == null && string.CompareOrdinal(reader.LocalName, XTable.Get(XTable.ID.DigestValueTagName)) == 0)
				{
					text2 = XmlSignatureManifest.ParseDigestValueTag(reader);
				}
				else
				{
					if (flag || string.CompareOrdinal(reader.LocalName, XTable.Get(XTable.ID.TransformsTagName)) != 0)
					{
						throw new XmlException(SR.Get("PackageSignatureCorruption"));
					}
					transforms = XmlSignatureManifest.ParseTransformsTag(reader, uri, ref relationshipSelectors);
					flag = true;
				}
			}
			return new PartManifestEntry(uri, contentType, text, text2, transforms, relationshipSelectors);
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x0003B364 File Offset: 0x00039964
		private static List<string> ParseTransformsTag(XmlReader reader, Uri partUri, ref List<PackageRelationshipSelector> relationshipSelectors)
		{
			if (PackagingUtilities.GetNonXmlnsAttributeCount(reader) != 0)
			{
				throw new XmlException(SR.Get("XmlSignatureParseError"));
			}
			List<string> list = null;
			bool flag = false;
			int num = 0;
			while (reader.Read() && reader.MoveToContent() == XmlNodeType.Element)
			{
				string text = null;
				if (reader.Depth != 4 || string.CompareOrdinal(reader.NamespaceURI, "http://www.w3.org/2000/09/xmldsig#") != 0 || string.CompareOrdinal(reader.LocalName, XTable.Get(XTable.ID.TransformTagName)) != 0)
				{
					throw new XmlException(SR.Get("XmlSignatureParseError"));
				}
				if (PackagingUtilities.GetNonXmlnsAttributeCount(reader) == 1)
				{
					text = reader.GetAttribute(XTable.Get(XTable.ID.AlgorithmAttrName));
				}
				if (text != null && text.Length > 0)
				{
					if (string.CompareOrdinal(text, XTable.Get(XTable.ID.RelationshipsTransformName)) == 0)
					{
						if (!flag)
						{
							XmlSignatureManifest.ParseRelationshipsTransform(reader, partUri, ref relationshipSelectors);
							if (list == null)
							{
								list = new List<string>();
							}
							list.Add(text);
							flag = true;
							num = list.Count;
							continue;
						}
						throw new XmlException(SR.Get("MultipleRelationshipTransformsFound"));
					}
					else if (reader.IsEmptyElement)
					{
						if (list == null)
						{
							list = new List<string>();
						}
						if (XmlDigitalSignatureProcessor.IsValidXmlCanonicalizationTransform(text))
						{
							list.Add(text);
							continue;
						}
						throw new InvalidOperationException(SR.Get("UnsupportedTransformAlgorithm"));
					}
				}
				throw new XmlException(SR.Get("XmlSignatureParseError"));
			}
			if (list.Count == 0)
			{
				throw new XmlException(SR.Get("XmlSignatureParseError"));
			}
			if (flag && list.Count == num)
			{
				throw new XmlException(SR.Get("RelationshipTransformNotFollowedByCanonicalizationTransform"));
			}
			return list;
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x0003B4C8 File Offset: 0x00039AC8
		private static void ParseRelationshipsTransform(XmlReader reader, Uri partUri, ref List<PackageRelationshipSelector> relationshipSelectors)
		{
			Uri sourcePartUriFromRelationshipPartUri = PackUriHelper.GetSourcePartUriFromRelationshipPartUri(partUri);
			while (reader.Read() && reader.MoveToContent() == XmlNodeType.Element && reader.Depth == 5)
			{
				if (reader.IsEmptyElement && PackagingUtilities.GetNonXmlnsAttributeCount(reader) == 1 && string.CompareOrdinal(reader.NamespaceURI, XTable.Get(XTable.ID.OpcSignatureNamespace)) == 0)
				{
					if (string.CompareOrdinal(reader.LocalName, XTable.Get(XTable.ID.RelationshipReferenceTagName)) == 0)
					{
						string attribute = reader.GetAttribute(XTable.Get(XTable.ID.SourceIdAttrName));
						if (attribute != null && attribute.Length > 0)
						{
							if (relationshipSelectors == null)
							{
								relationshipSelectors = new List<PackageRelationshipSelector>();
							}
							relationshipSelectors.Add(new PackageRelationshipSelector(sourcePartUriFromRelationshipPartUri, PackageRelationshipSelectorType.Id, attribute));
							continue;
						}
					}
					else if (string.CompareOrdinal(reader.LocalName, XTable.Get(XTable.ID.RelationshipsGroupReferenceTagName)) == 0)
					{
						string attribute2 = reader.GetAttribute(XTable.Get(XTable.ID.SourceTypeAttrName));
						if (attribute2 != null && attribute2.Length > 0)
						{
							if (relationshipSelectors == null)
							{
								relationshipSelectors = new List<PackageRelationshipSelector>();
							}
							relationshipSelectors.Add(new PackageRelationshipSelector(sourcePartUriFromRelationshipPartUri, PackageRelationshipSelectorType.Type, attribute2));
							continue;
						}
					}
				}
				throw new XmlException(SR.Get("UnexpectedXmlTag", new object[]
				{
					reader.LocalName
				}));
			}
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x0003B5E0 File Offset: 0x00039BE0
		internal static XmlNode GenerateManifest(PackageDigitalSignatureManager manager, XmlDocument xDoc, HashAlgorithm hashAlgorithm, IEnumerable<Uri> parts, IEnumerable<PackageRelationshipSelector> relationshipSelectors)
		{
			if (!hashAlgorithm.CanReuseTransform)
			{
				throw new ArgumentException(SR.Get("HashAlgorithmMustBeReusable"));
			}
			XmlNode xmlNode = xDoc.CreateNode(XmlNodeType.Element, XTable.Get(XTable.ID.ManifestTagName), "http://www.w3.org/2000/09/xmldsig#");
			if (parts != null)
			{
				foreach (Uri partName in parts)
				{
					xmlNode.AppendChild(XmlSignatureManifest.GeneratePartSigningReference(manager, xDoc, hashAlgorithm, partName));
				}
			}
			int num = 0;
			if (relationshipSelectors != null)
			{
				num = XmlSignatureManifest.GenerateRelationshipSigningReferences(manager, xDoc, hashAlgorithm, relationshipSelectors, xmlNode);
			}
			if (parts == null && num == 0)
			{
				throw new ArgumentException(SR.Get("NothingToSign"));
			}
			return xmlNode;
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x0003B68C File Offset: 0x00039C8C
		private static int GenerateRelationshipSigningReferences(PackageDigitalSignatureManager manager, XmlDocument xDoc, HashAlgorithm hashAlgorithm, IEnumerable<PackageRelationshipSelector> relationshipSelectors, XmlNode manifest)
		{
			Dictionary<Uri, List<PackageRelationshipSelector>> dictionary = new Dictionary<Uri, List<PackageRelationshipSelector>>();
			foreach (PackageRelationshipSelector packageRelationshipSelector in relationshipSelectors)
			{
				Uri relationshipPartUri = PackUriHelper.GetRelationshipPartUri(packageRelationshipSelector.SourceUri);
				List<PackageRelationshipSelector> list;
				if (dictionary.ContainsKey(relationshipPartUri))
				{
					list = dictionary[relationshipPartUri];
				}
				else
				{
					list = new List<PackageRelationshipSelector>();
					dictionary.Add(relationshipPartUri, list);
				}
				list.Add(packageRelationshipSelector);
			}
			((XmlElement)manifest).SetAttribute(XTable.Get(XTable.ID.OpcSignatureNamespaceAttribute), XTable.Get(XTable.ID.OpcSignatureNamespace));
			int num = 0;
			foreach (Uri uri in dictionary.Keys)
			{
				manifest.AppendChild(XmlSignatureManifest.GenerateRelationshipSigningReference(manager, xDoc, hashAlgorithm, uri, dictionary[uri]));
				num++;
			}
			return num;
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x0003B788 File Offset: 0x00039D88
		private static Uri ParsePartUriAttribute(string attrValue, out ContentType contentType)
		{
			contentType = ContentType.Empty;
			int num = attrValue.IndexOf('?');
			Uri result = null;
			if (num > 0)
			{
				try
				{
					string text = attrValue.Substring(num);
					if (text.Length > "?ContentType=".Length && text.StartsWith("?ContentType=", StringComparison.Ordinal))
					{
						contentType = new ContentType(text.Substring("?ContentType=".Length));
					}
					result = PackUriHelper.ValidatePartUri(new Uri(attrValue.Substring(0, num), UriKind.Relative));
				}
				catch (ArgumentException innerException)
				{
					throw new XmlException(SR.Get("PartReferenceUriMalformed"), innerException);
				}
			}
			if (contentType.ToString().Length <= 0)
			{
				throw new XmlException(SR.Get("PartReferenceUriMalformed"));
			}
			return result;
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x0003B844 File Offset: 0x00039E44
		private static XmlNode GenerateRelationshipSigningReference(PackageDigitalSignatureManager manager, XmlDocument xDoc, HashAlgorithm hashAlgorithm, Uri relationshipPartName, IEnumerable<PackageRelationshipSelector> relationshipSelectors)
		{
			string text = PackagingUtilities.RelationshipPartContentType.ToString();
			XmlElement xmlElement = xDoc.CreateElement(XTable.Get(XTable.ID.ReferenceTagName), "http://www.w3.org/2000/09/xmldsig#");
			string str;
			if (PackUriHelper.ComparePartUri(relationshipPartName, MS.Internal.IO.Packaging.Extensions.PackageRelationship.ContainerRelationshipPartName) == 0)
			{
				str = MS.Internal.IO.Packaging.Extensions.PackageRelationship.ContainerRelationshipPartName.ToString();
			}
			else
			{
				str = PackUriHelper.GetStringForPartUri(relationshipPartName);
			}
			XmlAttribute xmlAttribute = xDoc.CreateAttribute(XTable.Get(XTable.ID.UriAttrName));
			xmlAttribute.Value = str + "?ContentType=" + text;
			xmlElement.Attributes.Append(xmlAttribute);
			XmlElement xmlElement2 = xDoc.CreateElement(XTable.Get(XTable.ID.TransformsTagName), "http://www.w3.org/2000/09/xmldsig#");
			string namespaceURI = XTable.Get(XTable.ID.OpcSignatureNamespace);
			string prefix = XTable.Get(XTable.ID.OpcSignatureNamespacePrefix);
			XmlElement xmlElement3 = xDoc.CreateElement(XTable.Get(XTable.ID.TransformTagName), "http://www.w3.org/2000/09/xmldsig#");
			XmlAttribute xmlAttribute2 = xDoc.CreateAttribute(XTable.Get(XTable.ID.AlgorithmAttrName));
			xmlAttribute2.Value = XTable.Get(XTable.ID.RelationshipsTransformName);
			xmlElement3.Attributes.Append(xmlAttribute2);
			foreach (PackageRelationshipSelector packageRelationshipSelector in relationshipSelectors)
			{
				PackageRelationshipSelectorType selectorType = packageRelationshipSelector.SelectorType;
				if (selectorType != PackageRelationshipSelectorType.Id)
				{
					if (selectorType != PackageRelationshipSelectorType.Type)
					{
						Invariant.Assert(false, "This option should never be executed");
					}
					else
					{
						XmlNode xmlNode = xDoc.CreateElement(prefix, XTable.Get(XTable.ID.RelationshipsGroupReferenceTagName), namespaceURI);
						XmlAttribute xmlAttribute3 = xDoc.CreateAttribute(XTable.Get(XTable.ID.SourceTypeAttrName));
						xmlAttribute3.Value = packageRelationshipSelector.SelectionCriteria;
						xmlNode.Attributes.Append(xmlAttribute3);
						xmlElement3.AppendChild(xmlNode);
					}
				}
				else
				{
					XmlNode xmlNode2 = xDoc.CreateElement(prefix, XTable.Get(XTable.ID.RelationshipReferenceTagName), namespaceURI);
					XmlAttribute xmlAttribute4 = xDoc.CreateAttribute(XTable.Get(XTable.ID.SourceIdAttrName));
					xmlAttribute4.Value = packageRelationshipSelector.SelectionCriteria;
					xmlNode2.Attributes.Append(xmlAttribute4);
					xmlElement3.AppendChild(xmlNode2);
				}
			}
			xmlElement2.AppendChild(xmlElement3);
			string text2 = null;
			if (manager.TransformMapping.ContainsKey(text))
			{
				text2 = manager.TransformMapping[text];
				if (text2 == null || text2.Length == 0 || !XmlDigitalSignatureProcessor.IsValidXmlCanonicalizationTransform(text2))
				{
					throw new InvalidOperationException(SR.Get("UnsupportedTransformAlgorithm"));
				}
				xmlElement3 = xDoc.CreateElement(XTable.Get(XTable.ID.TransformTagName), "http://www.w3.org/2000/09/xmldsig#");
				xmlAttribute2 = xDoc.CreateAttribute(XTable.Get(XTable.ID.AlgorithmAttrName));
				xmlAttribute2.Value = text2;
				xmlElement3.Attributes.Append(xmlAttribute2);
				xmlElement2.AppendChild(xmlElement3);
			}
			xmlElement.AppendChild(xmlElement2);
			xmlElement.AppendChild(XmlSignatureManifest.GenerateDigestMethod(manager, xDoc));
			using (Stream stream = XmlDigitalSignatureProcessor.GenerateRelationshipNodeStream(XmlSignatureManifest.GetRelationships(manager, relationshipSelectors)))
			{
				xmlElement.AppendChild(XmlSignatureManifest.GenerateDigestValueNode(xDoc, hashAlgorithm, stream, text2));
			}
			return xmlElement;
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x0003BB00 File Offset: 0x0003A100
		private static XmlNode GeneratePartSigningReference(PackageDigitalSignatureManager manager, XmlDocument xDoc, HashAlgorithm hashAlgorithm, Uri partName)
		{
			PackagePart part = manager.Package.GetPart(partName);
			XmlElement xmlElement = xDoc.CreateElement(XTable.Get(XTable.ID.ReferenceTagName), "http://www.w3.org/2000/09/xmldsig#");
			XmlAttribute xmlAttribute = xDoc.CreateAttribute(XTable.Get(XTable.ID.UriAttrName));
			xmlAttribute.Value = PackUriHelper.GetStringForPartUri(partName) + "?ContentType=" + part.ContentType;
			xmlElement.Attributes.Append(xmlAttribute);
			string text = string.Empty;
			if (manager.TransformMapping.ContainsKey(part.ContentType))
			{
				text = manager.TransformMapping[part.ContentType];
				XmlElement xmlElement2 = xDoc.CreateElement(XTable.Get(XTable.ID.TransformsTagName), "http://www.w3.org/2000/09/xmldsig#");
				XmlElement xmlElement3 = xDoc.CreateElement(XTable.Get(XTable.ID.TransformTagName), "http://www.w3.org/2000/09/xmldsig#");
				XmlAttribute xmlAttribute2 = xDoc.CreateAttribute(XTable.Get(XTable.ID.AlgorithmAttrName));
				xmlAttribute2.Value = text;
				xmlElement3.Attributes.Append(xmlAttribute2);
				xmlElement2.AppendChild(xmlElement3);
				xmlElement.AppendChild(xmlElement2);
			}
			xmlElement.AppendChild(XmlSignatureManifest.GenerateDigestMethod(manager, xDoc));
			using (Stream seekableStream = part.GetSeekableStream(FileMode.Open, FileAccess.Read))
			{
				xmlElement.AppendChild(XmlSignatureManifest.GenerateDigestValueNode(xDoc, hashAlgorithm, seekableStream, text));
			}
			return xmlElement;
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x0003BC38 File Offset: 0x0003A238
		private static XmlNode GenerateDigestMethod(PackageDigitalSignatureManager manager, XmlDocument xDoc)
		{
			XmlElement xmlElement = xDoc.CreateElement(XTable.Get(XTable.ID.DigestMethodTagName), "http://www.w3.org/2000/09/xmldsig#");
			XmlAttribute xmlAttribute = xDoc.CreateAttribute(XTable.Get(XTable.ID.AlgorithmAttrName));
			xmlAttribute.Value = manager.HashAlgorithm;
			xmlElement.Attributes.Append(xmlAttribute);
			return xmlElement;
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x0003BC80 File Offset: 0x0003A280
		private static XmlNode GenerateDigestValueNode(XmlDocument xDoc, HashAlgorithm hashAlgorithm, Stream s, string transformName)
		{
			XmlElement xmlElement = xDoc.CreateElement(XTable.Get(XTable.ID.DigestValueTagName), "http://www.w3.org/2000/09/xmldsig#");
			XmlText newChild = xDoc.CreateTextNode(XmlDigitalSignatureProcessor.GenerateDigestValue(s, transformName, hashAlgorithm));
			xmlElement.AppendChild(newChild);
			return xmlElement;
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x0003BCB8 File Offset: 0x0003A2B8
		private static IEnumerable<System.IO.Packaging.PackageRelationship> GetRelationships(PackageDigitalSignatureManager manager, IEnumerable<PackageRelationshipSelector> relationshipSelectorsWithSameSource)
		{
			SortedDictionary<string, System.IO.Packaging.PackageRelationship> sortedDictionary = new SortedDictionary<string, System.IO.Packaging.PackageRelationship>(StringComparer.Ordinal);
			foreach (PackageRelationshipSelector packageRelationshipSelector in relationshipSelectorsWithSameSource)
			{
				foreach (System.IO.Packaging.PackageRelationship packageRelationship in packageRelationshipSelector.Select(manager.Package))
				{
					if (!sortedDictionary.ContainsKey(packageRelationship.Id))
					{
						sortedDictionary.Add(packageRelationship.Id, packageRelationship);
					}
				}
			}
			return sortedDictionary.Values;
		}

		// Token: 0x04000CC0 RID: 3264
		private const string _contentTypeQueryStringPrefix = "?ContentType=";
	}
}
