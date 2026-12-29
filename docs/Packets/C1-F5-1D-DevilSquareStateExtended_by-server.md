# C1 F5 1D - DevilSquareStateExtended (by server)

## Is sent when

Every second while a devil square event is running, and once when it ended.

## Causes the following actions on the client side

The open source client shows the current wave, the time until the next one, the score and the remaining bosses. It hides them when the event ended.

## Structure

| Index | Length | Data Type | Value | Description |
|-------|--------|-----------|-------|-------------|
| 0 | 1 |   Byte   | 0xC1  | [Packet type](PacketTypes.md) |
| 1 | 1 |    Byte   |   18   | Packet header - length of the packet |
| 2 | 1 |    Byte   | 0xF5  | Packet header - packet type identifier |
| 3 | 1 |    Byte   | 0x1D  | Packet header - sub packet type identifier |
| 4 | 1 | Byte |  | WaveNumber; The position of the most recently started wave, starting at 1. 0, when no wave has started yet. |
| 5 | 1 | Byte |  | WaveCount; The number of waves of the event. |
| 6 | 2 | ShortLittleEndian |  | RemainingSeconds; The remaining time of the event. 0, when it ended. |
| 8 | 2 | ShortLittleEndian |  | SecondsUntilNextWave; The time until the next wave starts. 0xFFFF, when it is the last wave. |
| 10 | 4 | IntegerLittleEndian |  | Score; The score of the player. |
| 14 | 2 | ShortLittleEndian |  | RemainingBosses; The number of living monsters of the wave which do not respawn. |
| 16 | 2 | ShortLittleEndian |  | MaximumBosses; The number of monsters of the wave which do not respawn. 0, when all of them respawn. |