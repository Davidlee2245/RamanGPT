using System;
using MS.Internal.Security.RightsManagement;

namespace System.Security.RightsManagement
{
	// Token: 0x02000105 RID: 261
	public class PublishLicense
	{
		// Token: 0x060008AC RID: 2220 RVA: 0x00042DA4 File Offset: 0x000413A4
		public PublishLicense(string signedPublishLicense)
		{
			if (signedPublishLicense == null)
			{
				throw new ArgumentNullException("signedPublishLicense");
			}
			this._serializedPublishLicense = signedPublishLicense;
			this._useLicenseAcquisitionUriFromPublishLicense = ClientSession.GetUseLicenseAcquisitionUriFromPublishLicense(this._serializedPublishLicense);
			if (this._useLicenseAcquisitionUriFromPublishLicense == null)
			{
				throw new RightsManagementException(RightsManagementFailureCode.InvalidLicense);
			}
			string contentIdFromPublishLicense = ClientSession.GetContentIdFromPublishLicense(this._serializedPublishLicense);
			if (contentIdFromPublishLicense == null)
			{
				throw new RightsManagementException(RightsManagementFailureCode.InvalidLicense);
			}
			this._contentId = new Guid(contentIdFromPublishLicense);
			ClientSession.GetReferralInfoFromPublishLicense(this._serializedPublishLicense, out this._referralInfoName, out this._referralInfoUri);
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x00042E33 File Offset: 0x00041433
		public UnsignedPublishLicense DecryptUnsignedPublishLicense(CryptoProvider cryptoProvider)
		{
			if (cryptoProvider == null)
			{
				throw new ArgumentNullException("cryptoProvider");
			}
			return cryptoProvider.DecryptPublishLicense(this._serializedPublishLicense);
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060008AE RID: 2222 RVA: 0x00042E4F File Offset: 0x0004144F
		public string ReferralInfoName
		{
			get
			{
				return this._referralInfoName;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060008AF RID: 2223 RVA: 0x00042E57 File Offset: 0x00041457
		public Uri ReferralInfoUri
		{
			get
			{
				return this._referralInfoUri;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060008B0 RID: 2224 RVA: 0x00042E5F File Offset: 0x0004145F
		public Guid ContentId
		{
			get
			{
				return this._contentId;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060008B1 RID: 2225 RVA: 0x00042E67 File Offset: 0x00041467
		public Uri UseLicenseAcquisitionUrl
		{
			get
			{
				return this._useLicenseAcquisitionUriFromPublishLicense;
			}
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x00042E6F File Offset: 0x0004146F
		public override string ToString()
		{
			return this._serializedPublishLicense;
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x00042E77 File Offset: 0x00041477
		public UseLicense AcquireUseLicense(SecureEnvironment secureEnvironment)
		{
			if (secureEnvironment == null)
			{
				throw new ArgumentNullException("secureEnvironment");
			}
			return secureEnvironment.ClientSession.AcquireUseLicense(this._serializedPublishLicense, false);
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x00042E99 File Offset: 0x00041499
		public UseLicense AcquireUseLicenseNoUI(SecureEnvironment secureEnvironment)
		{
			if (secureEnvironment == null)
			{
				throw new ArgumentNullException("secureEnvironment");
			}
			return secureEnvironment.ClientSession.AcquireUseLicense(this._serializedPublishLicense, true);
		}

		// Token: 0x04001019 RID: 4121
		private string _serializedPublishLicense;

		// Token: 0x0400101A RID: 4122
		private string _referralInfoName;

		// Token: 0x0400101B RID: 4123
		private Uri _referralInfoUri;

		// Token: 0x0400101C RID: 4124
		private Guid _contentId;

		// Token: 0x0400101D RID: 4125
		private Uri _useLicenseAcquisitionUriFromPublishLicense;
	}
}
