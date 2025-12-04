using System;
using System.ComponentModel.Composition;
using dnSpy.Bookmarks.TextEditor;
using dnSpy.Bookmarks.ToolWindows.Bookmarks;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.ToolWindows.App;
using dnSpy.Properties;

namespace dnSpy.Bookmarks.Commands
{
	// Token: 0x02000744 RID: 1860
	internal static class AppMenuCommands
	{
		// Token: 0x02000C45 RID: 3141
		[ExportMenuItem(OwnerGuid = "235BDFD8-A065-4E89-B041-C40A90526AF9", Header = "res:BookmarksCommand", Icon = "img:dnSpy.Images,BookmarkMainMenuItem", Guid = "69DBE925-ED20-43D5-B1EF-EBAB0BAE9E9A", Group = "1000,599D070A-521E-4A1B-80DB-62C9B0AB48FA", Order = 40.0)]
		private sealed class BookmarksSubMenuCommand : MenuItemBase
		{
			// Token: 0x06004BFC RID: 19452 RVA: 0x001133B0 File Offset: 0x001115B0
			public override void Execute(IMenuItemContext context)
			{
			}
		}

		// Token: 0x02000C46 RID: 3142
		[ExportMenuItem(OwnerGuid = "69DBE925-ED20-43D5-B1EF-EBAB0BAE9E9A", Header = "res:BookmarksWindowCommand", Icon = "img:dnSpy.Images,BookmarkMainMenuItem", InputGestureText = "res:ShortCutKeyCtrlK_CtrlW", Group = "0,73401CB5-1573-4868-96C9-6141EF39F44F", Order = 0.0)]
		private sealed class BookmarksWindowCommand : MenuItemBase
		{
			// Token: 0x06004BFE RID: 19454 RVA: 0x001133BA File Offset: 0x001115BA
			[ImportingConstructor]
			public BookmarksWindowCommand(IDsToolWindowService toolWindowService)
			{
				this.toolWindowService = toolWindowService;
			}

			// Token: 0x06004BFF RID: 19455 RVA: 0x001133CC File Offset: 0x001115CC
			public override void Execute(IMenuItemContext context)
			{
				this.toolWindowService.Show(BookmarksToolWindowContent.THE_GUID, null);
			}

			// Token: 0x040023B8 RID: 9144
			private readonly IDsToolWindowService toolWindowService;
		}

		// Token: 0x02000C47 RID: 3143
		[ExportMenuItem(OwnerGuid = "69DBE925-ED20-43D5-B1EF-EBAB0BAE9E9A", Header = "res:ToggleBookmarkCommand", Icon = "img:dnSpy.Images,Bookmark", InputGestureText = "res:ShortCutKeyCtrlK_CtrlK", Group = "1000,F6008A3C-8EBF-459F-8446-6D96D02060DC", Order = 0.0)]
		private sealed class ToggleBookmarkCommand : MenuItemBase
		{
			// Token: 0x06004C00 RID: 19456 RVA: 0x001133F3 File Offset: 0x001115F3
			[ImportingConstructor]
			public ToggleBookmarkCommand(Lazy<MainMenuOperations> mainMenuOperations)
			{
				this.mainMenuOperations = mainMenuOperations;
			}

			// Token: 0x06004C01 RID: 19457 RVA: 0x00113402 File Offset: 0x00111602
			public override void Execute(IMenuItemContext context)
			{
				this.mainMenuOperations.Value.ToggleBookmark();
			}

			// Token: 0x06004C02 RID: 19458 RVA: 0x00113414 File Offset: 0x00111614
			public override bool IsEnabled(IMenuItemContext context)
			{
				return this.mainMenuOperations.Value.CanToggleBookmark;
			}

			// Token: 0x040023B9 RID: 9145
			private readonly Lazy<MainMenuOperations> mainMenuOperations;
		}

		// Token: 0x02000C48 RID: 3144
		[ExportMenuItem(OwnerGuid = "69DBE925-ED20-43D5-B1EF-EBAB0BAE9E9A", Icon = "img:dnSpy.Images,BookmarkDisabled", Group = "1000,F6008A3C-8EBF-459F-8446-6D96D02060DC", Order = 10.0)]
		private sealed class EnableAllBookmarksCommand : MenuItemBase
		{
			// Token: 0x06004C03 RID: 19459 RVA: 0x00113426 File Offset: 0x00111626
			[ImportingConstructor]
			public EnableAllBookmarksCommand(Lazy<MainMenuOperations> mainMenuOperations)
			{
				this.mainMenuOperations = mainMenuOperations;
			}

			// Token: 0x06004C04 RID: 19460 RVA: 0x00113435 File Offset: 0x00111635
			public override void Execute(IMenuItemContext context)
			{
				this.mainMenuOperations.Value.EnableAllBookmarks();
			}

