using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using dnSpy.Contracts.Controls;

namespace dnSpy.Controls
{
	// Token: 0x020006CE RID: 1742
	internal sealed class WpfCommands : IWpfCommands
	{
		// Token: 0x17000E4F RID: 3663
		// (get) Token: 0x0600349E RID: 13470 RVA: 0x000D2BBF File Offset: 0x000D0DBF
		public Guid Guid
		{
			get
			{
				return this.guid;
			}
		}

		// Token: 0x0600349F RID: 13471 RVA: 0x000D2BC7 File Offset: 0x000D0DC7
		public WpfCommands(Guid guid)
		{
			this.guid = guid;
			this.uiElements = new List<WeakReference>();
			this.commandBindings = new List<CommandBinding>();
			this.inputBindings = new List<InputBinding>();
			this.addedKeyModifiers = new HashSet<WpfCommands.CMKKey>();
		}

		// Token: 0x17000E50 RID: 3664
		// (get) Token: 0x060034A0 RID: 13472 RVA: 0x000D2C02 File Offset: 0x000D0E02
		private IEnumerable<UIElement> UIElements
		{
			get
			{
				foreach (WeakReference weakReference in this.uiElements)
				{
					UIElement u = weakReference.Target as UIElement;
					if (u != null)
					{
						yield return u;
					}
				}
				List<WeakReference>.Enumerator enumerator = default(List<WeakReference>.Enumerator);
				yield break;
				yield break;
			}
		}

		// Token: 0x060034A1 RID: 13473 RVA: 0x000D2C12 File Offset: 0x000D0E12
		private static InputBinding Clone(InputBinding inputBinding)
		{
			return (InputBinding)inputBinding.Clone();
		}

		// Token: 0x060034A2 RID: 13474 RVA: 0x000D2C20 File Offset: 0x000D0E20
		public void Add(UIElement elem)
		{
			if (elem == null)
			{
				throw new ArgumentNullException("elem");
			}
			this.uiElements.Add(new WeakReference(elem));
			foreach (CommandBinding c in this.commandBindings)
			{
				elem.CommandBindings.Add(c);
			}
			foreach (InputBinding i in this.inputBindings)
			{
				elem.InputBindings.Add(WpfCommands.Clone(i));
			}
		}

		// Token: 0x060034A3 RID: 13475 RVA: 0x000D2CE8 File Offset: 0x000D0EE8
		public void Remove(UIElement elem)
		{
			if (elem == null)
			{
				throw new ArgumentNullException("elem");
			}
			for (int i = this.uiElements.Count - 1; i >= 0; i--)
			{
				object t = this.uiElements[i].Target;
				if (t == elem || t == null)
				{
					this.uiElements.RemoveAt(i);
				}
			}
		}

		// Token: 0x060034A4 RID: 13476 RVA: 0x000D2D40 File Offset: 0x000D0F40
		private void Add(CommandBinding commandBinding)
		{
			this.commandBindings.Add(commandBinding);
			foreach (UIElement uielement in this.UIElements)
			{
				uielement.CommandBindings.Add(commandBinding);
			}
		}

		// Token: 0x060034A5 RID: 13477 RVA: 0x000D2DA0 File Offset: 0x000D0FA0
		private void Add(InputBinding inputBinding)
		{
			this.inputBindings.Add(inputBinding);
			foreach (UIElement uielement in this.UIElements)
			{
				uielement.InputBindings.Add(WpfCommands.Clone(inputBinding));
			}
		}

		// Token: 0x060034A6 RID: 13478 RVA: 0x000D2E04 File Offset: 0x000D1004
		private void AddIfNotAdded(KeyBinding kb)
		{
			WpfCommands.CMKKey key = new WpfCommands.CMKKey(kb.Command, kb.Modifiers, kb.Key);
			if (this.addedKeyModifiers.Contains(key))
			{
				return;
			}
			this.addedKeyModifiers.Add(key);
			this.Add(kb);
		}

