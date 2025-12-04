using System;

namespace dnSpy.Extension
{
	// Token: 0x020004F8 RID: 1272
	internal sealed class ExtensionConfig
	{
		// Token: 0x17000BB8 RID: 3000
		// (get) Token: 0x06002924 RID: 10532 RVA: 0x000AA41C File Offset: 0x000A861C
		// (set) Token: 0x06002925 RID: 10533 RVA: 0x000AA424 File Offset: 0x000A8624
		public Version OSVersion { get; set; }

		// Token: 0x17000BB9 RID: 3001
		// (get) Token: 0x06002926 RID: 10534 RVA: 0x000AA42D File Offset: 0x000A862D
		// (set) Token: 0x06002927 RID: 10535 RVA: 0x000AA435 File Offset: 0x000A8635
		public Version FrameworkVersion { get; set; }

		// Token: 0x17000BBA RID: 3002
		// (get) Token: 0x06002928 RID: 10536 RVA: 0x000AA43E File Offset: 0x000A863E
		// (set) Token: 0x06002929 RID: 10537 RVA: 0x000AA446 File Offset: 0x000A8646
		public Version AppVersion { get; set; }

		// Token: 0x0600292A RID: 10538 RVA: 0x000AA44F File Offset: 0x000A864F
		public bool IsSupportedOSversion(Version version)
		{
			return this.OSVersion == null || this.OSVersion <= version;
		}

		// Token: 0x0600292B RID: 10539 RVA: 0x000AA467 File Offset: 0x000A8667
		public bool IsSupportedFrameworkVersion(Version version)
		{
			return this.FrameworkVersion == null || this.FrameworkVersion <= version;
		}

		// Token: 0x0600292C RID: 10540 RVA: 0x000AA47F File Offset: 0x000A867F
		public bool IsSupportedAppVersion(Version version)
		{
			return this.AppVersion == null || this.AppVersion <= version;
		}
	}
}
