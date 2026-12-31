// <copyright file="OxQuizStartConfiguration.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.MiniGames.OxQuiz;

using MUnique.OpenMU.DataModel.Composition;
using MUnique.OpenMU.GameLogic.PlugIns.PeriodicTasks;

/// <summary>
/// The configuration of the OX event.
/// </summary>
/// <remarks>
/// The duration of the registration, the level requirement and the number of players are part of the <see cref="MiniGameDefinition"/>.
/// </remarks>
public class OxQuizStartConfiguration : MiniGameStartConfiguration
{
    /// <summary>
    /// Gets the default configuration.
    /// </summary>
    public static OxQuizStartConfiguration Default => new()
    {
        PreStartMessageDelay = TimeSpan.Zero,
        EntranceOpenedMessage = "OX event: talk to the Arena Guard in Lorencia to take part. Closes in {0} minute(s).||es=Evento OX: habla con el Guardia de la Arena en Lorencia para participar. Cierra en {0} minuto(s).",
        EntranceClosedMessage = "The registration for the OX event is closed.||es=La inscripción del evento OX está cerrada.",
        TaskDuration = TimeSpan.FromMinutes(20),
        Timetable = [new TimeOnly(16, 30), new TimeOnly(20, 30)],

        // The players of all servers should meet in the same quiz.
        AllowedServerIds = [0],
        Rewards = [new OxQuizReward { CoinType = CashShopCoinType.GoblinPoints, Amount = 50 }],
        Questions = DefaultOxQuizQuestions.Create(),
    };

    /// <summary>
    /// Gets or sets the time which the players have to choose a field.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.OxQuizStartConfiguration_AnswerTime_Name), Description = nameof(PlugInResources.OxQuizStartConfiguration_AnswerTime_Description), Order = 200)]
    public TimeSpan AnswerTime { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>
    /// Gets or sets the time between the answer of a question and the next question.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.OxQuizStartConfiguration_ResultTime_Name), Description = nameof(PlugInResources.OxQuizStartConfiguration_ResultTime_Description), Order = 201)]
    public TimeSpan ResultTime { get; set; } = TimeSpan.FromSeconds(8);

    /// <summary>
    /// Gets or sets the maximum number of questions. All players who are left after the last one win.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.OxQuizStartConfiguration_MaximumQuestions_Name), Description = nameof(PlugInResources.OxQuizStartConfiguration_MaximumQuestions_Description), Order = 202)]
    [Range(1, 50)]
    public int MaximumQuestions { get; set; } = 10;

    /// <summary>
    /// Gets or sets the rewards. Every winner gets all of them.
    /// </summary>
    [MemberOfAggregate]
    [ScaffoldColumn(true)]
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.OxQuizStartConfiguration_Rewards_Name), Description = nameof(PlugInResources.OxQuizStartConfiguration_Rewards_Description), Order = 203)]
    public ICollection<OxQuizReward> Rewards { get; set; } = new List<OxQuizReward>();

    /// <summary>
    /// Gets or sets the questions.
    /// </summary>
    [MemberOfAggregate]
    [ScaffoldColumn(true)]
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.OxQuizStartConfiguration_Questions_Name), Description = nameof(PlugInResources.OxQuizStartConfiguration_Questions_Description), Order = 204)]
    public ICollection<OxQuizQuestion> Questions { get; set; } = new List<OxQuizQuestion>();
}
