using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200013C RID: 316
	internal sealed class ReplCommands
	{
		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000A26 RID: 2598 RVA: 0x0002EF24 File Offset: 0x0002D124
		public bool HasCommands
		{
			get
			{
				return this.commands.Count > 0;
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000A27 RID: 2599 RVA: 0x0002EF34 File Offset: 0x0002D134
		public string SelectedCommand
		{
			get
			{
				if (!this.HasCommands)
				{
					return null;
				}
				int? num = this.selectedIndex;
				if (num == null)
				{
					return null;
				}
				return this.commands[this.selectedIndex.Value];
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000A28 RID: 2600 RVA: 0x0002EF73 File Offset: 0x0002D173
		private int LastCommandIndex
		{
			get
			{
				if (!this.HasCommands)
				{
					return -1;
				}
				return (this.firstIndex + this.commands.Count - 1) % this.commands.Count;
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000A29 RID: 2601 RVA: 0x0002EF9F File Offset: 0x0002D19F
		public bool CanSelectPrevious
		{
			get
			{
				return this.HasCommands;
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000A2A RID: 2602 RVA: 0x0002EFA7 File Offset: 0x0002D1A7
		[TupleElementNames(new string[]
		{
			"index",
			"command"
		})]
		private IEnumerable<ValueTuple<int, string>> PreviousCommands
		{
			[return: TupleElementNames(new string[]
			{
				"index",
				"command"
			})]
			get
			{
				if (!this.HasCommands)
				{
					yield break;
				}
				int? num = this.selectedIndex;
				if (num == null)
				{
					yield return new ValueTuple<int, string>(this.LastCommandIndex, this.commands[this.LastCommandIndex]);
				}
				num = this.selectedIndex;
				int index = (num == null) ? this.LastCommandIndex : this.selectedIndex.Value;
				while (index != this.firstIndex)
				{
					index = (index - 1 + this.commands.Count) % this.commands.Count;
					yield return new ValueTuple<int, string>(index, this.commands[index]);
				}
				yield break;
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000A2B RID: 2603 RVA: 0x0002EFB7 File Offset: 0x0002D1B7
		[TupleElementNames(new string[]
		{
			"index",
			"command"
		})]
		private IEnumerable<ValueTuple<int, string>> NextCommands
		{
			[return: TupleElementNames(new string[]
			{
				"index",
				"command"
			})]
			get
			{
				if (!this.HasCommands)
				{
					yield break;
				}
				int? num = this.selectedIndex;
				if (num == null)
				{
					yield break;
				}
				int index = this.selectedIndex.Value;
				int last = this.LastCommandIndex;
				if (index == last)
				{
					yield break;
				}
				do
				{
					index = (index + 1) % this.commands.Count;
					yield return new ValueTuple<int, string>(index, this.commands[index]);
				}
				while (last != index);
				yield break;
			}
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x0002EFC8 File Offset: 0x0002D1C8
		public bool SelectPrevious(string text = null)
		{
			foreach (ValueTuple<int, string> t in this.PreviousCommands)
			{
				if (string.IsNullOrEmpty(text) || t.Item2.Contains(text))
				{
					this.selectedIndex = new int?(t.Item1);
					return true;
				}
			}
			return false;
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000A2D RID: 2605 RVA: 0x0002F03C File Offset: 0x0002D23C
		public bool CanSelectNext
		{
			get
			{
				if (this.HasCommands)
				{
					int? num = this.selectedIndex;
					return num != null;
				}
				return false;
			}
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x0002F064 File Offset: 0x0002D264
		public bool SelectNext(string text = null)
		{
			foreach (ValueTuple<int, string> t in this.NextCommands)
			{
				if (string.IsNullOrEmpty(text) || t.Item2.Contains(text))
				{
					this.selectedIndex = new int?(t.Item1);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x0002F0D8 File Offset: 0x0002D2D8
		public void Add(string command)
		{
			if (this.commands.Count >= 100)
			{
				this.commands[this.firstIndex] = command;
				this.firstIndex = (this.firstIndex + 1) % this.commands.Count;
			}
			else
			{
				this.commands.Add(command);
			}
			this.selectedIndex = null;
		}

		// Token: 0x04000367 RID: 871
		private const int MAX_COMMANDS = 100;

		// Token: 0x04000368 RID: 872
		private readonly List<string> commands = new List<string>();

		// Token: 0x04000369 RID: 873
		private int firstIndex;

		// Token: 0x0400036A RID: 874
		private int? selectedIndex;
	}
}
