using System;

namespace System.Windows.Media.Composition
{
	// Token: 0x02000410 RID: 1040
	internal struct VisualProxy
	{
		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x06002BDC RID: 11228 RVA: 0x0011C9F8 File Offset: 0x0011AFF8
		internal int Count
		{
			get
			{
				if (this._tail != null)
				{
					int num = this._tail.Length;
					bool flag = this._tail[num - 1].Channel == null;
					return 1 + num - (flag ? 1 : 0);
				}
				if (this._head.Channel != null)
				{
					return 1;
				}
				return 0;
			}
		}

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x06002BDD RID: 11229 RVA: 0x0011CA49 File Offset: 0x0011B049
		internal bool IsOnAnyChannel
		{
			get
			{
				return this.Count != 0;
			}
		}

		// Token: 0x06002BDE RID: 11230 RVA: 0x0011CA54 File Offset: 0x0011B054
		internal bool IsOnChannel(DUCE.Channel channel)
		{
			int num = this.Find(channel);
			if (num == -2)
			{
				return false;
			}
			if (num == -1)
			{
				return !this._head.Handle.IsNull;
			}
			return !this._tail[num].Handle.IsNull;
		}

		// Token: 0x06002BDF RID: 11231 RVA: 0x0011CAA4 File Offset: 0x0011B0A4
		internal bool CreateOrAddRefOnChannel(object instance, DUCE.Channel channel, DUCE.ResourceType resourceType)
		{
			int num = this.Find(channel);
			int count = this.Count;
			if (num == -2)
			{
				if (this._head.Channel == null)
				{
					this._head.Channel = channel;
					this._head.Flags = VisualProxyFlags.None;
					channel.CreateOrAddRefOnChannel(instance, ref this._head.Handle, resourceType);
				}
				else
				{
					if (this._tail == null)
					{
						this._tail = new VisualProxy.Proxy[2];
					}
					else if (count > this._tail.Length)
					{
						this.ResizeTail(2);
					}
					VisualProxy.Proxy proxy;
					proxy.Channel = channel;
					proxy.Flags = VisualProxyFlags.None;
					proxy.Handle = DUCE.ResourceHandle.Null;
					channel.CreateOrAddRefOnChannel(instance, ref proxy.Handle, resourceType);
					this._tail[count - 1] = proxy;
				}
				return true;
			}
			if (num == -1)
			{
				channel.CreateOrAddRefOnChannel(instance, ref this._head.Handle, resourceType);
			}
			else
			{
				channel.CreateOrAddRefOnChannel(instance, ref this._tail[num].Handle, resourceType);
			}
			return false;
		}

		// Token: 0x06002BE0 RID: 11232 RVA: 0x0011CBA0 File Offset: 0x0011B1A0
		internal bool ReleaseOnChannel(DUCE.Channel channel)
		{
			int num = this.Find(channel);
			bool flag = false;
			int count = this.Count;
			if (num == -1)
			{
				if (channel.ReleaseOnChannel(this._head.Handle))
				{
					if (count == 1)
					{
						this._head = default(VisualProxy.Proxy);
					}
					else
					{
						this._head = this._tail[count - 2];
					}
					flag = true;
				}
			}
			else
			{
				if (num < 0)
				{
					return false;
				}
				if (channel.ReleaseOnChannel(this._tail[num].Handle))
				{
					if (num != count - 2)
					{
						this._tail[num] = this._tail[count - 2];
					}
					flag = true;
				}
			}
			if (flag && this._tail != null)
			{
				if (count == 2)
				{
					this._tail = null;
				}
				else if (count == this._tail.Length)
				{
					this.ResizeTail(-2);
				}
				else
				{
					this._tail[count - 2] = default(VisualProxy.Proxy);
				}
			}
			return flag;
		}

		// Token: 0x06002BE1 RID: 11233 RVA: 0x0011CC84 File Offset: 0x0011B284
		internal DUCE.Channel GetChannel(int index)
		{
			if (index < this.Count)
			{
				if (index == 0)
				{
					return this._head.Channel;
				}
				if (index > 0)
				{
					return this._tail[index - 1].Channel;
				}
			}
			return null;
		}

		// Token: 0x06002BE2 RID: 11234 RVA: 0x0011CCB7 File Offset: 0x0011B2B7
		internal DUCE.ResourceHandle GetHandle(DUCE.Channel channel)
		{
			return this.GetHandle(this.Find(channel) + 1);
		}

		// Token: 0x06002BE3 RID: 11235 RVA: 0x0011CCC8 File Offset: 0x0011B2C8
		internal DUCE.ResourceHandle GetHandle(int index)
		{
			if (index < this.Count)
			{
				if (index == 0)
				{
					return this._head.Handle;
				}
				if (index > 0)
				{
					return this._tail[index - 1].Handle;
				}
			}
			return DUCE.ResourceHandle.Null;
		}

