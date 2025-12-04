using System;

namespace dnlib.DotNet
{
	// Token: 0x02000118 RID: 280
	public enum SecurityAction : short
	{
		// Token: 0x0400046E RID: 1134
		ActionMask = 31,
		// Token: 0x0400046F RID: 1135
		ActionNil = 0,
		// Token: 0x04000470 RID: 1136
		Request,
		// Token: 0x04000471 RID: 1137
		Demand,
		// Token: 0x04000472 RID: 1138
		Assert,
		// Token: 0x04000473 RID: 1139
		Deny,
		// Token: 0x04000474 RID: 1140
		PermitOnly,
		// Token: 0x04000475 RID: 1141
		LinktimeCheck,
		// Token: 0x04000476 RID: 1142
		LinkDemand = 6,
		// Token: 0x04000477 RID: 1143
		InheritanceCheck,
		// Token: 0x04000478 RID: 1144
		InheritDemand = 7,
		// Token: 0x04000479 RID: 1145
		RequestMinimum,
		// Token: 0x0400047A RID: 1146
		RequestOptional,
		// Token: 0x0400047B RID: 1147
		RequestRefuse,
		// Token: 0x0400047C RID: 1148
		PrejitGrant,
		// Token: 0x0400047D RID: 1149
		PreJitGrant = 11,
		// Token: 0x0400047E RID: 1150
		PrejitDenied,
		// Token: 0x0400047F RID: 1151
		PreJitDeny = 12,
		// Token: 0x04000480 RID: 1152
		NonCasDemand,
		// Token: 0x04000481 RID: 1153
		NonCasLinkDemand,
		// Token: 0x04000482 RID: 1154
		NonCasInheritance,
		// Token: 0x04000483 RID: 1155
		MaximumValue = 15
	}
}
