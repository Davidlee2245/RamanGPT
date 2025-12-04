using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Reflection;
using System.Windows;
using dnSpy.Contracts.Extension;
using dnSpy.Roslyn.Text.Classification;

namespace dnSpy.Extension
{
	// Token: 0x020004FB RID: 1275
	[Export]
	[Export(typeof(IExtensionService))]
	internal sealed class ExtensionService : IExtensionService
	{
		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x06002934 RID: 10548 RVA: 0x000AA57F File Offset: 0x000A877F
		public IEnumerable<IExtension> Extensions
		{
			get
			{
				return from a in this.extensions
				select a.Value;
			}
		}

		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x06002935 RID: 10549 RVA: 0x000AA5AB File Offset: 0x000A87AB
		// (set) Token: 0x06002936 RID: 10550 RVA: 0x000AA5BC File Offset: 0x000A87BC
		public IEnumerable<LoadedExtension> LoadedExtensions
		{
			get
			{
				return this.loadedExtensions ?? Array.Empty<LoadedExtension>();
			}
			internal set
			{
				if (this.loadedExtensions != null)
				{
					throw new InvalidOperationException();
				}
				this.loadedExtensions = value.ToArray<LoadedExtension>();
			}
		}

		// Token: 0x06002937 RID: 10551 RVA: 0x000AA5D8 File Offset: 0x000A87D8
		[ImportingConstructor]
		private ExtensionService([ImportMany] IEnumerable<Lazy<IAutoLoaded, IAutoLoadedMetadata>> mefAutoLoaded, [ImportMany] IEnumerable<Lazy<IExtension, IExtensionMetadata>> extensions)
		{
			this.mefAutoLoaded = (from a in mefAutoLoaded
			orderby a.Metadata.Order
			select a).ToArray<Lazy<IAutoLoaded, IAutoLoadedMetadata>>();
			this.extensions = (from a in extensions
			orderby a.Metadata.Order
			select a).ToArray<Lazy<IExtension, IExtensionMetadata>>();
		}

		// Token: 0x06002938 RID: 10552 RVA: 0x000AA64C File Offset: 0x000A884C
		public void LoadExtensions(Collection<ResourceDictionary> mergedDictionaries)
		{
			this.LoadAutoLoaded(AutoLoadedLoadType.BeforeExtensions);
			this.AddMergedDictionary(mergedDictionaries, typeof(RoslynClassifier).Assembly.GetName(), "Themes/wpf.styles.templates.xaml");
			Lazy<IExtension, IExtensionMetadata>[] array = this.extensions;
			for (int i = 0; i < array.Length; i++)
			{
				IExtension extension = array[i].Value;
				foreach (string rsrc in extension.MergedResourceDictionaries)
				{
					AssemblyName asm = extension.GetType().Assembly.GetName();
					this.AddMergedDictionary(mergedDictionaries, asm, rsrc);
				}
			}
			this.LoadAutoLoaded(AutoLoadedLoadType.AfterExtensions);
			this.NotifyExtensions(ExtensionEvent.Loaded, null);
			this.LoadAutoLoaded(AutoLoadedLoadType.AfterExtensionsLoaded);
		}

		// Token: 0x06002939 RID: 10553 RVA: 0x000AA70C File Offset: 0x000A890C
		private void AddMergedDictionary(Collection<ResourceDictionary> mergedDictionaries, AssemblyName asm, string rsrc)
		{
			string[] array = new string[6];
			array[0] = "pack://application:,,,/";
			array[1] = asm.Name;
			array[2] = ";v";
			int num = 3;
			Version version = asm.Version;
			array[num] = ((version != null) ? version.ToString() : null);
			array[4] = ";component/";
			array[5] = rsrc;
			Uri uri = new Uri(string.Concat(array), UriKind.Absolute);
			mergedDictionaries.Add(new ResourceDictionary
			{
				Source = uri
			});
		}

		// Token: 0x0600293A RID: 10554 RVA: 0x000AA778 File Offset: 0x000A8978
		private void LoadAutoLoaded(AutoLoadedLoadType loadType)
		{
			IEnumerable<Lazy<IAutoLoaded, IAutoLoadedMetadata>> source = this.mefAutoLoaded;
			Func<Lazy<IAutoLoaded, IAutoLoadedMetadata>, bool> <>9__0;
			Func<Lazy<IAutoLoaded, IAutoLoadedMetadata>, bool> predicate;
			if ((predicate = <>9__0) == null)
			{
				predicate = (<>9__0 = ((Lazy<IAutoLoaded, IAutoLoadedMetadata> a) => a.Metadata.LoadType == loadType));
			}
			foreach (Lazy<IAutoLoaded, IAutoLoadedMetadata> lazy in source.Where(predicate))
			{
				IAutoLoaded value = lazy.Value;
			}
		}

		// Token: 0x0600293B RID: 10555 RVA: 0x000AA7F4 File Offset: 0x000A89F4
		private void NotifyExtensions(ExtensionEvent @event, object obj)
		{
			Lazy<IExtension, IExtensionMetadata>[] array = this.extensions;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Value.OnEvent(@event, obj);
			}
		}

		// Token: 0x0600293C RID: 10556 RVA: 0x000AA825 File Offset: 0x000A8A25
		public void OnAppLoaded()
		{
			this.NotifyExtensions(ExtensionEvent.AppLoaded, null);
			this.LoadAutoLoaded(AutoLoadedLoadType.AppLoaded);
		}

		// Token: 0x0600293D RID: 10557 RVA: 0x000AA836 File Offset: 0x000A8A36
		public void OnAppExit()
		{
			this.NotifyExtensions(ExtensionEvent.AppExit, null);
		}

		// Token: 0x04000FDF RID: 4063
		private readonly Lazy<IAutoLoaded, IAutoLoadedMetadata>[] mefAutoLoaded;

		// Token: 0x04000FE0 RID: 4064
		private readonly Lazy<IExtension, IExtensionMetadata>[] extensions;

		// Token: 0x04000FE1 RID: 4065
		private LoadedExtension[] loadedExtensions;
	}
}
