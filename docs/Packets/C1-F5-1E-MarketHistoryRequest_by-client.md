# C1 F5 1E - MarketHistoryRequest (by client)

## Is sent when

The player opens the history of the own transactions on the market.

## Causes the following actions on the server side

The server answers with the MarketHistoryExtended.

## Structure

| Index | Length | Data Type | Value | Description |
|-------|--------|-----------|-------|-------------|
| 0 | 1 |   Byte   | 0xC1  | [Packet type](PacketTypes.md) |
| 1 | 1 |    Byte   |   4   | Packet header - length of the packet |
| 2 | 1 |    Byte   | 0xF5  | Packet header - packet type identifier |
| 3 | 1 |    Byte   | 0x1E  | Packet header - sub packet type identifier |