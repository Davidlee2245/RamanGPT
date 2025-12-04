using System;
using dnlib.DotNet;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Bookmarks.DotNet;
using dnSpy.Contracts.Text;

namespace dnSpy.Bookmarks.DotNet
{
	// Token: 0x0200073A RID: 1850
	internal sealed class DotNetTokenBookmarkLocationFormatterImpl : DotNetBookmarkLocationFormatter
	{
		// Token: 0x060037C5 RID: 14277 RVA: 0x000DA61A File Offset: 0x000D881A
		public DotNetTokenBookmarkLocationFormatterImpl(BookmarkFormatterServiceImpl owner, DotNetTokenBookmarkLocationImpl location) : base(owner, location)
		{
			if (location == null)
			{
				throw new ArgumentNullException("location");
			}
			this.location = location;
		}

		// Token: 0x060037C6 RID: 14278 RVA: 0x000DA63C File Offset: 0x000D883C
		protected override bool WriteLocationCore(ITextColorWriter output, BookmarkLocationFormatterOptions options)
		{
			WeakReference weakReference = this.weakMember;
			IMemberDef def = (((weakReference != null) ? weakReference.Target : null) as IMemberDef) ?? base.GetDefinition<IMemberDef>();
			if (def == null)
			{
				return false;
			}
			WeakReference weakReference2 = this.weakMember;
			if (((weakReference2 != null) ? weakReference2.Target : null) != def)
			{
				this.weakMember = new WeakReference(def);
			}
			base.MethodDecompiler.Write(output, def, base.GetFormatterOptions(options));
			return true;
		}

		// Token: 0x04001566 RID: 5478
		private readonly DotNetTokenBookmarkLocation location;

		// Token: 0x04001567 RID: 5479
		private WeakReference weakMember;
	}
}
