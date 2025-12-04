using System;
using System.Collections.Generic;
using dnSpy.Contracts.Command;

namespace dnSpy.Commands
{
	// Token: 0x020006D4 RID: 1748
	internal sealed class KeyShortcutCollection
	{
		// Token: 0x060034BC RID: 13500 RVA: 0x000D3246 File Offset: 0x000D1446
		public KeyShortcutCollection()
		{
			this.twoKeyCombos = new HashSet<KeyInput>();
			this.dict = new Dictionary<KeyShortcut, List<ProviderAndCommand>>();
		}

		// Token: 0x060034BD RID: 13501 RVA: 0x000D3264 File Offset: 0x000D1464
		public void Add(ICommandInfoProvider provider, object target)
		{
			foreach (CommandShortcut t in provider.GetCommandShortcuts(target))
			{
				List<ProviderAndCommand> list;
				if (!this.dict.TryGetValue(t.KeyShortcut, out list))
				{
					this.dict.Add(t.KeyShortcut, list = new List<ProviderAndCommand>());
				}
				list.Add(new ProviderAndCommand(provider, t.CommandInfo));
				if (t.KeyShortcut.HasTwoKeyInputs)
				{
					this.twoKeyCombos.Add(t.KeyShortcut.KeyInput1);
				}
			}
		}

		// Token: 0x060034BE RID: 13502 RVA: 0x000D331C File Offset: 0x000D151C
		public IEnumerable<ProviderAndCommand> GetTwoKeyShortcuts(KeyShortcut keyShortcut)
		{
			List<ProviderAndCommand> list;
			if (this.dict.TryGetValue(keyShortcut, out list))
			{
				return list;
			}
			return Array.Empty<ProviderAndCommand>();
		}

		// Token: 0x060034BF RID: 13503 RVA: 0x000D3340 File Offset: 0x000D1540
		public bool IsTwoKeyCombo(KeyInput keyInput)
		{
			return this.twoKeyCombos.Contains(keyInput);
		}

		// Token: 0x060034C0 RID: 13504 RVA: 0x000D3350 File Offset: 0x000D1550
		public IEnumerable<ProviderAndCommand> GetOneKeyShortcuts(KeyInput keyInput)
		{
			KeyShortcut keyShortcut = new KeyShortcut(keyInput, KeyInput.Default);
			List<ProviderAndCommand> list;
			if (this.dict.TryGetValue(keyShortcut, out list))
			{
				return list;
			}
			return Array.Empty<ProviderAndCommand>();
		}

		// Token: 0x04001483 RID: 5251
		private readonly HashSet<KeyInput> twoKeyCombos;

		// Token: 0x04001484 RID: 5252
		private readonly Dictionary<KeyShortcut, List<ProviderAndCommand>> dict;
	}
}
