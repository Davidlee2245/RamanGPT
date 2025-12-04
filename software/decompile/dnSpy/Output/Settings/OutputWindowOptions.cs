using System;
using dnSpy.Contracts.Settings.Groups;
using dnSpy.Text.Settings;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Output.Settings
{
	// Token: 0x0200025C RID: 604
	internal sealed class OutputWindowOptions : CommonEditorOptions, IOutputWindowOptions, ICommonEditorOptions
	{
		// Token: 0x0600163C RID: 5692 RVA: 0x00058D54 File Offset: 0x00056F54
		public OutputWindowOptions(ITextViewOptionsGroup group, IContentType contentType) : base(group, contentType)
		{
		}

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x0600163D RID: 5693 RVA: 0x00058D5E File Offset: 0x00056F5E
		// (set) Token: 0x0600163E RID: 5694 RVA: 0x00058D7B File Offset: 0x00056F7B
		public bool ShowTimestamps
		{
			get
			{
				return this.group.GetOptionValue<bool>(base.ContentType.TypeName, DefaultOutputOptions.ShowTimestampsId);
			}
			set
			{
				this.group.SetOptionValue<bool>(base.ContentType.TypeName, DefaultOutputOptions.ShowTimestampsId, value);
			}
		}

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x0600163F RID: 5695 RVA: 0x00058D99 File Offset: 0x00056F99
		// (set) Token: 0x06001640 RID: 5696 RVA: 0x00058DB6 File Offset: 0x00056FB6
		public string TimestampDateTimeFormat
		{
			get
			{
				return this.group.GetOptionValue<string>(base.ContentType.TypeName, DefaultOutputOptions.TimestampDateTimeFormatId);
			}
			set
			{
				this.group.SetOptionValue<string>(base.ContentType.TypeName, DefaultOutputOptions.TimestampDateTimeFormatId, value);
			}
		}
	}
}
