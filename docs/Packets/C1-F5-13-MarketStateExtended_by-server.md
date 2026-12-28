# C1 F5 13 - MarketStateExtended (by server)

## Is sent when

The open source client requested the state of the market, or the player listed, bought or took back an item.

## Causes the following actions on the client side

The client enables the buttons of the market when it is available, and shows the coins of the account.

## Structure

| Index | Length | Data Type | Value | Description |
|-------|--------|-----------|-------|-------------|
| 0 | 1 |   Byte   | 0xC1  | [Packet type](PacketTypes.md) |
| 1 | 1 |    Byte   |   32   | Packet header - length of the packet |
| 2 | 1 |    Byte   | 0xF5  | Packet header - packet type identifier |
| 3 | 1 |    Byte   | 0x13  | Packet header - sub packet type identifier |
| 4 | 1 | Boolean |  | IsAvailable; If false, the market is closed, e.g. for maintenance. |
| 5 | 1 | Byte |  | CommissionPercentage; The percentage of the price which a seller does not get. |
| 6 | 2 | ShortLittleEndian |  | ListingCount; The number of listings of the account, including the expired ones. |
| 8 | 2 | ShortLittleEndian |  | MaximumListings; The most listings an account can have. |
| 12 | 4 | IntegerLittleEndian |  | Coins; The WCoin (C) of the account. |
| 16 | 4 | IntegerLittleEndian |  | MinimumPrice |
| 20 | 4 | IntegerLittleEndian |  | MaximumPrice |
| 24 | 4 | IntegerLittleEndian |  | ListingDurationMinutes; The time after which a new listing expires. |
| 28 | 4 | IntegerLittleEndian |  | RecentIncome; The coins which the account got for its sales of the last 24 hours. |