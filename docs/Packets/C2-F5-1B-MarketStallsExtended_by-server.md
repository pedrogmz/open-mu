# C2 F5 1B - MarketStallsExtended (by server)

## Is sent when

Stalls of the market came into view of the open source client, or their number of items changed. The characters were sent before.

## Causes the following actions on the client side

The client marks the characters as stalls. A click on them requests their items.

## Structure

| Index | Length | Data Type | Value | Description |
|-------|--------|-----------|-------|-------------|
| 0 | 1 |   Byte   | 0xC2  | [Packet type](PacketTypes.md) |
| 1 | 2 |    Short   |      | Packet header - length of the packet |
| 3 | 1 |    Byte   | 0xF5  | Packet header - packet type identifier |
| 4 | 1 |    Byte   | 0x1B  | Packet header - sub packet type identifier |
| 5 | 1 | Byte |  | StallCount |
| 6 | MarketStallEntry.Length * StallCount | Array of MarketStallEntry |  | Stalls |

### MarketStallEntry Structure

A stall of a seller.

Length: 4 Bytes

| Index | Length | Data Type | Value | Description |
|-------|--------|-----------|-------|-------------|
| 0 | 2 | ShortLittleEndian |  | StallId; The object identifier of the character which stands for the stall. |
| 2 | 2 | ShortLittleEndian |  | ItemCount; The number of items which can be bought. |