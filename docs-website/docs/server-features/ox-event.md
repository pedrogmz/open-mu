---
title: OX event
sidebar_label: OX event
sidebar_position: 10
description: The quiz event in the coliseum of the arena, how the players answer, and how to configure its questions and rewards.
---

# OX event

The OX event is a quiz. A statement is shown, and the players answer by standing
on the O (true) or on the X (false). Who is wrong is out. It's not part of the
original game, so its plugin is **disabled by default**.

## How it works

1. The registration opens at the configured times, by default at 16:30 and 20:30
   in the time zone of the server, and is announced to all players.
2. The players have 5 minutes to talk to the Arena Guard in Lorencia (130, 130)
   and to participate. It's free. The character needs at least level 300. Outside
   of the registration, the guard tells when the next event opens.
3. The players wait in the coliseum, which is located in the right half of the
   arena. It's an own copy of the map, so nobody else gets in.
4. When the event starts, the gate of the board closes, and all players who are
   still outside are put onto the board. With less than 5 players, the event is
   cancelled.
5. After each question, the players have 30 seconds to choose a field. Everyone
   who isn't on the right field when the time is over - this includes the strip
   between the fields - is moved out of the board.
6. The last remaining player wins at once. After 10 questions, all remaining
   players win. If all of them fail together, the event ends **without a winner**.

One minute after the end, everyone is brought back to Lorencia.

Eliminated players can watch the rest from outside of the fence, or leave. Who
loses the connection is out, but can come back to watch. Game masters can enter to
watch; they neither count as players nor get rewards.

## Rewards

Every winner gets all rewards of the configured list, no matter how many winners
there are. The default is 50 Goblin Points. Each entry of the list is either

* an amount of a coin of the [cash shop](cash-shop.md), or
* an item with a level and an amount.

Items which don't fit into the inventory are sent to the inbox of the character,
which the player empties with the chat command `/claim`.

## Configuration

Activate the plugin *OX event* on the [plugins page](../admin-panel/plugins.md) of
the admin panel and adjust its configuration there:

| Setting | Default | Meaning |
|---|---|---|
| Timetable | 16:30, 20:30 | The times at which the registration opens. |
| Active on servers | 0 | The game servers on which the event runs. |
| Time to answer | 30 seconds | The time to choose a field. |
| Time between questions | 8 seconds | The time in which the answer is shown. |
| Maximum number of questions | 10 | All players who are left after them win. |
| Rewards | 50 Goblin Points | The rewards for each winner. |
| Questions | | The statements, and whether they are true. |

The questions are asked in a random order. A question isn't repeated before all
others were asked; this memory is lost when the server restarts. A statement
should have at most 120 characters. It can contain translations, like all other
texts of the configuration.

The duration of the registration, the level requirement and the minimum and
maximum number of players are part of the mini game definition *OX* in the game
configuration.

Game masters can start the event with `/startox`, and play a private test run with
`/testevent ox`.
