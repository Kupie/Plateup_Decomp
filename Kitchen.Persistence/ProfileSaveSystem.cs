using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Kitchen.Serialisation;
using MessagePack;
using Newtonsoft.Json;
using Platforms;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000011 RID: 17
	public class ProfileSaveSystem
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002CCC File Offset: 0x00000ECC
		public SaveSystemType SaveSystemType
		{
			get
			{
				return SaveSystemType.Partial;
			}
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002CCF File Offset: 0x00000ECF
		public ProfileSaveSystem(SaveStorage<Nothing> save_storage)
		{
			this.SaveStorage = save_storage;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002CF0 File Offset: 0x00000EF0
		public async Task Initialise()
		{
			await this.SaveStorage.Initialise(null);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002D38 File Offset: 0x00000F38
		public bool Save<T>(T value)
		{
			try
			{
				byte[] array = MessagePackUtility.Serialize<T>(value, false);
				this.SaveStorage.Set(array);
			}
			catch (Exception)
			{
				return false;
			}
			return true;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002D74 File Offset: 0x00000F74
		public bool Load<T>(out T ret)
		{
			ret = default(T);
			List<SaveInfo<Nothing>> list = this.SaveStorage.Get();
			for (int i = 0; i < list.Count; i++)
			{
				SaveInfo<Nothing> saveInfo = list[i];
				if (saveInfo.Data != null)
				{
					try
					{
						ret = MessagePackUtility.Deserialize<T>(saveInfo.Data, false);
						this.SaveStorage.LoadedSuccessfully(i);
						return true;
					}
					catch (EndOfStreamException)
					{
						Debug.LogWarning("Tried to read an empty file as a profile save");
					}
					catch (ArgumentException ex)
					{
						Debug.LogError(string.Format("Failed to load the save ({0}): {1}", saveInfo.Name, ex));
					}
					catch (Exception ex2) when (ex2 is MessagePackSerializationException || ex2 is InvalidCastException)
					{
						Debug.LogWarning("Failed to load the save (" + saveInfo.Name + ") in MessagePack format - trying again in JSON format...");
						try
						{
							ret = JsonConvert.DeserializeObject<T>(saveInfo.Text(), this.JSONSettings);
							Debug.LogWarning("Loaded the save from JSON format. It will be converted on save...");
							return true;
						}
						catch (Exception ex3)
						{
							Debug.LogError(string.Format("Failed to load the save ({0}): {1}", saveInfo.Name, ex3));
						}
					}
				}
			}
			return false;
		}

		// Token: 0x04000025 RID: 37
		private readonly SaveStorage<Nothing> SaveStorage;

		// Token: 0x04000026 RID: 38
		private JsonSerializerSettings JSONSettings = new JsonSerializerSettings
		{
			ReferenceLoopHandling = ReferenceLoopHandling.Ignore
		};
	}
}
