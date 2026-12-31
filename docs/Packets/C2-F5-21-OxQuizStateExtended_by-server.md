# C2 F5 21 - OxQuizStateExtended (by server)

## Is sent when

The state of the OX event changed, e.g. because of a new question, or the player entered the map of the running event.

## Causes the following actions on the client side

The client shows the question, its answer, the remaining time and the number of remaining players. The remaining time is counted down by the client.

## Structure

| Index | Length | Data Type | Value | Description |
|-------|--------|-----------|-------|-------------|
| 0 | 1 |   Byte   | 0xC2  | [Packet type](PacketTypes.md) |
| 1 | 2 |    Short   |      | Packet header - length of the packet |
| 3 | 1 |    Byte   | 0xF5  | Packet header - packet type identifier |
| 4 | 1 |    Byte   | 0x21  | Packet header - sub packet type identifier |
| 5 | 1 | OxQuizPhase |  | Phase; The current phase of the event. |
| 6 | 1 | Byte |  | Round; The number of the current question, starting at 1. It is 0 before the first question. |
| 7 | 1 | Byte |  | RoundCount; The maximum number of questions. |
| 8 | 1 | Boolean |  | IsContestant; If it is set, the player is still in the game. Otherwise, the player only watches. |
| 9 | 1 | Boolean |  | IsAnswerTrue; If it is set, the statement is true and O is the right field. It is only valid in the answer phase. |
| 10 | 2 | ShortLittleEndian |  | RemainingPlayers; The number of players which are still in the game. In the ended phase, it is the number of winners. |
| 12 | 2 | ShortLittleEndian |  | RemainingSeconds; The remaining seconds of the phase. |
| 14 |  | String |  | Question; The statement which the players have to judge, in the language of the player. It is empty when no question is active. |

### OxQuizPhase Enum

The phase of the OX event.

| Value | Name | Description |
|-------|------|-------------|
| 0 | Starting | The gate of the board is closed and the first question is about to come. |
| 1 | Question | A question is shown and the players choose their field. |
| 2 | Answer | The answer of the question is shown. |
| 3 | Ended | The event ended. |