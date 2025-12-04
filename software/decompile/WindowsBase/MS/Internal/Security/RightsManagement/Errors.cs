using System;
using System.Runtime.InteropServices;
using System.Security.RightsManagement;
using MS.Internal.WindowsBase;

namespace MS.Internal.Security.RightsManagement
{
	// Token: 0x0200006F RID: 111
	internal static class Errors
	{
		// Token: 0x060004C5 RID: 1221 RVA: 0x000341C4 File Offset: 0x000327C4
		internal static string GetLocalizedFailureCodeMessageWithDefault(RightsManagementFailureCode failureCode)
		{
			string localizedFailureCodeMessage = Errors.GetLocalizedFailureCodeMessage(failureCode);
			if (localizedFailureCodeMessage != null)
			{
				return localizedFailureCodeMessage;
			}
			return SR.Get("RmExceptionGenericMessage");
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x000341E8 File Offset: 0x000327E8
		internal static void ThrowOnErrorCode(int hr)
		{
			if (hr >= 0)
			{
				return;
			}
			string localizedFailureCodeMessage = Errors.GetLocalizedFailureCodeMessage((RightsManagementFailureCode)hr);
			if (localizedFailureCodeMessage != null)
			{
				throw new RightsManagementException((RightsManagementFailureCode)hr, localizedFailureCodeMessage);
			}
			try
			{
				Marshal.ThrowExceptionForHR(hr);
			}
			catch (Exception innerException)
			{
				throw new RightsManagementException(SR.Get("RmExceptionGenericMessage"), innerException);
			}
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x00034238 File Offset: 0x00032838
		private static string GetLocalizedFailureCodeMessage(RightsManagementFailureCode failureCode)
		{
			string name;
			if (failureCode != RightsManagementFailureCode.ManifestPolicyViolation)
			{
				switch (failureCode)
				{
				case RightsManagementFailureCode.InvalidLicense:
					name = "RmExceptionInvalidLicense";
					goto IL_5C5;
				case RightsManagementFailureCode.InfoNotInLicense:
					name = "RmExceptionInfoNotInLicense";
					goto IL_5C5;
				case RightsManagementFailureCode.InvalidLicenseSignature:
					name = "RmExceptionInvalidLicenseSignature";
					goto IL_5C5;
				case RightsManagementFailureCode.EncryptionNotPermitted:
					name = "RmExceptionEncryptionNotPermitted";
					goto IL_5C5;
				case RightsManagementFailureCode.RightNotGranted:
					name = "RmExceptionRightNotGranted";
					goto IL_5C5;
				case RightsManagementFailureCode.InvalidVersion:
					name = "RmExceptionInvalidVersion";
					goto IL_5C5;
				case RightsManagementFailureCode.InvalidEncodingType:
					name = "RmExceptionInvalidEncodingType";
					goto IL_5C5;
				case RightsManagementFailureCode.InvalidNumericalValue:
					name = "RmExceptionInvalidNumericalValue";
					goto IL_5C5;
				case RightsManagementFailureCode.InvalidAlgorithmType:
					name = "RmExceptionInvalidAlgorithmType";
					goto IL_5C5;
				case RightsManagementFailureCode.EnvironmentNotLoaded:
					name = "RmExceptionEnvironmentNotLoaded";
					goto IL_5C5;
				case RightsManagementFailureCode.EnvironmentCannotLoad:
					name = "RmExceptionEnvironmentCannotLoad";
					goto IL_5C5;
				case RightsManagementFailureCode.TooManyLoadedEnvironments:
					name = "RmExceptionTooManyLoadedEnvironments";
					goto IL_5C5;
				case RightsManagementFailureCode.IncompatibleObjects:
					name = "RmExceptionIncompatibleObjects";
					goto IL_5C5;
				case RightsManagementFailureCode.LibraryFail:
					name = "RmExceptionLibraryFail";
					goto IL_5C5;
				case RightsManagementFailureCode.EnablingPrincipalFailure:
					name = "RmExceptionEnablingPrincipalFailure";
					goto IL_5C5;
				case RightsManagementFailureCode.InfoNotPresent:
					name = "RmExceptionInfoNotPresent";
					goto IL_5C5;
				case RightsManagementFailureCode.BadGetInfoQuery:
					name = "RmExceptionBadGetInfoQuery";
					goto IL_5C5;
				case RightsManagementFailureCode.KeyTypeUnsupported:
					name = "RmExceptionKeyTypeUnsupported";
					goto IL_5C5;
				case RightsManagementFailureCode.CryptoOperationUnsupported:
					name = "RmExceptionCryptoOperationUnsupported";
					goto IL_5C5;
				case RightsManagementFailureCode.ClockRollbackDetected:
					name = "RmExceptionClockRollbackDetected";
					goto IL_5C5;
				case RightsManagementFailureCode.QueryReportsNoResults:
					name = "RmExceptionQueryReportsNoResults";
					goto IL_5C5;
				case RightsManagementFailureCode.UnexpectedException:
					name = "RmExceptionUnexpectedException";
					goto IL_5C5;
				case RightsManagementFailureCode.BindValidityTimeViolated:
					name = "RmExceptionBindValidityTimeViolated";
					goto IL_5C5;
				case RightsManagementFailureCode.BrokenCertChain:
					name = "RmExceptionBrokenCertChain";
					goto IL_5C5;
				case RightsManagementFailureCode.BindPolicyViolation:
					name = "RmExceptionBindPolicyViolation";
					goto IL_5C5;
				case RightsManagementFailureCode.BindRevokedLicense:
					name = "RmExceptionBindRevokedLicense";
					goto IL_5C5;
				case RightsManagementFailureCode.BindRevokedIssuer:
					name = "RmExceptionBindRevokedIssuer";
					goto IL_5C5;
				case RightsManagementFailureCode.BindRevokedPrincipal:
					name = "RmExceptionBindRevokedPrincipal";
					goto IL_5C5;
				case RightsManagementFailureCode.BindRevokedResource:
					name = "RmExceptionBindRevokedResource";
					goto IL_5C5;
				case RightsManagementFailureCode.BindRevokedModule:
					name = "RmExceptionBindRevokedModule";
					goto IL_5C5;
				case RightsManagementFailureCode.BindContentNotInEndUseLicense:
					name = "RmExceptionBindContentNotInEndUseLicense";
					goto IL_5C5;
				case RightsManagementFailureCode.BindAccessPrincipalNotEnabling:
					name = "RmExceptionBindAccessPrincipalNotEnabling";
					goto IL_5C5;
				case RightsManagementFailureCode.BindAccessUnsatisfied:
					name = "RmExceptionBindAccessUnsatisfied";
					goto IL_5C5;
				case RightsManagementFailureCode.BindIndicatedPrincipalMissing:
					name = "RmExceptionBindIndicatedPrincipalMissing";
					goto IL_5C5;
				case RightsManagementFailureCode.BindMachineNotFoundInGroupIdentity:
					name = "RmExceptionBindMachineNotFoundInGroupIdentity";
					goto IL_5C5;
				case RightsManagementFailureCode.LibraryUnsupportedPlugIn:
					name = "RmExceptionLibraryUnsupportedPlugIn";
					goto IL_5C5;
				case RightsManagementFailureCode.BindRevocationListStale:
					name = "RmExceptionBindRevocationListStale";
					goto IL_5C5;
				case RightsManagementFailureCode.BindNoApplicableRevocationList:
					name = "RmExceptionBindNoApplicableRevocationList";
					goto IL_5C5;
				case RightsManagementFailureCode.InvalidHandle:
					name = "RmExceptionInvalidHandle";
					goto IL_5C5;
				case RightsManagementFailureCode.BindIntervalTimeViolated:
					name = "RmExceptionBindIntervalTimeViolated";
					goto IL_5C5;
				case RightsManagementFailureCode.BindNoSatisfiedRightsGroup:
					name = "RmExceptionBindNoSatisfiedRightsGroup";
					goto IL_5C5;
				case RightsManagementFailureCode.BindSpecifiedWorkMissing:
					name = "RmExceptionBindSpecifiedWorkMissing";
					goto IL_5C5;
				case RightsManagementFailureCode.NoMoreData:
					name = "RmExceptionNoMoreData";
					goto IL_5C5;
				case RightsManagementFailureCode.LicenseAcquisitionFailed:
					name = "RmExceptionLicenseAcquisitionFailed";
					goto IL_5C5;
				case RightsManagementFailureCode.IdMismatch:
					name = "RmExceptionIdMismatch";
					goto IL_5C5;
				case RightsManagementFailureCode.TooManyCertificates:
					name = "RmExceptionTooManyCertificates";
					goto IL_5C5;
				case RightsManagementFailureCode.NoDistributionPointUrlFound:
					name = "RmExceptionNoDistributionPointUrlFound";
					goto IL_5C5;
				case RightsManagementFailureCode.AlreadyInProgress:
					name = "RmExceptionAlreadyInProgress";
					goto IL_5C5;
				case RightsManagementFailureCode.GroupIdentityNotSet:
					name = "RmExceptionGroupIdentityNotSet";
					goto IL_5C5;
				case RightsManagementFailureCode.RecordNotFound:
					name = "RmExceptionRecordNotFound";
					goto IL_5C5;
				case RightsManagementFailureCode.NoConnect:
					name = "RmExceptionNoConnect";
					goto IL_5C5;
				case RightsManagementFailureCode.NoLicense:
					name = "RmExceptionNoLicense";
					goto IL_5C5;
				case RightsManagementFailureCode.NeedsMachineActivation:
					name = "RmExceptionNeedsMachineActivation";
					goto IL_5C5;
				case RightsManagementFailureCode.NeedsGroupIdentityActivation:
					name = "RmExceptionNeedsGroupIdentityActivation";
					goto IL_5C5;
				case RightsManagementFailureCode.ActivationFailed:
					name = "RmExceptionActivationFailed";
					goto IL_5C5;
				case RightsManagementFailureCode.Aborted:
					name = "RmExceptionAborted";
					goto IL_5C5;
				case RightsManagementFailureCode.OutOfQuota:
					name = "RmExceptionOutOfQuota";
					goto IL_5C5;
				case RightsManagementFailureCode.AuthenticationFailed:
					name = "RmExceptionAuthenticationFailed";
					goto IL_5C5;
				case RightsManagementFailureCode.ServerError:
					name = "RmExceptionServerError";
					goto IL_5C5;
				case RightsManagementFailureCode.InstallationFailed:
					name = "RmExceptionInstallationFailed";
					goto IL_5C5;
				case RightsManagementFailureCode.HidCorrupted:
					name = "RmExceptionHidCorrupted";
					goto IL_5C5;
				case RightsManagementFailureCode.InvalidServerResponse:
					name = "RmExceptionInvalidServerResponse";
					goto IL_5C5;
				case RightsManagementFailureCode.ServiceNotFound:
					name = "RmExceptionServiceNotFound";
					goto IL_5C5;
				case RightsManagementFailureCode.UseDefault:
					name = "RmExceptionUseDefault";
					goto IL_5C5;
				case RightsManagementFailureCode.ServerNotFound:
					name = "RmExceptionServerNotFound";
					goto IL_5C5;
				case RightsManagementFailureCode.InvalidEmail:
					name = "RmExceptionInvalidEmail";
					goto IL_5C5;
				case RightsManagementFailureCode.ValidityTimeViolation:
					name = "RmExceptionValidityTimeViolation";
					goto IL_5C5;
				case RightsManagementFailureCode.OutdatedModule:
					name = "RmExceptionOutdatedModule";
					goto IL_5C5;
				case RightsManagementFailureCode.NotSet:
					name = "RmExceptionNotSet";
					goto IL_5C5;
				case RightsManagementFailureCode.MetadataNotSet:
					name = "RmExceptionMetadataNotSet";
					goto IL_5C5;
				case RightsManagementFailureCode.RevocationInfoNotSet:
					name = "RmExceptionRevocationInfoNotSet";
					goto IL_5C5;
				case RightsManagementFailureCode.InvalidTimeInfo:
					name = "RmExceptionInvalidTimeInfo";
					goto IL_5C5;
				case RightsManagementFailureCode.RightNotSet:
					name = "RmExceptionRightNotSet";
					goto IL_5C5;
				case RightsManagementFailureCode.LicenseBindingToWindowsIdentityFailed:
					name = "RmExceptionLicenseBindingToWindowsIdentityFailed";
					goto IL_5C5;
				case RightsManagementFailureCode.InvalidIssuanceLicenseTemplate:
					name = "RmExceptionInvalidIssuanceLicenseTemplate";
					goto IL_5C5;
				case RightsManagementFailureCode.InvalidKeyLength:
					name = "RmExceptionInvalidKeyLength";
					goto IL_5C5;
				case RightsManagementFailureCode.ExpiredOfficialIssuanceLicenseTemplate:
					name = "RmExceptionExpiredOfficialIssuanceLicenseTemplate";
					goto IL_5C5;
				case RightsManagementFailureCode.InvalidClientLicensorCertificate:
					name = "RmExceptionInvalidClientLicensorCertificate";
					goto IL_5C5;
				case RightsManagementFailureCode.HidInvalid:
					name = "RmExceptionHidInvalid";
					goto IL_5C5;
				case RightsManagementFailureCode.EmailNotVerified:
					name = "RmExceptionEmailNotVerified";
					goto IL_5C5;
				case RightsManagementFailureCode.ServiceMoved:
					name = "RmExceptionServiceMoved";
					goto IL_5C5;
				case RightsManagementFailureCode.ServiceGone:
					name = "RmExceptionServiceGone";
					goto IL_5C5;
				case RightsManagementFailureCode.AdEntryNotFound:
					name = "RmExceptionAdEntryNotFound";
					goto IL_5C5;
				case RightsManagementFailureCode.NotAChain:
					name = "RmExceptionNotAChain";
					goto IL_5C5;
				case RightsManagementFailureCode.RequestDenied:
					name = "RmExceptionRequestDenied";
					goto IL_5C5;
				case RightsManagementFailureCode.DebuggerDetected:
					name = "RmExceptionDebuggerDetected";
					goto IL_5C5;
				case RightsManagementFailureCode.InvalidLockboxType:
					name = "RmExceptionInvalidLockboxType";
					goto IL_5C5;
				case RightsManagementFailureCode.InvalidLockboxPath:
					name = "RmExceptionInvalidLockboxPath";
					goto IL_5C5;
				case RightsManagementFailureCode.InvalidRegistryPath:
					name = "RmExceptionInvalidRegistryPath";
					goto IL_5C5;
				case RightsManagementFailureCode.NoAesCryptoProvider:
					name = "RmExceptionNoAesCryptoProvider";
					goto IL_5C5;
				case RightsManagementFailureCode.GlobalOptionAlreadySet:
					name = "RmExceptionGlobalOptionAlreadySet";
					goto IL_5C5;
				case RightsManagementFailureCode.OwnerLicenseNotFound:
					name = "RmExceptionOwnerLicenseNotFound";
					goto IL_5C5;
				}
				return null;
			}
			name = "RmExceptionManifestPolicyViolation";
			IL_5C5:
			return SR.Get(name);
		}
	}
}
