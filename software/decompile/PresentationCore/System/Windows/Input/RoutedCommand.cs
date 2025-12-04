using System;
using System.ComponentModel;
using System.Windows.Markup;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x020000C8 RID: 200
	[TypeConverter("System.Windows.Input.CommandConverter, PresentationFramework, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35, Custom=null")]
	[ValueSerializer("System.Windows.Input.CommandValueSerializer, PresentationFramework, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35, Custom=null")]
	public class RoutedCommand : ICommand
	{
		// Token: 0x0600042C RID: 1068 RVA: 0x0008F9AA File Offset: 0x0008DFAA
		public RoutedCommand()
		{
			this._name = string.Empty;
			this._ownerType = null;
			this._inputGestureCollection = null;
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x0008F9CB File Offset: 0x0008DFCB
		public RoutedCommand(string name, Type ownerType) : this(name, ownerType, null)
		{
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x0008F9D8 File Offset: 0x0008DFD8
		public RoutedCommand(string name, Type ownerType, InputGestureCollection inputGestures)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length == 0)
			{
				throw new ArgumentException(SR.Get("StringEmpty"), "name");
			}
			if (ownerType == null)
			{
				throw new ArgumentNullException("ownerType");
			}
			this._name = name;
			this._ownerType = ownerType;
			this._inputGestureCollection = inputGestures;
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0008FA3F File Offset: 0x0008E03F
		internal RoutedCommand(string name, Type ownerType, byte commandId) : this(name, ownerType, null)
		{
			this._commandId = commandId;
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0008FA51 File Offset: 0x0008E051
		void ICommand.Execute(object parameter)
		{
			this.Execute(parameter, RoutedCommand.FilterInputElement(Keyboard.FocusedElement));
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0008FA64 File Offset: 0x0008E064
		bool ICommand.CanExecute(object parameter)
		{
			bool flag;
			return this.CanExecuteImpl(parameter, RoutedCommand.FilterInputElement(Keyboard.FocusedElement), false, out flag);
		}

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000432 RID: 1074 RVA: 0x0008FA85 File Offset: 0x0008E085
		// (remove) Token: 0x06000433 RID: 1075 RVA: 0x0008FA8D File Offset: 0x0008E08D
		public event EventHandler CanExecuteChanged
		{
			add
			{
				CommandManager.RequerySuggested += value;
			}
			remove
			{
				CommandManager.RequerySuggested -= value;
			}
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0008FA98 File Offset: 0x0008E098
		public void Execute(object parameter, IInputElement target)
		{
			if (target != null && !InputElement.IsValid(target))
			{
				throw new InvalidOperationException(SR.Get("Invalid_IInputElement", new object[]
				{
					target.GetType()
				}));
			}
			if (target == null)
			{
				target = RoutedCommand.FilterInputElement(Keyboard.FocusedElement);
			}
			this.ExecuteImpl(parameter, target, false);
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x0008FAE8 File Offset: 0x0008E0E8
		public bool CanExecute(object parameter, IInputElement target)
		{
			bool flag;
			return this.CriticalCanExecute(parameter, target, false, out flag);
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x0008FB00 File Offset: 0x0008E100
		internal bool CriticalCanExecute(object parameter, IInputElement target, bool trusted, out bool continueRouting)
		{
			if (target != null && !InputElement.IsValid(target))
			{
				throw new InvalidOperationException(SR.Get("Invalid_IInputElement", new object[]
				{
					target.GetType()
				}));
			}
			if (target == null)
			{
				target = RoutedCommand.FilterInputElement(Keyboard.FocusedElement);
			}
			return this.CanExecuteImpl(parameter, target, trusted, out continueRouting);
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x0008FB51 File Offset: 0x0008E151
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000438 RID: 1080 RVA: 0x0008FB59 File Offset: 0x0008E159
		public Type OwnerType
		{
			get
			{
				return this._ownerType;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x0008FB61 File Offset: 0x0008E161
		internal byte CommandId
		{
			get
			{
				return this._commandId;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600043A RID: 1082 RVA: 0x0008FB69 File Offset: 0x0008E169
		public InputGestureCollection InputGestures
		{
			get
			{
				if (this.InputGesturesInternal == null)
				{
					this._inputGestureCollection = new InputGestureCollection();
				}
				return this._inputGestureCollection;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x0008FB84 File Offset: 0x0008E184
		internal InputGestureCollection InputGesturesInternal
		{
			get
			{
				if (this._inputGestureCollection == null && this.AreInputGesturesDelayLoaded)
				{
					this._inputGestureCollection = this.GetInputGestures();
					this.AreInputGesturesDelayLoaded = false;
				}
				return this._inputGestureCollection;
			}
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x0008FBB0 File Offset: 0x0008E1B0
		private InputGestureCollection GetInputGestures()
		{
			if (this.OwnerType == typeof(ApplicationCommands))
			{
				return ApplicationCommands.LoadDefaultGestureFromResource(this._commandId);
			}
			if (this.OwnerType == typeof(NavigationCommands))
			{
				return NavigationCommands.LoadDefaultGestureFromResource(this._commandId);
			}
			if (this.OwnerType == typeof(MediaCommands))
			{
				return MediaCommands.LoadDefaultGestureFromResource(this._commandId);
			}
			if (this.OwnerType == typeof(ComponentCommands))
			{
				return ComponentCommands.LoadDefaultGestureFromResource(this._commandId);
			}
			return new InputGestureCollection();
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x0008FC4E File Offset: 0x0008E24E
		// (set) Token: 0x0600043E RID: 1086 RVA: 0x0008FC57 File Offset: 0x0008E257
		internal bool IsBlockedByRM
		{
			get
			{
				return this.ReadPrivateFlag(RoutedCommand.PrivateFlags.IsBlockedByRM);
			}
			set
			{
				this.WritePrivateFlag(RoutedCommand.PrivateFlags.IsBlockedByRM, value);
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x0008FC61 File Offset: 0x0008E261
		// (set) Token: 0x06000440 RID: 1088 RVA: 0x0008FC6A File Offset: 0x0008E26A
		internal bool AreInputGesturesDelayLoaded
		{
			get
			{
				return this.ReadPrivateFlag(RoutedCommand.PrivateFlags.AreInputGesturesDelayLoaded);
			}
			set
			{
				this.WritePrivateFlag(RoutedCommand.PrivateFlags.AreInputGesturesDelayLoaded, value);
			}
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x0008FC74 File Offset: 0x0008E274
		private static IInputElement FilterInputElement(IInputElement elem)
		{
			if (elem != null && InputElement.IsValid(elem))
			{
				return elem;
			}
			return null;
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x0008FC84 File Offset: 0x0008E284
		private bool CanExecuteImpl(object parameter, IInputElement target, bool trusted, out bool continueRouting)
		{
			if (target != null && !this.IsBlockedByRM)
			{
				CanExecuteRoutedEventArgs canExecuteRoutedEventArgs = new CanExecuteRoutedEventArgs(this, parameter);
				canExecuteRoutedEventArgs.RoutedEvent = CommandManager.PreviewCanExecuteEvent;
				this.CriticalCanExecuteWrapper(parameter, target, trusted, canExecuteRoutedEventArgs);
				if (!canExecuteRoutedEventArgs.Handled)
				{
					canExecuteRoutedEventArgs.RoutedEvent = CommandManager.CanExecuteEvent;
					this.CriticalCanExecuteWrapper(parameter, target, trusted, canExecuteRoutedEventArgs);
				}
				continueRouting = canExecuteRoutedEventArgs.ContinueRouting;
				return canExecuteRoutedEventArgs.CanExecute;
			}
			continueRouting = false;
			return false;
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x0008FCEC File Offset: 0x0008E2EC
		private void CriticalCanExecuteWrapper(object parameter, IInputElement target, bool trusted, CanExecuteRoutedEventArgs args)
		{
			DependencyObject dependencyObject = (DependencyObject)target;
			if (InputElement.IsUIElement(dependencyObject))
			{
				((UIElement)dependencyObject).RaiseEvent(args, trusted);
				return;
			}
			if (InputElement.IsContentElement(dependencyObject))
			{
				((ContentElement)dependencyObject).RaiseEvent(args, trusted);
				return;
			}
			if (InputElement.IsUIElement3D(dependencyObject))
			{
				((UIElement3D)dependencyObject).RaiseEvent(args, trusted);
			}
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x0008FD44 File Offset: 0x0008E344
		internal bool ExecuteCore(object parameter, IInputElement target, bool userInitiated)
		{
			if (target == null)
			{
				target = RoutedCommand.FilterInputElement(Keyboard.FocusedElement);
			}
			return this.ExecuteImpl(parameter, target, userInitiated);
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x0008FD60 File Offset: 0x0008E360
		private bool ExecuteImpl(object parameter, IInputElement target, bool userInitiated)
		{
			if (target != null && !this.IsBlockedByRM)
			{
				UIElement uielement = target as UIElement;
				ContentElement contentElement = null;
				UIElement3D uielement3D = null;
				ExecutedRoutedEventArgs executedRoutedEventArgs = new ExecutedRoutedEventArgs(this, parameter);
				executedRoutedEventArgs.RoutedEvent = CommandManager.PreviewExecutedEvent;
				if (uielement != null)
				{
					uielement.RaiseEvent(executedRoutedEventArgs, userInitiated);
				}
				else
				{
					contentElement = (target as ContentElement);
					if (contentElement != null)
					{
						contentElement.RaiseEvent(executedRoutedEventArgs, userInitiated);
					}
					else
					{
						uielement3D = (target as UIElement3D);
						if (uielement3D != null)
						{
							uielement3D.RaiseEvent(executedRoutedEventArgs, userInitiated);
						}
					}
				}
				if (!executedRoutedEventArgs.Handled)
				{
					executedRoutedEventArgs.RoutedEvent = CommandManager.ExecutedEvent;
					if (uielement != null)
					{
						uielement.RaiseEvent(executedRoutedEventArgs, userInitiated);
					}
					else if (contentElement != null)
					{
						contentElement.RaiseEvent(executedRoutedEventArgs, userInitiated);
					}
					else if (uielement3D != null)
					{
						uielement3D.RaiseEvent(executedRoutedEventArgs, userInitiated);
					}
				}
				return executedRoutedEventArgs.Handled;
			}
			return false;
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x0008FE0F File Offset: 0x0008E40F
		private void WritePrivateFlag(RoutedCommand.PrivateFlags bit, bool value)
		{
			if (value)
			{
				this._flags.Value = (this._flags.Value | bit);
				return;
			}
			this._flags.Value = (this._flags.Value & ~bit);
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x0008FE3D File Offset: 0x0008E43D
		private bool ReadPrivateFlag(RoutedCommand.PrivateFlags bit)
		{
			return (this._flags.Value & bit) > (RoutedCommand.PrivateFlags)0;
		}

		// Token: 0x040004C4 RID: 1220
		private string _name;

		// Token: 0x040004C5 RID: 1221
		private SecurityCriticalDataForSet<RoutedCommand.PrivateFlags> _flags;

		// Token: 0x040004C6 RID: 1222
		private Type _ownerType;

		// Token: 0x040004C7 RID: 1223
		private InputGestureCollection _inputGestureCollection;

		// Token: 0x040004C8 RID: 1224
		private byte _commandId;

		// Token: 0x020004FD RID: 1277
		private enum PrivateFlags : byte
		{
			// Token: 0x040021F1 RID: 8689
			IsBlockedByRM = 1,
			// Token: 0x040021F2 RID: 8690
			AreInputGesturesDelayLoaded
		}
	}
}
