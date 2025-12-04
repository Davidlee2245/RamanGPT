using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Decompiler;
using dnSpy.Events;

namespace dnSpy.Decompiler
{
	// Token: 0x020006A8 RID: 1704
	[Export(typeof(IDecompilerService))]
	internal sealed class DecompilerService : IDecompilerService
	{
		// Token: 0x060033C0 RID: 13248 RVA: 0x000CF4FC File Offset: 0x000CD6FC
		[ImportingConstructor]
		private DecompilerService(DecompilerServiceSettingsImpl decompilerServiceSettings, [ImportMany] IDecompiler[] languages, [ImportMany] IDecompilerCreator[] creators)
		{
			this.decompilerServiceSettings = decompilerServiceSettings;
			List<IDecompiler> langs = new List<IDecompiler>(languages);
			foreach (IDecompilerCreator creator in creators)
			{
				langs.AddRange(creator.Create());
			}
			if (langs.Count == 0)
			{
				langs.Add(new DummyDecompiler());
			}
			this.decompilers = (from a in langs
			orderby a.OrderUI
			select a).ToArray<IDecompiler>();
			IDecompiler decompiler = this.FindOrDefault(decompilerServiceSettings.LanguageGuid);
			if (decompiler == null)
			{
				throw new InvalidOperationException();
			}
			this.decompiler = decompiler;
			this.decompilerChanged = new WeakEventList<EventArgs>();
		}

		// Token: 0x17000E17 RID: 3607
		// (get) Token: 0x060033C1 RID: 13249 RVA: 0x000CF5A7 File Offset: 0x000CD7A7
		// (set) Token: 0x060033C2 RID: 13250 RVA: 0x000CF5B0 File Offset: 0x000CD7B0
		public IDecompiler Decompiler
		{
			get
			{
				return this.decompiler;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (Array.IndexOf<IDecompiler>(this.decompilers, value) < 0)
				{
					throw new InvalidOperationException("Can't set a language that isn't part of this instance's language collection");
				}
				if (this.decompiler != value)
				{
					this.decompiler = value;
					this.decompilerServiceSettings.LanguageGuid = value.UniqueGuid;
					this.decompilerChanged.Raise(this, EventArgs.Empty);
				}
			}
		}

		// Token: 0x140000DF RID: 223
		// (add) Token: 0x060033C3 RID: 13251 RVA: 0x000CF617 File Offset: 0x000CD817
		// (remove) Token: 0x060033C4 RID: 13252 RVA: 0x000CF625 File Offset: 0x000CD825
		public event EventHandler<EventArgs> DecompilerChanged
		{
			add
			{
				this.decompilerChanged.Add(value);
			}
			remove
			{
				this.decompilerChanged.Remove(value);
			}
		}

		// Token: 0x17000E18 RID: 3608
		// (get) Token: 0x060033C5 RID: 13253 RVA: 0x000CF633 File Offset: 0x000CD833
		public IEnumerable<IDecompiler> AllDecompilers
		{
			get
			{
				return this.decompilers;
			}
		}

		// Token: 0x060033C6 RID: 13254 RVA: 0x000CF63C File Offset: 0x000CD83C
		public IDecompiler Find(Guid guid)
		{
			return this.AllDecompilers.FirstOrDefault((IDecompiler a) => a.GenericGuid == guid || a.UniqueGuid == guid);
		}

		// Token: 0x060033C7 RID: 13255 RVA: 0x000CF66D File Offset: 0x000CD86D
		public IDecompiler FindOrDefault(Guid guid)
		{
			return this.Find(guid) ?? this.AllDecompilers.FirstOrDefault<IDecompiler>();
		}

		// Token: 0x04001423 RID: 5155
		private readonly DecompilerServiceSettingsImpl decompilerServiceSettings;

		// Token: 0x04001424 RID: 5156
		private readonly IDecompiler[] decompilers;

		// Token: 0x04001425 RID: 5157
		private IDecompiler decompiler;

		// Token: 0x04001426 RID: 5158
		private readonly WeakEventList<EventArgs> decompilerChanged;
	}
}
