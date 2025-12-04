using System;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;
using FxResources.WindowsBase;

namespace MS.Internal.WindowsBase
{
	// Token: 0x020000FC RID: 252
	internal static class SRID
	{
		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000823 RID: 2083 RVA: 0x00041816 File Offset: 0x0003FE16
		internal static ResourceManager ResourceManager
		{
			get
			{
				ResourceManager result;
				if ((result = SRID.s_resourceManager) == null)
				{
					result = (SRID.s_resourceManager = new ResourceManager(typeof(SR)));
				}
				return result;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000824 RID: 2084 RVA: 0x00041836 File Offset: 0x0003FE36
		// (set) Token: 0x06000825 RID: 2085 RVA: 0x0004183D File Offset: 0x0003FE3D
		internal static CultureInfo Culture { get; set; }

		// Token: 0x06000826 RID: 2086 RVA: 0x00041845 File Offset: 0x0003FE45
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static string GetResourceString(string resourceKey, string defaultValue = null)
		{
			return SRID.ResourceManager.GetString(resourceKey, SRID.Culture);
		}

		// Token: 0x04000DA0 RID: 3488
		private static ResourceManager s_resourceManager;

		// Token: 0x04000DA2 RID: 3490
		internal const string WPF_UILanguage = "WPF_UILanguage";

		// Token: 0x04000DA3 RID: 3491
		internal const string Rect_CannotModifyEmptyRect = "Rect_CannotModifyEmptyRect";

		// Token: 0x04000DA4 RID: 3492
		internal const string Rect_CannotCallMethod = "Rect_CannotCallMethod";

		// Token: 0x04000DA5 RID: 3493
		internal const string Size_WidthAndHeightCannotBeNegative = "Size_WidthAndHeightCannotBeNegative";

		// Token: 0x04000DA6 RID: 3494
		internal const string Size_WidthCannotBeNegative = "Size_WidthCannotBeNegative";

		// Token: 0x04000DA7 RID: 3495
		internal const string Size_HeightCannotBeNegative = "Size_HeightCannotBeNegative";

		// Token: 0x04000DA8 RID: 3496
		internal const string Size_CannotModifyEmptySize = "Size_CannotModifyEmptySize";

		// Token: 0x04000DA9 RID: 3497
		internal const string Transform_NotInvertible = "Transform_NotInvertible";

		// Token: 0x04000DAA RID: 3498
		internal const string General_Expected_Type = "General_Expected_Type";

		// Token: 0x04000DAB RID: 3499
		internal const string ReferenceIsNull = "ReferenceIsNull";

		// Token: 0x04000DAC RID: 3500
		internal const string ParameterMustBeBetween = "ParameterMustBeBetween";

		// Token: 0x04000DAD RID: 3501
		internal const string Freezable_UnregisteredHandler = "Freezable_UnregisteredHandler";

		// Token: 0x04000DAE RID: 3502
		internal const string Freezable_AttemptToUseInnerValueWithDifferentThread = "Freezable_AttemptToUseInnerValueWithDifferentThread";

		// Token: 0x04000DAF RID: 3503
		internal const string Freezable_CantFreeze = "Freezable_CantFreeze";

		// Token: 0x04000DB0 RID: 3504
		internal const string Freezable_NotAContext = "Freezable_NotAContext";

		// Token: 0x04000DB1 RID: 3505
		internal const string FrugalList_TargetMapCannotHoldAllData = "FrugalList_TargetMapCannotHoldAllData";

		// Token: 0x04000DB2 RID: 3506
		internal const string FrugalList_CannotPromoteBeyondArray = "FrugalList_CannotPromoteBeyondArray";

		// Token: 0x04000DB3 RID: 3507
		internal const string FrugalMap_TargetMapCannotHoldAllData = "FrugalMap_TargetMapCannotHoldAllData";

		// Token: 0x04000DB4 RID: 3508
		internal const string FrugalMap_CannotPromoteBeyondHashtable = "FrugalMap_CannotPromoteBeyondHashtable";

		// Token: 0x04000DB5 RID: 3509
		internal const string Unsupported_Key = "Unsupported_Key";

		// Token: 0x04000DB6 RID: 3510
		internal const string InvalidPriority = "InvalidPriority";

		// Token: 0x04000DB7 RID: 3511
		internal const string InvalidPriorityRangeOrder = "InvalidPriorityRangeOrder";

		// Token: 0x04000DB8 RID: 3512
		internal const string DispatcherHasShutdown = "DispatcherHasShutdown";

		// Token: 0x04000DB9 RID: 3513
		internal const string ThreadMayNotWaitOnOperationsAlreadyExecutingOnTheSameThread = "ThreadMayNotWaitOnOperationsAlreadyExecutingOnTheSameThread";

		// Token: 0x04000DBA RID: 3514
		internal const string VerifyAccess = "VerifyAccess";

		// Token: 0x04000DBB RID: 3515
		internal const string MismatchedDispatchers = "MismatchedDispatchers";

		// Token: 0x04000DBC RID: 3516
		internal const string DispatcherProcessingDisabledButStillPumping = "DispatcherProcessingDisabledButStillPumping";

		// Token: 0x04000DBD RID: 3517
		internal const string DispatcherProcessingDisabled = "DispatcherProcessingDisabled";

		// Token: 0x04000DBE RID: 3518
		internal const string DispatcherPriorityAwaiterInvalid = "DispatcherPriorityAwaiterInvalid";

		// Token: 0x04000DBF RID: 3519
		internal const string DispatcherYieldNoAvailableDispatcher = "DispatcherYieldNoAvailableDispatcher";

		// Token: 0x04000DC0 RID: 3520
		internal const string DispatcherRequestProcessingFailed = "DispatcherRequestProcessingFailed";

		// Token: 0x04000DC1 RID: 3521
		internal const string ExceptionFilterCodeNotPresent = "ExceptionFilterCodeNotPresent";

		// Token: 0x04000DC2 RID: 3522
		internal const string Unsupported_Modifier = "Unsupported_Modifier";

		// Token: 0x04000DC3 RID: 3523
		internal const string TimeSpanPeriodOutOfRange_TooSmall = "TimeSpanPeriodOutOfRange_TooSmall";

		// Token: 0x04000DC4 RID: 3524
		internal const string TimeSpanPeriodOutOfRange_TooLarge = "TimeSpanPeriodOutOfRange_TooLarge";

		// Token: 0x04000DC5 RID: 3525
		internal const string ClearOnReadOnlyObjectNotAllowed = "ClearOnReadOnlyObjectNotAllowed";

		// Token: 0x04000DC6 RID: 3526
		internal const string DefaultValueAutoAssignFailed = "DefaultValueAutoAssignFailed";

		// Token: 0x04000DC7 RID: 3527
		internal const string DefaultValueMayNotBeExpression = "DefaultValueMayNotBeExpression";

		// Token: 0x04000DC8 RID: 3528
		internal const string DefaultValueMayNotBeUnset = "DefaultValueMayNotBeUnset";

		// Token: 0x04000DC9 RID: 3529
		internal const string DefaultValueMustBeFreeThreaded = "DefaultValueMustBeFreeThreaded";

		// Token: 0x04000DCA RID: 3530
		internal const string DefaultValuePropertyTypeMismatch = "DefaultValuePropertyTypeMismatch";

		// Token: 0x04000DCB RID: 3531
		internal const string DefaultValueInvalid = "DefaultValueInvalid";

		// Token: 0x04000DCC RID: 3532
		internal const string DTypeNotSupportForSystemType = "DTypeNotSupportForSystemType";

		// Token: 0x04000DCD RID: 3533
		internal const string InvalidPropertyValue = "InvalidPropertyValue";

		// Token: 0x04000DCE RID: 3534
		internal const string LocalValueEnumerationOutOfBounds = "LocalValueEnumerationOutOfBounds";

		// Token: 0x04000DCF RID: 3535
		internal const string LocalValueEnumerationReset = "LocalValueEnumerationReset";

		// Token: 0x04000DD0 RID: 3536
		internal const string LocalValueEnumerationInvalidated = "LocalValueEnumerationInvalidated";

		// Token: 0x04000DD1 RID: 3537
		internal const string MissingCreateDefaultValue = "MissingCreateDefaultValue";

		// Token: 0x04000DD2 RID: 3538
		internal const string OverridingMetadataDoesNotMatchBaseMetadataType = "OverridingMetadataDoesNotMatchBaseMetadataType";

		// Token: 0x04000DD3 RID: 3539
		internal const string PropertyAlreadyRegistered = "PropertyAlreadyRegistered";

		// Token: 0x04000DD4 RID: 3540
		internal const string PropertyNotReadOnly = "PropertyNotReadOnly";

		// Token: 0x04000DD5 RID: 3541
		internal const string ReadOnlyChangeNotAllowed = "ReadOnlyChangeNotAllowed";

		// Token: 0x04000DD6 RID: 3542
		internal const string ReadOnlyKeyNotAuthorized = "ReadOnlyKeyNotAuthorized";

		// Token: 0x04000DD7 RID: 3543
		internal const string ReadOnlyOverrideNotAllowed = "ReadOnlyOverrideNotAllowed";

		// Token: 0x04000DD8 RID: 3544
		internal const string ReadOnlyOverrideKeyNotAuthorized = "ReadOnlyOverrideKeyNotAuthorized";

		// Token: 0x04000DD9 RID: 3545
		internal const string ReadOnlyDesignerCoersionNotAllowed = "ReadOnlyDesignerCoersionNotAllowed";

		// Token: 0x04000DDA RID: 3546
		internal const string SetOnReadOnlyObjectNotAllowed = "SetOnReadOnlyObjectNotAllowed";

		// Token: 0x04000DDB RID: 3547
		internal const string ShareableExpressionsCannotChangeSources = "ShareableExpressionsCannotChangeSources";

		// Token: 0x04000DDC RID: 3548
		internal const string SharingNonSharableExpression = "SharingNonSharableExpression";

		// Token: 0x04000DDD RID: 3549
		internal const string SpecialMethodMustBePublic = "SpecialMethodMustBePublic";

		// Token: 0x04000DDE RID: 3550
		internal const string SourcesMustBeInSameThread = "SourcesMustBeInSameThread";

		// Token: 0x04000DDF RID: 3551
		internal const string SourceChangeExpressionMismatch = "SourceChangeExpressionMismatch";

		// Token: 0x04000DE0 RID: 3552
		internal const string TooManyDependencyProperties = "TooManyDependencyProperties";

		// Token: 0x04000DE1 RID: 3553
		internal const string TypeMetadataAlreadyInUse = "TypeMetadataAlreadyInUse";

		// Token: 0x04000DE2 RID: 3554
		internal const string TypeMetadataAlreadyRegistered = "TypeMetadataAlreadyRegistered";

		// Token: 0x04000DE3 RID: 3555
		internal const string TypeMustBeDependencyObjectDerived = "TypeMustBeDependencyObjectDerived";

		// Token: 0x04000DE4 RID: 3556
		internal const string UnknownExpressionMode = "UnknownExpressionMode";

		// Token: 0x04000DE5 RID: 3557
		internal const string BufferTooSmall = "BufferTooSmall";

		// Token: 0x04000DE6 RID: 3558
		internal const string BufferOffsetNegative = "BufferOffsetNegative";

		// Token: 0x04000DE7 RID: 3559
		internal const string CompoundFilePathNullEmpty = "CompoundFilePathNullEmpty";

		// Token: 0x04000DE8 RID: 3560
		internal const string CanNotCreateContainerOnReadOnlyStream = "CanNotCreateContainerOnReadOnlyStream";

		// Token: 0x04000DE9 RID: 3561
		internal const string CanNotCreateAsReadOnly = "CanNotCreateAsReadOnly";

		// Token: 0x04000DEA RID: 3562
		internal const string CanNotCreateInReadOnly = "CanNotCreateInReadOnly";

		// Token: 0x04000DEB RID: 3563
		internal const string CanNotCreateStorageRootOnNonReadableStream = "CanNotCreateStorageRootOnNonReadableStream";

		// Token: 0x04000DEC RID: 3564
		internal const string CanNotDelete = "CanNotDelete";

		// Token: 0x04000DED RID: 3565
		internal const string CanNotDeleteAccessDenied = "CanNotDeleteAccessDenied";

		// Token: 0x04000DEE RID: 3566
		internal const string CanNotCreateAccessDenied = "CanNotCreateAccessDenied";

		// Token: 0x04000DEF RID: 3567
		internal const string CanNotDeleteInReadOnly = "CanNotDeleteInReadOnly";

		// Token: 0x04000DF0 RID: 3568
		internal const string CanNotDeleteNonEmptyStorage = "CanNotDeleteNonEmptyStorage";

		// Token: 0x04000DF1 RID: 3569
		internal const string CanNotDeleteRoot = "CanNotDeleteRoot";

		// Token: 0x04000DF2 RID: 3570
		internal const string CanNotOnNonExistStorage = "CanNotOnNonExistStorage";

		// Token: 0x04000DF3 RID: 3571
		internal const string CanNotOpenStorage = "CanNotOpenStorage";

		// Token: 0x04000DF4 RID: 3572
		internal const string ContainerNotFound = "ContainerNotFound";

		// Token: 0x04000DF5 RID: 3573
		internal const string ContainerCanNotOpen = "ContainerCanNotOpen";

		// Token: 0x04000DF6 RID: 3574
		internal const string CreateModeMustBeCreateOrOpen = "CreateModeMustBeCreateOrOpen";

		// Token: 0x04000DF7 RID: 3575
		internal const string CFAPIFailure = "CFAPIFailure";

		// Token: 0x04000DF8 RID: 3576
		internal const string DataSpaceLabelInUse = "DataSpaceLabelInUse";

		// Token: 0x04000DF9 RID: 3577
		internal const string DataSpaceLabelInvalidEmpty = "DataSpaceLabelInvalidEmpty";

		// Token: 0x04000DFA RID: 3578
		internal const string DataSpaceLabelUndefined = "DataSpaceLabelUndefined";

		// Token: 0x04000DFB RID: 3579
		internal const string DataSpaceManagerDisposed = "DataSpaceManagerDisposed";

		// Token: 0x04000DFC RID: 3580
		internal const string DataSpaceMapEntryInvalid = "DataSpaceMapEntryInvalid";

		// Token: 0x04000DFD RID: 3581
		internal const string FileAccessInvalid = "FileAccessInvalid";

		// Token: 0x04000DFE RID: 3582
		internal const string FileAlreadyExists = "FileAlreadyExists";

		// Token: 0x04000DFF RID: 3583
		internal const string FileModeUnsupported = "FileModeUnsupported";

		// Token: 0x04000E00 RID: 3584
		internal const string FileModeInvalid = "FileModeInvalid";

		// Token: 0x04000E01 RID: 3585
		internal const string FileShareUnsupported = "FileShareUnsupported";

		// Token: 0x04000E02 RID: 3586
		internal const string FileShareInvalid = "FileShareInvalid";

		// Token: 0x04000E03 RID: 3587
		internal const string ILockBytesStreamMustSeek = "ILockBytesStreamMustSeek";

		// Token: 0x04000E04 RID: 3588
		internal const string InvalidArgumentValue = "InvalidArgumentValue";

		// Token: 0x04000E05 RID: 3589
		internal const string InvalidCondition01 = "InvalidCondition01";

		// Token: 0x04000E06 RID: 3590
		internal const string InvalidStringFormat = "InvalidStringFormat";

		// Token: 0x04000E07 RID: 3591
		internal const string InvalidTableType = "InvalidTableType";

		// Token: 0x04000E08 RID: 3592
		internal const string MoveToDestNotExist = "MoveToDestNotExist";

		// Token: 0x04000E09 RID: 3593
		internal const string MoveToNYI = "MoveToNYI";

		// Token: 0x04000E0A RID: 3594
		internal const string NameAlreadyInUse = "NameAlreadyInUse";

		// Token: 0x04000E0B RID: 3595
		internal const string NameCanNotHaveDelimiter = "NameCanNotHaveDelimiter";

		// Token: 0x04000E0C RID: 3596
		internal const string NamedAPIFailure = "NamedAPIFailure";

		// Token: 0x04000E0D RID: 3597
		internal const string NameTableCorruptStg = "NameTableCorruptStg";

		// Token: 0x04000E0E RID: 3598
		internal const string NameTableCorruptMem = "NameTableCorruptMem";

		// Token: 0x04000E0F RID: 3599
		internal const string NameTableVersionMismatchRead = "NameTableVersionMismatchRead";

		// Token: 0x04000E10 RID: 3600
		internal const string NameTableVersionMismatchWrite = "NameTableVersionMismatchWrite";

		// Token: 0x04000E11 RID: 3601
		internal const string NYIDefault = "NYIDefault";

		// Token: 0x04000E12 RID: 3602
		internal const string PathHasEmptyElement = "PathHasEmptyElement";

		// Token: 0x04000E13 RID: 3603
		internal const string ReadCountNegative = "ReadCountNegative";

		// Token: 0x04000E14 RID: 3604
		internal const string SeekFailed = "SeekFailed";

		// Token: 0x04000E15 RID: 3605
		internal const string SeekNegative = "SeekNegative";

		// Token: 0x04000E16 RID: 3606
		internal const string SeekOriginInvalid = "SeekOriginInvalid";

		// Token: 0x04000E17 RID: 3607
		internal const string StorageFlagsUnsupported = "StorageFlagsUnsupported";

		// Token: 0x04000E18 RID: 3608
		internal const string StorageAlreadyExist = "StorageAlreadyExist";

		// Token: 0x04000E19 RID: 3609
		internal const string StreamAlreadyExist = "StreamAlreadyExist";

		// Token: 0x04000E1A RID: 3610
		internal const string StorageInfoDisposed = "StorageInfoDisposed";

		// Token: 0x04000E1B RID: 3611
		internal const string StorageNotExist = "StorageNotExist";

		// Token: 0x04000E1C RID: 3612
		internal const string StorageRootDisposed = "StorageRootDisposed";

		// Token: 0x04000E1D RID: 3613
		internal const string StreamInfoDisposed = "StreamInfoDisposed";

		// Token: 0x04000E1E RID: 3614
		internal const string StreamLengthNegative = "StreamLengthNegative";

		// Token: 0x04000E1F RID: 3615
		internal const string StreamNotExist = "StreamNotExist";

		// Token: 0x04000E20 RID: 3616
		internal const string StreamNameNotValid = "StreamNameNotValid";

		// Token: 0x04000E21 RID: 3617
		internal const string StreamTimeStampNotImplemented = "StreamTimeStampNotImplemented";

		// Token: 0x04000E22 RID: 3618
		internal const string StringCanNotBeReservedName = "StringCanNotBeReservedName";

		// Token: 0x04000E23 RID: 3619
		internal const string TimeStampNotAvailable = "TimeStampNotAvailable";

		// Token: 0x04000E24 RID: 3620
		internal const string TransformLabelInUse = "TransformLabelInUse";

		// Token: 0x04000E25 RID: 3621
		internal const string TransformLabelUndefined = "TransformLabelUndefined";

		// Token: 0x04000E26 RID: 3622
		internal const string TransformObjectConstructorParam = "TransformObjectConstructorParam";

		// Token: 0x04000E27 RID: 3623
		internal const string TransformObjectImplementIDataTransform = "TransformObjectImplementIDataTransform";

		// Token: 0x04000E28 RID: 3624
		internal const string TransformObjectInitFailed = "TransformObjectInitFailed";

		// Token: 0x04000E29 RID: 3625
		internal const string TransformTypeUnsupported = "TransformTypeUnsupported";

		// Token: 0x04000E2A RID: 3626
		internal const string TransformStackValid = "TransformStackValid";

		// Token: 0x04000E2B RID: 3627
		internal const string UnableToCreateOnStream = "UnableToCreateOnStream";

		// Token: 0x04000E2C RID: 3628
		internal const string UnableToCreateStorage = "UnableToCreateStorage";

		// Token: 0x04000E2D RID: 3629
		internal const string UnableToCreateStream = "UnableToCreateStream";

		// Token: 0x04000E2E RID: 3630
		internal const string UnableToOpenStream = "UnableToOpenStream";

		// Token: 0x04000E2F RID: 3631
		internal const string UnsupportedTypeEncounteredWhenBuildingStgEnum = "UnsupportedTypeEncounteredWhenBuildingStgEnum";

		// Token: 0x04000E30 RID: 3632
		internal const string WriteFailure = "WriteFailure";

		// Token: 0x04000E31 RID: 3633
		internal const string WriteOnlyUnsupported = "WriteOnlyUnsupported";

		// Token: 0x04000E32 RID: 3634
		internal const string WriteSizeNegative = "WriteSizeNegative";

		// Token: 0x04000E33 RID: 3635
		internal const string CFM_CorruptMetadataStream = "CFM_CorruptMetadataStream";

		// Token: 0x04000E34 RID: 3636
		internal const string CFM_CorruptMetadataStream_Root = "CFM_CorruptMetadataStream_Root";

		// Token: 0x04000E35 RID: 3637
		internal const string CFM_CorruptMetadataStream_DuplicateKey = "CFM_CorruptMetadataStream_DuplicateKey";

		// Token: 0x04000E36 RID: 3638
		internal const string CFM_ObjectMustBeCompoundFileMetadataKey = "CFM_ObjectMustBeCompoundFileMetadataKey";

		// Token: 0x04000E37 RID: 3639
		internal const string CFM_ReadOnlyContainer = "CFM_ReadOnlyContainer";

		// Token: 0x04000E38 RID: 3640
		internal const string CFM_TypeTableFormat = "CFM_TypeTableFormat";

		// Token: 0x04000E39 RID: 3641
		internal const string CFM_UnicodeCharInvalid = "CFM_UnicodeCharInvalid";

		// Token: 0x04000E3A RID: 3642
		internal const string CFM_ValueMustBeString = "CFM_ValueMustBeString";

		// Token: 0x04000E3B RID: 3643
		internal const string CFM_XMLCharInvalid = "CFM_XMLCharInvalid";

		// Token: 0x04000E3C RID: 3644
		internal const string CanNotCompareDiffTypes = "CanNotCompareDiffTypes";

		// Token: 0x04000E3D RID: 3645
		internal const string CFRCorrupt = "CFRCorrupt";

		// Token: 0x04000E3E RID: 3646
		internal const string CFRCorruptMultiStream = "CFRCorruptMultiStream";

		// Token: 0x04000E3F RID: 3647
		internal const string CFRCorruptStgFollowStm = "CFRCorruptStgFollowStm";

		// Token: 0x04000E40 RID: 3648
		internal const string DelimiterLeading = "DelimiterLeading";

		// Token: 0x04000E41 RID: 3649
		internal const string DelimiterTrailing = "DelimiterTrailing";

		// Token: 0x04000E42 RID: 3650
		internal const string OffsetNegative = "OffsetNegative";

		// Token: 0x04000E43 RID: 3651
		internal const string UnknownReferenceComponentType = "UnknownReferenceComponentType";

		// Token: 0x04000E44 RID: 3652
		internal const string UnknownReferenceSerialize = "UnknownReferenceSerialize";

		// Token: 0x04000E45 RID: 3653
		internal const string MalformedCompoundFilePath = "MalformedCompoundFilePath";

		// Token: 0x04000E46 RID: 3654
		internal const string CannotMakeStreamLengthNegative = "CannotMakeStreamLengthNegative";

		// Token: 0x04000E47 RID: 3655
		internal const string CorruptStream = "CorruptStream";

		// Token: 0x04000E48 RID: 3656
		internal const string LengthNotSupported = "LengthNotSupported";

		// Token: 0x04000E49 RID: 3657
		internal const string ReadBufferTooSmall = "ReadBufferTooSmall";

		// Token: 0x04000E4A RID: 3658
		internal const string ReadNotSupported = "ReadNotSupported";

		// Token: 0x04000E4B RID: 3659
		internal const string SeekNotSupported = "SeekNotSupported";

		// Token: 0x04000E4C RID: 3660
		internal const string SetLengthNotSupported = "SetLengthNotSupported";

		// Token: 0x04000E4D RID: 3661
		internal const string SetPositionNotSupported = "SetPositionNotSupported";

		// Token: 0x04000E4E RID: 3662
		internal const string StreamPositionNegative = "StreamPositionNegative";

		// Token: 0x04000E4F RID: 3663
		internal const string TransformParametersFixed = "TransformParametersFixed";

		// Token: 0x04000E50 RID: 3664
		internal const string WriteBufferTooSmall = "WriteBufferTooSmall";

		// Token: 0x04000E51 RID: 3665
		internal const string WriteCountNegative = "WriteCountNegative";

		// Token: 0x04000E52 RID: 3666
		internal const string WriteNotSupported = "WriteNotSupported";

		// Token: 0x04000E53 RID: 3667
		internal const string ZLibVersionError = "ZLibVersionError";

		// Token: 0x04000E54 RID: 3668
		internal const string ExpectedVersionPairObject = "ExpectedVersionPairObject";

		// Token: 0x04000E55 RID: 3669
		internal const string VersionNumberComponentNegative = "VersionNumberComponentNegative";

		// Token: 0x04000E56 RID: 3670
		internal const string ZeroLengthFeatureID = "ZeroLengthFeatureID";

		// Token: 0x04000E57 RID: 3671
		internal const string VersionStreamMissing = "VersionStreamMissing";

		// Token: 0x04000E58 RID: 3672
		internal const string VersionUpdateFailure = "VersionUpdateFailure";

		// Token: 0x04000E59 RID: 3673
		internal const string CannotRemoveSignatureFromReadOnlyFile = "CannotRemoveSignatureFromReadOnlyFile";

		// Token: 0x04000E5A RID: 3674
		internal const string CannotSignReadOnlyFile = "CannotSignReadOnlyFile";

		// Token: 0x04000E5B RID: 3675
		internal const string DigSigCannotLocateCertificate = "DigSigCannotLocateCertificate";

		// Token: 0x04000E5C RID: 3676
		internal const string DigSigDuplicateCertificate = "DigSigDuplicateCertificate";

		// Token: 0x04000E5D RID: 3677
		internal const string CertSelectionDialogTitle = "CertSelectionDialogTitle";

		// Token: 0x04000E5E RID: 3678
		internal const string CertSelectionDialogMessage = "CertSelectionDialogMessage";

		// Token: 0x04000E5F RID: 3679
		internal const string DuplicateSignature = "DuplicateSignature";

		// Token: 0x04000E60 RID: 3680
		internal const string XmlSignatureParseError = "XmlSignatureParseError";

		// Token: 0x04000E61 RID: 3681
		internal const string RequiredXmlAttributeMissing = "RequiredXmlAttributeMissing";

		// Token: 0x04000E62 RID: 3682
		internal const string UnexpectedXmlTag = "UnexpectedXmlTag";

		// Token: 0x04000E63 RID: 3683
		internal const string RequiredTagNotFound = "RequiredTagNotFound";

		// Token: 0x04000E64 RID: 3684
		internal const string PackageSignatureObjectTagRequired = "PackageSignatureObjectTagRequired";

		// Token: 0x04000E65 RID: 3685
		internal const string PackageSignatureReferenceTagRequired = "PackageSignatureReferenceTagRequired";

		// Token: 0x04000E66 RID: 3686
		internal const string MoreThanOnePackageSpecificReference = "MoreThanOnePackageSpecificReference";

		// Token: 0x04000E67 RID: 3687
		internal const string InvalidUriAttribute = "InvalidUriAttribute";

		// Token: 0x04000E68 RID: 3688
		internal const string NoCounterSignUnsignedContainer = "NoCounterSignUnsignedContainer";

		// Token: 0x04000E69 RID: 3689
		internal const string BadSignatureTimeFormatString = "BadSignatureTimeFormatString";

		// Token: 0x04000E6A RID: 3690
		internal const string PackageSignatureCorruption = "PackageSignatureCorruption";

		// Token: 0x04000E6B RID: 3691
		internal const string UnsupportedHashAlgorithm = "UnsupportedHashAlgorithm";

		// Token: 0x04000E6C RID: 3692
		internal const string RelationshipTransformNotFollowedByCanonicalizationTransform = "RelationshipTransformNotFollowedByCanonicalizationTransform";

		// Token: 0x04000E6D RID: 3693
		internal const string MultipleRelationshipTransformsFound = "MultipleRelationshipTransformsFound";

		// Token: 0x04000E6E RID: 3694
		internal const string UnsupportedTransformAlgorithm = "UnsupportedTransformAlgorithm";

		// Token: 0x04000E6F RID: 3695
		internal const string UnsupportedCanonicalizationMethod = "UnsupportedCanonicalizationMethod";

		// Token: 0x04000E70 RID: 3696
		internal const string HashAlgorithmMustBeReusable = "HashAlgorithmMustBeReusable";

		// Token: 0x04000E71 RID: 3697
		internal const string PartReferenceUriMalformed = "PartReferenceUriMalformed";

		// Token: 0x04000E72 RID: 3698
		internal const string SignatureOriginNotFound = "SignatureOriginNotFound";

		// Token: 0x04000E73 RID: 3699
		internal const string MultipleSignatureOrigins = "MultipleSignatureOrigins";

		// Token: 0x04000E74 RID: 3700
		internal const string NothingToSign = "NothingToSign";

		// Token: 0x04000E75 RID: 3701
		internal const string EmptySignatureId = "EmptySignatureId";

		// Token: 0x04000E76 RID: 3702
		internal const string SignatureDeleted = "SignatureDeleted";

		// Token: 0x04000E77 RID: 3703
		internal const string SignaturePackageObjectTagMustBeUnique = "SignaturePackageObjectTagMustBeUnique";

		// Token: 0x04000E78 RID: 3704
		internal const string PackageSpecificReferenceTagMustBeUnique = "PackageSpecificReferenceTagMustBeUnique";

		// Token: 0x04000E79 RID: 3705
		internal const string SignatureObjectIdMustBeUnique = "SignatureObjectIdMustBeUnique";

		// Token: 0x04000E7A RID: 3706
		internal const string CanOnlyCounterSignSignatureParts = "CanOnlyCounterSignSignatureParts";

		// Token: 0x04000E7B RID: 3707
		internal const string CertificatePartContentTypeMismatch = "CertificatePartContentTypeMismatch";

		// Token: 0x04000E7C RID: 3708
		internal const string CertificateKeyTypeNotSupported = "CertificateKeyTypeNotSupported";

		// Token: 0x04000E7D RID: 3709
		internal const string PartToSignMissing = "PartToSignMissing";

		// Token: 0x04000E7E RID: 3710
		internal const string DuplicateObjectId = "DuplicateObjectId";

		// Token: 0x04000E7F RID: 3711
		internal const string CallbackParameterInvalid = "CallbackParameterInvalid";

		// Token: 0x04000E80 RID: 3712
		internal const string CannotChangePublishLicense = "CannotChangePublishLicense";

		// Token: 0x04000E81 RID: 3713
		internal const string CannotChangeCryptoProvider = "CannotChangeCryptoProvider";

		// Token: 0x04000E82 RID: 3714
		internal const string ExcessiveLengthPrefix = "ExcessiveLengthPrefix";

		// Token: 0x04000E83 RID: 3715
		internal const string GetOlePropertyFailed = "GetOlePropertyFailed";

		// Token: 0x04000E84 RID: 3716
		internal const string InvalidAuthenticationTypeString = "InvalidAuthenticationTypeString";

		// Token: 0x04000E85 RID: 3717
		internal const string InvalidDocumentPropertyType = "InvalidDocumentPropertyType";

		// Token: 0x04000E86 RID: 3718
		internal const string InvalidDocumentPropertyVariantType = "InvalidDocumentPropertyVariantType";

		// Token: 0x04000E87 RID: 3719
		internal const string InvalidTypePrefixedUserName = "InvalidTypePrefixedUserName";

		// Token: 0x04000E88 RID: 3720
		internal const string InvalidTransformFeatureName = "InvalidTransformFeatureName";

		// Token: 0x04000E89 RID: 3721
		internal const string PackageNotFound = "PackageNotFound";

		// Token: 0x04000E8A RID: 3722
		internal const string NoPublishLicenseStream = "NoPublishLicenseStream";

		// Token: 0x04000E8B RID: 3723
		internal const string NoUseLicenseStorage = "NoUseLicenseStorage";

		// Token: 0x04000E8C RID: 3724
		internal const string ReaderVersionError = "ReaderVersionError";

		// Token: 0x04000E8D RID: 3725
		internal const string PublishLicenseStreamCorrupt = "PublishLicenseStreamCorrupt";

		// Token: 0x04000E8E RID: 3726
		internal const string PublishLicenseNotFound = "PublishLicenseNotFound";

		// Token: 0x04000E8F RID: 3727
		internal const string RightsManagementEncryptionTransformNotFound = "RightsManagementEncryptionTransformNotFound";

		// Token: 0x04000E90 RID: 3728
		internal const string MultipleRightsManagementEncryptionTransformFound = "MultipleRightsManagementEncryptionTransformFound";

		// Token: 0x04000E91 RID: 3729
		internal const string StreamNeedsReadWriteAccess = "StreamNeedsReadWriteAccess";

		// Token: 0x04000E92 RID: 3730
		internal const string CryptoProviderCanNotDecrypt = "CryptoProviderCanNotDecrypt";

		// Token: 0x04000E93 RID: 3731
		internal const string CryptoProviderCanNotMergeBlocks = "CryptoProviderCanNotMergeBlocks";

		// Token: 0x04000E94 RID: 3732
		internal const string EncryptedPackageEnvelopeDisposed = "EncryptedPackageEnvelopeDisposed";

		// Token: 0x04000E95 RID: 3733
		internal const string CryptoProviderDisposed = "CryptoProviderDisposed";

		// Token: 0x04000E96 RID: 3734
		internal const string UpdaterVersionError = "UpdaterVersionError";

		// Token: 0x04000E97 RID: 3735
		internal const string DictionaryIsReadOnly = "DictionaryIsReadOnly";

		// Token: 0x04000E98 RID: 3736
		internal const string CryptoProviderIsNotReady = "CryptoProviderIsNotReady";

		// Token: 0x04000E99 RID: 3737
		internal const string UseLicenseStreamCorrupt = "UseLicenseStreamCorrupt";

		// Token: 0x04000E9A RID: 3738
		internal const string EncryptedDataStreamCorrupt = "EncryptedDataStreamCorrupt";

		// Token: 0x04000E9B RID: 3739
		internal const string UnknownDocumentProperty = "UnknownDocumentProperty";

		// Token: 0x04000E9C RID: 3740
		internal const string WrongDocumentPropertyVariantType = "WrongDocumentPropertyVariantType";

		// Token: 0x04000E9D RID: 3741
		internal const string UserIsNotActivated = "UserIsNotActivated";

		// Token: 0x04000E9E RID: 3742
		internal const string UserHasNoClientLicensorCert = "UserHasNoClientLicensorCert";

		// Token: 0x04000E9F RID: 3743
		internal const string EncryptionRightIsNotGranted = "EncryptionRightIsNotGranted";

		// Token: 0x04000EA0 RID: 3744
		internal const string DecryptionRightIsNotGranted = "DecryptionRightIsNotGranted";

		// Token: 0x04000EA1 RID: 3745
		internal const string NoPrivilegesForPublishLicenseDecryption = "NoPrivilegesForPublishLicenseDecryption";

		// Token: 0x04000EA2 RID: 3746
		internal const string InvalidPublishLicense = "InvalidPublishLicense";

		// Token: 0x04000EA3 RID: 3747
		internal const string PublishLicenseStreamHeaderTooLong = "PublishLicenseStreamHeaderTooLong";

		// Token: 0x04000EA4 RID: 3748
		internal const string OnlyPassportOrWindowsAuthenticatedUsersAreAllowed = "OnlyPassportOrWindowsAuthenticatedUsersAreAllowed";

		// Token: 0x04000EA5 RID: 3749
		internal const string RmExceptionGenericMessage = "RmExceptionGenericMessage";

		// Token: 0x04000EA6 RID: 3750
		internal const string RmExceptionInvalidLicense = "RmExceptionInvalidLicense";

		// Token: 0x04000EA7 RID: 3751
		internal const string RmExceptionInfoNotInLicense = "RmExceptionInfoNotInLicense";

		// Token: 0x04000EA8 RID: 3752
		internal const string RmExceptionInvalidLicenseSignature = "RmExceptionInvalidLicenseSignature";

		// Token: 0x04000EA9 RID: 3753
		internal const string RmExceptionEncryptionNotPermitted = "RmExceptionEncryptionNotPermitted";

		// Token: 0x04000EAA RID: 3754
		internal const string RmExceptionRightNotGranted = "RmExceptionRightNotGranted";

		// Token: 0x04000EAB RID: 3755
		internal const string RmExceptionInvalidVersion = "RmExceptionInvalidVersion";

		// Token: 0x04000EAC RID: 3756
		internal const string RmExceptionInvalidEncodingType = "RmExceptionInvalidEncodingType";

		// Token: 0x04000EAD RID: 3757
		internal const string RmExceptionInvalidNumericalValue = "RmExceptionInvalidNumericalValue";

		// Token: 0x04000EAE RID: 3758
		internal const string RmExceptionInvalidAlgorithmType = "RmExceptionInvalidAlgorithmType";

		// Token: 0x04000EAF RID: 3759
		internal const string RmExceptionEnvironmentNotLoaded = "RmExceptionEnvironmentNotLoaded";

		// Token: 0x04000EB0 RID: 3760
		internal const string RmExceptionEnvironmentCannotLoad = "RmExceptionEnvironmentCannotLoad";

		// Token: 0x04000EB1 RID: 3761
		internal const string RmExceptionTooManyLoadedEnvironments = "RmExceptionTooManyLoadedEnvironments";

		// Token: 0x04000EB2 RID: 3762
		internal const string RmExceptionIncompatibleObjects = "RmExceptionIncompatibleObjects";

		// Token: 0x04000EB3 RID: 3763
		internal const string RmExceptionLibraryFail = "RmExceptionLibraryFail";

		// Token: 0x04000EB4 RID: 3764
		internal const string RmExceptionEnablingPrincipalFailure = "RmExceptionEnablingPrincipalFailure";

		// Token: 0x04000EB5 RID: 3765
		internal const string RmExceptionInfoNotPresent = "RmExceptionInfoNotPresent";

		// Token: 0x04000EB6 RID: 3766
		internal const string RmExceptionBadGetInfoQuery = "RmExceptionBadGetInfoQuery";

		// Token: 0x04000EB7 RID: 3767
		internal const string RmExceptionKeyTypeUnsupported = "RmExceptionKeyTypeUnsupported";

		// Token: 0x04000EB8 RID: 3768
		internal const string RmExceptionCryptoOperationUnsupported = "RmExceptionCryptoOperationUnsupported";

		// Token: 0x04000EB9 RID: 3769
		internal const string RmExceptionClockRollbackDetected = "RmExceptionClockRollbackDetected";

		// Token: 0x04000EBA RID: 3770
		internal const string RmExceptionQueryReportsNoResults = "RmExceptionQueryReportsNoResults";

		// Token: 0x04000EBB RID: 3771
		internal const string RmExceptionUnexpectedException = "RmExceptionUnexpectedException";

		// Token: 0x04000EBC RID: 3772
		internal const string RmExceptionBindValidityTimeViolated = "RmExceptionBindValidityTimeViolated";

		// Token: 0x04000EBD RID: 3773
		internal const string RmExceptionBrokenCertChain = "RmExceptionBrokenCertChain";

		// Token: 0x04000EBE RID: 3774
		internal const string RmExceptionBindPolicyViolation = "RmExceptionBindPolicyViolation";

		// Token: 0x04000EBF RID: 3775
		internal const string RmExceptionManifestPolicyViolation = "RmExceptionManifestPolicyViolation";

		// Token: 0x04000EC0 RID: 3776
		internal const string RmExceptionBindRevokedLicense = "RmExceptionBindRevokedLicense";

		// Token: 0x04000EC1 RID: 3777
		internal const string RmExceptionBindRevokedIssuer = "RmExceptionBindRevokedIssuer";

		// Token: 0x04000EC2 RID: 3778
		internal const string RmExceptionBindRevokedPrincipal = "RmExceptionBindRevokedPrincipal";

		// Token: 0x04000EC3 RID: 3779
		internal const string RmExceptionBindRevokedResource = "RmExceptionBindRevokedResource";

		// Token: 0x04000EC4 RID: 3780
		internal const string RmExceptionBindRevokedModule = "RmExceptionBindRevokedModule";

		// Token: 0x04000EC5 RID: 3781
		internal const string RmExceptionBindContentNotInEndUseLicense = "RmExceptionBindContentNotInEndUseLicense";

		// Token: 0x04000EC6 RID: 3782
		internal const string RmExceptionBindAccessPrincipalNotEnabling = "RmExceptionBindAccessPrincipalNotEnabling";

		// Token: 0x04000EC7 RID: 3783
		internal const string RmExceptionBindAccessUnsatisfied = "RmExceptionBindAccessUnsatisfied";

		// Token: 0x04000EC8 RID: 3784
		internal const string RmExceptionBindIndicatedPrincipalMissing = "RmExceptionBindIndicatedPrincipalMissing";

		// Token: 0x04000EC9 RID: 3785
		internal const string RmExceptionBindMachineNotFoundInGroupIdentity = "RmExceptionBindMachineNotFoundInGroupIdentity";

		// Token: 0x04000ECA RID: 3786
		internal const string RmExceptionLibraryUnsupportedPlugIn = "RmExceptionLibraryUnsupportedPlugIn";

		// Token: 0x04000ECB RID: 3787
		internal const string RmExceptionBindRevocationListStale = "RmExceptionBindRevocationListStale";

		// Token: 0x04000ECC RID: 3788
		internal const string RmExceptionBindNoApplicableRevocationList = "RmExceptionBindNoApplicableRevocationList";

		// Token: 0x04000ECD RID: 3789
		internal const string RmExceptionInvalidHandle = "RmExceptionInvalidHandle";

		// Token: 0x04000ECE RID: 3790
		internal const string RmExceptionBindIntervalTimeViolated = "RmExceptionBindIntervalTimeViolated";

		// Token: 0x04000ECF RID: 3791
		internal const string RmExceptionBindNoSatisfiedRightsGroup = "RmExceptionBindNoSatisfiedRightsGroup";

		// Token: 0x04000ED0 RID: 3792
		internal const string RmExceptionBindSpecifiedWorkMissing = "RmExceptionBindSpecifiedWorkMissing";

		// Token: 0x04000ED1 RID: 3793
		internal const string RmExceptionNoMoreData = "RmExceptionNoMoreData";

		// Token: 0x04000ED2 RID: 3794
		internal const string RmExceptionLicenseAcquisitionFailed = "RmExceptionLicenseAcquisitionFailed";

		// Token: 0x04000ED3 RID: 3795
		internal const string RmExceptionIdMismatch = "RmExceptionIdMismatch";

		// Token: 0x04000ED4 RID: 3796
		internal const string RmExceptionTooManyCertificates = "RmExceptionTooManyCertificates";

		// Token: 0x04000ED5 RID: 3797
		internal const string RmExceptionNoDistributionPointUrlFound = "RmExceptionNoDistributionPointUrlFound";

		// Token: 0x04000ED6 RID: 3798
		internal const string RmExceptionAlreadyInProgress = "RmExceptionAlreadyInProgress";

		// Token: 0x04000ED7 RID: 3799
		internal const string RmExceptionGroupIdentityNotSet = "RmExceptionGroupIdentityNotSet";

		// Token: 0x04000ED8 RID: 3800
		internal const string RmExceptionRecordNotFound = "RmExceptionRecordNotFound";

		// Token: 0x04000ED9 RID: 3801
		internal const string RmExceptionNoConnect = "RmExceptionNoConnect";

		// Token: 0x04000EDA RID: 3802
		internal const string RmExceptionNoLicense = "RmExceptionNoLicense";

		// Token: 0x04000EDB RID: 3803
		internal const string RmExceptionNeedsMachineActivation = "RmExceptionNeedsMachineActivation";

		// Token: 0x04000EDC RID: 3804
		internal const string RmExceptionNeedsGroupIdentityActivation = "RmExceptionNeedsGroupIdentityActivation";

		// Token: 0x04000EDD RID: 3805
		internal const string RmExceptionActivationFailed = "RmExceptionActivationFailed";

		// Token: 0x04000EDE RID: 3806
		internal const string RmExceptionAborted = "RmExceptionAborted";

		// Token: 0x04000EDF RID: 3807
		internal const string RmExceptionOutOfQuota = "RmExceptionOutOfQuota";

		// Token: 0x04000EE0 RID: 3808
		internal const string RmExceptionAuthenticationFailed = "RmExceptionAuthenticationFailed";

		// Token: 0x04000EE1 RID: 3809
		internal const string RmExceptionServerError = "RmExceptionServerError";

		// Token: 0x04000EE2 RID: 3810
		internal const string RmExceptionInstallationFailed = "RmExceptionInstallationFailed";

		// Token: 0x04000EE3 RID: 3811
		internal const string RmExceptionHidCorrupted = "RmExceptionHidCorrupted";

		// Token: 0x04000EE4 RID: 3812
		internal const string RmExceptionInvalidServerResponse = "RmExceptionInvalidServerResponse";

		// Token: 0x04000EE5 RID: 3813
		internal const string RmExceptionServiceNotFound = "RmExceptionServiceNotFound";

		// Token: 0x04000EE6 RID: 3814
		internal const string RmExceptionUseDefault = "RmExceptionUseDefault";

		// Token: 0x04000EE7 RID: 3815
		internal const string RmExceptionServerNotFound = "RmExceptionServerNotFound";

		// Token: 0x04000EE8 RID: 3816
		internal const string RmExceptionInvalidEmail = "RmExceptionInvalidEmail";

		// Token: 0x04000EE9 RID: 3817
		internal const string RmExceptionValidityTimeViolation = "RmExceptionValidityTimeViolation";

		// Token: 0x04000EEA RID: 3818
		internal const string RmExceptionOutdatedModule = "RmExceptionOutdatedModule";

		// Token: 0x04000EEB RID: 3819
		internal const string RmExceptionServiceMoved = "RmExceptionServiceMoved";

		// Token: 0x04000EEC RID: 3820
		internal const string RmExceptionServiceGone = "RmExceptionServiceGone";

		// Token: 0x04000EED RID: 3821
		internal const string RmExceptionAdEntryNotFound = "RmExceptionAdEntryNotFound";

		// Token: 0x04000EEE RID: 3822
		internal const string RmExceptionNotAChain = "RmExceptionNotAChain";

		// Token: 0x04000EEF RID: 3823
		internal const string RmExceptionRequestDenied = "RmExceptionRequestDenied";

		// Token: 0x04000EF0 RID: 3824
		internal const string RmExceptionNotSet = "RmExceptionNotSet";

		// Token: 0x04000EF1 RID: 3825
		internal const string RmExceptionMetadataNotSet = "RmExceptionMetadataNotSet";

		// Token: 0x04000EF2 RID: 3826
		internal const string RmExceptionRevocationInfoNotSet = "RmExceptionRevocationInfoNotSet";

		// Token: 0x04000EF3 RID: 3827
		internal const string RmExceptionInvalidTimeInfo = "RmExceptionInvalidTimeInfo";

		// Token: 0x04000EF4 RID: 3828
		internal const string RmExceptionRightNotSet = "RmExceptionRightNotSet";

		// Token: 0x04000EF5 RID: 3829
		internal const string RmExceptionLicenseBindingToWindowsIdentityFailed = "RmExceptionLicenseBindingToWindowsIdentityFailed";

		// Token: 0x04000EF6 RID: 3830
		internal const string RmExceptionInvalidIssuanceLicenseTemplate = "RmExceptionInvalidIssuanceLicenseTemplate";

		// Token: 0x04000EF7 RID: 3831
		internal const string RmExceptionInvalidKeyLength = "RmExceptionInvalidKeyLength";

		// Token: 0x04000EF8 RID: 3832
		internal const string RmExceptionExpiredOfficialIssuanceLicenseTemplate = "RmExceptionExpiredOfficialIssuanceLicenseTemplate";

		// Token: 0x04000EF9 RID: 3833
		internal const string RmExceptionInvalidClientLicensorCertificate = "RmExceptionInvalidClientLicensorCertificate";

		// Token: 0x04000EFA RID: 3834
		internal const string RmExceptionHidInvalid = "RmExceptionHidInvalid";

		// Token: 0x04000EFB RID: 3835
		internal const string RmExceptionEmailNotVerified = "RmExceptionEmailNotVerified";

		// Token: 0x04000EFC RID: 3836
		internal const string RmExceptionDebuggerDetected = "RmExceptionDebuggerDetected";

		// Token: 0x04000EFD RID: 3837
		internal const string RmExceptionInvalidLockboxType = "RmExceptionInvalidLockboxType";

		// Token: 0x04000EFE RID: 3838
		internal const string RmExceptionInvalidLockboxPath = "RmExceptionInvalidLockboxPath";

		// Token: 0x04000EFF RID: 3839
		internal const string RmExceptionInvalidRegistryPath = "RmExceptionInvalidRegistryPath";

		// Token: 0x04000F00 RID: 3840
		internal const string RmExceptionNoAesCryptoProvider = "RmExceptionNoAesCryptoProvider";

		// Token: 0x04000F01 RID: 3841
		internal const string RmExceptionGlobalOptionAlreadySet = "RmExceptionGlobalOptionAlreadySet";

		// Token: 0x04000F02 RID: 3842
		internal const string RmExceptionOwnerLicenseNotFound = "RmExceptionOwnerLicenseNotFound";

		// Token: 0x04000F03 RID: 3843
		internal const string ZipZeroSizeFileIsNotValidArchive = "ZipZeroSizeFileIsNotValidArchive";

		// Token: 0x04000F04 RID: 3844
		internal const string CanNotWriteInReadOnlyMode = "CanNotWriteInReadOnlyMode";

		// Token: 0x04000F05 RID: 3845
		internal const string CanNotReadInWriteOnlyMode = "CanNotReadInWriteOnlyMode";

		// Token: 0x04000F06 RID: 3846
		internal const string CanNotReadWriteInReadOnlyWriteOnlyMode = "CanNotReadWriteInReadOnlyWriteOnlyMode";

		// Token: 0x04000F07 RID: 3847
		internal const string AttemptedToCreateDuplicateFileName = "AttemptedToCreateDuplicateFileName";

		// Token: 0x04000F08 RID: 3848
		internal const string FileDoesNotExists = "FileDoesNotExists";

		// Token: 0x04000F09 RID: 3849
		internal const string TruncateAppendModesNotSupported = "TruncateAppendModesNotSupported";

		// Token: 0x04000F0A RID: 3850
		internal const string OnlyFileShareReadAndFileShareNoneSupported = "OnlyFileShareReadAndFileShareNoneSupported";

		// Token: 0x04000F0B RID: 3851
		internal const string CanNotReadDataFromStreamWhichDoesNotSupportReading = "CanNotReadDataFromStreamWhichDoesNotSupportReading";

		// Token: 0x04000F0C RID: 3852
		internal const string CanNotWriteDataToStreamWhichDoesNotSupportWriting = "CanNotWriteDataToStreamWhichDoesNotSupportWriting";

		// Token: 0x04000F0D RID: 3853
		internal const string CanNotOperateOnStreamWhichDoesNotSupportSeeking = "CanNotOperateOnStreamWhichDoesNotSupportSeeking";

		// Token: 0x04000F0E RID: 3854
		internal const string UnsupportedCombinationOfModeAccessShareStreaming = "UnsupportedCombinationOfModeAccessShareStreaming";

		// Token: 0x04000F0F RID: 3855
		internal const string CorruptedData = "CorruptedData";

		// Token: 0x04000F10 RID: 3856
		internal const string NotSupportedMultiDisk = "NotSupportedMultiDisk";

		// Token: 0x04000F11 RID: 3857
		internal const string ZipArchiveDisposed = "ZipArchiveDisposed";

		// Token: 0x04000F12 RID: 3858
		internal const string ZipFileItemDisposed = "ZipFileItemDisposed";

		// Token: 0x04000F13 RID: 3859
		internal const string NotSupportedVersionNeededToExtract = "NotSupportedVersionNeededToExtract";

		// Token: 0x04000F14 RID: 3860
		internal const string Zip64StructuresTooLarge = "Zip64StructuresTooLarge";

		// Token: 0x04000F15 RID: 3861
		internal const string ZipNotSupportedEncryptedArchive = "ZipNotSupportedEncryptedArchive";

		// Token: 0x04000F16 RID: 3862
		internal const string ZipNotSupportedSignedArchive = "ZipNotSupportedSignedArchive";

		// Token: 0x04000F17 RID: 3863
		internal const string ZipNotSupportedCompressionMethod = "ZipNotSupportedCompressionMethod";

		// Token: 0x04000F18 RID: 3864
		internal const string CompressLengthMismatch = "CompressLengthMismatch";

		// Token: 0x04000F19 RID: 3865
		internal const string CreateNewOnNonEmptyStream = "CreateNewOnNonEmptyStream";

		// Token: 0x04000F1A RID: 3866
		internal const string PartDoesNotExist = "PartDoesNotExist";

		// Token: 0x04000F1B RID: 3867
		internal const string PartAlreadyExists = "PartAlreadyExists";

		// Token: 0x04000F1C RID: 3868
		internal const string PartNamePrefixExists = "PartNamePrefixExists";

		// Token: 0x04000F1D RID: 3869
		internal const string IncompatibleModeOrAccess = "IncompatibleModeOrAccess";

		// Token: 0x04000F1E RID: 3870
		internal const string URIShouldNotBeAbsolute = "URIShouldNotBeAbsolute";

		// Token: 0x04000F1F RID: 3871
		internal const string UriShouldBeAbsolute = "UriShouldBeAbsolute";

		// Token: 0x04000F20 RID: 3872
		internal const string ContainerAndPartModeIncompatible = "ContainerAndPartModeIncompatible";

		// Token: 0x04000F21 RID: 3873
		internal const string UnsupportedCombinationOfModeAccess = "UnsupportedCombinationOfModeAccess";

		// Token: 0x04000F22 RID: 3874
		internal const string NullStreamReturned = "NullStreamReturned";

		// Token: 0x04000F23 RID: 3875
		internal const string ObjectDisposed = "ObjectDisposed";

		// Token: 0x04000F24 RID: 3876
		internal const string ReadOnlyStream = "ReadOnlyStream";

		// Token: 0x04000F25 RID: 3877
		internal const string WriteOnlyStream = "WriteOnlyStream";

		// Token: 0x04000F26 RID: 3878
		internal const string ParentContainerClosed = "ParentContainerClosed";

		// Token: 0x04000F27 RID: 3879
		internal const string PackagePartDeleted = "PackagePartDeleted";

		// Token: 0x04000F28 RID: 3880
		internal const string RelationshipToRelationshipIllegal = "RelationshipToRelationshipIllegal";

		// Token: 0x04000F29 RID: 3881
		internal const string RelationshipPartsCannotHaveRelationships = "RelationshipPartsCannotHaveRelationships";

		// Token: 0x04000F2A RID: 3882
		internal const string RelationshipPartIncorrectContentType = "RelationshipPartIncorrectContentType";

		// Token: 0x04000F2B RID: 3883
		internal const string PackageRelationshipDoesNotExist = "PackageRelationshipDoesNotExist";

		// Token: 0x04000F2C RID: 3884
		internal const string PackagePartRelationshipDoesNotExist = "PackagePartRelationshipDoesNotExist";

		// Token: 0x04000F2D RID: 3885
		internal const string RelationshipTargetMustBeRelative = "RelationshipTargetMustBeRelative";

		// Token: 0x04000F2E RID: 3886
		internal const string RequiredRelationshipAttributeMissing = "RequiredRelationshipAttributeMissing";

		// Token: 0x04000F2F RID: 3887
		internal const string RelationshipTagDoesntMatchSchema = "RelationshipTagDoesntMatchSchema";

		// Token: 0x04000F30 RID: 3888
		internal const string RelationshipsTagHasExtraAttributes = "RelationshipsTagHasExtraAttributes";

		// Token: 0x04000F31 RID: 3889
		internal const string UnknownTagEncountered = "UnknownTagEncountered";

		// Token: 0x04000F32 RID: 3890
		internal const string ExpectedRelationshipsElementTag = "ExpectedRelationshipsElementTag";

		// Token: 0x04000F33 RID: 3891
		internal const string InvalidXmlBaseAttributePresent = "InvalidXmlBaseAttributePresent";

		// Token: 0x04000F34 RID: 3892
		internal const string NotAUniqueRelationshipId = "NotAUniqueRelationshipId";

		// Token: 0x04000F35 RID: 3893
		internal const string NotAValidXmlIdString = "NotAValidXmlIdString";

		// Token: 0x04000F36 RID: 3894
		internal const string InvalidValueForTheAttribute = "InvalidValueForTheAttribute";

		// Token: 0x04000F37 RID: 3895
		internal const string InvalidRelationshipType = "InvalidRelationshipType";

		// Token: 0x04000F38 RID: 3896
		internal const string PartUriShouldStartWithForwardSlash = "PartUriShouldStartWithForwardSlash";

		// Token: 0x04000F39 RID: 3897
		internal const string PartUriShouldNotEndWithForwardSlash = "PartUriShouldNotEndWithForwardSlash";

		// Token: 0x04000F3A RID: 3898
		internal const string UriShouldBePackScheme = "UriShouldBePackScheme";

		// Token: 0x04000F3B RID: 3899
		internal const string PartUriIsEmpty = "PartUriIsEmpty";

		// Token: 0x04000F3C RID: 3900
		internal const string InvalidPartUri = "InvalidPartUri";

		// Token: 0x04000F3D RID: 3901
		internal const string RelationshipPartUriNotExpected = "RelationshipPartUriNotExpected";

		// Token: 0x04000F3E RID: 3902
		internal const string RelationshipPartUriExpected = "RelationshipPartUriExpected";

		// Token: 0x04000F3F RID: 3903
		internal const string NotAValidRelationshipPartUri = "NotAValidRelationshipPartUri";

		// Token: 0x04000F40 RID: 3904
		internal const string FragmentMustStartWithHash = "FragmentMustStartWithHash";

		// Token: 0x04000F41 RID: 3905
		internal const string PartUriCannotHaveAFragment = "PartUriCannotHaveAFragment";

		// Token: 0x04000F42 RID: 3906
		internal const string PartUriShouldNotStartWithTwoForwardSlashes = "PartUriShouldNotStartWithTwoForwardSlashes";

		// Token: 0x04000F43 RID: 3907
		internal const string InnerPackageUriHasFragment = "InnerPackageUriHasFragment";

		// Token: 0x04000F44 RID: 3908
		internal const string StreamObjectDisposed = "StreamObjectDisposed";

		// Token: 0x04000F45 RID: 3909
		internal const string NullContentTypeProvided = "NullContentTypeProvided";

		// Token: 0x04000F46 RID: 3910
		internal const string GetContentTypeCoreNotImplemented = "GetContentTypeCoreNotImplemented";

		// Token: 0x04000F47 RID: 3911
		internal const string RequiredAttributeMissing = "RequiredAttributeMissing";

		// Token: 0x04000F48 RID: 3912
		internal const string RequiredAttributeEmpty = "RequiredAttributeEmpty";

		// Token: 0x04000F49 RID: 3913
		internal const string TypesTagHasExtraAttributes = "TypesTagHasExtraAttributes";

		// Token: 0x04000F4A RID: 3914
		internal const string TypesElementExpected = "TypesElementExpected";

		// Token: 0x04000F4B RID: 3915
		internal const string TypesXmlDoesNotMatchSchema = "TypesXmlDoesNotMatchSchema";

		// Token: 0x04000F4C RID: 3916
		internal const string DefaultTagDoesNotMatchSchema = "DefaultTagDoesNotMatchSchema";

		// Token: 0x04000F4D RID: 3917
		internal const string OverrideTagDoesNotMatchSchema = "OverrideTagDoesNotMatchSchema";

		// Token: 0x04000F4E RID: 3918
		internal const string ElementIsNotEmptyElement = "ElementIsNotEmptyElement";

		// Token: 0x04000F4F RID: 3919
		internal const string BadPackageFormat = "BadPackageFormat";

		// Token: 0x04000F50 RID: 3920
		internal const string StreamingModeNotSupportedForConsumption = "StreamingModeNotSupportedForConsumption";

		// Token: 0x04000F51 RID: 3921
		internal const string StreamingPackageProductionImpliesWriteOnlyAccess = "StreamingPackageProductionImpliesWriteOnlyAccess";

		// Token: 0x04000F52 RID: 3922
		internal const string StreamingPackageProductionRequiresSingleWriter = "StreamingPackageProductionRequiresSingleWriter";

		// Token: 0x04000F53 RID: 3923
		internal const string MethodAvailableOnlyInStreamingCreation = "MethodAvailableOnlyInStreamingCreation";

		// Token: 0x04000F54 RID: 3924
		internal const string OperationIsNotSupportedInStreamingProduction = "OperationIsNotSupportedInStreamingProduction";

		// Token: 0x04000F55 RID: 3925
		internal const string OnlyWriteOperationsAreSupportedInStreamingCreation = "OnlyWriteOperationsAreSupportedInStreamingCreation";

		// Token: 0x04000F56 RID: 3926
		internal const string OperationViolatesWriteOnceSemantics = "OperationViolatesWriteOnceSemantics";

		// Token: 0x04000F57 RID: 3927
		internal const string OnlyStreamingProductionIsSupported = "OnlyStreamingProductionIsSupported";

		// Token: 0x04000F58 RID: 3928
		internal const string IOBufferOverflow = "IOBufferOverflow";

		// Token: 0x04000F59 RID: 3929
		internal const string StreamDoesNotSupportWrite = "StreamDoesNotSupportWrite";

		// Token: 0x04000F5A RID: 3930
		internal const string MoreThanOneMetadataRelationships = "MoreThanOneMetadataRelationships";

		// Token: 0x04000F5B RID: 3931
		internal const string NoExternalTargetForMetadataRelationship = "NoExternalTargetForMetadataRelationship";

		// Token: 0x04000F5C RID: 3932
		internal const string CorePropertiesElementExpected = "CorePropertiesElementExpected";

		// Token: 0x04000F5D RID: 3933
		internal const string NoStructuredContentInsideProperties = "NoStructuredContentInsideProperties";

		// Token: 0x04000F5E RID: 3934
		internal const string UnknownNamespaceInCorePropertiesPart = "UnknownNamespaceInCorePropertiesPart";

		// Token: 0x04000F5F RID: 3935
		internal const string InvalidPropertyNameInCorePropertiesPart = "InvalidPropertyNameInCorePropertiesPart";

		// Token: 0x04000F60 RID: 3936
		internal const string PropertyStartTagExpected = "PropertyStartTagExpected";

		// Token: 0x04000F61 RID: 3937
		internal const string XsdDateTimeExpected = "XsdDateTimeExpected";

		// Token: 0x04000F62 RID: 3938
		internal const string DanglingMetadataRelationship = "DanglingMetadataRelationship";

		// Token: 0x04000F63 RID: 3939
		internal const string WrongContentTypeForPropertyPart = "WrongContentTypeForPropertyPart";

		// Token: 0x04000F64 RID: 3940
		internal const string PropertyWrongNumbOfAttribsDefinedOn = "PropertyWrongNumbOfAttribsDefinedOn";

		// Token: 0x04000F65 RID: 3941
		internal const string UnknownDCDateTimeXsiType = "UnknownDCDateTimeXsiType";

		// Token: 0x04000F66 RID: 3942
		internal const string DuplicateCorePropertyName = "DuplicateCorePropertyName";

		// Token: 0x04000F67 RID: 3943
		internal const string StorageBasedPackagePropertiesDiposed = "StorageBasedPackagePropertiesDiposed";

		// Token: 0x04000F68 RID: 3944
		internal const string EncodingNotSupported = "EncodingNotSupported";

		// Token: 0x04000F69 RID: 3945
		internal const string DuplicatePiecesFound = "DuplicatePiecesFound";

		// Token: 0x04000F6A RID: 3946
		internal const string PieceDoesNotExist = "PieceDoesNotExist";

		// Token: 0x04000F6B RID: 3947
		internal const string ServiceTypeAlreadyAdded = "ServiceTypeAlreadyAdded";

		// Token: 0x04000F6C RID: 3948
		internal const string QualifiedNameHasWrongFormat = "QualifiedNameHasWrongFormat";

		// Token: 0x04000F6D RID: 3949
		internal const string ParserAttributeArgsHigh = "ParserAttributeArgsHigh";

		// Token: 0x04000F6E RID: 3950
		internal const string ParserAttributeArgsLow = "ParserAttributeArgsLow";

		// Token: 0x04000F6F RID: 3951
		internal const string ParserAssemblyLoadVersionMismatch = "ParserAssemblyLoadVersionMismatch";

		// Token: 0x04000F70 RID: 3952
		internal const string ToStringNull = "ToStringNull";

		// Token: 0x04000F71 RID: 3953
		internal const string ConvertToException = "ConvertToException";

		// Token: 0x04000F72 RID: 3954
		internal const string ConvertFromException = "ConvertFromException";

		// Token: 0x04000F73 RID: 3955
		internal const string SortDescriptionPropertyNameCannotBeEmpty = "SortDescriptionPropertyNameCannotBeEmpty";

		// Token: 0x04000F74 RID: 3956
		internal const string CannotChangeAfterSealed = "CannotChangeAfterSealed";

		// Token: 0x04000F75 RID: 3957
		internal const string BadPropertyForGroup = "BadPropertyForGroup";

		// Token: 0x04000F76 RID: 3958
		internal const string CurrentChangingCannotBeCanceled = "CurrentChangingCannotBeCanceled";

		// Token: 0x04000F77 RID: 3959
		internal const string NotSupported_ReadOnlyCollection = "NotSupported_ReadOnlyCollection";

		// Token: 0x04000F78 RID: 3960
		internal const string Arg_RankMultiDimNotSupported = "Arg_RankMultiDimNotSupported";

		// Token: 0x04000F79 RID: 3961
		internal const string Arg_NonZeroLowerBound = "Arg_NonZeroLowerBound";

		// Token: 0x04000F7A RID: 3962
		internal const string ArgumentOutOfRange_NeedNonNegNum = "ArgumentOutOfRange_NeedNonNegNum";

		// Token: 0x04000F7B RID: 3963
		internal const string Arg_ArrayPlusOffTooSmall = "Arg_ArrayPlusOffTooSmall";

		// Token: 0x04000F7C RID: 3964
		internal const string Argument_InvalidArrayType = "Argument_InvalidArrayType";

		// Token: 0x04000F7D RID: 3965
		internal const string ReachOutOfRange = "ReachOutOfRange";

		// Token: 0x04000F7E RID: 3966
		internal const string InvalidPermissionState = "InvalidPermissionState";

		// Token: 0x04000F7F RID: 3967
		internal const string TargetNotWebBrowserPermissionLevel = "TargetNotWebBrowserPermissionLevel";

		// Token: 0x04000F80 RID: 3968
		internal const string TargetNotMediaPermissionLevel = "TargetNotMediaPermissionLevel";

		// Token: 0x04000F81 RID: 3969
		internal const string BadXml = "BadXml";

		// Token: 0x04000F82 RID: 3970
		internal const string InvalidPermissionLevel = "InvalidPermissionLevel";

		// Token: 0x04000F83 RID: 3971
		internal const string XCRChoiceOnlyInAC = "XCRChoiceOnlyInAC";

		// Token: 0x04000F84 RID: 3972
		internal const string XCRChoiceAfterFallback = "XCRChoiceAfterFallback";

		// Token: 0x04000F85 RID: 3973
		internal const string XCRRequiresAttribNotFound = "XCRRequiresAttribNotFound";

		// Token: 0x04000F86 RID: 3974
		internal const string XCRInvalidRequiresAttribute = "XCRInvalidRequiresAttribute";

		// Token: 0x04000F87 RID: 3975
		internal const string XCRFallbackOnlyInAC = "XCRFallbackOnlyInAC";

		// Token: 0x04000F88 RID: 3976
		internal const string XCRChoiceNotFound = "XCRChoiceNotFound";

		// Token: 0x04000F89 RID: 3977
		internal const string XCRMultipleFallbackFound = "XCRMultipleFallbackFound";

		// Token: 0x04000F8A RID: 3978
		internal const string XCRInvalidAttribInElement = "XCRInvalidAttribInElement";

		// Token: 0x04000F8B RID: 3979
		internal const string XCRUnknownCompatElement = "XCRUnknownCompatElement";

		// Token: 0x04000F8C RID: 3980
		internal const string XCRInvalidACChild = "XCRInvalidACChild";

		// Token: 0x04000F8D RID: 3981
		internal const string XCRInvalidFormat = "XCRInvalidFormat";

		// Token: 0x04000F8E RID: 3982
		internal const string XCRUndefinedPrefix = "XCRUndefinedPrefix";

		// Token: 0x04000F8F RID: 3983
		internal const string XCRUnknownCompatAttrib = "XCRUnknownCompatAttrib";

		// Token: 0x04000F90 RID: 3984
		internal const string XCRNSProcessContentNotIgnorable = "XCRNSProcessContentNotIgnorable";

		// Token: 0x04000F91 RID: 3985
		internal const string XCRDuplicateProcessContent = "XCRDuplicateProcessContent";

		// Token: 0x04000F92 RID: 3986
		internal const string XCRInvalidProcessContent = "XCRInvalidProcessContent";

		// Token: 0x04000F93 RID: 3987
		internal const string XCRDuplicateWildcardProcessContent = "XCRDuplicateWildcardProcessContent";

		// Token: 0x04000F94 RID: 3988
		internal const string XCRMustUnderstandFailed = "XCRMustUnderstandFailed";

		// Token: 0x04000F95 RID: 3989
		internal const string XCRNSPreserveNotIgnorable = "XCRNSPreserveNotIgnorable";

		// Token: 0x04000F96 RID: 3990
		internal const string XCRDuplicatePreserve = "XCRDuplicatePreserve";

		// Token: 0x04000F97 RID: 3991
		internal const string XCRInvalidPreserve = "XCRInvalidPreserve";

		// Token: 0x04000F98 RID: 3992
		internal const string XCRDuplicateWildcardPreserve = "XCRDuplicateWildcardPreserve";

		// Token: 0x04000F99 RID: 3993
		internal const string XCRInvalidXMLName = "XCRInvalidXMLName";

		// Token: 0x04000F9A RID: 3994
		internal const string XCRCompatCycle = "XCRCompatCycle";

		// Token: 0x04000F9B RID: 3995
		internal const string EventNotFound = "EventNotFound";

		// Token: 0x04000F9C RID: 3996
		internal const string ListenerDidNotHandleEvent = "ListenerDidNotHandleEvent";

		// Token: 0x04000F9D RID: 3997
		internal const string ListenerDidNotHandleEventDetail = "ListenerDidNotHandleEventDetail";

		// Token: 0x04000F9E RID: 3998
		internal const string NoMulticastHandlers = "NoMulticastHandlers";

		// Token: 0x04000F9F RID: 3999
		internal const string InvariantFailure = "InvariantFailure";

		// Token: 0x04000FA0 RID: 4000
		internal const string ContentTypeCannotHaveLeadingTrailingLWS = "ContentTypeCannotHaveLeadingTrailingLWS";

		// Token: 0x04000FA1 RID: 4001
		internal const string InvalidTypeSubType = "InvalidTypeSubType";

		// Token: 0x04000FA2 RID: 4002
		internal const string ExpectingParameterValuePairs = "ExpectingParameterValuePairs";

		// Token: 0x04000FA3 RID: 4003
		internal const string InvalidParameterValuePair = "InvalidParameterValuePair";

		// Token: 0x04000FA4 RID: 4004
		internal const string InvalidToken = "InvalidToken";

		// Token: 0x04000FA5 RID: 4005
		internal const string InvalidParameterValue = "InvalidParameterValue";

		// Token: 0x04000FA6 RID: 4006
		internal const string InvalidLinearWhiteSpaceCharacter = "InvalidLinearWhiteSpaceCharacter";

		// Token: 0x04000FA7 RID: 4007
		internal const string ExpectingSemicolon = "ExpectingSemicolon";

		// Token: 0x04000FA8 RID: 4008
		internal const string HwndSubclassMultipleAttach = "HwndSubclassMultipleAttach";

		// Token: 0x04000FA9 RID: 4009
		internal const string UnableToLocateResource = "UnableToLocateResource";

		// Token: 0x04000FAA RID: 4010
		internal const string SplashScreenIsLoading = "SplashScreenIsLoading";

		// Token: 0x04000FAB RID: 4011
		internal const string NameScopeNameNotEmptyString = "NameScopeNameNotEmptyString";

		// Token: 0x04000FAC RID: 4012
		internal const string NameScopeNameNotFound = "NameScopeNameNotFound";

		// Token: 0x04000FAD RID: 4013
		internal const string NameScopeDuplicateNamesNotAllowed = "NameScopeDuplicateNamesNotAllowed";

		// Token: 0x04000FAE RID: 4014
		internal const string NameScopeNotFound = "NameScopeNotFound";

		// Token: 0x04000FAF RID: 4015
		internal const string NameScopeInvalidIdentifierName = "NameScopeInvalidIdentifierName";

		// Token: 0x04000FB0 RID: 4016
		internal const string NoDependencyProperty = "NoDependencyProperty";

		// Token: 0x04000FB1 RID: 4017
		internal const string MarkupExtensionArrayType = "MarkupExtensionArrayType";

		// Token: 0x04000FB2 RID: 4018
		internal const string MarkupExtensionArrayBadType = "MarkupExtensionArrayBadType";

		// Token: 0x04000FB3 RID: 4019
		internal const string MarkupExtensionNoContext = "MarkupExtensionNoContext";

		// Token: 0x04000FB4 RID: 4020
		internal const string MarkupExtensionBadStatic = "MarkupExtensionBadStatic";

		// Token: 0x04000FB5 RID: 4021
		internal const string MarkupExtensionStaticMember = "MarkupExtensionStaticMember";

		// Token: 0x04000FB6 RID: 4022
		internal const string MarkupExtensionTypeName = "MarkupExtensionTypeName";

		// Token: 0x04000FB7 RID: 4023
		internal const string MarkupExtensionTypeNameBad = "MarkupExtensionTypeNameBad";

		// Token: 0x04000FB8 RID: 4024
		internal const string MustBeOfType = "MustBeOfType";

		// Token: 0x04000FB9 RID: 4025
		internal const string Verify_ApartmentState = "Verify_ApartmentState";

		// Token: 0x04000FBA RID: 4026
		internal const string Verify_NeitherNullNorEmpty = "Verify_NeitherNullNorEmpty";

		// Token: 0x04000FBB RID: 4027
		internal const string Verify_AreNotEqual = "Verify_AreNotEqual";

		// Token: 0x04000FBC RID: 4028
		internal const string Verify_FileExists = "Verify_FileExists";

		// Token: 0x04000FBD RID: 4029
		internal const string InvalidEvent = "InvalidEvent";

		// Token: 0x04000FBE RID: 4030
		internal const string CompatibilityPreferencesSealed = "CompatibilityPreferencesSealed";

		// Token: 0x04000FBF RID: 4031
		internal const string CombinationOfAccessibilitySwitchesNotSupported = "CombinationOfAccessibilitySwitchesNotSupported";

		// Token: 0x04000FC0 RID: 4032
		internal const string AccessibilitySwitchDependencyNotSatisfied = "AccessibilitySwitchDependencyNotSatisfied";

		// Token: 0x04000FC1 RID: 4033
		internal const string TokenizerHelperExtraDataEncountered = "TokenizerHelperExtraDataEncountered";

		// Token: 0x04000FC2 RID: 4034
		internal const string TokenizerHelperPrematureStringTermination = "TokenizerHelperPrematureStringTermination";

		// Token: 0x04000FC3 RID: 4035
		internal const string TokenizerHelperMissingEndQuote = "TokenizerHelperMissingEndQuote";

		// Token: 0x04000FC4 RID: 4036
		internal const string TokenizerHelperEmptyToken = "TokenizerHelperEmptyToken";

		// Token: 0x04000FC5 RID: 4037
		internal const string Enumerator_VerifyContext = "Enumerator_VerifyContext";

		// Token: 0x04000FC6 RID: 4038
		internal const string InvalidPermissionStateValue = "InvalidPermissionStateValue";

		// Token: 0x04000FC7 RID: 4039
		internal const string InvalidPermissionType = "InvalidPermissionType";

		// Token: 0x04000FC8 RID: 4040
		internal const string StringEmpty = "StringEmpty";

		// Token: 0x04000FC9 RID: 4041
		internal const string ParameterCannotBeNegative = "ParameterCannotBeNegative";

		// Token: 0x04000FCA RID: 4042
		internal const string Freezable_CantBeFrozen = "Freezable_CantBeFrozen";

		// Token: 0x04000FCB RID: 4043
		internal const string TypeMetadataCannotChangeAfterUse = "TypeMetadataCannotChangeAfterUse";

		// Token: 0x04000FCC RID: 4044
		internal const string Enum_Invalid = "Enum_Invalid";

		// Token: 0x04000FCD RID: 4045
		internal const string CannotConvertStringToType = "CannotConvertStringToType";

		// Token: 0x04000FCE RID: 4046
		internal const string CannotModifyReadOnlyContainer = "CannotModifyReadOnlyContainer";

		// Token: 0x04000FCF RID: 4047
		internal const string CannotRetrievePartsOfWriteOnlyContainer = "CannotRetrievePartsOfWriteOnlyContainer";

		// Token: 0x04000FD0 RID: 4048
		internal const string FileFormatExceptionWithFileName = "FileFormatExceptionWithFileName";

		// Token: 0x04000FD1 RID: 4049
		internal const string FileFormatException = "FileFormatException";

		// Token: 0x04000FD2 RID: 4050
		internal const string Cryptography_InvalidHandle = "Cryptography_InvalidHandle";

		// Token: 0x04000FD3 RID: 4051
		internal const string WpfDllConsistencyErrorData = "WpfDllConsistencyErrorData";

		// Token: 0x04000FD4 RID: 4052
		internal const string WpfDllConsistencyErrorHeader = "WpfDllConsistencyErrorHeader";
	}
}
