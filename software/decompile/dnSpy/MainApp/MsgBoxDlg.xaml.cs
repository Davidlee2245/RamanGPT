using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Controls;

namespace dnSpy.MainApp
{
	// Token: 0x020002B4 RID: 692
	internal sealed partial class MsgBoxDlg : WindowBase
	{
		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x060017F2 RID: 6130 RVA: 0x0005FA9B File Offset: 0x0005DC9B
		// (set) Token: 0x060017F3 RID: 6131 RVA: 0x0005FAA3 File Offset: 0x0005DCA3
		public MsgBoxButton ClickedButton
		{
			get
			{
				return this.clickedButton;
			}
			set
			{
				this.clickedButton = value;
			}
		}

		// Token: 0x060017F4 RID: 6132 RVA: 0x0005FAAC File Offset: 0x0005DCAC
		public MsgBoxDlg()
		{
			this.clickedButton = MsgBoxButton.None;
			this.InitializeComponent();
			base.IsVisibleChanged += this.MsgBoxDlg_IsVisibleChanged;
		}

		// Token: 0x060017F5 RID: 6133 RVA: 0x0005FAD4 File Offset: 0x0005DCD4
		private void MsgBoxDlg_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			MsgBoxVM vm = base.DataContext as MsgBoxVM;
			if (vm == null)
			{
				return;
			}
			if (vm.HasOKButton)
			{
				this.okButton.Focus();
				return;
			}
			if (vm.HasYesButton)
			{
				this.yesButton.Focus();
			}
		}

		// Token: 0x060017F6 RID: 6134 RVA: 0x0005FB1A File Offset: 0x0005DD1A
		public void Close(MsgBoxButton button)
		{
			this.ClickedButton = button;
			base.DialogResult = new bool?(true);
			base.Close();
		}

		// Token: 0x04000905 RID: 2309
		private MsgBoxButton clickedButton;
	}
}
