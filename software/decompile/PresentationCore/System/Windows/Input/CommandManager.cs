using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Windows.Threading;

namespace System.Windows.Input
{
	// Token: 0x020003DF RID: 991
	public sealed class CommandManager
	{
		// Token: 0x14000170 RID: 368
		// (add) Token: 0x0600295E RID: 10590 RVA: 0x00115948 File Offset: 0x00113F48
		// (remove) Token: 0x0600295F RID: 10591 RVA: 0x00115951 File Offset: 0x00113F51
		public static event EventHandler RequerySuggested
		{
			add
			{
				CommandManager.RequerySuggestedEventManager.AddHandler(null, value);
			}
			remove
			{
				CommandManager.RequerySuggestedEventManager.RemoveHandler(null, value);
			}
		}

		// Token: 0x06002960 RID: 10592 RVA: 0x0011595A File Offset: 0x00113F5A
		public static void AddPreviewExecutedHandler(UIElement element, ExecutedRoutedEventHandler handler)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			element.AddHandler(CommandManager.PreviewExecutedEvent, handler);
		}

		// Token: 0x06002961 RID: 10593 RVA: 0x00115984 File Offset: 0x00113F84
		public static void RemovePreviewExecutedHandler(UIElement element, ExecutedRoutedEventHandler handler)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			element.RemoveHandler(CommandManager.PreviewExecutedEvent, handler);
		}

		// Token: 0x06002962 RID: 10594 RVA: 0x001159AE File Offset: 0x00113FAE
		public static void AddExecutedHandler(UIElement element, ExecutedRoutedEventHandler handler)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			element.AddHandler(CommandManager.ExecutedEvent, handler);
		}

		// Token: 0x06002963 RID: 10595 RVA: 0x001159D8 File Offset: 0x00113FD8
		public static void RemoveExecutedHandler(UIElement element, ExecutedRoutedEventHandler handler)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			element.RemoveHandler(CommandManager.ExecutedEvent, handler);
		}

		// Token: 0x06002964 RID: 10596 RVA: 0x00115A02 File Offset: 0x00114002
		public static void AddPreviewCanExecuteHandler(UIElement element, CanExecuteRoutedEventHandler handler)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			element.AddHandler(CommandManager.PreviewCanExecuteEvent, handler);
		}

		// Token: 0x06002965 RID: 10597 RVA: 0x00115A2C File Offset: 0x0011402C
		public static void RemovePreviewCanExecuteHandler(UIElement element, CanExecuteRoutedEventHandler handler)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			element.RemoveHandler(CommandManager.PreviewCanExecuteEvent, handler);
		}

		// Token: 0x06002966 RID: 10598 RVA: 0x00115A56 File Offset: 0x00114056
		public static void AddCanExecuteHandler(UIElement element, CanExecuteRoutedEventHandler handler)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			element.AddHandler(CommandManager.CanExecuteEvent, handler);
		}

		// Token: 0x06002967 RID: 10599 RVA: 0x00115A80 File Offset: 0x00114080
		public static void RemoveCanExecuteHandler(UIElement element, CanExecuteRoutedEventHandler handler)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			element.RemoveHandler(CommandManager.CanExecuteEvent, handler);
		}

		// Token: 0x06002968 RID: 10600 RVA: 0x00115AAC File Offset: 0x001140AC
		public static void RegisterClassInputBinding(Type type, InputBinding inputBinding)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (inputBinding == null)
			{
				throw new ArgumentNullException("inputBinding");
			}
			object syncRoot = CommandManager._classInputBindings.SyncRoot;
			lock (syncRoot)
			{
				InputBindingCollection inputBindingCollection = CommandManager._classInputBindings[type] as InputBindingCollection;
				if (inputBindingCollection == null)
				{
					inputBindingCollection = new InputBindingCollection();
					CommandManager._classInputBindings[type] = inputBindingCollection;
				}
				inputBindingCollection.Add(inputBinding);
				if (!inputBinding.IsFrozen)
				{
					inputBinding.Freeze();
				}
			}
		}

		// Token: 0x06002969 RID: 10601 RVA: 0x00115B48 File Offset: 0x00114148
		public static void RegisterClassCommandBinding(Type type, CommandBinding commandBinding)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (commandBinding == null)
			{
				throw new ArgumentNullException("commandBinding");
			}
			object syncRoot = CommandManager._classCommandBindings.SyncRoot;
			lock (syncRoot)
			{
				CommandBindingCollection commandBindingCollection = CommandManager._classCommandBindings[type] as CommandBindingCollection;
				if (commandBindingCollection == null)
				{
					commandBindingCollection = new CommandBindingCollection();
					CommandManager._classCommandBindings[type] = commandBindingCollection;
				}
				commandBindingCollection.Add(commandBinding);
			}
		}

		// Token: 0x0600296A RID: 10602 RVA: 0x00115BD8 File Offset: 0x001141D8
		public static void InvalidateRequerySuggested()
		{
			CommandManager.Current.RaiseRequerySuggested();
		}

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x0600296B RID: 10603 RVA: 0x00115BE4 File Offset: 0x001141E4
		private static CommandManager Current
		{
			get
			{
				if (CommandManager._commandManager == null)
				{
					CommandManager._commandManager = new CommandManager();
				}
				return CommandManager._commandManager;
			}
		}

		// Token: 0x0600296C RID: 10604 RVA: 0x00115BFC File Offset: 0x001141FC
		internal static void TranslateInput(IInputElement targetElement, InputEventArgs inputEventArgs)
		{
			if (targetElement == null || inputEventArgs == null)
			{
				return;
			}
			ICommand command = null;
			IInputElement inputElement = null;
			object parameter = null;
			DependencyObject o = targetElement as DependencyObject;
			bool flag = InputElement.IsUIElement(o);
			bool flag2 = !flag && InputElement.IsContentElement(o);
			bool flag3 = !flag && !flag2 && InputElement.IsUIElement3D(o);
			InputBindingCollection inputBindingCollection = null;
			if (flag)
			{
				inputBindingCollection = ((UIElement)targetElement).InputBindingsInternal;
			}
			else if (flag2)
			{
				inputBindingCollection = ((ContentElement)targetElement).InputBindingsInternal;
			}
			else if (flag3)
			{
				inputBindingCollection = ((UIElement3D)targetElement).InputBindingsInternal;
			}
			if (inputBindingCollection != null)
			{
				InputBinding inputBinding = inputBindingCollection.FindMatch(targetElement, inputEventArgs);
				if (inputBinding != null)
				{
					command = inputBinding.Command;
					inputElement = inputBinding.CommandTarget;
					parameter = inputBinding.CommandParameter;
				}
			}
			if (command == null)
			{
				object syncRoot = CommandManager._classInputBindings.SyncRoot;
				lock (syncRoot)
				{
					Type type = targetElement.GetType();
					while (type != null)
					{
						InputBindingCollection inputBindingCollection2 = CommandManager._classInputBindings[type] as InputBindingCollection;
						if (inputBindingCollection2 != null)
						{
							InputBinding inputBinding2 = inputBindingCollection2.FindMatch(targetElement, inputEventArgs);
							if (inputBinding2 != null)
							{
								command = inputBinding2.Command;
								inputElement = inputBinding2.CommandTarget;
								parameter = inputBinding2.CommandParameter;
								break;
							}
						}
						type = type.BaseType;
					}
				}
			}
			if (command == null)
			{
				CommandBindingCollection commandBindingCollection = null;
				if (flag)
				{
					commandBindingCollection = ((UIElement)targetElement).CommandBindingsInternal;
				}
				else if (flag2)
				{
					commandBindingCollection = ((ContentElement)targetElement).CommandBindingsInternal;
				}
				else if (flag3)
				{
					commandBindingCollection = ((UIElement3D)targetElement).CommandBindingsInternal;
				}
				if (commandBindingCollection != null)
				{
					command = commandBindingCollection.FindMatch(targetElement, inputEventArgs);
				}
			}
			if (command == null)
			{
				object syncRoot = CommandManager._classCommandBindings.SyncRoot;
				lock (syncRoot)
				{
					Type type2 = targetElement.GetType();
					while (type2 != null)
					{
						CommandBindingCollection commandBindingCollection2 = CommandManager._classCommandBindings[type2] as CommandBindingCollection;
						if (commandBindingCollection2 != null)
						{
							command = commandBindingCollection2.FindMatch(targetElement, inputEventArgs);
							if (command != null)
							{
								break;
							}
						}
						type2 = type2.BaseType;
					}
				}
			}
			if (command != null && command != ApplicationCommands.NotACommand)
			{
				if (inputElement == null)
				{
					inputElement = targetElement;
				}
				bool flag5 = false;
				RoutedCommand routedCommand = command as RoutedCommand;
				if (routedCommand != null)
				{
					if (routedCommand.CriticalCanExecute(parameter, inputElement, inputEventArgs.UserInitiated, out flag5))
					{
						flag5 = false;
						CommandManager.ExecuteCommand(routedCommand, parameter, inputElement, inputEventArgs);
					}
				}
				else if (command.CanExecute(parameter))
				{
					command.Execute(parameter);
				}
				inputEventArgs.Handled = !flag5;
			}
		}

		// Token: 0x0600296D RID: 10605 RVA: 0x00115E68 File Offset: 0x00114468
		private static bool ExecuteCommand(RoutedCommand routedCommand, object parameter, IInputElement target, InputEventArgs inputEventArgs)
		{
			return routedCommand.ExecuteCore(parameter, target, inputEventArgs.UserInitiated);
		}

		// Token: 0x0600296E RID: 10606 RVA: 0x00115E78 File Offset: 0x00114478
		internal static void OnCanExecute(object sender, CanExecuteRoutedEventArgs e)
		{
			if (sender != null && e != null && e.Command != null)
			{
				CommandManager.FindCommandBinding(sender, e, e.Command, false);
				if (!e.Handled && e.RoutedEvent == CommandManager.CanExecuteEvent)
				{
					DependencyObject dependencyObject = sender as DependencyObject;
					if (dependencyObject != null && FocusManager.GetIsFocusScope(dependencyObject))
					{
						IInputElement parentScopeFocusedElement = CommandManager.GetParentScopeFocusedElement(dependencyObject);
						if (parentScopeFocusedElement != null)
						{
							CommandManager.TransferEvent(parentScopeFocusedElement, e);
						}
					}
				}
			}
		}

		// Token: 0x0600296F RID: 10607 RVA: 0x00115ED9 File Offset: 0x001144D9
		private static bool CanExecuteCommandBinding(object sender, CanExecuteRoutedEventArgs e, CommandBinding commandBinding)
		{
			commandBinding.OnCanExecute(sender, e);
			return e.CanExecute || e.Handled;
		}

		// Token: 0x06002970 RID: 10608 RVA: 0x00115EF4 File Offset: 0x001144F4
		internal static void OnExecuted(object sender, ExecutedRoutedEventArgs e)
		{
			if (sender != null && e != null && e.Command != null)
			{
				CommandManager.FindCommandBinding(sender, e, e.Command, true);
				if (!e.Handled && e.RoutedEvent == CommandManager.ExecutedEvent)
				{
					DependencyObject dependencyObject = sender as DependencyObject;
					if (dependencyObject != null && FocusManager.GetIsFocusScope(dependencyObject))
					{
						IInputElement parentScopeFocusedElement = CommandManager.GetParentScopeFocusedElement(dependencyObject);
						if (parentScopeFocusedElement != null)
						{
							CommandManager.TransferEvent(parentScopeFocusedElement, e);
						}
					}
				}
			}
		}

		// Token: 0x06002971 RID: 10609 RVA: 0x00115F55 File Offset: 0x00114555
		private static bool ExecuteCommandBinding(object sender, ExecutedRoutedEventArgs e, CommandBinding commandBinding)
		{
			commandBinding.OnExecuted(sender, e);
			return e.Handled;
		}

		// Token: 0x06002972 RID: 10610 RVA: 0x00115F68 File Offset: 0x00114568
		internal static void OnCommandDevice(object sender, CommandDeviceEventArgs e)
		{
			if (sender != null && e != null && e.Command != null)
			{
				CanExecuteRoutedEventArgs canExecuteRoutedEventArgs = new CanExecuteRoutedEventArgs(e.Command, null);
				canExecuteRoutedEventArgs.RoutedEvent = CommandManager.CanExecuteEvent;
				canExecuteRoutedEventArgs.Source = sender;
				CommandManager.OnCanExecute(sender, canExecuteRoutedEventArgs);
				if (canExecuteRoutedEventArgs.CanExecute)
				{
					ExecutedRoutedEventArgs executedRoutedEventArgs = new ExecutedRoutedEventArgs(e.Command, null);
					executedRoutedEventArgs.RoutedEvent = CommandManager.ExecutedEvent;
					executedRoutedEventArgs.Source = sender;
					CommandManager.OnExecuted(sender, executedRoutedEventArgs);
					if (executedRoutedEventArgs.Handled)
					{
						e.Handled = true;
					}
				}
			}
		}

		// Token: 0x06002973 RID: 10611 RVA: 0x00115FE8 File Offset: 0x001145E8
		private static void FindCommandBinding(object sender, RoutedEventArgs e, ICommand command, bool execute)
		{
			CommandBindingCollection commandBindingCollection = null;
			DependencyObject dependencyObject = sender as DependencyObject;
			if (InputElement.IsUIElement(dependencyObject))
			{
				commandBindingCollection = ((UIElement)dependencyObject).CommandBindingsInternal;
			}
			else if (InputElement.IsContentElement(dependencyObject))
			{
				commandBindingCollection = ((ContentElement)dependencyObject).CommandBindingsInternal;
			}
			else if (InputElement.IsUIElement3D(dependencyObject))
			{
				commandBindingCollection = ((UIElement3D)dependencyObject).CommandBindingsInternal;
			}
			if (commandBindingCollection != null)
			{
				CommandManager.FindCommandBinding(commandBindingCollection, sender, e, command, execute);
			}
			Tuple<Type, CommandBinding> tuple = null;
			List<Tuple<Type, CommandBinding>> list = null;
			object syncRoot = CommandManager._classCommandBindings.SyncRoot;
			lock (syncRoot)
			{
				Type type = sender.GetType();
				while (type != null)
				{
					CommandBindingCollection commandBindingCollection2 = CommandManager._classCommandBindings[type] as CommandBindingCollection;
					if (commandBindingCollection2 != null)
					{
						int num = 0;
						for (;;)
						{
							CommandBinding commandBinding = commandBindingCollection2.FindMatch(command, ref num);
							if (commandBinding == null)
							{
								break;
							}
							if (tuple == null)
							{
								tuple = new Tuple<Type, CommandBinding>(type, commandBinding);
							}
							else
							{
								if (list == null)
								{
									list = new List<Tuple<Type, CommandBinding>>();
									list.Add(tuple);
								}
								list.Add(new Tuple<Type, CommandBinding>(type, commandBinding));
							}
						}
					}
					type = type.BaseType;
				}
			}
			if (list != null)
			{
				ExecutedRoutedEventArgs e2 = execute ? ((ExecutedRoutedEventArgs)e) : null;
				CanExecuteRoutedEventArgs e3 = execute ? null : ((CanExecuteRoutedEventArgs)e);
				for (int i = 0; i < list.Count; i++)
				{
					if ((execute && CommandManager.ExecuteCommandBinding(sender, e2, list[i].Item2)) || (!execute && CommandManager.CanExecuteCommandBinding(sender, e3, list[i].Item2)))
					{
						Type item = list[i].Item1;
						while (++i < list.Count && list[i].Item1 == item)
						{
						}
						i--;
					}
				}
				return;
			}
			if (tuple != null)
			{
				if (execute)
				{
					CommandManager.ExecuteCommandBinding(sender, (ExecutedRoutedEventArgs)e, tuple.Item2);
					return;
				}
				CommandManager.CanExecuteCommandBinding(sender, (CanExecuteRoutedEventArgs)e, tuple.Item2);
			}
		}

		// Token: 0x06002974 RID: 10612 RVA: 0x001161D0 File Offset: 0x001147D0
		private static void FindCommandBinding(CommandBindingCollection commandBindings, object sender, RoutedEventArgs e, ICommand command, bool execute)
		{
			int num = 0;
			CommandBinding commandBinding;
			do
			{
				commandBinding = commandBindings.FindMatch(command, ref num);
			}
			while (commandBinding != null && (!execute || !CommandManager.ExecuteCommandBinding(sender, (ExecutedRoutedEventArgs)e, commandBinding)) && (execute || !CommandManager.CanExecuteCommandBinding(sender, (CanExecuteRoutedEventArgs)e, commandBinding)));
		}

		// Token: 0x06002975 RID: 10613 RVA: 0x00116214 File Offset: 0x00114814
		private static void TransferEvent(IInputElement newSource, CanExecuteRoutedEventArgs e)
		{
			RoutedCommand routedCommand = e.Command as RoutedCommand;
			if (routedCommand != null)
			{
				try
				{
					e.CanExecute = routedCommand.CanExecute(e.Parameter, newSource);
				}
				finally
				{
					e.Handled = true;
				}
			}
		}

		// Token: 0x06002976 RID: 10614 RVA: 0x00116260 File Offset: 0x00114860
		private static void TransferEvent(IInputElement newSource, ExecutedRoutedEventArgs e)
		{
			RoutedCommand routedCommand = e.Command as RoutedCommand;
			if (routedCommand != null)
			{
				try
				{
					routedCommand.ExecuteCore(e.Parameter, newSource, e.UserInitiated);
				}
				finally
				{
					e.Handled = true;
				}
			}
		}

		// Token: 0x06002977 RID: 10615 RVA: 0x001162AC File Offset: 0x001148AC
		private static IInputElement GetParentScopeFocusedElement(DependencyObject childScope)
		{
			DependencyObject parentScope = CommandManager.GetParentScope(childScope);
			if (parentScope != null)
			{
				IInputElement focusedElement = FocusManager.GetFocusedElement(parentScope);
				if (focusedElement != null && !CommandManager.ContainsElement(childScope, focusedElement as DependencyObject))
				{
					return focusedElement;
				}
			}
			return null;
		}

		// Token: 0x06002978 RID: 10616 RVA: 0x001162E0 File Offset: 0x001148E0
		private static DependencyObject GetParentScope(DependencyObject childScope)
		{
			DependencyObject dependencyObject = null;
			UIElement uielement = childScope as UIElement;
			ContentElement contentElement = (uielement == null) ? (childScope as ContentElement) : null;
			UIElement3D uielement3D = (uielement == null && contentElement == null) ? (childScope as UIElement3D) : null;
			if (uielement != null)
			{
				dependencyObject = uielement.GetUIParent(true);
			}
			else if (contentElement != null)
			{
				dependencyObject = contentElement.GetUIParent(true);
			}
			else if (uielement3D != null)
			{
				dependencyObject = uielement3D.GetUIParent(true);
			}
			if (dependencyObject != null)
			{
				return FocusManager.GetFocusScope(dependencyObject);
			}
			return null;
		}

		// Token: 0x06002979 RID: 10617 RVA: 0x00116344 File Offset: 0x00114944
		private static bool ContainsElement(DependencyObject scope, DependencyObject child)
		{
			if (child != null)
			{
				for (DependencyObject dependencyObject = FocusManager.GetFocusScope(child); dependencyObject != null; dependencyObject = CommandManager.GetParentScope(dependencyObject))
				{
					if (dependencyObject == scope)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600297A RID: 10618 RVA: 0x00084533 File Offset: 0x00082B33
		private CommandManager()
		{
		}

		// Token: 0x0600297B RID: 10619 RVA: 0x00116370 File Offset: 0x00114970
		private void RaiseRequerySuggested()
		{
			if (this._requerySuggestedOperation == null)
			{
				Dispatcher currentDispatcher = Dispatcher.CurrentDispatcher;
				if (currentDispatcher != null && !currentDispatcher.HasShutdownStarted && !currentDispatcher.HasShutdownFinished)
				{
					this._requerySuggestedOperation = currentDispatcher.BeginInvoke(DispatcherPriority.Background, new DispatcherOperationCallback(this.RaiseRequerySuggested), null);
				}
			}
		}

		// Token: 0x0600297C RID: 10620 RVA: 0x001163B8 File Offset: 0x001149B8
		private object RaiseRequerySuggested(object obj)
		{
			this._requerySuggestedOperation = null;
			if (this.PrivateRequerySuggested != null)
			{
				this.PrivateRequerySuggested(null, EventArgs.Empty);
			}
			return null;
		}

		// Token: 0x14000171 RID: 369
		// (add) Token: 0x0600297D RID: 10621 RVA: 0x001163DC File Offset: 0x001149DC
		// (remove) Token: 0x0600297E RID: 10622 RVA: 0x00116414 File Offset: 0x00114A14
		private event EventHandler PrivateRequerySuggested;

		// Token: 0x04001D1D RID: 7453
		public static readonly RoutedEvent PreviewExecutedEvent = EventManager.RegisterRoutedEvent("PreviewExecuted", RoutingStrategy.Tunnel, typeof(ExecutedRoutedEventHandler), typeof(CommandManager));

		// Token: 0x04001D1E RID: 7454
		public static readonly RoutedEvent ExecutedEvent = EventManager.RegisterRoutedEvent("Executed", RoutingStrategy.Bubble, typeof(ExecutedRoutedEventHandler), typeof(CommandManager));

		// Token: 0x04001D1F RID: 7455
		public static readonly RoutedEvent PreviewCanExecuteEvent = EventManager.RegisterRoutedEvent("PreviewCanExecute", RoutingStrategy.Tunnel, typeof(CanExecuteRoutedEventHandler), typeof(CommandManager));

		// Token: 0x04001D20 RID: 7456
		public static readonly RoutedEvent CanExecuteEvent = EventManager.RegisterRoutedEvent("CanExecute", RoutingStrategy.Bubble, typeof(CanExecuteRoutedEventHandler), typeof(CommandManager));

		// Token: 0x04001D21 RID: 7457
		[ThreadStatic]
		private static CommandManager _commandManager;

		// Token: 0x04001D22 RID: 7458
		private static HybridDictionary _classCommandBindings = new HybridDictionary();

		// Token: 0x04001D23 RID: 7459
		private static HybridDictionary _classInputBindings = new HybridDictionary();

		// Token: 0x04001D24 RID: 7460
		private DispatcherOperation _requerySuggestedOperation;

		// Token: 0x020004EB RID: 1259
		private class RequerySuggestedEventManager : WeakEventManager
		{
			// Token: 0x0600339C RID: 13212 RVA: 0x00136BAE File Offset: 0x001351AE
			private RequerySuggestedEventManager()
			{
			}

			// Token: 0x0600339D RID: 13213 RVA: 0x00136BB6 File Offset: 0x001351B6
			public static void AddHandler(CommandManager source, EventHandler handler)
			{
				if (handler == null)
				{
					return;
				}
				CommandManager.RequerySuggestedEventManager.CurrentManager.ProtectedAddHandler(source, handler);
			}

			// Token: 0x0600339E RID: 13214 RVA: 0x00136BC8 File Offset: 0x001351C8
			public static void RemoveHandler(CommandManager source, EventHandler handler)
			{
				if (handler == null)
				{
					return;
				}
				CommandManager.RequerySuggestedEventManager.CurrentManager.ProtectedRemoveHandler(source, handler);
			}

			// Token: 0x0600339F RID: 13215 RVA: 0x00136BDA File Offset: 0x001351DA
			protected override WeakEventManager.ListenerList NewListenerList()
			{
				return new WeakEventManager.ListenerList();
			}

			// Token: 0x060033A0 RID: 13216 RVA: 0x00136BE1 File Offset: 0x001351E1
			protected override void StartListening(object source)
			{
				CommandManager.Current.PrivateRequerySuggested += this.OnRequerySuggested;
			}

			// Token: 0x060033A1 RID: 13217 RVA: 0x00136BF9 File Offset: 0x001351F9
			protected override void StopListening(object source)
			{
				CommandManager.Current.PrivateRequerySuggested -= this.OnRequerySuggested;
			}

			// Token: 0x17000A60 RID: 2656
			// (get) Token: 0x060033A2 RID: 13218 RVA: 0x00136C14 File Offset: 0x00135214
			private static CommandManager.RequerySuggestedEventManager CurrentManager
			{
				get
				{
					Type typeFromHandle = typeof(CommandManager.RequerySuggestedEventManager);
					CommandManager.RequerySuggestedEventManager requerySuggestedEventManager = (CommandManager.RequerySuggestedEventManager)WeakEventManager.GetCurrentManager(typeFromHandle);
					if (requerySuggestedEventManager == null)
					{
						requerySuggestedEventManager = new CommandManager.RequerySuggestedEventManager();
						WeakEventManager.SetCurrentManager(typeFromHandle, requerySuggestedEventManager);
					}
					return requerySuggestedEventManager;
				}
			}

			// Token: 0x060033A3 RID: 13219 RVA: 0x00136C49 File Offset: 0x00135249
			private void OnRequerySuggested(object sender, EventArgs args)
			{
				base.DeliverEvent(sender, args);
			}
		}
	}
}
