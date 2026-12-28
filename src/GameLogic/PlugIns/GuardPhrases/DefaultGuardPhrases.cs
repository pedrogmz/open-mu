// <copyright file="DefaultGuardPhrases.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlugIns.GuardPhrases;

using MUnique.OpenMU.Interfaces;

/// <summary>
/// The phrases which are configured by default.
/// </summary>
/// <remarks>
/// They are only the initial data of the <see cref="GuardPhrasesConfiguration"/>, which can be edited in the admin panel.
/// The guards stand in different towns, so the phrases don't mention where the guard is.
/// </remarks>
internal static class DefaultGuardPhrases
{
    /// <summary>
    /// Gets the phrases in the format of the <see cref="LocalizedString"/>, in English and Spanish.
    /// </summary>
    public static IReadOnlyList<LocalizedString> All { get; } =
    [
        "Halt! Oh, it's you. Go ahead.||es=¡Alto! Ah, eres tú. Adelante.",
        "The town is safe. Out there, you're on your own.||es=El pueblo es seguro. Allá afuera dependes de ti.",
        "Murderers are not welcome here.||es=Los asesinos no son bienvenidos aquí.",
        "Behave yourself. I'm watching you.||es=Pórtate bien. Te estoy vigilando.",
        "Is your weapon repaired? Check it before you leave.||es=¿Tienes el arma reparada? Revísala antes de salir.",
        "Never go hunting without potions.||es=Nunca salgas de cacería sin pociones.",
        "The night has been far too quiet...||es=La noche ha estado demasiado tranquila...",
        "I've been standing here for hours. My feet are killing me.||es=Llevo horas aquí parado. Los pies me están matando.",
        "They say Kundun never sleeps. Neither do I.||es=Dicen que Kundun nunca duerme. Yo tampoco.",
        "If you see golden monsters, call your friends first.||es=Si ves monstruos dorados, primero llama a tus amigos.",
        "Keep your jewels in the vault, not in your pocket.||es=Guarda tus joyas en el baúl, no en el bolsillo.",
        "The Chaos Goblin smiles most when your mix fails.||es=El Goblin del Caos sonríe más cuando tu mezcla falla.",
        "A party of friends is worth more than a good sword.||es=Un grupo de amigos vale más que una buena espada.",
        "I was an adventurer once. Then I saw the repair bills.||es=Yo fui aventurero. Luego vi lo que cuesta reparar.",
        "Wings? In my day we walked everywhere.||es=¿Alas? En mis tiempos íbamos a todos lados a pie.",
        "Greet the merchants for me. They still owe me a potion.||es=Saluda a los mercaderes. Aún me deben una poción.",
        "Don't touch the spear. It's sharper than it looks.||es=No toques la lanza. Tiene más filo del que parece.",
        "No, I can't leave my post to help you with a quest.||es=No, no puedo dejar mi puesto para ayudarte en una misión.",
        "Another hero... We had three of those this morning.||es=Otro héroe... Esta mañana ya pasaron tres.",
        "Come back alive. I hate filling out reports.||es=Vuelve con vida. Odio llenar informes.",
        "Did you hear that? ...It was my stomach.||es=¿Oíste eso? ...Era mi estómago.",
        "Know when to run. The brave ones rarely grow old.||es=Aprende cuándo huir. Los valientes rara vez envejecen.",
        "My shift ends when the war ends. So, never.||es=Mi turno acaba cuando acabe la guerra. O sea, nunca.",
        "May the light guide your way, traveler.||es=Que la luz guíe tu camino, viajero.",
    ];
}
