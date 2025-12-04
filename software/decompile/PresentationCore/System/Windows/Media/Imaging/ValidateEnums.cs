using System;

namespace System.Windows.Media.Imaging
{
	// Token: 0x02000866 RID: 2150
	internal static class ValidateEnums
	{
		// Token: 0x0600545B RID: 21595 RVA: 0x0019B55C File Offset: 0x00199B5C
		public static bool IsRotationValid(object valueObject)
		{
			Rotation rotation = (Rotation)valueObject;
			return rotation == Rotation.Rotate0 || rotation == Rotation.Rotate90 || rotation == Rotation.Rotate180 || rotation == Rotation.Rotate270;
		}
	}
}
