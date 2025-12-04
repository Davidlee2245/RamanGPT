using System;
using dnSpy.Contracts.Bookmarks.DotNet;
using dnSpy.Contracts.Metadata;

namespace dnSpy.Bookmarks.DotNet
{
	// Token: 0x0200073D RID: 1853
	internal sealed class DotNetTokenBookmarkLocationImpl : DotNetTokenBookmarkLocation, IDotNetBookmarkLocation
	{
		// Token: 0x17000F18 RID: 3864
		// (get) Token: 0x060037D3 RID: 14291 RVA: 0x000DA7CA File Offset: 0x000D89CA
		public override string Type
		{
			get
			{
				return "DotNetToken";
			}
		}

		// Token: 0x17000F19 RID: 3865
		// (get) Token: 0x060037D4 RID: 14292 RVA: 0x000DA7D1 File Offset: 0x000D89D1
		public override ModuleId Module { get; }

		// Token: 0x17000F1A RID: 3866
		// (get) Token: 0x060037D5 RID: 14293 RVA: 0x000DA7D9 File Offset: 0x000D89D9
		public override uint Token { get; }

		// Token: 0x17000F1B RID: 3867
		// (get) Token: 0x060037D6 RID: 14294 RVA: 0x000DA7E1 File Offset: 0x000D89E1
		// (set) Token: 0x060037D7 RID: 14295 RVA: 0x000DA7E9 File Offset: 0x000D89E9
		public DotNetBookmarkLocationFormatter Formatter { get; set; }

		// Token: 0x060037D8 RID: 14296 RVA: 0x000DA7F2 File Offset: 0x000D89F2
		public DotNetTokenBookmarkLocationImpl(ModuleId module, uint token)
		{
			this.Module = module;
			this.Token = token;
		}

		// Token: 0x060037D9 RID: 14297 RVA: 0x000DA808 File Offset: 0x000D8A08
		protected override void CloseCore()
		{
		}

		// Token: 0x060037DA RID: 14298 RVA: 0x000DA80C File Offset: 0x000D8A0C
		public override bool Equals(object obj)
		{
			DotNetTokenBookmarkLocationImpl other = obj as DotNetTokenBookmarkLocationImpl;
			return other != null && this.Module == other.Module && this.Token == other.Token;
		}

		// Token: 0x060037DB RID: 14299 RVA: 0x000DA848 File Offset: 0x000D8A48
		public override int GetHashCode()
		{
			return this.Module.GetHashCode() ^ (int)this.Token;
		}
	}
}
