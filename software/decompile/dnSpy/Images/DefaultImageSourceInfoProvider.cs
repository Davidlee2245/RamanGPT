using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows;
using dnlib.DotNet;
using dnlib.DotNet.Resources;
using dnSpy.Contracts.Images;

namespace dnSpy.Images
{
	// Token: 0x02000303 RID: 771
	internal sealed class DefaultImageSourceInfoProvider : IImageSourceInfoProvider
	{
		// Token: 0x06001AAD RID: 6829 RVA: 0x00068845 File Offset: 0x00066A45
		public DefaultImageSourceInfoProvider(Assembly assembly)
		{
			if (assembly == null)
			{
				throw new ArgumentNullException("assembly");
			}
			this.assembly = assembly;
		}

		// Token: 0x06001AAE RID: 6830 RVA: 0x00068864 File Offset: 0x00066A64
		public ImageSourceInfo[] GetImageSourceInfos(string name)
		{
			if (this.nameToInfosDict == null)
			{
				this.InitializeResources();
			}
			ImageSourceInfo[] infos;
			if (this.nameToInfosDict.TryGetValue(name, out infos))
			{
				return infos;
			}
			return null;
		}

		// Token: 0x06001AAF RID: 6831 RVA: 0x00068894 File Offset: 0x00066A94
		private void InitializeResources()
		{
			if (this.nameToInfosDict != null)
			{
				return;
			}
			Dictionary<string, List<ImageSourceInfo>> dict = new Dictionary<string, List<ImageSourceInfo>>(StringComparer.InvariantCultureIgnoreCase);
			AssemblyName asmName = this.assembly.GetName();
			string rsrcName = asmName.Name + ".g.resources";
			try
			{
				string[] array = new string[5];
				array[0] = "/";
				array[1] = asmName.Name;
				array[2] = ";v";
				int num = 3;
				Version version = asmName.Version;
				array[num] = ((version != null) ? version.ToString() : null);
				array[4] = ";component/";
				string baseUri = string.Concat(array);
				ModuleCreationOptions options = new ModuleCreationOptions();
				options.TryToLoadPdbFromDisk = false;
				using (ModuleDefMD mod = ModuleDefMD.Load(this.assembly.ManifestModule, options))
				{
					EmbeddedResource rsrc = mod.Resources.Find(rsrcName) as EmbeddedResource;
					if (rsrc != null)
					{
						foreach (ResourceElement elem in ResourceReader.Read(mod, rsrc.CreateReader()).ResourceElements)
						{
							if (elem.Name != null && elem.Name.StartsWith("images/", StringComparison.OrdinalIgnoreCase))
							{
								string imageName = elem.Name.Substring("images/".Length);
								string nameNoExt = DefaultImageSourceInfoProvider.RemoveExtension(imageName);
								string nameKey = null;
								ImageSourceInfo? info = null;
								if (imageName.EndsWith(".xaml", StringComparison.OrdinalIgnoreCase) || imageName.EndsWith(".baml", StringComparison.OrdinalIgnoreCase))
								{
									nameKey = nameNoExt;
									ImageSourceInfo value = new ImageSourceInfo
									{
										Uri = baseUri + DefaultImageSourceInfoProvider.RemoveExtension(elem.Name) + ".xaml",
										Size = ImageSourceInfo.AnySize
									};
									info = new ImageSourceInfo?(value);
								}
								else if (imageName.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
								{
									ImageSourceInfo value = new ImageSourceInfo
									{
										Uri = baseUri + elem.Name,
										Size = (DefaultImageSourceInfoProvider.GetImageSize(nameNoExt, out nameKey) ?? new Size(16.0, 16.0))
									};
									info = new ImageSourceInfo?(value);
								}
								if (info != null && nameKey != null)
								{
									List<ImageSourceInfo> list;
									if (!dict.TryGetValue(nameKey, out list))
									{
										dict.Add(nameKey, list = new List<ImageSourceInfo>());
									}
									list.Add(info.Value);
								}
							}
						}
					}
				}
			}
			catch
			{
			}
			Dictionary<string, ImageSourceInfo[]> dict2 = new Dictionary<string, ImageSourceInfo[]>(dict.Count, StringComparer.InvariantCultureIgnoreCase);
			foreach (KeyValuePair<string, List<ImageSourceInfo>> kv in dict)
			{
				dict2[kv.Key] = kv.Value.ToArray();
			}
			this.nameToInfosDict = dict2;
		}

		// Token: 0x06001AB0 RID: 6832 RVA: 0x00068BC4 File Offset: 0x00066DC4
		private static string RemoveExtension(string name)
		{
			int index = name.LastIndexOf('.');
			if (index >= 0)
			{
				return name.Substring(0, index);
			}
			return name;
		}

		// Token: 0x06001AB1 RID: 6833 RVA: 0x00068BE8 File Offset: 0x00066DE8
		private static Size? GetImageSize(string name, out string nameKey)
		{
			nameKey = name;
			Match match = DefaultImageSourceInfoProvider.sizeRegex.Match(name);
			if (!match.Success)
			{
				return null;
			}
			if (match.Groups.Count != 3)
			{
				return null;
			}
			int width;
			if (!int.TryParse(match.Groups[1].Value, out width))
			{
				return null;
			}
			int height;
			if (!int.TryParse(match.Groups[2].Value, out height))
			{
				return null;
			}
			nameKey = name.Substring(0, match.Index);
			return new Size?(new Size((double)width, (double)height));
		}

		// Token: 0x04000A05 RID: 2565
		private readonly Assembly assembly;

		// Token: 0x04000A06 RID: 2566
		private Dictionary<string, ImageSourceInfo[]> nameToInfosDict;

		// Token: 0x04000A07 RID: 2567
		private static readonly Regex sizeRegex = new Regex("\\.(\\d+)\\.(\\d+)$");
	}
}
