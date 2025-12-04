using System;
using dnSpy.Contracts.Bookmarks.DotNet;
using dnSpy.Contracts.Metadata;

namespace dnSpy.Bookmarks.DotNet
{
	// Token: 0x0200073B RID: 1851
	internal sealed class DotNetMethodBodyBookmarkLocationImpl : DotNetMethodBodyBookmarkLocation, IDotNetBookmarkLocation
	{
		// Token: 0x17000F13 RID: 3859
		// (get) Token: 0x060037C7 RID: 14279 RVA: 0x000DA6A6 File Offset: 0x000D88A6
		public override string Type
		{
			get
			{
				return "DotNetBody";
			}
		}

		// Token: 0x17000F14 RID: 3860
		// (get) Token: 0x060037C8 RID: 14280 RVA: 0x000DA6AD File Offset: 0x000D88AD
		public override ModuleId Module { get; }

		// Token: 0x17000F15 RID: 3861
		// (get) Token: 0x060037C9 RID: 14281 RVA: 0x000DA6B5 File Offset: 0x000D88B5
		public override uint Token { get; }

		// Token: 0x17000F16 RID: 3862
		// (get) Token: 0x060037CA RID: 14282 RVA: 0x000DA6BD File Offset: 0x000D88BD
		public override uint Offset { get; }

		// Token: 0x17000F17 RID: 3863
		// (get) Token: 0x060037CB RID: 14283 RVA: 0x000DA6C5 File Offset: 0x000D88C5
		// (set) Token: 0x060037CC RID: 14284 RVA: 0x000DA6CD File Offset: 0x000D88CD
		public DotNetBookmarkLocationFormatter Formatter { get; set; }

		// Token: 0x060037CD RID: 14285 RVA: 0x000DA6D6 File Offset: 0x000D88D6
		public DotNetMethodBodyBookmarkLocationImpl(ModuleId module, uint token, uint offset)
		{
			this.Module = module;
			this.Token = token;
			this.Offset = offset;
		}

		// Token: 0x060037CE RID: 14286 RVA: 0x000DA6F3 File Offset: 0x000D88F3
		protected override void CloseCore()
		{
		}

		// Token: 0x060037CF RID: 14287 RVA: 0x000DA6F8 File Offset: 0x000D88F8
		public override bool Equals(object obj)
		{
			DotNetMethodBodyBookmarkLocationImpl other = obj as DotNetMethodBodyBookmarkLocationImpl;
			return other != null && this.Module == other.Module && this.Token == other.Token && this.Offset == other.Offset;
		}

		// Token: 0x060037D0 RID: 14288 RVA: 0x000DA740 File Offset: 0x000D8940
		public override int GetHashCode()
		{
			return this.Module.GetHashCode() ^ (int)this.Token ^ (int)this.Offset;
		}
	}
}
