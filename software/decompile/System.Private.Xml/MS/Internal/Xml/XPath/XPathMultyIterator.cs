using System;
using System.Collections;
using System.Xml;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000051 RID: 81
	internal class XPathMultyIterator : ResetableIterator
	{
		// Token: 0x06000217 RID: 535 RVA: 0x00075920 File Offset: 0x00074520
		public XPathMultyIterator(ArrayList inputArray)
		{
			this.arr = new ResetableIterator[inputArray.Count];
			for (int i = 0; i < this.arr.Length; i++)
			{
				ArrayList list = (ArrayList)inputArray[i];
				this.arr[i] = new XPathArrayIterator(list);
			}
			this.Init();
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00075978 File Offset: 0x00074578
		private void Init()
		{
			for (int i = 0; i < this.arr.Length; i++)
			{
				this.Advance(i);
			}
			int num = this.arr.Length - 2;
			while (this.firstNotEmpty <= num)
			{
				if (this.SiftItem(num))
				{
					num--;
				}
			}
		}

		// Token: 0x06000219 RID: 537 RVA: 0x000759C4 File Offset: 0x000745C4
		private bool Advance(int pos)
		{
			if (!this.arr[pos].MoveNext())
			{
				if (this.firstNotEmpty != pos)
				{
					ResetableIterator resetableIterator = this.arr[pos];
					Array.Copy(this.arr, this.firstNotEmpty, this.arr, this.firstNotEmpty + 1, pos - this.firstNotEmpty);
					this.arr[this.firstNotEmpty] = resetableIterator;
				}
				this.firstNotEmpty++;
				return false;
			}
			return true;
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00075A38 File Offset: 0x00074638
		private bool SiftItem(int item)
		{
			ResetableIterator resetableIterator = this.arr[item];
			while (item + 1 < this.arr.Length)
			{
				ResetableIterator resetableIterator2 = this.arr[item + 1];
				XmlNodeOrder xmlNodeOrder = Query.CompareNodes(resetableIterator.Current, resetableIterator2.Current);
				if (xmlNodeOrder == XmlNodeOrder.Before)
				{
					break;
				}
				if (xmlNodeOrder == XmlNodeOrder.After)
				{
					this.arr[item] = resetableIterator2;
					item++;
				}
				else
				{
					this.arr[item] = resetableIterator;
					if (!this.Advance(item))
					{
						return false;
					}
					resetableIterator = this.arr[item];
				}
			}
			this.arr[item] = resetableIterator;
			return true;
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00075AB8 File Offset: 0x000746B8
		public override void Reset()
		{
			this.firstNotEmpty = 0;
			this.position = 0;
			for (int i = 0; i < this.arr.Length; i++)
			{
				this.arr[i].Reset();
			}
			this.Init();
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00075AF9 File Offset: 0x000746F9
		public XPathMultyIterator(XPathMultyIterator it)
		{
			this.arr = (ResetableIterator[])it.arr.Clone();
			this.firstNotEmpty = it.firstNotEmpty;
			this.position = it.position;
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00075B2F File Offset: 0x0007472F
		public override XPathNodeIterator Clone()
		{
			return new XPathMultyIterator(this);
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600021E RID: 542 RVA: 0x00075B37 File Offset: 0x00074737
		public override XPathNavigator Current
		{
			get
			{
				return this.arr[this.firstNotEmpty].Current;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600021F RID: 543 RVA: 0x00075B4B File Offset: 0x0007474B
		public override int CurrentPosition
		{
			get
			{
				return this.position;
			}
		}

		// Token: 0x06000220 RID: 544 RVA: 0x00075B54 File Offset: 0x00074754
		public override bool MoveNext()
		{
			if (this.firstNotEmpty >= this.arr.Length)
			{
				return false;
			}
			if (this.position != 0)
			{
				if (this.Advance(this.firstNotEmpty))
				{
					this.SiftItem(this.firstNotEmpty);
				}
				if (this.firstNotEmpty >= this.arr.Length)
				{
					return false;
				}
			}
			this.position++;
			return true;
		}

		// Token: 0x040000E1 RID: 225
		protected ResetableIterator[] arr;

		// Token: 0x040000E2 RID: 226
		protected int firstNotEmpty;

		// Token: 0x040000E3 RID: 227
		protected int position;
	}
}
