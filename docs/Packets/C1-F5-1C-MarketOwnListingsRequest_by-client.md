# C1 F5 1C - MarketOwnListingsRequest (by client)

## Is sent when

The player opens the window of the own listings.

## Causes the following actions on the server side

The server answers with all listings of the account, including the expired ones, see MarketListingsExtended.

## Structure

| Index | Length | Data Type | Value | Description |
|-------|--------|-----------|-------|-------------|
| 0 | 1 |   Byte   | 0xC1  | [Packet type](PacketTypes.md) |
| 1 | 1 |    Byte   |   4   | Packet header - length of the packet |
| 2 | 1 |    Byte   | 0xF5  | Packet header - packet type identifier |
| 3 | 1 |    Byte   | 0x1C  | Packet header - sub packet type identifier |