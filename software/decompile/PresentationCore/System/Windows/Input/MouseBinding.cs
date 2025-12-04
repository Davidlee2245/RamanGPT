using System;
using System.ComponentModel;
using System.Windows.Markup;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x020004F8 RID: 1272
	public class MouseBinding : InputBinding
	{
		// Token: 0x06003402 RID: 13314 RVA: 0x001376F2 File Offset: 0x00135CF2
		public MouseBinding()
		{
		}

		// Token: 0x06003403 RID: 13315 RVA: 0x00137F10 File Offset: 0x00136510
		internal MouseBinding(ICommand command, MouseAction mouseAction) : this(command, new MouseGesture(mouseAction))
		{
		}

		// Token: 0x06003404 RID: 13316 RVA: 0x00137F1F File Offset: 0x0013651F
		public MouseBinding(ICommand command, MouseGesture gesture) : base(command, gesture)
		{
			this.SynchronizePropertiesFromGesture(gesture);
			gesture.PropertyChanged += this.OnMouseGesturePropertyChanged;
		}

		// Token: 0x17000A88 RID: 2696
		// (get) Token: 0x06003405 RID: 13317 RVA: 0x00137F42 File Offset: 0x00136542
		// (set) Token: 0x06003406 RID: 13318 RVA: 0x00137F50 File Offset: 0x00136550
		[ValueSerializer(typeof(MouseGestureValueSerializer))]
		[TypeConverter(typeof(MouseGestureConverter))]
		public override InputGesture Gesture
		{
			get
			{
				return base.Gesture as MouseGesture;
			}
			set
			{
				MouseGesture mouseGesture = this.Gesture as MouseGesture;
				MouseGesture mouseGesture2 = value as MouseGesture;
				if (mouseGesture2 == null)
				{
					throw new ArgumentException(SR.Get("InputBinding_ExpectedInputGesture", new object[]
					{
						typeof(MouseGesture)
					}));
				}
				base.Gesture = mouseGesture2;
				this.SynchronizePropertiesFromGesture(mouseGesture2);
				if (mouseGesture != mouseGesture2)
				{
					if (mouseGesture != null)
					{
						mouseGesture.PropertyChanged -= this.OnMouseGesturePropertyChanged;
					}
					mouseGesture2.PropertyChanged += this.OnMouseGesturePropertyChanged;
					return;
				}
			}
		}

		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x06003407 RID: 13319 RVA: 0x00137FD0 File Offset: 0x001365D0
		// (set) Token: 0x06003408 RID: 13320 RVA: 0x00137FE2 File Offset: 0x001365E2
		public MouseAction MouseAction
		{
			get
			{
				return (MouseAction)base.GetValue(MouseBinding.MouseActionProperty);
			}
			set
			{
				base.SetValue(MouseBinding.MouseActionProperty, value);
			}
		}

		// Token: 0x06003409 RID: 13321 RVA: 0x00137FF5 File Offset: 0x001365F5
		private static void OnMouseActionPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((MouseBinding)d).SynchronizeGestureFromProperties((MouseAction)e.NewValue);
		}

		// Token: 0x0600340A RID: 13322 RVA: 0x0013800E File Offset: 0x0013660E
		protected override Freezable CreateInstanceCore()
		{
			return new MouseBinding();
		}

		// Token: 0x0600340B RID: 13323 RVA: 0x00138015 File Offset: 0x00136615
		protected override void CloneCore(Freezable sourceFreezable)
		{
			base.CloneCore(sourceFreezable);
			this.CloneGesture();
		}

		// Token: 0x0600340C RID: 13324 RVA: 0x00138024 File Offset: 0x00136624
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			base.CloneCurrentValueCore(sourceFreezable);
			this.CloneGesture();
		}

		// Token: 0x0600340D RID: 13325 RVA: 0x00138033 File Offset: 0x00136633
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			base.GetAsFrozenCore(sourceFreezable);
			this.CloneGesture();
		}

		// Token: 0x0600340E RID: 13326 RVA: 0x00138042 File Offset: 0x00136642
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			this.CloneGesture();
		}

		// Token: 0x0600340F RID: 13327 RVA: 0x00138054 File Offset: 0x00136654
		private void SynchronizePropertiesFromGesture(MouseGesture mouseGesture)
		{
			if (!this._settingGesture)
			{
				this._settingGesture = true;
				try
				{
					this.MouseAction = mouseGesture.MouseAction;
				}
				finally
				{
					this._settingGesture = false;
				}
			}
		}

		// Token: 0x06003410 RID: 13328 RVA: 0x00138098 File Offset: 0x00136698
		private void SynchronizeGestureFromProperties(MouseAction mouseAction)
		{
			if (!this._settingGesture)
			{
				this._settingGesture = true;
				try
				{
					if (this.Gesture == null)
					{
						this.Gesture = new MouseGesture(mouseAction);
					}
					else
					{
						((MouseGesture)this.Gesture).MouseAction = mouseAction;
					}
				}
				finally
				{
					this._settingGesture = false;
				}
			}
		}

		// Token: 0x06003411 RID: 13329 RVA: 0x001380F8 File Offset: 0x001366F8
		private void OnMouseGesturePropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			if (string.Compare(e.PropertyName, "MouseAction", StringComparison.Ordinal) == 0)
			{
				MouseGesture mouseGesture = this.Gesture as MouseGesture;
				if (mouseGesture != null)
				{
					this.SynchronizePropertiesFromGesture(mouseGesture);
				}
			}
		}

		// Token: 0x06003412 RID: 13330 RVA: 0x00138130 File Offset: 0x00136730
		private void CloneGesture()
		{
			MouseGesture mouseGesture = this.Gesture as MouseGesture;
			if (mouseGesture != null)
			{
				mouseGesture.PropertyChanged += this.OnMouseGesturePropertyChanged;
			}
		}

		// Token: 0x040021D8 RID: 8664
		public static readonly DependencyProperty MouseActionProperty = DependencyProperty.Register("MouseAction", typeof(MouseAction), typeof(MouseBinding), new UIPropertyMetadata(MouseAction.None, new PropertyChangedCallback(MouseBinding.OnMouseActionPropertyChanged)));

		// Token: 0x040021D9 RID: 8665
		private bool _settingGesture;
	}
}
