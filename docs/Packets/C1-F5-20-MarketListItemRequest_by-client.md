# C1 F5 20 - MarketListItemRequest (by client)

## Is sent when

The player offers an item of the inventory on the market.

## Causes the following actions on the server side

The server moves the item from the inventory to the market, and answers with the MarketActionResultExtended.

## Structure

| Index | Length | Data Type | Value | Description |
|-------|--------|-----------|-------|-------------|
| 0 | 1 |   Byte   | 0xC1  | [Packet type](PacketTypes.md) |
| 1 | 1 |    Byte   |   12   | Packet header - length of the packet |
| 2 | 1 |    Byte   | 0xF5  | Packet header - packet type identifier |
| 3 | 1 |    Byte   | 0x20  | Packet header - sub packet type identifier |
| 4 | 1 | Byte |  | ItemSlot; The slot of the item in the inventory. |
| 8 | 4 | IntegerLittleEndian |  | Price; The price in WCoin (C). |