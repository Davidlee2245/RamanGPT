using System;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet
{
	// Token: 0x020000F0 RID: 240
	public sealed class ModuleCreationOptions
	{
		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06000B1E RID: 2846 RVA: 0x0001C38C File Offset: 0x0001A58C
		// (set) Token: 0x06000B1F RID: 2847 RVA: 0x0001C394 File Offset: 0x0001A594
		public ModuleContext Context { get; set; }

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06000B20 RID: 2848 RVA: 0x0001C39D File Offset: 0x0001A59D
		// (set) Token: 0x06000B21 RID: 2849 RVA: 0x0001C3A5 File Offset: 0x0001A5A5
		public PdbReaderOptions PdbOptions { get; set; }

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06000B22 RID: 2850 RVA: 0x0001C3AE File Offset: 0x0001A5AE
		// (set) Token: 0x06000B23 RID: 2851 RVA: 0x0001C3B6 File Offset: 0x0001A5B6
		public object PdbFileOrData { get; set; }

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06000B24 RID: 2852 RVA: 0x0001C3BF File Offset: 0x0001A5BF
		// (set) Token: 0x06000B25 RID: 2853 RVA: 0x0001C3C7 File Offset: 0x0001A5C7
		public bool TryToLoadPdbFromDisk { get; set; } = true;

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x06000B26 RID: 2854 RVA: 0x0001C3D0 File Offset: 0x0001A5D0
		// (set) Token: 0x06000B27 RID: 2855 RVA: 0x0001C3D8 File Offset: 0x0001A5D8
		public AssemblyRef CorLibAssemblyRef { get; set; }

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06000B28 RID: 2856 RVA: 0x0001C3E1 File Offset: 0x0001A5E1
		// (set) Token: 0x06000B29 RID: 2857 RVA: 0x0001C3E9 File Offset: 0x0001A5E9
		public CLRRuntimeReaderKind Runtime { get; set; }

		// Token: 0x06000B2A RID: 2858 RVA: 0x0001C3F2 File Offset: 0x0001A5F2
		public ModuleCreationOptions()
		{
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x0001C401 File Offset: 0x0001A601
		public ModuleCreationOptions(ModuleContext context)
		{
			this.Context = context;
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x0001C417 File Offset: 0x0001A617
		public ModuleCreationOptions(CLRRuntimeReaderKind runtime)
		{
			this.Runtime = runtime;
		}

		// Token: 0x06000B2D RID: 2861 RVA: 0x0001C42D File Offset: 0x0001A62D
		public ModuleCreationOptions(ModuleContext context, CLRRuntimeReaderKind runtime)
		{
			this.Context = context;
			this.Runtime = runtime;
		}

		// Token: 0x0400036E RID: 878
		internal static readonly ModuleCreationOptions Default = new ModuleCreationOptions();

		// Token: 0x04000370 RID: 880
		internal const PdbReaderOptions DefaultPdbReaderOptions = PdbReaderOptions.None;
	}
}
