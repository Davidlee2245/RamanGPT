using System;
using System.Windows.Ink;

namespace MS.Internal.Ink.InkSerializedFormat
{
	// Token: 0x0200037B RID: 891
	internal static class StrokeIdGenerator
	{
		// Token: 0x06002502 RID: 9474 RVA: 0x00106520 File Offset: 0x00104B20
		internal static int[] GetStrokeIds(StrokeCollection strokes)
		{
			int[] array = new int[strokes.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = i + 1;
			}
			return array;
		}
	}
}
