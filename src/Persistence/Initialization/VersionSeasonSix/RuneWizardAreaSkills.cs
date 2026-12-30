// <copyright file="RuneWizardAreaSkills.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix;

using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.Persistence.Initialization.Skills;

/// <summary>
/// The area and the hits of the rune wizard skills which hit an area at once, as in season 22.
/// </summary>
internal static class RuneWizardAreaSkills
{
    /// <summary>
    /// The skills by their number: their area, how often they hit a target and how many targets they hit.
    /// </summary>
    /// <remarks>
    /// The diameter is 0 for a skill which hits around the caster, within its range.
    /// </remarks>
    private static readonly Dictionary<SkillNumber, (float Diameter, int HitsPerTarget, int Targets)> Areas = new()
    {
        { SkillNumber.LightningStorm, (8, 3, 8) },
        { SkillNumber.RunicSpear, (14, 2, 6) },
        { SkillNumber.RunicSpearStrengthener, (14, 2, 6) },
        { SkillNumber.RunePhrase, (0, 2, 6) },
    };

    /// <summary>
    /// The time between two hits of the same target.
    /// </summary>
    private static readonly TimeSpan DelayBetweenHits = TimeSpan.FromMilliseconds(150);

    /// <summary>
    /// Gets the numbers of the skills.
    /// </summary>
    public static IEnumerable<SkillNumber> SkillNumbers => Areas.Keys;

    /// <summary>
    /// Sets the area and the hits of the skill.
    /// </summary>
    /// <param name="skillNumber">The number of the skill.</param>
    /// <param name="settings">The settings of the skill.</param>
    public static void Apply(SkillNumber skillNumber, AreaSkillSettings settings)
    {
        var (diameter, hitsPerTarget, targets) = Areas[skillNumber];
        settings.UseFrustumFilter = false;
        settings.FrustumStartWidth = 0;
        settings.FrustumEndWidth = 0;
        settings.FrustumDistance = 0;
        settings.UseTargetAreaFilter = diameter > 0;
        settings.TargetAreaDiameter = diameter;
        settings.DelayBetweenHits = DelayBetweenHits;
        settings.MinimumNumberOfHitsPerTarget = hitsPerTarget;
        settings.MaximumNumberOfHitsPerTarget = hitsPerTarget;
        settings.MaximumNumberOfHitsPerAttack = hitsPerTarget * targets;
    }

    /// <summary>
    /// Determines whether the settings are the ones which the skill had before it hit as in season 22.
    /// </summary>
    /// <param name="settings">The settings.</param>
    /// <returns><c>true</c>, if nobody changed the settings.</returns>
    public static bool AreFormerSettings(AreaSkillSettings settings)
    {
        const float formerSpearDistance = 7;
        const float formerDiameter = 3;
        var isFormerArea = settings.UseFrustumFilter
            ? settings is { FrustumStartWidth: 1, FrustumEndWidth: 1, FrustumDistance: formerSpearDistance, UseTargetAreaFilter: false }
            : settings is { UseTargetAreaFilter: true, TargetAreaDiameter: formerDiameter };
        return isFormerArea
            && settings is { MinimumNumberOfHitsPerTarget: 1, MaximumNumberOfHitsPerTarget: 1, MaximumNumberOfHitsPerAttack: 0, EffectRange: 0, UseDeferredHits: false };
    }
}
