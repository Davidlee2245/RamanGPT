using System;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x020004E9 RID: 1257
	public static class NavigationCommands
	{
		// Token: 0x17000A38 RID: 2616
		// (get) Token: 0x0600336A RID: 13162 RVA: 0x00135E6B File Offset: 0x0013446B
		public static RoutedUICommand BrowseBack
		{
			get
			{
				return NavigationCommands._EnsureCommand(NavigationCommands.CommandId.BrowseBack);
			}
		}

		// Token: 0x17000A39 RID: 2617
		// (get) Token: 0x0600336B RID: 13163 RVA: 0x00135E73 File Offset: 0x00134473
		public static RoutedUICommand BrowseForward
		{
			get
			{
				return NavigationCommands._EnsureCommand(NavigationCommands.CommandId.BrowseForward);
			}
		}

		// Token: 0x17000A3A RID: 2618
		// (get) Token: 0x0600336C RID: 13164 RVA: 0x00135E7B File Offset: 0x0013447B
		public static RoutedUICommand BrowseHome
		{
			get
			{
				return NavigationCommands._EnsureCommand(NavigationCommands.CommandId.BrowseHome);
			}
		}

		// Token: 0x17000A3B RID: 2619
		// (get) Token: 0x0600336D RID: 13165 RVA: 0x00135E83 File Offset: 0x00134483
		public static RoutedUICommand BrowseStop
		{
			get
			{
				return NavigationCommands._EnsureCommand(NavigationCommands.CommandId.BrowseStop);
			}
		}

		// Token: 0x17000A3C RID: 2620
		// (get) Token: 0x0600336E RID: 13166 RVA: 0x00135E8B File Offset: 0x0013448B
		public static RoutedUICommand Refresh
		{
			get
			{
				return NavigationCommands._EnsureCommand(NavigationCommands.CommandId.Refresh);
			}
		}

		// Token: 0x17000A3D RID: 2621
		// (get) Token: 0x0600336F RID: 13167 RVA: 0x00135E93 File Offset: 0x00134493
		public static RoutedUICommand Favorites
		{
			get
			{
				return NavigationCommands._EnsureCommand(NavigationCommands.CommandId.Favorites);
			}
		}

		// Token: 0x17000A3E RID: 2622
		// (get) Token: 0x06003370 RID: 13168 RVA: 0x00135E9B File Offset: 0x0013449B
		public static RoutedUICommand Search
		{
			get
			{
				return NavigationCommands._EnsureCommand(NavigationCommands.CommandId.Search);
			}
		}

		// Token: 0x17000A3F RID: 2623
		// (get) Token: 0x06003371 RID: 13169 RVA: 0x00135EA3 File Offset: 0x001344A3
		public static RoutedUICommand IncreaseZoom
		{
			get
			{
				return NavigationCommands._EnsureCommand(NavigationCommands.CommandId.IncreaseZoom);
			}
		}

		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x06003372 RID: 13170 RVA: 0x00135EAB File Offset: 0x001344AB
		public static RoutedUICommand DecreaseZoom
		{
			get
			{
				return NavigationCommands._EnsureCommand(NavigationCommands.CommandId.DecreaseZoom);
			}
		}

		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x06003373 RID: 13171 RVA: 0x00135EB4 File Offset: 0x001344B4
		public static RoutedUICommand Zoom
		{
			get
			{
				return NavigationCommands._EnsureCommand(NavigationCommands.CommandId.Zoom);
			}
		}

		// Token: 0x17000A42 RID: 2626
		// (get) Token: 0x06003374 RID: 13172 RVA: 0x00135EBD File Offset: 0x001344BD
		public static RoutedUICommand NextPage
		{
			get
			{
				return NavigationCommands._EnsureCommand(NavigationCommands.CommandId.NextPage);
			}
		}

		// Token: 0x17000A43 RID: 2627
		// (get) Token: 0x06003375 RID: 13173 RVA: 0x00135EC6 File Offset: 0x001344C6
		public static RoutedUICommand PreviousPage
		{
			get
			{
				return NavigationCommands._EnsureCommand(NavigationCommands.CommandId.PreviousPage);
			}
		}

		// Token: 0x17000A44 RID: 2628
		// (get) Token: 0x06003376 RID: 13174 RVA: 0x00135ECF File Offset: 0x001344CF
		public static RoutedUICommand FirstPage
		{
			get
			{
				return NavigationCommands._EnsureCommand(NavigationCommands.CommandId.FirstPage);
			}
		}

		// Token: 0x17000A45 RID: 2629
		// (get) Token: 0x06003377 RID: 13175 RVA: 0x00135ED8 File Offset: 0x001344D8
		public static RoutedUICommand LastPage
		{
			get
			{
				return NavigationCommands._EnsureCommand(NavigationCommands.CommandId.LastPage);
			}
		}

		// Token: 0x17000A46 RID: 2630
		// (get) Token: 0x06003378 RID: 13176 RVA: 0x00135EE1 File Offset: 0x001344E1
		public static RoutedUICommand GoToPage
		{
			get
			{
				return NavigationCommands._EnsureCommand(NavigationCommands.CommandId.GoToPage);
			}
		}

		// Token: 0x17000A47 RID: 2631
		// (get) Token: 0x06003379 RID: 13177 RVA: 0x00135EEA File Offset: 0x001344EA
		public static RoutedUICommand NavigateJournal
		{
			get
			{
				return NavigationCommands._EnsureCommand(NavigationCommands.CommandId.NavigateJournal);
			}
		}

		// Token: 0x0600337A RID: 13178 RVA: 0x00135EF4 File Offset: 0x001344F4
		private static string GetPropertyName(NavigationCommands.CommandId commandId)
		{
			string result = string.Empty;
			switch (commandId)
			{
			case NavigationCommands.CommandId.BrowseBack:
				result = "BrowseBack";
				break;
			case NavigationCommands.CommandId.BrowseForward:
				result = "BrowseForward";
				break;
			case NavigationCommands.CommandId.BrowseHome:
				result = "BrowseHome";
				break;
			case NavigationCommands.CommandId.BrowseStop:
				result = "BrowseStop";
				break;
			case NavigationCommands.CommandId.Refresh:
				result = "Refresh";
				break;
			case NavigationCommands.CommandId.Favorites:
				result = "Favorites";
				break;
			case NavigationCommands.CommandId.Search:
				result = "Search";
				break;
			case NavigationCommands.CommandId.IncreaseZoom:
				result = "IncreaseZoom";
				break;
			case NavigationCommands.CommandId.DecreaseZoom:
				result = "DecreaseZoom";
				break;
			case NavigationCommands.CommandId.Zoom:
				result = "Zoom";
				break;
			case NavigationCommands.CommandId.NextPage:
				result = "NextPage";
				break;
			case NavigationCommands.CommandId.PreviousPage:
				result = "PreviousPage";
				break;
			case NavigationCommands.CommandId.FirstPage:
				result = "FirstPage";
				break;
			case NavigationCommands.CommandId.LastPage:
				result = "LastPage";
				break;
			case NavigationCommands.CommandId.GoToPage:
				result = "GoToPage";
				break;
			case NavigationCommands.CommandId.NavigateJournal:
				result = "NavigateJournal";
				break;
			}
			return result;
		}

		// Token: 0x0600337B RID: 13179 RVA: 0x00135FD0 File Offset: 0x001345D0
		internal static string GetUIText(byte commandId)
		{
			string result = string.Empty;
			switch (commandId)
			{
			case 1:
				result = SR.Get("BrowseBackText");
				break;
			case 2:
				result = SR.Get("BrowseForwardText");
				break;
			case 3:
				result = SR.Get("BrowseHomeText");
				break;
			case 4:
				result = SR.Get("BrowseStopText");
				break;
			case 5:
				result = SR.Get("RefreshText");
				break;
			case 6:
				result = SR.Get("FavoritesText");
				break;
			case 7:
				result = SR.Get("SearchText");
				break;
			case 8:
				result = SR.Get("IncreaseZoomText");
				break;
			case 9:
				result = SR.Get("DecreaseZoomText");
				break;
			case 10:
				result = SR.Get("ZoomText");
				break;
			case 11:
				result = SR.Get("NextPageText");
				break;
			case 12:
				result = SR.Get("PreviousPageText");
				break;
			case 13:
				result = SR.Get("FirstPageText");
				break;
			case 14:
				result = SR.Get("LastPageText");
				break;
			case 15:
				result = SR.Get("GoToPageText");
				break;
			case 16:
				result = SR.Get("NavigateJournalText");
				break;
			}
			return result;
		}

		// Token: 0x0600337C RID: 13180 RVA: 0x00136114 File Offset: 0x00134714
		internal static InputGestureCollection LoadDefaultGestureFromResource(byte commandId)
		{
			InputGestureCollection inputGestureCollection = new InputGestureCollection();
			switch (commandId)
			{
			case 1:
				KeyGesture.AddGesturesFromResourceStrings("Alt+Left;Backspace", SR.Get("BrowseBackKeyDisplayString"), inputGestureCollection);
				break;
			case 2:
				KeyGesture.AddGesturesFromResourceStrings("Alt+Right;Shift+Backspace", SR.Get("BrowseForwardKeyDisplayString"), inputGestureCollection);
				break;
			case 3:
				KeyGesture.AddGesturesFromResourceStrings("Alt+Home;BrowserHome", SR.Get("BrowseHomeKeyDisplayString"), inputGestureCollection);
				break;
			case 4:
				KeyGesture.AddGesturesFromResourceStrings("Alt+Esc;BrowserStop", SR.Get("BrowseStopKeyDisplayString"), inputGestureCollection);
				break;
			case 5:
				KeyGesture.AddGesturesFromResourceStrings("F5", SR.Get("RefreshKeyDisplayString"), inputGestureCollection);
				break;
			case 6:
				KeyGesture.AddGesturesFromResourceStrings("Ctrl+I", SR.Get("FavoritesKeyDisplayString"), inputGestureCollection);
				break;
			case 7:
				KeyGesture.AddGesturesFromResourceStrings("F3", SR.Get("SearchKeyDisplayString"), inputGestureCollection);
				break;
			case 8:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("IncreaseZoomKey"), SR.Get("IncreaseZoomKeyDisplayString"), inputGestureCollection);
				break;
			case 9:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("DecreaseZoomKey"), SR.Get("DecreaseZoomKeyDisplayString"), inputGestureCollection);
				break;
			case 10:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("ZoomKey"), SR.Get("ZoomKeyDisplayString"), inputGestureCollection);
				break;
			case 11:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("NextPageKey"), SR.Get("NextPageKeyDisplayString"), inputGestureCollection);
				break;
			case 12:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("PreviousPageKey"), SR.Get("PreviousPageKeyDisplayString"), inputGestureCollection);
				break;
			case 13:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("FirstPageKey"), SR.Get("FirstPageKeyDisplayString"), inputGestureCollection);
				break;
			case 14:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("LastPageKey"), SR.Get("LastPageKeyDisplayString"), inputGestureCollection);
				break;
			case 15:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("GoToPageKey"), SR.Get("GoToPageKeyDisplayString"), inputGestureCollection);
				break;
			case 16:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("NavigateJournalKey"), SR.Get("NavigateJournalKeyDisplayString"), inputGestureCollection);
				break;
			}
			return inputGestureCollection;
		}

		// Token: 0x0600337D RID: 13181 RVA: 0x00136334 File Offset: 0x00134934
		private static RoutedUICommand _EnsureCommand(NavigationCommands.CommandId idCommand)
		{
			if (idCommand >= (NavigationCommands.CommandId)0 && idCommand < NavigationCommands.CommandId.Last)
			{
				object syncRoot = NavigationCommands._internalCommands.SyncRoot;
				lock (syncRoot)
				{
					if (NavigationCommands._internalCommands[(int)idCommand] == null)
					{
						RoutedUICommand routedUICommand = CommandLibraryHelper.CreateUICommand(NavigationCommands.GetPropertyName(idCommand), typeof(NavigationCommands), (byte)idCommand);
						NavigationCommands._internalCommands[(int)idCommand] = routedUICommand;
					}
				}
				return NavigationCommands._internalCommands[(int)idCommand];
			}
			return null;
		}

		// Token: 0x04002168 RID: 8552
		private static RoutedUICommand[] _internalCommands = new RoutedUICommand[17];

		// Token: 0x04002169 RID: 8553
		private const string BrowseBackKey = "Alt+Left;Backspace";

		// Token: 0x0400216A RID: 8554
		private const string BrowseForwardKey = "Alt+Right;Shift+Backspace";

		// Token: 0x0400216B RID: 8555
		private const string BrowseHomeKey = "Alt+Home;BrowserHome";

		// Token: 0x0400216C RID: 8556
		private const string BrowseStopKey = "Alt+Esc;BrowserStop";

		// Token: 0x0400216D RID: 8557
		private const string FavoritesKey = "Ctrl+I";

		// Token: 0x0400216E RID: 8558
		private const string RefreshKey = "F5";

		// Token: 0x0400216F RID: 8559
		private const string SearchKey = "F3";

		// Token: 0x020004FC RID: 1276
		private enum CommandId : byte
		{
			// Token: 0x040021DF RID: 8671
			BrowseBack = 1,
			// Token: 0x040021E0 RID: 8672
			BrowseForward,
			// Token: 0x040021E1 RID: 8673
			BrowseHome,
			// Token: 0x040021E2 RID: 8674
			BrowseStop,
			// Token: 0x040021E3 RID: 8675
			Refresh,
			// Token: 0x040021E4 RID: 8676
			Favorites,
			// Token: 0x040021E5 RID: 8677
			Search,
			// Token: 0x040021E6 RID: 8678
			IncreaseZoom,
			// Token: 0x040021E7 RID: 8679
			DecreaseZoom,
			// Token: 0x040021E8 RID: 8680
			Zoom,
			// Token: 0x040021E9 RID: 8681
			NextPage,
			// Token: 0x040021EA RID: 8682
			PreviousPage,
			// Token: 0x040021EB RID: 8683
			FirstPage,
			// Token: 0x040021EC RID: 8684
			LastPage,
			// Token: 0x040021ED RID: 8685
			GoToPage,
			// Token: 0x040021EE RID: 8686
			NavigateJournal,
			// Token: 0x040021EF RID: 8687
			Last
		}
	}
}
