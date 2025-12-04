using System;
using System.Collections.Generic;
using dnSpy.Contracts.Output;
using dnSpy.Contracts.Text;

namespace dnSpy.Output
{
	// Token: 0x02000243 RID: 579
	internal sealed class NotPresentOutputWriter : IOutputTextPane, IOutputWriter, ITextColorWriter
	{
		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x06001581 RID: 5505 RVA: 0x000577D6 File Offset: 0x000559D6
		public Guid Guid
		{
			get
			{
				return this.guid;
			}
		}

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x06001582 RID: 5506 RVA: 0x000577E0 File Offset: 0x000559E0
		private IOutputTextPane TextPane
		{
			get
			{
				if (this.textPane != null)
				{
					return this.textPane;
				}
				return (this.textPane = this.outputService.Find(this.guid)) ?? NullOutputTextPane.Instance;
			}
		}

		// Token: 0x06001583 RID: 5507 RVA: 0x0005781F File Offset: 0x00055A1F
		public NotPresentOutputWriter(OutputService outputService, Guid guid)
		{
			this.outputService = outputService;
			this.guid = guid;
		}

		// Token: 0x06001584 RID: 5508 RVA: 0x00057835 File Offset: 0x00055A35
		public ICachedWriter CreateWriter()
		{
			return new CachedWriter(this);
		}

		// Token: 0x06001585 RID: 5509 RVA: 0x0005783D File Offset: 0x00055A3D
		public void WriteLine(object color, string s)
		{
			this.TextPane.WriteLine(color, s);
		}

		// Token: 0x06001586 RID: 5510 RVA: 0x0005784C File Offset: 0x00055A4C
		public void WriteLine(TextColor color, string s)
		{
			this.TextPane.WriteLine(color, s);
		}

		// Token: 0x06001587 RID: 5511 RVA: 0x0005785B File Offset: 0x00055A5B
		public void Write(IEnumerable<ColorAndText> text)
		{
			this.TextPane.Write(text);
		}

		// Token: 0x06001588 RID: 5512 RVA: 0x00057869 File Offset: 0x00055A69
		public void Clear()
		{
			this.TextPane.Clear();
		}

		// Token: 0x06001589 RID: 5513 RVA: 0x00057876 File Offset: 0x00055A76
		public string GetText()
		{
			return this.TextPane.GetText();
		}

		// Token: 0x0600158A RID: 5514 RVA: 0x00057883 File Offset: 0x00055A83
		public void Write(object color, string s)
		{
			this.TextPane.Write(color, s);
		}

		// Token: 0x0600158B RID: 5515 RVA: 0x00057892 File Offset: 0x00055A92
		public void Write(TextColor color, string s)
		{
			this.TextPane.Write(color, s);
		}

		// Token: 0x0400080B RID: 2059
		private readonly OutputService outputService;

		// Token: 0x0400080C RID: 2060
		private readonly Guid guid;

		// Token: 0x0400080D RID: 2061
		private IOutputTextPane textPane;
	}
}
