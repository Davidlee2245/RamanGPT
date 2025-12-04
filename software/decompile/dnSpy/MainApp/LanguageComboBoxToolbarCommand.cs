using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.ToolBars;

namespace dnSpy.MainApp
{
	// Token: 0x020002BB RID: 699
	[ExportToolBarObject(OwnerGuid = "DCDABF16-B5AF-484F-92FD-E852918BF367", Group = "3000,C94CA2F0-3039-4BDD-BE67-B354E2A36CD6", Order = 0.0)]
	internal sealed class LanguageComboBoxToolbarCommand : ToolBarObjectBase, INotifyPropertyChanged
	{
		// Token: 0x14000063 RID: 99
		// (add) Token: 0x06001823 RID: 6179 RVA: 0x00060398 File Offset: 0x0005E598
		// (remove) Token: 0x06001824 RID: 6180 RVA: 0x000603D0 File Offset: 0x0005E5D0
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x06001825 RID: 6181 RVA: 0x00060405 File Offset: 0x0005E605
		// (set) Token: 0x06001826 RID: 6182 RVA: 0x00060410 File Offset: 0x0005E610
		public object SelectedItem
		{
			get
			{
				return this.selectedItem;
			}
			set
			{
				if (this.selectedItem != value)
				{
					this.selectedItem = value;
					this.decompilerService.Decompiler = ((LanguageComboBoxToolbarCommand.LanguageInfo)value).Decompiler;
					PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
					if (propertyChanged == null)
					{
						return;
					}
					propertyChanged(this, new PropertyChangedEventArgs("SelectedItem"));
				}
			}
		}

		// Token: 0x06001827 RID: 6183 RVA: 0x00060460 File Offset: 0x0005E660
		[ImportingConstructor]
		private LanguageComboBoxToolbarCommand(IDecompilerService decompilerService)
		{
			this.decompilerService = decompilerService;
			this.infos = (from a in decompilerService.AllDecompilers
			orderby a.OrderUI
			select new LanguageComboBoxToolbarCommand.LanguageInfo(a)).ToList<LanguageComboBoxToolbarCommand.LanguageInfo>();
			this.UpdateSelectedItem();
			this.comboBox = new ComboBox
			{
				DisplayMemberPath = "Name",
				Width = 90.0,
				ItemsSource = this.infos
			};
			this.comboBox.SetBinding(Selector.SelectedItemProperty, new Binding("SelectedItem")
			{
				Source = this
			});
			decompilerService.DecompilerChanged += this.DecompilerService_DecompilerChanged;
		}

		// Token: 0x06001828 RID: 6184 RVA: 0x0006053E File Offset: 0x0005E73E
		private void UpdateSelectedItem()
		{
			this.SelectedItem = this.infos.First((LanguageComboBoxToolbarCommand.LanguageInfo a) => a.Decompiler == this.decompilerService.Decompiler);
		}

		// Token: 0x06001829 RID: 6185 RVA: 0x0006055D File Offset: 0x0005E75D
		private void DecompilerService_DecompilerChanged(object sender, EventArgs e)
		{
			this.UpdateSelectedItem();
		}

		// Token: 0x0600182A RID: 6186 RVA: 0x00060565 File Offset: 0x0005E765
		public override object GetUIObject(IToolBarItemContext context, IInputElement commandTarget)
		{
			return this.comboBox;
		}

		// Token: 0x0400091C RID: 2332
		private readonly ComboBox comboBox;

		// Token: 0x0400091D RID: 2333
		private readonly List<LanguageComboBoxToolbarCommand.LanguageInfo> infos;

		// Token: 0x0400091E RID: 2334
		private readonly IDecompilerService decompilerService;

		// Token: 0x04000920 RID: 2336
		private object selectedItem;

		// Token: 0x020009F1 RID: 2545
		private sealed class LanguageInfo : ViewModelBase
		{
			// Token: 0x060040BA RID: 16570 RVA: 0x000F2031 File Offset: 0x000F0231
			public LanguageInfo(IDecompiler decompiler)
			{
				this.Decompiler = decompiler;
			}

			// Token: 0x1700110F RID: 4367
			// (get) Token: 0x060040BB RID: 16571 RVA: 0x000F2040 File Offset: 0x000F0240
			public string Name
			{
				get
				{
					return this.Decompiler.UniqueNameUI;
				}
			}

			// Token: 0x060040BC RID: 16572 RVA: 0x000F204D File Offset: 0x000F024D
			public override string ToString()
			{
				return this.Name;
			}

			// Token: 0x04001B26 RID: 6950
			public readonly IDecompiler Decompiler;
		}
	}
}
