using System;
using dnlib.DotNet;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Bookmarks.DotNet;
using dnSpy.Contracts.Text;

namespace dnSpy.Bookmarks.DotNet
{
	// Token: 0x02000739 RID: 1849
	internal sealed class DotNetMethodBodyBookmarkLocationFormatterImpl : DotNetBookmarkLocationFormatter
	{
		// Token: 0x060037C2 RID: 14274 RVA: 0x000DA503 File Offset: 0x000D8703
		public DotNetMethodBodyBookmarkLocationFormatterImpl(BookmarkFormatterServiceImpl owner, DotNetMethodBodyBookmarkLocationImpl location) : base(owner, location)
		{
			if (location == null)
			{
				throw new ArgumentNullException("location");
			}
			this.location = location;
		}

		// Token: 0x060037C3 RID: 14275 RVA: 0x000DA524 File Offset: 0x000D8724
		private void WriteILOffset(ITextColorWriter output, uint offset)
		{
			if (offset <= 65535U)
			{
				output.Write(BoxedTextColor.Number, base.GetHexPrefix() + offset.ToString("X4"));
				return;
			}
			output.Write(BoxedTextColor.Number, base.GetHexPrefix() + offset.ToString("X8"));
		}

		// Token: 0x060037C4 RID: 14276 RVA: 0x000DA580 File Offset: 0x000D8780
		protected override bool WriteLocationCore(ITextColorWriter output, BookmarkLocationFormatterOptions options)
		{
			WeakReference weakReference = this.weakMethod;
			MethodDef method = (((weakReference != null) ? weakReference.Target : null) as MethodDef) ?? base.GetDefinition<MethodDef>();
			if (method == null)
			{
				return false;
			}
			WeakReference weakReference2 = this.weakMethod;
			if (((weakReference2 != null) ? weakReference2.Target : null) != method)
			{
				this.weakMethod = new WeakReference(method);
			}
			base.MethodDecompiler.Write(output, method, base.GetFormatterOptions(options));
			output.WriteSpace<ITextColorWriter>();
			output.Write(BoxedTextColor.Operator, "+");
			output.WriteSpace<ITextColorWriter>();
			this.WriteILOffset(output, this.location.Offset);
			return true;
		}

		// Token: 0x04001564 RID: 5476
		private readonly DotNetMethodBodyBookmarkLocation location;

		// Token: 0x04001565 RID: 5477
		private WeakReference weakMethod;
	}
}
