using System;
using System.Collections.Generic;
using System.Text;
using dnSpy.Contracts.Disassembly.Viewer;

namespace dnSpy.Disassembly.Viewer
{
	// Token: 0x02000695 RID: 1685
	internal sealed class DisassemblyContentOutput
	{
		// Token: 0x0600335D RID: 13149 RVA: 0x000CCDEB File Offset: 0x000CAFEB
		public DisassemblyContentOutput()
		{
			this.textList = new List<DisassemblyText>();
		}

		// Token: 0x0600335E RID: 13150 RVA: 0x000CCE00 File Offset: 0x000CB000
		private void AddText(string text, object color, object reference, DisassemblyReferenceFlags flags)
		{
			if (reference == null && this.textList.Count != 0 && this.textList[this.textList.Count - 1].Color == color)
			{
				DisassemblyText last = this.textList[this.textList.Count - 1];
				this.textList[this.textList.Count - 1] = new DisassemblyText(color, last.Text + text, reference, flags);
			}
			else
			{
				this.textList.Add(new DisassemblyText(color, text, reference, flags));
			}
			this.currentLength += text.Length;
		}

		// Token: 0x0600335F RID: 13151 RVA: 0x000CCEB1 File Offset: 0x000CB0B1
		public void Write(string text, object color)
		{
			this.AddText(text, color, null, DisassemblyReferenceFlags.None);
		}

		// Token: 0x06003360 RID: 13152 RVA: 0x000CCEBD File Offset: 0x000CB0BD
		public void Write(string text, object reference, DisassemblyReferenceFlags flags, object color)
		{
			this.AddText(text, color, reference, flags);
		}

		// Token: 0x06003361 RID: 13153 RVA: 0x000CCECA File Offset: 0x000CB0CA
		public DisassemblyContent Create(DisassemblyContentKind contentKind)
		{
			return new DisassemblyContent(contentKind, this.textList.ToArray());
		}

		// Token: 0x06003362 RID: 13154 RVA: 0x000CCEE0 File Offset: 0x000CB0E0
		public override string ToString()
		{
			StringBuilder sb = new StringBuilder();
			foreach (DisassemblyText text in this.textList)
			{
				sb.Append(text.Text);
			}
			return sb.ToString();
		}

		// Token: 0x040013D3 RID: 5075
		private readonly List<DisassemblyText> textList;

		// Token: 0x040013D4 RID: 5076
		private int currentLength;
	}
}
