using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using dnSpy.Contracts.Command;

namespace dnSpy.Commands
{
	// Token: 0x020006D6 RID: 1750
	internal sealed class RegisteredCommandElement : IRegisteredCommandElement, ICommandTargetCollectionProvider
	{
		// Token: 0x17000E55 RID: 3669
		// (get) Token: 0x060034C5 RID: 13509 RVA: 0x000D33BB File Offset: 0x000D15BB
		public ICommandTargetCollection CommandTarget { get; }

		// Token: 0x060034C6 RID: 13510 RVA: 0x000D33C4 File Offset: 0x000D15C4
		public RegisteredCommandElement(CommandService commandService, UIElement sourceElement, KeyShortcutCollection keyShortcutCollection, object target)
		{
			if (sourceElement == null)
			{
				throw new ArgumentNullException("sourceElement");
			}
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			if (commandService == null)
			{
				throw new ArgumentNullException("commandService");
			}
			this.commandService = commandService;
			this.weakSourceElement = new WeakReference(sourceElement);
			this.weakTarget = new WeakReference(target);
			if (keyShortcutCollection == null)
			{
				throw new ArgumentNullException("keyShortcutCollection");
			}
			this.keyShortcutCollection = keyShortcutCollection;
			this.commandTargetInfos = new List<RegisteredCommandElement.CommandTargetFilterInfo>();
			this.CommandTarget = new RegisteredCommandElement.CommandTargetCollection(this);
			sourceElement.PreviewKeyDown += this.SourceElement_PreviewKeyDown;
			sourceElement.PreviewTextInput += this.SourceElement_PreviewTextInput;
		}

		// Token: 0x060034C7 RID: 13511 RVA: 0x000D3474 File Offset: 0x000D1674
		private UIElement TryGetSourceElement()
		{
			return this.weakSourceElement.Target as UIElement;
		}

		// Token: 0x060034C8 RID: 13512 RVA: 0x000D3486 File Offset: 0x000D1686
		private object TryGetTarget()
		{
			return this.weakTarget.Target;
		}

		// Token: 0x060034C9 RID: 13513 RVA: 0x000D3494 File Offset: 0x000D1694
		private object TryGetTargetOrUnregister()
		{
			object target = this.TryGetTarget();
			if (target != null)
			{
				return target;
			}
			this.Unregister();
			return null;
		}

		// Token: 0x060034CA RID: 13514 RVA: 0x000D34B4 File Offset: 0x000D16B4
		private CommandInfo GetCommand(KeyEventArgs e, object target, out bool waitForSecondKey)
		{
			KeyInput keyInput = new KeyInput(e);
			KeyInput? keyInput2 = this.prevKey;
			ProviderAndCommand result;
			if (keyInput2 != null)
			{
				waitForSecondKey = false;
				KeyShortcut keyShortcut = new KeyShortcut(this.prevKey.Value, keyInput);
				result = this.keyShortcutCollection.GetTwoKeyShortcuts(keyShortcut).FirstOrDefault<ProviderAndCommand>();
				this.prevKey = null;
			}
			else if (this.keyShortcutCollection.IsTwoKeyCombo(keyInput))
			{
				waitForSecondKey = true;
				this.prevKey = new KeyInput?(keyInput);
				result = default(ProviderAndCommand);
			}
			else
			{
				waitForSecondKey = false;
				result = this.keyShortcutCollection.GetOneKeyShortcuts(keyInput).FirstOrDefault<ProviderAndCommand>();
			}
			if (result.IsDefault)
			{
				return StandardIds.Unknown.ToCommandInfo();
			}
			return result.Command;
		}

		// Token: 0x060034CB RID: 13515 RVA: 0x000D3564 File Offset: 0x000D1764
		private void SourceElement_PreviewKeyDown(object sender, KeyEventArgs e)
		{
			object target = this.TryGetTargetOrUnregister();
			if (target == null)
			{
				return;
			}
			bool waitForSecondKey;
			CommandInfo cmd = this.GetCommand(e, target, out waitForSecondKey);
			if (waitForSecondKey)
			{
				e.Handled = true;
				return;
			}
			this.ExecuteCommand(cmd, e);
		}

