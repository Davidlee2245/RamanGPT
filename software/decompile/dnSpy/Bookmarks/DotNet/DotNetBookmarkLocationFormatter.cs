using System;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Text;

namespace dnSpy.Bookmarks.DotNet
{
	// Token: 0x02000738 RID: 1848
	internal abstract class DotNetBookmarkLocationFormatter : BookmarkLocationFormatter
	{
		// Token: 0x060037B7 RID: 14263 RVA: 0x000DA339 File Offset: 0x000D8539
		public DotNetBookmarkLocationFormatter(BookmarkFormatterServiceImpl owner, IDotNetBookmarkLocation location)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			this.owner = owner;
			if (location == null)
			{
				throw new ArgumentNullException("location");
			}
			this.location = location;
		}

		// Token: 0x060037B8 RID: 14264 RVA: 0x000DA36D File Offset: 0x000D856D
		public override void Dispose()
		{
			this.location.Formatter = null;
		}

		// Token: 0x060037B9 RID: 14265 RVA: 0x000DA37B File Offset: 0x000D857B
		internal void RefreshLocation()
		{
			base.RaiseLocationChanged();
		}

		// Token: 0x060037BA RID: 14266 RVA: 0x000DA383 File Offset: 0x000D8583
		protected string GetHexPrefix()
		{
			if (this.owner.MethodDecompiler.GenericGuid == DecompilerConstants.LANGUAGE_VISUALBASIC)
			{
				return "&H";
			}
			return "0x";
		}

		// Token: 0x060037BB RID: 14267 RVA: 0x000DA3AC File Offset: 0x000D85AC
		private void WriteToken(ITextColorWriter output, uint token)
		{
			output.Write(BoxedTextColor.Number, this.GetHexPrefix() + token.ToString("X8"));
		}

		// Token: 0x060037BC RID: 14268 RVA: 0x000DA3D0 File Offset: 0x000D85D0
		public override void WriteLocation(ITextColorWriter output, BookmarkLocationFormatterOptions options)
		{
			bool printedToken = false;
			if ((options & BookmarkLocationFormatterOptions.Tokens) != BookmarkLocationFormatterOptions.None)
			{
				this.WriteToken(output, this.location.Token);
				output.WriteSpace<ITextColorWriter>();
				printedToken = true;
			}
			if (!this.WriteLocationCore(output, options))
			{
				if (printedToken)
				{
					output.Write(BoxedTextColor.Error, "???");
					return;
				}
				this.WriteToken(output, this.location.Token);
			}
		}

		// Token: 0x060037BD RID: 14269
		protected abstract bool WriteLocationCore(ITextColorWriter output, BookmarkLocationFormatterOptions options);

		// Token: 0x060037BE RID: 14270 RVA: 0x000DA42F File Offset: 0x000D862F
		protected TDef GetDefinition<TDef>() where TDef : class
		{
			return this.owner.GetDefinition<TDef>(this.location.Module, this.location.Token);
		}

		// Token: 0x17000F12 RID: 3858
		// (get) Token: 0x060037BF RID: 14271 RVA: 0x000DA452 File Offset: 0x000D8652
		protected IDecompiler MethodDecompiler
		{
			get
			{
				return this.owner.MethodDecompiler;
			}
		}

		// Token: 0x060037C0 RID: 14272 RVA: 0x000DA460 File Offset: 0x000D8660
		protected FormatterOptions GetFormatterOptions(BookmarkLocationFormatterOptions options)
		{
			FormatterOptions flags = (FormatterOptions)0;
			if ((options & BookmarkLocationFormatterOptions.ModuleNames) != BookmarkLocationFormatterOptions.None)
			{
				flags |= FormatterOptions.ShowModuleNames;
			}
			if ((options & BookmarkLocationFormatterOptions.ParameterTypes) != BookmarkLocationFormatterOptions.None)
			{
				flags |= FormatterOptions.ShowParameterTypes;
			}
			if ((options & BookmarkLocationFormatterOptions.ParameterNames) != BookmarkLocationFormatterOptions.None)
			{
				flags |= FormatterOptions.ShowParameterNames;
			}
			if ((options & BookmarkLocationFormatterOptions.DeclaringTypes) != BookmarkLocationFormatterOptions.None)
			{
				flags |= FormatterOptions.ShowDeclaringTypes;
			}
			if ((options & BookmarkLocationFormatterOptions.ReturnTypes) != BookmarkLocationFormatterOptions.None)
			{
				flags |= FormatterOptions.ShowReturnTypes;
			}
			if ((options & BookmarkLocationFormatterOptions.Namespaces) != BookmarkLocationFormatterOptions.None)
			{
				flags |= FormatterOptions.ShowNamespaces;
			}
			if ((options & BookmarkLocationFormatterOptions.IntrinsicTypeKeywords) != BookmarkLocationFormatterOptions.None)
			{
				flags |= FormatterOptions.ShowIntrinsicTypeKeywords;
			}
			if ((options & BookmarkLocationFormatterOptions.DigitSeparators) != BookmarkLocationFormatterOptions.None)
			{
				flags |= FormatterOptions.DigitSeparators;
			}
			if ((options & BookmarkLocationFormatterOptions.Decimal) != BookmarkLocationFormatterOptions.None)
			{
				flags |= FormatterOptions.UseDecimal;
			}
			return flags;
		}

		// Token: 0x060037C1 RID: 14273 RVA: 0x000DA4DC File Offset: 0x000D86DC
		public override void WriteModule(ITextColorWriter output)
		{
			output.WriteFilename(this.location.Module.ModuleName);
		}

		// Token: 0x04001562 RID: 5474
		private readonly BookmarkFormatterServiceImpl owner;

		// Token: 0x04001563 RID: 5475
		private readonly IDotNetBookmarkLocation location;
	}
}
