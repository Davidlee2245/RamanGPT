using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using MS.Internal.IO.Packaging;
using MS.Internal.WindowsBase;

namespace System.IO.Packaging
{
	// Token: 0x0200011C RID: 284
	public class PackageDigitalSignature
	{
		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060009A3 RID: 2467 RVA: 0x0004719B File Offset: 0x0004579B
		public ReadOnlyCollection<Uri> SignedParts
		{
			get
			{
				this.ThrowIfInvalidated();
				if (this._signedParts == null)
				{
					this._signedParts = new ReadOnlyCollection<Uri>(this._processor.PartManifest);
				}
				return this._signedParts;
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060009A4 RID: 2468 RVA: 0x000471C7 File Offset: 0x000457C7
		public ReadOnlyCollection<PackageRelationshipSelector> SignedRelationshipSelectors
		{
			get
			{
				this.ThrowIfInvalidated();
				if (this._signedRelationshipSelectors == null)
				{
					this._signedRelationshipSelectors = new ReadOnlyCollection<PackageRelationshipSelector>(this._processor.RelationshipManifest);
				}
				return this._signedRelationshipSelectors;
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060009A5 RID: 2469 RVA: 0x000471F3 File Offset: 0x000457F3
		public PackagePart SignaturePart
		{
			get
			{
				this.ThrowIfInvalidated();
				return this._processor.SignaturePart;
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060009A6 RID: 2470 RVA: 0x00047206 File Offset: 0x00045806
		public X509Certificate Signer
		{
			get
			{
				this.ThrowIfInvalidated();
				return this._processor.Signer;
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060009A7 RID: 2471 RVA: 0x00047219 File Offset: 0x00045819
		public DateTime SigningTime
		{
			get
			{
				this.ThrowIfInvalidated();
				return this._processor.SigningTime;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060009A8 RID: 2472 RVA: 0x0004722C File Offset: 0x0004582C
		public string TimeFormat
		{
			get
			{
				this.ThrowIfInvalidated();
				return this._processor.TimeFormat;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060009A9 RID: 2473 RVA: 0x0004723F File Offset: 0x0004583F
		public byte[] SignatureValue
		{
			get
			{
				this.ThrowIfInvalidated();
				return this._processor.SignatureValue;
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060009AA RID: 2474 RVA: 0x00047252 File Offset: 0x00045852
		public string SignatureType
		{
			get
			{
				this.ThrowIfInvalidated();
				return XmlDigitalSignatureProcessor.ContentType.ToString();
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060009AB RID: 2475 RVA: 0x00047264 File Offset: 0x00045864
		// (set) Token: 0x060009AC RID: 2476 RVA: 0x00047277 File Offset: 0x00045877
		public Signature Signature
		{
			get
			{
				this.ThrowIfInvalidated();
				return this._processor.Signature;
			}
			set
			{
				this.ThrowIfInvalidated();
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._processor.Signature = value;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060009AD RID: 2477 RVA: 0x00047299 File Offset: 0x00045899
		public CertificateEmbeddingOption CertificateEmbeddingOption
		{
			get
			{
				this.ThrowIfInvalidated();
				if (this.GetCertificatePart() != null)
				{
					return CertificateEmbeddingOption.InCertificatePart;
				}
				if (this.Signer == null)
				{
					return CertificateEmbeddingOption.NotEmbedded;
				}
				return CertificateEmbeddingOption.InSignaturePart;
			}
		}

		// Token: 0x060009AE RID: 2478 RVA: 0x000472B6 File Offset: 0x000458B6
		public List<string> GetPartTransformList(Uri partName)
		{
			this.ThrowIfInvalidated();
			return this._processor.GetPartTransformList(partName);
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x000472CA File Offset: 0x000458CA
		public VerifyResult Verify()
		{
			this.ThrowIfInvalidated();
			if (this.Signer == null)
			{
				return VerifyResult.CertificateRequired;
			}
			return this.Verify(this.Signer);
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x000472E8 File Offset: 0x000458E8
		public VerifyResult Verify(X509Certificate signingCertificate)
		{
			this.ThrowIfInvalidated();
			if (signingCertificate == null)
			{
				throw new ArgumentNullException("signingCertificate");
			}
			foreach (Uri partUri in this.SignedParts)
			{
				if (!this._manager.Package.PartExists(partUri))
				{
					return VerifyResult.ReferenceNotFound;
				}
			}
			X509Certificate2 x509Certificate = signingCertificate as X509Certificate2;
			if (x509Certificate == null)
			{
				x509Certificate = new X509Certificate2(signingCertificate.Handle);
			}
			VerifyResult result;
			if (this._processor.Verify(x509Certificate))
			{
				result = VerifyResult.Success;
			}
			else
			{
				result = VerifyResult.InvalidSignature;
			}
			return result;
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x0004738C File Offset: 0x0004598C
		internal PackageDigitalSignature(PackageDigitalSignatureManager manager, XmlDigitalSignatureProcessor processor)
		{
			this._manager = manager;
			this._processor = processor;
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x000473A2 File Offset: 0x000459A2
		internal PackageDigitalSignature(PackageDigitalSignatureManager manager, PackagePart signaturePart)
		{
			this._manager = manager;
			this._processor = new XmlDigitalSignatureProcessor(manager, signaturePart, this);
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x000473BF File Offset: 0x000459BF
		internal void Invalidate()
		{
			this._invalid = true;
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x000473C8 File Offset: 0x000459C8
		internal CertificatePart GetCertificatePart()
		{
			if (this._certificatePart == null && !this._alreadyLookedForCertPart)
			{
				foreach (PackageRelationship packageRelationship in this.SignaturePart.GetRelationshipsByType(CertificatePart.RelationshipType))
				{
					if (packageRelationship.TargetMode != TargetMode.Internal)
					{
						throw new FileFormatException(SR.Get("PackageSignatureCorruption"));
					}
					Uri uri = PackUriHelper.ResolvePartUri(this.SignaturePart.Uri, packageRelationship.TargetUri);
					if (this._manager.Package.PartExists(uri))
					{
						this._certificatePart = new CertificatePart(this._manager.Package, uri);
						break;
					}
				}
				this._alreadyLookedForCertPart = true;
			}
			return this._certificatePart;
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x00047498 File Offset: 0x00045A98
		internal void SetCertificatePart(CertificatePart certificatePart)
		{
			this._certificatePart = certificatePart;
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x000474A1 File Offset: 0x00045AA1
		private void ThrowIfInvalidated()
		{
			if (this._invalid)
			{
				throw new InvalidOperationException(SR.Get("SignatureDeleted"));
			}
		}

		// Token: 0x04001104 RID: 4356
		private PackageDigitalSignatureManager _manager;

		// Token: 0x04001105 RID: 4357
		private XmlDigitalSignatureProcessor _processor;

		// Token: 0x04001106 RID: 4358
		private CertificatePart _certificatePart;

		// Token: 0x04001107 RID: 4359
		private ReadOnlyCollection<Uri> _signedParts;

		// Token: 0x04001108 RID: 4360
		private ReadOnlyCollection<PackageRelationshipSelector> _signedRelationshipSelectors;

		// Token: 0x04001109 RID: 4361
		private bool _alreadyLookedForCertPart;

		// Token: 0x0400110A RID: 4362
		private bool _invalid;
	}
}
