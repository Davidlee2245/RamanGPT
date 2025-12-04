using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Microsoft.Win32;
using MS.Internal.Text.TextInterface;

namespace MS.Internal.FontCache
{
	// Token: 0x020002D3 RID: 723
	internal class FontSourceCollection : IFontSourceCollection, IEnumerable<IFontSource>, IEnumerable
	{
		// Token: 0x06001EB5 RID: 7861 RVA: 0x000E5486 File Offset: 0x000E3A86
		public FontSourceCollection(Uri folderUri, bool isWindowsFonts)
		{
			this.Initialize(folderUri, isWindowsFonts, false);
		}

		// Token: 0x06001EB6 RID: 7862 RVA: 0x000E5497 File Offset: 0x000E3A97
		public FontSourceCollection(Uri folderUri, bool isWindowsFonts, bool tryGetCompositeFontsOnly)
		{
			this.Initialize(folderUri, isWindowsFonts, tryGetCompositeFontsOnly);
		}

		// Token: 0x06001EB7 RID: 7863 RVA: 0x000E54A8 File Offset: 0x000E3AA8
		private void Initialize(Uri folderUri, bool isWindowsFonts, bool tryGetCompositeFontsOnly)
		{
			this._uri = folderUri;
			this._isWindowsFonts = isWindowsFonts;
			this._tryGetCompositeFontsOnly = tryGetCompositeFontsOnly;
			bool isComposite = false;
			if (Util.IsSupportedFontExtension(Util.GetUriExtension(this._uri), out isComposite) || !Util.IsEnumerableFontUriScheme(this._uri))
			{
				this._fontSources = new List<IFontSource>(1);
				this._fontSources.Add(new FontSource(this._uri, false, isComposite));
				return;
			}
			this.InitializeDirectoryProperties();
		}

		// Token: 0x06001EB8 RID: 7864 RVA: 0x000E551C File Offset: 0x000E3B1C
		private void InitializeDirectoryProperties()
		{
			this._isFileSystemFolder = false;
			if (this._uri.IsFile)
			{
				if (this._isWindowsFonts)
				{
					if (this._uri == Util.WindowsFontsUriObject)
					{
						this._isFileSystemFolder = true;
						return;
					}
					this._isFileSystemFolder = false;
					return;
				}
				else
				{
					string localPath = this._uri.LocalPath;
					this._isFileSystemFolder = (localPath[localPath.Length - 1] == Path.DirectorySeparatorChar);
				}
			}
		}

		// Token: 0x06001EB9 RID: 7865 RVA: 0x000E558C File Offset: 0x000E3B8C
		private void SetFontSources()
		{
			if (this._fontSources != null)
			{
				return;
			}
			lock (this)
			{
				List<IFontSource> list;
				if (this._uri.IsFile)
				{
					bool flag2 = false;
					ICollection<string> collection;
					if (this._isFileSystemFolder)
					{
						if (this._isWindowsFonts)
						{
							if (this._tryGetCompositeFontsOnly)
							{
								collection = Directory.GetFiles(this._uri.LocalPath, "*" + Util.CompositeFontExtension);
								flag2 = true;
							}
							else
							{
								Dictionary<string, object> dictionary = new Dictionary<string, object>(512, StringComparer.OrdinalIgnoreCase);
								using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Fonts"))
								{
									Invariant.Assert(registryKey != null);
									foreach (string name in registryKey.GetValueNames())
									{
										string text = registryKey.GetValue(name) as string;
										if (text != null)
										{
											if (Path.GetFileName(text) == text)
											{
												text = Path.Combine(Util.WindowsFontsLocalPath, text);
											}
											dictionary[text] = null;
										}
									}
								}
								foreach (string key in Directory.GetFiles(this._uri.LocalPath))
								{
									dictionary[key] = null;
								}
								collection = dictionary.Keys;
							}
						}
						else if (this._tryGetCompositeFontsOnly)
						{
							collection = Directory.GetFiles(this._uri.LocalPath, "*" + Util.CompositeFontExtension);
							flag2 = true;
						}
						else
						{
							collection = Directory.GetFiles(this._uri.LocalPath);
						}
					}
					else
					{
						collection = new string[]
						{
							this._uri.LocalPath
						};
					}
					list = new List<IFontSource>(collection.Count);
					if (flag2)
					{
						using (IEnumerator<string> enumerator = collection.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								string uriString = enumerator.Current;
								list.Add(new FontSource(new Uri(uriString, UriKind.Absolute), this._isWindowsFonts, true));
							}
							goto IL_310;
						}
					}
					using (IEnumerator<string> enumerator = collection.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							string text2 = enumerator.Current;
							bool isComposite;
							if (Util.IsSupportedFontExtension(Path.GetExtension(text2), out isComposite))
							{
								list.Add(new FontSource(new Uri(text2, UriKind.Absolute), this._isWindowsFonts, isComposite));
							}
						}
						goto IL_310;
					}
				}
				List<string> list2 = FontResourceCache.LookupFolder(this._uri);
				if (list2 == null)
				{
					list = new List<IFontSource>(0);
				}
				else
				{
					list = new List<IFontSource>(list2.Count);
					foreach (string text3 in list2)
					{
						if (string.IsNullOrEmpty(text3))
						{
							bool isComposite2 = Util.IsCompositeFont(Path.GetExtension(this._uri.AbsoluteUri));
							list.Add(new FontSource(this._uri, this._isWindowsFonts, isComposite2));
						}
						else
						{
							bool isComposite2 = Util.IsCompositeFont(Path.GetExtension(text3));
							list.Add(new FontSource(new Uri(this._uri, text3), this._isWindowsFonts, isComposite2));
						}
					}
				}
				IL_310:
				this._fontSources = list;
			}
		}

		// Token: 0x06001EBA RID: 7866 RVA: 0x000E593C File Offset: 0x000E3F3C
		IEnumerator<IFontSource> IEnumerable<IFontSource>.GetEnumerator()
		{
			this.SetFontSources();
			return this._fontSources.GetEnumerator();
		}

		// Token: 0x06001EBB RID: 7867 RVA: 0x000E593C File Offset: 0x000E3F3C
		IEnumerator IEnumerable.GetEnumerator()
		{
			this.SetFontSources();
			return this._fontSources.GetEnumerator();
		}

		// Token: 0x040014CD RID: 5325
		private Uri _uri;

		// Token: 0x040014CE RID: 5326
		private bool _isWindowsFonts;

		// Token: 0x040014CF RID: 5327
		private bool _isFileSystemFolder;

		// Token: 0x040014D0 RID: 5328
		private volatile IList<IFontSource> _fontSources;

		// Token: 0x040014D1 RID: 5329
		private bool _tryGetCompositeFontsOnly;

		// Token: 0x040014D2 RID: 5330
		private const string InstalledWindowsFontsRegistryKey = "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Fonts";

		// Token: 0x040014D3 RID: 5331
		private const string InstalledWindowsFontsRegistryKeyFullPath = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Fonts";
	}
}