			// Token: 0x06004C05 RID: 19461 RVA: 0x00113447 File Offset: 0x00111647
			public override bool IsEnabled(IMenuItemContext context)
			{
				return this.mainMenuOperations.Value.CanEnableAllBookmarks;
			}

			// Token: 0x06004C06 RID: 19462 RVA: 0x0011345C File Offset: 0x0011165C
			public override string GetHeader(IMenuItemContext context)
			{
				EnableAllBookmarksKind enableAllBookmarksKind = this.mainMenuOperations.Value.GetEnableAllBookmarksKind();
				if (enableAllBookmarksKind <= EnableAllBookmarksKind.Enable)
				{
					return dnSpy_Resources.EnableAllBookmarksCommand;
				}
				if (enableAllBookmarksKind != EnableAllBookmarksKind.Disable)
				{
					return null;
				}
				return dnSpy_Resources.DisableAllBookmarksCommand;
			}

			// Token: 0x040023BA RID: 9146
			private readonly Lazy<MainMenuOperations> mainMenuOperations;
		}

		// Token: 0x02000C49 RID: 3145
		[ExportMenuItem(OwnerGuid = "69DBE925-ED20-43D5-B1EF-EBAB0BAE9E9A", Header = "res:EnableBookmarkCommand", Icon = "img:dnSpy.Images,Bookmark", Group = "1000,F6008A3C-8EBF-459F-8446-6D96D02060DC", Order = 20.0)]
		private sealed class EnableBookmarkCommand : MenuItemBase
		{
			// Token: 0x06004C07 RID: 19463 RVA: 0x00113491 File Offset: 0x00111691
			[ImportingConstructor]
			public EnableBookmarkCommand(Lazy<MainMenuOperations> mainMenuOperations)
			{
				this.mainMenuOperations = mainMenuOperations;
			}

			// Token: 0x06004C08 RID: 19464 RVA: 0x001134A0 File Offset: 0x001116A0
			public override void Execute(IMenuItemContext context)
			{
				this.mainMenuOperations.Value.EnableBookmark();
			}

			// Token: 0x06004C09 RID: 19465 RVA: 0x001134B2 File Offset: 0x001116B2
			public override bool IsEnabled(IMenuItemContext context)
			{
				return this.mainMenuOperations.Value.CanEnableBookmark;
			}

			// Token: 0x040023BB RID: 9147
			private readonly Lazy<MainMenuOperations> mainMenuOperations;
		}

		// Token: 0x02000C4A RID: 3146
		[ExportMenuItem(OwnerGuid = "69DBE925-ED20-43D5-B1EF-EBAB0BAE9E9A", Header = "res:GoToPreviousBookmarkCommand", Icon = "img:dnSpy.Images,PreviousBookmark", InputGestureText = "res:ShortCutKeyCtrlK_CtrlP", Group = "1000,F6008A3C-8EBF-459F-8446-6D96D02060DC", Order = 30.0)]
		private sealed class GoToPreviousBookmarkCommand : MenuItemBase
		{
			// Token: 0x06004C0A RID: 19466 RVA: 0x001134C4 File Offset: 0x001116C4
			[ImportingConstructor]
			public GoToPreviousBookmarkCommand(Lazy<MainMenuOperations> mainMenuOperations)
			{
				this.mainMenuOperations = mainMenuOperations;
			}

			// Token: 0x06004C0B RID: 19467 RVA: 0x001134D3 File Offset: 0x001116D3
			public override void Execute(IMenuItemContext context)
			{
				this.mainMenuOperations.Value.SelectPreviousBookmark();
			}

			// Token: 0x06004C0C RID: 19468 RVA: 0x001134E5 File Offset: 0x001116E5
			public override bool IsEnabled(IMenuItemContext context)
			{
				return this.mainMenuOperations.Value.CanSelectPreviousBookmark;
			}

			// Token: 0x040023BC RID: 9148
			private readonly Lazy<MainMenuOperations> mainMenuOperations;
		}

		// Token: 0x02000C4B RID: 3147
		[ExportMenuItem(OwnerGuid = "69DBE925-ED20-43D5-B1EF-EBAB0BAE9E9A", Header = "res:GoToNextBookmarkCommand", Icon = "img:dnSpy.Images,NextBookmark", InputGestureText = "res:ShortCutKeyCtrlK_CtrlN", Group = "1000,F6008A3C-8EBF-459F-8446-6D96D02060DC", Order = 40.0)]
		private sealed class GoToNextBookmarkCommand : MenuItemBase
		{
			// Token: 0x06004C0D RID: 19469 RVA: 0x001134F7 File Offset: 0x001116F7
			[ImportingConstructor]
			public GoToNextBookmarkCommand(Lazy<MainMenuOperations> mainMenuOperations)
			{
				this.mainMenuOperations = mainMenuOperations;
			}

