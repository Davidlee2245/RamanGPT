using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.RightsManagement;
using System.Text;
using Microsoft.Win32;
using MS.Internal.WindowsBase;

namespace MS.Internal.Security.RightsManagement
{
	// Token: 0x0200006C RID: 108
	internal class ClientSession : IDisposable
	{
		// Token: 0x06000480 RID: 1152 RVA: 0x00032A3A File Offset: 0x0003103A
		internal ClientSession(ContentUser user) : this(user, UserActivationMode.Permanent)
		{
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00032A44 File Offset: 0x00031044
		internal ClientSession(ContentUser user, UserActivationMode userActivationMode)
		{
			Invariant.Assert(user != null);
			Invariant.Assert(userActivationMode == UserActivationMode.Permanent || userActivationMode == UserActivationMode.Temporary);
			this._user = user;
			this._userActivationMode = userActivationMode;
			this._callbackHandler = new CallbackHandler();
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMCreateClientSession(this._callbackHandler.CallbackDelegate, 1U, this._user.AuthenticationProviderType, this._user.Name, out this._hSession));
			Invariant.Assert(this._hSession != null && !this._hSession.IsInvalid);
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00032AD8 File Offset: 0x000310D8
		~ClientSession()
		{
			this.Dispose(false);
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x00032B08 File Offset: 0x00031108
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00032B18 File Offset: 0x00031118
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				try
				{
					if (this._cryptoProviderList != null)
					{
						foreach (CryptoProvider cryptoProvider in this._cryptoProviderList)
						{
							cryptoProvider.Dispose();
						}
					}
				}
				finally
				{
					this._cryptoProviderList = null;
					try
					{
						if (this._hSession != null && !this._hSession.IsInvalid)
						{
							if (this._userActivationMode == UserActivationMode.Temporary)
							{
								this.RemoveUsersCertificates(EnumerateLicenseFlags.SpecifiedClientLicensor);
								this.RemoveUsersCertificates(EnumerateLicenseFlags.SpecifiedGroupIdentity);
							}
							this._hSession.Dispose();
						}
					}
					finally
					{
						this._hSession = null;
						try
						{
							if (this._defaultLibraryHandle != null && !this._defaultLibraryHandle.IsInvalid)
							{
								this._defaultLibraryHandle.Dispose();
							}
						}
						finally
						{
							this._defaultLibraryHandle = null;
							try
							{
								if (this._envHandle != null && !this._envHandle.IsInvalid)
								{
									this._envHandle.Dispose();
								}
							}
							finally
							{
								this._envHandle = null;
								try
								{
									if (this._callbackHandler != null)
									{
										this._callbackHandler.Dispose();
									}
								}
								finally
								{
									this._callbackHandler = null;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00032C7C File Offset: 0x0003127C
		internal static ClientSession DefaultUserClientSession(AuthenticationType authentication)
		{
			return new ClientSession(new ContentUser("DefaultUser@DefaultDomain.DefaultCom", authentication));
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00032C8E File Offset: 0x0003128E
		internal bool IsMachineActivated()
		{
			this.CheckDisposed();
			return this.IsActivated(ActivationFlags.Machine) && this.GetMachineCert() != null;
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x00032CAC File Offset: 0x000312AC
		internal void ActivateMachine(AuthenticationType authentication)
		{
			this.CheckDisposed();
			ActivationFlags activationFlags = ActivationFlags.Machine | ActivationFlags.Silent;
			this.Activate(activationFlags, null);
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x00032CCC File Offset: 0x000312CC
		internal bool IsUserActivated()
		{
			this.CheckDisposed();
			if (!this.IsActivated(ActivationFlags.GroupIdentity))
			{
				return false;
			}
			string groupIdentityCert = this.GetGroupIdentityCert();
			if (groupIdentityCert == null)
			{
				return false;
			}
			ContentUser contentUser = ClientSession.ExtractUserFromCertificateChain(groupIdentityCert);
			return contentUser != null && this._user.GenericEquals(contentUser);
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00032D10 File Offset: 0x00031310
		internal ContentUser ActivateUser(AuthenticationType authentication, UserActivationMode userActivationMode)
		{
			this.CheckDisposed();
			ActivationFlags activationFlags = ActivationFlags.GroupIdentity;
			if (this._user.AuthenticationType == AuthenticationType.Windows)
			{
				activationFlags |= ActivationFlags.Silent;
			}
			if (userActivationMode == UserActivationMode.Temporary)
			{
				activationFlags |= ActivationFlags.Temporary;
			}
			return ClientSession.ExtractUserFromCertificate(this.Activate(activationFlags, this.GetCertificationUrl(authentication)));
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00032D52 File Offset: 0x00031352
		internal bool IsClientLicensorCertificatePresent()
		{
			this.CheckDisposed();
			return this.GetClientLicensorCert() != null;
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00032D64 File Offset: 0x00031364
		internal void AcquireClientLicensorCertificate()
		{
			this.CheckDisposed();
			Uri clientLicensorUrl = this.GetClientLicensorUrl(this._user.AuthenticationType);
			string groupIdentityCert = this.GetGroupIdentityCert();
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMAcquireLicense(this._hSession, 0U, groupIdentityCert, null, null, clientLicensorUrl.AbsoluteUri, IntPtr.Zero));
			this._callbackHandler.WaitForCompletion();
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00032DBC File Offset: 0x000313BC
		internal void BuildSecureEnvironment(string applicationManifest)
		{
			this.CheckDisposed();
			Invariant.Assert(this._envHandle == null);
			string securityProviderPath = ClientSession.GetSecurityProviderPath();
			string machineCert = this.GetMachineCert();
			this._defaultLibraryHandle = null;
			this._envHandle = null;
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMInitEnvironment(0U, 1U, securityProviderPath, applicationManifest, machineCert, out this._envHandle, out this._defaultLibraryHandle));
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00032E13 File Offset: 0x00031413
		private bool IsActivated(ActivationFlags activateFlags)
		{
			this.CheckDisposed();
			return SafeNativeMethods.DRMIsActivated(this._hSession, (uint)activateFlags, null) == 0;
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x00032E2B File Offset: 0x0003142B
		internal string GetMachineCert()
		{
			this.CheckDisposed();
			return this.EnumerateLicense(EnumerateLicenseFlags.Machine, 0);
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00032E3C File Offset: 0x0003143C
		internal List<string> EnumerateUsersCertificateIds(ContentUser user, EnumerateLicenseFlags certificateType)
		{
			this.CheckDisposed();
			if (certificateType != EnumerateLicenseFlags.Machine && certificateType != EnumerateLicenseFlags.GroupIdentity && certificateType != EnumerateLicenseFlags.GroupIdentityName && certificateType != EnumerateLicenseFlags.GroupIdentityLid && certificateType != EnumerateLicenseFlags.SpecifiedGroupIdentity && certificateType != EnumerateLicenseFlags.Eul && certificateType != EnumerateLicenseFlags.EulLid && certificateType != EnumerateLicenseFlags.ClientLicensor && certificateType != EnumerateLicenseFlags.ClientLicensorLid && certificateType != EnumerateLicenseFlags.SpecifiedClientLicensor && certificateType != EnumerateLicenseFlags.RevocationList && certificateType != EnumerateLicenseFlags.RevocationListLid && certificateType != EnumerateLicenseFlags.Expired)
			{
				throw new ArgumentOutOfRangeException("certificateType");
			}
			List<string> list = new List<string>();
			int num = 0;
			for (;;)
			{
				string text = this.EnumerateLicense(certificateType, num);
				if (text == null)
				{
					break;
				}
				ContentUser userObj = ClientSession.ExtractUserFromCertificateChain(text);
				if (user.GenericEquals(userObj))
				{
					list.Add(ClientSession.ExtractCertificateIdFromCertificateChain(text));
				}
				num++;
			}
			return list;
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x00032EE0 File Offset: 0x000314E0
		internal void DeleteLicense(string licenseId)
		{
			this.CheckDisposed();
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMDeleteLicense(this._hSession, licenseId));
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00032EFC File Offset: 0x000314FC
		internal void RemoveUsersCertificates(EnumerateLicenseFlags certificateType)
		{
			this.CheckDisposed();
			Invariant.Assert(certificateType == EnumerateLicenseFlags.SpecifiedClientLicensor || certificateType == EnumerateLicenseFlags.SpecifiedGroupIdentity);
			foreach (object obj in ClientSession.EnumerateAllValuesOnSession(this._hSession, certificateType))
			{
				string certificateChain = (string)obj;
				this.DeleteLicense(ClientSession.ExtractCertificateIdFromCertificateChain(certificateChain));
			}
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x00032F7C File Offset: 0x0003157C
		private string GetClientLicensorCert()
		{
			return this.GetLatestCertificate(EnumerateLicenseFlags.SpecifiedClientLicensor);
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00032F89 File Offset: 0x00031589
		private string GetGroupIdentityCert()
		{
			return this.GetLatestCertificate(EnumerateLicenseFlags.SpecifiedGroupIdentity);
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00032F94 File Offset: 0x00031594
		private string GetLatestCertificate(EnumerateLicenseFlags enumerateLicenseFlags)
		{
			int num = 0;
			string text = this.EnumerateLicense(enumerateLicenseFlags, num);
			if (text == null)
			{
				return null;
			}
			DateTime t = ClientSession.ExtractIssuedTimeFromCertificateChain(text, DateTime.MinValue);
			while (text != null)
			{
				num++;
				string text2 = this.EnumerateLicense(enumerateLicenseFlags, num);
				if (text2 == null)
				{
					break;
				}
				DateTime dateTime = ClientSession.ExtractIssuedTimeFromCertificateChain(text2, DateTime.MinValue);
				if (DateTime.Compare(t, dateTime) < 0)
				{
					text = text2;
					t = dateTime;
				}
			}
			return text;
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x00032FF0 File Offset: 0x000315F0
		private static ArrayList EnumerateAllValuesOnSession(SafeRightsManagementSessionHandle sessionHandle, EnumerateLicenseFlags enumerateLicenseFlags)
		{
			ArrayList arrayList = new ArrayList(5);
			int num = 0;
			for (;;)
			{
				string licenseOnSession = ClientSession.GetLicenseOnSession(sessionHandle, enumerateLicenseFlags, num);
				if (licenseOnSession == null)
				{
					break;
				}
				arrayList.Add(licenseOnSession);
				num++;
			}
			return arrayList;
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x00033024 File Offset: 0x00031624
		internal static string GetLicenseOnSession(SafeRightsManagementSessionHandle sessionHandle, EnumerateLicenseFlags enumerateLicenseFlags, int index)
		{
			Invariant.Assert(index >= 0);
			if (enumerateLicenseFlags != EnumerateLicenseFlags.Machine && enumerateLicenseFlags != EnumerateLicenseFlags.GroupIdentity && enumerateLicenseFlags != EnumerateLicenseFlags.GroupIdentityName && enumerateLicenseFlags != EnumerateLicenseFlags.GroupIdentityLid && enumerateLicenseFlags != EnumerateLicenseFlags.SpecifiedGroupIdentity && enumerateLicenseFlags != EnumerateLicenseFlags.Eul && enumerateLicenseFlags != EnumerateLicenseFlags.EulLid && enumerateLicenseFlags != EnumerateLicenseFlags.ClientLicensor && enumerateLicenseFlags != EnumerateLicenseFlags.ClientLicensorLid && enumerateLicenseFlags != EnumerateLicenseFlags.SpecifiedClientLicensor && enumerateLicenseFlags != EnumerateLicenseFlags.RevocationList && enumerateLicenseFlags != EnumerateLicenseFlags.RevocationListLid && enumerateLicenseFlags != EnumerateLicenseFlags.Expired)
			{
				throw new ArgumentOutOfRangeException("enumerateLicenseFlags");
			}
			bool flag = false;
			uint num = 0U;
			int num2 = SafeNativeMethods.DRMEnumerateLicense(sessionHandle, (uint)enumerateLicenseFlags, (uint)index, ref flag, ref num, null);
			if (num2 == -2147168461)
			{
				return null;
			}
			Errors.ThrowOnErrorCode(num2);
			if (num > 2147483647U)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder(checked((int)num));
			num2 = SafeNativeMethods.DRMEnumerateLicense(sessionHandle, (uint)enumerateLicenseFlags, (uint)index, ref flag, ref num, stringBuilder);
			Errors.ThrowOnErrorCode(num2);
			return stringBuilder.ToString();
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x000330E9 File Offset: 0x000316E9
		internal string EnumerateLicense(EnumerateLicenseFlags enumerateLicenseFlags, int index)
		{
			this.CheckDisposed();
			return ClientSession.GetLicenseOnSession(this._hSession, enumerateLicenseFlags, index);
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x00033100 File Offset: 0x00031700
		internal PublishLicense SignIssuanceLicense(IssuanceLicense issuanceLicense, out UseLicense authorUseLicense)
		{
			this.CheckDisposed();
			Invariant.Assert(issuanceLicense != null);
			Invariant.Assert(!this._envHandle.IsInvalid);
			PublishLicense result;
			using (CallbackHandler callbackHandler = new CallbackHandler())
			{
				string text = this.GetClientLicensorCert();
				if (text == null)
				{
					throw new RightsManagementException(SR.Get("UserHasNoClientLicensorCert"));
				}
				text = text.Trim();
				if (text.Length == 0)
				{
					throw new RightsManagementException(SR.Get("UserHasNoClientLicensorCert"));
				}
				Errors.ThrowOnErrorCode(SafeNativeMethods.DRMGetSignedIssuanceLicense(this._envHandle, issuanceLicense.Handle, 50U, null, 0U, "AES", text, callbackHandler.CallbackDelegate, null, 0U));
				callbackHandler.WaitForCompletion();
				PublishLicense publishLicense = new PublishLicense(callbackHandler.CallbackData);
				authorUseLicense = new UseLicense(ClientSession.GetOwnerLicense(issuanceLicense.Handle));
				result = publishLicense;
			}
			return result;
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x000331D8 File Offset: 0x000317D8
		internal UseLicense AcquireUseLicense(string publishLicense, bool noUI)
		{
			this.CheckDisposed();
			Invariant.Assert(!this._envHandle.IsInvalid);
			SafeRightsManagementSessionHandle safeRightsManagementSessionHandle = null;
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMCreateLicenseStorageSession(this._envHandle, this._defaultLibraryHandle, this._hSession, 0U, publishLicense, out safeRightsManagementSessionHandle));
			UseLicense result;
			using (safeRightsManagementSessionHandle)
			{
				uint num = 0U;
				if (noUI)
				{
					num |= 16U;
				}
				string groupIdentityCert = this.GetGroupIdentityCert();
				ArrayList oldList = ClientSession.EnumerateAllValuesOnSession(safeRightsManagementSessionHandle, EnumerateLicenseFlags.EulLid);
				Errors.ThrowOnErrorCode(SafeNativeMethods.DRMAcquireLicense(safeRightsManagementSessionHandle, num, groupIdentityCert, null, null, null, IntPtr.Zero));
				this._callbackHandler.WaitForCompletion();
				ArrayList newList = ClientSession.EnumerateAllValuesOnSession(safeRightsManagementSessionHandle, EnumerateLicenseFlags.EulLid);
				int num2 = ClientSession.FindNewEntryIndex(oldList, newList);
				if (num2 < 0)
				{
					throw new RightsManagementException(RightsManagementFailureCode.LicenseAcquisitionFailed);
				}
				result = new UseLicense(ClientSession.GetLicenseOnSession(safeRightsManagementSessionHandle, EnumerateLicenseFlags.Eul, num2));
			}
			return result;
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x000332B0 File Offset: 0x000318B0
		private static int FindNewEntryIndex(ArrayList oldList, ArrayList newList)
		{
			Invariant.Assert(oldList != null && newList != null);
			for (int i = 0; i < newList.Count; i++)
			{
				string strA = (string)newList[i];
				bool flag = false;
				foreach (object obj in oldList)
				{
					string strB = (string)obj;
					if (string.CompareOrdinal(strA, strB) == 0)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x00033344 File Offset: 0x00031944
		private CryptoProvider BindUseLicense(string serializedUseLicense, List<RightNameExpirationInfoPair> unboundRightsList, BoundLicenseParams boundLicenseParams, out int theFirstHrFailureCode)
		{
			List<SafeRightsManagementHandle> list = new List<SafeRightsManagementHandle>(unboundRightsList.Count);
			List<RightNameExpirationInfoPair> list2 = new List<RightNameExpirationInfoPair>(unboundRightsList.Count);
			CryptoProvider result;
			try
			{
				theFirstHrFailureCode = 0;
				foreach (RightNameExpirationInfoPair rightNameExpirationInfoPair in unboundRightsList)
				{
					boundLicenseParams.wszRightsRequested = rightNameExpirationInfoPair.RightName;
					SafeRightsManagementHandle safeRightsManagementHandle = null;
					uint num = 0U;
					int num2 = SafeNativeMethods.DRMCreateBoundLicense(this._envHandle, boundLicenseParams, serializedUseLicense, out safeRightsManagementHandle, out num);
					if (safeRightsManagementHandle != null && num2 == 0)
					{
						list.Add(safeRightsManagementHandle);
						list2.Add(rightNameExpirationInfoPair);
					}
					if (theFirstHrFailureCode == 0 && num2 != 0)
					{
						theFirstHrFailureCode = num2;
					}
				}
				if (list.Count > 0)
				{
					ContentUser owner = ClientSession.ExtractUserFromCertificateChain(boundLicenseParams.wszDefaultEnablingPrincipalCredentials);
					CryptoProvider cryptoProvider = new CryptoProvider(list, list2, owner);
					this.CryptoProviderList.Add(cryptoProvider);
					result = cryptoProvider;
				}
				else
				{
					result = null;
				}
			}
			catch
			{
				foreach (SafeRightsManagementHandle safeRightsManagementHandle2 in list)
				{
					safeRightsManagementHandle2.Dispose();
				}
				throw;
			}
			return result;
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00033478 File Offset: 0x00031A78
		internal CryptoProvider TryBindUseLicenseToAllIdentites(string serializedUseLicense)
		{
			this.CheckDisposed();
			Invariant.Assert(serializedUseLicense != null);
			int num = 0;
			int num2 = 0;
			string wszRightsGroup;
			List<RightNameExpirationInfoPair> rightsInfoFromUseLicense = ClientSession.GetRightsInfoFromUseLicense(serializedUseLicense, out wszRightsGroup);
			BoundLicenseParams boundLicenseParams = new BoundLicenseParams();
			boundLicenseParams.uVersion = 0U;
			boundLicenseParams.hEnablingPrincipal = 0U;
			boundLicenseParams.hSecureStore = 0U;
			boundLicenseParams.wszRightsGroup = wszRightsGroup;
			string drmidid;
			string drmididType;
			ClientSession.GetContentIdFromLicense(serializedUseLicense, out drmidid, out drmididType);
			boundLicenseParams.DRMIDuVersion = 0U;
			boundLicenseParams.DRMIDIdType = drmididType;
			boundLicenseParams.DRMIDId = drmidid;
			boundLicenseParams.cAuthenticatorCount = 0U;
			boundLicenseParams.rghAuthenticators = IntPtr.Zero;
			string text = this.GetGroupIdentityCert();
			boundLicenseParams.wszDefaultEnablingPrincipalCredentials = text;
			boundLicenseParams.dwFlags = 0U;
			CryptoProvider cryptoProvider = this.BindUseLicense(serializedUseLicense, rightsInfoFromUseLicense, boundLicenseParams, out num);
			if (cryptoProvider != null)
			{
				return cryptoProvider;
			}
			if (num2 == 0 && num != 0)
			{
				num2 = num;
			}
			int num3 = 0;
			for (;;)
			{
				text = this.EnumerateLicense(EnumerateLicenseFlags.GroupIdentity, num3);
				if (text == null)
				{
					goto IL_F1;
				}
				num3++;
				boundLicenseParams.wszDefaultEnablingPrincipalCredentials = text;
				cryptoProvider = this.BindUseLicense(serializedUseLicense, rightsInfoFromUseLicense, boundLicenseParams, out num);
				if (cryptoProvider != null)
				{
					break;
				}
				if (num2 == 0 && num != 0)
				{
					num2 = num;
				}
			}
			return cryptoProvider;
			IL_F1:
			Invariant.Assert(num2 != 0);
			Errors.ThrowOnErrorCode(num2);
			return null;
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00033588 File Offset: 0x00031B88
		private Uri GetCertificationUrl(AuthenticationType authentication)
		{
			Uri uri;
			if (authentication == AuthenticationType.Windows)
			{
				uri = this.GetServiceLocation(ServiceType.Certification, ServiceLocation.Enterprise, null);
				if (uri == null)
				{
					uri = this.GetServiceLocation(ServiceType.Certification, ServiceLocation.Internet, null);
				}
			}
			else
			{
				uri = ClientSession.GetRegistryPassportCertificationUrl();
				if (uri == null)
				{
					uri = this.GetServiceLocation(ServiceType.Certification, ServiceLocation.Internet, null);
				}
			}
			return uri;
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x000335D4 File Offset: 0x00031BD4
		private static Uri GetRegistryPassportCertificationUrl()
		{
			RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("Software\\Microsoft\\MSDRM\\ServiceLocation\\PassportActivation");
			if (registryKey == null)
			{
				return null;
			}
			string text = registryKey.GetValue(null) as string;
			if (text != null)
			{
				return new Uri(text);
			}
			return null;
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x00033610 File Offset: 0x00031C10
		private Uri GetClientLicensorUrl(AuthenticationType authentication)
		{
			Uri serviceLocation = this.GetServiceLocation(ServiceType.ClientLicensor, ServiceLocation.Enterprise, null);
			if (serviceLocation == null)
			{
				serviceLocation = this.GetServiceLocation(ServiceType.ClientLicensor, ServiceLocation.Internet, null);
			}
			return serviceLocation;
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x0003363C File Offset: 0x00031C3C
		private string Activate(ActivationFlags activationFlags, Uri url)
		{
			ActivationServerInfo activationServerInfo = null;
			if (url != null)
			{
				activationServerInfo = new ActivationServerInfo();
				activationServerInfo.PubKey = null;
				activationServerInfo.Url = url.AbsoluteUri;
				activationServerInfo.Version = 1U;
			}
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMActivate(this._hSession, (uint)activationFlags, 0U, activationServerInfo, IntPtr.Zero, IntPtr.Zero));
			this._callbackHandler.WaitForCompletion();
			return this._callbackHandler.CallbackData;
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x000336A8 File Offset: 0x00031CA8
		private Uri GetServiceLocation(ServiceType serviceType, ServiceLocation serviceLocation, string issuanceLicense)
		{
			uint num = 0U;
			int num2 = SafeNativeMethods.DRMGetServiceLocation(this._hSession, (uint)serviceType, (uint)serviceLocation, issuanceLicense, ref num, null);
			if (num2 == -2147168439)
			{
				return null;
			}
			Errors.ThrowOnErrorCode(num2);
			StringBuilder stringBuilder = new StringBuilder(checked((int)num));
			num2 = SafeNativeMethods.DRMGetServiceLocation(this._hSession, (uint)serviceType, (uint)serviceLocation, issuanceLicense, ref num, stringBuilder);
			Errors.ThrowOnErrorCode(num2);
			return new Uri(stringBuilder.ToString());
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00033708 File Offset: 0x00031D08
		internal static string GetOwnerLicense(SafeRightsManagementPubHandle issuanceLicenseHandle)
		{
			Invariant.Assert(!issuanceLicenseHandle.IsInvalid);
			uint num = 0U;
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMGetOwnerLicense(issuanceLicenseHandle, ref num, null));
			StringBuilder stringBuilder = new StringBuilder(checked((int)num));
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMGetOwnerLicense(issuanceLicenseHandle, ref num, stringBuilder));
			return stringBuilder.ToString();
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00033754 File Offset: 0x00031D54
		private static string GetElementFromCertificateChain(string certificateChain, int index)
		{
			Invariant.Assert(index >= 0);
			Invariant.Assert(certificateChain != null);
			uint num = 0U;
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMDeconstructCertificateChain(certificateChain, (uint)index, ref num, null));
			StringBuilder stringBuilder = new StringBuilder(checked((int)num));
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMDeconstructCertificateChain(certificateChain, (uint)index, ref num, stringBuilder));
			return stringBuilder.ToString();
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x000337A8 File Offset: 0x00031DA8
		private static string GetUnboundLicenseStringAttribute(SafeRightsManagementQueryHandle queryHandle, string attributeType, uint attributeIndex)
		{
			uint num = 0U;
			uint num3;
			int num2 = SafeNativeMethods.DRMGetUnboundLicenseAttribute(queryHandle, attributeType, attributeIndex, out num3, ref num, null);
			if (num2 == -2147168490)
			{
				return null;
			}
			Errors.ThrowOnErrorCode(num2);
			if (num < 2U)
			{
				return null;
			}
			byte[] array = new byte[checked((int)num)];
			num2 = SafeNativeMethods.DRMGetUnboundLicenseAttribute(queryHandle, attributeType, attributeIndex, out num3, ref num, array);
			Errors.ThrowOnErrorCode(num2);
			return Encoding.Unicode.GetString(array, 0, array.Length - 2);
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x0003380C File Offset: 0x00031E0C
		private static DateTime GetUnboundLicenseDateTimeAttribute(SafeRightsManagementQueryHandle queryHandle, string attributeType, uint attributeIndex, DateTime defaultValue)
		{
			uint size = SystemTime.Size;
			byte[] array = new byte[size];
			uint num2;
			int num = SafeNativeMethods.DRMGetUnboundLicenseAttribute(queryHandle, attributeType, attributeIndex, out num2, ref size, array);
			if (num2 != 3U)
			{
				throw new RightsManagementException(RightsManagementFailureCode.InvalidLicense);
			}
			if (num == -2147168461 || num == -2147168490)
			{
				return defaultValue;
			}
			Errors.ThrowOnErrorCode(num);
			return new SystemTime(array).GetDateTime(defaultValue);
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00033867 File Offset: 0x00031E67
		internal static ContentUser ExtractUserFromCertificateChain(string certificateChain)
		{
			Invariant.Assert(certificateChain != null);
			return ClientSession.ExtractUserFromCertificate(ClientSession.GetElementFromCertificateChain(certificateChain, 0));
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x0003387E File Offset: 0x00031E7E
		private static DateTime ExtractIssuedTimeFromCertificateChain(string certificateChain, DateTime defaultValue)
		{
			Invariant.Assert(certificateChain != null);
			return ClientSession.ExtractIssuedTimeFromCertificate(ClientSession.GetElementFromCertificateChain(certificateChain, 0), defaultValue);
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00033898 File Offset: 0x00031E98
		private static DateTime ExtractIssuedTimeFromCertificate(string certificate, DateTime defaultValue)
		{
			SafeRightsManagementQueryHandle safeRightsManagementQueryHandle = null;
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMParseUnboundLicense(certificate, out safeRightsManagementQueryHandle));
			DateTime unboundLicenseDateTimeAttribute;
			using (safeRightsManagementQueryHandle)
			{
				unboundLicenseDateTimeAttribute = ClientSession.GetUnboundLicenseDateTimeAttribute(safeRightsManagementQueryHandle, "issued-time", 0U, defaultValue);
			}
			return unboundLicenseDateTimeAttribute;
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x000338E4 File Offset: 0x00031EE4
		internal static ContentUser ExtractUserFromCertificate(string certificate)
		{
			SafeRightsManagementQueryHandle safeRightsManagementQueryHandle = null;
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMParseUnboundLicense(certificate, out safeRightsManagementQueryHandle));
			ContentUser result;
			using (safeRightsManagementQueryHandle)
			{
				SafeRightsManagementQueryHandle safeRightsManagementQueryHandle3 = null;
				Errors.ThrowOnErrorCode(SafeNativeMethods.DRMGetUnboundLicenseObject(safeRightsManagementQueryHandle, "issued-principal", 0U, out safeRightsManagementQueryHandle3));
				using (safeRightsManagementQueryHandle3)
				{
					string unboundLicenseStringAttribute = ClientSession.GetUnboundLicenseStringAttribute(safeRightsManagementQueryHandle3, "name", 0U);
					string unboundLicenseStringAttribute2 = ClientSession.GetUnboundLicenseStringAttribute(safeRightsManagementQueryHandle3, "id-type", 0U);
					if (string.CompareOrdinal(AuthenticationType.Windows.ToString().ToUpper(CultureInfo.InvariantCulture), unboundLicenseStringAttribute2.ToUpper(CultureInfo.InvariantCulture)) == 0)
					{
						result = new ContentUser(unboundLicenseStringAttribute, AuthenticationType.Windows);
					}
					else
					{
						result = new ContentUser(unboundLicenseStringAttribute, AuthenticationType.Passport);
					}
				}
			}
			return result;
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x000339AC File Offset: 0x00031FAC
		internal static string ExtractCertificateIdFromCertificateChain(string certificateChain)
		{
			Invariant.Assert(certificateChain != null);
			return ClientSession.ExtractCertificateIdFromCertificate(ClientSession.GetElementFromCertificateChain(certificateChain, 0));
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x000339C4 File Offset: 0x00031FC4
		internal static string ExtractCertificateIdFromCertificate(string certificate)
		{
			SafeRightsManagementQueryHandle safeRightsManagementQueryHandle = null;
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMParseUnboundLicense(certificate, out safeRightsManagementQueryHandle));
			string unboundLicenseStringAttribute;
			using (safeRightsManagementQueryHandle)
			{
				unboundLicenseStringAttribute = ClientSession.GetUnboundLicenseStringAttribute(safeRightsManagementQueryHandle, "id-value", 0U);
			}
			return unboundLicenseStringAttribute;
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00033A0C File Offset: 0x0003200C
		internal static Dictionary<string, string> ExtractApplicationSpecificDataFromLicense(string useLicenseChain)
		{
			Invariant.Assert(useLicenseChain != null);
			Dictionary<string, string> dictionary = new Dictionary<string, string>(3, StringComparer.Ordinal);
			string elementFromCertificateChain = ClientSession.GetElementFromCertificateChain(useLicenseChain, 0);
			Invariant.Assert(elementFromCertificateChain != null);
			SafeRightsManagementQueryHandle safeRightsManagementQueryHandle = null;
			int hr = SafeNativeMethods.DRMParseUnboundLicense(elementFromCertificateChain, out safeRightsManagementQueryHandle);
			Errors.ThrowOnErrorCode(hr);
			using (safeRightsManagementQueryHandle)
			{
				uint num = 0U;
				for (;;)
				{
					string unboundLicenseStringAttribute = ClientSession.GetUnboundLicenseStringAttribute(safeRightsManagementQueryHandle, "appdata-name", num);
					if (unboundLicenseStringAttribute == null)
					{
						break;
					}
					Errors.ThrowOnErrorCode(hr);
					string unboundLicenseStringAttribute2 = ClientSession.GetUnboundLicenseStringAttribute(safeRightsManagementQueryHandle, "appdata-value", num);
					Errors.ThrowOnErrorCode(hr);
					dictionary.Add(unboundLicenseStringAttribute, unboundLicenseStringAttribute2);
					num += 1U;
				}
			}
			return dictionary;
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00033AB0 File Offset: 0x000320B0
		internal static void GetContentIdFromLicense(string useLicenseChain, out string contentId, out string contentIdType)
		{
			Invariant.Assert(useLicenseChain != null);
			string elementFromCertificateChain = ClientSession.GetElementFromCertificateChain(useLicenseChain, 0);
			Invariant.Assert(elementFromCertificateChain != null);
			SafeRightsManagementQueryHandle safeRightsManagementQueryHandle = null;
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMParseUnboundLicense(elementFromCertificateChain, out safeRightsManagementQueryHandle));
			using (safeRightsManagementQueryHandle)
			{
				SafeRightsManagementQueryHandle safeRightsManagementQueryHandle3 = null;
				Errors.ThrowOnErrorCode(SafeNativeMethods.DRMGetUnboundLicenseObject(safeRightsManagementQueryHandle, "work", 0U, out safeRightsManagementQueryHandle3));
				using (safeRightsManagementQueryHandle3)
				{
					contentIdType = ClientSession.GetUnboundLicenseStringAttribute(safeRightsManagementQueryHandle3, "id-type", 0U);
					contentId = ClientSession.GetUnboundLicenseStringAttribute(safeRightsManagementQueryHandle3, "id-value", 0U);
				}
			}
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00033B4C File Offset: 0x0003214C
		private static List<RightNameExpirationInfoPair> GetRightsInfoFromUseLicense(string useLicenseChain, out string rightGroupName)
		{
			Invariant.Assert(useLicenseChain != null);
			string elementFromCertificateChain = ClientSession.GetElementFromCertificateChain(useLicenseChain, 0);
			Invariant.Assert(elementFromCertificateChain != null);
			List<RightNameExpirationInfoPair> list = new List<RightNameExpirationInfoPair>(10);
			SafeRightsManagementQueryHandle safeRightsManagementQueryHandle = null;
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMParseUnboundLicense(elementFromCertificateChain, out safeRightsManagementQueryHandle));
			using (safeRightsManagementQueryHandle)
			{
				SafeRightsManagementQueryHandle safeRightsManagementQueryHandle3 = null;
				Errors.ThrowOnErrorCode(SafeNativeMethods.DRMGetUnboundLicenseObject(safeRightsManagementQueryHandle, "work", 0U, out safeRightsManagementQueryHandle3));
				using (safeRightsManagementQueryHandle3)
				{
					SafeRightsManagementQueryHandle safeRightsManagementQueryHandle5 = null;
					Errors.ThrowOnErrorCode(SafeNativeMethods.DRMGetUnboundLicenseObject(safeRightsManagementQueryHandle3, "rights-group", 0U, out safeRightsManagementQueryHandle5));
					using (safeRightsManagementQueryHandle5)
					{
						rightGroupName = ClientSession.GetUnboundLicenseStringAttribute(safeRightsManagementQueryHandle5, "name", 0U);
						uint num = 0U;
						for (;;)
						{
							RightNameExpirationInfoPair rightInfoFromRightGroupQueryHandle = ClientSession.GetRightInfoFromRightGroupQueryHandle(safeRightsManagementQueryHandle5, num);
							if (rightInfoFromRightGroupQueryHandle == null)
							{
								break;
							}
							list.Add(rightInfoFromRightGroupQueryHandle);
							num += 1U;
						}
					}
				}
			}
			return list;
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00033C3C File Offset: 0x0003223C
		private static RightNameExpirationInfoPair GetRightInfoFromRightGroupQueryHandle(SafeRightsManagementQueryHandle rightGroupQueryHandle, uint rightIndex)
		{
			SafeRightsManagementQueryHandle safeRightsManagementQueryHandle = null;
			int num = SafeNativeMethods.DRMGetUnboundLicenseObject(rightGroupQueryHandle, "right", rightIndex, out safeRightsManagementQueryHandle);
			if (num == -2147168461 || num == -2147168490)
			{
				return null;
			}
			Errors.ThrowOnErrorCode(num);
			RightNameExpirationInfoPair result;
			using (safeRightsManagementQueryHandle)
			{
				string unboundLicenseStringAttribute = ClientSession.GetUnboundLicenseStringAttribute(safeRightsManagementQueryHandle, "name", 0U);
				DateTime validFrom = DateTime.MinValue;
				DateTime validUntil = DateTime.MaxValue;
				SafeRightsManagementQueryHandle safeRightsManagementQueryHandle3 = null;
				num = SafeNativeMethods.DRMGetUnboundLicenseObject(safeRightsManagementQueryHandle, "condition-list", 0U, out safeRightsManagementQueryHandle3);
				if (num >= 0)
				{
					using (safeRightsManagementQueryHandle3)
					{
						SafeRightsManagementQueryHandle safeRightsManagementQueryHandle5 = null;
						num = SafeNativeMethods.DRMGetUnboundLicenseObject(safeRightsManagementQueryHandle3, "rangetime-condition", 0U, out safeRightsManagementQueryHandle5);
						if (num != -2147168461 && num != -2147168490)
						{
							Errors.ThrowOnErrorCode(num);
							using (safeRightsManagementQueryHandle5)
							{
								validFrom = ClientSession.GetUnboundLicenseDateTimeAttribute(safeRightsManagementQueryHandle5, "from-time", 0U, DateTime.MinValue);
								validUntil = ClientSession.GetUnboundLicenseDateTimeAttribute(safeRightsManagementQueryHandle5, "until-time", 0U, DateTime.MaxValue);
							}
						}
					}
				}
				result = new RightNameExpirationInfoPair(unboundLicenseStringAttribute, validFrom, validUntil);
			}
			return result;
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00033D5C File Offset: 0x0003235C
		internal static string GetContentIdFromPublishLicense(string publishLicense)
		{
			Invariant.Assert(publishLicense != null);
			SafeRightsManagementQueryHandle safeRightsManagementQueryHandle = null;
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMParseUnboundLicense(publishLicense, out safeRightsManagementQueryHandle));
			string unboundLicenseStringAttribute;
			using (safeRightsManagementQueryHandle)
			{
				SafeRightsManagementQueryHandle safeRightsManagementQueryHandle3 = null;
				Errors.ThrowOnErrorCode(SafeNativeMethods.DRMGetUnboundLicenseObject(safeRightsManagementQueryHandle, "work", 0U, out safeRightsManagementQueryHandle3));
				using (safeRightsManagementQueryHandle3)
				{
					unboundLicenseStringAttribute = ClientSession.GetUnboundLicenseStringAttribute(safeRightsManagementQueryHandle3, "id-value", 0U);
				}
			}
			return unboundLicenseStringAttribute;
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00033DDC File Offset: 0x000323DC
		internal static Uri GetUseLicenseAcquisitionUriFromPublishLicense(string publishLicense)
		{
			string text;
			string uriString;
			ClientSession.GetDistributionPointInfoFromPublishLicense(publishLicense, "License-Acquisition-URL", out text, out uriString);
			return new Uri(uriString);
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x00033E00 File Offset: 0x00032400
		internal static void GetReferralInfoFromPublishLicense(string publishLicense, out string referralInfoName, out Uri referralInfoUri)
		{
			string text;
			string text2;
			ClientSession.GetDistributionPointInfoFromPublishLicense(publishLicense, "Referral-Info", out text, out text2);
			referralInfoName = text;
			if (text2 != null)
			{
				referralInfoUri = new Uri(text2);
				return;
			}
			referralInfoUri = null;
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x00033E30 File Offset: 0x00032430
		private static void GetDistributionPointInfoFromPublishLicense(string publishLicense, string distributionPointType, out string nameAttributeValue, out string addressAttributeValue)
		{
			Invariant.Assert(publishLicense != null);
			nameAttributeValue = null;
			addressAttributeValue = null;
			SafeRightsManagementQueryHandle safeRightsManagementQueryHandle = null;
			int num = SafeNativeMethods.DRMParseUnboundLicense(publishLicense, out safeRightsManagementQueryHandle);
			Errors.ThrowOnErrorCode(num);
			using (safeRightsManagementQueryHandle)
			{
				uint num2 = 0U;
				for (;;)
				{
					SafeRightsManagementQueryHandle safeRightsManagementQueryHandle3 = null;
					num = SafeNativeMethods.DRMGetUnboundLicenseObject(safeRightsManagementQueryHandle, "distribution-point", num2, out safeRightsManagementQueryHandle3);
					if (num == -2147168490)
					{
						break;
					}
					Errors.ThrowOnErrorCode(num);
					using (safeRightsManagementQueryHandle3)
					{
						if (string.CompareOrdinal(ClientSession.GetUnboundLicenseStringAttribute(safeRightsManagementQueryHandle3, "object-type", 0U), distributionPointType) == 0)
						{
							nameAttributeValue = ClientSession.GetUnboundLicenseStringAttribute(safeRightsManagementQueryHandle3, "name", 0U);
							addressAttributeValue = ClientSession.GetUnboundLicenseStringAttribute(safeRightsManagementQueryHandle3, "address-value", 0U);
							break;
						}
					}
					num2 += 1U;
				}
			}
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00033EF8 File Offset: 0x000324F8
		internal static string GetSecurityProviderPath()
		{
			uint num = 0U;
			uint num2 = 0U;
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMGetSecurityProvider(0U, ref num, null, ref num2, null));
			checked
			{
				StringBuilder type = new StringBuilder((int)num);
				StringBuilder stringBuilder = new StringBuilder((int)num2);
				Errors.ThrowOnErrorCode(SafeNativeMethods.DRMGetSecurityProvider(0U, ref num, type, ref num2, stringBuilder));
				return stringBuilder.ToString();
			}
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x00033F48 File Offset: 0x00032548
		internal static ContentRight? GetRightFromString(string rightName)
		{
			rightName = rightName.ToString().ToUpper(CultureInfo.InvariantCulture);
			for (int i = 0; i < ClientSession._rightEnums.Length; i++)
			{
				if (string.CompareOrdinal(ClientSession._rightNames[i], rightName) == 0)
				{
					return new ContentRight?(ClientSession._rightEnums[i]);
				}
			}
			return null;
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x00033FA0 File Offset: 0x000325A0
		internal static string GetStringFromRight(ContentRight right)
		{
			for (int i = 0; i < ClientSession._rightEnums.Length; i++)
			{
				if (ClientSession._rightEnums[i] == right)
				{
					return ClientSession._rightNames[i];
				}
			}
			throw new ArgumentOutOfRangeException("right");
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060004B7 RID: 1207 RVA: 0x00033FDB File Offset: 0x000325DB
		private List<CryptoProvider> CryptoProviderList
		{
			get
			{
				if (this._cryptoProviderList == null)
				{
					this._cryptoProviderList = new List<CryptoProvider>(5);
				}
				return this._cryptoProviderList;
			}
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00033FF7 File Offset: 0x000325F7
		private void CheckDisposed()
		{
			if (this._hSession == null || this._hSession.IsInvalid)
			{
				throw new ObjectDisposedException("SecureEnvironment");
			}
		}

		// Token: 0x040008C6 RID: 2246
		private const string _defaultUserName = "DefaultUser@DefaultDomain.DefaultCom";

		// Token: 0x040008C7 RID: 2247
		private const string _distributionPointLicenseAcquisitionType = "License-Acquisition-URL";

		// Token: 0x040008C8 RID: 2248
		private const string _distributionPointReferralInfoType = "Referral-Info";

		// Token: 0x040008C9 RID: 2249
		private const string _passportActivationRegistryFullKeyName = "HKEY_LOCAL_MACHINE\\Software\\Microsoft\\MSDRM\\ServiceLocation\\PassportActivation";

		// Token: 0x040008CA RID: 2250
		private const string _passportActivationRegistryKeyName = "Software\\Microsoft\\MSDRM\\ServiceLocation\\PassportActivation";

		// Token: 0x040008CB RID: 2251
		private ContentUser _user;

		// Token: 0x040008CC RID: 2252
		private CallbackHandler _callbackHandler;

		// Token: 0x040008CD RID: 2253
		private SafeRightsManagementSessionHandle _hSession;

		// Token: 0x040008CE RID: 2254
		private UserActivationMode _userActivationMode;

		// Token: 0x040008CF RID: 2255
		private SafeRightsManagementEnvironmentHandle _envHandle;

		// Token: 0x040008D0 RID: 2256
		private SafeRightsManagementHandle _defaultLibraryHandle;

		// Token: 0x040008D1 RID: 2257
		private List<CryptoProvider> _cryptoProviderList;

		// Token: 0x040008D2 RID: 2258
		private static ContentRight[] _rightEnums = new ContentRight[]
		{
			ContentRight.View,
			ContentRight.Edit,
			ContentRight.Print,
			ContentRight.Extract,
			ContentRight.ObjectModel,
			ContentRight.Owner,
			ContentRight.ViewRightsData,
			ContentRight.Forward,
			ContentRight.Reply,
			ContentRight.ReplyAll,
			ContentRight.Sign,
			ContentRight.DocumentEdit,
			ContentRight.Export
		};

		// Token: 0x040008D3 RID: 2259
		private static string[] _rightNames = new string[]
		{
			"VIEW",
			"EDIT",
			"PRINT",
			"EXTRACT",
			"OBJMODEL",
			"OWNER",
			"VIEWRIGHTSDATA",
			"FORWARD",
			"REPLY",
			"REPLYALL",
			"SIGN",
			"DOCEDIT",
			"EXPORT"
		};
	}
}
