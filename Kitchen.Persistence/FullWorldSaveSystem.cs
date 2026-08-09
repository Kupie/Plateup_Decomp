using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Platforms;
using Unity.Entities;
using Unity.Entities.Serialization;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000009 RID: 9
	public class FullWorldSaveSystem
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000009 RID: 9 RVA: 0x00002241 File Offset: 0x00000441
		public SaveSystemType SaveSystemType
		{
			get
			{
				return SaveSystemType.FullWorld;
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002244 File Offset: 0x00000444
		public FullWorldSaveSystem(SaveStorage<Nothing>[] save_data, PackProgressionSaveSystem progress)
		{
			this.SaveData = save_data;
			this.Progress = progress;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x0000226C File Offset: 0x0000046C
		public async Task Initialise()
		{
			Task[] array = new Task[this.SaveData.Length];
			for (int i = 0; i < this.SaveData.Length; i++)
			{
				array[i] = this.SaveData[i].Initialise(null);
			}
			await Task.WhenAll(array);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000022B1 File Offset: 0x000004B1
		public IEnumerable<ValueTuple<World, SaveState>> All()
		{
			foreach (SaveStorage<Nothing> saveStorage in this.SaveData)
			{
				World world = new World("FullWorldSaveSystem temp all", WorldFlags.Simulation);
				try
				{
					SaveState saveState = this.LoadEntities(world.EntityManager, saveStorage);
					yield return new ValueTuple<World, SaveState>(world, saveState);
				}
				finally
				{
					world.Dispose();
				}
				world = null;
			}
			SaveStorage<Nothing>[] array = null;
			yield break;
			yield break;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000022C4 File Offset: 0x000004C4
		private bool TryGetSave(int slot, out SaveStorage<Nothing> ret)
		{
			int num = slot - 1;
			if (num < 0 || num >= this.SaveData.Length)
			{
				ret = null;
				return false;
			}
			ret = this.SaveData[num];
			return true;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000022F4 File Offset: 0x000004F4
		private SaveState LoadEntities(EntityManager to_manager, SaveStorage<Nothing> save_storage)
		{
			SaveState saveState = SaveState.Empty;
			List<SaveInfo<Nothing>> list = save_storage.Get();
			for (int i = 0; i < list.Count; i++)
			{
				SaveInfo<Nothing> saveInfo = list[i];
				if (this.Deserialise(to_manager, saveInfo.Data))
				{
					save_storage.LoadedSuccessfully(i);
					saveState = SaveState.Loaded;
					break;
				}
				saveState = SaveState.Failed;
			}
			return saveState;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002340 File Offset: 0x00000540
		public void Clear(int slot)
		{
			SaveStorage<Nothing> saveStorage;
			if (this.TryGetSave(slot, out saveStorage))
			{
				saveStorage.Clear();
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002360 File Offset: 0x00000560
		public bool Save(EntityManager from_manager, int slot)
		{
			this.AllPersists(from_manager.World, delegate(IPersist p)
			{
				p.BeforeSaving(this.SaveSystemType);
			});
			this.DestroyPersistEntities(this.TempWorld.EntityManager);
			this.TempWorld.EntityManager.MoveEntitiesFrom(from_manager, this.GetPersistEntities(from_manager));
			bool flag = this.Serialise(slot);
			from_manager.MoveEntitiesFrom(this.TempWorld.EntityManager);
			this.AllPersists(from_manager.World, delegate(IPersist p)
			{
				p.AfterSaving(this.SaveSystemType);
			});
			return flag;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000023E4 File Offset: 0x000005E4
		public bool Load(EntityManager to_manager, int slot)
		{
			SaveStorage<Nothing> saveStorage;
			if (!this.TryGetSave(slot, out saveStorage))
			{
				return false;
			}
			foreach (ComponentSystemBase componentSystemBase in to_manager.World.Systems)
			{
				if (componentSystemBase is EntityCommandBufferSystem)
				{
					componentSystemBase.Update();
				}
			}
			PackSave packSave = this.Progress.ExtractPackSave(to_manager);
			bool flag = this.LoadEntities(this.TempWorld.EntityManager, saveStorage) == SaveState.Loaded;
			if (flag)
			{
				this.AllPersists(to_manager.World, delegate(IPersist p)
				{
					p.BeforeLoading(this.SaveSystemType);
				});
				this.DestroyPersistEntities(to_manager);
				to_manager.MoveEntitiesFrom(this.TempWorld.EntityManager);
				this.AllPersists(to_manager.World, delegate(IPersist p)
				{
					p.AfterLoading(this.SaveSystemType);
				});
				this.Progress.InsertPackSave(to_manager, packSave);
			}
			return flag;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000024D4 File Offset: 0x000006D4
		private bool Serialise(int slot)
		{
			try
			{
				SaveStorage<Nothing> saveStorage;
				if (!this.TryGetSave(slot, out saveStorage))
				{
					return false;
				}
				using (MemoryBinaryWriter memoryBinaryWriter = new MemoryBinaryWriter())
				{
					object[] array;
					SerializeUtility.SerializeWorld(this.TempWorld.EntityManager, memoryBinaryWriter, out array);
					byte[] array2 = new byte[memoryBinaryWriter.content.Length];
					for (int i = 0; i < memoryBinaryWriter.content.Length; i++)
					{
						array2[i] = memoryBinaryWriter.content[i];
					}
					if (array.Length != 0)
					{
						Debug.LogWarning("Found shared components when saving!");
					}
					saveStorage.Set(array2);
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning(ex);
				return false;
			}
			return true;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002598 File Offset: 0x00000798
		private bool Deserialise(EntityManager to_manager, byte[] data)
		{
			this.DestroyPersistEntities(to_manager);
			ExclusiveEntityTransaction exclusiveEntityTransaction = to_manager.BeginExclusiveEntityTransaction();
			bool flag = true;
			try
			{
				using (ArrayBinaryReader arrayBinaryReader = new ArrayBinaryReader(data))
				{
					SerializeUtility.DeserializeWorld(exclusiveEntityTransaction, arrayBinaryReader, null);
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning(string.Format("Failed to load the save ({0})", ex));
				flag = false;
			}
			finally
			{
				to_manager.EndExclusiveEntityTransaction();
			}
			if (!flag)
			{
				this.DestroyPersistEntities(to_manager);
			}
			return flag;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002624 File Offset: 0x00000824
		private void AllPersists(World world, Action<IPersist> func)
		{
			foreach (ComponentSystemBase componentSystemBase in world.Systems)
			{
				IPersist persist = componentSystemBase as IPersist;
				if (persist != null)
				{
					func(persist);
				}
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002684 File Offset: 0x00000884
		private EntityQuery GetPersistEntities(EntityManager em)
		{
			return em.CreateEntityQuery(new EntityQueryDesc[]
			{
				new EntityQueryDesc
				{
					None = new ComponentType[] { ComponentType.ReadWrite<CDoNotPersist>() }
				}
			});
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000026C0 File Offset: 0x000008C0
		private void DestroyPersistEntities(EntityManager em)
		{
			em.DestroyEntity(this.GetPersistEntities(em));
		}

		// Token: 0x04000010 RID: 16
		private World TempWorld = new World("FullWorldSaveSystem temp", WorldFlags.Simulation);

		// Token: 0x04000011 RID: 17
		private SaveStorage<Nothing>[] SaveData;

		// Token: 0x04000012 RID: 18
		private PackProgressionSaveSystem Progress;
	}
}
