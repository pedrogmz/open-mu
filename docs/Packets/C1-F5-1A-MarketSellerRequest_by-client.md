# C1 F5 1A - MarketSellerRequest (by client)

## Is sent when

The player clicks the name of a seller in the market.

## Causes the following actions on the server side

The server answers with all listings of that character, see MarketListingsExtended.

## Structure

| Index | Length | Data Type | Value | Description |
|-------|--------|-----------|-------|-------------|
| 0 | 1 |   Byte   | 0xC1  | [Packet type](PacketTypes.md) |
| 1 | 1 |    Byte   |   14   | Packet header - length of the packet |
| 2 | 1 |    Byte   | 0xF5  | Packet header - packet type identifier |
| 3 | 1 |    Byte   | 0x1A  | Packet header - sub packet type identifier |
| 4 | 10 | String |  | SellerName |