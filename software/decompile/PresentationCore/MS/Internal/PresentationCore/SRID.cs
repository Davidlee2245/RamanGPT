using System;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;
using FxResources.PresentationCore;

namespace MS.Internal.PresentationCore
{
	// Token: 0x02000389 RID: 905
	internal static class SRID
	{
		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x0600251F RID: 9503 RVA: 0x00107854 File Offset: 0x00105E54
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

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x06002520 RID: 9504 RVA: 0x00107874 File Offset: 0x00105E74
		// (set) Token: 0x06002521 RID: 9505 RVA: 0x0010787B File Offset: 0x00105E7B
		internal static CultureInfo Culture { get; set; }

		// Token: 0x06002522 RID: 9506 RVA: 0x00107883 File Offset: 0x00105E83
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static string GetResourceString(string resourceKey, string defaultValue = null)
		{
			return SRID.ResourceManager.GetString(resourceKey, SRID.Culture);
		}

		// Token: 0x04001870 RID: 6256
		private static ResourceManager s_resourceManager;

		// Token: 0x04001872 RID: 6258
		internal const string AccessKeyManager_NotAUnicodeCharacter = "AccessKeyManager_NotAUnicodeCharacter";

		// Token: 0x04001873 RID: 6259
		internal const string AcquireBreakRecordFailure = "AcquireBreakRecordFailure";

		// Token: 0x04001874 RID: 6260
		internal const string AcquirePenaltyModuleFailure = "AcquirePenaltyModuleFailure";

		// Token: 0x04001875 RID: 6261
		internal const string AddText_Invalid = "AddText_Invalid";

		// Token: 0x04001876 RID: 6262
		internal const string AllGesturesMustExistAlone = "AllGesturesMustExistAlone";

		// Token: 0x04001877 RID: 6263
		internal const string Animation_AnimationTimelineTypeMismatch = "Animation_AnimationTimelineTypeMismatch";

		// Token: 0x04001878 RID: 6264
		internal const string Animation_CalculatedValueIsInvalidForProperty = "Animation_CalculatedValueIsInvalidForProperty";

		// Token: 0x04001879 RID: 6265
		internal const string Animation_ChildMustBeKeyFrame = "Animation_ChildMustBeKeyFrame";

		// Token: 0x0400187A RID: 6266
		internal const string Animation_ChildTypeMismatch = "Animation_ChildTypeMismatch";

		// Token: 0x0400187B RID: 6267
		internal const string Animation_DependencyPropertyIsNotAnimatable = "Animation_DependencyPropertyIsNotAnimatable";

		// Token: 0x0400187C RID: 6268
		internal const string Animation_Exception = "Animation_Exception";

		// Token: 0x0400187D RID: 6269
		internal const string Animation_InvalidBaseValue = "Animation_InvalidBaseValue";

		// Token: 0x0400187E RID: 6270
		internal const string Animation_InvalidResolvedKeyTimes = "Animation_InvalidResolvedKeyTimes";

		// Token: 0x0400187F RID: 6271
		internal const string Animation_InvalidTimeKeyTime = "Animation_InvalidTimeKeyTime";

		// Token: 0x04001880 RID: 6272
		internal const string Animation_Invalid_DefaultValue = "Animation_Invalid_DefaultValue";

		// Token: 0x04001881 RID: 6273
		internal const string Animation_KeySpline_InvalidValue = "Animation_KeySpline_InvalidValue";

		// Token: 0x04001882 RID: 6274
		internal const string Animation_KeyTime_InvalidPercentValue = "Animation_KeyTime_InvalidPercentValue";

		// Token: 0x04001883 RID: 6275
		internal const string Animation_KeyTime_LessThanZero = "Animation_KeyTime_LessThanZero";

		// Token: 0x04001884 RID: 6276
		internal const string Animation_NoAnimationsSpecified = "Animation_NoAnimationsSpecified";

		// Token: 0x04001885 RID: 6277
		internal const string Animation_NoTextChildren = "Animation_NoTextChildren";

		// Token: 0x04001886 RID: 6278
		internal const string Animation_ReturnedUnsetValueInstance = "Animation_ReturnedUnsetValueInstance";

		// Token: 0x04001887 RID: 6279
		internal const string Animation_UnrecognizedHandoffBehavior = "Animation_UnrecognizedHandoffBehavior";

		// Token: 0x04001888 RID: 6280
		internal const string AnimEffect_AlreadyAttached = "AnimEffect_AlreadyAttached";

		// Token: 0x04001889 RID: 6281
		internal const string AnimEffect_CollectionInUse = "AnimEffect_CollectionInUse";

		// Token: 0x0400188A RID: 6282
		internal const string AnimEffect_NoVisual = "AnimEffect_NoVisual";

		// Token: 0x0400188B RID: 6283
		internal const string ApplicationGestureArrayLengthIsZero = "ApplicationGestureArrayLengthIsZero";

		// Token: 0x0400188C RID: 6284
		internal const string ApplicationGestureIsInvalid = "ApplicationGestureIsInvalid";

		// Token: 0x0400188D RID: 6285
		internal const string AutomationDispatcherShutdown = "AutomationDispatcherShutdown";

		// Token: 0x0400188E RID: 6286
		internal const string AutomationTimeout = "AutomationTimeout";

		// Token: 0x0400188F RID: 6287
		internal const string Automation_InvalidConnectedPeer = "Automation_InvalidConnectedPeer";

		// Token: 0x04001890 RID: 6288
		internal const string Automation_InvalidEventId = "Automation_InvalidEventId";

		// Token: 0x04001891 RID: 6289
		internal const string Automation_InvalidSynchronizedInputType = "Automation_InvalidSynchronizedInputType";

		// Token: 0x04001892 RID: 6290
		internal const string Automation_RecursivePublicCall = "Automation_RecursivePublicCall";

		// Token: 0x04001893 RID: 6291
		internal const string Automation_UnsupportedUIAutomationEventAssociation = "Automation_UnsupportedUIAutomationEventAssociation";

		// Token: 0x04001894 RID: 6292
		internal const string BitmapCacheBrush_OpacityChanged = "BitmapCacheBrush_OpacityChanged";

		// Token: 0x04001895 RID: 6293
		internal const string BitmapCacheBrush_RelativeTransformChanged = "BitmapCacheBrush_RelativeTransformChanged";

		// Token: 0x04001896 RID: 6294
		internal const string BitmapCacheBrush_TransformChanged = "BitmapCacheBrush_TransformChanged";

		// Token: 0x04001897 RID: 6295
		internal const string BrowseBackKeyDisplayString = "BrowseBackKeyDisplayString";

		// Token: 0x04001898 RID: 6296
		internal const string BrowseBackText = "BrowseBackText";

		// Token: 0x04001899 RID: 6297
		internal const string BrowseForwardKeyDisplayString = "BrowseForwardKeyDisplayString";

		// Token: 0x0400189A RID: 6298
		internal const string BrowseForwardText = "BrowseForwardText";

		// Token: 0x0400189B RID: 6299
		internal const string BrowseHomeKeyDisplayString = "BrowseHomeKeyDisplayString";

		// Token: 0x0400189C RID: 6300
		internal const string BrowseHomeText = "BrowseHomeText";

		// Token: 0x0400189D RID: 6301
		internal const string BrowseStopKeyDisplayString = "BrowseStopKeyDisplayString";

		// Token: 0x0400189E RID: 6302
		internal const string BrowseStopText = "BrowseStopText";

		// Token: 0x0400189F RID: 6303
		internal const string BrushUnknownBamlType = "BrushUnknownBamlType";

		// Token: 0x040018A0 RID: 6304
		internal const string ByteRangeDownloaderDisposed = "ByteRangeDownloaderDisposed";

		// Token: 0x040018A1 RID: 6305
		internal const string ByteRangeDownloaderErroredOut = "ByteRangeDownloaderErroredOut";

		// Token: 0x040018A2 RID: 6306
		internal const string ByteRangeRequestIsNotSupported = "ByteRangeRequestIsNotSupported";

		// Token: 0x040018A3 RID: 6307
		internal const string CancelPrintText = "CancelPrintText";

		// Token: 0x040018A4 RID: 6308
		internal const string CannotAttachVisualTwice = "CannotAttachVisualTwice";

		// Token: 0x040018A5 RID: 6309
		internal const string CannotBothBeNull = "CannotBothBeNull";

		// Token: 0x040018A6 RID: 6310
		internal const string CannotConvertStringToType = "CannotConvertStringToType";

		// Token: 0x040018A7 RID: 6311
		internal const string CannotConvertType = "CannotConvertType";

		// Token: 0x040018A8 RID: 6312
		internal const string CannotModifyReadOnlyContainer = "CannotModifyReadOnlyContainer";

		// Token: 0x040018A9 RID: 6313
		internal const string CannotModifyVisualChildrenDuringTreeWalk = "CannotModifyVisualChildrenDuringTreeWalk";

		// Token: 0x040018AA RID: 6314
		internal const string CannotNavigateToApplicationResourcesInWebBrowser = "CannotNavigateToApplicationResourcesInWebBrowser";

		// Token: 0x040018AB RID: 6315
		internal const string CannotRetrievePartsOfWriteOnlyContainer = "CannotRetrievePartsOfWriteOnlyContainer";

		// Token: 0x040018AC RID: 6316
		internal const string Channel_InvalidCommandBufferPointer = "Channel_InvalidCommandBufferPointer";

		// Token: 0x040018AD RID: 6317
		internal const string CharacterMetrics_MissingRequiredField = "CharacterMetrics_MissingRequiredField";

		// Token: 0x040018AE RID: 6318
		internal const string CharacterMetrics_NegativeHorizontalAdvance = "CharacterMetrics_NegativeHorizontalAdvance";

		// Token: 0x040018AF RID: 6319
		internal const string CharacterMetrics_NegativeVerticalAdvance = "CharacterMetrics_NegativeVerticalAdvance";

		// Token: 0x040018B0 RID: 6320
		internal const string CharacterMetrics_TooManyFields = "CharacterMetrics_TooManyFields";

		// Token: 0x040018B1 RID: 6321
		internal const string ClassTypeIllegal = "ClassTypeIllegal";

		// Token: 0x040018B2 RID: 6322
		internal const string CloneBreakRecordFailure = "CloneBreakRecordFailure";

		// Token: 0x040018B3 RID: 6323
		internal const string CloseText = "CloseText";

		// Token: 0x040018B4 RID: 6324
		internal const string ClusterMapEntriesShouldNotDecrease = "ClusterMapEntriesShouldNotDecrease";

		// Token: 0x040018B5 RID: 6325
		internal const string ClusterMapEntryShouldPointWithinGlyphIndices = "ClusterMapEntryShouldPointWithinGlyphIndices";

		// Token: 0x040018B6 RID: 6326
		internal const string ClusterMapFirstEntryMustBeZero = "ClusterMapFirstEntryMustBeZero";

		// Token: 0x040018B7 RID: 6327
		internal const string CodePointOutOfRange = "CodePointOutOfRange";

		// Token: 0x040018B8 RID: 6328
		internal const string CollectionDuplicateKey = "CollectionDuplicateKey";

		// Token: 0x040018B9 RID: 6329
		internal const string CollectionEnumerationError = "CollectionEnumerationError";

		// Token: 0x040018BA RID: 6330
		internal const string CollectionIsFixedSize = "CollectionIsFixedSize";

		// Token: 0x040018BB RID: 6331
		internal const string CollectionNumberOfElementsMustBeGreaterThanZero = "CollectionNumberOfElementsMustBeGreaterThanZero";

		// Token: 0x040018BC RID: 6332
		internal const string CollectionNumberOfElementsMustBeLessOrEqualTo = "CollectionNumberOfElementsMustBeLessOrEqualTo";

		// Token: 0x040018BD RID: 6333
		internal const string CollectionNumberOfElementsShouldBeEqualTo = "CollectionNumberOfElementsShouldBeEqualTo";

		// Token: 0x040018BE RID: 6334
		internal const string CollectionOnlyAcceptsCommandBindings = "CollectionOnlyAcceptsCommandBindings";

		// Token: 0x040018BF RID: 6335
		internal const string CollectionOnlyAcceptsInputBindings = "CollectionOnlyAcceptsInputBindings";

		// Token: 0x040018C0 RID: 6336
		internal const string CollectionOnlyAcceptsInputGestures = "CollectionOnlyAcceptsInputGestures";

		// Token: 0x040018C1 RID: 6337
		internal const string Collection_BadDestArray = "Collection_BadDestArray";

		// Token: 0x040018C2 RID: 6338
		internal const string Collection_BadRank = "Collection_BadRank";

		// Token: 0x040018C3 RID: 6339
		internal const string Collection_BadType = "Collection_BadType";

		// Token: 0x040018C4 RID: 6340
		internal const string Collection_CopyTo_ArrayCannotBeMultidimensional = "Collection_CopyTo_ArrayCannotBeMultidimensional";

		// Token: 0x040018C5 RID: 6341
		internal const string Collection_CopyTo_IndexGreaterThanOrEqualToArrayLength = "Collection_CopyTo_IndexGreaterThanOrEqualToArrayLength";

		// Token: 0x040018C6 RID: 6342
		internal const string Collection_CopyTo_NumberOfElementsExceedsArrayLength = "Collection_CopyTo_NumberOfElementsExceedsArrayLength";

		// Token: 0x040018C7 RID: 6343
		internal const string Collection_NoNull = "Collection_NoNull";

		// Token: 0x040018C8 RID: 6344
		internal const string ColorContext_FileTooLarge = "ColorContext_FileTooLarge";

