using System;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using Microsoft.CSharp.RuntimeBinder;
using Platforms;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020003B5 RID: 949
	public class SurrogateManager : GenericSystemBase
	{
		// Token: 0x06000AB9 RID: 2745 RVA: 0x0002F1A4 File Offset: 0x0002D3A4
		public override void AfterLoading(SaveSystemType system_type)
		{
			try
			{
				this.ReplaceSurrogates();
			}
			catch (Exception ex)
			{
				Debug.LogError(string.Format("Failed to replace some surrogates: {0}", ex));
			}
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x000034D0 File Offset: 0x000016D0
		protected override void OnUpdate()
		{
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x0002F1DC File Offset: 0x0002D3DC
		[UsedImplicitly]
		private void ReplaceSurrogate<TSur>() where TSur : struct, TypeHash.ISurrogate
		{
			EntityManager entityManager = base.EntityManager;
			foreach (Entity entity in entityManager.GetAllEntities(Allocator.Temp))
			{
				if (entityManager.HasComponent<TSur>(entity))
				{
					TSur tsur = (TypeManager.IsZeroSized(TypeManager.GetTypeIndex(typeof(TSur))) ? default(TSur) : entityManager.GetComponentData<TSur>(entity));
					TypeHash.IExtendedSurrogate extendedSurrogate = tsur as TypeHash.IExtendedSurrogate;
					if (extendedSurrogate != null)
					{
						extendedSurrogate.Convert(entityManager, entity);
					}
					else
					{
						IComponentData componentData = tsur.Convert();
						entityManager.RemoveComponent<TSur>(entity);
						if (SurrogateManager.<>o__2<TSur>.<>p__0 == null)
						{
							SurrogateManager.<>o__2<TSur>.<>p__0 = CallSite<<>A{00000002}<CallSite, EntityManager, Entity, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "AddComponentData", null, typeof(SurrogateManager), new CSharpArgumentInfo[]
							{
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsRef, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
							}));
						}
						SurrogateManager.<>o__2<TSur>.<>p__0.Target(SurrogateManager.<>o__2<TSur>.<>p__0, ref entityManager, entity, componentData);
					}
				}
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000ABC RID: 2748 RVA: 0x0002F314 File Offset: 0x0002D514
		private static MethodInfo CachedReplaceSurrogate
		{
			get
			{
				if (SurrogateManager._CachedReplaceSurrogate == null)
				{
					SurrogateManager._CachedReplaceSurrogate = typeof(SurrogateManager).GetMethod("ReplaceSurrogate", BindingFlags.Instance | BindingFlags.NonPublic);
				}
				return SurrogateManager._CachedReplaceSurrogate;
			}
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x0002F344 File Offset: 0x0002D544
		private void ReplaceSurrogates()
		{
			foreach (Type type in from p in AppDomain.CurrentDomain.GetAssemblies().SelectMany((Assembly s) => s.GetTypes())
				where typeof(TypeHash.ISurrogate).IsAssignableFrom(p) && !p.IsInterface && p.IsValueType && !p.IsAbstract
				select p)
			{
				try
				{
					if (type.GetType() == typeof(CSplittableItemSurrogate))
					{
						this.ReplaceSurrogate<CSplittableItemSurrogate>();
					}
					else if (PlatformSettings.AllowsDynamicVariables)
					{
						SurrogateManager.CachedReplaceSurrogate.MakeGenericMethod(new Type[] { type }).Invoke(this, new object[0]);
					}
				}
				catch (Exception ex)
				{
					Debug.LogError(string.Format("Failed to replace surrogates for type {0}: {1}", type.Name, ex));
				}
			}
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400098E RID: 2446
		private static MethodInfo _CachedReplaceSurrogate;
	}
}
