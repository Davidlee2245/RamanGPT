using System;
using System.Windows.Media;

namespace System.Windows.Ink
{
	// Token: 0x02000362 RID: 866
	internal static class MatrixHelper
	{
		// Token: 0x0600245C RID: 9308 RVA: 0x00102098 File Offset: 0x00100698
		internal static bool ContainsNaN(Matrix matrix)
		{
			return double.IsNaN(matrix.M11) || double.IsNaN(matrix.M12) || double.IsNaN(matrix.M21) || double.IsNaN(matrix.M22) || double.IsNaN(matrix.OffsetX) || double.IsNaN(matrix.OffsetY);
		}

		// Token: 0x0600245D RID: 9309 RVA: 0x001020FC File Offset: 0x001006FC
		internal static bool ContainsInfinity(Matrix matrix)
		{
			return double.IsInfinity(matrix.M11) || double.IsInfinity(matrix.M12) || double.IsInfinity(matrix.M21) || double.IsInfinity(matrix.M22) || double.IsInfinity(matrix.OffsetX) || double.IsInfinity(matrix.OffsetY);
		}
	}
}