		// Token: 0x040018C9 RID: 6345
		internal const string Color_ColorContextNotsRGB_or_scRGB = "Color_ColorContextNotsRGB_or_scRGB";

		// Token: 0x040018CA RID: 6346
		internal const string Color_ColorContextTypeMismatch = "Color_ColorContextTypeMismatch";

		// Token: 0x040018CB RID: 6347
		internal const string Color_DimensionMismatch = "Color_DimensionMismatch";

		// Token: 0x040018CC RID: 6348
		internal const string Color_NullColorContext = "Color_NullColorContext";

		// Token: 0x040018CD RID: 6349
		internal const string CompatibilityPreferencesSealed = "CompatibilityPreferencesSealed";

		// Token: 0x040018CE RID: 6350
		internal const string CompileFeatureSet_InvalidTypographyProperties = "CompileFeatureSet_InvalidTypographyProperties";

		// Token: 0x040018CF RID: 6351
		internal const string CompositeFontAttributeValue1 = "CompositeFontAttributeValue1";

		// Token: 0x040018D0 RID: 6352
		internal const string CompositeFontAttributeValue2 = "CompositeFontAttributeValue2";

		// Token: 0x040018D1 RID: 6353
		internal const string CompositeFontInvalidUnicodeRange = "CompositeFontInvalidUnicodeRange";

		// Token: 0x040018D2 RID: 6354
		internal const string CompositeFontMissingAttribute = "CompositeFontMissingAttribute";

		// Token: 0x040018D3 RID: 6355
		internal const string CompositeFontMissingElement = "CompositeFontMissingElement";

		// Token: 0x040018D4 RID: 6356
		internal const string CompositeFontSignificantWhitespace = "CompositeFontSignificantWhitespace";

		// Token: 0x040018D5 RID: 6357
		internal const string CompositeFontUnknownAttribute = "CompositeFontUnknownAttribute";

		// Token: 0x040018D6 RID: 6358
		internal const string CompositeFontUnknownElement = "CompositeFontUnknownElement";

		// Token: 0x040018D7 RID: 6359
		internal const string CompositeFont_DuplicateTypeface = "CompositeFont_DuplicateTypeface";

		// Token: 0x040018D8 RID: 6360
		internal const string CompositeFont_TooManyFamilyMaps = "CompositeFont_TooManyFamilyMaps";

		// Token: 0x040018D9 RID: 6361
		internal const string CompositionTarget_RootVisual_HasParent = "CompositionTarget_RootVisual_HasParent";

		// Token: 0x040018DA RID: 6362
		internal const string ConstructorRecursion = "ConstructorRecursion";

		// Token: 0x040018DB RID: 6363
		internal const string ContextMenuKeyDisplayString = "ContextMenuKeyDisplayString";

		// Token: 0x040018DC RID: 6364
		internal const string ContextMenuText = "ContextMenuText";

		// Token: 0x040018DD RID: 6365
		internal const string Converter_ConvertFromNotSupported = "Converter_ConvertFromNotSupported";

		// Token: 0x040018DE RID: 6366
		internal const string Converter_ConvertToNotSupported = "Converter_ConvertToNotSupported";

		// Token: 0x040018DF RID: 6367
		internal const string CopyKeyDisplayString = "CopyKeyDisplayString";

		// Token: 0x040018E0 RID: 6368
		internal const string CopyText = "CopyText";

		// Token: 0x040018E1 RID: 6369
		internal const string CorrectionListKey = "CorrectionListKey";

		// Token: 0x040018E2 RID: 6370
		internal const string CorrectionListKeyDisplayString = "CorrectionListKeyDisplayString";

		// Token: 0x040018E3 RID: 6371
		internal const string CorrectionListText = "CorrectionListText";

		// Token: 0x040018E4 RID: 6372
		internal const string CountOfBitsGreatThanRemainingBits = "CountOfBitsGreatThanRemainingBits";

		// Token: 0x040018E5 RID: 6373
		internal const string CountOfBitsOutOfRange = "CountOfBitsOutOfRange";

		// Token: 0x040018E6 RID: 6374
		internal const string CreateBreaksFailure = "CreateBreaksFailure";

		// Token: 0x040018E7 RID: 6375
		internal const string CreateContextFailure = "CreateContextFailure";

		// Token: 0x040018E8 RID: 6376
		internal const string CreateLineFailure = "CreateLineFailure";

		// Token: 0x040018E9 RID: 6377
		internal const string CreateParaBreakingSessionFailure = "CreateParaBreakingSessionFailure";

		// Token: 0x040018EA RID: 6378
		internal const string CurrentDispatcherNotFound = "CurrentDispatcherNotFound";

		// Token: 0x040018EB RID: 6379
		internal const string Cursor_InvalidStream = "Cursor_InvalidStream";

		// Token: 0x040018EC RID: 6380
		internal const string Cursor_LoadImageFailure = "Cursor_LoadImageFailure";

		// Token: 0x040018ED RID: 6381
		internal const string Cursor_UnsupportedFormat = "Cursor_UnsupportedFormat";

		// Token: 0x040018EE RID: 6382
		internal const string CutKeyDisplayString = "CutKeyDisplayString";

		// Token: 0x040018EF RID: 6383
		internal const string CutText = "CutText";

		// Token: 0x040018F0 RID: 6384
		internal const string D3DImage_AARequires9Ex = "D3DImage_AARequires9Ex";

		// Token: 0x040018F1 RID: 6385
		internal const string D3DImage_InvalidDevice = "D3DImage_InvalidDevice";

		// Token: 0x040018F2 RID: 6386
		internal const string D3DImage_InvalidPool = "D3DImage_InvalidPool";

		// Token: 0x040018F3 RID: 6387
		internal const string D3DImage_InvalidUsage = "D3DImage_InvalidUsage";

		// Token: 0x040018F4 RID: 6388
		internal const string D3DImage_MustHaveBackBuffer = "D3DImage_MustHaveBackBuffer";

		// Token: 0x040018F5 RID: 6389
		internal const string D3DImage_SurfaceTooBig = "D3DImage_SurfaceTooBig";

		// Token: 0x040018F6 RID: 6390
		internal const string DataObject_CannotSetDataOnAFozenOLEDataDbject = "DataObject_CannotSetDataOnAFozenOLEDataDbject";

		// Token: 0x040018F7 RID: 6391
		internal const string DataObject_DataFormatNotPresentOnDataObject = "DataObject_DataFormatNotPresentOnDataObject";

		// Token: 0x040018F8 RID: 6392
		internal const string DataObject_DataObjectMustHaveAtLeastOneFormat = "DataObject_DataObjectMustHaveAtLeastOneFormat";

		// Token: 0x040018F9 RID: 6393
		internal const string DataObject_EmptyFormatNotAllowed = "DataObject_EmptyFormatNotAllowed";

		// Token: 0x040018FA RID: 6394
		internal const string DataObject_FileDropListHasInvalidFileDropPath = "DataObject_FileDropListHasInvalidFileDropPath";

		// Token: 0x040018FB RID: 6395
		internal const string DataObject_FileDropListIsEmpty = "DataObject_FileDropListIsEmpty";

		// Token: 0x040018FC RID: 6396
		internal const string DataObject_NotImplementedEnumFormatEtc = "DataObject_NotImplementedEnumFormatEtc";

		// Token: 0x040018FD RID: 6397
		internal const string DecompressPacketDataFailed = "DecompressPacketDataFailed";

		// Token: 0x040018FE RID: 6398
		internal const string DecompressPropertyFailed = "DecompressPropertyFailed";

		// Token: 0x040018FF RID: 6399
		internal const string DecreaseZoomKey = "DecreaseZoomKey";

		// Token: 0x04001900 RID: 6400
		internal const string DecreaseZoomKeyDisplayString = "DecreaseZoomKeyDisplayString";

		// Token: 0x04001901 RID: 6401
		internal const string DecreaseZoomText = "DecreaseZoomText";

		// Token: 0x04001902 RID: 6402
		internal const string DeleteKeyDisplayString = "DeleteKeyDisplayString";

		// Token: 0x04001903 RID: 6403
		internal const string DeleteText = "DeleteText";

		// Token: 0x04001904 RID: 6404
		internal const string DirectoryNotFoundExceptionWithFileName = "DirectoryNotFoundExceptionWithFileName";

		// Token: 0x04001905 RID: 6405
		internal const string DragDrop_DragActionInvalid = "DragDrop_DragActionInvalid";

		// Token: 0x04001906 RID: 6406
		internal const string DragDrop_DragDropEffectsInvalid = "DragDrop_DragDropEffectsInvalid";

		// Token: 0x04001907 RID: 6407
		internal const string DrawingContext_TooManyPops = "DrawingContext_TooManyPops";

		// Token: 0x04001908 RID: 6408
		internal const string DrawingGroup_AlreadyOpen = "DrawingGroup_AlreadyOpen";

		// Token: 0x04001909 RID: 6409
		internal const string DrawingGroup_CannotAppendToFrozenCollection = "DrawingGroup_CannotAppendToFrozenCollection";

		// Token: 0x0400190A RID: 6410
		internal const string DrawingGroup_CannotAppendToNullCollection = "DrawingGroup_CannotAppendToNullCollection";

		// Token: 0x0400190B RID: 6411
		internal const string DuplicateApplicationGestureFound = "DuplicateApplicationGestureFound";

		// Token: 0x0400190C RID: 6412
		internal const string DuplicateEventName = "DuplicateEventName";

		// Token: 0x0400190D RID: 6413
		internal const string DuplicateStrokeAdded = "DuplicateStrokeAdded";

		// Token: 0x0400190E RID: 6414
		internal const string Effect_20ShaderUsing30Registers = "Effect_20ShaderUsing30Registers";

		// Token: 0x0400190F RID: 6415
		internal const string Effect_CombinedLegacyAndNew = "Effect_CombinedLegacyAndNew";

		// Token: 0x04001910 RID: 6416
		internal const string Effect_No_ContextInputSource = "Effect_No_ContextInputSource";

		// Token: 0x04001911 RID: 6417
		internal const string Effect_No_InputSource = "Effect_No_InputSource";

		// Token: 0x04001912 RID: 6418
		internal const string Effect_PixelFormat = "Effect_PixelFormat";

		// Token: 0x04001913 RID: 6419
		internal const string Effect_RenderThreadError = "Effect_RenderThreadError";

		// Token: 0x04001914 RID: 6420
		internal const string Effect_Shader20ConstantRegisterLimit = "Effect_Shader20ConstantRegisterLimit";

		// Token: 0x04001915 RID: 6421
		internal const string Effect_Shader20SamplerRegisterLimit = "Effect_Shader20SamplerRegisterLimit";

		// Token: 0x04001916 RID: 6422
		internal const string Effect_Shader30BoolConstantRegisterLimit = "Effect_Shader30BoolConstantRegisterLimit";

		// Token: 0x04001917 RID: 6423
		internal const string Effect_Shader30FloatConstantRegisterLimit = "Effect_Shader30FloatConstantRegisterLimit";

		// Token: 0x04001918 RID: 6424
		internal const string Effect_Shader30IntConstantRegisterLimit = "Effect_Shader30IntConstantRegisterLimit";

		// Token: 0x04001919 RID: 6425
		internal const string Effect_Shader30SamplerRegisterLimit = "Effect_Shader30SamplerRegisterLimit";

		// Token: 0x0400191A RID: 6426
		internal const string Effect_ShaderBytecodeSize = "Effect_ShaderBytecodeSize";

		// Token: 0x0400191B RID: 6427
		internal const string Effect_ShaderBytecodeSource = "Effect_ShaderBytecodeSource";

		// Token: 0x0400191C RID: 6428
		internal const string Effect_ShaderConstantType = "Effect_ShaderConstantType";

		// Token: 0x0400191D RID: 6429
		internal const string Effect_ShaderEffectPadding = "Effect_ShaderEffectPadding";

		// Token: 0x0400191E RID: 6430
		internal const string Effect_ShaderPixelShaderSet = "Effect_ShaderPixelShaderSet";

		// Token: 0x0400191F RID: 6431
		internal const string Effect_ShaderSamplerType = "Effect_ShaderSamplerType";

		// Token: 0x04001920 RID: 6432
		internal const string Effect_ShaderSeekableStream = "Effect_ShaderSeekableStream";

		// Token: 0x04001921 RID: 6433
		internal const string Effect_SourceUriMustBeFileOrPack = "Effect_SourceUriMustBeFileOrPack";

		// Token: 0x04001922 RID: 6434
		internal const string EmptyArray = "EmptyArray";

		// Token: 0x04001923 RID: 6435
		internal const string EmptyArrayNotAllowedAsArgument = "EmptyArrayNotAllowedAsArgument";

		// Token: 0x04001924 RID: 6436
		internal const string EmptyDataToLoad = "EmptyDataToLoad";

		// Token: 0x04001925 RID: 6437
		internal const string EmptyScToReplace = "EmptyScToReplace";

		// Token: 0x04001926 RID: 6438
		internal const string EmptyScToReplaceWith = "EmptyScToReplaceWith";

		// Token: 0x04001927 RID: 6439
		internal const string EndHitTestingCalled = "EndHitTestingCalled";

		// Token: 0x04001928 RID: 6440
		internal const string EndOfStreamReached = "EndOfStreamReached";

		// Token: 0x04001929 RID: 6441
		internal const string Enumerator_CollectionChanged = "Enumerator_CollectionChanged";

		// Token: 0x0400192A RID: 6442
		internal const string Enumerator_NotStarted = "Enumerator_NotStarted";

		// Token: 0x0400192B RID: 6443
		internal const string Enumerator_ReachedEnd = "Enumerator_ReachedEnd";

