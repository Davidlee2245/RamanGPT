using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Xml;
using MS.Internal;
using MS.Internal.IO.Packaging;
using MS.Internal.IO.Packaging.Extensions;
using MS.Internal.WindowsBase;

namespace System.IO.Packaging
{
	// Token: 0x02000120 RID: 288
	public sealed class PackageDigitalSignatureManager
	{
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060009BE RID: 2494 RVA: 0x00047504 File Offset: 0x00045B04
		// (remove) Token: 0x060009BF RID: 2495 RVA: 0x0004753C File Offset: 0x00045B3C
		public event InvalidSignatureEventHandler InvalidSignatureEvent;

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060009C0 RID: 2496 RVA: 0x00047571 File Offset: 0x00045B71
		public bool IsSigned
		{
			get
			{
				this.EnsureSignatures();
				return this._signatures.Count > 0;
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060009C1 RID: 2497 RVA: 0x00047587 File Offset: 0x00045B87
		public ReadOnlyCollection<PackageDigitalSignature> Signatures
		{
			get
			{
				this.EnsureSignatures();
				if (this._signatureList == null)
				{
					this._signatureList = new ReadOnlyCollection<PackageDigitalSignature>(this._signatures);
				}
				return this._signatureList;
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060009C2 RID: 2498 RVA: 0x000475AE File Offset: 0x00045BAE
		public Dictionary<string, string> TransformMapping
		{
			get
			{
				return this._transformDictionary;
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060009C3 RID: 2499 RVA: 0x000475B6 File Offset: 0x00045BB6
		// (set) Token: 0x060009C4 RID: 2500 RVA: 0x000475BE File Offset: 0x00045BBE
		public IntPtr ParentWindow
		{
			get
			{
				return this._parentWindow;
			}
			set
			{
				this._parentWindow = value;
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060009C5 RID: 2501 RVA: 0x000475C7 File Offset: 0x00045BC7
		// (set) Token: 0x060009C6 RID: 2502 RVA: 0x000475CF File Offset: 0x00045BCF
		public string HashAlgorithm
		{
			get
			{
				return this._hashAlgorithmString;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value == string.Empty)
				{
					throw new ArgumentException(SR.Get("UnsupportedHashAlgorithm"), "value");
				}
				this._hashAlgorithmString = value;
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060009C7 RID: 2503 RVA: 0x00047608 File Offset: 0x00045C08
		// (set) Token: 0x060009C8 RID: 2504 RVA: 0x00047610 File Offset: 0x00045C10
		public CertificateEmbeddingOption CertificateOption
		{
			get
			{
				return this._certificateEmbeddingOption;
			}
			set
			{
				if (value < CertificateEmbeddingOption.InCertificatePart || value > CertificateEmbeddingOption.NotEmbedded)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._certificateEmbeddingOption = value;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060009C9 RID: 2505 RVA: 0x0004762C File Offset: 0x00045C2C
		// (set) Token: 0x060009CA RID: 2506 RVA: 0x00047634 File Offset: 0x00045C34
		public string TimeFormat
		{
			get
			{
				return this._signatureTimeFormat;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (XmlSignatureProperties.LegalFormat(value))
				{
					this._signatureTimeFormat = value;
					return;
				}
				throw new FormatException(SR.Get("BadSignatureTimeFormatString"));
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060009CB RID: 2507 RVA: 0x00047663 File Offset: 0x00045C63
		public Uri SignatureOrigin
		{
			get
			{
				this.OriginPartExists();
				return this._originPartName;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x060009CC RID: 2508 RVA: 0x00047672 File Offset: 0x00045C72
		public static string SignatureOriginRelationshipType
		{
			get
			{
				return PackageDigitalSignatureManager._originRelationshipType;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x060009CD RID: 2509 RVA: 0x00047679 File Offset: 0x00045C79
		public static string DefaultHashAlgorithm
		{
			get
			{
				if (!BaseAppContextSwitches.UseSha1AsDefaultHashAlgorithmForDigitalSignatures)
				{
					return PackageDigitalSignatureManager._defaultHashAlgorithm;
				}
				return "http://www.w3.org/2000/09/xmldsig#sha1";
			}
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x00047690 File Offset: 0x00045C90
		public PackageDigitalSignatureManager(Package package)
		{
			if (package == null)
			{
				throw new ArgumentNullException("package");
			}
			this._parentWindow = IntPtr.Zero;
			this._container = package;
			this._transformDictionary = new Dictionary<string, string>(4);
			this._transformDictionary[PackagingUtilities.RelationshipPartContentType.ToString()] = "http://www.w3.org/TR/2001/REC-xml-c14n-20010315";
			this._transformDictionary[XmlDigitalSignatureProcessor.ContentType.ToString()] = "http://www.w3.org/TR/2001/REC-xml-c14n-20010315";
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x00047724 File Offset: 0x00045D24
		public PackageDigitalSignature Sign(IEnumerable<Uri> parts)
		{
			X509Certificate x509Certificate = PackageDigitalSignatureManager.PromptForSigningCertificate(this.ParentWindow);
			if (x509Certificate == null)
			{
				return null;
			}
			return this.Sign(parts, x509Certificate);
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x0004774A File Offset: 0x00045D4A
		public PackageDigitalSignature Sign(IEnumerable<Uri> parts, X509Certificate certificate)
		{
			return this.Sign(parts, certificate, null);
		}

		// Token: 0x060009D1 RID: 2513 RVA: 0x00047755 File Offset: 0x00045D55
		public PackageDigitalSignature Sign(IEnumerable<Uri> parts, X509Certificate certificate, IEnumerable<PackageRelationshipSelector> relationshipSelectors)
		{
			return this.Sign(parts, certificate, relationshipSelectors, XTable.Get(XTable.ID.OpcSignatureAttrValue));
		}

		// Token: 0x060009D2 RID: 2514 RVA: 0x00047766 File Offset: 0x00045D66
		public PackageDigitalSignature Sign(IEnumerable<Uri> parts, X509Certificate certificate, IEnumerable<PackageRelationshipSelector> relationshipSelectors, string signatureId)
		{
			if (parts == null && relationshipSelectors == null)
			{
				throw new ArgumentException(SR.Get("NothingToSign"));
			}
			return this.Sign(parts, certificate, relationshipSelectors, signatureId, null, null);
		}

		// Token: 0x060009D3 RID: 2515 RVA: 0x0004778C File Offset: 0x00045D8C
		public PackageDigitalSignature Sign(IEnumerable<Uri> parts, X509Certificate certificate, IEnumerable<PackageRelationshipSelector> relationshipSelectors, string signatureId, IEnumerable<DataObject> signatureObjects, IEnumerable<Reference> objectReferences)
		{
			if (this.ReadOnly)
			{
				throw new InvalidOperationException(SR.Get("CannotSignReadOnlyFile"));
			}
			this.VerifySignArguments(parts, certificate, relationshipSelectors, signatureId, signatureObjects, objectReferences);
			if (signatureId == null || signatureId == string.Empty)
			{
				signatureId = "packageSignature";
			}
			this.EnsureSignatures();
			Uri uri = this.GenerateSignaturePartName();
			if (this._container.PartExists(uri))
			{
				throw new ArgumentException(SR.Get("DuplicateSignature"));
			}
			this.OriginPart.CreateRelationship(uri, TargetMode.Internal, PackageDigitalSignatureManager._originToSignatureRelationshipType);
			this._container.Flush();
			this.VerifyPartsExist(parts);
			bool embedCertificate = this._certificateEmbeddingOption == CertificateEmbeddingOption.InSignaturePart;
			X509Certificate2 x509Certificate = certificate as X509Certificate2;
			if (x509Certificate == null)
			{
				x509Certificate = new X509Certificate2(certificate.Handle);
			}
			PackageDigitalSignature packageDigitalSignature = null;
			PackagePart packagePart = null;
			try
			{
				packagePart = this._container.CreatePart(uri, XmlDigitalSignatureProcessor.ContentType.ToString());
				packageDigitalSignature = XmlDigitalSignatureProcessor.Sign(this, packagePart, parts, relationshipSelectors, x509Certificate, signatureId, embedCertificate, signatureObjects, objectReferences);
			}
			catch (InvalidOperationException)
			{
				this.InternalRemoveSignature(uri, this._signatures.Count);
				this._container.Flush();
				throw;
			}
			catch (IOException)
			{
				this.InternalRemoveSignature(uri, this._signatures.Count);
				this._container.Flush();
				throw;
			}
			catch (CryptographicException)
			{
				this.InternalRemoveSignature(uri, this._signatures.Count);
				this._container.Flush();
				throw;
			}
			this._signatures.Add(packageDigitalSignature);
			if (this._certificateEmbeddingOption == CertificateEmbeddingOption.InCertificatePart)
			{
				Uri uri2 = PackUriHelper.CreatePartUri(new Uri(CertificatePart.PartNamePrefix + x509Certificate.SerialNumber + CertificatePart.PartNameExtension, UriKind.Relative));
				CertificatePart certificatePart = new CertificatePart(this._container, uri2);
				certificatePart.SetCertificate(x509Certificate);
				packagePart.CreateRelationship(uri2, TargetMode.Internal, CertificatePart.RelationshipType);
				packageDigitalSignature.SetCertificatePart(certificatePart);
			}
			this._container.Flush();
			return packageDigitalSignature;
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x00047974 File Offset: 0x00045F74
		public PackageDigitalSignature Countersign()
		{
			if (!this.IsSigned)
			{
				throw new InvalidOperationException(SR.Get("NoCounterSignUnsignedContainer"));
			}
			X509Certificate x509Certificate = PackageDigitalSignatureManager.PromptForSigningCertificate(this.ParentWindow);
			if (x509Certificate == null)
			{
				return null;
			}
			return this.Countersign(x509Certificate);
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x000479B4 File Offset: 0x00045FB4
		public PackageDigitalSignature Countersign(X509Certificate certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			if (!this.IsSigned)
			{
				throw new InvalidOperationException(SR.Get("NoCounterSignUnsignedContainer"));
			}
			List<Uri> list = new List<Uri>(this._signatures.Count);
			for (int i = 0; i < this._signatures.Count; i++)
			{
				list.Add(this._signatures[i].SignaturePart.Uri);
			}
			return this.Sign(list, certificate);
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x00047A34 File Offset: 0x00046034
		public PackageDigitalSignature Countersign(X509Certificate certificate, IEnumerable<Uri> signatures)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			if (signatures == null)
			{
				throw new ArgumentNullException("signatures");
			}
			if (!this.IsSigned)
			{
				throw new InvalidOperationException(SR.Get("NoCounterSignUnsignedContainer"));
			}
			foreach (Uri partUri in signatures)
			{
				if (!this._container.GetPart(partUri).ValidatedContentType().AreTypeAndSubTypeEqual(XmlDigitalSignatureProcessor.ContentType))
				{
					throw new ArgumentException(SR.Get("CanOnlyCounterSignSignatureParts", new object[]
					{
						signatures
					}));
				}
			}
			return this.Sign(signatures, certificate);
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x00047AE8 File Offset: 0x000460E8
		public VerifyResult VerifySignatures(bool exitOnFailure)
		{
			this.EnsureSignatures();
			VerifyResult result;
			if (this._signatures.Count == 0)
			{
				result = VerifyResult.NotSigned;
			}
			else
			{
				result = VerifyResult.Success;
				for (int i = 0; i < this._signatures.Count; i++)
				{
					VerifyResult verifyResult = this._signatures[i].Verify();
					if (verifyResult != VerifyResult.Success)
					{
						result = verifyResult;
						if (this.InvalidSignatureEvent != null)
						{
							this.InvalidSignatureEvent(this, new SignatureVerificationEventArgs(this._signatures[i], verifyResult));
						}
						if (exitOnFailure)
						{
							break;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x00047B68 File Offset: 0x00046168
		public void RemoveSignature(Uri signatureUri)
		{
			if (this.ReadOnly)
			{
				throw new InvalidOperationException(SR.Get("CannotRemoveSignatureFromReadOnlyFile"));
			}
			if (signatureUri == null)
			{
				throw new ArgumentNullException("signatureUri");
			}
			if (!this.IsSigned)
			{
				return;
			}
			int signatureIndex = this.GetSignatureIndex(signatureUri);
			if (signatureIndex < 0)
			{
				return;
			}
			try
			{
				this.InternalRemoveSignature(signatureUri, this._signatures.Count - 1);
				this._signatures[signatureIndex].Invalidate();
			}
			finally
			{
				this._signatures.RemoveAt(signatureIndex);
			}
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x00047BFC File Offset: 0x000461FC
		public void RemoveAllSignatures()
		{
			if (this.ReadOnly)
			{
				throw new InvalidOperationException(SR.Get("CannotRemoveSignatureFromReadOnlyFile"));
			}
			this.EnsureSignatures();
			try
			{
				for (int i = 0; i < this._signatures.Count; i++)
				{
					PackagePart signaturePart = this._signatures[i].SignaturePart;
					foreach (PackageRelationship packageRelationship in signaturePart.GetRelationshipsByType(CertificatePart.RelationshipType))
					{
						if (packageRelationship.TargetMode == TargetMode.Internal)
						{
							this._container.DeletePart(PackUriHelper.ResolvePartUri(packageRelationship.SourceUri, packageRelationship.TargetUri));
						}
					}
					this._container.DeletePart(signaturePart.Uri);
					this._signatures[i].Invalidate();
				}
				this.DeleteOriginPart();
			}
			finally
			{
				this._signatures.Clear();
			}
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x00047CFC File Offset: 0x000462FC
		public PackageDigitalSignature GetSignature(Uri signatureUri)
		{
			if (signatureUri == null)
			{
				throw new ArgumentNullException("signatureUri");
			}
			int signatureIndex = this.GetSignatureIndex(signatureUri);
			if (signatureIndex < 0)
			{
				return null;
			}
			return this._signatures[signatureIndex];
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x00047D38 File Offset: 0x00046338
		public static X509ChainStatusFlags VerifyCertificate(X509Certificate certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			X509ChainStatusFlags x509ChainStatusFlags = X509ChainStatusFlags.NoError;
			X509Chain x509Chain = new X509Chain();
			if (!x509Chain.Build(new X509Certificate2(certificate.Handle)))
			{
				X509ChainStatus[] chainStatus = x509Chain.ChainStatus;
				for (int i = 0; i < chainStatus.Length; i++)
				{
					x509ChainStatusFlags |= chainStatus[i].Status;
				}
			}
			return x509ChainStatusFlags;
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060009DC RID: 2524 RVA: 0x00047D93 File Offset: 0x00046393
		internal Package Package
		{
			get
			{
				return this._container;
			}
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x00047D9C File Offset: 0x0004639C
		internal static X509Certificate PromptForSigningCertificate(IntPtr hwndParent)
		{
			X509Certificate2 result = null;
			X509Store x509Store = new X509Store(StoreLocation.CurrentUser);
			x509Store.Open(OpenFlags.OpenExistingOnly);
			X509Certificate2Collection x509Certificate2Collection = x509Store.Certificates;
			x509Certificate2Collection = x509Certificate2Collection.Find(X509FindType.FindByTimeValid, DateTime.Now, true);
			x509Certificate2Collection = x509Certificate2Collection.Find(X509FindType.FindByKeyUsage, X509KeyUsageFlags.DigitalSignature, false);
			for (int i = x509Certificate2Collection.Count - 1; i >= 0; i--)
			{
				if (!x509Certificate2Collection[i].HasPrivateKey)
				{
					x509Certificate2Collection.RemoveAt(i);
				}
			}
			if (x509Certificate2Collection.Count > 0)
			{
				x509Certificate2Collection = X509Certificate2UI.SelectFromCollection(x509Certificate2Collection, SR.Get("CertSelectionDialogTitle"), SR.Get("CertSelectionDialogMessage"), X509SelectionFlag.SingleSelection, hwndParent);
				if (x509Certificate2Collection.Count > 0)
				{
					result = x509Certificate2Collection[0];
				}
			}
			return result;
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x00047E48 File Offset: 0x00046448
		private void VerifyPartsExist(IEnumerable<Uri> parts)
		{
			if (parts != null)
			{
				foreach (Uri partUri in parts)
				{
					if (!this._container.PartExists(partUri))
					{
						if (this._signatures.Count == 0)
						{
							this.DeleteOriginPart();
						}
						throw new ArgumentException(SR.Get("PartToSignMissing"), "parts");
					}
				}
			}
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x00047EC4 File Offset: 0x000464C4
		private void VerifySignArguments(IEnumerable<Uri> parts, X509Certificate certificate, IEnumerable<PackageRelationshipSelector> relationshipSelectors, string signatureId, IEnumerable<DataObject> signatureObjects, IEnumerable<Reference> objectReferences)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			if (this.EnumeratorEmptyCheck(parts) && this.EnumeratorEmptyCheck(relationshipSelectors) && this.EnumeratorEmptyCheck(signatureObjects) && this.EnumeratorEmptyCheck(objectReferences))
			{
				throw new ArgumentException(SR.Get("NothingToSign"));
			}
			if (signatureObjects != null)
			{
				List<string> list = new List<string>();
				foreach (DataObject dataObject in signatureObjects)
				{
					if (string.CompareOrdinal(dataObject.Id, XTable.Get(XTable.ID.OpcAttrValue)) == 0)
					{
						throw new ArgumentException(SR.Get("SignaturePackageObjectTagMustBeUnique"), "signatureObjects");
					}
					if (list.Exists(new Predicate<string>(new PackageDigitalSignatureManager.StringMatchPredicate(dataObject.Id).Match)))
					{
						throw new ArgumentException(SR.Get("SignatureObjectIdMustBeUnique"), "signatureObjects");
					}
					list.Add(dataObject.Id);
				}
			}
			if (signatureId != null && signatureId != string.Empty)
			{
				try
				{
					XmlConvert.VerifyNCName(signatureId);
				}
				catch (XmlException innerException)
				{
					throw new ArgumentException(SR.Get("NotAValidXmlIdString", new object[]
					{
						signatureId
					}), "signatureId", innerException);
				}
			}
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x0004800C File Offset: 0x0004660C
		private bool EnumeratorEmptyCheck(IEnumerable enumerable)
		{
			if (enumerable == null)
			{
				return true;
			}
			ICollection collection = enumerable as ICollection;
			if (collection != null)
			{
				return collection.Count == 0;
			}
			using (IEnumerator enumerator = enumerable.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					return false;
				}
			}
			return true;
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x00048074 File Offset: 0x00046674
		private void InternalRemoveSignature(Uri signatureUri, int countOfSignaturesRemaining)
		{
			if (countOfSignaturesRemaining == 0)
			{
				this.DeleteOriginPart();
			}
			else
			{
				this.SafeVisitRelationships(this.OriginPart.GetRelationshipsByType(PackageDigitalSignatureManager._originToSignatureRelationshipType), new PackageDigitalSignatureManager.RelationshipOperation(this.DeleteRelationshipToSignature), signatureUri);
			}
			this.SafeVisitRelationships(this._container.GetPart(signatureUri).GetRelationshipsByType(CertificatePart.RelationshipType), new PackageDigitalSignatureManager.RelationshipOperation(this.DeleteCertificateIfReferenceCountBecomesZeroVisitor));
			this._container.DeletePart(signatureUri);
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x000480E3 File Offset: 0x000466E3
		private void SafeVisitRelationships(PackageRelationshipCollection relationships, PackageDigitalSignatureManager.RelationshipOperation visit)
		{
			this.SafeVisitRelationships(relationships, visit, null);
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x000480F0 File Offset: 0x000466F0
		private void SafeVisitRelationships(PackageRelationshipCollection relationships, PackageDigitalSignatureManager.RelationshipOperation visit, object context)
		{
			List<PackageRelationship> list = new List<PackageRelationship>(relationships);
			int num = 0;
			while (num < list.Count && visit(list[num], context))
			{
				num++;
			}
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x00048128 File Offset: 0x00046728
		private bool DeleteCertificateIfReferenceCountBecomesZeroVisitor(PackageRelationship r, object context)
		{
			if (r.TargetMode != TargetMode.Internal)
			{
				throw new FileFormatException(SR.Get("PackageSignatureCorruption"));
			}
			Uri uri = PackUriHelper.ResolvePartUri(r.SourceUri, r.TargetUri);
			if (this.CertificatePartReferenceCount(uri) == 1)
			{
				this._container.DeletePart(uri);
			}
			return true;
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x00048178 File Offset: 0x00046778
		private bool DeleteRelationshipOfTypePackageToOriginVisitor(PackageRelationship r, object context)
		{
			if (r.TargetMode != TargetMode.Internal)
			{
				throw new FileFormatException(SR.Get("PackageSignatureCorruption"));
			}
			if (PackUriHelper.ComparePartUri(PackUriHelper.ResolvePartUri(r.SourceUri, r.TargetUri), this._originPartName) == 0)
			{
				this._container.DeleteRelationship(r.Id);
			}
			return true;
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x000481D0 File Offset: 0x000467D0
		private bool DeleteRelationshipToSignature(PackageRelationship r, object signatureUri)
		{
			Uri secondPartUri = signatureUri as Uri;
			if (r.TargetMode != TargetMode.Internal)
			{
				throw new FileFormatException(SR.Get("PackageSignatureCorruption"));
			}
			if (PackUriHelper.ComparePartUri(PackUriHelper.ResolvePartUri(r.SourceUri, r.TargetUri), secondPartUri) == 0)
			{
				this.OriginPart.DeleteRelationship(r.Id);
			}
			return true;
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x00048228 File Offset: 0x00046828
		private void DeleteOriginPart()
		{
			try
			{
				this.SafeVisitRelationships(this._container.GetRelationshipsByType(PackageDigitalSignatureManager._originRelationshipType), new PackageDigitalSignatureManager.RelationshipOperation(this.DeleteRelationshipOfTypePackageToOriginVisitor));
				this._container.DeletePart(this._originPartName);
			}
			finally
			{
				this._originPartExists = false;
				this._originSearchConducted = true;
				this._originPart = null;
			}
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x00048290 File Offset: 0x00046890
		private int GetSignatureIndex(Uri uri)
		{
			this.EnsureSignatures();
			for (int i = 0; i < this._signatures.Count; i++)
			{
				if (PackUriHelper.ComparePartUri(uri, this._signatures[i].SignaturePart.Uri) == 0)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060009E9 RID: 2537 RVA: 0x000482DC File Offset: 0x000468DC
		private int CertificatePartReferenceCount(Uri certificatePartUri)
		{
			int num = 0;
			for (int i = 0; i < this._signatures.Count; i++)
			{
				if (this._signatures[i].GetCertificatePart() != null && PackUriHelper.ComparePartUri(certificatePartUri, this._signatures[i].GetCertificatePart().Uri) == 0)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x00048338 File Offset: 0x00046938
		private Uri GenerateSignaturePartName()
		{
			return PackUriHelper.CreatePartUri(new Uri(PackageDigitalSignatureManager._defaultSignaturePartNamePrefix + Guid.NewGuid().ToString(PackageDigitalSignatureManager._guidStorageFormatString, null) + PackageDigitalSignatureManager._defaultSignaturePartNameExtension, UriKind.Relative));
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x00048374 File Offset: 0x00046974
		private void EnsureSignatures()
		{
			if (this._signatures == null)
			{
				this._signatures = new List<PackageDigitalSignature>();
				if (this.OriginPartExists())
				{
					foreach (PackageRelationship packageRelationship in this._originPart.GetRelationshipsByType(PackageDigitalSignatureManager._originToSignatureRelationshipType))
					{
						if (packageRelationship.TargetMode != TargetMode.Internal)
						{
							throw new FileFormatException(SR.Get("PackageSignatureCorruption"));
						}
						Uri partUri = PackUriHelper.ResolvePartUri(this._originPart.Uri, packageRelationship.TargetUri);
						if (!this._container.PartExists(partUri))
						{
							throw new FileFormatException(SR.Get("PackageSignatureCorruption"));
						}
						PackagePart part = this._container.GetPart(partUri);
						if (part.ValidatedContentType().AreTypeAndSubTypeEqual(XmlDigitalSignatureProcessor.ContentType))
						{
							PackageDigitalSignature item = new PackageDigitalSignature(this, part);
							this._signatures.Add(item);
						}
					}
				}
			}
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x00048470 File Offset: 0x00046A70
		private bool OriginPartExists()
		{
			if (!this._originSearchConducted)
			{
				try
				{
					foreach (PackageRelationship packageRelationship in this._container.GetRelationshipsByType(PackageDigitalSignatureManager._originRelationshipType))
					{
						if (packageRelationship.TargetMode != TargetMode.Internal)
						{
							throw new FileFormatException(SR.Get("PackageSignatureCorruption"));
						}
						Uri uri = PackUriHelper.ResolvePartUri(packageRelationship.SourceUri, packageRelationship.TargetUri);
						if (!this._container.PartExists(uri))
						{
							throw new FileFormatException(SR.Get("SignatureOriginNotFound"));
						}
						PackagePart part = this._container.GetPart(uri);
						if (part.ValidatedContentType().AreTypeAndSubTypeEqual(PackageDigitalSignatureManager._originPartContentType))
						{
							if (this._originPartExists)
							{
								throw new FileFormatException(SR.Get("MultipleSignatureOrigins"));
							}
							this._originPartName = uri;
							this._originPart = part;
							this._originPartExists = true;
						}
					}
				}
				finally
				{
					this._originSearchConducted = true;
				}
			}
			return this._originPartExists;
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060009ED RID: 2541 RVA: 0x00048580 File Offset: 0x00046B80
		private bool ReadOnly
		{
			get
			{
				return this._container.FileOpenAccess == FileAccess.Read;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x060009EE RID: 2542 RVA: 0x00048590 File Offset: 0x00046B90
		private PackagePart OriginPart
		{
			get
			{
				if (this._originPart == null && !this.OriginPartExists())
				{
					this._originPart = this._container.CreatePart(this._originPartName, PackageDigitalSignatureManager._originPartContentType.ToString());
					this._container.CreateRelationship(this._originPartName, TargetMode.Internal, PackageDigitalSignatureManager._originRelationshipType);
				}
				return this._originPart;
			}
		}

		// Token: 0x04001112 RID: 4370
		private CertificateEmbeddingOption _certificateEmbeddingOption;

		// Token: 0x04001113 RID: 4371
		private Package _container;

		// Token: 0x04001114 RID: 4372
		private IntPtr _parentWindow;

		// Token: 0x04001115 RID: 4373
		private static Uri _defaultOriginPartName = PackUriHelper.CreatePartUri(new Uri("/package/services/digital-signature/origin.psdsor", UriKind.Relative));

		// Token: 0x04001116 RID: 4374
		private Uri _originPartName = PackageDigitalSignatureManager._defaultOriginPartName;

		// Token: 0x04001117 RID: 4375
		private PackagePart _originPart;

		// Token: 0x04001118 RID: 4376
		private string _hashAlgorithmString = PackageDigitalSignatureManager.DefaultHashAlgorithm;

		// Token: 0x04001119 RID: 4377
		private string _signatureTimeFormat = XmlSignatureProperties.DefaultDateTimeFormat;

		// Token: 0x0400111A RID: 4378
		private List<PackageDigitalSignature> _signatures;

		// Token: 0x0400111B RID: 4379
		private Dictionary<string, string> _transformDictionary;

		// Token: 0x0400111C RID: 4380
		private bool _originSearchConducted;

		// Token: 0x0400111D RID: 4381
		private bool _originPartExists;

		// Token: 0x0400111E RID: 4382
		private ReadOnlyCollection<PackageDigitalSignature> _signatureList;

		// Token: 0x0400111F RID: 4383
		private static readonly ContentType _originPartContentType = new ContentType("application/vnd.openxmlformats-package.digital-signature-origin");

		// Token: 0x04001120 RID: 4384
		private static readonly string _guidStorageFormatString = "N";

		// Token: 0x04001121 RID: 4385
		private static readonly string _defaultHashAlgorithm = "http://www.w3.org/2001/04/xmlenc#sha256";

		// Token: 0x04001122 RID: 4386
		private static readonly string _originRelationshipType = "http://schemas.openxmlformats.org/package/2006/relationships/digital-signature/origin";

		// Token: 0x04001123 RID: 4387
		private static readonly string _originToSignatureRelationshipType = "http://schemas.openxmlformats.org/package/2006/relationships/digital-signature/signature";

		// Token: 0x04001124 RID: 4388
		private static readonly string _defaultSignaturePartNamePrefix = "/package/services/digital-signature/xml-signature/";

		// Token: 0x04001125 RID: 4389
		private static readonly string _defaultSignaturePartNameExtension = ".psdsxs";

		// Token: 0x0200030B RID: 779
		private class StringMatchPredicate
		{
			// Token: 0x06001692 RID: 5778 RVA: 0x000616C3 File Offset: 0x0005FCC3
			public StringMatchPredicate(string id)
			{
				this._id = id;
			}

			// Token: 0x06001693 RID: 5779 RVA: 0x000616D2 File Offset: 0x0005FCD2
			public bool Match(string id)
			{
				return string.CompareOrdinal(this._id, id) == 0;
			}

			// Token: 0x040019F9 RID: 6649
			private string _id;
		}

		// Token: 0x0200030C RID: 780
		// (Invoke) Token: 0x06001695 RID: 5781
		private delegate bool RelationshipOperation(PackageRelationship r, object context);
	}
}
