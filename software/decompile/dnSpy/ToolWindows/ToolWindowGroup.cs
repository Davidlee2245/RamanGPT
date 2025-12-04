using System;
using System.Collections.Generic;
using System.Linq;
using dnSpy.Contracts.Tabs;
using dnSpy.Contracts.ToolWindows;

namespace dnSpy.ToolWindows
{
	// Token: 0x02000012 RID: 18
	internal sealed class ToolWindowGroup : IToolWindowGroup
	{
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x00003BEC File Offset: 0x00001DEC
		public ITabGroup TabGroup { get; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00003BF4 File Offset: 0x00001DF4
		public IToolWindowGroupService ToolWindowGroupService { get; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x00003BFC File Offset: 0x00001DFC
		private IEnumerable<TabContentImpl> TabContentImpls
		{
			get
			{
				return this.TabGroup.TabContents.Cast<TabContentImpl>();
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00003C0E File Offset: 0x00001E0E
		public IEnumerable<ToolWindowContent> TabContents
		{
			get
			{
				return from a in this.TabContentImpls
				select a.Content;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000AA RID: 170 RVA: 0x00003C3A File Offset: 0x00001E3A
		// (set) Token: 0x060000AB RID: 171 RVA: 0x00003C58 File Offset: 0x00001E58
		public ToolWindowContent ActiveTabContent
		{
			get
			{
				TabContentImpl tabContentImpl = (TabContentImpl)this.TabGroup.ActiveTabContent;
				if (tabContentImpl == null)
				{
					return null;
				}
				return tabContentImpl.Content;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				TabContentImpl impl = this.GetTabContentImpl(value);
				ITabGroup tabGroup = this.TabGroup;
				TabContentImpl tabContentImpl = impl;
				if (tabContentImpl == null)
				{
					throw new ArgumentException();
				}
				tabGroup.ActiveTabContent = tabContentImpl;
			}
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00003C91 File Offset: 0x00001E91
		public ToolWindowGroup(IToolWindowGroupService toolWindowGroupService, ITabGroup tabGroup)
		{
			this.ToolWindowGroupService = toolWindowGroupService;
			this.TabGroup = tabGroup;
			this.TabGroup.Tag = this;
			this.TabGroup.TabContentAttached += this.TabGroup_TabContentAttached;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00003CCC File Offset: 0x00001ECC
		private void TabGroup_TabContentAttached(object sender, TabContentAttachedEventArgs e)
		{
			TabContentImpl impl = e.TabContent as TabContentImpl;
			if (impl == null)
			{
				return;
			}
			if (e.Attached)
			{
				impl.Owner = this;
				return;
			}
			impl.Owner = null;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00003D00 File Offset: 0x00001F00
		public static ToolWindowGroup GetToolWindowGroup(ITabGroup tabGroup)
		{
			return (ToolWindowGroup)((tabGroup != null) ? tabGroup.Tag : null);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00003D14 File Offset: 0x00001F14
		private TabContentImpl GetTabContentImpl(ToolWindowContent content)
		{
			return this.TabContentImpls.FirstOrDefault((TabContentImpl a) => a.Content == content);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00003D45 File Offset: 0x00001F45
		public void Add(ToolWindowContent content)
		{
			this.TabGroup.Add(new TabContentImpl(this, content));
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00003D5C File Offset: 0x00001F5C
		public void Close(ToolWindowContent content)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			TabContentImpl impl = this.GetTabContentImpl(content);
			if (impl == null)
			{
				return;
			}
			this.TabGroup.Close(impl);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00003D8F File Offset: 0x00001F8F
		public void Close(TabContentImpl impl)
		{
			this.TabGroup.Close(impl);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00003DA0 File Offset: 0x00001FA0
		public void MoveTo(IToolWindowGroup destGroup, ToolWindowContent content)
		{
			if (destGroup == null)
			{
				throw new ArgumentNullException("destGroup");
			}
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			TabContentImpl impl = this.GetTabContentImpl(content);
			if (impl == null)
			{
				throw new InvalidOperationException();
			}
			if (destGroup == this)
			{
				return;
			}
			ToolWindowGroup toolWindowGroup = destGroup as ToolWindowGroup;
			if (toolWindowGroup == null)
			{
				throw new InvalidOperationException();
			}
			impl.PrepareMove();
			this.Close(impl);
			impl = new TabContentImpl(toolWindowGroup, content);
			impl.PrepareMove();
			toolWindowGroup.TabGroup.Add(impl);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00003E14 File Offset: 0x00002014
		public void SetFocus(TabContentImpl impl)
		{
			this.TabGroup.SetFocus(impl);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00003E24 File Offset: 0x00002024
		public void SetFocus(ToolWindowContent content)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			TabContentImpl impl = this.GetTabContentImpl(content);
			if (impl == null)
			{
				return;
			}
			this.TabGroup.SetFocus(impl);
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00003E57 File Offset: 0x00002057
		public bool CloseActiveTabCanExecute
		{
			get
			{
				return this.TabGroup.CloseActiveTabCanExecute;
			}
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00003E64 File Offset: 0x00002064
		public void CloseActiveTab()
		{
			this.TabGroup.CloseActiveTab();
		}
	}
}
