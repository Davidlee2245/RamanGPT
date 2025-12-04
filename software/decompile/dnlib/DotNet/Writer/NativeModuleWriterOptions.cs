using System;

namespace dnlib.DotNet.Writer
{
	// Token: 0x0200019F RID: 415
	public sealed class NativeModuleWriterOptions : ModuleWriterOptionsBase
	{
		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x060016A1 RID: 5793 RVA: 0x00042A2B File Offset: 0x00040C2B
		// (set) Token: 0x060016A2 RID: 5794 RVA: 0x00042A33 File Offset: 0x00040C33
		public bool KeepExtraPEData { get; set; }

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x060016A3 RID: 5795 RVA: 0x00042A3C File Offset: 0x00040C3C
		// (set) Token: 0x060016A4 RID: 5796 RVA: 0x00042A44 File Offset: 0x00040C44
		public bool KeepWin32Resources { get; set; }

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x060016A5 RID: 5797 RVA: 0x00042A4D File Offset: 0x00040C4D
		internal bool OptimizeImageSize { get; }

		// Token: 0x060016A6 RID: 5798 RVA: 0x00042A58 File Offset: 0x00040C58
		public NativeModuleWriterOptions(ModuleDefMD module, bool optimizeImageSize) : base(module)
		{
			base.MetadataOptions.Flags |= MetadataFlags.PreserveAllMethodRids;
			if (optimizeImageSize)
			{
				this.OptimizeImageSize = 1;
				base.MetadataOptions.Flags |= (MetadataFlags.PreserveTypeRefRids | MetadataFlags.PreserveTypeDefRids | MetadataFlags.PreserveTypeSpecRids);
			}
		}
	}
}
