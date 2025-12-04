using System;
using System.Collections.Generic;

namespace System.Windows.Ink
{
	// Token: 0x0200033A RID: 826
	internal static class IEnumerablePointHelper
	{
		// Token: 0x060022E6 RID: 8934 RVA: 0x000F8568 File Offset: 0x000F6B68
		internal static int GetCount(IEnumerable<Point> ienum)
		{
			ICollection<Point> collection = ienum as ICollection<Point>;
			if (collection != null)
			{
				return collection.Count;
			}
			int num = 0;
			foreach (Point point in ienum)
			{
				num++;
			}
			return num;
		}

		// Token: 0x060022E7 RID: 8935 RVA: 0x000F85C4 File Offset: 0x000F6BC4
		internal static Point[] GetPointArray(IEnumerable<Point> ienum)
		{
			Point[] array = ienum as Point[];
			if (array != null)
			{
				return array;
			}
			array = new Point[IEnumerablePointHelper.GetCount(ienum)];
			int num = 0;
			foreach (Point point in ienum)
			{
				array[num++] = point;
			}
			return array;
		}
	}
}
