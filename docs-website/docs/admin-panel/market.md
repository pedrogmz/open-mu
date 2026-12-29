---
title: Market
sidebar_position: 6.7
description: The items which players offer on the market, and all of its sales and returns.
---

# Market

**Navigation:** *Market* — route `/market`

This page shows what happens on the [market](../server-features/market.md) of the
players. It reads the database, so it includes offline sellers, and it also works
while the market is closed. Nothing is changed. To open or close the market, or to
change its settings, use the plugin **Market** on the [plugins page](plugins.md).

## Items on the market

The list contains every item which is on the market now, with its options, the
price, the seller, and the time at which it was offered and expires (UTC). You can
search by a part of the item name in any language, and by the seller or account,
and choose the state and the order:

- **For sale**: players can buy the item.
- **Expired**: nobody can buy the item anymore. It waits for its seller, who takes
  it back.

While the market is closed, a hint is shown and nothing expires. When it opens
again, the expiration of the items which were for sale moves back by the time it
was closed.

## Transactions

The list contains every sale and every item which went back to its seller, starting
with the newest one. You can search by the type, the item, a player or account
(seller or buyer), and the date (UTC). The line above the list shows the number of
sales, and the sums of their prices and commissions, for the whole search and not
just for the shown page.

- **Sale**: a buyer paid the price. The seller got it without the commission.
- **Taken back**: the seller took the item back before it expired.
- **Taken back after it expired**: the same for an expired item. An expired item
  which is still waiting is on the other tab.

The names are the ones at the time of the transaction. They link to the character
as long as it exists. The descriptions of the items are stored in English.
