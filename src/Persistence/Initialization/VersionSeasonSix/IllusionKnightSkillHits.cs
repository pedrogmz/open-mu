// <copyright file="IllusionKnightSkillHits.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix;

using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.Persistence.Initialization.Skills;

/// <summary>
/// The areas and the hits of the illusion knight skills, as in season 22.
/// </summary>
internal static class IllusionKnightSkillHits
{
    /// <summary>
    /// The hits of Charge Slash per target. Its area is part of its plugin.
    /// </summary>
    public const byte ChargeSlashHits = 2;

    private const int AreaSkillHits = 3;

    private const int BladeStormTargets = 8;

    private const float WindGlaiveEndWidth = 2;

    private const float WindGlaiveDistance = 7;

    /// <summary>
    /// The time between two hits of the same target.
    /// </summary>
    private static readonly TimeSpan DelayBetweenHits = TimeSpan.FromMilliseconds(150);

    /// <summary>
    /// Gets Charge Slash and its master skills.
    /// </summary>
    public static IReadOnlyCollection<SkillNumber> ChargeSlashSkills { get; } =
        [SkillNumber.ChargeSlash, SkillNumber.ChargeSlashStrengthener, SkillNumber.ChargeSlashMastery];

    /// <summary>
    /// Gets the skills which hit an area.
    /// </summary>
    public static IReadOnlyCollection<SkillNumber> AreaSkills { get; } =
        [SkillNumber.WindGlaive, SkillNumber.WindGlaiveStrengthener, SkillNumber.WindGlaiveMastery, SkillNumber.BladeStorm];

    /// <summary>
    /// Sets the area and the hits of a skill of <see cref="AreaSkills"/>.
    /// </summary>
    /// <param name="skillNumber">The number of the skill.</param>
    /// <param name="settings">The settings of the skill.</param>
    /// <remarks>
    /// Blade Storm hits around the caster within its range. Wind Glaive hits everything within a triangle which starts at the caster.
    /// </remarks>
    public static void Apply(SkillNumber skillNumber, AreaSkillSettings settings)
    {
        var isBladeStorm = skillNumber == SkillNumber.BladeStorm;
        settings.UseFrustumFilter = !isBladeStorm;
        settings.FrustumStartWidth = 0;
        settings.FrustumEndWidth = isBladeStorm ? 0 : WindGlaiveEndWidth;
        settings.FrustumDistance = isBladeStorm ? 0 : WindGlaiveDistance;
        settings.UseTargetAreaFilter = false;
        settings.TargetAreaDiameter = 0;
        settings.DelayBetweenHits = DelayBetweenHits;
        settings.MinimumNumberOfHitsPerTarget = AreaSkillHits;
        settings.MaximumNumberOfHitsPerTarget = AreaSkillHits;
        settings.MaximumNumberOfHitsPerAttack = isBladeStorm ? AreaSkillHits * BladeStormTargets : 0;
    }

    /// <summary>
    /// Determines whether the settings are the ones which the skill had before it hit as in season 22.
    /// </summary>
    /// <param name="skillNumber">The number of the skill.</param>
    /// <param name="settings">The settings.</param>
    /// <returns><c>true</c>, if nobody changed the settings.</returns>
    public static bool AreFormerSettings(SkillNumber skillNumber, AreaSkillSettings settings)
    {
        var isFormerArea = skillNumber == SkillNumber.BladeStorm
            ? settings is { UseFrustumFilter: false, UseTargetAreaFilter: true, TargetAreaDiameter: 4 }
            : settings is { UseFrustumFilter: true, FrustumStartWidth: 1.5f, FrustumEndWidth: 2, FrustumDistance: 5, UseTargetAreaFilter: false };
        return isFormerArea
            && settings is { MinimumNumberOfHitsPerTarget: 1, MaximumNumberOfHitsPerTarget: 1, MaximumNumberOfHitsPerAttack: 0, EffectRange: 0, UseDeferredHits: false };
    }
}
