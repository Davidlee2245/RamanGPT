using System;
using System.Windows.Media.Composition;

namespace System.Windows.Media
{
	// Token: 0x02000414 RID: 1044
	internal sealed class RenderContext
	{
		// Token: 0x06002C1D RID: 11293 RVA: 0x00084533 File Offset: 0x00082B33
		internal RenderContext()
		{
		}

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x06002C1E RID: 11294 RVA: 0x0011D3D4 File Offset: 0x0011B9D4
		internal DUCE.Channel Channel
		{
			get
			{
				return this._channel;
			}
		}

		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x06002C1F RID: 11295 RVA: 0x0011D3DC File Offset: 0x0011B9DC
		internal DUCE.ResourceHandle Root
		{
			get
			{
				return this._root;
			}
		}

		// Token: 0x06002C20 RID: 11296 RVA: 0x0011D3E4 File Offset: 0x0011B9E4
		internal void Initialize(DUCE.Channel channel, DUCE.ResourceHandle root)
		{
			this._channel = channel;
			this._root = root;
		}

		// Token: 0x04001E06 RID: 7686
		private DUCE.Channel _channel;

		// Token: 0x04001E07 RID: 7687
		private DUCE.ResourceHandle _root;
	}
}
