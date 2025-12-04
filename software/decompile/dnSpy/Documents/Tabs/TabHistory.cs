using System;
using System.Collections.Generic;
using dnSpy.Contracts.Documents.Tabs;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005DF RID: 1503
	internal sealed class TabHistory
	{
		// Token: 0x17000CBA RID: 3258
		// (get) Token: 0x06002E8C RID: 11916 RVA: 0x000BC5D5 File Offset: 0x000BA7D5
		public DocumentTabContent Current
		{
			get
			{
				return this.current;
			}
		}

		// Token: 0x06002E8D RID: 11917 RVA: 0x000BC5DD File Offset: 0x000BA7DD
		public TabHistory()
		{
			this.oldList = new List<TabContentState>();
			this.newList = new List<TabContentState>();
		}

		// Token: 0x06002E8E RID: 11918 RVA: 0x000BC5FC File Offset: 0x000BA7FC
		public void SetCurrent(DocumentTabContent content, bool saveCurrent)
		{
			if (saveCurrent && this.current != null)
			{
				List<TabContentState> list = this.oldList;
				DocumentTabContent documentTabContent = this.current;
				IDocumentTab documentTab = this.current.DocumentTab;
				list.Add(new TabContentState(documentTabContent, (documentTab != null) ? documentTab.UIContext.CreateUIState() : null));
			}
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			this.current = content;
			foreach (TabContentState state in this.newList)
			{
				this.Dispose(state.DocumentTabContent);
			}
			this.newList.Clear();
		}

		// Token: 0x06002E8F RID: 11919 RVA: 0x000BC6B4 File Offset: 0x000BA8B4
		public void OverwriteCurrent(DocumentTabContent content)
		{
			this.Dispose(this.current);
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			this.current = content;
		}

		// Token: 0x17000CBB RID: 3259
		// (get) Token: 0x06002E90 RID: 11920 RVA: 0x000BC6D8 File Offset: 0x000BA8D8
		public bool CanNavigateBackward
		{
			get
			{
				return this.oldList.Count > 0;
			}
		}

		// Token: 0x17000CBC RID: 3260
		// (get) Token: 0x06002E91 RID: 11921 RVA: 0x000BC6E8 File Offset: 0x000BA8E8
		public bool CanNavigateForward
		{
			get
			{
				return this.newList.Count > 0;
			}
		}

		// Token: 0x06002E92 RID: 11922 RVA: 0x000BC6F8 File Offset: 0x000BA8F8
		public object NavigateBackward()
		{
			if (this.oldList.Count == 0)
			{
				return null;
			}
			TabContentState old = this.oldList[this.oldList.Count - 1];
			this.oldList.RemoveAt(this.oldList.Count - 1);
			List<TabContentState> list = this.newList;
			DocumentTabContent documentTabContent = this.current;
			IDocumentTab documentTab = this.current.DocumentTab;
			list.Add(new TabContentState(documentTabContent, (documentTab != null) ? documentTab.UIContext.CreateUIState() : null));
			this.current = old.DocumentTabContent;
			return old.UIState;
		}

		// Token: 0x06002E93 RID: 11923 RVA: 0x000BC78C File Offset: 0x000BA98C
		public object NavigateForward()
		{
			if (this.newList.Count == 0)
			{
				return null;
			}
			TabContentState old = this.newList[this.newList.Count - 1];
			this.newList.RemoveAt(this.newList.Count - 1);
			List<TabContentState> list = this.oldList;
			DocumentTabContent documentTabContent = this.current;
			IDocumentTab documentTab = this.current.DocumentTab;
			list.Add(new TabContentState(documentTabContent, (documentTab != null) ? documentTab.UIContext.CreateUIState() : null));
			this.current = old.DocumentTabContent;
			return old.UIState;
		}

		// Token: 0x06002E94 RID: 11924 RVA: 0x000BC81F File Offset: 0x000BAA1F
		public void RemoveFromBackwardList(Func<DocumentTabContent, bool> handler)
		{
			this.Remove(this.oldList, handler);
		}

		// Token: 0x06002E95 RID: 11925 RVA: 0x000BC82E File Offset: 0x000BAA2E
		public void RemoveFromForwardList(Func<DocumentTabContent, bool> handler)
		{
			this.Remove(this.newList, handler);
		}

		// Token: 0x06002E96 RID: 11926 RVA: 0x000BC840 File Offset: 0x000BAA40
		private void Remove(List<TabContentState> list, Func<DocumentTabContent, bool> handler)
		{
			for (int i = list.Count - 1; i >= 0; i--)
			{
				if (handler(list[i].DocumentTabContent))
				{
					this.Dispose(list[i].DocumentTabContent);
					list.RemoveAt(i);
				}
			}
		}

		// Token: 0x06002E97 RID: 11927 RVA: 0x000BC894 File Offset: 0x000BAA94
		public void Dispose()
		{
			foreach (TabContentState state in this.oldList)
			{
				this.Dispose(state.DocumentTabContent);
			}
			this.oldList.Clear();
			foreach (TabContentState state2 in this.newList)
			{
				this.Dispose(state2.DocumentTabContent);
			}
			this.newList.Clear();
			this.Dispose(this.current);
			this.current = null;
		}

		// Token: 0x06002E98 RID: 11928 RVA: 0x000BC960 File Offset: 0x000BAB60
		private void Dispose(DocumentTabContent documentTabContent)
		{
			IDisposable disposable = documentTabContent as IDisposable;
			if (disposable == null)
			{
				return;
			}
			disposable.Dispose();
		}

		// Token: 0x040011D7 RID: 4567
		private readonly List<TabContentState> oldList;

		// Token: 0x040011D8 RID: 4568
		private readonly List<TabContentState> newList;

		// Token: 0x040011D9 RID: 4569
		private DocumentTabContent current;
	}
}
