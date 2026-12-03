using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Classes;
using Kingmaker.Blueprints.Classes.Selection;
using Kingmaker.Designers.Mechanics.Buffs;
using Kingmaker.Designers.Mechanics.Facts;
using Kingmaker.UnitLogic.FactLogic;
using MicroscopicContentExpansion.NewComponents;
using MicroscopicContentExpansion.NewContent.Archetypes.IronTyrantFeatures;
using TabletopTweaks.Core.Utilities;

namespace MicroscopicContentExpansion.NewContent.Archetypes;

internal class IronTyrant
{
    private const string NAME = "Iron Tyrant";
    private const string DESCRIPTION = "Covered from head to toe in blackened armor decorated with grotesque shapes and bristling with spikes, iron tyrants make an unmistakable impression on the battlefield. These antipaladins’ armor is an outward symbol of their inner power, and they are rarely seen without it. Iron tyrants seek the strength to rule over domains as unfettered despots, and depend on their armor as protection against those they have not yet cowed.";

    public static void AddIronTyrant()
    {
        var antipaladinClass = BlueprintTools.GetModBlueprint<BlueprintCharacterClass>(MCEContext, "AntipaladinClass");
        var touchOfCorruptionFeature = BlueprintTools.GetModBlueprint<BlueprintFeature>(MCEContext, "AntipaladinTouchOfCorruptionFeature");
        var crueltySelection = BlueprintTools.GetModBlueprint<BlueprintFeature>(MCEContext, "AntipaladinCrueltySelection");
        var channelNegativeEnergy = BlueprintTools.GetModBlueprint<BlueprintFeature>(MCEContext, "AntipaladinChannelNegativeEnergyFeature");
        var fiendishBoon = BlueprintTools.GetModBlueprint<BlueprintFeature>(MCEContext, "AntipaladinFiendishBoonSelection");

        var armorShieldCombatFeatSelection = AddArmorShieldCombatFeatSelection();
        var ironFist = AddIronFist(antipaladinClass);
        var ironTyrantFiendishBond = IronTyrantArmorBond.AddFiendishBond();
        var unstoppable = AddUnstoppable();

        var ironTyrant = Helpers.CreateBlueprint<BlueprintArchetype>(MCEContext, "IronTyrantArchetype", bp =>
        {
            bp.LocalizedName = Helpers.CreateString(MCEContext, $"{bp.name}.Name", NAME);
            bp.LocalizedDescription = Helpers.CreateString(MCEContext, $"{bp.name}.Description", DESCRIPTION);
            bp.LocalizedDescriptionShort = Helpers.CreateString(MCEContext, $"{bp.name}.Description", DESCRIPTION);
            bp.RemoveFeatures = [
                Helpers.CreateLevelEntry(2, touchOfCorruptionFeature),
                Helpers.CreateLevelEntry(3, crueltySelection),
                Helpers.CreateLevelEntry(4, channelNegativeEnergy),
                Helpers.CreateLevelEntry(5, fiendishBoon),
                Helpers.CreateLevelEntry(6, crueltySelection),
                Helpers.CreateLevelEntry(9, crueltySelection),
                Helpers.CreateLevelEntry(12, crueltySelection),
                Helpers.CreateLevelEntry(15, crueltySelection),
                Helpers.CreateLevelEntry(18, crueltySelection)

            ];
            bp.AddFeatures = [
                Helpers.CreateLevelEntry(2, ironFist),
                Helpers.CreateLevelEntry(3, armorShieldCombatFeatSelection),
                Helpers.CreateLevelEntry(4, unstoppable),
                Helpers.CreateLevelEntry(5, ironTyrantFiendishBond),
                Helpers.CreateLevelEntry(6, armorShieldCombatFeatSelection),
                Helpers.CreateLevelEntry(9, armorShieldCombatFeatSelection),
                Helpers.CreateLevelEntry(12, armorShieldCombatFeatSelection),
                Helpers.CreateLevelEntry(15, armorShieldCombatFeatSelection),
                Helpers.CreateLevelEntry(18, armorShieldCombatFeatSelection)
            ];
        });

        var Archetypes = antipaladinClass.m_Archetypes.AppendToArray(ironTyrant.ToReference<BlueprintArchetypeReference>());
        antipaladinClass.m_Archetypes = Archetypes;

        var flurryOfSpikes = FlurryOfSpikes.AddFlurryOfSpikes(ironTyrant, antipaladinClass);
        armorShieldCombatFeatSelection.AddFeatures(flurryOfSpikes);
    }

