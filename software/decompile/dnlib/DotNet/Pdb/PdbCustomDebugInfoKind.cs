using System;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001CA RID: 458
	public enum PdbCustomDebugInfoKind
	{
		// Token: 0x040008BE RID: 2238
		UsingGroups,
		// Token: 0x040008BF RID: 2239
		ForwardMethodInfo,
		// Token: 0x040008C0 RID: 2240
		ForwardModuleInfo,
		// Token: 0x040008C1 RID: 2241
		StateMachineHoistedLocalScopes,
		// Token: 0x040008C2 RID: 2242
		StateMachineTypeName,
		// Token: 0x040008C3 RID: 2243
		DynamicLocals,
		// Token: 0x040008C4 RID: 2244
		EditAndContinueLocalSlotMap,
		// Token: 0x040008C5 RID: 2245
		EditAndContinueLambdaMap,
		// Token: 0x040008C6 RID: 2246
		TupleElementNames,
		// Token: 0x040008C7 RID: 2247
		Unknown = -2147483648,
		// Token: 0x040008C8 RID: 2248
		TupleElementNames_PortablePdb,
		// Token: 0x040008C9 RID: 2249
		DefaultNamespace,
		// Token: 0x040008CA RID: 2250
		DynamicLocalVariables,
		// Token: 0x040008CB RID: 2251
		EmbeddedSource,
		// Token: 0x040008CC RID: 2252
		SourceLink,
		// Token: 0x040008CD RID: 2253
		SourceServer,
		// Token: 0x040008CE RID: 2254
		AsyncMethod,
		// Token: 0x040008CF RID: 2255
		IteratorMethod
	}
}
