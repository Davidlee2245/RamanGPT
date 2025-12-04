using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x020004ED RID: 1261
	public static class ComponentCommands
	{
		// Token: 0x17000A67 RID: 2663
		// (get) Token: 0x060033B9 RID: 13241 RVA: 0x00136E8A File Offset: 0x0013548A
		public static RoutedUICommand ScrollPageUp
		{
			get
			{
				return ComponentCommands._EnsureCommand(ComponentCommands.CommandId.ScrollPageUp);
			}
		}

		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x060033BA RID: 13242 RVA: 0x00136E92 File Offset: 0x00135492
		public static RoutedUICommand ScrollPageDown
		{
			get
			{
				return ComponentCommands._EnsureCommand(ComponentCommands.CommandId.ScrollPageDown);
			}
		}

		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x060033BB RID: 13243 RVA: 0x00136E9A File Offset: 0x0013549A
		public static RoutedUICommand ScrollPageLeft
		{
			get
			{
				return ComponentCommands._EnsureCommand(ComponentCommands.CommandId.ScrollPageLeft);
			}
		}

		// Token: 0x17000A6A RID: 2666
		// (get) Token: 0x060033BC RID: 13244 RVA: 0x00136EA2 File Offset: 0x001354A2
		public static RoutedUICommand ScrollPageRight
		{
			get
			{
				return ComponentCommands._EnsureCommand(ComponentCommands.CommandId.ScrollPageRight);
			}
		}

		// Token: 0x17000A6B RID: 2667
		// (get) Token: 0x060033BD RID: 13245 RVA: 0x00136EAA File Offset: 0x001354AA
		public static RoutedUICommand ScrollByLine
		{
			get
			{
				return ComponentCommands._EnsureCommand(ComponentCommands.CommandId.ScrollByLine);
			}
		}

		// Token: 0x17000A6C RID: 2668
		// (get) Token: 0x060033BE RID: 13246 RVA: 0x00136EB2 File Offset: 0x001354B2
		public static RoutedUICommand MoveLeft
		{
			get
			{
				return ComponentCommands._EnsureCommand(ComponentCommands.CommandId.MoveLeft);
			}
		}

		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x060033BF RID: 13247 RVA: 0x00136EBA File Offset: 0x001354BA
		public static RoutedUICommand MoveRight
		{
			get
			{
				return ComponentCommands._EnsureCommand(ComponentCommands.CommandId.MoveRight);
			}
		}

		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x060033C0 RID: 13248 RVA: 0x00136EC2 File Offset: 0x001354C2
		public static RoutedUICommand MoveUp
		{
			get
			{
				return ComponentCommands._EnsureCommand(ComponentCommands.CommandId.MoveUp);
			}
		}

		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x060033C1 RID: 13249 RVA: 0x00136ECA File Offset: 0x001354CA
		public static RoutedUICommand MoveDown
		{
			get
			{
				return ComponentCommands._EnsureCommand(ComponentCommands.CommandId.MoveDown);
			}
		}

		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x060033C2 RID: 13250 RVA: 0x00136ED3 File Offset: 0x001354D3
		public static RoutedUICommand MoveToHome
		{
			get
			{
				return ComponentCommands._EnsureCommand(ComponentCommands.CommandId.MoveToHome);
			}
		}

		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x060033C3 RID: 13251 RVA: 0x00136EDC File Offset: 0x001354DC
		public static RoutedUICommand MoveToEnd
		{
			get
			{
				return ComponentCommands._EnsureCommand(ComponentCommands.CommandId.MoveToEnd);
			}
		}

		// Token: 0x17000A72 RID: 2674
		// (get) Token: 0x060033C4 RID: 13252 RVA: 0x00136EE5 File Offset: 0x001354E5
		public static RoutedUICommand MoveToPageUp
		{
			get
			{
				return ComponentCommands._EnsureCommand(ComponentCommands.CommandId.MoveToPageUp);
			}
		}

		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x060033C5 RID: 13253 RVA: 0x00136EEE File Offset: 0x001354EE
		public static RoutedUICommand MoveToPageDown
		{
			get
			{
				return ComponentCommands._EnsureCommand(ComponentCommands.CommandId.MoveToPageDown);
			}
		}

		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x060033C6 RID: 13254 RVA: 0x00136EF7 File Offset: 0x001354F7
		public static RoutedUICommand ExtendSelectionUp
		{
			get
			{
				return ComponentCommands._EnsureCommand(ComponentCommands.CommandId.ExtendSelectionUp);
			}
		}

		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x060033C7 RID: 13255 RVA: 0x00136F00 File Offset: 0x00135500
		public static RoutedUICommand ExtendSelectionDown
		{
			get
			{
				return ComponentCommands._EnsureCommand(ComponentCommands.CommandId.ExtendSelectionDown);
			}
		}

		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x060033C8 RID: 13256 RVA: 0x00136F09 File Offset: 0x00135509
		public static RoutedUICommand ExtendSelectionLeft
		{
			get
			{
				return ComponentCommands._EnsureCommand(ComponentCommands.CommandId.ExtendSelectionLeft);
			}
		}

		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x060033C9 RID: 13257 RVA: 0x00136F12 File Offset: 0x00135512
		public static RoutedUICommand ExtendSelectionRight
		{
			get
			{
				return ComponentCommands._EnsureCommand(ComponentCommands.CommandId.ExtendSelectionRight);
			}
		}

		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x060033CA RID: 13258 RVA: 0x00136F1B File Offset: 0x0013551B
		public static RoutedUICommand SelectToHome
		{
			get
			{
				return ComponentCommands._EnsureCommand(ComponentCommands.CommandId.SelectToHome);
			}
		}

		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x060033CB RID: 13259 RVA: 0x00136F24 File Offset: 0x00135524
		public static RoutedUICommand SelectToEnd
		{
			get
			{
				return ComponentCommands._EnsureCommand(ComponentCommands.CommandId.SelectToEnd);
			}
		}

		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x060033CC RID: 13260 RVA: 0x00136F2D File Offset: 0x0013552D
		public static RoutedUICommand SelectToPageUp
		{
			get
			{
				return ComponentCommands._EnsureCommand(ComponentCommands.CommandId.SelectToPageUp);
			}
		}

		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x060033CD RID: 13261 RVA: 0x00136F36 File Offset: 0x00135536
		public static RoutedUICommand SelectToPageDown
		{
			get
			{
				return ComponentCommands._EnsureCommand(ComponentCommands.CommandId.SelectToPageDown);
			}
		}

		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x060033CE RID: 13262 RVA: 0x00136F3F File Offset: 0x0013553F
		public static RoutedUICommand MoveFocusUp
		{
			get
			{
				return ComponentCommands._EnsureCommand(ComponentCommands.CommandId.MoveFocusUp);
			}
		}

		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x060033CF RID: 13263 RVA: 0x00136F48 File Offset: 0x00135548
		public static RoutedUICommand MoveFocusDown
		{
			get
			{
				return ComponentCommands._EnsureCommand(ComponentCommands.CommandId.MoveFocusDown);
			}
		}

		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x060033D0 RID: 13264 RVA: 0x00136F51 File Offset: 0x00135551
		public static RoutedUICommand MoveFocusForward
		{
			get
			{
				return ComponentCommands._EnsureCommand(ComponentCommands.CommandId.MoveFocusForward);
			}
		}

		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x060033D1 RID: 13265 RVA: 0x00136F5A File Offset: 0x0013555A
		public static RoutedUICommand MoveFocusBack
		{
			get
			{
				return ComponentCommands._EnsureCommand(ComponentCommands.CommandId.MoveFocusBack);
			}
		}

		// Token: 0x17000A80 RID: 2688
		// (get) Token: 0x060033D2 RID: 13266 RVA: 0x00136F63 File Offset: 0x00135563
		public static RoutedUICommand MoveFocusPageUp
		{
			get
			{
				return ComponentCommands._EnsureCommand(ComponentCommands.CommandId.MoveFocusPageUp);
			}
		}

		// Token: 0x17000A81 RID: 2689
		// (get) Token: 0x060033D3 RID: 13267 RVA: 0x00136F6C File Offset: 0x0013556C
		public static RoutedUICommand MoveFocusPageDown
		{
			get
			{
				return ComponentCommands._EnsureCommand(ComponentCommands.CommandId.MoveFocusPageDown);
			}
		}

		// Token: 0x060033D4 RID: 13268 RVA: 0x00136F78 File Offset: 0x00135578
		private static string GetPropertyName(ComponentCommands.CommandId commandId)
		{
			string result = string.Empty;
			switch (commandId)
			{
			case ComponentCommands.CommandId.ScrollPageUp:
				result = "ScrollPageUp";
				break;
			case ComponentCommands.CommandId.ScrollPageDown:
				result = "ScrollPageDown";
				break;
			case ComponentCommands.CommandId.ScrollPageLeft:
				result = "ScrollPageLeft";
				break;
			case ComponentCommands.CommandId.ScrollPageRight:
				result = "ScrollPageRight";
				break;
			case ComponentCommands.CommandId.ScrollByLine:
				result = "ScrollByLine";
				break;
			case ComponentCommands.CommandId.MoveLeft:
				result = "MoveLeft";
				break;
			case ComponentCommands.CommandId.MoveRight:
				result = "MoveRight";
				break;
			case ComponentCommands.CommandId.MoveUp:
				result = "MoveUp";
				break;
			case ComponentCommands.CommandId.MoveDown:
				result = "MoveDown";
				break;
			case ComponentCommands.CommandId.MoveToHome:
				result = "MoveToHome";
				break;
			case ComponentCommands.CommandId.MoveToEnd:
				result = "MoveToEnd";
				break;
			case ComponentCommands.CommandId.MoveToPageUp:
				result = "MoveToPageUp";
				break;
			case ComponentCommands.CommandId.MoveToPageDown:
				result = "MoveToPageDown";
				break;
			case ComponentCommands.CommandId.SelectToHome:
				result = "SelectToHome";
				break;
			case ComponentCommands.CommandId.SelectToEnd:
				result = "SelectToEnd";
				break;
			case ComponentCommands.CommandId.SelectToPageUp:
				result = "SelectToPageUp";
				break;
			case ComponentCommands.CommandId.SelectToPageDown:
				result = "SelectToPageDown";
				break;
			case ComponentCommands.CommandId.MoveFocusUp:
				result = "MoveFocusUp";
				break;
			case ComponentCommands.CommandId.MoveFocusDown:
				result = "MoveFocusDown";
				break;
			case ComponentCommands.CommandId.MoveFocusForward:
				result = "MoveFocusForward";
				break;
			case ComponentCommands.CommandId.MoveFocusBack:
				result = "MoveFocusBack";
				break;
			case ComponentCommands.CommandId.MoveFocusPageUp:
				result = "MoveFocusPageUp";
				break;
			case ComponentCommands.CommandId.MoveFocusPageDown:
				result = "MoveFocusPageDown";
				break;
			case ComponentCommands.CommandId.ExtendSelectionLeft:
				result = "ExtendSelectionLeft";
				break;
			case ComponentCommands.CommandId.ExtendSelectionRight:
				result = "ExtendSelectionRight";
				break;
			case ComponentCommands.CommandId.ExtendSelectionUp:
				result = "ExtendSelectionUp";
				break;
			case ComponentCommands.CommandId.ExtendSelectionDown:
				result = "ExtendSelectionDown";
				break;
			}
			return result;
		}

		// Token: 0x060033D5 RID: 13269 RVA: 0x001370FC File Offset: 0x001356FC
		internal static string GetUIText(byte commandId)
		{
			string result = string.Empty;
			switch (commandId)
			{
			case 1:
				result = SR.Get("ScrollPageUpText");
				break;
			case 2:
				result = SR.Get("ScrollPageDownText");
				break;
			case 3:
				result = SR.Get("ScrollPageLeftText");
				break;
			case 4:
				result = SR.Get("ScrollPageRightText");
				break;
			case 5:
				result = SR.Get("ScrollByLineText");
				break;
			case 6:
				result = SR.Get("MoveLeftText");
				break;
			case 7:
				result = SR.Get("MoveRightText");
				break;
			case 8:
				result = SR.Get("MoveUpText");
				break;
			case 9:
				result = SR.Get("MoveDownText");
				break;
			case 10:
				result = SR.Get("MoveToHomeText");
				break;
			case 11:
				result = SR.Get("MoveToEndText");
				break;
			case 12:
				result = SR.Get("MoveToPageUpText");
				break;
			case 13:
				result = SR.Get("MoveToPageDownText");
				break;
			case 14:
				result = SR.Get("SelectToHomeText");
				break;
			case 15:
				result = SR.Get("SelectToEndText");
				break;
			case 16:
				result = SR.Get("SelectToPageUpText");
				break;
			case 17:
				result = SR.Get("SelectToPageDownText");
				break;
			case 18:
				result = SR.Get("MoveFocusUpText");
				break;
			case 19:
				result = SR.Get("MoveFocusDownText");
				break;
			case 20:
				result = SR.Get("MoveFocusForwardText");
				break;
			case 21:
				result = SR.Get("MoveFocusBackText");
				break;
			case 22:
				result = SR.Get("MoveFocusPageUpText");
				break;
			case 23:
				result = SR.Get("MoveFocusPageDownText");
				break;
			case 24:
				result = SR.Get("ExtendSelectionLeftText");
				break;
			case 25:
				result = SR.Get("ExtendSelectionRightText");
				break;
			case 26:
				result = SR.Get("ExtendSelectionUpText");
				break;
			case 27:
				result = SR.Get("ExtendSelectionDownText");
				break;
			}
			return result;
		}

		// Token: 0x060033D6 RID: 13270 RVA: 0x0013731C File Offset: 0x0013591C
		internal static InputGestureCollection LoadDefaultGestureFromResource(byte commandId)
		{
			InputGestureCollection inputGestureCollection = new InputGestureCollection();
			switch (commandId)
			{
			case 1:
				KeyGesture.AddGesturesFromResourceStrings("PageUp", SR.Get("ScrollPageUpKeyDisplayString"), inputGestureCollection);
				break;
			case 2:
				KeyGesture.AddGesturesFromResourceStrings("PageDown", SR.Get("ScrollPageDownKeyDisplayString"), inputGestureCollection);
				break;
			case 3:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("ScrollPageLeftKey"), SR.Get("ScrollPageLeftKeyDisplayString"), inputGestureCollection);
				break;
			case 4:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("ScrollPageRightKey"), SR.Get("ScrollPageRightKeyDisplayString"), inputGestureCollection);
				break;
			case 5:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("ScrollByLineKey"), SR.Get("ScrollByLineKeyDisplayString"), inputGestureCollection);
				break;
			case 6:
				KeyGesture.AddGesturesFromResourceStrings("Left", SR.Get("MoveLeftKeyDisplayString"), inputGestureCollection);
				break;
			case 7:
				KeyGesture.AddGesturesFromResourceStrings("Right", SR.Get("MoveRightKeyDisplayString"), inputGestureCollection);
				break;
			case 8:
				KeyGesture.AddGesturesFromResourceStrings("Up", SR.Get("MoveUpKeyDisplayString"), inputGestureCollection);
				break;
			case 9:
				KeyGesture.AddGesturesFromResourceStrings("Down", SR.Get("MoveDownKeyDisplayString"), inputGestureCollection);
				break;
			case 10:
				KeyGesture.AddGesturesFromResourceStrings("Home", SR.Get("MoveToHomeKeyDisplayString"), inputGestureCollection);
				break;
			case 11:
				KeyGesture.AddGesturesFromResourceStrings("End", SR.Get("MoveToEndKeyDisplayString"), inputGestureCollection);
				break;
			case 12:
				KeyGesture.AddGesturesFromResourceStrings("PageUp", SR.Get("MoveToPageUpKeyDisplayString"), inputGestureCollection);
				break;
			case 13:
				KeyGesture.AddGesturesFromResourceStrings("PageDown", SR.Get("MoveToPageDownKeyDisplayString"), inputGestureCollection);
				break;
			case 14:
				KeyGesture.AddGesturesFromResourceStrings("Shift+Home", SR.Get("SelectToHomeKeyDisplayString"), inputGestureCollection);
				break;
			case 15:
				KeyGesture.AddGesturesFromResourceStrings("Shift+End", SR.Get("SelectToEndKeyDisplayString"), inputGestureCollection);
				break;
			case 16:
				KeyGesture.AddGesturesFromResourceStrings("Shift+PageUp", SR.Get("SelectToPageUpKeyDisplayString"), inputGestureCollection);
				break;
			case 17:
				KeyGesture.AddGesturesFromResourceStrings("Shift+PageDown", SR.Get("SelectToPageDownKeyDisplayString"), inputGestureCollection);
				break;
			case 18:
				KeyGesture.AddGesturesFromResourceStrings("Ctrl+Up", SR.Get("MoveFocusUpKeyDisplayString"), inputGestureCollection);
				break;
			case 19:
				KeyGesture.AddGesturesFromResourceStrings("Ctrl+Down", SR.Get("MoveFocusDownKeyDisplayString"), inputGestureCollection);
				break;
			case 20:
				KeyGesture.AddGesturesFromResourceStrings("Ctrl+Right", SR.Get("MoveFocusForwardKeyDisplayString"), inputGestureCollection);
				break;
			case 21:
				KeyGesture.AddGesturesFromResourceStrings("Ctrl+Left", SR.Get("MoveFocusBackKeyDisplayString"), inputGestureCollection);
				break;
			case 22:
				KeyGesture.AddGesturesFromResourceStrings("Ctrl+PageUp", SR.Get("MoveFocusPageUpKeyDisplayString"), inputGestureCollection);
				break;
			case 23:
				KeyGesture.AddGesturesFromResourceStrings("Ctrl+PageDown", SR.Get("MoveFocusPageDownKeyDisplayString"), inputGestureCollection);
				break;
			case 24:
				KeyGesture.AddGesturesFromResourceStrings("Shift+Left", SR.Get("ExtendSelectionLeftKeyDisplayString"), inputGestureCollection);
				break;
			case 25:
				KeyGesture.AddGesturesFromResourceStrings("Shift+Right", SR.Get("ExtendSelectionRightKeyDisplayString"), inputGestureCollection);
				break;
			case 26:
				KeyGesture.AddGesturesFromResourceStrings("Shift+Up", SR.Get("ExtendSelectionUpKeyDisplayString"), inputGestureCollection);
				break;
			case 27:
				KeyGesture.AddGesturesFromResourceStrings("Shift+Down", SR.Get("ExtendSelectionDownKeyDisplayString"), inputGestureCollection);
				break;
			}
			return inputGestureCollection;
		}

		// Token: 0x060033D7 RID: 13271 RVA: 0x00137664 File Offset: 0x00135C64
		private static RoutedUICommand _EnsureCommand(ComponentCommands.CommandId idCommand)
		{
			if (idCommand >= (ComponentCommands.CommandId)0 && idCommand < ComponentCommands.CommandId.Last)
			{
				object syncRoot = ComponentCommands._internalCommands.SyncRoot;
				lock (syncRoot)
				{
					if (ComponentCommands._internalCommands[(int)idCommand] == null)
					{
						RoutedUICommand routedUICommand = new RoutedUICommand(ComponentCommands.GetPropertyName(idCommand), typeof(ComponentCommands), (byte)idCommand);
						routedUICommand.AreInputGesturesDelayLoaded = true;
						ComponentCommands._internalCommands[(int)idCommand] = routedUICommand;
					}
				}
				return ComponentCommands._internalCommands[(int)idCommand];
			}
			return null;
		}

		// Token: 0x04002178 RID: 8568
		private static RoutedUICommand[] _internalCommands = new RoutedUICommand[28];

		// Token: 0x04002179 RID: 8569
		private const string ExtendSelectionDownKey = "Shift+Down";

		// Token: 0x0400217A RID: 8570
		private const string ExtendSelectionLeftKey = "Shift+Left";

		// Token: 0x0400217B RID: 8571
		private const string ExtendSelectionRightKey = "Shift+Right";

		// Token: 0x0400217C RID: 8572
		private const string ExtendSelectionUpKey = "Shift+Up";

		// Token: 0x0400217D RID: 8573
		private const string MoveDownKey = "Down";

		// Token: 0x0400217E RID: 8574
		private const string MoveFocusBackKey = "Ctrl+Left";

		// Token: 0x0400217F RID: 8575
		private const string MoveFocusDownKey = "Ctrl+Down";

		// Token: 0x04002180 RID: 8576
		private const string MoveFocusForwardKey = "Ctrl+Right";

		// Token: 0x04002181 RID: 8577
		private const string MoveFocusPageDownKey = "Ctrl+PageDown";

		// Token: 0x04002182 RID: 8578
		private const string MoveFocusPageUpKey = "Ctrl+PageUp";

		// Token: 0x04002183 RID: 8579
		private const string MoveFocusUpKey = "Ctrl+Up";

		// Token: 0x04002184 RID: 8580
		private const string MoveLeftKey = "Left";

		// Token: 0x04002185 RID: 8581
		private const string MoveRightKey = "Right";

		// Token: 0x04002186 RID: 8582
		private const string MoveToEndKey = "End";

		// Token: 0x04002187 RID: 8583
		private const string MoveToHomeKey = "Home";

		// Token: 0x04002188 RID: 8584
		private const string MoveToPageDownKey = "PageDown";

		// Token: 0x04002189 RID: 8585
		private const string MoveToPageUpKey = "PageUp";

		// Token: 0x0400218A RID: 8586
		private const string MoveUpKey = "Up";

		// Token: 0x0400218B RID: 8587
		private const string ScrollPageDownKey = "PageDown";

		// Token: 0x0400218C RID: 8588
		private const string ScrollPageUpKey = "PageUp";

		// Token: 0x0400218D RID: 8589
		private const string SelectToEndKey = "Shift+End";

		// Token: 0x0400218E RID: 8590
		private const string SelectToHomeKey = "Shift+Home";

		// Token: 0x0400218F RID: 8591
		private const string SelectToPageDownKey = "Shift+PageDown";

		// Token: 0x04002190 RID: 8592
		private const string SelectToPageUpKey = "Shift+PageUp";

		// Token: 0x020004EE RID: 1262
		private enum CommandId : byte
		{
			// Token: 0x04002192 RID: 8594
			ScrollPageUp = 1,
			// Token: 0x04002193 RID: 8595
			ScrollPageDown,
			// Token: 0x04002194 RID: 8596
			ScrollPageLeft,
			// Token: 0x04002195 RID: 8597
			ScrollPageRight,
			// Token: 0x04002196 RID: 8598
			ScrollByLine,
			// Token: 0x04002197 RID: 8599
			MoveLeft,
			// Token: 0x04002198 RID: 8600
			MoveRight,
			// Token: 0x04002199 RID: 8601
			MoveUp,
			// Token: 0x0400219A RID: 8602
			MoveDown,
			// Token: 0x0400219B RID: 8603
			MoveToHome,
			// Token: 0x0400219C RID: 8604
			MoveToEnd,
			// Token: 0x0400219D RID: 8605
			MoveToPageUp,
			// Token: 0x0400219E RID: 8606
			MoveToPageDown,
			// Token: 0x0400219F RID: 8607
			SelectToHome,
			// Token: 0x040021A0 RID: 8608
			SelectToEnd,
			// Token: 0x040021A1 RID: 8609
			SelectToPageUp,
			// Token: 0x040021A2 RID: 8610
			SelectToPageDown,
			// Token: 0x040021A3 RID: 8611
			MoveFocusUp,
			// Token: 0x040021A4 RID: 8612
			MoveFocusDown,
			// Token: 0x040021A5 RID: 8613
			MoveFocusForward,
			// Token: 0x040021A6 RID: 8614
			MoveFocusBack,
			// Token: 0x040021A7 RID: 8615
			MoveFocusPageUp,
			// Token: 0x040021A8 RID: 8616
			MoveFocusPageDown,
			// Token: 0x040021A9 RID: 8617
			ExtendSelectionLeft,
			// Token: 0x040021AA RID: 8618
			ExtendSelectionRight,
			// Token: 0x040021AB RID: 8619
			ExtendSelectionUp,
			// Token: 0x040021AC RID: 8620
			ExtendSelectionDown,
			// Token: 0x040021AD RID: 8621
			Last
		}
	}
}
