using System;
using System.Collections.Generic;
using System.Security.RightsManagement;
using System.Text;

namespace MS.Internal.Security.RightsManagement
{
	// Token: 0x02000070 RID: 112
	internal class IssuanceLicense : IDisposable
	{
		// Token: 0x060004C8 RID: 1224 RVA: 0x00034810 File Offset: 0x00032E10
		internal IssuanceLicense(DateTime validFrom, DateTime validUntil, string referralInfoName, Uri referralInfoUri, ContentUser owner, string issuanceLicense, SafeRightsManagementHandle boundLicenseHandle, Guid contentId, ICollection<ContentGrant> grantCollection, IDictionary<int, LocalizedNameDescriptionPair> localizedNameDescriptionDictionary, IDictionary<string, string> applicationSpecificDataDictionary, int rightValidityIntervalDays, RevocationPoint revocationPoint)
		{
			this.Initialize(validFrom, validUntil, referralInfoName, referralInfoUri, owner, issuanceLicense, boundLicenseHandle, contentId, grantCollection, localizedNameDescriptionDictionary, applicationSpecificDataDictionary, rightValidityIntervalDays, revocationPoint);
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x00034850 File Offset: 0x00032E50
		private void Initialize(DateTime validFrom, DateTime validUntil, string referralInfoName, Uri referralInfoUri, ContentUser owner, string issuanceLicense, SafeRightsManagementHandle boundLicenseHandle, Guid contentId, ICollection<ContentGrant> grantCollection, IDictionary<int, LocalizedNameDescriptionPair> localizedNameDescriptionDictionary, IDictionary<string, string> applicationSpecificDataDictionary, int rightValidityIntervalDays, RevocationPoint revocationPoint)
		{
			Invariant.Assert(boundLicenseHandle.IsInvalid || issuanceLicense != null);
			SystemTime timeFrom = null;
			SystemTime timeUntil = null;
			if (validFrom != DateTime.MinValue || validUntil != DateTime.MaxValue)
			{
				timeFrom = new SystemTime(validFrom);
				timeUntil = new SystemTime(validUntil);
			}
			string referralInfoUrl = null;
			if (referralInfoUri != null)
			{
				referralInfoUrl = referralInfoUri.ToString();
			}
			SafeRightsManagementPubHandle ownerUserHandle;
			if (owner != null)
			{
				ownerUserHandle = this.GetHandleFromUser(owner);
			}
			else
			{
				ownerUserHandle = SafeRightsManagementPubHandle.InvalidHandle;
			}
			this._issuanceLicenseHandle = null;
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMCreateIssuanceLicense(timeFrom, timeUntil, referralInfoName, referralInfoUrl, ownerUserHandle, issuanceLicense, boundLicenseHandle, out this._issuanceLicenseHandle));
			Invariant.Assert(this._issuanceLicenseHandle != null && !this._issuanceLicenseHandle.IsInvalid);
			if (rightValidityIntervalDays > 0)
			{
				SafeNativeMethods.DRMSetIntervalTime(this._issuanceLicenseHandle, (uint)rightValidityIntervalDays);
			}
			if (grantCollection != null)
			{
				foreach (ContentGrant grant in grantCollection)
				{
					this.AddGrant(grant);
				}
			}
			if (localizedNameDescriptionDictionary != null)
			{
				foreach (KeyValuePair<int, LocalizedNameDescriptionPair> keyValuePair in localizedNameDescriptionDictionary)
				{
					this.AddNameDescription(keyValuePair.Key, keyValuePair.Value);
				}
			}
			if (applicationSpecificDataDictionary != null)
			{
				foreach (KeyValuePair<string, string> keyValuePair2 in applicationSpecificDataDictionary)
				{
					this.AddApplicationSpecificData(keyValuePair2.Key, keyValuePair2.Value);
				}
			}
			if (contentId != Guid.Empty)
			{
				Errors.ThrowOnErrorCode(SafeNativeMethods.DRMSetMetaData(this._issuanceLicenseHandle, contentId.ToString("B"), "MS-GUID", null, null, null, null));
			}
			if (revocationPoint != null)
			{
				this.SetRevocationPoint(revocationPoint);
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060004CA RID: 1226 RVA: 0x00034A40 File Offset: 0x00033040
		internal SafeRightsManagementPubHandle Handle
		{
			get
			{
				this.CheckDisposed();
				return this._issuanceLicenseHandle;
			}
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x00034A50 File Offset: 0x00033050
		public override string ToString()
		{
			uint num = 0U;
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMGetIssuanceLicenseTemplate(this._issuanceLicenseHandle, ref num, null));
			StringBuilder stringBuilder = new StringBuilder(checked((int)num));
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMGetIssuanceLicenseTemplate(this._issuanceLicenseHandle, ref num, stringBuilder));
			return stringBuilder.ToString();
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00034A98 File Offset: 0x00033098
		internal void UpdateUnsignedPublishLicense(UnsignedPublishLicense unsignedPublishLicense)
		{
			Invariant.Assert(unsignedPublishLicense != null);
			DistributionPointInfo distributionPointInfo = DistributionPointInfo.ReferralInfo;
			DateTime dateTime;
			DateTime dateTime2;
			string referralInfoName;
			string text;
			ContentUser owner;
			bool flag;
			this.GetIssuanceLicenseInfo(out dateTime, out dateTime2, distributionPointInfo, out referralInfoName, out text, out owner, out flag);
			unsignedPublishLicense.ReferralInfoName = referralInfoName;
			if (text != null)
			{
				unsignedPublishLicense.ReferralInfoUri = new Uri(text);
			}
			else
			{
				unsignedPublishLicense.ReferralInfoUri = null;
			}
			unsignedPublishLicense.Owner = owner;
			uint num = 0U;
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMGetIntervalTime(this._issuanceLicenseHandle, ref num));
			unsignedPublishLicense.RightValidityIntervalDays = checked((int)num);
			int num2 = 0;
			for (;;)
			{
				SafeRightsManagementPubHandle safeRightsManagementPubHandle = null;
				ContentUser issuanceLicenseUser = this.GetIssuanceLicenseUser(num2, out safeRightsManagementPubHandle);
				if (issuanceLicenseUser == null || safeRightsManagementPubHandle == null)
				{
					break;
				}
				int num3 = 0;
				for (;;)
				{
					SafeRightsManagementPubHandle safeRightsManagementPubHandle2 = null;
					DateTime validFrom;
					DateTime validUntil;
					ContentRight? issuanceLicenseUserRight = this.GetIssuanceLicenseUserRight(safeRightsManagementPubHandle, num3, out safeRightsManagementPubHandle2, out validFrom, out validUntil);
					if (safeRightsManagementPubHandle2 == null)
					{
						break;
					}
					if (issuanceLicenseUserRight != null)
					{
						unsignedPublishLicense.Grants.Add(new ContentGrant(issuanceLicenseUser, issuanceLicenseUserRight.Value, validFrom, validUntil));
					}
					num3++;
				}
				num2++;
			}
			int num4 = 0;
			for (;;)
			{
				int key;
				LocalizedNameDescriptionPair localizedNameDescriptionPair = this.GetLocalizedNameDescriptionPair(num4, out key);
				if (localizedNameDescriptionPair == null)
				{
					break;
				}
				unsignedPublishLicense.LocalizedNameDescriptionDictionary.Add(key, localizedNameDescriptionPair);
				num4++;
			}
			int num5 = 0;
			for (;;)
			{
				KeyValuePair<string, string>? applicationSpecificData = this.GetApplicationSpecificData(num5);
				if (applicationSpecificData == null)
				{
					break;
				}
				unsignedPublishLicense.ApplicationSpecificDataDictionary.Add(applicationSpecificData.Value.Key, applicationSpecificData.Value.Value);
				num5++;
			}
			unsignedPublishLicense.RevocationPoint = this.GetRevocationPoint();
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x00034BF8 File Offset: 0x000331F8
		~IssuanceLicense()
		{
			this.Dispose(false);
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x00034C28 File Offset: 0x00033228
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00034C38 File Offset: 0x00033238
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				try
				{
					if (this._issuanceLicenseHandle != null)
					{
						this._issuanceLicenseHandle.Dispose();
						foreach (SafeRightsManagementPubHandle safeRightsManagementPubHandle in this._pubHandlesList)
						{
							safeRightsManagementPubHandle.Dispose();
						}
					}
				}
				finally
				{
					this._issuanceLicenseHandle = null;
					this._pubHandlesList.Clear();
				}
			}
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x00034CC0 File Offset: 0x000332C0
		private void AddGrant(ContentGrant grant)
		{
			Invariant.Assert(grant != null);
			Invariant.Assert(grant.User != null);
			SafeRightsManagementPubHandle rightHandle = this.GetRightHandle(grant);
			SafeRightsManagementPubHandle handleFromUser = this.GetHandleFromUser(grant.User);
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMAddRightWithUser(this._issuanceLicenseHandle, rightHandle, handleFromUser));
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x00034D0C File Offset: 0x0003330C
		private void AddNameDescription(int localeId, LocalizedNameDescriptionPair nameDescription)
		{
			uint localeId2 = checked((uint)localeId);
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMSetNameAndDescription(this._issuanceLicenseHandle, false, localeId2, nameDescription.Name, nameDescription.Description));
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x00034D3A File Offset: 0x0003333A
		private void AddApplicationSpecificData(string name, string value)
		{
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMSetApplicationSpecificData(this._issuanceLicenseHandle, false, name, value));
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00034D50 File Offset: 0x00033350
		private SafeRightsManagementPubHandle GetRightHandle(ContentGrant grant)
		{
			SafeRightsManagementPubHandle safeRightsManagementPubHandle = null;
			SystemTime timeFrom = null;
			SystemTime timeUntil = null;
			if (grant.ValidFrom != DateTime.MinValue || grant.ValidUntil != DateTime.MaxValue)
			{
				timeFrom = new SystemTime(grant.ValidFrom);
				timeUntil = new SystemTime(grant.ValidUntil);
			}
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMCreateRight(ClientSession.GetStringFromRight(grant.Right), timeFrom, timeUntil, 0U, null, null, out safeRightsManagementPubHandle));
			this._pubHandlesList.Add(safeRightsManagementPubHandle);
			return safeRightsManagementPubHandle;
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x00034DC8 File Offset: 0x000333C8
		private SafeRightsManagementPubHandle GetHandleFromUser(ContentUser user)
		{
			SafeRightsManagementPubHandle safeRightsManagementPubHandle = null;
			int hr;
			if (user.GenericEquals(ContentUser.AnyoneUser) || user.GenericEquals(ContentUser.OwnerUser))
			{
				hr = SafeNativeMethods.DRMCreateUser(user.Name, user.Name, this.ConvertAuthenticationTypeToString(user), out safeRightsManagementPubHandle);
			}
			else
			{
				hr = SafeNativeMethods.DRMCreateUser(user.Name, null, this.ConvertAuthenticationTypeToString(user), out safeRightsManagementPubHandle);
			}
			Errors.ThrowOnErrorCode(hr);
			this._pubHandlesList.Add(safeRightsManagementPubHandle);
			return safeRightsManagementPubHandle;
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x00034E38 File Offset: 0x00033438
		private static ContentRight? GetRightFromHandle(SafeRightsManagementPubHandle rightHandle, out DateTime validFrom, out DateTime validUntil)
		{
			uint num = 0U;
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMGetRightInfo(rightHandle, ref num, null, null, null));
			StringBuilder stringBuilder = new StringBuilder(checked((int)num));
			SystemTime systemTime = new SystemTime(DateTime.Now);
			SystemTime systemTime2 = new SystemTime(DateTime.Now);
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMGetRightInfo(rightHandle, ref num, stringBuilder, systemTime, systemTime2));
			validFrom = systemTime.GetDateTime(DateTime.MinValue);
			validUntil = systemTime2.GetDateTime(DateTime.MaxValue);
			return ClientSession.GetRightFromString(stringBuilder.ToString());
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x00034EB4 File Offset: 0x000334B4
		private static ContentUser GetUserFromHandle(SafeRightsManagementPubHandle userHandle)
		{
			uint num = 0U;
			StringBuilder stringBuilder = null;
			uint num2 = 0U;
			StringBuilder stringBuilder2 = null;
			uint num3 = 0U;
			StringBuilder stringBuilder3 = null;
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMGetUserInfo(userHandle, ref num, null, ref num2, null, ref num3, null));
			checked
			{
				if (num > 0U)
				{
					stringBuilder = new StringBuilder((int)num);
				}
				if (num2 > 0U)
				{
					stringBuilder2 = new StringBuilder((int)num2);
				}
				if (num3 > 0U)
				{
					stringBuilder3 = new StringBuilder((int)num3);
				}
				Errors.ThrowOnErrorCode(SafeNativeMethods.DRMGetUserInfo(userHandle, ref num, stringBuilder, ref num2, stringBuilder2, ref num3, stringBuilder3));
				string name = null;
				if (stringBuilder != null)
				{
					name = stringBuilder.ToString();
				}
				string strA = null;
				if (stringBuilder3 != null)
				{
					strA = stringBuilder3.ToString().ToUpperInvariant();
				}
				string name2 = null;
				if (stringBuilder2 != null)
				{
					name2 = stringBuilder2.ToString().ToUpperInvariant();
				}
				if (string.CompareOrdinal(strA, AuthenticationType.Windows.ToString().ToUpperInvariant()) == 0)
				{
					return new ContentUser(name, AuthenticationType.Windows);
				}
				if (string.CompareOrdinal(strA, AuthenticationType.Passport.ToString().ToUpperInvariant()) == 0)
				{
					return new ContentUser(name, AuthenticationType.Passport);
				}
				if (string.CompareOrdinal(strA, AuthenticationType.Internal.ToString().ToUpperInvariant()) == 0)
				{
					if (ContentUser.CompareToAnyone(name2))
					{
						return ContentUser.AnyoneUser;
					}
					if (ContentUser.CompareToOwner(name2))
					{
						return ContentUser.OwnerUser;
					}
				}
				else if (string.CompareOrdinal(strA, "Unspecified".ToUpperInvariant()) == 0)
				{
					return new ContentUser(name, AuthenticationType.WindowsPassport);
				}
				throw new RightsManagementException(RightsManagementFailureCode.InvalidLicense);
			}
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x00035008 File Offset: 0x00033608
		private ContentUser GetIssuanceLicenseUser(int index, out SafeRightsManagementPubHandle userHandle)
		{
			Invariant.Assert(index >= 0);
			int num = SafeNativeMethods.DRMGetUsers(this._issuanceLicenseHandle, (uint)index, out userHandle);
			if (num == -2147168461)
			{
				userHandle = null;
				return null;
			}
			Errors.ThrowOnErrorCode(num);
			this._pubHandlesList.Add(userHandle);
			return IssuanceLicense.GetUserFromHandle(userHandle);
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x00035058 File Offset: 0x00033658
		private LocalizedNameDescriptionPair GetLocalizedNameDescriptionPair(int index, out int localeId)
		{
			Invariant.Assert(index >= 0);
			uint num = 0U;
			uint num2 = 0U;
			StringBuilder stringBuilder = null;
			uint num3 = 0U;
			StringBuilder stringBuilder2 = null;
			int num4 = SafeNativeMethods.DRMGetNameAndDescription(this._issuanceLicenseHandle, (uint)index, out num, ref num2, stringBuilder, ref num3, stringBuilder2);
			if (num4 == -2147168461)
			{
				localeId = 0;
				return null;
			}
			Errors.ThrowOnErrorCode(num4);
			checked
			{
				if (num2 > 0U)
				{
					stringBuilder = new StringBuilder((int)num2);
				}
				if (num3 > 0U)
				{
					stringBuilder2 = new StringBuilder((int)num3);
				}
				num4 = SafeNativeMethods.DRMGetNameAndDescription(this._issuanceLicenseHandle, (uint)index, out num, ref num2, stringBuilder, ref num3, stringBuilder2);
				Errors.ThrowOnErrorCode(num4);
				localeId = (int)num;
				return new LocalizedNameDescriptionPair((stringBuilder == null) ? null : stringBuilder.ToString(), (stringBuilder2 == null) ? null : stringBuilder2.ToString());
			}
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x00035104 File Offset: 0x00033704
		private KeyValuePair<string, string>? GetApplicationSpecificData(int index)
		{
			Invariant.Assert(index >= 0);
			uint num = 0U;
			uint num2 = 0U;
			int num3 = SafeNativeMethods.DRMGetApplicationSpecificData(this._issuanceLicenseHandle, (uint)index, ref num, null, ref num2, null);
			if (num3 == -2147168461)
			{
				return null;
			}
			Errors.ThrowOnErrorCode(num3);
			StringBuilder stringBuilder = null;
			checked
			{
				if (num > 0U)
				{
					stringBuilder = new StringBuilder((int)num);
				}
				StringBuilder stringBuilder2 = null;
				if (num2 > 0U)
				{
					stringBuilder2 = new StringBuilder((int)num2);
				}
				num3 = SafeNativeMethods.DRMGetApplicationSpecificData(this._issuanceLicenseHandle, (uint)index, ref num, stringBuilder, ref num2, stringBuilder2);
				Errors.ThrowOnErrorCode(num3);
				string key = (stringBuilder == null) ? null : stringBuilder.ToString();
				string value = (stringBuilder2 == null) ? null : stringBuilder2.ToString();
				return new KeyValuePair<string, string>?(new KeyValuePair<string, string>(key, value));
			}
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x000351B4 File Offset: 0x000337B4
		private ContentRight? GetIssuanceLicenseUserRight(SafeRightsManagementPubHandle userHandle, int index, out SafeRightsManagementPubHandle rightHandle, out DateTime validFrom, out DateTime validUntil)
		{
			Invariant.Assert(index >= 0);
			int num = SafeNativeMethods.DRMGetUserRights(this._issuanceLicenseHandle, userHandle, (uint)index, out rightHandle);
			if (num == -2147168461)
			{
				rightHandle = null;
				validFrom = DateTime.MinValue;
				validUntil = DateTime.MaxValue;
				return null;
			}
			Errors.ThrowOnErrorCode(num);
			this._pubHandlesList.Add(rightHandle);
			return IssuanceLicense.GetRightFromHandle(rightHandle, out validFrom, out validUntil);
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00035228 File Offset: 0x00033828
		private void GetIssuanceLicenseInfo(out DateTime timeFrom, out DateTime timeUntil, DistributionPointInfo distributionPointInfo, out string distributionPointName, out string distributionPointUri, out ContentUser owner, out bool officialFlag)
		{
			uint num = 0U;
			uint num2 = 0U;
			bool flag = false;
			SafeRightsManagementPubHandle safeRightsManagementPubHandle = null;
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMGetIssuanceLicenseInfo(this._issuanceLicenseHandle, null, null, (uint)distributionPointInfo, ref num, null, ref num2, null, out safeRightsManagementPubHandle, out flag));
			if (safeRightsManagementPubHandle != null)
			{
				safeRightsManagementPubHandle.Dispose();
				safeRightsManagementPubHandle = null;
			}
			StringBuilder stringBuilder = null;
			checked
			{
				if (num > 0U)
				{
					stringBuilder = new StringBuilder((int)num);
				}
				StringBuilder stringBuilder2 = null;
				if (num2 > 0U)
				{
					stringBuilder2 = new StringBuilder((int)num2);
				}
				SystemTime systemTime = new SystemTime(DateTime.Now);
				SystemTime systemTime2 = new SystemTime(DateTime.Now);
				Errors.ThrowOnErrorCode(SafeNativeMethods.DRMGetIssuanceLicenseInfo(this._issuanceLicenseHandle, systemTime, systemTime2, (uint)distributionPointInfo, ref num, stringBuilder, ref num2, stringBuilder2, out safeRightsManagementPubHandle, out flag));
				timeFrom = systemTime.GetDateTime(DateTime.MinValue);
				timeUntil = systemTime2.GetDateTime(DateTime.MaxValue);
				if (stringBuilder != null)
				{
					distributionPointName = stringBuilder.ToString();
				}
				else
				{
					distributionPointName = null;
				}
				if (stringBuilder2 != null)
				{
					distributionPointUri = stringBuilder2.ToString();
				}
				else
				{
					distributionPointUri = null;
				}
				owner = null;
				if (safeRightsManagementPubHandle != null)
				{
					this._pubHandlesList.Add(safeRightsManagementPubHandle);
					if (!safeRightsManagementPubHandle.IsInvalid)
					{
						owner = IssuanceLicense.GetUserFromHandle(safeRightsManagementPubHandle);
					}
				}
				officialFlag = flag;
			}
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x00035332 File Offset: 0x00033932
		private void SetRevocationPoint(RevocationPoint revocationPoint)
		{
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMSetRevocationPoint(this._issuanceLicenseHandle, false, revocationPoint.Id, revocationPoint.IdType, revocationPoint.Url.AbsoluteUri, revocationPoint.Frequency, revocationPoint.Name, revocationPoint.PublicKey));
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00035370 File Offset: 0x00033970
		private RevocationPoint GetRevocationPoint()
		{
			uint num = 0U;
			uint num2 = 0U;
			uint num3 = 0U;
			uint num4 = 0U;
			uint num5 = 0U;
			SystemTime frequency = new SystemTime(DateTime.Now);
			int num6 = SafeNativeMethods.DRMGetRevocationPoint(this._issuanceLicenseHandle, ref num, null, ref num2, null, ref num3, null, frequency, ref num4, null, ref num5, null);
			if (num6 == -2147168432)
			{
				return null;
			}
			Errors.ThrowOnErrorCode(num6);
			StringBuilder stringBuilder = null;
			checked
			{
				if (num > 0U)
				{
					stringBuilder = new StringBuilder((int)num);
				}
				StringBuilder stringBuilder2 = null;
				if (num2 > 0U)
				{
					stringBuilder2 = new StringBuilder((int)num2);
				}
				StringBuilder stringBuilder3 = null;
				if (num3 > 0U)
				{
					stringBuilder3 = new StringBuilder((int)num3);
				}
				StringBuilder stringBuilder4 = null;
				if (num4 > 0U)
				{
					stringBuilder4 = new StringBuilder((int)num4);
				}
				StringBuilder stringBuilder5 = null;
				if (num5 > 0U)
				{
					stringBuilder5 = new StringBuilder((int)num5);
				}
				num6 = SafeNativeMethods.DRMGetRevocationPoint(this._issuanceLicenseHandle, ref num, stringBuilder, ref num2, stringBuilder2, ref num3, stringBuilder3, frequency, ref num4, stringBuilder4, ref num5, stringBuilder5);
				Errors.ThrowOnErrorCode(num6);
				return new RevocationPoint
				{
					Id = ((stringBuilder == null) ? null : stringBuilder.ToString()),
					IdType = ((stringBuilder2 == null) ? null : stringBuilder2.ToString()),
					Url = ((stringBuilder3 == null) ? null : new Uri(stringBuilder3.ToString())),
					Name = ((stringBuilder4 == null) ? null : stringBuilder4.ToString()),
					PublicKey = ((stringBuilder5 == null) ? null : stringBuilder5.ToString()),
					Frequency = frequency
				};
			}
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x000354B6 File Offset: 0x00033AB6
		private void CheckDisposed()
		{
			Invariant.Assert(this._issuanceLicenseHandle != null && !this._issuanceLicenseHandle.IsInvalid);
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x000354D8 File Offset: 0x00033AD8
		private string ConvertAuthenticationTypeToString(ContentUser user)
		{
			if (user.AuthenticationType == AuthenticationType.WindowsPassport)
			{
				return "Unspecified";
			}
			return user.AuthenticationType.ToString();
		}

		// Token: 0x040008DA RID: 2266
		private List<SafeRightsManagementPubHandle> _pubHandlesList = new List<SafeRightsManagementPubHandle>(50);

		// Token: 0x040008DB RID: 2267
		private SafeRightsManagementPubHandle _issuanceLicenseHandle;

		// Token: 0x040008DC RID: 2268
		private const string DefaultContentType = "MS-GUID";

		// Token: 0x040008DD RID: 2269
		private const string UnspecifiedAuthenticationType = "Unspecified";
	}
}
