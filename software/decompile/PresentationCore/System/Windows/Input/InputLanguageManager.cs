using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Threading;
using MS.Internal.PresentationCore;
using MS.Win32;

namespace System.Windows.Input
{
	// Token: 0x02000490 RID: 1168
	public sealed class InputLanguageManager : DispatcherObject
	{
		// Token: 0x0600310B RID: 12555 RVA: 0x0012FF82 File Offset: 0x0012E582
		public static void SetInputLanguage(DependencyObject target, CultureInfo inputLanguage)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			target.SetValue(InputLanguageManager.InputLanguageProperty, inputLanguage);
		}

		// Token: 0x0600310C RID: 12556 RVA: 0x0012FF9E File Offset: 0x0012E59E
		[AttachedPropertyBrowsableForType(typeof(DependencyObject))]
		[TypeConverter(typeof(CultureInfoIetfLanguageTagConverter))]
		public static CultureInfo GetInputLanguage(DependencyObject target)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			return (CultureInfo)target.GetValue(InputLanguageManager.InputLanguageProperty);
		}

		// Token: 0x0600310D RID: 12557 RVA: 0x0012FFBE File Offset: 0x0012E5BE
		public static void SetRestoreInputLanguage(DependencyObject target, bool restore)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			target.SetValue(InputLanguageManager.RestoreInputLanguageProperty, restore);
		}

		// Token: 0x0600310E RID: 12558 RVA: 0x0012FFDA File Offset: 0x0012E5DA
		[AttachedPropertyBrowsableForType(typeof(DependencyObject))]
		public static bool GetRestoreInputLanguage(DependencyObject target)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			return (bool)target.GetValue(InputLanguageManager.RestoreInputLanguageProperty);
		}

		// Token: 0x0600310F RID: 12559 RVA: 0x0012FFFA File Offset: 0x0012E5FA
		private InputLanguageManager()
		{
			this.RegisterInputLanguageSource(new InputLanguageSource(this));
		}

		// Token: 0x06003110 RID: 12560 RVA: 0x0013000E File Offset: 0x0012E60E
		public void RegisterInputLanguageSource(IInputLanguageSource inputLanguageSource)
		{
			if (inputLanguageSource == null)
			{
				throw new ArgumentNullException("inputLanguageSource");
			}
			this._source = inputLanguageSource;
			if ((this._InputLanguageChanged != null || this._InputLanguageChanging != null) && InputLanguageManager.IsMultipleKeyboardLayout)
			{
				this._source.Initialize();
			}
		}

		// Token: 0x06003111 RID: 12561 RVA: 0x00130048 File Offset: 0x0012E648
		public void ReportInputLanguageChanged(CultureInfo newLanguageId, CultureInfo previousLanguageId)
		{
			if (newLanguageId == null)
			{
				throw new ArgumentNullException("newLanguageId");
			}
			if (previousLanguageId == null)
			{
				throw new ArgumentNullException("previousLanguageId");
			}
			if (!previousLanguageId.Equals(this._previousLanguageId))
			{
				this._previousLanguageId = null;
			}
			if (this._InputLanguageChanged != null)
			{
				InputLanguageChangedEventArgs e = new InputLanguageChangedEventArgs(newLanguageId, previousLanguageId);
				this._InputLanguageChanged(this, e);
			}
		}

		// Token: 0x06003112 RID: 12562 RVA: 0x001300A4 File Offset: 0x0012E6A4
		public bool ReportInputLanguageChanging(CultureInfo newLanguageId, CultureInfo previousLanguageId)
		{
			if (newLanguageId == null)
			{
				throw new ArgumentNullException("newLanguageId");
			}
			if (previousLanguageId == null)
			{
				throw new ArgumentNullException("previousLanguageId");
			}
			bool result = true;
			if (this._InputLanguageChanging != null)
			{
				InputLanguageChangingEventArgs inputLanguageChangingEventArgs = new InputLanguageChangingEventArgs(newLanguageId, previousLanguageId);
				this._InputLanguageChanging(this, inputLanguageChangingEventArgs);
				result = !inputLanguageChangingEventArgs.Rejected;
			}
			return result;
		}

		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x06003113 RID: 12563 RVA: 0x001300FA File Offset: 0x0012E6FA
		public static InputLanguageManager Current
		{
			get
			{
				if (InputMethod.Current.InputLanguageManager == null)
				{
					InputMethod.Current.InputLanguageManager = new InputLanguageManager();
				}
				return InputMethod.Current.InputLanguageManager;
			}
		}

		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x06003114 RID: 12564 RVA: 0x00130124 File Offset: 0x0012E724
		// (set) Token: 0x06003115 RID: 12565 RVA: 0x0013016B File Offset: 0x0012E76B
		[TypeConverter(typeof(CultureInfoIetfLanguageTagConverter))]
		public CultureInfo CurrentInputLanguage
		{
			get
			{
				if (this._source != null)
				{
					return this._source.CurrentInputLanguage;
				}
				IntPtr keyboardLayout = SafeNativeMethods.GetKeyboardLayout(0);
				if (keyboardLayout == IntPtr.Zero)
				{
					return CultureInfo.InvariantCulture;
				}
				return new CultureInfo((int)((short)NativeMethods.IntPtrToInt32(keyboardLayout)));
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.SetSourceCurrentLanguageId(value);
			}
		}

		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x06003116 RID: 12566 RVA: 0x00130182 File Offset: 0x0012E782
		public IEnumerable AvailableInputLanguages
		{
			get
			{
				if (this._source == null)
				{
					return null;
				}
				return this._source.InputLanguageList;
			}
		}

		// Token: 0x14000185 RID: 389
		// (add) Token: 0x06003117 RID: 12567 RVA: 0x0013019C File Offset: 0x0012E79C
		// (remove) Token: 0x06003118 RID: 12568 RVA: 0x001301E8 File Offset: 0x0012E7E8
		public event InputLanguageEventHandler InputLanguageChanged
		{
			add
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (this._InputLanguageChanged == null && this._InputLanguageChanging == null && InputLanguageManager.IsMultipleKeyboardLayout && this._source != null)
				{
					this._source.Initialize();
				}
				this._InputLanguageChanged += value;
			}
			remove
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._InputLanguageChanged -= value;
				if (this._InputLanguageChanged == null && this._InputLanguageChanging == null && InputLanguageManager.IsMultipleKeyboardLayout && this._source != null)
				{
					this._source.Uninitialize();
				}
			}
		}

		// Token: 0x14000186 RID: 390
		// (add) Token: 0x06003119 RID: 12569 RVA: 0x00130234 File Offset: 0x0012E834
		// (remove) Token: 0x0600311A RID: 12570 RVA: 0x00130280 File Offset: 0x0012E880
		public event InputLanguageEventHandler InputLanguageChanging
		{
			add
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (this._InputLanguageChanged == null && this._InputLanguageChanging == null && InputLanguageManager.IsMultipleKeyboardLayout && this._source != null)
				{
					this._source.Initialize();
				}
				this._InputLanguageChanging += value;
			}
			remove
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._InputLanguageChanging -= value;
				if (this._InputLanguageChanged == null && this._InputLanguageChanging == null && InputLanguageManager.IsMultipleKeyboardLayout && this._source != null)
				{
					this._source.Uninitialize();
				}
			}
		}

		// Token: 0x0600311B RID: 12571 RVA: 0x001302CC File Offset: 0x0012E8CC
		internal void Focus(DependencyObject focus, DependencyObject focused)
		{
			CultureInfo cultureInfo = null;
			if (focus != null)
			{
				cultureInfo = (CultureInfo)focus.GetValue(InputLanguageManager.InputLanguageProperty);
			}
			if (cultureInfo == null || cultureInfo.Equals(CultureInfo.InvariantCulture))
			{
				if (focused != null)
				{
					if (this._previousLanguageId != null && (bool)focused.GetValue(InputLanguageManager.RestoreInputLanguageProperty))
					{
						this.SetSourceCurrentLanguageId(this._previousLanguageId);
					}
					this._previousLanguageId = null;
					return;
				}
			}
			else
			{
				CultureInfo currentInputLanguage = this._source.CurrentInputLanguage;
				this.SetSourceCurrentLanguageId(cultureInfo);
				this._previousLanguageId = currentInputLanguage;
			}
		}

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x0600311C RID: 12572 RVA: 0x0013034A File Offset: 0x0012E94A
		internal IInputLanguageSource Source
		{
			get
			{
				return this._source;
			}
		}

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x0600311D RID: 12573 RVA: 0x00130352 File Offset: 0x0012E952
		internal static bool IsMultipleKeyboardLayout
		{
			get
			{
				return SafeNativeMethods.GetKeyboardLayoutList(0, null) > 1;
			}
		}

		// Token: 0x0600311E RID: 12574 RVA: 0x0013035E File Offset: 0x0012E95E
		private void SetSourceCurrentLanguageId(CultureInfo languageId)
		{
			if (this._source == null)
			{
				throw new InvalidOperationException(SR.Get("InputLanguageManager_NotReadyToChangeCurrentLanguage"));
			}
			this._source.CurrentInputLanguage = languageId;
		}

		// Token: 0x14000187 RID: 391
		// (add) Token: 0x0600311F RID: 12575 RVA: 0x00130384 File Offset: 0x0012E984
		// (remove) Token: 0x06003120 RID: 12576 RVA: 0x001303BC File Offset: 0x0012E9BC
		private event InputLanguageEventHandler _InputLanguageChanged;

		// Token: 0x14000188 RID: 392
		// (add) Token: 0x06003121 RID: 12577 RVA: 0x001303F4 File Offset: 0x0012E9F4
		// (remove) Token: 0x06003122 RID: 12578 RVA: 0x0013042C File Offset: 0x0012EA2C
		private event InputLanguageEventHandler _InputLanguageChanging;

		// Token: 0x04001FC0 RID: 8128
		public static readonly DependencyProperty InputLanguageProperty = DependencyProperty.RegisterAttached("InputLanguage", typeof(CultureInfo), typeof(InputLanguageManager), new PropertyMetadata(CultureInfo.InvariantCulture));

		// Token: 0x04001FC1 RID: 8129
		public static readonly DependencyProperty RestoreInputLanguageProperty = DependencyProperty.RegisterAttached("RestoreInputLanguage", typeof(bool), typeof(InputLanguageManager), new PropertyMetadata(false));

		// Token: 0x04001FC4 RID: 8132
		private CultureInfo _previousLanguageId;

		// Token: 0x04001FC5 RID: 8133
		private IInputLanguageSource _source;
	}
}
