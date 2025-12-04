using System;
using System.Diagnostics;

namespace dnSpy.Documents
{
	// Token: 0x0200050B RID: 1291
	[DebuggerDisplay("{Bitness,d}-bit {Version,nq} {Path,nq}")]
	internal sealed class FrameworkPath
	{
		// Token: 0x060029BC RID: 10684 RVA: 0x000AD34C File Offset: 0x000AB54C
		public FrameworkPath(string path, int bitness, FrameworkVersion version)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			this.Path = path;
			this.Bitness = bitness;
			this.Version = version;
		}

		// Token: 0x0400101A RID: 4122
		public readonly string Path;

		// Token: 0x0400101B RID: 4123
		public readonly int Bitness;

		// Token: 0x0400101C RID: 4124
		public readonly FrameworkVersion Version;
	}
}
