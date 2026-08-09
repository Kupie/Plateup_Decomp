using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Unity.Entities;

namespace KitchenMods
{
	// Token: 0x0200000A RID: 10
	public class AssemblyModPack : ModPack
	{
		// Token: 0x0600001A RID: 26 RVA: 0x00002788 File Offset: 0x00000988
		public static bool TryLoadFile(string path, out AssemblyModPack pack)
		{
			pack = null;
			if (!Path.GetExtension(path).Equals(".dll"))
			{
				return false;
			}
			byte[] array = new byte[0];
			try
			{
				array = File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path) + ".pdb"));
			}
			catch (Exception)
			{
			}
			pack = new AssemblyModPack(Path.GetFileName(path), File.ReadAllBytes(path), array);
			return true;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002800 File Offset: 0x00000A00
		public AssemblyModPack(string name, byte[] data, byte[] debug_data)
			: base(name, data)
		{
			this.DebugData = debug_data;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002832 File Offset: 0x00000A32
		public override void Activate()
		{
			if (this.DebugData.Length == 0)
			{
				this.Asm = Assembly.Load(this.Data);
				return;
			}
			this.Asm = Assembly.Load(this.Data, this.DebugData);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002868 File Offset: 0x00000A68
		public override void PostActivate()
		{
			try
			{
				foreach (Type type in this.Asm.GetTypes())
				{
					if (typeof(IModInitializer).IsAssignableFrom(type))
					{
						try
						{
							if (!type.IsAbstract)
							{
								IModInitializer modInitializer = Activator.CreateInstance(type) as IModInitializer;
								if (modInitializer != null)
								{
									this.Initializers.Add(modInitializer);
								}
							}
						}
						catch (Exception ex)
						{
							throw new ModPackLoadException(string.Format("Mod loading failed to instantiate IModInitializer {0}: {1}", type, ex));
						}
					}
					if (typeof(IModSystem).IsAssignableFrom(type))
					{
						this.Systems.Add(type);
					}
					if (typeof(IModComponent).IsAssignableFrom(type))
					{
						this.Components.Add(type);
					}
				}
				foreach (IModInitializer modInitializer2 in this.Initializers)
				{
					modInitializer2.PostActivate(this.Mod);
				}
			}
			catch (ReflectionTypeLoadException ex2)
			{
				throw new ModPackLoadException(string.Format("Failed to load types of {0}:{1}. Was it built for an old version of PlateUp!?", ex2, this.Name));
			}
			catch (Exception ex3)
			{
				throw new ModPackLoadException(string.Format("Failed to load code pack of {0}: {1}", this.Name, ex3));
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000029C8 File Offset: 0x00000BC8
		public override void Inject(ModInjectionContext injection_context)
		{
			foreach (IModInitializer modInitializer in this.Initializers)
			{
				modInitializer.PreInject();
			}
			foreach (Type type in this.Systems)
			{
				if (typeof(IModSystem).IsAssignableFrom(type))
				{
					UpdateInGroupAttribute customAttribute = type.GetCustomAttribute<UpdateInGroupAttribute>();
					Type type2 = ((customAttribute == null) ? typeof(SimulationSystemGroup) : customAttribute.GroupType);
					ComponentSystemGroup componentSystemGroup = injection_context.World.GetOrCreateSystem(type2) as ComponentSystemGroup;
					if (componentSystemGroup != null)
					{
						componentSystemGroup.AddSystemToUpdateList(injection_context.World.GetOrCreateSystem(type));
						componentSystemGroup.SortSystems();
					}
				}
			}
			foreach (IModInitializer modInitializer2 in this.Initializers)
			{
				modInitializer2.PostInject();
			}
		}

		// Token: 0x04000011 RID: 17
		private List<Type> Systems = new List<Type>();

		// Token: 0x04000012 RID: 18
		private List<Type> Components = new List<Type>();

		// Token: 0x04000013 RID: 19
		private List<IModInitializer> Initializers = new List<IModInitializer>();

		// Token: 0x04000014 RID: 20
		public Assembly Asm;

		// Token: 0x04000015 RID: 21
		private byte[] DebugData;
	}
}
