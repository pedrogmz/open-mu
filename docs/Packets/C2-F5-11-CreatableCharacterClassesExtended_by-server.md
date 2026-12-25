# C2 F5 11 - CreatableCharacterClassesExtended (by server)

## Is sent when

Right after the CharacterListExtended, when the client is the open source client.

## Causes the following actions on the client side

The client shows the classes which aren't in this message as unavailable in the character creation, and the level requirement of the ones which the account didn't unlock yet. The server checks both again when the client requests the creation.

## Structure

| Index | Length | Data Type | Value | Description |
|-------|--------|-----------|-------|-------------|
| 0 | 1 |   Byte   | 0xC2  | [Packet type](PacketTypes.md) |
| 1 | 2 |    Short   |      | Packet header - length of the packet |
| 3 | 1 |    Byte   | 0xF5  | Packet header - packet type identifier |
| 4 | 1 |    Byte   | 0x11  | Packet header - sub packet type identifier |
| 5 | 1 | Byte |  | Count |
| 6 | CreatableCharacterClass.Length * Count | Array of CreatableCharacterClass |  | Classes |

### CreatableCharacterClass Structure

A character class of which new characters can be created.

Length: 4 Bytes

| Index | Length | Data Type | Value | Description |
|-------|--------|-----------|-------|-------------|
| 0 | 1 | Byte |  | ClassNumber; The number of the class, as in the CharacterCreate message. |
| 1 | 1 | Boolean |  | IsUnlocked; Whether the account can create the class; false, if it has to unlock the class first. |
| 2 | 2 | ShortLittleEndian |  | LevelRequirement; The level which another character of the account must reach to unlock the class; 0 when none is configured. |