		// Token: 0x060034CC RID: 13516 RVA: 0x000D359C File Offset: 0x000D179C
		private void ExecuteCommand(CommandInfo cmd, RoutedEventArgs e)
		{
			if (this.CommandTarget.CanExecute(cmd.Group, cmd.ID) != CommandTargetStatus.Handled)
			{
				return;
			}
			object result = null;
			if (this.CommandTarget.Execute(cmd.Group, cmd.ID, cmd.Arguments, ref result) == CommandTargetStatus.Handled)
			{
				e.Handled = true;
			}
		}

		// Token: 0x060034CD RID: 13517 RVA: 0x000D35F4 File Offset: 0x000D17F4
		private void SourceElement_PreviewTextInput(object sender, TextCompositionEventArgs e)
		{
			this.prevKey = null;
			object target = this.TryGetTargetOrUnregister();
			if (target == null)
			{
				return;
			}
			CommandInfo? cmd = this.commandService.CreateCommandInfo(target, e.Text);
			if (cmd == null)
			{
				return;
			}
			this.ExecuteCommand(cmd.Value, e);
		}

		// Token: 0x060034CE RID: 13518 RVA: 0x000D3643 File Offset: 0x000D1843
		private CommandTargetStatus CanExecute(Guid group, int cmdId)
		{
			return this.CanExecute(0, group, cmdId);
		}

		// Token: 0x060034CF RID: 13519 RVA: 0x000D364E File Offset: 0x000D184E
		private CommandTargetStatus Execute(Guid group, int cmdId, object args, ref object result)
		{
			return this.Execute(0, group, cmdId, args, ref result);
		}

		// Token: 0x060034D0 RID: 13520 RVA: 0x000D365C File Offset: 0x000D185C
		private CommandTargetStatus CanExecuteNext(ICommandTargetFilter filter, Guid group, int cmdId)
		{
			int index = this.IndexOf(filter);
			if (index < 0)
			{
				return CommandTargetStatus.NotHandled;
			}
			return this.CanExecute(index + 1, group, cmdId);
		}

		// Token: 0x060034D1 RID: 13521 RVA: 0x000D3684 File Offset: 0x000D1884
		private CommandTargetStatus ExecuteNext(ICommandTargetFilter filter, Guid group, int cmdId, object args, ref object result)
		{
			int index = this.IndexOf(filter);
			if (index < 0)
			{
				return CommandTargetStatus.NotHandled;
			}
			return this.Execute(index + 1, group, cmdId, args, ref result);
		}

		// Token: 0x060034D2 RID: 13522 RVA: 0x000D36B0 File Offset: 0x000D18B0
		private CommandTargetStatus CanExecute(int currentIndex, Guid group, int cmdId)
		{
			if (currentIndex < 0)
			{
				throw new ArgumentOutOfRangeException("currentIndex");
			}
			RegisteredCommandElement.CommandTargetFilterInfo[] infos = this.commandTargetInfos.ToArray();
			for (int i = currentIndex; i < infos.Length; i++)
			{
				CommandTargetStatus res = infos[i].Filter.CanExecute(group, cmdId);
				if (res == CommandTargetStatus.Handled)
				{
					return res;
				}
				if (res == CommandTargetStatus.LetWpfHandleCommand)
				{
					return CommandTargetStatus.NotHandled;
				}
			}
			return CommandTargetStatus.NotHandled;
		}

		// Token: 0x060034D3 RID: 13523 RVA: 0x000D3708 File Offset: 0x000D1908
		private CommandTargetStatus Execute(int currentIndex, Guid group, int cmdId, object args, ref object result)
		{
			if (currentIndex < 0)
			{
				throw new ArgumentOutOfRangeException("currentIndex");
			}
			RegisteredCommandElement.CommandTargetFilterInfo[] infos = this.commandTargetInfos.ToArray();
			for (int i = currentIndex; i < infos.Length; i++)
			{
				result = null;
				CommandTargetStatus res = infos[i].Filter.Execute(group, cmdId, args, ref result);
				if (res == CommandTargetStatus.Handled)
				{
					return res;
				}
				if (res == CommandTargetStatus.LetWpfHandleCommand)
				{
					return CommandTargetStatus.NotHandled;
				}
			}
			result = null;
			return CommandTargetStatus.NotHandled;
		}

		// Token: 0x060034D4 RID: 13524 RVA: 0x000D376C File Offset: 0x000D196C
		private int GetNewFilterIndex(double order)
		{
			for (int i = 0; i < this.commandTargetInfos.Count; i++)
			{
				if (order <= this.commandTargetInfos[i].Order)
				{
					return i;
				}
			}
			return this.commandTargetInfos.Count;
		}

