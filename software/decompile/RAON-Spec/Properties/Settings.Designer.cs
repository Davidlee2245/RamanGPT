using System;
using System.CodeDom.Compiler;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace RAON_Spec.Properties
{
	// Token: 0x02000019 RID: 25
	[CompilerGenerated]
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "17.7.0.0")]
	internal sealed partial class Settings : ApplicationSettingsBase
	{
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060004B6 RID: 1206 RVA: 0x0008E69C File Offset: 0x0008C89C
		public static Settings Default
		{
			get
			{
				return Settings.defaultInstance;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060004B7 RID: 1207 RVA: 0x0008E6A3 File Offset: 0x0008C8A3
		// (set) Token: 0x060004B8 RID: 1208 RVA: 0x0008E6B5 File Offset: 0x0008C8B5
		[UserScopedSetting]
		[DebuggerNonUserCode]
		[DefaultSettingValue("False")]
		public bool bIsSaveAsRawData
		{
			get
			{
				return (bool)this["bIsSaveAsRawData"];
			}
			set
			{
				this["bIsSaveAsRawData"] = value;
			}
		}

		// Token: 0x0400060E RID: 1550
		private static Settings defaultInstance = (Settings)SettingsBase.Synchronized(new Settings());
	}
}
