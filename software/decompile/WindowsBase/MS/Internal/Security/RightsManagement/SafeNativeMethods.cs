using System;
using System.Runtime.InteropServices;
using System.Text;

namespace MS.Internal.Security.RightsManagement
{
	// Token: 0x02000071 RID: 113
	internal static class SafeNativeMethods
	{
		// Token: 0x060004E0 RID: 1248 RVA: 0x00035508 File Offset: 0x00033B08
		internal static int DRMCreateClientSession(CallbackDelegate pfnCallback, uint uCallbackVersion, string GroupIDProviderType, string GroupID, out SafeRightsManagementSessionHandle phSession)
		{
			int result = SafeNativeMethods.UnsafeNativeMethods.DRMCreateClientSession(pfnCallback, uCallbackVersion, GroupIDProviderType, GroupID, out phSession);
			if (phSession != null && phSession.IsInvalid)
			{
				phSession.Dispose();
				phSession = null;
			}
			return result;
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x00035530 File Offset: 0x00033B30
		internal static int DRMCloseSession(uint sessionHandle)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMCloseSession(sessionHandle);
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x00035538 File Offset: 0x00033B38
		internal static int DRMCloseHandle(uint handle)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMCloseHandle(handle);
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x00035540 File Offset: 0x00033B40
		internal static int DRMCloseQueryHandle(uint queryHandle)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMCloseQueryHandle(queryHandle);
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x00035548 File Offset: 0x00033B48
		internal static int DRMCloseEnvironmentHandle(uint envHandle)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMCloseEnvironmentHandle(envHandle);
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00035550 File Offset: 0x00033B50
		internal static int DRMInitEnvironment(uint eSecurityProviderType, uint eSpecification, string securityProvider, string manifestCredentials, string machineCredentials, out SafeRightsManagementEnvironmentHandle environmentHandle, out SafeRightsManagementHandle defaultLibrary)
		{
			int result = SafeNativeMethods.UnsafeNativeMethods.DRMInitEnvironment(eSecurityProviderType, eSpecification, securityProvider, manifestCredentials, machineCredentials, out environmentHandle, out defaultLibrary);
			if (environmentHandle != null && environmentHandle.IsInvalid)
			{
				environmentHandle.Dispose();
				environmentHandle = null;
			}
			if (defaultLibrary != null && defaultLibrary.IsInvalid)
			{
				defaultLibrary.Dispose();
				defaultLibrary = null;
			}
			return result;
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x000355A2 File Offset: 0x00033BA2
		internal static int DRMIsActivated(SafeRightsManagementSessionHandle hSession, uint uFlags, ActivationServerInfo activationServerInfo)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMIsActivated(hSession, uFlags, activationServerInfo);
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x000355AC File Offset: 0x00033BAC
		internal static int DRMActivate(SafeRightsManagementSessionHandle hSession, uint uFlags, uint uLangID, ActivationServerInfo activationServerInfo, IntPtr context, IntPtr parentWindowHandle)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMActivate(hSession, uFlags, uLangID, activationServerInfo, context, parentWindowHandle);
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x000355BB File Offset: 0x00033BBB
		internal static int DRMCreateLicenseStorageSession(SafeRightsManagementEnvironmentHandle hEnv, SafeRightsManagementHandle hDefLib, SafeRightsManagementSessionHandle hClientSession, uint uFlags, string IssuanceLicense, out SafeRightsManagementSessionHandle phLicenseStorageSession)
		{
			int result = SafeNativeMethods.UnsafeNativeMethods.DRMCreateLicenseStorageSession(hEnv, hDefLib, hClientSession, uFlags, IssuanceLicense, out phLicenseStorageSession);
			if (phLicenseStorageSession != null && phLicenseStorageSession.IsInvalid)
			{
				phLicenseStorageSession.Dispose();
				phLicenseStorageSession = null;
			}
			return result;
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x000355E5 File Offset: 0x00033BE5
		internal static int DRMAcquireLicense(SafeRightsManagementSessionHandle hSession, uint uFlags, string GroupIdentityCredential, string RequestedRights, string CustomData, string url, IntPtr context)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMAcquireLicense(hSession, uFlags, GroupIdentityCredential, RequestedRights, CustomData, url, context);
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x000355F6 File Offset: 0x00033BF6
		internal static int DRMEnumerateLicense(SafeRightsManagementSessionHandle hSession, uint uFlags, uint uIndex, ref bool pfSharedFlag, ref uint puCertDataLen, StringBuilder wszCertificateData)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMEnumerateLicense(hSession, uFlags, uIndex, ref pfSharedFlag, ref puCertDataLen, wszCertificateData);
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00035605 File Offset: 0x00033C05
		internal static int DRMGetServiceLocation(SafeRightsManagementSessionHandle clientSessionHandle, uint serviceType, uint serviceLocation, string issuanceLicense, ref uint serviceUrlLength, StringBuilder serviceUrl)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMGetServiceLocation(clientSessionHandle, serviceType, serviceLocation, issuanceLicense, ref serviceUrlLength, serviceUrl);
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00035614 File Offset: 0x00033C14
		internal static int DRMDeconstructCertificateChain(string chain, uint index, ref uint certificateLength, StringBuilder certificate)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMDeconstructCertificateChain(chain, index, ref certificateLength, certificate);
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x0003561F File Offset: 0x00033C1F
		internal static int DRMParseUnboundLicense(string certificate, out SafeRightsManagementQueryHandle queryRootHandle)
		{
			int result = SafeNativeMethods.UnsafeNativeMethods.DRMParseUnboundLicense(certificate, out queryRootHandle);
			if (queryRootHandle != null && queryRootHandle.IsInvalid)
			{
				queryRootHandle.Dispose();
				queryRootHandle = null;
			}
			return result;
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x0003563F File Offset: 0x00033C3F
		internal static int DRMGetUnboundLicenseObjectCount(SafeRightsManagementQueryHandle queryRootHandle, string subObjectType, out uint objectCount)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMGetUnboundLicenseObjectCount(queryRootHandle, subObjectType, out objectCount);
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x00035649 File Offset: 0x00033C49
		internal static int DRMGetBoundLicenseObject(SafeRightsManagementHandle queryRootHandle, string subObjectType, uint index, out SafeRightsManagementHandle subQueryHandle)
		{
			int result = SafeNativeMethods.UnsafeNativeMethods.DRMGetBoundLicenseObject(queryRootHandle, subObjectType, index, out subQueryHandle);
			if (subQueryHandle != null && subQueryHandle.IsInvalid)
			{
				subQueryHandle.Dispose();
				subQueryHandle = null;
			}
			return result;
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x0003566B File Offset: 0x00033C6B
		internal static int DRMGetUnboundLicenseObject(SafeRightsManagementQueryHandle queryRootHandle, string subObjectType, uint index, out SafeRightsManagementQueryHandle subQueryHandle)
		{
			int result = SafeNativeMethods.UnsafeNativeMethods.DRMGetUnboundLicenseObject(queryRootHandle, subObjectType, index, out subQueryHandle);
			if (subQueryHandle != null && subQueryHandle.IsInvalid)
			{
				subQueryHandle.Dispose();
				subQueryHandle = null;
			}
			return result;
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x0003568D File Offset: 0x00033C8D
		internal static int DRMGetUnboundLicenseAttribute(SafeRightsManagementQueryHandle queryRootHandle, string attributeType, uint index, out uint encodingType, ref uint bufferSize, byte[] buffer)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMGetUnboundLicenseAttribute(queryRootHandle, attributeType, index, out encodingType, ref bufferSize, buffer);
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x0003569C File Offset: 0x00033C9C
		internal static int DRMGetBoundLicenseAttribute(SafeRightsManagementHandle queryRootHandle, string attributeType, uint index, out uint encodingType, ref uint bufferSize, byte[] buffer)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMGetBoundLicenseAttribute(queryRootHandle, attributeType, index, out encodingType, ref bufferSize, buffer);
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x000356AB File Offset: 0x00033CAB
		internal static int DRMCreateIssuanceLicense(SystemTime timeFrom, SystemTime timeUntil, string referralInfoName, string referralInfoUrl, SafeRightsManagementPubHandle ownerUserHandle, string issuanceLicense, SafeRightsManagementHandle boundLicenseHandle, out SafeRightsManagementPubHandle issuanceLicenseHandle)
		{
			int result = SafeNativeMethods.UnsafeNativeMethods.DRMCreateIssuanceLicense(timeFrom, timeUntil, referralInfoName, referralInfoUrl, ownerUserHandle, issuanceLicense, boundLicenseHandle, out issuanceLicenseHandle);
			if (issuanceLicenseHandle != null && issuanceLicenseHandle.IsInvalid)
			{
				issuanceLicenseHandle.Dispose();
				issuanceLicenseHandle = null;
			}
			return result;
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x000356D9 File Offset: 0x00033CD9
		internal static int DRMCreateUser(string userName, string userId, string userIdType, out SafeRightsManagementPubHandle userHandle)
		{
			int result = SafeNativeMethods.UnsafeNativeMethods.DRMCreateUser(userName, userId, userIdType, out userHandle);
			if (userHandle != null && userHandle.IsInvalid)
			{
				userHandle.Dispose();
				userHandle = null;
			}
			return result;
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x000356FB File Offset: 0x00033CFB
		internal static int DRMGetUsers(SafeRightsManagementPubHandle issuanceLicenseHandle, uint index, out SafeRightsManagementPubHandle userHandle)
		{
			int result = SafeNativeMethods.UnsafeNativeMethods.DRMGetUsers(issuanceLicenseHandle, index, out userHandle);
			if (userHandle != null && userHandle.IsInvalid)
			{
				userHandle.Dispose();
				userHandle = null;
			}
			return result;
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x0003571C File Offset: 0x00033D1C
		internal static int DRMGetUserRights(SafeRightsManagementPubHandle issuanceLicenseHandle, SafeRightsManagementPubHandle userHandle, uint index, out SafeRightsManagementPubHandle rightHandle)
		{
			int result = SafeNativeMethods.UnsafeNativeMethods.DRMGetUserRights(issuanceLicenseHandle, userHandle, index, out rightHandle);
			if (rightHandle != null && rightHandle.IsInvalid)
			{
				rightHandle.Dispose();
				rightHandle = null;
			}
			return result;
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x0003573E File Offset: 0x00033D3E
		internal static int DRMGetUserInfo(SafeRightsManagementPubHandle userHandle, ref uint userNameLength, StringBuilder userName, ref uint userIdLength, StringBuilder userId, ref uint userIdTypeLength, StringBuilder userIdType)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMGetUserInfo(userHandle, ref userNameLength, userName, ref userIdLength, userId, ref userIdTypeLength, userIdType);
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x0003574F File Offset: 0x00033D4F
		internal static int DRMGetRightInfo(SafeRightsManagementPubHandle rightHandle, ref uint rightNameLength, StringBuilder rightName, SystemTime timeFrom, SystemTime timeUntil)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMGetRightInfo(rightHandle, ref rightNameLength, rightName, timeFrom, timeUntil);
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x0003575C File Offset: 0x00033D5C
		internal static int DRMCreateRight(string rightName, SystemTime timeFrom, SystemTime timeUntil, uint countExtendedInfo, string[] extendedInfoNames, string[] extendedInfoValues, out SafeRightsManagementPubHandle rightHandle)
		{
			int result = SafeNativeMethods.UnsafeNativeMethods.DRMCreateRight(rightName, timeFrom, timeUntil, countExtendedInfo, extendedInfoNames, extendedInfoValues, out rightHandle);
			if (rightHandle != null && rightHandle.IsInvalid)
			{
				rightHandle.Dispose();
				rightHandle = null;
			}
			return result;
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x00035788 File Offset: 0x00033D88
		internal static int DRMGetIssuanceLicenseTemplate(SafeRightsManagementPubHandle issuanceLicenseHandle, ref uint issuanceLicenseTemplateLength, StringBuilder issuanceLicenseTemplate)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMGetIssuanceLicenseTemplate(issuanceLicenseHandle, ref issuanceLicenseTemplateLength, issuanceLicenseTemplate);
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x00035792 File Offset: 0x00033D92
		internal static int DRMClosePubHandle(uint pubHandle)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMClosePubHandle(pubHandle);
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x0003579A File Offset: 0x00033D9A
		internal static int DRMAddRightWithUser(SafeRightsManagementPubHandle issuanceLicenseHandle, SafeRightsManagementPubHandle rightHandle, SafeRightsManagementPubHandle userHandle)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMAddRightWithUser(issuanceLicenseHandle, rightHandle, userHandle);
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x000357A4 File Offset: 0x00033DA4
		internal static int DRMSetMetaData(SafeRightsManagementPubHandle issuanceLicenseHandle, string contentId, string contentIdType, string SkuId, string SkuIdType, string contentType, string contentName)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMSetMetaData(issuanceLicenseHandle, contentId, contentIdType, SkuId, SkuIdType, contentType, contentName);
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x000357B8 File Offset: 0x00033DB8
		internal static int DRMGetIssuanceLicenseInfo(SafeRightsManagementPubHandle issuanceLicenseHandle, SystemTime timeFrom, SystemTime timeUntil, uint flags, ref uint distributionPointNameLength, StringBuilder DistributionPointName, ref uint distributionPointUriLength, StringBuilder DistributionPointUri, out SafeRightsManagementPubHandle ownerHandle, out bool officialFlag)
		{
			int result = SafeNativeMethods.UnsafeNativeMethods.DRMGetIssuanceLicenseInfo(issuanceLicenseHandle, timeFrom, timeUntil, flags, ref distributionPointNameLength, DistributionPointName, ref distributionPointUriLength, DistributionPointUri, out ownerHandle, out officialFlag);
			if (ownerHandle != null && ownerHandle.IsInvalid)
			{
				ownerHandle.Dispose();
				ownerHandle = null;
			}
			return result;
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x000357F5 File Offset: 0x00033DF5
		internal static int DRMGetSecurityProvider(uint flags, ref uint typeLength, StringBuilder type, ref uint pathLength, StringBuilder path)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMGetSecurityProvider(flags, ref typeLength, type, ref pathLength, path);
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x00035802 File Offset: 0x00033E02
		internal static int DRMDeleteLicense(SafeRightsManagementSessionHandle hSession, string wszLicenseId)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMDeleteLicense(hSession, wszLicenseId);
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x0003580B File Offset: 0x00033E0B
		internal static int DRMSetNameAndDescription(SafeRightsManagementPubHandle issuanceLicenseHandle, bool flagDelete, uint localeId, string name, string description)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMSetNameAndDescription(issuanceLicenseHandle, flagDelete, localeId, name, description);
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x00035818 File Offset: 0x00033E18
		internal static int DRMGetNameAndDescription(SafeRightsManagementPubHandle issuanceLicenseHandle, uint uIndex, out uint localeId, ref uint nameLength, StringBuilder name, ref uint descriptionLength, StringBuilder description)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMGetNameAndDescription(issuanceLicenseHandle, uIndex, out localeId, ref nameLength, name, ref descriptionLength, description);
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x0003582C File Offset: 0x00033E2C
		internal static int DRMGetSignedIssuanceLicense(SafeRightsManagementEnvironmentHandle environmentHandle, SafeRightsManagementPubHandle issuanceLicenseHandle, uint flags, byte[] symmetricKey, uint symmetricKeyByteCount, string symmetricKeyType, string clientLicensorCertificate, CallbackDelegate pfnCallback, string Url, uint context)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMGetSignedIssuanceLicense(environmentHandle, issuanceLicenseHandle, flags, symmetricKey, symmetricKeyByteCount, symmetricKeyType, clientLicensorCertificate, pfnCallback, Url, context);
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x0003584E File Offset: 0x00033E4E
		internal static int DRMGetOwnerLicense(SafeRightsManagementPubHandle issuanceLicenseHandle, ref uint ownerLicenseLength, StringBuilder ownerLicense)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMGetOwnerLicense(issuanceLicenseHandle, ref ownerLicenseLength, ownerLicense);
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x00035858 File Offset: 0x00033E58
		internal static int DRMCreateBoundLicense(SafeRightsManagementEnvironmentHandle environmentHandle, BoundLicenseParams boundLicenseParams, string licenseChain, out SafeRightsManagementHandle boundLicenseHandle, out uint errorLogHandle)
		{
			int result = SafeNativeMethods.UnsafeNativeMethods.DRMCreateBoundLicense(environmentHandle, boundLicenseParams, licenseChain, out boundLicenseHandle, out errorLogHandle);
			if (boundLicenseHandle != null && boundLicenseHandle.IsInvalid)
			{
				boundLicenseHandle.Dispose();
				boundLicenseHandle = null;
			}
			return result;
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x0003587C File Offset: 0x00033E7C
		internal static int DRMCreateEnablingBitsDecryptor(SafeRightsManagementHandle boundLicenseHandle, string right, uint auxLibrary, string auxPlugin, out SafeRightsManagementHandle decryptorHandle)
		{
			int result = SafeNativeMethods.UnsafeNativeMethods.DRMCreateEnablingBitsDecryptor(boundLicenseHandle, right, auxLibrary, auxPlugin, out decryptorHandle);
			if (decryptorHandle != null && decryptorHandle.IsInvalid)
			{
				decryptorHandle.Dispose();
				decryptorHandle = null;
			}
			return result;
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x000358A4 File Offset: 0x00033EA4
		internal static int DRMCreateEnablingBitsEncryptor(SafeRightsManagementHandle boundLicenseHandle, string right, uint auxLibrary, string auxPlugin, out SafeRightsManagementHandle encryptorHandle)
		{
			int result = SafeNativeMethods.UnsafeNativeMethods.DRMCreateEnablingBitsEncryptor(boundLicenseHandle, right, auxLibrary, auxPlugin, out encryptorHandle);
			if (encryptorHandle != null && encryptorHandle.IsInvalid)
			{
				encryptorHandle.Dispose();
				encryptorHandle = null;
			}
			return result;
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x000358CC File Offset: 0x00033ECC
		internal static int DRMDecrypt(SafeRightsManagementHandle cryptoProvHandle, uint position, uint inputByteCount, byte[] inputBuffer, ref uint outputByteCount, byte[] outputBuffer)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMDecrypt(cryptoProvHandle, position, inputByteCount, inputBuffer, ref outputByteCount, outputBuffer);
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x000358DB File Offset: 0x00033EDB
		internal static int DRMEncrypt(SafeRightsManagementHandle cryptoProvHandle, uint position, uint inputByteCount, byte[] inputBuffer, ref uint outputByteCount, byte[] outputBuffer)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMEncrypt(cryptoProvHandle, position, inputByteCount, inputBuffer, ref outputByteCount, outputBuffer);
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x000358EA File Offset: 0x00033EEA
		internal static int DRMGetInfo(SafeRightsManagementHandle handle, string attributeType, out uint encodingType, ref uint outputByteCount, byte[] outputBuffer)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMGetInfo(handle, attributeType, out encodingType, ref outputByteCount, outputBuffer);
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x000358F7 File Offset: 0x00033EF7
		internal static int DRMGetApplicationSpecificData(SafeRightsManagementPubHandle issuanceLicenseHandle, uint index, ref uint nameLength, StringBuilder name, ref uint valueLength, StringBuilder value)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMGetApplicationSpecificData(issuanceLicenseHandle, index, ref nameLength, name, ref valueLength, value);
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x00035906 File Offset: 0x00033F06
		internal static int DRMSetApplicationSpecificData(SafeRightsManagementPubHandle issuanceLicenseHandle, bool flagDelete, string name, string value)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMSetApplicationSpecificData(issuanceLicenseHandle, flagDelete, name, value);
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x00035911 File Offset: 0x00033F11
		internal static int DRMGetIntervalTime(SafeRightsManagementPubHandle issuanceLicenseHandle, ref uint days)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMGetIntervalTime(issuanceLicenseHandle, ref days);
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x0003591A File Offset: 0x00033F1A
		internal static int DRMSetIntervalTime(SafeRightsManagementPubHandle issuanceLicenseHandle, uint days)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMSetIntervalTime(issuanceLicenseHandle, days);
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x00035924 File Offset: 0x00033F24
		internal static int DRMGetRevocationPoint(SafeRightsManagementPubHandle issuanceLicenseHandle, ref uint idLength, StringBuilder id, ref uint idTypeLength, StringBuilder idType, ref uint urlLength, StringBuilder url, SystemTime frequency, ref uint nameLength, StringBuilder name, ref uint publicKeyLength, StringBuilder publicKey)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMGetRevocationPoint(issuanceLicenseHandle, ref idLength, id, ref idTypeLength, idType, ref urlLength, url, frequency, ref nameLength, name, ref publicKeyLength, publicKey);
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x0003594A File Offset: 0x00033F4A
		internal static int DRMSetRevocationPoint(SafeRightsManagementPubHandle issuanceLicenseHandle, bool flagDelete, string id, string idType, string url, SystemTime frequency, string name, string publicKey)
		{
			return SafeNativeMethods.UnsafeNativeMethods.DRMSetRevocationPoint(issuanceLicenseHandle, flagDelete, id, idType, url, frequency, name, publicKey);
		}

		// Token: 0x020002E2 RID: 738
		private static class UnsafeNativeMethods
		{
			// Token: 0x0600156E RID: 5486
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMCreateClientSession([MarshalAs(UnmanagedType.FunctionPtr)] [In] CallbackDelegate pfnCallback, [MarshalAs(UnmanagedType.U4)] [In] uint uCallbackVersion, [MarshalAs(UnmanagedType.LPWStr)] [In] string GroupIDProviderType, [MarshalAs(UnmanagedType.LPWStr)] [In] string GroupID, out SafeRightsManagementSessionHandle phSession);

			// Token: 0x0600156F RID: 5487
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMCloseSession([MarshalAs(UnmanagedType.U4)] [In] uint sessionHandle);

			// Token: 0x06001570 RID: 5488
			[DllImport("PresentationHost_cor3.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMCloseHandle([MarshalAs(UnmanagedType.U4)] [In] uint handle);

			// Token: 0x06001571 RID: 5489
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMCloseQueryHandle([MarshalAs(UnmanagedType.U4)] [In] uint queryHandle);

			// Token: 0x06001572 RID: 5490
			[DllImport("PresentationHost_cor3.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMCloseEnvironmentHandle([MarshalAs(UnmanagedType.U4)] [In] uint envHandle);

			// Token: 0x06001573 RID: 5491
			[DllImport("PresentationHost_cor3.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMInitEnvironment([MarshalAs(UnmanagedType.U4)] [In] uint eSecurityProviderType, [MarshalAs(UnmanagedType.U4)] [In] uint eSpecification, [MarshalAs(UnmanagedType.LPWStr)] [In] string securityProvider, [MarshalAs(UnmanagedType.LPWStr)] [In] string manifestCredentials, [MarshalAs(UnmanagedType.LPWStr)] [In] string machineCredentials, out SafeRightsManagementEnvironmentHandle environmentHandle, out SafeRightsManagementHandle defaultLibrary);

			// Token: 0x06001574 RID: 5492
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMIsActivated([In] SafeRightsManagementSessionHandle hSession, [MarshalAs(UnmanagedType.U4)] [In] uint uFlags, [MarshalAs(UnmanagedType.LPStruct)] [In] ActivationServerInfo activationServerInfo);

			// Token: 0x06001575 RID: 5493
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMActivate([In] SafeRightsManagementSessionHandle hSession, [MarshalAs(UnmanagedType.U4)] [In] uint uFlags, [MarshalAs(UnmanagedType.U4)] [In] uint uLangID, [MarshalAs(UnmanagedType.LPStruct)] [In] ActivationServerInfo activationServerInfo, IntPtr context, IntPtr parentWindowHandle);

			// Token: 0x06001576 RID: 5494
			[DllImport("PresentationHost_cor3.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMCreateLicenseStorageSession([In] SafeRightsManagementEnvironmentHandle envHandle, [In] SafeRightsManagementHandle hDefLib, [In] SafeRightsManagementSessionHandle hClientSession, [MarshalAs(UnmanagedType.U4)] [In] uint uFlags, [MarshalAs(UnmanagedType.LPWStr)] [In] string IssuanceLicense, out SafeRightsManagementSessionHandle phLicenseStorageSession);

			// Token: 0x06001577 RID: 5495
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMAcquireLicense([In] SafeRightsManagementSessionHandle hSession, [MarshalAs(UnmanagedType.U4)] [In] uint uFlags, [MarshalAs(UnmanagedType.LPWStr)] [In] string GroupIdentityCredential, [MarshalAs(UnmanagedType.LPWStr)] [In] string RequestedRights, [MarshalAs(UnmanagedType.LPWStr)] [In] string CustomData, [MarshalAs(UnmanagedType.LPWStr)] [In] string url, IntPtr context);

			// Token: 0x06001578 RID: 5496
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMEnumerateLicense([In] SafeRightsManagementSessionHandle hSession, [MarshalAs(UnmanagedType.U4)] [In] uint uFlags, [MarshalAs(UnmanagedType.U4)] [In] uint uIndex, [MarshalAs(UnmanagedType.Bool)] [In] [Out] ref bool pfSharedFlag, [MarshalAs(UnmanagedType.U4)] [In] [Out] ref uint puCertDataLen, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder wszCertificateData);

			// Token: 0x06001579 RID: 5497
			[DllImport("PresentationHost_cor3.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMGetServiceLocation([In] SafeRightsManagementSessionHandle clientSessionHandle, [MarshalAs(UnmanagedType.U4)] [In] uint serviceType, [MarshalAs(UnmanagedType.U4)] [In] uint serviceLocation, [MarshalAs(UnmanagedType.LPWStr)] [In] string issuanceLicense, [MarshalAs(UnmanagedType.U4)] [In] [Out] ref uint serviceUrlLength, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder serviceUrl);

			// Token: 0x0600157A RID: 5498
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMDeconstructCertificateChain([MarshalAs(UnmanagedType.LPWStr)] [In] string chain, [MarshalAs(UnmanagedType.U4)] [In] uint index, [MarshalAs(UnmanagedType.U4)] [In] [Out] ref uint certificateLength, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder certificate);

			// Token: 0x0600157B RID: 5499
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMParseUnboundLicense([MarshalAs(UnmanagedType.LPWStr)] [In] string certificate, out SafeRightsManagementQueryHandle queryRootHandle);

			// Token: 0x0600157C RID: 5500
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMGetUnboundLicenseObjectCount([In] SafeRightsManagementQueryHandle queryRootHandle, [MarshalAs(UnmanagedType.LPWStr)] [In] string subObjectType, [MarshalAs(UnmanagedType.U4)] out uint objectCount);

			// Token: 0x0600157D RID: 5501
			[DllImport("PresentationHost_cor3.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMGetBoundLicenseObject([In] SafeRightsManagementHandle queryRootHandle, [MarshalAs(UnmanagedType.LPWStr)] [In] string subObjectType, [MarshalAs(UnmanagedType.U4)] [In] uint index, out SafeRightsManagementHandle subQueryHandle);

			// Token: 0x0600157E RID: 5502
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMGetUnboundLicenseObject([In] SafeRightsManagementQueryHandle queryRootHandle, [MarshalAs(UnmanagedType.LPWStr)] [In] string subObjectType, [MarshalAs(UnmanagedType.U4)] [In] uint index, out SafeRightsManagementQueryHandle subQueryHandle);

			// Token: 0x0600157F RID: 5503
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMGetUnboundLicenseAttribute([In] SafeRightsManagementQueryHandle queryRootHandle, [MarshalAs(UnmanagedType.LPWStr)] [In] string attributeType, [MarshalAs(UnmanagedType.U4)] [In] uint index, [MarshalAs(UnmanagedType.U4)] out uint encodingType, [MarshalAs(UnmanagedType.U4)] [In] [Out] ref uint bufferSize, byte[] buffer);

			// Token: 0x06001580 RID: 5504
			[DllImport("PresentationHost_cor3.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMGetBoundLicenseAttribute([In] SafeRightsManagementHandle queryRootHandle, [MarshalAs(UnmanagedType.LPWStr)] [In] string attributeType, [MarshalAs(UnmanagedType.U4)] [In] uint index, [MarshalAs(UnmanagedType.U4)] out uint encodingType, [MarshalAs(UnmanagedType.U4)] [In] [Out] ref uint bufferSize, byte[] buffer);

			// Token: 0x06001581 RID: 5505
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMCreateIssuanceLicense([MarshalAs(UnmanagedType.LPStruct)] [In] SystemTime timeFrom, [MarshalAs(UnmanagedType.LPStruct)] [In] SystemTime timeUntil, [MarshalAs(UnmanagedType.LPWStr)] [In] string referralInfoName, [MarshalAs(UnmanagedType.LPWStr)] [In] string referralInfoUrl, [In] SafeRightsManagementPubHandle ownerUserHandle, [MarshalAs(UnmanagedType.LPWStr)] [In] string issuanceLicense, [In] SafeRightsManagementHandle boundLicenseHandle, out SafeRightsManagementPubHandle issuanceLicenseHandle);

			// Token: 0x06001582 RID: 5506
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMCreateUser([MarshalAs(UnmanagedType.LPWStr)] [In] string userName, [MarshalAs(UnmanagedType.LPWStr)] [In] string userId, [MarshalAs(UnmanagedType.LPWStr)] [In] string userIdType, out SafeRightsManagementPubHandle userHandle);

			// Token: 0x06001583 RID: 5507
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMGetUsers([In] SafeRightsManagementPubHandle issuanceLicenseHandle, [MarshalAs(UnmanagedType.U4)] [In] uint index, out SafeRightsManagementPubHandle userHandle);

			// Token: 0x06001584 RID: 5508
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMGetUserRights([In] SafeRightsManagementPubHandle issuanceLicenseHandle, [In] SafeRightsManagementPubHandle userHandle, [MarshalAs(UnmanagedType.U4)] [In] uint index, out SafeRightsManagementPubHandle rightHandle);

			// Token: 0x06001585 RID: 5509
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMGetUserInfo([In] SafeRightsManagementPubHandle userHandle, [MarshalAs(UnmanagedType.U4)] [In] [Out] ref uint userNameLength, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder userName, [MarshalAs(UnmanagedType.U4)] [In] [Out] ref uint userIdLength, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder userId, [MarshalAs(UnmanagedType.U4)] [In] [Out] ref uint userIdTypeLength, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder userIdType);

			// Token: 0x06001586 RID: 5510
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMGetRightInfo([In] SafeRightsManagementPubHandle rightHandle, [MarshalAs(UnmanagedType.U4)] [In] [Out] ref uint rightNameLength, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder rightName, [MarshalAs(UnmanagedType.LPStruct)] SystemTime timeFrom, [MarshalAs(UnmanagedType.LPStruct)] SystemTime timeUntil);

			// Token: 0x06001587 RID: 5511
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMCreateRight([MarshalAs(UnmanagedType.LPWStr)] [In] string rightName, [MarshalAs(UnmanagedType.LPStruct)] [In] SystemTime timeFrom, [MarshalAs(UnmanagedType.LPStruct)] [In] SystemTime timeUntil, [MarshalAs(UnmanagedType.U4)] [In] uint countExtendedInfo, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 4)] [In] string[] extendedInfoNames, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 4)] [In] string[] extendedInfoValues, out SafeRightsManagementPubHandle rightHandle);

			// Token: 0x06001588 RID: 5512
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMGetIssuanceLicenseTemplate([In] SafeRightsManagementPubHandle issuanceLicenseHandle, [MarshalAs(UnmanagedType.U4)] [In] [Out] ref uint issuanceLicenseTemplateLength, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder issuanceLicenseTemplate);

			// Token: 0x06001589 RID: 5513
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMClosePubHandle([MarshalAs(UnmanagedType.U4)] [In] uint pubHandle);

			// Token: 0x0600158A RID: 5514
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMAddRightWithUser([In] SafeRightsManagementPubHandle issuanceLicenseHandle, [In] SafeRightsManagementPubHandle rightHandle, [In] SafeRightsManagementPubHandle userHandle);

			// Token: 0x0600158B RID: 5515
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMSetMetaData([In] SafeRightsManagementPubHandle issuanceLicenseHandle, [MarshalAs(UnmanagedType.LPWStr)] [In] string contentId, [MarshalAs(UnmanagedType.LPWStr)] [In] string contentIdType, [MarshalAs(UnmanagedType.LPWStr)] [In] string SkuId, [MarshalAs(UnmanagedType.LPWStr)] [In] string SkuIdType, [MarshalAs(UnmanagedType.LPWStr)] [In] string contentType, [MarshalAs(UnmanagedType.LPWStr)] [In] string contentName);

			// Token: 0x0600158C RID: 5516
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMGetIssuanceLicenseInfo([In] SafeRightsManagementPubHandle issuanceLicenseHandle, [MarshalAs(UnmanagedType.LPStruct)] SystemTime timeFrom, [MarshalAs(UnmanagedType.LPStruct)] SystemTime timeUntil, [MarshalAs(UnmanagedType.U4)] [In] uint flags, [MarshalAs(UnmanagedType.U4)] [In] [Out] ref uint distributionPointNameLength, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder DistributionPointName, [MarshalAs(UnmanagedType.U4)] [In] [Out] ref uint distributionPointUriLength, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder DistributionPointUri, out SafeRightsManagementPubHandle ownerHandle, [MarshalAs(UnmanagedType.Bool)] out bool officialFlag);

			// Token: 0x0600158D RID: 5517
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMGetSecurityProvider([MarshalAs(UnmanagedType.U4)] [In] uint flags, [MarshalAs(UnmanagedType.U4)] [In] [Out] ref uint typeLength, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder type, [MarshalAs(UnmanagedType.U4)] [In] [Out] ref uint pathLength, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder path);

			// Token: 0x0600158E RID: 5518
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMDeleteLicense([In] SafeRightsManagementSessionHandle hSession, [MarshalAs(UnmanagedType.LPWStr)] [In] string wszLicenseId);

			// Token: 0x0600158F RID: 5519
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMSetNameAndDescription([In] SafeRightsManagementPubHandle issuanceLicenseHandle, [MarshalAs(UnmanagedType.Bool)] [In] bool flagDelete, [MarshalAs(UnmanagedType.U4)] [In] uint localeId, [MarshalAs(UnmanagedType.LPWStr)] [In] string name, [MarshalAs(UnmanagedType.LPWStr)] [In] string description);

			// Token: 0x06001590 RID: 5520
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMGetNameAndDescription([In] SafeRightsManagementPubHandle issuanceLicenseHandle, [MarshalAs(UnmanagedType.U4)] [In] uint uIndex, [MarshalAs(UnmanagedType.U4)] out uint localeId, [MarshalAs(UnmanagedType.U4)] [In] [Out] ref uint nameLength, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder name, [MarshalAs(UnmanagedType.U4)] [In] [Out] ref uint descriptionLength, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder description);

			// Token: 0x06001591 RID: 5521
			[DllImport("PresentationHost_cor3.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMGetSignedIssuanceLicense([In] SafeRightsManagementEnvironmentHandle environmentHandle, [In] SafeRightsManagementPubHandle issuanceLicenseHandle, [MarshalAs(UnmanagedType.U4)] [In] uint flags, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 4)] [In] byte[] symmetricKey, [MarshalAs(UnmanagedType.U4)] [In] uint symmetricKeyByteCount, [MarshalAs(UnmanagedType.LPWStr)] [In] string symmetricKeyType, [MarshalAs(UnmanagedType.LPWStr)] [In] string clientLicensorCertificate, [MarshalAs(UnmanagedType.FunctionPtr)] [In] CallbackDelegate pfnCallback, [MarshalAs(UnmanagedType.LPWStr)] [In] string url, [MarshalAs(UnmanagedType.U4)] [In] uint context);

			// Token: 0x06001592 RID: 5522
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMGetOwnerLicense([In] SafeRightsManagementPubHandle issuanceLicenseHandle, [MarshalAs(UnmanagedType.U4)] [In] [Out] ref uint ownerLicenseLength, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder ownerLicense);

			// Token: 0x06001593 RID: 5523
			[DllImport("PresentationHost_cor3.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMCreateBoundLicense([In] SafeRightsManagementEnvironmentHandle environmentHandle, [MarshalAs(UnmanagedType.LPStruct)] [In] BoundLicenseParams boundLicenseParams, [MarshalAs(UnmanagedType.LPWStr)] [In] string licenseChain, out SafeRightsManagementHandle boundLicenseHandle, [MarshalAs(UnmanagedType.U4)] out uint errorLogHandle);

			// Token: 0x06001594 RID: 5524
			[DllImport("PresentationHost_cor3.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMCreateEnablingBitsDecryptor([In] SafeRightsManagementHandle boundLicenseHandle, [MarshalAs(UnmanagedType.LPWStr)] [In] string right, [MarshalAs(UnmanagedType.U4)] [In] uint auxLibrary, [MarshalAs(UnmanagedType.LPWStr)] [In] string auxPlugin, out SafeRightsManagementHandle decryptorHandle);

			// Token: 0x06001595 RID: 5525
			[DllImport("PresentationHost_cor3.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMCreateEnablingBitsEncryptor([In] SafeRightsManagementHandle boundLicenseHandle, [MarshalAs(UnmanagedType.LPWStr)] [In] string right, [MarshalAs(UnmanagedType.U4)] [In] uint auxLibrary, [MarshalAs(UnmanagedType.LPWStr)] [In] string auxPlugin, out SafeRightsManagementHandle encryptorHandle);

			// Token: 0x06001596 RID: 5526
			[DllImport("PresentationHost_cor3.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMDecrypt([In] SafeRightsManagementHandle cryptoProvHandle, [MarshalAs(UnmanagedType.U4)] [In] uint position, [MarshalAs(UnmanagedType.U4)] [In] uint inputByteCount, byte[] inputBuffer, [MarshalAs(UnmanagedType.U4)] [In] [Out] ref uint outputByteCount, byte[] outputBuffer);

			// Token: 0x06001597 RID: 5527
			[DllImport("PresentationHost_cor3.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMEncrypt([In] SafeRightsManagementHandle cryptoProvHandle, [MarshalAs(UnmanagedType.U4)] [In] uint position, [MarshalAs(UnmanagedType.U4)] [In] uint inputByteCount, byte[] inputBuffer, [MarshalAs(UnmanagedType.U4)] [In] [Out] ref uint outputByteCount, byte[] outputBuffer);

			// Token: 0x06001598 RID: 5528
			[DllImport("PresentationHost_cor3.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMGetInfo([In] SafeRightsManagementHandle handle, [MarshalAs(UnmanagedType.LPWStr)] [In] string attributeType, [MarshalAs(UnmanagedType.U4)] out uint encodingType, [MarshalAs(UnmanagedType.U4)] [In] [Out] ref uint outputByteCount, byte[] outputBuffer);

			// Token: 0x06001599 RID: 5529
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMGetApplicationSpecificData([In] SafeRightsManagementPubHandle issuanceLicenseHandle, [MarshalAs(UnmanagedType.U4)] [In] uint index, [MarshalAs(UnmanagedType.U4)] [In] [Out] ref uint nameLength, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder name, [MarshalAs(UnmanagedType.U4)] [In] [Out] ref uint valueLength, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder value);

			// Token: 0x0600159A RID: 5530
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMSetApplicationSpecificData([In] SafeRightsManagementPubHandle issuanceLicenseHandle, [MarshalAs(UnmanagedType.Bool)] [In] bool flagDelete, [MarshalAs(UnmanagedType.LPWStr)] [In] string name, [MarshalAs(UnmanagedType.LPWStr)] [In] string value);

			// Token: 0x0600159B RID: 5531
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMGetIntervalTime([In] SafeRightsManagementPubHandle issuanceLicenseHandle, [MarshalAs(UnmanagedType.U4)] [In] [Out] ref uint days);

			// Token: 0x0600159C RID: 5532
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMSetIntervalTime([In] SafeRightsManagementPubHandle issuanceLicenseHandle, [MarshalAs(UnmanagedType.U4)] [In] uint days);

			// Token: 0x0600159D RID: 5533
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMGetRevocationPoint([In] SafeRightsManagementPubHandle issuanceLicenseHandle, [MarshalAs(UnmanagedType.U4)] [In] [Out] ref uint idLength, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder id, [MarshalAs(UnmanagedType.U4)] [In] [Out] ref uint idTypeLength, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder idType, [MarshalAs(UnmanagedType.U4)] [In] [Out] ref uint urlLength, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder url, [MarshalAs(UnmanagedType.LPStruct)] SystemTime frequency, [MarshalAs(UnmanagedType.U4)] [In] [Out] ref uint nameLength, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder name, [MarshalAs(UnmanagedType.U4)] [In] [Out] ref uint publicKeyLength, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder publicKey);

			// Token: 0x0600159E RID: 5534
			[DllImport("msdrm.dll", CallingConvention = 3, CharSet = CharSet.Unicode)]
			internal static extern int DRMSetRevocationPoint([In] SafeRightsManagementPubHandle issuanceLicenseHandle, [MarshalAs(UnmanagedType.Bool)] [In] bool flagDelete, [MarshalAs(UnmanagedType.LPWStr)] [In] string id, [MarshalAs(UnmanagedType.LPWStr)] [In] string idType, [MarshalAs(UnmanagedType.LPWStr)] [In] string url, [MarshalAs(UnmanagedType.LPStruct)] [In] SystemTime frequency, [MarshalAs(UnmanagedType.LPWStr)] [In] string name, [MarshalAs(UnmanagedType.LPWStr)] [In] string publicKey);
		}
	}
}