		// Token: 0x060034D5 RID: 13525 RVA: 0x000D37B4 File Offset: 0x000D19B4
		private int IndexOf(ICommandTargetFilter filter)
		{
			for (int i = 0; i < this.commandTargetInfos.Count; i++)
			{
				if (this.commandTargetInfos[i].Filter == filter)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060034D6 RID: 13526 RVA: 0x000D37F4 File Offset: 0x000D19F4
		public void AddFilter(ICommandTargetFilter filter, double order)
		{
			if (filter == null)
			{
				throw new ArgumentNullException("filter");
			}
			if (this.IndexOf(filter) >= 0)
			{
				throw new ArgumentException("Filter has already been added to the list");
			}
			int index = this.GetNewFilterIndex(order);
			this.commandTargetInfos.Insert(index, new RegisteredCommandElement.CommandTargetFilterInfo(filter, order));
			filter.SetNextCommandTarget(new RegisteredCommandElement.NextCommandTarget(this, filter));
		}

		// Token: 0x060034D7 RID: 13527 RVA: 0x000D384C File Offset: 0x000D1A4C
		public void RemoveFilter(ICommandTargetFilter filter)
		{
			if (filter == null)
			{
				throw new ArgumentNullException("filter");
			}
			int index = this.IndexOf(filter);
			if (index < 0)
			{
				return;
			}
			this.commandTargetInfos.RemoveAt(index);
		}

		// Token: 0x060034D8 RID: 13528 RVA: 0x000D3880 File Offset: 0x000D1A80
		public void Unregister()
		{
			UIElement sourceElement = this.TryGetSourceElement();
			if (sourceElement != null)
			{
				sourceElement.PreviewKeyDown -= this.SourceElement_PreviewKeyDown;
				sourceElement.PreviewTextInput -= this.SourceElement_PreviewTextInput;
			}
			this.weakSourceElement = new WeakReference(null);
			this.weakTarget = new WeakReference(null);
			foreach (RegisteredCommandElement.CommandTargetFilterInfo c in this.commandTargetInfos.ToArray())
			{
				c.Filter.Dispose();
			}
			this.commandTargetInfos.Clear();
		}

		// Token: 0x04001488 RID: 5256
		private readonly CommandService commandService;

		// Token: 0x04001489 RID: 5257
		private readonly KeyShortcutCollection keyShortcutCollection;

		// Token: 0x0400148A RID: 5258
		private readonly List<RegisteredCommandElement.CommandTargetFilterInfo> commandTargetInfos;

		// Token: 0x0400148B RID: 5259
		private WeakReference weakSourceElement;

		// Token: 0x0400148C RID: 5260
		private WeakReference weakTarget;

		// Token: 0x0400148D RID: 5261
		private KeyInput? prevKey;

		// Token: 0x02000C17 RID: 3095
		private readonly struct CommandTargetFilterInfo
		{
			// Token: 0x170012EB RID: 4843
			// (get) Token: 0x06004B05 RID: 19205 RVA: 0x00111907 File Offset: 0x0010FB07
			public ICommandTargetFilter Filter { get; }

			// Token: 0x170012EC RID: 4844
			// (get) Token: 0x06004B06 RID: 19206 RVA: 0x0011190F File Offset: 0x0010FB0F
			public double Order { get; }

			// Token: 0x06004B07 RID: 19207 RVA: 0x00111917 File Offset: 0x0010FB17
			public CommandTargetFilterInfo(ICommandTargetFilter filter, double order)
			{
				this.Filter = filter;
				this.Order = order;
			}
		}

		// Token: 0x02000C18 RID: 3096
		private sealed class CommandTargetCollection : ICommandTargetCollection, ICommandTarget
		{
			// Token: 0x06004B08 RID: 19208 RVA: 0x00111927 File Offset: 0x0010FB27
			public CommandTargetCollection(RegisteredCommandElement registeredCommandElement)
			{
				this.registeredCommandElement = registeredCommandElement;
			}

			// Token: 0x06004B09 RID: 19209 RVA: 0x00111936 File Offset: 0x0010FB36
			public CommandTargetStatus CanExecute(Guid group, int cmdId)
			{
				RegisteredCommandElement registeredCommandElement = this.registeredCommandElement;
				if (((registeredCommandElement != null) ? registeredCommandElement.TryGetTargetOrUnregister() : null) == null)
				{
					this.registeredCommandElement = null;
					return CommandTargetStatus.NotHandled;
				}
				return this.registeredCommandElement.CanExecute(group, cmdId);
			}

			// Token: 0x06004B0A RID: 19210 RVA: 0x00111964 File Offset: 0x0010FB64
			public CommandTargetStatus Execute(Guid group, int cmdId, object args = null)
			{
				object result = null;
				return this.Execute(group, cmdId, args, ref result);
			}

			// Token: 0x06004B0B RID: 19211 RVA: 0x0011197E File Offset: 0x0010FB7E
			public CommandTargetStatus Execute(Guid group, int cmdId, object args, ref object result)
			{
				RegisteredCommandElement registeredCommandElement = this.registeredCommandElement;
				if (((registeredCommandElement != null) ? registeredCommandElement.TryGetTargetOrUnregister() : null) == null)
				{
					this.registeredCommandElement = null;
					return CommandTargetStatus.NotHandled;
				}
				return this.registeredCommandElement.Execute(group, cmdId, args, ref result);
			}

			// Token: 0x06004B0C RID: 19212 RVA: 0x001119AD File Offset: 0x0010FBAD
			public void AddFilter(ICommandTargetFilter filter, double order)
			{
				RegisteredCommandElement registeredCommandElement = this.registeredCommandElement;
				if (registeredCommandElement == null)
				{
					return;
				}
				registeredCommandElement.AddFilter(filter, order);
			}

			// Token: 0x06004B0D RID: 19213 RVA: 0x001119C1 File Offset: 0x0010FBC1
			public void RemoveFilter(ICommandTargetFilter filter)
			{
				RegisteredCommandElement registeredCommandElement = this.registeredCommandElement;
				if (registeredCommandElement == null)
				{
					return;
				}
				registeredCommandElement.RemoveFilter(filter);
			}

			// Token: 0x04002338 RID: 9016
			private RegisteredCommandElement registeredCommandElement;
		}

		// Token: 0x02000C19 RID: 3097
		private sealed class NextCommandTarget : ICommandTarget
		{
			// Token: 0x06004B0E RID: 19214 RVA: 0x001119D4 File Offset: 0x0010FBD4
			public NextCommandTarget(RegisteredCommandElement owner, ICommandTargetFilter filter)
			{
				this.ownerWeakRef = new WeakReference(owner);
				this.filterWeakRef = new WeakReference(filter);
			}

			// Token: 0x06004B0F RID: 19215 RVA: 0x001119F4 File Offset: 0x0010FBF4
			public CommandTargetStatus CanExecute(Guid group, int cmdId)
			{
				ICommandTargetFilter filter = this.filterWeakRef.Target as ICommandTargetFilter;
				if (filter != null)
				{
					RegisteredCommandElement owner = this.ownerWeakRef.Target as RegisteredCommandElement;
					if (owner != null)
					{
						return owner.CanExecuteNext(filter, group, cmdId);
					}
				}
				return CommandTargetStatus.NotHandled;
			}

			// Token: 0x06004B10 RID: 19216 RVA: 0x00111A34 File Offset: 0x0010FC34
			public CommandTargetStatus Execute(Guid group, int cmdId, object args = null)
			{
				object result = null;
				return this.Execute(group, cmdId, args, ref result);
			}

			// Token: 0x06004B11 RID: 19217 RVA: 0x00111A50 File Offset: 0x0010FC50
			public CommandTargetStatus Execute(Guid group, int cmdId, object args, ref object result)
			{
				ICommandTargetFilter filter = this.filterWeakRef.Target as ICommandTargetFilter;
				if (filter != null)
				{
					RegisteredCommandElement owner = this.ownerWeakRef.Target as RegisteredCommandElement;
					if (owner != null)
					{
						owner.ExecuteNext(filter, group, cmdId, args, ref result);
					}
				}
				return CommandTargetStatus.NotHandled;
			}

			// Token: 0x04002339 RID: 9017
			private readonly WeakReference filterWeakRef;

			// Token: 0x0400233A RID: 9018
			private readonly WeakReference ownerWeakRef;
		}
	}
}
