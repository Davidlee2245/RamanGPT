using System;

namespace dnSpy.BackgroundImage
{
	// Token: 0x02000752 RID: 1874
	internal interface IImageSourceServiceListener
	{
		// Token: 0x06003880 RID: 14464
		void OnEnabled();

		// Token: 0x06003881 RID: 14465
		void OnDisabled();

		// Token: 0x06003882 RID: 14466
		void OnImageChanged();

		// Token: 0x06003883 RID: 14467
		void OnSettingsChanged();
	}
}
