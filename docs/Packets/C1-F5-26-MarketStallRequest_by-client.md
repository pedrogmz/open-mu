# C1 F5 26 - MarketStallRequest (by client)

## Is sent when

The player clicked on the stall of a seller on the market map.

## Causes the following actions on the server side

The server answers with the MarketStateExtended and the MarketListingsExtended of the seller. The player can buy these items without talking to the NPC of the market.

## Structure

| Index | Length | Data Type | Value | Description |
|-------|--------|-----------|-------|-------------|
| 0 | 1 |   Byte   | 0xC1  | [Packet type](PacketTypes.md) |
| 1 | 1 |    Byte   |   6   | Packet header - length of the packet |
| 2 | 1 |    Byte   | 0xF5  | Packet header - packet type identifier |
| 3 | 1 |    Byte   | 0x26  | Packet header - sub packet type identifier |
| 4 | 2 | ShortLittleEndian |  | StallId; The object identifier of the stall, as in the MarketStallsExtended. |