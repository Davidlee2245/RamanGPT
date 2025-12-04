using System;
using dnSpy.Text.Settings;

namespace dnSpy.Output.Settings
{
	// Token: 0x02000259 RID: 601
	internal sealed class GeneralAppSettingsPage : GeneralAppSettingsPageBase
	{
		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x0600162C RID: 5676 RVA: 0x00058C4C File Offset: 0x00056E4C
		public override Guid ParentGuid
		{
			get
			{
				return new Guid("26FAD694-0964-476C-AA73-7EE94FBAFFA3");
			}
		}

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x0600162D RID: 5677 RVA: 0x00058C58 File Offset: 0x00056E58
		public override Guid Guid
		{
			get
			{
				return new Guid("FB352B1B-A310-480E-B0D6-C3F78CAA2B32");
			}
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x0600162E RID: 5678 RVA: 0x00058C64 File Offset: 0x00056E64
		public override double Order
		{
			get
			{
				return 1000.0;
			}
		}

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x0600162F RID: 5679 RVA: 0x00058C6F File Offset: 0x00056E6F
		// (set) Token: 0x06001630 RID: 5680 RVA: 0x00058C77 File Offset: 0x00056E77
		public bool ShowTimestamps
		{
			get
			{
				return this.showTimestamps;
			}
			set
			{
				if (this.showTimestamps != value)
				{
					this.showTimestamps = value;
					base.OnPropertyChanged("ShowTimestamps");
				}
			}
		}

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x06001631 RID: 5681 RVA: 0x00058C94 File Offset: 0x00056E94
		// (set) Token: 0x06001632 RID: 5682 RVA: 0x00058C9C File Offset: 0x00056E9C
		public string TimestampDateTimeFormat
		{
			get
			{
				return this.timestampDateTimeFormat;
			}
			set
			{
				if (this.timestampDateTimeFormat != value)
				{
					this.timestampDateTimeFormat = value;
					base.OnPropertyChanged("TimestampDateTimeFormat");
				}
			}
		}

		// Token: 0x06001633 RID: 5683 RVA: 0x00058CBE File Offset: 0x00056EBE
		public GeneralAppSettingsPage(IOutputWindowOptions options) : base(options)
		{
			this.options = options;
			this.ShowTimestamps = options.ShowTimestamps;
			this.timestampDateTimeFormat = options.TimestampDateTimeFormat;
		}

		// Token: 0x06001634 RID: 5684 RVA: 0x00058CE6 File Offset: 0x00056EE6
		public override void OnApply()
		{
			this.options.ShowTimestamps = this.ShowTimestamps;
			this.options.TimestampDateTimeFormat = this.TimestampDateTimeFormat;
			base.OnApply();
		}

		// Token: 0x04000835 RID: 2101
		private bool showTimestamps;

		// Token: 0x04000836 RID: 2102
		private string timestampDateTimeFormat;

		// Token: 0x04000837 RID: 2103
		private readonly IOutputWindowOptions options;
	}
}
