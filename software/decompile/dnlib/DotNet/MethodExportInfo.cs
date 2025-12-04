using System;
using System.Diagnostics;

namespace dnlib.DotNet
{
	// Token: 0x020000E6 RID: 230
	[DebuggerDisplay("{Ordinal} {Name} {Options}")]
	public sealed class MethodExportInfo
	{
		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06000AD2 RID: 2770 RVA: 0x0001B9FF File Offset: 0x00019BFF
		// (set) Token: 0x06000AD3 RID: 2771 RVA: 0x0001BA07 File Offset: 0x00019C07
		public ushort? Ordinal
		{
			get
			{
				return this.ordinal;
			}
			set
			{
				this.ordinal = value;
			}
		}

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06000AD4 RID: 2772 RVA: 0x0001BA10 File Offset: 0x00019C10
		// (set) Token: 0x06000AD5 RID: 2773 RVA: 0x0001BA18 File Offset: 0x00019C18
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06000AD6 RID: 2774 RVA: 0x0001BA21 File Offset: 0x00019C21
		// (set) Token: 0x06000AD7 RID: 2775 RVA: 0x0001BA29 File Offset: 0x00019C29
		public MethodExportInfoOptions Options
		{
			get
			{
				return this.options;
			}
			set
			{
				this.options = value;
			}
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x0001BA32 File Offset: 0x00019C32
		public MethodExportInfo()
		{
			this.options = MethodExportInfoOptions.FromUnmanaged;
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x0001BA41 File Offset: 0x00019C41
		public MethodExportInfo(string name)
		{
			this.options = MethodExportInfoOptions.FromUnmanaged;
			this.name = name;
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x0001BA57 File Offset: 0x00019C57
		public MethodExportInfo(ushort ordinal)
		{
			this.options = MethodExportInfoOptions.FromUnmanaged;
			this.ordinal = new ushort?(ordinal);
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x0001BA72 File Offset: 0x00019C72
		public MethodExportInfo(string name, ushort? ordinal)
		{
			this.options = MethodExportInfoOptions.FromUnmanaged;
			this.name = name;
			this.ordinal = ordinal;
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x0001BA8F File Offset: 0x00019C8F
		public MethodExportInfo(string name, ushort? ordinal, MethodExportInfoOptions options)
		{
			this.options = options;
			this.name = name;
			this.ordinal = ordinal;
		}

		// Token: 0x0400033E RID: 830
		private MethodExportInfoOptions options;

		// Token: 0x0400033F RID: 831
		private ushort? ordinal;

		// Token: 0x04000340 RID: 832
		private string name;

		// Token: 0x04000341 RID: 833
		private const MethodExportInfoOptions DefaultOptions = MethodExportInfoOptions.FromUnmanaged;
	}
}