		// Token: 0x0400192C RID: 6444
		internal const string Enumerator_VerifyContext = "Enumerator_VerifyContext";

		// Token: 0x0400192D RID: 6445
		internal const string EnumLineFailure = "EnumLineFailure";

		// Token: 0x0400192E RID: 6446
		internal const string Enum_Invalid = "Enum_Invalid";

		// Token: 0x0400192F RID: 6447
		internal const string EPExists = "EPExists";

		// Token: 0x04001930 RID: 6448
		internal const string EPGuidNotFound = "EPGuidNotFound";

		// Token: 0x04001931 RID: 6449
		internal const string EPNotFound = "EPNotFound";

		// Token: 0x04001932 RID: 6450
		internal const string EventArgIsNull = "EventArgIsNull";

		// Token: 0x04001933 RID: 6451
		internal const string ExtendSelectionDownKeyDisplayString = "ExtendSelectionDownKeyDisplayString";

		// Token: 0x04001934 RID: 6452
		internal const string ExtendSelectionDownText = "ExtendSelectionDownText";

		// Token: 0x04001935 RID: 6453
		internal const string ExtendSelectionLeftKeyDisplayString = "ExtendSelectionLeftKeyDisplayString";

		// Token: 0x04001936 RID: 6454
		internal const string ExtendSelectionLeftText = "ExtendSelectionLeftText";

		// Token: 0x04001937 RID: 6455
		internal const string ExtendSelectionRightKeyDisplayString = "ExtendSelectionRightKeyDisplayString";

		// Token: 0x04001938 RID: 6456
		internal const string ExtendSelectionRightText = "ExtendSelectionRightText";

		// Token: 0x04001939 RID: 6457
		internal const string ExtendSelectionUpKeyDisplayString = "ExtendSelectionUpKeyDisplayString";

		// Token: 0x0400193A RID: 6458
		internal const string ExtendSelectionUpText = "ExtendSelectionUpText";

		// Token: 0x0400193B RID: 6459
		internal const string FaceIndexMustBePositiveOrZero = "FaceIndexMustBePositiveOrZero";

		// Token: 0x0400193C RID: 6460
		internal const string FaceIndexValidOnlyForTTC = "FaceIndexValidOnlyForTTC";

		// Token: 0x0400193D RID: 6461
		internal const string FamilyCollection_CannotFindCompositeFontsLocation = "FamilyCollection_CannotFindCompositeFontsLocation";

		// Token: 0x0400193E RID: 6462
		internal const string FamilyMap_TargetNotSet = "FamilyMap_TargetNotSet";

		// Token: 0x0400193F RID: 6463
		internal const string FavoritesKeyDisplayString = "FavoritesKeyDisplayString";

		// Token: 0x04001940 RID: 6464
		internal const string FavoritesText = "FavoritesText";

		// Token: 0x04001941 RID: 6465
		internal const string FileFormatException = "FileFormatException";

		// Token: 0x04001942 RID: 6466
		internal const string FileFormatExceptionWithFileName = "FileFormatExceptionWithFileName";

		// Token: 0x04001943 RID: 6467
		internal const string FileNotFoundExceptionWithFileName = "FileNotFoundExceptionWithFileName";

		// Token: 0x04001944 RID: 6468
		internal const string FindKeyDisplayString = "FindKeyDisplayString";

		// Token: 0x04001945 RID: 6469
		internal const string FindText = "FindText";

		// Token: 0x04001946 RID: 6470
		internal const string FirstPageKey = "FirstPageKey";

		// Token: 0x04001947 RID: 6471
		internal const string FirstPageKeyDisplayString = "FirstPageKeyDisplayString";

		// Token: 0x04001948 RID: 6472
		internal const string FirstPageText = "FirstPageText";

		// Token: 0x04001949 RID: 6473
		internal const string FloatUnknownBamlType = "FloatUnknownBamlType";

		// Token: 0x0400194A RID: 6474
		internal const string FlushNotSupported = "FlushNotSupported";

		// Token: 0x0400194B RID: 6475
		internal const string FontFamily_ReadOnly = "FontFamily_ReadOnly";

		// Token: 0x0400194C RID: 6476
		internal const string Freezable_CantBeFrozen = "Freezable_CantBeFrozen";

		// Token: 0x0400194D RID: 6477
		internal const string Freezable_CloneInvalidType = "Freezable_CloneInvalidType";

		// Token: 0x0400194E RID: 6478
		internal const string Freezable_Reentrant = "Freezable_Reentrant";

		// Token: 0x0400194F RID: 6479
		internal const string Freezable_UnexpectedChange = "Freezable_UnexpectedChange";

		// Token: 0x04001950 RID: 6480
		internal const string GeneralTransform_TransformFailed = "GeneralTransform_TransformFailed";

		// Token: 0x04001951 RID: 6481
		internal const string General_BadType = "General_BadType";

		// Token: 0x04001952 RID: 6482
		internal const string General_Expected_Type = "General_Expected_Type";

		// Token: 0x04001953 RID: 6483
		internal const string General_ObjectIsReadOnly = "General_ObjectIsReadOnly";

		// Token: 0x04001954 RID: 6484
		internal const string Geometry_BadNumber = "Geometry_BadNumber";

		// Token: 0x04001955 RID: 6485
		internal const string GestureRecognizerNotAvailable = "GestureRecognizerNotAvailable";

		// Token: 0x04001956 RID: 6486
		internal const string GetPenaltyModuleHandleFailure = "GetPenaltyModuleHandleFailure";

		// Token: 0x04001957 RID: 6487
		internal const string GetResponseFailed = "GetResponseFailed";

		// Token: 0x04001958 RID: 6488
		internal const string GlyphAreaTooBig = "GlyphAreaTooBig";

		// Token: 0x04001959 RID: 6489
		internal const string GlyphCoordinateTooBig = "GlyphCoordinateTooBig";

		// Token: 0x0400195A RID: 6490
		internal const string GlyphIndexOutOfRange = "GlyphIndexOutOfRange";

		// Token: 0x0400195B RID: 6491
		internal const string GlyphTypefaceNotRecorded = "GlyphTypefaceNotRecorded";

		// Token: 0x0400195C RID: 6492
		internal const string GoToPageKey = "GoToPageKey";

		// Token: 0x0400195D RID: 6493
		internal const string GoToPageKeyDisplayString = "GoToPageKeyDisplayString";

		// Token: 0x0400195E RID: 6494
		internal const string GoToPageText = "GoToPageText";

		// Token: 0x0400195F RID: 6495
		internal const string HandlerTypeIllegal = "HandlerTypeIllegal";

		// Token: 0x04001960 RID: 6496
		internal const string HelpKeyDisplayString = "HelpKeyDisplayString";

		// Token: 0x04001961 RID: 6497
		internal const string HelpText = "HelpText";

		// Token: 0x04001962 RID: 6498
		internal const string HitTest_Invalid = "HitTest_Invalid";

		// Token: 0x04001963 RID: 6499
		internal const string HitTest_Singular = "HitTest_Singular";

		// Token: 0x04001964 RID: 6500
		internal const string HwndSourceDisposed = "HwndSourceDisposed";

		// Token: 0x04001965 RID: 6501
		internal const string HwndTarget_HardwareNotSupportDueToProtocolMismatch = "HwndTarget_HardwareNotSupportDueToProtocolMismatch";

		// Token: 0x04001966 RID: 6502
		internal const string HwndTarget_InvalidWindowHandle = "HwndTarget_InvalidWindowHandle";

		// Token: 0x04001967 RID: 6503
		internal const string HwndTarget_InvalidWindowProcess = "HwndTarget_InvalidWindowProcess";

		// Token: 0x04001968 RID: 6504
		internal const string HwndTarget_InvalidWindowThread = "HwndTarget_InvalidWindowThread";

		// Token: 0x04001969 RID: 6505
		internal const string HwndTarget_WindowAlreadyHasContent = "HwndTarget_WindowAlreadyHasContent";

		// Token: 0x0400196A RID: 6506
		internal const string IAnimatable_CantAnimateSealedDO = "IAnimatable_CantAnimateSealedDO";

		// Token: 0x0400196B RID: 6507
		internal const string Image_AlphaThresholdOutOfRange = "Image_AlphaThresholdOutOfRange";

		// Token: 0x0400196C RID: 6508
		internal const string Image_BadDimensions = "Image_BadDimensions";

		// Token: 0x0400196D RID: 6509
		internal const string Image_BadMetadataHeader = "Image_BadMetadataHeader";

		// Token: 0x0400196E RID: 6510
		internal const string Image_BadPixelFormat = "Image_BadPixelFormat";

		// Token: 0x0400196F RID: 6511
		internal const string Image_BadStreamData = "Image_BadStreamData";

		// Token: 0x04001970 RID: 6512
		internal const string Image_BadVersion = "Image_BadVersion";

		// Token: 0x04001971 RID: 6513
		internal const string Image_CannotCreateTempFile = "Image_CannotCreateTempFile";

		// Token: 0x04001972 RID: 6514
		internal const string Image_CantBeFrozen = "Image_CantBeFrozen";

		// Token: 0x04001973 RID: 6515
		internal const string Image_CantDealWithStream = "Image_CantDealWithStream";

		// Token: 0x04001974 RID: 6516
		internal const string Image_CantDealWithUri = "Image_CantDealWithUri";

		// Token: 0x04001975 RID: 6517
		internal const string Image_CodecPresent = "Image_CodecPresent";

		// Token: 0x04001976 RID: 6518
		internal const string Image_ColorContextInvalid = "Image_ColorContextInvalid";

		// Token: 0x04001977 RID: 6519
		internal const string Image_ColorTransformInvalid = "Image_ColorTransformInvalid";

		// Token: 0x04001978 RID: 6520
		internal const string Image_ComponentNotFound = "Image_ComponentNotFound";

		// Token: 0x04001979 RID: 6521
		internal const string Image_ContentTypeDoesNotMatchDecoder = "Image_ContentTypeDoesNotMatchDecoder";

		// Token: 0x0400197A RID: 6522
		internal const string Image_DecoderError = "Image_DecoderError";

		// Token: 0x0400197B RID: 6523
		internal const string Image_DisplayStateInvalid = "Image_DisplayStateInvalid";

		// Token: 0x0400197C RID: 6524
		internal const string Image_DuplicateMetadataPresent = "Image_DuplicateMetadataPresent";

		// Token: 0x0400197D RID: 6525
		internal const string Image_EncoderNoColorContext = "Image_EncoderNoColorContext";

		// Token: 0x0400197E RID: 6526
		internal const string Image_EncoderNoGlobalMetadata = "Image_EncoderNoGlobalMetadata";

		// Token: 0x0400197F RID: 6527
		internal const string Image_EncoderNoGlobalThumbnail = "Image_EncoderNoGlobalThumbnail";

		// Token: 0x04001980 RID: 6528
		internal const string Image_EncoderNoPreview = "Image_EncoderNoPreview";

		// Token: 0x04001981 RID: 6529
		internal const string Image_EndInitWithoutBeginInit = "Image_EndInitWithoutBeginInit";

		// Token: 0x04001982 RID: 6530
		internal const string Image_FrameMissing = "Image_FrameMissing";

		// Token: 0x04001983 RID: 6531
		internal const string Image_FreezableCloneNotAllowed = "Image_FreezableCloneNotAllowed";

		// Token: 0x04001984 RID: 6532
		internal const string Image_GuidEmpty = "Image_GuidEmpty";

		// Token: 0x04001985 RID: 6533
		internal const string Image_HeaderError = "Image_HeaderError";

		// Token: 0x04001986 RID: 6534
		internal const string Image_IndexedPixelFormatRequiresPalette = "Image_IndexedPixelFormatRequiresPalette";

		// Token: 0x04001987 RID: 6535
		internal const string Image_InInitialize = "Image_InInitialize";

		// Token: 0x04001988 RID: 6536
		internal const string Image_InitializationIncomplete = "Image_InitializationIncomplete";

		// Token: 0x04001989 RID: 6537
		internal const string Image_InplaceMetadataNoCopy = "Image_InplaceMetadataNoCopy";

		// Token: 0x0400198A RID: 6538
		internal const string Image_InsufficientBuffer = "Image_InsufficientBuffer";

		// Token: 0x0400198B RID: 6539
		internal const string Image_InsufficientBufferSize = "Image_InsufficientBufferSize";

		// Token: 0x0400198C RID: 6540
		internal const string Image_InternalError = "Image_InternalError";

		// Token: 0x0400198D RID: 6541
		internal const string Image_InvalidArrayForPixel = "Image_InvalidArrayForPixel";

		// Token: 0x0400198E RID: 6542
		internal const string Image_InvalidColorContext = "Image_InvalidColorContext";

		// Token: 0x0400198F RID: 6543
		internal const string Image_InvalidQueryCharacter = "Image_InvalidQueryCharacter";

		// Token: 0x04001990 RID: 6544
		internal const string Image_InvalidQueryRequest = "Image_InvalidQueryRequest";

		// Token: 0x04001991 RID: 6545
		internal const string Image_LockCountLimit = "Image_LockCountLimit";

		// Token: 0x04001992 RID: 6546
		internal const string Image_MetadataInitializationIncomplete = "Image_MetadataInitializationIncomplete";

		// Token: 0x04001993 RID: 6547
		internal const string Image_MetadataNotCompatible = "Image_MetadataNotCompatible";

		// Token: 0x04001994 RID: 6548
		internal const string Image_MetadataNotSupported = "Image_MetadataNotSupported";

