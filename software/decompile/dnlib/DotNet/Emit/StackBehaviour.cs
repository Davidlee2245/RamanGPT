using System;

namespace dnlib.DotNet.Emit
{
	// Token: 0x020002C7 RID: 711
	public enum StackBehaviour : byte
	{
		// Token: 0x04000F70 RID: 3952
		Pop0,
		// Token: 0x04000F71 RID: 3953
		Pop1,
		// Token: 0x04000F72 RID: 3954
		Pop1_pop1,
		// Token: 0x04000F73 RID: 3955
		Popi,
		// Token: 0x04000F74 RID: 3956
		Popi_pop1,
		// Token: 0x04000F75 RID: 3957
		Popi_popi,
		// Token: 0x04000F76 RID: 3958
		Popi_popi8,
		// Token: 0x04000F77 RID: 3959
		Popi_popi_popi,
		// Token: 0x04000F78 RID: 3960
		Popi_popr4,
		// Token: 0x04000F79 RID: 3961
		Popi_popr8,
		// Token: 0x04000F7A RID: 3962
		Popref,
		// Token: 0x04000F7B RID: 3963
		Popref_pop1,
		// Token: 0x04000F7C RID: 3964
		Popref_popi,
		// Token: 0x04000F7D RID: 3965
		Popref_popi_popi,
		// Token: 0x04000F7E RID: 3966
		Popref_popi_popi8,
		// Token: 0x04000F7F RID: 3967
		Popref_popi_popr4,
		// Token: 0x04000F80 RID: 3968
		Popref_popi_popr8,
		// Token: 0x04000F81 RID: 3969
		Popref_popi_popref,
		// Token: 0x04000F82 RID: 3970
		Push0,
		// Token: 0x04000F83 RID: 3971
		Push1,
		// Token: 0x04000F84 RID: 3972
		Push1_push1,
		// Token: 0x04000F85 RID: 3973
		Pushi,
		// Token: 0x04000F86 RID: 3974
		Pushi8,
		// Token: 0x04000F87 RID: 3975
		Pushr4,
		// Token: 0x04000F88 RID: 3976
		Pushr8,
		// Token: 0x04000F89 RID: 3977
		Pushref,
		// Token: 0x04000F8A RID: 3978
		Varpop,
		// Token: 0x04000F8B RID: 3979
		Varpush,
		// Token: 0x04000F8C RID: 3980
		Popref_popi_pop1,
		// Token: 0x04000F8D RID: 3981
		PopAll = 255
	}
}
