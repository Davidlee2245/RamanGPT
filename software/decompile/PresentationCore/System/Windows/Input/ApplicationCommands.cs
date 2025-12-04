using System;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x020004E1 RID: 1249
	public static class ApplicationCommands
	{
		// Token: 0x17000A13 RID: 2579
		// (get) Token: 0x060032FC RID: 13052 RVA: 0x00134862 File Offset: 0x00132E62
		public static RoutedUICommand Cut
		{
			get
			{
				return ApplicationCommands._EnsureCommand(ApplicationCommands.CommandId.Cut);
			}
		}

		// Token: 0x17000A14 RID: 2580
		// (get) Token: 0x060032FD RID: 13053 RVA: 0x0013486A File Offset: 0x00132E6A
		public static RoutedUICommand Copy
		{
			get
			{
				return ApplicationCommands._EnsureCommand(ApplicationCommands.CommandId.Copy);
			}
		}

		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x060032FE RID: 13054 RVA: 0x00134872 File Offset: 0x00132E72
		public static RoutedUICommand Paste
		{
			get
			{
				return ApplicationCommands._EnsureCommand(ApplicationCommands.CommandId.Paste);
			}
		}

		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x060032FF RID: 13055 RVA: 0x0013487A File Offset: 0x00132E7A
		public static RoutedUICommand Delete
		{
			get
			{
				return ApplicationCommands._EnsureCommand(ApplicationCommands.CommandId.Delete);
			}
		}

		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x06003300 RID: 13056 RVA: 0x00134882 File Offset: 0x00132E82
		public static RoutedUICommand Undo
		{
			get
			{
				return ApplicationCommands._EnsureCommand(ApplicationCommands.CommandId.Undo);
			}
		}

		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x06003301 RID: 13057 RVA: 0x0013488A File Offset: 0x00132E8A
		public static RoutedUICommand Redo
		{
			get
			{
				return ApplicationCommands._EnsureCommand(ApplicationCommands.CommandId.Redo);
			}
		}

		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x06003302 RID: 13058 RVA: 0x00134892 File Offset: 0x00132E92
		public static RoutedUICommand Find
		{
			get
			{
				return ApplicationCommands._EnsureCommand(ApplicationCommands.CommandId.Find);
			}
		}

		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x06003303 RID: 13059 RVA: 0x0013489A File Offset: 0x00132E9A
		public static RoutedUICommand Replace
		{
			get
			{
				return ApplicationCommands._EnsureCommand(ApplicationCommands.CommandId.Replace);
			}
		}

		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x06003304 RID: 13060 RVA: 0x001348A2 File Offset: 0x00132EA2
		public static RoutedUICommand SelectAll
		{
			get
			{
				return ApplicationCommands._EnsureCommand(ApplicationCommands.CommandId.SelectAll);
			}
		}

		// Token: 0x17000A1C RID: 2588
		// (get) Token: 0x06003305 RID: 13061 RVA: 0x001348AB File Offset: 0x00132EAB
		public static RoutedUICommand Help
		{
			get
			{
				return ApplicationCommands._EnsureCommand(ApplicationCommands.CommandId.Help);
			}
		}

		// Token: 0x17000A1D RID: 2589
		// (get) Token: 0x06003306 RID: 13062 RVA: 0x001348B3 File Offset: 0x00132EB3
		public static RoutedUICommand New
		{
			get
			{
				return ApplicationCommands._EnsureCommand(ApplicationCommands.CommandId.New);
			}
		}

		// Token: 0x17000A1E RID: 2590
		// (get) Token: 0x06003307 RID: 13063 RVA: 0x001348BC File Offset: 0x00132EBC
		public static RoutedUICommand Open
		{
			get
			{
				return ApplicationCommands._EnsureCommand(ApplicationCommands.CommandId.Open);
			}
		}

		// Token: 0x17000A1F RID: 2591
		// (get) Token: 0x06003308 RID: 13064 RVA: 0x001348C5 File Offset: 0x00132EC5
		public static RoutedUICommand Close
		{
			get
			{
				return ApplicationCommands._EnsureCommand(ApplicationCommands.CommandId.Close);
			}
		}

		// Token: 0x17000A20 RID: 2592
		// (get) Token: 0x06003309 RID: 13065 RVA: 0x001348CE File Offset: 0x00132ECE
		public static RoutedUICommand Save
		{
			get
			{
				return ApplicationCommands._EnsureCommand(ApplicationCommands.CommandId.Save);
			}
		}

		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x0600330A RID: 13066 RVA: 0x001348D7 File Offset: 0x00132ED7
		public static RoutedUICommand SaveAs
		{
			get
			{
				return ApplicationCommands._EnsureCommand(ApplicationCommands.CommandId.SaveAs);
			}
		}

		// Token: 0x17000A22 RID: 2594
		// (get) Token: 0x0600330B RID: 13067 RVA: 0x001348E0 File Offset: 0x00132EE0
		public static RoutedUICommand Print
		{
			get
			{
				return ApplicationCommands._EnsureCommand(ApplicationCommands.CommandId.Print);
			}
		}

		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x0600330C RID: 13068 RVA: 0x001348E9 File Offset: 0x00132EE9
		public static RoutedUICommand CancelPrint
		{
			get
			{
				return ApplicationCommands._EnsureCommand(ApplicationCommands.CommandId.CancelPrint);
			}
		}

		// Token: 0x17000A24 RID: 2596
		// (get) Token: 0x0600330D RID: 13069 RVA: 0x001348F2 File Offset: 0x00132EF2
		public static RoutedUICommand PrintPreview
		{
			get
			{
				return ApplicationCommands._EnsureCommand(ApplicationCommands.CommandId.PrintPreview);
			}
		}

		// Token: 0x17000A25 RID: 2597
		// (get) Token: 0x0600330E RID: 13070 RVA: 0x001348FB File Offset: 0x00132EFB
		public static RoutedUICommand Properties
		{
			get
			{
				return ApplicationCommands._EnsureCommand(ApplicationCommands.CommandId.Properties);
			}
		}

		// Token: 0x17000A26 RID: 2598
		// (get) Token: 0x0600330F RID: 13071 RVA: 0x00134904 File Offset: 0x00132F04
		public static RoutedUICommand ContextMenu
		{
			get
			{
				return ApplicationCommands._EnsureCommand(ApplicationCommands.CommandId.ContextMenu);
			}
		}

		// Token: 0x17000A27 RID: 2599
		// (get) Token: 0x06003310 RID: 13072 RVA: 0x0013490D File Offset: 0x00132F0D
		public static RoutedUICommand Stop
		{
			get
			{
				return ApplicationCommands._EnsureCommand(ApplicationCommands.CommandId.Stop);
			}
		}

		// Token: 0x17000A28 RID: 2600
		// (get) Token: 0x06003311 RID: 13073 RVA: 0x00134916 File Offset: 0x00132F16
		public static RoutedUICommand CorrectionList
		{
			get
			{
				return ApplicationCommands._EnsureCommand(ApplicationCommands.CommandId.CorrectionList);
			}
		}

		// Token: 0x17000A29 RID: 2601
		// (get) Token: 0x06003312 RID: 13074 RVA: 0x0013491F File Offset: 0x00132F1F
		public static RoutedUICommand NotACommand
		{
			get
			{
				return ApplicationCommands._EnsureCommand(ApplicationCommands.CommandId.NotACommand);
			}
		}

		// Token: 0x06003313 RID: 13075 RVA: 0x00134928 File Offset: 0x00132F28
		private static string GetPropertyName(ApplicationCommands.CommandId commandId)
		{
			string result = string.Empty;
			switch (commandId)
			{
			case ApplicationCommands.CommandId.Cut:
				result = "Cut";
				break;
			case ApplicationCommands.CommandId.Copy:
				result = "Copy";
				break;
			case ApplicationCommands.CommandId.Paste:
				result = "Paste";
				break;
			case ApplicationCommands.CommandId.Undo:
				result = "Undo";
				break;
			case ApplicationCommands.CommandId.Redo:
				result = "Redo";
				break;
			case ApplicationCommands.CommandId.Delete:
				result = "Delete";
				break;
			case ApplicationCommands.CommandId.Find:
				result = "Find";
				break;
			case ApplicationCommands.CommandId.Replace:
				result = "Replace";
				break;
			case ApplicationCommands.CommandId.Help:
				result = "Help";
				break;
			case ApplicationCommands.CommandId.SelectAll:
				result = "SelectAll";
				break;
			case ApplicationCommands.CommandId.New:
				result = "New";
				break;
			case ApplicationCommands.CommandId.Open:
				result = "Open";
				break;
			case ApplicationCommands.CommandId.Save:
				result = "Save";
				break;
			case ApplicationCommands.CommandId.SaveAs:
				result = "SaveAs";
				break;
			case ApplicationCommands.CommandId.Print:
				result = "Print";
				break;
			case ApplicationCommands.CommandId.CancelPrint:
				result = "CancelPrint";
				break;
			case ApplicationCommands.CommandId.PrintPreview:
				result = "PrintPreview";
				break;
			case ApplicationCommands.CommandId.Close:
				result = "Close";
				break;
			case ApplicationCommands.CommandId.Properties:
				result = "Properties";
				break;
			case ApplicationCommands.CommandId.ContextMenu:
				result = "ContextMenu";
				break;
			case ApplicationCommands.CommandId.CorrectionList:
				result = "CorrectionList";
				break;
			case ApplicationCommands.CommandId.Stop:
				result = "Stop";
				break;
			case ApplicationCommands.CommandId.NotACommand:
				result = "NotACommand";
				break;
			}
			return result;
		}

		// Token: 0x06003314 RID: 13076 RVA: 0x00134A6C File Offset: 0x0013306C
		internal static string GetUIText(byte commandId)
		{
			string result = string.Empty;
			switch (commandId)
			{
			case 0:
				result = SR.Get("CutText");
				break;
			case 1:
				result = SR.Get("CopyText");
				break;
			case 2:
				result = SR.Get("PasteText");
				break;
			case 3:
				result = SR.Get("UndoText");
				break;
			case 4:
				result = SR.Get("RedoText");
				break;
			case 5:
				result = SR.Get("DeleteText");
				break;
			case 6:
				result = SR.Get("FindText");
				break;
			case 7:
				result = SR.Get("ReplaceText");
				break;
			case 8:
				result = SR.Get("HelpText");
				break;
			case 9:
				result = SR.Get("SelectAllText");
				break;
			case 10:
				result = SR.Get("NewText");
				break;
			case 11:
				result = SR.Get("OpenText");
				break;
			case 12:
				result = SR.Get("SaveText");
				break;
			case 13:
				result = SR.Get("SaveAsText");
				break;
			case 14:
				result = SR.Get("PrintText");
				break;
			case 15:
				result = SR.Get("CancelPrintText");
				break;
			case 16:
				result = SR.Get("PrintPreviewText");
				break;
			case 17:
				result = SR.Get("CloseText");
				break;
			case 18:
				result = SR.Get("PropertiesText");
				break;
			case 19:
				result = SR.Get("ContextMenuText");
				break;
			case 20:
				result = SR.Get("CorrectionListText");
				break;
			case 21:
				result = SR.Get("StopText");
				break;
			case 22:
				result = SR.Get("NotACommandText");
				break;
			}
			return result;
		}

		// Token: 0x06003315 RID: 13077 RVA: 0x00134C3C File Offset: 0x0013323C
		internal static InputGestureCollection LoadDefaultGestureFromResource(byte commandId)
		{
			InputGestureCollection inputGestureCollection = new InputGestureCollection();
			switch (commandId)
			{
			case 0:
				KeyGesture.AddGesturesFromResourceStrings("Ctrl+X;Shift+Delete", SR.Get("CutKeyDisplayString"), inputGestureCollection);
				break;
			case 1:
				KeyGesture.AddGesturesFromResourceStrings("Ctrl+C;Ctrl+Insert", SR.Get("CopyKeyDisplayString"), inputGestureCollection);
				break;
			case 2:
				KeyGesture.AddGesturesFromResourceStrings("Ctrl+V;Shift+Insert", SR.Get("PasteKeyDisplayString"), inputGestureCollection);
				break;
			case 3:
				KeyGesture.AddGesturesFromResourceStrings("Ctrl+Z", SR.Get("UndoKeyDisplayString"), inputGestureCollection);
				break;
			case 4:
				KeyGesture.AddGesturesFromResourceStrings("Ctrl+Y", SR.Get("RedoKeyDisplayString"), inputGestureCollection);
				break;
			case 5:
				KeyGesture.AddGesturesFromResourceStrings("Del", SR.Get("DeleteKeyDisplayString"), inputGestureCollection);
				break;
			case 6:
				KeyGesture.AddGesturesFromResourceStrings("Ctrl+F", SR.Get("FindKeyDisplayString"), inputGestureCollection);
				break;
			case 7:
				KeyGesture.AddGesturesFromResourceStrings("Ctrl+H", SR.Get("ReplaceKeyDisplayString"), inputGestureCollection);
				break;
			case 8:
				KeyGesture.AddGesturesFromResourceStrings("F1", SR.Get("HelpKeyDisplayString"), inputGestureCollection);
				break;
			case 9:
				KeyGesture.AddGesturesFromResourceStrings("Ctrl+A", SR.Get("SelectAllKeyDisplayString"), inputGestureCollection);
				break;
			case 10:
				KeyGesture.AddGesturesFromResourceStrings("Ctrl+N", SR.Get("NewKeyDisplayString"), inputGestureCollection);
				break;
			case 11:
				KeyGesture.AddGesturesFromResourceStrings("Ctrl+O", SR.Get("OpenKeyDisplayString"), inputGestureCollection);
				break;
			case 12:
				KeyGesture.AddGesturesFromResourceStrings("Ctrl+S", SR.Get("SaveKeyDisplayString"), inputGestureCollection);
				break;
			case 14:
				KeyGesture.AddGesturesFromResourceStrings("Ctrl+P", SR.Get("PrintKeyDisplayString"), inputGestureCollection);
				break;
			case 16:
				KeyGesture.AddGesturesFromResourceStrings("Ctrl+F2", SR.Get("PrintPreviewKeyDisplayString"), inputGestureCollection);
				break;
			case 18:
				KeyGesture.AddGesturesFromResourceStrings("F4", SR.Get("PropertiesKeyDisplayString"), inputGestureCollection);
				break;
			case 19:
				KeyGesture.AddGesturesFromResourceStrings("Shift+F10;Apps", SR.Get("ContextMenuKeyDisplayString"), inputGestureCollection);
				break;
			case 20:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("CorrectionListKey"), SR.Get("CorrectionListKeyDisplayString"), inputGestureCollection);
				break;
			case 21:
				KeyGesture.AddGesturesFromResourceStrings("Esc", SR.Get("StopKeyDisplayString"), inputGestureCollection);
				break;
			}
			return inputGestureCollection;
		}

		// Token: 0x06003316 RID: 13078 RVA: 0x00134E98 File Offset: 0x00133498
		private static RoutedUICommand _EnsureCommand(ApplicationCommands.CommandId idCommand)
		{
			if (idCommand >= ApplicationCommands.CommandId.Cut && idCommand < ApplicationCommands.CommandId.Last)
			{
				object syncRoot = ApplicationCommands._internalCommands.SyncRoot;
				lock (syncRoot)
				{
					if (ApplicationCommands._internalCommands[(int)idCommand] == null)
					{
						RoutedUICommand routedUICommand = CommandLibraryHelper.CreateUICommand(ApplicationCommands.GetPropertyName(idCommand), typeof(ApplicationCommands), (byte)idCommand);
						ApplicationCommands._internalCommands[(int)idCommand] = routedUICommand;
					}
				}
				return ApplicationCommands._internalCommands[(int)idCommand];
			}
			return null;
		}

		// Token: 0x0400212A RID: 8490
		private static RoutedUICommand[] _internalCommands = new RoutedUICommand[23];

		// Token: 0x0400212B RID: 8491
		private const string ContextMenuKey = "Shift+F10;Apps";

		// Token: 0x0400212C RID: 8492
		private const string CopyKey = "Ctrl+C;Ctrl+Insert";

		// Token: 0x0400212D RID: 8493
		private const string CutKey = "Ctrl+X;Shift+Delete";

		// Token: 0x0400212E RID: 8494
		private const string DeleteKey = "Del";

		// Token: 0x0400212F RID: 8495
		private const string FindKey = "Ctrl+F";

		// Token: 0x04002130 RID: 8496
		private const string HelpKey = "F1";

		// Token: 0x04002131 RID: 8497
		private const string NewKey = "Ctrl+N";

		// Token: 0x04002132 RID: 8498
		private const string OpenKey = "Ctrl+O";

		// Token: 0x04002133 RID: 8499
		private const string PasteKey = "Ctrl+V;Shift+Insert";

		// Token: 0x04002134 RID: 8500
		private const string PrintKey = "Ctrl+P";

		// Token: 0x04002135 RID: 8501
		private const string PrintPreviewKey = "Ctrl+F2";

		// Token: 0x04002136 RID: 8502
		private const string PropertiesKey = "F4";

		// Token: 0x04002137 RID: 8503
		private const string RedoKey = "Ctrl+Y";

		// Token: 0x04002138 RID: 8504
		private const string ReplaceKey = "Ctrl+H";

		// Token: 0x04002139 RID: 8505
		private const string SaveKey = "Ctrl+S";

		// Token: 0x0400213A RID: 8506
		private const string SelectAllKey = "Ctrl+A";

		// Token: 0x0400213B RID: 8507
		private const string StopKey = "Esc";

		// Token: 0x0400213C RID: 8508
		private const string UndoKey = "Ctrl+Z";

		// Token: 0x020004E2 RID: 1250
		private enum CommandId : byte
		{
			// Token: 0x0400213E RID: 8510
			Cut,
			// Token: 0x0400213F RID: 8511
			Copy,
			// Token: 0x04002140 RID: 8512
			Paste,
			// Token: 0x04002141 RID: 8513
			Undo,
			// Token: 0x04002142 RID: 8514
			Redo,
			// Token: 0x04002143 RID: 8515
			Delete,
			// Token: 0x04002144 RID: 8516
			Find,
			// Token: 0x04002145 RID: 8517
			Replace,
			// Token: 0x04002146 RID: 8518
			Help,
			// Token: 0x04002147 RID: 8519
			SelectAll,
			// Token: 0x04002148 RID: 8520
			New,
			// Token: 0x04002149 RID: 8521
			Open,
			// Token: 0x0400214A RID: 8522
			Save,
			// Token: 0x0400214B RID: 8523
			SaveAs,
			// Token: 0x0400214C RID: 8524
			Print,
			// Token: 0x0400214D RID: 8525
			CancelPrint,
			// Token: 0x0400214E RID: 8526
			PrintPreview,
			// Token: 0x0400214F RID: 8527
			Close,
			// Token: 0x04002150 RID: 8528
			Properties,
			// Token: 0x04002151 RID: 8529
			ContextMenu,
			// Token: 0x04002152 RID: 8530
			CorrectionList,
			// Token: 0x04002153 RID: 8531
			Stop,
			// Token: 0x04002154 RID: 8532
			NotACommand,
			// Token: 0x04002155 RID: 8533
			Last
		}
	}
}
