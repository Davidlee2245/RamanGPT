using System;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;
using FxResources.System.Xaml;

namespace System
{
	// Token: 0x02000004 RID: 4
	internal static class SRID
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000A RID: 10 RVA: 0x00019BC1 File Offset: 0x000189C1
		internal static ResourceManager ResourceManager
		{
			get
			{
				ResourceManager result;
				if ((result = SRID.s_resourceManager) == null)
				{
					result = (SRID.s_resourceManager = new ResourceManager(typeof(FxResources.System.Xaml.SR)));
				}
				return result;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000B RID: 11 RVA: 0x00019BE1 File Offset: 0x000189E1
		// (set) Token: 0x0600000C RID: 12 RVA: 0x00019BE8 File Offset: 0x000189E8
		internal static CultureInfo Culture { get; set; }

		// Token: 0x0600000D RID: 13 RVA: 0x00019BF0 File Offset: 0x000189F0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static string GetResourceString(string resourceKey, string defaultValue = null)
		{
			return SRID.ResourceManager.GetString(resourceKey, SRID.Culture);
		}

		// Token: 0x04000001 RID: 1
		private static ResourceManager s_resourceManager;

		// Token: 0x04000003 RID: 3
		internal const string APSException = "APSException";

		// Token: 0x04000004 RID: 4
		internal const string AddCollection = "AddCollection";

		// Token: 0x04000005 RID: 5
		internal const string AddDictionary = "AddDictionary";

		// Token: 0x04000006 RID: 6
		internal const string AmbiguousCollectionItemType = "AmbiguousCollectionItemType";

		// Token: 0x04000007 RID: 7
		internal const string AmbiguousDictionaryItemType = "AmbiguousDictionaryItemType";

		// Token: 0x04000008 RID: 8
		internal const string Animation_ChildMustBeKeyFrame = "Animation_ChildMustBeKeyFrame";

		// Token: 0x04000009 RID: 9
		internal const string Animation_InvalidAnimationUsingKeyFramesDuration = "Animation_InvalidAnimationUsingKeyFramesDuration";

		// Token: 0x0400000A RID: 10
		internal const string Animation_InvalidBaseValue = "Animation_InvalidBaseValue";

		// Token: 0x0400000B RID: 11
		internal const string Animation_InvalidResolvedKeyTimes = "Animation_InvalidResolvedKeyTimes";

		// Token: 0x0400000C RID: 12
		internal const string Animation_InvalidTimeKeyTime = "Animation_InvalidTimeKeyTime";

		// Token: 0x0400000D RID: 13
		internal const string Animation_Invalid_DefaultValue = "Animation_Invalid_DefaultValue";

		// Token: 0x0400000E RID: 14
		internal const string Animation_NoTextChildren = "Animation_NoTextChildren";

		// Token: 0x0400000F RID: 15
		internal const string ArgumentRequired = "ArgumentRequired";

		// Token: 0x04000010 RID: 16
		internal const string ArrayAddNotImplemented = "ArrayAddNotImplemented";

		// Token: 0x04000011 RID: 17
		internal const string AssemblyTagMissing = "AssemblyTagMissing";

		// Token: 0x04000012 RID: 18
		internal const string AttachableEventNotImplemented = "AttachableEventNotImplemented";

		// Token: 0x04000013 RID: 19
		internal const string AttachableMemberNotFound = "AttachableMemberNotFound";

		// Token: 0x04000014 RID: 20
		internal const string AttachedPropOnFwdRefTC = "AttachedPropOnFwdRefTC";

		// Token: 0x04000015 RID: 21
		internal const string AttachedPropertyOnDictionaryKey = "AttachedPropertyOnDictionaryKey";

		// Token: 0x04000016 RID: 22
		internal const string AttachedPropertyOnTypeConvertedOrStringProperty = "AttachedPropertyOnTypeConvertedOrStringProperty";

		// Token: 0x04000017 RID: 23
		internal const string AttributeUnhandledKind = "AttributeUnhandledKind";

		// Token: 0x04000018 RID: 24
		internal const string BadInternalsVisibleTo1 = "BadInternalsVisibleTo1";

		// Token: 0x04000019 RID: 25
		internal const string BadInternalsVisibleTo2 = "BadInternalsVisibleTo2";

		// Token: 0x0400001A RID: 26
		internal const string BadMethod = "BadMethod";

		// Token: 0x0400001B RID: 27
		internal const string BadStateObjectWriter = "BadStateObjectWriter";

		// Token: 0x0400001C RID: 28
		internal const string BadXmlnsCompat = "BadXmlnsCompat";

		// Token: 0x0400001D RID: 29
		internal const string BadXmlnsDefinition = "BadXmlnsDefinition";

		// Token: 0x0400001E RID: 30
		internal const string BadXmlnsPrefix = "BadXmlnsPrefix";

		// Token: 0x0400001F RID: 31
		internal const string BuilderStackNotEmptyOnClose = "BuilderStackNotEmptyOnClose";

		// Token: 0x04000020 RID: 32
		internal const string CanConvertFromFailed = "CanConvertFromFailed";

		// Token: 0x04000021 RID: 33
		internal const string CanConvertToFailed = "CanConvertToFailed";

		// Token: 0x04000022 RID: 34
		internal const string CannotAddPositionalParameters = "CannotAddPositionalParameters";

		// Token: 0x04000023 RID: 35
		internal const string CannotConvertStringToType = "CannotConvertStringToType";

		// Token: 0x04000024 RID: 36
		internal const string CannotConvertType = "CannotConvertType";

		// Token: 0x04000025 RID: 37
		internal const string CannotCreateBadEventDelegate = "CannotCreateBadEventDelegate";

		// Token: 0x04000026 RID: 38
		internal const string CannotCreateBadType = "CannotCreateBadType";

		// Token: 0x04000027 RID: 39
		internal const string CannotFindAssembly = "CannotFindAssembly";

		// Token: 0x04000028 RID: 40
		internal const string CannotModifyReadOnlyContainer = "CannotModifyReadOnlyContainer";

		// Token: 0x04000029 RID: 41
		internal const string CannotReassignSchemaContext = "CannotReassignSchemaContext";

		// Token: 0x0400002A RID: 42
		internal const string CannotResolveTypeForFactoryMethod = "CannotResolveTypeForFactoryMethod";

		// Token: 0x0400002B RID: 43
		internal const string CannotRetrievePartsOfWriteOnlyContainer = "CannotRetrievePartsOfWriteOnlyContainer";

		// Token: 0x0400002C RID: 44
		internal const string CannotSetBaseUri = "CannotSetBaseUri";

		// Token: 0x0400002D RID: 45
		internal const string CannotSetSchemaContext = "CannotSetSchemaContext";

		// Token: 0x0400002E RID: 46
		internal const string CannotSetSchemaContextNull = "CannotSetSchemaContextNull";

		// Token: 0x0400002F RID: 47
		internal const string CannotWriteClosedWriter = "CannotWriteClosedWriter";

		// Token: 0x04000030 RID: 48
		internal const string CannotWriteXmlSpacePreserveOnMember = "CannotWriteXmlSpacePreserveOnMember";

		// Token: 0x04000031 RID: 49
		internal const string CantAssignRootInstance = "CantAssignRootInstance";

		// Token: 0x04000032 RID: 50
		internal const string CantCreateUnknownType = "CantCreateUnknownType";

		// Token: 0x04000033 RID: 51
		internal const string CantGetWriteonlyProperty = "CantGetWriteonlyProperty";

		// Token: 0x04000034 RID: 52
		internal const string CantSetReadonlyProperty = "CantSetReadonlyProperty";

		// Token: 0x04000035 RID: 53
		internal const string CantSetUnknownProperty = "CantSetUnknownProperty";

		// Token: 0x04000036 RID: 54
		internal const string CloseInsideTemplate = "CloseInsideTemplate";

		// Token: 0x04000037 RID: 55
		internal const string CloseXamlWriterBeforeReading = "CloseXamlWriterBeforeReading";

		// Token: 0x04000038 RID: 56
		internal const string CollectionCannotContainNulls = "CollectionCannotContainNulls";

		// Token: 0x04000039 RID: 57
		internal const string CollectionNumberOfElementsMustBeLessOrEqualTo = "CollectionNumberOfElementsMustBeLessOrEqualTo";

		// Token: 0x0400003A RID: 58
		internal const string Collection_BadType = "Collection_BadType";

		// Token: 0x0400003B RID: 59
		internal const string Collection_CopyTo_ArrayCannotBeMultidimensional = "Collection_CopyTo_ArrayCannotBeMultidimensional";

		// Token: 0x0400003C RID: 60
		internal const string Collection_CopyTo_IndexGreaterThanOrEqualToArrayLength = "Collection_CopyTo_IndexGreaterThanOrEqualToArrayLength";

		// Token: 0x0400003D RID: 61
		internal const string Collection_CopyTo_NumberOfElementsExceedsArrayLength = "Collection_CopyTo_NumberOfElementsExceedsArrayLength";

		// Token: 0x0400003E RID: 62
		internal const string ConstructImplicitType = "ConstructImplicitType";

		// Token: 0x0400003F RID: 63
		internal const string ConstructorInvocation = "ConstructorInvocation";

		// Token: 0x04000040 RID: 64
		internal const string ConstructorNotFoundForGivenPositionalParameters = "ConstructorNotFoundForGivenPositionalParameters";

		// Token: 0x04000041 RID: 65
		internal const string ConvertFromException = "ConvertFromException";

		// Token: 0x04000042 RID: 66
		internal const string ConvertToException = "ConvertToException";

		// Token: 0x04000043 RID: 67
		internal const string ConverterMustDeriveFromBase = "ConverterMustDeriveFromBase";

		// Token: 0x04000044 RID: 68
		internal const string DefaultAttachablePropertyStoreCannotAddInstance = "DefaultAttachablePropertyStoreCannotAddInstance";

		// Token: 0x04000045 RID: 69
		internal const string DeferredLoad = "DeferredLoad";

		// Token: 0x04000046 RID: 70
		internal const string DeferredPropertyNotCollected = "DeferredPropertyNotCollected";

		// Token: 0x04000047 RID: 71
		internal const string DeferredSave = "DeferredSave";

		// Token: 0x04000048 RID: 72
		internal const string DeferringLoaderInstanceNull = "DeferringLoaderInstanceNull";

		// Token: 0x04000049 RID: 73
		internal const string DependsOnMissing = "DependsOnMissing";

		// Token: 0x0400004A RID: 74
		internal const string DictionaryFirstChanceException = "DictionaryFirstChanceException";

		// Token: 0x0400004B RID: 75
		internal const string DirectiveGetter = "DirectiveGetter";

		// Token: 0x0400004C RID: 76
		internal const string DirectiveMustBeString = "DirectiveMustBeString";

		// Token: 0x0400004D RID: 77
		internal const string DirectiveNotAtRoot = "DirectiveNotAtRoot";

		// Token: 0x0400004E RID: 78
		internal const string DirectiveNotFound = "DirectiveNotFound";

		// Token: 0x0400004F RID: 79
		internal const string DuplicateMemberSet = "DuplicateMemberSet";

		// Token: 0x04000050 RID: 80
		internal const string DuplicateXmlnsCompat = "DuplicateXmlnsCompat";

		// Token: 0x04000051 RID: 81
		internal const string DuplicateXmlnsCompatAcrossAssemblies = "DuplicateXmlnsCompatAcrossAssemblies";

		// Token: 0x04000052 RID: 82
		internal const string Enum_Invalid = "Enum_Invalid";

		// Token: 0x04000053 RID: 83
		internal const string Enumerator_VerifyContext = "Enumerator_VerifyContext";

		// Token: 0x04000054 RID: 84
		internal const string EventCannotBeAssigned = "EventCannotBeAssigned";

		// Token: 0x04000055 RID: 85
		internal const string ExpandPositionalParametersWithReadOnlyProperties = "ExpandPositionalParametersWithReadOnlyProperties";

		// Token: 0x04000056 RID: 86
		internal const string ExpandPositionalParametersWithoutUnderlyingType = "ExpandPositionalParametersWithoutUnderlyingType";

		// Token: 0x04000057 RID: 87
		internal const string ExpandPositionalParametersinTypeWithNoDefaultConstructor = "ExpandPositionalParametersinTypeWithNoDefaultConstructor";

		// Token: 0x04000058 RID: 88
		internal const string ExpectedLoadPermission = "ExpectedLoadPermission";

		// Token: 0x04000059 RID: 89
		internal const string ExpectedObjectMarkupInfo = "ExpectedObjectMarkupInfo";

		// Token: 0x0400005A RID: 90
		internal const string ExpectedQualifiedAssemblyName = "ExpectedQualifiedAssemblyName";

		// Token: 0x0400005B RID: 91
		internal const string ExpectedQualifiedTypeName = "ExpectedQualifiedTypeName";

		// Token: 0x0400005C RID: 92
		internal const string FactoryReturnedNull = "FactoryReturnedNull";

		// Token: 0x0400005D RID: 93
		internal const string FileFormatException = "FileFormatException";

		// Token: 0x0400005E RID: 94
		internal const string FileFormatExceptionWithFileName = "FileFormatExceptionWithFileName";

		// Token: 0x0400005F RID: 95
		internal const string FileNotFoundExceptionMessage = "FileNotFoundExceptionMessage";

		// Token: 0x04000060 RID: 96
		internal const string ForwardRefDirectives = "ForwardRefDirectives";

		// Token: 0x04000061 RID: 97
		internal const string Freezable_CantBeFrozen = "Freezable_CantBeFrozen";

		// Token: 0x04000062 RID: 98
		internal const string FrugalList_CannotPromoteBeyondArray = "FrugalList_CannotPromoteBeyondArray";

		// Token: 0x04000063 RID: 99
		internal const string FrugalList_TargetMapCannotHoldAllData = "FrugalList_TargetMapCannotHoldAllData";

		// Token: 0x04000064 RID: 100
		internal const string GetConverterInstance = "GetConverterInstance";

		// Token: 0x04000065 RID: 101
		internal const string GetItemsException = "GetItemsException";

		// Token: 0x04000066 RID: 102
		internal const string GetItemsReturnedNull = "GetItemsReturnedNull";

		// Token: 0x04000067 RID: 103
		internal const string GetObjectNull = "GetObjectNull";

		// Token: 0x04000068 RID: 104
		internal const string GetTargetTypeOnNonAttachableMember = "GetTargetTypeOnNonAttachableMember";

		// Token: 0x04000069 RID: 105
		internal const string GetValue = "GetValue";

		// Token: 0x0400006A RID: 106
		internal const string GetterOrSetterRequired = "GetterOrSetterRequired";

		// Token: 0x0400006B RID: 107
		internal const string IncorrectGetterParamNum = "IncorrectGetterParamNum";

		// Token: 0x0400006C RID: 108
		internal const string IncorrectSetterParamNum = "IncorrectSetterParamNum";

		// Token: 0x0400006D RID: 109
		internal const string InitializationGuard = "InitializationGuard";

		// Token: 0x0400006E RID: 110
		internal const string InitializationSyntaxWithoutTypeConverter = "InitializationSyntaxWithoutTypeConverter";

		// Token: 0x0400006F RID: 111
		internal const string InvalidCharInTypeName = "InvalidCharInTypeName";

		// Token: 0x04000070 RID: 112
		internal const string InvalidClosingBracketCharacers = "InvalidClosingBracketCharacers";

		// Token: 0x04000071 RID: 113
		internal const string InvalidEvent = "InvalidEvent";

		// Token: 0x04000072 RID: 114
		internal const string InvalidExpression = "InvalidExpression";

		// Token: 0x04000073 RID: 115
		internal const string InvalidPermissionStateValue = "InvalidPermissionStateValue";

		// Token: 0x04000074 RID: 116
		internal const string InvalidPermissionType = "InvalidPermissionType";

		// Token: 0x04000075 RID: 117
		internal const string InvalidTypeArgument = "InvalidTypeArgument";

		// Token: 0x04000076 RID: 118
		internal const string InvalidTypeListString = "InvalidTypeListString";

		// Token: 0x04000077 RID: 119
		internal const string InvalidTypeString = "InvalidTypeString";

		// Token: 0x04000078 RID: 120
		internal const string InvalidXamlMemberName = "InvalidXamlMemberName";

		// Token: 0x04000079 RID: 121
		internal const string LateConstructionDirective = "LateConstructionDirective";

		// Token: 0x0400007A RID: 122
		internal const string LineNumberAndPosition = "LineNumberAndPosition";

		// Token: 0x0400007B RID: 123
		internal const string LineNumberOnly = "LineNumberOnly";

		// Token: 0x0400007C RID: 124
		internal const string ListNotIList = "ListNotIList";

		// Token: 0x0400007D RID: 125
		internal const string MalformedBracketCharacters = "MalformedBracketCharacters";

		// Token: 0x0400007E RID: 126
		internal const string MalformedPropertyName = "MalformedPropertyName";

		// Token: 0x0400007F RID: 127
		internal const string MarkupExtensionArrayBadType = "MarkupExtensionArrayBadType";

		// Token: 0x04000080 RID: 128
		internal const string MarkupExtensionArrayType = "MarkupExtensionArrayType";

		// Token: 0x04000081 RID: 129
		internal const string MarkupExtensionBadStatic = "MarkupExtensionBadStatic";

		// Token: 0x04000082 RID: 130
		internal const string MarkupExtensionNoContext = "MarkupExtensionNoContext";

		// Token: 0x04000083 RID: 131
		internal const string MarkupExtensionStaticMember = "MarkupExtensionStaticMember";

		// Token: 0x04000084 RID: 132
		internal const string MarkupExtensionTypeName = "MarkupExtensionTypeName";

		// Token: 0x04000085 RID: 133
		internal const string MarkupExtensionTypeNameBad = "MarkupExtensionTypeNameBad";

		// Token: 0x04000086 RID: 134
		internal const string MarkupExtensionWithDuplicateArity = "MarkupExtensionWithDuplicateArity";

		// Token: 0x04000087 RID: 135
		internal const string MemberHasInvalidXamlName = "MemberHasInvalidXamlName";

		// Token: 0x04000088 RID: 136
		internal const string MemberIsInternal = "MemberIsInternal";

		// Token: 0x04000089 RID: 137
		internal const string MethodInvocation = "MethodInvocation";

		// Token: 0x0400008A RID: 138
		internal const string MissingAssemblyName = "MissingAssemblyName";

		// Token: 0x0400008B RID: 139
		internal const string MissingCase = "MissingCase";

		// Token: 0x0400008C RID: 140
		internal const string MissingCaseXamlNodes = "MissingCaseXamlNodes";

		// Token: 0x0400008D RID: 141
		internal const string MissingComma1 = "MissingComma1";

		// Token: 0x0400008E RID: 142
		internal const string MissingComma2 = "MissingComma2";

		// Token: 0x0400008F RID: 143
		internal const string MissingImplicitProperty = "MissingImplicitProperty";

		// Token: 0x04000090 RID: 144
		internal const string MissingImplicitPropertyTypeCase = "MissingImplicitPropertyTypeCase";

		// Token: 0x04000091 RID: 145
		internal const string MissingKey = "MissingKey";

		// Token: 0x04000092 RID: 146
		internal const string MissingLookPropertyBit = "MissingLookPropertyBit";

		// Token: 0x04000093 RID: 147
		internal const string MissingNameProvider = "MissingNameProvider";

		// Token: 0x04000094 RID: 148
		internal const string MissingNameResolver = "MissingNameResolver";

		// Token: 0x04000095 RID: 149
		internal const string MissingPropertyCaseClrType = "MissingPropertyCaseClrType";

		// Token: 0x04000096 RID: 150
		internal const string MissingTagInNamespace = "MissingTagInNamespace";

		// Token: 0x04000097 RID: 151
		internal const string MissingTypeConverter = "MissingTypeConverter";

		// Token: 0x04000098 RID: 152
		internal const string MustBeOfType = "MustBeOfType";

		// Token: 0x04000099 RID: 153
		internal const string MustHaveName = "MustHaveName";

		// Token: 0x0400009A RID: 154
		internal const string MustNotCallSetter = "MustNotCallSetter";

		// Token: 0x0400009B RID: 155
		internal const string NameNotFound = "NameNotFound";

		// Token: 0x0400009C RID: 156
		internal const string NameScopeDuplicateNamesNotAllowed = "NameScopeDuplicateNamesNotAllowed";

		// Token: 0x0400009D RID: 157
		internal const string NameScopeException = "NameScopeException";

		// Token: 0x0400009E RID: 158
		internal const string NameScopeInvalidIdentifierName = "NameScopeInvalidIdentifierName";

		// Token: 0x0400009F RID: 159
		internal const string NameScopeNameNotEmptyString = "NameScopeNameNotEmptyString";

		// Token: 0x040000A0 RID: 160
		internal const string NameScopeNameNotFound = "NameScopeNameNotFound";

		// Token: 0x040000A1 RID: 161
		internal const string NameScopeOnRootInstance = "NameScopeOnRootInstance";

		// Token: 0x040000A2 RID: 162
		internal const string NamespaceDeclarationCannotBeXml = "NamespaceDeclarationCannotBeXml";

		// Token: 0x040000A3 RID: 163
		internal const string NamespaceDeclarationNamespaceCannotBeNull = "NamespaceDeclarationNamespaceCannotBeNull";

		// Token: 0x040000A4 RID: 164
		internal const string NamespaceDeclarationPrefixCannotBeNull = "NamespaceDeclarationPrefixCannotBeNull";

		// Token: 0x040000A5 RID: 165
		internal const string NamespaceNotFound = "NamespaceNotFound";

		// Token: 0x040000A6 RID: 166
		internal const string NoAddMethodFound = "NoAddMethodFound";

		// Token: 0x040000A7 RID: 167
		internal const string NoAttributeUsage = "NoAttributeUsage";

		// Token: 0x040000A8 RID: 168
		internal const string NoConstructor = "NoConstructor";

		// Token: 0x040000A9 RID: 169
		internal const string NoConstructorWithNArugments = "NoConstructorWithNArugments";

		// Token: 0x040000AA RID: 170
		internal const string NoDefaultConstructor = "NoDefaultConstructor";

		// Token: 0x040000AB RID: 171
		internal const string NoElementUsage = "NoElementUsage";

		// Token: 0x040000AC RID: 172
		internal const string NoPropertyInCurrentFrame_EM = "NoPropertyInCurrentFrame_EM";

		// Token: 0x040000AD RID: 173
		internal const string NoPropertyInCurrentFrame_EM_noType = "NoPropertyInCurrentFrame_EM_noType";

		// Token: 0x040000AE RID: 174
		internal const string NoPropertyInCurrentFrame_GO = "NoPropertyInCurrentFrame_GO";

		// Token: 0x040000AF RID: 175
		internal const string NoPropertyInCurrentFrame_GO_noType = "NoPropertyInCurrentFrame_GO_noType";

		// Token: 0x040000B0 RID: 176
		internal const string NoPropertyInCurrentFrame_NS = "NoPropertyInCurrentFrame_NS";

		// Token: 0x040000B1 RID: 177
		internal const string NoPropertyInCurrentFrame_SO = "NoPropertyInCurrentFrame_SO";

		// Token: 0x040000B2 RID: 178
		internal const string NoPropertyInCurrentFrame_V = "NoPropertyInCurrentFrame_V";

		// Token: 0x040000B3 RID: 179
		internal const string NoPropertyInCurrentFrame_V_noType = "NoPropertyInCurrentFrame_V_noType";

		// Token: 0x040000B4 RID: 180
		internal const string NoSuchConstructor = "NoSuchConstructor";

		// Token: 0x040000B5 RID: 181
		internal const string NoTypeInCurrentFrame_EO = "NoTypeInCurrentFrame_EO";

		// Token: 0x040000B6 RID: 182
		internal const string NoTypeInCurrentFrame_SM = "NoTypeInCurrentFrame_SM";

		// Token: 0x040000B7 RID: 183
		internal const string NonMEWithPositionalParameters = "NonMEWithPositionalParameters";

		// Token: 0x040000B8 RID: 184
		internal const string NotAmbientProperty = "NotAmbientProperty";

		// Token: 0x040000B9 RID: 185
		internal const string NotAmbientType = "NotAmbientType";

		// Token: 0x040000BA RID: 186
		internal const string NotAssignableFrom = "NotAssignableFrom";

		// Token: 0x040000BB RID: 187
		internal const string NotDeclaringTypeAttributeProperty = "NotDeclaringTypeAttributeProperty";

		// Token: 0x040000BC RID: 188
		internal const string NotSupportedOnDirective = "NotSupportedOnDirective";

		// Token: 0x040000BD RID: 189
		internal const string NotSupportedOnUnknownMember = "NotSupportedOnUnknownMember";

		// Token: 0x040000BE RID: 190
		internal const string NotSupportedOnUnknownType = "NotSupportedOnUnknownType";

		// Token: 0x040000BF RID: 191
		internal const string ObjectNotTcOrMe = "ObjectNotTcOrMe";

		// Token: 0x040000C0 RID: 192
		internal const string ObjectReaderAttachedPropertyNotFound = "ObjectReaderAttachedPropertyNotFound";

		// Token: 0x040000C1 RID: 193
		internal const string ObjectReaderDictionaryMethod1NotFound = "ObjectReaderDictionaryMethod1NotFound";

		// Token: 0x040000C2 RID: 194
		internal const string ObjectReaderInstanceDescriptorIncompatibleArgumentTypes = "ObjectReaderInstanceDescriptorIncompatibleArgumentTypes";

		// Token: 0x040000C3 RID: 195
		internal const string ObjectReaderInstanceDescriptorIncompatibleArguments = "ObjectReaderInstanceDescriptorIncompatibleArguments";

		// Token: 0x040000C4 RID: 196
		internal const string ObjectReaderInstanceDescriptorInvalidMethod = "ObjectReaderInstanceDescriptorInvalidMethod";

		// Token: 0x040000C5 RID: 197
		internal const string ObjectReaderMultidimensionalArrayNotSupported = "ObjectReaderMultidimensionalArrayNotSupported";

		// Token: 0x040000C6 RID: 198
		internal const string ObjectReaderNoDefaultConstructor = "ObjectReaderNoDefaultConstructor";

		// Token: 0x040000C7 RID: 199
		internal const string ObjectReaderNoMatchingConstructor = "ObjectReaderNoMatchingConstructor";

		// Token: 0x040000C8 RID: 200
		internal const string ObjectReaderTypeCannotRoundtrip = "ObjectReaderTypeCannotRoundtrip";

		// Token: 0x040000C9 RID: 201
		internal const string ObjectReaderTypeIsNested = "ObjectReaderTypeIsNested";

		// Token: 0x040000CA RID: 202
		internal const string ObjectReaderTypeNotAllowed = "ObjectReaderTypeNotAllowed";

		// Token: 0x040000CB RID: 203
		internal const string ObjectReaderXamlNamePropertyMustBeString = "ObjectReaderXamlNamePropertyMustBeString";

		// Token: 0x040000CC RID: 204
		internal const string ObjectReaderXamlNameScopeResultsInClonedObject = "ObjectReaderXamlNameScopeResultsInClonedObject";

		// Token: 0x040000CD RID: 205
		internal const string ObjectReaderXamlNamedElementAlreadyRegistered = "ObjectReaderXamlNamedElementAlreadyRegistered";

		// Token: 0x040000CE RID: 206
		internal const string ObjectReader_TypeNotVisible = "ObjectReader_TypeNotVisible";

		// Token: 0x040000CF RID: 207
		internal const string ObjectWriterTypeNotAllowed = "ObjectWriterTypeNotAllowed";

		// Token: 0x040000D0 RID: 208
		internal const string OnlySupportedOnCollections = "OnlySupportedOnCollections";

		// Token: 0x040000D1 RID: 209
		internal const string OnlySupportedOnCollectionsAndDictionaries = "OnlySupportedOnCollectionsAndDictionaries";

		// Token: 0x040000D2 RID: 210
		internal const string OnlySupportedOnDictionaries = "OnlySupportedOnDictionaries";

		// Token: 0x040000D3 RID: 211
		internal const string OpenPropertyInCurrentFrame_EO = "OpenPropertyInCurrentFrame_EO";

		// Token: 0x040000D4 RID: 212
		internal const string OpenPropertyInCurrentFrame_SM = "OpenPropertyInCurrentFrame_SM";

		// Token: 0x040000D5 RID: 213
		internal const string ParameterCannotBeNegative = "ParameterCannotBeNegative";

		// Token: 0x040000D6 RID: 214
		internal const string ParentlessPropertyElement = "ParentlessPropertyElement";

		// Token: 0x040000D7 RID: 215
		internal const string ParserAssemblyLoadVersionMismatch = "ParserAssemblyLoadVersionMismatch";

		// Token: 0x040000D8 RID: 216
		internal const string ParserAttributeArgsHigh = "ParserAttributeArgsHigh";

		// Token: 0x040000D9 RID: 217
		internal const string ParserAttributeArgsLow = "ParserAttributeArgsLow";

		// Token: 0x040000DA RID: 218
		internal const string PositionalParamsWrongLength = "PositionalParamsWrongLength";

		// Token: 0x040000DB RID: 219
		internal const string PrefixNotFound = "PrefixNotFound";

		// Token: 0x040000DC RID: 220
		internal const string PrefixNotInFrames = "PrefixNotInFrames";

		// Token: 0x040000DD RID: 221
		internal const string PropertyDoesNotTakeText = "PropertyDoesNotTakeText";

		// Token: 0x040000DE RID: 222
		internal const string PropertyNotImplemented = "PropertyNotImplemented";

		// Token: 0x040000DF RID: 223
		internal const string ProvideValue = "ProvideValue";

		// Token: 0x040000E0 RID: 224
		internal const string ProvideValueCycle = "ProvideValueCycle";

		// Token: 0x040000E1 RID: 225
		internal const string QualifiedNameHasWrongFormat = "QualifiedNameHasWrongFormat";

		// Token: 0x040000E2 RID: 226
		internal const string QuoteCharactersOutOfPlace = "QuoteCharactersOutOfPlace";

		// Token: 0x040000E3 RID: 227
		internal const string ReferenceIsNull = "ReferenceIsNull";

		// Token: 0x040000E4 RID: 228
		internal const string SavedContextSchemaContextMismatch = "SavedContextSchemaContextMismatch";

		// Token: 0x040000E5 RID: 229
		internal const string SavedContextSchemaContextNull = "SavedContextSchemaContextNull";

		// Token: 0x040000E6 RID: 230
		internal const string SchemaContextNotInitialized = "SchemaContextNotInitialized";

		// Token: 0x040000E7 RID: 231
		internal const string SchemaContextNull = "SchemaContextNull";

		// Token: 0x040000E8 RID: 232
		internal const string SecurityExceptionForSettingSandboxExternalToTrue = "SecurityExceptionForSettingSandboxExternalToTrue";

		// Token: 0x040000E9 RID: 233
		internal const string SecurityXmlMissingAttribute = "SecurityXmlMissingAttribute";

		// Token: 0x040000EA RID: 234
		internal const string SecurityXmlUnexpectedTag = "SecurityXmlUnexpectedTag";

		// Token: 0x040000EB RID: 235
		internal const string SecurityXmlUnexpectedValue = "SecurityXmlUnexpectedValue";

		// Token: 0x040000EC RID: 236
		internal const string ServiceTypeAlreadyAdded = "ServiceTypeAlreadyAdded";

		// Token: 0x040000ED RID: 237
		internal const string SetConnectionId = "SetConnectionId";

		// Token: 0x040000EE RID: 238
		internal const string SetOnlyProperty = "SetOnlyProperty";

		// Token: 0x040000EF RID: 239
		internal const string SetTargetTypeOnNonAttachableMember = "SetTargetTypeOnNonAttachableMember";

		// Token: 0x040000F0 RID: 240
		internal const string SetUriBase = "SetUriBase";

		// Token: 0x040000F1 RID: 241
		internal const string SetValue = "SetValue";

		// Token: 0x040000F2 RID: 242
		internal const string SetXmlInstance = "SetXmlInstance";

		// Token: 0x040000F3 RID: 243
		internal const string SettingPropertiesIsNotAllowed = "SettingPropertiesIsNotAllowed";

		// Token: 0x040000F4 RID: 244
		internal const string ShouldOverrideMethod = "ShouldOverrideMethod";

		// Token: 0x040000F5 RID: 245
		internal const string ShouldSerializeFailed = "ShouldSerializeFailed";

		// Token: 0x040000F6 RID: 246
		internal const string SimpleFixupsMustHaveOneName = "SimpleFixupsMustHaveOneName";

		// Token: 0x040000F7 RID: 247
		internal const string StringEmpty = "StringEmpty";

		// Token: 0x040000F8 RID: 248
		internal const string StringIsNullOrEmpty = "StringIsNullOrEmpty";

		// Token: 0x040000F9 RID: 249
		internal const string TemplateNotCollected = "TemplateNotCollected";

		// Token: 0x040000FA RID: 250
		internal const string ThreadAlreadyStarted = "ThreadAlreadyStarted";

		// Token: 0x040000FB RID: 251
		internal const string ToStringNull = "ToStringNull";

		// Token: 0x040000FC RID: 252
		internal const string TokenizerHelperEmptyToken = "TokenizerHelperEmptyToken";

		// Token: 0x040000FD RID: 253
		internal const string TokenizerHelperExtraDataEncountered = "TokenizerHelperExtraDataEncountered";

		// Token: 0x040000FE RID: 254
		internal const string TokenizerHelperMissingEndQuote = "TokenizerHelperMissingEndQuote";

		// Token: 0x040000FF RID: 255
		internal const string TokenizerHelperPrematureStringTermination = "TokenizerHelperPrematureStringTermination";

		// Token: 0x04000100 RID: 256
		internal const string TooManyAttributes = "TooManyAttributes";

		// Token: 0x04000101 RID: 257
		internal const string TooManyAttributesOnType = "TooManyAttributesOnType";

		// Token: 0x04000102 RID: 258
		internal const string TooManyTypeConverterAttributes = "TooManyTypeConverterAttributes";

		// Token: 0x04000103 RID: 259
		internal const string TransitiveForwardRefDirectives = "TransitiveForwardRefDirectives";

		// Token: 0x04000104 RID: 260
		internal const string TypeConverterFailed = "TypeConverterFailed";

		// Token: 0x04000105 RID: 261
		internal const string TypeConverterFailed2 = "TypeConverterFailed2";

		// Token: 0x04000106 RID: 262
		internal const string TypeHasInvalidXamlName = "TypeHasInvalidXamlName";

		// Token: 0x04000107 RID: 263
		internal const string TypeHasNoContentProperty = "TypeHasNoContentProperty";

		// Token: 0x04000108 RID: 264
		internal const string TypeMetadataCannotChangeAfterUse = "TypeMetadataCannotChangeAfterUse";

		// Token: 0x04000109 RID: 265
		internal const string TypeNameCannotHavePeriod = "TypeNameCannotHavePeriod";

		// Token: 0x0400010A RID: 266
		internal const string TypeNotFound = "TypeNotFound";

		// Token: 0x0400010B RID: 267
		internal const string TypeNotPublic = "TypeNotPublic";

		// Token: 0x0400010C RID: 268
		internal const string UnclosedQuote = "UnclosedQuote";

		// Token: 0x0400010D RID: 269
		internal const string UnexpectedClose = "UnexpectedClose";

		// Token: 0x0400010E RID: 270
		internal const string UnexpectedConstructorArg = "UnexpectedConstructorArg";

		// Token: 0x0400010F RID: 271
		internal const string UnexpectedNodeType = "UnexpectedNodeType";

		// Token: 0x04000110 RID: 272
		internal const string UnexpectedParameterType = "UnexpectedParameterType";

		// Token: 0x04000111 RID: 273
		internal const string UnexpectedToken = "UnexpectedToken";

		// Token: 0x04000112 RID: 274
		internal const string UnexpectedTokenAfterME = "UnexpectedTokenAfterME";

		// Token: 0x04000113 RID: 275
		internal const string UnhandledBoolTypeBit = "UnhandledBoolTypeBit";

		// Token: 0x04000114 RID: 276
		internal const string UnknownAttributeProperty = "UnknownAttributeProperty";

		// Token: 0x04000115 RID: 277
		internal const string UnknownMember = "UnknownMember";

		// Token: 0x04000116 RID: 278
		internal const string UnknownMemberOnUnknownType = "UnknownMemberOnUnknownType";

		// Token: 0x04000117 RID: 279
		internal const string UnknownMemberSimple = "UnknownMemberSimple";

		// Token: 0x04000118 RID: 280
		internal const string UnknownType = "UnknownType";

		// Token: 0x04000119 RID: 281
		internal const string UnresolvedForwardReferences = "UnresolvedForwardReferences";

		// Token: 0x0400011A RID: 282
		internal const string UnresolvedNamespace = "UnresolvedNamespace";

		// Token: 0x0400011B RID: 283
		internal const string UriNotFound = "UriNotFound";

		// Token: 0x0400011C RID: 284
		internal const string UsableDuringInitializationOnME = "UsableDuringInitializationOnME";

		// Token: 0x0400011D RID: 285
		internal const string ValueInArrayIsNull = "ValueInArrayIsNull";

		// Token: 0x0400011E RID: 286
		internal const string ValueMustBeFollowedByEndMember = "ValueMustBeFollowedByEndMember";

		// Token: 0x0400011F RID: 287
		internal const string Visual_ArgumentOutOfRange = "Visual_ArgumentOutOfRange";

		// Token: 0x04000120 RID: 288
		internal const string WhiteSpaceInCollection = "WhiteSpaceInCollection";

		// Token: 0x04000121 RID: 289
		internal const string WhitespaceAfterME = "WhitespaceAfterME";

		// Token: 0x04000122 RID: 290
		internal const string WriterIsClosed = "WriterIsClosed";

		// Token: 0x04000123 RID: 291
		internal const string XCRChoiceAfterFallback = "XCRChoiceAfterFallback";

		// Token: 0x04000124 RID: 292
		internal const string XCRChoiceNotFound = "XCRChoiceNotFound";

		// Token: 0x04000125 RID: 293
		internal const string XCRChoiceOnlyInAC = "XCRChoiceOnlyInAC";

		// Token: 0x04000126 RID: 294
		internal const string XCRCompatCycle = "XCRCompatCycle";

		// Token: 0x04000127 RID: 295
		internal const string XCRDuplicatePreserve = "XCRDuplicatePreserve";

		// Token: 0x04000128 RID: 296
		internal const string XCRDuplicateProcessContent = "XCRDuplicateProcessContent";

		// Token: 0x04000129 RID: 297
		internal const string XCRDuplicateWildcardPreserve = "XCRDuplicateWildcardPreserve";

		// Token: 0x0400012A RID: 298
		internal const string XCRDuplicateWildcardProcessContent = "XCRDuplicateWildcardProcessContent";

		// Token: 0x0400012B RID: 299
		internal const string XCRFallbackOnlyInAC = "XCRFallbackOnlyInAC";

		// Token: 0x0400012C RID: 300
		internal const string XCRInvalidACChild = "XCRInvalidACChild";

		// Token: 0x0400012D RID: 301
		internal const string XCRInvalidAttribInElement = "XCRInvalidAttribInElement";

		// Token: 0x0400012E RID: 302
		internal const string XCRInvalidFormat = "XCRInvalidFormat";

		// Token: 0x0400012F RID: 303
		internal const string XCRInvalidPreserve = "XCRInvalidPreserve";

		// Token: 0x04000130 RID: 304
		internal const string XCRInvalidProcessContent = "XCRInvalidProcessContent";

		// Token: 0x04000131 RID: 305
		internal const string XCRInvalidRequiresAttribute = "XCRInvalidRequiresAttribute";

		// Token: 0x04000132 RID: 306
		internal const string XCRInvalidXMLName = "XCRInvalidXMLName";

		// Token: 0x04000133 RID: 307
		internal const string XCRMultipleFallbackFound = "XCRMultipleFallbackFound";

		// Token: 0x04000134 RID: 308
		internal const string XCRMustUnderstandFailed = "XCRMustUnderstandFailed";

		// Token: 0x04000135 RID: 309
		internal const string XCRNSPreserveNotIgnorable = "XCRNSPreserveNotIgnorable";

		// Token: 0x04000136 RID: 310
		internal const string XCRNSProcessContentNotIgnorable = "XCRNSProcessContentNotIgnorable";

		// Token: 0x04000137 RID: 311
		internal const string XCRRequiresAttribNotFound = "XCRRequiresAttribNotFound";

		// Token: 0x04000138 RID: 312
		internal const string XCRUndefinedPrefix = "XCRUndefinedPrefix";

		// Token: 0x04000139 RID: 313
		internal const string XCRUnknownCompatAttrib = "XCRUnknownCompatAttrib";

		// Token: 0x0400013A RID: 314
		internal const string XCRUnknownCompatElement = "XCRUnknownCompatElement";

		// Token: 0x0400013B RID: 315
		internal const string XClassMustMatchRootInstance = "XClassMustMatchRootInstance";

		// Token: 0x0400013C RID: 316
		internal const string XamlFactoryInvalidXamlNode = "XamlFactoryInvalidXamlNode";

		// Token: 0x0400013D RID: 317
		internal const string XamlMarkupExtensionWriterCannotSetSchemaContext = "XamlMarkupExtensionWriterCannotSetSchemaContext";

		// Token: 0x0400013E RID: 318
		internal const string XamlMarkupExtensionWriterCannotWriteNonstringValue = "XamlMarkupExtensionWriterCannotWriteNonstringValue";

		// Token: 0x0400013F RID: 319
		internal const string XamlMarkupExtensionWriterDuplicateMember = "XamlMarkupExtensionWriterDuplicateMember";

		// Token: 0x04000140 RID: 320
		internal const string XamlMarkupExtensionWriterInputInvalid = "XamlMarkupExtensionWriterInputInvalid";

		// Token: 0x04000141 RID: 321
		internal const string XamlTypeNameCannotGetPrefix = "XamlTypeNameCannotGetPrefix";

		// Token: 0x04000142 RID: 322
		internal const string XamlTypeNameNameIsNullOrEmpty = "XamlTypeNameNameIsNullOrEmpty";

		// Token: 0x04000143 RID: 323
		internal const string XamlTypeNameNamespaceIsNull = "XamlTypeNameNamespaceIsNull";

		// Token: 0x04000144 RID: 324
		internal const string XamlXmlWriterCannotWriteNonstringValue = "XamlXmlWriterCannotWriteNonstringValue";

		// Token: 0x04000145 RID: 325
		internal const string XamlXmlWriterDuplicateMember = "XamlXmlWriterDuplicateMember";

		// Token: 0x04000146 RID: 326
		internal const string XamlXmlWriterIsObjectFromMemberSetForArraysOrNonCollections = "XamlXmlWriterIsObjectFromMemberSetForArraysOrNonCollections";

		// Token: 0x04000147 RID: 327
		internal const string XamlXmlWriterNamespaceAlreadyHasPrefixInCurrentScope = "XamlXmlWriterNamespaceAlreadyHasPrefixInCurrentScope";

		// Token: 0x04000148 RID: 328
		internal const string XamlXmlWriterPrefixAlreadyDefinedInCurrentScope = "XamlXmlWriterPrefixAlreadyDefinedInCurrentScope";

		// Token: 0x04000149 RID: 329
		internal const string XamlXmlWriterWriteNotSupportedInCurrentState = "XamlXmlWriterWriteNotSupportedInCurrentState";

		// Token: 0x0400014A RID: 330
		internal const string XamlXmlWriterWriteObjectNotSupportedInCurrentState = "XamlXmlWriterWriteObjectNotSupportedInCurrentState";

		// Token: 0x0400014B RID: 331
		internal const string XaslTypePropertiesNotImplemented = "XaslTypePropertiesNotImplemented";

		// Token: 0x0400014C RID: 332
		internal const string XmlDataNull = "XmlDataNull";

		// Token: 0x0400014D RID: 333
		internal const string XmlValueNotReader = "XmlValueNotReader";

		// Token: 0x0400014E RID: 334
		internal const string XmlnsCompatCycle = "XmlnsCompatCycle";
	}
}
