using System;
using System.Windows;
using System.Windows.Media;
using MS.Internal.PresentationCore;

namespace MS.Internal.Media
{
	// Token: 0x020001E0 RID: 480
	[FriendAccessAllowed]
	internal static class TextOptionsInternal
	{
		// Token: 0x0600179C RID: 6044 RVA: 0x000CA05B File Offset: 0x000C865B
		[FriendAccessAllowed]
		public static void SetTextHintingMode(DependencyObject element, TextHintingMode value)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			element.SetValue(TextOptionsInternal.TextHintingModeProperty, value);
		}

		// Token: 0x0600179D RID: 6045 RVA: 0x000CA07C File Offset: 0x000C867C
		[FriendAccessAllowed]
		public static TextHintingMode GetTextHintingMode(DependencyObject element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return (TextHintingMode)element.GetValue(TextOptionsInternal.TextHintingModeProperty);
		}

		// Token: 0x04000E75 RID: 3701
		[FriendAccessAllowed]
		internal static readonly DependencyProperty TextHintingModeProperty = DependencyProperty.RegisterAttached("TextHintingMode", typeof(TextHintingMode), typeof(TextOptionsInternal), new UIPropertyMetadata(TextHintingMode.Auto), new ValidateValueCallback(System.Windows.Media.ValidateEnums.IsTextHintingModeValid));
	}
}
