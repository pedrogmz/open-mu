// <copyright file="ChargeSlashSkillPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlayerActions.Skills;

using System.Runtime.InteropServices;
using MUnique.OpenMU.Pathfinding;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Handles the charge slash skill of the illusion knight class. The player rushes to the target and hits
/// everything within a fan in the direction of the rush, as in season 22.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.ChargeSlashSkillPlugIn_Name), Description = nameof(PlugInResources.ChargeSlashSkillPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("229527D9-32C7-498D-BFBB-F27860CA037E")]
public class ChargeSlashSkillPlugIn : TargetedSkillDefaultPlugin
{
    /// <summary>
    /// The most targets which are hit at once.
    /// </summary>
    private const int MaximumTargets = 8;

    /// <summary>
    /// The distance from the target within which all targets of the fan are.
    /// </summary>
    private const int SearchRange = 4;

    /// <summary>
    /// The size of one of the eight directions in which the fan can point.
    /// </summary>
    private const double RadiansPerDirection = Math.PI / 4;

    /// <inheritdoc />
    public override short Key => 288;

    /// <summary>
    /// Determines whether the point is within the fan.
    /// </summary>
    /// <param name="start">The position where the rush started.</param>
    /// <param name="target">The position of the target, where the rush ended.</param>
    /// <param name="point">The point to check.</param>
    /// <returns><c>true</c>, if the point is within the fan; otherwise, <c>false</c>.</returns>
    /// <remarks>
    /// The fan consists of a big circle in the front and two smaller ones behind it at its sides. It starts one tile before the target,
    /// because the player stands at the same place as the target after the rush. Season 22 compares distances without their
    /// fraction, so a radius of 2 there means less than 3 here.
    /// </remarks>
    internal static bool IsWithinFan(Point start, Point target, Point point)
    {
        var (directionX, directionY) = GetDirection(start, target);
        return IsWithinFan(new Point((byte)(target.X - directionX), (byte)(target.Y - directionY)), directionX, directionY, point);
    }

    /// <summary>
    /// Determines whether the point is within the fan which starts at the specified point.
    /// </summary>
    /// <param name="fanStart">The start of the fan.</param>
    /// <param name="directionX">The x part of the direction, from -1 to 1.</param>
    /// <param name="directionY">The y part of the direction, from -1 to 1.</param>
    /// <param name="point">The point to check.</param>
    /// <returns><c>true</c>, if the point is within the fan; otherwise, <c>false</c>.</returns>
    internal static bool IsWithinFan(Point fanStart, int directionX, int directionY, Point point)
    {
        const double smallRadius = 2;
        const double bigRadius = 3;

        // The position of the point, seen from the start of the fan.
        var x = point.X - fanStart.X;
        var y = point.Y - fanStart.Y;
        if (IsWithin(0, 0, smallRadius))
        {
            return true;
        }

        if (directionX == 0 && directionY == 0)
        {
            return false;
        }

        if (directionX != 0 && directionY != 0)
        {
            return IsWithin(directionX, directionY, bigRadius)
                || IsWithin(3 * directionX, directionY, smallRadius)
                || IsWithin(directionX, 3 * directionY, smallRadius);
        }

        return IsWithin(2 * directionX, 2 * directionY, bigRadius)
            || IsWithin((3 * directionX) + directionY, (3 * directionY) + directionX, smallRadius)
            || IsWithin((3 * directionX) - directionY, (3 * directionY) - directionX, smallRadius);

        bool IsWithin(int centerX, int centerY, double radius)
            => ((x - centerX) * (x - centerX)) + ((y - centerY) * (y - centerY)) < radius * radius;
    }

    /// <inheritdoc />
    protected override IEnumerable<IAttackable> DetermineTargets(Player player, IAttackable targetedTarget, Skill skill, Point startPosition)
    {
        var center = targetedTarget.Position;
        var candidates = targetedTarget.CurrentMap?.GetAttackablesInRange(center, SearchRange) ?? [];
        return AreaSkillTargetSelector.WhereAttackableByDefault(candidates, player, skill)
            .Where(target => target != targetedTarget && target.IsAlive && IsWithinFan(startPosition, center, target.Position))
            .OrderBy(targetedTarget.GetDistanceTo)
            .Prepend(targetedTarget)
            .Take(MaximumTargets)
            .ToList();
    }

    private static (int X, int Y) GetDirection(Point start, Point target)
    {
        if (start == target)
        {
            return (0, 0);
        }

        var direction = Math.Round(Math.Atan2(target.Y - start.Y, target.X - start.X) / RadiansPerDirection) * RadiansPerDirection;
        return ((int)Math.Round(Math.Cos(direction)), (int)Math.Round(Math.Sin(direction)));
    }
}
