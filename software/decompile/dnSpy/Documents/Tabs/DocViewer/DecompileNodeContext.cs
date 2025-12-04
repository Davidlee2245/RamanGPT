using System;
using System.Windows.Threading;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000605 RID: 1541
	internal sealed class DecompileNodeContext : IDecompileNodeContext
	{
		// Token: 0x17000CE4 RID: 3300
		// (get) Token: 0x06002F53 RID: 12115 RVA: 0x000BF479 File Offset: 0x000BD679
		public DecompilationContext DecompilationContext { get; }

		// Token: 0x17000CE5 RID: 3301
		// (get) Token: 0x06002F54 RID: 12116 RVA: 0x000BF481 File Offset: 0x000BD681
		public IDecompiler Decompiler { get; }

		// Token: 0x17000CE6 RID: 3302
		// (get) Token: 0x06002F55 RID: 12117 RVA: 0x000BF489 File Offset: 0x000BD689
		public IDecompilerOutput Output { get; }

		// Token: 0x17000CE7 RID: 3303
		// (get) Token: 0x06002F56 RID: 12118 RVA: 0x000BF491 File Offset: 0x000BD691
		public IDocumentWriterService DocumentWriterService { get; }

		// Token: 0x17000CE8 RID: 3304
		// (get) Token: 0x06002F57 RID: 12119 RVA: 0x000BF499 File Offset: 0x000BD699
		// (set) Token: 0x06002F58 RID: 12120 RVA: 0x000BF4A1 File Offset: 0x000BD6A1
		public string FileExtension { get; set; }

		// Token: 0x17000CE9 RID: 3305
		// (get) Token: 0x06002F59 RID: 12121 RVA: 0x000BF4AA File Offset: 0x000BD6AA
		// (set) Token: 0x06002F5A RID: 12122 RVA: 0x000BF4B2 File Offset: 0x000BD6B2
		public IContentType ContentType { get; set; }

		// Token: 0x17000CEA RID: 3306
		// (get) Token: 0x06002F5B RID: 12123 RVA: 0x000BF4BB File Offset: 0x000BD6BB
		// (set) Token: 0x06002F5C RID: 12124 RVA: 0x000BF4C3 File Offset: 0x000BD6C3
		public string ContentTypeString { get; set; }

		// Token: 0x06002F5D RID: 12125 RVA: 0x000BF4CC File Offset: 0x000BD6CC
		public DecompileNodeContext(DecompilationContext decompilationContext, IDecompiler decompiler, IDecompilerOutput output, IDocumentWriterService documentWriterService, Dispatcher dispatcher)
		{
			if (decompilationContext == null)
			{
				throw new ArgumentNullException("decompilationContext");
			}
			this.DecompilationContext = decompilationContext;
			if (decompiler == null)
			{
				throw new ArgumentNullException("decompiler");
			}
			this.Decompiler = decompiler;
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			this.Output = output;
			if (documentWriterService == null)
			{
				throw new ArgumentNullException("documentWriterService");
			}
			this.DocumentWriterService = documentWriterService;
			if (dispatcher == null)
			{
				throw new ArgumentNullException("dispatcher");
			}
			this.dispatcher = dispatcher;
		}

		// Token: 0x06002F5E RID: 12126 RVA: 0x000BF54F File Offset: 0x000BD74F
		public T UIThread<T>(Func<T> func)
		{
			if (func == null)
			{
				throw new ArgumentNullException("func");
			}
			if (this.dispatcher.CheckAccess())
			{
				return func();
			}
			return (T)((object)this.dispatcher.Invoke(DispatcherPriority.Send, func));
		}

		// Token: 0x04001222 RID: 4642
		private readonly Dispatcher dispatcher;
	}
}
