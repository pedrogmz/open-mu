# C1 F5 22 - MarketBuyRequest (by client)

## Is sent when

The player buys an item of the market.

## Causes the following actions on the server side

The server takes the price from the coins of the player, puts the item into the inventory, and answers with the MarketActionResultExtended.

## Structure

| Index | Length | Data Type | Value | Description |
|-------|--------|-----------|-------|-------------|
| 0 | 1 |   Byte   | 0xC1  | [Packet type](PacketTypes.md) |
| 1 | 1 |    Byte   |   20   | Packet header - length of the packet |
| 2 | 1 |    Byte   | 0xF5  | Packet header - packet type identifier |
| 3 | 1 |    Byte   | 0x22  | Packet header - sub packet type identifier |
| 4 | 16 | Binary |  | ListingId; The identifier of the listing, as the 16 bytes which the server sent. |