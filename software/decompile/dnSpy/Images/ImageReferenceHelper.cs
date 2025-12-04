using System;
using dnSpy.Contracts.Images;

namespace dnSpy.Images
{
	// Token: 0x02000307 RID: 775
	internal static class ImageReferenceHelper
	{
		// Token: 0x06001AD4 RID: 6868 RVA: 0x000695A4 File Offset: 0x000677A4
		public static ImageReference? GetImageReference(object item, string iconName)
		{
			if (string2.IsNullOrEmpty(iconName))
			{
				return null;
			}
			int colonIndex = iconName.IndexOf(':');
			if (colonIndex < 0)
			{
				return new ImageReference?(new ImageReference(item.GetType().Assembly, iconName));
			}
			string text = iconName.Substring(0, colonIndex).Trim();
			iconName = iconName.Substring(colonIndex + 1).Trim();
			if (!text.Equals("img", StringComparison.OrdinalIgnoreCase))
			{
				return null;
			}
			ImageReference imageReference;
			if (ImageReference.TryParse(iconName, out imageReference))
			{
				return new ImageReference?(imageReference);
			}
			return null;
		}
	}
}