		// Token: 0x04001995 RID: 6549
		internal const string Image_MetadataReadOnly = "Image_MetadataReadOnly";

		// Token: 0x04001996 RID: 6550
		internal const string Image_MetadataSizeFixed = "Image_MetadataSizeFixed";

		// Token: 0x04001997 RID: 6551
		internal const string Image_MustBeLocked = "Image_MustBeLocked";

		// Token: 0x04001998 RID: 6552
		internal const string Image_NeitherArgument = "Image_NeitherArgument";

		// Token: 0x04001999 RID: 6553
		internal const string Image_NoArgument = "Image_NoArgument";

		// Token: 0x0400199A RID: 6554
		internal const string Image_NoCodecsFound = "Image_NoCodecsFound";

		// Token: 0x0400199B RID: 6555
		internal const string Image_NoDecodeFrames = "Image_NoDecodeFrames";

		// Token: 0x0400199C RID: 6556
		internal const string Image_NoFrames = "Image_NoFrames";

		// Token: 0x0400199D RID: 6557
		internal const string Image_NoPalette = "Image_NoPalette";

		// Token: 0x0400199E RID: 6558
		internal const string Image_NoPixelFormatFound = "Image_NoPixelFormatFound";

		// Token: 0x0400199F RID: 6559
		internal const string Image_NoThumbnail = "Image_NoThumbnail";

		// Token: 0x040019A0 RID: 6560
		internal const string Image_NotInitialized = "Image_NotInitialized";

		// Token: 0x040019A1 RID: 6561
		internal const string Image_OnlyOneInit = "Image_OnlyOneInit";

		// Token: 0x040019A2 RID: 6562
		internal const string Image_OnlyOneSave = "Image_OnlyOneSave";

		// Token: 0x040019A3 RID: 6563
		internal const string Image_OnlyOrthogonal = "Image_OnlyOrthogonal";

		// Token: 0x040019A4 RID: 6564
		internal const string Image_OriginalStreamReadOnly = "Image_OriginalStreamReadOnly";

		// Token: 0x040019A5 RID: 6565
		internal const string Image_Overflow = "Image_Overflow";

		// Token: 0x040019A6 RID: 6566
		internal const string Image_PaletteColorsDoNotMatchFormat = "Image_PaletteColorsDoNotMatchFormat";

		// Token: 0x040019A7 RID: 6567
		internal const string Image_PaletteFixedType = "Image_PaletteFixedType";

		// Token: 0x040019A8 RID: 6568
		internal const string Image_PaletteZeroColors = "Image_PaletteZeroColors";

		// Token: 0x040019A9 RID: 6569
		internal const string Image_PropertyNotFound = "Image_PropertyNotFound";

		// Token: 0x040019AA RID: 6570
		internal const string Image_PropertyNotSupported = "Image_PropertyNotSupported";

		// Token: 0x040019AB RID: 6571
		internal const string Image_PropertySize = "Image_PropertySize";

		// Token: 0x040019AC RID: 6572
		internal const string Image_PropertyUnexpectedType = "Image_PropertyUnexpectedType";

		// Token: 0x040019AD RID: 6573
		internal const string Image_RequestOnlyValidAtMetadataRoot = "Image_RequestOnlyValidAtMetadataRoot";

		// Token: 0x040019AE RID: 6574
		internal const string Image_SetPropertyOutsideBeginEndInit = "Image_SetPropertyOutsideBeginEndInit";

		// Token: 0x040019AF RID: 6575
		internal const string Image_SingularMatrix = "Image_SingularMatrix";

		// Token: 0x040019B0 RID: 6576
		internal const string Image_SizeOptionsAngle = "Image_SizeOptionsAngle";

		// Token: 0x040019B1 RID: 6577
		internal const string Image_SizeOutOfRange = "Image_SizeOutOfRange";

		// Token: 0x040019B2 RID: 6578
		internal const string Image_StreamNotAvailable = "Image_StreamNotAvailable";

		// Token: 0x040019B3 RID: 6579
		internal const string Image_StreamRead = "Image_StreamRead";

		// Token: 0x040019B4 RID: 6580
		internal const string Image_StreamWrite = "Image_StreamWrite";

		// Token: 0x040019B5 RID: 6581
		internal const string Image_TooManyScanlines = "Image_TooManyScanlines";

		// Token: 0x040019B6 RID: 6582
		internal const string Image_TooMuchMetadata = "Image_TooMuchMetadata";

		// Token: 0x040019B7 RID: 6583
		internal const string Image_UnexpectedMetadataType = "Image_UnexpectedMetadataType";

		// Token: 0x040019B8 RID: 6584
		internal const string Image_UnknownFormat = "Image_UnknownFormat";

		// Token: 0x040019B9 RID: 6585
		internal const string Image_UnsupportedOperation = "Image_UnsupportedOperation";

		// Token: 0x040019BA RID: 6586
		internal const string Image_UnsupportedPixelFormat = "Image_UnsupportedPixelFormat";

		// Token: 0x040019BB RID: 6587
		internal const string Image_WrongState = "Image_WrongState";

		// Token: 0x040019BC RID: 6588
		internal const string IncompatibleStylusPointDescriptions = "IncompatibleStylusPointDescriptions";

		// Token: 0x040019BD RID: 6589
		internal const string IncreaseZoomKey = "IncreaseZoomKey";

		// Token: 0x040019BE RID: 6590
		internal const string IncreaseZoomKeyDisplayString = "IncreaseZoomKeyDisplayString";

		// Token: 0x040019BF RID: 6591
		internal const string IncreaseZoomText = "IncreaseZoomText";

		// Token: 0x040019C0 RID: 6592
		internal const string InInitialization = "InInitialization";

		// Token: 0x040019C1 RID: 6593
		internal const string InitializationIncomplete = "InitializationIncomplete";

		// Token: 0x040019C2 RID: 6594
		internal const string InitializingCompressorFailed = "InitializingCompressorFailed";

		// Token: 0x040019C3 RID: 6595
		internal const string InnerRequestNotAllowed = "InnerRequestNotAllowed";

		// Token: 0x040019C4 RID: 6596
		internal const string InputBinding_ExpectedInputGesture = "InputBinding_ExpectedInputGesture";

		// Token: 0x040019C5 RID: 6597
		internal const string InputLanguageManager_NotReadyToChangeCurrentLanguage = "InputLanguageManager_NotReadyToChangeCurrentLanguage";

		// Token: 0x040019C6 RID: 6598
		internal const string InputMethod_InvalidConversionMode = "InputMethod_InvalidConversionMode";

		// Token: 0x040019C7 RID: 6599
		internal const string InputMethod_InvalidSentenceMode = "InputMethod_InvalidSentenceMode";

		// Token: 0x040019C8 RID: 6600
		internal const string InputProviderSiteDisposed = "InputProviderSiteDisposed";

		// Token: 0x040019C9 RID: 6601
		internal const string InputScope_InvalidInputScopeName = "InputScope_InvalidInputScopeName";

		// Token: 0x040019CA RID: 6602
		internal const string IntegerCollectionLengthLessThanZero = "IntegerCollectionLengthLessThanZero";

		// Token: 0x040019CB RID: 6603
		internal const string InvalidAbsoluteUriInFontFamilyName = "InvalidAbsoluteUriInFontFamilyName";

		// Token: 0x040019CC RID: 6604
		internal const string InvalidAdditionalDataForStylusPoint = "InvalidAdditionalDataForStylusPoint";

		// Token: 0x040019CD RID: 6605
		internal const string InvalidBufferLength = "InvalidBufferLength";

		// Token: 0x040019CE RID: 6606
		internal const string InvalidByteRanges = "InvalidByteRanges";

		// Token: 0x040019CF RID: 6607
		internal const string InvalidCursorType = "InvalidCursorType";

		// Token: 0x040019D0 RID: 6608
		internal const string InvalidDataInISF = "InvalidDataInISF";

		// Token: 0x040019D1 RID: 6609
		internal const string InvalidDataTypeForExtendedProperty = "InvalidDataTypeForExtendedProperty";

		// Token: 0x040019D2 RID: 6610
		internal const string InvalidDiameter = "InvalidDiameter";

		// Token: 0x040019D3 RID: 6611
		internal const string InvalidDrawingAttributesHeight = "InvalidDrawingAttributesHeight";

		// Token: 0x040019D4 RID: 6612
		internal const string InvalidDrawingAttributesWidth = "InvalidDrawingAttributesWidth";

		// Token: 0x040019D5 RID: 6613
		internal const string InvalidEpInIsf = "InvalidEpInIsf";

		// Token: 0x040019D6 RID: 6614
		internal const string InvalidEventHandle = "InvalidEventHandle";

		// Token: 0x040019D7 RID: 6615
		internal const string InvalidGuid = "InvalidGuid";

		// Token: 0x040019D8 RID: 6616
		internal const string InvalidIsButtonForId = "InvalidIsButtonForId";

		// Token: 0x040019D9 RID: 6617
		internal const string InvalidIsButtonForId2 = "InvalidIsButtonForId2";

		// Token: 0x040019DA RID: 6618
		internal const string InvalidMatrixContainsInfinity = "InvalidMatrixContainsInfinity";

		// Token: 0x040019DB RID: 6619
		internal const string InvalidMatrixContainsNaN = "InvalidMatrixContainsNaN";

		// Token: 0x040019DC RID: 6620
		internal const string InvalidMinMaxForButton = "InvalidMinMaxForButton";

		// Token: 0x040019DD RID: 6621
		internal const string InvalidPartName = "InvalidPartName";

		// Token: 0x040019DE RID: 6622
		internal const string InvalidPermissionStateValue = "InvalidPermissionStateValue";

		// Token: 0x040019DF RID: 6623
		internal const string InvalidPermissionType = "InvalidPermissionType";

		// Token: 0x040019E0 RID: 6624
		internal const string InvalidPressureValue = "InvalidPressureValue";

		// Token: 0x040019E1 RID: 6625
		internal const string InvalidRemovedStroke = "InvalidRemovedStroke";

		// Token: 0x040019E2 RID: 6626
		internal const string InvalidReplacedStroke = "InvalidReplacedStroke";

		// Token: 0x040019E3 RID: 6627
		internal const string InvalidScheme = "InvalidScheme";

		// Token: 0x040019E4 RID: 6628
		internal const string InvalidSiteOfOriginUri = "InvalidSiteOfOriginUri";

		// Token: 0x040019E5 RID: 6629
		internal const string InvalidSizeSpecified = "InvalidSizeSpecified";

		// Token: 0x040019E6 RID: 6630
		internal const string InvalidStream = "InvalidStream";

		// Token: 0x040019E7 RID: 6631
		internal const string InvalidSttValue = "InvalidSttValue";

		// Token: 0x040019E8 RID: 6632
		internal const string InvalidStylusPointCollectionZeroCount = "InvalidStylusPointCollectionZeroCount";

		// Token: 0x040019E9 RID: 6633
		internal const string InvalidStylusPointConstructionZeroLengthCollection = "InvalidStylusPointConstructionZeroLengthCollection";

		// Token: 0x040019EA RID: 6634
		internal const string InvalidStylusPointDescription = "InvalidStylusPointDescription";

		// Token: 0x040019EB RID: 6635
		internal const string InvalidStylusPointDescriptionButtonsMustBeLast = "InvalidStylusPointDescriptionButtonsMustBeLast";

		// Token: 0x040019EC RID: 6636
		internal const string InvalidStylusPointDescriptionDuplicatesFound = "InvalidStylusPointDescriptionDuplicatesFound";

		// Token: 0x040019ED RID: 6637
		internal const string InvalidStylusPointDescriptionSubset = "InvalidStylusPointDescriptionSubset";

		// Token: 0x040019EE RID: 6638
		internal const string InvalidStylusPointDescriptionTooManyButtons = "InvalidStylusPointDescriptionTooManyButtons";

		// Token: 0x040019EF RID: 6639
		internal const string InvalidStylusPointProperty = "InvalidStylusPointProperty";

		// Token: 0x040019F0 RID: 6640
		internal const string InvalidStylusPointPropertyInfoResolution = "InvalidStylusPointPropertyInfoResolution";

		// Token: 0x040019F1 RID: 6641
		internal const string InvalidStylusPointXYNaN = "InvalidStylusPointXYNaN";

		// Token: 0x040019F2 RID: 6642
		internal const string InvalidTempFileName = "InvalidTempFileName";

		// Token: 0x040019F3 RID: 6643
		internal const string InvalidTextDecorationCollectionString = "InvalidTextDecorationCollectionString";

		// Token: 0x040019F4 RID: 6644
		internal const string InvalidValueOfType = "InvalidValueOfType";

		// Token: 0x040019F5 RID: 6645
		internal const string InvalidValueType = "InvalidValueType";

		// Token: 0x040019F6 RID: 6646
		internal const string InvalidValueType1 = "InvalidValueType1";

		// Token: 0x040019F7 RID: 6647
		internal const string Invalid_IInputElement = "Invalid_IInputElement";

		// Token: 0x040019F8 RID: 6648
		internal const string Invalid_isfData_Length = "Invalid_isfData_Length";

		// Token: 0x040019F9 RID: 6649
		internal const string Invalid_URI = "Invalid_URI";

		// Token: 0x040019FA RID: 6650
		internal const string IOBufferOverflow = "IOBufferOverflow";

		// Token: 0x040019FB RID: 6651
		internal const string IOExceptionWithFileName = "IOExceptionWithFileName";

		// Token: 0x040019FC RID: 6652
		internal const string IsfOperationFailed = "IsfOperationFailed";

		// Token: 0x040019FD RID: 6653
		internal const string KeyboardSinkAlreadyOwned = "KeyboardSinkAlreadyOwned";

