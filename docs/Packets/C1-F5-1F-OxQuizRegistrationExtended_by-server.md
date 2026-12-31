# C1 F5 1F - OxQuizRegistrationExtended (by server)

## Is sent when

The player talked to the guard who registers the players for the OX event, while the registration is open.

## Causes the following actions on the client side

The client shows the window with the rules of the event and a button to participate. The button sends the OxQuizEnterRequest.

## Structure

| Index | Length | Data Type | Value | Description |
|-------|--------|-----------|-------|-------------|
| 0 | 1 |   Byte   | 0xC1  | [Packet type](PacketTypes.md) |
| 1 | 1 |    Byte   |   16   | Packet header - length of the packet |
| 2 | 1 |    Byte   | 0xF5  | Packet header - packet type identifier |
| 3 | 1 |    Byte   | 0x1F  | Packet header - sub packet type identifier |
| 4 | 2 | ShortLittleEndian |  | RemainingSeconds; The seconds until the registration closes. |
| 6 | 2 | ShortLittleEndian |  | PlayerCount; The number of players which are already registered. |
| 8 | 2 | ShortLittleEndian |  | MinimumPlayerCount; The number of players which are required to start the event. |
| 10 | 2 | ShortLittleEndian |  | MaximumPlayerCount; The maximum number of players. |
| 12 | 2 | ShortLittleEndian |  | MinimumLevel; The minimum level of the character. |
| 14 | 1 | Byte |  | QuestionCount; The maximum number of questions. |
| 15 | 1 | Byte |  | AnswerSeconds; The seconds which the players have to answer a question. |