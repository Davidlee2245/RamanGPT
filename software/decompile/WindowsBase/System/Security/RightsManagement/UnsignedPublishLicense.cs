using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using MS.Internal;
using MS.Internal.Security.RightsManagement;

namespace System.Security.RightsManagement
{
	// Token: 0x02000104 RID: 260
	public class UnsignedPublishLicense
	{
		// Token: 0x06000898 RID: 2200 RVA: 0x00042AD8 File Offset: 0x000410D8
		public UnsignedPublishLicense()
		{
			this._grantCollection = new Collection<ContentGrant>();
			this._contentId = Guid.NewGuid();
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x00042AF8 File Offset: 0x000410F8
		public UnsignedPublishLicense(string publishLicenseTemplate) : this()
		{
			if (publishLicenseTemplate == null)
			{
				throw new ArgumentNullException("publishLicenseTemplate");
			}
			using (IssuanceLicense issuanceLicense = new IssuanceLicense(DateTime.MinValue, DateTime.MaxValue, null, null, null, publishLicenseTemplate, SafeRightsManagementHandle.InvalidHandle, this._contentId, null, null, null, 0, null))
			{
				issuanceLicense.UpdateUnsignedPublishLicense(this);
			}
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x00042B60 File Offset: 0x00041160
		public PublishLicense Sign(SecureEnvironment secureEnvironment, out UseLicense authorUseLicense)
		{
			if (secureEnvironment == null)
			{
				throw new ArgumentNullException("secureEnvironment");
			}
			ContentUser owner;
			if (this._owner != null)
			{
				owner = this._owner;
			}
			else
			{
				owner = secureEnvironment.User;
			}
			PublishLicense result;
			using (IssuanceLicense issuanceLicense = new IssuanceLicense(DateTime.MinValue, DateTime.MaxValue, this._referralInfoName, this._referralInfoUri, owner, null, SafeRightsManagementHandle.InvalidHandle, this._contentId, this.Grants, this.LocalizedNameDescriptionDictionary, this.ApplicationSpecificDataDictionary, this._rightValidityIntervalDays, this._revocationPoint))
			{
				result = secureEnvironment.ClientSession.SignIssuanceLicense(issuanceLicense, out authorUseLicense);
			}
			return result;
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x0600089B RID: 2203 RVA: 0x00042C08 File Offset: 0x00041208
		// (set) Token: 0x0600089C RID: 2204 RVA: 0x00042C10 File Offset: 0x00041210
		public ContentUser Owner
		{
			get
			{
				return this._owner;
			}
			set
			{
				this._owner = value;
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x0600089D RID: 2205 RVA: 0x00042C19 File Offset: 0x00041219
		// (set) Token: 0x0600089E RID: 2206 RVA: 0x00042C21 File Offset: 0x00041221
		public string ReferralInfoName
		{
			get
			{
				return this._referralInfoName;
			}
			set
			{
				this._referralInfoName = value;
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x0600089F RID: 2207 RVA: 0x00042C2A File Offset: 0x0004122A
		// (set) Token: 0x060008A0 RID: 2208 RVA: 0x00042C32 File Offset: 0x00041232
		public Uri ReferralInfoUri
		{
			get
			{
				return this._referralInfoUri;
			}
			set
			{
				this._referralInfoUri = value;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060008A1 RID: 2209 RVA: 0x00042C3B File Offset: 0x0004123B
		// (set) Token: 0x060008A2 RID: 2210 RVA: 0x00042C43 File Offset: 0x00041243
		public Guid ContentId
		{
			get
			{
				return this._contentId;
			}
			set
			{
				this._contentId = value;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060008A3 RID: 2211 RVA: 0x00042C4C File Offset: 0x0004124C
		public ICollection<ContentGrant> Grants
		{
			get
			{
				return this._grantCollection;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060008A4 RID: 2212 RVA: 0x00042C54 File Offset: 0x00041254
		public IDictionary<int, LocalizedNameDescriptionPair> LocalizedNameDescriptionDictionary
		{
			get
			{
				if (this._localizedNameDescriptionDictionary == null)
				{
					this._localizedNameDescriptionDictionary = new Dictionary<int, LocalizedNameDescriptionPair>(10);
				}
				return this._localizedNameDescriptionDictionary;
			}
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x00042C74 File Offset: 0x00041274
		public override string ToString()
		{
			string result;
			using (IssuanceLicense issuanceLicense = new IssuanceLicense(DateTime.MinValue, DateTime.MaxValue, this._referralInfoName, this._referralInfoUri, this._owner, null, SafeRightsManagementHandle.InvalidHandle, this._contentId, this.Grants, this.LocalizedNameDescriptionDictionary, this.ApplicationSpecificDataDictionary, this._rightValidityIntervalDays, this._revocationPoint))
			{
				result = issuanceLicense.ToString();
			}
			return result;
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x00042CF4 File Offset: 0x000412F4
		internal UnsignedPublishLicense(SafeRightsManagementHandle boundLicenseHandle, string publishLicenseTemplate) : this()
		{
			Invariant.Assert(!boundLicenseHandle.IsInvalid);
			Invariant.Assert(publishLicenseTemplate != null);
			using (IssuanceLicense issuanceLicense = new IssuanceLicense(DateTime.MinValue, DateTime.MaxValue, null, null, null, publishLicenseTemplate, boundLicenseHandle, this._contentId, null, null, null, 0, null))
			{
				issuanceLicense.UpdateUnsignedPublishLicense(this);
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060008A7 RID: 2215 RVA: 0x00042D64 File Offset: 0x00041364
		// (set) Token: 0x060008A8 RID: 2216 RVA: 0x00042D6C File Offset: 0x0004136C
		internal int RightValidityIntervalDays
		{
			get
			{
				return this._rightValidityIntervalDays;
			}
			set
			{
				this._rightValidityIntervalDays = value;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060008A9 RID: 2217 RVA: 0x00042D75 File Offset: 0x00041375
		internal IDictionary<string, string> ApplicationSpecificDataDictionary
		{
			get
			{
				if (this._applicationSpecificDataDictionary == null)
				{
					this._applicationSpecificDataDictionary = new Dictionary<string, string>(5);
				}
				return this._applicationSpecificDataDictionary;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060008AA RID: 2218 RVA: 0x00042D91 File Offset: 0x00041391
		// (set) Token: 0x060008AB RID: 2219 RVA: 0x00042D99 File Offset: 0x00041399
		internal RevocationPoint RevocationPoint
		{
			get
			{
				return this._revocationPoint;
			}
			set
			{
				this._revocationPoint = value;
			}
		}

		// Token: 0x04001010 RID: 4112
		private Guid _contentId;

		// Token: 0x04001011 RID: 4113
		private ContentUser _owner;

		// Token: 0x04001012 RID: 4114
		private ICollection<ContentGrant> _grantCollection;

		// Token: 0x04001013 RID: 4115
		private string _referralInfoName;

		// Token: 0x04001014 RID: 4116
		private Uri _referralInfoUri;

		// Token: 0x04001015 RID: 4117
		private IDictionary<int, LocalizedNameDescriptionPair> _localizedNameDescriptionDictionary;

		// Token: 0x04001016 RID: 4118
		private IDictionary<string, string> _applicationSpecificDataDictionary;

		// Token: 0x04001017 RID: 4119
		private int _rightValidityIntervalDays;

		// Token: 0x04001018 RID: 4120
		private RevocationPoint _revocationPoint;
	}
}
