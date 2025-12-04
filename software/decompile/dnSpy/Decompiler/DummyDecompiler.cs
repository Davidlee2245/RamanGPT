using System;
using System.Collections.Generic;
using dnlib.DotNet;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Text;

namespace dnSpy.Decompiler
{
	// Token: 0x020006AC RID: 1708
	internal sealed class DummyDecompiler : DecompilerBase
	{
		// Token: 0x17000E1B RID: 3611
		// (get) Token: 0x060033CF RID: 13263 RVA: 0x000CF759 File Offset: 0x000CD959
		public override string FileExtension
		{
			get
			{
				return ".---";
			}
		}

		// Token: 0x17000E1C RID: 3612
		// (get) Token: 0x060033D0 RID: 13264 RVA: 0x000CF760 File Offset: 0x000CD960
		public override Guid GenericGuid
		{
			get
			{
				return new Guid("CAE0EC7B-4311-4C48-AF7C-36E5EA71249A");
			}
		}

		// Token: 0x17000E1D RID: 3613
		// (get) Token: 0x060033D1 RID: 13265 RVA: 0x000CF76C File Offset: 0x000CD96C
		public override string ContentTypeString
		{
			get
			{
				return "plaintext";
			}
		}

		// Token: 0x17000E1E RID: 3614
		// (get) Token: 0x060033D2 RID: 13266 RVA: 0x000CF773 File Offset: 0x000CD973
		public override string GenericNameUI
		{
			get
			{
				return "---";
			}
		}

		// Token: 0x17000E1F RID: 3615
		// (get) Token: 0x060033D3 RID: 13267 RVA: 0x000CF77A File Offset: 0x000CD97A
		public override double OrderUI
		{
			get
			{
				return double.MaxValue;
			}
		}

		// Token: 0x17000E20 RID: 3616
		// (get) Token: 0x060033D4 RID: 13268 RVA: 0x000CF785 File Offset: 0x000CD985
		public override Guid UniqueGuid
		{
			get
			{
				return new Guid("E4E6F1AA-FF88-48BC-B44C-49585E66DCF0");
			}
		}

		// Token: 0x17000E21 RID: 3617
		// (get) Token: 0x060033D5 RID: 13269 RVA: 0x000CF791 File Offset: 0x000CD991
		public override string UniqueNameUI
		{
			get
			{
				return "---";
			}
		}

		// Token: 0x17000E22 RID: 3618
		// (get) Token: 0x060033D6 RID: 13270 RVA: 0x000CF798 File Offset: 0x000CD998
		public override DecompilerSettingsBase Settings { get; }

		// Token: 0x060033D7 RID: 13271 RVA: 0x000CF7A0 File Offset: 0x000CD9A0
		public DummyDecompiler()
		{
			this.Settings = new DummyDecompiler.DummySettings();
		}

		// Token: 0x060033D8 RID: 13272 RVA: 0x000CF7B3 File Offset: 0x000CD9B3
		public override void Decompile(MethodDef method, IDecompilerOutput output, DecompilationContext ctx)
		{
			this.WriteError(output);
		}

		// Token: 0x060033D9 RID: 13273 RVA: 0x000CF7BC File Offset: 0x000CD9BC
		public override void Decompile(PropertyDef property, IDecompilerOutput output, DecompilationContext ctx)
		{
			this.WriteError(output);
		}

		// Token: 0x060033DA RID: 13274 RVA: 0x000CF7C5 File Offset: 0x000CD9C5
		public override void Decompile(FieldDef field, IDecompilerOutput output, DecompilationContext ctx)
		{
			this.WriteError(output);
		}

		// Token: 0x060033DB RID: 13275 RVA: 0x000CF7CE File Offset: 0x000CD9CE
		public override void Decompile(EventDef ev, IDecompilerOutput output, DecompilationContext ctx)
		{
			this.WriteError(output);
		}

		// Token: 0x060033DC RID: 13276 RVA: 0x000CF7D7 File Offset: 0x000CD9D7
		public override void Decompile(TypeDef type, IDecompilerOutput output, DecompilationContext ctx)
		{
			this.WriteError(output);
		}

		// Token: 0x060033DD RID: 13277 RVA: 0x000CF7E0 File Offset: 0x000CD9E0
		public override void DecompileNamespace(string @namespace, IEnumerable<TypeDef> types, IDecompilerOutput output, DecompilationContext ctx)
		{
			this.WriteError(output);
		}

		// Token: 0x060033DE RID: 13278 RVA: 0x000CF7E9 File Offset: 0x000CD9E9
		public override void Decompile(AssemblyDef asm, IDecompilerOutput output, DecompilationContext ctx)
		{
			this.WriteError(output);
		}

		// Token: 0x060033DF RID: 13279 RVA: 0x000CF7F2 File Offset: 0x000CD9F2
		public override void Decompile(ModuleDef mod, IDecompilerOutput output, DecompilationContext ctx)
		{
			this.WriteError(output);
		}

		// Token: 0x060033E0 RID: 13280 RVA: 0x000CF7FB File Offset: 0x000CD9FB
		private void WriteError(IDecompilerOutput output)
		{
			output.Write(DummyDecompiler.errorText, BoxedTextColor.Error);
		}

		// Token: 0x0400142B RID: 5163
		private static readonly string errorText = "The decompiler extension wasn't built. Make sure you build every project before you press F5." + Environment.NewLine + "Uncheck: Settings -> Projects and Solutions -> Build and Run -> Only build startup projects and dependencies on Run" + Environment.NewLine;

		// Token: 0x02000C04 RID: 3076
		private sealed class DummySettings : DecompilerSettingsBase
		{
			// Token: 0x06004AB2 RID: 19122 RVA: 0x00110919 File Offset: 0x0010EB19
			public override DecompilerSettingsBase Clone()
			{
				return new DummyDecompiler.DummySettings();
			}

			// Token: 0x170012E0 RID: 4832
			// (get) Token: 0x06004AB3 RID: 19123 RVA: 0x00110920 File Offset: 0x0010EB20
			public override int Version
			{
				get
				{
					return 0;
				}
			}

			// Token: 0x140000F6 RID: 246
			// (add) Token: 0x06004AB4 RID: 19124 RVA: 0x00110923 File Offset: 0x0010EB23
			// (remove) Token: 0x06004AB5 RID: 19125 RVA: 0x00110925 File Offset: 0x0010EB25
			public override event EventHandler VersionChanged
			{
				add
				{
				}
				remove
				{
				}
			}

			// Token: 0x170012E1 RID: 4833
			// (get) Token: 0x06004AB6 RID: 19126 RVA: 0x00110927 File Offset: 0x0010EB27
			public override IEnumerable<IDecompilerOption> Options
			{
				get
				{
					yield break;
				}
			}

			// Token: 0x06004AB7 RID: 19127 RVA: 0x00110930 File Offset: 0x0010EB30
			public override bool Equals(object obj)
			{
				return obj is DummyDecompiler.DummySettings;
			}

			// Token: 0x06004AB8 RID: 19128 RVA: 0x0011093B File Offset: 0x0010EB3B
			public override int GetHashCode()
			{
				return 0;
			}
		}
	}
}