		// Token: 0x040019FE RID: 6654
		internal const string KeyboardSinkMustBeAnElement = "KeyboardSinkMustBeAnElement";

		// Token: 0x040019FF RID: 6655
		internal const string KeyboardSinkNotAChild = "KeyboardSinkNotAChild";

		// Token: 0x04001A00 RID: 6656
		internal const string KeyGesture_Invalid = "KeyGesture_Invalid";

		// Token: 0x04001A01 RID: 6657
		internal const string LastPageKey = "LastPageKey";

		// Token: 0x04001A02 RID: 6658
		internal const string LastPageKeyDisplayString = "LastPageKeyDisplayString";

		// Token: 0x04001A03 RID: 6659
		internal const string LastPageText = "LastPageText";

		// Token: 0x04001A04 RID: 6660
		internal const string LayoutManager_DeepRecursion = "LayoutManager_DeepRecursion";

		// Token: 0x04001A05 RID: 6661
		internal const string Manipulation_InvalidManipulationMode = "Manipulation_InvalidManipulationMode";

		// Token: 0x04001A06 RID: 6662
		internal const string Manipulation_ManipulationNotActive = "Manipulation_ManipulationNotActive";

		// Token: 0x04001A07 RID: 6663
		internal const string Manipulation_ManipulationNotEnabled = "Manipulation_ManipulationNotEnabled";

		// Token: 0x04001A08 RID: 6664
		internal const string Matrix3D_NotInvertible = "Matrix3D_NotInvertible";

		// Token: 0x04001A09 RID: 6665
		internal const string MatrixNotInvertible = "MatrixNotInvertible";

		// Token: 0x04001A0A RID: 6666
		internal const string MediaBoostBassKey = "MediaBoostBassKey";

		// Token: 0x04001A0B RID: 6667
		internal const string MediaBoostBassKeyDisplayString = "MediaBoostBassKeyDisplayString";

		// Token: 0x04001A0C RID: 6668
		internal const string MediaBoostBassText = "MediaBoostBassText";

		// Token: 0x04001A0D RID: 6669
		internal const string MediaChannelDownKey = "MediaChannelDownKey";

		// Token: 0x04001A0E RID: 6670
		internal const string MediaChannelDownKeyDisplayString = "MediaChannelDownKeyDisplayString";

		// Token: 0x04001A0F RID: 6671
		internal const string MediaChannelDownText = "MediaChannelDownText";

		// Token: 0x04001A10 RID: 6672
		internal const string MediaChannelUpKey = "MediaChannelUpKey";

		// Token: 0x04001A11 RID: 6673
		internal const string MediaChannelUpKeyDisplayString = "MediaChannelUpKeyDisplayString";

		// Token: 0x04001A12 RID: 6674
		internal const string MediaChannelUpText = "MediaChannelUpText";

		// Token: 0x04001A13 RID: 6675
		internal const string MediaContext_APINotAllowed = "MediaContext_APINotAllowed";

		// Token: 0x04001A14 RID: 6676
		internal const string MediaContext_InfiniteLayoutLoop = "MediaContext_InfiniteLayoutLoop";

		// Token: 0x04001A15 RID: 6677
		internal const string MediaContext_InfiniteTickLoop = "MediaContext_InfiniteTickLoop";

		// Token: 0x04001A16 RID: 6678
		internal const string MediaContext_NoBadShaderHandler = "MediaContext_NoBadShaderHandler";

		// Token: 0x04001A17 RID: 6679
		internal const string MediaContext_OutOfVideoMemory = "MediaContext_OutOfVideoMemory";

		// Token: 0x04001A18 RID: 6680
		internal const string MediaContext_RenderThreadError = "MediaContext_RenderThreadError";

		// Token: 0x04001A19 RID: 6681
		internal const string MediaDecreaseBassKey = "MediaDecreaseBassKey";

		// Token: 0x04001A1A RID: 6682
		internal const string MediaDecreaseBassKeyDisplayString = "MediaDecreaseBassKeyDisplayString";

		// Token: 0x04001A1B RID: 6683
		internal const string MediaDecreaseBassText = "MediaDecreaseBassText";

		// Token: 0x04001A1C RID: 6684
		internal const string MediaDecreaseMicrophoneVolumeKey = "MediaDecreaseMicrophoneVolumeKey";

		// Token: 0x04001A1D RID: 6685
		internal const string MediaDecreaseMicrophoneVolumeKeyDisplayString = "MediaDecreaseMicrophoneVolumeKeyDisplayString";

		// Token: 0x04001A1E RID: 6686
		internal const string MediaDecreaseMicrophoneVolumeText = "MediaDecreaseMicrophoneVolumeText";

		// Token: 0x04001A1F RID: 6687
		internal const string MediaDecreaseTrebleKey = "MediaDecreaseTrebleKey";

		// Token: 0x04001A20 RID: 6688
		internal const string MediaDecreaseTrebleKeyDisplayString = "MediaDecreaseTrebleKeyDisplayString";

		// Token: 0x04001A21 RID: 6689
		internal const string MediaDecreaseTrebleText = "MediaDecreaseTrebleText";

		// Token: 0x04001A22 RID: 6690
		internal const string MediaDecreaseVolumeKey = "MediaDecreaseVolumeKey";

		// Token: 0x04001A23 RID: 6691
		internal const string MediaDecreaseVolumeKeyDisplayString = "MediaDecreaseVolumeKeyDisplayString";

		// Token: 0x04001A24 RID: 6692
		internal const string MediaDecreaseVolumeText = "MediaDecreaseVolumeText";

		// Token: 0x04001A25 RID: 6693
		internal const string MediaFastForwardKey = "MediaFastForwardKey";

		// Token: 0x04001A26 RID: 6694
		internal const string MediaFastForwardKeyDisplayString = "MediaFastForwardKeyDisplayString";

		// Token: 0x04001A27 RID: 6695
		internal const string MediaFastForwardText = "MediaFastForwardText";

		// Token: 0x04001A28 RID: 6696
		internal const string MediaIncreaseBassKey = "MediaIncreaseBassKey";

		// Token: 0x04001A29 RID: 6697
		internal const string MediaIncreaseBassKeyDisplayString = "MediaIncreaseBassKeyDisplayString";

		// Token: 0x04001A2A RID: 6698
		internal const string MediaIncreaseBassText = "MediaIncreaseBassText";

		// Token: 0x04001A2B RID: 6699
		internal const string MediaIncreaseMicrophoneVolumeKey = "MediaIncreaseMicrophoneVolumeKey";

		// Token: 0x04001A2C RID: 6700
		internal const string MediaIncreaseMicrophoneVolumeKeyDisplayString = "MediaIncreaseMicrophoneVolumeKeyDisplayString";

		// Token: 0x04001A2D RID: 6701
		internal const string MediaIncreaseMicrophoneVolumeText = "MediaIncreaseMicrophoneVolumeText";

		// Token: 0x04001A2E RID: 6702
		internal const string MediaIncreaseTrebleKey = "MediaIncreaseTrebleKey";

		// Token: 0x04001A2F RID: 6703
		internal const string MediaIncreaseTrebleKeyDisplayString = "MediaIncreaseTrebleKeyDisplayString";

		// Token: 0x04001A30 RID: 6704
		internal const string MediaIncreaseTrebleText = "MediaIncreaseTrebleText";

		// Token: 0x04001A31 RID: 6705
		internal const string MediaIncreaseVolumeKey = "MediaIncreaseVolumeKey";

		// Token: 0x04001A32 RID: 6706
		internal const string MediaIncreaseVolumeKeyDisplayString = "MediaIncreaseVolumeKeyDisplayString";

		// Token: 0x04001A33 RID: 6707
		internal const string MediaIncreaseVolumeText = "MediaIncreaseVolumeText";

		// Token: 0x04001A34 RID: 6708
		internal const string MediaMuteMicrophoneVolumeKey = "MediaMuteMicrophoneVolumeKey";

		// Token: 0x04001A35 RID: 6709
		internal const string MediaMuteMicrophoneVolumeKeyDisplayString = "MediaMuteMicrophoneVolumeKeyDisplayString";

		// Token: 0x04001A36 RID: 6710
		internal const string MediaMuteMicrophoneVolumeText = "MediaMuteMicrophoneVolumeText";

		// Token: 0x04001A37 RID: 6711
		internal const string MediaMuteVolumeKey = "MediaMuteVolumeKey";

		// Token: 0x04001A38 RID: 6712
		internal const string MediaMuteVolumeKeyDisplayString = "MediaMuteVolumeKeyDisplayString";

		// Token: 0x04001A39 RID: 6713
		internal const string MediaMuteVolumeText = "MediaMuteVolumeText";

		// Token: 0x04001A3A RID: 6714
		internal const string MediaNextTrackKey = "MediaNextTrackKey";

		// Token: 0x04001A3B RID: 6715
		internal const string MediaNextTrackKeyDisplayString = "MediaNextTrackKeyDisplayString";

		// Token: 0x04001A3C RID: 6716
		internal const string MediaNextTrackText = "MediaNextTrackText";

		// Token: 0x04001A3D RID: 6717
		internal const string MediaPauseKey = "MediaPauseKey";

		// Token: 0x04001A3E RID: 6718
		internal const string MediaPauseKeyDisplayString = "MediaPauseKeyDisplayString";

		// Token: 0x04001A3F RID: 6719
		internal const string MediaPauseText = "MediaPauseText";

		// Token: 0x04001A40 RID: 6720
		internal const string MediaPlayKey = "MediaPlayKey";

		// Token: 0x04001A41 RID: 6721
		internal const string MediaPlayKeyDisplayString = "MediaPlayKeyDisplayString";

		// Token: 0x04001A42 RID: 6722
		internal const string MediaPlayText = "MediaPlayText";

		// Token: 0x04001A43 RID: 6723
		internal const string MediaPreviousTrackKey = "MediaPreviousTrackKey";

		// Token: 0x04001A44 RID: 6724
		internal const string MediaPreviousTrackKeyDisplayString = "MediaPreviousTrackKeyDisplayString";

		// Token: 0x04001A45 RID: 6725
		internal const string MediaPreviousTrackText = "MediaPreviousTrackText";

		// Token: 0x04001A46 RID: 6726
		internal const string MediaRecordKey = "MediaRecordKey";

		// Token: 0x04001A47 RID: 6727
		internal const string MediaRecordKeyDisplayString = "MediaRecordKeyDisplayString";

		// Token: 0x04001A48 RID: 6728
		internal const string MediaRecordText = "MediaRecordText";

		// Token: 0x04001A49 RID: 6729
		internal const string MediaRewindKey = "MediaRewindKey";

		// Token: 0x04001A4A RID: 6730
		internal const string MediaRewindKeyDisplayString = "MediaRewindKeyDisplayString";

		// Token: 0x04001A4B RID: 6731
		internal const string MediaRewindText = "MediaRewindText";

		// Token: 0x04001A4C RID: 6732
		internal const string MediaSelectKey = "MediaSelectKey";

		// Token: 0x04001A4D RID: 6733
		internal const string MediaSelectKeyDisplayString = "MediaSelectKeyDisplayString";

		// Token: 0x04001A4E RID: 6734
		internal const string MediaSelectText = "MediaSelectText";

		// Token: 0x04001A4F RID: 6735
		internal const string MediaStopKey = "MediaStopKey";

		// Token: 0x04001A50 RID: 6736
		internal const string MediaStopKeyDisplayString = "MediaStopKeyDisplayString";

		// Token: 0x04001A51 RID: 6737
		internal const string MediaStopText = "MediaStopText";

		// Token: 0x04001A52 RID: 6738
		internal const string MediaSystem_ApiInvalidContext = "MediaSystem_ApiInvalidContext";

		// Token: 0x04001A53 RID: 6739
		internal const string MediaSystem_OutOfOrderConnectOrDisconnect = "MediaSystem_OutOfOrderConnectOrDisconnect";

		// Token: 0x04001A54 RID: 6740
		internal const string MediaToggleMicrophoneOnOffKey = "MediaToggleMicrophoneOnOffKey";

		// Token: 0x04001A55 RID: 6741
		internal const string MediaToggleMicrophoneOnOffKeyDisplayString = "MediaToggleMicrophoneOnOffKeyDisplayString";

		// Token: 0x04001A56 RID: 6742
		internal const string MediaToggleMicrophoneOnOffText = "MediaToggleMicrophoneOnOffText";

		// Token: 0x04001A57 RID: 6743
		internal const string MediaTogglePlayPauseKey = "MediaTogglePlayPauseKey";

		// Token: 0x04001A58 RID: 6744
		internal const string MediaTogglePlayPauseKeyDisplayString = "MediaTogglePlayPauseKeyDisplayString";

		// Token: 0x04001A59 RID: 6745
		internal const string MediaTogglePlayPauseText = "MediaTogglePlayPauseText";

		// Token: 0x04001A5A RID: 6746
		internal const string Media_DownloadFailed = "Media_DownloadFailed";

		// Token: 0x04001A5B RID: 6747
		internal const string Media_FileFormatNotSupported = "Media_FileFormatNotSupported";

		// Token: 0x04001A5C RID: 6748
		internal const string Media_FileNotFound = "Media_FileNotFound";

		// Token: 0x04001A5D RID: 6749
		internal const string Media_HardwareVideoAccelerationNotAvailable = "Media_HardwareVideoAccelerationNotAvailable";

		// Token: 0x04001A5E RID: 6750
		internal const string Media_InsufficientVideoResources = "Media_InsufficientVideoResources";

