// <copyright file="DefaultOxQuizQuestions.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.MiniGames.OxQuiz;

using MUnique.OpenMU.Interfaces;

/// <summary>
/// The questions which are configured by default.
/// </summary>
/// <remarks>
/// They are only the initial data of the <see cref="OxQuizStartConfiguration"/>, which can be edited in the admin panel.
/// </remarks>
internal static class DefaultOxQuizQuestions
{
    /// <summary>
    /// Creates the questions in the format of the <see cref="LocalizedString"/>, in English and Spanish.
    /// </summary>
    /// <returns>The questions.</returns>
    public static ICollection<OxQuizQuestion> Create() => new List<OxQuizQuestion>
    {
        Create("The Fairy Elf starts in Noria.||es=La Fairy Elf comienza en Noria.", true),
        Create("The Dark Knight starts in Devias.||es=El Dark Knight comienza en Devias.", false),
        Create("The Summoner starts in Elvenland.||es=La Summoner comienza en Elvenland.", true),
        Create("The Dark Wizard starts in Noria.||es=El Dark Wizard comienza en Noria.", false),
        Create("The Soul Master is the evolution of the Dark Wizard.||es=El Soul Master es la evolución del Dark Wizard.", true),
        Create("The Blade Knight is the evolution of the Magic Gladiator.||es=El Blade Knight es la evolución del Magic Gladiator.", false),
        Create("The Dark Knight evolves into the Dark Lord.||es=El Dark Knight evoluciona a Dark Lord.", false),
        Create("The Magic Gladiator evolves into the Duel Master.||es=El Magic Gladiator evoluciona a Duel Master.", true),
        Create("The Dark Lord evolves into the Blade Master.||es=El Dark Lord evoluciona a Blade Master.", false),
        Create("The Rage Fighter evolves into the Fist Master.||es=El Rage Fighter evoluciona a Fist Master.", true),
        Create("The Bloody Summoner is the evolution of the Fairy Elf.||es=La Bloody Summoner es la evolución de la Fairy Elf.", false),
        Create("The Blade Knight evolves into the Blade Master.||es=El Blade Knight evoluciona a Blade Master.", true),
        Create("The Dark Lord has a stat which no other class has: Command.||es=El Dark Lord tiene un atributo que las demás clases no tienen: Command.", true),
        Create("The Magic Gladiator can learn spells of the Dark Wizard.||es=El Magic Gladiator puede aprender hechizos del Dark Wizard.", true),
        Create("The Rage Fighter fights with a staff.||es=El Rage Fighter pelea con un bastón.", false),
        Create("The Dark Wizard starts with more strength than the Dark Knight.||es=El Dark Wizard empieza con más fuerza que el Dark Knight.", false),
        Create("Twisting Slash is a skill of the Dark Knight.||es=Twisting Slash es una habilidad del Dark Knight.", true),
        Create("The Fairy Elf can learn Heal.||es=La Fairy Elf puede aprender Heal.", true),
        Create("The Dark Knight can learn Evil Spirit.||es=El Dark Knight puede aprender Evil Spirit.", false),
        Create("Triple Shot is a skill of the Dark Lord.||es=Triple Shot es una habilidad del Dark Lord.", false),
        Create("Fire Scream is a skill of the Dark Knight.||es=Fire Scream es una habilidad del Dark Knight.", false),
        Create("Swell Life is a skill of the Dark Knight.||es=Swell Life es una habilidad del Dark Knight.", true),
        Create("Drain Life is a skill of the Fairy Elf.||es=Drain Life es una habilidad de la Fairy Elf.", false),
        Create("The Summoner can learn Chain Lightning.||es=La Summoner puede aprender Chain Lightning.", true),
        Create("Dragon Roar is a skill of the Rage Fighter.||es=Dragon Roar es una habilidad del Rage Fighter.", true),
        Create("Earthshake is a skill of the Magic Gladiator.||es=Earthshake es una habilidad del Magic Gladiator.", false),
        Create("Ice Arrow is a skill of the Dark Wizard.||es=Ice Arrow es una habilidad del Dark Wizard.", false),
        Create("Penetration is a skill of the Fairy Elf.||es=Penetration es una habilidad de la Fairy Elf.", true),
        Create("Atlans is a map under water.||es=Atlans es un mapa bajo el agua.", true),
        Create("Tarkan is a map of snow.||es=Tarkan es un mapa de nieve.", false),
        Create("Devias is a map of snow.||es=Devias es un mapa de nieve.", true),
        Create("Icarus is underground.||es=Icarus está bajo tierra.", false),
        Create("There are 7 Kalima maps.||es=Hay 7 mapas de Kalima.", true),
        Create("Lost Tower is a map under water.||es=Lost Tower es un mapa bajo el agua.", false),
        Create("The Castle Siege takes place in the Valley of Loren.||es=La Castle Siege se juega en el Valley of Loren.", true),
        Create("There are 10 Blood Castle maps.||es=Hay 10 mapas de Blood Castle.", false),
        Create("The Chaos Machine is in Noria.||es=La Chaos Machine está en Noria.", true),
        Create("The Chaos Goblin is in Devias.||es=El Chaos Goblin está en Devias.", false),
        Create("Hanzo The Blacksmith is in Lorencia.||es=Hanzo The Blacksmith está en Lorencia.", true),
        Create("Pasi The Mage is in Noria.||es=Pasi The Mage está en Noria.", false),
        Create("Lumen the Barmaid works in Lorencia.||es=Lumen the Barmaid trabaja en Lorencia.", true),
        Create("The Guild Master, where a guild is created, is in Devias.||es=El Guild Master, donde se crea un guild, está en Devias.", true),
        Create("Baz The Vault Keeper keeps your items in the vault.||es=Baz The Vault Keeper guarda tus objetos en el baúl.", true),
        Create("Charon, the NPC of the Devil Square, is in Lorencia.||es=Charon, el NPC de Devil Square, está en Lorencia.", false),
        Create("Elf Lala is in Lorencia.||es=Elf Lala está en Lorencia.", false),
        Create("Izabel The Wizard is in Noria.||es=Izabel The Wizard está en Noria.", false),
        Create("The Pet Trainer is in Noria.||es=La Pet Trainer está en Noria.", false),
        Create("Balrog lives in the Lost Tower.||es=Balrog vive en Lost Tower.", true),
        Create("The Hydra lives in Tarkan.||es=La Hydra vive en Tarkan.", false),
        Create("The Ice Queen lives in Devias.||es=La Ice Queen vive en Devias.", true),
        Create("Gorgon lives in the Dungeon.||es=Gorgon vive en el Dungeon.", true),
        Create("Zaikan lives in Icarus.||es=Zaikan vive en Icarus.", false),
        Create("The Dark Phoenix lives in Tarkan.||es=Dark Phoenix vive en Tarkan.", false),
        Create("Spiders are stronger than Bull Fighters.||es=Las Spider son más fuertes que los Bull Fighter.", false),
        Create("Yetis live in Noria.||es=Los Yeti viven en Noria.", false),
        Create("Goblins live in Noria.||es=Los Goblin viven en Noria.", true),
        Create("Budge Dragons live in Devias.||es=Los Budge Dragon viven en Devias.", false),
        Create("Great Drakans live in Atlans.||es=Los Great Drakan viven en Atlans.", false),
        Create("Stone Golems live in Lorencia.||es=Los Stone Golem viven en Lorencia.", false),
        Create("Lizard Kings live in Atlans.||es=Los Lizard King viven en Atlans.", true),
        Create("Death Beam Knights live in Tarkan.||es=Los Death Beam Knight viven en Tarkan.", true),
        Create("Cyclopes live in the Lost Tower.||es=Los Cyclops viven en Lost Tower.", false),
        Create("Selupan is the boss of LaCleon (Raklion).||es=Selupan es el jefe de LaCleon (Raklion).", true),
        Create("Kundun appears in Kalima 7.||es=Kundun aparece en Kalima 7.", true),
        Create("Balgass attacks the Crywolf Fortress.||es=Balgass ataca Crywolf Fortress.", true),
        Create("Nightmare appears in the Crywolf Fortress.||es=Nightmare aparece en Crywolf Fortress.", false),
        Create("Erohim is the boss of Aida.||es=Erohim es el jefe de Aida.", false),
        Create("Giants have a higher level than Skeleton Warriors.||es=Los Giant tienen más nivel que los Skeleton Warrior.", false),
        Create("The Hydra has a higher level than Balrog.||es=La Hydra tiene más nivel que Balrog.", true),
        Create("The Jewel of Bless always raises an item from +0 to +1.||es=La Jewel of Bless siempre sube un objeto de +0 a +1.", true),
        Create("The Jewel of Bless raises an item from +7 to +8.||es=La Jewel of Bless sube un objeto de +7 a +8.", false),
        Create("The Jewel of Soul can raise an item up to +9.||es=La Jewel of Soul puede subir un objeto hasta +9.", true),
        Create("The Jewel of Soul never fails.||es=La Jewel of Soul nunca falla.", false),
        Create("With Luck, the Jewel of Soul has a higher success rate.||es=Con Luck, la Jewel of Soul tiene más probabilidad de éxito.", true),
        Create("If the Jewel of Soul fails on a +8 item, the item falls to +0.||es=Si la Jewel of Soul falla en un objeto +8, el objeto baja a +0.", true),
        Create("If the Jewel of Life fails, the item is destroyed.||es=Si la Jewel of Life falla, el objeto se destruye.", false),
        Create("Raising an item from +9 to +10 takes a Jewel of Chaos.||es=Para subir un objeto de +9 a +10 hace falta una Jewel of Chaos.", true),
        Create("1 Bless and 1 Soul are enough to raise an item to +11.||es=Para subir un objeto a +11 bastan 1 Bless y 1 Soul.", false),
        Create("Items can be raised up to +15.||es=Los objetos se pueden subir hasta +15.", true),
        Create("The Wings of Elf belong to the Fairy Elf.||es=Las Wings of Elf son de la Fairy Elf.", true),
        Create("The Dark Knight can wear the Wings of Satan.||es=El Dark Knight puede llevar las Wings of Satan.", true),
        Create("The Wings of Dragon belong to the Soul Master.||es=Las Wings of Dragon son del Soul Master.", false),
        Create("The Dark Lord wears a cape instead of wings.||es=El Dark Lord lleva una capa en lugar de alas.", true),
        Create("Creating a Dinorant takes 3 Horns of Uniria.||es=Para crear un Dinorant hacen falta 3 Horn of Uniria.", false),
        Create("The Dark Lord can ride a Dark Horse.||es=El Dark Lord puede montar un Dark Horse.", true),
        Create("The Fairy Elf can use a Dark Raven.||es=La Fairy Elf puede usar un Dark Raven.", false),
        Create("The Loch's Feather is used to create second level wings.||es=La Loch's Feather se usa para crear alas de segundo nivel.", true),
        Create("The Dark Wizard can wear the Wings of Spirits.||es=El Dark Wizard puede llevar las Wings of Spirits.", false),
        Create("The Invisibility Cloak is a ticket for the Blood Castle.||es=La Invisibility Cloak sirve para entrar a Blood Castle.", true),
        Create("The Lost Map takes you to Kalima.||es=El Lost Map sirve para entrar a Kalima.", true),
        Create("The Devil's Invitation is the ticket of the Chaos Castle.||es=La Devil's Invitation sirve para entrar a Chaos Castle.", false),
        Create("You can enter the Chaos Castle with your party.||es=En Chaos Castle puedes entrar con tu grupo.", false),
        Create("A Chaos Castle room has space for at most 20 players.||es=En Chaos Castle caben como máximo 20 jugadores por sala.", false),
        Create("The Devil Square has room for 100 players per room.||es=En Devil Square caben 100 jugadores por sala.", false),
        Create("The Invisibility Cloak is made of a Scroll of Archangel and a Blood Bone.||es=La Invisibility Cloak se crea con Scroll of Archangel y Blood Bone.", true),
        Create("A party can have at most 5 members.||es=Un grupo puede tener como máximo 5 miembros.", true),
        Create("A party can have up to 10 members.||es=Un grupo puede tener hasta 10 miembros.", false),
        Create("You must be at least level 100 to create a guild.||es=Para crear un guild hay que ser al menos nivel 100.", true),
        Create("You can create a guild from level 10.||es=Se puede crear un guild desde el nivel 10.", false),
        Create("The maximum level before the Master Level is 400.||es=El nivel máximo antes del Master Level es 400.", true),
    };

    private static OxQuizQuestion Create(string text, bool isTrue) => new() { Text = text, IsTrue = isTrue };
}
