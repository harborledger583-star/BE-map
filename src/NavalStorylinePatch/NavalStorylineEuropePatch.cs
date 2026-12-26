// MIT License - BE Europe Open-Source Map (Cross-Version v1.4.8 / v1.5.7 + War Sails NavalDLC)
// Remaps NavalDLC War Sails Storyline hardcoded Calradia sea coordinates (new Vec2(x, y))
// onto NavMesh-verified open European sea coordinates (main ocean component, >=11.6u land clearance).
// Cross-version safe for both Bannerlord v1.4.8 (War Sails v1.2.8) and v1.5.7 (War Sails v1.3.7):
//   - Zero compile-time dependency on 0Harmony.dll, NavalDLC.dll, or version-sensitive NavigationHelper overloads.
//   - Resolves NavigationHelper validation & NavalDLC storyline targets dynamically via Reflection.
//   - Never crashes even without Harmony or if an optional NavalDLC internal method signature differs.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace BE.Europe.NavalStorylinePatch
{
    public static class EuropeNavalCoords
    {
        // All 17 coordinates verified via exact PIP on BE_Europe navmesh.bin:
        // 100% inside main connected European ocean, group 18/19, land clearance >= 11.6u.
        public static readonly Vec2 Act1DefeatCaptors    = new Vec2(235.62f,  700.53f); // Bay of Biscay, off Bordeaux (town_V8)
        public static readonly Vec2 Act3Q1EscortWp0      = new Vec2(442.25f, 1022.25f); // North Sea, south of Oslo (town_N1)
        public static readonly Vec2 Act3Q1EscortWp1      = new Vec2(213.88f,  831.03f); // Celtic Sea / W. English Channel
        public static readonly Vec2 Act3Q1EscortWp2      = new Vec2(227.47f,  720.47f); // Bay of Biscay, approaching Bordeaux (town_V8)
        public static readonly Vec2 Act3Q2GulfOfCharas   = new Vec2(585.44f,  525.62f); // Gulf of Tunis, off Tunis (town_A1)
        public static readonly Vec2 Act3Q4SkatriaIslands = new Vec2(338.94f,  886.31f); // North Sea / Dover, off London (town_V7)
        public static readonly Vec2 Act3Q5Angranfjord    = new Vec2(545.56f, 1096.56f); // Skagerrak, off Oslo (town_N1)

        public static readonly Dictionary<string, Vec2> TravelCommentaryLandmarks = new Dictionary<string, Vec2>
        {
            { "RansLaundryLocation",    new Vec2(362.50f, 1087.50f) }, // North Sea off Scotland
            { "FinisterreLocation",     new Vec2( 82.17f,  676.67f) }, // Cape Finisterre, NW Spain
            { "RookBirdLocation",       new Vec2(114.19f,  445.88f) }, // Strait of Gibraltar West
            { "TrandEstuaryLocation",   new Vec2(206.62f,  714.12f) }, // Bay of Biscay
            { "GulfOfCharasLocation",   new Vec2(585.44f,  525.62f) }, // Gulf of Tunis
            { "GarantorCastleLocation", new Vec2(563.08f,  613.83f) }, // Tyrrhenian Sea
            { "MarzoporLocation",       new Vec2(755.81f, 1140.06f) }, // Baltic Sea off Gotland
            { "GalendLocation",         new Vec2(242.88f,  837.38f) }, // English Channel
            { "AngrafjordLocation",     new Vec2(545.56f, 1096.56f) }, // Skagerrak off Oslo
            { "ByalicLocation",         new Vec2(801.12f, 1207.12f) }, // Central Baltic / Gulf of Bothnia
        };

        public static bool IsEuropeMapActive()
        {
            try
            {
                if (Campaign.Current == null) return false;
                return Settlement.Find("town_paris") != null && Settlement.Find("town_V8") != null;
            }
            catch
            {
                return false;
            }
        }

        // Reflection-isolated NavigationHelper lookup so v1.4.8 and v1.5.x overload differences can never JIT-fail.
        public static CampaignVec2 MakeSafeSeaPos(Vec2 xy)
        {
            CampaignVec2 pos = new CampaignVec2(xy, false);
            try
            {
                if (Campaign.Current == null) return pos;
                Type navHelperType = typeof(Campaign).Assembly.GetType("Helpers.NavigationHelper");
                if (navHelperType == null) return pos;

                Type navEnumType = typeof(MobileParty).GetNestedType("NavigationType", BindingFlags.Public | BindingFlags.NonPublic);
                if (navEnumType == null) return pos;
                object navalVal = Enum.Parse(navEnumType, "Naval");

                MethodInfo isValidMethod = navHelperType.GetMethod(
                    "IsPositionValidForNavigationType",
                    BindingFlags.Public | BindingFlags.Static,
                    null,
                    new[] { typeof(CampaignVec2), navEnumType },
                    null);

                bool isValid = true;
                if (isValidMethod != null)
                {
                    object res = isValidMethod.Invoke(null, new object[] { pos, navalVal });
                    if (res is bool b) isValid = b;
                }

                if (!isValid)
                {
                    foreach (MethodInfo m in navHelperType.GetMethods(BindingFlags.Public | BindingFlags.Static))
                    {
                        if (m.Name != "FindReachablePointAroundPosition") continue;
                        ParameterInfo[] ps = m.GetParameters();
                        if (ps.Length >= 3 && ps[0].ParameterType == typeof(CampaignVec2) && ps[1].ParameterType == navEnumType)
                        {
                            object[] args = new object[ps.Length];
                            args[0] = pos;
                            args[1] = navalVal;
                            args[2] = 30f;
                            if (ps.Length >= 4 && ps[3].ParameterType == typeof(float)) args[3] = 0f;
                            if (ps.Length >= 5 && ps[4].ParameterType == typeof(bool)) args[4] = false;
                            for (int i = 3; i < ps.Length; i++)
                            {
                                if (args[i] == null)
                                    args[i] = ps[i].HasDefaultValue ? ps[i].DefaultValue : (ps[i].ParameterType.IsValueType ? Activator.CreateInstance(ps[i].ParameterType) : null);
                            }
                            object altObj = m.Invoke(null, args);
                            if (altObj is CampaignVec2 alt && alt.IsValid())
                            {
                                return alt;
                            }
                            break;
                        }
                    }
                }
            }
            catch
            {
                // Fallback cleanly to the pre-verified open-sea coordinate.
            }
            return pos;
        }
    }

    public static class DynamicHarmonyPatcher
    {
        private static bool _patched;
        private const BindingFlags AnyMember = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

        public static int TryApply()
        {
            if (_patched) return 0;
            try
            {
                Assembly harmonyAsm = AppDomain.CurrentDomain.GetAssemblies()
                    .FirstOrDefault(a => string.Equals(a.GetName().Name, "0Harmony", StringComparison.OrdinalIgnoreCase));
                if (harmonyAsm == null)
                {
                    Debug.Print("[BE.Europe.NavalStorylinePatch] 0Harmony not loaded; running in Reflection-only fallback mode.");
                    return 0;
                }

                Assembly navalAsm = AppDomain.CurrentDomain.GetAssemblies()
                    .FirstOrDefault(a => string.Equals(a.GetName().Name, "NavalDLC", StringComparison.OrdinalIgnoreCase));
                if (navalAsm == null)
                {
                    Debug.Print("[BE.Europe.NavalStorylinePatch] NavalDLC not loaded; skipping storyline patches.");
                    return 0;
                }

                Type harmonyType = harmonyAsm.GetType("HarmonyLib.Harmony");
                Type harmonyMethodType = harmonyAsm.GetType("HarmonyLib.HarmonyMethod");
                if (harmonyType == null || harmonyMethodType == null) return 0;

                object harmony = Activator.CreateInstance(harmonyType, "be.europe.navalstorylinepatch");
                ConstructorInfo hmCtor = harmonyMethodType.GetConstructor(new[] { typeof(MethodInfo) });
                MethodInfo patchMethod = harmonyType.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                    .FirstOrDefault(m =>
                    {
                        if (m.Name != "Patch") return false;
                        ParameterInfo[] ps = m.GetParameters();
                        return ps.Length >= 3
                            && ps[0].ParameterType == typeof(MethodBase)
                            && ps[1].ParameterType == harmonyMethodType
                            && ps[2].ParameterType == harmonyMethodType;
                    });
                if (hmCtor == null || patchMethod == null) return 0;

                int paramCount = patchMethod.GetParameters().Length;
                int applied = 0;

                void ApplyOne(MethodBase target, string prefixName, string postfixName)
                {
                    if (target == null)
                    {
                        Debug.Print("[BE.Europe.NavalStorylinePatch] Target method not found for " + (prefixName ?? postfixName));
                        return;
                    }
                    object pre = prefixName != null ? hmCtor.Invoke(new object[] { typeof(DynamicHarmonyPatcher).GetMethod(prefixName, AnyMember) }) : null;
                    object post = postfixName != null ? hmCtor.Invoke(new object[] { typeof(DynamicHarmonyPatcher).GetMethod(postfixName, AnyMember) }) : null;
                    object[] args = new object[paramCount];
                    args[0] = target;
                    args[1] = pre;
                    args[2] = post;
                    patchMethod.Invoke(harmony, args);
                    applied++;
                }

                // 1. Act 1/2 DefeatTheCaptorsQuest: MobileParty.SetSailAtPosition(new CampaignVec2(new Vec2(188f, 600f), false))
                MethodInfo setSail = typeof(MobileParty).GetMethod("SetSailAtPosition", AnyMember, null, new[] { typeof(CampaignVec2) }, null);
                ApplyOne(setSail, nameof(SetSailAtPosition_Prefix), null);

                // 2. Act 3 Q1 SetSailAndEscortTheFortuneSeekersQuest.SetBanditSpawnPositions()
                Type escortType = navalAsm.GetType("NavalDLC.Storyline.Quests.SetSailAndEscortTheFortuneSeekersQuest");
                ApplyOne(escortType?.GetMethod("SetBanditSpawnPositions", AnyMember), null, nameof(SetBanditSpawnPositions_Postfix));

                // 3. Act 3 Q2 SailToTheGulfOfCharasQuest..ctor(string, Hero, CampaignVec2)
                Type gulfType = navalAsm.GetType("NavalDLC.Storyline.Quests.SailToTheGulfOfCharasQuest");
                ConstructorInfo gulfCtor = gulfType?.GetConstructor(AnyMember, null, new[] { typeof(string), typeof(Hero), typeof(CampaignVec2) }, null);
                ApplyOne(gulfCtor, nameof(GulfOfCharas_Ctor_Prefix), null);

                // 4. Act 3 Q4 GoToSkatriaIslandsQuest..ctor(string, Hero, CampaignVec2)
                Type skatriaType = navalAsm.GetType("NavalDLC.Storyline.Quests.GoToSkatriaIslandsQuest");
                ConstructorInfo skatriaCtor = skatriaType?.GetConstructor(AnyMember, null, new[] { typeof(string), typeof(Hero), typeof(CampaignVec2) }, null);
                ApplyOne(skatriaCtor, nameof(SkatriaIslands_Ctor_Prefix), null);

                // 5. Act 3 Q5 FreeTheSeaHoundsCaptivesQuest.get__seaHoundsSpawnPosition()
                Type seaHoundsType = navalAsm.GetType("NavalDLC.Storyline.Quests.FreeTheSeaHoundsCaptivesQuest");
                ApplyOne(seaHoundsType?.GetMethod("get__seaHoundsSpawnPosition", AnyMember), nameof(SeaHoundsSpawnPosition_Prefix), null);

                _patched = true;
                Debug.Print("[BE.Europe.NavalStorylinePatch] Applied " + applied + "/5 War Sails storyline patches cleanly.");
                return applied;
            }
            catch (Exception ex)
            {
                Debug.Print("[BE.Europe.NavalStorylinePatch] Harmony patch warning (non-fatal): " + ex.Message);
                return 0;
            }
        }

        public static void SetSailAtPosition_Prefix(ref CampaignVec2 position)
        {
            if (MathF.Abs(position.X - 188f) < 0.05f && MathF.Abs(position.Y - 600f) < 0.05f && EuropeNavalCoords.IsEuropeMapActive())
            {
                position = EuropeNavalCoords.MakeSafeSeaPos(EuropeNavalCoords.Act1DefeatCaptors);
            }
        }

        public static void SetBanditSpawnPositions_Postfix(object __instance)
        {
            if (__instance == null || !EuropeNavalCoords.IsEuropeMapActive()) return;
            FieldInfo fld = __instance.GetType().GetField("_banditSpawnPositions", AnyMember);
            if (fld != null)
            {
                fld.SetValue(__instance, new List<Vec2>
                {
                    EuropeNavalCoords.Act3Q1EscortWp0,
                    EuropeNavalCoords.Act3Q1EscortWp1,
                    EuropeNavalCoords.Act3Q1EscortWp2
                });
            }
        }

        public static void GulfOfCharas_Ctor_Prefix(ref CampaignVec2 corsairSpawnPosition)
        {
            if (EuropeNavalCoords.IsEuropeMapActive())
            {
                corsairSpawnPosition = EuropeNavalCoords.MakeSafeSeaPos(EuropeNavalCoords.Act3Q2GulfOfCharas);
            }
        }

        public static void SkatriaIslands_Ctor_Prefix(ref CampaignVec2 corsairSpawnPosition)
        {
            if (EuropeNavalCoords.IsEuropeMapActive())
            {
                corsairSpawnPosition = EuropeNavalCoords.MakeSafeSeaPos(EuropeNavalCoords.Act3Q4SkatriaIslands);
            }
        }

        public static bool SeaHoundsSpawnPosition_Prefix(ref CampaignVec2 __result)
        {
            if (!EuropeNavalCoords.IsEuropeMapActive()) return true;
            __result = EuropeNavalCoords.MakeSafeSeaPos(EuropeNavalCoords.Act3Q5Angranfjord);
            return false;
        }
    }

    public class EuropeNavalStorylineBehavior : CampaignBehaviorBase
    {
        private const BindingFlags AnyMember = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        public override void RegisterEvents()
        {
            CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);
            CampaignEvents.OnQuestStartedEvent.AddNonSerializedListener(this, OnQuestStarted);
        }

        public override void SyncData(IDataStore dataStore)
        {
        }

        private void OnSessionLaunched(CampaignGameStarter starter)
        {
            if (!EuropeNavalCoords.IsEuropeMapActive()) return;
            RemapTravelCommentaryLandmarks();
            if (Campaign.Current?.QuestManager?.Quests != null)
            {
                foreach (QuestBase q in Campaign.Current.QuestManager.Quests)
                {
                    FixQuestFieldsIfNeeded(q);
                }
            }
        }

        private void OnQuestStarted(QuestBase quest)
        {
            if (!EuropeNavalCoords.IsEuropeMapActive()) return;
            FixQuestFieldsIfNeeded(quest);
        }

        private static void RemapTravelCommentaryLandmarks()
        {
            try
            {
                Assembly navalAsm = AppDomain.CurrentDomain.GetAssemblies()
                    .FirstOrDefault(a => string.Equals(a.GetName().Name, "NavalDLC", StringComparison.OrdinalIgnoreCase));
                Type behType = navalAsm?.GetType("NavalDLC.Storyline.CampaignBehaviors.NavalStorylineTravelCommentaryCampaignBehavior");
                if (behType == null || Campaign.Current == null) return;

                MethodInfo getBeh = typeof(Campaign).GetMethod("GetCampaignBehavior", BindingFlags.Public | BindingFlags.Instance);
                if (getBeh == null) return;
                object beh = getBeh.MakeGenericMethod(behType).Invoke(Campaign.Current, null);
                if (beh == null) return;

                int updated = 0;
                foreach (KeyValuePair<string, Vec2> kv in EuropeNavalCoords.TravelCommentaryLandmarks)
                {
                    FieldInfo fld = behType.GetField(kv.Key, AnyMember);
                    if (fld != null && fld.FieldType == typeof(CampaignVec2))
                    {
                        fld.SetValue(beh, EuropeNavalCoords.MakeSafeSeaPos(kv.Value));
                        updated++;
                    }
                }
                Debug.Print("[BE.Europe.NavalStorylinePatch] Remapped " + updated + "/10 War Sails travel commentary sea landmarks.");
            }
            catch (Exception ex)
            {
                Debug.Print("[BE.Europe.NavalStorylinePatch] Travel commentary remap warning (non-fatal): " + ex.Message);
            }
        }

        private static void FixQuestFieldsIfNeeded(QuestBase quest)
        {
            if (quest == null) return;
            try
            {
                string fullName = quest.GetType().FullName;
                if (fullName == "NavalDLC.Storyline.Quests.SetSailAndEscortTheFortuneSeekersQuest")
                {
                    DynamicHarmonyPatcher.SetBanditSpawnPositions_Postfix(quest);
                }
                else if (fullName == "NavalDLC.Storyline.Quests.SailToTheGulfOfCharasQuest")
                {
                    FieldInfo fld = quest.GetType().GetField("_corsairSpawnPosition", AnyMember);
                    if (fld != null)
                    {
                        CampaignVec2 cur = (CampaignVec2)fld.GetValue(quest);
                        if (cur.X < 250f && cur.Y < 450f)
                        {
                            fld.SetValue(quest, EuropeNavalCoords.MakeSafeSeaPos(EuropeNavalCoords.Act3Q2GulfOfCharas));
                        }
                    }
                }
                else if (fullName == "NavalDLC.Storyline.Quests.GoToSkatriaIslandsQuest")
                {
                    FieldInfo fld = quest.GetType().GetField("_corsairSpawnPosition", AnyMember);
                    if (fld != null)
                    {
                        CampaignVec2 cur = (CampaignVec2)fld.GetValue(quest);
                        if (cur.Y < 400f)
                        {
                            fld.SetValue(quest, EuropeNavalCoords.MakeSafeSeaPos(EuropeNavalCoords.Act3Q4SkatriaIslands));
                        }
                    }
                }
            }
            catch
            {
                // Non-fatal fallback
            }
        }
    }

    public class SubModule : MBSubModuleBase
    {
        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();
            DynamicHarmonyPatcher.TryApply();
        }

        protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
        {
            base.OnGameStart(game, gameStarterObject);
            DynamicHarmonyPatcher.TryApply();
            if (game.GameType is Campaign && gameStarterObject is CampaignGameStarter campaignStarter)
            {
                campaignStarter.AddBehavior(new EuropeNavalStorylineBehavior());
            }
        }
    }
}