		// Token: 0x04001A5F RID: 6751
		internal const string Media_InvalidArgument = "Media_InvalidArgument";

		// Token: 0x04001A60 RID: 6752
		internal const string Media_InvalidWmpVersion = "Media_InvalidWmpVersion";

		// Token: 0x04001A61 RID: 6753
		internal const string Media_LogonFailure = "Media_LogonFailure";

		// Token: 0x04001A62 RID: 6754
		internal const string Media_NotAllowedWhileTimingEngineInControl = "Media_NotAllowedWhileTimingEngineInControl";

		// Token: 0x04001A63 RID: 6755
		internal const string Media_PackURIsAreNotSupported = "Media_PackURIsAreNotSupported";

		// Token: 0x04001A64 RID: 6756
		internal const string Media_PlayerIsClosed = "Media_PlayerIsClosed";

		// Token: 0x04001A65 RID: 6757
		internal const string Media_PlaylistFormatNotSupported = "Media_PlaylistFormatNotSupported";

		// Token: 0x04001A66 RID: 6758
		internal const string Media_StreamClosed = "Media_StreamClosed";

		// Token: 0x04001A67 RID: 6759
		internal const string Media_UninitializedResource = "Media_UninitializedResource";

		// Token: 0x04001A68 RID: 6760
		internal const string Media_UnknownChannelType = "Media_UnknownChannelType";

		// Token: 0x04001A69 RID: 6761
		internal const string Media_UnknownMediaExecption = "Media_UnknownMediaExecption";

		// Token: 0x04001A6A RID: 6762
		internal const string Media_UriNotSpecified = "Media_UriNotSpecified";

		// Token: 0x04001A6B RID: 6763
		internal const string MethodCallNotAllowed = "MethodCallNotAllowed";

		// Token: 0x04001A6C RID: 6764
		internal const string MilErr_UnsupportedVersion = "MilErr_UnsupportedVersion";

		// Token: 0x04001A6D RID: 6765
		internal const string Mismatched_RoutedEvent = "Mismatched_RoutedEvent";

		// Token: 0x04001A6E RID: 6766
		internal const string MoveDownKeyDisplayString = "MoveDownKeyDisplayString";

		// Token: 0x04001A6F RID: 6767
		internal const string MoveDownText = "MoveDownText";

		// Token: 0x04001A70 RID: 6768
		internal const string MoveFocusBackKeyDisplayString = "MoveFocusBackKeyDisplayString";

		// Token: 0x04001A71 RID: 6769
		internal const string MoveFocusBackText = "MoveFocusBackText";

		// Token: 0x04001A72 RID: 6770
		internal const string MoveFocusDownKeyDisplayString = "MoveFocusDownKeyDisplayString";

		// Token: 0x04001A73 RID: 6771
		internal const string MoveFocusDownText = "MoveFocusDownText";

		// Token: 0x04001A74 RID: 6772
		internal const string MoveFocusForwardKeyDisplayString = "MoveFocusForwardKeyDisplayString";

		// Token: 0x04001A75 RID: 6773
		internal const string MoveFocusForwardText = "MoveFocusForwardText";

		// Token: 0x04001A76 RID: 6774
		internal const string MoveFocusPageDownKeyDisplayString = "MoveFocusPageDownKeyDisplayString";

		// Token: 0x04001A77 RID: 6775
		internal const string MoveFocusPageDownText = "MoveFocusPageDownText";

		// Token: 0x04001A78 RID: 6776
		internal const string MoveFocusPageUpKeyDisplayString = "MoveFocusPageUpKeyDisplayString";

		// Token: 0x04001A79 RID: 6777
		internal const string MoveFocusPageUpText = "MoveFocusPageUpText";

		// Token: 0x04001A7A RID: 6778
		internal const string MoveFocusUpKeyDisplayString = "MoveFocusUpKeyDisplayString";

		// Token: 0x04001A7B RID: 6779
		internal const string MoveFocusUpText = "MoveFocusUpText";

		// Token: 0x04001A7C RID: 6780
		internal const string MoveLeftKeyDisplayString = "MoveLeftKeyDisplayString";

		// Token: 0x04001A7D RID: 6781
		internal const string MoveLeftText = "MoveLeftText";

		// Token: 0x04001A7E RID: 6782
		internal const string MoveRightKeyDisplayString = "MoveRightKeyDisplayString";

		// Token: 0x04001A7F RID: 6783
		internal const string MoveRightText = "MoveRightText";

		// Token: 0x04001A80 RID: 6784
		internal const string MoveToEndKeyDisplayString = "MoveToEndKeyDisplayString";

		// Token: 0x04001A81 RID: 6785
		internal const string MoveToEndText = "MoveToEndText";

		// Token: 0x04001A82 RID: 6786
		internal const string MoveToHomeKeyDisplayString = "MoveToHomeKeyDisplayString";

		// Token: 0x04001A83 RID: 6787
		internal const string MoveToHomeText = "MoveToHomeText";

		// Token: 0x04001A84 RID: 6788
		internal const string MoveToPageDownKeyDisplayString = "MoveToPageDownKeyDisplayString";

		// Token: 0x04001A85 RID: 6789
		internal const string MoveToPageDownText = "MoveToPageDownText";

		// Token: 0x04001A86 RID: 6790
		internal const string MoveToPageUpKeyDisplayString = "MoveToPageUpKeyDisplayString";

		// Token: 0x04001A87 RID: 6791
		internal const string MoveToPageUpText = "MoveToPageUpText";

		// Token: 0x04001A88 RID: 6792
		internal const string MoveUpKeyDisplayString = "MoveUpKeyDisplayString";

		// Token: 0x04001A89 RID: 6793
		internal const string MoveUpText = "MoveUpText";

		// Token: 0x04001A8A RID: 6794
		internal const string MultiSingleton = "MultiSingleton";

		// Token: 0x04001A8B RID: 6795
		internal const string NavigateJournalKey = "NavigateJournalKey";

		// Token: 0x04001A8C RID: 6796
		internal const string NavigateJournalKeyDisplayString = "NavigateJournalKeyDisplayString";

		// Token: 0x04001A8D RID: 6797
		internal const string NavigateJournalText = "NavigateJournalText";

		// Token: 0x04001A8E RID: 6798
		internal const string NewKeyDisplayString = "NewKeyDisplayString";

		// Token: 0x04001A8F RID: 6799
		internal const string NewText = "NewText";

		// Token: 0x04001A90 RID: 6800
		internal const string NextPageKey = "NextPageKey";

		// Token: 0x04001A91 RID: 6801
		internal const string NextPageKeyDisplayString = "NextPageKeyDisplayString";

		// Token: 0x04001A92 RID: 6802
		internal const string NextPageText = "NextPageText";

		// Token: 0x04001A93 RID: 6803
		internal const string NonCLSException = "NonCLSException";

		// Token: 0x04001A94 RID: 6804
		internal const string NonPackAppAbsoluteUriNotAllowed = "NonPackAppAbsoluteUriNotAllowed";

		// Token: 0x04001A95 RID: 6805
		internal const string NonWhiteSpaceInAddText = "NonWhiteSpaceInAddText";

		// Token: 0x04001A96 RID: 6806
		internal const string NotACommandText = "NotACommandText";

		// Token: 0x04001A97 RID: 6807
		internal const string NotAllowedPackageUri = "NotAllowedPackageUri";

		// Token: 0x04001A98 RID: 6808
		internal const string NotAllowedToAccessStagingArea = "NotAllowedToAccessStagingArea";

		// Token: 0x04001A99 RID: 6809
		internal const string NotInInitialization = "NotInInitialization";

		// Token: 0x04001A9A RID: 6810
		internal const string NullBaseUriParam = "NullBaseUriParam";

		// Token: 0x04001A9B RID: 6811
		internal const string NullHwnd = "NullHwnd";

		// Token: 0x04001A9C RID: 6812
		internal const string OffsetNegative = "OffsetNegative";

		// Token: 0x04001A9D RID: 6813
		internal const string OleRegisterDragDropFailure = "OleRegisterDragDropFailure";

		// Token: 0x04001A9E RID: 6814
		internal const string OleRevokeDragDropFailure = "OleRevokeDragDropFailure";

		// Token: 0x04001A9F RID: 6815
		internal const string OleServicesContext_oleInitializeFailure = "OleServicesContext_oleInitializeFailure";

		// Token: 0x04001AA0 RID: 6816
		internal const string OleServicesContext_ThreadMustBeSTA = "OleServicesContext_ThreadMustBeSTA";

		// Token: 0x04001AA1 RID: 6817
		internal const string OnlyAcceptsKeyMessages = "OnlyAcceptsKeyMessages";

		// Token: 0x04001AA2 RID: 6818
		internal const string OnlyOneInitialization = "OnlyOneInitialization";

		// Token: 0x04001AA3 RID: 6819
		internal const string OpenKeyDisplayString = "OpenKeyDisplayString";

		// Token: 0x04001AA4 RID: 6820
		internal const string OpenText = "OpenText";

		// Token: 0x04001AA5 RID: 6821
		internal const string OptimalParagraphMustWrap = "OptimalParagraphMustWrap";

		// Token: 0x04001AA6 RID: 6822
		internal const string PackageAlreadyExists = "PackageAlreadyExists";

		// Token: 0x04001AA7 RID: 6823
		internal const string PackWebRequestCachePolicyIllegal = "PackWebRequestCachePolicyIllegal";

		// Token: 0x04001AA8 RID: 6824
		internal const string PaginatorMissingContentPosition = "PaginatorMissingContentPosition";

		// Token: 0x04001AA9 RID: 6825
		internal const string PaginatorNegativePageNumber = "PaginatorNegativePageNumber";

		// Token: 0x04001AAA RID: 6826
		internal const string ParameterCannotBeGreaterThan = "ParameterCannotBeGreaterThan";

		// Token: 0x04001AAB RID: 6827
		internal const string ParameterCannotBeLessThan = "ParameterCannotBeLessThan";

		// Token: 0x04001AAC RID: 6828
		internal const string ParameterCannotBeNegative = "ParameterCannotBeNegative";

		// Token: 0x04001AAD RID: 6829
		internal const string ParameterMustBeBetween = "ParameterMustBeBetween";

		// Token: 0x04001AAE RID: 6830
		internal const string ParameterMustBeGreaterThanZero = "ParameterMustBeGreaterThanZero";

		// Token: 0x04001AAF RID: 6831
		internal const string ParameterValueCannotBeInfinity = "ParameterValueCannotBeInfinity";

		// Token: 0x04001AB0 RID: 6832
		internal const string ParameterValueCannotBeNaN = "ParameterValueCannotBeNaN";

		// Token: 0x04001AB1 RID: 6833
		internal const string ParameterValueCannotBeNegative = "ParameterValueCannotBeNegative";

		// Token: 0x04001AB2 RID: 6834
		internal const string ParameterValueMustBeGreaterThanZero = "ParameterValueMustBeGreaterThanZero";

		// Token: 0x04001AB3 RID: 6835
		internal const string Parsers_IllegalToken = "Parsers_IllegalToken";

		// Token: 0x04001AB4 RID: 6836
		internal const string Parsers_IllegalToken_250_Chars = "Parsers_IllegalToken_250_Chars";

		// Token: 0x04001AB5 RID: 6837
		internal const string Parser_BadForm = "Parser_BadForm";

		// Token: 0x04001AB6 RID: 6838
		internal const string Parser_Empty = "Parser_Empty";

		// Token: 0x04001AB7 RID: 6839
		internal const string Parser_UnexpectedToken = "Parser_UnexpectedToken";

		// Token: 0x04001AB8 RID: 6840
		internal const string PasteKeyDisplayString = "PasteKeyDisplayString";

		// Token: 0x04001AB9 RID: 6841
		internal const string PasteText = "PasteText";

		// Token: 0x04001ABA RID: 6842
		internal const string PathGeometry_InternalReadBackError = "PathGeometry_InternalReadBackError";

		// Token: 0x04001ABB RID: 6843
		internal const string PathTooLongExceptionWithFileName = "PathTooLongExceptionWithFileName";

		// Token: 0x04001ABC RID: 6844
		internal const string Penservice_Disposed = "Penservice_Disposed";

		// Token: 0x04001ABD RID: 6845
		internal const string PenService_InvalidPacketData = "PenService_InvalidPacketData";

		// Token: 0x04001ABE RID: 6846
		internal const string PenService_WindowAlreadyRegistered = "PenService_WindowAlreadyRegistered";

		// Token: 0x04001ABF RID: 6847
		internal const string PenService_WindowNotRegistered = "PenService_WindowNotRegistered";

		// Token: 0x04001AC0 RID: 6848
		internal const string PreviousPageKey = "PreviousPageKey";

		// Token: 0x04001AC1 RID: 6849
		internal const string PreviousPageKeyDisplayString = "PreviousPageKeyDisplayString";

		// Token: 0x04001AC2 RID: 6850
		internal const string PreviousPageText = "PreviousPageText";

		// Token: 0x04001AC3 RID: 6851
		internal const string PrintKeyDisplayString = "PrintKeyDisplayString";

		// Token: 0x04001AC4 RID: 6852
		internal const string PrintPreviewKeyDisplayString = "PrintPreviewKeyDisplayString";

		// Token: 0x04001AC5 RID: 6853
		internal const string PrintPreviewText = "PrintPreviewText";

		// Token: 0x04001AC6 RID: 6854
		internal const string PrintText = "PrintText";

		// Token: 0x04001AC7 RID: 6855
		internal const string PropertiesKeyDisplayString = "PropertiesKeyDisplayString";

