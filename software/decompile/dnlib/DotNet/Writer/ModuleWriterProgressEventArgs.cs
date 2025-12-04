using System;

namespace dnlib.DotNet.Writer
{
	// Token: 0x02000197 RID: 407
	public readonly struct ModuleWriterProgressEventArgs
	{
		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x06001626 RID: 5670 RVA: 0x0004102D File Offset: 0x0003F22D
		public ModuleWriterBase Writer { get; }

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06001627 RID: 5671 RVA: 0x00041035 File Offset: 0x0003F235
		public double Progress { get; }

		// Token: 0x06001628 RID: 5672 RVA: 0x00041040 File Offset: 0x0003F240
		public ModuleWriterProgressEventArgs(ModuleWriterBase writer, double progress)
		{
			if (progress < 0.0 || progress > 1.0)
			{
				throw new ArgumentOutOfRangeException("progress");
			}
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			this.Writer = writer;
			this.Progress = progress;
		}
	}
}
