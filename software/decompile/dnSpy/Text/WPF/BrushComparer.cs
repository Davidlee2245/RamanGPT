using System;
using System.Windows.Media;

namespace dnSpy.Text.WPF
{
	// Token: 0x0200004C RID: 76
	internal static class BrushComparer
	{
		// Token: 0x060002B7 RID: 695 RVA: 0x0000FEDC File Offset: 0x0000E0DC
		public static bool Equals(Brush a, Brush b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (a.Opacity == 0.0 && b.Opacity == 0.0)
			{
				return true;
			}
			SolidColorBrush sa = a as SolidColorBrush;
			SolidColorBrush sb = b as SolidColorBrush;
			if (sa != null && sb != null)
			{
				return (sa.Color.A == 0 && sb.Color.A == 0) || (sa.Color.A == sb.Color.A && sa.Color.R == sb.Color.R && sa.Color.G == sb.Color.G && sa.Color.B == sb.Color.B);
			}
			return a.Equals(b);
		}
	}
}
