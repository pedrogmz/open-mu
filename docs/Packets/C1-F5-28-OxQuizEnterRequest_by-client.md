# C1 F5 28 - OxQuizEnterRequest (by client)

## Is sent when

The player clicked on the button to participate in the window which was opened by the OxQuizRegistrationExtended.

## Causes the following actions on the server side

The server moves the player to the map of the event. If that is not possible, the guard tells the reason.

## Structure

| Index | Length | Data Type | Value | Description |
|-------|--------|-----------|-------|-------------|
| 0 | 1 |   Byte   | 0xC1  | [Packet type](PacketTypes.md) |
| 1 | 1 |    Byte   |   4   | Packet header - length of the packet |
| 2 | 1 |    Byte   | 0xF5  | Packet header - packet type identifier |
| 3 | 1 |    Byte   | 0x28  | Packet header - sub packet type identifier |