		// Token: 0x060034A7 RID: 13479 RVA: 0x000D2E50 File Offset: 0x000D1050
		public void Add(RoutedCommand command, ICommand realCommand, ModifierKeys modifiers = ModifierKeys.None, Key key = Key.None)
		{
			this.Add(command, delegate(object s, ExecutedRoutedEventArgs e)
			{
				realCommand.Execute(e.Parameter);
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = realCommand.CanExecute(e.Parameter);
			}, modifiers, key, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None);
		}

		// Token: 0x060034A8 RID: 13480 RVA: 0x000D2E90 File Offset: 0x000D1090
		public void Add(RoutedCommand command, ExecutedRoutedEventHandler exec, CanExecuteRoutedEventHandler canExec, ModifierKeys modifiers1 = ModifierKeys.None, Key key1 = Key.None, ModifierKeys modifiers2 = ModifierKeys.None, Key key2 = Key.None, ModifierKeys modifiers3 = ModifierKeys.None, Key key3 = Key.None)
		{
			this.Add(new CommandBinding(command, exec, canExec));
			if (key1 != Key.None)
			{
				this.AddIfNotAdded(new KeyBinding(command, key1, modifiers1));
			}
			if (key2 != Key.None)
			{
				this.AddIfNotAdded(new KeyBinding(command, key2, modifiers2));
			}
			if (key3 != Key.None)
			{
				this.AddIfNotAdded(new KeyBinding(command, key3, modifiers3));
			}
		}

		// Token: 0x060034A9 RID: 13481 RVA: 0x000D2EE7 File Offset: 0x000D10E7
		public void Add(ICommand command, ModifierKeys modifiers, Key key)
		{
			if (key != Key.None)
			{
				this.AddIfNotAdded(new KeyBinding(command, key, modifiers));
			}
		}

		// Token: 0x04001477 RID: 5239
		private readonly List<WeakReference> uiElements;

		// Token: 0x04001478 RID: 5240
		private readonly List<CommandBinding> commandBindings;

		// Token: 0x04001479 RID: 5241
		private readonly List<InputBinding> inputBindings;

		// Token: 0x0400147A RID: 5242
		private readonly HashSet<WpfCommands.CMKKey> addedKeyModifiers;

		// Token: 0x0400147B RID: 5243
		private readonly Guid guid;

		// Token: 0x02000C11 RID: 3089
		private readonly struct CMKKey : IEquatable<WpfCommands.CMKKey>
		{
			// Token: 0x06004AE6 RID: 19174 RVA: 0x001112CE File Offset: 0x0010F4CE
			public CMKKey(ICommand command, ModifierKeys modifiers, Key key)
			{
				this.command = command;
				this.modifiers = modifiers;
				this.key = key;
			}

			// Token: 0x06004AE7 RID: 19175 RVA: 0x001112E5 File Offset: 0x0010F4E5
			public bool Equals(WpfCommands.CMKKey other)
			{
				return this.command == other.command && this.modifiers == other.modifiers && this.key == other.key;
			}

			// Token: 0x06004AE8 RID: 19176 RVA: 0x00111313 File Offset: 0x0010F513
			public override bool Equals(object obj)
			{
				return obj is WpfCommands.CMKKey && this.Equals((WpfCommands.CMKKey)obj);
			}

			// Token: 0x06004AE9 RID: 19177 RVA: 0x0011132B File Offset: 0x0010F52B
			public override int GetHashCode()
			{
				ICommand command = this.command;
				return ((command != null) ? command.GetHashCode() : 0) ^ this.modifiers.GetHashCode() ^ this.key.GetHashCode();
			}

			// Token: 0x04002325 RID: 8997
			private readonly ICommand command;

			// Token: 0x04002326 RID: 8998
			private readonly ModifierKeys modifiers;

			// Token: 0x04002327 RID: 8999
			private readonly Key key;
		}
	}
}
