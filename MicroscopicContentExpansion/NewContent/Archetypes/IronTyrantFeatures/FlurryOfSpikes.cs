using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Classes;
using Kingmaker.Blueprints.Classes.Prerequisites;
using MicroscopicContentExpansion.NewComponents;
using TabletopTweaks.Core.Utilities;

namespace MicroscopicContentExpansion.NewContent.Archetypes.IronTyrantFeatures;

internal class FlurryOfSpikes
{
    private const string NAME = "Flurry of Spikes";

    private const string DESCRIPTION = "While wearing medium or heavy armor, you can make one additional attack with your unarmed strikes" +
        " at your highest attack bonus when making a full attack.";

    public static BlueprintFeature AddFlurryOfSpikes(BlueprintArchetype archetype, BlueprintCharacterClass antipaladinClass)
    {
        var result = Helpers.CreateBlueprint<BlueprintFeature>(MCEContext, "IronTyrantFlurryOfSpikes", bp =>
        {
            bp.SetName(MCEContext, NAME);
            bp.SetDescription(MCEContext, DESCRIPTION);
            bp.Groups = [FeatureGroup.Feat, FeatureGroup.CombatFeat];
            bp.AddComponent<FlurryOfSpikesExtraAttack>();
            bp.AddPrerequisite<PrerequisiteArchetypeLevel>(c =>
            {
                c.m_CharacterClass = antipaladinClass.ToReference<BlueprintCharacterClassReference>();
                c.m_Archetype = archetype.ToReference<BlueprintArchetypeReference>();
                c.Level = 6;
            });
        });
        FeatTools.AddAsFeat(result);
        return result;
    }
}