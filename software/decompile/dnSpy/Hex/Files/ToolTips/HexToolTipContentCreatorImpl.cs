using System;
using System.Collections.Generic;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.ToolTips;
using dnSpy.Contracts.Hex.Text;

namespace dnSpy.Hex.Files.ToolTips
{
	// Token: 0x020003AE RID: 942
	internal sealed class HexToolTipContentCreatorImpl : HexToolTipContentCreator
	{
		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x0600200F RID: 8207 RVA: 0x0007DFD4 File Offset: 0x0007C1D4
		// (set) Token: 0x06002010 RID: 8208 RVA: 0x0007DFDC File Offset: 0x0007C1DC
		public override object Image { get; set; }

		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x06002011 RID: 8209 RVA: 0x0007DFE8 File Offset: 0x0007C1E8
		public override HexFieldFormatter Writer
		{
			get
			{
				return this.writerStateList[this.writerStateList.Count - 1].Formatter;
			}
		}

		// Token: 0x06002012 RID: 8210 RVA: 0x0007E015 File Offset: 0x0007C215
		public HexToolTipContentCreatorImpl(HexFieldFormatterFactory hexFieldFormatterFactory)
		{
			if (hexFieldFormatterFactory == null)
			{
				throw new ArgumentNullException("hexFieldFormatterFactory");
			}
			this.hexFieldFormatterFactory = hexFieldFormatterFactory;
			this.writerStateList = new List<HexToolTipContentCreatorImpl.WriterState>();
			this.CreateNewWriter();
		}

		// Token: 0x06002013 RID: 8211 RVA: 0x0007E048 File Offset: 0x0007C248
		public override HexFieldFormatter CreateNewWriter()
		{
			HexToolTipContentCreatorImpl.HexTextWriterImpl writer = new HexToolTipContentCreatorImpl.HexTextWriterImpl();
			HexFieldFormatter formatter = this.hexFieldFormatterFactory.Create(writer);
			this.writerStateList.Add(new HexToolTipContentCreatorImpl.WriterState(writer, formatter));
			return formatter;
		}

		// Token: 0x06002014 RID: 8212 RVA: 0x0007E07C File Offset: 0x0007C27C
		public override HexToolTipContent Create()
		{
			List<HexClassifiedTextCollection> list = new List<HexClassifiedTextCollection>(this.writerStateList.Count);
			foreach (HexToolTipContentCreatorImpl.WriterState state in this.writerStateList)
			{
				list.Add(new HexClassifiedTextCollection(state.Writer.AllText.ToArray()));
			}
			return new HexToolTipContent(list.ToArray(), this.Image);
		}

		// Token: 0x04000BD7 RID: 3031
		private readonly HexFieldFormatterFactory hexFieldFormatterFactory;

		// Token: 0x04000BD8 RID: 3032
		private readonly List<HexToolTipContentCreatorImpl.WriterState> writerStateList;

		// Token: 0x02000A56 RID: 2646
		private readonly struct WriterState
		{
			// Token: 0x1700117B RID: 4475
			// (get) Token: 0x060042F5 RID: 17141 RVA: 0x000FA34F File Offset: 0x000F854F
			public HexToolTipContentCreatorImpl.HexTextWriterImpl Writer { get; }

			// Token: 0x1700117C RID: 4476
			// (get) Token: 0x060042F6 RID: 17142 RVA: 0x000FA357 File Offset: 0x000F8557
			public HexFieldFormatter Formatter { get; }

			// Token: 0x060042F7 RID: 17143 RVA: 0x000FA35F File Offset: 0x000F855F
			public WriterState(HexToolTipContentCreatorImpl.HexTextWriterImpl writer, HexFieldFormatter formatter)
			{
				this.Writer = writer;
				this.Formatter = formatter;
			}
		}

		// Token: 0x02000A57 RID: 2647
		private sealed class HexTextWriterImpl : HexTextWriter
		{
			// Token: 0x1700117D RID: 4477
			// (get) Token: 0x060042F8 RID: 17144 RVA: 0x000FA36F File Offset: 0x000F856F
			public List<HexClassifiedText> AllText { get; } = new List<HexClassifiedText>();

			// Token: 0x060042F9 RID: 17145 RVA: 0x000FA377 File Offset: 0x000F8577
			public override void Write(string text, string tag)
			{
				this.AllText.Add(new HexClassifiedText(text, tag));
			}
		}
	}
}
