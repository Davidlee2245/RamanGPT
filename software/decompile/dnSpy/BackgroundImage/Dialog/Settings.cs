using System;
using System.Linq;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Text;

namespace dnSpy.BackgroundImage.Dialog
{
	// Token: 0x0200075D RID: 1885
	internal sealed class Settings : ViewModelBase
	{
		// Token: 0x17000FAF RID: 4015
		// (get) Token: 0x06003931 RID: 14641 RVA: 0x000DDEDE File Offset: 0x000DC0DE
		public RawSettings RawSettings { get; }

		// Token: 0x17000FB0 RID: 4016
		// (get) Token: 0x06003932 RID: 14642 RVA: 0x000DDEE6 File Offset: 0x000DC0E6
		public string Id { get; }

		// Token: 0x17000FB1 RID: 4017
		// (get) Token: 0x06003933 RID: 14643 RVA: 0x000DDEEE File Offset: 0x000DC0EE
		public string Name { get; }

		// Token: 0x17000FB2 RID: 4018
		// (get) Token: 0x06003934 RID: 14644 RVA: 0x000DDEF6 File Offset: 0x000DC0F6
		// (set) Token: 0x06003935 RID: 14645 RVA: 0x000DDEFE File Offset: 0x000DC0FE
		public string Images { get; set; }

		// Token: 0x06003936 RID: 14646 RVA: 0x000DDF08 File Offset: 0x000DC108
		public Settings(ImageSettingsInfo info)
		{
			this.RawSettings = info.RawSettings;
			this.Id = info.Lazy.Value.Id;
			this.Name = info.Lazy.Value.DisplayName;
			this.Images = string.Join(Environment.NewLine, this.RawSettings.Images);
			if (this.Images.Length != 0)
			{
				this.Images += Environment.NewLine;
			}
		}

		// Token: 0x06003937 RID: 14647 RVA: 0x000DDF94 File Offset: 0x000DC194
		public RawSettings GetUpdatedRawSettings()
		{
			this.RawSettings.Images = (from a in this.Images.Split(LineConstants.newLineChars)
			select a.Trim() into a
			where !string.IsNullOrEmpty(a)
			select a).ToArray<string>();
			return this.RawSettings;
		}
	}
}
