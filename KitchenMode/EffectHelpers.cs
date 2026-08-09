using System;
using System.Runtime.CompilerServices;
using KitchenData;
using Microsoft.CSharp.RuntimeBinder;
using Platforms;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001CC RID: 460
	public static class EffectHelpers
	{
		// Token: 0x060004BD RID: 1213 RVA: 0x00014460 File Offset: 0x00012660
		public static void AddApplianceEffectComponents(EntityCommandBuffer ecb, Entity e, IEffectPropertySource prop)
		{
			if (prop.EffectRange == null || prop.EffectType == null)
			{
				return;
			}
			ecb.AddComponent<CAppliesEffect>(e, default(CAppliesEffect));
			if (prop.EffectCondition == null)
			{
				ecb.AddComponent<CEffectAlways>(e, default(CEffectAlways));
			}
			else if (PlatformSettings.AllowsDynamicVariables)
			{
				if (EffectHelpers.<>o__0.<>p__0 == null)
				{
					EffectHelpers.<>o__0.<>p__0 = CallSite<<>A{00000002}<CallSite, EntityCommandBuffer, Entity, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "AddComponent", null, typeof(EffectHelpers), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsRef, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
					}));
				}
				EffectHelpers.<>o__0.<>p__0.Target(EffectHelpers.<>o__0.<>p__0, ref ecb, e, prop.EffectCondition);
			}
			else
			{
				IEffectCondition effectCondition = prop.EffectCondition;
				if (effectCondition is CEffectAlways)
				{
					CEffectAlways ceffectAlways = (CEffectAlways)effectCondition;
					ecb.AddComponent<CEffectAlways>(e, ceffectAlways);
				}
				else if (effectCondition is CEffectWhileBeingUsed)
				{
					CEffectWhileBeingUsed ceffectWhileBeingUsed = (CEffectWhileBeingUsed)effectCondition;
					ecb.AddComponent<CEffectWhileBeingUsed>(e, ceffectWhileBeingUsed);
				}
				else if (effectCondition is CEffectAtNight)
				{
					CEffectAtNight ceffectAtNight = (CEffectAtNight)effectCondition;
					ecb.AddComponent<CEffectAtNight>(e, ceffectAtNight);
				}
				else
				{
					ecb.AddComponent(e, prop.EffectCondition);
				}
			}
			if (PlatformSettings.AllowsDynamicVariables)
			{
				if (EffectHelpers.<>o__0.<>p__1 == null)
				{
					EffectHelpers.<>o__0.<>p__1 = CallSite<<>A{00000002}<CallSite, EntityCommandBuffer, Entity, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "AddComponent", null, typeof(EffectHelpers), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsRef, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
					}));
				}
				EffectHelpers.<>o__0.<>p__1.Target(EffectHelpers.<>o__0.<>p__1, ref ecb, e, prop.EffectRange);
				if (EffectHelpers.<>o__0.<>p__2 == null)
				{
					EffectHelpers.<>o__0.<>p__2 = CallSite<<>A{00000002}<CallSite, EntityCommandBuffer, Entity, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "AddComponent", null, typeof(EffectHelpers), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsRef, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
					}));
				}
				EffectHelpers.<>o__0.<>p__2.Target(EffectHelpers.<>o__0.<>p__2, ref ecb, e, prop.EffectType);
				return;
			}
			IEffectRange effectRange = prop.EffectRange;
			if (effectRange is CEffectRangeGlobal)
			{
				CEffectRangeGlobal ceffectRangeGlobal = (CEffectRangeGlobal)effectRange;
				ecb.AddComponent<CEffectRangeGlobal>(e, ceffectRangeGlobal);
			}
			else if (effectRange is CEffectRangeSelf)
			{
				CEffectRangeSelf ceffectRangeSelf = (CEffectRangeSelf)effectRange;
				ecb.AddComponent<CEffectRangeSelf>(e, ceffectRangeSelf);
			}
			else if (effectRange is CEffectRangeRoom)
			{
				CEffectRangeRoom ceffectRangeRoom = (CEffectRangeRoom)effectRange;
				ecb.AddComponent<CEffectRangeRoom>(e, ceffectRangeRoom);
			}
			else if (effectRange is CEffectRangeTableSet)
			{
				CEffectRangeTableSet ceffectRangeTableSet = (CEffectRangeTableSet)effectRange;
				ecb.AddComponent<CEffectRangeTableSet>(e, ceffectRangeTableSet);
			}
			else if (effectRange is CEffectRangeTiles)
			{
				CEffectRangeTiles ceffectRangeTiles = (CEffectRangeTiles)effectRange;
				ecb.AddComponent<CEffectRangeTiles>(e, ceffectRangeTiles);
			}
			else if (effectRange is CEffectRangeDirectional)
			{
				CEffectRangeDirectional ceffectRangeDirectional = (CEffectRangeDirectional)effectRange;
				ecb.AddComponent<CEffectRangeDirectional>(e, ceffectRangeDirectional);
			}
			else
			{
				ecb.AddComponent(e, prop.EffectRange);
			}
			IEffectType effectType = prop.EffectType;
			if (effectType is CCabinetModifier)
			{
				CCabinetModifier ccabinetModifier = (CCabinetModifier)effectType;
				ecb.AddComponent<CCabinetModifier>(e, ccabinetModifier);
				return;
			}
			if (effectType is CApplianceSpeedModifier)
			{
				CApplianceSpeedModifier capplianceSpeedModifier = (CApplianceSpeedModifier)effectType;
				ecb.AddComponent<CApplianceSpeedModifier>(e, capplianceSpeedModifier);
				return;
			}
			if (effectType is CAppliesStatus)
			{
				CAppliesStatus cappliesStatus = (CAppliesStatus)effectType;
				ecb.AddComponent<CAppliesStatus>(e, cappliesStatus);
				return;
			}
			if (effectType is CTableModifier)
			{
				CTableModifier ctableModifier = (CTableModifier)effectType;
				ecb.AddComponent<CTableModifier>(e, ctableModifier);
				return;
			}
			if (effectType is CQueueModifier)
			{
				CQueueModifier cqueueModifier = (CQueueModifier)effectType;
				ecb.AddComponent<CQueueModifier>(e, cqueueModifier);
				return;
			}
			ecb.AddComponent(e, prop.EffectType);
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00014800 File Offset: 0x00012A00
		public static void AddAttachedEffectComponents(EntityCommandBuffer ecb, Entity e, Effect eff)
		{
			if (eff.Properties == null)
			{
				return;
			}
			foreach (IEffectProperty effectProperty in eff.Properties)
			{
				if (PlatformSettings.AllowsDynamicVariables)
				{
					if (EffectHelpers.<>o__1.<>p__0 == null)
					{
						EffectHelpers.<>o__1.<>p__0 = CallSite<<>A{00000002}<CallSite, EntityCommandBuffer, Entity, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "AddComponent", null, typeof(EffectHelpers), new CSharpArgumentInfo[]
						{
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsRef, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
						}));
					}
					EffectHelpers.<>o__1.<>p__0.Target(EffectHelpers.<>o__1.<>p__0, ref ecb, e, effectProperty);
				}
				else if (effectProperty is CDestroyEffectOvernight)
				{
					CDestroyEffectOvernight cdestroyEffectOvernight = (CDestroyEffectOvernight)effectProperty;
					ecb.AddComponent<CDestroyEffectOvernight>(e, cdestroyEffectOvernight);
				}
				else if (effectProperty is CDestroyAfterTableUsed)
				{
					CDestroyAfterTableUsed cdestroyAfterTableUsed = (CDestroyAfterTableUsed)effectProperty;
					ecb.AddComponent<CDestroyAfterTableUsed>(e, cdestroyAfterTableUsed);
				}
			}
		}
	}
}
