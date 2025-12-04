using System;
using System.Windows.Input;

namespace dnSpy.Output
{
	// Token: 0x02000246 RID: 582
	internal static class OutputCommands
	{
		// Token: 0x060015B1 RID: 5553 RVA: 0x00057C8C File Offset: 0x00055E8C
		static OutputCommands()
		{
			for (int i = 0; i < OutputCommands.SelectLogWindowCommands.Length; i++)
			{
				int num = i + 1;
				RoutedCommand cmd = new RoutedCommand("SelectLogWindowCommand" + num.ToString(), typeof(OutputCommands));
				OutputCommands.SelectLogWindowCommands[i] = cmd;
				if (i < 10)
				{
					cmd.InputGestures.Add(new KeyGesture(Key.D0 + num % 10, ModifierKeys.Control));
				}
			}
		}

		// Token: 0x04000815 RID: 2069
		public static readonly RoutedCommand CopyCommand = new RoutedCommand("CopyCommand", typeof(OutputCommands));

		// Token: 0x04000816 RID: 2070
		public static readonly RoutedCommand ClearAllCommand = new RoutedCommand("ClearAllCommand", typeof(OutputCommands));

		// Token: 0x04000817 RID: 2071
		public static readonly RoutedCommand ToggleWordWrapCommand = new RoutedCommand("ToggleWordWrapCommand", typeof(OutputCommands));

		// Token: 0x04000818 RID: 2072
		public static readonly RoutedCommand ToggleShowLineNumbersCommand = new RoutedCommand("ToggleShowLineNumbersCommand", typeof(OutputCommands));

		// Token: 0x04000819 RID: 2073
		public static readonly RoutedCommand ToggleShowTimestampsCommand = new RoutedCommand("ToggleShowTimestampsCommand", typeof(OutputCommands));

		// Token: 0x0400081A RID: 2074
		public static readonly RoutedCommand[] SelectLogWindowCommands = new RoutedCommand[10];
	}
}