			// Token: 0x06004C0E RID: 19470 RVA: 0x00113506 File Offset: 0x00111706
			public override void Execute(IMenuItemContext context)
			{
				this.mainMenuOperations.Value.SelectNextBookmark();
			}

			// Token: 0x06004C0F RID: 19471 RVA: 0x00113518 File Offset: 0x00111718
			public override bool IsEnabled(IMenuItemContext context)
			{
				return this.mainMenuOperations.Value.CanSelectNextBookmark;
			}

			// Token: 0x040023BD RID: 9149
			private readonly Lazy<MainMenuOperations> mainMenuOperations;
		}

		// Token: 0x02000C4C RID: 3148
		[ExportMenuItem(OwnerGuid = "69DBE925-ED20-43D5-B1EF-EBAB0BAE9E9A", Header = "res:ClearBookmarksCommand", Icon = "img:dnSpy.Images,ClearBookmark", InputGestureText = "res:ShortCutKeyCtrlK_CtrlL", Group = "1000,F6008A3C-8EBF-459F-8446-6D96D02060DC", Order = 50.0)]
		private sealed class ClearBookmarksCommand : MenuItemBase
		{
			// Token: 0x06004C10 RID: 19472 RVA: 0x0011352A File Offset: 0x0011172A
			[ImportingConstructor]
			public ClearBookmarksCommand(Lazy<MainMenuOperations> mainMenuOperations)
			{
				this.mainMenuOperations = mainMenuOperations;
			}

			// Token: 0x06004C11 RID: 19473 RVA: 0x00113539 File Offset: 0x00111739
			public override void Execute(IMenuItemContext context)
			{
				this.mainMenuOperations.Value.ClearBookmarks();
			}

			// Token: 0x06004C12 RID: 19474 RVA: 0x0011354B File Offset: 0x0011174B
			public override bool IsEnabled(IMenuItemContext context)
			{
				return this.mainMenuOperations.Value.CanClearBookmarks;
			}

			// Token: 0x040023BE RID: 9150
			private readonly Lazy<MainMenuOperations> mainMenuOperations;
		}

		// Token: 0x02000C4D RID: 3149
		[ExportMenuItem(OwnerGuid = "69DBE925-ED20-43D5-B1EF-EBAB0BAE9E9A", Header = "res:GoToPreviousBookmarkWithSameLabelCommand", Icon = "img:dnSpy.Images,PreviousBookmarkInFolder", Group = "2000,10E117AF-68CF-47ED-AEA9-80CDDEDA3C16", Order = 0.0)]
		private sealed class GoToPreviousBookmarkWithSameLabelCommand : MenuItemBase
		{
			// Token: 0x06004C13 RID: 19475 RVA: 0x0011355D File Offset: 0x0011175D
			[ImportingConstructor]
			public GoToPreviousBookmarkWithSameLabelCommand(Lazy<MainMenuOperations> mainMenuOperations)
			{
				this.mainMenuOperations = mainMenuOperations;
			}

			// Token: 0x06004C14 RID: 19476 RVA: 0x0011356C File Offset: 0x0011176C
			public override void Execute(IMenuItemContext context)
			{
				this.mainMenuOperations.Value.SelectPreviousBookmarkWithSameLabel();
			}

			// Token: 0x06004C15 RID: 19477 RVA: 0x0011357E File Offset: 0x0011177E
			public override bool IsEnabled(IMenuItemContext context)
			{
				return this.mainMenuOperations.Value.CanSelectPreviousBookmarkWithSameLabel;
			}

			// Token: 0x040023BF RID: 9151
			private readonly Lazy<MainMenuOperations> mainMenuOperations;
		}

		// Token: 0x02000C4E RID: 3150
		[ExportMenuItem(OwnerGuid = "69DBE925-ED20-43D5-B1EF-EBAB0BAE9E9A", Header = "res:GoToNextBookmarkWithSameLabelCommand", Icon = "img:dnSpy.Images,NextBookmarkInFolder", Group = "2000,10E117AF-68CF-47ED-AEA9-80CDDEDA3C16", Order = 10.0)]
		private sealed class GoToNextBookmarkWithSameLabelCommand : MenuItemBase
		{
			// Token: 0x06004C16 RID: 19478 RVA: 0x00113590 File Offset: 0x00111790
			[ImportingConstructor]
			public GoToNextBookmarkWithSameLabelCommand(Lazy<MainMenuOperations> mainMenuOperations)
			{
				this.mainMenuOperations = mainMenuOperations;
			}

			// Token: 0x06004C17 RID: 19479 RVA: 0x0011359F File Offset: 0x0011179F
			public override void Execute(IMenuItemContext context)
			{
				this.mainMenuOperations.Value.SelectNextBookmarkWithSameLabel();
			}