    private static BlueprintFeature AddUnstoppable()
    {
        var difficultTerrainImmunity = Helpers.CreateBlueprint<BlueprintFeature>(MCEContext, "DifficultTerrainImmunityFeature", bp =>
        {
            bp.SetName(MCEContext, "Difficult terrain immunity");
            bp.HideInUI = true;
            bp.HideInCharacterSheetAndLevelUp = true;
            bp.IsClassFeature = true;
            bp.AddComponent<AddConditionImmunity>(c =>
            {
                c.Condition = Kingmaker.UnitLogic.UnitCondition.DifficultTerrain;
            });
        });

        return Helpers.CreateBlueprint<BlueprintFeature>(MCEContext, "IronTyrantUnstoppable", bp =>
        {
            bp.SetName(MCEContext, "Unstoppable");
            bp.SetDescription(MCEContext, "At 4th level, when wearing armor, an iron tyrant is immune to effects of difficult terrain.");
            bp.IsClassFeature = true;
            bp.AddComponent<HasArmorFeatureUnlock>(c =>
            {
                c.m_NewFact = difficultTerrainImmunity.ToReference<BlueprintUnitFactReference>();
            });
        });
    }
    private static BlueprintFeatureSelection AddArmorShieldCombatFeatSelection()
    {
        var BonusFeatSelection = Helpers.CreateBlueprint<BlueprintFeatureSelection>(MCEContext, "IronTyrantBonusFeatSelection", bp =>
        {
            bp.SetName(MCEContext, "Bonus Feat");
            bp.SetDescription(MCEContext, "At 3rd level and every 3 antipaladin levels thereafter, an iron tyrant gains a bonus feat" +
                " in addition to those gained from normal advancement. This feat must be a combat feat that relates to the iron" +
                " tyrant’s armor or shield, such as Shield Focus, or one of the Armor Mastery feats.");
            bp.m_AllFeatures = [];
            bp.m_Features = [];
            bp.IsClassFeature = true;
            bp.Groups = [FeatureGroup.Feat, FeatureGroup.CombatFeat];
            bp.AddComponent<FeatureTagsComponent>(c =>
            {
                c.FeatureTags = FeatureTag.Defense;
            });
        });

        var PossibleFeats = new BlueprintFeatureReference[] {
            GetBPRef<BlueprintFeatureReference>("6105f450bb2acbd458d277e71e19d835"), //TowerShieldProficiency
            GetBPRef<BlueprintFeatureReference>("453f5181a5ed3a445abfa3bcd3f4ac0c"), //ArcaneArmorMaster
            GetBPRef<BlueprintFeatureReference>("1a0298abacb6e0f45b7e28553e99e76c"), //ArcaneArmorTraining
            GetBPRef<BlueprintFeatureReference>("76d4885a395976547a13c5d6bf95b482"), //ArmorFocusSelection
            GetBPRef<BlueprintFeatureReference>("0b442a7b4aa598d4e912a4ecee0500ff"), //BashingFinish
            GetBPRef<BlueprintFeatureReference>("121811173a614534e8720d7550aae253"), //ShieldBash
            GetBPRef<BlueprintFeatureReference>("ac57069b6bf8c904086171683992a92a"), //ShieldFocus
            GetBPRef<BlueprintFeatureReference>("afd05ca5363036c44817c071189b67e1"), //ShieldFocusGreater
            GetBPRef<BlueprintFeatureReference>("dbec636d84482944f87435bd31522fcc"), //ShieldMaster
            GetBPRef<BlueprintFeatureReference>("0b707584fc2ea724aa72c396c2230dc7"), //ShieldedCaster
            GetBPRef<BlueprintFeatureReference>("8976de442862f82488a4b138a0a89907")  //ShieldWall                
        };
        BonusFeatSelection.AddFeatures(PossibleFeats);
        //Adding feats from TTT-Base if they exists
        if (IsTTTBasePresent)
        {
            var ShieldMasterySelection = GetBPRef<BlueprintFeatureReference>("ef38e0fe-68f1-4c88-a9de-acc421455d14");
            if (!ShieldMasterySelection.IsEmpty())
            {
                BonusFeatSelection.AddFeatures(ShieldMasterySelection);
            }
            var ArmorMasterySelection = GetBPRef<BlueprintFeatureReference>("4432c1ac-66c7-4a86-9ffb-6fa21d69232f");
            if (!ArmorMasterySelection.IsEmpty())
            {
                BonusFeatSelection.AddFeatures(ArmorMasterySelection);
            }
        }
        return BonusFeatSelection;
    }

    private static BlueprintFeature AddIronFist(BlueprintCharacterClass antipaladinClass)
    {
        var IronFist = Helpers.CreateBlueprint<BlueprintFeature>(MCEContext, "IronTyrantIronFist", bp =>
        {
            bp.SetName(MCEContext, "Iron Fist");
            bp.SetDescription(MCEContext, "At 2nd level, an iron tyrant gains Improved Unarmed Strike as a bonus feat." +
                " His unarmed strikes deal damage as a warpriest's sacred weapon, improving with his antipaladin level:" +
                " 1d6 at 2nd level, 1d8 at 5th, 1d10 at 10th, 2d6 at 15th, and 2d8 at 20th. If his unarmed strikes already" +
                " deal more damage from another source, that damage is used instead.");
            bp.IsClassFeature = true;
            bp.AddComponent<AddFacts>(c =>
            {
                var IUS = GetBPRef<BlueprintUnitFactReference>("7812ad3672a4b9a4fb894ea402095167");
                c.m_Facts = [IUS];
            });
            bp.AddComponent<IronTyrantUnarmedDamageProgression>(c =>
            {
                c.m_Class = antipaladinClass.ToReference<BlueprintCharacterClassReference>();
            });
        });

        return IronFist;
    }
}