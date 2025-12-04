using System;

namespace dnlib.DotNet.Writer
{
	// Token: 0x0200018A RID: 394
	public readonly struct MetadataProgressEventArgs
	{
		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x060014B0 RID: 5296 RVA: 0x000394C8 File Offset: 0x000376C8
		public Metadata Metadata { get; }

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x060014B1 RID: 5297 RVA: 0x000394D0 File Offset: 0x000376D0
		public double Progress { get; }

		// Token: 0x060014B2 RID: 5298 RVA: 0x000394D8 File Offset: 0x000376D8
		public MetadataProgressEventArgs(Metadata metadata, double progress)
		{
			if (progress < 0.0 || progress > 1.0)
			{
				throw new ArgumentOutOfRangeException("progress");
			}
			if (metadata == null)
			{
				throw new ArgumentNullException("metadata");
			}
			this.Metadata = metadata;
			this.Progress = progress;
		}
	}
}
