using System;

namespace System.Xml.Xsl.IlGen
{
	// Token: 0x0200056A RID: 1386
	internal enum XmlILOptimization
	{
		// Token: 0x04001F8E RID: 8078
		None,
		// Token: 0x04001F8F RID: 8079
		EliminateLiteralVariables,
		// Token: 0x04001F90 RID: 8080
		TailCall,
		// Token: 0x04001F91 RID: 8081
		AnnotateAncestor,
		// Token: 0x04001F92 RID: 8082
		AnnotateAncestorSelf,
		// Token: 0x04001F93 RID: 8083
		AnnotateAttribute,
		// Token: 0x04001F94 RID: 8084
		AnnotateAttrNmspLoop,
		// Token: 0x04001F95 RID: 8085
		AnnotateBarrier,
		// Token: 0x04001F96 RID: 8086
		AnnotateConstruction,
		// Token: 0x04001F97 RID: 8087
		AnnotateContent,
		// Token: 0x04001F98 RID: 8088
		AnnotateContentLoop,
		// Token: 0x04001F99 RID: 8089
		AnnotateDescendant,
		// Token: 0x04001F9A RID: 8090
		AnnotateDescendantLoop,
		// Token: 0x04001F9B RID: 8091
		AnnotateDescendantSelf,
		// Token: 0x04001F9C RID: 8092
		AnnotateDifference,
		// Token: 0x04001F9D RID: 8093
		AnnotateDod,
		// Token: 0x04001F9E RID: 8094
		AnnotateDodMerge,
		// Token: 0x04001F9F RID: 8095
		AnnotateDodReverse,
		// Token: 0x04001FA0 RID: 8096
		AnnotateFilter,
		// Token: 0x04001FA1 RID: 8097
		AnnotateFilterAttributeKind,
		// Token: 0x04001FA2 RID: 8098
		AnnotateFilterContentKind,
		// Token: 0x04001FA3 RID: 8099
		AnnotateFilterElements,
		// Token: 0x04001FA4 RID: 8100
		AnnotateFollowingSibling,
		// Token: 0x04001FA5 RID: 8101
		AnnotateIndex1,
		// Token: 0x04001FA6 RID: 8102
		AnnotateIndex2,
		// Token: 0x04001FA7 RID: 8103
		AnnotateIntersect,
		// Token: 0x04001FA8 RID: 8104
		AnnotateInvoke,
		// Token: 0x04001FA9 RID: 8105
		AnnotateJoinAndDod,
		// Token: 0x04001FAA RID: 8106
		AnnotateLet,
		// Token: 0x04001FAB RID: 8107
		AnnotateMaxLengthEq,
		// Token: 0x04001FAC RID: 8108
		AnnotateMaxLengthGe,
		// Token: 0x04001FAD RID: 8109
		AnnotateMaxLengthGt,
		// Token: 0x04001FAE RID: 8110
		AnnotateMaxLengthLe,
		// Token: 0x04001FAF RID: 8111
		AnnotateMaxLengthLt,
		// Token: 0x04001FB0 RID: 8112
		AnnotateMaxLengthNe,
		// Token: 0x04001FB1 RID: 8113
		AnnotateMaxPositionEq,
		// Token: 0x04001FB2 RID: 8114
		AnnotateMaxPositionLe,
		// Token: 0x04001FB3 RID: 8115
		AnnotateMaxPositionLt,
		// Token: 0x04001FB4 RID: 8116
		AnnotateNamespace,
		// Token: 0x04001FB5 RID: 8117
		AnnotateNodeRange,
		// Token: 0x04001FB6 RID: 8118
		AnnotateParent,
		// Token: 0x04001FB7 RID: 8119
		AnnotatePositionalIterator,
		// Token: 0x04001FB8 RID: 8120
		AnnotatePreceding,
		// Token: 0x04001FB9 RID: 8121
		AnnotatePrecedingSibling,
		// Token: 0x04001FBA RID: 8122
		AnnotateRoot,
		// Token: 0x04001FBB RID: 8123
		AnnotateRootLoop,
		// Token: 0x04001FBC RID: 8124
		AnnotateSingleTextRtf,
		// Token: 0x04001FBD RID: 8125
		AnnotateSingletonLoop,
		// Token: 0x04001FBE RID: 8126
		AnnotateTrackCallers,
		// Token: 0x04001FBF RID: 8127
		AnnotateUnion,
		// Token: 0x04001FC0 RID: 8128
		AnnotateUnionContent,
		// Token: 0x04001FC1 RID: 8129
		AnnotateXPathFollowing,
		// Token: 0x04001FC2 RID: 8130
		AnnotateXPathPreceding,
		// Token: 0x04001FC3 RID: 8131
		CommuteDodFilter,
		// Token: 0x04001FC4 RID: 8132
		CommuteFilterLoop,
		// Token: 0x04001FC5 RID: 8133
		EliminateAdd,
		// Token: 0x04001FC6 RID: 8134
		EliminateAfter,
		// Token: 0x04001FC7 RID: 8135
		EliminateAnd,
		// Token: 0x04001FC8 RID: 8136
		EliminateAverage,
		// Token: 0x04001FC9 RID: 8137
		EliminateBefore,
		// Token: 0x04001FCA RID: 8138
		EliminateConditional,
		// Token: 0x04001FCB RID: 8139
		EliminateDifference,
		// Token: 0x04001FCC RID: 8140
		EliminateDivide,
		// Token: 0x04001FCD RID: 8141
		EliminateDod,
		// Token: 0x04001FCE RID: 8142
		EliminateEq,
		// Token: 0x04001FCF RID: 8143
		EliminateFilter,
		// Token: 0x04001FD0 RID: 8144
		EliminateGe,
		// Token: 0x04001FD1 RID: 8145
		EliminateGt,
		// Token: 0x04001FD2 RID: 8146
		EliminateIntersection,
		// Token: 0x04001FD3 RID: 8147
		EliminateIs,
		// Token: 0x04001FD4 RID: 8148
		EliminateIsEmpty,
		// Token: 0x04001FD5 RID: 8149
		EliminateIsType,
		// Token: 0x04001FD6 RID: 8150
		EliminateIterator,
		// Token: 0x04001FD7 RID: 8151
		EliminateIteratorUsedAtMostOnce,
		// Token: 0x04001FD8 RID: 8152
		EliminateLe,
		// Token: 0x04001FD9 RID: 8153
		EliminateLength,
		// Token: 0x04001FDA RID: 8154
		EliminateLoop,
		// Token: 0x04001FDB RID: 8155
		EliminateLt,
		// Token: 0x04001FDC RID: 8156
		EliminateMaximum,
		// Token: 0x04001FDD RID: 8157
		EliminateMinimum,
		// Token: 0x04001FDE RID: 8158
		EliminateModulo,
		// Token: 0x04001FDF RID: 8159
		EliminateMultiply,
		// Token: 0x04001FE0 RID: 8160
		EliminateNamespaceDecl,
		// Token: 0x04001FE1 RID: 8161
		EliminateNe,
		// Token: 0x04001FE2 RID: 8162
		EliminateNegate,
		// Token: 0x04001FE3 RID: 8163
		EliminateNop,
		// Token: 0x04001FE4 RID: 8164
		EliminateNot,
		// Token: 0x04001FE5 RID: 8165
		EliminateOr,
		// Token: 0x04001FE6 RID: 8166
		EliminatePositionOf,
		// Token: 0x04001FE7 RID: 8167
		EliminateReturnDod,
		// Token: 0x04001FE8 RID: 8168
		EliminateSequence,
		// Token: 0x04001FE9 RID: 8169
		EliminateSort,
		// Token: 0x04001FEA RID: 8170
		EliminateStrConcat,
		// Token: 0x04001FEB RID: 8171
		EliminateStrConcatSingle,
		// Token: 0x04001FEC RID: 8172
		EliminateStrLength,
		// Token: 0x04001FED RID: 8173
		EliminateSubtract,
		// Token: 0x04001FEE RID: 8174
		EliminateSum,
		// Token: 0x04001FEF RID: 8175
		EliminateTypeAssert,
		// Token: 0x04001FF0 RID: 8176
		EliminateTypeAssertOptional,
		// Token: 0x04001FF1 RID: 8177
		EliminateUnion,
		// Token: 0x04001FF2 RID: 8178
		EliminateUnusedGlobals,
		// Token: 0x04001FF3 RID: 8179
		EliminateXsltConvert,
		// Token: 0x04001FF4 RID: 8180
		FoldConditionalNot,
		// Token: 0x04001FF5 RID: 8181
		FoldNamedDescendants,
		// Token: 0x04001FF6 RID: 8182
		FoldNone,
		// Token: 0x04001FF7 RID: 8183
		FoldXsltConvertLiteral,
		// Token: 0x04001FF8 RID: 8184
		IntroduceDod,
		// Token: 0x04001FF9 RID: 8185
		IntroducePrecedingDod,
		// Token: 0x04001FFA RID: 8186
		NormalizeAddEq,
		// Token: 0x04001FFB RID: 8187
		NormalizeAddLiteral,
		// Token: 0x04001FFC RID: 8188
		NormalizeAttribute,
		// Token: 0x04001FFD RID: 8189
		NormalizeConditionalText,
		// Token: 0x04001FFE RID: 8190
		NormalizeDifference,
		// Token: 0x04001FFF RID: 8191
		NormalizeEqLiteral,
		// Token: 0x04002000 RID: 8192
		NormalizeGeLiteral,
		// Token: 0x04002001 RID: 8193
		NormalizeGtLiteral,
		// Token: 0x04002002 RID: 8194
		NormalizeIdEq,
		// Token: 0x04002003 RID: 8195
		NormalizeIdNe,
		// Token: 0x04002004 RID: 8196
		NormalizeIntersect,
		// Token: 0x04002005 RID: 8197
		NormalizeInvokeEmpty,
		// Token: 0x04002006 RID: 8198
		NormalizeLeLiteral,
		// Token: 0x04002007 RID: 8199
		NormalizeLengthGt,
		// Token: 0x04002008 RID: 8200
		NormalizeLengthNe,
		// Token: 0x04002009 RID: 8201
		NormalizeLoopConditional,
		// Token: 0x0400200A RID: 8202
		NormalizeLoopInvariant,
		// Token: 0x0400200B RID: 8203
		NormalizeLoopLoop,
		// Token: 0x0400200C RID: 8204
		NormalizeLoopText,
		// Token: 0x0400200D RID: 8205
		NormalizeLtLiteral,
		// Token: 0x0400200E RID: 8206
		NormalizeMuenchian,
		// Token: 0x0400200F RID: 8207
		NormalizeMultiplyLiteral,
		// Token: 0x04002010 RID: 8208
		NormalizeNeLiteral,
		// Token: 0x04002011 RID: 8209
		NormalizeNestedSequences,
		// Token: 0x04002012 RID: 8210
		NormalizeSingletonLet,
		// Token: 0x04002013 RID: 8211
		NormalizeSortXsltConvert,
		// Token: 0x04002014 RID: 8212
		NormalizeUnion,
		// Token: 0x04002015 RID: 8213
		NormalizeXsltConvertEq,
		// Token: 0x04002016 RID: 8214
		NormalizeXsltConvertGe,
		// Token: 0x04002017 RID: 8215
		NormalizeXsltConvertGt,
		// Token: 0x04002018 RID: 8216
		NormalizeXsltConvertLe,
		// Token: 0x04002019 RID: 8217
		NormalizeXsltConvertLt,
		// Token: 0x0400201A RID: 8218
		NormalizeXsltConvertNe,
		// Token: 0x0400201B RID: 8219
		Last_
	}
}
