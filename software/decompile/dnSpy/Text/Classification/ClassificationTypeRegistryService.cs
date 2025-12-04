using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Classification
{
	// Token: 0x020001AF RID: 431
	[Export(typeof(IClassificationTypeRegistryService))]
	internal sealed class ClassificationTypeRegistryService : IClassificationTypeRegistryService
	{
		// Token: 0x06000E89 RID: 3721 RVA: 0x000415DC File Offset: 0x0003F7DC
		[ImportingConstructor]
		private ClassificationTypeRegistryService([ImportMany] IEnumerable<Lazy<ClassificationTypeDefinition, IClassificationTypeDefinitionMetadata>> classificationTypeDefinitions)
		{
			this.toClassificationType = new Dictionary<string, IClassificationType>();
			this.transientNameToType = new Dictionary<string, IClassificationType>();
			new ClassificationTypeRegistryService.ClassificationTypeCreator(this, classificationTypeDefinitions);
			IClassificationType classificationType = this.GetClassificationType("(TRANSIENT)");
			if (classificationType == null)
			{
				throw new InvalidOperationException();
			}
			this.transientClassificationType = classificationType;
		}

		// Token: 0x06000E8A RID: 3722 RVA: 0x00041628 File Offset: 0x0003F828
		public IClassificationType CreateClassificationType(string type, IEnumerable<IClassificationType> baseTypes)
		{
			if (baseTypes == null)
			{
				throw new ArgumentNullException("baseTypes");
			}
			if (this.toClassificationType.ContainsKey(type))
			{
				throw new InvalidOperationException();
			}
			ClassificationType ct = new ClassificationType(type, baseTypes);
			this.toClassificationType.Add(type, ct);
			return ct;
		}

		// Token: 0x06000E8B RID: 3723 RVA: 0x0004166D File Offset: 0x0003F86D
		public IClassificationType CreateTransientClassificationType(params IClassificationType[] baseTypes)
		{
			return this.CreateTransientClassificationType(baseTypes);
		}

		// Token: 0x06000E8C RID: 3724 RVA: 0x00041678 File Offset: 0x0003F878
		public IClassificationType CreateTransientClassificationType(IEnumerable<IClassificationType> baseTypes)
		{
			if (baseTypes == null)
			{
				throw new ArgumentNullException("baseTypes");
			}
			IClassificationType[] bts = baseTypes.ToArray<IClassificationType>();
			if (bts.Length == 0)
			{
				throw new InvalidOperationException();
			}
			Array.Sort<IClassificationType>(bts, (IClassificationType a, IClassificationType b) => a.Classification.CompareTo(b.Classification));
			string name = this.GetTransientName(bts);
			IClassificationType ct;
			if (this.transientNameToType.TryGetValue(name, out ct))
			{
				return ct;
			}
			ct = new ClassificationType(name, baseTypes);
			this.transientNameToType.Add(name, ct);
			return ct;
		}

		// Token: 0x06000E8D RID: 3725 RVA: 0x000416FC File Offset: 0x0003F8FC
		private string GetTransientName(IEnumerable<IClassificationType> baseTypes)
		{
			StringBuilder sb = new StringBuilder();
			foreach (IClassificationType bt in baseTypes)
			{
				sb.Append(bt.Classification);
				sb.Append(" - ");
			}
			sb.Append("(TRANSIENT)");
			return sb.ToString();
		}

		// Token: 0x06000E8E RID: 3726 RVA: 0x00041770 File Offset: 0x0003F970
		public IClassificationType GetClassificationType(string type)
		{
			IClassificationType ct;
			this.toClassificationType.TryGetValue(type, out ct);
			return ct;
		}

		// Token: 0x0400051A RID: 1306
		private readonly Dictionary<string, IClassificationType> toClassificationType;

		// Token: 0x0400051B RID: 1307
		private readonly Dictionary<string, IClassificationType> transientNameToType;

		// Token: 0x0400051C RID: 1308
		private readonly IClassificationType transientClassificationType;

		// Token: 0x0400051D RID: 1309
		private const string TRANSIENT_NAME = "(TRANSIENT)";

		// Token: 0x0400051E RID: 1310
		[Export]
		[Name("(TRANSIENT)")]
		private static ClassificationTypeDefinition _transientClassificationTypeDefinition;

		// Token: 0x02000840 RID: 2112
		private sealed class ClassificationTypeCreator
		{
			// Token: 0x06003DB9 RID: 15801 RVA: 0x000ED430 File Offset: 0x000EB630
			public ClassificationTypeCreator(ClassificationTypeRegistryService owner, IEnumerable<Lazy<ClassificationTypeDefinition, IClassificationTypeDefinitionMetadata>> classificationTypeDefinitions)
			{
				this.owner = owner;
				this.rawClassificationTypes = new Dictionary<string, ClassificationTypeRegistryService.ClassificationTypeCreator.RawClassificationType>();
				foreach (IClassificationTypeDefinitionMetadata md in from a in classificationTypeDefinitions
				select a.Metadata)
				{
					string type = md.Name;
					if (type != null && !this.rawClassificationTypes.ContainsKey(type))
					{
						string[] baseTypes = (md.BaseDefinition ?? Array.Empty<string>()).ToArray<string>();
						ClassificationTypeRegistryService.ClassificationTypeCreator.RawClassificationType rawCt = new ClassificationTypeRegistryService.ClassificationTypeCreator.RawClassificationType(type, baseTypes);
						this.rawClassificationTypes.Add(rawCt.Type, rawCt);
					}
				}
				foreach (string type2 in (from a in this.rawClassificationTypes.Values
				select a.Type).ToArray<string>())
				{
					this.TryCreate(type2, 0);
				}
			}

			// Token: 0x06003DBA RID: 15802 RVA: 0x000ED554 File Offset: 0x000EB754
			private IClassificationType TryGet(string type)
			{
				IClassificationType classificationType;
				this.owner.toClassificationType.TryGetValue(type, out classificationType);
				return classificationType;
			}

			// Token: 0x06003DBB RID: 15803 RVA: 0x000ED578 File Offset: 0x000EB778
			private IClassificationType TryCreate(string type, int recurse)
			{
				IClassificationType ct = this.TryGet(type);
				if (ct != null)
				{
					return ct;
				}
				if (recurse > 1000)
				{
					return null;
				}
				ClassificationTypeRegistryService.ClassificationTypeCreator.RawClassificationType rawCt;
				if (!this.rawClassificationTypes.TryGetValue(type, out rawCt))
				{
					return null;
				}
				this.rawClassificationTypes.Remove(rawCt.Type);
				IClassificationType[] baseTypes = new IClassificationType[rawCt.BaseTypes.Length];
				for (int i = 0; i < baseTypes.Length; i++)
				{
					IClassificationType btClassificationType = this.TryCreate(rawCt.BaseTypes[i], recurse + 1);
					if (btClassificationType == null)
					{
						return null;
					}
					baseTypes[i] = btClassificationType;
				}
				ct = new ClassificationType(rawCt.Type, baseTypes);
				this.owner.toClassificationType.Add(ct.Classification, ct);
				return ct;
			}

			// Token: 0x040019E7 RID: 6631
			private readonly ClassificationTypeRegistryService owner;

			// Token: 0x040019E8 RID: 6632
			private readonly Dictionary<string, ClassificationTypeRegistryService.ClassificationTypeCreator.RawClassificationType> rawClassificationTypes;

			// Token: 0x02000C7A RID: 3194
			private sealed class RawClassificationType
			{
				// Token: 0x17001358 RID: 4952
				// (get) Token: 0x06004CF5 RID: 19701 RVA: 0x00114EF3 File Offset: 0x001130F3
				public string Type { get; }

				// Token: 0x17001359 RID: 4953
				// (get) Token: 0x06004CF6 RID: 19702 RVA: 0x00114EFB File Offset: 0x001130FB
				public string[] BaseTypes { get; }

				// Token: 0x06004CF7 RID: 19703 RVA: 0x00114F03 File Offset: 0x00113103
				public RawClassificationType(string guid, string[] baseGuids)
				{
					this.Type = guid;
					this.BaseTypes = baseGuids;
				}
			}
		}
	}
}
