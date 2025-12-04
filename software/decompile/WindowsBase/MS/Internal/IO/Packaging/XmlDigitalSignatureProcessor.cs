using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.IO.Packaging;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Windows;
using System.Xml;
using MS.Internal.IO.Packaging.Extensions;
using MS.Internal.WindowsBase;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x020000CC RID: 204
	internal class XmlDigitalSignatureProcessor
	{
		// Token: 0x0600064B RID: 1611 RVA: 0x00039E58 File Offset: 0x00038458
		internal XmlDigitalSignatureProcessor(PackageDigitalSignatureManager manager, PackagePart signaturePart, PackageDigitalSignature packageSignature) : this(manager, signaturePart)
		{
			this._signature = packageSignature;
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x00039E69 File Offset: 0x00038469
		internal static PackageDigitalSignature Sign(PackageDigitalSignatureManager manager, PackagePart signaturePart, IEnumerable<Uri> parts, IEnumerable<PackageRelationshipSelector> relationshipSelectors, X509Certificate2 signer, string signatureId, bool embedCertificate, IEnumerable<DataObject> signatureObjects, IEnumerable<Reference> objectReferences)
		{
			return new XmlDigitalSignatureProcessor(manager, signaturePart).Sign(parts, relationshipSelectors, signer, signatureId, embedCertificate, signatureObjects, objectReferences);
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x00039E83 File Offset: 0x00038483
		internal bool Verify()
		{
			return this.Verify(this.Signer);
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x00039E94 File Offset: 0x00038494
		internal bool Verify(X509Certificate2 signer)
		{
			Invariant.Assert(signer != null);
			SignedXml signedXml = this.EnsureXmlSignatureParsed();
			bool flag = false;
			this.ValidateReferences(signedXml.SignedInfo.References, true);
			flag = signedXml.CheckSignature(signer, true);
			if (flag)
			{
				HashAlgorithm hashAlgorithm = null;
				string text = string.Empty;
				try
				{
					try
					{
						this.ParsePackageDataObject();
					}
					catch (XmlException)
					{
						return false;
					}
					foreach (PartManifestEntry partEntry in this._partEntryManifest)
					{
						Stream stream;
						if (partEntry.IsRelationshipEntry)
						{
							stream = this.GetRelationshipStream(partEntry);
						}
						else
						{
							PackagePart part = this._manager.Package.GetPart(partEntry.Uri);
							if (string.CompareOrdinal(partEntry.ContentType.OriginalString, part.ValidatedContentType().OriginalString) != 0)
							{
								flag = false;
								break;
							}
							stream = part.GetSeekableStream(FileMode.Open, FileAccess.Read);
						}
						using (stream)
						{
							if ((hashAlgorithm != null && !hashAlgorithm.CanReuseTransform) || string.CompareOrdinal(partEntry.HashAlgorithm, text) != 0)
							{
								if (hashAlgorithm != null)
								{
									((IDisposable)hashAlgorithm).Dispose();
								}
								text = partEntry.HashAlgorithm;
								hashAlgorithm = XmlDigitalSignatureProcessor.GetHashAlgorithm(text);
								if (hashAlgorithm == null)
								{
									flag = false;
									break;
								}
							}
							if (string.CompareOrdinal(XmlDigitalSignatureProcessor.GenerateDigestValue(stream, partEntry.Transforms, hashAlgorithm), partEntry.HashValue) != 0)
							{
								flag = false;
								break;
							}
						}
					}
				}
				finally
				{
					if (hashAlgorithm != null)
					{
						((IDisposable)hashAlgorithm).Dispose();
					}
				}
				return flag;
			}
			return flag;
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x0003A064 File Offset: 0x00038664
		internal List<string> GetPartTransformList(Uri partName)
		{
			this.ParsePackageDataObject();
			List<string> list = null;
			foreach (PartManifestEntry partManifestEntry in this._partEntryManifest)
			{
				if (PackUriHelper.ComparePartUri(partManifestEntry.Uri, partName) == 0)
				{
					list = partManifestEntry.Transforms;
					break;
				}
			}
			if (list == null)
			{
				list = new List<string>();
			}
			return list;
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000650 RID: 1616 RVA: 0x0003A0DC File Offset: 0x000386DC
		internal static ContentType ContentType
		{
			get
			{
				return XmlDigitalSignatureProcessor._xmlSignaturePartType;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000651 RID: 1617 RVA: 0x0003A0E3 File Offset: 0x000386E3
		internal PackagePart SignaturePart
		{
			get
			{
				return this._signaturePart;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000652 RID: 1618 RVA: 0x0003A0EB File Offset: 0x000386EB
		internal List<Uri> PartManifest
		{
			get
			{
				this.ParsePackageDataObject();
				return this._partManifest;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000653 RID: 1619 RVA: 0x0003A0F9 File Offset: 0x000386F9
		internal List<PackageRelationshipSelector> RelationshipManifest
		{
			get
			{
				this.ParsePackageDataObject();
				return this._relationshipManifest;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000654 RID: 1620 RVA: 0x0003A108 File Offset: 0x00038708
		internal X509Certificate2 Signer
		{
			get
			{
				if (this._certificate == null)
				{
					if (this.PackageSignature.GetCertificatePart() != null)
					{
						this._certificate = this.PackageSignature.GetCertificatePart().GetCertificate();
					}
					else if (this._lookForEmbeddedCert)
					{
						IEnumerator enumerator = this.EnsureXmlSignatureParsed().KeyInfo.GetEnumerator(typeof(KeyInfoX509Data));
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							using (IEnumerator enumerator2 = ((KeyInfoX509Data)obj).Certificates.GetEnumerator())
							{
								if (enumerator2.MoveNext())
								{
									X509Certificate2 certificate = (X509Certificate2)enumerator2.Current;
									this._certificate = certificate;
								}
							}
							if (this._certificate != null)
							{
								break;
							}
						}
						this._lookForEmbeddedCert = false;
					}
				}
				return this._certificate;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000655 RID: 1621 RVA: 0x0003A1E4 File Offset: 0x000387E4
		internal byte[] SignatureValue
		{
			get
			{
				return this.EnsureXmlSignatureParsed().SignatureValue;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000656 RID: 1622 RVA: 0x0003A1F1 File Offset: 0x000387F1
		// (set) Token: 0x06000657 RID: 1623 RVA: 0x0003A1FE File Offset: 0x000387FE
		internal Signature Signature
		{
			get
			{
				return this.EnsureXmlSignatureParsed().Signature;
			}
			set
			{
				this.UpdatePartFromSignature(value);
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000658 RID: 1624 RVA: 0x0003A207 File Offset: 0x00038807
		internal PackageDigitalSignature PackageSignature
		{
			get
			{
				return this._signature;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x0003A20F File Offset: 0x0003880F
		internal DateTime SigningTime
		{
			get
			{
				this.ParsePackageDataObject();
				return this._signingTime;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600065A RID: 1626 RVA: 0x0003A21D File Offset: 0x0003881D
		internal string TimeFormat
		{
			get
			{
				this.ParsePackageDataObject();
				return this._signingTimeFormat;
			}
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x0003A22C File Offset: 0x0003882C
		internal static string GenerateDigestValue(Stream s, string transformName, HashAlgorithm hashAlgorithm)
		{
			List<string> list = null;
			if (transformName != null)
			{
				list = new List<string>(1);
				list.Add(transformName);
			}
			return XmlDigitalSignatureProcessor.GenerateDigestValue(s, list, hashAlgorithm);
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x0003A254 File Offset: 0x00038854
		internal static string GenerateDigestValue(Stream s, List<string> transforms, HashAlgorithm hashAlgorithm)
		{
			s.Seek(0L, SeekOrigin.Begin);
			Stream stream = new IgnoreFlushAndCloseStream(s);
			List<Stream> list = null;
			if (transforms != null)
			{
				list = new List<Stream>(transforms.Count);
				list.Add(stream);
				foreach (string text in transforms)
				{
					if (text.Length != 0 && string.CompareOrdinal(text, XTable.Get(XTable.ID.RelationshipsTransformName)) != 0)
					{
						Transform transform = XmlDigitalSignatureProcessor.StringToTransform(text);
						if (transform == null)
						{
							throw new XmlException(SR.Get("UnsupportedTransformAlgorithm"));
						}
						stream = XmlDigitalSignatureProcessor.TransformXml(transform, stream);
						list.Add(stream);
					}
				}
			}
			string result = Convert.ToBase64String(XmlDigitalSignatureProcessor.HashStream(hashAlgorithm, stream));
			if (list != null)
			{
				foreach (Stream stream2 in list)
				{
					stream2.Close();
				}
			}
			return result;
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x0003A354 File Offset: 0x00038954
		internal static Stream GenerateRelationshipNodeStream(IEnumerable<System.IO.Packaging.PackageRelationship> relationships)
		{
			Stream stream = new MemoryStream();
			using (XmlTextWriter xmlTextWriter = new XmlTextWriter(new IgnoreFlushAndCloseStream(stream), Encoding.UTF8))
			{
				xmlTextWriter.WriteStartElement(XTable.Get(XTable.ID.RelationshipsTagName), PackagingUtilities.RelationshipNamespaceUri);
				InternalRelationshipCollection.WriteRelationshipsAsXml(xmlTextWriter, relationships, true, false);
				xmlTextWriter.WriteEndElement();
			}
			return stream;
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x0003A3B8 File Offset: 0x000389B8
		internal static HashAlgorithm GetHashAlgorithm(string hashAlgorithmName)
		{
			object obj = CryptoConfig.CreateFromName(hashAlgorithmName);
			HashAlgorithm hashAlgorithm = obj as HashAlgorithm;
			if (hashAlgorithm == null && obj != null)
			{
				IDisposable disposable = obj as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
			return hashAlgorithm;
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x0003A3E8 File Offset: 0x000389E8
		private static Transform StringToTransform(string transformName)
		{
			Invariant.Assert(transformName != null);
			if (string.CompareOrdinal(transformName, "http://www.w3.org/TR/2001/REC-xml-c14n-20010315") == 0)
			{
				return new XmlDsigC14NTransform();
			}
			if (string.CompareOrdinal(transformName, "http://www.w3.org/TR/2001/REC-xml-c14n-20010315#WithComments") == 0)
			{
				return new XmlDsigC14NWithCommentsTransform();
			}
			return null;
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x0003A41A File Offset: 0x00038A1A
		internal static bool IsValidXmlCanonicalizationTransform(string transformName)
		{
			Invariant.Assert(transformName != null);
			return string.CompareOrdinal(transformName, "http://www.w3.org/TR/2001/REC-xml-c14n-20010315") == 0 || string.CompareOrdinal(transformName, "http://www.w3.org/TR/2001/REC-xml-c14n-20010315#WithComments") == 0;
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x0003A444 File Offset: 0x00038A44
		private SignedXml EnsureXmlSignatureParsed()
		{
			if (this._signedXml == null)
			{
				this._signedXml = new CustomSignedXml();
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.PreserveWhitespace = true;
				using (Stream seekableStream = this.SignaturePart.GetSeekableStream())
				{
					using (XmlTextReader xmlTextReader = new XmlTextReader(seekableStream))
					{
						xmlTextReader.ProhibitDtd = true;
						PackagingUtilities.PerformInitailReadAndVerifyEncoding(xmlTextReader);
						xmlDocument.Load(xmlTextReader);
						XmlNodeList childNodes = xmlDocument.ChildNodes;
						if (childNodes == null || childNodes.Count == 0 || childNodes.Count > 2)
						{
							throw new XmlException(SR.Get("PackageSignatureCorruption"));
						}
						XmlNode xmlNode = childNodes[0];
						if (childNodes.Count == 2)
						{
							if (childNodes[0].NodeType != XmlNodeType.XmlDeclaration)
							{
								throw new XmlException(SR.Get("PackageSignatureCorruption"));
							}
							xmlNode = childNodes[1];
						}
						if (xmlNode.NodeType != XmlNodeType.Element || string.CompareOrdinal(xmlNode.NamespaceURI, "http://www.w3.org/2000/09/xmldsig#") != 0 || string.CompareOrdinal(xmlNode.LocalName, XTable.Get(XTable.ID.SignatureTagName)) != 0)
						{
							throw new XmlException(SR.Get("PackageSignatureCorruption"));
						}
						this._signedXml.LoadXml((XmlElement)xmlNode);
					}
				}
			}
			if (!XmlDigitalSignatureProcessor.IsValidXmlCanonicalizationTransform(this._signedXml.SignedInfo.CanonicalizationMethod))
			{
				throw new XmlException(SR.Get("UnsupportedCanonicalizationMethod"));
			}
			if (this._signedXml.Signature.Id != null)
			{
				try
				{
					XmlConvert.VerifyNCName(this._signedXml.Signature.Id);
				}
				catch (XmlException)
				{
					throw new XmlException(SR.Get("PackageSignatureCorruption"));
				}
			}
			return this._signedXml;
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x0003A5FC File Offset: 0x00038BFC
		private XmlDigitalSignatureProcessor(PackageDigitalSignatureManager manager, PackagePart signaturePart)
		{
			Invariant.Assert(manager != null);
			Invariant.Assert(signaturePart != null);
			this._signaturePart = signaturePart;
			this._manager = manager;
			this._lookForEmbeddedCert = true;
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x0003A62C File Offset: 0x00038C2C
		private PackageDigitalSignature Sign(IEnumerable<Uri> parts, IEnumerable<PackageRelationshipSelector> relationshipSelectors, X509Certificate2 signer, string signatureId, bool embedCertificate, IEnumerable<DataObject> signatureObjects, IEnumerable<Reference> objectReferences)
		{
			this._hashAlgorithmName = this._manager.HashAlgorithm;
			if (this._manager.CertificateOption == CertificateEmbeddingOption.NotEmbedded)
			{
				this._lookForEmbeddedCert = false;
			}
			else
			{
				this._certificate = signer;
			}
			AsymmetricAlgorithm asymmetricAlgorithm = null;
			if (signer.HasPrivateKey)
			{
				asymmetricAlgorithm = XmlDigitalSignatureProcessor.GetPrivateKey(signer);
			}
			else
			{
				asymmetricAlgorithm = XmlDigitalSignatureProcessor.GetPrivateKeyForSigning(signer);
			}
			try
			{
				this._signedXml = new CustomSignedXml();
				this._signedXml.SigningKey = asymmetricAlgorithm;
				this._signedXml.Signature.Id = signatureId;
				if (BaseCompatibilityPreferences.MatchPackageSignatureMethodToPackagePartDigestMethod)
				{
					this._signedXml.SignedInfo.SignatureMethod = this.SelectSignatureMethod(asymmetricAlgorithm);
				}
				bool flag = this._signedXml.SignedInfo.SignatureMethod != null;
				if (embedCertificate)
				{
					this._signedXml.KeyInfo = this.GenerateKeyInfo(asymmetricAlgorithm, signer);
				}
				using (HashAlgorithm hashAlgorithm = XmlDigitalSignatureProcessor.GetHashAlgorithm(this._hashAlgorithmName))
				{
					if (hashAlgorithm == null)
					{
						throw new InvalidOperationException(SR.Get("UnsupportedHashAlgorithm"));
					}
					this._signedXml.AddObject(this.GenerateObjectTag(hashAlgorithm, parts, relationshipSelectors, signatureId));
				}
				Reference reference = new Reference(XTable.Get(XTable.ID.OpcLinkAttrValue));
				reference.Type = XTable.Get(XTable.ID.W3CSignatureNamespaceRoot) + "Object";
				reference.DigestMethod = this._hashAlgorithmName;
				this._signedXml.AddReference(reference);
				this.AddCustomObjectTags(signatureObjects, objectReferences);
				SignedXml signedXml = this._signedXml;
				try
				{
					signedXml.ComputeSignature();
				}
				catch (CryptographicException obj) when (flag)
				{
					BaseCompatibilityPreferences.MatchPackageSignatureMethodToPackagePartDigestMethod = false;
					signedXml.SignedInfo.SignatureMethod = null;
					signedXml.ComputeSignature();
				}
				this.UpdatePartFromSignature(this._signedXml.Signature);
			}
			finally
			{
				if (asymmetricAlgorithm != null)
				{
					((IDisposable)asymmetricAlgorithm).Dispose();
				}
			}
			this._signature = new PackageDigitalSignature(this._manager, this);
			return this._signature;
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x0003A840 File Offset: 0x00038E40
		private string SelectSignatureMethod(AsymmetricAlgorithm key)
		{
			string result = null;
			if (key is RSA)
			{
				XmlDigitalSignatureProcessor._rsaSigMethodLookup.TryGetValue(this._manager.HashAlgorithm, out result);
			}
			return result;
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x0003A870 File Offset: 0x00038E70
		private static AsymmetricAlgorithm GetPrivateKey(X509Certificate2 cert)
		{
			AsymmetricAlgorithm asymmetricAlgorithm = cert.GetRSAPrivateKey();
			if (asymmetricAlgorithm != null)
			{
				return asymmetricAlgorithm;
			}
			asymmetricAlgorithm = cert.GetDSAPrivateKey();
			if (asymmetricAlgorithm != null)
			{
				return asymmetricAlgorithm;
			}
			asymmetricAlgorithm = cert.GetECDsaPrivateKey();
			if (asymmetricAlgorithm != null)
			{
				return asymmetricAlgorithm;
			}
			return cert.PrivateKey;
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x0003A8A8 File Offset: 0x00038EA8
		private Stream GetRelationshipStream(PartManifestEntry partEntry)
		{
			SortedDictionary<string, System.IO.Packaging.PackageRelationship> sortedDictionary = new SortedDictionary<string, System.IO.Packaging.PackageRelationship>(StringComparer.Ordinal);
			foreach (PackageRelationshipSelector packageRelationshipSelector in partEntry.RelationshipSelectors)
			{
				foreach (System.IO.Packaging.PackageRelationship packageRelationship in packageRelationshipSelector.Select(this._manager.Package))
				{
					if (!sortedDictionary.ContainsKey(packageRelationship.Id))
					{
						sortedDictionary.Add(packageRelationship.Id, packageRelationship);
					}
				}
			}
			return XmlDigitalSignatureProcessor.GenerateRelationshipNodeStream(sortedDictionary.Values);
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x0003A96C File Offset: 0x00038F6C
		private void AddCustomObjectTags(IEnumerable<DataObject> signatureObjects, IEnumerable<Reference> objectReferences)
		{
			Invariant.Assert(this._signedXml != null);
			if (objectReferences != null)
			{
				this.ValidateReferences(objectReferences, false);
				foreach (Reference reference in objectReferences)
				{
					reference.DigestMethod = this._hashAlgorithmName;
					this._signedXml.AddReference(reference);
				}
			}
			if (signatureObjects != null)
			{
				foreach (DataObject dataObject in signatureObjects)
				{
					this._signedXml.AddObject(dataObject);
				}
			}
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x0003AA20 File Offset: 0x00039020
		private void UpdatePartFromSignature(Signature sig)
		{
			using (Stream seekableStream = this.SignaturePart.GetSeekableStream(FileMode.Create, FileAccess.Write))
			{
				using (XmlTextWriter xmlTextWriter = new XmlTextWriter(seekableStream, Encoding.UTF8))
				{
					xmlTextWriter.WriteStartDocument(true);
					sig.GetXml().WriteTo(xmlTextWriter);
					xmlTextWriter.WriteEndDocument();
				}
			}
			this._signedXml = null;
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x0003AA9C File Offset: 0x0003909C
		private static byte[] HashStream(HashAlgorithm hashAlgorithm, Stream s)
		{
			s.Seek(0L, SeekOrigin.Begin);
			hashAlgorithm.Initialize();
			return hashAlgorithm.ComputeHash(s);
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x0003AAB5 File Offset: 0x000390B5
		private static Stream TransformXml(Transform xForm, object source)
		{
			xForm.LoadInput(source);
			return (Stream)xForm.GetOutput();
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x0003AACC File Offset: 0x000390CC
		private void ParsePackageDataObject()
		{
			if (!this._dataObjectParsed)
			{
				this.EnsureXmlSignatureParsed();
				XmlNodeList data = this.GetPackageDataObject().Data;
				if (data.Count != 2)
				{
					throw new XmlException(SR.Get("XmlSignatureParseError"));
				}
				XmlReader xmlReader = new XmlNodeReader(data[0].ParentNode);
				xmlReader.Read();
				if (string.CompareOrdinal(xmlReader.NamespaceURI, "http://www.w3.org/2000/09/xmldsig#") != 0)
				{
					throw new XmlException(SR.Get("XmlSignatureParseError"));
				}
				string strB = XTable.Get(XTable.ID.SignaturePropertiesTagName);
				string strB2 = XTable.Get(XTable.ID.ManifestTagName);
				bool flag = false;
				bool flag2 = false;
				while (xmlReader.Read() && xmlReader.NodeType == XmlNodeType.Element)
				{
					if (xmlReader.MoveToContent() == XmlNodeType.Element && string.CompareOrdinal(xmlReader.NamespaceURI, "http://www.w3.org/2000/09/xmldsig#") == 0 && xmlReader.Depth == 1)
					{
						if (!flag && string.CompareOrdinal(xmlReader.LocalName, strB) == 0)
						{
							flag = true;
							this._signingTime = XmlSignatureProperties.ParseSigningTime(xmlReader, this._signedXml.Signature.Id, out this._signingTimeFormat);
							continue;
						}
						if (!flag2 && string.CompareOrdinal(xmlReader.LocalName, strB2) == 0)
						{
							flag2 = true;
							XmlSignatureManifest.ParseManifest(this._manager, xmlReader, out this._partManifest, out this._partEntryManifest, out this._relationshipManifest);
							continue;
						}
					}
					throw new XmlException(SR.Get("XmlSignatureParseError"));
				}
				if (!flag || !flag2)
				{
					throw new XmlException(SR.Get("XmlSignatureParseError"));
				}
				this._dataObjectParsed = true;
			}
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x0003AC38 File Offset: 0x00039238
		private DataObject GetPackageDataObject()
		{
			this.EnsureXmlSignatureParsed();
			string strB = XTable.Get(XTable.ID.OpcAttrValue);
			DataObject dataObject = null;
			foreach (object obj in this._signedXml.Signature.ObjectList)
			{
				DataObject dataObject2 = (DataObject)obj;
				if (string.CompareOrdinal(dataObject2.Id, strB) == 0)
				{
					if (dataObject != null)
					{
						throw new XmlException(SR.Get("SignatureObjectIdMustBeUnique"));
					}
					dataObject = dataObject2;
				}
			}
			if (dataObject != null)
			{
				return dataObject;
			}
			throw new XmlException(SR.Get("PackageSignatureObjectTagRequired"));
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x0003ACE0 File Offset: 0x000392E0
		private KeyInfo GenerateKeyInfo(AsymmetricAlgorithm key, X509Certificate2 signer)
		{
			KeyInfo keyInfo = new KeyInfo();
			keyInfo.AddClause(new KeyInfoName
			{
				Value = signer.Subject
			});
			if (key is RSA)
			{
				keyInfo.AddClause(new RSAKeyValue((RSA)key));
			}
			else
			{
				if (!(key is DSA))
				{
					throw new ArgumentException(SR.Get("CertificateKeyTypeNotSupported"), "signer");
				}
				keyInfo.AddClause(new DSAKeyValue((DSA)key));
			}
			keyInfo.AddClause(new KeyInfoX509Data(signer));
			return keyInfo;
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x0003AD64 File Offset: 0x00039364
		private DataObject GenerateObjectTag(HashAlgorithm hashAlgorithm, IEnumerable<Uri> parts, IEnumerable<PackageRelationshipSelector> relationshipSelectors, string signatureId)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "root", "namespace"));
			xmlDocument.DocumentElement.AppendChild(XmlSignatureManifest.GenerateManifest(this._manager, xmlDocument, hashAlgorithm, parts, relationshipSelectors));
			xmlDocument.DocumentElement.AppendChild(XmlSignatureProperties.AssembleSignatureProperties(xmlDocument, DateTime.Now, this._manager.TimeFormat, signatureId));
			return new DataObject
			{
				Data = xmlDocument.DocumentElement.ChildNodes,
				Id = XTable.Get(XTable.ID.OpcAttrValue)
			};
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x0003ADF4 File Offset: 0x000393F4
		private static AsymmetricAlgorithm GetPrivateKeyForSigning(X509Certificate2 signer)
		{
			Invariant.Assert(!signer.HasPrivateKey);
			X509Store x509Store = new X509Store(StoreLocation.CurrentUser);
			try
			{
				x509Store.Open(OpenFlags.OpenExistingOnly);
				X509Certificate2Collection x509Certificate2Collection = x509Store.Certificates;
				x509Certificate2Collection = x509Certificate2Collection.Find(X509FindType.FindByThumbprint, signer.Thumbprint, true);
				if (x509Certificate2Collection.Count <= 0)
				{
					throw new CryptographicException(SR.Get("DigSigCannotLocateCertificate"));
				}
				if (x509Certificate2Collection.Count > 1)
				{
					throw new CryptographicException(SR.Get("DigSigDuplicateCertificate"));
				}
				signer = x509Certificate2Collection[0];
			}
			finally
			{
				x509Store.Close();
			}
			return XmlDigitalSignatureProcessor.GetPrivateKey(signer);
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x0003AE90 File Offset: 0x00039490
		private void ValidateReferences(IEnumerable references, bool allowPackageSpecificReferences)
		{
			bool flag = false;
			foreach (object obj in references)
			{
				Reference reference = (Reference)obj;
				if (!reference.Uri.StartsWith("#", StringComparison.Ordinal))
				{
					throw new XmlException(SR.Get("InvalidUriAttribute"));
				}
				if (string.CompareOrdinal(reference.Uri, XTable.Get(XTable.ID.OpcLinkAttrValue)) == 0)
				{
					if (!allowPackageSpecificReferences)
					{
						throw new ArgumentException(SR.Get("PackageSpecificReferenceTagMustBeUnique"));
					}
					if (flag)
					{
						throw new XmlException(SR.Get("MoreThanOnePackageSpecificReference"));
					}
					flag = true;
				}
				TransformChain transformChain = reference.TransformChain;
				for (int i = 0; i < transformChain.Count; i++)
				{
					if (!XmlDigitalSignatureProcessor.IsValidXmlCanonicalizationTransform(transformChain[i].Algorithm))
					{
						throw new XmlException(SR.Get("UnsupportedTransformAlgorithm"));
					}
				}
			}
			if (allowPackageSpecificReferences && !flag)
			{
				throw new XmlException(SR.Get("PackageSignatureReferenceTagRequired"));
			}
		}

		// Token: 0x04000CB1 RID: 3249
		private PackagePart _signaturePart;

		// Token: 0x04000CB2 RID: 3250
		private X509Certificate2 _certificate;

		// Token: 0x04000CB3 RID: 3251
		private bool _lookForEmbeddedCert;

		// Token: 0x04000CB4 RID: 3252
		private PackageDigitalSignatureManager _manager;

		// Token: 0x04000CB5 RID: 3253
		private PackageDigitalSignature _signature;

		// Token: 0x04000CB6 RID: 3254
		private SignedXml _signedXml;

		// Token: 0x04000CB7 RID: 3255
		private string _hashAlgorithmName;

		// Token: 0x04000CB8 RID: 3256
		private bool _dataObjectParsed;

		// Token: 0x04000CB9 RID: 3257
		private DateTime _signingTime;

		// Token: 0x04000CBA RID: 3258
		private string _signingTimeFormat;

		// Token: 0x04000CBB RID: 3259
		private List<Uri> _partManifest;

		// Token: 0x04000CBC RID: 3260
		private List<PartManifestEntry> _partEntryManifest;

		// Token: 0x04000CBD RID: 3261
		private List<PackageRelationshipSelector> _relationshipManifest;

		// Token: 0x04000CBE RID: 3262
		private static readonly ContentType _xmlSignaturePartType = new ContentType("application/vnd.openxmlformats-package.digital-signature-xmlsignature+xml");

		// Token: 0x04000CBF RID: 3263
		private static readonly Dictionary<string, string> _rsaSigMethodLookup = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
		{
			{
				"http://www.w3.org/2001/04/xmlenc#sha256",
				"http://www.w3.org/2001/04/xmldsig-more#rsa-sha256"
			},
			{
				"http://www.w3.org/2001/04/xmldsig-more#sha384",
				"http://www.w3.org/2001/04/xmldsig-more#rsa-sha384"
			},
			{
				"http://www.w3.org/2001/04/xmlenc#sha512",
				"http://www.w3.org/2001/04/xmldsig-more#rsa-sha512"
			}
		};
	}
}
