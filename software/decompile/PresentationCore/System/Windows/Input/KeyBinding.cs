using System;
using System.ComponentModel;
using System.Windows.Markup;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x020004F1 RID: 1265
	public class KeyBinding : InputBinding
	{
		// Token: 0x060033DC RID: 13276 RVA: 0x001376F2 File Offset: 0x00135CF2
		public KeyBinding()
		{
		}

		// Token: 0x060033DD RID: 13277 RVA: 0x001376FA File Offset: 0x00135CFA
		public KeyBinding(ICommand command, KeyGesture gesture) : base(command, gesture)
		{
			this.SynchronizePropertiesFromGesture(gesture);
		}

		// Token: 0x060033DE RID: 13278 RVA: 0x0013770B File Offset: 0x00135D0B
		public KeyBinding(ICommand command, Key key, ModifierKeys modifiers) : this(command, new KeyGesture(key, modifiers))
		{
		}

		// Token: 0x17000A85 RID: 2693
		// (get) Token: 0x060033DF RID: 13279 RVA: 0x0013771B File Offset: 0x00135D1B
		// (set) Token: 0x060033E0 RID: 13280 RVA: 0x00137728 File Offset: 0x00135D28
		[ValueSerializer(typeof(KeyGestureValueSerializer))]
		[TypeConverter(typeof(KeyGestureConverter))]
		public override InputGesture Gesture
		{
			get
			{
				return base.Gesture as KeyGesture;
			}
			set
			{
				KeyGesture keyGesture = value as KeyGesture;
				if (keyGesture != null)
				{
					base.Gesture = value;
					this.SynchronizePropertiesFromGesture(keyGesture);
					return;
				}
				throw new ArgumentException(SR.Get("InputBinding_ExpectedInputGesture", new object[]
				{
					typeof(KeyGesture)
				}));
			}
		}

		// Token: 0x17000A86 RID: 2694
		// (get) Token: 0x060033E1 RID: 13281 RVA: 0x00137770 File Offset: 0x00135D70
		// (set) Token: 0x060033E2 RID: 13282 RVA: 0x00137782 File Offset: 0x00135D82
		public ModifierKeys Modifiers
		{
			get
			{
				return (ModifierKeys)base.GetValue(KeyBinding.ModifiersProperty);
			}
			set
			{
				base.SetValue(KeyBinding.ModifiersProperty, value);
			}
		}

		// Token: 0x060033E3 RID: 13283 RVA: 0x00137795 File Offset: 0x00135D95
		private static void OnModifiersPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			KeyBinding keyBinding = (KeyBinding)d;
			keyBinding.SynchronizeGestureFromProperties(keyBinding.Key, (ModifierKeys)e.NewValue);
		}

		// Token: 0x17000A87 RID: 2695
		// (get) Token: 0x060033E4 RID: 13284 RVA: 0x001377B4 File Offset: 0x00135DB4
		// (set) Token: 0x060033E5 RID: 13285 RVA: 0x001377C6 File Offset: 0x00135DC6
		public Key Key
		{
			get
			{
				return (Key)base.GetValue(KeyBinding.KeyProperty);
			}
			set
			{
				base.SetValue(KeyBinding.KeyProperty, value);
			}
		}

		// Token: 0x060033E6 RID: 13286 RVA: 0x001377DC File Offset: 0x00135DDC
		private static void OnKeyPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			KeyBinding keyBinding = (KeyBinding)d;
			keyBinding.SynchronizeGestureFromProperties((Key)e.NewValue, keyBinding.Modifiers);
		}

		// Token: 0x060033E7 RID: 13287 RVA: 0x00137808 File Offset: 0x00135E08
		protected override Freezable CreateInstanceCore()
		{
			return new KeyBinding();
		}

		// Token: 0x060033E8 RID: 13288 RVA: 0x00137810 File Offset: 0x00135E10
		private void SynchronizePropertiesFromGesture(KeyGesture keyGesture)
		{
			if (!this._settingGesture)
			{
				this._settingGesture = true;
				try
				{
					this.Key = keyGesture.Key;
					this.Modifiers = keyGesture.Modifiers;
				}
				finally
				{
					this._settingGesture = false;
				}
			}
		}

		// Token: 0x060033E9 RID: 13289 RVA: 0x00137860 File Offset: 0x00135E60
		private void SynchronizeGestureFromProperties(Key key, ModifierKeys modifiers)
		{
			if (!this._settingGesture)
			{
				this._settingGesture = true;
				try
				{
					this.Gesture = new KeyGesture(key, modifiers, false);
				}
				finally
				{
					this._settingGesture = false;
				}
			}
		}

		// Token: 0x040021AE RID: 8622
		public static readonly DependencyProperty ModifiersProperty = DependencyProperty.Register("Modifiers", typeof(ModifierKeys), typeof(KeyBinding), new UIPropertyMetadata(ModifierKeys.None, new PropertyChangedCallback(KeyBinding.OnModifiersPropertyChanged)));

		// Token: 0x040021AF RID: 8623
		public static readonly DependencyProperty KeyProperty = DependencyProperty.Register("Key", typeof(Key), typeof(KeyBinding), new UIPropertyMetadata(Key.None, new PropertyChangedCallback(KeyBinding.OnKeyPropertyChanged)));

		// Token: 0x040021B0 RID: 8624
		private bool _settingGesture;
	}
}
