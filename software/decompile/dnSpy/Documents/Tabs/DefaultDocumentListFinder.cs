using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml.Linq;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Documents;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x02000581 RID: 1409
	internal sealed class DefaultDocumentListFinder
	{
		// Token: 0x06002C91 RID: 11409 RVA: 0x000B5954 File Offset: 0x000B3B54
		public DefaultDocumentListFinder(CancellationToken cancellationToken)
		{
			this.cancellationToken = cancellationToken;
		}

		// Token: 0x17000C75 RID: 3189
		// (get) Token: 0x06002C92 RID: 11410 RVA: 0x000B5963 File Offset: 0x000B3B63
		private static IEnumerable<string> FilesDirs
		{
			get
			{
				return AppDirectories.GetDirectories("FileLists");
			}
		}

		// Token: 0x06002C93 RID: 11411 RVA: 0x000B5970 File Offset: 0x000B3B70
		public DefaultDocumentList[] Find()
		{
			List<DefaultDocumentList> lists = new List<DefaultDocumentList>();
			ReferenceFileFinder finder = new ReferenceFileFinder(this.cancellationToken);
			finder.Find();
			List<ValueTuple<DefaultDocumentList, bool>> xmlFiles = new List<ValueTuple<DefaultDocumentList, bool>>();
			foreach (string dir in DefaultDocumentListFinder.FilesDirs)
			{
				this.cancellationToken.ThrowIfCancellationRequested();
				if (Directory.Exists(dir))
				{
					foreach (string filename in DefaultDocumentListFinder.GetFiles(dir))
					{
						this.cancellationToken.ThrowIfCancellationRequested();
						ValueTuple<DefaultDocumentList, bool>? d = DefaultDocumentListFinder.ReadDefaultFileList(filename);
						if (d != null)
						{
							xmlFiles.Add(d.Value);
						}
					}
				}
			}
			Dictionary<string, DefaultDocumentList> dict = new Dictionary<string, DefaultDocumentList>(StringComparer.OrdinalIgnoreCase);
			foreach (ValueTuple<DefaultDocumentList, bool> t in xmlFiles)
			{
				if (t.Item2)
				{
					dict[t.Item1.Name] = t.Item1;
				}
			}
			foreach (DefaultDocumentList f in finder.AllFiles)
			{
				dict[f.Name] = f;
			}
			foreach (ValueTuple<DefaultDocumentList, bool> t2 in xmlFiles)
			{
				if (!t2.Item2)
				{
					dict[t2.Item1.Name] = t2.Item1;
				}
			}
			lists.AddRange(dict.Values);
			lists.Sort((DefaultDocumentList a, DefaultDocumentList b) => StringComparer.OrdinalIgnoreCase.Compare(a.Name, b.Name));
			return lists.ToArray();
		}

		// Token: 0x06002C94 RID: 11412 RVA: 0x000B5B78 File Offset: 0x000B3D78
		[return: TupleElementNames(new string[]
		{
			"list",
			"isDefault"
		})]
		private static ValueTuple<DefaultDocumentList, bool>? ReadDefaultFileList(string filename)
		{
			try
			{
				XElement root = XDocument.Load(filename, LoadOptions.None).Root;
				if (((root != null) ? root.Name : null) != "FileList")
				{
					return null;
				}
				string name = (string)root.Attribute("name");
				if (string2.IsNullOrWhiteSpace(name))
				{
					return null;
				}
				bool? isDefault = (bool?)root.Attribute("default");
				DefaultDocumentList i = new DefaultDocumentList(name);
				foreach (XElement sect in root.Elements("File"))
				{
					string name2 = (string)sect.Attribute("name");
					if (string2.IsNullOrWhiteSpace(name2))
					{
						return null;
					}
					string type = ((string)sect.Attribute("type")) ?? "gac";
					string guidStr = (string)sect.Attribute("guid");
					Guid guid = Guid.Empty;
					bool hasGuid = guidStr != null && Guid.TryParse(guidStr, out guid);
					if (type.Equals("file"))
					{
						i.Add(DsDocumentInfo.CreateDocument(name2));
					}
					else if (type.Equals("refasm"))
					{
						i.Add(new DsDocumentInfo(name2, DocumentConstants.DOCUMENTTYPE_REFASM));
					}
					else if (type.Equals("user-file") && hasGuid)
					{
						i.Add(new DsDocumentInfo(name2, guid));
					}
					else
					{
						i.Add(DsDocumentInfo.CreateGacDocument(name2));
					}
				}
				return new ValueTuple<DefaultDocumentList, bool>?(new ValueTuple<DefaultDocumentList, bool>(i, isDefault.GetValueOrDefault()));
			}
			catch
			{
			}
			return null;
		}

		// Token: 0x06002C95 RID: 11413 RVA: 0x000B5D98 File Offset: 0x000B3F98
		private static string[] GetFiles(string dir)
		{
			try
			{
				return Directory.GetFiles(dir);
			}
			catch
			{
			}
			return Array.Empty<string>();
		}

		// Token: 0x04001123 RID: 4387
		private readonly CancellationToken cancellationToken;
	}
}
