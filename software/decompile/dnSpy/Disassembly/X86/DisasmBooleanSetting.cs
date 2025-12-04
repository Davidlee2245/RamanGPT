using System;
using dnSpy.Contracts.MVVM;
using Iced.Intel;

namespace dnSpy.Disassembly.X86
{
	// Token: 0x02000685 RID: 1669
	internal sealed class DisasmBooleanSetting : ViewModelBase
	{
		// Token: 0x17000D93 RID: 3475
		// (get) Token: 0x06003248 RID: 12872 RVA: 0x000C9CE6 File Offset: 0x000C7EE6
		// (set) Token: 0x06003249 RID: 12873 RVA: 0x000C9CF4 File Offset: 0x000C7EF4
		public bool Value
		{
			get
			{
				return this.getValue();
			}
			set
			{
				bool currentValue = this.getValue();
				if (value != currentValue)
				{
					this.setValue(value);
					base.OnPropertyChanged("Value");
				}
			}
		}

		// Token: 0x17000D94 RID: 3476
		// (get) Token: 0x0600324A RID: 12874 RVA: 0x000C9D28 File Offset: 0x000C7F28
		public string Disassembly
		{
			get
			{
				this.formatter.Format(this.instruction, this.output);
				return this.output.ToStringAndReset();
			}
		}

		// Token: 0x0600324B RID: 12875 RVA: 0x000C9D4C File Offset: 0x000C7F4C
		public DisasmBooleanSetting(StringOutput output, Func<bool> getValue, Action<bool> setValue, Formatter formatter, in Instruction instruction)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			this.output = output;
			if (getValue == null)
			{
				throw new ArgumentNullException("getValue");
			}
			this.getValue = getValue;
			if (setValue == null)
			{
				throw new ArgumentNullException("setValue");
			}
			this.setValue = setValue;
			if (formatter == null)
			{
				throw new ArgumentNullException("formatter");
			}
			this.formatter = formatter;
			this.instruction = instruction;
		}

		// Token: 0x0600324C RID: 12876 RVA: 0x000C9DC5 File Offset: 0x000C7FC5
		internal void RaiseDisassemblyChanged()
		{
			base.OnPropertyChanged("Disassembly");
		}

		// Token: 0x04001365 RID: 4965
		private readonly StringOutput output;

		// Token: 0x04001366 RID: 4966
		private readonly Func<bool> getValue;

		// Token: 0x04001367 RID: 4967
		private readonly Action<bool> setValue;

		// Token: 0x04001368 RID: 4968
		private readonly Formatter formatter;

		// Token: 0x04001369 RID: 4969
		private readonly Instruction instruction;
	}
}
