using System;
using System.Windows.Input;
using dnSpy.Contracts.App;
using dnSpy.Contracts.MVVM;

namespace dnSpy.MainApp
{
	// Token: 0x020002B5 RID: 693
	internal sealed class MsgBoxVM : ViewModelBase
	{
		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x060017F9 RID: 6137 RVA: 0x0005FB95 File Offset: 0x0005DD95
		public ICommand OKCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.listener(MsgBoxButton.OK);
				}, null);
			}
		}

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x060017FA RID: 6138 RVA: 0x0005FBA9 File Offset: 0x0005DDA9
		public ICommand YesCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.listener(MsgBoxButton.Yes);
				}, null);
			}
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x060017FB RID: 6139 RVA: 0x0005FBBD File Offset: 0x0005DDBD
		public ICommand NoCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.listener(MsgBoxButton.No);
				}, null);
			}
		}

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x060017FC RID: 6140 RVA: 0x0005FBD1 File Offset: 0x0005DDD1
		public ICommand CancelCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.listener(MsgBoxButton.Cancel);
				}, null);
			}
		}

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x060017FD RID: 6141 RVA: 0x0005FBE5 File Offset: 0x0005DDE5
		public string Message { get; }

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x060017FE RID: 6142 RVA: 0x0005FBED File Offset: 0x0005DDED
		// (set) Token: 0x060017FF RID: 6143 RVA: 0x0005FBF5 File Offset: 0x0005DDF5
		public bool DontShowAgain
		{
			get
			{
				return this.dontShowAgain;
			}
			set
			{
				if (this.dontShowAgain != value)
				{
					this.dontShowAgain = value;
					base.OnPropertyChanged("DontShowAgain");
				}
			}
		}

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x06001800 RID: 6144 RVA: 0x0005FC12 File Offset: 0x0005DE12
		// (set) Token: 0x06001801 RID: 6145 RVA: 0x0005FC1A File Offset: 0x0005DE1A
		public bool HasDontShowAgain
		{
			get
			{
				return this.hasDontShowAgain;
			}
			set
			{
				if (this.hasDontShowAgain != value)
				{
					this.hasDontShowAgain = value;
					base.OnPropertyChanged("HasDontShowAgain");
				}
			}
		}

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x06001802 RID: 6146 RVA: 0x0005FC37 File Offset: 0x0005DE37
		// (set) Token: 0x06001803 RID: 6147 RVA: 0x0005FC3F File Offset: 0x0005DE3F
		public bool HasOKButton
		{
			get
			{
				return this.hasOKButton;
			}
			set
			{
				if (this.hasOKButton != value)
				{
					this.hasOKButton = value;
					base.OnPropertyChanged("HasOKButton");
				}
			}
		}

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x06001804 RID: 6148 RVA: 0x0005FC5C File Offset: 0x0005DE5C
		// (set) Token: 0x06001805 RID: 6149 RVA: 0x0005FC64 File Offset: 0x0005DE64
		public bool HasYesButton
		{
			get
			{
				return this.hasYesButton;
			}
			set
			{
				if (this.hasYesButton != value)
				{
					this.hasYesButton = value;
					base.OnPropertyChanged("HasYesButton");
				}
			}
		}

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x06001806 RID: 6150 RVA: 0x0005FC81 File Offset: 0x0005DE81
		// (set) Token: 0x06001807 RID: 6151 RVA: 0x0005FC89 File Offset: 0x0005DE89
		public bool HasNoButton
		{
			get
			{
				return this.hasNoButton;
			}
			set
			{
				if (this.hasNoButton != value)
				{
					this.hasNoButton = value;
					base.OnPropertyChanged("HasNoButton");
				}
			}
		}

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x06001808 RID: 6152 RVA: 0x0005FCA6 File Offset: 0x0005DEA6
		// (set) Token: 0x06001809 RID: 6153 RVA: 0x0005FCAE File Offset: 0x0005DEAE
		public bool HasCancelButton
		{
			get
			{
				return this.hasCancelButton;
			}
			set
			{
				if (this.hasCancelButton != value)
				{
					this.hasCancelButton = value;
					base.OnPropertyChanged("HasCancelButton");
				}
			}
		}

		// Token: 0x0600180A RID: 6154 RVA: 0x0005FCCB File Offset: 0x0005DECB
		public MsgBoxVM(string message, Action<MsgBoxButton> listener)
		{
			this.Message = message;
			this.listener = listener;
		}

		// Token: 0x0400090A RID: 2314
		private bool dontShowAgain;

		// Token: 0x0400090B RID: 2315
		private bool hasDontShowAgain;

		// Token: 0x0400090C RID: 2316
		private bool hasOKButton;

		// Token: 0x0400090D RID: 2317
		private bool hasYesButton;

		// Token: 0x0400090E RID: 2318
		private bool hasNoButton;

		// Token: 0x0400090F RID: 2319
		private bool hasCancelButton;

		// Token: 0x04000910 RID: 2320
		private readonly Action<MsgBoxButton> listener;
	}
}
