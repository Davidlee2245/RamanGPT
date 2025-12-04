using System;
using System.ComponentModel;
using System.Windows.Markup;

namespace System.Windows.Input
{
	// Token: 0x020004F9 RID: 1273
	[ValueSerializer(typeof(MouseGestureValueSerializer))]
	[TypeConverter(typeof(MouseGestureConverter))]
	public class MouseGesture : InputGesture
	{
		// Token: 0x06003414 RID: 13332 RVA: 0x0013819A File Offset: 0x0013679A
		public MouseGesture()
		{
		}

		// Token: 0x06003415 RID: 13333 RVA: 0x001381A2 File Offset: 0x001367A2
		public MouseGesture(MouseAction mouseAction) : this(mouseAction, ModifierKeys.None)
		{
		}

		// Token: 0x06003416 RID: 13334 RVA: 0x001381AC File Offset: 0x001367AC
		public MouseGesture(MouseAction mouseAction, ModifierKeys modifiers)
		{
			if (!MouseGesture.IsDefinedMouseAction(mouseAction))
			{
				throw new InvalidEnumArgumentException("mouseAction", (int)mouseAction, typeof(MouseAction));
			}
			if (!ModifierKeysConverter.IsDefinedModifierKeys(modifiers))
			{
				throw new InvalidEnumArgumentException("modifiers", (int)modifiers, typeof(ModifierKeys));
			}
			this._modifiers = modifiers;
			this._mouseAction = mouseAction;
		}

		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x06003417 RID: 13335 RVA: 0x00138209 File Offset: 0x00136809
		// (set) Token: 0x06003418 RID: 13336 RVA: 0x00138211 File Offset: 0x00136811
		public MouseAction MouseAction
		{
			get
			{
				return this._mouseAction;
			}
			set
			{
				if (!MouseGesture.IsDefinedMouseAction(value))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(MouseAction));
				}
				if (this._mouseAction != value)
				{
					this._mouseAction = value;
					this.OnPropertyChanged("MouseAction");
				}
			}
		}

		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x06003419 RID: 13337 RVA: 0x0013824C File Offset: 0x0013684C
		// (set) Token: 0x0600341A RID: 13338 RVA: 0x00138254 File Offset: 0x00136854
		public ModifierKeys Modifiers
		{
			get
			{
				return this._modifiers;
			}
			set
			{
				if (!ModifierKeysConverter.IsDefinedModifierKeys(value))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(ModifierKeys));
				}
				if (this._modifiers != value)
				{
					this._modifiers = value;
					this.OnPropertyChanged("Modifiers");
				}
			}
		}

		// Token: 0x0600341B RID: 13339 RVA: 0x00138290 File Offset: 0x00136890
		public override bool Matches(object targetElement, InputEventArgs inputEventArgs)
		{
			MouseAction mouseAction = MouseGesture.GetMouseAction(inputEventArgs);
			return mouseAction != MouseAction.None && this.MouseAction == mouseAction && this.Modifiers == Keyboard.Modifiers;
		}

		// Token: 0x0600341C RID: 13340 RVA: 0x00137E89 File Offset: 0x00136489
		internal static bool IsDefinedMouseAction(MouseAction mouseAction)
		{
			return mouseAction >= MouseAction.None && mouseAction <= MouseAction.MiddleDoubleClick;
		}

		// Token: 0x1400018E RID: 398
		// (add) Token: 0x0600341D RID: 13341 RVA: 0x001382C4 File Offset: 0x001368C4
		// (remove) Token: 0x0600341E RID: 13342 RVA: 0x001382FC File Offset: 0x001368FC
		internal event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x0600341F RID: 13343 RVA: 0x00138331 File Offset: 0x00136931
		internal virtual void OnPropertyChanged(string propertyName)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
			}
		}

		// Token: 0x06003420 RID: 13344 RVA: 0x00138350 File Offset: 0x00136950
		internal static MouseAction GetMouseAction(InputEventArgs inputArgs)
		{
			MouseAction result = MouseAction.None;
			if (inputArgs is MouseEventArgs)
			{
				if (inputArgs is MouseWheelEventArgs)
				{
					result = MouseAction.WheelClick;
				}
				else
				{
					MouseButtonEventArgs mouseButtonEventArgs = inputArgs as MouseButtonEventArgs;
					switch (mouseButtonEventArgs.ChangedButton)
					{
					case MouseButton.Left:
						if (mouseButtonEventArgs.ClickCount == 2)
						{
							result = MouseAction.LeftDoubleClick;
						}
						else if (mouseButtonEventArgs.ClickCount == 1)
						{
							result = MouseAction.LeftClick;
						}
						break;
					case MouseButton.Middle:
						if (mouseButtonEventArgs.ClickCount == 2)
						{
							result = MouseAction.MiddleDoubleClick;
						}
						else if (mouseButtonEventArgs.ClickCount == 1)
						{
							result = MouseAction.MiddleClick;
						}
						break;
					case MouseButton.Right:
						if (mouseButtonEventArgs.ClickCount == 2)
						{
							result = MouseAction.RightDoubleClick;
						}
						else if (mouseButtonEventArgs.ClickCount == 1)
						{
							result = MouseAction.RightClick;
						}
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x040021DB RID: 8667
		private MouseAction _mouseAction;

		// Token: 0x040021DC RID: 8668
		private ModifierKeys _modifiers;
	}
}
