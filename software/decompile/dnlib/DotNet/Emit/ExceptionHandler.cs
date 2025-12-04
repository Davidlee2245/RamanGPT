using System;

namespace dnlib.DotNet.Emit
{
	// Token: 0x020002B2 RID: 690
	public sealed class ExceptionHandler
	{
		// Token: 0x0600202A RID: 8234 RVA: 0x00063233 File Offset: 0x00061433
		public ExceptionHandler()
		{
		}

		// Token: 0x0600202B RID: 8235 RVA: 0x0006323B File Offset: 0x0006143B
		public ExceptionHandler(ExceptionHandlerType handlerType)
		{
			this.HandlerType = handlerType;
		}

		// Token: 0x04000E1D RID: 3613
		public Instruction TryStart;

		// Token: 0x04000E1E RID: 3614
		public Instruction TryEnd;

		// Token: 0x04000E1F RID: 3615
		public Instruction FilterStart;

		// Token: 0x04000E20 RID: 3616
		public Instruction HandlerStart;

		// Token: 0x04000E21 RID: 3617
		public Instruction HandlerEnd;

		// Token: 0x04000E22 RID: 3618
		public ITypeDefOrRef CatchType;

		// Token: 0x04000E23 RID: 3619
		public ExceptionHandlerType HandlerType;
	}
}
