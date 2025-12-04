using System;

namespace System.Windows
{
	// Token: 0x0200039B RID: 923
	internal static class ValidateEnums
	{
		// Token: 0x0600263E RID: 9790 RVA: 0x0010A580 File Offset: 0x00108B80
		public static bool IsTextDecorationLocationValid(object valueObject)
		{
			TextDecorationLocation textDecorationLocation = (TextDecorationLocation)valueObject;
			return textDecorationLocation == TextDecorationLocation.Underline || textDecorationLocation == TextDecorationLocation.OverLine || textDecorationLocation == TextDecorationLocation.Strikethrough || textDecorationLocation == TextDecorationLocation.Baseline;
		}

		// Token: 0x0600263F RID: 9791 RVA: 0x0010A5A8 File Offset: 0x00108BA8
		public static bool IsTextDecorationUnitValid(object valueObject)
		{
			TextDecorationUnit textDecorationUnit = (TextDecorationUnit)valueObject;
			return textDecorationUnit == TextDecorationUnit.FontRecommended || textDecorationUnit == TextDecorationUnit.FontRenderingEmSize || textDecorationUnit == TextDecorationUnit.Pixel;
		}
	}
}
