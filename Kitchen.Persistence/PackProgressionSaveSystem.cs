using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Kitchen.Serialisation;
using Newtonsoft.Json;
using Platforms;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000010 RID: 16
	public class PackProgressionSaveSystem
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002708 File Offset: 0x00000908
		protected string Name
		{
			get
			{
				return "ProgressionSave";
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000021 RID: 33 RVA: 0x0000270F File Offset: 0x0000090F
		public SaveSystemType SaveSystemType
		{
			get
			{
				return SaveSystemType.Partial;
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002712 File Offset: 0x00000912
		public PackProgressionSaveSystem(SaveStorage<ProgressInfo> save_storage)
		{
			this.SaveStorage = save_storage;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002724 File Offset: 0x00000924
		public async Task Initialise()
		{
			await this.SaveStorage.Initialise(delegate(byte[] data, bool ok)
			{
				PackSave packSave;
				if (!ok || !this.Deserialise(data, out packSave))
				{
					return default(ProgressInfo);
				}
				return this.GetProgress(packSave);
			});
		}

		// Token: 0x06000024 RID: 36 RVA: 0x0000276C File Offset: 0x0000096C
		private bool Serialise(PackSave save)
		{
			try
			{
				byte[] array = MessagePackUtility.Serialize<PackSave>(save, false);
				this.SaveStorage.Set(array, this.GetProgress(save));
			}
			catch (Exception ex)
			{
				Debug.LogError("Failed to create save");
				Debug.LogError(ex);
				return false;
			}
			return true;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000027BC File Offset: 0x000009BC
		private bool Deserialise(byte[] data, out PackSave save)
		{
			try
			{
				save = MessagePackUtility.Deserialize<PackSave>(data, false);
			}
			catch (Exception ex)
			{
				try
				{
					JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings
					{
						TypeNameHandling = TypeNameHandling.Auto
					};
					save = JsonConvert.DeserializeObject<PackSave>(Encoding.UTF8.GetString(data), jsonSerializerSettings);
					Debug.LogWarning("Successfully loaded in JSON format");
				}
				catch (Exception)
				{
					Debug.LogWarning(string.Format("Failed to load the progress save ({0}) in MessagePack format", ex));
					save = default(PackSave);
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002848 File Offset: 0x00000A48
		public PackSave ExtractPackSave(EntityManager from_manager)
		{
			PackProgressionSaveSystem.<>c__DisplayClass9_0 CS$<>8__locals1 = new PackProgressionSaveSystem.<>c__DisplayClass9_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.from_manager = from_manager;
			PackProgressionSaveSystem.<>c__DisplayClass9_0 CS$<>8__locals2 = CS$<>8__locals1;
			PackSave packSave = new PackSave
			{
				SaveVersion = 1,
				SaveObjects = new List<ISaveObject>()
			};
			CS$<>8__locals2.save = packSave;
			this.AllPersists(CS$<>8__locals1.from_manager.World, delegate(IPersist p)
			{
				p.BeforeSaving(CS$<>8__locals1.<>4__this.SaveSystemType);
			});
			using (NativeArray<Entity> allEntities = CS$<>8__locals1.from_manager.GetAllEntities(Allocator.Temp))
			{
				using (NativeArray<Entity>.Enumerator enumerator = allEntities.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Entity ent = enumerator.Current;
						this.AllTypeSystems<IPackSaver>(CS$<>8__locals1.from_manager.World, delegate(IPackSaver s)
						{
							ISaveObject saveObject;
							if (s.SaveEntity(CS$<>8__locals1.from_manager, ent, out saveObject))
							{
								CS$<>8__locals1.save.SaveObjects.Add(saveObject);
							}
						});
					}
				}
				this.AllPersists(CS$<>8__locals1.from_manager.World, delegate(IPersist p)
				{
					p.AfterSaving(CS$<>8__locals1.<>4__this.SaveSystemType);
				});
				packSave = CS$<>8__locals1.save;
			}
			return packSave;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x0000296C File Offset: 0x00000B6C
		public void InsertPackSave(EntityManager to_manager, PackSave save)
		{
			this.AllPersists(to_manager.World, delegate(IPersist p)
			{
				p.BeforeLoading(this.SaveSystemType);
			});
			using (NativeArray<Entity> allEntities = to_manager.GetAllEntities(Allocator.Temp))
			{
				using (NativeArray<Entity>.Enumerator enumerator = allEntities.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Entity ent = enumerator.Current;
						this.AllTypeSystems<IPackSaver>(to_manager.World, delegate(IPackSaver s)
						{
							s.PrepareEntity(to_manager, ent);
						});
					}
				}
				using (List<ISaveObject>.Enumerator enumerator2 = save.SaveObjects.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						ISaveObject obj = enumerator2.Current;
						this.AllTypeSystems<IPackLoader>(to_manager.World, delegate(IPackLoader s)
						{
							s.LoadEntity(to_manager, obj);
						});
					}
				}
				this.AllPersists(to_manager.World, delegate(IPersist p)
				{
					p.AfterLoading(this.SaveSystemType);
				});
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002AD4 File Offset: 0x00000CD4
		public bool Save(EntityManager from_manager)
		{
			PackSave packSave = this.ExtractPackSave(from_manager);
			return this.Serialise(packSave);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002AF0 File Offset: 0x00000CF0
		public bool Load(EntityManager to_manager)
		{
			List<SaveInfo<ProgressInfo>> list = this.SaveStorage.Get();
			for (int i = 0; i < list.Count; i++)
			{
				SaveInfo<ProgressInfo> saveInfo = list[i];
				PackSave packSave;
				if (saveInfo.Data != null && this.Deserialise(saveInfo.Data, out packSave))
				{
					this.InsertPackSave(to_manager, packSave);
					this.SaveStorage.LoadedSuccessfully(i);
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002B54 File Offset: 0x00000D54
		private ProgressInfo GetProgress(PackSave save)
		{
			foreach (ISaveObject saveObject in save.SaveObjects)
			{
				if (saveObject != null)
				{
					IProgress progress = saveObject as IProgress;
					if (progress != null)
					{
						return progress.Progress();
					}
				}
			}
			return default(ProgressInfo);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002BC4 File Offset: 0x00000DC4
		protected void AllPersists(World world, Action<IPersist> func)
		{
			foreach (ComponentSystemBase componentSystemBase in world.Systems)
			{
				if (componentSystemBase.ShouldRunSystem())
				{
					IPersist persist = componentSystemBase as IPersist;
					if (persist != null)
					{
						func(persist);
					}
				}
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002C2C File Offset: 0x00000E2C
		protected void AllTypeSystems<T>(World world, Action<T> func)
		{
			foreach (ComponentSystemBase componentSystemBase in world.Systems)
			{
				if (componentSystemBase is T)
				{
					T t = componentSystemBase as T;
					if (componentSystemBase.ShouldRunSystem())
					{
						func(t);
					}
				}
			}
		}

		// Token: 0x04000024 RID: 36
		private SaveStorage<ProgressInfo> SaveStorage;
	}
}
