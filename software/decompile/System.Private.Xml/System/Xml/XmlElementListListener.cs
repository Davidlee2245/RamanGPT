using System;

namespace System.Xml
{
	// Token: 0x0200025B RID: 603
	internal class XmlElementListListener
	{
		// Token: 0x06001A47 RID: 6727 RVA: 0x000ECDBC File Offset: 0x000EB9BC
		internal XmlElementListListener(XmlDocument doc, XmlElementList elemList)
		{
			this._doc = doc;
			this._elemList = new WeakReference(elemList);
			this._nodeChangeHandler = new XmlNodeChangedEventHandler(this.OnListChanged);
			doc.NodeInserted += this._nodeChangeHandler;
			doc.NodeRemoved += this._nodeChangeHandler;
		}

		// Token: 0x06001A48 RID: 6728 RVA: 0x000ECE0C File Offset: 0x000EBA0C
		private void OnListChanged(object sender, XmlNodeChangedEventArgs args)
		{
			lock (this)
			{
				if (this._elemList != null)
				{
					XmlElementList xmlElementList = (XmlElementList)this._elemList.Target;
					if (xmlElementList != null)
					{
						xmlElementList.ConcurrencyCheck(args);
					}
					else
					{
						this._doc.NodeInserted -= this._nodeChangeHandler;
						this._doc.NodeRemoved -= this._nodeChangeHandler;
						this._elemList = null;
					}
				}
			}
		}

		// Token: 0x06001A49 RID: 6729 RVA: 0x000ECE90 File Offset: 0x000EBA90
		internal void Unregister()
		{
			lock (this)
			{
				if (this._elemList != null)
				{
					this._doc.NodeInserted -= this._nodeChangeHandler;
					this._doc.NodeRemoved -= this._nodeChangeHandler;
					this._elemList = null;
				}
			}
		}

		// Token: 0x04000DA3 RID: 3491
		private WeakReference _elemList;

		// Token: 0x04000DA4 RID: 3492
		private readonly XmlDocument _doc;

		// Token: 0x04000DA5 RID: 3493
		private readonly XmlNodeChangedEventHandler _nodeChangeHandler;
	}
}
