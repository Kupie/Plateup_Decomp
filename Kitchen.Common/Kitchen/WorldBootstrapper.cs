using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200052C RID: 1324
	public class WorldBootstrapper
	{
		// Token: 0x06000FA5 RID: 4005 RVA: 0x00041C7C File Offset: 0x0003FE7C
		public static async void BuildSystemList()
		{
			if (WorldBootstrapper.SystemList == null)
			{
				WorldBootstrapper.SystemList = new List<WorldBootstrapper.SystemSpec>();
			}
			WorldBootstrapper.SystemList.Clear();
			IEnumerable<Type> allSystems = DefaultWorldInitialization.GetAllSystems((WorldSystemFilterFlags)4294967295U, false);
			WorldBootstrapper.<>c__DisplayClass4_0 CS$<>8__locals1;
			CS$<>8__locals1.added_systems = new HashSet<Type>();
			foreach (Type type in allSystems)
			{
				if (type.Namespace != null && type.Namespace.StartsWith("Kitchen") && type.GetCustomAttribute<DisableAutoCreationAttribute>() == null)
				{
					WorldBootstrapper.<BuildSystemList>g__add_system|4_0(type, ref CS$<>8__locals1);
				}
			}
			WorldBootstrapper.<BuildSystemList>g__add_system|4_0(typeof(EndSimulationEntityCommandBufferSystem), ref CS$<>8__locals1);
		}

		// Token: 0x06000FA6 RID: 4006 RVA: 0x00041CB0 File Offset: 0x0003FEB0
		private List<ValueTuple<WorldBootstrapper.SystemSpec, ComponentSystemBase>> PopulateFromSystemList(World world, GameSetupMode mode)
		{
			new Stopwatch().Start();
			List<ValueTuple<WorldBootstrapper.SystemSpec, ComponentSystemBase>> list = new List<ValueTuple<WorldBootstrapper.SystemSpec, ComponentSystemBase>>();
			foreach (WorldBootstrapper.SystemSpec systemSpec in WorldBootstrapper.SystemList)
			{
				if (systemSpec.ModeFilter.HasFlag(mode))
				{
					ComponentSystemBase orCreateSystem = this.CreatedWorld.GetOrCreateSystem(systemSpec.System);
					list.Add(new ValueTuple<WorldBootstrapper.SystemSpec, ComponentSystemBase>(systemSpec, orCreateSystem));
				}
			}
			foreach (ValueTuple<WorldBootstrapper.SystemSpec, ComponentSystemBase> valueTuple in list)
			{
				WorldBootstrapper.SystemSpec item = valueTuple.Item1;
				ComponentSystemBase item2 = valueTuple.Item2;
				if (item.ModeFilter.HasFlag(mode))
				{
					ComponentSystemGroup componentSystemGroup = world.GetOrCreateSystem(item.Parent) as ComponentSystemGroup;
					if (componentSystemGroup == null)
					{
						global::UnityEngine.Debug.LogError(string.Format("Failed for find parent system {0} for new system {1}", item.Parent, item.System));
					}
					else
					{
						ComponentSystemBase componentSystemBase = item2;
						componentSystemGroup.AddSystemToUpdateList(componentSystemBase);
					}
				}
			}
			return list;
		}

		// Token: 0x06000FA7 RID: 4007 RVA: 0x00041DE8 File Offset: 0x0003FFE8
		public WorldBootstrapper(string name, GameSetupMode mode)
		{
			this.CreatedWorld = new World(name, WorldFlags.Simulation);
			if (WorldBootstrapper.SystemList == null)
			{
				WorldBootstrapper.BuildSystemList();
			}
			foreach (ValueTuple<WorldBootstrapper.SystemSpec, ComponentSystemBase> valueTuple in this.PopulateFromSystemList(this.CreatedWorld, mode))
			{
				WorldBootstrapper.SystemSpec item = valueTuple.Item1;
				ComponentSystemBase item2 = valueTuple.Item2;
				try
				{
					if (item.System.IsSubclassOf(typeof(ComponentSystemGroup)))
					{
						((ComponentSystemGroup)item2).SortSystems();
					}
					if (item.System.IsSubclassOf(typeof(GenericSystemBase)))
					{
						((GenericSystemBase)item2).PostInitialisation();
					}
				}
				catch (Exception)
				{
					global::UnityEngine.Debug.LogError(string.Format("Failed to post-initialise system {0}", item2));
				}
			}
			DefaultWorldInitialization.AddSystemsToRootLevelSystemGroups(this.CreatedWorld, WorldBootstrapper.DefaultSystems);
			ScriptBehaviourUpdateOrder.AddWorldToCurrentPlayerLoop(this.CreatedWorld);
		}

		// Token: 0x06000FA9 RID: 4009 RVA: 0x00041F1C File Offset: 0x0004011C
		[CompilerGenerated]
		internal static void <BuildSystemList>g__add_system|4_0(Type system, ref WorldBootstrapper.<>c__DisplayClass4_0 A_1)
		{
			if (!A_1.added_systems.Add(system))
			{
				return;
			}
			if (WorldBootstrapper.DefaultSystems.Contains(system))
			{
				return;
			}
			FilterModesAttribute customAttribute = system.GetCustomAttribute<FilterModesAttribute>();
			UpdateInGroupAttribute customAttribute2 = system.GetCustomAttribute<UpdateInGroupAttribute>();
			Type type = ((customAttribute2 != null) ? customAttribute2.GroupType : typeof(SimulationSystemGroup));
			WorldBootstrapper.SystemList.Add(new WorldBootstrapper.SystemSpec
			{
				System = system,
				Parent = type,
				ModeFilter = ((customAttribute != null) ? customAttribute.AllowedModes : GameSetupMode.Server)
			});
			WorldBootstrapper.<BuildSystemList>g__add_system|4_0(type, ref A_1);
		}

		// Token: 0x04000D48 RID: 3400
		public World CreatedWorld;

		// Token: 0x04000D49 RID: 3401
		private static Type[] DefaultSystems = new Type[]
		{
			typeof(SimulationSystemGroup),
			typeof(InitializationSystemGroup),
			typeof(PresentationSystemGroup)
		};

		// Token: 0x04000D4A RID: 3402
		private static List<WorldBootstrapper.SystemSpec> SystemList;

		// Token: 0x0200052D RID: 1325
		private struct SystemSpec
		{
			// Token: 0x04000D4B RID: 3403
			public Type System;

			// Token: 0x04000D4C RID: 3404
			public Type Parent;

			// Token: 0x04000D4D RID: 3405
			public GameSetupMode ModeFilter;
		}
	}
}
