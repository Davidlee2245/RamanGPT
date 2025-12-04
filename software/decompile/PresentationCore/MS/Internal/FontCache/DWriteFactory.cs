using System;
using System.IO;
using MS.Internal.PresentationCore;
using MS.Internal.Text.TextInterface;

namespace MS.Internal.FontCache
{
	// Token: 0x020001AC RID: 428
	internal static class DWriteFactory
	{
		// Token: 0x06001410 RID: 5136 RVA: 0x000BCC70 File Offset: 0x000BB270
		static DWriteFactory()
		{
			DWriteFactory._factory = Factory.Create(FactoryType.Shared, new FontSourceCollectionFactory(), new FontSourceFactory());
			LocalizedErrorMsgs.EnumeratorNotStarted = SR.Get("Enumerator_NotStarted");
			LocalizedErrorMsgs.EnumeratorReachedEnd = SR.Get("Enumerator_ReachedEnd");
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06001411 RID: 5137 RVA: 0x000BCCC0 File Offset: 0x000BB2C0
		internal static Factory Instance
		{
			get
			{
				return DWriteFactory._factory;
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06001412 RID: 5138 RVA: 0x000BCCC8 File Offset: 0x000BB2C8
		internal static FontCollection SystemFontCollection
		{
			get
			{
				if (DWriteFactory._systemFontCollection == null)
				{
					object systemFontCollectionLock = DWriteFactory._systemFontCollectionLock;
					lock (systemFontCollectionLock)
					{
						if (DWriteFactory._systemFontCollection == null)
						{
							DWriteFactory._systemFontCollection = DWriteFactory.Instance.GetSystemFontCollection();
						}
					}
				}
				return DWriteFactory._systemFontCollection;
			}
		}

		// Token: 0x06001413 RID: 5139 RVA: 0x000BCD24 File Offset: 0x000BB324
		private static FontCollection GetFontCollectionFromFileOrFolder(Uri fontCollectionUri, bool isFolder)
		{
			if (!Factory.IsLocalUri(fontCollectionUri))
			{
				return DWriteFactory.Instance.GetFontCollection(fontCollectionUri);
			}
			string text;
			if (!isFolder)
			{
				text = Directory.GetParent(fontCollectionUri.LocalPath).FullName + Path.DirectorySeparatorChar.ToString();
			}
			else
			{
				text = fontCollectionUri.LocalPath;
			}
			if (string.Compare((text.Length > 0 && text[text.Length - 1] != Path.DirectorySeparatorChar) ? (text + Path.DirectorySeparatorChar.ToString()) : text, Util.WindowsFontsUriObject.LocalPath, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return DWriteFactory.SystemFontCollection;
			}
			return DWriteFactory.Instance.GetFontCollection(new Uri(text));
		}

		// Token: 0x06001414 RID: 5140 RVA: 0x000BCDCD File Offset: 0x000BB3CD
		internal static FontCollection GetFontCollectionFromFolder(Uri fontCollectionUri)
		{
			return DWriteFactory.GetFontCollectionFromFileOrFolder(fontCollectionUri, true);
		}

		// Token: 0x06001415 RID: 5141 RVA: 0x000BCDD6 File Offset: 0x000BB3D6
		internal static FontCollection GetFontCollectionFromFile(Uri fontCollectionUri)
		{
			return DWriteFactory.GetFontCollectionFromFileOrFolder(fontCollectionUri, false);
		}

		// Token: 0x04000DBA RID: 3514
		private static Factory _factory;

		// Token: 0x04000DBB RID: 3515
		private static FontCollection _systemFontCollection = null;

		// Token: 0x04000DBC RID: 3516
		private static object _systemFontCollectionLock = new object();
	}
}