		// Token: 0x06002BE4 RID: 11236 RVA: 0x0011CCFF File Offset: 0x0011B2FF
		internal VisualProxyFlags GetFlags(DUCE.Channel channel)
		{
			return this.GetFlags(this.Find(channel) + 1);
		}

		// Token: 0x06002BE5 RID: 11237 RVA: 0x0011CD10 File Offset: 0x0011B310
		internal VisualProxyFlags GetFlags(int index)
		{
			if (index < this.Count)
			{
				if (index == 0)
				{
					return this._head.Flags;
				}
				if (index > 0)
				{
					return this._tail[index - 1].Flags;
				}
			}
			return VisualProxyFlags.None;
		}

		// Token: 0x06002BE6 RID: 11238 RVA: 0x0011CD43 File Offset: 0x0011B343
		internal void SetFlags(DUCE.Channel channel, bool value, VisualProxyFlags flags)
		{
			this.SetFlags(this.Find(channel) + 1, value, flags);
		}

		// Token: 0x06002BE7 RID: 11239 RVA: 0x0011CD58 File Offset: 0x0011B358
		internal void SetFlags(int index, bool value, VisualProxyFlags flags)
		{
			if (index < this.Count)
			{
				if (index == 0)
				{
					this._head.Flags = (value ? (this._head.Flags | flags) : (this._head.Flags & ~flags));
					return;
				}
				if (index > 0)
				{
					this._tail[index - 1].Flags = (value ? (this._tail[index - 1].Flags | flags) : (this._tail[index - 1].Flags & ~flags));
				}
			}
		}

		// Token: 0x06002BE8 RID: 11240 RVA: 0x0011CDE4 File Offset: 0x0011B3E4
		internal void SetFlagsOnAllChannels(bool value, VisualProxyFlags flags)
		{
			if (this._head.Channel != null)
			{
				this._head.Flags = (value ? (this._head.Flags | flags) : (this._head.Flags & ~flags));
				int i = 0;
				int num = this.Count - 1;
				while (i < num)
				{
					this._tail[i].Flags = (value ? (this._tail[i].Flags | flags) : (this._tail[i].Flags & ~flags));
					i++;
				}
			}
		}

		// Token: 0x06002BE9 RID: 11241 RVA: 0x0011CE7C File Offset: 0x0011B47C
		internal bool CheckFlagsOnAllChannels(VisualProxyFlags conjunctionFlags)
		{
			if (this._head.Channel != null)
			{
				if ((this._head.Flags & conjunctionFlags) != conjunctionFlags)
				{
					return false;
				}
				int i = 0;
				int num = this.Count - 1;
				while (i < num)
				{
					if ((this._tail[i].Flags & conjunctionFlags) != conjunctionFlags)
					{
						return false;
					}
					i++;
				}
			}
			return true;
		}

		// Token: 0x06002BEA RID: 11242 RVA: 0x0011CED8 File Offset: 0x0011B4D8
		private int Find(DUCE.Channel channel)
		{
			if (this._head.Channel == channel)
			{
				return -1;
			}
			if (this._tail != null)
			{
				int i = 0;
				int num = this.Count - 1;
				while (i < num)
				{
					if (this._tail[i].Channel == channel)
					{
						return i;
					}
					i++;
				}
			}
			return -2;
		}

		// Token: 0x06002BEB RID: 11243 RVA: 0x0011CF2C File Offset: 0x0011B52C
		private void ResizeTail(int delta)
		{
			int num = this._tail.Length + delta;
			VisualProxy.Proxy[] array = new VisualProxy.Proxy[num];
			Array.Copy(this._tail, array, Math.Min(this._tail.Length, num));
			this._tail = array;
		}

		// Token: 0x04001DFF RID: 7679
		private const int PROXY_NOT_FOUND = -2;

		// Token: 0x04001E00 RID: 7680
		private const int PROXY_STORED_INLINE = -1;

		// Token: 0x04001E01 RID: 7681
		private VisualProxy.Proxy _head;

		// Token: 0x04001E02 RID: 7682
		private VisualProxy.Proxy[] _tail;

		// Token: 0x020008EA RID: 2282
		private struct Proxy
		{
			// Token: 0x040031CA RID: 12746
			internal DUCE.Channel Channel;

			// Token: 0x040031CB RID: 12747
			internal VisualProxyFlags Flags;

			// Token: 0x040031CC RID: 12748
			internal DUCE.ResourceHandle Handle;
		}
	}
}
