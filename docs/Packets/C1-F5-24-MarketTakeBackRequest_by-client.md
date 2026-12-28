# C1 F5 24 - MarketTakeBackRequest (by client)

## Is sent when

The player takes back an own item which was not sold.

## Causes the following actions on the server side

The server puts the item into the inventory, and answers with the MarketActionResultExtended.

## Structure

| Index | Length | Data Type | Value | Description |
|-------|--------|-----------|-------|-------------|
| 0 | 1 |   Byte   | 0xC1  | [Packet type](PacketTypes.md) |
| 1 | 1 |    Byte   |   20   | Packet header - length of the packet |
| 2 | 1 |    Byte   | 0xF5  | Packet header - packet type identifier |
| 3 | 1 |    Byte   | 0x24  | Packet header - sub packet type identifier |
| 4 | 16 | Binary |  | ListingId; The identifier of the listing, as the 16 bytes which the server sent. |