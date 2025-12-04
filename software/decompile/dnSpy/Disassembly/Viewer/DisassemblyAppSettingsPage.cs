using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using dnSpy.Contracts.Disassembly.Viewer;
using dnSpy.Contracts.Settings.Dialog;
using dnSpy.Properties;

namespace dnSpy.Disassembly.Viewer
{
	// Token: 0x02000693 RID: 1683
	internal sealed class DisassemblyAppSettingsPage : AppSettingsPage
	{
		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x0600334C RID: 13132 RVA: 0x000CCBA2 File Offset: 0x000CADA2
		public override double Order
		{
			get
			{
				return 2500.0;
			}
		}

		// Token: 0x17000DF5 RID: 3573
		// (get) Token: 0x0600334D RID: 13133 RVA: 0x000CCBAD File Offset: 0x000CADAD
		public DisassemblyContentSettings Settings
		{
			get
			{
				return this.disassemblyContentSettings;
			}
		}

		// Token: 0x17000DF6 RID: 3574
		// (get) Token: 0x0600334E RID: 13134 RVA: 0x000CCBB5 File Offset: 0x000CADB5
		public override Guid ParentGuid
		{
			get
			{
				return Guid.Empty;
			}
		}

		// Token: 0x17000DF7 RID: 3575
		// (get) Token: 0x0600334F RID: 13135 RVA: 0x000CCBBC File Offset: 0x000CADBC
		public override Guid Guid
		{
			get
			{
				return new Guid("9B8D176A-7BEE-46B4-995A-727C82FF7DAF");
			}
		}

		// Token: 0x17000DF8 RID: 3576
		// (get) Token: 0x06003350 RID: 13136 RVA: 0x000CCBC8 File Offset: 0x000CADC8
		public override string Title
		{
			get
			{
				return dnSpy_Resources.DisassemblerDlgTabTitle;
			}
		}

		// Token: 0x17000DF9 RID: 3577
		// (get) Token: 0x06003351 RID: 13137 RVA: 0x000CCBCF File Offset: 0x000CADCF
		public override object UIObject
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x06003352 RID: 13138 RVA: 0x000CCBD2 File Offset: 0x000CADD2
		// (set) Token: 0x06003353 RID: 13139 RVA: 0x000CCBDA File Offset: 0x000CADDA
		public bool NewTab
		{
			get
			{
				return this.newTab;
			}
			set
			{
				if (this.newTab != value)
				{
					this.newTab = value;
					base.OnPropertyChanged("NewTab");
				}
			}
		}

		// Token: 0x17000DFB RID: 3579
		// (get) Token: 0x06003354 RID: 13140 RVA: 0x000CCBF7 File Offset: 0x000CADF7
		public ObservableCollection<X86DisassemblerVM> X86DisassemblerVM { get; }

		// Token: 0x17000DFC RID: 3580
		// (get) Token: 0x06003355 RID: 13141 RVA: 0x000CCBFF File Offset: 0x000CADFF
		// (set) Token: 0x06003356 RID: 13142 RVA: 0x000CCC07 File Offset: 0x000CAE07
		public X86DisassemblerVM SelectedX86DisassemblerVM
		{
			get
			{
				return this.selectedX86DisassemblerVM;
			}
			set
			{
				if (this.selectedX86DisassemblerVM != value)
				{
					this.selectedX86DisassemblerVM = value;
					base.OnPropertyChanged("SelectedX86DisassemblerVM");
				}
			}
		}

		// Token: 0x06003357 RID: 13143 RVA: 0x000CCC24 File Offset: 0x000CAE24
		public DisassemblyAppSettingsPage(DisassemblyViewerServiceSettings viewerSettings, DisassemblyContentSettingsBase disassemblyContentSettings)
		{
			this._global_viewerSettings = viewerSettings;
			this._global_disassemblyContentSettings = disassemblyContentSettings;
			this.disassemblyContentSettings = disassemblyContentSettings.Clone();
			this.NewTab = viewerSettings.OpenNewTab;
			this.X86DisassemblerVM = new ObservableCollection<X86DisassemblerVM>(from a in DisassemblyAppSettingsPage.x86DisasmInfos
			select new X86DisassemblerVM(a.Item1, a.Item2));
			Dictionary<X86Disassembler, string> tox86DisasmName = DisassemblyAppSettingsPage.x86DisasmInfos.ToDictionary(([TupleElementNames(new string[]
			{
				"disasm",
				"name"
			})] ValueTuple<X86Disassembler, string> k) => k.Item1, ([TupleElementNames(new string[]
			{
				"disasm",
				"name"
			})] ValueTuple<X86Disassembler, string> v) => v.Item2);
			X86Disassembler x86Disassembler = disassemblyContentSettings.X86Disassembler;
			string disasmName;
			if (!tox86DisasmName.TryGetValue(x86Disassembler, out disasmName))
			{
				x86Disassembler = X86Disassembler.Masm;
				disasmName = tox86DisasmName[x86Disassembler];
			}
			this.selectedX86DisassemblerVM = this.X86DisassemblerVM.First((X86DisassemblerVM a) => a.Disassembler == x86Disassembler);
		}

		// Token: 0x06003358 RID: 13144 RVA: 0x000CCD2D File Offset: 0x000CAF2D
		public override void OnApply()
		{
			this._global_viewerSettings.OpenNewTab = this.NewTab;
			this.disassemblyContentSettings.X86Disassembler = this.SelectedX86DisassemblerVM.Disassembler;
			this.disassemblyContentSettings.CopyTo(this._global_disassemblyContentSettings);
		}

		// Token: 0x040013CA RID: 5066
		private readonly DisassemblyViewerServiceSettings _global_viewerSettings;

		// Token: 0x040013CB RID: 5067
		private readonly DisassemblyContentSettingsBase _global_disassemblyContentSettings;

		// Token: 0x040013CC RID: 5068
		private readonly DisassemblyContentSettingsBase disassemblyContentSettings;

		// Token: 0x040013CD RID: 5069
		private bool newTab;

		// Token: 0x040013CF RID: 5071
		private X86DisassemblerVM selectedX86DisassemblerVM;

		// Token: 0x040013D0 RID: 5072
		[TupleElementNames(new string[]
		{
			"disasm",
			"name"
		})]
		private static readonly ValueTuple<X86Disassembler, string>[] x86DisasmInfos = new ValueTuple<X86Disassembler, string>[]
		{
			new ValueTuple<X86Disassembler, string>(X86Disassembler.Masm, "masm"),
			new ValueTuple<X86Disassembler, string>(X86Disassembler.Nasm, "nasm"),
			new ValueTuple<X86Disassembler, string>(X86Disassembler.Gas, "AT&T")
		};
	}
}
