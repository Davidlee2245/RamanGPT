using System;
using dnlib.DotNet.MD;

namespace dnlib.DotNet.Writer
{
	// Token: 0x02000178 RID: 376
	public sealed class Cor20HeaderOptions
	{
		// Token: 0x060013F3 RID: 5107 RVA: 0x00035E5A File Offset: 0x0003405A
		public Cor20HeaderOptions()
		{
		}

		// Token: 0x060013F4 RID: 5108 RVA: 0x00035E62 File Offset: 0x00034062
		public Cor20HeaderOptions(ComImageFlags flags)
		{
			this.Flags = new ComImageFlags?(flags);
		}

		// Token: 0x060013F5 RID: 5109 RVA: 0x00035E76 File Offset: 0x00034076
		public Cor20HeaderOptions(ushort major, ushort minor, ComImageFlags flags)
		{
			this.MajorRuntimeVersion = new ushort?(major);
			this.MinorRuntimeVersion = new ushort?(minor);
			this.Flags = new ComImageFlags?(flags);
		}

		// Token: 0x0400061A RID: 1562
		public const ushort DEFAULT_MAJOR_RT_VER = 2;

		// Token: 0x0400061B RID: 1563
		public const ushort DEFAULT_MINOR_RT_VER = 5;

		// Token: 0x0400061C RID: 1564
		public ushort? MajorRuntimeVersion;

		// Token: 0x0400061D RID: 1565
		public ushort? MinorRuntimeVersion;

		// Token: 0x0400061E RID: 1566
		public ComImageFlags? Flags;

		// Token: 0x0400061F RID: 1567
		public uint? EntryPoint;
	}
}
