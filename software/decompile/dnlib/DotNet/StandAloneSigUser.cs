using System;

namespace dnlib.DotNet
{
	// Token: 0x02000126 RID: 294
	public class StandAloneSigUser : StandAloneSig
	{
		// Token: 0x06000FD4 RID: 4052 RVA: 0x0002AFD0 File Offset: 0x000291D0
		public StandAloneSigUser()
		{
		}

		// Token: 0x06000FD5 RID: 4053 RVA: 0x0002AFD8 File Offset: 0x000291D8
		public StandAloneSigUser(LocalSig localSig)
		{
			this.signature = localSig;
		}

		// Token: 0x06000FD6 RID: 4054 RVA: 0x0002AFE7 File Offset: 0x000291E7
		public StandAloneSigUser(MethodSig methodSig)
		{
			this.signature = methodSig;
		}
	}
}
