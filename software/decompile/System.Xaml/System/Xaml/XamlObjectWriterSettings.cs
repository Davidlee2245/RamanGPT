using System;
using System.Windows.Markup;
using System.Xaml.Permissions;

namespace System.Xaml
{
	// Token: 0x0200001B RID: 27
	public class XamlObjectWriterSettings : XamlWriterSettings
	{
		// Token: 0x060000DC RID: 220 RVA: 0x0001E4FC File Offset: 0x0001D2FC
		public XamlObjectWriterSettings()
		{
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0001E504 File Offset: 0x0001D304
		public XamlObjectWriterSettings(XamlObjectWriterSettings settings)
		{
			if (settings == null)
			{
				throw new ArgumentNullException("settings");
			}
			this.AfterBeginInitHandler = settings.AfterBeginInitHandler;
			this.BeforePropertiesHandler = settings.BeforePropertiesHandler;
			this.AfterPropertiesHandler = settings.AfterPropertiesHandler;
			this.AfterEndInitHandler = settings.AfterEndInitHandler;
			this.XamlSetValueHandler = settings.XamlSetValueHandler;
			this.RootObjectInstance = settings.RootObjectInstance;
			this.IgnoreCanConvert = settings.IgnoreCanConvert;
			this.ExternalNameScope = settings.ExternalNameScope;
			this.SkipDuplicatePropertyCheck = settings.SkipDuplicatePropertyCheck;
			this.RegisterNamesOnExternalNamescope = settings.RegisterNamesOnExternalNamescope;
			this.AccessLevel = settings.AccessLevel;
			this.SkipProvideValueOnRoot = settings.SkipProvideValueOnRoot;
			this.PreferUnconvertedDictionaryKeys = settings.PreferUnconvertedDictionaryKeys;
			this.SourceBamlUri = settings.SourceBamlUri;
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000DE RID: 222 RVA: 0x0001E5CD File Offset: 0x0001D3CD
		// (set) Token: 0x060000DF RID: 223 RVA: 0x0001E5D5 File Offset: 0x0001D3D5
		public EventHandler<XamlObjectEventArgs> AfterBeginInitHandler { get; set; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x0001E5DE File Offset: 0x0001D3DE
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x0001E5E6 File Offset: 0x0001D3E6
		public EventHandler<XamlObjectEventArgs> BeforePropertiesHandler { get; set; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x0001E5EF File Offset: 0x0001D3EF
		// (set) Token: 0x060000E3 RID: 227 RVA: 0x0001E5F7 File Offset: 0x0001D3F7
		public EventHandler<XamlObjectEventArgs> AfterPropertiesHandler { get; set; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x0001E600 File Offset: 0x0001D400
		// (set) Token: 0x060000E5 RID: 229 RVA: 0x0001E608 File Offset: 0x0001D408
		public EventHandler<XamlObjectEventArgs> AfterEndInitHandler { get; set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x0001E611 File Offset: 0x0001D411
		// (set) Token: 0x060000E7 RID: 231 RVA: 0x0001E619 File Offset: 0x0001D419
		public EventHandler<XamlSetValueEventArgs> XamlSetValueHandler { get; set; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x0001E622 File Offset: 0x0001D422
		// (set) Token: 0x060000E9 RID: 233 RVA: 0x0001E62A File Offset: 0x0001D42A
		public object RootObjectInstance { get; set; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000EA RID: 234 RVA: 0x0001E633 File Offset: 0x0001D433
		// (set) Token: 0x060000EB RID: 235 RVA: 0x0001E63B File Offset: 0x0001D43B
		public bool IgnoreCanConvert { get; set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000EC RID: 236 RVA: 0x0001E644 File Offset: 0x0001D444
		// (set) Token: 0x060000ED RID: 237 RVA: 0x0001E64C File Offset: 0x0001D44C
		public INameScope ExternalNameScope { get; set; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000EE RID: 238 RVA: 0x0001E655 File Offset: 0x0001D455
		// (set) Token: 0x060000EF RID: 239 RVA: 0x0001E65D File Offset: 0x0001D45D
		public bool SkipDuplicatePropertyCheck { get; set; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x0001E666 File Offset: 0x0001D466
		// (set) Token: 0x060000F1 RID: 241 RVA: 0x0001E66E File Offset: 0x0001D46E
		public bool RegisterNamesOnExternalNamescope { get; set; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x0001E677 File Offset: 0x0001D477
		// (set) Token: 0x060000F3 RID: 243 RVA: 0x0001E67F File Offset: 0x0001D47F
		public bool SkipProvideValueOnRoot { get; set; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x0001E688 File Offset: 0x0001D488
		// (set) Token: 0x060000F5 RID: 245 RVA: 0x0001E690 File Offset: 0x0001D490
		public bool PreferUnconvertedDictionaryKeys { get; set; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x0001E699 File Offset: 0x0001D499
		// (set) Token: 0x060000F7 RID: 247 RVA: 0x0001E6A1 File Offset: 0x0001D4A1
		public Uri SourceBamlUri { get; set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x0001E6AA File Offset: 0x0001D4AA
		// (set) Token: 0x060000F9 RID: 249 RVA: 0x0001E6B2 File Offset: 0x0001D4B2
		public XamlAccessLevel AccessLevel { get; set; }

		// Token: 0x060000FA RID: 250 RVA: 0x0001E6BB File Offset: 0x0001D4BB
		internal XamlObjectWriterSettings StripDelegates()
		{
			return new XamlObjectWriterSettings(this)
			{
				AfterBeginInitHandler = null,
				AfterEndInitHandler = null,
				AfterPropertiesHandler = null,
				BeforePropertiesHandler = null,
				XamlSetValueHandler = null
			};
		}
	}
}
