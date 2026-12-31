// <copyright file="TargetCurses.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.ItemRarities;

using System.Runtime.CompilerServices;
using System.Threading;

/// <summary>
/// The temporary disadvantages which a rarity of an attacker puts on its target, and which aren't known by the game client.
/// </summary>
internal sealed class TargetCurses
{
    private static readonly ConditionalWeakTable<object, TargetCurses> CursesByTarget = new();

    private readonly long[] _endsAt = new long[Enum.GetValues<Kind>().Length];

    /// <summary>
    /// The kinds of disadvantages.
    /// </summary>
    internal enum Kind
    {
        /// <summary>
        /// The target takes more damage.
        /// </summary>
        Marked,

        /// <summary>
        /// The target has less defense.
        /// </summary>
        Cracked,

        /// <summary>
        /// The target causes less damage.
        /// </summary>
        Cursed,

        /// <summary>
        /// The target attacks slower.
        /// </summary>
        Numbed,
    }

    /// <summary>
    /// Determines whether the target has a disadvantage.
    /// </summary>
    /// <param name="target">The target.</param>
    /// <param name="kind">The kind.</param>
    /// <returns><see langword="true"/> when it has.</returns>
    public static bool Has(object target, Kind kind)
        => CursesByTarget.TryGetValue(target, out var curses) && Environment.TickCount64 < Volatile.Read(ref curses._endsAt[(int)kind]);

    /// <summary>
    /// Puts a disadvantage on the target, if it doesn't have it already.
    /// </summary>
    /// <param name="target">The target.</param>
    /// <param name="kind">The kind.</param>
    /// <param name="duration">The duration.</param>
    /// <returns><see langword="true"/> when it was added.</returns>
    public static bool TryAdd(object target, Kind kind, TimeSpan duration)
    {
        if (Has(target, kind))
        {
            return false;
        }

        var curses = CursesByTarget.GetValue(target, _ => new TargetCurses());
        Volatile.Write(ref curses._endsAt[(int)kind], Environment.TickCount64 + (long)duration.TotalMilliseconds);
        return true;
    }

    /// <summary>
    /// Removes all disadvantages, e.g. because the target died.
    /// </summary>
    /// <param name="target">The target.</param>
    public static void Clear(object target) => CursesByTarget.Remove(target);
}