		// Token: 0x04001AC8 RID: 6856
		internal const string PropertiesText = "PropertiesText";

		// Token: 0x04001AC9 RID: 6857
		internal const string PropertyCannotBeNegative = "PropertyCannotBeNegative";

		// Token: 0x04001ACA RID: 6858
		internal const string PropertyMustBeGreaterThanZero = "PropertyMustBeGreaterThanZero";

		// Token: 0x04001ACB RID: 6859
		internal const string PropertyOfClassCannotBeGreaterThan = "PropertyOfClassCannotBeGreaterThan";

		// Token: 0x04001ACC RID: 6860
		internal const string PropertyOfClassCannotBeNull = "PropertyOfClassCannotBeNull";

		// Token: 0x04001ACD RID: 6861
		internal const string PropertyOfClassMustBeGreaterThanZero = "PropertyOfClassMustBeGreaterThanZero";

		// Token: 0x04001ACE RID: 6862
		internal const string PropertyValueCannotBeNaN = "PropertyValueCannotBeNaN";

		// Token: 0x04001ACF RID: 6863
		internal const string Quaternion_ZeroAxisSpecified = "Quaternion_ZeroAxisSpecified";

		// Token: 0x04001AD0 RID: 6864
		internal const string QueryLineFailure = "QueryLineFailure";

		// Token: 0x04001AD1 RID: 6865
		internal const string ReadCountNegative = "ReadCountNegative";

		// Token: 0x04001AD2 RID: 6866
		internal const string ReadOnlyInputGesturesCollection = "ReadOnlyInputGesturesCollection";

		// Token: 0x04001AD3 RID: 6867
		internal const string Rect3D_CannotCallMethod = "Rect3D_CannotCallMethod";

		// Token: 0x04001AD4 RID: 6868
		internal const string Rect3D_CannotModifyEmptyRect = "Rect3D_CannotModifyEmptyRect";

		// Token: 0x04001AD5 RID: 6869
		internal const string Rect_Empty = "Rect_Empty";

		// Token: 0x04001AD6 RID: 6870
		internal const string RedoKeyDisplayString = "RedoKeyDisplayString";

		// Token: 0x04001AD7 RID: 6871
		internal const string RedoText = "RedoText";

		// Token: 0x04001AD8 RID: 6872
		internal const string ReentrantVisualTreeChangeError = "ReentrantVisualTreeChangeError";

		// Token: 0x04001AD9 RID: 6873
		internal const string ReentrantVisualTreeChangeWarning = "ReentrantVisualTreeChangeWarning";

		// Token: 0x04001ADA RID: 6874
		internal const string RefreshKeyDisplayString = "RefreshKeyDisplayString";

		// Token: 0x04001ADB RID: 6875
		internal const string RefreshText = "RefreshText";

		// Token: 0x04001ADC RID: 6876
		internal const string RelievePenaltyResourceFailure = "RelievePenaltyResourceFailure";

		// Token: 0x04001ADD RID: 6877
		internal const string ReplaceKeyDisplayString = "ReplaceKeyDisplayString";

		// Token: 0x04001ADE RID: 6878
		internal const string ReplaceText = "ReplaceText";

		// Token: 0x04001ADF RID: 6879
		internal const string RequestAlreadyStarted = "RequestAlreadyStarted";

		// Token: 0x04001AE0 RID: 6880
		internal const string RequiresSTA = "RequiresSTA";

		// Token: 0x04001AE1 RID: 6881
		internal const string ResourceNotFoundUnderCacheOnlyPolicy = "ResourceNotFoundUnderCacheOnlyPolicy";

		// Token: 0x04001AE2 RID: 6882
		internal const string RoutedEventArgsMustHaveRoutedEvent = "RoutedEventArgsMustHaveRoutedEvent";

		// Token: 0x04001AE3 RID: 6883
		internal const string RoutedEventCannotChangeWhileRouting = "RoutedEventCannotChangeWhileRouting";

		// Token: 0x04001AE4 RID: 6884
		internal const string SaveAsText = "SaveAsText";

		// Token: 0x04001AE5 RID: 6885
		internal const string SaveKeyDisplayString = "SaveKeyDisplayString";

		// Token: 0x04001AE6 RID: 6886
		internal const string SaveText = "SaveText";

		// Token: 0x04001AE7 RID: 6887
		internal const string SCDataChanged = "SCDataChanged";

		// Token: 0x04001AE8 RID: 6888
		internal const string SCErasePath = "SCErasePath";

		// Token: 0x04001AE9 RID: 6889
		internal const string SCEraseShape = "SCEraseShape";

		// Token: 0x04001AEA RID: 6890
		internal const string SchemaInvalidForTransport = "SchemaInvalidForTransport";

		// Token: 0x04001AEB RID: 6891
		internal const string ScopeMustBeUIElementOrContent = "ScopeMustBeUIElementOrContent";

		// Token: 0x04001AEC RID: 6892
		internal const string ScrollByLineKey = "ScrollByLineKey";

		// Token: 0x04001AED RID: 6893
		internal const string ScrollByLineKeyDisplayString = "ScrollByLineKeyDisplayString";

		// Token: 0x04001AEE RID: 6894
		internal const string ScrollByLineText = "ScrollByLineText";

		// Token: 0x04001AEF RID: 6895
		internal const string ScrollPageDownKeyDisplayString = "ScrollPageDownKeyDisplayString";

		// Token: 0x04001AF0 RID: 6896
		internal const string ScrollPageDownText = "ScrollPageDownText";

		// Token: 0x04001AF1 RID: 6897
		internal const string ScrollPageLeftKey = "ScrollPageLeftKey";

		// Token: 0x04001AF2 RID: 6898
		internal const string ScrollPageLeftKeyDisplayString = "ScrollPageLeftKeyDisplayString";

		// Token: 0x04001AF3 RID: 6899
		internal const string ScrollPageLeftText = "ScrollPageLeftText";

		// Token: 0x04001AF4 RID: 6900
		internal const string ScrollPageRightKey = "ScrollPageRightKey";

		// Token: 0x04001AF5 RID: 6901
		internal const string ScrollPageRightKeyDisplayString = "ScrollPageRightKeyDisplayString";

		// Token: 0x04001AF6 RID: 6902
		internal const string ScrollPageRightText = "ScrollPageRightText";

		// Token: 0x04001AF7 RID: 6903
		internal const string ScrollPageUpKeyDisplayString = "ScrollPageUpKeyDisplayString";

		// Token: 0x04001AF8 RID: 6904
		internal const string ScrollPageUpText = "ScrollPageUpText";

		// Token: 0x04001AF9 RID: 6905
		internal const string SearchKey = "SearchKey";

		// Token: 0x04001AFA RID: 6906
		internal const string SearchKeyDisplayString = "SearchKeyDisplayString";

		// Token: 0x04001AFB RID: 6907
		internal const string SearchText = "SearchText";

		// Token: 0x04001AFC RID: 6908
		internal const string SecurityExceptionForSettingSandboxExternalToTrue = "SecurityExceptionForSettingSandboxExternalToTrue";

		// Token: 0x04001AFD RID: 6909
		internal const string SeekNegative = "SeekNegative";

		// Token: 0x04001AFE RID: 6910
		internal const string SeekOriginInvalid = "SeekOriginInvalid";

		// Token: 0x04001AFF RID: 6911
		internal const string SelectAllKeyDisplayString = "SelectAllKeyDisplayString";

		// Token: 0x04001B00 RID: 6912
		internal const string SelectAllText = "SelectAllText";

		// Token: 0x04001B01 RID: 6913
		internal const string SelectToEndKeyDisplayString = "SelectToEndKeyDisplayString";

		// Token: 0x04001B02 RID: 6914
		internal const string SelectToEndText = "SelectToEndText";

		// Token: 0x04001B03 RID: 6915
		internal const string SelectToHomeKeyDisplayString = "SelectToHomeKeyDisplayString";

		// Token: 0x04001B04 RID: 6916
		internal const string SelectToHomeText = "SelectToHomeText";

		// Token: 0x04001B05 RID: 6917
		internal const string SelectToPageDownKeyDisplayString = "SelectToPageDownKeyDisplayString";

		// Token: 0x04001B06 RID: 6918
		internal const string SelectToPageDownText = "SelectToPageDownText";

		// Token: 0x04001B07 RID: 6919
		internal const string SelectToPageUpKeyDisplayString = "SelectToPageUpKeyDisplayString";

		// Token: 0x04001B08 RID: 6920
		internal const string SelectToPageUpText = "SelectToPageUpText";

		// Token: 0x04001B09 RID: 6921
		internal const string SetBreakingFailure = "SetBreakingFailure";

		// Token: 0x04001B0A RID: 6922
		internal const string SetDocFailure = "SetDocFailure";

		// Token: 0x04001B0B RID: 6923
		internal const string SetFocusFailed = "SetFocusFailed";

		// Token: 0x04001B0C RID: 6924
		internal const string SetLengthNotSupported = "SetLengthNotSupported";

		// Token: 0x04001B0D RID: 6925
		internal const string SetTabsFailure = "SetTabsFailure";

		// Token: 0x04001B0E RID: 6926
		internal const string SidewaysRTLTextIsNotSupported = "SidewaysRTLTextIsNotSupported";

		// Token: 0x04001B0F RID: 6927
		internal const string Size3D_CannotModifyEmptySize = "Size3D_CannotModifyEmptySize";

		// Token: 0x04001B10 RID: 6928
		internal const string Size3D_DimensionCannotBeNegative = "Size3D_DimensionCannotBeNegative";

		// Token: 0x04001B11 RID: 6929
		internal const string SourceNotSet = "SourceNotSet";

		// Token: 0x04001B12 RID: 6930
		internal const string SpecificNumberCultureRequired = "SpecificNumberCultureRequired";

		// Token: 0x04001B13 RID: 6931
		internal const string StopKeyDisplayString = "StopKeyDisplayString";

		// Token: 0x04001B14 RID: 6932
		internal const string StopText = "StopText";

		// Token: 0x04001B15 RID: 6933
		internal const string StreamGeometry_NeedBeginFigure = "StreamGeometry_NeedBeginFigure";

		// Token: 0x04001B16 RID: 6934
		internal const string StringEmpty = "StringEmpty";

		// Token: 0x04001B17 RID: 6935
		internal const string StrokeCollectionCountTooBig = "StrokeCollectionCountTooBig";

		// Token: 0x04001B18 RID: 6936
		internal const string StrokeCollectionIsReadOnly = "StrokeCollectionIsReadOnly";

		// Token: 0x04001B19 RID: 6937
		internal const string StrokeIsDuplicated = "StrokeIsDuplicated";

		// Token: 0x04001B1A RID: 6938
		internal const string StrokesNotContiguously = "StrokesNotContiguously";

		// Token: 0x04001B1B RID: 6939
		internal const string Stylus_CanOnlyCallForDownMoveOrUp = "Stylus_CanOnlyCallForDownMoveOrUp";

		// Token: 0x04001B1C RID: 6940
		internal const string Stylus_EnumeratorFailure = "Stylus_EnumeratorFailure";

		// Token: 0x04001B1D RID: 6941
		internal const string Stylus_IndexOutOfRange = "Stylus_IndexOutOfRange";

		// Token: 0x04001B1E RID: 6942
		internal const string Stylus_InvalidMax = "Stylus_InvalidMax";

		// Token: 0x04001B1F RID: 6943
		internal const string Stylus_MatrixNotInvertable = "Stylus_MatrixNotInvertable";

		// Token: 0x04001B20 RID: 6944
		internal const string Stylus_MustBeDownToCallReset = "Stylus_MustBeDownToCallReset";

		// Token: 0x04001B21 RID: 6945
		internal const string Stylus_PenContextFailure = "Stylus_PenContextFailure";

		// Token: 0x04001B22 RID: 6946
		internal const string Stylus_PlugInIsDuplicated = "Stylus_PlugInIsDuplicated";

		// Token: 0x04001B23 RID: 6947
		internal const string Stylus_PlugInIsNull = "Stylus_PlugInIsNull";

		// Token: 0x04001B24 RID: 6948
		internal const string Stylus_PlugInNotExist = "Stylus_PlugInNotExist";

		// Token: 0x04001B25 RID: 6949
		internal const string Stylus_StylusPointsCantBeEmpty = "Stylus_StylusPointsCantBeEmpty";

		// Token: 0x04001B26 RID: 6950
		internal const string TextBreakpointHasBeenDisposed = "TextBreakpointHasBeenDisposed";

		// Token: 0x04001B27 RID: 6951
		internal const string TextCompositionManager_NoInputManager = "TextCompositionManager_NoInputManager";

		// Token: 0x04001B28 RID: 6952
		internal const string TextCompositionManager_TextCompositionHasDone = "TextCompositionManager_TextCompositionHasDone";

		// Token: 0x04001B29 RID: 6953
		internal const string TextCompositionManager_TextCompositionHasStarted = "TextCompositionManager_TextCompositionHasStarted";

		// Token: 0x04001B2A RID: 6954
		internal const string TextCompositionManager_TextCompositionNotStarted = "TextCompositionManager_TextCompositionNotStarted";

		// Token: 0x04001B2B RID: 6955
		internal const string TextComposition_NullResultText = "TextComposition_NullResultText";

		// Token: 0x04001B2C RID: 6956
		internal const string TextFormatterReentranceProhibited = "TextFormatterReentranceProhibited";

		// Token: 0x04001B2D RID: 6957
		internal const string TextLineHasBeenDisposed = "TextLineHasBeenDisposed";

		// Token: 0x04001B2E RID: 6958
		internal const string TextObjectMetrics_WidthOutOfRange = "TextObjectMetrics_WidthOutOfRange";

