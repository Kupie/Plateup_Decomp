using System;
using System.Collections.Generic;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200036A RID: 874
	public abstract class PackSaveCardSets
	{
		// Token: 0x0200036B RID: 875
		public class SaveAny : PackSaver<PackSaveCardSets.V4>
		{
			// Token: 0x06000A43 RID: 2627 RVA: 0x0002D658 File Offset: 0x0002B858
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
			}
		}

		// Token: 0x0200036C RID: 876
		public class LoadV1 : PackLoader<PackSaveCardSets.V1>
		{
			// Token: 0x06000A45 RID: 2629 RVA: 0x0002D668 File Offset: 0x0002B868
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
			}
		}

		// Token: 0x0200036D RID: 877
		public class LoadV2 : PackLoader<PackSaveCardSets.V2>
		{
			// Token: 0x06000A47 RID: 2631 RVA: 0x0002D678 File Offset: 0x0002B878
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
			}
		}

		// Token: 0x0200036E RID: 878
		public class LoadV3 : PackLoader<PackSaveCardSets.V3>
		{
			// Token: 0x06000A49 RID: 2633 RVA: 0x0002D688 File Offset: 0x0002B888
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
			}
		}

		// Token: 0x0200036F RID: 879
		public class LoadV4 : PackLoader<PackSaveCardSets.V4>
		{
			// Token: 0x06000A4B RID: 2635 RVA: 0x0002D698 File Offset: 0x0002B898
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
			}
		}

		// Token: 0x02000370 RID: 880
		[MessagePackObject(false)]
		[AutoUnionIndex(7)]
		[Serializable]
		public struct V4 : IPackSaveObject, ISaveObject
		{
			// Token: 0x06000A4C RID: 2636 RVA: 0x0002D6A0 File Offset: 0x0002B8A0
			public bool Save(EntityManager em, Entity e)
			{
				EntityContext entityContext = new EntityContext(em);
				CFranchiseItem cfranchiseItem;
				if (!entityContext.Require<CFranchiseItem>(e, out cfranchiseItem))
				{
					return false;
				}
				CFranchiseTier cfranchiseTier;
				if (!entityContext.Require<CFranchiseTier>(e, out cfranchiseTier))
				{
					return false;
				}
				if (entityContext.Has<SLayout>(e))
				{
					return false;
				}
				this.Tier = cfranchiseTier.Tier;
				this.Name = cfranchiseItem.Name.Value;
				this.Cards = cfranchiseItem.Cards;
				this.MapSeed = cfranchiseItem.MapSeed;
				return true;
			}

			// Token: 0x06000A4D RID: 2637 RVA: 0x0002D714 File Offset: 0x0002B914
			public void Load(EntityManager em)
			{
				EntityContext entityContext = new EntityContext(em);
				Entity entity = entityContext.CreateEntity();
				entityContext.Add<CPersistThroughSceneChanges>(entity);
				entityContext.Set<CPersistentItem>(entity, new CPersistentItem
				{
					Type = PersistentStorageType.FranchiseCardSet,
					ItemID = AssetReference.FranchiseCardSet
				});
				entityContext.Set<CFranchiseTier>(entity, new CFranchiseTier
				{
					Tier = this.Tier
				});
				DataObjectList dataObjectList = default(DataObjectList);
				foreach (int num in this.Cards)
				{
					dataObjectList.Add(num);
				}
				entityContext.Set<CFranchiseItem>(entity, new CFranchiseItem
				{
					Name = (this.Name ?? ""),
					Cards = dataObjectList,
					MapSeed = this.MapSeed
				});
			}

			// Token: 0x04000938 RID: 2360
			[Key(0)]
			public int Tier;

			// Token: 0x04000939 RID: 2361
			[Key(1)]
			public string Name;

			// Token: 0x0400093A RID: 2362
			[Key(2)]
			public DataObjectList Cards;

			// Token: 0x0400093B RID: 2363
			[Key(3)]
			public Seed MapSeed;
		}

		// Token: 0x02000371 RID: 881
		[MessagePackFormatter(typeof(PackSaveCardSets.V3.PackSaveCardSetsV3Formatter))]
		[AutoUnionIndex(6)]
		[MessagePackObject(false)]
		[Serializable]
		public struct V3 : IPackSaveObject, ISaveObject
		{
			// Token: 0x06000A4E RID: 2638 RVA: 0x00002676 File Offset: 0x00000876
			public bool Save(EntityManager em, Entity e)
			{
				return false;
			}

			// Token: 0x06000A4F RID: 2639 RVA: 0x0002D814 File Offset: 0x0002BA14
			public void Load(EntityManager em)
			{
				EntityContext entityContext = new EntityContext(em);
				Entity entity = entityContext.CreateEntity();
				entityContext.Add<CPersistThroughSceneChanges>(entity);
				entityContext.Set<CPersistentItem>(entity, new CPersistentItem
				{
					Type = PersistentStorageType.FranchiseCardSet,
					ItemID = AssetReference.FranchiseCardSet
				});
				entityContext.Set<CFranchiseTier>(entity, new CFranchiseTier
				{
					Tier = this.Tier
				});
				DataObjectList dataObjectList = default(DataObjectList);
				foreach (int num in this.Cards)
				{
					dataObjectList.Add(num);
				}
				entityContext.Set<CFranchiseItem>(entity, new CFranchiseItem
				{
					Name = (this.Name ?? ""),
					Cards = dataObjectList,
					MapSeed = Seed.Generate(this.MapSeed)
				});
			}

			// Token: 0x0400093C RID: 2364
			[Key(0)]
			public int Tier;

			// Token: 0x0400093D RID: 2365
			[Key(1)]
			public string Name;

			// Token: 0x0400093E RID: 2366
			[Key(2)]
			public DataObjectList Cards;

			// Token: 0x0400093F RID: 2367
			[Key(3)]
			public int MapSeed;

			// Token: 0x02000372 RID: 882
			private class PackSaveCardSetsV3Formatter : IMessagePackFormatter<PackSaveCardSets.V3>, IMessagePackFormatter
			{
				// Token: 0x06000A50 RID: 2640 RVA: 0x0002D918 File Offset: 0x0002BB18
				public void Serialize(ref MessagePackWriter writer, PackSaveCardSets.V3 value, MessagePackSerializerOptions options)
				{
					IFormatterResolver resolver = options.Resolver;
					writer.WriteArrayHeader(4);
					writer.Write(value.Tier);
					resolver.GetFormatterWithVerify<string>().Serialize(ref writer, value.Name, options);
					resolver.GetFormatterWithVerify<DataObjectList>().Serialize(ref writer, value.Cards, options);
					writer.Write(value.MapSeed);
				}

				// Token: 0x06000A51 RID: 2641 RVA: 0x0002D970 File Offset: 0x0002BB70
				public PackSaveCardSets.V3 Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
				{
					if (reader.TryReadNil())
					{
						throw new InvalidOperationException("typecode is null, struct not supported");
					}
					options.Security.DepthStep(ref reader);
					IFormatterResolver resolver = options.Resolver;
					int num = reader.ReadArrayHeader();
					PackSaveCardSets.V3 v = default(PackSaveCardSets.V3);
					int i = 0;
					while (i < num)
					{
						switch (i)
						{
						case 0:
							v.Tier = reader.ReadInt32();
							break;
						case 1:
							v.Name = resolver.GetFormatterWithVerify<string>().Deserialize(ref reader, options);
							break;
						case 2:
							v.Cards = resolver.GetFormatterWithVerify<DataObjectList>().Deserialize(ref reader, options);
							break;
						case 3:
						{
							MessagePackReader messagePackReader = reader.CreatePeekReader();
							try
							{
								v.MapSeed = messagePackReader.ReadInt32();
								reader.ReadInt32();
								break;
							}
							catch
							{
								resolver.GetFormatterWithVerify<Seed>().Deserialize(ref reader, options);
								break;
							}
							goto IL_00BF;
						}
						default:
							goto IL_00BF;
						}
						IL_00C5:
						i++;
						continue;
						IL_00BF:
						reader.Skip();
						goto IL_00C5;
					}
					int depth = reader.Depth;
					reader.Depth = depth - 1;
					return v;
				}
			}
		}

		// Token: 0x02000373 RID: 883
		[MessagePackObject(false)]
		[AutoUnionIndex(5)]
		[Serializable]
		public struct V2 : IPackSaveObject, ISaveObject
		{
			// Token: 0x06000A53 RID: 2643 RVA: 0x00002676 File Offset: 0x00000876
			public bool Save(EntityManager em, Entity e)
			{
				return false;
			}

			// Token: 0x06000A54 RID: 2644 RVA: 0x0002DA70 File Offset: 0x0002BC70
			public void Load(EntityManager em)
			{
				EntityContext entityContext = new EntityContext(em);
				Entity entity = entityContext.CreateEntity();
				entityContext.Add<CPersistThroughSceneChanges>(entity);
				entityContext.Set<CPersistentItem>(entity, new CPersistentItem
				{
					Type = PersistentStorageType.FranchiseCardSet,
					ItemID = AssetReference.FranchiseCardSet
				});
				entityContext.Set<CFranchiseTier>(entity, new CFranchiseTier
				{
					Tier = this.Tier
				});
				DataObjectList dataObjectList = default(DataObjectList);
				if (this.Cards != null)
				{
					foreach (int num in this.Cards)
					{
						dataObjectList.Add(num);
					}
				}
				entityContext.Set<CFranchiseItem>(entity, new CFranchiseItem
				{
					Name = (this.Name ?? ""),
					Cards = dataObjectList,
					MapSeed = Seed.Generate(this.MapSeed)
				});
			}

			// Token: 0x04000940 RID: 2368
			[Key(0)]
			public int Tier;

			// Token: 0x04000941 RID: 2369
			[Key(1)]
			public string Name;

			// Token: 0x04000942 RID: 2370
			[Key(2)]
			public List<int> Cards;

			// Token: 0x04000943 RID: 2371
			[Key(3)]
			public int MapSeed;
		}

		// Token: 0x02000374 RID: 884
		[AutoUnionIndex(1)]
		[MessagePackObject(false)]
		[Serializable]
		public struct V1 : IPackSaveObject, ISaveObject
		{
			// Token: 0x06000A55 RID: 2645 RVA: 0x00002676 File Offset: 0x00000876
			public bool Save(EntityManager em, Entity e)
			{
				return false;
			}

			// Token: 0x06000A56 RID: 2646 RVA: 0x0002DB7C File Offset: 0x0002BD7C
			public void Load(EntityManager em)
			{
				EntityContext entityContext = new EntityContext(em);
				Entity entity = entityContext.CreateEntity();
				entityContext.Add<CPersistThroughSceneChanges>(entity);
				entityContext.Set<CPersistentItem>(entity, new CPersistentItem
				{
					Type = PersistentStorageType.FranchiseCardSet,
					ItemID = AssetReference.FranchiseCardSet
				});
				entityContext.Set<CFranchiseTier>(entity, new CFranchiseTier
				{
					Tier = this.Tier
				});
				DataObjectList dataObjectList = default(DataObjectList);
				if (this.Cards != null)
				{
					foreach (int num in this.Cards)
					{
						dataObjectList.Add(num);
					}
				}
				entityContext.Set<CFranchiseItem>(entity, new CFranchiseItem
				{
					Name = (this.Name ?? ""),
					Cards = dataObjectList
				});
			}

			// Token: 0x04000944 RID: 2372
			[Key(0)]
			public int Tier;

			// Token: 0x04000945 RID: 2373
			[Key(1)]
			public string Name;

			// Token: 0x04000946 RID: 2374
			[Key(2)]
			public List<int> Cards;
		}
	}
}