			// Token: 0x06004C18 RID: 19480 RVA: 0x001135B1 File Offset: 0x001117B1
			public override bool IsEnabled(IMenuItemContext context)
			{
				return this.mainMenuOperations.Value.CanSelectNextBookmarkWithSameLabel;
			}

			// Token: 0x040023C0 RID: 9152
			private readonly Lazy<MainMenuOperations> mainMenuOperations;
		}

		// Token: 0x02000C4F RID: 3151
		[ExportMenuItem(OwnerGuid = "69DBE925-ED20-43D5-B1EF-EBAB0BAE9E9A", Header = "res:GoToPreviousBookmarkInDocumentCommand", Icon = "img:dnSpy.Images,PreviousBookmarkInFile", Group = "3000,2E6C9563-FF9F-433B-B03A-A5CFA4228A78", Order = 0.0)]
		private sealed class GoToPreviousBookmarkInDocumentCommand : MenuItemBase
		{
			// Token: 0x06004C19 RID: 19481 RVA: 0x001135C3 File Offset: 0x001117C3
			[ImportingConstructor]
			public GoToPreviousBookmarkInDocumentCommand(Lazy<MainMenuOperations> mainMenuOperations)
			{
				this.mainMenuOperations = mainMenuOperations;
			}

			// Token: 0x06004C1A RID: 19482 RVA: 0x001135D2 File Offset: 0x001117D2
			public override void Execute(IMenuItemContext context)
			{
				this.mainMenuOperations.Value.SelectPreviousBookmarkInDocument();
			}

			// Token: 0x06004C1B RID: 19483 RVA: 0x001135E4 File Offset: 0x001117E4
			public override bool IsEnabled(IMenuItemContext context)
			{
				return this.mainMenuOperations.Value.CanSelectPreviousBookmarkInDocument;
			}

			// Token: 0x040023C1 RID: 9153
			private readonly Lazy<MainMenuOperations> mainMenuOperations;
		}

		// Token: 0x02000C50 RID: 3152
		[ExportMenuItem(OwnerGuid = "69DBE925-ED20-43D5-B1EF-EBAB0BAE9E9A", Header = "res:GoToNextBookmarkInDocumentCommand", Icon = "img:dnSpy.Images,NextBookmarkInFile", Group = "3000,2E6C9563-FF9F-433B-B03A-A5CFA4228A78", Order = 10.0)]
		private sealed class GoToNextBookmarkInDocumentCommand : MenuItemBase
		{
			// Token: 0x06004C1C RID: 19484 RVA: 0x001135F6 File Offset: 0x001117F6
			[ImportingConstructor]
			public GoToNextBookmarkInDocumentCommand(Lazy<MainMenuOperations> mainMenuOperations)
			{
				this.mainMenuOperations = mainMenuOperations;
			}

			// Token: 0x06004C1D RID: 19485 RVA: 0x00113605 File Offset: 0x00111805
			public override void Execute(IMenuItemContext context)
			{
				this.mainMenuOperations.Value.SelectNextBookmarkInDocument();
			}

			// Token: 0x06004C1E RID: 19486 RVA: 0x00113617 File Offset: 0x00111817
			public override bool IsEnabled(IMenuItemContext context)
			{
				return this.mainMenuOperations.Value.CanSelectNextBookmarkInDocument;
			}

			// Token: 0x040023C2 RID: 9154
			private readonly Lazy<MainMenuOperations> mainMenuOperations;
		}

		// Token: 0x02000C51 RID: 3153
		[ExportMenuItem(OwnerGuid = "69DBE925-ED20-43D5-B1EF-EBAB0BAE9E9A", Header = "res:ClearAllBookmarksInDocumentCommand", Group = "3000,2E6C9563-FF9F-433B-B03A-A5CFA4228A78", Order = 20.0)]
		private sealed class ClearAllBookmarksInDocumentCommand : MenuItemBase
		{
			// Token: 0x06004C1F RID: 19487 RVA: 0x00113629 File Offset: 0x00111829
			[ImportingConstructor]
			public ClearAllBookmarksInDocumentCommand(Lazy<MainMenuOperations> mainMenuOperations)
			{
				this.mainMenuOperations = mainMenuOperations;
			}

			// Token: 0x06004C20 RID: 19488 RVA: 0x00113638 File Offset: 0x00111838
			public override void Execute(IMenuItemContext context)
			{
				this.mainMenuOperations.Value.ClearAllBookmarksInDocument();
			}

			// Token: 0x06004C21 RID: 19489 RVA: 0x0011364A File Offset: 0x0011184A
			public override bool IsEnabled(IMenuItemContext context)
			{
				return this.mainMenuOperations.Value.CanClearAllBookmarksInDocument;
			}

			// Token: 0x040023C3 RID: 9155
			private readonly Lazy<MainMenuOperations> mainMenuOperations;
		}
	}
}
