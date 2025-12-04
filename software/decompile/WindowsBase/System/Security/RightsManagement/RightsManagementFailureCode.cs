using System;

namespace System.Security.RightsManagement
{
	// Token: 0x0200010C RID: 268
	public enum RightsManagementFailureCode
	{
		// Token: 0x04001046 RID: 4166
		Success,
		// Token: 0x04001047 RID: 4167
		InvalidLicense = -2147168512,
		// Token: 0x04001048 RID: 4168
		InfoNotInLicense,
		// Token: 0x04001049 RID: 4169
		InvalidLicenseSignature,
		// Token: 0x0400104A RID: 4170
		EncryptionNotPermitted = -2147168508,
		// Token: 0x0400104B RID: 4171
		RightNotGranted,
		// Token: 0x0400104C RID: 4172
		InvalidVersion,
		// Token: 0x0400104D RID: 4173
		InvalidEncodingType,
		// Token: 0x0400104E RID: 4174
		InvalidNumericalValue,
		// Token: 0x0400104F RID: 4175
		InvalidAlgorithmType,
		// Token: 0x04001050 RID: 4176
		EnvironmentNotLoaded,
		// Token: 0x04001051 RID: 4177
		EnvironmentCannotLoad,
		// Token: 0x04001052 RID: 4178
		TooManyLoadedEnvironments,
		// Token: 0x04001053 RID: 4179
		IncompatibleObjects = -2147168498,
		// Token: 0x04001054 RID: 4180
		LibraryFail,
		// Token: 0x04001055 RID: 4181
		EnablingPrincipalFailure,
		// Token: 0x04001056 RID: 4182
		InfoNotPresent,
		// Token: 0x04001057 RID: 4183
		BadGetInfoQuery,
		// Token: 0x04001058 RID: 4184
		KeyTypeUnsupported,
		// Token: 0x04001059 RID: 4185
		CryptoOperationUnsupported,
		// Token: 0x0400105A RID: 4186
		ClockRollbackDetected,
		// Token: 0x0400105B RID: 4187
		QueryReportsNoResults,
		// Token: 0x0400105C RID: 4188
		UnexpectedException,
		// Token: 0x0400105D RID: 4189
		BindValidityTimeViolated,
		// Token: 0x0400105E RID: 4190
		BrokenCertChain,
		// Token: 0x0400105F RID: 4191
		BindPolicyViolation = -2147168485,
		// Token: 0x04001060 RID: 4192
		ManifestPolicyViolation = -2147183860,
		// Token: 0x04001061 RID: 4193
		BindRevokedLicense = -2147168484,
		// Token: 0x04001062 RID: 4194
		BindRevokedIssuer,
		// Token: 0x04001063 RID: 4195
		BindRevokedPrincipal,
		// Token: 0x04001064 RID: 4196
		BindRevokedResource,
		// Token: 0x04001065 RID: 4197
		BindRevokedModule,
		// Token: 0x04001066 RID: 4198
		BindContentNotInEndUseLicense,
		// Token: 0x04001067 RID: 4199
		BindAccessPrincipalNotEnabling,
		// Token: 0x04001068 RID: 4200
		BindAccessUnsatisfied,
		// Token: 0x04001069 RID: 4201
		BindIndicatedPrincipalMissing,
		// Token: 0x0400106A RID: 4202
		BindMachineNotFoundInGroupIdentity,
		// Token: 0x0400106B RID: 4203
		LibraryUnsupportedPlugIn,
		// Token: 0x0400106C RID: 4204
		BindRevocationListStale,
		// Token: 0x0400106D RID: 4205
		BindNoApplicableRevocationList,
		// Token: 0x0400106E RID: 4206
		InvalidHandle = -2147168468,
		// Token: 0x0400106F RID: 4207
		BindIntervalTimeViolated = -2147168465,
		// Token: 0x04001070 RID: 4208
		BindNoSatisfiedRightsGroup,
		// Token: 0x04001071 RID: 4209
		BindSpecifiedWorkMissing,
		// Token: 0x04001072 RID: 4210
		NoMoreData = -2147168461,
		// Token: 0x04001073 RID: 4211
		LicenseAcquisitionFailed,
		// Token: 0x04001074 RID: 4212
		IdMismatch,
		// Token: 0x04001075 RID: 4213
		TooManyCertificates,
		// Token: 0x04001076 RID: 4214
		NoDistributionPointUrlFound,
		// Token: 0x04001077 RID: 4215
		AlreadyInProgress,
		// Token: 0x04001078 RID: 4216
		GroupIdentityNotSet,
		// Token: 0x04001079 RID: 4217
		RecordNotFound,
		// Token: 0x0400107A RID: 4218
		NoConnect,
		// Token: 0x0400107B RID: 4219
		NoLicense,
		// Token: 0x0400107C RID: 4220
		NeedsMachineActivation,
		// Token: 0x0400107D RID: 4221
		NeedsGroupIdentityActivation,
		// Token: 0x0400107E RID: 4222
		ActivationFailed = -2147168448,
		// Token: 0x0400107F RID: 4223
		Aborted,
		// Token: 0x04001080 RID: 4224
		OutOfQuota,
		// Token: 0x04001081 RID: 4225
		AuthenticationFailed,
		// Token: 0x04001082 RID: 4226
		ServerError,
		// Token: 0x04001083 RID: 4227
		InstallationFailed,
		// Token: 0x04001084 RID: 4228
		HidCorrupted,
		// Token: 0x04001085 RID: 4229
		InvalidServerResponse,
		// Token: 0x04001086 RID: 4230
		ServiceNotFound,
		// Token: 0x04001087 RID: 4231
		UseDefault,
		// Token: 0x04001088 RID: 4232
		ServerNotFound,
		// Token: 0x04001089 RID: 4233
		InvalidEmail,
		// Token: 0x0400108A RID: 4234
		ValidityTimeViolation,
		// Token: 0x0400108B RID: 4235
		OutdatedModule,
		// Token: 0x0400108C RID: 4236
		ServiceMoved = -2147168421,
		// Token: 0x0400108D RID: 4237
		ServiceGone,
		// Token: 0x0400108E RID: 4238
		AdEntryNotFound,
		// Token: 0x0400108F RID: 4239
		NotAChain,
		// Token: 0x04001090 RID: 4240
		RequestDenied,
		// Token: 0x04001091 RID: 4241
		NotSet = -2147168434,
		// Token: 0x04001092 RID: 4242
		MetadataNotSet,
		// Token: 0x04001093 RID: 4243
		RevocationInfoNotSet,
		// Token: 0x04001094 RID: 4244
		InvalidTimeInfo,
		// Token: 0x04001095 RID: 4245
		RightNotSet,
		// Token: 0x04001096 RID: 4246
		LicenseBindingToWindowsIdentityFailed,
		// Token: 0x04001097 RID: 4247
		InvalidIssuanceLicenseTemplate,
		// Token: 0x04001098 RID: 4248
		InvalidKeyLength,
		// Token: 0x04001099 RID: 4249
		ExpiredOfficialIssuanceLicenseTemplate = -2147168425,
		// Token: 0x0400109A RID: 4250
		InvalidClientLicensorCertificate,
		// Token: 0x0400109B RID: 4251
		HidInvalid,
		// Token: 0x0400109C RID: 4252
		EmailNotVerified,
		// Token: 0x0400109D RID: 4253
		DebuggerDetected = -2147168416,
		// Token: 0x0400109E RID: 4254
		InvalidLockboxType = -2147168400,
		// Token: 0x0400109F RID: 4255
		InvalidLockboxPath,
		// Token: 0x040010A0 RID: 4256
		InvalidRegistryPath,
		// Token: 0x040010A1 RID: 4257
		NoAesCryptoProvider,
		// Token: 0x040010A2 RID: 4258
		GlobalOptionAlreadySet,
		// Token: 0x040010A3 RID: 4259
		OwnerLicenseNotFound
	}
}
