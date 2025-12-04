using System;
using System.Collections;
using System.Globalization;
using MS.Win32;

namespace System.Windows.Input
{
	// Token: 0x02000492 RID: 1170
	internal sealed class InputLanguageSource : IInputLanguageSource, IDisposable
	{
		// Token: 0x06003128 RID: 12584 RVA: 0x001304CC File Offset: 0x0012EACC
		internal InputLanguageSource(InputLanguageManager inputlanguagemanager)
		{
			this._inputlanguagemanager = inputlanguagemanager;
			this._langid = (short)NativeMethods.IntPtrToInt32(SafeNativeMethods.GetKeyboardLayout(0));
			this._dispatcherThreadId = SafeNativeMethods.GetCurrentThreadId();
			this._inputlanguagemanager.RegisterInputLanguageSource(this);
		}

		// Token: 0x06003129 RID: 12585 RVA: 0x00130504 File Offset: 0x0012EB04
		public void Dispose()
		{
			if (this._ipp != null)
			{
				this.Uninitialize();
			}
		}

		// Token: 0x0600312A RID: 12586 RVA: 0x00130514 File Offset: 0x0012EB14
		public void Initialize()
		{
			this.EnsureInputProcessorProfile();
		}

		// Token: 0x0600312B RID: 12587 RVA: 0x0013051C File Offset: 0x0012EB1C
		public void Uninitialize()
		{
			if (this._ipp != null)
			{
				this._ipp.Uninitialize();
				this._ipp = null;
			}
		}

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x0600312C RID: 12588 RVA: 0x00130538 File Offset: 0x0012EB38
		// (set) Token: 0x0600312D RID: 12589 RVA: 0x00130545 File Offset: 0x0012EB45
		public CultureInfo CurrentInputLanguage
		{
			get
			{
				return new CultureInfo((int)this._CurrentInputLanguage);
			}
			set
			{
				this._CurrentInputLanguage = (short)value.LCID;
			}
		}

		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x0600312E RID: 12590 RVA: 0x00130554 File Offset: 0x0012EB54
		public IEnumerable InputLanguageList
		{
			get
			{
				this.EnsureInputProcessorProfile();
				if (this._ipp == null)
				{
					return new ArrayList
					{
						this.CurrentInputLanguage
					};
				}
				return this._ipp.InputLanguageList;
			}
		}

		// Token: 0x0600312F RID: 12591 RVA: 0x00130582 File Offset: 0x0012EB82
		internal bool OnLanguageChange(short langid)
		{
			return this._langid == langid || InputLanguageManager.Current.Source != this || InputLanguageManager.Current.ReportInputLanguageChanging(new CultureInfo((int)langid), new CultureInfo((int)this._langid));
		}

		// Token: 0x06003130 RID: 12592 RVA: 0x001305B8 File Offset: 0x0012EBB8
		internal void OnLanguageChanged()
		{
			short currentInputLanguage = this._CurrentInputLanguage;
			if (this._langid != currentInputLanguage)
			{
				short langid = this._langid;
				this._langid = currentInputLanguage;
				if (InputLanguageManager.Current.Source == this)
				{
					InputLanguageManager.Current.ReportInputLanguageChanged(new CultureInfo((int)currentInputLanguage), new CultureInfo((int)langid));
				}
			}
		}

		// Token: 0x06003131 RID: 12593 RVA: 0x00130608 File Offset: 0x0012EC08
		private void EnsureInputProcessorProfile()
		{
			if (this._ipp != null)
			{
				return;
			}
			if (SafeNativeMethods.GetKeyboardLayoutList(0, null) <= 1)
			{
				return;
			}
			InputLanguageProfileNotifySink o = new InputLanguageProfileNotifySink(this);
			this._ipp = new InputProcessorProfiles();
			if (!this._ipp.Initialize(o))
			{
				this._ipp = null;
			}
		}

		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x06003132 RID: 12594 RVA: 0x00130650 File Offset: 0x0012EC50
		// (set) Token: 0x06003133 RID: 12595 RVA: 0x00130663 File Offset: 0x0012EC63
		private short _CurrentInputLanguage
		{
			get
			{
				return (short)NativeMethods.IntPtrToInt32(SafeNativeMethods.GetKeyboardLayout(this._dispatcherThreadId));
			}
			set
			{
				this.EnsureInputProcessorProfile();
				if (this._ipp != null)
				{
					this._ipp.CurrentInputLanguage = value;
				}
			}
		}

		// Token: 0x04001FC6 RID: 8134
		private short _langid;

		// Token: 0x04001FC7 RID: 8135
		private int _dispatcherThreadId;

		// Token: 0x04001FC8 RID: 8136
		private InputLanguageManager _inputlanguagemanager;

		// Token: 0x04001FC9 RID: 8137
		private InputProcessorProfiles _ipp;
	}
}
