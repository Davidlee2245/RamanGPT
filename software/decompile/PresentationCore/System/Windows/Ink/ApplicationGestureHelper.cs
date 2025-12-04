using System;

namespace System.Windows.Ink
{
	// Token: 0x02000386 RID: 902
	internal static class ApplicationGestureHelper
	{
		// Token: 0x06002518 RID: 9496 RVA: 0x0010773C File Offset: 0x00105D3C
		internal static bool IsDefined(ApplicationGesture applicationGesture)
		{
			if (applicationGesture <= ApplicationGesture.SemicircleRight)
			{
				if (applicationGesture <= ApplicationGesture.Check)
				{
					if (applicationGesture != ApplicationGesture.AllGestures && applicationGesture - ApplicationGesture.NoGesture > 5)
					{
						return false;
					}
				}
				else if (applicationGesture - ApplicationGesture.Curlicue > 1 && applicationGesture - ApplicationGesture.Circle > 1 && applicationGesture - ApplicationGesture.SemicircleLeft > 1)
				{
					return false;
				}
			}
			else if (applicationGesture <= ApplicationGesture.Right)
			{
				if (applicationGesture - ApplicationGesture.ChevronUp > 3 && applicationGesture - ApplicationGesture.ArrowUp > 3 && applicationGesture - ApplicationGesture.Up > 3)
				{
					return false;
				}
			}
			else if (applicationGesture - ApplicationGesture.UpDown > 15 && applicationGesture != ApplicationGesture.Exclamation && applicationGesture - ApplicationGesture.Tap > 1)
			{
				return false;
			}
			return true;
		}

		// Token: 0x0400186F RID: 6255
		internal static readonly int CountOfValues = 44;
	}
}