		// Token: 0x04001B2F RID: 6959
		internal const string TextPenaltyModuleHasBeenDisposed = "TextPenaltyModuleHasBeenDisposed";

		// Token: 0x04001B30 RID: 6960
		internal const string TextProvider_InvalidChild = "TextProvider_InvalidChild";

		// Token: 0x04001B31 RID: 6961
		internal const string TextRangeProvider_InvalidRangeProvider = "TextRangeProvider_InvalidRangeProvider";

		// Token: 0x04001B32 RID: 6962
		internal const string TextRunPropertiesCannotBeNull = "TextRunPropertiesCannotBeNull";

		// Token: 0x04001B33 RID: 6963
		internal const string Timing_AccelAndDecelGreaterThanOne = "Timing_AccelAndDecelGreaterThanOne";

		// Token: 0x04001B34 RID: 6964
		internal const string Timing_CanSlipOnlyOnSimpleTimelines = "Timing_CanSlipOnlyOnSimpleTimelines";

		// Token: 0x04001B35 RID: 6965
		internal const string Timing_ChildMustBeTimeline = "Timing_ChildMustBeTimeline";

		// Token: 0x04001B36 RID: 6966
		internal const string Timing_CreateClockMustReturnNewClock = "Timing_CreateClockMustReturnNewClock";

		// Token: 0x04001B37 RID: 6967
		internal const string Timing_DifferentThreads = "Timing_DifferentThreads";

		// Token: 0x04001B38 RID: 6968
		internal const string Timing_EnumeratorInvalidated = "Timing_EnumeratorInvalidated";

		// Token: 0x04001B39 RID: 6969
		internal const string Timing_EnumeratorOutOfRange = "Timing_EnumeratorOutOfRange";

		// Token: 0x04001B3A RID: 6970
		internal const string Timing_InvalidArgAccelAndDecel = "Timing_InvalidArgAccelAndDecel";

		// Token: 0x04001B3B RID: 6971
		internal const string Timing_InvalidArgFiniteNonNegative = "Timing_InvalidArgFiniteNonNegative";

		// Token: 0x04001B3C RID: 6972
		internal const string Timing_InvalidArgFinitePositive = "Timing_InvalidArgFinitePositive";

		// Token: 0x04001B3D RID: 6973
		internal const string Timing_InvalidArgNonNegative = "Timing_InvalidArgNonNegative";

		// Token: 0x04001B3E RID: 6974
		internal const string Timing_InvalidArgPositive = "Timing_InvalidArgPositive";

		// Token: 0x04001B3F RID: 6975
		internal const string Timing_NoTextChildren = "Timing_NoTextChildren";

		// Token: 0x04001B40 RID: 6976
		internal const string Timing_NotTimeSpan = "Timing_NotTimeSpan";

		// Token: 0x04001B41 RID: 6977
		internal const string Timing_OperationEnqueuedOutOfOrder = "Timing_OperationEnqueuedOutOfOrder";

		// Token: 0x04001B42 RID: 6978
		internal const string Timing_RepeatBehaviorInvalidIterationCount = "Timing_RepeatBehaviorInvalidIterationCount";

		// Token: 0x04001B43 RID: 6979
		internal const string Timing_RepeatBehaviorInvalidRepeatDuration = "Timing_RepeatBehaviorInvalidRepeatDuration";

		// Token: 0x04001B44 RID: 6980
		internal const string Timing_RepeatBehaviorNotIterationCount = "Timing_RepeatBehaviorNotIterationCount";

		// Token: 0x04001B45 RID: 6981
		internal const string Timing_RepeatBehaviorNotRepeatDuration = "Timing_RepeatBehaviorNotRepeatDuration";

		// Token: 0x04001B46 RID: 6982
		internal const string Timing_SeekDestinationAmbiguousDueToSlip = "Timing_SeekDestinationAmbiguousDueToSlip";

		// Token: 0x04001B47 RID: 6983
		internal const string Timing_SeekDestinationIndefinite = "Timing_SeekDestinationIndefinite";

		// Token: 0x04001B48 RID: 6984
		internal const string Timing_SeekDestinationNegative = "Timing_SeekDestinationNegative";

		// Token: 0x04001B49 RID: 6985
		internal const string Timing_SkipToFillDestinationIndefinite = "Timing_SkipToFillDestinationIndefinite";

		// Token: 0x04001B4A RID: 6986
		internal const string Timing_SlipBehavior_SlipOnlyOnSimpleTimelines = "Timing_SlipBehavior_SlipOnlyOnSimpleTimelines";

		// Token: 0x04001B4B RID: 6987
		internal const string Timing_SlipBehavior_SyncOnlyWithSimpleParents = "Timing_SlipBehavior_SyncOnlyWithSimpleParents";

		// Token: 0x04001B4C RID: 6988
		internal const string TokenizerHelperEmptyToken = "TokenizerHelperEmptyToken";

		// Token: 0x04001B4D RID: 6989
		internal const string TokenizerHelperExtraDataEncountered = "TokenizerHelperExtraDataEncountered";

		// Token: 0x04001B4E RID: 6990
		internal const string TokenizerHelperMissingEndQuote = "TokenizerHelperMissingEndQuote";

		// Token: 0x04001B4F RID: 6991
		internal const string TokenizerHelperPrematureStringTermination = "TokenizerHelperPrematureStringTermination";

		// Token: 0x04001B50 RID: 6992
		internal const string TooManyGlyphRuns = "TooManyGlyphRuns";

		// Token: 0x04001B51 RID: 6993
		internal const string TooManyRoutedEvents = "TooManyRoutedEvents";

		// Token: 0x04001B52 RID: 6994
		internal const string Touch_Category = "Touch_Category";

		// Token: 0x04001B53 RID: 6995
		internal const string Touch_DeviceAlreadyActivated = "Touch_DeviceAlreadyActivated";

		// Token: 0x04001B54 RID: 6996
		internal const string Touch_DeviceNotActivated = "Touch_DeviceNotActivated";

		// Token: 0x04001B55 RID: 6997
		internal const string TreeLoop = "TreeLoop";

		// Token: 0x04001B56 RID: 6998
		internal const string TypeMetadataCannotChangeAfterUse = "TypeMetadataCannotChangeAfterUse";

		// Token: 0x04001B57 RID: 6999
		internal const string UIElement_Layout_InfinityArrange = "UIElement_Layout_InfinityArrange";

		// Token: 0x04001B58 RID: 7000
		internal const string UIElement_Layout_NaNMeasure = "UIElement_Layout_NaNMeasure";

		// Token: 0x04001B59 RID: 7001
		internal const string UIElement_Layout_NaNReturned = "UIElement_Layout_NaNReturned";

		// Token: 0x04001B5A RID: 7002
		internal const string UIElement_Layout_PositiveInfinityReturned = "UIElement_Layout_PositiveInfinityReturned";

		// Token: 0x04001B5B RID: 7003
		internal const string UnauthorizedAccessExceptionWithFileName = "UnauthorizedAccessExceptionWithFileName";

		// Token: 0x04001B5C RID: 7004
		internal const string UndoKeyDisplayString = "UndoKeyDisplayString";

		// Token: 0x04001B5D RID: 7005
		internal const string UndoText = "UndoText";

		// Token: 0x04001B5E RID: 7006
		internal const string UnexpectedParameterType = "UnexpectedParameterType";

		// Token: 0x04001B5F RID: 7007
		internal const string UnexpectedStroke = "UnexpectedStroke";

		// Token: 0x04001B60 RID: 7008
		internal const string UnknownPathOperationType = "UnknownPathOperationType";

		// Token: 0x04001B61 RID: 7009
		internal const string UnknownStroke = "UnknownStroke";

		// Token: 0x04001B62 RID: 7010
		internal const string UnknownStroke1 = "UnknownStroke1";

		// Token: 0x04001B63 RID: 7011
		internal const string UnknownStroke3 = "UnknownStroke3";

		// Token: 0x04001B64 RID: 7012
		internal const string UnspecifiedGestureConstructionException = "UnspecifiedGestureConstructionException";

		// Token: 0x04001B65 RID: 7013
		internal const string UnspecifiedGestureException = "UnspecifiedGestureException";

		// Token: 0x04001B66 RID: 7014
		internal const string UnspecifiedSetEnabledGesturesException = "UnspecifiedSetEnabledGesturesException";

		// Token: 0x04001B67 RID: 7015
		internal const string Unsupported_MouseAction = "Unsupported_MouseAction";

		// Token: 0x04001B68 RID: 7016
		internal const string UriMustBeAbsolute = "UriMustBeAbsolute";

		// Token: 0x04001B69 RID: 7017
		internal const string UriMustBeFileOrPack = "UriMustBeFileOrPack";

		// Token: 0x04001B6A RID: 7018
		internal const string UriNotAbsolute = "UriNotAbsolute";

		// Token: 0x04001B6B RID: 7019
		internal const string UriSchemeMismatch = "UriSchemeMismatch";

		// Token: 0x04001B6C RID: 7020
		internal const string UsesPerPixelOpacityIsObsolete = "UsesPerPixelOpacityIsObsolete";

		// Token: 0x04001B6D RID: 7021
		internal const string ValueNotValidForGuid = "ValueNotValidForGuid";

		// Token: 0x04001B6E RID: 7022
		internal const string Viewport2DVisual3D_MaterialGroupIsInteractiveMaterial = "Viewport2DVisual3D_MaterialGroupIsInteractiveMaterial";

		// Token: 0x04001B6F RID: 7023
		internal const string Viewport2DVisual3D_MultipleInteractiveMaterials = "Viewport2DVisual3D_MultipleInteractiveMaterials";

		// Token: 0x04001B70 RID: 7024
		internal const string VisualCannotBeDetached = "VisualCannotBeDetached";

		// Token: 0x04001B71 RID: 7025
		internal const string VisualCollection_EntryInUse = "VisualCollection_EntryInUse";

		// Token: 0x04001B72 RID: 7026
		internal const string VisualCollection_NotEnoughCapacity = "VisualCollection_NotEnoughCapacity";

		// Token: 0x04001B73 RID: 7027
		internal const string VisualCollection_ReadOnly = "VisualCollection_ReadOnly";

		// Token: 0x04001B74 RID: 7028
		internal const string VisualCollection_VisualHasParent = "VisualCollection_VisualHasParent";

		// Token: 0x04001B75 RID: 7029
		internal const string VisualTarget_AnotherTargetAlreadyConnected = "VisualTarget_AnotherTargetAlreadyConnected";

		// Token: 0x04001B76 RID: 7030
		internal const string Visual_ArgumentOutOfRange = "Visual_ArgumentOutOfRange";

		// Token: 0x04001B77 RID: 7031
		internal const string Visual_CannotTransformPoint = "Visual_CannotTransformPoint";

		// Token: 0x04001B78 RID: 7032
		internal const string Visual_HasParent = "Visual_HasParent";

		// Token: 0x04001B79 RID: 7033
		internal const string Visual_NoCommonAncestor = "Visual_NoCommonAncestor";

		// Token: 0x04001B7A RID: 7034
		internal const string Visual_NoPresentationSource = "Visual_NoPresentationSource";

		// Token: 0x04001B7B RID: 7035
		internal const string Visual_NotA3DVisual = "Visual_NotA3DVisual";

		// Token: 0x04001B7C RID: 7036
		internal const string Visual_NotADescendant = "Visual_NotADescendant";

		// Token: 0x04001B7D RID: 7037
		internal const string Visual_NotAnAncestor = "Visual_NotAnAncestor";

		// Token: 0x04001B7E RID: 7038
		internal const string Visual_NotAVisual = "Visual_NotAVisual";

		// Token: 0x04001B7F RID: 7039
		internal const string Visual_NotChild = "Visual_NotChild";

		// Token: 0x04001B80 RID: 7040
		internal const string WebRequestTimeout = "WebRequestTimeout";

		// Token: 0x04001B81 RID: 7041
		internal const string WebResponseCloseFailure = "WebResponseCloseFailure";

		// Token: 0x04001B82 RID: 7042
		internal const string WebResponseFailure = "WebResponseFailure";

		// Token: 0x04001B83 RID: 7043
		internal const string WebResponsePartNotFound = "WebResponsePartNotFound";

		// Token: 0x04001B84 RID: 7044
		internal const string WIC_NotInitialized = "WIC_NotInitialized";

		// Token: 0x04001B85 RID: 7045
		internal const string WriteNotSupported = "WriteNotSupported";

		// Token: 0x04001B86 RID: 7046
		internal const string WrongFirstSegment = "WrongFirstSegment";

		// Token: 0x04001B87 RID: 7047
		internal const string XmlLangGetCultureFailure = "XmlLangGetCultureFailure";

		// Token: 0x04001B88 RID: 7048
		internal const string XmlLangGetSpecificCulture = "XmlLangGetSpecificCulture";

		// Token: 0x04001B89 RID: 7049
		internal const string XmlLangMalformed = "XmlLangMalformed";

		// Token: 0x04001B8A RID: 7050
		internal const string ZoomKey = "ZoomKey";

		// Token: 0x04001B8B RID: 7051
		internal const string ZoomKeyDisplayString = "ZoomKeyDisplayString";

		// Token: 0x04001B8C RID: 7052
		internal const string ZoomText = "ZoomText";

		// Token: 0x04001B8D RID: 7053
		internal const string PenImcDllVerificationFailed = "PenImcDllVerificationFailed";

		// Token: 0x04001B8E RID: 7054
		internal const string PenImcSxSRegistrationFailed = "PenImcSxSRegistrationFailed";
	}
}
