using System;
using System.IO;
using System.IO.Packaging;
using System.Security.Cryptography.X509Certificates;
using MS.Internal.IO.Packaging.Extensions;
using MS.Internal.WindowsBase;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x020000B4 RID: 180
	internal class CertificatePart
	{
		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x000385D1 File Offset: 0x00036BD1
		internal static string RelationshipType
		{
			get
			{
				return CertificatePart._certificatePartRelationshipType;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060005D7 RID: 1495 RVA: 0x000385D8 File Offset: 0x00036BD8
		internal static string PartNamePrefix
		{
			get
			{
				return CertificatePart._certificatePartNamePrefix;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060005D8 RID: 1496 RVA: 0x000385DF File Offset: 0x00036BDF
		internal static string PartNameExtension
		{
			get
			{
				return CertificatePart._certificatePartNameExtension;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060005D9 RID: 1497 RVA: 0x000385E6 File Offset: 0x00036BE6
		internal static ContentType ContentType
		{
			get
			{
				return CertificatePart._certificatePartContentType;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060005DA RID: 1498 RVA: 0x000385ED File Offset: 0x00036BED
		internal Uri Uri
		{
			get
			{
				return this._part.Uri;
			}
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x000385FC File Offset: 0x00036BFC
		internal X509Certificate2 GetCertificate()
		{
			if (this._certificate == null)
			{
				using (Stream stream = this._part.GetStream())
				{
					if (stream.Length > 0L)
					{
						if (stream.Length > CertificatePart._maximumCertificateStreamLength)
						{
							throw new FileFormatException(SR.Get("CorruptedData"));
						}
						byte[] array = new byte[stream.Length];
						PackagingUtilities.ReliableRead(stream, array, 0, (int)stream.Length);
						this._certificate = new X509Certificate2(array);
					}
				}
			}
			return this._certificate;
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x00038690 File Offset: 0x00036C90
		internal void SetCertificate(X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			this._certificate = certificate;
			byte[] rawCertData = this._certificate.GetRawCertData();
			using (Stream seekableStream = this._part.GetSeekableStream(FileMode.Create, FileAccess.Write))
			{
				seekableStream.Write(rawCertData, 0, rawCertData.Length);
			}
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x000386F4 File Offset: 0x00036CF4
		internal CertificatePart(Package container, Uri partName)
		{
			if (container == null)
			{
				throw new ArgumentNullException("container");
			}
			if (partName == null)
			{
				throw new ArgumentNullException("partName");
			}
			partName = PackUriHelper.ValidatePartUri(partName);
			if (container.PartExists(partName))
			{
				this._part = container.GetPart(partName);
				if (!this._part.ValidatedContentType().AreTypeAndSubTypeEqual(CertificatePart._certificatePartContentType))
				{
					throw new FileFormatException(SR.Get("CertificatePartContentTypeMismatch"));
				}
			}
			else
			{
				this._part = container.CreatePart(partName, CertificatePart._certificatePartContentType.ToString());
			}
		}

		// Token: 0x04000C20 RID: 3104
		private PackagePart _part;

		// Token: 0x04000C21 RID: 3105
		private X509Certificate2 _certificate;

		// Token: 0x04000C22 RID: 3106
		private static readonly ContentType _certificatePartContentType = new ContentType("application/vnd.openxmlformats-package.digital-signature-certificate");

		// Token: 0x04000C23 RID: 3107
		private static readonly string _certificatePartNamePrefix = "/package/services/digital-signature/certificate/";

		// Token: 0x04000C24 RID: 3108
		private static readonly string _certificatePartNameExtension = ".cer";

		// Token: 0x04000C25 RID: 3109
		private static readonly string _certificatePartRelationshipType = "http://schemas.openxmlformats.org/package/2006/relationships/digital-signature/certificate";

		// Token: 0x04000C26 RID: 3110
		private static long _maximumCertificateStreamLength = 262144L;
	}
}
