using System;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Output
{
	// Token: 0x02000240 RID: 576
	internal static class DefaultOutputOptions
	{
		// Token: 0x04000806 RID: 2054
		public const string ShowTimestampsName = "Output/ShowTimestamps";

		// Token: 0x04000807 RID: 2055
		public static readonly EditorOptionKey<bool> ShowTimestampsId = new EditorOptionKey<bool>("Output/ShowTimestamps");

		// Token: 0x04000808 RID: 2056
		public const string TimestampDateTimeFormatName = "Output/TimestampDateTimeFormat";

		// Token: 0x04000809 RID: 2057
		public const string DefaultTimestampDateTimeFormat = "HH:mm:ss.fff";

		// Token: 0x0400080A RID: 2058
		public static readonly EditorOptionKey<string> TimestampDateTimeFormatId = new EditorOptionKey<string>("Output/TimestampDateTimeFormat");
	}
}
