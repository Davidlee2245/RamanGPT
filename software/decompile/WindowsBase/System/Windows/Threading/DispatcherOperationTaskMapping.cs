using System;

namespace System.Windows.Threading
{
	// Token: 0x0200018B RID: 395
	internal class DispatcherOperationTaskMapping
	{
		// Token: 0x06000F93 RID: 3987 RVA: 0x00057B51 File Offset: 0x00056151
		public DispatcherOperationTaskMapping(DispatcherOperation operation)
		{
			this.Operation = operation;
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000F94 RID: 3988 RVA: 0x00057B60 File Offset: 0x00056160
		// (set) Token: 0x06000F95 RID: 3989 RVA: 0x00057B68 File Offset: 0x00056168
		public DispatcherOperation Operation { get; private set; }
	}
}
